using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // The six measures of the city on one dented brass dial. Core/WheelPlan says where things go and Core/WheelShow
    // says how they move. Everything here is vector, so the dial can be thrown about the page without being redrawn.
    public sealed class StatWheel
    {
        readonly Icons icons;
        readonly Func<int,string> name;
        readonly Queue<string> recent=new Queue<string>();
        WheelShow.Show show;
        float began,pace=1;
        int cued;

        public StatWheel(Icons icons,Func<int,string> name){this.icons=icons;this.name=name;}
        public float Elapsed=>(Lettering.Now-began)*pace;
        public bool Busy=>show!=null&&Elapsed<show.Duration;
        public float Progress=>show==null||show.Duration<=0?1:Mathf.Clamp01(Elapsed/show.Duration);
        public WheelShow.Show Playing=>show;

        // Something changed. False if nothing did, or not by enough to notice.
        public bool Play(Shift before,Shift after,WheelReason reason,bool still)
        {
            WheelShow.Show next;
            if(Busy)
            {
                // Carry on from what is on the page now, not from where it was going.
                var mid=WheelShow.Evaluate(show,Elapsed);var from=new int[6];
                for(int i=0;i<6;i++)from[i]=mid.Spokes[i].DisplayedValue;
                next=WheelShow.Create(from,after,reason,still,recent);
            }
            else next=WheelShow.Create(before,after,reason,still,recent);
            if(next.Order.Length==0){show=null;return false;}
            show=next;began=Lettering.Now;cued=0;
            // The night's news is slower, and sorry for itself.
            pace=reason==WheelReason.Morning&&!still?.6f:1;
            return true;
        }
        public void Finish(){show=null;}
        // Each sound once, when its moment comes.
        public bool Cue(out WheelShow.Cue cue)
        {
            cue=default;
            if(show==null||cued>=show.Cues.Length||show.Cues[cued].Time>Elapsed)return false;
            cue=show.Cues[cued++];return true;
        }
        public WheelShow.Frame Frame=>WheelShow.Evaluate(show,Elapsed);

        static readonly float[] card={-106,-140,98,-134,122,-112,118,118,102,140,-102,134,-122,112,-117,-116};
        static readonly float[] points=new float[16];
        static readonly float[] hex=new float[12];
        static void Card(Letterpress ui,string c,float cx,float cy,float k)
        {
            for(int i=0;i<16;i+=2){points[i]=cx+card[i]*k;points[i+1]=cy+card[i+1]*k;}
            ui.Poly(c,points);
        }
        static Vector2 Along(int i){float a=(i*60-90)*Mathf.Deg2Rad;return new Vector2(Mathf.Cos(a),Mathf.Sin(a));}
        static void Hexagon(Letterpress ui,string c,float cx,float cy,Func<int,float> r)
        {
            for(int i=0;i<6;i++){var d=Along(i)*r(i);hex[i*2]=cx+d.x;hex[i*2+1]=cy+d.y;}
            ui.Poly(c,hex);
        }
        static void Line(Letterpress ui,string c,Vector2 a,Vector2 b,float thick)
        {
            var d=b-a;if(d.sqrMagnitude<1)return;
            var n=new Vector2(-d.y,d.x).normalized*(thick*.5f);
            ui.Poly(c,a.x+n.x,a.y+n.y,b.x+n.x,b.y+n.y,b.x-n.x,b.y-n.y,a.x-n.x,a.y-n.y);
        }

        // Icon, number and name for each measure round a hexagon that is full when all is well.
        public void Dial(Letterpress ui,Shift s,float cx,float cy,float k=1,ChoiceImpact? impact=null,bool locked=false)
        {
            var p=WheelPlan.Build(s,WheelSize.Page,cx,cy,impact,locked);
            ui.bake=true;
            bool moving=Busy;var frame=moving?Frame:default;
            float r=p.Radius*k;
            float Fill(int i)=>moving?frame.Spokes[i].Fill:p.Spokes[i].Fill;
            int Value(int i)=>moving?frame.Spokes[i].DisplayedValue:p.Spokes[i].Value;
            int trouble=0;for(int i=0;i<6;i++)if(WheelPlan.InTrouble(i,Value(i)))trouble++;

            if(moving&&frame.PaperBehindAlpha>.05f)
            {
                float g=1+.16f*frame.PaperBehindAlpha;
                string burst=show.News==WheelNews.Promotion?Letterpress.Gold:show.News==WheelNews.Morning?Letterpress.Muted:Letterpress.Red;
                ui.Poly(burst,cx-150*g*k,cy-96*g*k,cx-60*k,cy-150*g*k,cx+30*k,cy-128*k,cx+142*g*k,cy-150*g*k,cx+124*k,cy-20*k,cx+152*g*k,cy+110*g*k,
                    cx+40*k,cy+134*k,cx-70*k,cy+156*g*k,cx-122*k,cy+70*k);
            }
            Card(ui,Letterpress.Base,cx+6*k,cy+8*k,k);
            Card(ui,Letterpress.Gold,cx,cy,k);
            Card(ui,Letterpress.Base,cx,cy,k*.965f);
            Card(ui,Letterpress.Cream,cx,cy,k*.945f);
            Hexagon(ui,Letterpress.Base,cx,cy,i=>r+5*k);
            Hexagon(ui,Letterpress.Dim,cx,cy,i=>r);
            Hexagon(ui,"3b434b",cx,cy,i=>r*.66f);
            Hexagon(ui,trouble>=3?Letterpress.Red:"3f9c88",cx,cy,i=>r*WheelPlan.VisualRadius(Fill(i)));
            Hexagon(ui,"c4291c55",cx,cy,i=>r*WheelPlan.VisualRadius(WheelPlan.TroubleFill(i)));
            var middle=new Vector2(cx,cy);
            for(int i=0;i<6;i++)
            {
                bool bad=WheelPlan.InTrouble(i,Value(i));
                Line(ui,bad?Letterpress.Red:Letterpress.Base,middle,middle+Along(i)*r,(bad?4:2)*k);
            }
            if(p.HasPreview&&!moving)
                for(int i=0;i<6;i++)
                {
                    int j=(i+1)%6;
                    Vector2 a=middle+Along(i)*r*WheelPlan.VisualRadius(p.Spokes[i].PreviewFill),b=middle+Along(j)*r*WheelPlan.VisualRadius(p.Spokes[j].PreviewFill);
                    for(int n=0;n<3;n++)Line(ui,locked?Letterpress.Muted:Letterpress.Cream,Vector2.Lerp(a,b,n/3f+.04f),Vector2.Lerp(a,b,n/3f+.25f),3.4f*k);
                }
            for(int i=0;i<6;i++)
            {
                var at=middle+Along(i)*r*WheelPlan.VisualRadius(Fill(i));
                bool bad=WheelPlan.InTrouble(i,Value(i));
                if(moving&&frame.Spokes[i].EnteringTrouble)
                    ui.Poly(Letterpress.Red,at.x-17*k,at.y-8*k,at.x-3*k,at.y-3*k,at.x+5*k,at.y-16*k,at.x+9*k,at.y-2*k,at.x+19*k,at.y+7*k,at.x+3*k,at.y+6*k,at.x-6*k,at.y+17*k,at.x-7*k,at.y+4*k);
                else if(moving&&frame.Spokes[i].LeavingTrouble)
                {
                    ui.Slab(at.x-19*k,at.y-8*k,38*k,16*k,"d9c49c",3*k,5*k);
                    ui.Slab(at.x-7*k,at.y-6*k,14*k,12*k,Letterpress.Cream,2*k,2*k);
                }
                else
                {
                    float d=(bad?6:4)*k;
                    ui.Poly(bad?Letterpress.Red:Letterpress.Gold,at.x,at.y-d*1.4f,at.x+d*1.4f,at.y,at.x,at.y+d*1.4f,at.x-d*1.4f,at.y);
                }
            }
            for(int i=0;i<6;i++)
            {
                var one=p.Spokes[i];int value=Value(i);bool bad=WheelPlan.InTrouble(i,value);
                float hit=moving?frame.Spokes[i].IconHitTime:-1,x=cx+one.Lx*k,y=cy+one.Ly*k;
                bool lit=hit>=0;
                if(bad||lit)ui.Slab(x+26*k,y,50*k,27*k,bad?Letterpress.Red:Letterpress.Base,3*k,1*k);
                icons.Draw(ui,one.IconId,x-1*k,y-1*k,p.IconSize*k,lit?IconMode.Hit:bad?IconMode.Idle:IconMode.Still,lit?hit:-1);
            }
            for(int i=0;i<6;i++)
            {
                var one=p.Spokes[i];int value=Value(i);bool bad=WheelPlan.InTrouble(i,value);
                bool lit=moving&&frame.Spokes[i].IconHitTime>=0;float x=cx+one.Lx*k,y=cy+one.Ly*k;
                ui.Ground(x-3*k,y,80*k,45*k,Letterpress.Cream);
                if(bad||lit)ui.Ground(x+26*k,y,50*k,27*k,bad?Letterpress.Red:Letterpress.Base);
                ui.Headline(value.ToString(),x+27*k,y,48*k,27*k,18*k,bad||lit?Letterpress.Cream:Letterpress.Base,0,true);
                ui.Headline(name(i),x-3*k,y+28*k,80*k,17*k,10*k,Letterpress.Base,0,true);
            }
            if(!moving){ui.bake=false;return;}
            for(int i=0;i<6;i++)
            {
                var f=frame.Spokes[i];if(!f.Changed||f.TagAlpha<=.05f)continue;
                var at=middle+Along(i)*r*.62f+new Vector2(0,f.TagLift*.5f*k);
                float w=48*k,h=24*k,mark=f.Delta>0?-1:1;
                ui.Slab(at.x-w/2+2*k,at.y-h/2+3*k,w,h,Letterpress.Base,4*k,mark*-2*k);
                ui.Slab(at.x-w/2,at.y-h/2,w,h,f.Good?"17594d":"a3170f",4*k,mark*-2*k);
                float ax=at.x-14*k;
                ui.Poly(Letterpress.Cream,ax-6*k,at.y-mark*5*k,ax,at.y+mark*6*k,ax+6*k,at.y-mark*5*k);
                ui.Headline(Mathf.Abs(f.Delta).ToString(),at.x-5*k,at.y-h/2,28*k,h,15*k,Letterpress.Cream,0,true);
            }
            ui.bake=false;
        }
        // A word only when the news deserves one. Ordinary filing has been shouted about already.
        public string Word
        {
            get
            {
                if(!Busy||!Frame.ShowStamp)return "";
                switch(show.News)
                {
                    case WheelNews.Trouble:case WheelNews.Healed:case WheelNews.Morning:case WheelNews.Promotion:case WheelNews.Demotion:return show.StampWord;
                    default:return "";
                }
            }
        }
        public void Stamp(Letterpress ui,string word,float cx,float cy)
        {
            bool up=show.News==WheelNews.Promotion;ui.bake=true;
            ui.Slab(cx-125,cy+137,256,42,Letterpress.Base,8,5);
            ui.Slab(cx-131,cy+130,256,42,up?Letterpress.Gold:Letterpress.Red,8,5);
            ui.Headline(word,cx-122,cy+133,238,36,21,up?Letterpress.Base:Letterpress.Cream,0,true,1.5f);ui.bake=false;
        }

        // Out walking: the shape, what is wrong, and nothing to read.
        public void Badge(Letterpress ui,Shift s,float cx,float cy)
        {
            ui.bake=true;
            var p=WheelPlan.Build(s,WheelSize.Badge,cx,cy);const float k=.36f;float r=36;
            Card(ui,Letterpress.Base,cx+4,cy+5,k);Card(ui,Letterpress.Gold,cx,cy,k);Card(ui,Letterpress.Base,cx,cy,k*.93f);
            Hexagon(ui,"3b434b",cx,cy,i=>r);
            Hexagon(ui,p.WholeAlert?Letterpress.Red:"3f9c88",cx,cy,i=>r*WheelPlan.VisualRadius(p.Spokes[i].Fill));
            for(int i=0;i<6;i++)if(p.Spokes[i].Trouble)
            {
                var at=new Vector2(cx,cy)+Along(i)*r*.96f;
                ui.Poly(Letterpress.Cream,at.x,at.y-9,at.x+9,at.y,at.x,at.y+9,at.x-9,at.y);
                ui.Poly(Letterpress.Red,at.x,at.y-6,at.x+6,at.y,at.x,at.y+6,at.x-6,at.y);
            }
            ui.bake=false;
        }
    }
}
