using System;
using System.Collections.Generic;
using System.Globalization;

namespace Veyr
{
    // The Ministry's own band. Every instrument is worked out from pulses, strings and noise, so a
    // cue is a page of notes rather than a recording. Free of Unity, so it can be heard and measured alone.
    public sealed class Band
    {
        public const int Rate=32000;
        const double Tau=Math.PI*2;
        public readonly int Length;             // Frames. A cue wraps, so its last echo lands on its first bar.
        public readonly float Beat;             // Seconds.
        readonly float[] left,right,hallLeft,hallRight;
        readonly float swing;
        uint seed=2463534242;

        public Band(float tempo,float beats,float swing=0)
        {
            Beat=60/tempo;this.swing=swing;Length=(int)(beats*Beat*Rate);
            left=new float[Length];right=new float[Length];hallLeft=new float[Length];hallRight=new float[Length];
        }
        float Draw(){seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;return (seed&0xFFFFFF)/16777216f;}
        float Noise()=>Draw()*2-1;

        // "D5:.75 E5:.25 r:1 [D4 F4 A4]:2" from a given beat. Returns the beat it stops on.
        public float Play(Voicing voice,float at,string part,float loud=1,float pan=0,int shift=0,float hold=.94f)
        {
            foreach(string item in part.Split(new[]{' ','|','\n','\r'},StringSplitOptions.RemoveEmptyEntries))
            {
                int colon=item.LastIndexOf(':');float beats=float.Parse(item.Substring(colon+1),CultureInfo.InvariantCulture);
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
        public static int Pitch(string name)
        {
            int step="C.D.EF.G.A.B".IndexOf(name[0]),k=1;
            if(step<0)throw new FormatException("Bad note "+name);
            if(name[k]=='#'){step++;k++;}else if(name[k]=='b'){step--;k++;}
            return 12*(int.Parse(name.Substring(k),CultureInfo.InvariantCulture)+1)+step;
        }
        // Off-beat quavers lean late. Nobody here has ever been early.
        float Place(float beat)
        {
            float whole=(float)Math.Floor(beat),part=beat-whole;
            return whole+(part<.5f?part*(1+swing):.5f+swing*.5f+(part-.5f)*(1-swing));
        }

        public void Note(Voicing v,float beat,float beats,float midi,float loud,float pan=0)
        {
            float start=Place(beat),length=(Place(beat+beats)-start)*Beat;
            int from=(int)((start*Beat+(Draw()-.5f)*v.loose)*Rate);
            double hz=440*Math.Pow(2,(midi-69)/12);
            var sound=v.kind==Kind.String?Pluck(v,hz,length):Blow(v,hz,length);
            Lay(sound,from,loud*v.level,pan+v.pan,v.hall);
        }
        void Lay(float[] sound,int from,float loud,float pan,float hall)
        {
            pan=Math.Max(-1,Math.Min(1,pan));
            float l=loud*(float)Math.Cos((pan+1)*Math.PI/4),r=loud*(float)Math.Sin((pan+1)*Math.PI/4);
            from=((from%Length)+Length)%Length;
            for(int i=0,k=from;i<sound.Length;i++,k++)
            {
                if(k>=Length)k-=Length;
                left[k]+=sound[i]*l;right[k]+=sound[i]*r;hallLeft[k]+=sound[i]*l*hall;hallRight[k]+=sound[i]*r*hall;
            }
        }

        // A saw with its corner rounded off, so high notes do not whistle.
        static double Saw(double phase,double step)
        {
            double y=2*phase-1;
            if(phase<step){double t=phase/step;y-=t+t-t*t-1;}
            else if(phase>1-step){double t=(phase-1)/step;y-=t*t+t+t+1;}
            return y;
        }
        // Reeds and brass: two players a few cents apart, breath, and a throat that opens with the attack.
        float[] Blow(Voicing v,double hz,float length)
        {
            int count=(int)((length+v.release)*Rate);var data=new float[count];
            double a=Draw(),b=Draw(),low1=0,low2=0,band=0,lead=1+v.detune,sub=0;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate;
                double open=1-Math.Exp(-t/v.attack),env=open*(v.sustain+(1-v.sustain)*Math.Exp(-t/v.decay));
                if(t>length)env*=Math.Pow(Math.Max(0,1-(t-length)/v.release),2);
                double sway=v.vibrato*Math.Min(1,Math.Max(0,t-.16)*4)*Math.Sin(Tau*5.4*t)-v.scoop*Math.Exp(-t/.035);
                double f=hz*(1+sway),sa=f/Rate,sb=f*lead/Rate;
                a+=sa;if(a>=1)a-=1;b+=sb;if(b>=1)b-=1;sub+=f*.5/Rate;
                double x=v.square?(a<.5?.7:-.7)*.6+Saw(b,sb)*.4:(Saw(a,sa)+Saw(b,sb))*.5;
                x+=Noise()*v.breath*(1+3*Math.Exp(-t/.03));
                double cut=Math.Min(.42*Rate,hz*v.dark+v.bright*env*(1+v.bite*Math.Exp(-t/.07)));
                double k=1-Math.Exp(-Tau*cut/Rate);low1+=(x-low1)*k;low2+=(low1-low2)*k;
                double y=low2;
                if(v.mute>0){band+=(low2-band)*(1-Math.Exp(-Tau*v.mute/Rate));y=low2-band;}
                if(v.tremolo>0)y*=1-v.tremolo*(.5+.5*Math.Sin(Tau*6.1*t));
                data[i]=(float)(y*env);
            }
            return data;
        }
        // A plucked string: a burst of noise going round a loop that dulls it a little each time.
        float[] Pluck(Voicing v,double hz,float length)
        {
            double period=Rate/hz-.5;int size=Math.Max(2,(int)period);double frac=period-size;
            var loop=new double[size+1];double soft=0;
            for(int i=0;i<loop.Length;i++){soft+=(Noise()-soft)*v.pick;loop[i]=soft;}
            int count=(int)(Math.Min(v.ring,length+v.release)*Rate);var data=new float[count];
            double keep=Math.Pow(.001,1/(hz*v.ring)),last=0,body=0;int at=0;
            for(int i=0;i<count;i++)
            {
                double t=(double)i/Rate;
                int next=(at+1)%loop.Length;
                double x=loop[at]*frac+loop[next]*(1-frac);
                double y=(x+last)*.5*keep;last=x;loop[at]=y;at=next;
                body+=(x-body)*Math.Min(1,Tau*v.bright/Rate);
                double end=t>length?Math.Max(0,1-(t-length)/v.release):1;
                data[i]=(float)(body*end*end*2.2*Math.Min(1,t*900));
            }
            return data;
        }

        float[] Make(float seconds,Func<float,float> shape)
        {
            var data=new float[(int)(seconds*Rate)];
            for(int i=0;i<data.Length;i++)data[i]=shape((float)i/Rate);
            return data;
        }
        static float Sin(double hz,double t)=>(float)Math.Sin(Tau*hz*t);
        static float Fall(double rate,double t)=>(float)Math.Exp(-rate*t);

        // The office joins in.
        public void Kick(float beat,float loud=1)=>
            Lay(Make(.34f,t=>(Sin(47*t+3.1*(1-Fall(34,t)),1)*Fall(9.5,t)*1.05f+Noise()*Fall(260,t)*.25f)*Math.Min(1,t*2000)),At(beat),loud*.3f,0,.04f);
        public void Stamp(float beat,float loud=1,float pan=.06f)
        {
            float low=0;
            Lay(Make(.3f,t=>{float n=Noise();low+=(n-low)*.42f;return low*Fall(24,t)*1.15f+Sin(172-190*t,t)*Fall(27,t)*.7f+(n-low)*Fall(75,t)*.5f;}),At(beat),loud*.4f,pan,.3f);
        }
        public void Type(float beat,float loud=1,float pan=.32f)
        {
            float low=0,tone=2300+900*Draw();
            Lay(Make(.05f,t=>{float n=Noise();low+=(n-low)*.3f;return (n-low)*Fall(170,t)*.8f+Sin(tone,t)*Fall(150,t)*.24f+Sin(410,t)*Fall(120,t)*.2f;}),At(beat),loud*.42f,pan+(Draw()-.5f)*.16f,.05f);
        }
        public void Brush(float beat,float loud=1)
        {
            float low=0;
            Lay(Make(.12f,t=>{float n=Noise();low+=(n-low)*.55f;return (n-low)*Fall(38,t);}),At(beat),loud*.2f,-.3f,.08f);
        }
        // The end of a line on a very large typewriter.
        public void Ding(float beat,float loud=1,float pan=-.4f,float hz=2093)=>
            Lay(Make(1.5f,t=>(Sin(hz,t)*Fall(3.4,t)+Sin(hz*2.76,t)*Fall(8,t)*.35f+Sin(hz*5.4,t)*Fall(17,t)*.15f)*Math.Min(1,t*3000)),At(beat),loud*.1f,pan,.5f);
        public void Carriage(float beat,float loud=1)
        {
            float low=0;
            Lay(Make(.36f,t=>{float n=Noise();low+=(n-low)*.4f;float tooth=t%.03f;return (n-low)*Fall(130,tooth)*(.4f+t*1.8f)*(t<.33f?1:0);}),At(beat),loud*.3f,.2f,.1f);
        }
        // A tram bell. The city keeps bad time and good bells.
        public void Bell(float beat,string note,float loud=1,float pan=-.25f)
        {
            double hz=440*Math.Pow(2,(Pitch(note)-69)/12.0);
            Lay(Make(3.4f,t=>(Sin(hz,t)*Fall(1.3,t)+Sin(hz*2.003,t)*Fall(1.9,t)*.5f+Sin(hz*2.41,t)*Fall(3.3,t)*.24f+Sin(hz*3.01,t)*Fall(3.1,t)*.26f+Sin(hz*4.5,t)*Fall(6,t)*.14f)*Math.Min(1,t*1500)*Math.Min(1,(3.4f-t)*3)),At(beat),loud*.13f,pan,.6f);
        }
        int At(float beat)=>(int)((Place(beat)*Beat+(Draw()-.5f)*.004f)*Rate);

        // A concrete stairwell, then one level for every cue. Interleaved stereo.
        public float[] Finish(float target=.13f,bool loop=true)
        {
            Room(hallLeft,left,0);Room(hallRight,right,37);
            double sum=0;float lowL=0,lowR=0;
            for(int pass=0;pass<2;pass++)
                for(int i=0;i<Length;i++)
                {
                    // Nothing useful lives under 30 Hz.
                    lowL+=(left[i]-lowL)*.006f;lowR+=(right[i]-lowR)*.006f;
                    if(pass==1){left[i]-=lowL;right[i]-=lowR;}
                }
            for(int i=0;i<Length;i++)sum+=left[i]*left[i]+right[i]*right[i];
            float gain=target/(float)Math.Max(1e-6,Math.Sqrt(sum/(2.0*Length)));
            var data=new float[Length*2];
            for(int i=0;i<Length;i++){data[i*2]=Soft(left[i]*gain);data[i*2+1]=Soft(right[i]*gain);}
            if(!loop)for(int i=0;i<Rate/50;i++){int k=(Length-1-i)*2;float g=i/(Rate/50f);data[k]*=g;data[k+1]*=g;}
            return data;
        }
        static float Soft(float x)=>Math.Abs(x)<.5f?x:Math.Sign(x)*(.5f+.42f*(float)Math.Tanh((Math.Abs(x)-.5f)/.42f));
        static void Room(float[] send,float[] to,int spread)
        {
            int n=send.Length;var wet=new float[n];
            foreach(int size in new[]{1687,1601,2053,2251})
            {
                var line=new float[size+spread];int at=0;float dull=0;
                // Twice round, so the loop starts inside its own echo.
                for(int i=-Math.Min(n,Rate*2);i<n;i++)
                {
                    float y=line[at];dull+=(y-dull)*.55f;
                    line[at]=send[(i+n)%n]+dull*.8f;if(++at==line.Length)at=0;
                    if(i>=0)wet[i]+=y*.25f;
                }
            }
            foreach(int size in new[]{347,113})
            {
                var line=new float[size+spread/3];int at=0;
                for(int i=-Math.Min(n,Rate/4);i<n;i++)
                {
                    float x=i>=0?wet[i]:wet[(i+n)%n],y=line[at];
                    line[at]=x+y*.6f;if(++at==line.Length)at=0;
                    if(i>=0)wet[i]=y-x*.6f;
                }
            }
            for(int i=0;i<n;i++)to[i]+=wet[i]*.7f;
        }
    }

