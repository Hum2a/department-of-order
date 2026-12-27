using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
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
        public void Validate(int count)
        {
            if(days==null||days.Length!=count)throw new FormatException("One tube delivery per shift");
            foreach(var d in days)
            {
                if(string.IsNullOrWhiteSpace(d.title)||d.topics==null||d.topics.Length!=5||d.topics.Distinct().Count()!=5||
                    d.topics.Any(t=>string.IsNullOrWhiteSpace(t)||t.Length>9)||d.orders==null||d.orders.Length!=3)
                    throw new FormatException("Incomplete tube delivery "+d.title);
                foreach(var o in d.orders)
                    if(string.IsNullOrWhiteSpace(o.text)||o.text.Length>64||o.tray<0||o.tray>2||
                        !new[]{"topic","fee","damp","urgent","seal"}.Contains(o.kind)||
                        (o.kind=="topic"&&!d.topics.Contains(o.value))||(o.kind=="seal"&&(o.over<0||o.over>2||o.over==o.tray)))
                        throw new FormatException("Bad tube order "+o.text);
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
        float due=.6f;
        public readonly List<Form> Queue=new List<Form>();
        public float Length=>relaxed?60:40;
        public float Elapsed {get; private set;}
        public float Left=>Math.Max(0,Length-Elapsed);
        public bool Over=>Elapsed>=Length;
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
        }
        // Returns true on the tick that jams the tube.
        public bool Tick(float dt)
        {
            if(Over)return false;
            Elapsed=Math.Min(Length,Elapsed+dt);
            // Nothing lands on a desk that can no longer answer.
            if(Over)return false;
            while(Orders<day.orders.Length&&Elapsed>=arrivals[Orders]*Length)Orders++;
            if(Queue.Count==0)due=Math.Min(due,.12f);
            due-=dt;
            if(due>0)return false;
            float u=Elapsed/Length;
            due=relaxed?3.3f:2.2f-1.05f*u;
            if(Queue.Count<Capacity){Add();return false;}
            var keep=Queue[0];Queue.Clear();Queue.Add(keep);
            Jams++;Streak=0;return true;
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
