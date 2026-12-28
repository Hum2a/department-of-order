using N=System.Numerics;
namespace UnityEngine {
public static class Mathf {
 public const float PI=MathF.PI,Rad2Deg=180/PI,Deg2Rad=PI/180;
 public static float Sin(float t)=>MathF.Sin(t);public static float Cos(float t)=>MathF.Cos(t);
 public static float Sqrt(float t)=>MathF.Sqrt(t);public static float Abs(float t)=>MathF.Abs(t);
 public static float Max(float a,float b)=>MathF.Max(a,b);public static float Min(float a,float b)=>MathF.Min(a,b);
 public static float Clamp(float x,float a,float b)=>Math.Clamp(x,a,b);public static float Clamp01(float x)=>Clamp(x,0,1);
 public static float Atan2(float a,float b)=>MathF.Atan2(a,b);public static float Acos(float a)=>MathF.Acos(a);
 public static float Repeat(float t,float d)=>t-MathF.Floor(t/d)*d;
 public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t);
 public static float InverseLerp(float a,float b,float t)=>a==b?0:Clamp01((t-a)/(b-a));
 public static float SmoothStep(float a,float b,float t){t=Clamp01(t);return Lerp(a,b,t*t*(3-2*t));}
}
public struct Vector2 {
 public float x,y;
 public Vector2(float a,float b){x=a;y=b;}
}
public struct Vector4 {
 public float x,y,z,w;
 public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;}
 public static Vector4 Lerp(Vector4 a,Vector4 b,float t)=>new(Mathf.Lerp(a.x,b.x,t),Mathf.Lerp(a.y,b.y,t),Mathf.Lerp(a.z,b.z,t),Mathf.Lerp(a.w,b.w,t));
}
public struct Vector3 {
 public float x,y,z;
 public Vector3(float a,float b,float c){x=a;y=b;z=c;}
 public N.Vector3 n=>new(x,y,z);
 public static Vector3 From(N.Vector3 v)=>new(v.X,v.Y,v.Z);
 public static Vector3 forward=>new(0,0,1); public static Vector3 up=>new(0,1,0);
 public static Vector3 zero=>new(0,0,0); public static Vector3 one=>new(1,1,1);
 public static Vector3 Scale(Vector3 a,Vector3 b)=>From(a.n*b.n);
 public static Vector3 Cross(Vector3 a,Vector3 b)=>From(N.Vector3.Cross(a.n,b.n));
 public static float Distance(Vector3 a,Vector3 b)=>N.Vector3.Distance(a.n,b.n);
 public static Vector3 operator +(Vector3 a,Vector3 b)=>From(a.n+b.n);
 public static Vector3 operator -(Vector3 a,Vector3 b)=>From(a.n-b.n);
 public static Vector3 operator *(Vector3 a,float b)=>From(a.n*b);
 public static Vector3 operator /(Vector3 a,float b)=>From(a.n/b);
}
public struct Quaternion {
 public N.Quaternion n;
 public Quaternion(N.Quaternion q){n=q;}
 public static Quaternion identity=>new(N.Quaternion.Identity);
 public static Quaternion Euler(float x,float y,float z)=>new(N.Quaternion.CreateFromYawPitchRoll(y*MathF.PI/180,x*MathF.PI/180,z*MathF.PI/180));
 public static Quaternion FromToRotation(Vector3 a,Vector3 b){
   var u=N.Vector3.Normalize(a.n);var v=N.Vector3.Normalize(b.n);var axis=N.Vector3.Cross(u,v);
   if(axis.LengthSquared()<1e-9f)return N.Vector3.Dot(u,v)<0?Euler(180,0,0):identity;
   return new(N.Quaternion.CreateFromAxisAngle(N.Vector3.Normalize(axis),MathF.Acos(Math.Clamp(N.Vector3.Dot(u,v),-1,1))));
 }
 public static Vector3 operator *(Quaternion q,Vector3 v)=>Vector3.From(N.Vector3.Transform(v.n,q.n));
}
public class Transform {
 public static implicit operator bool(Transform t)=>t!=null;
 public Transform parent;
 public string name;
 public Vector3 localPosition,localScale=Vector3.one;
 public Quaternion localRotation=Quaternion.identity;
 public bool active=true;public Transform gameObject=>this;
 public void SetActive(bool b){active=b;}
 public bool Visible=>active&&(parent==null||parent.Visible);
 public List<Mesh> surfaces=new();
 public Vector3 Place(Vector3 v){v=new(v.x*localScale.x,v.y*localScale.y,v.z*localScale.z);v=localRotation*v+localPosition;return parent==null?v:parent.Place(v);}
}
public class Mesh {
 public List<Vector3> vs=new(),ns=new();public List<Vector2> uv=new();public List<int> tri=new();
 public void Clear(){vs.Clear();ns.Clear();uv.Clear();tri.Clear();}
 public void SetVertices(List<Vector3> v)=>vs=new(v);
 public void SetUVs(int i,List<Vector2> u)=>uv=new(u);
 public void SetTriangles(List<int> t,int i)=>tri=new(t);
 public void RecalculateNormals(){
  ns=vs.Select(x=>Vector3.zero).ToList();
  for(int i=0;i<tri.Count;i+=3){int a=tri[i],b=tri[i+1],c=tri[i+2];var n=Vector3.Cross(vs[b]-vs[a],vs[c]-vs[a]);ns[a]+=n;ns[b]+=n;ns[c]+=n;}
  for(int i=0;i<ns.Count;i++)if(ns[i].n.LengthSquared()>1e-15f)ns[i]=Vector3.From(N.Vector3.Normalize(ns[i].n));
 }
}
}
namespace Veyr {
using UnityEngine;
public enum Expression{ Neutral,Smug,Delighted,Alarmed,Sulking,Suspicious,Exhausted }
public static class Portrait {public static Vector2 Ink(int i)=>new((i+.5f)/32,.5f);}
public class Citizen{ public void ShapeHem(float weight){} public bool onAir,calm;
 public Transform transform=new(){name="root"},coat,head,left,right,armL,armR,shinL,shinR,footL,footR,handL,handR,maw;
}
}
