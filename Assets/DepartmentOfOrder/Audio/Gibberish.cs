using System;
using System.Collections.Generic;
using System.Text;

namespace Veyr
{
    // The official language of Veyr. Every written word has one fixed set of sounds, so a word
    // heard twice is the same word twice, and each speaker pronounces it in their own accent.
    // The subtitle carries the meaning. No recordings and no installed voices are involved.
    public static class Gibberish
    {
        const int Rate=Voice.Rate;
        const float Tail=.09f;    // Room for the last sound to die away.
        const float Lead=.62f;    // The bells before an announcement.
        const float Late=.1f;     // A voice is made as it is called for, and starts a moment after its caption.
        const double Tau=Math.PI*2;

        // One steady moment of the mouth. The synthesizer glides between neighbours.
        struct Sound
        {
            public float length,f1,f2,f3,voice,noise,centre,nasal,pitch,bend;
            public bool snap;
        }

        static readonly Dictionary<char,float[]> vowels=new Dictionary<char,float[]>
        {
            {'a',new[]{740f,1220,2500}},{'e',new[]{510f,1820,2560}},{'i',new[]{310f,2180,2900}},{'o',new[]{490f,880,2450}},
            {'u',new[]{340f,920,2300}},{'y',new[]{390f,1560,2240}},{'w',new[]{540f,1420,2450}}
        };
        // Never let the invented language wander into a real rude word.
        static readonly string[] barred={"kun","kum","kok","kak","dik","pis","tit","sit","pup","tos"};

        static uint Hash(string s)
        {
            uint h=2166136261;foreach(char c in s){h^=c;h*=16777619;}
            h^=h>>15;h*=2246822519;return h^(h>>13);
        }
        static float Draw(ref uint seed){seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;return (seed&0xFFFFFF)/16777216f;}
        static char Pick(string set,ref uint seed)=>set[(int)(Draw(ref seed)*set.Length)];

        // The invented word itself, as onset, vowel and ending for each syllable.
        public static string[] Word(string written,Cast who)
        {
            string s=written.ToLowerInvariant();int count=0;bool open=false;
            foreach(char c in s)
            {
                bool v="aeiouy".IndexOf(c)>=0;
                if(v&&!open)count++;
                open=v;
            }
            if(count>1&&s.EndsWith("e")&&!s.EndsWith("le"))count--;
            count=Math.Max(1,Math.Min(5,count));
            for(uint salt=0;;salt++)
            {
                uint seed=Hash(s)+salt*7919+1;if(seed==0)seed=1;
                var parts=new string[count];
                for(int i=0;i<count;i++)
                {
                    string part=""+Pick(who.sounds,ref seed)+Pick(who.vowels,ref seed);
                    char end=Pick(who.endings,ref seed);
                    // Short words stay open. Closed ones too often turn out to be real.
                    if(end!='-'&&!(count==1&&"ptk".IndexOf(end)>=0)&&(i==count-1||Draw(ref seed)<.3f))part+=end;
                    parts[i]=part;
                }
                string whole=string.Concat(parts);bool clean=whole!=s;
                foreach(string bad in barred)if(whole.Contains(bad))clean=false;
                if(clean||salt>60)return parts;
            }
        }
        public static string Transcript(string text,Cast who)
        {
            var result=new StringBuilder();
            foreach(string token in Tokens(text))
                if(char.IsLetterOrDigit(token[0]))result.Append(result.Length>0?" ":"").Append(string.Concat(Word(token,who)));
                else result.Append(token);
            return result.ToString();
        }
        static List<string> Tokens(string text)
        {
            var list=new List<string>();var word=new StringBuilder();
            void Close(){if(word.Length>0){list.Add(word.ToString());word.Clear();}}
            foreach(char c in text)
            {
                if(char.IsLetterOrDigit(c))word.Append(c);
                else if(c=='\''||c=='\u2019')continue;
                else {Close();if(".,!?;:".IndexOf(c)>=0&&list.Count>0&&char.IsLetterOrDigit(list[list.Count-1][0]))list.Add(c.ToString());}
            }
            Close();return list;
        }

