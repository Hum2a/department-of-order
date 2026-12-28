using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Veyr
{
    // Each profile has its own sculpt and printed features. The mutable lines
    // follow its curved enamel surface instead of floating in a common plane.
    // Keep buffers warm: no allocation in the ordinary performance loop.
    public sealed class CastFace
    {
        readonly List<Vector3> vertices=new(3000);
        readonly List<int> triangles=new(8000);
        readonly List<Vector2> uv=new(3000);
        CastDesign.Profile p;
        int start;
        void Begin()=>start=vertices.Count;
        void Column(int ink,float x,float bottom,float top,float offset)
        {
            int k=vertices.Count;
            vertices.Add(new Vector3(x,bottom,p.Surface(x,bottom)+offset)*.001f);
            vertices.Add(new Vector3(x,top,p.Surface(x,top)+offset)*.001f);
            uv.Add(Portrait.Ink(ink));uv.Add(Portrait.Ink(ink));
            if(k==start)return;
            triangles.Add(k-2);triangles.Add(k);triangles.Add(k+1);
            triangles.Add(k-2);triangles.Add(k+1);triangles.Add(k-1);
        }
        void Spot(int color,float x,float y,float width,float height,float layer,int steps=7)
        {
            Begin();
            for(int i=-steps;i<=steps;i++){
                float u=(float)i/steps,d=height*Sqrt(Max(0,1-u*u));
                Column(color,x+width*u,y-d,y+d,layer);
            }
        }

        float cx,cy,rx,open,slope,shape;
        bool wearySmile;
        void Lids(float x,out float lo,out float hi)
        {
            float u=Clamp((x-cx)/rx,-1,1),r=Sqrt(Max(0,1-u*u));
            float d=Lerp(r,r*r,shape)*open;
            float mid=cy+u*slope;
            lo=mid-d*.43f;hi=mid+d*.57f;
        }
        void Iris(int ink,float x,float y,float r,float height,float offset,int steps)
        {
            Begin();
            for(int i=-steps;i<=steps;i++){
                float u=(float)i/steps,d=height*Sqrt(Max(0,1-u*u));
                float a=Clamp(x+u*r,cx-rx,cx+rx);
                Lids(a,out float lo,out float hi);
                Column(ink,a,Clamp(y-d,lo,hi),Clamp(y+d,lo,hi),offset);
            }
        }
        static int styleSteps(int style)=>style>=13?5:11;
        void Eye(int side,Expression mood,float blink,float gaze,float up,float speak,float accent)
        {
            int style=p.Style,n=styleSteps(p.Style),steps=p.Style>=13?4:8;
            cx=side*p.EyeX;cy=p.EyeY;rx=p.EyeW;
            float h=p.EyeOpening,tilt=p.EyeTilt,brow=p.BrowY;
            float angle=p.Brow*.6f,pupil=style==10?12:style==11?14:style==9?18:15;
            // Baseline performance is character-specific even when the caller is silent.
            float look=style switch {5=>8,6=>-2,7=>-11,8=>-7,9=>3,10=>0,11=>12,_=>0};
            switch(style)
            {
                case 5: h*=side<0?.72f:.59f;tilt+=5;angle+=18;brow-=7;pupil*=.90f;break;
                case 6: h*=.76f;tilt+=side<0?12:9;angle+=21;brow-=8;pupil*=1.28f;break;
                case 7: h*=side<0?.92f:.75f;cy+=side<0?4:-2;tilt+=8;angle+=side<0?4:-9;brow+=side<0?8:-2;pupil*=.87f;break;
                case 8: h*=side<0?.54f:.81f;cy+=side<0?8:-9;tilt-=9;angle-=18;brow+=side<0?14:-3;pupil*=1.08f;break;
                case 9: h*=.53f;tilt-=4;angle-=14;brow-=8;pupil*=1.25f;break;
                case 10: h*=.69f;tilt+=2;angle=0;brow-=8;pupil*=.94f;break;
                case 11: h*=side<0?.29f:.48f;tilt+=side<0?4:-4;angle-=9;brow-=7;pupil*=1.14f;break;
                case 12:h*=side<0?.94f:.86f;angle-=9;tilt-=3;brow+=side<0?8:3;pupil*=1.08f;break;
                case 13:h*=side<0?.44f:.48f;angle-=12;tilt-=9;brow-=6;pupil*=.72f;break;
                case 14:h*=.37f;angle-=15;tilt-=13;brow-=8;pupil*=.67f;break;
                case 15:h*=.43f;angle+=4;tilt+=2;brow-=10;pupil*=.72f;break;
                case 16:h*=side<0?.41f:.53f;angle-=4;tilt-=2;brow-=9;pupil*=.72f;break;
            }
            shape=style switch{5=>.86f,6=>.08f,7=>.32f,8=>.65f,9=>.7f,10=>.98f,11=>0f,_=>.45f};
            switch(mood)
            {
                case Expression.Smug:
                    h*=side<0?.91f:.44f;tilt+=style==8?-2:4;brow+=side<0?17:-9;
                    angle+=side<0?10:-4;look=style==10?3:9;break;
                case Expression.Delighted:
                    h=style==11?13:8;cy+=11;tilt=-2;brow+=13;angle=1;break;
                case Expression.Alarmed:
                    h*=1.5f;pupil*=.56f;tilt=0;brow+=17;angle=-11;
                    if(style==5){h*=1.15f;tilt=20;angle=21;pupil*=1.45f;}
                    if(style==7){h*=1.18f;cy+=side<0?7:-5;tilt=side<0?-12:7;look=16;pupil*=.92f;}
                    if(style==9){h*=1.22f;tilt=-13;angle=-18;pupil*=1.6f;}
                    if(style==10){h*=.88f;tilt=2;angle=3;pupil*=1.55f;brow-=9;}
                    if(style==6){h*=.92f;tilt=15;angle=15;brow-=6;pupil*=1.5f;}
                    if(style==8){h*=side<0?.92f:1.16f;cy+=side<0?7:-6;angle=-22;tilt=-13;}
                    if(style==11){h*=side<0?1.8f:1.42f;angle+=side<0?22:-10;brow+=side<0?12:-4;pupil*=1.25f;}
                    break;
                case Expression.Sulking:
                    h*=.52f;tilt=-12;angle=-14;brow-=6;up-=9;break;
                case Expression.Suspicious:
                    h*=side<0?.31f:.65f;tilt+=7;angle=22;brow+=side<0?-14:4;look=-13;break;
                case Expression.Exhausted:
                    h*=.27f;tilt-=9;angle=-11;brow-=14;cy-=9;up-=7;break;
            }
            if(style==12&&mood==Expression.Delighted){h=17;cy+=5;angle=-6;brow+=3;}
            if(style==12&&mood==Expression.Smug){h*=1.16f;look=2;angle=-6;}
            if(style>=13&&mood==Expression.Neutral){h*=.9f;}
            if(style>=13&&mood==Expression.Exhausted){h=Max(4,h*1.45f);tilt=-4;angle=-9;cy+=2;}
            if(style==11&&mood==Expression.Sulking){brow+=9;h*=.7f;}
            if(style==8&&mood==Expression.Neutral){h*=.84f;tilt-=3;}
            if(style==11&&mood==Expression.Smug){h*=side<0?.57f:.88f;look=16;angle=side<0?-11:12;}
            if(style==6&&mood==Expression.Suspicious){h*=1.26f;angle=28;}
            if(style==8&&mood==Expression.Exhausted){cy-=side<0?2:7;}
            if(style==5&&mood==Expression.Smug){h*=.92f;tilt+=4;look=18;}
            if(style==7&&mood==Expression.Neutral){look=-14;}
            if(style==9&&mood==Expression.Neutral){h*=.95f;tilt-=3;}
            if(style==9&&mood==Expression.Delighted){h=10;cy+=4;angle=-6;}
            if(style==10&&mood==Expression.Smug){h*=.85f;tilt=4;look=0;}
            if(style==10&&mood==Expression.Suspicious){h*=1.7f;angle=6;look=0;}
            // Collapse-only kindness: low lids and raised inner brows, not the delighted closed-eye arc.
            if(wearySmile){h*=.73f;cy-=5;tilt=1;angle=-6;brow-=3;look=0;up-=3;}
            open=Max(1,h*(1-blink));slope=side*tilt;
            {
                if(style==6)Spot(13,side*110,-44,30,16,3,8);
                if(style==11)Spot(13,side*81,-41,18,10,3,7);
                if(style==8||style==9)Spot(p.Skin==8?9:13,side*67,style==8&&side<0?-53:-45,30,style==8&&side<0?13:9,3,7);
                if(style==12)Spot(13,side*90,-34,17,9,3,5);
                if(style==13||style==14)Spot(13,side*63,-46,19,7,3,4);
                if(style==5&&side==1)Spot(18,95,-60,4,5,5,4);
            }
            for(int pass=0;pass<3;pass++){
                Begin();
                for(int j=-n;j<=n;j++){
                    float u=(float)j/n,x=cx+rx*u;
                    Lids(x,out float lo,out float hi);
                    if(mood==Expression.Delighted){float rise=14*(1-u*u);hi+=rise;lo+=rise;}
                    if(pass==0)Column(0,x,lo-3,hi+(style==6?7:5),5);
                    if(pass==1)Column(2,x,lo,hi,7);
                    if(pass==2){
                        float bag=lo-(mood==Expression.Exhausted?12:8);
                        Column(p.Skin==8?9:13,x,bag-(mood==Expression.Exhausted?6:2)*(1-u*u),bag,4);
                    }
                }
            }
            if(mood!=Expression.Delighted&&open>2){
                float x=cx-side*4+Clamp(gaze+look,-rx*.40f,rx*.40f),y=cy+up;
                int iris=style==5?5:style==6?17:style==7?20:style==8?29:style==9?4:style==10?18:style==11?17:29;
                Iris(0,x,y,pupil,pupil*1.12f,8,steps);
                Iris(iris,x,y-1,pupil*.76f,pupil*.91f,9,steps);
                Iris(0,x,y+1,pupil*.48f,pupil*.69f,10,steps);
                Iris(2,x+pupil*.32f,y+pupil*.36f,pupil*.25f,pupil*.27f,11,steps);
            }
            Begin();
            // Distinct brows: a typesetter's rulers, a cook's broad curves,
            // a lost minute, a drooping rain gutter, a foundry bar, a fold,
            // or the Director's little nervous arcs.
            float thick=style==9?13:style==6?12:style==10?5:style==11?6:style==8?8:style==5?6:9;
            float width=rx*(style==9?1.17f:style==11?.78f:1.05f);
            for(int i=-n;i<=n;i++){
                float u=(float)i/n,s=u*side;
                float arch=style==5?2:style==10?3:style==11?17:style==6?11:style==8?4:8;
                float y=brow+angle*s+arch*(1-Abs(s-.25f))+Min(12,speak*9+accent*(side<0?12:3));
                float t=thick*(1-.24f*s)*Min(1,2.5f*(1-Abs(u)));
                Column(p.Hair==15?16:p.Hair,cx+u*width,y-t,y+t,7);
            }
        }
        void Mouth(Expression mood,float speaking,float vowel)
        {
            float w=p.MouthW,y=p.MouthY,bend=p.Style switch{8=>-9,10=>8,11=>-4,5=>-1,_=>0};
            float gap=3,slant=0,smile=0,shift=0;
            if(p.Style==5){w*=1.22f;gap=3;bend=-3;slant=12;shift=-6;}
            if(p.Style==7){w*=.85f;gap=8;bend=-5;slant=-9;shift=8;}
            if(p.Style==9){w*=1.08f;gap=4;bend=13;slant=-3;}
            if(p.Style==10){w*=.75f;gap=3;bend=16;slant=1;}
            if(p.Style==6){w*=1.16f;gap=7;bend=-4;slant=5;}
            if(p.Style==8){w*=1.05f;gap=5;bend=-15;slant=-11;shift=6;}
            if(p.Style==11){w*=.65f;gap=7;bend=-11;slant=8;shift=6;}
            if(p.Style==12){w*=1.08f;gap=8;bend=12;slant=-2;smile=.42f;}
            if(p.Style==13){w*=.82f;gap=2;bend=-7;slant=4;}
            if(p.Style==14){w*=.84f;gap=3;bend=-16;slant=-3;}
            if(p.Style==15){w*=.92f;gap=2;bend=-2;slant=7;}
            if(p.Style==16){w*=.91f;gap=2;bend=-4;slant=-9;}
            switch(mood)
            {
                case Expression.Smug:w*=1.12f;bend=17;slant=13;shift=7;gap=8;smile=.62f;break;
                case Expression.Delighted:w*=1.31f;bend=27;gap=42;smile=.62f;y-=3;break;
                case Expression.Alarmed:w*=.69f;bend=2;gap=56;break;
                case Expression.Sulking:w*=.79f;bend=-22;gap=4;y-=8;break;
                case Expression.Suspicious:w*=.8f;shift=-8;slant=-13;bend=-4;gap=4;break;
                case Expression.Exhausted:w*=.75f;slant=4;bend=-13;gap=14;y-=6;break;
            }
            // The same seven emotions are filtered through these particular personalities.
            if(p.Style==5&&mood==Expression.Alarmed){w*=1.62f;gap=27;bend=-11;slant=14;smile=.61f;}
            if(p.Style==5&&mood==Expression.Delighted){w*=.95f;gap=27;slant=9;smile=.81f;}
            if(p.Style==5&&mood==Expression.Suspicious){w*=1.1f;gap=3;slant=12;}
            if(p.Style==7&&mood==Expression.Alarmed){w*=.67f;gap=69;bend=4;slant=-6;shift=6;}
            if(p.Style==7&&mood==Expression.Smug){w*=.95f;gap=8;slant=-7;shift=8;}
            if(p.Style==7&&mood==Expression.Exhausted){gap=24;bend=-6;slant=2;shift=4;}
            if(p.Style==9&&mood==Expression.Alarmed){w*=1.4f;gap=31;bend=-12;slant=-5;smile=.25f;}
            if(p.Style==9&&mood==Expression.Delighted){w*=1.1f;gap=36;bend=33;smile=.83f;}
            if(p.Style==9&&mood==Expression.Smug){w*=1.1f;gap=11;bend=19;slant=1;}
            if(p.Style==10&&mood==Expression.Alarmed){w*=1.15f;gap=9;bend=11;slant=-1;smile=.37f;}
            if(p.Style==10&&mood==Expression.Delighted){w*=.78f;gap=20;bend=18;smile=.7f;}
            if(p.Style==10&&mood==Expression.Sulking){gap=3;bend=-5;slant=0;}
            if(p.Style==10&&mood==Expression.Exhausted){gap=4;bend=9;slant=0;}
            if(p.Style==6&&mood==Expression.Alarmed){w*=1.28f;gap=28;bend=-9;slant=14;smile=.56f;}
            if(p.Style==6&&mood==Expression.Delighted){gap=33;smile=.8f;slant=4;}
            if(p.Style==8&&mood==Expression.Alarmed){w*=.85f;gap=33;bend=-16;slant=-13;shift=8;}
            if(p.Style==8&&mood==Expression.Smug){bend=8;slant=-12;shift=6;gap=3;}
            if(p.Style==11&&mood==Expression.Sulking){w*=.86f;gap=14;bend=-24;slant=5;}
            if(p.Style==11&&mood==Expression.Smug){w*=1.52f;gap=9;bend=24;slant=16;shift=4;}
            if(p.Style==11&&mood==Expression.Alarmed){w*=.94f;gap=39;bend=-10;slant=8;shift=1;}
            if(p.Style==11&&mood==Expression.Delighted){w*=1.75f;gap=32;bend=24;smile=.80f;}
            if(p.Style==11&&mood==Expression.Suspicious){w*=1.18f;shift=-5;gap=4;bend=-7;}
            if(p.Style==8&&mood==Expression.Delighted){gap=26;bend=24;}
            if(p.Style==10&&mood==Expression.Smug){gap=5;bend=19;slant=0;}
            if(p.Style==12&&mood==Expression.Smug){bend=15;gap=12;slant=2;smile=.5f;}
            if(p.Style==12&&mood==Expression.Delighted){bend=21;gap=21;smile=.72f;}
            if(p.Style>=13&&mood==Expression.Exhausted){gap=6;bend=-9;}
            if(wearySmile){w*=.73f;gap=3;bend=11;slant=1;shift=-2;smile=0;y-=3;}
            gap+=speaking*(wearySmile?9+vowel*6:24+vowel*17)*(gap>28?.4f:1);
            w*=1+speaking*(vowel*.25f-.16f);
            smile=wearySmile?0:Max(smile,speaking*vowel*.36f);
            int n=p.Style>=13?7:14;
            float lip=p.Style==6?7:p.Style==11?5:p.Style==10?3:4;
            int lipInk=p.Skin==8?9:14;
            for(int pass=0;pass<4;pass++){
                Begin();
                for(int i=-n;i<=n;i++){
                    float u=(float)i/n,r=1-u*u,edge=Sqrt(Max(0,r)),x=shift+w*u;
                    float center=y+bend*u*u+slant*u;
                    float hi=center+gap*.40f*edge,lo=center-gap*.60f*edge;
                    if(pass==0)Column(lipInk,x,lo-lip*edge,hi+lip*.72f*edge,6);
                    if(pass==1)Column(0,x,lo,hi,8);
                    if(pass==2)Column(2,x,hi-smile*gap*r,hi,10);
                    if(pass==3)Column(13,x,lo,lo+Max(0,gap-19)*.27f*r,11);
                }
            }
        }
        public void Draw(Mesh target,int style,Expression mood,float speak=0,float vowel=.5f,
            float blink=0,float gaze=0,float up=0,float accent=0,bool wornSmile=false)
        {
            p=CastDesign.Of(style);wearySmile=style==6&&wornSmile;
            vertices.Clear();triangles.Clear();uv.Clear();
            Eye(-1,mood,blink,gaze,up,speak,accent);
            Eye(1,mood,blink,gaze,up,speak,accent);
            Mouth(mood,speak,vowel);
            target.Clear();
            target.SetVertices(vertices);target.SetUVs(0,uv);target.SetTriangles(triangles,0);target.RecalculateNormals();
        }
    }
}
