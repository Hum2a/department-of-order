using Veyr;

static class CastLifePlacementChecks
{
    static void Require(bool ok,string label){if(!ok)throw new Exception("D65 "+label);}
    public static void Run(Book book)
    {
        var all=CastLifePlaces.All; var moments=CastLifePlan.All;
        Require(all.Count==18 && moments.Count==18,"eighteen authored moments");
        Require(all.Select(p=>p.Moment).Distinct().Count()==18,"unique moment ids");
        Require(all.GroupBy(p=>p.Person).Count()==9 && all.GroupBy(p=>p.Person).All(g=>g.Count()==2&&g.Select(p=>p.Day).Distinct().Count()==2),"two different days for each of nine");
        Require(!all.GroupBy(p=>(p.Day,p.Person)).Any(g=>g.Count()>1),"one physical site per person/day");
        int samples=0;
        foreach(var p in all)
        {
            var m=CastLifePlan.Find(p.Moment);
            Require(m!=null&&p.Person.Split(' ').Last()==m.Actor&&m.Duration>=4&&m.Duration<=10,p.Moment+" identity and timing");
            Require(book.cards.Any(c=>c.id==p.Story&&c.Day==p.Day),p.Moment+" topic");
            Require(CastLifePlaces.For(p.Day,p.Area).Any(x=>x.Moment==p.Moment)&&!CastLifePlaces.For(p.Day,p.Area,true).Any(),p.Moment+" scene gate");
            if(CastLifePlaces.IsStreet(p.Area))
            {
                Require(book.At(p.Day).area==p.Area,p.Moment+" ward");
                Require(Math.Abs(p.X)-p.Radius>=1.72f,p.Moment+" walking lane");
                Require(p.Z-p.Radius>=-16.7f&&p.Z+p.Radius<=7.6f,p.Moment+" street bounds");
                if(p.Kind==CastLifePlaces.Anchor.DailyVisitor)
                    Require(book.At(p.Day).visitor==p.Person&&p.X==(p.Day==10?-3.44f:-3.54f)&&p.Z==-4.68f,p.Moment+" reuse visitor");
                foreach(int s in new[]{-1,1})
                {
                    foreach(float z in new[]{-11,-3,4})
                        Require(Distance(p.X,p.Z,s*5.2f,z)>p.Radius+.125f,p.Moment+" lamppost");
                    if(p.Area!=6) Require(Distance(p.X,p.Z,s*4.8f,Math.Clamp(p.Z,s>0?-5.29f:-4,1.61f))>p.Radius+.45f,p.Moment+" moving crowd");
                    if(p.Area==1) Require(Distance(p.X,p.Z,s*7,Math.Clamp(p.Z,-14.2f,-4.2f))>p.Radius+.45f,p.Moment+" archive walker");
                }
                Require(Distance(p.X,p.Z,1.82f,Math.Clamp(p.Z,-5.18f,-2.82f))>p.Radius+.45f,p.Moment+" reader");
                void Reserve(float x,float z,float halfX,float halfZ,string label)
                {
                    Require(Distance(p.X,p.Z,Math.Clamp(p.X,x-halfX,x+halfX),Math.Clamp(p.Z,z-halfZ,z+halfZ))>=p.Radius,p.Moment+" "+label);
                }
                Reserve(0,8.22f,.55f,.55f,"entrance");
                Reserve(-3.28f,p.Area==1?.1f:0,1.38f,1.25f,"district fixture");
                Reserve(3.41f,-1.6f,1.14f,.36f,"bulletin");
                Reserve(3.35f,-8.63f,1,.18f,"decree");
                foreach(int sign in new[]{-1,1})Reserve(sign*7,1.82f,1,.37f,"bench");
                foreach(int sign in new[]{-1,1})Reserve(sign*5.2f,-7,.125f,.125f,"tram lamp");
                if(p.Area==1)Reserve(0,-7,4.62f,1.275f,"optional tram");
                // Permanent improvements accumulate on subsequent visits in the same ward.
                if(p.Area==1)Reserve(-3.3f,-8.9f,1.25f,.35f,"umbrella bar");
                if(p.Area==5&&p.Day>=2)Reserve(-3.3f,-8.9f,.7f,.45f,"doorbell");
                if(p.Area==6&&p.Day>=3)Reserve(-3.3f,-8.9f,.85f,.25f,"pace notice");
                if(p.Area==5&&p.Day>=4)Reserve(3.3f,-5.2f,.9f,.55f,"soup counter");
                if(p.Area==1&&p.Day>=5)Reserve(-3.1f,3.9f,.65f,1.7f,"double queue");
                if(p.Area==6&&p.Day>=6)Reserve(3.3f,-5.2f,.9f,.65f,"permit kiosk");
                if(p.Area==6&&p.Day>=8)Reserve(3.4f,4.1f,.85f,1.65f,"reserved space");
                if(p.Area==1&&p.Day>=9)Reserve(3.4f,3.9f,1.1f,1.1f,"Sunday notice");
                if(p.Area==1&&p.Day>=10)Reserve(3.3f,-5.2f,1.1f,1.1f,"birthday cake");
            }
            foreach(var other in all.Where(o=>o.Day==p.Day&&o.Area==p.Area&&o.Moment!=p.Moment))
                Require(Distance(p.X,p.Z,other.X,other.Z)>=p.Radius+other.Radius,p.Moment+" intersects "+other.Moment);
            for(int i=0;i<=240;i++)
            {
                var pose=m.PoseAt(m.Duration*i/240,false);
                foreach(var v in new[]{pose.Body,pose.Head,pose.ArmL,pose.ArmR,pose.ElbowL,pose.ElbowR,pose.PropTurn})
                    Require(float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z),p.Moment+" finite pose");
                var calm=m.PoseAt(m.Duration*i/240,true);
                Require(calm.Body.Equals(m.PoseAt(0,true).Body)&&calm.ArmL.Equals(m.PoseAt(0,true).ArmL)&&calm.Mood==m.PoseAt(0,true).Mood,p.Moment+" reduced-motion still");
                samples++;
            }
            Require(m.PoseAt(0,false).Equals(m.PoseAt(m.Duration,false)),p.Moment+" loop closure");
            Require(m.PoseAt(m.Duration*.45f+.05f,false).Equals(m.PoseAt(m.Duration*.45f+.30f,false)),p.Moment+" held contact pose");
            Require(m.Pieces.Count>0&&m.Pieces.Count<=CastLifePlan.MaxParts,p.Moment+" prop budget");
        }
        Require(all.Count(p=>p.Kind==CastLifePlaces.Anchor.DailyVisitor)==10&&all.Count(CastLifePlaces.NeedsSpawn)==4,"ten reused visits and four extras");
        Console.WriteLine($"PASS D65 {all.Count} unique placements, {samples} finite timing/reduced-motion samples, lane and static route reservations, no per-day duplicate");
    }
    static float Distance(float x,float z,float a,float b)=>MathF.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
}
