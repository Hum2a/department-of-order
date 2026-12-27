using Veyr;
using static Veyr.CastEndingPlan;
static class EndingActChecks
{
    static void Need(bool ok,string message){if(!ok)throw new Exception("D67 "+message);}
    static bool Close(float a,float b)=>Math.Abs(a-b)<.0001f;
    static bool Same(V a,V b)=>Close(a.X,b.X)&&Close(a.Y,b.Y)&&Close(a.Z,b.Z);
    static bool Same(Pose a,Pose b)=>Same(a.Body,b.Body)&&Same(a.Head,b.Head)&&Same(a.ArmL,b.ArmL)&&Same(a.ArmR,b.ArmR)&&Same(a.ElbowL,b.ElbowL)&&Same(a.ElbowR,b.ElbowR)&&Close(a.EyeX,b.EyeX)&&Close(a.EyeY,b.EyeY)&&a.Mood==b.Mood&&a.Left==b.Left&&a.Right==b.Right&&Close(a.Talk,b.Talk);
    static string Speaker(Actor actor)=>actor switch{Actor.Malk=>"Oren Malk",Actor.Vale=>"Irena Vale",Actor.Sable=>"Director Sable",Actor.Nima=>"Nima Voss",_=>"New clerk"};
    public static void Run()
    {
        var book=Shots.Load(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Shots.json"));
        int people=0,inserts=0,keys=0,frames=0,leads=0,holds=0,spoken=0;
        Need(CastEndingPlan.All.Count==38,"38 named shot/insert tracks");
        Need(CastEndingPlan.All.Select(x=>(x.Ending,x.Shot,x.Person)).Distinct().Count()==CastEndingPlan.All.Count,"duplicate actor track");
        foreach(var e in book.endings)foreach(var shot in e.shots)
        {
            var visible=shot.things.Where(x=>x.type=="person"&&Enum.TryParse<Actor>(x.cast,out _)).Select(x=>Enum.Parse<Actor>(x.cast)).Distinct().ToArray();
            foreach(var actor in visible)
            {
                var tr=Find(e.id,shot.order,actor);
                Need(tr!=null&&!tr.HandsOnly,$"{e.id}/{shot.order}/{actor} missing standing actor");
                people++;
            }
            foreach(var tr in CastEndingPlan.All.Where(x=>x.Ending==e.id&&x.Shot==shot.order))
            {
                string name=$"{e.id}/{shot.order}/{tr.Person}";
                Need(visible.Contains(tr.Person)||tr.HandsOnly,name+" doesn't exist in the shot");
                if(tr.HandsOnly){Need(visible.Length==0,name+" insert actor visible");inserts++;}
                Need(Close(tr.Start,shot.start)&&Close(tr.End,shot.end)&&Close(tr.Still,shot.calmAt),name+" timeline drift");
                Need(tr.Keys.Count>=2&&Close(tr.Keys[0].Time,tr.Start)&&Close(tr.Keys[^1].Time,tr.End),name+" track doesn't cover shot");
                Need(!TryPose(e.id,shot.order,tr.Person,tr.Start-.01f,false,out _)&&!TryPose(e.id,shot.order,tr.Person,tr.End+.01f,false,out _),name+" leaks outside shot");
                Need(!TryPose(e.id,shot.order,tr.Person,float.NaN,false,out _),name+" non-finite time");
                for(int i=0;i<tr.Keys.Count;i++)
                {
                    var k=tr.Keys[i];keys++;
                    if(i==0)continue;
                    var a=tr.Keys[i-1];var b=k;
                    Need(b.Time>a.Time,name+" keys out of order");
                    float span=Math.Min(.85f,b.Time-a.Time),begin=b.Time-span;
                    var first=tr.At(begin+span*.1f,false);var second=tr.At(begin+span*.25f,false);
                    if(!Close(a.Pose.EyeX,b.Pose.EyeX)||!Close(a.Pose.EyeY,b.Pose.EyeY))
                    {
                        Need(!Close(first.EyeX,a.Pose.EyeX)||!Close(first.EyeY,a.Pose.EyeY),name+" eyes don't lead");
                        Need(Same(first.Head,a.Pose.Head)&&Same(first.Body,a.Pose.Body),name+" head or body moved before eyes");
                        leads++;
                    }
                    if(!Same(a.Pose.Head,b.Pose.Head))
                        Need(!Same(second.Head,a.Pose.Head)&&Same(second.Body,a.Pose.Body),name+" head doesn't lead body");
                    if(b.Time-a.Time>1.05f)
                    {
                        var held=tr.At(a.Time+.1f,false);
                        Need(Same(a.Pose.Body,held.Body)&&Same(a.Pose.ArmL,held.ArmL)&&Same(a.Pose.ArmR,held.ArmR)&&Close(a.Pose.EyeX,held.EyeX),name+" pause isn't held");
                        holds++;
                    }
                    var contact=tr.At(b.Time,false);
                    Need(contact.Left==b.Pose.Left&&contact.Right==b.Pose.Right,name+" grip misses contact key");
                }
                var still=tr.At(tr.Still,true);
                Need(Same(still,tr.At(tr.Still,false).Speaking(0)),name+" reduced version isn't selected shot still");
                int n=(int)Math.Ceiling((tr.End-tr.Start)*60);
                for(int i=0;i<=n;i++)
                {
                    float t=i==n?tr.End:tr.Start+(tr.End-tr.Start)*i/n;
                    Need(TryPose(e.id,shot.order,tr.Person,t,false,out var p),name+" failed sample");
                    foreach(var v in new[]{p.Body,p.Head,p.ArmL,p.ArmR,p.ElbowL,p.ElbowR})
                        Need(float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z)&&Math.Abs(v.X)<=130&&Math.Abs(v.Y)<=90&&Math.Abs(v.Z)<=90,name+" unbounded local pose");
                    Need(p.EyeX>=-1&&p.EyeX<=1&&p.EyeY>=-1&&p.EyeY<=1&&p.Talk>=0&&p.Talk<=.65f,name+" face range");
                    Need(Same(still,tr.At(t,true)),name+" reduced motion moves");
                    if(p.Talk>.001f){Need(e.lines.Any(l=>l.speaker==Speaker(tr.Person)&&t>=l.start&&t<=l.end),name+" speaks outside exact approved line");spoken++;}
                    if(e.id=="Betrayal"&&!tr.HandsOnly)
                        Need(Math.Abs(p.EyeX)>=.2f||Math.Abs(p.EyeY)>=.3f,name+" eyes return to viewer");
                    frames++;
                }
            }
        }
        Need(people+inserts==CastEndingPlan.All.Count,"orphan track");
        Need(!TryPose("Ascension",1,Actor.Malk,1,false,out _),"excluded Ascension");
        Need(Find("Consolidation",7,Actor.Sable).At(53.5f,false).Mood==Face.Delighted&&Find("Consolidation",7,Actor.Malk).At(53.5f,false).Mood==Face.Delighted&&Find("Consolidation",7,Actor.Vale).At(53.5f,false).Mood==Face.Delighted,"last three smiles fade too soon");
        Need(Find("Betrayal",2,Actor.Sable).At(10.35f,false).Right==Hand.Strip,"blind catch at approved ping");
        Need(Find("Betrayal",5,Actor.Malk).At(36.59f,false).Right==Hand.Open&&Find("Betrayal",5,Actor.Malk).At(36.6f,false).Right==Hand.Badge,"badge auto handover");
        var clerk=Find("Betrayal",4,Actor.NewClerk);
        Need(clerk.At(25.79f,false).Right==Hand.Open&&clerk.At(25.8f,false).Right==Hand.Badge&&clerk.At(27f,false).Right==Hand.Open,"D90 new clerk real badge contact and release");
        Need(clerk.At(26f,true).Right==Hand.Badge&&Find("Betrayal",7,Actor.NewClerk).At(50.6f,true).Mood==Face.Neutral,"D90 reduced-motion keen clerk and back hold");
        Need(Find("Collapse",7,Actor.Nima).At(56.1f,true).Mood==Face.Alarmed||Find("Collapse",7,Actor.Nima).At(56.1f,true).Mood==Face.Delighted,"calm flare expression");
        int tired=0,kind=0,bright=0;
        foreach(var tr in All.Where(t=>t.Ending=="Collapse"&&t.Person==Actor.Nima))
        for(int i=0;i<=Math.Ceiling((tr.End-tr.Start)*60);i++){
            float time=Math.Min(tr.End,tr.Start+i/60f);var p=tr.At(time,false);
            Need(p.Mood!=Face.Smug,"D91 Nima still smug in Collapse");
            if(p.Mood==Face.Delighted){Need(tr.Shot==7&&time>=56f,"D91 grin before the flare");bright++;}
            if(p.Mood==Face.WornSmile){Need(tr.Shot==6&&p.EyeY<=-.32f,"D91 cup smile lost lowered gaze");kind++;}
            if(tr.Shot==1||tr.Shot==3){Need(p.Mood==Face.Exhausted||p.Mood==Face.Sulking,"D91 busy grief reads as happiness");tired++;}
        }
        Need(kind>60&&bright>0&&tired>900,"D91 emotional arc missing");
        Need(Find("Collapse",6,Actor.Nima).At(42.4f,true).Mood==Face.WornSmile,"D91 calm cup loses kindness");
        Console.WriteLine($"PASS D91 Collapse expressions: {tired} tired/guilty, {kind} worn kindness, {bright} post-flare grin samples");
        Console.WriteLine($"PASS D67 acting: {people} visible roles, {inserts} insert tracks, {keys} keys, {frames} sampled poses, {leads} eye leads, {holds} protected pauses, {spoken} approved speech samples; reduced stills and shot limits");
    }
}
