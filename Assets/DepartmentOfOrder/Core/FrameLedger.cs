using System;
using System.Diagnostics;
using System.Text;
using System.Globalization;

namespace Veyr
{
    // Single producer. Only Report may allocate after construction.
    public sealed class FrameLedger
    {
        public readonly struct Span : IDisposable
        {
            readonly FrameLedger owner;
            readonly long id;
            internal Span(FrameLedger ledger,long serial){owner=ledger;id=serial;}
            public void Dispose(){owner?.Close(id);}
        }
        struct Open { public long id,start,children; public string name; }
        public struct Cause { public string Name; public double Own,Total; }
        public struct Sample
        {
            public long Number;
            public double Ms,Unmarked;
            public int GC;
            public string Place;
            public Cause First,Second,Third;
            internal void Add(Cause c)
            {
                if(c.Own>First.Own){Third=Second;Second=First;First=c;}
                else if(c.Own>Second.Own){Third=Second;Second=c;}
                else if(c.Own>Third.Own)Third=c;
            }
        }
        readonly Open[] stack=new Open[32];
        readonly Cause[] causes=new Cause[64];
        readonly Sample[] ring;
        readonly Func<long> ticks;
        readonly double scale;
        int depth,used,next;
        long serial,count;
        double covered;
        public bool Enabled {get;private set;}
        public FrameLedger(int capacity=8192,Func<long> clock=null,bool enabled=true)
        {
            ring=new Sample[Math.Max(1,capacity)];
            ticks=clock ?? Stopwatch.GetTimestamp;
            scale=clock==null ? 1000.0/Stopwatch.Frequency : 1; // test clock in ms
            Enabled=enabled;
        }
        public void Enable(bool on){Enabled=on;depth=used=0;covered=0;}
        public Span Mark(string cause)
        {
            if(!Enabled || depth==stack.Length || string.IsNullOrEmpty(cause))return default;
            stack[depth++]=new Open{id=++serial,start=ticks(),name=cause};
            return new Span(this,serial);
        }
        void Close(long id)
        {
            if(depth==0 || stack[depth-1].id!=id)return;
            Open current=stack[--depth];
            long elapsed=ticks()-current.start;
            if(depth>0)stack[depth-1].children+=elapsed;
            int i=0;
            while(i<used && causes[i].Name!=current.name)i++;
            if(i==causes.Length)return;
            if(i==used)causes[used++]=new Cause{Name=current.name};
            double own=(elapsed-current.children)*scale;
            causes[i].Own+=own;
            causes[i].Total+=elapsed*scale;
            covered+=own;
        }
        public void Frame(double ms,int gcCount,string place)
        {
            if(!Enabled)return;
            if(ms>=0 && !double.IsInfinity(ms))
            {
                Sample frame=new Sample{Number=++count,Ms=ms};
                if(ms>20)
                {
                    frame.Place=place;
                    frame.GC=gcCount;
                    frame.Unmarked=Math.Max(0,ms-covered);
                    for(int i=0;i<used;i++)frame.Add(causes[i]);
                }
                ring[next]=frame;
                next=(next+1)%ring.Length;
            }
            depth=used=0;
            covered=0;
        }
        public Sample[] Worst()
        {
            var data=new Sample[Math.Min(count,ring.Length)];
            Array.Copy(ring,data,data.Length);
            Array.Sort(data,(a,b)=>b.Ms.CompareTo(a.Ms));
            Array.Resize(ref data,Math.Min(20,data.Length));
            return data;
        }
        public double Judder(double hz)
        {
            if(!(hz>0 && hz<=1000))hz=60;
            double sum=0,period=1000/hz;
            int n=(int)Math.Min(count,ring.Length);
            for(int i=0;i<n;i++)
            {
                double ms=ring[i].Ms;
                double error=ms-period*Math.Max(1,Math.Round(ms/period));
                sum+=error*error;
            }
            return n==0?0:Math.Sqrt(sum/n);
        }
        public string Report(double hz=60)
        {
            int n=(int)Math.Min(count,ring.Length);
            if(n==0)return "No frames";
            double sum=0;
            var times=new double[n];
            int a=0,b=0,c=0,d=0;
            for(int i=0;i<n;i++)
            {
                double ms=times[i]=ring[i].Ms;
                sum+=ms;
                if(ms>16.7)a++;
                if(ms>33)b++;
                if(ms>50)c++;
                if(ms>100)d++;
            }
            Array.Sort(times);
            double Tail(double fraction)
            {
                int size=(int)Math.Ceiling(n*fraction);
                double total=0;
                for(int i=n-size;i<n;i++)total+=times[i];
                return total/size;
            }
            var output=new StringBuilder();
            var ci=CultureInfo.InvariantCulture;
            output.AppendFormat(ci,"{0} frames ms avg {1:F2} median {2:F2} worst 1% {3:F2} worst 0.1% {4:F2} judder {5:F3} over 16.7/33/50/100 {6}/{7}/{8}/{9}",
                n,sum/n,(times[(n-1)/2]+times[n/2])/2,Tail(.01),Tail(.001),Judder(hz),a,b,c,d);
            void Print(Cause cause)
            {
                if(cause.Name!=null)output.AppendFormat(ci," {0} {1:F2}/{2:F2}",cause.Name,cause.Own,cause.Total);
            }
            foreach(var f in Worst())
            {
                output.AppendFormat(ci,"\n#{0} {1:F2}",f.Number,f.Ms);
                if(f.Ms<=20)continue;
                output.AppendFormat(ci," {0} GC {1} unmarked {2:F2}",f.Place,f.GC,f.Unmarked);
                Print(f.First);Print(f.Second);Print(f.Third);
            }
            return output.ToString();
        }
    }
}
