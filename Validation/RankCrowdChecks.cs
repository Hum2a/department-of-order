using Veyr;
static class RankCrowdChecks
{
    static void Check(bool ok,string reason){if(!ok)throw new Exception("D66 "+reason);}
    public static void Run()
    {
        int choices=0,moods=0,visits=0,steps=0,offsets=0,poses=0;
        foreach(int rank in new[]{0,1,2})foreach(bool configured in new[]{false,true})foreach(bool dissenter in new[]{false,true})
            Check(CastRankPlan.GiveWayDistance(rank,configured,dissenter)==(configured&&rank==2&&!dissenter?2.45f:1.75f),"only Director gets earlier planted give-way");
        var seen=new HashSet<CastRankPlan.Reaction>();
        for(int h=0;h<=100;h+=5)for(int t=0;t<=100;t+=5)for(int s=0;s<=100;s+=5)
        {
            var m=CastRankPlan.MoodOf(h,t,s);moods++;
            Check((m==CastRankPlan.Mood.Afraid)==(h>=65||s<36),"fear at existing service/heat threshold");
            Check(m!=CastRankPlan.Mood.Content||t>=42&&h<50&&s>=50,"content needs trust/services and calm");
        }
        foreach(int h in new[]{0,49,50,64,65,100})
        foreach(int t in new[]{0,41,42,100})
        foreach(int s in new[]{0,35,36,49,50,100})
        {
            var m=CastRankPlan.MoodOf(h,t,s);
            foreach(int rank in new[]{0,1,2})foreach(int variant in Enumerable.Range(0,12))foreach(bool dissent in new[]{false,true})
            {
                var action=CastRankPlan.Choose(rank,m,variant/4,variant,dissent);choices++;seen.Add(action);
                Check(action==CastRankPlan.Choose(rank,m,variant/4,variant,dissent),"deterministic rank/mood");
                if(dissent)Check(action==(rank==0?CastRankPlan.Reaction.Impatient:CastRankPlan.Reaction.Refuse),"one dissenting citizen never applauds");
                else if(rank==0)Check(action==CastRankPlan.Reaction.Ignore||action==CastRankPlan.Reaction.Impatient,"clerk not recognised");
                else if(rank==1)Check(action is CastRankPlan.Reaction.Straighten or CastRankPlan.Reaction.Hide or CastRankPlan.Reaction.Withdraw or CastRankPlan.Reaction.PresentPermit,"commissioner distinct");
                else if(m==CastRankPlan.Mood.Afraid)Check(action!=CastRankPlan.Reaction.Applaud,"frightened silence");
            }
        }
        Check(seen.Count==Enum.GetValues<CastRankPlan.Reaction>().Length,"every reaction reachable");
        foreach(int rank in new[]{0,1,2})foreach(var mood in Enum.GetValues<CastRankPlan.Mood>())
        foreach(int variant in Enumerable.Range(0,12))foreach(bool dissent in new[]{false,true})
        foreach(float face in new[]{-42f,0,42})foreach(float walk in new[]{0f,1})
        foreach(float amount in new[]{0f,.5f,1})foreach(bool calm in new[]{false,true})
        {
            var action=CastRankPlan.Choose(rank,mood,variant/4,variant,dissent);
            var cut=CastCrowdPlan.Of(variant);
            var pose=CastRankPose.Build(cut,face,walk,1,1,.5f,.5f,true,rank,mood,action,amount,.6f,calm,dissent);
            foreach(var a in new[]{pose.Body,pose.Head,pose.ArmL,pose.ArmR,pose.ElbowL,pose.ElbowR})
                Check(float.IsFinite(a.X)&&float.IsFinite(a.Y)&&float.IsFinite(a.Z),"finite source pose");
            Check(pose.Eyes>=.04f&&pose.Eyes<=1,"eyes remain visible");
            if(cut.Family==0)Check(pose.ArmR.X==0&&pose.ArmR.Z==0&&pose.ElbowR.X==-90,"umbrella hand stays on fused canopy");
            if(calm&&amount>0)
            {
                var held=CastRankPose.Build(cut,face,walk,1,1,.5f,.5f,true,rank,mood,action,amount,1.7f,calm,dissent);
                Check(pose.Equals(held),"reduced motion independent of reaction time");
            }
            poses++;
        }
        for(int seed=-64;seed<64;seed++)foreach(int ward in new[]{1,5,6})for(int count=0;count<=24;count++)
        {
            int id=CastRankPlan.Dissenter(seed,ward,count);visits++;
            Check(id==CastRankPlan.Dissenter(seed,ward,count),"stable dissenter");
            Check(count==0?id==-1:id>=0&&id<count,"exactly one of actual active residents");
        }
        foreach(int rank in new[]{0,1,2})foreach(var mood in Enum.GetValues<CastRankPlan.Mood>())foreach(bool d in new[]{false,true})
        foreach(float x in new[]{-7,-4.98f,-2.17f,-1.82f,0,1.82f,2.17f,4.98f,7})
        foreach(float certified in new[]{0,.05f,.25f,.45f,1,-1,float.NaN})
        {
            float shift=CastRankPlan.RouteOffset(x,certified,rank,mood,d);offsets++;
            Check(float.IsFinite(shift)&&Math.Abs(shift)<=.45f&&Math.Abs(x+shift)>=Math.Abs(x),"never step into lane");
            if(certified<=0||!float.IsFinite(certified)||rank!=2||d||Math.Abs(x)<2.17f)Check(shift==0,"uncertified/no rank offset");
            else Check(Math.Abs(shift)<=certified,"certified envelope only");
        }
        foreach(float dt in new[]{1f/30,1f/60,1f/144,.19f})
        {
            var e=new CastRankPlan.Encounter();
            // No trigger too far, looking away or disabled.
            Check(!e.Update(dt,3.1f,true,true)&&!e.Update(dt,2,false,true)&&e.Count==0,"entry gate");
            Check(e.Update(dt,2,true,true)&&e.Count==1,"first approach");
            float elapsed=0;
            while(elapsed<60){bool active=e.Update(dt,2,true,true);Check(float.IsFinite(e.Weight)&&e.Weight>=0&&e.Weight<=1,"finite weight");if(elapsed>2.6f)Check(!active,"no re-loop when camping");elapsed+=dt;steps++;}
            Check(e.Count==1,"one gesture while camping");
            e.Update(dt,4.6f,true,true);
            Check(e.Update(dt,2,true,true)&&e.Count==2,"re-entry after cooldown");
            e.Update(dt,4.6f,true,true);
            elapsed=0;
            while(elapsed<60){Check(!e.Update(dt,1,true,true),"visit max");elapsed+=dt;steps++;}
            Check(e.Count==2,"two max");
            e.Reset();Check(e.Update(dt,1,true,true),"reset new ward visit");
            e.Update(dt,4.6f,true,true);Check(!e.Update(dt,1,true,true),"cooldown immediate re-entry");
            elapsed=0;while(elapsed<30){Check(!e.Update(dt,1,true,true),"cooldown crossing cannot queue a delayed gesture");elapsed+=dt;steps++;}
            Check(e.Count==1,"cooldown refused approach");
            Check(!e.Update(dt,1,true,false),"disabled abort");
            int before=e.Count;e.Update(float.NaN,1,true,true);e.Update(-1,1,true,true);Check(e.Count==before,"invalid time inert");
        }
        Console.WriteLine($"PASS D66 rank: {moods} saved mood tuples; {choices} rank/cut decisions, {visits} ward/seed populations; {offsets} certified route envelopes; {poses} source pose samples; {steps} encounter time steps, at most two gestures per visit");
    }
}
