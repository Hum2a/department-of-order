using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Veyr;
using Object=UnityEngine.Object;
using Random=System.Random;

namespace DepartmentOfOrder.Editor
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class WorldBuilder
    {
        const string Root="Assets/DepartmentOfOrder/Generated/";
        const int Stone=0, Chalk=1, Coal=2, Zinc=3, Pane=4, Brass=5, Red=6, Paper=7, Wood=8, Tile=9,
            Lit=10, Mint=11, Ink=12, Lamp=13, Skin=14, Rust=15, Ochre=16, Blue=17, Green=18, Scarlet=19;
        static readonly string[] Colors={"747c80","b4ad9c","27323a","53636b","244151","b58342","942e26","d6cbb1","77492e","485863",
            "ffcb73","8cd6ca","151d24","fff3cc","bb8061","6f3e2c","ce893b","355066","42675b","ef482e"};
        static readonly string[] Names={"Boot","District_Archive","Ministry_Lobby","Lift","RecordsOffice"};
        static Quarter q;
        static Material[] finishes;
        static Mesh block;
        static Random random;
        static List<Target> spots;
        static Font font;
        static GameObject[] people;

        static T Keep<T>(T obj,string name) where T:Object
        {
            var path=Root+name;
            var current=AssetDatabase.LoadAssetAtPath<T>(path);
            obj.name=Path.GetFileNameWithoutExtension(name);
            if(!current) { AssetDatabase.CreateAsset(obj,path); return obj; }
            EditorUtility.CopySerialized(obj,current);
            EditorUtility.SetDirty(current);
            Object.DestroyImmediate(obj);
            return current;
        }
        static Mesh Bevel()
        {
            var mesh=new Mesh();
            var v=new List<Vector3>();var tri=new List<int>();var uv=new List<Vector2>();
            void Face(params Vector3[] p)
            {
                if(Vector3.Dot(Vector3.Cross(p[1]-p[0],p[2]-p[0]),p[0])<0) Array.Reverse(p);
                int n=v.Count;
                for(int i=0;i<p.Length;i++)
                {
                    v.Add(p[i]);uv.Add(new Vector2(i==1||i==2?1:0,i>=2?1:0));
                    if(i>1) tri.AddRange(new[]{n,n+i-1,n+i});
                }
            }
            const float a=.5f,b=.473f;
            var axes=new[]{Vector3.right,Vector3.up,Vector3.forward};
            var signs=new[]{-1,1};
            for(int i=0;i<3;i++) foreach(int s in signs)
            {
                var u=axes[i]*s;var v1=axes[(i+1)%3];var w=axes[(i+2)%3]*b;
                Face(u*a-v1*b-w,u*a+v1*b-w,u*a+v1*b+w,u*a-v1*b+w);
                foreach(int t in signs)
                {
                    var e=u*a+v1*(b*t);var f=u*b+v1*(a*t);
                    Face(e-w,e+w,f+w,f-w);
                }
            }
            foreach(int x in signs) foreach(int y in signs) foreach(int z in signs)
                Face(new Vector3(a*x,b*y,b*z),new Vector3(b*x,a*y,b*z),new Vector3(b*x,b*y,a*z));
            mesh.SetVertices(v);mesh.SetTriangles(tri,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateTangents();
            return mesh;
        }

        static void Kit()
        {
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            block=Keep(Bevel(),"Chamfer.asset");
            random=new Random(391);
            var tex=new Texture2D(128,128,TextureFormat.RGB24,true);
            for(int x=0;x<128;x++) for(int y=0;y<128;y++)
            {
                float t=.79f+.12f*Mathf.PerlinNoise(x*.21f,y*.025f)+(float)random.NextDouble()*.09f;
                tex.SetPixel(x,y,new Color(t,t,t));
            }
            tex.Apply();tex=Keep(tex,"Aggregate.asset");
            finishes=new Material[Colors.Length];
            for(int i=0;i<Colors.Length;i++)
            {
                ColorUtility.TryParseHtmlString("#"+Colors[i],out var col);
                bool glow=i==Lit||i==Mint||i==Lamp||i==Scarlet;
                var m=new Material(Shader.Find("Universal Render Pipeline/"+(glow?"Unlit":"Lit")));
                m.SetColor("_BaseColor",col);
                if(!glow)
                {
                    m.SetFloat("_Smoothness", i==Pane||i==Tile ? .88f : i==Brass ? .62f : .29f);
                    if(i==Stone||i==Chalk||i==Tile||i==Wood) m.SetTexture("_BaseMap",tex);
                }
                finishes[i]=Keep(m,"Finish"+i+".mat");
            }
            people=Enumerable.Range(0,5).Select(MakePerson).ToArray();
        }
        static GameObject Child(Transform p,string name,Vector3 at)
        {
            var g=new GameObject(name);
            g.transform.SetParent(p,false); g.transform.localPosition=at;return g;
        }
        static GameObject Solid(Transform p,string name,Vector3 at,Vector3 size,int m)
        {
            var g=Child(p,name,at);g.transform.localScale=size;
            g.AddComponent<MeshFilter>().sharedMesh=block;g.AddComponent<MeshRenderer>().sharedMaterial=finishes[m];return g;
        }
        static GameObject MakePerson(int style)
        {
            var g=new GameObject(new[]{"Malk","Vale","Porter","Conductor","Reader"}[style]);
            var c=g.AddComponent<Citizen>();
            int cloth=new[]{Blue,Red,Ochre,Green,Zinc}[style];
            int face=style==2||style==1?Rust:Skin;
            Transform Joint(Transform p,string n,float x,float y,float z)=>Child(p,n,new Vector3(x,y,z)).transform;
            void Part(Transform p,int m,float x,float y,float z,float w,float h,float d,float rot=0)
            {Solid(p,"Tailoring",new Vector3(x,y,z),new Vector3(w,h,d),m).transform.localRotation=Quaternion.Euler(0,0,rot);}
            c.coat=Joint(g.transform,"Breath",0,0,0);
            Part(c.coat,cloth,0,1.19f,0,.41f,.57f,.25f);
            Part(c.coat,cloth,0,.88f,0,.44f,style==1?.39f:.22f,.3f);
            Part(c.coat,Ink,0,1.02f,0,.43f,.052f,.27f);
            Part(c.coat,Chalk,0,1.42f,.11f,.145f,.14f,.055f);
            Part(c.coat,Brass,0,1.32f,.137f,.04f,.19f,.025f);
            Part(c.coat,Paper,-.134f,1.31f,.134f,.083f,.058f,.022f);
            c.head=Joint(c.coat,"Gaze",0,1.47f,0);
            Part(c.head,face,0,.057f,0,.132f,.15f,.115f);
            Part(c.head,face,0,.183f,0,.22f,.248f,.21f);
            Part(c.head,face,0,.15f,.111f,.043f,.062f,.039f);
            Part(c.head,Ink,0,.095f,.107f,.064f,.009f,.007f);
            Part(c.head,style==0?Stone:Coal,0,.295f,-.02f,.24f,.091f,.23f);
            Part(c.head,Coal,0,.207f,-.094f,.236f,.152f,.064f);
            if(style==1) Part(c.head,Ink,0,.263f,-.16f,.165f,.16f,.145f);
            if(style==3||style==2)
            {
                Part(c.head,cloth,0,.354f,0,.28f,.114f,.26f);
                Part(c.head,Ink,0,.302f,.078f,.29f,.029f,.27f);
                Part(c.head,Brass,0,.35f,.133f,.052f,.056f,.012f);
            }
            if(style==4) Part(c.coat,Red,0,1.486f,0,.364f,.11f,.306f);
            foreach(int s in new[]{-1,1})
            {
                Part(c.head,Ink,.055f*s,.202f,.106f,.036f,.015f,.013f);
                Part(c.head,Coal,.055f*s,.226f,.105f,.063f,.01f,.015f,7*s);
                Part(c.head,face,.113f*s,.165f,0,.025f,.065f,.042f);
                Part(c.coat,Coal,.082f*s,1.374f,.128f,.071f,.232f,.022f,-18*s);
                var leg=Joint(g.transform,"Leg",.111f*s,.86f,0);
                var arm=Joint(c.coat,"Sleeve",.253f*s,1.405f,0);
                if(s<0){c.left=leg;c.armL=arm;}else{c.right=leg;c.armR=arm;}
                Part(leg,Coal,0,-.37f,0,.162f,.76f,.18f);
                Part(leg,Ink,0,-.795f,.037f,.174f,.13f,.26f);
                Part(arm,cloth,0,-.219f,0,.134f,.56f,.196f);
                Part(arm,Brass,0,-.466f,0,.14f,.028f,.2f);
                Part(arm,face,0,-.558f,.024f,.104f,.143f,.117f);
                if(style==4 && s==1) Part(arm,Wood,0,-.767f,0,.132f,.303f,.466f);
            }
            var prefab=PrefabUtility.SaveAsPrefabAsset(g,Root+g.name+".prefab");Object.DestroyImmediate(g);return prefab;
        }

        static GameObject Person(int n,float x,float z,float yaw,float walk=0,Transform parent=null)
        {
            var g=(GameObject)PrefabUtility.InstantiatePrefab(people[n],parent?parent:q.transform);
            g.transform.localPosition=new Vector3(x,0,z);g.transform.localRotation=Quaternion.Euler(0,yaw,0);
            g.transform.localScale=Vector3.one*(.96f+.022f*n);
            var c=g.GetComponent<Citizen>();c.distance=walk;c.phase=random.Next(1,100)*.1f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);
            return g;
        }
        static void B(int m,float x,float y,float z,float w,float h,float d,bool solid=false,float yaw=0,float roll=0,float pitch=0)
        {
            q.blocks.Add(new Piece {at=new Vector3(x,y,z),size=new Vector3(w,h,d),finish=m,angle=new Vector3(pitch,yaw,roll)});
            if(!solid) return;
            var col=q.gameObject.AddComponent<BoxCollider>();col.center=new Vector3(x,y,z);col.size=new Vector3(w,h,d);
        }
        static void Sign(string line,float x,float y,float z,float w,float h,float yaw=0,int m=Lamp,Transform parent=null)
        {
            var g=Child(parent?parent:q.transform,"Letterpress",new Vector3(x,y,z));
            var canvas=g.AddComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;
            var rt=(RectTransform)g.transform;rt.localScale=Vector3.one*.005f;rt.sizeDelta=new Vector2(w,h)*200;
            rt.localRotation=Quaternion.Euler(0,yaw,0);
            var t=Child(rt,"Type",Vector3.zero).AddComponent<Text>();t.font=font;t.text=line;
            t.fontStyle=FontStyle.Bold;t.alignment=TextAnchor.MiddleCenter;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=6;t.resizeTextMaxSize=160;
            t.rectTransform.sizeDelta=rt.sizeDelta;t.raycastTarget=false;
            ColorUtility.TryParseHtmlString("#"+Colors[m],out var color);t.color=color;
        }
        static void Spot(string id,string label,float x,float y,float z,string text="")
        {
            var t=Child(q.transform,id,new Vector3(x,y,z)).AddComponent<Target>();
            t.id=id;t.label=label;t.note=text;spots.Add(t);
        }
        static void LightAt(float x,float y,float z,float range,float power,bool cool=false,Transform parent=null)
        {
            var l=Child(parent?parent:q.transform,"Practical",new Vector3(x,y,z)).AddComponent<Light>();
            l.type=LightType.Point;l.color=cool?new Color(.58f,.8f,1):new Color(1,.66f,.35f);
            l.range=range;l.intensity=power;
        }
        static void Seal(float x,float y,float z,float r,int m)
        {
            for(int i=1;i<=3;i++)
            {
                float a=r*i*.31f;
                foreach(int s in new[]{-1,1})
                {
                    B(m,x+s*a,y,z,.067f*r,2*a,.06f);
                    B(m,x,y+s*a,z,2*a+.065f*r,.067f*r,.06f);
                }
            }
        }

        [MenuItem("Veyr/Generate districts")]
        public static void Generate()
        {
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(!AssetDatabase.IsValidFolder(Root.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/DepartmentOfOrder","Generated");
            Records.Open();Kit();
            var scenes=new List<EditorBuildSettingsScene>();
            foreach(var name in Names)
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                random=new Random(391);spots=new List<Target>();
                if(name=="Boot") new GameObject("Continuity").AddComponent<Session>();
                else
                {
                    q=new GameObject(name).AddComponent<Quarter>();q.stone=block;q.palette=finishes;q.variants=Array.Empty<GameObject>();
                    switch(name)
                    {
                        case "District_Archive": Street();break;
                        case "Ministry_Lobby": Hall(false);break;
                        case "Lift": Cabin();break;
                        case "RecordsOffice": Hall(true);break;
                    }
                    q.points=spots.ToArray();
                    if(spots.Select(p=>p.id).Distinct().Count()!=spots.Count || spots.Count==0) throw new Exception("Duplicate or empty targets");
                    Debug.Log("DOO layout "+name+" "+q.blocks.Count+" "+Hash128.Compute(JsonUtility.ToJson(new Layout {pieces=q.blocks})));
                }
                var path=Root+name+".unity";
                if(!EditorSceneManager.SaveScene(scene,path)) throw new IOException(path);
                scenes.Add(new EditorBuildSettingsScene(path,true));
            }
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(scenes[0].path);
        }
        [Serializable] sealed class Layout {public List<Piece> pieces;}
    }
}
