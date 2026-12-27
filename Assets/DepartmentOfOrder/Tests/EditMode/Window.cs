using System.Linq;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Window
    {
        [Test] public void EveryDayOpensAndTakesItsOwnTurn()
        {
            var book=Records.Open();var window=Records.OpenGrievances(book);
            Assert.AreEqual(book.DayCount,window.days.Length);
            for(int seed=1;seed<40;seed++)
            {
                var s=new Shift(seed);string turns="";
                while(true)
                {
                    turns+=s.AtWindow?'W':s.OnAir?'A':'T';
                    while(!s.Signed)
                        s=Enumerable.Range(0,3).Select(k=>k<book.cards[s.Position].options.Length?Office.File(book,s,new FileDecision(book.cards[s.Position].id,k)):null).First(r=>r!=null&&r.Accepted).State;
                    if(s.Day==book.DayCount)break;
                    s=Office.Advance(book,s,new StartShift(s.Day+1)).State;
                }
                StringAssert.StartsWith("TAW",turns);
                for(int i=1;i<turns.Length;i++)Assert.AreNotEqual(turns[i-1],turns[i],turns);
                foreach(char kind in "TAW")Assert.GreaterOrEqual(turns.Count(c=>c==kind),3,turns);
            }
        }
        [Test] public void ASecondStampSpoilsAMatch()
        {
            var day=Records.OpenGrievances(Records.Open()).For(3);
            var w=new Grievance(day,5);
            Assert.AreEqual(StampResult.TooSoon,w.Stamp(0));
            w.Tick(w.TurnLeft+.001f);w.Tick(w.ReadTime+.1f);
            int lane=Enumerable.Range(0,3).First(i=>w.Refusal(i)==day.slips.First(s=>s.complaint==w.Complaint).refusal);
            Assert.AreEqual(StampResult.Refused,w.Stamp(lane));Assert.AreEqual(1,w.Right);
            Assert.AreEqual(StampResult.Smudged,w.Stamp(lane));Assert.AreEqual(0,w.Right);
        }
    }
}