        static Sound Vowel(char v,float length,float pitch,float loud,Cast who)
        {
            var f=vowels[v];
            return new Sound {length=length,f1=f[0],f2=f[1],f3=f[2],voice=loud,nasal=who.nasal,pitch=pitch,centre=2500};
        }
        static void Consonant(List<Sound> to,char c,char next,float pitch,float loud,Cast who)
        {
            var v=vowels[vowels.ContainsKey(next)?next:'w'];float crisp=who.crisp;
            Sound S(float length,float f1,float f2,float f3,float voice,float noise,float centre,float nasal=0,bool snap=false)=>
                new Sound {length=length,f1=f1,f2=f2,f3=f3,voice=voice*loud,noise=noise*loud,centre=centre,nasal=Math.Max(nasal,who.nasal),pitch=pitch,snap=snap};
            switch(c)
            {
                case 'p':case 't':case 'k':
                    float place=c=='p'?900:c=='t'?3900:1900,locus=c=='p'?800:c=='t'?1750:2000;
                    to.Add(S(.035f+.03f*crisp,250,locus,2500,0,0,place,0,true));
                    to.Add(S(.012f,300,locus,2500,0,.55f+.8f*crisp,place,0,true));
                    to.Add(S(.022f,v[0]*.8f,(locus+v[1])/2,v[2],.12f,.22f+.2f*crisp,(place+v[1])/2));break;
                case 'b':case 'd':
                    float low=c=='b'?800:1700;
                    to.Add(S(.045f,220,low,2400,.16f,0,1200,0,true));
                    to.Add(S(.009f,280,low,2500,.4f,.2f+.4f*crisp,c=='b'?700:3200,0,true));break;
                case 'm':case 'n':case 'g':
                    to.Add(S(.075f,270,c=='m'?1050:c=='n'?1620:2050,2350,.46f,0,1000,1));break;
                case 's':to.Add(S(.085f+.02f*crisp,320,1700,2600,0,.42f+.2f*crisp,5200));break;
                case 'x':to.Add(S(.09f,320,1800,2400,0,.5f,2700));break;
                case 'z':to.Add(S(.07f,300,1650,2550,.3f,.28f,4600));break;
                case 'v':to.Add(S(.06f,300,1100,2300,.36f,.12f,3000));break;
                case 'l':to.Add(S(.06f,360,1250,2750,.6f,0,1000));break;
                case 'r':to.Add(S(.06f,390,1180,1650,.58f,0,1000));break;
                case 'w':to.Add(S(.055f,310,680,2250,.55f,0,1000));break;
                case 'j':to.Add(S(.05f,290,2200,2950,.55f,0,1000));break;
                case 'h':to.Add(S(.055f,v[0],v[1],v[2],.05f,.34f,v[1]));break;
                case 'q':
                    to.Add(S(.02f,300,1500,2500,0,0,2200,0,true));
                    to.Add(S(.007f,300,1500,2500,0,1.3f,2300,0,true));
                    to.Add(S(.016f,300,1500,2500,0,0,2300,0,true));break;
            }
        }

