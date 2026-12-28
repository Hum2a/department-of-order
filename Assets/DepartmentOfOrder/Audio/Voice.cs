using System;

namespace Veyr
{
    // How one member of staff sounds. The first group is the throat, the second the manner,
    // and the last the sounds this accent of the official language is made from.
    [Serializable] public sealed class Cast
    {
        public string name;
        public int rate;
        public float shape,hz,tremor,drive,breath,echo;
        public float swing,slope,drawl,crisp,nasal,stumble,hurry,fade,tune;
        public bool chime;
        public string sounds,vowels,endings,habits;
        static bool Unit(float x)=>x>=0&&x<=1;
        static bool From(string set,string allowed)
        {
            if(string.IsNullOrEmpty(set))return false;
            foreach(char c in set)if(allowed.IndexOf(c)<0)return false;
            return true;
        }
        public bool Valid=>!string.IsNullOrWhiteSpace(name)&&rate>=-4&&rate<=4&&shape>=.75f&&shape<=1.25f&&hz>=60&&hz<=280&&
            Unit(tremor)&&Unit(drive)&&Unit(breath)&&echo>=0&&echo<=.3f&&Unit(swing)&&slope>=-8&&slope<=8&&Unit(drawl)&&
            Unit(crisp)&&Unit(nasal)&&Unit(stumble)&&Unit(hurry)&&Unit(fade)&&Unit(tune)&&
            From(sounds,"ptkbdmngsxzvlrwjhq")&&From(vowels,"aeiouyw")&&From(endings,"-mnglrtpk");
    }

    // Engine-free signal work, so loudness and separation can be measured outside Unity.
    public static class Voice
    {
        public const int Rate=22050;
        public const float Target=.115f;    // Shared speaking level, about -18.8 dBFS.
        const double Tau=Math.PI*2;

        // Band limit for an office line, then give each speaker their own throat.
        public static float[] Shape(float[] source,Cast who)
        {
            var noise=new Random(who.name.Length*131+who.rate);
            int tail=who.echo>0?(int)(who.echo*Rate*4):0;
            var data=new float[source.Length+tail];
            float lp=0,bass=0,env=0,hiss=0;
            for(int i=0;i<source.Length;i++)
            {
                double t=(double)i/Rate;
                // A wavering read position bends pitch. The matching level dip makes it frail.
                double sway=who.tremor*(Math.Sin(Tau*5.3*t)+.4*Math.Sin(Tau*7.9*t));
                double at=Math.Max(0,Math.Min(source.Length-1.001,i+sway*13));
                int k=(int)at;float x=(float)(source[k]+(source[Math.Min(k+1,source.Length-1)]-source[k])*(at-k));
                x*=1+.3f*(float)sway;
                lp+=(x-lp)*.72f;bass+=(lp-bass)*.044f;x=lp-bass;
                env+=(Math.Abs(x)-env)*.006f;
                float n=(float)noise.NextDouble()*2-1;hiss+=(n-hiss)*.55f;
                x=x*(1-.45f*who.breath)+(n-hiss)*env*who.breath*2.6f;
                if(who.drive>0)
                {
                    float gain=1+who.drive*11;
                    x=(float)Math.Tanh(x*gain)/(1+who.drive*2.5f);
                }
                float fade=Math.Min(1f,Math.Min(i,source.Length-1-i)/128f);
                data[i]=x*fade;
            }
            if(tail>0)
            {
                int gap=(int)(who.echo*Rate);
                for(int i=gap;i<data.Length;i++)data[i]+=.38f*data[i-gap];
            }
            return Level(data);
        }

        // Match spoken level while ignoring pauses. Soft-limit what remains above it.
        public static float[] Level(float[] data)
        {
            float loud=Loudness(data);
            if(loud<1e-5f)return data;
            for(int pass=0;pass<3;pass++)
            {
                float gain=Target/Math.Max(1e-5f,Loudness(data));
                for(int i=0;i<data.Length;i++)
                {
                    float x=data[i]*gain;
                    data[i]=Math.Abs(x)<.55f?x:Math.Sign(x)*(.55f+.37f*(float)Math.Tanh((Math.Abs(x)-.55f)/.37f));
                }
            }
            return data;
        }
        public static float Loudness(float[] data)
        {
            const int frame=441;
            double top=0;int count=data.Length/frame;
            var power=new double[Math.Max(1,count)];
            for(int k=0;k<count;k++)
            {
                for(int i=0;i<frame;i++){double x=data[k*frame+i];power[k]+=x*x/frame;}
                top=Math.Max(top,power[k]);
            }
            double sum=0;int used=0;
            foreach(double p in power)if(p>top*.01){sum+=p;used++;}
            return used==0?0:(float)Math.Sqrt(sum/used);
        }

        // Fifty readings a second for the mouth.
        public static float[] Envelope(float[] data)
        {
            const int hop=Rate/50;
            var result=new float[data.Length/hop+1];
            for(int k=0;k<result.Length;k++)
            {
                double sum=0;int end=Math.Min(data.Length,(k+1)*hop);
                for(int i=k*hop;i<end;i++)sum+=data[i]*data[i];
                result[k]=(float)Math.Min(1,Math.Sqrt(sum/hop)*4.6);
            }
            return result;
        }

        // Median pitch by normalized autocorrelation, and the balance point of the spectrum.
        public static (float hz,float centre) Measure(float[] data,float speed=1)
        {
            var pitches=new System.Collections.Generic.List<float>();
            const int window=882;double cross=0,energy=0;
            for(int start=0;start+window+320<data.Length;start+=882)
            {
                double power=0;for(int i=0;i<window;i++)power+=data[start+i]*data[start+i];
                if(power/window<.0016)continue;
                double best=0;int lag=0;var score=new double[321];
                for(int d=66;d<=320;d++)
                {
                    double sum=0,other=0;
                    for(int i=0;i<window;i+=2){sum+=data[start+i]*data[start+i+d];other+=data[start+i+d]*data[start+i+d];}
                    score[d]=2*sum/Math.Sqrt(power*other*2+1e-9)/1.414;
                    if(score[d]>best){best=score[d];lag=d;}
                }
                if(best<.35)continue;
                for(int d=67;d<lag;d++)if(score[d]>best*.88&&score[d]>=score[d-1]&&score[d]>=score[d+1]){lag=d;break;}
                pitches.Add((float)Rate/lag);
            }
            for(int i=1;i<data.Length;i++){double d=data[i]-data[i-1];cross+=d*d;energy+=data[i]*data[i];}
            pitches.Sort();
            return (pitches.Count==0?0:pitches[pitches.Count/2]*speed,(float)(Math.Sqrt(cross/Math.Max(1e-9,energy))*Rate/Tau)*speed);
        }
    }
}
