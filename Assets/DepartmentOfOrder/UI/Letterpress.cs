using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    public sealed class Letterpress : MonoBehaviour
    {
        public const string Base="101d23f9", Dim="233237", Gold="e8ac57", Cream="f6e9cd",
            Teal="8fd7c4", Error="ff9f84", Muted="aec2bd", Line="485954", Red="a73d29";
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
        public void Seal(int serial,float time,bool calm,string word="FILED")
        {
            if(!calm)
                for(int i=0;i<9;i++)
                {
                    float d=5+i*5%9;
                    Box(842+i*29,(i%2==0?52:103)+i*7%9,d,d*.7f,Red);
                }
            ink=Box(850,61,241,43,Red);
            stamp=Type($"{word}    /    {serial:000}",850,61,241,43,21,Cream,true,true);
            filedAt=time;
            staticStamp=calm;
            Impress();
        }
        void Impress()
        {
            float t=staticStamp?1:Mathf.Clamp01((Time.unscaledTime-filedAt)*6);
            float compression=1+1.5f*Mathf.Pow(1-t,3)-.09f*Mathf.Sin(t*Mathf.PI*2)*(1-t);
            stamp.localScale=ink.localScale=Vector3.one*compression;
            stamp.localRotation=ink.localRotation=Quaternion.Euler(0,0,-3-7*(1-t));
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
        public int Hit(Vector2 pos)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,pos,null,out var local);
            var pixel=new Vector2(640+local.x,360-local.y);
            return hits.FindIndex(r=>r.Contains(pixel));
        }
        public void ResetPage()
        {
            for(int i=0;i<active;i++)pool[i].gameObject.SetActive(false);
            hits.Clear();active=0;stamp=null;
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
            if(contrast && (tint==Base||tint==Dim))tint="03090b";
            if(contrast && tint==Muted)tint="ffffff";
            ColorUtility.TryParseHtmlString("#"+tint,out var c);graphic.color=c;return graphic;
        }
        public RectTransform Box(float x,float y,float w,float h,string c)
            => Element<Image>(x,y,w,h,c).rectTransform;
        public RectTransform Type(string line,float x,float y,float w,float h,int px,string c=Cream,bool bold=false,bool center=false)
        {
            var t=Element<Text>(x,y,w,h,c);
            t.font=font;t.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            t.text=line;t.supportRichText=false;t.alignment=center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=10;
            t.resizeTextMaxSize=Mathf.RoundToInt(px*size);t.fontSize=t.resizeTextMaxSize;
            return t.rectTransform;
        }
        // The first line that lost characters to its box, and the smallest type in use.
        public string Clipped(out float least)
        {
            least=99;Canvas.ForceUpdateCanvases();
            for(int i=0;i<active;i++)
                if(pool[i] is Text t&&t.isActiveAndEnabled&&t.text.Length>0)
                {
                    var set=t.cachedTextGenerator;
                    least=Mathf.Min(least,set.fontSizeUsedForBestFit/t.pixelsPerUnit);
                    if(set.characterCountVisible<t.text.TrimEnd().Length)return t.text;
                }
            return null;
        }
        // A live picture in the same retained pool as the type.
        public RectTransform Picture(Texture image,float x,float y,float w,float h)
        {
            var frame=Element<RawImage>(x,y,w,h,"ffffff");
            frame.texture=image;return frame.rectTransform;
        }
        public void Logo(float x,float y,float d)
        {
            for(int i=0;i<3;i++)
            {
                Box(x,y,d,d,Gold);Box(x+3,y+3,d-6,d-6,Base);
                x+=6;y+=6;d-=12;
            }
        }
        public void Choice(string label,int focus,float x,float y,float w,float h,string hint="",bool allowed=true)
        {
            int n=hits.Count;hits.Add(new Rect(x,y,w,h));
            bool on=focus==n;
            string ink=on?Base:allowed?Cream:Error;
            Box(x,y,w,h,on?Gold:Dim);
            Box(x,y,5,h,on?Cream:Line);
            Type(on?">":(n+1).ToString("00"),x+11,y,43,h,18,on?Base:Muted,true,true);
            Type(label,x+64,y,w-72,hint.Length==0?h:h*.56f,21,ink,true);
            if(hint.Length!=0) Type(hint,x+64,y+h*.5f,w-77,h*.43f,17,on?Base:allowed?Teal:Error);
        }
        public void Paper(string kicker,string title,string body,float bodyHeight=143)
        {
            Box(-1200,-560,3680,1840,"08121970");
            Box(142,49,996,622,Base);Box(142,49,9,622,Gold);
            Type(kicker,186,68,648,32,18,Gold,true);
            Box(186,109,908,2,Line);
            Type(title,184,123,916,61,37,Cream,true);
            Type(body,186,190,902,bodyHeight,24);
        }
        public void Foot(string label) => Type(label,186,607,899,42,17,Muted);
    }
}
