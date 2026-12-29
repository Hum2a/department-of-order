using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed partial class Letterpress
    {
        // A cut-paper face. The whole of it is one piece, however many scraps it is made from.
        public Likeness Portrait(float x,float y,float w,float h)=>Element<Likeness>(x,y,w,h,"ffffff",spin);
    }

    public sealed class Likeness : MaskableGraphic
    {
        static readonly string[] whole={"back","body","head","eyes","brows","mouth","prop"},face={"head","eyes","brows","mouth"};
        static readonly Dictionary<string,Color32> inks=new Dictionary<string,Color32>();
        static readonly List<Vector2> edge=new List<Vector2>(32);
        Portraits.DrawOp[] shapes;
        Portraits.FrameDef frame;
        bool chip;
        float left,top,scale;
        Vector2 mouth,hand;
        float eyes;
        PortraitPose pose=PortraitPose.Rest;

        public void Set(Portraits.DrawOp[] shapes,Portraits.FrameDef frame,bool chip,bool faceless,int gridWide,int gridHigh)
        {
            if(ReferenceEquals(shapes,this.shapes)&&chip==this.chip&&ReferenceEquals(frame,this.frame))return;
            this.shapes=shapes;this.frame=frame;this.chip=chip;
            var box=rectTransform.sizeDelta;
            if(chip)
            {
                var head=Portraits.ChipBox(shapes,faceless);
                scale=Mathf.Min(box.x,box.y)/Mathf.Max(1,head.side);left=-head.x*scale;top=-head.y*scale;
            }
            else
            {
                scale=Mathf.Min(box.x/gridWide,box.y/gridHigh);
                left=(box.x-gridWide*scale)/2;top=(box.y-gridHigh*scale)/2;
            }
            mouth=Middle("mouth");hand=Middle("prop");eyes=Middle("eyes").y;
            SetVerticesDirty();
        }
        public void Pose(PortraitPose next)
        {
            if(next.Same(pose))return;
            pose=next;SetVerticesDirty();
        }
        Vector2 Middle(string part)
        {
            float x0=float.MaxValue,y0=x0,x1=float.MinValue,y1=x1;
            foreach(var op in shapes)
                if(op.part==part&&Portraits.Bounds(op,out float a,out float b,out float c,out float d))
                {x0=Mathf.Min(x0,a);y0=Mathf.Min(y0,b);x1=Mathf.Max(x1,c);y1=Mathf.Max(y1,d);}
            return x0>x1?Vector2.zero:new Vector2((x0+x1)/2,(y0+y1)/2);
        }
        static Color32 Tint(string hex)
        {
            if(!inks.TryGetValue(hex,out var c)){ColorUtility.TryParseHtmlString("#"+hex,out var parsed);inks[hex]=c=parsed;}
            return c;
        }
        // Where a point on the drawing has got to.
        Vector2 At(string part,bool lens,float x,float y)
        {
            if(part!=null)
            {
                if(part=="eyes"&&!lens)y=eyes+(y-eyes)*pose.EyeScaleY;
                else if(part=="mouth"){x=mouth.x+(x-mouth.x)*pose.MouthScaleX;y=mouth.y+(y-mouth.y)*pose.MouthScaleY;}
                else if(part=="prop"&&(pose.PropRot!=0||pose.PropDx!=0||pose.PropDy!=0))
                {
                    float r=pose.PropRot*Mathf.Deg2Rad,sin=Mathf.Sin(r),cos=Mathf.Cos(r),dx=x-hand.x,dy=y-hand.y;
                    x=hand.x+dx*cos-dy*sin+pose.PropDx;y=hand.y+dx*sin+dy*cos+pose.PropDy;
                }
                if(part=="head"||part=="eyes"||part=="brows"||part=="mouth")y+=pose.HeadDy;
                x+=pose.GroupDx;y+=pose.GroupDy;
            }
            var box=rectTransform.sizeDelta;
            return new Vector2(left+x*scale-box.x/2,box.y/2-top-y*scale);
        }
        void Cut(VertexHelper vh,Portraits.DrawOp op,string part,float soft)
        {
            edge.Clear();
            switch(op.t)
            {
                case "rect":case "slab":
                    float lean=op.t=="slab"?op.lean:0;
                    edge.Add(At(part,false,op.x+lean,op.y));edge.Add(At(part,false,op.x+op.w+lean,op.y));
                    edge.Add(At(part,false,op.x+op.w-lean,op.y+op.h));edge.Add(At(part,false,op.x-lean,op.y+op.h));break;
                case "poly":
                    if(op.p==null)return;
                    for(int i=0;i+1<op.p.Length;i+=2)edge.Add(At(part,false,op.p[i],op.p[i+1]));break;
                case "oval":
                    // Spectacles and dials keep their shape. Only what is behind the glass blinks.
                    bool lens=op.rx>=9;int n=op.rx*scale<4?8:op.rx*scale<14?12:20;
                    for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;edge.Add(At(part,lens,op.x+Mathf.Cos(a)*op.rx,op.y+Mathf.Sin(a)*op.ry));}
                    break;
                default:return;
            }
            Cutout.Fill(vh,edge,Tint(op.c),soft);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(shapes==null)return;
            float soft=Cutout.Soft(this);var box=rectTransform.sizeDelta;
            edge.Clear();
            edge.Add(new Vector2(-box.x/2,box.y/2));edge.Add(new Vector2(box.x/2,box.y/2));edge.Add(new Vector2(box.x/2,-box.y/2));edge.Add(new Vector2(-box.x/2,-box.y/2));
            Cutout.Fill(vh,edge,Tint(frame.bg),soft);
            if(!chip)foreach(var op in frame.back)Cut(vh,op,null,soft);
            foreach(var part in chip?face:whole)
                foreach(var op in shapes)if(op.part==part)Cut(vh,op,part,soft);
            if(!chip)foreach(var op in frame.over)Cut(vh,op,null,soft);
        }
    }
}
