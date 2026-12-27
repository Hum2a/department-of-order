using UnityEngine;
using UnityEngine.UI;
using Action=Veyr.PlayerHandsPlan.Action;

namespace Veyr
{
    // One pooled graphic. Shares the same paper language as the real 3D Grips.
    // Projected from a fixed player-eye view, so nearby walls and menus never clip the hands.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PlayerHands : MaskableGraphic
    {
        readonly PlayerHandsPlan.Drawing drawing=new PlayerHandsPlan.Drawing();
        Action action;
        float time,waiting;
        bool allowed=true,calm,page,ink,pageReady;
        int rank;
        public bool Acting=>action!=Action.None;

        // Call once after Letterpress.Init; reserved margin above the page backdrop, never a raycast target.
        public static PlayerHands Create(Canvas canvas)
        {
            var go=new GameObject("Clerk's hands",typeof(RectTransform));
            go.transform.SetParent(canvas.transform,false);go.transform.SetAsLastSibling();
            var rt=(RectTransform)go.transform;
            rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
            rt.pivot=new Vector2(.5f,.5f);
            var view=go.AddComponent<PlayerHands>();view.raycastTarget=false;
            return view;
        }
        // Does not affect the saved rules or actions. Motion off means no hand, not a forced wait.
        public void Configure(bool show,bool reducedMotion,int grade,bool inked)
        {
            allowed=show;calm=reducedMotion;rank=Mathf.Clamp(grade,0,2);ink=inked;
            if(!allowed||calm)Cancel();
        }
        // Caller proceeds with interaction immediately. Repeating an action cancels the remaining cosmetic motion.
        public void Play(Action which,bool overPage=false)
        {
            if(!allowed||calm||which==Action.None){Cancel();return;}
            if(Acting){Cancel();return;}
            action=which;page=overPage;pageReady=!overPage;waiting=0;time=.001f;SetVerticesDirty();
        }
        // Caller supplies whether the current page has finished its own transition and the reserved
        // margin is clear of content. Never draw over flying text/illustrations. Purely cosmetic.
        public void SetPageSettled(bool settled)
        {
            if(!Acting||!page)return;
            if(pageReady&&!settled){Cancel();return;}
            if(pageReady==settled)return;pageReady=settled;SetVerticesDirty();
        }
        public void Cancel()
        {
            if(!Acting)return;action=Action.None;time=0;SetVerticesDirty();
        }
        void Update()
        {
            if(!Acting)return;
            if(page&&!pageReady){waiting+=Time.unscaledDeltaTime;if(waiting>.43f)Cancel();return;}
            time+=Time.unscaledDeltaTime;
            if(time>=PlayerHandsPlan.Duration(action)){Cancel();return;}
            SetVerticesDirty();
        }
        // Letterpress swaps pages during turns. Stay above their scenic backdrop, below the
        // independently sorted shout (10) and veil (20). PageSettled guards their animated text.
        void LateUpdate(){if(Acting&&transform.GetSiblingIndex()!=transform.parent.childCount-1)transform.SetAsLastSibling();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(!Acting||(page&&!pageReady))return;
            var rect=rectTransform.rect;
            if(rect.width<=0||rect.height<=0)return;
            var frame=PlayerHandsPlan.Layout(rect.width/rect.height,page);
            drawing.Draw(action,rank,ink,time/PlayerHandsPlan.Duration(action),frame);
            float scale=Mathf.Min(rect.width/frame.Width,rect.height/frame.Height);
            Vector3 Point(System.Numerics.Vector2 p)=>new Vector3((p.X-640)*scale+rect.center.x,(360-p.Y)*scale+rect.center.y,0);
            for(int i=0;i<drawing.Count;i++){
                var face=drawing[i];uint c=face.Colour;
                var colour=new Color32((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);
                int n=vh.currentVertCount;
                vh.AddVert(Point(face.A),colour,Vector2.zero);
                vh.AddVert(Point(face.B),colour,Vector2.zero);
                vh.AddVert(Point(face.C),colour,Vector2.zero);
                vh.AddVert(Point(face.D),colour,Vector2.zero);
                vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
            }
        }
    }
}