        // Small noises a person makes instead of apologising.
        static void Habit(List<Sound> to,string name,Cast who)
        {
            void Air(float length,float loud,float centre,bool snap=false)=>to.Add(new Sound {length=length,f1=500,f2=1500,f3=2500,noise=loud,centre=centre,snap=snap});
            void Tone(char v,float length,float loud,float from,float bend,float nasal=0)
            {
                var s=Vowel(v,length,from,loud,who);s.bend=bend;if(nasal>0){s.nasal=nasal;s.f1=270;s.f2=1100;}to.Add(s);
            }
            void Rest(float length)=>Air(length,0,1500);
            switch(name)
            {
                case "sniff":Air(.07f,.32f,2300);Air(.05f,.5f,3600);Rest(.05f);Air(.09f,.42f,3300);Rest(.16f);break;
                case "tut":Air(.008f,1.3f,2400,true);Rest(.13f);Air(.008f,1.2f,2500,true);Rest(.2f);break;
                case "hum":Tone('w',.16f,.42f,-1,2,1);Tone('w',.3f,.5f,2,-4,1);Rest(.16f);break;
                case "tune":Tone('w',.2f,.45f,0,0,1);Tone('w',.2f,.5f,4,0,1);Tone('w',.38f,.45f,7,-1,1);Rest(.18f);break;
                case "sigh":Tone('a',.12f,.36f,3,-1);Tone('w',.34f,.26f,2,-6);Air(.24f,.2f,1500);Rest(.14f);break;
                case "gulp":Air(.01f,.4f,700,true);Tone('u',.07f,.5f,-3,11);Rest(.14f);break;
                case "ahem":Air(.05f,.4f,1500);Tone('w',.1f,.55f,-2,-1);Rest(.05f);Tone('w',.18f,.6f,0,-3,1);Rest(.16f);break;
                case "clack":for(int i=0;i<4;i++){Air(.006f,1.25f,2900-i*260,true);Rest(i==2?.11f:.055f);}Rest(.08f);break;
                case "puff":Air(.05f,.4f,1300);Rest(.03f);Air(.1f,.3f,1700);Rest(.1f);break;
                case "grunt":Tone('o',.13f,.7f,-4,-2,.6f);Rest(.14f);break;
            }
        }

        // Compose the sentence. A clerk recites on one note and drops the last word like a stamp.
        static List<Sound> Compose(string text,Cast who,bool single)
        {
            var tokens=Tokens(text);var sounds=new List<Sound>();
            uint seed=Hash(text+who.name)|1;
            var habits=(who.habits??"").Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            bool pet=!single&&habits.Length>0&&Draw(ref seed)<.45f;
            string which=pet?habits[(int)(Draw(ref seed)*habits.Length)]:null;bool early=Draw(ref seed)<.6f;
            if(pet&&early)Habit(sounds,which,who);
            int speech=sounds.Count,at=0;
            while(at<tokens.Count)
            {
                int stop=at;while(stop<tokens.Count&&char.IsLetterOrDigit(tokens[stop][0]))stop++;
                char mark=stop<tokens.Count?tokens[stop][0]:'.';
                bool closing=".!?".IndexOf(mark)>=0;
                var words=new List<string[]>();int total=0,done=0;
                for(int i=at;i<stop;i++){var w=Word(tokens[i],who);words.Add(w);total+=w.Length;}
                float lift=mark=='!'?2.2f:0,push=mark=='!'?1.25f:1;
                foreach(var word in words)
                {
                    for(int i=0;i<word.Length;i++,done++)
                    {
                        string part=word[i];float along=total<2?1:(float)done/(total-1);
                        bool stress=i==0&&(word.Length>1||Draw(ref seed)<.3f),last=done==total-1;
                        float wander=(Draw(ref seed)*2-1)*2.4f*who.swing;
                        float pitch=lift+who.slope*along+(done==0?-1.5f:0)+(stress?.8f+4.2f*who.swing:0)+wander;
                        float bend=0;
                        if(!single&&last)
                        {
                            if(mark=='?'){pitch+=2.5f;bend=5;}
                            else if(closing){pitch-=2.4f;bend=-3.5f;}
                            else bend=1.6f;
                        }
                        else if(!single&&done==total-2&&closing&&mark!='?')pitch+=1.3f;
                        if(who.tune>0)
                        {
                            // Someone who hears music in girders speaks on the notes of one.
                            float[] scale={-5,-3,0,2,4,7};float near=0,gap=99;
                            foreach(float n in scale)if(Math.Abs(n-pitch*1.6f)<gap){gap=Math.Abs(n-pitch*1.6f);near=n;}
                            pitch+=(near-pitch)*who.tune;
                        }
                        float loud=push*(stress?1:.78f)*(1-who.fade*.6f*along);
                        float length=(.098f+.03f*Draw(ref seed))*(stress?1.22f+.9f*who.drawl:1)*(1-who.hurry*.42f*along);
                        if(last&&!single)length*=1.35f+.6f*who.drawl;
                        if(!single&&Draw(ref seed)<who.stumble)
                        {
                            Consonant(sounds,part[0],part[1],pitch,loud*.8f,who);
                            sounds.Add(Vowel(part[1],.045f,pitch+.6f,loud*.7f,who));
                            sounds.Add(new Sound {length=.04f,f1=400,f2=1400,f3=2400,centre=1500,pitch=pitch});
                        }
                        Consonant(sounds,part[0],part[1],pitch,loud,who);
                        var v=Vowel(part[1],length,pitch,loud,who);v.bend=bend;sounds.Add(v);
                        if(part.Length>2)Consonant(sounds,part[2],'w',pitch+bend,loud*.85f,who);
                    }
                    // Words run together. Only a crisp speaker leaves daylight between them.
                    if(!single)sounds.Add(new Sound {length=.012f+.05f*who.crisp,f1=420,f2=1400,f3=2450,voice=.1f*(1-who.crisp),centre=1500});
                }
                if(stop<tokens.Count&&stop<tokens.Count-1)
                    sounds.Add(new Sound {length=(closing?.27f:.13f)*(1+.7f*who.drawl),f1=450,f2=1450,f3=2450,centre=1300,noise=closing?.03f+.12f*who.breath:0});
                at=stop+1;
            }
            // Fit the reading time of the subtitle, without squeezing the consonants or the habits.
            float fixedTime=0,open=0;
            for(int i=speech;i<sounds.Count;i++)if(sounds[i].voice>.6f)open+=sounds[i].length;else fixedTime+=sounds[i].length;
            float aim=(.25f+text.Length*.052f)*(float)Math.Pow(.88,who.rate);
            float stretch=open<=0||single?1:Math.Max(.62f,Math.Min(1.75f,(aim-fixedTime)/open));
            for(int i=speech;i<sounds.Count;i++)if(sounds[i].voice>.6f){var s=sounds[i];s.length*=stretch;sounds[i]=s;}
            if(pet&&!early){sounds.Add(new Sound {length=.12f,f1=450,f2=1450,f3=2450,centre=1300});Habit(sounds,which,who);}
            return sounds;
        }

