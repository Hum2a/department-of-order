using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Veyr
{
    // Implementations accept idempotent calls. A failed submission must throw or drop Ready.
    public interface IAchievementShelf
    {
        bool Ready {get;}
        void Unlock(string id);
        void Sync(string[] ids);
    }
    public sealed class LocalShelf : IAchievementShelf
    {
        public bool Ready=>false;
        public void Unlock(string id){}
        public void Sync(string[] ids){}
    }

    public static class Achievements
    {
        static readonly string[] More={"first-file",
            "first-envelope",
            "commissioner",
            "director",
            "post-commended",
            "air-commended",
            "window-commended",
            "steady-desk",
            "first-carbon",
            "all-carbons",
            "empty-tin",
            "four-endings"};
        public static IEnumerable<string> Ids=>Citations.All.Select(c=>c.id);
        // Given on the day it happens, rather than read off the finished campaign.
        public static bool OnTheDay(string id)=>Array.IndexOf(More,id)>=0;

        public static string[] Check(Shift before,Shift after,Book book,AchievementRecord lifetime)
        {
            var fresh=new List<string>();
            void Give(string id,bool condition)
            {
                if(condition && lifetime.Add(id))fresh.Add(id);
            }
            bool final=after.Outcome!=Ending.Pending;
            if(final)lifetime.Endings|=1<<(int)after.Outcome;
            foreach(var c in Citations.All)
            {
                if(OnTheDay(c.id))continue;
                if(!final && (c.id=="middle-ambition"||c.id=="something-in-tin"||
                    c.id=="long-appointment"||c.id=="three-keys"||c.id=="acting-grace"||c.id=="unlit-office"))continue;
                Give(c.id,Citations.Earned(book,after,c.id));
            }
            Give(More[0],after.Cases>0||after.Day>1);
            bool paid=false;
            if(before!=null&&after.Position==before.Position+1)
                paid=before.OfferAt(book.cards[before.Position])&&after.Tape[before.Position]-'0'==before.Bid;
            else if(before==null&&!after.Legacy)
            {
                // Resume can recover past bids from the first decision of each day.
                for(int d=2;d<=after.Day && !paid;d++)
                {
                    int first=book.Start(d),cases=0;
                    for(int i=first;i<after.Position&&book.cards[i].Day==d;i++)
                        if(book.cards[i].IsCase && ++cases==4)
                            paid=after.Tape[i]-'0'==((after.Variant(173+d)+after.Tape[first]-'0')&1);
                }
            }
            Give(More[1],paid);
            Give(More[2],after.Grade>=1);
            Give(More[3],after.Grade==2);
            bool post=false,air=false,window=false;
            for(int i=0;i<after.Commend.Length;i++)
            {
                if(after.Commend[i]!='2')continue;
                if((i+1)%3==0)window=true;
                else if(after.AirOn(i+1))air=true;
                else post=true;
            }
            Give(More[4],post);Give(More[5],air);Give(More[6],window);
            Give(More[7],after.Commend.Length==10 && after.Commend.IndexOf('0')<0);
            Give(More[8],after.Sheets>0);Give(More[9],after.Sheets==10);
            Give(More[10],after.Signed && after.Empty);
            Give(More[11],(lifetime.Endings&30)==30);
            return fresh.ToArray();
        }
    }

    // One instance shared by all slots. Only immutable snapshots leave the game thread.
    public sealed class AchievementRecord
    {
        public sealed class Data
        {
            public int version, endings;
            public string[] earned, pending;
        }
        static readonly JsonSerializerOptions Json=new JsonSerializerOptions{IncludeFields=true};
        readonly HashSet<string> earned=new HashSet<string>(StringComparer.Ordinal);
        readonly HashSet<string> pending=new HashSet<string>(StringComparer.Ordinal);
        public int Endings;
        public string[] Earned=>earned.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        public string[] Pending=>pending.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        internal bool Add(string id)
        {
            if(!earned.Add(id))return false;
            pending.Add(id);return true;
        }
        public string Encode()=>JsonSerializer.Serialize(new Data{version=2,endings=Endings,earned=Earned,pending=Pending},Json);
        public static AchievementRecord Decode(string json)
        {
            var data=JsonSerializer.Deserialize<Data>(json,Json);
            if(data==null || data.earned==null || data.version<1 || data.version>2 ||
                data.earned.Any(string.IsNullOrWhiteSpace) || data.version==2 && data.pending==null)
                throw new FormatException("Invalid achievement file");
            var result=new AchievementRecord{Endings=data.endings};
            result.earned.UnionWith(data.earned);
            result.pending.UnionWith(data.version==1?data.earned:data.pending);
            if(!result.pending.IsSubsetOf(result.earned))throw new FormatException("Orphaned outbox");
            string[] endings={"long-appointment","three-keys","acting-grace","unlit-office"};
            for(int i=0;i<4;i++)if(result.earned.Contains(endings[i]))result.Endings|=2<<i;
            return result;
        }
        public static AchievementRecord Load(string path)
        {
            try
            {
                if(File.Exists(path))
                {
                    string json=File.ReadAllText(path);
                    try{return Decode(json);}
                    catch(Exception e) when(e is JsonException || e is FormatException)
                    {File.Move(path,path+".damaged-"+Guid.NewGuid().ToString("N"));}
                }
            }
            catch(Exception){return new AchievementRecord{blocked=true};}
            return new AchievementRecord();
        }
        bool blocked;
        public bool Save(string path)
        {
            if(blocked||string.IsNullOrWhiteSpace(path))return false;
            try
            {
                string full=Path.GetFullPath(path),temp=full+".tmp";
                Directory.CreateDirectory(Path.GetDirectoryName(full));
                File.WriteAllText(temp,Encode());
                if(File.Exists(full))File.Replace(temp,full,null);
                else File.Move(temp,full);
                return true;
            }
            catch(Exception){return false;}
        }

        Task<bool> sending;
        string[] batch;
        // Call periodically on the owner thread. True means persist the acknowledged outbox.
        public bool Pump(IAchievementShelf shelf=null,bool reconcile=false)
        {
            if(sending!=null)
            {
                if(!sending.IsCompleted)return false;
                bool ok=sending.Status==TaskStatus.RanToCompletion&&sending.Result;
                if(ok)pending.ExceptWith(batch);
                sending=null;batch=null;return ok;
            }
            if(shelf==null||shelf is LocalShelf||(!reconcile&&pending.Count==0))return false;
            var ids=Achievements.Ids.Where(id=>reconcile?earned.Contains(id):pending.Contains(id)).ToArray();
            if(ids.Length==0)return false;
            batch=ids;
            sending=Task.Run(()=>
            {
                try
                {
                    if(!shelf.Ready)return false;
                    if(ids.Length==1&&!reconcile)shelf.Unlock(ids[0]);
                    else shelf.Sync((string[])ids.Clone());
                    return shelf.Ready;
                }
                catch(Exception){return false;}
            });
            return false;
        }
        public bool Sending=>sending!=null;
    }

    public sealed class AchievementNotices
    {
        readonly Queue<string[]> queue=new Queue<string[]>();
        float left;
        public void Add(string[] ids){if(ids!=null&&ids.Length>0)queue.Enqueue(ids);}
        public string[] Tick(float seconds,bool scene,bool deskJob,bool speaking,bool steam=false,bool hideWithSteam=false)
        {
            if(steam&&hideWithSteam){queue.Clear();left=0;return null;}
            if(scene||deskJob||speaking||queue.Count==0)return null;
            if(left<=0)left=3.5f;
            var visible=queue.Peek();
            if(seconds>0)left-=seconds;
            if(left<=0)queue.Dequeue();
            return visible;
        }
    }
}
