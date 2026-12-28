using System;
using System.Collections.Generic;
using System.Globalization;

namespace Veyr
{
    // The Ministry's own band. Every instrument is worked out from pulses, strings and noise, so a
    // cue is a page of notes rather than a recording. It plays a second at a time, which keeps a
    // long piece out of memory until it is needed. Free of Unity, so it can be measured alone.
    public sealed class Band
    {
        public const int Rate=32000;
        const double Tau=Math.PI*2;
        const int Lead=6*Rate;
        enum Hit { Note, Kick, Stamp, Type, Brush, Ding, Carriage, Bell, Clang, Boom, Crash, Cup }
        struct Event {public int start;public Hit hit;public Voicing voice;public float hz,length,loud,pan;public uint seed;}

        public readonly int Length,Frame;   // Frames in the cue, and in one beat.
        public readonly float Beat;         // Seconds.
        public readonly bool Loop;
        public int Notes=>events.Count;
        readonly List<Event> events=new List<Event>(2048);
        readonly float swing;
        uint seed=2463534242;

        public Band(float tempo,float beats,float swing=0,bool loop=true)
        {
            Frame=(int)Math.Round(60/tempo*Rate);Beat=(float)Frame/Rate;
            this.swing=swing;Loop=loop;Length=(int)Math.Round(beats*Frame);
        }
        static float Draw(ref uint s){s^=s<<13;s^=s>>17;s^=s<<5;return (s&0xFFFFFF)/16777216f;}
        float Draw()=>Draw(ref seed);

        // "D5:.75 E5:.25 r:1 D4+F4+A4!:2" from a given beat. Returns the beat it stops on.
        public float Play(Voicing voice,float at,string part,float loud=1,float pan=0,int shift=0,float hold=.94f)
        {
            foreach(string item in part.Split(new[]{' ','|','\n','\r'},StringSplitOptions.RemoveEmptyEntries))
            {
                int colon=item.LastIndexOf(':');float beats=Number(item.Substring(colon+1));
                string what=item.Substring(0,colon);float accent=1;
                if(what.EndsWith("!")){accent=1.3f;what=what.Substring(0,what.Length-1);}
                if(what!="r")
                {
                    var notes=what.Split('+');float each=loud*accent*(float)Math.Pow(notes.Length,-.6);
                    for(int i=0;i<notes.Length;i++)
                        Note(voice,at,beats*hold,Pitch(notes[i])+shift,each*(.94f+.12f*Draw()),pan+(notes.Length>1?(i-(notes.Length-1)*.5f)*.16f:0));
                }
                at+=beats;
            }
            return at;
        }
        public static float Number(string s)=>float.Parse(s,CultureInfo.InvariantCulture);
        public static int Pitch(string name)
        {
            int step="C.D.EF.G.A.B".IndexOf(name[0]),k=1;
            if(step<0||name[0]=='.')throw new FormatException("Bad note "+name);
            if(name[k]=='#'){step++;k++;}else if(name[k]=='b'){step--;k++;}
            return 12*(int.Parse(name.Substring(k),CultureInfo.InvariantCulture)+1)+step;
        }
        static float Hertz(float midi)=>(float)(440*Math.Pow(2,(midi-69)/12));
        // Off-beat quavers lean late. Nobody here has ever been early.
        float Place(float beat)
        {
            float whole=(float)Math.Floor(beat),part=beat-whole;
            return whole+(part<.5f?part*(1+swing):.5f+swing*.5f+(part-.5f)*(1-swing));
        }
        public void Note(Voicing v,float beat,float beats,float midi,float loud,float pan=0)
        {
            float start=Place(beat),length=(Place(beat+beats)-start)*Beat;
            Add(new Event{start=(int)((start*Beat+(Draw()-.5f)*v.loose)*Rate),voice=v,hz=Hertz(midi),length=length,loud=loud*v.level,pan=pan+v.pan});
        }
        void Add(Event e)
        {
            e.start=Loop?((e.start%Length)+Length)%Length:Math.Max(0,e.start);
            e.seed=(uint)(events.Count*2654435761L+88172645)|1;events.Add(e);
        }
        void Strike(Hit hit,float beat,float loud,float pan,float hz=0,float length=0)=>
            Add(new Event{hit=hit,start=(int)((Place(beat)*Beat+(Draw()-.5f)*.004f)*Rate),loud=loud,pan=pan,hz=hz,length=length});

