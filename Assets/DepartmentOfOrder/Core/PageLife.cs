using System;
using System.Collections.Generic;

namespace Veyr
{
    // The things left lying about beside each page, and how the few that move do it.
    public static class PageLife
    {
        public const int MaxPieces=30,MaxMoving=3;

        [Serializable] public sealed class Deck {public PageDef[] pages;}
        [Serializable] public sealed class PageDef
        {
            public string id;
            public PropDef[] props;
            [NonSerialized] public int things;
        }
        // Pieces with the same joke are one thing, and move as one thing about one hinge.
        [Serializable] public sealed class PropDef
        {
            public string id,joke,t,c,motion;
            public float x,y,w,h,rot,px,py;
            public int minDay=1,minHeat;
            public float[] p;
            [NonSerialized] public int thing=-1;
        }
        public readonly struct PropPose
        {
            public readonly float Dx,Dy,Turn;
            public PropPose(float dx,float dy,float turn){Dx=dx;Dy=dy;Turn=turn;}
        }
        public static bool Live(PropDef p)=>!string.IsNullOrEmpty(p.motion)&&p.motion!="none";

        public static void Gather(PageDef page)
        {
            var seen=new List<string>();
            foreach(var p in page.props)
            {
                p.thing=-1;if(!Live(p))continue;
                int at=seen.IndexOf(p.joke);
                if(at<0){at=seen.Count;seen.Add(p.joke);}
                p.thing=at;
            }
            page.things=seen.Count;
        }
        public static PropPose Evaluate(PropDef p,float time,bool still)
        {
            if(still||p.thing<0||p.thing>=MaxMoving)return default;
            float t=time+p.thing*1.7f;
            float Sin(float speed)=>(float)Math.Sin(t*speed);
            switch(p.motion)
            {
                case "sway":return new PropPose(0,0,Sin(1.4f)*3);
                case "tick":return new PropPose(0,0,(int)(t*1.5f)%2==0?-3:3);
                // A needle that cannot make up its mind.
                case "needle":return new PropPose(0,0,Sin(.9f)*16+Sin(7.3f)*4);
                case "bob":return new PropPose(0,Sin(1.8f)*3.5f,0);
                // Steam goes up. It does not come back.
                case "rise":float u=t*.35f-(float)Math.Floor(t*.35f);return new PropPose(Sin(2)*4,8-22*u,0);
                case "flutter":return new PropPose(Sin(1.6f)*3,0,Sin(2.1f)*4);
                // Along, along, along, and back with a bang.
                case "carriage":int step=(int)(t*2.5f)%9;return new PropPose(step<8?-3*step:-12,0,0);
                default:return default;
            }
        }
    }
}