        // A folded-paper throat: one glottal pulse, a nose, four resonances and a jet of air.
        static float[] Sing(List<Sound> sounds,Cast who,int seed)
        {
            float time=Tail;foreach(var s in sounds)time+=s.length;
            var data=new float[(int)(time*Rate)];var rng=new Random(seed);
            double f1=450,f2=1400,f3=2450,voice=0,noise=0,centre=1500,nasal=who.nasal,pitch=0,phase=0,last=0,jitter=0;
            var a=new double[7];var b=new double[7];var ca=new double[7];var cb=new double[7];var cc=new double[7];
            void Tune(int k,double hz,double width)
            {
                hz=Math.Min(hz,Rate*.46);cc[k]=-Math.Exp(-Tau*width/Rate);
                cb[k]=2*Math.Exp(-Math.PI*width/Rate)*Math.Cos(Tau*hz/Rate);ca[k]=1-cb[k]-cc[k];
            }
            double Pass(int k,double x){double y=ca[k]*x+cb[k]*a[k]+cc[k]*b[k];b[k]=a[k];a[k]=y;return y;}
            int index=0,begin=0,n=0;
            for(int i=0;i<data.Length;i++)
            {
                while(index<sounds.Count&&n-begin>=(int)(sounds[index].length*Rate)){begin+=(int)(sounds[index].length*Rate);index++;}
                bool over=index>=sounds.Count;
                var s=over?new Sound {f1=450,f2=1400,f3=2450,centre=1500,pitch=(float)pitch}:sounds[index];
                double along=over?0:(double)(n-begin)/Math.Max(1,s.length*Rate);n++;
                double mouth=1-Math.Exp(-1/(Rate*(s.snap?.004:.013))),level=1-Math.Exp(-1/(Rate*(s.snap?.0016:.007)));
                f1+=(s.f1-f1)*mouth;f2+=(s.f2-f2)*mouth;f3+=(s.f3-f3)*mouth;nasal+=(s.nasal-nasal)*mouth;centre+=(s.centre-centre)*(s.snap?1:mouth);
                voice+=(s.voice-voice)*level;noise+=(s.noise-noise)*level;
                pitch+=(s.pitch+s.bend*along-pitch)*(1-Math.Exp(-1/(Rate*.022)));
                if(i%16==0)
                {
                    jitter+=((rng.NextDouble()*2-1)*.012-jitter)*.3;
                    Tune(0,f1*who.shape,60+90*nasal);Tune(1,f2*who.shape,85+40*nasal);Tune(2,f3*who.shape,130);
                    Tune(3,3500*who.shape,210);Tune(4,265,70);Tune(5,centre,Math.Max(120,centre*.32));
                }
                phase+=who.hz*Math.Pow(2,pitch/12)*(1+jitter)/Rate;phase-=Math.Floor(phase);
                double g=phase<.42?.5*(1-Math.Cos(Math.PI*phase/.42)):phase<.6?Math.Cos(Math.PI*.5*(phase-.42)/.18):0;
                double air=rng.NextDouble()*2-1,pulse=(g-last)*(1800/who.hz)+air*(.015+.05*who.breath)*(phase<.6?1:.3);last=g;
                pulse*=voice;
                double x=Pass(3,Pass(2,Pass(1,Pass(0,pulse))))*(1-.35*nasal)+Pass(4,pulse)*.55*nasal;
                x+=Pass(5,air*noise)*.16*Math.Sqrt(5200/Math.Max(600,centre));
                data[i]=(float)(x*.5);
            }
            return data;
        }