        // The office joins in.
        public void Kick(float beat,float loud=1)=>Strike(Hit.Kick,beat,loud*.3f,0);
        public void Stamp(float beat,float loud=1,float pan=.06f)=>Strike(Hit.Stamp,beat,loud*.4f,pan);
        public void Type(float beat,float loud=1,float pan=.32f)=>Strike(Hit.Type,beat,loud*.42f,pan+(Draw()-.5f)*.16f,2300+900*Draw());
        public void Brush(float beat,float loud=1,float pan=-.3f)=>Strike(Hit.Brush,beat,loud*.2f,pan);
        // The end of a line on a very large typewriter.
        public void Ding(float beat,float loud=1,float pan=-.4f,float hz=2093)=>Strike(Hit.Ding,beat,loud*.1f,pan,hz);
        public void Carriage(float beat,float loud=1)=>Strike(Hit.Carriage,beat,loud*.3f,.2f);
        // A tram bell. The city keeps bad time and good bells.
        public void Bell(float beat,string note,float loud=1,float pan=-.25f)=>Strike(Hit.Bell,beat,loud*.13f,pan,Hertz(Pitch(note)));
        // A girder, struck by somebody who has been told not to.
        public void Clang(float beat,float loud=1,float hz=310,float pan=.3f)=>Strike(Hit.Clang,beat,loud*.16f,pan,hz);
        public void Boom(float beat,string note="D2",float loud=1)=>Strike(Hit.Boom,beat,loud*.42f,-.08f,Hertz(Pitch(note)));
        public void Crash(float beat,float loud=1)=>Strike(Hit.Crash,beat,loud*.2f,.15f);
        // A teaspoon on a saucer.
        public void Cup(float beat,float loud=1,float hz=1240,float pan=.42f)=>Strike(Hit.Cup,beat,loud*.13f,pan,hz);

        // ---- Playing ----
        // Sound still to come. Only as long as the longest thing in the part, plus the page being read.
        float[] left,right,hall;
        int Mask;
        public long Work=>left==null?0:left.Length*12L;
        long at;
        Room roomLeft,roomRight;
        float lowL,lowR;
        public float gain=1;

        // Begin at any frame. The player first runs through the bars just before it, in silence,
        // so the first sample already carries the echo of the last.
        public void Begin(int from=0)
        {
            float longest=0;foreach(var e in events)longest=Math.Max(longest,Longest(e));
            int size=1<<14;while(size<(longest+.01f)*Rate+Rate)size*=2;Mask=size-1;
            left=new float[size];right=new float[size];hall=new float[size];
            roomLeft=new Room(0);roomRight=new Room(37);lowL=lowR=0;at=from;
            if(!Loop){if(from!=0)throw new ArgumentException("A sting has only one beginning");return;}
            at=from-Lead;var quiet=new float[2*Rate];
            for(int i=0;i<Lead/Rate;i++)Read(quiet,Rate);
        }
        public void Read(float[] stereo,int frames)
        {
            if(frames>Rate)throw new ArgumentException("A page is at most a second");
            long end=at+frames;
            for(long k=(long)Math.Floor((double)at/Length);k<=(end-1)/Length;k++)
            {
                if(!Loop&&k!=0)continue;
                long shift=k*Length;
                for(int i=0;i<events.Count;i++){long s=events[i].start+shift;if(s>=at&&s<end)Sound(events[i],s);}
            }
            for(int i=0;i<frames;i++,at++)
            {
                int k=(int)(at&Mask);float wet=hall[k];
                float l=left[k]+roomLeft.Next(wet)*.7f,r=right[k]+roomRight.Next(wet)*.7f;
                left[k]=right[k]=hall[k]=0;
                // Nothing useful lives under 30 Hz.
                lowL+=(l-lowL)*.006f;lowR+=(r-lowR)*.006f;
                float fade=Loop?1:Math.Min(1,Math.Max(0,(Length-at)/(Rate*.4f)));
                stereo[i*2]=Soft((l-lowL)*gain*fade);stereo[i*2+1]=Soft((r-lowR)*gain*fade);
            }
        }
        static float Soft(float x)=>Math.Abs(x)<.5f?x:Math.Sign(x)*(.5f+.42f*(float)Math.Tanh((Math.Abs(x)-.5f)/.42f));

