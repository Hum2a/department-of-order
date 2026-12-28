using Veyr;

static class CrowdChecks
{
    static void Require(bool ok,string why){if(!ok)throw new Exception("D64 crowd: "+why);}
    public static void Run()
    {
        int checks=0;
        var seeds=Enumerable.Range(-512,1025).Append(int.MinValue).Append(int.MaxValue);
        foreach(int seed in seeds){
            var all=new HashSet<int>();
            for(int family=0;family<3;family++){
                var cycle=new HashSet<int>();int prior=-1;
                for(int slot=0;slot<48;slot++){
                    int id=CastCrowdPlan.Choose(seed,family,slot);
                    Require(id==CastCrowdPlan.Choose(seed,family,slot),"revisit changed");
                    Require(id/4==family&&id!=prior,"adjacent family cuts match");
                    if(slot<4){cycle.Add(id);all.Add(id);}
                    Require(id==CastCrowdPlan.Choose(seed,family,slot+4),"cycle changed");
                    prior=id;checks++;
                }
                Require(cycle.Count==4,"not four distinct cuts per family");
            }
            Require(all.Count==12,"not twelve unique cuts in the first cycle");
        }
        var profiles=Enumerable.Range(0,CastCrowdPlan.Count).Select(CastCrowdPlan.Of).ToArray();
        Require(profiles.Select(p=>(p.HeadY,p.HeadW,p.Shoulder,p.Hem,p.HairStyle,p.Clothes)).Distinct().Count()==12,"identical silhouette cards");
        Require(profiles.Select(p=>p.HairStyle).Distinct().Count()>=7&&profiles.Select(p=>p.Clothes).Distinct().Count()>=6,"too few hair or clothing cuts");
        Require(profiles.Max(p=>p.Age)-profiles.Min(p=>p.Age)>40&&profiles.Max(p=>p.HeadY)-profiles.Min(p=>p.HeadY)>250,"too little age/height variety");

        double worst=0,reachError=0;int poses=0;
        foreach(var p in profiles){
            double bone=p.Bone*.001;
            (double x,double y) Ankle(CastCrowdPlan.Leg leg){
                double a=leg.Thigh*Math.PI/180,b=(leg.Thigh+leg.Knee)*Math.PI/180;
                return (-bone*Math.Sin(a)-bone*Math.Sin(b),leg.HipY-bone*Math.Cos(a)-bone*Math.Cos(b));
            }
            for(int side=0;side<2;side++){
                (double x,double y)? planted=null;
                for(int i=0;i<200;i++){
                    float phase=i/400f+(side==1?.5f:0);
                    var l=CastCrowdPlan.Step(p,phase+(side==1?.5f:0),1);
                    var a=Ankle(l);var world=(x:a.x+phase*2*p.Stride,y:a.y);
                    planted??=world;
                    double drift=Math.Sqrt(Math.Pow(world.x-planted.Value.x,2)+Math.Pow(world.y-planted.Value.y,2));
                    worst=Math.Max(worst,drift);poses++;
                }
            }
            for(int w=0;w<=10;w++)for(int phase=0;phase<=100;phase++){
                var l=CastCrowdPlan.Step(p,phase/100f,w/10f);var a=Ankle(l);
                reachError=Math.Max(reachError,Math.Sqrt(Math.Pow(a.x-l.Z,2)+Math.Pow(a.y-l.Y,2)));poses++;
            }
        }
        Require(worst<.001&&reachError<.001,"ankle target exceeded one millimetre");
        Console.WriteLine($"PASS D64: {checks:N0} seeded adjacent/revisit selections, {poses:N0} ankle poses, {worst*1000:F4}mm worst stance drift, {reachError*1000:F4}mm reach error.");
    }
}
