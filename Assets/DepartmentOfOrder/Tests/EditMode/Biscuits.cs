using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Biscuits
    {
        static Shift Play(Book book,int seed,Func<Shift,Shift,double> worth)
        {
            var s=new Shift(seed);
            while(s.Outcome==Ending.Pending)
            {
                if(s.Signed)s=Office.Advance(book,s,new StartShift(s.Day+1)).State;
                Shift best=null;double top=double.MinValue;var c=book.cards[s.Position];
                for(int k=0;k<c.options.Length;k++)
                {
                    var r=Office.File(book,s,new FileDecision(c.id,k));
                    if(r.Accepted&&worth(s,r.State)>top){best=r.State;top=worth(s,r.State);}
                }
                s=best;
            }
            return s;
        }
        static int Percent(Book book,Ending ending,Func<Shift,Shift,double> worth)=>
            Enumerable.Range(0,200).Count(i=>Play(book,i*37+1,worth).Outcome==ending)/2;

        // Always paying the most used to survive nearly every time without reading a word.
        [Test] public void PayingTheMostEveryTimeIsNoLongerSafe()
        {
            var book=Records.Open();
            Func<Shift,Shift,double> dearest=(a,b)=>-b.Credits;
            int top=Percent(book,Ending.Ascension,dearest),lost=Percent(book,Ending.Collapse,dearest);
            UnityEngine.Debug.Log($"DOO HABIT dearest {top}% chair, {lost}% collapse");
            Assert.Less(top,10);Assert.Greater(lost,30);
        }
        // Someone who weighs every margin and minds the tin still gets the chair.
        // The player's habits stay as they were before the chair asked for more (64 Loyalty, 52 Trust), so this measures
        // the rules and not a new player. Weighing 64/52 here makes them chase Loyalty, ignore Heat and collapse.
        [Test] public void MindingTheTinStillEarnsTheChair()
        {
            var book=Records.Open();
            int top=Percent(book,Ending.Ascension,(a,b)=>new[]{b.Stability-35,b.Services-29,77-b.Tension,b.Loyalty-62,b.Trust-48}.Min()*10+
                b.Standing/10+Math.Min(b.Credits,4)-(b.Credits<Shift.Tin?b.Cases>=b.Quota-1?60:15:0));
            UnityEngine.Debug.Log($"DOO HABIT careful {top}% chair");
            Assert.Greater(top,75);
        }
        [Test] public void OneHungryNightIsForgivenAndLaterOnesAreNot()
        {
            var book=Records.Open();int warned=0,sulked=0;
            for(int seed=1;seed<60;seed++)
            {
                var s=new Shift(seed);int run=0;
                while(!(s.Signed&&s.Day==10))
                {
                    if(s.Signed)
                    {
                        run=s.Credits<Shift.Tin?run+1:0;
                        int cost=run<2?0:run==2?3:6;
                        Assert.AreEqual(cost,s.Sulk);
                        // The same evening under the old terms, to see exactly what the tin changed.
                        var kind=Office.Advance(book,Office.Replay(book,seed,s.Tape,false,"",false),new StartShift(s.Day+1)).State;
                        s=Office.Advance(book,s,new StartShift(s.Day+1)).State;
                        Assert.AreEqual(run,s.Hungry);Assert.AreEqual(0,kind.Hungry);
                        if(run==1)warned++;if(cost>0)sulked++;
                        // Only comparable until the first penalty has been paid.
                        if(cost>0){Assert.Less(s.Services,kind.Services);break;}
                        Assert.AreEqual(kind.Services,s.Services);Assert.AreEqual(kind.Loyalty,s.Loyalty);
                    }
                    var c=book.cards[s.Position];
                    s=Enumerable.Range(0,c.options.Length).Select(k=>Office.File(book,s,new FileDecision(c.id,k))).Where(r=>r.Accepted).Select(r=>r.State).OrderBy(x=>x.Credits).First();
                }
            }
            Assert.Greater(warned,20);Assert.Greater(sulked,20);
        }
        [Test] public void LedgersFromBeforeTheTinKeepTheirTerms()
        {
            string p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
            try
            {
                var book=Records.Open();
                foreach(bool terms in new[]{false,true})
                {
                    // Two evenings in a row with an empty tin.
                    const string week="0121102011221110001010011011010001111012002000200100100120000111010101101210";
                    var s=Office.Replay(book,391,week,false,"",terms);
                    Records.Save(p,s,"10/close.10/"+week[week.Length-1]);
                    StringAssert.Contains(terms?"\"version\":8":"\"version\":3",File.ReadAllText(p));
                    var back=Records.Load(book,p,out string note);
                    Assert.IsEmpty(note);Assert.AreEqual(terms,back.Biscuits);
                    Assert.AreEqual(s.Services,back.Services);Assert.AreEqual(s.Tension,back.Tension);
                }
                Assert.AreNotEqual(Office.Replay(book,391,"0121102011221110001010011011010001111012002000200",false,"",false).Services,
                    Office.Replay(book,391,"0121102011221110001010011011010001111012002000200").Services);
            }
            finally{File.Delete(p);File.Delete(p+".bak");}
        }
    }
}