        // Two municipal bells, slightly out of tune with each other since the inauguration.
        static float[] Chime(float[] speech)
        {
            int gap=(int)(Lead*Rate);var data=new float[speech.Length+gap];
            Array.Copy(speech,0,data,gap,speech.Length);
            for(int bell=0;bell<2;bell++)
            {
                double hz=bell==0?659:521;int start=(int)(bell*.24*Rate);
                for(int i=start;i<Math.Min(data.Length,start+Rate);i++)
                {
                    double t=(double)(i-start)/Rate;
                    data[i]+=(float)((Math.Sin(Tau*hz*t)+.35*Math.Sin(Tau*hz*2.76*t)*Math.Exp(-6*t))*Math.Min(1,t*400)*Math.Exp(-6.5*t)*.11);
                }
            }
            return data;
        }

        // A full line, finished in the speaker's own throat and at the shared speaking level.
        // With a room in seconds, a line that would overrun it is spoken faster at the same pitch.
        public static float[] Speak(string text,Cast who,float room=0)
        {
            var sounds=Compose(text,who,false);
            if(room>0)
            {
                float total=0;foreach(var s in sounds)total+=s.length;
                float pace=(room-Late-Tail-(who.chime?Lead:0)-Math.Max(0,who.echo*4))/total;
                if(pace<1)for(int i=0;i<sounds.Count;i++){var s=sounds[i];s.length*=pace;sounds[i]=s;}
            }
            var data=Voice.Level(Sing(sounds,who,(int)(Hash(text)&0x7FFFFFF)));
            return Voice.Shape(who.chime?Chime(data):data,who);
        }
        // One word of a broadcast, with no habits, no closing fall and nothing before the sound.
        // It is spoken faster or slower to fill its place on the tape, so the pitch never changes.
        public static float[] Say(string word,Cast who,float seconds)
        {
            var sounds=Compose(word,who,true);float total=0;
            foreach(var s in sounds)total+=s.length;
            float pace=total<=0?1:Math.Min(1.15f,Math.Max(.05f,seconds-Tail)/total);
            for(int i=0;i<sounds.Count;i++){var s=sounds[i];s.length*=pace;sounds[i]=s;}
            return Voice.Level(Sing(sounds,who,(int)(Hash(word)&0x7FFFFFF)));
        }
    }
}
