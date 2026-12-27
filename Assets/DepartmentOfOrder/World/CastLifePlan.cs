using System;
using System.Collections.Generic;

namespace Veyr
{
    // D65 wordless street/counter vignettes. Pure timing, cut-paper prop layouts and rotation scores.
    // Values are local Euler degrees and millimetres. The live rig and software study use the same score.
    public static class CastLifePlan
    {
        public enum Face { Neutral, Smug, Delighted, Alarmed, Sulking, Suspicious, Exhausted }
        public enum Anchor { Left, Right, Coat, Floor }
        public readonly struct V
        {
            public readonly float X,Y,Z;
            public V(float x,float y,float z){X=x;Y=y;Z=z;}
            public static V Mix(V a,V b,float t)=>new(a.X+(b.X-a.X)*t,a.Y+(b.Y-a.Y)*t,a.Z+(b.Z-a.Z)*t);
        }
        public readonly struct Pose
        {
            public readonly V Body,Head,ArmL,ArmR,ElbowL,ElbowR,PropTurn;
            public readonly Face Mood;
            public Pose(V body,V head,V armL,V armR,V elbowL,V elbowR,V prop,Face mood)
            {Body=body;Head=head;ArmL=armL;ArmR=armR;ElbowL=elbowL;ElbowR=elbowR;PropTurn=prop;Mood=mood;}
            internal static Pose Mix(Pose a,Pose b,float t)=>new(V.Mix(a.Body,b.Body,t),V.Mix(a.Head,b.Head,t),
                V.Mix(a.ArmL,b.ArmL,t),V.Mix(a.ArmR,b.ArmR,t),V.Mix(a.ElbowL,b.ElbowL,t),V.Mix(a.ElbowR,b.ElbowR,t),
                V.Mix(a.PropTurn,b.PropTurn,t),t<.5f?a.Mood:b.Mood);
        }
        public readonly struct Piece
        {
            public readonly V At,Size,Turn;
            public readonly int Finish;
            public Piece(V at,V size,V turn,int finish){At=at;Size=size;Turn=turn;Finish=finish;}
        }
        public sealed class Moment
        {
            public readonly string Key,Actor,Prop;
            public readonly float Duration;
            public readonly Anchor HeldBy;
            public readonly IReadOnlyList<Piece> Pieces;
            readonly Pose[] poses;
            internal Moment(string actor,string key,float duration,string prop,Anchor anchor,Piece[] parts,params Pose[] frames)
            {Actor=actor;Key=actor+"."+key;Duration=duration;Prop=prop;HeldBy=anchor;Pieces=Array.AsReadOnly(parts);poses=frames;}
            float Phase(float elapsed,bool calm)
            {
                if(calm)return .45f;
                float u=!float.IsNaN(elapsed)&&!float.IsInfinity(elapsed)?((elapsed%Duration)+Duration)%Duration/Duration:0;
                float hold=.35f/Duration;
                if(u>=.45f&&u<.45f+hold)return .45f;
                return u<.45f?u:.45f+(u-.45f-hold)*(.55f/(.55f-hold));
            }
            public Pose PoseAt(float elapsed,bool calm)
            {
                float u=Phase(elapsed,calm);
                // Four explicit states plus a matching loop closure. Smooth arrival, long read,
                // the physical punchline and a reset. Reduced motion holds the punchline.
                float a=u<.22f?0:u<.45f?1:u<.72f?2:3;
                int i=(int)a;float from=i==0?0:i==1?.22f:i==2?.45f:.72f;
                float until=i==0?.22f:i==1?.45f:i==2?.72f:1;
                float t=Math.Clamp((u-from)/(until-from),0,1);t=t*t*(3-2*t);
                return Pose.Mix(poses[i],poses[(i+1)%4],t);
            }
            // Each panel and its printed marks turn about a common vertical seam.
            public Piece PartAt(int index,float elapsed,bool calm)
            {
                var p=Pieces[index];
                if(Key!="Ilk.foldSecondQueue"&&Key!="Veil.foldPermit"&&Key!="Veil.foldSunday")return p;
                if(Math.Abs(p.At.X)<.01f)return p;
                float u=Phase(elapsed,calm),x=Math.Clamp(u<.45f?u/.45f:(1-u)/.55f,0,1);x=x*x*(3-2*x);
                float turn=(p.At.X<0?1:-1)*(Key=="Veil.foldSunday"?68:Key=="Veil.foldPermit"?47:53)*x;
                float a=turn*MathF.PI/180,cos=MathF.Cos(a),sin=MathF.Sin(a);
                return new Piece(new V(p.At.X*cos+p.At.Z*sin,p.At.Y,-p.At.X*sin+p.At.Z*cos),p.Size,new V(p.Turn.X,p.Turn.Y+turn,p.Turn.Z),p.Finish);
            }
        }
        // Shape finishes are existing WorldBuilder palette entries, no new native material or textures.
        static Piece B(int f,float x,float y,float z,float w,float h,float d,float pitch=0,float yaw=0,float roll=0)
            =>new(new V(x,y,z),new V(w,h,d),new V(pitch,yaw,roll),f);
        // Base body/head and individual shoulder/elbow pitches. Asymmetric side-rolls and
        // prop turn are authored per beat, not just the same signal scaled to nine silhouettes.
        static Pose P(float body,float head,float l,float el,float r,float er,Face face=Face.Neutral,
            float lr=-12,float rr=12,float ty=0,float tr=0,float hy=0,float hr=0,float ez=0,float fz=0,
            float pp=0,float py=0,float pr=0)
            =>new(new V(body,ty,tr),new V(head,hy,hr),new V(l,0,lr),new V(r,0,rr),new V(el,0,ez),new V(er,0,fz),new V(pp,py,pr),face);

