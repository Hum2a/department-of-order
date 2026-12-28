using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Veyr
{
    public enum Expression { Neutral, Smug, Delighted, Alarmed, Sulking, Suspicious, Exhausted }

    // The two profiles are also the cutting patterns in the editor. Millimetres from
    // the eye line. The ink follows the surface around the cheek into three-quarter view.
    public static class Portrait
    {
        public const int Swatches=32;
        public static Vector2 Ink(int i)=>new Vector2((i+.5f)/Swatches,.5f);
        // height, half width, depth, centre z
        public static readonly Vector4[] Vale={
            new(-157,22,42,49),new(-144,49,72,35),new(-101,81,99,24),
            new(-64,117,118,12),new(-23,148,135,0),new(27,149,137,0),
            new(88,144,135,-4),new(128,115,118,-11),new(156,61,79,-21)};
        public static readonly Vector4[] Malk={
            new(-170,29,35,49),new(-159,58,61,41),new(-130,77,87,30),
            new(-74,91,113,14),new(-36,121,130,4),new(3,134,134,0),
            new(65,139,139,-7),new(120,115,127,-16),new(146,70,80,-17)};
        public static float Surface(bool vale,float x,float y)
        {
            var rows=vale?Vale:Malk;
            int i=1;
            while(i<rows.Length-1&&rows[i].x<y)i++;
            var p=Vector4.Lerp(rows[i-1],rows[i],InverseLerp(rows[i-1].x,rows[i].x,y));
            return p.w+p.z*Sqrt(Max(0,1-x*x/(p.y*p.y)));
        }
    }

    // A small deformable drawing on a solid head. Reuse the buffers and clip the iris
    // to the two lids, so even the sideways glance can't float outside the eye.
    public sealed class ExpressionPlate
    {
        readonly List<Vector3> v=new(1800);
        readonly List<int> tri=new(4800);
        readonly List<Vector2> uv=new(1800);
        bool vale;
        int first;
        void Begin()=>first=v.Count;
        void Column(int ink,float x,float bottom,float top,float offset,bool lens=false)
        {
            int n=v.Count;
            float z0=lens?148:Portrait.Surface(vale,x,bottom);
            float z1=lens?148:Portrait.Surface(vale,x,top);
            v.Add(new Vector3(x,bottom,z0+offset)*.001f);
            v.Add(new Vector3(x,top,z1+offset)*.001f);
            uv.Add(Portrait.Ink(ink));uv.Add(Portrait.Ink(ink));
            if(n==first)return;
            tri.Add(n-2);tri.Add(n);tri.Add(n+1);
            tri.Add(n-2);tri.Add(n+1);tri.Add(n-1);
        }
        void Dot(int color,float x,float y,float w,float h,float depth)
        {
            Begin();
            for(int j=-8;j<=8;j++)
            {
                float u=j/8f,d=h*Sqrt(1-u*u);
                Column(color,x+w*u,y-d,y+d,depth);
            }
        }

        float cx,cy,rx,open,slope;
        void Bounds(float x,out float lo,out float hi)
        {
            float u=(x-cx)/rx,arc=Sqrt(Max(0,1-u*u));
            float mid=cy+u*slope;
            // The bottom lid rises into the smile.
            lo=mid-arc*open*.42f;
            hi=mid+arc*open*.58f;
            if(vale){hi=mid+arc*arc*open*.58f;lo=mid-arc*arc*open*.42f;}
        }
        void Pupil(int color,float x,float y,float radius,float h,float depth)
        {
            Begin();
            for(int j=-10;j<=10;j++)
            {
                float u=j/10f,d=h*Sqrt(1-u*u);
                float px=Clamp(x+radius*u,cx-rx,cx+rx);
                Bounds(px,out float lo,out float hi);
                Column(color,px,Clamp(y-d,lo,hi),Clamp(y+d,lo,hi),depth,!vale);
            }
        }

        void Eye(int s,Expression mood,float blink,float gaze,float up,float voice,float emphasis)
        {
            cx=s*(vale?64:74);cy=vale?2:-1;rx=vale?48:52;
            float height=vale?35:73,tilt=vale?8:-3,brow=vale?45:77,angle=vale?7:-13;
            float size=vale?18:21,look=0;
            switch(mood)
            {
                case Expression.Neutral:
                    if(vale&&s<0){brow+=10;angle+=3;}
                    break;
                case Expression.Smug:
                    height*=s<0?.74f:.38f;tilt+=4;brow+=s<0?21:-11;angle+=s<0?7:2;look=10;break;
                case Expression.Delighted:
                    height=vale?7:13;tilt=1;brow+=13;angle=1;cy+=9;break;
                case Expression.Alarmed:
                    height=vale?71:98;size=vale?10:11;tilt=0;brow+=vale?21:15;angle=-7;break;
                case Expression.Sulking:
                    height*=.62f;angle=-17;tilt=-8;brow-=6;up-=11;break;
                case Expression.Suspicious:
                    height*=s<0?.29f:.56f;angle=20;brow+=s<0?-19:1;tilt=10;look=-21;break;
                case Expression.Exhausted:
                    height*=.25f;tilt=-11;angle=-8;brow-=vale?17:14;cy-=11;up-=13;break;
            }
            open=height*(1-blink);
            slope=s*tilt;
            // Blush, under-eye bags and the small second crease at the temple.
            if(vale)
            {
                Dot(10,s*94,-36,26,11,4);
                if(s<0)Dot(0,-85,-57,3.8f,3.8f,6);
            }
            else Dot(13,s*68,-51,29,14,5);
            for(int pass=0;pass<3;pass++)
            {
                Begin();
                for(int j=-14;j<=14;j++)
                {
                    float u=j/14f,x=cx+rx*u;
                    Bounds(x,out float lo,out float hi);
                    float arc=1-u*u;
                    if(mood==Expression.Delighted){hi+=arc*15;lo+=arc*15;}
                    if(pass==0)Column(0,x,lo-3,hi+(vale?9:4),6,!vale);
                    if(pass==1)Column(2,x,lo,hi,8,!vale);
                    if(pass==2)
                    {
                        float bag=lo-(mood==Expression.Exhausted?15:10);
                        Column(vale?9:14,x,bag-(mood==Expression.Exhausted?7:3)*arc,bag,5,!vale);
                    }
                }
            }
            if(mood!=Expression.Delighted&&open>2)
            {
                float x=cx-s*(vale?6:8)+gaze+look;
                Pupil(0,x,cy+up,size,size*1.18f,10);
                Pupil(vale?17:5,x,cy+up-3,size*.74f,size*.85f,11);
                Pupil(0,x,cy+up+2,size*.54f,size*.76f,12);
                Pupil(2,x+size*.37f,cy+up+size*.38f,size*.27f,size*.27f,14);
            }
            if(vale)
            {
                Begin();
                for(int j=0;j<=6;j++)
                {
                    float k=j/6f;
                    float a=s<0?1-k:k;
                    Column(0,cx+s*(rx-5+21*a),cy+tilt+25*a-5,cy+tilt+25*a+11*(1-a),11);
                }
            }
            Begin();
            float lift=Min(93-brow,voice*(s<0?10:4)+emphasis*(s<0?14:5));
            for(int j=-12;j<=12;j++)
            {
                float u=j/12f,d=u*s;
                float y=brow+lift+angle*d+(vale?11:9)*(1-Abs(d-.35f));
                float thick=(vale?8:10)*(1-.32f*d)*(d>.5f?2*(1-d):1);
                Column(vale?0:16,cx*(vale?.96f:.84f)+u*(vale?49:42),y-thick,y+thick,8);
            }
        }

        void Mouth(Expression mood,float talk,float vowel)
        {
            float w=vale?48:34,open=3,bend=vale?1:-6,slant=0,teeth=0,shift=0;
            float y=vale?-87:-104;
            switch(mood)
            {
                case Expression.Smug:w+=12;bend=14;slant=14;shift=9;open=8;teeth=.68f;break;
                case Expression.Delighted:w+=17;bend=24;open=44;teeth=.45f;y-=4;break;
                case Expression.Alarmed:w=23;open=52;bend=1;break;
                case Expression.Sulking:w-=7;bend=-21;y-=8;break;
                case Expression.Suspicious:w-=10;shift=-14;slant=-8;bend=-3;break;
                case Expression.Exhausted:w=31;slant=9;bend=-10;open=14;y-=6;break;
            }
            open+=talk*(26+vowel*13)*(open>30?.42f:1);
            w*=1+talk*(vowel*.32f-.15f);
            teeth=Max(teeth,talk*vowel*.37f);
            for(int pass=0;pass<4;pass++)
            {
                Begin();
                for(int i=-18;i<=18;i++)
                {
                    float u=i/18f,x=w*u+shift;
                    float round=1-u*u,edge=Sqrt(round);
                    float baseY=y+bend*u*u+slant*u;
                    float hi=baseY+open*.35f*edge;
                    float lo=baseY-open*.65f*edge;
                    float lip=vale?10:4;
                    if(pass==0)Column(vale?7:14,x,lo-lip*edge,hi+lip*(.6f+.4f*Sin(Abs(u)*6))*edge,7);
                    if(pass==1)Column(0,x,lo,hi,9);
                    if(pass==2)Column(2,x,hi-teeth*open*round,hi,11);
                    if(pass==3)Column(10,x,lo,lo+Max(0,open-17)*.33f*round,12);
                }
            }
        }

        public void Draw(Mesh target,bool supervisor,Expression mood,float talk=0,float vowel=0,
                         float shut=0,float look=0,float up=0,float emphasis=0)
        {
            v.Clear();tri.Clear();uv.Clear();
            vale=supervisor;
            Eye(-1,mood,shut,look,up,talk,emphasis);
            Eye(1,mood,shut,look,up,talk,emphasis);
            Mouth(mood,talk,vowel);
            target.Clear();
            target.SetVertices(v);target.SetUVs(0,uv);target.SetTriangles(tri,0);
            target.RecalculateNormals();
        }
    }
}
