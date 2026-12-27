using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Veyr
{
    // Decides who plays, and when they may stop. One cue is held at a time. The band writes it out a
    // second at a time on a quiet thread, and the first few seconds are enough to begin.
    public sealed partial class Foley
    {
        sealed class Page {public int layer,at;public float[] sound;}
        sealed class Stand
        {
            public Cue cue;
            public AudioClip[] clips;
            public AudioSource[] parts;
            public float[] mix,goal;
            public int[] written;
            public int from,bar=-1,barFrames;
            public float level=1;
            public bool started;
            public volatile bool dropped;
            public Exception fault;
            public readonly ConcurrentQueue<Page> pages=new ConcurrentQueue<Page>();
            public readonly SemaphoreSlim room=new SemaphoreSlim(4);
            public bool Ready()
            {
                for(int i=0;i<clips.Length;i++)if(written[i]<Mathf.Min(4*Band.Rate,clips[i].samples))return false;
                return true;
            }
        }
        Stand now,next;
        readonly List<Stand> leaving=new List<Stand>();
        readonly Dictionary<string,Stand> stings=new Dictionary<string,Stand>();
        readonly Dictionary<string,int> places=new Dictionary<string,int>();
        readonly ConcurrentQueue<float[]> spare=new ConcurrentQueue<float[]>();
        AudioSource fanfare;
        string wanted="",asked="";
        float askedAt,drive,trouble,duck=1,hold,loud;
        // For tests and the scripted runs.
        public string Playing=>now?.cue.id;
        public int Turns {get;private set;}
        public int Layers {get{int n=0;if(now!=null)foreach(float m in now.mix)if(m>.5f)n++;return n;}}

        // The most sound held at once, as Unity keeps it: two channels of floats.
        public long Paper {get;private set;}
        void Weigh(Stand seat)
        {
            long sum=0;void Add(Stand s){if(s!=null)foreach(var c in s.clips)if(c)sum+=c.samples*8L;}
            Add(seat);Add(now);Add(next);foreach(var s in leaving)Add(s);foreach(var s in stings.Values)if(s!=seat)Add(s);
            Paper=Math.Max(Paper,sum);
        }

        // What the scene calls for. Good runs and trouble are 0 to 1.
        public void Perform(string cue,float good=0,float bad=0)
        {
            drive=good;trouble=bad;
            if(cue!=asked){asked=cue;askedAt=Time.unscaledTime;}
        }
        void Rehearse()
        {
            fanfare=gameObject.AddComponent<AudioSource>();fanfare.playOnAwake=false;
            foreach(var cue in Score.Book)if(cue.sting)stings[cue.id]=Seat(cue,0);
            Send(new List<Stand>(stings.Values));
        }
        public void Sting(string id)
        {
            var s=stings[id];
            if(!s.Ready()){Debug.Log("DOO MUSIC sting not ready "+id);return;}
            fanfare.PlayOneShot(s.clips[0],music*1.15f);Duck(s.clips[0].length*.55f,.25f);
            Debug.Log("DOO MUSIC sting "+id);
        }
        void Duck(float seconds,float depth=.55f){hold=Mathf.Max(hold,seconds);duck=Mathf.Min(duck,depth);}

        Stand Seat(Cue cue,int from)
        {
            var s=new Stand{cue=cue,from=from,clips=new AudioClip[cue.layers],mix=new float[cue.layers],goal=new float[cue.layers],written=new int[cue.layers]};
            var band=cue.Write(0);
            s.barFrames=(int)(cue.bar*band.Frame);
            for(int i=0;i<cue.layers;i++)s.clips[i]=AudioClip.Create(cue.id+" "+i,band.Length,2,Band.Rate,false);
            Weigh(s);return s;
        }
        void Send(List<Stand> stands)
        {
            var copyist=new Thread(()=>{foreach(var s in stands)Copy(s);}){IsBackground=true,Name="Copyist",Priority=System.Threading.ThreadPriority.BelowNormal};
            copyist.Start();
        }
        void Copy(Stand s)
        {
            try
            {
                int layers=s.cue.layers;var bands=new Band[layers];
                for(int i=0;i<layers;i++){if(s.dropped)return;bands[i]=s.cue.Write(i);bands[i].Begin(s.from);}
                int length=bands[0].Length;
                for(int done=0;done<length;)
                {
                    int at=(s.from+done)%length,count=Math.Min(Band.Rate,Math.Min(length-at,length-done));
                    for(int i=0;i<layers;i++)
                    {
                        s.room.Wait();if(s.dropped)return;
                        // A page goes to Unity whole, so only full ones can be used again.
                        float[] sound=null;
                        if(count<Band.Rate||!spare.TryDequeue(out sound))sound=new float[count*2];
                        bands[i].Read(sound,count);s.pages.Enqueue(new Page{layer=i,at=at,sound=sound});
                    }
                    done+=count;
                }
            }
            catch(Exception e){s.fault=e;}
        }
        void Turn(Stand s)
        {
            if(s.fault!=null){Debug.LogException(s.fault);s.fault=null;}
            if(!s.pages.TryDequeue(out var p))return;
            s.clips[p.layer].SetData(p.sound,p.at);s.written[p.layer]+=p.sound.Length/2;s.room.Release();
            if(p.sound.Length==Band.Rate*2&&spare.Count<6)spare.Enqueue(p.sound);
        }
        void Strike(Stand s)
        {
            s.dropped=true;s.room.Release();
            if(s.parts!=null)foreach(var a in s.parts)if(a){a.Stop();a.clip=null;Destroy(a);}
            foreach(var c in s.clips)if(c)Destroy(c);
        }

        void Conduct(float dt)
        {
            foreach(var s in stings.Values)Turn(s);
            // A door opened and closed again is not worth a change of tune.
            if(asked!=wanted&&(wanted==""||Time.unscaledTime-askedAt>.25f))wanted=asked;
            if(next!=null&&next.cue.id!=wanted){Strike(next);next=null;}
            if(wanted!=""&&next==null&&now?.cue.id!=wanted)
            {
                places.TryGetValue(wanted,out int from);
                next=Seat(Score.Find(wanted),from);Send(new List<Stand>{next});
            }
            if(next!=null)Turn(next);
            if(now!=null)Turn(now);
            bool waiting=next!=null&&next.Ready();
            if(now!=null)
            {
                float bar=Mathf.Clamp((float)now.barFrames/Band.Rate,.8f,1.7f);
                now.level=Mathf.MoveTowards(now.level,waiting?0:1,dt/bar);
            }
            if(waiting&&(now==null||now.level<.4f))
            {
                if(now!=null)leaving.Add(now);
                now=next;next=null;Turns++;
                now.parts=new AudioSource[now.cue.layers];double start=AudioSettings.dspTime+.06;
                for(int i=0;i<now.parts.Length;i++)
                {
                    var a=now.parts[i]=gameObject.AddComponent<AudioSource>();
                    a.playOnAwake=false;a.loop=true;a.volume=0;a.priority=20;a.clip=now.clips[i];a.timeSamples=now.from;a.PlayScheduled(start);
                }
                Debug.Log($"DOO MUSIC {now.cue.id} from {(float)now.from/Band.Rate:F0} s");
            }

            if((hold-=dt)<=0){hold=0;duck=Mathf.MoveTowards(duck,1,dt*.7f);}
            loud=Mathf.MoveTowards(loud,music*(paused?.16f:1),dt*.8f);
            if(now!=null)Balance(now,dt);
            for(int i=leaving.Count-1;i>=0;i--)
            {
                var s=leaving[i];s.level=Mathf.MoveTowards(s.level,0,dt*.8f);Balance(s,dt);
                if(s.level>0)continue;
                // Streets and offices are picked up where they were left, at the top of a phrase.
                int phrase=s.barFrames*8;
                if(s.cue.layers==1&&s.clips[0].length>60)places[s.cue.id]=s.parts[0].timeSamples/phrase*phrase%s.clips[0].samples;
                Strike(s);leaving.RemoveAt(i);
            }
        }
        void Balance(Stand s,float dt)
        {
            int bar=s.parts[0].timeSamples/s.barFrames;
            if(bar!=s.bar)
            {
                bool first=s.bar<0;s.bar=bar;
                for(int i=0;i<s.goal.Length;i++)
                {
                    s.goal[i]=i==0||(i==1&&drive>=.25f)||(i==2&&drive>=.6f)||(i==3&&trouble>=.5f)?1:0;
                    if(first)s.mix[i]=s.goal[i];
                }
            }
            for(int i=0;i<s.mix.Length;i++)
            {
                s.mix[i]=Mathf.MoveTowards(s.mix[i],s.goal[i],dt*3.5f);
                s.parts[i].volume=loud*duck*s.level*s.mix[i];
            }
        }
        void OnDestroy()
        {
            if(now!=null)Strike(now);if(next!=null)Strike(next);
            foreach(var s in leaving)Strike(s);foreach(var s in stings.Values)Strike(s);
        }
    }
}