        // A concrete stairwell.
        sealed class Room
        {
            static readonly int[] combs={1687,1601,2053,2251},passes={347,113};
            readonly float[][] lines=new float[6][];
            readonly int[] at=new int[6];
            readonly float[] dull=new float[4];
            public Room(int spread)
            {
                for(int i=0;i<4;i++)lines[i]=new float[combs[i]+spread];
                for(int i=0;i<2;i++)lines[4+i]=new float[passes[i]+spread/3];
            }
            public float Next(float x)
            {
                float wet=0;
                for(int i=0;i<4;i++)
                {
                    var line=lines[i];float y=line[at[i]];dull[i]+=(y-dull[i])*.55f;
                    line[at[i]]=x+dull[i]*.8f;if(++at[i]==line.Length)at[i]=0;wet+=y*.25f;
                }
                for(int i=4;i<6;i++)
                {
                    var line=lines[i];float y=line[at[i]];
                    line[at[i]]=wet+y*.6f;if(++at[i]==line.Length)at[i]=0;wet=y-wet*.6f;
                }
                return wet;
            }
        }

        // Where the sound now being made is going.
        float toLeft,toRight,toHall;
        void Aim(float loud,float pan,float wet)
        {
            pan=Math.Max(-1,Math.Min(1,pan));
            toLeft=loud*(float)Math.Cos((pan+1)*Math.PI/4);toRight=loud*(float)Math.Sin((pan+1)*Math.PI/4);toHall=loud*wet*.707f;
        }
        void Put(long when,double y){int k=(int)(when&Mask);float v=(float)y;left[k]+=v*toLeft;right[k]+=v*toRight;hall[k]+=v*toHall;}

