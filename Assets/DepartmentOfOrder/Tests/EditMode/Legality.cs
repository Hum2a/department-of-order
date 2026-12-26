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
