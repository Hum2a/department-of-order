using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed partial class Letterpress
    {
        public HighlightMode Ink;
        public RectTransform Type(string line,float x,float y,float w,float h,int px,
            string c,bool bold,bool center,IReadOnlyList<Veyr.Mark> marks)
        {
            var rect=Type(line,x,y,w,h,px,c,bold,center);
            if(Ink==HighlightMode.Off||marks==null||marks.Count==0)return rect;
            var source=rect.GetComponent<Text>();
            var strip=Element<InkStrip>(x,y,w,h,"ffffff");
            var letters=Element<InkLetters>(x,y,w,h,"ffffff");
            strip.Bind(source,marks,Ink,contrast,Pale(x+w/2,y+h/2));
            letters.Bind(strip);
            return rect;
        }
    }

    // These two layers trace the existing Text without modifying its layout or rich text.
    public sealed class InkStrip : MaskableGraphic
    {
        internal Text Source;
        internal Highlights.Run[] Runs;
        internal bool High,Pale,Plain;
        internal int Revision;
        string printed;
        IReadOnlyList<Mark> words;
        Font face;
        int px;
        float density;
        TextAnchor align;
        Vector2 box;
        internal void Bind(Text t,IReadOnlyList<Mark> marks,HighlightMode mode,bool high,bool pale)
        {
            bool plain=mode==HighlightMode.Plain;
            if(Source==t && printed==t.text && words==marks && High==high && Plain==plain &&
                Pale==pale && face==t.font && px==t.fontSize && density==t.pixelsPerUnit &&
                align==t.alignment && box==t.rectTransform.sizeDelta)return;
            Source=t;printed=t.text;words=marks;High=high;Pale=pale;Plain=plain;
            face=t.font;px=t.fontSize;density=t.pixelsPerUnit;align=t.alignment;box=t.rectTransform.sizeDelta;
            Runs=Highlights.Find(printed,words);
            Revision++;SetVerticesDirty();
        }
        internal TextGenerator Layout()
        {
            var gen=Source.cachedTextGenerator;
            gen.Populate(Source.text,Source.GetGenerationSettings(Source.rectTransform.rect.size));
            return gen;
        }
        internal static Color32 RGB(int colour)=>new Color32((byte)(colour>>16),(byte)(colour>>8),(byte)colour,255);
        static void Band(VertexHelper vh,float l,float r,float y,float height,float skew,Color32 color)
        {
            int i=vh.currentVertCount;
            vh.AddVert(new Vector3(l,y),color,Vector2.zero);
            vh.AddVert(new Vector3(l,y+height),color,Vector2.zero);
            vh.AddVert(new Vector3(r,y+height+skew),color,Vector2.zero);
            vh.AddVert(new Vector3(r,y+skew),color,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!Source||Plain||Runs==null)return;
            var gen=Layout();
            var lines=gen.lines;var chars=gen.characters;
            float scale=1/Source.pixelsPerUnit;
            foreach(var run in Runs)
            for(int j=0;j<lines.Count;j++)
            {
                int a=Mathf.Max(run.Start,lines[j].startCharIdx);
                int b=Mathf.Min(run.End,j+1<lines.Count?lines[j+1].startCharIdx:gen.characterCountVisible);
                b=Mathf.Min(b,chars.Count);
                while(b>a&&char.IsWhiteSpace(printed[b-1]))b--;
                while(a<b&&char.IsWhiteSpace(printed[a]))a++;
                if(a>=b)continue;
                float l=chars[a].cursorPos.x*scale,r=(chars[b-1].cursorPos.x+chars[b-1].charWidth)*scale;
                float height=lines[j].height*scale;
                float bottom=lines[j].topY*scale-height;
                float pen=Mathf.Max(1,height*.055f);
                var ink=RGB(Pale?(High?0:0x0d0f12):(High?0xffffff:0xf6ecd4));
                if(run.Kind=="thing"||run.Kind=="cost")
                {
                    int bg=Highlights.Pair(run.Kind,0,High).bg;
                    Band(vh,l-.4f,r+.4f,bottom,height,run.Kind=="thing"?1:0,RGB(bg));
                }
                else if(run.Kind=="rule")
                {
                    var red=RGB(Pale?0xa31208:0xff9f84);
                    Band(vh,l,r,bottom,pen,0,red);Band(vh,l,r,bottom+2*pen,pen,0,red);
                }
                else if(run.Kind=="name")Band(vh,l,r,bottom,pen,0,ink);
                else for(float k=l;k<r;k+=6*pen)
                    Band(vh,k,Mathf.Min(r,k+4*pen),bottom,pen*1.5f,0,RGB(Pale?0x17594d:0x8fd7c4));
            }
        }
    }

    public sealed class InkLetters : MaskableGraphic
    {
        InkStrip strip;
        int revision;
        public override Texture mainTexture=>strip&&strip.Source&&strip.Source.font?
            strip.Source.font.material.mainTexture:base.mainTexture;
        internal void Bind(InkStrip value)
        {
            if(value==strip&&revision==value.Revision)return;
            strip=value;revision=value.Revision;SetAllDirty();
        }
        protected override void OnEnable(){base.OnEnable();Font.textureRebuilt+=Refresh;}
        protected override void OnDisable(){Font.textureRebuilt-=Refresh;base.OnDisable();}
        void Refresh(Font f){if(strip&&strip.Source&&strip.Source.font==f)SetAllDirty();}
        readonly UIVertex[] quad=new UIVertex[4];
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!strip||!strip.Source||strip.Runs==null)return;
            var t=strip.Source;
            var gen=strip.Layout();
            var verts=gen.verts;
            float scale=1/t.pixelsPerUnit;
            if(verts.Count<4)return;
            Vector2 origin=(Vector2)verts[0].position*scale;
            Vector2 snap=t.PixelAdjustPoint(origin)-origin;
            foreach(var run in strip.Runs)
            {
                bool block=!strip.Plain&&(run.Kind=="thing"||run.Kind=="cost");
                bool bold=strip.Plain||run.Kind=="name"||run.Kind=="rule";
                if(!block&&!bold)continue;
                Color32 ink=block?InkStrip.RGB(Highlights.Pair(run.Kind,0,strip.High).fg):
                    InkStrip.RGB(strip.Pale?(strip.High?0:0x0d0f12):(strip.High?0xffffff:0xf6ecd4));
                for(int i=run.Start;i<run.End&&i<gen.characterCountVisible&&4*i+3<verts.Count;i++)
                {
                    for(int p=0;p<4;p++)
                    {
                        var v=verts[4*i+p];v.position=v.position*scale+(Vector3)snap;
                        if(bold)v.position.x+=Mathf.Max(.65f,t.fontSize*.04f);
                        v.color=ink;quad[p]=v;
                    }
                    vh.AddUIVertexQuad(quad);
                }
            }
        }
    }
}
