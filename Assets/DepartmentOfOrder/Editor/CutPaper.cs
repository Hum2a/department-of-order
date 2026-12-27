using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Veyr;
using Object=UnityEngine.Object;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        [MenuItem("Veyr/People/Rebuild Vale and Malk only")]
        public static void RebuildPair()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave play mode first.");
            Debug.Log("DOO active pipeline "+UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline);
            CutPair();
        }

        // An indexed strip of enamel chips. One shared Lit material, no skin instances.
        static GameObject[] CutPair()
        {
            string[] swatches={
                "171325","30304a","fff1ce","dfaf53","9e652a","307672","8b1823","c62630",
                "b96643","74372e","ec674d","472035","ecaa79","bf6552","894336","9dada8",
                "483538","9b531a","193448","31586b","548287","f1d397","d8d0b9","b6ded3",
                "7a2633","44172b","58302c","cacac0","e8bd86","364853","4e4159","f5ab3b"};
            var atlas=new Texture2D(Portrait.Swatches,1,TextureFormat.RGBA32,false);
            atlas.filterMode=FilterMode.Point;atlas.wrapMode=TextureWrapMode.Clamp;
            for(int i=0;i<swatches.Length;i++){
                ColorUtility.TryParseHtmlString("#"+swatches[i],out var c);atlas.SetPixel(i,0,c);
            }
            atlas.Apply();
            atlas=Keep(atlas,"CounterInk.asset");
            AssetDatabase.SaveAssetIfDirty(atlas);
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetTexture("_BaseMap",atlas);mat.SetFloat("_Smoothness",.15f);
            mat.SetFloat("_SpecularHighlights",0);mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.SetTexture("_EmissionMap",atlas);mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",new Color(.31f,.29f,.34f));
            // Unity 6.7 revalidates Lit materials on entering PlayMode. Keep the
            // direct ink light, including after the editor saves a second time.
            mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            mat.SetTexture("_MainTex",atlas);
            mat.SetOverrideTag("RenderType","Opaque");
            mat.SetShaderPassEnabled("MotionVectors",false);
            mat=Keep(mat,"CounterInk.mat");
            AssetDatabase.SaveAssetIfDirty(mat);
            return new[]{new CutPaper(false,mat).Save(),new CutPaper(true,mat).Save()};
        }

        // A section of a soft solid. Coordinates are in mm, facing +Z. The signed
        // offsets let the same contour turn a corner without scaling a body template.
        readonly struct Ring
        {
            public readonly float x,y,z,w,d;
            public Ring(float y,float width,float depth,float z=0,float x=0)
            {this.x=x;this.y=y;this.z=z;w=width;d=depth;}
        }
        sealed partial class CutPaper
        {
            readonly bool vale;
            readonly Material ink;
            readonly Citizen c;
            readonly string name;
            readonly List<Vector3> v=new();
            readonly List<int> tri=new();
            readonly List<Vector2> uv=new();
            int total;
            public CutPaper(bool supervisor,Material mat)
            {
                vale=supervisor;ink=mat;name=vale?"Vale":"Malk";
                c=new GameObject(name).AddComponent<Citizen>();
                // Citizen also uses posture to calculate the legacy route speed.
                c.posture=vale?-1:3;c.brow=vale?9:-4;
            }
            static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
            static Transform Joint(Transform parent,string key,float x=0,float y=0,float z=0)
                =>Child(parent,key,P(x,y,z)*.001f).transform;

            void Vertex(int color,Vector3 point){v.Add(point*.001f);uv.Add(Portrait.Ink(color));}
            void T(int a,int b,int d){tri.Add(a);tri.Add(b);tri.Add(d);}
            void Loft(int color,int n,params Ring[] rings)
            {
                int start=v.Count;
                foreach(var p in rings)for(int j=0;j<n;j++){
                    float a=2*Mathf.PI*j/n;
                    Vertex(color,P(p.x+p.w*Mathf.Sin(a),p.y,p.z+p.d*Mathf.Cos(a)));
                }
                for(int k=0;k<rings.Length-1;k++)for(int j=0;j<n;j++){
                    int a=start+k*n+j,b=start+k*n+(j+1)%n;
                    T(a,b,b+n);T(a,b+n,a+n);
                }
                int last=v.Count-n;
                // A wide cut across the coat gets a hard edge. Otherwise its cap fan
                // pulls the front normal down and paints a dark wedge below the belt.
                if(rings[0].w>100 || rings[rings.Length-1].w>100){
                    int bottom=v.Count;
                    for(int j=0;j<n;j++){v.Add(v[start+j]);uv.Add(uv[start+j]);}
                    for(int j=0;j<n;j++){v.Add(v[last+j]);uv.Add(uv[last+j]);}
                    start=bottom;last=bottom+n;
                }
                for(int j=1;j<n-1;j++){T(start,start+j+1,start+j);T(last,last+j,last+j+1);}
            }
            void Oval(int color,float x,float y,float z,float w,float h,float d,float tilt=0,int segments=10)
            {
                int first=v.Count;
                Ring Row(float f,float r)=>new Ring(h*f,w*r,d*r);
                Loft(color,segments,Row(-1,.24f),Row(-.68f,.76f),Row(0,1),Row(.68f,.76f),Row(1,.24f));
                var turn=Quaternion.Euler(0,0,tilt);
                for(int i=first;i<v.Count;i++)v[i]=P(x,y,z)*.001f+turn*v[i];
            }
            // Convex cut-out with its own back and a flat, hard folded edge.
            void Fold(int color,float thickness,params Vector3[] points)
            {
                if(Vector3.Cross(points[1]-points[0],points[2]-points[0]).z<0)Array.Reverse(points);
                int n=points.Length,b=v.Count;
                foreach(var p in points)Vertex(color,p);
                foreach(var p in points)Vertex(color,p-Vector3.forward*thickness);
                for(int i=1;i<n-1;i++){T(b,b+i,b+i+1);T(b+n,b+n+i+1,b+n+i);}
                for(int i=0;i<n;i++){
                    int j=(i+1)%n,a=v.Count;
                    Vertex(color,points[i]);Vertex(color,points[i]-Vector3.forward*thickness);
                    Vertex(color,points[j]);Vertex(color,points[j]-Vector3.forward*thickness);
                    T(a,a+1,a+2);T(a+2,a+1,a+3);
                }
            }
            void Rod(int color,Vector3 a,Vector3 b,float radius,float end,int count=8)
            {
                int first=v.Count;
                Loft(color,count,new(0,radius,radius),new(Vector3.Distance(a,b),end,end));
                var r=Quaternion.FromToRotation(Vector3.up,b-a);
                for(int i=first;i<v.Count;i++)v[i]=a*.001f+r*v[i];
            }
            MeshFilter Fit(Transform t,Mesh mesh)
            {
                mesh=Keep(mesh,name+t.name+".asset");
                AssetDatabase.SaveAssetIfDirty(mesh);
                total+=mesh.triangles.Length/3;
                var filter=t.gameObject.AddComponent<MeshFilter>();
                filter.sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=ink;
                return filter;
            }
            void Stitch(Transform t)
            {
                var m=new Mesh();
                m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();
                Fit(t,m);
                v.Clear();tri.Clear();uv.Clear();
            }
            public GameObject Save()
            {
                try {
                    c.coat=Joint(c.transform,"Breath");
                    c.head=Joint(c.coat,"Gaze",0,vale?1710:1513,vale?12:267);
                    c.maw=Joint(c.head,"Opening");
                    var player=c.gameObject.AddComponent<CounterAct>();
                    player.supervisor=vale;
                    Head();Stitch(c.head);
                    var neutral=new Mesh();
                    new ExpressionPlate().Draw(neutral,vale,Expression.Neutral);
                    player.features=Fit(Joint(c.head,"Print"),neutral);
                    player.features.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    if(vale)Jacket();else Cardigan();
                    Stitch(c.coat);
                    Limbs(-1);Limbs(1);
                    player.Rest(c);
                    c.hem=FitHem(c.coat,c.transform,vale?1:0,c.left.localPosition.y);
                    if(total+128>12000)throw new InvalidOperationException($"{name} exceeds budget at {total} triangles");
                    var path=Root+name+".prefab";
                    var old=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    string Id(Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).ToString();
                    var ids=old?new[]{Id(old),Id(old.transform),Id(old.GetComponent<Citizen>())}:null;
                    var prefab=PrefabUtility.SaveAsPrefabAsset(c.gameObject,path);
                    if(!prefab||ids!=null&&!ids.SequenceEqual(new[]{Id(prefab),Id(prefab.transform),Id(prefab.GetComponent<Citizen>())}))
                        throw new InvalidOperationException("Scene reference changed for "+name);
                    Debug.Log($"DOO {name} {total} triangles, root and Citizen links intact.");
                    return prefab;
                } finally {Object.DestroyImmediate(c.gameObject);}
            }
        }
    }
}
