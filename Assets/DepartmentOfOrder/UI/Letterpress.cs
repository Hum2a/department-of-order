using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed class Letterpress : MonoBehaviour
    {
        // Two inks and one paper. Ochre and green are only used where red already means something else.
        public const string Base="0d0f12", Dim="24282d", Gold="e8ac57", Cream="f6ecd4",
            Teal="8fd7c4", Error="ff9f84", Muted="b4bbb8", Line="4a5055", Red="c4291c", Shade="000000d8";
        readonly List<Graphic> pool=new List<Graphic>();
        readonly List<Rect> hits=new List<Rect>();
        int active;
        RectTransform root,page;
        float jolt;
        public void Shake(float strength)=>jolt=Mathf.Max(jolt,strength);
        // Turn one part of a group about a shared centre, both given in page coordinates.
        public static void Turn(RectTransform r,Vector2 pivot,float degrees,float own)
        {
            if(degrees==0){if(own!=0)r.localRotation=Quaternion.Euler(0,0,own);return;}
            var centre=new Vector2(pivot.x-640,360-pivot.y);
            var spin=Quaternion.Euler(0,0,degrees);
            r.anchoredPosition=centre+(Vector2)(spin*(r.anchoredPosition-centre));
            r.localRotation=spin*Quaternion.Euler(0,0,own);
        }
        Font font;
        public float size=1;
        public bool contrast;
        RectTransform ink, stamp;
        float filedAt;
        bool staticStamp;
        static readonly Vector2[] Burst=MakeBurst();
        static Vector2[] MakeBurst()
        {
            var points=new Vector2[26];
            for(int i=0;i<26;i++)
            {
                float a=i*Mathf.PI/13,r=(i%2==0?1.07f:.9f)+(i*7%5)*.025f;
                points[i]=new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r);
            }
            return points;
        }
        public void Seal(int serial,float time,bool calm,string word="FILED")
        {
            const float x=838,y=43,w=268,h=80;
            ink=Shape(x,y,w,h,Red,System.Array.ConvertAll(Burst,p=>new Vector2(p.x*w/2,p.y*h/2)));
            stamp=Headline(word+" "+serial.ToString("000"),x+34,y+20,w-68,h-40,34,Cream,0,true);
            filedAt=time;staticStamp=calm;
            Impress();
        }
        void Impress()
        {
            float t=staticStamp?1:Mathf.Clamp01((Time.unscaledTime-filedAt)*6);
            float compression=1+1.8f*Mathf.Pow(1-t,3)-.09f*Mathf.Sin(t*Mathf.PI*2)*(1-t);
            stamp.localScale=ink.localScale=Vector3.one*compression;
            stamp.localRotation=ink.localRotation=Quaternion.Euler(0,0,-5-14*(1-t));
        }

        // Pieces arrive from the side and stop dead. Reduced motion and the evidence run draw them at rest.
        struct Mover {public RectTransform part;public Vector2 home,from;public float at,span;}
        readonly List<Mover> movers=new List<Mover>();
        public bool still;
        int leaf;
        float turnedAt=-9,focusAt=-9;
        int lastFocus=-1;
        public void Enter(int page)
        {
            if(leaf==page)return;
            leaf=page;turnedAt=Time.unscaledTime;lastFocus=-1;
        }
        void Move(int first,float dx,float dy,float at,float span)
        {
            if(still||Time.unscaledTime>at+span)return;
            for(int i=first;i<active;i++)
            {
                var m=new Mover {part=pool[i].rectTransform,home=pool[i].rectTransform.anchoredPosition,from=new Vector2(dx,-dy),at=at,span=span};
                movers.Add(m);Pose(m);
            }
        }
        static void Pose(Mover m)
        {
            float t=Mathf.Clamp01((Time.unscaledTime-m.at)/m.span),left=1-t;
            m.part.anchoredPosition=m.home+m.from*(left*left*left-.12f*Mathf.Sin(t*Mathf.PI)*t);
        }

        // A strip of the Ministry's own opinion, thrown across the page and gone.
        RectTransform band,bandUnder,bandWord;
        float bandAt=-9;
        const float BandTime=.5f;
        public bool Moving=>movers.Count>0;
        public bool Shouting=>Time.unscaledTime-bandAt<BandTime;
        public void Shout(string word)
        {
            if(still||!Lettering.Can(word))return;
            if(!band)
            {
                var layer=new GameObject("Shout",typeof(RectTransform),typeof(Canvas));
                layer.transform.SetParent(root,false);
                var c=layer.GetComponent<Canvas>();c.overrideSorting=true;c.sortingOrder=10;
                T Add<T>(string tint,float w,float h) where T:Graphic
                {
                    var g=new GameObject(typeof(T).Name,typeof(RectTransform)).AddComponent<T>();
                    g.transform.SetParent(layer.transform,false);g.raycastTarget=false;
                    g.rectTransform.sizeDelta=new Vector2(w,h);g.color=Tint(tint);return g;
                }
                Cutout Strip(string tint,float h)
                {
                    var g=Add<Cutout>(tint,3000,h);
                    g.Set(new[]{new Vector2(-1500,h*.42f),new Vector2(1500,h*.5f),new Vector2(1500,-h*.4f),new Vector2(-1500,-h*.5f)});return g;
                }
                bandUnder=Strip(Base,232).rectTransform;band=Strip(Red,186).rectTransform;
                bandWord=Add<Lettering>(Cream,1040,140).rectTransform;
            }
            bandWord.GetComponent<Lettering>().Set(word,116,true,1,Tint(Cream),Tint(Base));
            bandAt=Time.unscaledTime;Sweep();
        }
        void Sweep()
        {
            float t=(Time.unscaledTime-bandAt)/BandTime;
            band.parent.gameObject.SetActive(t<1);
            if(t>=1)return;
            float enter=Mathf.Pow(1-Mathf.Clamp01(t/.24f),3),leave=Mathf.Pow(Mathf.Clamp01((t-.72f)/.28f),2);
            void Put(RectTransform r,float along)
            {
                var tilt=Quaternion.Euler(0,0,6);r.localRotation=tilt;
                r.anchoredPosition=(Vector2)(tilt*new Vector2(along,0))+new Vector2(0,-10);
            }
            Put(bandUnder,2900*enter-2900*leave);Put(band,-2900*enter+2900*leave);
            Put(bandWord,-1500*enter+26*t+2100*leave);
        }
        void Update()
        {
            if(jolt>0)
            {
                jolt=Mathf.Max(0,jolt-Time.unscaledDeltaTime*(24+jolt*6));
                float t=Time.unscaledTime;
                page.anchoredPosition=new Vector2(Mathf.Sin(t*83),Mathf.Sin(t*101+1))*jolt;
                page.localRotation=Quaternion.Euler(0,0,Mathf.Sin(t*67)*jolt*.05f);
            }
            for(int i=movers.Count-1;i>=0;i--)
            {
                Pose(movers[i]);
                if(Time.unscaledTime>movers[i].at+movers[i].span)movers.RemoveAt(i);
            }
            if(band&&band.parent.gameObject.activeSelf)Sweep();
            if(stamp&&!staticStamp)
            {
                Impress();
                if(Time.unscaledTime-filedAt>.17f)staticStamp=true;
            }
        }
        public void Init()
        {
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            root=(RectTransform)transform;
            page=(RectTransform)new GameObject("Page",typeof(RectTransform)).transform;
            page.SetParent(root,false);page.sizeDelta=Vector2.zero;
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Hang();
        }
        // A separate layer above the page. Used for scene and doorway fades.
        Image veil;
        public float Veil
        {
            get=>veil.enabled?veil.color.a:0;
            set {float a=Mathf.Clamp01(value);veil.enabled=a>0;veil.color=new Color(.02f,.035f,.047f,a);}
        }
        void Hang()
        {
            var layer=new GameObject("Veil",typeof(RectTransform),typeof(Canvas));
            layer.transform.SetParent(root,false);
            var c=layer.GetComponent<Canvas>();c.overrideSorting=true;c.sortingOrder=20;
            veil=new GameObject("Cloth",typeof(RectTransform)).AddComponent<Image>();
            veil.transform.SetParent(layer.transform,false);veil.raycastTarget=false;
            veil.rectTransform.sizeDelta=new Vector2(3680,1840);Veil=0;
        }
        public void Zone(float x,float y,float w,float h)=>hits.Add(new Rect(x,y,w,h));
        public int Count=>hits.Count;
        Camera Lens{get{var c=GetComponent<Canvas>();return c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera;}}
        // Where on the screen to point for a row or tray.
        public Vector2 Spot(int i)=>RectTransformUtility.WorldToScreenPoint(Lens,root.TransformPoint(hits[i].center.x-640,360-hits[i].center.y,0));
        public int Hit(Vector2 pos)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,pos,Lens,out var local);
            var pixel=new Vector2(640+local.x,360-local.y);
            return hits.FindIndex(r=>r.Contains(pixel));
        }
        public void ResetPage()
        {
            for(int i=0;i<active;i++)pool[i].gameObject.SetActive(false);
            hits.Clear();grounds.Clear();movers.Clear();active=0;stamp=null;faint=null;
        }
        T Element<T>(float x,float y,float w,float h,string tint) where T:Graphic
        {
            T graphic=null;
            for(int j=active;j<pool.Count;j++)
            {
                if(!(pool[j] is T match))continue;
                graphic=match;pool[j]=pool[active];pool[active]=match;break;
            }
            if(!graphic)
            {
                var go=new GameObject(typeof(T).Name,typeof(RectTransform));go.transform.SetParent(page,false);
                graphic=go.AddComponent<T>();pool.Insert(active,graphic);
            }
            active++;
            graphic.gameObject.SetActive(true);graphic.transform.SetAsLastSibling();
            graphic.raycastTarget=false;
            var r=graphic.rectTransform;
            r.localRotation=Quaternion.identity;r.localScale=Vector3.one;
            r.pivot=new Vector2(.5f,.5f);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
            r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x+w/2-640,360-y-h/2);
            graphic.color=Tint(tint);return graphic;
        }
        Color Tint(string tint)
        {
            if(contrast)
            {
                if(tint==Base||tint==Dim)tint="000000";
                else if(tint==Muted||tint==Cream)tint="ffffff";
                else if(tint==Red)tint="a31208";
            }
            ColorUtility.TryParseHtmlString("#"+tint,out var c);return c;
        }

        // What each piece of type is standing on decides whether it is printed dark or light.
        readonly List<(Rect area,bool pale,Color ink)> grounds=new List<(Rect,bool,Color)>();
        void Lay(float x,float y,float w,float h,string tint)
        {
            var c=Tint(tint);
            if(c.a>.6f)grounds.Add((new Rect(x,y,w,h),c.r*.3f+c.g*.59f+c.b*.11f>.52f,c));
        }
        bool Pale(float x,float y)
        {
            for(int i=grounds.Count-1;i>=0;i--)if(grounds[i].area.Contains(new Vector2(x,y)))return grounds[i].pale;
            return false;
        }
        // Evidence runs only. How far each line stands out from what it is printed on, by the usual web measure.
        public bool audit;
        public float Faintest {get;private set;}=99;
        string faint;
        // Lines that folded and came out smaller than they would have been on one line.
        public readonly HashSet<string> Folded=new HashSet<string>();
        static float Light(Color c)
        {
            float L(float v)=>v<=.04045f?v/12.92f:Mathf.Pow((v+.055f)/1.055f,2.4f);
            return .2126f*L(c.r)+.7152f*L(c.g)+.0722f*L(c.b);
        }
        void Weigh(string line,float x,float y,string tint,bool large)
        {
            if(!audit||line.Trim().Length==0)return;
            for(int i=grounds.Count-1;i>=0;i--)
            {
                if(!grounds[i].area.Contains(new Vector2(x,y)))continue;
                float a=Light(Tint(tint)),b=Light(grounds[i].ink),ratio=(Mathf.Max(a,b)+.05f)/(Mathf.Min(a,b)+.05f);
                Faintest=Mathf.Min(Faintest,ratio);
                if(faint==null&&ratio<(large?3:4.5f))faint=$"(faint {ratio:F1}) {line}";
                return;
            }
        }
        static string Printed(string c)=>c==Cream?Base:c==Gold?"9c2216":c==Teal?"17594d":c==Muted?"4b524f":c==Error?"a3170f":c;

        public RectTransform Box(float x,float y,float w,float h,string c)
        {
            Lay(x,y,w,h,c);return Element<Image>(x,y,w,h,c).rectTransform;
        }
        // Any straight-sided piece. Points are measured from its middle.
        public RectTransform Shape(float x,float y,float w,float h,string c,IList<Vector2> points)
        {
            Lay(x,y,w,h,c);
            var cut=Element<Cutout>(x,y,w,h,c);cut.Set(points);return cut.rectTransform;
        }
        static readonly Vector2[] corners=new Vector2[4];
        // A cut slab. Lean pushes the top to the right and the foot to the left. Skew raises the right end.
        public RectTransform Slab(float x,float y,float w,float h,string c,float lean=10,float skew=0)
        {
            float a=w/2,b=h/2;
            corners[0]=new Vector2(-a+lean,b-skew);corners[1]=new Vector2(a+lean,b+skew);
            corners[2]=new Vector2(a-lean,-b+skew*.4f);corners[3]=new Vector2(-a-lean,-b-skew*.4f);
            return Shape(x,y,w,h,c,corners);
        }
        // A piece given by its corners on the page, in order around the edge.
        public RectTransform Poly(string c,params float[] at)
        {
            float x0=at[0],x1=at[0],y0=at[1],y1=at[1];
            for(int i=0;i<at.Length;i+=2){x0=Mathf.Min(x0,at[i]);x1=Mathf.Max(x1,at[i]);y0=Mathf.Min(y0,at[i+1]);y1=Mathf.Max(y1,at[i+1]);}
            var points=new Vector2[at.Length/2];
            for(int i=0;i<points.Length;i++)points[i]=new Vector2(at[i*2]-(x0+x1)/2,(y0+y1)/2-at[i*2+1]);
            return Shape(x0,y0,x1-x0,y1-y0,c,points);
        }
        public void Dots(float x,float y,float w,float h,float pitch,string c)
        {
            if(!contrast)Element<Cutout>(x,y,w,h,c).Print(pitch);
        }
        // Display type in the Ministry's own cut letters. Anything it has no letter for is set plainly.
        public RectTransform Headline(string line,float x,float y,float w,float h,float cap,string c=Cream,float wild=0,bool center=false,float tilt=0,string patch=null)
        {
            if(!Lettering.Can(line))return Type(line,x,y,w,h,Mathf.RoundToInt(cap*1.1f),c,true,center);
            if(Pale(x+w/2,y+h/2))c=Printed(c);
            Weigh(line,x+w/2,y+h/2,c,cap>=18);
            var set=Element<Lettering>(x,y,w,h,c);
            set.Set(line,cap*Mathf.Lerp(1,size,.6f),center,wild,patch==null?default(Color32):(Color32)Tint(patch),Tint(patch==Red?Cream:patch==Cream?Base:Cream));
            set.rectTransform.localRotation=Quaternion.Euler(0,0,tilt);
            return set.rectTransform;
        }
        public RectTransform Type(string line,float x,float y,float w,float h,int px,string c=Cream,bool bold=false,bool center=false)
        {
            if(Pale(x+w/2,y+h/2))c=Printed(c);
            Weigh(line,x+w/2,y+h/2,c,px>=24||(bold&&px>=19));
            var t=Element<Text>(x,y,w,h,c);
            t.font=font;t.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            t.text=line;t.supportRichText=false;t.alignment=center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=10;
            int top=Mathf.RoundToInt(px*size);
            // Left alone, a label a little too long folds in two and shrinks. One line is often larger.
            if(h<2.4f*top&&line.Length*top*.4f>w&&line.IndexOf('\n')<0)
            {
                float one=OneLine(t,top,w)*.985f;
                if(one<top&&one>=h/2.3f)top=Mathf.Max(10,Mathf.FloorToInt(one));
            }
            t.resizeTextMaxSize=top;t.fontSize=top;
            return t.rectTransform;
        }
        // The largest size, up to this one, that keeps the words on one line.
        static float OneLine(Text t,int px,float w)
        {
            var set=t.GetGenerationSettings(Vector2.zero);set.resizeTextForBestFit=false;set.fontSize=px;
            float wide=t.cachedTextGeneratorForLayout.GetPreferredWidth(t.text,set)/t.pixelsPerUnit;
            return wide<=w?px:px*w/wide;
        }
        // The first line that lost characters to its box, and the smallest type in use.
        public string Clipped(out float least)
        {
            least=99;Canvas.ForceUpdateCanvases();
            for(int i=0;i<active;i++)
                if(pool[i] is Lettering l)
                {
                    // Capitals are measured as the type size they would belong to.
                    if(l.Words.Length>0)least=Mathf.Min(least,l.Cap/.72f);
                }
                else if(pool[i] is Text t&&t.isActiveAndEnabled&&t.text.Length>0)
                {
                    var set=t.cachedTextGenerator;
                    least=Mathf.Min(least,set.fontSizeUsedForBestFit/t.pixelsPerUnit);
                    if(set.characterCountVisible<t.text.TrimEnd().Length)return t.text;
                    if(audit&&set.lineCount>1&&t.text.IndexOf('\n')<0&&OneLine(t,t.resizeTextMaxSize,t.rectTransform.rect.width)>set.fontSizeUsedForBestFit/t.pixelsPerUnit+1)Folded.Add(t.text);
                }
            return faint;
        }
        // A live picture in the same retained pool as the type.
        public RectTransform Picture(Texture image,float x,float y,float w,float h)
        {
            var frame=Element<RawImage>(x,y,w,h,"ffffff");
            frame.texture=image;return frame.rectTransform;
        }
        public void Logo(float x,float y,float d)=>Logo(x,y,d,Gold,Base);
        public void Logo(float x,float y,float d,string line,string fill)
        {
            float step=d/8;
            for(int i=0;i<3;i++)
            {
                Box(x,y,d,d,line);Box(x+step/2,y+step/2,d-step,d-step,fill);
                x+=step;y+=step;d-=step*2;
            }
        }
        // Length with the wide gaps around a slash closed up, as the cut letters set it.
        static int Tight(string s)
        {
            int n=0;for(int i=0;i<s.Length;i++)if(s[i]!=' '||(i>0&&s[i-1]!=' '))n++;return n;
        }
        // One line of a crooked menu. The chosen line is red, larger, pushed out and carries an arrow.
        public void Choice(string label,int focus,float x,float y,float w,float h,string hint="",bool allowed=true)
        {
            int n=hits.Count,first=active;hits.Add(new Rect(x,y,w,h));
            bool on=focus==n,pale=Pale(x+w/2,y+h/2);
            float lean=Mathf.Min(9,h*.17f),skew=Mathf.Min(2.4f,h*.05f)*(n%2==0?1:-1);
            string ink=on||allowed?Cream:Error;
            if(on)
            {
                Slab(x-7,y+5,w+9,h,pale?Base:Cream,lean,-skew);
                Slab(x-4,y-1,w+10,h+1,Red,lean,skew*1.5f);
                Slab(x+4,y+h*.1f,46,h*.8f,Cream,lean*.8f);
                Headline(">",x+12,y+h*.24f,30,h*.52f,h*.5f,Red,0,true);
            }
            else
            {
                Slab(x,y,w,h,pale?Base:Dim,lean,skew);
                Slab(x+3,y+h*.1f,5,h*.8f,allowed?Red:Line,lean*.8f);
                Headline((n+1).ToString("00"),x+14,y+h*.26f,36,h*.48f,Mathf.Min(15,h*.42f),Muted,0,true);
            }
            if(hint.Length==0&&h>=40&&Tight(label)<=34&&Lettering.Can(label))
                Headline(label,x+66,y+4,w-82,h-8,Mathf.Min(24,h*.46f)*(on?1.12f:1),ink);
            else Type(label,x+66,y,w-80,hint.Length==0?h:h*.56f,21,ink,true);
            if(hint.Length!=0) Type(hint,x+66,y+h*.5f,w-84,h*.43f,17,on?Cream:allowed?Teal:Error);
            if(on)
            {
                if(lastFocus!=n){if(lastFocus>=0)focusAt=Time.unscaledTime;lastFocus=n;}
                Move(first,-26,0,focusAt,.11f);
            }
            Move(first,-150-n*34,0,turnedAt+.02f*n,.2f);
        }
        // Red cut through the dark, with the seal of the office where a kinder game would put a star.
        public void Backdrop(string veil=Shade)
        {
            Box(-1200,-560,3680,1840,veil);
            int first=active;
            Shape(-900,-300,3080,1320,Red,new[]{new Vector2(-1540,-330),new Vector2(1540,560),new Vector2(1540,170),new Vector2(-1540,-560)});
            Dots(1010,-40,420,330,17,"0d0f1270");
            Move(first,-700,240,turnedAt,.22f);
        }
        static readonly Vector2[] sheet=new Vector2[34];
        // The page itself. Three sides are cut and the last was torn off a pad nobody ordered.
        public void Sheet(float x,float y,float w,float h,string c=Cream)
        {
            float a=w/2,b=h/2;
            Vector2[] Trim(float grow)
            {
                sheet[0]=new Vector2(-a+4,b-7);sheet[1]=new Vector2(a+12,b+9);
                for(int i=0;i<32;i++)
                {
                    float u=i/31f;
                    sheet[i+2]=new Vector2(Mathf.Lerp(a+3,-a-10,u),-b-3+(i*13%7)*1.7f+(i%2==0?0:4)+u*5+grow);
                }
                return sheet;
            }
            Shape(x-13,y+13,w,h,Base,Trim(0));
            Shape(x,y,w,h,c,Trim(0));
        }
        public void Paper(string kicker,string title,string body,float bodyHeight=143,bool stamped=false)
        {
            Backdrop();
            int first=active;
            Sheet(142,45,996,638);
            Logo(1046,585,72,"d9ccae","f6ecd4");
            Slab(176,64,644,34,Red,7,1);
            Type(kicker,192,65,612,32,17,Cream,true);
            Move(first,190,30,turnedAt,.17f);
            first=active;
            Slab(113,113,992,76,Red,12,5);Slab(120,107,992,76,Base,12,5);
            // A stamp lands on the right of the title, so the words make room for it.
            Headline(title,186,114,stamped?640:890,62,46,Cream,1,false,.55f,Red);
            Move(first,-420,0,turnedAt+.03f,.19f);
            if(body.Length>0)Type(body,186,192,902,bodyHeight,24);
        }
        public void Foot(string label) => Type(label,186,609,850,42,17,Muted);
        // A dark slip with a red edge, for a line that has to be read over the room.
        public void Slip(float x,float y,float w,float h,string edge=Red,string fill=Base)
        {
            float lean=Mathf.Min(9,h*.14f);
            Slab(x-5,y+5,w,h,edge,lean);Slab(x,y,w,h,fill,lean);
        }
    }
}
