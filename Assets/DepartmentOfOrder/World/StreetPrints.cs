using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Veyr
{
    // Posters, forms and stickers on real walls. Each goes up on its own morning. Places come from
    // tools/PictureLab/walls.js, which only accepts a bare wall that can be seen from the lane.
    public sealed class StreetPrints : MonoBehaviour
    {
        [Serializable] public sealed class Print
        {
            public string id,line,paper,ink,accent;
            public int ward,from,to;
            public float x,y,z,yaw,w,h;
        }
        [Serializable] sealed class Sheet { public Print[] prints; }
        static Print[] all;
        public static Print[] All=>all??=JsonUtility.FromJson<Sheet>(Resources.Load<TextAsset>("Prints").text).prints;

        Print[] mine;
        GameObject[] hung;

        public static void Show(Quarter street,int ward,int day)
        {
            if(!street.TryGetComponent<StreetPrints>(out var wall))
            {
                if(day<1)return;
                wall=street.gameObject.AddComponent<StreetPrints>();
                wall.mine=Array.FindAll(All,p=>p.ward==ward);wall.hung=new GameObject[wall.mine.Length];
            }
            for(int i=0;i<wall.mine.Length;i++)
            {
                var p=wall.mine[i];bool up=day>=p.from&&day<=p.to;
                if(up&&!wall.hung[i])wall.hung[i]=Hang(p,street);
                else if(wall.hung[i])wall.hung[i].SetActive(up);
            }
        }
        static Color Hue(string hex)=>ColorUtility.TryParseHtmlString("#"+hex,out var c)?c:Color.magenta;
        static GameObject Hang(Print p,Quarter street)
        {
            var root=new GameObject("Print "+p.id);root.transform.SetParent(street.transform,false);
            root.transform.localPosition=new Vector3(p.x,p.y,p.z);root.transform.localRotation=Quaternion.Euler(0,p.yaw,0);
            // The street's own light falls on the paper, so a poster is as dark as the wall it is on.
            void Sheet(string name,string hex,float x,float y,float z,float w,float h)
            {
                var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));g.transform.SetParent(root.transform,false);
                g.transform.localPosition=new Vector3(x,y,z);g.transform.localScale=new Vector3(w,h,.012f);
                g.GetComponent<MeshFilter>().sharedMesh=street.stone;
                var r=g.GetComponent<MeshRenderer>();r.sharedMaterial=street.palette[7];r.shadowCastingMode=ShadowCastingMode.Off;
                var tint=new MaterialPropertyBlock();tint.SetColor("_BaseColor",Hue(hex));r.SetPropertyBlock(tint);
            }
            Sheet("Paper",p.paper,0,0,-.004f,p.w,p.h);
            // A sticker has one bold edge. Anything larger has a rule at the head and a thicker one at the foot.
            bool small=p.h<.35f;float bar=small?p.w*.045f:p.h*.05f;
            // The coloured band laps a hair over the paper. Ending level with it, the two edges flicker.
            const float lap=.004f;
            if(small)Sheet("Edge",p.accent,-p.w/2+bar/2-lap,0,-.012f,bar,p.h+lap*2);
            else {Sheet("Head",p.accent,0,p.h/2-bar*1.4f,-.012f,p.w*.86f,bar*.5f);Sheet("Foot",p.accent,0,-p.h/2+bar-lap,-.012f,p.w+lap*2,bar*2);}
            var face=new GameObject("Face",typeof(Canvas));face.transform.SetParent(root.transform,false);
            face.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            var rt=(RectTransform)face.transform;
            float wide=small?p.w-bar*3.2f:p.w*.86f,high=small?p.h*.84f:p.h-bar*5.4f;
            rt.localPosition=new Vector3(small?bar*.5f:0,small?0:bar*.1f,-.022f);rt.localRotation=Quaternion.identity;
            rt.localScale=Vector3.one*.002f;rt.sizeDelta=new Vector2(wide,high)/.002f;
            var type=new GameObject("Cut letters",typeof(RectTransform));type.transform.SetParent(rt,false);
            var cut=type.AddComponent<Lettering>();cut.raycastTarget=false;cut.color=Hue(p.ink)*new Color(.86f,.86f,.86f,1);
            cut.rectTransform.sizeDelta=rt.sizeDelta;
            cut.Set(p.line,Mathf.Min(high*.4f,wide*.24f)/.002f,true,0,default,default);
            return root;
        }
    }
}
