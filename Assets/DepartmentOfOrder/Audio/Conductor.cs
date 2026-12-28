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
        // A tune is written a few seconds ahead of the needle, round and round the same short reel.
        // Whole tunes took 69 MiB.
        public const int Reel=8*Band.Rate;
        sealed class Page {public int layer,at;public float[] sound;}
        sealed class Stand
        {
            public Cue cue;
            public AudioClip[] clips;
            public AudioSource[] parts;
            public float[] mix,goal;
            public long[] written;public long work;
            public int from,bar=-1,barFrames,length,last;
            public long heard;      // Frames played since it came in.
            public int Place=>(int)((from+heard)%length);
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
        readonly MusicPlan plan=new MusicPlan();
        float drive,trouble,duck=1,hold,loud;
        bool mainSpeech;
        // For tests and the scripted runs.
        public string Playing=>now?.cue.id;
        public int Turns {get;private set;}
        public int Layers {get{int n=0;if(now!=null)foreach(float m in now.mix)if(m>.5f)n++;return n;}}

        // The most sound held at once: finished sound as Unity keeps it, and the copyists' desks.
        public long Held {get;private set;}
        void Weigh(Stand seat)
        {
            long sum=0;void Add(Stand s){if(s==null)return;sum+=System.Threading.Interlocked.Read(ref s.work);foreach(var c in s.clips)if(c)sum+=c.samples*8L;}
            Add(seat);Add(now);Add(next);foreach(var s in leaving)Add(s);foreach(var s in stings.Values)if(s!=seat)Add(s);
            Held=Math.Max(Held,sum);
        }

        // What the scene calls for. Good runs and trouble are 0 to 1. Main speech lowers music; mutters do not.
        public void Perform(string cue,float good=0,float bad=0,bool mainSpeech=false)
        {
            drive=good;trouble=bad;this.mainSpeech=mainSpeech;plan.Ask(cue);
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
            var s=new Stand{cue=cue,from=from,clips=new AudioClip[cue.layers],mix=new float[cue.layers],goal=new float[cue.layers],written=new long[cue.layers]};
            var band=cue.Write(0);
            s.barFrames=(int)(cue.bar*band.Frame);s.length=band.Length;
            for(int i=0;i<cue.layers;i++)s.clips[i]=AudioClip.Create(cue.id+" "+i,cue.sting?band.Length:Reel,2,Band.Rate,false);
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
                long desk=0;foreach(var b in bands)desk+=b.Work;System.Threading.Interlocked.Exchange(ref s.work,desk);
                bool once=s.cue.sting;int length=bands[0].Length;
                for(int done=0;!once||done<length;)
                {
                    int at=done,count=once?Math.Min(Band.Rate,length-done):Band.Rate;
                    for(int i=0;i<layers;i++)
                    {
                        s.room.Wait();if(s.dropped)return;
                        // A page goes to Unity whole, so only full ones can be used again.
                        float[] sound=null;
                        if(count<Band.Rate||!spare.TryDequeue(out sound))sound=new float[count*2];
                        bands[i].Read(sound,count);s.pages.Enqueue(new Page{layer=i,at=at,sound=sound});
                    }
                    done+=count;if(!once&&done==Reel)done=0;
                }
            }
            catch(Exception e){s.fault=e;}
            finally{System.Threading.Interlocked.Exchange(ref s.work,0);}
        }
        void Turn(Stand s)
        {
            if(s.fault!=null){Debug.LogException(s.fault);s.fault=null;}
            // Never write over what is about to be heard. A full reel leaves the copyist waiting.
            if(!s.pages.TryPeek(out var p)||(!s.cue.sting&&s.written[p.layer]+Band.Rate>s.heard+Reel))return;
            s.pages.TryDequeue(out p);
            using(Frames.Mark("music.upload"))s.clips[p.layer].SetData(p.sound,p.at);s.written[p.layer]+=p.sound.Length/2;s.room.Release();
            if(p.sound.Length==Band.Rate*2&&spare.Count<6)spare.Enqueue(p.sound);
        }
        void Strike(Stand s)
        {
            if(s==null||s.dropped)return;
            s.dropped=true;s.room.Release();
            if(s.parts!=null)foreach(var a in s.parts)if(a){a.Stop();a.clip=null;Destroy(a);}
            foreach(var c in s.clips)if(c)Switchboard.Retire(c);
        }

        void SavePlace(Stand s)
        {
            // Streets and offices are picked up where they were left, at the top of a phrase.
            if(s.cue.layers==1&&s.length>60*Band.Rate)places[s.cue.id]=MusicPlan.PhraseStart(s.Place,s.barFrames*8,s.length);
        }
        void Conduct(float dt)
        {
            foreach(var s in stings.Values)Turn(s);
            plan.Update(dt,cue=>next!=null&&next.cue.id==cue&&next.Ready());
            string wanted=plan.Wanted;
            if(next!=null&&next.cue.id!=wanted){Strike(next);next=null;}
            if(wanted!=""&&next==null&&(now==null||now.cue.id!=wanted))
            {
                places.TryGetValue(wanted,out int from);
                next=Seat(Score.Find(wanted),from);Send(new List<Stand>{next});
            }
            if(next!=null)Turn(next);
            if(now!=null)Turn(now);

            if(plan.StartPending)
            {
                if(now!=null){now.level=plan.Level;leaving.Add(now);}
                now=next;next=null;Turns++;Weigh(now);
                now.parts=new AudioSource[now.cue.layers];double start=AudioSettings.dspTime+.06;
                for(int i=0;i<now.parts.Length;i++)
                {
                    var a=now.parts[i]=gameObject.AddComponent<AudioSource>();
                    a.playOnAwake=false;a.loop=true;a.volume=0;a.priority=20;a.clip=now.clips[i];a.PlayScheduled(start);
                }
                plan.Started(now.cue.id,(float)now.barFrames/Band.Rate);
                Debug.Log($"DOO MUSIC {now.cue.id} from {(float)now.from/Band.Rate:F0} s");
            }
            if(plan.ReleasePending)
            {
                if(now!=null){SavePlace(now);Strike(now);now=null;}
                plan.Released();
            }
            if(now!=null)now.level=plan.Level;

            if((hold-=dt)<=0){hold=0;duck=Mathf.MoveTowards(duck,1,dt*.7f);}
            loud=Mathf.MoveTowards(loud,MusicPlan.Mix(music,mainSpeech,paused),dt*MusicPlan.MasterRise);
            if(now!=null)Balance(now,dt);
            for(int i=leaving.Count-1;i>=0;i--)
            {
                var s=leaving[i];s.level=Mathf.MoveTowards(s.level,0,dt*MusicPlan.ReleaseRate);Balance(s,dt);
                if(s.level>0)continue;
                SavePlace(s);Strike(s);leaving.RemoveAt(i);
            }
        }
        void Balance(Stand s,float dt)
        {
            int needle=s.parts[0].timeSamples,moved=(needle-s.last+Reel)%Reel;
            // The needle can be reported a hair behind where it was.
            if(moved<Reel-Band.Rate/2){s.heard+=moved;s.last=needle;}
            int bar=s.Place/s.barFrames;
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
        void ReleaseConductor()
        {
            if(fanfare){fanfare.Stop();fanfare.clip=null;}
            if(now!=null){Strike(now);now=null;}
            if(next!=null){Strike(next);next=null;}
            foreach(var s in leaving)Strike(s);
            leaving.Clear();
            foreach(var s in stings.Values)Strike(s);
            stings.Clear();
            if(fanfare)Destroy(fanfare);
            fanfare=null;
        }
    }
}
