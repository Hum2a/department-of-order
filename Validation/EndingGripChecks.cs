using System.Numerics;
using Veyr;
using static Veyr.CastEndingPlan;
static class EndingGripChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("D67 grip "+why);}
    static Vector3 Vec(V p,bool left)=>new(left?-p.X:p.X,p.Y,p.Z);
    // Same orthogonal axes and 8-sided end rings as CastEndingInsert.SetGrip.
    // For a contact sphere, a positive separating distance from any individual
    // convex prism face is sufficient to prove nonintersection with that finger.
    static float Separation(CastEndingGrip.Part p,Vector3 contact,bool left)
    {
        var a=Vec(p.From,left);var b=Vec(p.To,left);var delta=b-a;float length=delta.Length();
        var axis=delta/length;var lateral=Vector3.Cross(Vector3.UnitY,axis);
        if(lateral.LengthSquared()<1e-10f)lateral=Vector3.UnitX;else lateral=Vector3.Normalize(lateral);
        var upper=Vector3.Normalize(Vector3.Cross(axis,lateral));var rel=contact-a;
        float along=Vector3.Dot(axis,rel),x=Vector3.Dot(lateral,rel),y=Vector3.Dot(upper,rel);
        float distance=Math.Max(-along,along-length),rx=p.Width*.5f,ry=p.Depth*.5f;
        for(int i=0;i<8;i++)
        {
            float phi=(i+1)*MathF.PI/4, nx=MathF.Cos(phi)/rx,ny=MathF.Sin(phi)/ry;
            float plane=(x*nx+y*ny-MathF.Cos(MathF.PI/8))/MathF.Sqrt(nx*nx+ny*ny);
            distance=Math.Max(distance,plane);
        }
        return distance;
    }
    public static void Run()
    {
        int pieces=0,points=0;float minimum=10;
        foreach(Hand hand in Enum.GetValues<Hand>())
        {
            var cut=CastEndingGrip.Get(hand);
            Need(cut.Fingers.Length>=11&&cut.Fingers.Length<=16,hand+" piece count");
            Need(cut.Clearance>0&&cut.Clearance<=.02f,hand+" contact width");
            foreach(var part in cut.Fingers)
            {
                float len=(Vec(part.To,false)-Vec(part.From,false)).Length();
                Need(float.IsFinite(len)&&len>.005&&part.Width>0&&part.Width<=.085f&&part.Depth>0&&part.Depth<=.05f,hand+" invalid part");
                foreach(var p in new[]{part.To,part.From})
                    Need(Math.Abs(p.X)<.11f&&Math.Abs(p.Y)<.065f&&p.Z>=0&&p.Z<.16f,hand+" exceeds local hand envelope");
                pieces++;
            }
            if(hand==Hand.Rest||hand==Hand.Open)continue; // neither carries an attached object
            foreach(bool left in new[]{false,true})
            {
                // Thin edge contact (keys, badge, paper and folded strip), or the
                // cross section of a handle in the curved hand. Whole objects
                // are separately staged, and must stay outside the hand envelope.
                var socket=Vec(cut.Contact,left);float radius=cut.Clearance*.5f;
                int n=hand is Hand.Key or Hand.Badge or Hand.Form or Hand.Strip?8:0;
                for(int i=0;i<=n;i++)
                {
                    var p=socket+Vector3.UnitZ*(i*.005f);
                    foreach(var finger in cut.Fingers)
                    {
                        float separation=Separation(finger,p,left);
                        minimum=Math.Min(minimum,separation-radius);
                        Need(separation+1e-6f>=radius,$"{hand} {(left?"L":"R")} contact enters prism: {separation:0.000000} < {radius:0.000000}");
                        points++;
                    }
                }
            }
        }
        Console.WriteLine($"PASS D67 grips: {pieces} original hand pieces, {points} mirrored octagonal-prism contact checks, minimum separate gap {minimum*1000:0.00} mm; holds use edge socket, never prop centre");
    }
}
