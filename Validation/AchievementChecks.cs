using Veyr;
static class AchievementChecks
{
    static void Expect(bool ok,string what){if(!ok)throw new Exception("D110 "+what);}
    sealed class Mock : IAchievementShelf
    {
        public bool Ready {get;set;}
        public bool Fail;
        public HashSet<string> Seen=new();
        public void Unlock(string id){if(Fail)throw new IOException();Seen.Add(id);}
        public void Sync(string[] ids){foreach(var id in ids)Unlock(id);}
    }
    public static void Run(Book book)
    {
        var rng=new Random(110);
        var counts=Achievements.Ids.ToDictionary(id=>id,id=>0);
        Expect(counts.Count==36,"count");
        var outcomes=new Dictionary<Ending,Shift>();
        int transitions=0;
        for(int i=0;i<500;i++)
        {
            var record=new AchievementRecord();
            var s=new Shift(i+1000,i%20==0,i%20!=1);
            void Apply(Shift next)
            {
                var ids=Achievements.Check(s,next,book,record);
                Expect(ids.Distinct().Count()==ids.Length,"duplicates");
                Expect(ids.SequenceEqual(Achievements.Ids.Where(ids.Contains)),"order");
                record=AchievementRecord.Decode(record.Encode());
                Expect(Achievements.Check(s,next,book,record).Length==0,"repeated");
                Expect(record.Earned.SequenceEqual(record.Pending),"offline loss");
                if(next.Outcome==Ending.Pending)Expect(!record.Earned.Contains("middle-ambition"),"early rank");
                s=next;transitions++;
            }
            while(s.Outcome==Ending.Pending)
            {
                if(s.Signed){Apply(Office.Advance(book,s,new StartShift(s.Day+1)).State);continue;}
                if(s.Local==0 && rng.Next(4)!=0)Apply(Office.PickUp(s).State);
                if(!s.Legacy&&s.Cases==(s.Day==1?4:2)&&s.Commend.Length<s.Day)
                    Apply(Office.Award(s,rng.Next(3)).State);
                var card=book.cards[s.Position];
                var options=Enumerable.Range(0,card.options.Length)
                    .Where(j=>card.options[j].rank<=s.Grade&&card.options[j].cost<=s.Credits).ToArray();
                var result=Office.File(book,s,new FileDecision(card.id,options[rng.Next(options.Length)]));
                Expect(result.Accepted,"stamp");
                Apply(result.State);
            }
            Expect(record.Earned.Where(id=>!Achievements.OnTheDay(id)).ToHashSet().SetEquals(Citations.Earned(book,s)),"original honours");
            foreach(var id in record.Earned)counts[id]++;
            outcomes.TryAdd(s.Outcome,s);
        }
        Expect(outcomes.Count==4,"endings");
        var shared=new AchievementRecord();
        foreach(var slot in outcomes.Values)
        {
            Achievements.Check(null,slot,book,shared);
            shared=AchievementRecord.Decode(shared.Encode());
            Expect(Achievements.Check(null,slot,book,shared).Length==0,"slot replay");
        }
        Expect(shared.Earned.Contains("four-endings"),"ending mask");
        var shelf=new Mock();
        void Pump(bool expected)
        {
            shared.Pump(shelf);
            bool sent=false;
            Expect(SpinWait.SpinUntil(()=>{sent=shared.Pump(shelf);return !shared.Sending;},5000),"timeout");
            Expect(sent==expected,"send");
        }
        Pump(false);shelf.Ready=true;shelf.Fail=true;Pump(false);
        shared=AchievementRecord.Decode(shared.Encode());
        shelf.Fail=false;Pump(true);
        Expect(shared.Pending.Length==0&&shelf.Seen.SetEquals(shared.Earned),"outbox");
        var notices=new AchievementNotices();
        notices.Add(new[]{"one","two"});notices.Add(new[]{"three"});
        Expect(notices.Tick(4,true,false,false)==null&&notices.Tick(4,false,true,false)==null&&notices.Tick(4,false,false,true)==null,"busy");
        Expect(notices.Tick(3,false,false,false).Length==2&&notices.Tick(.5f,false,false,false).Length==2&&notices.Tick(.1f,false,false,false)[0]=="three","notice");
        Expect(notices.Tick(1,false,false,false,true,true)==null,"steam");
        var dir=Directory.CreateTempSubdirectory("D110");
        try{
            string file=Path.Combine(dir.FullName,"citations.json");
            File.WriteAllText(file,"{\"version\":1,\"earned\":[\"queue-theory\",\"future\"]}");
            Expect(CitationStore.Save(file,new[]{"three-keys"}),"migrate");
            Expect(AchievementRecord.Load(file).Earned.Length==3,"unknown dropped");
            File.WriteAllText(file,"[");
            Expect(AchievementRecord.Load(file).Earned.Length==0&&File.ReadAllText(dir.GetFiles("*.damaged-*").Single().FullName)=="[","quarantine");
        }finally{dir.Delete(true);}
        Console.WriteLine($"D110 500 campaigns, {transitions} round trips, four endings, lifetime, outbox, notices, v1 and damage passed");
        Console.WriteLine("D110 counts "+string.Join(",",counts.Values));
    }
}
