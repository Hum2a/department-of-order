using System;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed partial class Letterpress
    {
        public HighlightMode Ink;
        public Highlights Marks;
        // Rows to press keep their own colours, which already say which one is chosen.
        bool dry;
        void Highlight(Text source,float x,float y,float w,float h,bool pale)
        {
            if(dry||Ink==HighlightMode.Off||Marks==null)return;
            var runs=Marks.Find(source.text);
            if(runs.Length==0)return;
            var strip=Element<InkStrip>(x,y,w,h,"ffffff");
            var letters=Element<InkLetters>(x,y,w,h,"ffffff");
            // The pen starts once the page has landed. A caption is marked as its line begins.
            strip.Bind(source,letters,runs,Ink,contrast,pale,still?-9:Mathf.Max(Lettering.Now,turnedAt+TurnTime));
        }
    }

    // The pen strokes. They trace the type under them without changing its size, its line breaks or its words.
    public sealed class InkStrip : MaskableGraphic
    {
        const float Stroke=.16f,Next=.07f;
        internal Text Source;
        internal Run[] Runs=Array.Empty<Run>();
        internal bool High,Pale,Plain;
        InkLetters letters;
        string printed;
        Font face;
        int px;
        float density,from=-9;
        Vector2 box;
        bool drying;
        internal void Bind(Text t,InkLetters over,Run[] runs,HighlightMode mode,bool high,bool pale,float start)
        {
            bool plain=mode==HighlightMode.Plain,same=Source==t&&letters==over&&printed==t.text&&ReferenceEquals(Runs,runs);
            if(same&&High==high&&Plain==plain&&Pale==pale&&face==t.font&&px==t.fontSize&&density==t.pixelsPerUnit&&box==t.rectTransform.sizeDelta)return;
            // Words that are already marked stay marked when only their colours or size change.
            if(!same)from=start;
            Source=t;letters=over;printed=t.text;Runs=runs;High=high;Pale=pale;Plain=plain;
            face=t.font;px=t.fontSize;density=t.pixelsPerUnit;box=t.rectTransform.sizeDelta;
            drying=true;over.Strip=this;Redraw();
        }
        void Redraw(){SetVerticesDirty();if(letters)letters.SetAllDirty();}
        void Update()
        {
            if(Source&&density!=Source.pixelsPerUnit){density=Source.pixelsPerUnit;Redraw();}
            if(!drying)return;
            if(Lettering.Now>from+Stroke+Next*Runs.Length)drying=false;
            Redraw();
        }
        // How many letters of a run the pen has passed.
        internal float Passed(int run)
        {
            float t=Mathf.Clamp01((Lettering.Now-from-Next*run)/Stroke);
            return (Runs[run].End-Runs[run].Start)*t;
        }
        internal TextGenerator Layout()
        {
            var set=Source.cachedTextGenerator;
            set.Populate(Source.text,Source.GetGenerationSettings(Source.rectTransform.rect.size));
            return set;
        }
        internal static Color32 RGB(int colour)=>new Color32((byte)(colour>>16),(byte)(colour>>8),(byte)colour,255);
        static void Band(VertexHelper vh,float l,float r,float y,float height,float rise,Color32 color)
        {
            int i=vh.currentVertCount;
            vh.AddVert(new Vector3(l,y),color,Vector2.zero);
            vh.AddVert(new Vector3(l,y+height),color,Vector2.zero);
            vh.AddVert(new Vector3(r,y+height+rise),color,Vector2.zero);
            vh.AddVert(new Vector3(r,y+rise),color,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!Source||Plain)return;
            var set=Layout();
            var lines=set.lines;var chars=set.characters;
            float scale=1/Source.pixelsPerUnit,em=Source.fontSize;
            for(int n=0;n<Runs.Length;n++)
            {
                var run=Runs[n];float passed=Passed(n);
                if(passed<=0)continue;
                for(int j=0;j<lines.Count;j++)
                {
                    int a=Mathf.Max(run.Start,lines[j].startCharIdx);
                    int b=Mathf.Min(run.End,j+1<lines.Count?lines[j+1].startCharIdx:set.characterCountVisible);
                    b=Mathf.Min(b,Mathf.Min(chars.Count,run.Start+Mathf.CeilToInt(passed)));
                    while(b>a&&char.IsWhiteSpace(printed[b-1]))b--;
                    while(a<b&&char.IsWhiteSpace(printed[a]))a++;
                    if(a>=b)continue;
                    float l=chars[a].cursorPos.x*scale,r=(chars[b-1].cursorPos.x+chars[b-1].charWidth)*scale;
                    // Measured from the type, so the stroke never reaches the line above or below.
                    float middle=(lines[j].topY-lines[j].height*.5f)*scale,foot=middle-em*.5f,pen=Mathf.Max(1.2f,em*.07f);
                    var ink=RGB(Pale?(High?0:0x0d0f12):(High?0xffffff:0xf6ecd4));
                    if(run.Kind=="thing"||run.Kind=="cost")
                    {
                        bool swipe=run.Kind=="thing";
                        Band(vh,l-em*.1f,r+em*.1f,foot-(swipe?em*.02f:0),em*(swipe?.98f:1.02f),swipe?em*.05f:0,RGB(Highlights.Pair(run.Kind,0,High).bg));
                    }
                    else if(run.Kind=="rule")
                    {
                        var red=RGB(Pale?0xa31208:0xff9f84);
                        Band(vh,l,r,foot-pen,pen,0,red);Band(vh,l,r,foot-pen*3,pen,0,red);
                    }
                    else if(run.Kind=="name")Band(vh,l,r,foot-pen,pen,0,ink);
                    else for(float k=l;k<r;k+=6*pen)
                        Band(vh,k,Mathf.Min(r,k+4*pen),foot-pen*1.5f,pen*1.5f,0,RGB(Pale?0x17594d:0x8fd7c4));
                }
            }
        }
    }

    // The marked letters again, on top of the strokes.
    public sealed class InkLetters : MaskableGraphic
    {
        internal InkStrip Strip;
        public override Texture mainTexture=>Strip&&Strip.Source&&Strip.Source.font?
            Strip.Source.font.material.mainTexture:base.mainTexture;
        protected override void OnEnable(){base.OnEnable();Font.textureRebuilt+=Refresh;}
        protected override void OnDisable(){Font.textureRebuilt-=Refresh;base.OnDisable();}
        // The sheet of letters can be laid out again while the page is being drawn, when nothing may be marked for redrawing.
        void Refresh(Font f)
        {
            if(!Strip||!Strip.Source||Strip.Source.font!=f)return;
            if(CanvasUpdateRegistry.IsRebuildingGraphics()||CanvasUpdateRegistry.IsRebuildingLayout()){UpdateGeometry();UpdateMaterial();}
            else SetAllDirty();
        }
        readonly UIVertex[] quad=new UIVertex[4];
        // Marked letters drawn away from their own place. The picture test fails if there are any.
        public static int Strays;
        // This engine leaves the gaps between words out of its list of letter shapes. Older ones kept an empty shape for each.
        static bool Gapless(string s,int count,System.Collections.Generic.IList<UIVertex> verts)
        {
            for(int i=0;i<count;i++)if(char.IsWhiteSpace(s[i]))
                return 4*i+3>=verts.Count||Mathf.Abs(verts[4*i+1].position.x-verts[4*i].position.x)>.01f;
            return false;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!Strip||!Strip.Source)return;
            var t=Strip.Source;
            var set=Strip.Layout();
            var verts=set.verts;
            float scale=1/t.pixelsPerUnit;
            if(verts.Count<4)return;
            Vector2 origin=(Vector2)verts[0].position*scale;
            Vector2 snap=t.PixelAdjustPoint(origin)-origin;
            string words=t.text;var chars=set.characters;
            int count=Mathf.Min(words.Length,set.characterCountVisible);
            bool gapless=Gapless(words,count,verts);
            int seen=0,gaps=0;
            for(int n=0;n<Strip.Runs.Length;n++)
            {
                var run=Strip.Runs[n];
                bool block=!Strip.Plain&&(run.Kind=="thing"||run.Kind=="cost");
                bool bold=Strip.Plain||run.Kind=="name"||run.Kind=="rule";
                if(!block&&!bold)continue;
                Color32 ink=block?InkStrip.RGB(Highlights.Pair(run.Kind,0,Strip.High).fg):(Color32)t.color;
                int end=Mathf.Min(run.End,run.Start+Mathf.CeilToInt(Strip.Passed(n)));
                for(int i=run.Start;i<end&&i<count;i++)
                {
                    if(char.IsWhiteSpace(words[i]))continue;
                    if(gapless)for(;seen<i;seen++)if(char.IsWhiteSpace(words[seen]))gaps++;
                    int at=4*(i-gaps);
                    if(at+3>=verts.Count)break;
                    float centre=(verts[at].position.x+verts[at+1].position.x)*.5f,cell=chars[i].cursorPos.x;
                    if(centre<cell-1||centre>cell+chars[i].charWidth+1)Strays++;
                    for(int p=0;p<4;p++)
                    {
                        var v=verts[at+p];v.position=v.position*scale+(Vector3)snap;
                        if(bold)v.position.x+=Mathf.Max(.65f,t.fontSize*.04f);
                        v.color=ink;quad[p]=v;
                    }
                    vh.AddUIVertexQuad(quad);
                }
            }
        }
    }
}
