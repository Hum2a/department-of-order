// Just enough of the engine for Foley to run in a console. Sources write down what they are told to play.
namespace UnityEngine
{
    public class Object
    {
        public bool gone;
        public static void Destroy(Object o){if(o!=null)o.gone=true;}
        public static implicit operator bool(Object? o)=>o is not null&&!o.gone;
    }
    public class MonoBehaviour:Object {public GameObject gameObject=null!;}
    public sealed class Transform {public Vector3 position;}
    public struct Vector3 {public Vector3(float x,float y,float z){}}
    public sealed class GameObject:Object
    {
        public static readonly List<AudioSource> Sources=new();
        public GameObject(string name){}
        public T AddComponent<T>() where T:new()
        {
            var c=new T();if(c is MonoBehaviour m)m.gameObject=this;if(c is AudioSource a)Sources.Add(a);return c;
        }
    }
    public sealed class AudioClip:Object
    {
        public string name="";public int samples,channels,frequency;public float[] data=[];
        public float length=>(float)samples/frequency;
        public static AudioClip Create(string name,int n,int channels,int rate,bool stream)=>new(){name=name,samples=n,channels=channels,frequency=rate,data=new float[n*channels]};
        public void SetData(float[] from,int at)=>Array.Copy(from,0,data,at*channels,from.Length);
    }
    public sealed class AudioSource:Object
    {
        public static Action<AudioSource,AudioClip,float>? Shot;
        public static Action<AudioSource>? Halt;
        public AudioClip? clip;public bool loop,playOnAwake;public int priority,timeSamples;
        public float volume=1,pitch=1,spatialBlend,maxDistance,minDistance;public Transform transform=new();
        public void Play(){} public void PlayScheduled(double at){} public void Pause(){} public void UnPause(){}
        public void Stop()=>Halt?.Invoke(this);
        public void PlayOneShot(AudioClip c,float level)=>Shot?.Invoke(this,c,level);
    }
    public static class AudioSettings {public static double dspTime;}
    public static class Time {public static float unscaledDeltaTime,unscaledTime;}
    public static class Debug {public static void Log(object o){} public static void LogException(Exception e)=>throw e;}
    public static class Random {public static float Range(float a,float b)=>(a+b)/2;}
    public static class Mathf
    {
        public const float PI=MathF.PI;
        public static float Sin(float x)=>(float)Math.Sin(x);public static float Cos(float x)=>(float)Math.Cos(x);
        public static float Exp(float x)=>(float)Math.Exp(x);public static float Pow(float x,float y)=>(float)Math.Pow(x,y);
        public static float Abs(float x)=>Math.Abs(x);public static float Sign(float x)=>x>=0?1:-1;
        public static float Min(float a,float b)=>a<b?a:b;public static float Max(float a,float b)=>a>b?a:b;
        public static int Min(int a,int b)=>a<b?a:b;public static int Max(int a,int b)=>a>b?a:b;
        public static float Clamp(float x,float a,float b)=>x<a?a:x>b?b:x;public static float Clamp01(float x)=>Clamp(x,0,1);
        public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t);
        public static float SmoothStep(float a,float b,float t){t=Clamp01(t);return a+(b-a)*t*t*(3-2*t);}
        public static float MoveTowards(float a,float b,float d)=>Abs(b-a)<=d?b:a+Sign(b-a)*d;
    }
}
