using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Veyr
{
    // The Ministry's picture telephone. One sitter at a time, in a lit box far below the
    // city, drawn at a slow frame rate into a small tube.
    public sealed class Booth : MonoBehaviour
    {
        public const int Layer=31;
        const float Interval=1f/18;
        Camera lens;
        Light key,rim,bounce;
        GameObject[] sitters;
        Citizen current;
        float due;
        public RenderTexture Tube {get; private set;}
        public string Sitter {get; private set;}

        static bool FamilyMatches(string person,string speaker)
        {
            if(person==null||speaker==null)return false;
            int a=person.LastIndexOf(' ')+1,b=speaker.LastIndexOf(' ')+1;
            int length=person.Length-a;
            return length==speaker.Length-b && string.CompareOrdinal(person,a,speaker,b,length)==0;
        }
        public static bool Same(string person,string speaker)=>FamilyMatches(person,speaker);

        public void Init(GameObject[] people,Mesh block,Material wall,Material trim)
        {
            transform.position=new Vector3(0,-60,0);
            Tube=new RenderTexture(240,288,16,RenderTextureFormat.ARGB32){name="Picture telephone"};
            lens=new GameObject("Tube",typeof(Camera)).GetComponent<Camera>();
            lens.transform.SetParent(transform,false);
            lens.transform.localPosition=new Vector3(.1f,1.69f,1.27f);
            lens.transform.LookAt(transform.position+new Vector3(0,1.63f,0));
            lens.enabled=false;lens.targetTexture=Tube;lens.fieldOfView=29;lens.nearClipPlane=.1f;lens.farClipPlane=4;
            lens.cullingMask=1<<Layer;lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new Color(.08f,.13f,.15f);
            var data=lens.GetUniversalAdditionalCameraData();
            data.renderPostProcessing=false;data.renderShadows=false;
            void Slab(Vector3 at,Vector3 size,Material m)
            {
                var g=new GameObject("Backing",typeof(MeshFilter),typeof(MeshRenderer));
                g.transform.SetParent(transform,false);g.transform.localPosition=at;g.transform.localScale=size;
                g.GetComponent<MeshFilter>().sharedMesh=block;g.GetComponent<MeshRenderer>().sharedMaterial=m;
            }
            Slab(new Vector3(0,1.6f,-.75f),new Vector3(2.4f,3f,.1f),wall);
            for(int i=-2;i<=2;i++)Slab(new Vector3(i*.3f,1.6f,-.68f),new Vector3(.03f,3f,.05f),trim);
            Light Lamp(string job,Vector3 at,Color tint,float power)
            {
                var l=new GameObject(job).AddComponent<Light>();l.transform.SetParent(transform,false);
                l.transform.localPosition=at;l.type=LightType.Point;l.range=3;l.intensity=power;l.color=tint;return l;
            }
            key=Lamp("Key",new Vector3(-.68f,2.14f,1.05f),new Color(1,.86f,.7f),1.86f);
            bounce=Lamp("Bounce",new Vector3(.9f,1.5f,.5f),new Color(.45f,.8f,.84f),1.1f);
            rim=Lamp("Rim",new Vector3(-.44f,2.07f,-.48f),new Color(.56f,.82f,1),2.2f);
            // A barn door keeps the rim off the wall behind the pen.
            rim.type=LightType.Spot;rim.spotAngle=83;rim.innerSpotAngle=54;
            rim.transform.localRotation=Quaternion.LookRotation(new Vector3(.44f,-.45f,.56f));
            rim.enabled=false;
            sitters=people;
            Tag(transform);
        }
        static void Tag(Transform t){t.gameObject.layer=Layer;foreach(Transform child in t)Tag(child);}

        // Returns false for a voice with no face, such as the street loudspeaker.
        public bool Connect(string speaker)
        {
            if(speaker==Sitter)return current;
            Sitter=speaker;
            if(current){current.gameObject.SetActive(false);Destroy(current.gameObject);current=null;}
            if(sitters==null||string.IsNullOrEmpty(speaker))return false;
            foreach(var person in sitters)
            {
                if(!person||!Same(person.name,speaker))continue;
                var g=Instantiate(person,transform);
                g.transform.localPosition=Vector3.zero;g.transform.localRotation=Quaternion.identity;
                Tag(g.transform);
                current=g.GetComponent<Citizen>();current.Sit(lens.transform);
                var act=g.GetComponent<CounterAct>();
                var cast=g.GetComponent<CastAct>();
                rim.enabled=act||cast;
                key.transform.localPosition=act?new Vector3(-.68f,2.14f,1.05f):new Vector3(-.7f,2.1f,1);
                key.color=act?new Color(1,.86f,.7f):new Color(1,.82f,.62f);
                key.intensity=act?1.72f:2.1f;
                float y=act?(act.supervisor?1.735f:1.49f):1.63f;
                lens.transform.localPosition=act?new Vector3(.055f,y+.046f,act.supervisor?1.37f:1.54f):new Vector3(.1f,1.69f,1.27f);
                // Give the pen its own space on the right of the tube.
                lens.transform.LookAt(transform.position+new Vector3(act&&act.supervisor?-.033f:0,y,0));
                lens.fieldOfView=act?(act.supervisor?31:27):29;
                if(cast){
                    var p=cast.Design;
                    float offset=p.LensX;
                    lens.transform.localPosition=new Vector3(offset+.035f,p.LensY+.034f,p.LensDistance);
                    lens.transform.LookAt(transform.position+new Vector3(offset,p.LensY,0));
                    lens.fieldOfView=p.LensFov;
                    key.transform.localPosition=new Vector3(-.63f,p.LensY+.38f,1.05f);
                    key.color=new Color(1,.88f,.75f);key.intensity=1.62f;
                    bounce.transform.localPosition=new Vector3(.72f,p.LensY-.13f,.68f);
                    rim.transform.localPosition=new Vector3(-.45f,p.LensY+.34f,-.39f);
                }else{
                    bounce.transform.localPosition=new Vector3(.9f,1.5f,.5f);
                    rim.transform.localPosition=new Vector3(-.44f,2.07f,-.48f);
                }
                // Drawn at once, or the last caller's face answers for this one.
                lens.Render();due=Time.unscaledTime+Interval;return true;
            }
            return false;
        }
        public void SetMood(Expression mood,string gesture){if(current)current.SetMood(mood,gesture);}
        public void Speak(float level,bool calm){if(current){current.talk=level;current.calm=calm;}}
        void LateUpdate()
        {
            if(!current||Time.unscaledTime<due)return;
            due=Time.unscaledTime+Interval;
            lens.Render();
        }
        void OnDestroy(){if(Tube){Tube.Release();Destroy(Tube);}}
    }
}
