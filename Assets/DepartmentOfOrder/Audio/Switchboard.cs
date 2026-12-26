using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Veyr
{
    // PCM only lives in the running process. Text is always the source of the subtitle.
    public sealed class Switchboard : MonoBehaviour
    {
        [Serializable] public sealed class Line
        {
            public string id,speaker,text;
            public int profile,rate;
            public float pitch;
        }
        [Serializable] public sealed class Script { public Line[] lines; }
        [DllImport("VeyrSpeech",CharSet=CharSet.Unicode,ExactSpelling=true,CallingConvention=CallingConvention.Cdecl)]
        static extern int ReadBark(int profile,int speed,string text,[Out] short[] data,int count);

        readonly Dictionary<string,Line> script=new Dictionary<string,Line>();
        AudioSource source;
        Line pending,working;
        Task<float[]> job;
        public Line Caption {get; private set;}
        public int Processed {get; private set;}
        public int Rendered {get; private set;}
        public bool Available {get; private set;}
        public int Profiles {get; private set;}
        public float Volume
        {
            set {source.volume=Mathf.Clamp01(value);if(value<=0)Silence();}
        }
        public bool Active=>source&&source.isPlaying;

        public static Script Load()
        {
            var data=JsonUtility.FromJson<Script>(Resources.Load<TextAsset>("Lines").text);
            var ids=new HashSet<string>();
            foreach(var line in data.lines)
                if(string.IsNullOrWhiteSpace(line.id)||!ids.Add(line.id)||string.IsNullOrWhiteSpace(line.text)||
                    line.text.Length>180||line.rate < -4||line.rate>4||line.pitch<.75f||line.pitch>1.25f||
                    line.profile<0||line.profile>2||string.IsNullOrWhiteSpace(line.speaker))
                    throw new FormatException("Bad switchboard line "+line.id);
            return data;
        }
        void Awake()
        {
            source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;
            foreach(var line in Load().lines)script.Add(line.id,line);
            Available=!Application.isEditor && File.Exists(Path.Combine(Application.dataPath,"..","VeyrSpeech.dll"));
        }
        public void Cue(string id)
        {
            Skip();
            if(string.IsNullOrEmpty(id)||!script.TryGetValue(id,out var line))return;
            Caption=line;
            if(Available&&source.volume>0)pending=line;
        }
        public void Skip(){Silence();Caption=null;}
        void Silence()
        {
            pending=null;
            if(!source)return;
            source.Stop();
            if(source.clip){var old=source.clip;source.clip=null;Destroy(old);}
        }
        void OnDestroy(){Silence();}

        static float[] Render(Line line)
        {
            var pcm=new short[22050*12];
            int n=ReadBark(line.profile,line.rate,line.text,pcm,pcm.Length);
            if(n<=0||n>pcm.Length)return null;
            int end=n-1,start=0;
            while(start<end&&Math.Abs((int)pcm[start])<160)++start;
            while(end>start&&Math.Abs((int)pcm[end])<160)--end;
            start=Math.Max(0,start-200);end=Math.Min(n,end+1200);
            if(end-start<2205)return null;
            var data=new float[end-start];
            // One-pole band limiting for the office intercom. Avoid abrupt edges on clipped syllables.
            float lp=0,bass=0,peak=.025f;
            for(int i=0;i<data.Length;i++)
            {
                float x=pcm[i+start]/32768f;
                lp+=(x-lp)*.72f;bass+=(lp-bass)*.044f;
                float fade=Math.Min(1f,Math.Min(i,data.Length-1-i)/128f);
                data[i]=(lp-bass)*fade;peak=Math.Max(peak,Math.Abs(data[i]));
            }
            for(int i=0;i<data.Length;i++)data[i]*=.81f/peak;
            return data;
        }

        void Update()
        {
            if(job!=null)
            {
                if(!job.IsCompleted)return;
                Processed++;
                if(job.IsFaulted)
                {
                    _=job.Exception;
                    Available=false;
                    pending=null;
                    Debug.LogWarning("Speech unavailable. Continuing with captions.");
                }
                else if(job.Result!=null)
                {
                    Rendered++;Profiles|=1<<working.profile;
                    if(working==Caption&&pending==null&&source.volume>0)
                    {
                        var data=job.Result;
                        source.clip=AudioClip.Create(working.id,data.Length,1,22050,false);
                        source.clip.SetData(data,0);
                        source.pitch=working.pitch;
                        source.Play();
                    }
                }
                job=null;
            }
            if(pending==null)return;
            var next=working=pending;pending=null;
            job=Task.Run(()=>Render(next));
        }
    }
}