        // How long each thing rings, and how much of it reaches the stairwell.
        static void Ring(Hit hit,out float seconds,out float wet)
        {
            wet=seconds=0;
            switch(hit)
            {
                case Hit.Kick:wet=.04f;seconds=.34f;break;case Hit.Stamp:wet=.3f;seconds=.3f;break;
                case Hit.Type:wet=.05f;seconds=.05f;break;case Hit.Brush:wet=.08f;seconds=.12f;break;
                case Hit.Ding:wet=.5f;seconds=1.5f;break;case Hit.Carriage:wet=.1f;seconds=.36f;break;
                case Hit.Bell:wet=.6f;seconds=3.4f;break;case Hit.Clang:wet=.45f;seconds=.9f;break;
                case Hit.Boom:wet=.35f;seconds=1.3f;break;case Hit.Crash:wet=.3f;seconds=1.8f;break;
                case Hit.Cup:wet=.2f;seconds=.16f;break;
            }
        }
        static float Longest(Event e)
        {
            if(e.hit!=Hit.Note){Ring(e.hit,out float seconds,out _);return seconds;}
            float held=e.length+e.voice.release;
            return e.voice.kind==Kind.String||e.voice.kind==Kind.Bar?Math.Min(e.voice.ring,held):held;
        }
        void Sound(Event e,long when)
        {
            uint s=e.seed;
            if(e.hit==Hit.Note)
            {
                var v=e.voice;Aim(e.loud,e.pan,v.hall);
                if(v.kind==Kind.String)Pluck(v,e.hz,e.length,when,s);
                else if(v.kind==Kind.Reed)Blow(v,e.hz,e.length,when,s);
                else if(v.kind==Kind.Bar)Mallet(v,e.hz,e.length,when);
                else if(v.kind==Kind.Tine)Tine(v,e.hz,e.length,when);
                else Whistle(v,e.hz,e.length,when,s);
                return;
            }
            Ring(e.hit,out float seconds,out float wet);
            Aim(e.loud,e.pan,wet);
            double low=0,mid=0,hz=e.hz;int count=(int)(seconds*Rate);
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate,n=Draw(ref s)*2-1,y=0;
                switch(e.hit)
                {
                    case Hit.Kick:y=(Math.Sin(Tau*(47*t+3.1*(1-Math.Exp(-34*t))))*Math.Exp(-9.5*t)*1.05+n*Math.Exp(-260*t)*.25)*Math.Min(1,t*2000);break;
                    case Hit.Stamp:low+=(n-low)*.42;y=low*Math.Exp(-24*t)*1.15+Sin(172-190*t,t)*Math.Exp(-27*t)*.7+(n-low)*Math.Exp(-75*t)*.5;break;
                    case Hit.Type:low+=(n-low)*.3;y=(n-low)*Math.Exp(-170*t)*.8+Sin(hz,t)*Math.Exp(-150*t)*.24+Sin(410,t)*Math.Exp(-120*t)*.2;break;
                    case Hit.Brush:low+=(n-low)*.55;y=(n-low)*Math.Exp(-38*t);break;
                    case Hit.Ding:y=(Sin(hz,t)*Math.Exp(-3.4*t)+Sin(hz*2.76,t)*Math.Exp(-8*t)*.35+Sin(hz*5.4,t)*Math.Exp(-17*t)*.15)*Math.Min(1,t*3000)*Math.Min(1,(1.5-t)*9);break;
                    case Hit.Carriage:low+=(n-low)*.4;y=(n-low)*Math.Exp(-130*(t%.03))*(.4+t*1.8)*(t<.33?1:0);break;
                    case Hit.Bell:y=(Sin(hz,t)*Math.Exp(-1.3*t)+Sin(hz*2.003,t)*Math.Exp(-1.9*t)*.5+Sin(hz*2.41,t)*Math.Exp(-3.3*t)*.24+Sin(hz*3.01,t)*Math.Exp(-3.1*t)*.26+Sin(hz*4.5,t)*Math.Exp(-6*t)*.14)*Math.Min(1,t*1500)*Math.Min(1,(3.4-t)*3);break;
                    case Hit.Clang:y=(Sin(hz,t)*Math.Exp(-7*t)*.7+Sin(hz*2.71,t)*Math.Exp(-9*t)+Sin(hz*4.17,t)*Math.Exp(-14*t)*.7+Sin(hz*6.83,t)*Math.Exp(-24*t)*.5+n*Math.Exp(-180*t))*Math.Min(1,(.9-t)*9);break;
                    case Hit.Boom:low+=(n-low)*.05;y=(Math.Sin(Tau*(hz*t+.5*(1-Math.Exp(-24*t))))*Math.Exp(-3.4*t)+Sin(hz*1.504,t)*Math.Exp(-6*t)*.4+low*Math.Exp(-22*t)*1.6)*Math.Min(1,t*900)*Math.Min(1,(1.3-t)*6);break;
                    case Hit.Crash:low+=(n-low)*.5;mid+=(low-mid)*.12;y=((n-low)*.8+(low-mid)*.35)*Math.Exp(-2.9*t)*Math.Min(1,t*400)*Math.Min(1,(1.8-t)*4);break;
                    case Hit.Cup:y=(Sin(hz,t)+Sin(hz*2.61,t)*.5)*Math.Exp(-48*t)*Math.Min(1,t*3000);break;
                }
                Put(when+i,y);
            }
        }
        static double Sin(double hz,double t)=>Math.Sin(Tau*hz*t);