        // All prop shapes share the existing bevel block, at most nine pieces (396 triangles).
        static readonly Moment[] moments={
            new("Malk","countSlip",6.4f,"three numbered carbon slips",Anchor.Left,new[]{
                B(17,-24,-5,0,125,190,12,0,0,-12),B(7,-8,6,11,125,190,8,0,0,5),B(7,12,13,20,120,184,7,0,0,14),
                B(12,8,58,25,64,8,5),B(12,8,37,25,48,7,5),B(6,44,-39,25,28,26,5)},
                P(5,14,-28,-66,-7,-78,Face.Suspicious,3,10,0,-4,-10),
                P(8,22,-45,-92,-40,-82,Face.Suspicious,23,-25,2,-6,-16),
                P(7,20,-46,-93,-61,-42,Face.Alarmed,25,-16,0,-3,6,3,0,9,0,0,2),
                P(12,30,-36,-97,-24,-84,Face.Exhausted,16,-10,-5,-8,-14)),
            new("Malk","squareReceipt",5.8f,"square checking board",Anchor.Left,new[]{
                B(8,0,0,0,215,155,22),B(7,0,0,13,193,133,6),B(6,-81,54,18,11,105,4),
                B(6,0,55,18,161,10,4),B(12,-43,15,18,78,7,4),B(12,-27,-6,18,110,6,4)},
                P(5,20,-35,-85,-13,-79,Face.Exhausted,18,8),
                P(13,30,-50,-80,-52,-62,Face.Suspicious,23,-31,2,0,-13),
                P(15,25,-39,-70,-54,-55,Face.Suspicious,18,-20,0,0,9,4,0,-8,30,0,0),
                P(4,2,-35,-92,-18,-102,Face.Delighted,16,14,-2,3,0)),
            new("Vale","alignPen",5.2f,"red case and spare golden pen",Anchor.Right,new[]{
                B(6,0,0,0,92,245,32),B(7,0,0,18,68,214,6),B(5,11,-7,23,16,178,14,0,0,8),
                B(2,10,36,28,9,74,9,0,0,8),B(5,0,93,23,65,16,11)},
                P(0,0,-4,-80,-22,-102,Face.Neutral,12,-6),
                P(1,9,-42,-76,-36,-103,Face.Suspicious,26,-21,0,0,-12),
                P(-2,4,-58,-64,-39,-96,Face.Smug,24,-25,-4,2,-10,-3,0,0,0,0,2),
                P(0,-3,-7,-105,-27,-88,Face.Neutral,10,-13,0,0,0)),
            new("Vale","measureQueue",7.2f,"double-ended queue gauge",Anchor.Left,new[]{
                B(5,0,0,0,450,37,26),B(12,-209,20,0,23,78,22),B(12,209,20,0,23,78,22),
                B(6,-102,0,17,8,27,5),B(6,0,0,17,8,27,5),B(6,102,0,17,8,27,5)},
                P(0,-2,-28,-81,-3,-91,Face.Neutral,6,12,0,0),
                P(2,-4,-72,-31,-51,-58,Face.Suspicious,-26,-9,5,0,14),
                P(-2,3,-80,-18,-66,-40,Face.Smug,-40,43,-9,0,-18,0,0,0,0,0,-15),
                P(0,5,-39,-70,-9,-104,Face.Neutral,0,14,0,-2,-4)),
            new("Ilk","measureHeadline",6.2f,"oversized clipped headline",Anchor.Right,new[]{
                B(7,0,0,0,245,210,12),B(2,0,66,9,220,32,6),B(6,-73,17,9,49,39,5),B(12,61,21,9,88,9,4),
                B(12,61,-8,9,88,9,4),B(12,0,-60,9,200,8,4)},
                P(19,10,-48,-65,-27,-73,Face.Suspicious,-8,12,0,-7),
                P(22,19,-69,-45,-46,-83,Face.Suspicious,15,-17,-8,-6,15),
                P(9,8,-58,-30,-53,-55,Face.Alarmed,15,-24,13,-3,-16,8,-65,0,0,0,-13),
                P(19,-5,-37,-79,-24,-73,Face.Smug,-24,8,0,-7,0)),
            new("Ilk","foldSecondQueue",5.6f,"two-route folded notice",Anchor.Right,new[]{
                B(7,-53,0,0,110,204,12,0,-24,-7),B(7,53,0,0,110,204,12,0,26,7),
                B(6,-55,54,12,75,14,5),B(12,-55,-5,12,72,7,5),B(17,57,54,12,75,14,5),
                B(12,57,-5,12,72,7,5)},
                P(18,7,-40,-72,-29,-75,Face.Neutral,-24,10,0,-7),
                P(24,20,-55,-75,-47,-68,Face.Suspicious,19,-26,7,-4,-20),
                P(14,5,-77,-25,-63,-54,Face.Smug,-18,-29,-11,-5,16,7,0,0,0,15,28),
                P(19,9,-36,-78,-22,-82,Face.Suspicious,-12,15,0,-7,5)),
            new("Voss","waitAnthem",8.0f,"anthem sheet on display",Anchor.Left,new[]{
                B(6,0,0,0,240,248,15),B(7,0,0,11,215,220,8),
                B(12,0,54,18,173,7,5),B(12,0,20,18,173,7,5),B(12,0,-14,18,173,7,5),
                B(12,-54,33,21,13,47,8),B(12,31,-3,21,15,45,8)},
                P(-7,-6,-30,-67,-40,-49,Face.Sulking,-14,26,0,0),
                P(-12,-18,-57,-64,-70,-30,Face.Suspicious,-18,41,-9,0,18),
                P(-11,-23,-82,-32,-91,-12,Face.Alarmed,-23,48,7,5,-19,0,0,0,0,0,0),
                P(-5,7,-25,-70,-30,-57,Face.Sulking,-11,26,0,0,6)),
            new("Voss","coolCup",6.8f,"steaming cup and strict saucer",Anchor.Left,new[]{
                B(7,0,-54,0,182,19,158),B(7,0,12,0,109,110,100),B(8,0,71,0,90,11,81),
                B(7,76,18,0,40,15,26),B(7,89,-3,0,15,49,26),B(7,76,-25,0,40,15,26),
                B(1,-19,103,5,8,36,8,0,0,13),B(1,16,105,4,8,44,8,0,0,-12)},
                P(-7,8,-27,-65,-36,-48,Face.Suspicious,9,21,0,0),
                P(12,22,-60,-68,-48,-53,Face.Exhausted,17,13,0,-5,-12),
                P(17,27,-72,-48,-53,-45,Face.Sulking,18,11,0,0,-3,0,0,0,0,0,6),
                P(-7,-1,-35,-70,-37,-49,Face.Neutral,12,23,0,0,0)),
            new("Quen","slowWatch",5.4f,"oversized minute card",Anchor.Right,new[]{
                B(17,0,0,0,175,150,16),B(7,0,0,10,149,125,7),B(6,0,39,15,116,15,5),
                B(12,0,0,15,8,68,5,0,0,5),B(12,22,-14,15,49,8,5,0,0,-28)},
                P(11,9,-16,-28,-19,-69,Face.Neutral,-13,16,29,0,-20),
                P(14,30,-47,-99,-33,-74,Face.Suspicious,23,1,14,-3,-14),
                P(3,-9,-55,-88,-61,-34,Face.Alarmed,19,36,-22,6,18,0,0,0,0,0,14),
                P(15,5,-28,-55,-15,-79,Face.Sulking,-7,14,18,0,-10)),
            new("Quen","missedStop",6.7f,"long ticket with two punched corners",Anchor.Right,new[]{
                B(7,0,0,0,116,280,11),B(17,0,104,9,96,22,7),B(6,0,-86,9,96,20,7),
                B(2,-35,48,9,16,15,6),B(2,35,-41,9,16,15,6),B(12,0,2,9,76,7,5)},
                P(11,3,-17,-44,-31,-82,Face.Neutral,-13,24,29,0,-19),
                P(14,-6,-77,-34,-68,-44,Face.Alarmed,-51,19,-14,8,22),
                P(19,26,-38,-91,-62,-65,Face.Sulking,12,-22,18,-11,-12,8,0,0,0,-12,-24),
                P(7,-2,-28,-44,-13,-90,Face.Suspicious,-14,13,24,0,24)),
            new("Avra","countKeys",7.4f,"key tally slate",Anchor.Right,new[]{
                B(17,0,0,0,174,230,25),B(7,0,0,17,151,201,7),
                B(5,-50,65,23,20,42,6),B(5,-6,65,23,20,42,6),B(5,38,65,23,20,42,6),
                B(6,21,-54,23,67,8,5,0,0,-20)},
                P(17,25,8,-7,-18,-77,Face.Exhausted,-23,6,0,15,-12,-24),
                P(19,28,-36,-57,-43,-78,Face.Suspicious,-10,-9,2,12,-22,-18),
                P(21,30,-18,-25,-49,-75,Face.Sulking,-50,-15,-2,9,13,-23,30,0,0,0,11),
                P(16,36,1,-17,-25,-69,Face.Exhausted,-23,11,0,15,-9,-18)),
            new("Avra","testBrickedDoor",7.1f,"broken handle and red refusal plate",Anchor.Right,new[]{
                B(15,0,0,0,162,115,36),B(5,0,0,32,115,24,27),B(5,39,-21,32,22,46,22),
                B(6,0,43,22,140,14,8),B(7,-34,43,27,47,6,4)},
                P(18,18,5,-10,-22,-63,Face.Exhausted,-24,19,-7,15,16,-19),
                P(30,27,1,-8,-74,-34,Face.Suspicious,-27,22,-17,9,20,-18),
                P(19,-1,1,-17,-94,-14,Face.Alarmed,-27,34,-24,3,15,-18,0,20,0,0,-30),
                P(22,34,5,-12,-35,-73,Face.Sulking,-21,20,0,16,-10,-19)),
            new("Esch","listenFork",6.6f,"harmonic reading card",Anchor.Right,new[]{
                B(7,0,0,0,195,210,18),B(17,0,67,12,161,23,7),B(12,-46,11,12,11,63,6),
                B(12,-12,0,12,11,85,6),B(12,22,21,12,11,43,6),B(12,56,-6,12,11,97,6)},
                P(17,5,-55,-70,-15,-84,Face.Neutral,11,19,0,0),
                P(23,-9,-58,-104,-23,-91,Face.Suspicious,13,14,-16,5,-23),
                P(24,-14,-61,-94,-30,-83,Face.Delighted,-4,8,-10,7,-24,10,-30),
                P(17,4,-49,-72,-17,-77,Face.Exhausted,11,21,0,0,0)),
            new("Esch","stifleLaugh",5.9f,"rejected laughter permit",Anchor.Right,new[]{
                B(7,0,0,0,190,176,13),B(12,0,54,11,145,21,5),B(6,0,-10,12,132,14,6,0,0,34),
                B(6,0,-10,12,132,14,6,0,0,-34),B(12,0,-66,11,103,6,5)},
                P(17,8,-48,-85,-18,-75,Face.Neutral,16,17,0,0),
                P(10,-7,-42,-91,-73,-55,Face.Delighted,19,-18,10,3,20),
                P(32,22,-27,-72,-74,-80,Face.Alarmed,8,-24,-9,-4,-13,10,0,0,0,0,18),
                P(13,-5,-44,-78,-21,-73,Face.Smug,13,17,0,2,9)),
            new("Veil","foldPermit",5.5f,"creased blue permit",Anchor.Left,new[]{
                B(17,-45,0,0,100,184,11,0,-28,-3),B(7,45,0,0,100,184,11,0,25,3),
                B(12,0,65,17,90,10,6),B(6,25,-58,20,36,30,6),B(12,-39,8,18,52,7,6)},
                P(1,3,-26,-63,-23,-49,Face.Neutral,12,-6,0,-3),
                P(3,9,-42,-68,-41,-61,Face.Suspicious,23,-22,2,-2,-5),
                P(2,5,-52,-63,-49,-52,Face.Smug,27,-27,-3,0,6,0,0,0,0,24,9),
                P(1,0,-28,-63,-23,-48,Face.Neutral,12,-6,0,-3)),
            new("Veil","foldSunday",6.1f,"Sunday folded into a black strip",Anchor.Left,new[]{
                B(7,-43,0,0,89,196,11,0,-13,-3),B(2,44,0,0,91,196,14,0,25,4),
                B(6,0,69,19,135,13,6),B(6,-43,-30,16,9,98,5,0,0,-36),B(6,44,-30,16,9,98,5,0,0,36)},
                P(1,2,-23,-61,-21,-50,Face.Neutral,10,-4,0,-3),
                P(3,7,-35,-75,-39,-69,Face.Suspicious,16,-21,-4,-2,-6),
                P(-1,-1,-44,-69,-43,-64,Face.Smug,17,-25,5,-3,3,2,0,0,0,44,-10),
                P(1,3,-27,-61,-25,-47,Face.Neutral,11,-8,0,-3)),
            new("Sable","rehearseApplause",6.3f,"gold applause instruction paddle",Anchor.Left,new[]{
                B(5,0,0,0,184,166,30),B(6,0,0,19,148,130,6),B(7,-29,14,24,13,56,6,0,0,-20),
                B(7,29,14,24,13,56,6,0,0,20),B(5,0,-108,0,24,66,22)},
                P(-1,-3,-16,-41,-15,-48,Face.Smug,-12,17,0,0),
                P(-4,-11,-68,-38,-70,-29,Face.Delighted,-36,38,0,-4,5),
                P(3,7,-54,-55,-58,-49,Face.Delighted,39,-39,0,1,-4,0,14,-14,0,0,-13),
                P(-2,0,-33,-87,-29,-73,Face.Sulking,-4,4,0,-4,3)),
            new("Sable","birthdayInspect",8.1f,"ceremonial birthday biscuit tray",Anchor.Left,new[]{
                B(5,0,-33,0,310,30,245),B(7,0,-11,0,279,15,211),
                B(16,-62,13,0,90,30,90,0,0,12),B(16,62,13,0,90,30,90,0,0,-12),
                B(6,0,-5,-112,231,13,20),B(5,0,53,0,13,89,14),B(19,0,105,0,21,22,16)},
                P(-1,9,-35,-73,-21,-59,Face.Smug,13,5,0,0),
                P(3,25,-50,-67,-42,-77,Face.Suspicious,24,-28,0,3,-11),
                P(-5,-21,-62,-49,-68,-49,Face.Delighted,18,-28,-6,-6,13,0,0,0,-13,0,8),
                P(-2,4,-37,-72,-29,-59,Face.Smug,9,12,0,0,3))
        };
        public const int MaxParts=9;
        public static IReadOnlyList<Moment> All {get;}=Array.AsReadOnly(moments);
        public static Moment Find(string key){foreach(var m in moments)if(m.Key==key)return m;return null;}
    }
}
