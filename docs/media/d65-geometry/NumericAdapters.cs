using N=System.Numerics;
namespace UnityEngine
{
    // Test-only numeric adapters: never included in the Unity player.
    public struct Vector3
    {
        public float x,y,z;
        public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public static Vector3 zero=>new(0,0,0);
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator *(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
    }
    public struct Quaternion
    {
        N.Quaternion q;
        Quaternion(N.Quaternion q){this.q=q;}
        public static Quaternion identity=>new(N.Quaternion.Identity);
        public static Quaternion Euler(float x,float y,float z)=>new(N.Quaternion.CreateFromAxisAngle(N.Vector3.UnitY,y*Mathf.Deg2Rad)*N.Quaternion.CreateFromAxisAngle(N.Vector3.UnitX,x*Mathf.Deg2Rad)*N.Quaternion.CreateFromAxisAngle(N.Vector3.UnitZ,z*Mathf.Deg2Rad));
        public static Quaternion operator *(Quaternion a,Quaternion b)=>new(a.q*b.q);
        public static Vector3 operator *(Quaternion a,Vector3 b){var v=N.Vector3.Transform(new N.Vector3(b.x,b.y,b.z),a.q);return new(v.X,v.Y,v.Z);}
    }
    public struct Bounds
    {
        public Vector3 min,max;
        public Bounds(Vector3 c,Vector3 s){min=c+s*(-.5f);max=c+s*.5f;}
        public void Encapsulate(Vector3 v){min=new(Math.Min(min.x,v.x),Math.Min(min.y,v.y),Math.Min(min.z,v.z));max=new(Math.Max(max.x,v.x),Math.Max(max.y,v.y),Math.Max(max.z,v.z));}
    }
    public static class Mathf
    {
        public const float Deg2Rad=MathF.PI/180;
        public static float Sin(float x)=>MathF.Sin(x);
        public static float Cos(float x)=>MathF.Cos(x);
    }
}
