using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Veyr
{
    // A live speech on a short delay. Words run past a needle and the clerk holds the only
    // button. Each part of the speech adds one rule, and every earlier rule stays in force.
    [Serializable] public sealed class AirRule
    {
        public string kind,value,text;
        public int over;
        public bool Covers(string key)=>key.Length>0&&kind switch
        {
            "word"=>key==value,
            "starts"=>key.StartsWith(value,StringComparison.Ordinal),
            "long"=>key.Length>over,
            _=>false
        };
    }
    [Serializable] public sealed class AirDay
    {
        public int day;
        public string title,by,voice;
        public string[] parts;
        public AirRule[] rules;
    }
    [Serializable] public sealed class AirBook
    {
        public AirDay[] speeches;
        public AirDay For(int day)=>Array.Find(speeches,s=>s.day==day);
        static bool RuleTextMatches(AirRule r)
        {
            var tokens=CopyCheck.Tokens(r.text);
            if(r.kind=="word")return CopyCheck.Has(tokens,r.value);
            if(r.kind=="starts")return CopyCheck.HasSequence(tokens,"STARTING","WITH",r.value)||CopyCheck.HasSequence(tokens,"BEGINNING","WITH",r.value);
            if(r.kind=="long")return CopyCheck.HasSequence(tokens,"OVER",CopyCheck.Number(r.over));
            return false;
        }
        static void CheckPart(string part,int day)
        {
            if(string.IsNullOrWhiteSpace(part))throw new FormatException("Empty speech part on day "+day);
            if(part[0]==' '||part[part.Length-1]==' '||part.Contains("  ")||part.Any(c=>char.IsWhiteSpace(c)&&c!=' '))
                throw new FormatException("Bad spacing in speech on day "+day);
            for(int i=0;i<part.Length;i++)
            {
                if(part[i]=='}')throw new FormatException("Stray brace in speech on day "+day);
                if(part[i]!='{')continue;
                int end=part.IndexOf('}',i);
                if(end<0)throw new FormatException("Open brace in speech on day "+day);
                foreach(string choice in part.Substring(i+1,end-i-1).Split('|'))
                {
                    if(string.IsNullOrWhiteSpace(choice)||choice[0]==' '||choice[choice.Length-1]==' '||choice.Contains("  ")||choice.Any(c=>char.IsWhiteSpace(c)&&c!=' '))
                        throw new FormatException("Bad choice in speech on day "+day);
                    if(!choice.Any(char.IsLetterOrDigit))throw new FormatException("Empty word choice in speech on day "+day);
                }
                i=end;
            }
            foreach(string token in part.Split(' '))
                if(token.Length==0||!token.Any(char.IsLetterOrDigit))throw new FormatException("Empty word in speech on day "+day);
        }
        // Structure and spacing shared by Validate and the Wire constructor (the constructor also
        // accepts minimal fixtures with no title or rule text, as long as the arrays are sound).
        internal static void CheckStructure(AirDay s)
        {
            if(s==null)throw new FormatException("Missing speech");
            if(s.parts==null||s.parts.Length!=3||s.rules==null||s.rules.Length!=3)
                throw new FormatException("Incomplete speech");
            for(int p=0;p<3;p++)CheckPart(s.parts[p],s.day);
            foreach(var r in s.rules)
            {
                if(r==null)throw new FormatException("Missing broadcast rule");
                if(!(r.kind=="long"&&r.over>=5&&r.over<=10||(r.kind=="word"||r.kind=="starts")&&!string.IsNullOrEmpty(r.value)&&r.value==r.value.ToUpperInvariant()))
                    throw new FormatException("Bad broadcast rule");
            }
        }
        public void Validate(int count)
        {
            if(speeches==null||speeches.Length!=count-1)throw new FormatException("One speech per shift after the first");
            for(int i=0;i<speeches.Length;i++)
            {
                var s=speeches[i];
                if(s==null)throw new FormatException("Incomplete speech");
                if(s.day!=i+2||string.IsNullOrWhiteSpace(s.title)||string.IsNullOrWhiteSpace(s.by)||string.IsNullOrWhiteSpace(s.voice))
                    throw new FormatException("Incomplete speech "+(s.title??""));
                CheckStructure(s);
                foreach(var r in s.rules)
                    if(string.IsNullOrWhiteSpace(r.text)||r.text.Length>64||!RuleTextMatches(r))
                        throw new FormatException("Bad broadcast rule "+r.text);
                // Every rule has to earn its place, whichever words the seed picks.
                for(int seed=0;seed<12;seed++)
                {
                    var wire=new Wire(s,seed);
                    for(int k=0;k<3;k++)
                        if(wire.Words.Count(w=>w.Part>=k&&s.rules[k].Covers(w.Key))<3)throw new FormatException("Idle broadcast rule "+s.rules[k].text);
                }
            }
        }
    }

    public sealed class Word
    {
        public string Text,Key;
        public int Part;
        public float At,Length;
        public bool Banned,Cut,Slipped,Heard;
        public float End=>At+Length;
    }

    public enum Verdict { None, Caught, Wasted }

    public sealed class Wire
    {
        public const int Lines=4;
        const float Early=.2f,Late=.24f,Stand=1.7f;
        // Seconds before a new part starts that its rule is shown, and the pause between parts.
        // Both scale by the relaxed speed factor, so the rule is on screen leadIn seconds before
        // its first word at either speed and RuleAge counts from that reveal.
        internal const float DefaultLead=3.3f, DefaultGap=3.3f;
        readonly AirDay day;
        readonly List<Word> words=new List<Word>();
        readonly float[] starts=new float[3];
        readonly float slow,lead,gap;
        int next;
        public IReadOnlyList<Word> Words=>words;
        public float Length {get;}
        public float Elapsed {get; private set;}
        public float Left=>Math.Max(0,Length-Elapsed);
        public bool Over=>Elapsed>=Length;
        // The switchboard is flooded and the anthem is playing over the speaker.
        public float Standby {get; private set;}
        public int Right {get; private set;}
        public int Wrong {get; private set;}
        public int Slips {get; private set;}
        public int Streak {get; private set;}
        public int Best {get; private set;}
        public int Jams {get; private set;}
        public string Title=>day.title;
        public string By=>day.by;
        public string Voice=>day.voice;
        public int Rules {get; private set;}=1;
        public AirRule Rule(int i)=>day.rules[i];
        public float RuleAge=>Elapsed-(starts[Rules-1]-lead*slow);
        float Accuracy=>Right+Wrong+Slips==0?0:(float)Right/(Right+Wrong+Slips);
        public int Grade=>Accuracy>=.85f&&Jams==0?2:Accuracy>=.6f?1:0;

        public Wire(AirDay day,int seed,bool relaxed=false):this(day,seed,relaxed,DefaultLead,DefaultGap){}
        internal Wire(AirDay day,int seed,bool relaxed,float leadIn,float partGap)
        {
            AirBook.CheckStructure(day);
            this.day=day;lead=leadIn;gap=partGap;slow=relaxed?1.5f:1;
            var rng=new Random(seed);
            float t=1.6f;
            for(int part=0;part<3;part++)
            {
                if(part>0)t+=gap*slow;
                starts[part]=t;
                foreach(string raw in Fill(day.parts[part],rng).Split(' '))
                {
                    if(raw.Length==0||!raw.Any(char.IsLetterOrDigit))throw new FormatException("Empty word in broadcast on day "+day.day);
                    var key=new string(raw.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
                    float length=(.2f+.052f*key.Length)*slow;
                    words.Add(new Word {Text=raw,Key=key,Part=part,At=t,Length=length,
                        Banned=Enumerable.Range(0,part+1).Any(i=>day.rules[i].Covers(key))});
                    t+=length;
                    if(".?!".IndexOf(raw[raw.Length-1])>=0)t+=.22f*slow;
                }
            }
            Length=t+.5f;
        }
        // Text such as {trams|pigeons} takes one of its choices from the campaign seed.
        static string Fill(string text,Random rng)
        {
            var result=new StringBuilder();
            for(int i=0;i<text.Length;)
            {
                int end;
                if(text[i]!='{'||(end=text.IndexOf('}',i))<0){result.Append(text[i++]);continue;}
                var choices=text.Substring(i+1,end-i-1).Split('|');
                if(choices.Any(string.IsNullOrWhiteSpace))throw new FormatException("Empty choice in broadcast");
                result.Append(choices[rng.Next(choices.Length)]);i=end+1;
            }
            return result.ToString();
        }
        public Word Current
        {
            get {foreach(var w in words)if(Elapsed>=w.At&&Elapsed<w.End)return w;return null;}
        }
        // Returns true on the tick that floods the switchboard.
        public bool Tick(float dt)
        {
            if(Over||!(dt>0)||float.IsInfinity(dt))return false;
            if(Standby>0){Standby=Math.Max(0,Standby-dt);return false;}
            Elapsed=Math.Min(Length,Elapsed+dt);
            while(Rules<3&&Elapsed>=starts[Rules]-lead*slow)Rules++;
            bool flooded=false;
            // A late thumb still counts, so a word is only judged once it is out of reach.
            while(next<words.Count&&Elapsed>words[next].End+Late)
            {
                var w=words[next++];
                if(!w.Banned||w.Cut)continue;
                w.Slipped=true;Slips++;Streak=0;
                if(Slips%Lines==0){Jams++;flooded=true;Standby=Stand;}
            }
            return flooded;
        }
        // Zero-based index in Words for Caught and Wasted. None clears the previous match.
        // An early or late catch can refer to a different word than Current.
        public int LastCutIndex {get; private set;}=-1;

        public Verdict Cut()
        {
            LastCutIndex=-1;
            if(Over||Standby>0)return Verdict.None;
            int current=-1;
            float nearest=float.MaxValue;
            for(int i=0;i<words.Count;i++)
            {
                var w=words[i];
                if(Elapsed>=w.At&&Elapsed<w.End)current=i;
                if(!w.Banned||w.Cut||w.Slipped||Elapsed<w.At-Early||Elapsed>w.End+Late)continue;
                float gap=Elapsed<w.At?w.At-Elapsed:Elapsed>w.End?Elapsed-w.End:0;
                if(gap<nearest){nearest=gap;LastCutIndex=i;}
            }
            if(LastCutIndex>=0)
            {
                words[LastCutIndex].Cut=true;
                Right++;Streak++;Best=Math.Max(Best,Streak);
                return Verdict.Caught;
            }
            if(current<0||words[current].Cut)return Verdict.None;
            LastCutIndex=current;
            words[current].Cut=true;
            Wrong++;Streak=0;
            return Verdict.Wasted;
        }
        // The sentence the country will be quoting tomorrow.
        public string Quote()
        {
            string best="";int top=-1;
            var line=new StringBuilder();int cuts=0;
            foreach(var w in words)
            {
                char tail=w.Text[w.Text.Length-1];
                if(line.Length>0)line.Append(' ');
                line.Append(w.Cut?"[BEEP]"+(char.IsLetterOrDigit(tail)?"":tail.ToString()):w.Text);
                if(w.Cut)cuts++;
                if(".?!".IndexOf(tail)<0)continue;
                // Prefer a sentence with a few holes in it over one that is nothing but holes.
                int score=cuts==0?0:10-Math.Abs(cuts-3);
                if(score>top&&line.Length>18){top=score;best=line.ToString();}
                line.Clear();cuts=0;
            }
            return best;
        }
    }
}
