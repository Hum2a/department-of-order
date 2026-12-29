using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // The things left lying about beside each page. Drawn under the paper, on one shared plate.
    public sealed class PageDress
    {
        readonly Dictionary<string,PageLife.PageDef> pages=new Dictionary<string,PageLife.PageDef>(StringComparer.Ordinal);
        static readonly Vector2[] round=new Vector2[24];

        public static PageDress Load()
        {
            var all=new PageDress();
            var asset=Resources.Load<TextAsset>("PageLife");
            var deck=asset?JsonUtility.FromJson<PageLife.Deck>(asset.text):null;
            if(deck?.pages!=null)foreach(var p in deck.pages){PageLife.Gather(p);all.pages[p.id]=p;}
            return all;
        }
        public bool Has(string id)=>id!=null&&pages.ContainsKey(id);
        public bool Moves(string id)=>Has(id)&&pages[id].things>0;
        public IEnumerable<string> Ids=>pages.Keys;

        public void Draw(Letterpress ui,string id,int day,int heat,float time)
        {
            if(!Has(id))return;
            ui.bake=true;
            foreach(var p in pages[id].props)
            {
                if(day<p.minDay||heat<p.minHeat)continue;
                var pose=PageLife.Evaluate(p,time,ui.still);
                float cx,cy;
                if(p.t=="poly")
                {
                    float x0=p.p[0],x1=x0,y0=p.p[1],y1=y0;
                    for(int i=0;i<p.p.Length;i+=2){x0=Mathf.Min(x0,p.p[i]);x1=Mathf.Max(x1,p.p[i]);y0=Mathf.Min(y0,p.p[i+1]);y1=Mathf.Max(y1,p.p[i+1]);}
                    cx=(x0+x1)/2;cy=(y0+y1)/2;
                }
                else if(p.t=="oval"){cx=p.x;cy=p.y;}
                else{cx=p.x+p.w/2;cy=p.y+p.h/2;}
                // A thing turns about its own hinge, and every scrap of it goes along.
                float r=pose.Turn*Mathf.Deg2Rad,sin=Mathf.Sin(r),cos=Mathf.Cos(r),dx=cx-p.px,dy=cy-p.py;
                float shiftX=p.px+dx*cos-dy*sin+pose.Dx-cx,shiftY=p.py+dx*sin+dy*cos+pose.Dy-cy;
                if(pose.Turn==0){shiftX=pose.Dx;shiftY=pose.Dy;}
                ui.spin=-(p.rot+pose.Turn);
                switch(p.t)
                {
                    case "rect":ui.Box(p.x+shiftX,p.y+shiftY,p.w,p.h,p.c);break;
                    case "slab":ui.Slab(p.x+shiftX,p.y+shiftY,p.w,p.h,p.c,6);break;
                    case "oval":
                        for(int i=0;i<round.Length;i++){float a=i*Mathf.PI*2/round.Length;round[i]=new Vector2(Mathf.Cos(a)*p.w/2,Mathf.Sin(a)*p.h/2);}
                        ui.Shape(cx-p.w/2+shiftX,cy-p.h/2+shiftY,p.w,p.h,p.c,round);break;
                    case "poly":
                        var at=new float[p.p.Length];
                        for(int i=0;i<at.Length;i+=2){at[i]=p.p[i]+shiftX;at[i+1]=p.p[i+1]+shiftY;}
                        ui.Poly(p.c,at);break;
                }
            }
            ui.spin=0;ui.bake=false;
        }
    }
}