        // A saw with its corner rounded off, so high notes do not whistle.
        static double Saw(double phase,double step)
        {
            double y=2*phase-1;
            if(phase<step){double t=phase/step;y-=t+t-t*t-1;}
            else if(phase>1-step){double t=(phase-1)/step;y-=t*t+t+t+1;}
            return y;
        }
        // Reeds and brass: two players a few cents apart, breath, and a throat that opens with the attack.
        void Blow(Voicing v,double hz,float length,long when,uint s)
        {
            int count=(int)((length+v.release)*Rate);
            double a=Draw(ref s),b=Draw(ref s),low1=0,low2=0,band=0,lead=1+v.detune;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate;
                double open=1-Math.Exp(-t/v.attack),env=open*(v.sustain+(1-v.sustain)*Math.Exp(-t/v.decay));
                if(t>length){double u=Math.Max(0,1-(t-length)/v.release);env*=u*u;}
                double sway=v.vibrato*Math.Min(1,Math.Max(0,t-.16)*4)*Math.Sin(Tau*5.4*t)-v.scoop*Math.Exp(-t/.035);
                double f=hz*(1+sway),sa=f/Rate,sb=f*lead/Rate;
                a+=sa;if(a>=1)a-=1;b+=sb;if(b>=1)b-=1;
                double x=v.square?(a<.5?.42:-.42)+Saw(b,sb)*.4:(Saw(a,sa)+Saw(b,sb))*.5;
                x+=(Draw(ref s)*2-1)*v.breath*(1+3*Math.Exp(-t/.03));
                double cut=Math.Min(.42*Rate,hz*v.dark+v.bright*env*(1+v.bite*Math.Exp(-t/.07)));
                double k=1-Math.Exp(-Tau*cut/Rate);low1+=(x-low1)*k;low2+=(low1-low2)*k;
                double y=low2;
                if(v.mute>0){band+=(low2-band)*(1-Math.Exp(-Tau*v.mute/Rate));y=low2-band;}
                if(v.tremolo>0)y*=1-v.tremolo*(.5+.5*Math.Sin(Tau*6.1*t));
                Put(when+i,y*env);
            }
        }
        readonly double[] loop=new double[2048];
        // A plucked string: a burst of noise going round a loop that dulls it a little each time.
        void Pluck(Voicing v,double hz,float length,long when,uint s)
        {
            double period=Rate/hz-.5;int size=Math.Max(2,Math.Min(loop.Length-1,(int)period)),n=size+1;double frac=period-size,soft=0;
            for(int i=0;i<n;i++){soft+=(Draw(ref s)*2-1-soft)*v.pick;loop[i]=soft;}
            int count=(int)(Math.Min(v.ring,length+v.release)*Rate);
            double keep=Math.Pow(.001,1/(hz*v.ring)),last=0,body=0;int at=0;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate;int next=at+1==n?0:at+1;
                double x=loop[at]*frac+loop[next]*(1-frac),y=(x+last)*.5*keep;last=x;loop[at]=y;at=next;
                body+=(x-body)*Math.Min(1,Tau*v.bright/Rate);
                double end=t>length?Math.Max(0,1-(t-length)/v.release):1;
                end*=Math.Min(1,(count-i)*.004);
                Put(when+i,body*end*end*2.2*Math.Min(1,t*900));
            }
        }
        // Wooden and metal bars. The second partial says which.
        void Mallet(Voicing v,double hz,float length,long when)
        {
            double ring=Math.Min(v.ring,length+v.release);int count=(int)(ring*Rate);double fall=4.6/v.ring;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate,y=Sin(hz,t)*Math.Exp(-fall*t)+Sin(hz*v.ratio,t)*Math.Exp(-fall*3.2*t)*v.shine+Sin(hz*v.ratio*2.4,t)*Math.Exp(-fall*9*t)*v.shine*.4;
                if(v.tremolo>0)y*=1-v.tremolo*(.5+.5*Math.Sin(Tau*5.1*t));
                double end=t>length?Math.Max(0,1-(t-length)/v.release):1;
                Put(when+i,y*end*Math.Min(1,t*1800)*Math.Min(1,(ring-t)*60));
            }
        }
        // An electric piano that was requisitioned.
        void Tine(Voicing v,double hz,float length,long when)
        {
            int count=(int)((length+v.release)*Rate);double fall=2.2/v.ring;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate,bite=v.shine*(.35+.65*Math.Exp(-6*t));
                double y=Math.Sin(Tau*hz*t+bite*Math.Sin(Tau*hz*v.ratio*t))*Math.Exp(-fall*t)+Sin(hz*14,t)*Math.Exp(-60*t)*.05;
                if(v.tremolo>0)y*=1-v.tremolo*(.5+.5*Math.Sin(Tau*4.3*t));
                double end=t>length?Math.Max(0,1-(t-length)/v.release):1;
                Put(when+i,y*end*end*Math.Min(1,t*700));
            }
        }
        void Whistle(Voicing v,double hz,float length,long when,uint s)
        {
            int count=(int)((length+v.release)*Rate);double phase=0,air=0;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate,env=1-Math.Exp(-t/v.attack);
                if(t>length)env*=Math.Max(0,1-(t-length)/v.release);
                phase+=hz*(1+v.vibrato*Math.Min(1,Math.Max(0,t-.12)*3)*Math.Sin(Tau*5.7*t)-v.scoop*Math.Exp(-t/.04))/Rate;
                air+=(Draw(ref s)*2-1-air)*.3;
                Put(when+i,(Math.Sin(Tau*phase)+.12*Math.Sin(Tau*2*phase)+air*v.breath)*env);
            }
        }
    }

    public enum Kind { Reed, String, Bar, Tine, Whistle }

    // One chair in the band.
    public sealed class Voicing
    {
        public Kind kind;
        public bool square;
        public float level=.2f,pan,hall=.25f,attack=.02f,decay=.3f,sustain=.8f,release=.09f,detune=.004f,vibrato,scoop,
            breath,dark=2,bright=2400,bite,mute,tremolo,pick=.6f,ring=2,loose=.008f,ratio=4,shine=.3f;

        public static readonly Voicing
            // A harmonium with a slow puncture.
            Organ=new Voicing{level=.17f,pan=-.22f,hall=.35f,attack=.035f,sustain=.9f,release=.12f,detune=.0075f,breath=.03f,dark=2.4f,bright=1500,tremolo=.14f,square=true},
            // The front row.
            Brass=new Voicing{level=.25f,pan=.1f,hall=.35f,attack=.018f,decay=.22f,sustain=.72f,release=.1f,detune=.0045f,vibrato=.006f,scoop=.03f,breath=.02f,dark=1.4f,bright=3000,bite=.9f},
            // The same row, asked to be discreet.
            Muted=new Voicing{level=.42f,pan=.24f,hall=.3f,attack=.014f,decay=.16f,sustain=.62f,release=.07f,detune=.003f,vibrato=.008f,scoop=.02f,breath=.03f,dark=1.8f,bright=3400,bite=.7f,mute=900},
            Low=new Voicing{level=.3f,pan=-.06f,hall=.16f,attack=.02f,decay=.2f,sustain=.66f,release=.07f,detune=.003f,scoop=.02f,breath=.015f,dark=2.6f,bright=620,bite=1.2f},
            Bass=new Voicing{kind=Kind.String,level=.62f,pan=-.03f,hall=.07f,pick=.32f,ring=2.2f,bright=1500,release=.06f,loose=.004f},
            Wire=new Voicing{kind=Kind.String,level=.42f,pan=.36f,hall=.25f,pick=.85f,ring=1.5f,bright=5200,release=.08f},
            // A squeezebox with opinions.
            Squeeze=new Voicing{level=.2f,pan=-.12f,hall=.24f,attack=.028f,decay=.2f,sustain=.82f,release=.07f,detune=.011f,breath=.02f,dark=3.2f,bright=2600,bite=.4f},
            // The Ministry choir. Attendance is recorded.
            Choir=new Voicing{level=.17f,hall=.7f,attack=.16f,sustain=.95f,release=.4f,detune=.009f,vibrato=.007f,breath=.05f,dark=1.6f,bright=700},
            // Something with a plug.
            Pulse=new Voicing{level=.16f,pan=.2f,hall=.2f,attack=.004f,decay=.09f,sustain=.18f,release=.05f,detune=.005f,dark=1.4f,bright=2600,bite=1,square=true},
            Wood=new Voicing{kind=Kind.Bar,level=.3f,pan=.28f,hall=.25f,ring=.55f,release=.2f,ratio=3.93f,shine=.35f},
            Vibes=new Voicing{kind=Kind.Bar,level=.2f,pan=.2f,hall=.4f,ring=2.4f,release=.35f,ratio=4,shine=.22f,tremolo=.35f},
            Celesta=new Voicing{kind=Kind.Bar,level=.2f,pan=.18f,hall=.45f,ring=1.1f,release=.4f,ratio=2.98f,shine=.3f},
            Piano=new Voicing{kind=Kind.Tine,level=.19f,pan=-.18f,hall=.28f,ring=2.2f,release=.16f,ratio=1,shine=1.1f,tremolo=.16f},
            Pipe=new Voicing{kind=Kind.Whistle,level=.17f,pan=-.1f,hall=.45f,attack=.03f,release=.08f,vibrato=.009f,scoop=.025f,breath=.16f};
    }
}
