using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Veyr
{
    // Shared copy audits used by the validators: compare the sentence the player reads with the
    // rule fields the simulation actually applies.
    internal static class CopyCheck
    {
        public static string[] Tokens(string text)
        {
            var list = new List<string>();
            if (text == null) return list.ToArray();
            var word = new StringBuilder();
            foreach (char ch in text)
            {
                if (char.IsLetterOrDigit(ch)) word.Append(char.ToUpperInvariant(ch));
                else if (word.Length > 0) { list.Add(word.ToString()); word.Clear(); }
            }
            if (word.Length > 0) list.Add(word.ToString());
            return list.ToArray();
        }
        public static bool Has(string[] tokens, string value) => value != null && tokens.Contains(value.ToUpperInvariant());
        public static bool HasSequence(string[] tokens, params string[] sequence)
        {
            for (int i = 0; i + sequence.Length <= tokens.Length; i++)
            {
                bool ok = true;
                for (int j = 0; j < sequence.Length; j++)
                    if (tokens[i + j] != sequence[j]) { ok = false; break; }
                if (ok) return true;
            }
            return false;
        }
        public static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
    }

    // The mid-shift post. Forms fall out of the pneumatic tube and belong in one of three
    // trays. The seal decides, until an order says otherwise. The newest order wins.
    [Serializable] public sealed class TubeOrder
    {
        public string kind,value,text;
        public int over,tray;
        public bool Covers(Form f)=>kind switch
        {
            "topic"=>f.Topic==value,
            "fee"=>f.Fee>over,
            "damp"=>f.Damp,
            "urgent"=>f.Urgent,
            "seal"=>f.Seal==over,
            _=>false
        };
    }
    [Serializable] public sealed class TubeDay
    {
        public string title;
        public string[] topics;
        public TubeOrder[] orders;
    }
    [Serializable] public sealed class TubeBook
    {
        public TubeDay[] days;
        static readonly string[] TrayNames={"CEREMONY","WORKS","LEDGER"};
        static readonly string[] SealNames={"SQUARE","DIAMOND","BARS"};
        static bool TextMatches(TubeOrder o)
        {
            var tokens=CopyCheck.Tokens(o.text);
            if(o.tray<0||o.tray>TrayNames.Length-1||!tokens.Contains(TrayNames[o.tray]))return false;
            switch(o.kind)
            {
                case "topic": return CopyCheck.Has(tokens,o.value);
                case "damp": return tokens.Contains("DAMP");
                case "urgent": return tokens.Contains("URGENT");
                case "fee": return CopyCheck.HasSequence(tokens,"OVER",CopyCheck.Number(o.over));
                case "seal": return o.over>=0&&o.over<SealNames.Length&&tokens.Contains(SealNames[o.over]);
                default: return false;
            }
        }
        public void Validate(int count)
        {
            if(days==null||days.Length!=count)throw new FormatException("One tube delivery per shift");
            foreach(var d in days)
            {
                if(d==null)throw new FormatException("Incomplete tube delivery");
                if(string.IsNullOrWhiteSpace(d.title)||d.topics==null||d.topics.Length!=5||d.topics.Distinct().Count()!=5||
                    d.topics.Any(t=>string.IsNullOrWhiteSpace(t)||t.Length>9)||d.orders==null||d.orders.Length!=3)
                    throw new FormatException("Incomplete tube delivery "+d.title);
                foreach(var o in d.orders)
                {
                    if(o==null)throw new FormatException("Missing tube order in "+d.title);
                    if(string.IsNullOrWhiteSpace(o.text)||o.text.Length>64||o.tray<0||o.tray>2||
                        !new[]{"topic","fee","damp","urgent","seal"}.Contains(o.kind)||
                        (o.kind=="topic"&&!d.topics.Contains(o.value))||(o.kind=="seal"&&(o.over<0||o.over>2||o.over==o.tray))||
                        (o.kind=="fee"&&(o.over<0||o.over>88))||!TextMatches(o))
                        throw new FormatException("Bad tube order "+o.text);
                }
            }
        }
    }

    public readonly struct Form
    {
        public readonly int Seal,Fee;
        public readonly string Topic;
        public readonly bool Damp,Urgent;
        public Form(int seal,string topic,int fee,bool damp,bool urgent){Seal=seal;Topic=topic;Fee=fee;Damp=damp;Urgent=urgent;}
    }

    public sealed class Rush
    {
        public const int Capacity=6;
        const float Grace=1.1f;
        static readonly int[] fees={3,9,14,27,42,64,88};
        static readonly float[] arrivals={.19f,.44f,.7f};
        readonly TubeDay day;
        readonly Random rng;
        readonly bool relaxed;
        double due=.6, clock;
        public readonly List<Form> Queue=new List<Form>();
        public float Length=>relaxed?60:40;
        public float Elapsed {get; private set;}
        public float Left=>Math.Max(0,Length-Elapsed);
        public bool Over=>clock>=Length;
        public int Right {get; private set;}
        public int Wrong {get; private set;}
        public int Streak {get; private set;}
        public int Best {get; private set;}
        public int Jams {get; private set;}
        public int Orders {get; private set;}
        public string Title=>day.title;
        public TubeOrder Newest=>Orders==0?null:day.orders[Orders-1];
        public TubeOrder Order(int i)=>day.orders[i];
        public float OrderAge=>Orders==0?99:Elapsed-arrivals[Orders-1]*Length;
        float Accuracy=>Right+Wrong==0?0:(float)Right/(Right+Wrong);
        // Two credits for a clean run, one for a useful one. Nothing is ever taken away.
        public int Grade=>Accuracy>=.85f&&Jams==0&&Right>=(relaxed?9:14)?2:Accuracy>=.6f&&Right>=(relaxed?5:8)?1:0;

        public Rush(TubeDay day,int seed,bool relaxed=false)
        {
            this.day=day;this.relaxed=relaxed;rng=new Random(seed);
            Add();Add();
        }
        int Tray(Form f,int count)
        {
            for(int i=count-1;i>=0;i--)if(day.orders[i].Covers(f))return day.orders[i].tray;
            return f.Seal;
        }
        public int Tray(Form f)=>Tray(f,Orders);
        void Add()
        {
            // Half the post tests the newest order. The rest keeps the seals honest.
            Form f=default;
            for(int tries=0;tries<12;tries++)
            {
                f=new Form(rng.Next(3),day.topics[rng.Next(5)],fees[rng.Next(fees.Length)],rng.Next(5)==0,rng.Next(5)==0);
                if(Newest==null||rng.Next(2)==0||Newest.Covers(f))break;
            }
            Queue.Add(f);
            Spawned++;
        }
        internal int Spawned {get; private set;}
        // Returns true when this tick jams the tube. Time is carried across frames and every due
        // arrival or jam up to the new clock is processed, so the same total time gives the same
        // arrivals and jams at any frame rate.
        public bool Tick(float dt)
        {
            if(Over||!(dt>0)||float.IsInfinity(dt))return false;
            double target=Math.Min((double)Length,clock+dt);
            if(Queue.Count==0)due=Math.Min(due,.12);
            bool jammed=false;
            while(clock<target)
            {
                double next=clock+due;
                // Nothing lands on a desk that can no longer answer: an event at or after Length is skipped.
                if(next>target||next>=Length)
                {
                    due-=(target-clock);
                    clock=target;
                    break;
                }
                clock=next;
                while(Orders<day.orders.Length&&clock>=arrivals[Orders]*Length)Orders++;
                double u=clock/Length;
                due=relaxed?3.3:2.2-1.05*u;
                if(Queue.Count<Capacity)Add();
                else
                {
                    var keep=Queue[0];Queue.Clear();Queue.Add(keep);
                    Jams++;Streak=0;jammed=true;
                }
            }
            while(Orders<day.orders.Length&&clock>=arrivals[Orders]*Length)Orders++;
            Elapsed=(float)clock;
            return jammed;
        }
        public bool Sort(int tray)
        {
            if(Over||Queue.Count==0)return false;
            var f=Queue[0];Queue.RemoveAt(0);
            // A hand already moving when an order lands gets the benefit of the doubt.
            bool ok=tray==Tray(f)||(OrderAge<Grace&&tray==Tray(f,Orders-1));
            if(ok){Right++;Streak++;Best=Math.Max(Best,Streak);}
            else {Wrong++;Streak=0;}
            return ok;
        }
    }
}
