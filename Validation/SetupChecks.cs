using Veyr;
static class SetupChecks
{
    static object[] Full(Book b,Shift s,bool calm,bool bare)=>new object[]{
        (b.Headline(s,s.Day),b.At(s.Day).decree),
        (s.Signed,s.Clock,s.Quota-s.Cases,s.Credits),s.Day,(s.Grade,s.Outcome),
        bare?0:s.Day,(s.Street,s.Outcome==Ending.Betrayal),s.Street,
        (calm,s.Street==District.Blackout),(calm,s.Day>=3),(s.Signed,calm),
        (s.Day,s.Clock,s.Signed,s.Local==0,s.Grade,s.Tension>=65,s.Services<36)};
    public static void Run(Book book)
    {
        var rng=new Random(99);
        int steps=0;
        for(int seed=1;seed<=240;seed++)
        {
            Shift prev=null,s=new Shift(seed,seed%3==0,seed%3!=1);
            var shown=new object[11];
            bool calm=false,bare=true;
            while(true)
            {
                bool next=rng.Next(4)==0,title=steps%37==0;
                var parts=SetupPlan.Changes(book,prev,s,calm,next,bare,title);
                var expected=Full(book,s,next,title);
                for(int i=0;i<shown.Length;i++)
                    if(((int)parts&(1<<i))!=0)shown[i]=expected[i];
                if(!shown.SequenceEqual(expected))throw new Exception($"D99 {seed} {s.Position}");
                steps++;prev=s;calm=next;bare=title;
                if(s.Outcome!=Ending.Pending)break;
                if(s.Signed){s=Office.Advance(book,s,new StartShift(s.Day+1)).State;continue;}
                var card=book.cards[s.Position];
                int start=rng.Next(card.options.Length);
                for(int i=0;i<card.options.Length;i++){
                    var r=Office.File(book,s,new FileDecision(card.id,(start+i)%card.options.Length));
                    if(r.Accepted){s=r.State;break;}
                }
                if(s==prev)throw new Exception("D99 stuck");
            }
        }
        if(!SetupPlan.Continue(0,10)||SetupPlan.Continue(1,3)||!SetupPlan.Continue(2,2.99))
            throw new Exception("D99 budget");
        Console.WriteLine($"D99 240 campaigns, {steps} full vs partial projections");
    }
}
