using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed partial class Letterpress : MonoBehaviour
    {
        // Two inks and one paper. Ochre and green are only used where red already means something else.
        public const string Base="0d0f12", Dim="24282d", Gold="e8ac57", Cream="f6ecd4",
            Teal="8fd7c4", Error="ff9f84", Muted="b4bbb8", Line="4a5055", Red="c4291c", Shade="000000d8";
        // One shared reading scale (1280x720 reference pixels before user scale).
        public const int ScaleCaption=15, ScaleLabel=17, ScaleNumber=18, ScaleChoice=21, ScaleBody=23, ScaleDisplay=36;
        // A strip of effects in a narrow column. Lines break between effects, never inside one.
        public static string Fold(string strip,int width)
        {
            var lines=new System.Text.StringBuilder();int run=0;
            foreach(var part in strip.Split(new[]{"  "},System.StringSplitOptions.RemoveEmptyEntries))
            {
                string item=part.Trim();if(item.Length==0)continue;
                if(run>0&&run+3+item.Length>width){lines.Append('\n');run=0;}
                if(run>0){lines.Append(" / ");run+=3;}
                lines.Append(item);run+=item.Length;
            }
            return lines.ToString();
        }
        static bool OnScale(int px)=>px==ScaleCaption||px==ScaleLabel||px==ScaleNumber||px==ScaleChoice||px==ScaleBody||px==ScaleDisplay;
        // A drawing grows and shrinks to fit its page. Its lettering takes the nearest reading size, the smaller of two.
        public static int Nearest(float px)
        {
            int best=ScaleCaption;
            foreach(int size in new[]{ScaleLabel,ScaleNumber,ScaleChoice,ScaleBody,ScaleDisplay})if(Mathf.Abs(size-px)<Mathf.Abs(best-px))best=size;
            return best;
        }
        public readonly struct StatChip
        {
            public readonly string text;public readonly bool gain,big,warn;
            public StatChip(string text,bool gain,bool big=false,bool warn=false){this.text=text;this.gain=gain;this.big=big;this.warn=warn;}
        }
        List<Graphic> pool=new List<Graphic>();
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
        Font font,heavy;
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
            float t=staticStamp?1:Mathf.Clamp01((Lettering.Now-filedAt)*6);
            float compression=1+1.8f*Mathf.Pow(1-t,3)-.09f*Mathf.Sin(t*Mathf.PI*2)*(1-t);
            stamp.localScale=ink.localScale=Vector3.one*compression;
            stamp.localRotation=ink.localRotation=Quaternion.Euler(0,0,-5-14*(1-t));
        }

        // Pieces arrive from the side and stop dead. Reduced motion and the evidence run draw them at rest.
        struct Mover {public RectTransform part;public Vector2 home,from;public float at,span;}
        readonly List<Mover> movers=new List<Mover>();
        public bool still;
        const float TurnTime=.24f,LeaveTime=.17f,HitPause=.05f,FocusTime=.15f;
        int leaf=int.MinValue,heading;
        bool room,travelled;
        float turnedAt=-9,leftAt=-9,focusAt=-9,pressedAt=-9,changedAt=-9;
        int lastFocus=-1,priorFocus=-1;
        Rect cursor;
        Vector2 cursorFrom;
        string lastLabel;
        // Two pages, so one can be thrown out while the next swings in.
        RectTransform old;
        List<Graphic> oldPool=new List<Graphic>();
        int oldActive;
        readonly List<(int first,int label,int end)> rows=new List<(int,int,int)>();
        int chosen=-1;
        // A new page. Way is 1 for onwards and -1 for back. The room itself only settles in. True if anything turned.
        public bool Enter(int id,int way=1,bool bare=false)
        {
            FinishPage();
            if(leaf==id)return false;
            leaf=id;heading=way;room=bare;travelled=false;lastFocus=priorFocus=-1;lastLabel=null;focusAt=changedAt=-9;
            float now=Lettering.Now;
            Discard();
            if(!still&&active>0)
            {
                bool hit=now-pressedAt<.03f&&chosen>=0&&chosen<rows.Count;
                if(hit)
                {
                    // The chosen line turns inside out for a moment before everything goes.
                    var r=rows[chosen];
                    pool[r.first+1].color=Tint(Cream);pool[r.first+2].color=Tint(Red);pool[r.first+3].color=Tint(Cream);
                    for(int i=r.label;i<r.end;i++)pool[i].color=Tint(Red);
                }
                (page,old)=(old,page);(pool,oldPool)=(oldPool,pool);(active,oldActive)=(oldActive,active);
                page.SetSiblingIndex(old.GetSiblingIndex());old.SetSiblingIndex(1);
                leftAt=now+(hit?HitPause:0);turnedAt=leftAt;
            }
            else turnedAt=now;
            Turned++;Swing();return true;
        }
        public int Turned {get;private set;}
        public float Began=>turnedAt;
        // Whatever belongs between the backdrop and the paper.
        public Action Dress;
        void Discard()
        {
            for(int i=0;i<oldActive;i++)oldPool[i].gameObject.SetActive(false);
            oldActive=0;leftAt=-9;
        }
        // Where both pages are this instant.
        void Swing()
        {
            float now=Lettering.Now,t=still?1:Mathf.Clamp01((now-turnedAt)/TurnTime),left=1-t;
            float swing=left*left*left-.05f*Mathf.Sin(t*Mathf.PI)*t;
            var at=room?new Vector2(0,46*swing):new Vector2(heading*1400*swing,-26*swing);
            float lean=room?0:-heading*6*swing;
            if(jolt>0)
            {
                at+=new Vector2(Mathf.Sin(now*83),Mathf.Sin(now*101+1))*jolt;
                lean+=Mathf.Sin(now*67)*jolt*.05f;
            }
            page.anchoredPosition=at;page.localRotation=Quaternion.Euler(0,0,lean);
            page.GetComponent<CanvasGroup>().alpha=still||now>=turnedAt&&!room?1:Mathf.Clamp01((now-turnedAt)/.06f);
            if(oldActive==0)return;
            float u=Mathf.Clamp01((now-leftAt)/LeaveTime);
            if(u>=1){Discard();return;}
            float away=u*u*(.35f+.65f*u);int side=heading;
            old.anchoredPosition=new Vector2(-side*1350*away,-90*away);
            old.localRotation=Quaternion.Euler(0,0,side*7*away);
            old.GetComponent<CanvasGroup>().alpha=1;
        }
        // The dark behind the page. It stays put while pages come and go.
        Image cloth;
        Color wanted;
        void Darken()
        {
            if(cloth.color==wanted)return;
            float t=still?1:1-Mathf.Exp(-20*Time.unscaledDeltaTime);
            var c=Color.Lerp(cloth.color,wanted,t);
            if(Mathf.Abs(c.a-wanted.a)<.01f)c=wanted;
            cloth.color=c;cloth.enabled=c.a>0;
        }
        // A choice was made. The line takes the blow even if the page stays.
        public void Press()=>pressedAt=Lettering.Now;
        public int Mark=>active;
        public void Slide(int first,float dx,float dy,float at,float span)=>Move(first,active,dx,dy,at,span);
        void Move(int first,float dx,float dy,float at,float span)=>Move(first,active,dx,dy,at,span);
        void Move(int first,int end,float dx,float dy,float at,float span)
        {
            if(still||Lettering.Now>at+span)return;
            for(int i=first;i<end;i++)
            {
                var m=new Mover {part=pool[i].rectTransform,home=pool[i].rectTransform.anchoredPosition,from=new Vector2(dx,-dy),at=at,span=span};
                movers.Add(m);Pose(m);
            }
        }
        static float Ease(float t){float left=1-t;return left*left*left-.12f*Mathf.Sin(t*Mathf.PI)*t;}
        static void Pose(Mover m)=>m.part.anchoredPosition=m.home+m.from*Ease(Mathf.Clamp01((Lettering.Now-m.at)/m.span));
        // Letters that are still hopping are cut again each frame.
        readonly List<Lettering> hopping=new List<Lettering>();
        void Hop(int first,int end,float at,float height)
        {
            if(still)return;
            for(int i=first;i<end;i++)if(pool[i] is Lettering l&&l.Hop(at,height))hopping.Add(l);
        }
        RectTransform arrow;
        Vector2 arrowHome;
        bool raise;
        void LateUpdate()
        {
            FinishPage();
            // The travelling bar passes over its neighbours, not under them.
            if(raise&&chosen>=0&&chosen<rows.Count)for(int i=rows[chosen].first;i<rows[chosen].end;i++)pool[i].transform.SetAsLastSibling();
            raise=false;
        }

        // A strip of the Ministry's own opinion, thrown across the page and gone.
        RectTransform band,bandUnder,bandWord;
        float bandAt=-9;
        const float BandTime=.5f;
        public bool Moving=>movers.Count>0||oldActive>0||(!still&&Lettering.Now<turnedAt+TurnTime);
        public bool Shouting=>Lettering.Now-bandAt<BandTime;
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
            bandAt=Lettering.Now;Sweep();
        }
        void Sweep()
        {
            float t=(Lettering.Now-bandAt)/BandTime;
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
            }
            Swing();Darken();
            for(int i=movers.Count-1;i>=0;i--)
            {
                Pose(movers[i]);
                if(Lettering.Now>movers[i].at+movers[i].span)movers.RemoveAt(i);
            }
            for(int i=hopping.Count-1;i>=0;i--)
            {
                hopping[i].SetVerticesDirty();
                if(!hopping[i].Hopping)hopping.RemoveAt(i);
            }
            // The arrow never quite sits still.
            if(arrow&&!still&&!Moving)arrow.anchoredPosition=arrowHome+new Vector2(4*Mathf.Pow(Mathf.Abs(Mathf.Sin(Lettering.Now*3.6f)),6),0);
            if(band&&band.parent.gameObject.activeSelf)Sweep();
            if(stamp&&!staticStamp)
            {
                Impress();
                if(Lettering.Now-filedAt>.17f)staticStamp=true;
            }
        }
        public void Init()
        {
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            root=(RectTransform)transform;
            cloth=new GameObject("Dim",typeof(RectTransform)).AddComponent<Image>();
            cloth.transform.SetParent(root,false);cloth.raycastTarget=false;cloth.enabled=false;cloth.color=wanted=Color.clear;
            cloth.rectTransform.sizeDelta=new Vector2(3680,1840);
            RectTransform Page()
            {
                var p=(RectTransform)new GameObject("Page",typeof(RectTransform),typeof(CanvasGroup)).transform;
                p.SetParent(root,false);p.sizeDelta=Vector2.zero;return p;
            }
            old=Page();page=Page();
            font=Resources.Load<Font>("Type/IBMPlexMono-Regular");heavy=Resources.Load<Font>("Type/IBMPlexMono-Bold");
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
        // A region owns its own Canvas. Register zones on the parent, in page coordinates.
        readonly Dictionary<Graphic,Letterpress> regions=new Dictionary<Graphic,Letterpress>();
        public int Live(Action<Letterpress> draw)
        {
            int id=active;float kept=across;across=0;
            var anchor=Element<RawImage>(0,0,1280,720,"00000000",0,true);across=kept;
            if(!regions.TryGetValue(anchor,out var local))
            {
                var node=new GameObject("Live",typeof(RectTransform),typeof(Canvas));
                node.transform.SetParent(anchor.transform,false);
                local=node.AddComponent<Letterpress>();local.enabled=false;
                local.page=local.root=(RectTransform)node.transform;
                local.font=font;local.heavy=heavy;
                regions.Add(anchor,local);
            }
            local.page.anchoredPosition=Vector2.zero;local.page.localRotation=Quaternion.identity;local.page.localScale=Vector3.one;
            UpdateLive(id,draw);
            return id;
        }
        // The sheet a region is drawn on, for moving all of it at once.
        public RectTransform Region(int id)=>id>=0&&id<active&&regions.TryGetValue(pool[id],out var local)?local.page:null;
        public bool UpdateLive(int id,Action<Letterpress> draw)
        {
            if(id<0||id>=active||!regions.TryGetValue(pool[id],out var local))return false;
            local.contrast=contrast;local.size=size;local.still=still;local.audit=audit;
            local.ResetPage();local.grounds.AddRange(grounds);
            draw(local);local.FinishPage();
            if(local.Stats.Canvases>0)dirty=true;
            return true;
        }
        public void Zone(float x,float y,float w,float h)=>hits.Add(new Rect(x+across,y,w,h));
        public int Count=>hits.Count;
        Camera Lens{get{var c=GetComponent<Canvas>();return c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera;}}
        // Where on the screen to point for a row or tray.
        public Vector2 Spot(int i)=>RectTransformUtility.WorldToScreenPoint(Lens,page.TransformPoint(hits[i].center.x-640,360-hits[i].center.y,0));
        public int Hit(Vector2 pos)
        {
            // Rows are pressed where they are seen, even while the page is still arriving.
            RectTransformUtility.ScreenPointToLocalPointInRectangle(page,pos,Lens,out var local);
            var pixel=new Vector2(640+local.x,360-local.y);
            for(int i=0;i<hits.Count;i++)if(hits[i].Contains(pixel))return i;
            return -1;
        }
        public readonly PageLedger Stats=new PageLedger();
        int previous;
        bool pending,created,dirty;
        void Dirty(){if(pending)dirty=true;}
        void CommitPiece()
        {
            if(plate){plate.End();plate=null;}
            if(!pending)return;
            Stats.Piece(created,dirty);
            pending=false;
        }
        public void FinishPage()
        {
            CommitPiece();
            for(int i=active;i<previous;i++)
            {
                if(!pool[i].gameObject.activeSelf)continue;
                pool[i].gameObject.SetActive(false);
                Stats.Canvases=1;
            }
            previous=0;
        }
        public void ResetPage()
        {
            FinishPage();previous=active;Stats.Begin(size);
            hits.Clear();grounds.Clear();movers.Clear();hopping.Clear();rows.Clear();
            active=0;across=0;bake=false;spin=0;chosen=-1;stamp=arrow=null;faint=null;offScale=null;wanted=new Color(wanted.r,wanted.g,wanted.b,0);
            if(still)Discard();
        }
        // Moves everything drawn after it sideways, rows and all. A new page starts at nought.
        public float across;
        T Element<T>(float x,float y,float w,float h,string tint,float tilt=0,bool region=false) where T:Graphic
        {
            CommitPiece();x+=across;
            T graphic=null;
            for(int j=active;j<pool.Count;j++)
            {
                if(!(pool[j] is T match)||regions.ContainsKey(match)!=region)continue;
                graphic=match;pool[j]=pool[active];pool[active]=match;
                // A spare from storage trades places with a piece that may still be showing. That one has to be put away too.
                if(active<previous&&j>=previous)previous=j+1;
                break;
            }
            created=!graphic;pending=true;dirty=false;
            if(!graphic)
            {
                var go=new GameObject(typeof(T).Name,typeof(RectTransform));go.transform.SetParent(page,false);
                graphic=go.AddComponent<T>();pool.Insert(active,graphic);
                graphic.RegisterDirtyVerticesCallback(Dirty);
                if(active<previous)previous++;
            }
            if(!graphic.gameObject.activeSelf){graphic.gameObject.SetActive(true);dirty=true;}
            if(graphic.transform.GetSiblingIndex()!=active){graphic.transform.SetSiblingIndex(active);dirty=true;}
            active++;
            if(graphic.raycastTarget)graphic.raycastTarget=false;
            var r=graphic.rectTransform;
            var rotation=Quaternion.Euler(0,0,tilt);
            if(r.localRotation!=rotation){r.localRotation=rotation;dirty=true;}
            if(r.localScale!=Vector3.one){r.localScale=Vector3.one;dirty=true;}
            var middle=new Vector2(.5f,.5f);
            if(r.pivot!=middle)r.pivot=middle;
            if(r.anchorMin!=middle)r.anchorMin=middle;
            if(r.anchorMax!=middle)r.anchorMax=middle;
            var extent=new Vector2(w,h);
            var at=new Vector2(x+w/2-640,360-y-h/2);
            if(r.sizeDelta!=extent){r.sizeDelta=extent;dirty=true;}
            if(r.anchoredPosition!=at){r.anchoredPosition=at;dirty=true;}
            var ink=Tint(tint);
            if(graphic.color!=ink){graphic.color=ink;dirty=true;}
            return graphic;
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
            if(c.a>.6f)grounds.Add((new Rect(x+across,y,w,h),c.r*.3f+c.g*.59f+c.b*.11f>.52f,c));
        }
        bool Pale(float x,float y)
        {
            x+=across;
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
            x+=across;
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
            Lay(x,y,w,h,c);
            if(bake)
            {
                float a=w/2,b=h/2;
                corners[0]=new Vector2(-a,b);corners[1]=new Vector2(a,b);corners[2]=new Vector2(a,-b);corners[3]=new Vector2(-a,-b);
                Press(x,y,w,h,c,corners);return null;
            }
            return Element<Image>(x,y,w,h,c,spin).rectTransform;
        }
        // Any straight-sided piece. Points are measured from its middle.
        public RectTransform Shape(float x,float y,float w,float h,string c,IList<Vector2> points)
        {
            Lay(x,y,w,h,c);
            if(bake){Press(x,y,w,h,c,points);return null;}
            var cut=Element<Cutout>(x,y,w,h,c,spin);cut.Set(points);return cut.rectTransform;
        }
        static readonly Vector2[] corners=new Vector2[4];
        // While this is set, cut pieces go onto one shared plate and nothing is handed back. Type still stands on its own.
        public bool bake;
        // Turns each piece about its own middle.
        public float spin;
        Plate plate;
        void Press(float x,float y,float w,float h,string c,IList<Vector2> points)
        {
            if(!plate){var next=Element<Plate>(-across,0,1280,720,"ffffff");next.Begin();plate=next;}
            plate.Add(points,new Vector2(x+across+w/2-640,360-y-h/2),spin,Tint(c));
        }
        // Says what a piece of type stands on, where the shape under it is not a plain box.
        public void Ground(float x,float y,float w,float h,string c)=>Lay(x,y,w,h,c);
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
            using var cost=Frames.Mark("page.headline");
            var set=Element<Lettering>(x,y,w,h,c,tilt);
            set.Set(line,cap*Mathf.Lerp(1,size,.6f),center,wild,patch==null?default(Color32):(Color32)Tint(patch),Tint(patch==Red?Cream:patch==Cream?Base:Cream));
            return set.rectTransform;
        }
        // The wide gaps between items were set for a face with narrow spaces. In typewriter letters they are twice as wide.
        public static string Closed(string line)
        {
            if(line.IndexOf("   ",StringComparison.Ordinal)<0)return line;
            var kept=new System.Text.StringBuilder(line.Length);
            for(int i=0;i<line.Length;)
            {
                if(line[i]!=' '){kept.Append(line[i++]);continue;}
                int n=0;while(i<line.Length&&line[i]==' '){n++;i++;}
                kept.Append(' ',n<3?n:Mathf.Min(3,n/2));
            }
            return kept.ToString();
        }
        // Rows of short items, which are meant to stay on one line.
        readonly HashSet<string> strips=new HashSet<string>();
        string offScale;
        public RectTransform Type(string line,float x,float y,float w,float h,int px,string c=Cream,bool bold=false,bool center=false)
        {
            string set=Closed(line);
            if(audit&&!ReferenceEquals(set,line)&&h<2.4f*px*size)strips.Add(set);
            if(audit&&offScale==null&&!OnScale(px))offScale=$"(off-scale {px}) {set}";
            line=set;
            bool pale=Pale(x+w/2,y+h/2);
            if(pale)c=Printed(c);
            Weigh(line,x+w/2,y+h/2,c,px>=24||(bold&&px>=19));
            var t=Element<Text>(x,y,w,h,c);
            t.font=bold?heavy:font;t.lineSpacing=.9f;
            t.text=line;t.supportRichText=false;t.alignment=center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
            int top=Mathf.RoundToInt(px*size);
            int requested=top;
            float density=t.pixelsPerUnit;
            if(Stats.Known(line,w,h,requested,bold,density,out int known))
            {
                if(t.fontSize!=known)t.fontSize=known;
                if(t.resizeTextForBestFit)t.resizeTextForBestFit=false;
                t.resizeTextMaxSize=requested;
                Highlight(t,x,y,w,h,pale);
                return t.rectTransform;
            }
            using var cost=Frames.Mark("page.fit");
            // Left alone, a label a little too long folds in two and shrinks. One line is often larger.
            if(h<2.4f*top&&line.Length*top*.4f>w&&line.IndexOf('\n')<0)
            {
                float one=OneLine(t,top,w)*.985f;
                if(one<top&&one>=h/2.3f)top=Mathf.Max(10,Mathf.FloorToInt(one));
            }
            var settings=t.GetGenerationSettings(t.rectTransform.rect.size);
            settings.fontSize=top;
            settings.resizeTextForBestFit=true;
            settings.resizeTextMinSize=10;settings.resizeTextMaxSize=top;
            var layout=t.cachedTextGeneratorForLayout;
            int fit=top;
            if(line.Length>0 && layout.Populate(line,settings) && layout.fontSizeUsedForBestFit>0)
                fit=Mathf.Clamp(Mathf.RoundToInt(layout.fontSizeUsedForBestFit/density),10,top);
            t.resizeTextForBestFit=false;t.resizeTextMaxSize=requested;t.fontSize=fit;
            Stats.Remember(line,w,h,requested,bold,density,fit);
            Highlight(t,x,y,w,h,pale);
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
        // The sheets of letters Unity has drawn so far.
        public string Sheets
        {
            get
            {
                string Sheet(Font f){var t=f.material.mainTexture;return t?t.width+"x"+t.height:"none";}
                return "regular "+Sheet(font)+", bold "+Sheet(heavy);
            }
        }
        public string Clipped(out float least)
        {
            FinishPage();
            least=99;Canvas.ForceUpdateCanvases();
            for(int i=active;i<pool.Count;i++)if(pool[i].gameObject.activeSelf)return "(left over from another page) "+pool[i].name+" "+pool[i].rectTransform.sizeDelta;
            for(int i=0;i<active;i++)
                if(pool[i] is Lettering l)
                {
                    // Capitals are measured as the type size they would belong to.
                    if(l.Words.Length>0)least=Mathf.Min(least,l.Cap/.72f);
                }
                else if(pool[i] is Text t&&t.isActiveAndEnabled&&t.text.Length>0)
                {
                    var set=t.cachedTextGenerator;
                    least=Mathf.Min(least,t.fontSize);
                    if(set.characterCountVisible<t.text.TrimEnd().Length)return t.text;
                    if(audit&&set.lineCount>1&&strips.Contains(t.text))return "(row broke in two) "+t.text;
                    if(audit&&set.lineCount>1&&t.text.IndexOf('\n')<0&&OneLine(t,t.resizeTextMaxSize,t.rectTransform.rect.width)>t.fontSize+1)Folded.Add(t.text);
                }
            for(int i=0;i<active;i++)if(regions.TryGetValue(pool[i],out var local))
            {
                var error=local.Clipped(out float smallest);least=Mathf.Min(least,smallest);
                if(error!=null)return error;
            }
            if(offScale!=null)return offScale;
            return faint;
        }
        // A live picture in the same retained pool as the type.
        public RectTransform Picture(Texture image,float x,float y,float w,float h)
        {
            var frame=Element<RawImage>(x,y,w,h,"ffffff");
            if(frame.texture!=image){frame.texture=image;dirty=true;}return frame.rectTransform;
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
        // Poster letters get the same single-gap cleanup as IBM Plex Mono.
        static string TightText(string s)
        {
            if(s.IndexOf("  ",System.StringComparison.Ordinal)<0)return s;
            var b=new System.Text.StringBuilder(s.Length);
            bool sp=false;
            for(int i=0;i<s.Length;i++)
            {
                if(s[i]==' '){if(!sp){b.Append(' ');sp=true;}}
                else {b.Append(s[i]);sp=false;}
            }
            return b.ToString();
        }
        // One line of a crooked menu. The chosen line is red, larger, pushed out and carries an arrow.
        public void Choice(string label,int focus,float x,float y,float w,float h,string hint="",bool allowed=true)
        {
            int n=hits.Count,first=active;hits.Add(new Rect(x+across,y,w,h));
            bool on=focus==n,pale=Pale(x+w/2,y+h/2);
            float lean=Mathf.Min(9,h*.17f),skew=Mathf.Min(2.4f,h*.05f)*(n%2==0?1:-1);
            float now=Lettering.Now;
            if(focus!=lastFocus)
            {
                if(lastFocus>=0)
                {
                    // Set off from wherever the bar has got to, not from where it was going.
                    cursorFrom=cursor.position+cursorFrom*(now<focusAt+FocusTime?Ease((now-focusAt)/FocusTime):0);
                    focusAt=now;priorFocus=lastFocus;travelled=true;
                }
                lastFocus=focus;lastLabel=null;
            }
            void Plain()
            {
                Slab(x,y,w,h,pale?Base:Dim,lean,skew);
                Slab(x+3,y+h*.1f,5,h*.8f,allowed?Red:Line,lean*.8f);
                Headline((n+1).ToString("00"),x+14,y+h*.26f,36,h*.48f,Mathf.Min(15,h*.42f),Muted,0,true);
            }
            // The line keeps its plate until the bar gets there. Its words are already on the move.
            if(on&&!still&&now<focusAt+FocusTime&&now>=turnedAt+.25f+.022f*Mathf.Min(n,18)){Plain();first=active;}
            if(on)
            {
                Slab(x-7,y+5,w+9,h,pale?Base:Cream,lean,-skew);
                Slab(x-4,y-1,w+10,h+1,Red,lean,skew*1.5f);
                Slab(x+4,y+h*.1f,46,h*.8f,Cream,lean*.8f);
                arrow=Headline(">",x+12,y+h*.24f,30,h*.52f,h*.5f,Red,0,true);arrowHome=arrow.anchoredPosition;
            }
            else Plain();
            int words=active;dry=true;Words(on);dry=false;
            void Words(bool lit)
            {
                string tone=lit||allowed?Cream:Error;
                string poster=TightText(label);
                if(hint.Length==0&&h>=40&&Tight(label)<=34&&Lettering.Can(poster))
                    Headline(poster,x+66,y+4,w-82,h-8,Mathf.Min(24,h*.46f)*(lit?1.12f:1),tone);
                else Type(label,x+66,y,w-80,hint.Length==0?h:h*.56f,ScaleChoice,tone,true);
                if(hint.Length!=0) Type(hint,x+66,y+h*.5f,w-84,h*.43f,ScaleLabel,lit?Cream:allowed?Teal:Error);
            }
            rows.Add((first,words,active));
            if(on)
            {
                chosen=n;
                if(travelled){cursorFrom-=new Vector2(x,y);travelled=false;}
                cursor=new Rect(x,y,w,h);
                if(lastLabel!=null&&lastLabel!=label)changedAt=now;
                lastLabel=label;
            }
            // One movement at a time. Arriving wins, then travelling, then a changed value or a press.
            float due=turnedAt+.05f+.022f*Mathf.Min(n,18);
            if(now<due+.2f){Move(first,-190-n*38,0,due,.2f);if(on)Hop(words,active,due,.5f);}
            else if(on&&now<focusAt+FocusTime)
            {
                Move(first,words,cursorFrom.x,cursorFrom.y,focusAt,FocusTime);
                Move(words,active,-30,0,focusAt,FocusTime);Hop(words,active,focusAt,.42f);raise=!still;
            }
            else if(on&&now<Mathf.Max(changedAt,pressedAt)+.14f)
            {
                float at=Mathf.Max(changedAt,pressedAt);
                Move(first,active,at==pressedAt?22:9,0,at,.14f);Hop(words,active,at,.42f);
            }
            else if(n==priorFocus)Move(first,24,0,focusAt,FocusTime);
        }
        // Red cut through the dark, with the seal of the office where a kinder game would put a star.
        public void Backdrop(string veil=Shade)
        {
            Lay(-1200,-560,3680,1840,veil);wanted=Tint(veil);
            if(cloth.color.a==0)cloth.color=new Color(wanted.r,wanted.g,wanted.b,0);
            if(still){cloth.color=wanted;cloth.enabled=true;}
            int first=active;float kept=across;across=0;
            Shape(-900,-300,3080,1320,Red,new[]{new Vector2(-1540,-330),new Vector2(1540,560),new Vector2(1540,170),new Vector2(-1540,-560)});
            Dots(1010,-40,420,330,17,"0d0f1270");
            across=kept;
            Move(first,-700,240,turnedAt,.22f);
            Dress?.Invoke();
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
        // Crisp stat chips under a choice: arrow + sign + colour so size and direction read at a glance.
        public void ChoiceChips(string label,int focus,float x,float y,float w,float h,IList<StatChip> chips,string note="",bool allowed=true)
        {
            int n=hits.Count,first=active;hits.Add(new Rect(x+across,y,w,h));
            bool on=focus==n,pale=Pale(x+w/2,y+h/2);
            float lean=Mathf.Min(9,h*.17f),skew=Mathf.Min(2.4f,h*.05f)*(n%2==0?1:-1);
            float now=Lettering.Now;
            if(focus!=lastFocus)
            {
                if(lastFocus>=0)
                {
                    cursorFrom=cursor.position+cursorFrom*(now<focusAt+FocusTime?Ease((now-focusAt)/FocusTime):0);
                    focusAt=now;priorFocus=lastFocus;travelled=true;
                }
                lastFocus=focus;lastLabel=null;
            }
            void Plain()
            {
                Slab(x,y,w,h,pale?Base:Dim,lean,skew);
                Slab(x+3,y+h*.1f,5,h*.8f,allowed?Red:Line,lean*.8f);
                Headline((n+1).ToString("00"),x+14,y+h*.22f,36,h*.42f,Mathf.Min(15,h*.38f),Muted,0,true);
            }
            if(on&&!still&&now<focusAt+FocusTime&&now>=turnedAt+.25f+.022f*n){Plain();first=active;}
            if(on)
            {
                Slab(x-7,y+5,w+9,h,pale?Base:Cream,lean,-skew);
                Slab(x-4,y-1,w+10,h+1,Red,lean,skew*1.5f);
                Slab(x+4,y+h*.1f,46,h*.8f,Cream,lean*.8f);
                arrow=Headline(">",x+12,y+h*.22f,30,h*.46f,h*.44f,Red,0,true);arrowHome=arrow.anchoredPosition;
            }
            else Plain();
            int words=active;dry=true;
            string tone=on||allowed?Cream:Error;
            Type(label,x+64,y+2,w-78,h*.46f,ScaleChoice,tone,true);
            float cx=x+64,cy=y+h*.52f,ch=Mathf.Max(22,h*.4f);
            if(note.Length>0)
            {
                float nw=Mathf.Clamp(note.Length*9.6f*size+20,88,250);
                Slab(cx,cy,nw,ch,on?Cream:Error,4);
                Type(note,cx+8,cy,nw-16,ch,ScaleCaption,Base,true,true);
                cx+=nw+8;
            }
            // Every effect is shown. A crowded row narrows its chips instead of losing the last one.
            float Wide(StatChip c)=>Mathf.Clamp(c.text.Length*10.4f*Mathf.Lerp(1,size,.65f)+30,74,190);
            float room=x+w-10-cx,all=0,fit;
            foreach(var c in chips)all+=Wide(c)+7;
            fit=Mathf.Min(1,room/Mathf.Max(1,all));
            for(int i=0;i<chips.Count;i++)
            {
                var chp=chips[i];
                string txt=chp.warn?"! "+chp.text:chp.text;
                float cw=(Wide(chp)+7)*fit-7;
                string bg=chp.warn?Gold:on?(chp.big?Base:Cream):(chp.big?(chp.gain?"17594d":Red):Dim);
                string fg=chp.warn?Base:on?(chp.big?(chp.gain?Teal:Error):Base):(chp.big?Cream:(chp.gain?Teal:Error));
                if(chp.big)Slab(cx-1,cy-2,cw+2,ch+3,on?Base:(chp.gain?Teal:Red),4);
                Slab(cx,cy,cw,ch,bg,4);
                // Up for better, down for worse, so colour is never the only sign.
                float point=chp.warn?0:11,mid=cy+ch/2;
                if(!chp.warn)Poly(fg,cx+7,mid+(chp.gain?4.5f:-4.5f),cx+7+point/2,mid+(chp.gain?-5:5),cx+7+point,mid+(chp.gain?4.5f:-4.5f),cx+7+point/2,mid+(chp.gain?4.5f:-4.5f));
                Type(txt,cx+7+point,cy,cw-12-point,ch,chp.big?ScaleNumber:ScaleLabel,fg,true,true);
                cx+=cw+7;
            }
            dry=false;
            rows.Add((first,words,active));
            if(on)
            {
                chosen=n;
                if(travelled){cursorFrom-=new Vector2(x,y);travelled=false;}
                cursor=new Rect(x,y,w,h);
                if(lastLabel!=null&&lastLabel!=label)changedAt=now;
                lastLabel=label;
            }
            float due=turnedAt+.05f+.022f*n;
            if(now<due+.2f){Move(first,-190-n*38,0,due,.2f);if(on)Hop(words,active,due,.5f);}
            else if(on&&now<focusAt+FocusTime)
            {
                Move(first,words,cursorFrom.x,cursorFrom.y,focusAt,FocusTime);
                Move(words,active,-30,0,focusAt,FocusTime);Hop(words,active,focusAt,.42f);raise=!still;
            }
            else if(on&&now<Mathf.Max(changedAt,pressedAt)+.14f)
            {
                float at=Mathf.Max(changedAt,pressedAt);
                Move(first,active,at==pressedAt?22:9,0,at,.14f);Hop(words,active,at,.42f);
            }
            else if(n==priorFocus)Move(first,24,0,focusAt,FocusTime);
        }
        // Short notes become a slip or memo sized to their words instead of an empty full sheet.
        public float Memo(string kicker,string title,string body)
        {
            Backdrop();
            int len=body.Length;
            bool slip=len<=160,mid=len<=320;
            float w=slip?760:mid?880:996;
            float bh=slip?118:mid?186:265;
            float h=194+bh+78;
            float x=(1280-w)/2f,y=(720-h)/2f;
            Sheet(x,y,w,h);
            Logo(x+w-88,y+h-84,60,"d9ccae","f6ecd4");
            Slab(x+28,y+18,Mathf.Min(460,w-120),30,Red,7,1);
            Type(kicker,x+44,y+19,Mathf.Min(428,w-152),28,ScaleCaption,Cream,true);
            int first=active;
            Slab(x-22,y+64,w-16,66,Red,10,4);Slab(x-16,y+58,w-16,66,Base,10,4);
            Headline(title,x+36,y+64,w-116,54,slip?38:42,Cream,1,false,.5f,Red);
            Move(first,-360,0,turnedAt+.03f,.19f);Hop(active-1,active,turnedAt+.06f,.55f);
            if(body.Length>0)Type(body,x+38,y+138,w-82,bh,ScaleBody);
            return y+148+bh;
        }
        public void Paper(string kicker,string title,string body,float bodyHeight=143,bool stamped=false,float shiftX=0,float bodyWidth=902)
        {
            Backdrop();
            int first=active;
            Sheet(142+shiftX,45,996,638);
            Logo(1046+shiftX,585,72,"d9ccae","f6ecd4");
            Slab(176+shiftX,64,644,34,Red,7,1);
            Type(kicker,192+shiftX,65,612,32,ScaleLabel,Cream,true);
            first=active;
            Slab(113+shiftX,113,992,76,Red,12,5);Slab(120+shiftX,107,992,76,Base,12,5);
            // A stamp lands on the right of the title, so the words make room for it.
            Headline(title,186+shiftX,114,stamped?640:890,62,46,Cream,1,false,.55f,Red);
            Move(first,-420,0,turnedAt+.03f,.19f);Hop(active-1,active,turnedAt+.06f,.55f);
            if(body.Length>0)Type(body,186+shiftX,192,bodyWidth,bodyHeight,ScaleBody);
        }
        public void Foot(string label) => Type(label,186,609,850,42,ScaleLabel,Muted);
        // A dark slip with a red edge, for a line that has to be read over the room.
        public void Slip(float x,float y,float w,float h,string edge=Red,string fill=Base)
        {
            float lean=Mathf.Min(9,h*.14f);
            Slab(x-5,y+5,w,h,edge,lean);Slab(x,y,w,h,fill,lean);
        }
    }
}
