using System;

namespace Veyr
{
    // Pure authored pattern cards. Units in millimetres; all cuts face +Z.
    public static class CastCrowdPlan
    {
        public enum Hair { Crop, Bun, Scarf, Bare, Long, Bob, Cap }
        public enum Garment { ShortCoat, LongCoat, Dress, Skirt, Rolled, Vest }
        public sealed class Cut
        {
            public readonly string Name;
            public readonly int Id,Family,Age,Skin,HairInk,Cloth,Trim,Pants,HeadY,HeadW,Shoulder,Waist,HipW,Hip,Arm,Forearm,Hem;
            public readonly Hair HairStyle;
            public readonly Garment Clothes;
            public readonly int Posture;
            public readonly float Stride;
            public int Bone=>(Hip-69)/2;
            public Cut(string name,int id,int age,int skin,int hairInk,int cloth,int trim,int pants,
                Hair hair,Garment garment,int headY,int headW,int shoulder,int waist,int hipW,int hip,
                int arm,int forearm,int hem,int posture,float stride)
            {Name=name;Id=id;Family=id/4;Age=age;Skin=skin;HairInk=hairInk;Cloth=cloth;Trim=trim;Pants=pants;
                HairStyle=hair;Clothes=garment;HeadY=headY;HeadW=headW;Shoulder=shoulder;Waist=waist;HipW=hipW;
                Hip=hip;Arm=arm;Forearm=forearm;Hem=hem;Posture=posture;Stride=stride;}
        }
        static readonly Cut[] cards={
            // Low umbrella: old short scarf/dress, tall lean long coat, square rolled
            // sleeves, a wide skirt. Similar burdens, different people.
            new("Rain scarf",0,64,8,15,4,22,29,Hair.Scarf,Garment.Dress,1390,121,218,208,244,682,246,218,330,2,.40f),
            new("Rain long coat",1,37,12,16,29,20,18,Hair.Long,Garment.LongCoat,1670,104,185,143,162,919,295,259,399,2,.51f),
            new("Rain rolled sleeves",2,42,28,16,17,4,0,Hair.Crop,Garment.Rolled,1450,131,271,241,244,730,254,221,680,2,.45f),
            new("Rain bun",3,29,8,0,24,21,18,Hair.Bun,Garment.Skirt,1558,110,187,137,261,799,276,236,475,2,.47f),
            // Rechecking a valid permit: four distinct silhouettes and ages.
            new("Permit retiree",4,69,12,15,29,27,18,Hair.Bare,Garment.LongCoat,1590,104,164,152,177,867,285,248,396,1,.44f),
            new("Permit bob",5,46,8,16,5,22,29,Hair.Bob,Garment.Rolled,1470,134,263,226,230,717,265,231,645,1,.43f),
            new("Permit short coat",6,24,28,16,19,21,0,Hair.Cap,Garment.Skirt,1425,113,181,136,264,691,243,217,471,1,.43f),
            new("Permit wrap",7,52,8,16,4,23,29,Hair.Scarf,Garment.LongCoat,1655,122,269,251,286,896,286,249,293,1,.50f),
            // Half-open yawn form: first person slim bun, square vest, wide wrap,
            // and a different long-haired rolled-sleeve cut.
            new("Form bun",8,31,12,0,19,29,22,Hair.Bun,Garment.Dress,1678,103,164,133,208,906,300,252,354,3,.49f),
            new("Form vest",9,53,28,16,17,21,18,Hair.Bare,Garment.Vest,1491,140,281,249,248,750,266,235,714,3,.45f),
            new("Form elder",10,72,12,15,24,27,29,Hair.Long,Garment.Dress,1368,125,199,216,278,673,242,208,230,3,.38f),
            new("Form braid",11,34,8,16,5,23,18,Hair.Long,Garment.ShortCoat,1540,112,194,159,187,817,277,240,711,3,.46f)
        };
        public const int Count=12;
        public static Cut Of(int id)=>id>=0&&id<Count?cards[id]:throw new ArgumentOutOfRangeException(nameof(id));
        public static string FamilyName(int family)=>family switch{0=>"Porter",1=>"Conductor",2=>"Reader",_=>throw new ArgumentOutOfRangeException(nameof(family))};

        public static uint Hash(int seed,int family)
        {
            unchecked {
                uint h=(uint)seed^(uint)(family*unchecked((int)0x9e3779b9u));
                h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;return h^(h>>16);
            }
        }
        // Four-person seeded permutation without replacement. Consecutive
        // stable ordinals differ, even across the boundary of each repeat.
        public static int Choose(int seed,int family,int ordinal)
        {
            if(family<0||family>2||ordinal<0)throw new ArgumentOutOfRangeException();
            uint h=Hash(seed,family);
            uint stride=((h>>2)&1)*2+1;
            return family*4+(int)(((h&3)+unchecked((uint)ordinal)*stride)&3);
        }

        public readonly struct Leg
        {
            public readonly float HipY,Thigh,Knee,Boot,Z,Y;
            public Leg(float hip,float thigh,float knee,float boot,float z,float y)
            {HipY=hip;Thigh=thigh;Knee=knee;Boot=boot;Z=z;Y=y;}
        }
        static float Clamp(float x)=>Math.Clamp(x,0,1);
        static float Smooth(float t){t=Clamp(t);return t*t*(3-2*t);}
        // Pure two-bone IK: full stride stance moves back exactly the world
        // distance travelled. Hip height has room for the entire horizontal arc.
        public static Leg Step(Cut cut,float cycle,float weight)
        {
            weight=Clamp(weight);
            float u=cycle-MathF.Floor(cycle);bool swing=u>=.5f;
            float t=swing?(u-.5f)*2:u*2;
            float arc=swing?MathF.Sin(t*MathF.PI)*weight:0;
            float z=(swing?Smooth(t)-.5f:.5f-t)*cut.Stride*weight;
            float bone=cut.Bone*.001f,maxReach=2*bone-.001f;
            float stand=Math.Min(cut.Hip*.001f-.079f,maxReach);
            float walk=MathF.Sqrt(Math.Max(.01f,maxReach*maxReach-cut.Stride*cut.Stride*.25f));
            float drop=stand+(walk-stand)*weight;
            float y=drop-.108f*arc;
            float tilt=-MathF.Atan2(z,y)*180/MathF.PI;
            float bend=MathF.Acos(Clamp(MathF.Sqrt(z*z+y*y)/(2*bone)))*180/MathF.PI;
            return new Leg(drop+.079f,tilt-bend,2*bend,-tilt-bend+arc*8,z,.079f+.108f*arc);
        }
    }
}
