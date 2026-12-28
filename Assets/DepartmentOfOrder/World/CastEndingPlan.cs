using System;
using System.Collections.Generic;

namespace Veyr
{
    // D67: signed-off endings, in seconds from the beginning of each ending.
    // Only acting. No camera, stage, lighting, sound, scene, rule or save edits.
    public static class CastEndingPlan
    {
        public enum Actor { Vale,Malk,Sable,Nima,NewClerk }
        public enum Face { Neutral,Smug,Delighted,Alarmed,Sulking,Suspicious,Exhausted,WornSmile }
        public enum Hand { Rest,Open,Key,Badge,Form,Cup,Handle,Strip,Fire }
        public readonly struct V
        {
            public readonly float X,Y,Z;
            public V(float x,float y,float z){X=x;Y=y;Z=z;}
            internal static V Mix(V a,V b,float t)=>new(Lerp(a.X,b.X,t),Lerp(a.Y,b.Y,t),Lerp(a.Z,b.Z,t));
        }
        public readonly struct Pose
        {
            public readonly V Body,Head,ArmL,ArmR,ElbowL,ElbowR;
            public readonly float EyeX,EyeY,Talk;
            public readonly Face Mood;
            public readonly Hand Left,Right;
            public Pose(V body,V head,V armL,V armR,V elbowL,V elbowR,float eyeX,float eyeY,Face mood,Hand left,Hand right,float talk=0)
            {Body=body;Head=head;ArmL=armL;ArmR=armR;ElbowL=elbowL;ElbowR=elbowR;EyeX=eyeX;EyeY=eyeY;Mood=mood;Left=left;Right=right;Talk=talk;}
            // The same acting for somebody whose partner stands on the other side.
            public Pose Mirrored()=>new(Body,Head,new V(ArmR.X,-ArmR.Y,-ArmR.Z),new V(ArmL.X,-ArmL.Y,-ArmL.Z),
                new V(ElbowR.X,-ElbowR.Y,-ElbowR.Z),new V(ElbowL.X,-ElbowL.Y,-ElbowL.Z),EyeX,EyeY,Mood,Right,Left,Talk);
            internal Pose Speaking(float amount)=>new(Body,Head,ArmL,ArmR,ElbowL,ElbowR,EyeX,EyeY,Mood,Left,Right,amount);
        }
        public readonly struct Key
        {
            public readonly float Time;
            public readonly Pose Pose;
            public Key(float time,Pose pose){Time=time;Pose=pose;}
        }
        public sealed class Track
        {
            public readonly string Ending;
            public readonly int Shot;
            public readonly Actor Person;
            public readonly float Start,End,Still;
            public readonly bool HandsOnly;
            public readonly IReadOnlyList<Key> Keys;
            internal Track(string ending,int shot,Actor actor,float start,float end,float still,bool hands,Key[] keys)
            {Ending=ending;Shot=shot;Person=actor;Start=start;End=end;Still=still;HandsOnly=hands;Keys=Array.AsReadOnly(keys);}
            public Pose At(float seconds,bool calm)
            {
                float t=calm?Still:Math.Clamp(seconds,Start,End);
                if(t<=Keys[0].Time)return Keys[0].Pose.Speaking(calm?0:Speech(Ending,Person,t));
                for(int i=1;i<Keys.Count;i++)
                {
                    var a=Keys[i-1];var b=Keys[i];
                    if(t>b.Time)continue;
                    // Target key time is the exact contact. Preserve the previous pose for the
                    // long pause; eyes start first, head follows, hands/body are last to arrive.
                    float begin=b.Time-Math.Min(.85f,b.Time-a.Time);
                    float u=Math.Clamp((t-begin)/(b.Time-begin),0,1);
                    float eye=Ease(u,0,.48f),head=Ease(u,.16f,.76f),body=Ease(u,.34f,1);
                    var x=a.Pose;var y=b.Pose;
                    return new Pose(V.Mix(x.Body,y.Body,body),V.Mix(x.Head,y.Head,head),
                        V.Mix(x.ArmL,y.ArmL,body),V.Mix(x.ArmR,y.ArmR,body),V.Mix(x.ElbowL,y.ElbowL,body),V.Mix(x.ElbowR,y.ElbowR,body),
                        Lerp(x.EyeX,y.EyeX,eye),Lerp(x.EyeY,y.EyeY,eye),u>=.66f?y.Mood:x.Mood,
                        u>=1?y.Left:x.Left,u>=1?y.Right:x.Right,calm?0:Speech(Ending,Person,t));
                }
                return Keys[Keys.Count-1].Pose.Speaking(calm?0:Speech(Ending,Person,t));
            }
        }
        static float Lerp(float a,float b,float t)=>a+(b-a)*t;
        static float Ease(float v,float lo,float hi){float t=Math.Clamp((v-lo)/(hi-lo),0,1);return t*t*(3-2*t);}
        static Key K(float t,Face face,float ex=0,float ey=0,float body=0,float by=0,float head=0,float hy=0,
            Hand left=Hand.Rest,Hand right=Hand.Rest,float l=-5,float le=-22,float r=-5,float re=-22,
            float lr=-15,float rr=15,float br=0,float hr=0,float ly=0,float ry=0)
            =>new(t,new Pose(new V(body,by,br),new V(head,hy,hr),new V(l,ly,lr),new V(r,ry,rr),new V(le,0,0),new V(re,0,0),ex,ey,face,left,right));
        static Track T(string ending,int shot,Actor person,float start,float end,float still,params Key[] keys)=>new(ending,shot,person,start,end,still,false,keys);
        static Track H(string ending,int shot,Actor person,float start,float end,float still,params Key[] keys)=>new(ending,shot,person,start,end,still,true,keys);
        const string C="Consolidation",B="Betrayal",D="Collapse";
        static readonly Track[] tracks={
            // CONSO: unnatural smiles hold. Never play ordinary greeting over them.
            T(C,1,Actor.Vale,0,7,1.2f,K(0,Face.Smug,.15f,0,-2,0,-5,0),K(5.2f,Face.Delighted,-.12f,0,-2,0,-4,-3),K(7,Face.Delighted,-.12f,0,-2,0,-4,-3)),
            T(C,1,Actor.Malk,0,7,1.2f,K(0,Face.Delighted,0,.12f,8,0,-3,0),K(5.6f,Face.Smug,-.3f,0,10,0,3,-6),K(7,Face.Smug,-.3f,0,10,0,3,-6)),
            T(C,1,Actor.Sable,0,7,1.2f,K(0,Face.Smug,0,0,-3,0,-5,0),K(6,Face.Delighted,.2f,0,-2,0,-4,4),K(7,Face.Delighted,.2f,0,-2,0,-4,4)),
            // Overhead: three independent key grips, detached insert rigs, not giant arms in the face shot.
            H(C,2,Actor.Vale,7,14,10.4f,K(7,Face.Smug,left:Hand.Open,l:-45,le:-46),K(8.5f,Face.Smug,left:Hand.Key,l:-50,le:-42),K(12.8f,Face.Smug,left:Hand.Key,l:-26,le:-70),K(14,Face.Smug,left:Hand.Key,l:-26,le:-70)),
            H(C,2,Actor.Malk,7,14,10.4f,K(7,Face.Delighted,right:Hand.Open,r:-45,re:-50),K(8.5f,Face.Delighted,right:Hand.Key,r:-50,re:-43),K(12,Face.Smug,right:Hand.Key,r:-33,re:-76),K(14,Face.Smug,right:Hand.Key,r:-33,re:-76)),
            H(C,2,Actor.Sable,7,14,10.4f,K(7,Face.Smug,right:Hand.Open,r:-38,re:-54),K(8.5f,Face.Smug,right:Hand.Key,r:-52,re:-39),K(12.9f,Face.Smug,right:Hand.Key,r:-26,re:-66),K(14,Face.Smug,right:Hand.Key,r:-26,re:-66)),
            T(C,3,Actor.Sable,14,22,18.4f,K(14,Face.Smug,-.35f,-.24f,-2,-8,5,-10,right:Hand.Key,r:-25,re:-68),K(17f,Face.Smug,-.42f,-.40f,3,-8,8,-10,right:Hand.Key,r:-52,re:-34),K(17.25f,Face.Smug,-.42f,-.4f,3,-8,8,-10,right:Hand.Open,r:-30,re:-52),K(20.3f,Face.Delighted,-.25f,.04f,0,-5,-2,-6),K(22,Face.Delighted,-.25f,.04f,0,-5,-2,-6)),
            T(C,3,Actor.Malk,14,22,18.4f,K(14,Face.Neutral,.30f,-.3f,8,7,9,8,right:Hand.Key,r:-30,re:-66),K(16.2f,Face.Smug,.40f,-.45f,12,8,13,10,right:Hand.Key,r:-50,re:-42),K(16.45f,Face.Smug,.40f,-.45f,12,8,13,10,right:Hand.Open,r:-26,re:-56),K(20.3f,Face.Smug,.25f,.1f,9,5,1,6),K(22,Face.Smug,.25f,.1f,9,5,1,6)),
            T(C,3,Actor.Vale,14,22,18.4f,K(14,Face.Smug,.48f,-.22f,-1,8,5,10,left:Hand.Key,l:-28,le:-62),K(15.35f,Face.Smug,.5f,-.4f,2,8,8,12,left:Hand.Key,l:-48,le:-36),K(15.6f,Face.Smug,.5f,-.4f,2,8,8,12,left:Hand.Open,l:-25,le:-55),K(16.8f,Face.Smug,.48f,-.25f,-1,6,4,8),K(19.4f,Face.Delighted,.4f,-.25f,-1,6,4,8),K(20.4f,Face.Delighted,.28f,.1f,-2,2,-3,4),K(22,Face.Delighted,.28f,.1f,-2,2,-3,4)),
            T(C,4,Actor.Sable,22,30,25.2f,K(22,Face.Smug,0,.1f,-2,0,-4,0),K(25.5f,Face.Smug,-.2f,.15f,-2,2,-3,-5,br:-3),K(28.6f,Face.Smug,-.2f,.15f,-4,2,-3,-5,br:-5),K(30,Face.Smug,-.2f,.15f,-4,2,-3,-5,br:-5)),
            T(C,4,Actor.Malk,22,30,25.2f,K(22,Face.Smug,0,0,8,0,2,0),K(25.5f,Face.Alarmed,-.18f,.6f,10,0,-10,-2,br:3),K(28.6f,Face.Smug,-.1f,.2f,14,0,1,-2,br:5),K(30,Face.Smug,-.1f,.2f,14,0,1,-2,br:5)),
            T(C,4,Actor.Vale,22,30,25.2f,K(22,Face.Delighted,0,0,-2,0,-5,0),K(25.5f,Face.Smug,-.15f,.35f,-2,-1,-4,-3,br:2),K(28.6f,Face.Delighted,-.1f,.08f,-3,0,-2,0,br:4),K(30,Face.Delighted,-.1f,.08f,-3,0,-2,0,br:4)),
            H(C,5,Actor.Sable,30,36,31.8f,K(30,Face.Smug,right:Hand.Open,r:-42,re:-48),K(31.15f,Face.Smug,right:Hand.Key,r:-49,re:-39),K(34,Face.Smug,right:Hand.Key,r:-49,re:-39),K(36,Face.Smug,right:Hand.Key,r:-49,re:-39)),
            H(C,5,Actor.Malk,30,36,31.8f,K(30,Face.Smug,right:Hand.Open,r:-44,re:-46),K(31.65f,Face.Smug,right:Hand.Key,r:-50,re:-41),K(34,Face.Smug,right:Hand.Key,r:-50,re:-41),K(36,Face.Smug,right:Hand.Key,r:-50,re:-41)),
            H(C,5,Actor.Vale,30,36,31.8f,K(30,Face.Smug,left:Hand.Open,l:-44,le:-44),K(32.2f,Face.Smug,left:Hand.Key,l:-50,le:-39),K(34,Face.Smug,left:Hand.Key,l:-50,le:-39),K(36,Face.Smug,left:Hand.Key,l:-50,le:-39)),
            T(C,6,Actor.Sable,36,46,40.4f,K(36,Face.Suspicious,-.4f,-.55f,4,-9,12,-14,right:Hand.Handle,r:-51,re:-36),K(38.1f,Face.Sulking,.35f,-.28f,7,-9,10,-12,right:Hand.Handle,r:-55,re:-27),K(39,Face.Sulking,.4f,-.12f,0,2,5,6,right:Hand.Rest),K(43.8f,Face.Smug,.18f,.08f,-2,0,-3,3),K(45.2f,Face.Delighted,0,0,-3,0,-5,0),K(46,Face.Delighted,0,0,-3,0,-5,0)),
            T(C,6,Actor.Malk,36,46,40.4f,K(36,Face.Neutral,0,-.4f,10,0,9,0),K(39.6f,Face.Smug,.5f,-.18f,10,5,5,12,br:3),K(43.8f,Face.Smug,.3f,.15f,8,3,-3,7),K(45.2f,Face.Delighted,0,0,7,0,-4,0),K(46,Face.Delighted,0,0,7,0,-4,0)),
            T(C,6,Actor.Vale,36,46,40.4f,K(36,Face.Smug,-.3f,-.3f,-2,-2,6,-3,left:Hand.Key,l:-10,le:-72),K(39.2f,Face.Smug,0,.1f,-3,0,-6,0,left:Hand.Key,l:-50,le:-65,lr:-25),K(41.8f,Face.Delighted,-.15f,0,-3,0,-4,0,left:Hand.Key,l:-50,le:-65,lr:-25),K(43.6f,Face.Smug,.28f,-.4f,3,9,9,14,left:Hand.Key,l:-55,le:-30),K(45.2f,Face.Smug,.05f,0,-3,0,-4,0,left:Hand.Key,l:-22,le:-70),K(46,Face.Smug,.05f,0,-3,0,-4,0,left:Hand.Key,l:-22,le:-70)),
            T(C,7,Actor.Sable,46,54,50.5f,K(46,Face.Smug,0,0,-3,0,-5,0),K(47.6f,Face.Delighted,0,0,-3,0,-6,0),K(54,Face.Delighted,0,0,-3,0,-6,0)),
            T(C,7,Actor.Malk,46,54,50.5f,K(46,Face.Smug,0,0,8,0,-3,0),K(48.6f,Face.Delighted,0,0,8,0,-5,0),K(54,Face.Delighted,0,0,8,0,-5,0)),
            T(C,7,Actor.Vale,46,54,50.5f,K(46,Face.Delighted,0,0,-2,0,-5,0,left:Hand.Key,l:-8,le:-65),K(54,Face.Delighted,0,0,-2,0,-5,0,left:Hand.Key,l:-8,le:-65)),

            // BETRAYAL: nobody returns the player's gaze. Every look goes above, below or across.
            // S1 contains only ladder workers. Stage owns them.
            T(B,2,Actor.Sable,7,14,9.4f,K(7,Face.Suspicious,.6f,.75f,-2,10,-21,17,right:Hand.Rest),K(9,Face.Smug,.65f,.8f,-3,12,-24,22,right:Hand.Open,r:-56,re:-36,rr:32),K(10.35f,Face.Smug,.63f,.8f,-3,12,-24,22,right:Hand.Strip,r:-65,re:-26,rr:34),K(11.2f,Face.Delighted,.4f,.75f,-2,8,-21,16,right:Hand.Strip,r:-31,re:-72),K(12.3f,Face.Smug,.45f,-.55f,2,7,12,15,left:Hand.Open,right:Hand.Strip,l:-30,le:-65,r:-28,re:-64),K(14,Face.Smug,.5f,.65f,-2,8,-17,14,right:Hand.Strip,r:-23,re:-66)),
            T(B,3,Actor.Sable,14,22,18, K(14,Face.Smug,.45f,-.7f,3,9,17,15,left:Hand.Strip,right:Hand.Strip,l:-24,le:-70,r:-24,re:-70),K(16.4f,Face.Smug,.5f,-.8f,4,13,21,18,right:Hand.Strip,r:-48,re:-30),K(17.4f,Face.Smug,.57f,-.85f,5,13,22,20,right:Hand.Open,r:-52,re:-29),K(18.8f,Face.Delighted,.65f,-.55f,0,14,12,20,right:Hand.Rest),K(20.2f,Face.Smug,.65f,.75f,-2,14,-16,22),K(22,Face.Smug,.65f,.8f,-2,14,-18,22)),
            T(B,4,Actor.Malk,22,30,26,K(22,Face.Neutral,.55f,-.65f,10,14,15,18,left:Hand.Cup,l:-9,le:-74,right:Hand.Badge,r:-23,re:-66),K(24.2f,Face.Neutral,.75f,-.5f,15,18,10,24,left:Hand.Cup,l:-9,le:-74,right:Hand.Badge,r:-55,re:-25,rr:26),K(25.8f,Face.Smug,.7f,-.45f,17,19,10,25,left:Hand.Cup,l:-9,le:-74,right:Hand.Open,r:-58,re:-24,rr:26),K(27.4f,Face.Delighted,-.55f,-.7f,11,-10,17,-15,left:Hand.Cup,l:-9,le:-74),K(30,Face.Delighted,-.55f,-.7f,11,-10,17,-15,left:Hand.Cup,l:-9,le:-74)),
            T(B,4,Actor.NewClerk,22,30,26,K(22,Face.Neutral,-.6f,-.45f,4,-8,8,-14),K(24.3f,Face.Alarmed,-.6f,-.7f,4,-8,14,-18,right:Hand.Open,r:-26,re:-68),K(25.8f,Face.Delighted,-.42f,-.48f,-3,6,8,-12,right:Hand.Badge,r:-27,re:-75,rr:18),K(27.0f,Face.Delighted,-.32f,-.55f,-4,7,10,-9,right:Hand.Open,r:-21,re:-72,rr:18),K(27.4f,Face.Delighted,-.35f,.60f,-6,-7,-13,-12),K(28.6f,Face.Neutral,.5f,.5f,-7,14,-12,20),K(30,Face.Neutral,.5f,.5f,-7,14,-12,20)),
            T(B,5,Actor.Malk,30,38,35,K(30,Face.Neutral,-.5f,-.75f,11,-6,19,-9,left:Hand.Cup,l:-9,le:-74,right:Hand.Open,r:-44,re:-30),K(35,Face.Neutral,.55f,-.85f,12,9,23,14,left:Hand.Cup,l:-9,le:-74,right:Hand.Open,r:-51,re:-25),K(36.6f,Face.Smug,.65f,-.85f,13,11,24,16,left:Hand.Cup,l:-9,le:-74,right:Hand.Badge,r:-51,re:-25),K(37.4f,Face.Delighted,-.55f,-.7f,11,-8,19,-16,left:Hand.Cup,l:-9,le:-74,right:Hand.Badge,r:-15,re:-71),K(38,Face.Delighted,-.55f,-.7f,11,-8,19,-16,left:Hand.Cup,l:-9,le:-74,right:Hand.Badge,r:-15,re:-71)),
            T(B,5,Actor.NewClerk,30,38,35,K(30,Face.Neutral,.55f,.35f,-5,12,-8,20),K(33,Face.Neutral,.55f,.35f,-5,12,-8,20),K(38,Face.Neutral,.55f,.35f,-5,12,-8,20)),
            T(B,6,Actor.Sable,38,48,40.5f,K(38,Face.Smug,-.55f,.75f,-3,-12,-21,-22),K(43.9f,Face.Delighted,-.55f,.8f,-3,-12,-24,-20),K(46,Face.Smug,.55f,.7f,-2,12,-18,18),K(48,Face.Smug,.55f,.7f,-2,12,-18,18)),
            T(B,6,Actor.Malk,38,48,40.5f,K(38,Face.Neutral,.55f,.65f,7,11,-16,18,left:Hand.Cup,l:-9,le:-74,right:Hand.Strip,r:-21,re:-68),K(41.2f,Face.Smug,.55f,.45f,9,11,-11,18,left:Hand.Cup,l:-9,le:-74,right:Hand.Strip,r:-24,re:-64),K(43.5f,Face.Smug,.4f,-.75f,9,8,17,12,left:Hand.Cup,l:-9,le:-74,right:Hand.Open,r:-38,re:-28),K(44.8f,Face.Delighted,-.55f,-.6f,10,-8,14,-15,left:Hand.Cup,l:-9,le:-74),K(48,Face.Delighted,-.55f,-.6f,10,-8,14,-15,left:Hand.Cup,l:-9,le:-74)),
            T(B,6,Actor.NewClerk,38,48,40.5f,K(38,Face.Neutral,.5f,.5f,-5,10,-10,18),K(46.9f,Face.Neutral,.5f,.5f,-7,10,-12,18),K(48,Face.Neutral,.5f,.5f,-7,10,-12,18)),
            T(B,7,Actor.NewClerk,48,58,50.6f,K(48,Face.Neutral,.55f,.5f,-6,10,-9,16),K(50.5f,Face.Neutral,.55f,.5f,-7,10,-12,16),K(58,Face.Neutral,.55f,.5f,-7,10,-12,16)),

            // COLLAPSE: the right ladle hand stays low and works, left offers the hot cup.
            T(D,1,Actor.Nima,0,8,4.2f,K(0,Face.Exhausted,-.4f,-.7f,12,-8,17,-12,right:Hand.Fire,r:-34,re:-52),K(2.6f,Face.Exhausted,-.25f,-.5f,9,-4,10,-6,left:Hand.Cup,l:-35,le:-66,right:Hand.Fire,r:-53,re:-24),K(4.2f,Face.Exhausted,.4f,-.48f,-2,7,-3,12,left:Hand.Cup,l:-44,le:-53,right:Hand.Fire,r:-28,re:-63),K(6.4f,Face.Exhausted,.25f,-.5f,8,3,11,6,left:Hand.Open,l:-49,le:-28,right:Hand.Fire,r:-30,re:-61),K(8,Face.Exhausted,0,-.6f,12,0,15,0,right:Hand.Fire,r:-34,re:-52)),
            T(D,2,Actor.Nima,8,16,12.6f,K(8,Face.Exhausted,0,-.6f,12,0,15,0,right:Hand.Fire,r:-34,re:-52),K(10.4f,Face.Alarmed,-.65f,.85f,-7,-12,-25,-19,left:Hand.Open,l:-15,le:-40,right:Hand.Fire,r:-16,re:-65),K(12.6f,Face.Alarmed,-.45f,.7f,-5,-8,-20,-14,left:Hand.Open,l:-15,le:-40,right:Hand.Fire,r:-16,re:-65),K(14.6f,Face.Sulking,.12f,-.75f,16,0,19,3,right:Hand.Fire,r:-45,re:-32),K(16,Face.Sulking,.2f,-.6f,13,0,16,5,right:Hand.Fire,r:-38,re:-44)),
            T(D,3,Actor.Nima,16,24,19,K(16,Face.Sulking,.2f,-.6f,13,0,16,5,right:Hand.Fire,r:-38,re:-44),K(17.4f,Face.Exhausted,-.55f,-.2f,6,-14,6,-24,left:Hand.Open,l:-55,le:-29,lr:-39,right:Hand.Fire,r:-25,re:-57),K(19,Face.Sulking,.5f,-.50f,-4,14,-6,20,left:Hand.Open,l:-32,le:-46,right:Hand.Fire,r:-25,re:-60),K(22.4f,Face.Exhausted,.65f,-.18f,8,16,7,22,left:Hand.Open,l:-19,le:-40,right:Hand.Fire,r:-31,re:-57),K(24,Face.Exhausted,.3f,-.6f,13,4,17,7,right:Hand.Fire,r:-33,re:-57)),
            T(D,4,Actor.Nima,24,32,27.2f,K(24,Face.Exhausted,.3f,-.6f,13,4,17,7,right:Hand.Fire,r:-33,re:-57),K(25.8f,Face.Exhausted,-.4f,-.55f,10,-6,13,-12,left:Hand.Form,l:-48,le:-34,right:Hand.Fire,r:-24,re:-60),K(27.2f,Face.Neutral,.45f,-.4f,9,7,10,14,left:Hand.Cup,l:-47,le:-48,right:Hand.Fire,r:-25,re:-60),K(30.2f,Face.Sulking,.2f,-.75f,16,0,20,3,left:Hand.Open,l:-37,le:-37,right:Hand.Fire,r:-33,re:-50),K(32,Face.Exhausted,.15f,-.6f,13,0,16,3,right:Hand.Fire,r:-33,re:-57)),
            H(D,5,Actor.Nima,32,37,34.4f,K(32,Face.Exhausted,left:Hand.Open,l:-28,le:-58),K(33.2f,Face.Exhausted,left:Hand.Form,l:-47,le:-30),K(34.4f,Face.Neutral,left:Hand.Cup,l:-48,le:-54),K(36.6f,Face.Exhausted,left:Hand.Open,l:-53,le:-33),K(37,Face.Exhausted,left:Hand.Open,l:-25,le:-45)),
            T(D,6,Actor.Nima,37,48,42.4f,K(37,Face.Exhausted,.18f,-.55f,13,0,16,3,left:Hand.Cup,l:-21,le:-67,right:Hand.Fire,r:-30,re:-57),K(39.2f,Face.Neutral,.55f,-.55f,0,11,5,17,left:Hand.Cup,l:-46,le:-65,right:Hand.Fire,r:-20,re:-63),K(40.3f,Face.Neutral,.55f,-.55f,0,11,5,17,left:Hand.Cup,l:-46,le:-65,right:Hand.Fire,r:-20,re:-63),K(42.4f,Face.WornSmile,-.35f,-.62f,7,-5,9,-8,left:Hand.Cup,l:-35,le:-59,right:Hand.Form,r:-41,re:-32),K(44.6f,Face.WornSmile,.5f,-.40f,5,8,1,13,left:Hand.Open,l:-52,le:-24,right:Hand.Fire,r:-25,re:-60),K(46.6f,Face.Exhausted,0,-.7f,15,0,19,0,right:Hand.Fire,r:-37,re:-44),K(48,Face.Exhausted,0,-.7f,15,0,19,0,right:Hand.Fire,r:-37,re:-44)),
            T(D,7,Actor.Nima,48,60,56.1f,K(48,Face.Exhausted,0,-.7f,15,0,19,0,right:Hand.Fire,r:-37,re:-44),K(52,Face.Exhausted,.2f,-.5f,14,3,13,7,left:Hand.Open,l:-22,le:-58,right:Hand.Fire,r:-45,re:-30),K(55.3f,Face.Exhausted,-.45f,-.85f,18,-7,24,-12,right:Hand.Fire,r:-35,re:-48),K(55.75f,Face.Alarmed,-.55f,.3f,-2,-7,-8,-12,left:Hand.Open,l:-22,le:-46,right:Hand.Fire,r:-25,re:-57),K(56.3f,Face.Delighted,.45f,.2f,0,7,-5,11,left:Hand.Open,l:-19,le:-42,right:Hand.Fire,r:-22,re:-60),K(57.6f,Face.Exhausted,0,-.4f,10,0,11,0,right:Hand.Fire,r:-30,re:-52),K(60,Face.Exhausted,0,-.4f,10,0,11,0,right:Hand.Fire,r:-30,re:-52))
        };
        static float Speech(string ending,Actor a,float t)
        {
            // Only visible speaking actors; radio and Vale offscreen in Collapse belong to Stage.
            float start=-1,end=-1;
            if(ending==C&&a==Actor.Malk&&t>=9&&t<=12){start=9;end=12;}
            else if(ending==C&&a==Actor.Vale&&t>=17&&t<=21){start=17;end=21;}
            else if(ending==C&&a==Actor.Vale&&t>=39.4f&&t<=44.4f){start=39.4f;end=44.4f;}
            else if(ending==B&&a==Actor.Sable&&t>=17&&t<=20){start=17;end=20;}
            else if(ending==B&&a==Actor.Malk&&t>=24&&t<=28){start=24;end=28;}
            else if(ending==B&&a==Actor.Malk&&t>=34&&t<=37.2f){start=34;end=37.2f;}
            else if(ending==B&&a==Actor.Sable&&t>=39.4f&&t<=44.2f){start=39.4f;end=44.2f;}
            else if(ending==D&&a==Actor.Nima&&t>=19&&t<=23){start=19;end=23;}
            else if(ending==D&&a==Actor.Nima&&t>=39.4f&&t<=44.4f){start=39.4f;end=44.4f;}
            return start<0?0:.65f*Math.Min(Ease(t,start,start+.25f),1-Ease(t,end-.25f,end));
        }
        public static IReadOnlyList<Track> All {get;}=Array.AsReadOnly(tracks);
        public static Track Find(string ending,int shot,Actor actor){foreach(var t in tracks)if(t.Ending==ending&&t.Shot==shot&&t.Person==actor)return t;return null;}
        public static bool TryPose(string ending,int shot,Actor actor,float seconds,bool calm,out Pose pose)
        {
            var track=Find(ending,shot,actor);
            if(track==null||float.IsNaN(seconds)||float.IsInfinity(seconds)||seconds<track.Start||seconds>track.End){pose=default;return false;}
            pose=track.At(seconds,calm);return true;
        }
    }
}