    public enum Kind { Reed, String }

    // One chair in the band.
    public sealed class Voicing
    {
        public Kind kind;
        public bool square;
        public float level=.2f,pan,hall=.25f,attack=.02f,decay=.3f,sustain=.8f,release=.09f,detune=.004f,vibrato,scoop,
            breath,dark=2,bright=2400,bite,mute,tremolo,pick=.6f,ring=2,loose=.008f;

        public static readonly Voicing
            // A harmonium with a slow puncture.
            Organ=new Voicing{level=.17f,pan=-.22f,hall=.35f,attack=.035f,sustain=.9f,release=.12f,detune=.0075f,breath=.03f,dark=2.4f,bright=1500,tremolo=.14f,square=true},
            // The front row.
            Brass=new Voicing{level=.25f,pan=.1f,hall=.35f,attack=.018f,decay=.22f,sustain=.72f,release=.1f,detune=.0045f,vibrato=.006f,scoop=.03f,breath=.02f,dark=1.4f,bright=3000,bite=.9f},
            // The same row, asked to be discreet.
            Muted=new Voicing{level=.42f,pan=.24f,hall=.3f,attack=.014f,decay=.16f,sustain=.62f,release=.07f,detune=.003f,vibrato=.008f,scoop=.02f,breath=.03f,dark=1.8f,bright=3400,bite=.7f,mute=900},
            Low=new Voicing{level=.3f,pan=-.06f,hall=.16f,attack=.02f,decay=.2f,sustain=.66f,release=.07f,detune=.003f,scoop=.02f,breath=.015f,dark=2.6f,bright=620,bite=1.2f},
            Bass=new Voicing{kind=Kind.String,level=.62f,pan=-.03f,hall=.07f,pick=.32f,ring=2.2f,bright=1500,release=.06f,loose=.004f},
            Wire=new Voicing{kind=Kind.String,level=.42f,pan=.36f,hall=.25f,pick=.85f,ring=1.5f,bright=5200,release=.08f};
    }
}
