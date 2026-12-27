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
        [Serializable] public sealed class Line { public string id,speaker,text; }
        [Serializable] public sealed class Script { public Cast[] cast; public Line[] lines; }
        sealed class Take { public float[] data,mouth; public bool windows; }
        [DllImport("VeyrSpeech",CharSet=CharSet.Unicode,ExactSpelling=true,CallingConvention=CallingConvention.Cdecl)]
        static extern int ReadVoice(int profile,int speed,int pitch,string text,[Out] short[] data,int count);

        readonly Dictionary<string,Line> script=new Dictionary<string,Line>();
        readonly Dictionary<string,Cast> cast=new Dictionary<string,Cast>();
        AudioSource source;
        Line pending,working;
        Take playing;
        Task<Take> job;
        float cuedAt,startedAt,expected;
        bool bridge,warned;
        public Line Caption {get; private set;}
        public int Processed {get; private set;}
        // Verification only. Makes the next Windows render fail the way a broken install would.
        public bool Sabotage {set {sabotage=value;if(!value)bridge=native;}}
        bool sabotage,native;
        public bool Bridged=>bridge;
        public int Rendered {get; private set;}
        // Lines voiced by an installed Windows voice. The rest use the project's own murmur.
        public int Spoken {get; private set;}
        public bool Bridge=>bridge;
        public float LastLevel {get; private set;}
        public float LastPitch {get; private set;}
        public bool Measuring;
        public float Volume
        {
            set {source.volume=Mathf.Clamp01(value);if(value<=0)Silence();}
        }
        public bool Active=>source&&source.isPlaying;
        // Seconds since this cue began, and whether its natural reading time has passed.
        public bool Finished=>Caption==null||(!Active&&pending==null&&job==null&&Time.unscaledTime-cuedAt>expected);

        // Mouth opening for the current speaker. Lips still move for a muted or silent device.
        public float Mouth
        {
            get
            {
                if(Caption==null)return 0;
                float t=Time.unscaledTime-(playing!=null?startedAt:cuedAt);
                if(playing!=null)
                {
                    int k=(int)(t*source.pitch*50);
                    return k>=0&&k<playing.mouth.Length?playing.mouth[k]:0;
                }
                if(pending!=null||job!=null||t>expected)return 0;
                return Mathf.Clamp01(.12f+.55f*Mathf.Abs(Mathf.Sin(t*14.1f))*Mathf.PerlinNoise(t*3.1f,2)*2);
            }
        }

        public static Script Load()
        {
            var data=JsonUtility.FromJson<Script>(Resources.Load<TextAsset>("Lines").text);
            var voices=new HashSet<string>();
            foreach(var who in data.cast)
                if(!who.Valid||!voices.Add(who.name))throw new FormatException("Bad voice "+who.name);
            var ids=new HashSet<string>();
            foreach(var line in data.lines)
                if(string.IsNullOrWhiteSpace(line.id)||!ids.Add(line.id)||string.IsNullOrWhiteSpace(line.text)||
                    line.text.Length>180||!voices.Contains(line.speaker??""))
                    throw new FormatException("Bad switchboard line "+line.id);
            return data;
        }
        void Awake()
        {
            source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;
            var data=Load();
            foreach(var who in data.cast)cast.Add(who.name,who);
            foreach(var line in data.lines)script.Add(line.id,line);
            native=bridge=!Application.isEditor && File.Exists(Path.Combine(Application.dataPath,"..","VeyrSpeech.dll"));
        }
        public void Cue(string id)
        {
            if(string.IsNullOrEmpty(id)||!script.TryGetValue(id,out var line)){Skip();return;}
            Begin(line);
        }
        // Decision-dependent copy, read by a member of the cast. The caption keeps every word.
        public void Say(string speaker,string text)=>Begin(new Line {id="live",speaker=speaker,text=text});
        void Begin(Line line)
        {
            Skip();
            Caption=line;cuedAt=Time.unscaledTime;expected=1.1f+line.text.Length*.056f;
            if(source.volume>0&&cast.ContainsKey(line.speaker))pending=line;
        }
        public void Skip(){Silence();Caption=null;}
        void Silence()
        {
            pending=null;playing=null;
            if(!source)return;
            source.Stop();
            if(source.clip){var old=source.clip;source.clip=null;Destroy(old);}
        }
        void OnDestroy(){Silence();}

        static Take Render(Line line,Cast who,bool useBridge)
        {
            float[] raw=null;
            if(useBridge&&line.text.Length<=180)
            {
                var pcm=new short[Voice.Rate*16];
                raw=Voice.Trim(pcm,ReadVoice(who.profile,who.rate,who.pitch,line.text,pcm,pcm.Length));
            }
            bool windows=raw!=null;
            var data=Voice.Shape(raw??Voice.Murmur(line.text,who),who);
            return new Take {data=data,mouth=Voice.Envelope(data),windows=windows};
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
                    // Try this line again with the built-in voice.
                    if(bridge&&working==Caption)pending=working;
                    if(!bridge)pending=null;
                    bridge=false;
                    if(!warned)Debug.LogWarning("Windows speech unavailable. Using the built-in voice.");
                    warned=true;
                }
                else
                {
                    Rendered++;if(job.Result.windows)Spoken++;
                    if(Measuring)
                    {
                        LastLevel=20*Mathf.Log10(Mathf.Max(1e-5f,Voice.Loudness(job.Result.data)));
                        LastPitch=Voice.Measure(job.Result.data,job.Result.windows?cast[working.speaker].shape:1).hz;
                    }
                    if(working==Caption&&pending==null&&source.volume>0)
                    {
                        playing=job.Result;
                        source.clip=AudioClip.Create(working.id,playing.data.Length,1,Voice.Rate,false);
                        source.clip.SetData(playing.data,0);
                        // The murmur already has its own resonances.
                        source.pitch=playing.windows?cast[working.speaker].shape:1;
                        source.Play();startedAt=Time.unscaledTime;
                        expected=Mathf.Max(expected,startedAt-cuedAt+playing.data.Length/(Voice.Rate*source.pitch)+.35f);
                    }
                }
                job=null;
            }
            if(pending==null)return;
            var next=working=pending;pending=null;
            var who=cast[next.speaker];bool useBridge=bridge,broken=sabotage;
            job=Task.Run(()=>broken&&useBridge?throw new DllNotFoundException():Render(next,who,useBridge));
        }
    }
}
