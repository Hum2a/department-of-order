using System;
using System.IO;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Legality
    {
        [TestCase("0000000000000",District.Blackout)]
        [TestCase("0000000000020",District.Jubilee)]
        [TestCase("0000000110221",District.NightLine)]
        public void Replay(string tape,District street)
        {
            var b=Records.Open();
            var s=Office.Replay(b,391,tape);
            Assert.AreEqual(street,s.Street);
            Assert.AreEqual(8,s.Cases);
            Assert.IsFalse(Office.File(b,s,new FileDecision("report",0)).Accepted);
        }

        [Test] public void MigrateAndResumeAtDayBoundary()
        {
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                var s=Office.Replay(b,391,"0000000000000");
                Records.Save(path,s,"1/report/0");
                File.WriteAllText(path,File.ReadAllText(path).Replace("\"version\":8","\"version\":1"));
                var n=Office.Advance(b,Records.Load(b,path,out _),new StartShift(2));
                Assert.IsTrue(n.Accepted);
                Records.Save(path,n.State,n.Id);
                Assert.AreEqual(2,Records.Load(b,path,out _).Day);
                File.WriteAllText(path,File.ReadAllText(path).Replace("Clerk","Director"));
                Assert.AreEqual(1,Records.Load(b,path,out _).Day);
            }
            finally{File.Delete(path);File.Delete(path+".bak");}
        }

        [TestCase("1010102120101000010002111001201020110100000000200001110101021111100111200020",Ending.Ascension)]
        [TestCase("1000102111200000110011001111001110121000001011000010100021111011100010010000",Ending.Betrayal)]
        [TestCase("0121102011221110001010011011010001111012002000200100100120000111010101101210",Ending.Consolidation)]
        [TestCase("1021011021010120111002011000200021010001111000210000111100001001100110111000",Ending.Collapse)]
        public void Route(string tape,Ending outcome)
        {
            var s=Office.Replay(Records.Open(),391,tape);
            Assert.AreEqual(outcome,s.Outcome);
            Assert.AreEqual(10,s.Day);
        }
        [Test] public void LegacyBudgetSurvivesRoundTrip()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                var old=Office.Replay(b,391,"0020112110200020110100010101201111120110101111011100101020100011102011110001",true);
                Records.Save(p,old,"10/close.10/1");
                var resumed=Records.Load(b,p,out _);
                Assert.IsTrue(resumed.Legacy);
                Assert.AreEqual(Ending.Ascension,resumed.Outcome);
                Assert.AreEqual(old.Credits,resumed.Credits);
            }
            finally{File.Delete(p);}
        }

        [Test] public void RebateFollowsPaymentAndRefusalHasItsOwnReward()
        {
            var b=Records.Open();
            var s=Office.Replay(b,391,"000000000000000001");
            var card=b.cards[s.Position];
            Assert.AreEqual("key",card.id);
            Assert.IsTrue(s.OfferAt(card));
            var o=card.options[s.Bid];
            var yes=Office.File(b,s,new FileDecision(card.id,s.Bid));
            Assert.AreEqual(s.Credits-o.cost+3,yes.State.Credits);
            Assert.AreEqual(s.Tension+o.tension+2,yes.State.Tension);
            StringAssert.Contains("REBATE",s.Preview(card,s.Bid));
            var no=Office.File(b,s,new FileDecision(card.id,1-s.Bid));
            Assert.AreEqual(s.Trust+card.options[1-s.Bid].trust+2,no.State.Trust);
            o.cost=s.Credits+1;
            Assert.IsFalse(Office.File(b,s,new FileDecision(card.id,s.Bid)).Accepted);
        }

        [Test] public void RecoverySurvivesAnotherFailure()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                var one=Office.Replay(b,391,"0");
                Records.Save(p,one,"1/arrival/0");
                File.Move(p,p+".tmp");
                Assert.AreEqual("0",Records.Load(b,p,out var note).Tape);
                Assert.IsNotEmpty(note);
                // The rescued copy outlives a save that fails on its way out, and becomes the backup of one that works.
                using(File.Open(p+".new",FileMode.Create,FileAccess.ReadWrite,FileShare.None))
                    Assert.Throws<IOException>(()=>Records.Save(p,Office.Replay(b,391,"00"),"1/brief/0"));
                Assert.AreEqual("0",Records.Load(b,p,out _).Tape);
                Records.Save(p,Office.Replay(b,391,"00"),"1/brief/0");
                Assert.AreEqual("00",Records.Load(b,p,out _).Tape);Assert.IsFalse(File.Exists(p+".tmp"));
                Assert.IsTrue(File.Exists(p+".bak"));
                File.WriteAllText(p,"incomplete");
                Records.Save(p,Office.Replay(b,391,"01"),"1/brief/1",true);
                Assert.AreEqual("01",Records.Load(b,p,out _).Tape);
                File.WriteAllText(p,"incomplete");
                Assert.AreEqual("0",Records.Load(b,p,out _).Tape);
            }
            finally{File.Delete(p);File.Delete(p+".bak");File.Delete(p+".tmp");File.Delete(p+".new");}
        }

        // Written by the real earlier players during their own verification runs, not by this code.
        [TestCase("format-2-day-one-backup",1,Ending.Pending)]
        [TestCase("0.3.0-last-day",10,Ending.Pending)]
        [TestCase("0.3.0-finished",10,Ending.Consolidation)]
        [TestCase("0.3.1-last-day",10,Ending.Pending)]
        [TestCase("0.3.1-finished",10,Ending.Ascension)]
        [TestCase("0.4.0-last-day",10,Ending.Pending)]
        [TestCase("0.7.0-last-day",10,Ending.Pending)]
        [TestCase("0.7.0-finished",10,Ending.Betrayal)]
        public void LedgersFromEarlierPlayersOpen(string name,int day,Ending ending)
        {
            string from=Path.Combine(UnityEngine.Application.dataPath,"DepartmentOfOrder/Tests/EditMode/Fixtures",name+".json");
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                File.Copy(from,p);
                var s=Records.Load(b,p,out string note);
                Assert.IsEmpty(note);Assert.AreEqual(day,s.Day);Assert.AreEqual(ending,s.Outcome);
                File.Move(p,p+".bak");File.WriteAllText(p,"{damaged");
                Assert.AreEqual(s.Tape,Records.Load(b,p,out note).Tape);Assert.IsNotEmpty(note);
            }
            finally{File.Delete(p);File.Delete(p+".bak");}
        }

        [Test] public void ALedgerKeepsThePricesItWasBegunWith()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                foreach(bool earlier in new[]{false,true})
                {
                    // Turns the reading room into a bath on day one, which used to please the Director more.
                    int glass=Array.FindIndex(b.cards,c=>c.id=="glass");
                    var s=Office.Replay(b,391,new string('0',glass),earlier:earlier);
                    StringAssert.Contains("Loyalty "+(earlier?"+3":"+1"),s.Preview(b.cards[glass],0));
                    var n=Office.File(b,s,new FileDecision("glass",0));
                    Assert.AreEqual(s.Loyalty+(earlier?3:1),n.State.Loyalty);
                    Records.Save(p,n.State,n.Id);
                    StringAssert.Contains(earlier?"\"version\":6":"\"version\":8",File.ReadAllText(p));
                    var back=Records.Load(b,p,out string note);
                    Assert.IsEmpty(note);Assert.AreEqual(earlier,back.Earlier);Assert.AreEqual(n.State.Loyalty,back.Loyalty);
                }
            }
            finally{File.Delete(p);File.Delete(p+".bak");}
        }

        [Test] public void RejectBadLinksAndCosts()
        {
            var b=Records.Open();
            b.cards[1].link="missing";
            Assert.Throws<FormatException>(()=>b.Validate());
            b.cards[1].link="arrival";
            foreach(var o in b.cards[1].options)o.cost=1;
            Assert.Throws<FormatException>(()=>b.Validate());
        }
        [Test] public void StreetTestimonyDependsOnActualDecision()
        {
            var book=Records.Open();
            Assert.AreEqual(book.At(1).opening,book.Encounter(new Shift(391),1));
            var left=Office.Replay(book,391,"000");
            var right=Office.Replay(book,391,"001");
            Assert.AreNotEqual(book.Encounter(left,1),book.Encounter(right,1));
            Assert.AreNotEqual(book.Headline(left,1),book.Headline(right,1));
            book.At(1).headlines[0]=book.At(1).headlines[1];
            Assert.Throws<FormatException>(()=>book.Validate());
            Assert.IsTrue(book.Encounter(left,1).StartsWith(left.Decision(book,2).echo));
            Assert.Throws<ArgumentOutOfRangeException>(()=>book.Encounter(left,2));
        }
        [Test] public void RejectTampering()
        {
            var b=Records.Open();
            Assert.Throws<FormatException>(()=>Office.Replay(b,391,"0q0"));
            b.cards[2].id=b.cards[0].id;
            Assert.Throws<FormatException>(()=>b.Validate());
        }

        [Test] public void PreviousWriteSurvivesInvalidVersion()
        {
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                Records.Save(path,Office.Replay(b,391,"0"),"1/arrival/0");
                Records.Save(path,Office.Replay(b,391,"00"),"1/brief/0");
                File.WriteAllText(path,"{\"version\":50}");
                Assert.AreEqual("0",Records.Load(b,path,out string message).Tape);
                Assert.IsNotEmpty(message);
                File.WriteAllText(path+".bak","not a save");
                Assert.IsNull(Records.Load(b,path,out _));
            }
            finally{File.Delete(path);File.Delete(path+".bak");}
        }
    }
}
