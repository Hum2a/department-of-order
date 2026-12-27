using System;
using System.IO;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Tubes
    {
        [Test] public void NewestOrderWinsAndALateHandIsForgiven()
        {
            var day=Records.OpenTubes(Records.Open()).days[0];
            var rush=new Rush(day,5);
            while(rush.Orders==0)rush.Tick(.05f);
            foreach(int seal in new[]{0,1,2})
            {
                Assert.AreEqual(day.orders[0].tray,rush.Tray(new Form(seal,"LOAF",3,false,false)));
                Assert.AreEqual(seal,rush.Tray(new Form(seal,"STATUE",3,false,false)));
            }
            while(rush.Orders<2)rush.Tick(.05f);
            Assert.AreEqual(day.orders[1].tray,rush.Tray(new Form(0,"LOAF",3,true,false)));
        }

        [Test] public void AnUnattendedTubeJamsButCostsNothing()
        {
            var rush=new Rush(Records.OpenTubes(Records.Open()).days[4],5);
            // The last tick only closes the hatch. It can't jam a desk that may no longer answer.
            while(!rush.Over)
            {
                int queued=rush.Queue.Count,jams=rush.Jams;
                rush.Tick(.05f);
                if(rush.Over){Assert.AreEqual(queued,rush.Queue.Count);Assert.AreEqual(jams,rush.Jams);}
            }
            Assert.Greater(rush.Jams,0);
            Assert.AreEqual(0,rush.Grade);
            Assert.LessOrEqual(rush.Queue.Count,Rush.Capacity);
        }

        [Test] public void BonusPaysOvernightAndSurvivesTheLedger()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var b=Records.Open();
                var mid=Office.Replay(b,391,"0000000");
                var paid=Office.Award(mid,2);
                Assert.IsTrue(paid.Accepted);Assert.AreEqual(mid.Credits,paid.State.Credits);
                Assert.IsFalse(Office.Award(paid.State,2).Accepted);
                Records.Save(p,paid.State,$"1/{b.cards[6].id}/0");
                Assert.AreEqual("2",Records.Load(b,p,out _).Commend);
                var plain=Office.Replay(b,391,"0000000000000");
                var rich=Office.Replay(b,391,"0000000000000",false,"2");
                var a=Office.Advance(b,plain,new StartShift(2)).State;
                var c=Office.Advance(b,rich,new StartShift(2));
                Assert.AreEqual(a.Credits+2,c.State.Credits);
                Records.Save(p,c.State,c.Id);
                Assert.AreEqual(c.State.Credits,Records.Load(b,p,out _).Credits);
                Assert.Throws<FormatException>(()=>Office.Replay(b,391,"00",false,"22"));
                Assert.Throws<FormatException>(()=>Office.Replay(b,391,"00",false,"9"));
            }
            finally{File.Delete(p);File.Delete(p+".bak");}
        }

        [Test] public void LedgersWithoutATubeKeepTheirOldFormat()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                Records.Save(p,Office.Replay(Records.Open(),391,"00"),"1/brief/0");
                StringAssert.Contains("\"version\":7",File.ReadAllText(p));
            }
            finally{File.Delete(p);}
        }
    }
}
