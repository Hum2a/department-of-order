using System;
using System.IO;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Carbons
    {
        static void With(Action<Book,string> check)
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try{check(Records.Open(),p);}
            finally{File.Delete(p);File.Delete(p+".bak");}
        }
        [Test] public void SheetsSurviveTheLedgerAndTheNight()=>With((b,p)=>
        {
            var s=Office.PickUp(Office.Replay(b,391,"0000000000000")).State;
            s=Office.Advance(b,s,new StartShift(2)).State;
            var r=Office.PickUp(s);Assert.IsTrue(r.Accepted);
            // Picked up on arrival, before anything is filed that day.
            Records.Save(p,r.State,"2/opening");
            var read=Records.Load(b,p,out string note);
            Assert.AreEqual("",note);Assert.AreEqual(3,read.Found);Assert.AreEqual(2,read.Sheets);Assert.AreEqual(2,read.Day);
            Assert.IsFalse(Office.PickUp(read).Accepted);
        });
        [Test] public void ALedgerWithoutSheetsKeepsItsFormat()=>With((b,p)=>
        {
            var s=Office.Replay(b,391,"000");
            Records.Save(p,s,$"1/{b.cards[2].id}/0");
            StringAssert.Contains("\"version\":3",File.ReadAllText(p));
            Assert.AreEqual(0,Records.Load(b,p,out _).Found);
        });
        [Test] public void SheetsFromTheFutureAreRefused()
        {
            var s=Office.Replay(Records.Open(),391,"000");
            Assert.AreEqual(1,Office.Restore(s,1).Sheets);
            Assert.Throws<FormatException>(()=>Office.Restore(s,2));
            Assert.Throws<FormatException>(()=>Office.Restore(s,-1));
        }
    }
}
