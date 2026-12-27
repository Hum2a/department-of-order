using System.Linq;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Broadcast
    {
        static AirDay Speech(int day)=>Records.OpenSpeeches(Records.Open()).For(day);
        static void Until(Wire w,float at){while(w.Elapsed<at&&!w.Over)w.Tick(.01f);}

        [Test] public void RulesAddUpAndOnlyApplyFromTheirOwnPart()
        {
            foreach(var speech in Records.OpenSpeeches(Records.Open()).speeches)
            {
                var w=new Wire(speech,3);
                foreach(var word in w.Words)
                    Assert.AreEqual(Enumerable.Range(0,word.Part+1).Any(k=>w.Rule(k).Covers(word.Key)),word.Banned,word.Text);
                Assert.AreEqual(1,w.Rules);
                Until(w,w.Length-1);
                Assert.AreEqual(3,w.Rules);
            }
        }
        [Test] public void ALateCutCountsButAnInnocentWordCosts()
        {
            var w=new Wire(Speech(2),3);
            var bad=w.Words.First(x=>x.Banned);
            Until(w,bad.End+.15f);
            Assert.AreEqual(Verdict.Caught,w.Cut());Assert.IsTrue(bad.Cut);Assert.AreEqual(0,w.Wrong);
            var clear=w.Words.First(x=>x.At>w.Elapsed&&!w.Words.Any(y=>y.Banned&&y.At<x.End+.6f&&y.End>x.At-.6f));
            Until(w,clear.At+.05f);
            Assert.AreEqual(Verdict.Wasted,w.Cut());Assert.AreEqual(1,w.Wrong);Assert.AreEqual(0,w.Streak);
        }
        [Test] public void AnEmptyChairFloodsTheSwitchboardAndEarnsNothing()
        {
            var w=new Wire(Speech(9),3);int floods=0;
            while(!w.Over)if(w.Tick(.05f)){floods++;Assert.AreEqual(Verdict.None,w.Cut());}
            Assert.Greater(floods,0);Assert.AreEqual(floods,w.Jams);Assert.AreEqual(0,w.Grade);
        }
        [Test] public void TheSameCampaignHearsTheSameSpeech()
        {
            for(int day=2;day<=10;day++)
            {
                string Text(int seed)=>string.Join(" ",new Wire(Speech(day),seed).Words.Select(x=>x.Text));
                Assert.AreEqual(Text(8),Text(8));
                Assert.Greater(Enumerable.Range(0,20).Select(Text).Distinct().Count(),3,"Day "+day);
            }
        }
    }
}
