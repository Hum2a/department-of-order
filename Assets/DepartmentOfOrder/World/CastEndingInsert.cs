using System.Collections.Generic;
using UnityEngine;
using static Veyr.CastEndingPlan;

namespace Veyr
{
    // Named actors and detached close-ups use exactly the same low-poly cutting
    // pattern. Shared material is supplied by Stage; never creates a new material.
    public sealed class CastEndingInsert : MonoBehaviour
    {
        Mesh mesh;
        MeshFilter filter;
        int pigment;
        bool left;
        Hand current=(Hand)(-1);
        public Transform Socket {get;private set;}
        public static CastEndingInsert Create(Transform parent,Hand state,bool left,int pigment,Material ink)
        {
            var g=new GameObject("Ending posed hand");g.transform.SetParent(parent,false);
            var insert=g.AddComponent<CastEndingInsert>();insert.left=left;insert.pigment=pigment;
            insert.filter=g.AddComponent<MeshFilter>();g.AddComponent<MeshRenderer>().sharedMaterial=ink;
            insert.mesh=new Mesh{name="Ending articulated glove"};insert.mesh.MarkDynamic();insert.filter.sharedMesh=insert.mesh;
            insert.Socket=new GameObject("Edge contact").transform;insert.Socket.SetParent(g.transform,false);
            insert.SetGrip(state);return insert;
        }
        public void SetGrip(Hand hand)
        {
            if(current==hand)return;current=hand;
            var grip=CastEndingGrip.Get(hand);var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
            Vector3 Point(V p)=>new(left?-p.X:p.X,p.Y,p.Z);
            foreach(var part in grip.Fingers){
                var a=Point(part.From);var b=Point(part.To);var axis=(b-a).normalized;
                var lateral=Vector3.Cross(Vector3.up,axis).normalized;
                if(lateral.sqrMagnitude<.01f)lateral=Vector3.right;
                var upper=Vector3.Cross(axis,lateral).normalized;
                int start=vertices.Count;const int n=8;
                for(int end=0;end<2;end++)for(int i=0;i<n;i++){
                    float t=(i+.5f)*Mathf.PI*2/n;
                    vertices.Add((end==0?a:b)+lateral*(part.Width*.5f*Mathf.Cos(t))+upper*(part.Depth*.5f*Mathf.Sin(t)));
                    uv.Add(Portrait.Ink(pigment));
                }
                for(int i=0;i<n;i++){int u=start+i,v=start+(i+1)%n;triangles.AddRange(new[]{u,v,v+n,u,v+n,u+n});}
                for(int i=1;i<n-1;i++)triangles.AddRange(new[]{start,start+i+1,start+i,start+n,start+n+i,start+n+i+1});
            }
            mesh.Clear();mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            Socket.localPosition=Point(grip.Contact);
        }
        void OnDestroy(){if(mesh)Destroy(mesh);}
    }
}
