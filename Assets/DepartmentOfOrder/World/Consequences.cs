using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Veyr
{
    // Stands the saved choices in the street. It is told what belongs there each time the street
    // is prepared, and rebuilds only when that has changed. Nothing here runs between those times.
    public sealed class Consequences : MonoBehaviour
    {
        static readonly Color Carbon=new Color(.93f,.53f,.6f),Pane=new Color(.66f,.88f,.92f,.2f);
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly List<Citizen> crowd=new List<Citizen>();
        Quarter street;
        Phrasebook words;
        GameObject[] cast;
        GameObject root;
        Mesh drum;
        bool quiet;
        string standing="";

        // Everything standing now, one child for each consequence. Null when the street is as it was.
        public Transform Root=>root?root.transform:null;

        public static Consequences Show(Quarter street,AftermathPlace[] places,Phrasebook words,GameObject[] cast,bool calm)
        {
            if(!street.TryGetComponent<Consequences>(out var city))
            {
                if(places.Length==0)return null;
                city=street.gameObject.AddComponent<Consequences>();
            }
            city.quiet=calm;
            var key=new StringBuilder();
            foreach(var p in places)key.Append(p.id).Append(p.option).Append(' ').Append(p.stage).Append(p.label).Append(p.reacting).Append('|');
            if(key.ToString()!=city.standing)
            {
                city.Clear();
                city.street=street;city.words=words;city.cast=cast;
                city.standing=key.ToString();
                if(places.Length>0)street.Schedule(city.Build(places));
            }
            foreach(var person in city.crowd)person.calm=calm;
            return city;
        }

        // At once, so that the old street and the new one never stand together.
        void Clear()
        {
            if(root)DestroyImmediate(root);
            foreach(var m in meshes)if(m==drum)DestroyImmediate(m);else street.Return(m);
            meshes.Clear();crowd.Clear();root=null;drum=null;standing="";
        }
        void OnDestroy(){foreach(var m in meshes)if(m==drum||!street)Destroy(m);else street.Return(m);}

        System.Collections.IEnumerator Build(AftermathPlace[] places)
        {
            root=new GameObject("Consequences");
            // Asleep until it is finished, so people wake up already in their places.
            root.SetActive(false);root.transform.SetParent(street.transform,false);
            drum=Drum();meshes.Add(drum);
            foreach(var p in places)foreach(var step in Raise(p))yield return step;
            foreach(var person in crowd)person.calm=quiet;
            root.SetActive(true);
        }

        System.Collections.IEnumerable Raise(AftermathPlace p)
        {
            var plan=new CityPlan(p,id=>words.Get(id));
            var g=new GameObject(p.id);g.transform.SetParent(root.transform,false);
            var sets=new Dictionary<int,List<CombineInstance>>();
            foreach(var part in plan.parts)
            {
                if(!sets.TryGetValue(part.finish,out var bag))sets.Add(part.finish,bag=new List<CombineInstance>());
                bag.Add(new CombineInstance {mesh=part.round?drum:street.stone,transform=Matrix4x4.TRS(part.at,part.turn,part.size)});
            }
            foreach(var kv in sets)
            {
                var mesh=street.Take("after/"+JsonUtility.ToJson(p)+"/"+kv.Key,out bool hit);
                if(!hit){mesh.name="Consequence "+p.id;mesh.CombineMeshes(kv.Value.ToArray());}
                var piece=new GameObject("Finish "+kv.Key,typeof(MeshFilter),typeof(MeshRenderer));
                piece.transform.SetParent(g.transform,false);
                piece.GetComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=piece.GetComponent<MeshRenderer>();
                Dress(renderer,kv.Key);
                if(kv.Key==CityPlan.Glass)
                {
                    // The rain's own shader reads a colour from every corner.
                    if(!hit){
                    var white=new Color32[mesh.vertexCount];
                    for(int i=0;i<white.Length;i++)white[i]=new Color32(255,255,255,255);
                    mesh.colors32=white;}
                    renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
                }
                if(!hit)mesh.UploadMeshData(true);
                meshes.Add(mesh);yield return null;
            }
            foreach(var b in plan.solids)
            {
                var wall=g.AddComponent<BoxCollider>();wall.center=b.center;wall.size=b.size;
            }
            foreach(var n in plan.notices)Letter(n,g.transform);
            foreach(var f in plan.people){Place(f,g.transform);yield return null;}
        }

        void Dress(MeshRenderer renderer,int finish)
        {
            renderer.sharedMaterial=finish==CityPlan.Glass?street.rain:street.palette[finish==CityPlan.Pink?7:finish];
            if(finish<CityPlan.Pink)return;
            var tint=new MaterialPropertyBlock();
            tint.SetColor("_BaseColor",finish==CityPlan.Glass?Pane:Carbon);
            renderer.SetPropertyBlock(tint);
        }

        // The same two hundred dots a metre as every other painted sign. The canvas keeps sorting
        // order nought: anything higher is drawn over the menus.
        void Letter(CityPlan.Notice n,Transform parent)
        {
            var g=new GameObject("Notice",typeof(Canvas));g.transform.SetParent(parent,false);
            g.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            var rt=(RectTransform)g.transform;
            rt.localPosition=n.at;rt.localRotation=n.turn;rt.localScale=Vector3.one*.005f;rt.sizeDelta=new Vector2(n.wide,n.high)*200;
            var type=new GameObject("Cut letters",typeof(RectTransform));type.transform.SetParent(rt,false);
            var cut=type.AddComponent<Lettering>();
            cut.raycastTarget=false;cut.color=street.palette[n.ink].GetColor("_BaseColor");cut.rectTransform.sizeDelta=rt.sizeDelta;
            cut.Set(n.text,n.high*150,true,n.pasted?1:0,n.pasted?new Color32(196,41,28,255):default,new Color32(246,236,212,255));
        }

        // Ordinary people only, in a coat of their own colour, each holding what they came with.
        void Place(CityPlan.Figure f,Transform parent)
        {
            if(cast==null||f.model>=cast.Length||!cast[f.model])return;
            var g=Instantiate(cast[f.model],parent);
            g.name="Passer-by";
            g.transform.localPosition=f.at;g.transform.localRotation=Quaternion.Euler(0,f.yaw,0);
            g.transform.localScale=Vector3.one*(.96f+.022f*(crowd.Count%5));
            var c=g.GetComponent<Citizen>();c.distance=0;c.phase=1.7f+crowd.Count*2.3f;crowd.Add(c);
            var parts=g.GetComponentsInChildren<MeshRenderer>(true);
            // Cut-paper people carry every colour, faces included, on one printed sheet. They keep their own coat.
            bool drawn=g.GetComponent<CastCrowdAct>()||g.GetComponent<CastAct>()||g.GetComponent<CounterAct>();
            var cloth=parts[0].sharedMaterial;
            foreach(var part in parts)
            {
                if(!drawn&&part.sharedMaterial==cloth)part.sharedMaterial=street.palette[f.cloth];
                // Buttons and eyebrows cast no shadow anybody would miss.
                var size=part.transform.localScale;
                if(part.GetComponent<MeshFilter>().sharedMesh==street.stone&&size.x*size.y<.02f)part.shadowCastingMode=ShadowCastingMode.Off;
            }
            var load=new GameObject("Load",typeof(MeshFilter),typeof(MeshRenderer));
            load.transform.SetParent(c.handR,false);
            load.transform.localPosition=new Vector3(0,-f.load.y/2-.03f,.05f);load.transform.localScale=f.load;
            load.GetComponent<MeshFilter>().sharedMesh=street.stone;
            Dress(load.GetComponent<MeshRenderer>(),f.holds);
        }

        // A drum one metre across and one high, standing on its end.
        static Mesh Drum()
        {
            const int n=16;
            var points=new List<Vector3>();var normals=new List<Vector3>();var paper=new List<Vector2>();var faces=new List<int>();
            void Corner(Vector3 at,Vector3 normal,float u,float v){points.Add(at);normals.Add(normal);paper.Add(new Vector2(u,v));}
            for(int i=0;i<=n;i++)
            {
                float a=i*2*Mathf.PI/n;var side=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                Corner(side*.5f+Vector3.down*.5f,side,(float)i/n,0);Corner(side*.5f+Vector3.up*.5f,side,(float)i/n,1);
                if(i<n){int k=i*2;faces.AddRange(new[]{k,k+3,k+1,k,k+2,k+3});}
            }
            foreach(int s in new[]{-1,1})
            {
                int first=points.Count;
                for(int i=0;i<n;i++)
                {
                    float a=i*2*Mathf.PI/n,x=Mathf.Sin(a)*.5f,z=Mathf.Cos(a)*.5f;
                    Corner(new Vector3(x,s*.5f,z),Vector3.up*s,x+.5f,z+.5f);
                    if(i>1)faces.AddRange(s>0?new[]{first,first+i-1,first+i}:new[]{first,first+i,first+i-1});
                }
            }
            var mesh=new Mesh {name="Consequence drum"};
            mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetUVs(0,paper);mesh.SetTriangles(faces,0);mesh.RecalculateTangents();
            return mesh;
        }
    }
}
