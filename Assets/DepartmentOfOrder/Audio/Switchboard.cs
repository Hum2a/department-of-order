using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Veyr
{
    // PCM only lives in the running process. Text is always the source of the subtitle.
    public sealed class Switchboard : MonoBehaviour
    {
        [Serializable] public sealed class Line { public string id,speaker,text; [NonSerialized] public string voice; public string Voice=>voice??speaker; }
        [Serializable] public sealed class Script { public Cast[] cast; public Line[] lines; }
        sealed class Take { public float[] data,mouth; }

        readonly Dictionary<string,Line> script=new Dictionary<string,Line>();
        readonly Dictionary<string,Cast> cast=new Dictionary<string,Cast>();
        AudioSource source;
        Line pending,working;
        Take playing;
        Task<Take> job;
        float cuedAt,startedAt,expected,room,level;
        // Someone in the street is further away than someone on the line.
        const float Afar=.6f;
        bool warned;
        public Line Caption {get; private set;}
        public int Processed {get; private set;}
        public int Rendered {get; private set;}
        public float LastLevel {get; private set;}
        public float LastPitch {get; private set;}
        public bool Measuring;
        public float Volume
        {
            set {level=Mathf.Clamp01(value);Loudness();if(value<=0)Silence();}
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
                    int k=(int)(t*50);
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
        }
        // A staged scene can say how many seconds the line has, and the voice hurries to fit.
        public void Cue(string id,float room=0)
        {
            if(string.IsNullOrEmpty(id)||!script.TryGetValue(id,out var line)){Skip();return;}
            Begin(line,room);
        }
        // Decision-dependent copy, read by a member of the cast. The caption keeps every word.
        public void Say(string speaker,string text)=>Begin(new Line {id="live",speaker=speaker,text=text});
        // A passer-by borrows a voice from the cast, but keeps their own trade on the caption.
        public Line Overhear(string who,string voice,string text)
        {
            var line=new Line {id="street",speaker=who,voice=voice,text=text};
            Begin(line,.25f);return line;
        }
        public bool Passing=>Caption!=null&&Caption.voice!=null;
        void Loudness()=>source.volume=level*(Passing?Afar:1);
        void Begin(Line line,float room=0)
        {
            Skip();
            Caption=line;Loudness();this.room=room;cuedAt=Time.unscaledTime;expected=1.1f+line.text.Length*.056f;
            if(source.volume>0&&cast.ContainsKey(line.Voice))pending=line;
        }
        public void Skip(){Silence();Caption=null;}
        void Silence()
        {
            pending=null;playing=null;
            if(!source)return;
            source.Stop();
            if(source.clip){var old=source.clip;source.clip=null;Retire(old);}
        }
        // Unloading a sound the mixer has only just let go of stops the whole game until its next block,
        // about 20 ms. Give it time to finish first.
        public static void Retire(AudioClip clip)=>Destroy(clip,.5f);
        void OnDestroy(){Silence();}

        // The only place a line becomes sound. A recorded performance for one id would replace it here.
        static Take Render(Line line,Cast who,float room)
        {
            var data=Gibberish.Speak(line.text,who,room);
            return new Take {data=data,mouth=Voice.Envelope(data)};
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
                    // The caption still carries the line.
                    if(!warned)Debug.LogWarning("A line could not be voiced.");
                    warned=true;
                }
                else
                {
                    Rendered++;
                    if(Measuring)
                    {
                        LastLevel=20*Mathf.Log10(Mathf.Max(1e-5f,Voice.Loudness(job.Result.data)));
                        LastPitch=Voice.Measure(job.Result.data).hz;
                    }
                    if(working==Caption&&pending==null&&source.volume>0)
                    {
                        playing=job.Result;
                        using(Frames.Mark("voice.upload")){
                        source.clip=AudioClip.Create(working.id,playing.data.Length,1,Voice.Rate,false);
                        source.clip.SetData(playing.data,0);}
                        source.Play();startedAt=Time.unscaledTime;
                        expected=Mathf.Max(expected,startedAt-cuedAt+(float)playing.data.Length/Voice.Rate+.35f);
                    }
                }
                job=null;
            }
            if(pending==null)return;
            var next=working=pending;pending=null;
            var who=cast[next.Voice];float space=room;
            job=Task.Run(()=>Render(next,who,space));
        }
    }
}
