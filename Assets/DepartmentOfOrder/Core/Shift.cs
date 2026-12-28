using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class Book
    {
        public Card[] cards;
        public Chapter[] calendar;
        public int DayCount => calendar==null?1:calendar.Length;
        public int Start(int day)=>Array.FindIndex(cards,c=>c.Day==day);
        public Chapter At(int day)=>calendar[day-1];
        public string Context(Shift s)
        {
            if (s.Signed) return "";
            var c=cards[s.Position];
            if(string.IsNullOrEmpty(c.link))return "";
            int i=Array.FindIndex(cards,k=>k.id==c.link);
            return i>=0 && i<s.Position?s.Decision(this,i).echo+"  ":"";
        }
        // A reaction that a later briefing or the day's visitor brings up is theirs to tell.
        bool Spare(int i)
        {
            var c=cards[i];
            return Array.FindIndex(cards,k=>k.link==c.id)<0&&(calendar==null||Array.FindIndex(calendar,e=>e.topic==c.id)<0);
        }
        bool Closing(int i)=>cards[i].Day>1&&(i+1==cards.Length||cards[i+1].Day!=cards[i].Day);
        // News of an older decision, while the ink dries on this one. The day's last file waits for the evening.
        public string Dispatch(Shift s)
        {
            int i=s.Position-4;
            return i>=0&&Spare(i)&&!Closing(i)?s.Decision(this,i).echo:"";
        }
        public string Evening(Shift s)
        {
            int i=s.Position-1;
            return i>=0&&Spare(i)&&Closing(i)?s.Decision(this,i).echo:"";
        }
        public string Headline(Shift s,int day)
        {
            if(day<1||day>s.Day)throw new ArgumentOutOfRangeException(nameof(day));
            var e=At(day);
            int n=s.Flag(this,e.topic);
            return n<0?"MORNING\nEDITION":e.headlines[n];
        }
        public string Encounter(Shift s,int day)
        {
            if(day<1||day>s.Day)throw new ArgumentOutOfRangeException(nameof(day));
            var e=At(day);
            int i=Array.FindIndex(cards,c=>c.id==e.topic);
            return i<s.Position?s.Decision(this,i).echo+"  "+e.after:e.opening;
        }
        public void Validate()
        {
            var ids = new HashSet<string>();
            int n = 0, day=1;
            if (calendar!=null)
            {
                if(calendar.Length!=10)throw new FormatException("Ten chapters required");
                foreach(var episode in calendar)
                    if(episode==null || string.IsNullOrWhiteSpace(episode.title) || episode.area<1 ||
                       (episode.area!=1 && episode.area!=5 && episode.area!=6) ||
                       string.IsNullOrWhiteSpace(episode.source) || string.IsNullOrWhiteSpace(episode.news) ||
                       string.IsNullOrWhiteSpace(episode.decree) || episode.decree.Split('\n').Length!=2 || episode.decree.Split('\n').Any(t=>t.Length>15) ||
                       string.IsNullOrWhiteSpace(episode.rule) || string.IsNullOrWhiteSpace(episode.reason) || string.IsNullOrWhiteSpace(episode.pencil) ||
                       string.IsNullOrWhiteSpace(episode.rumour) || string.IsNullOrWhiteSpace(episode.update))
                        throw new FormatException("Incomplete calendar");
            }
            if (cards == null || cards.Length < 12) throw new FormatException("Incomplete docket");
            foreach (var c in cards)
            {
                if (c == null || c.Day!=day || (!string.IsNullOrEmpty(c.link) && !ids.Contains(c.link)) ||
                    string.IsNullOrWhiteSpace(c.id) || !ids.Add(c.id) ||
                    string.IsNullOrWhiteSpace(c.body) || string.IsNullOrWhiteSpace(c.title) ||
                    c.options == null || c.options.Length < 2 || c.options.Length > 3 ||
                    c.options.Any(o=>o==null) || !c.options.Any(o => o.cost <= 0 && o.rank==0))
                    throw new FormatException("Invalid or duplicate card " + c?.id);
                foreach (var o in c.options)
                    if ((day<3 && o.rank>0) || (day<7 && o.rank>1) || o.patron<0||o.patron>3||o.rank<0||o.rank>2||string.IsNullOrWhiteSpace(o.label) || string.IsNullOrWhiteSpace(o.reply) ||
                        string.IsNullOrWhiteSpace(o.echo) || o.cost < -20 || o.cost > 20 ||
                        new[]{o.stability,o.loyalty,o.services,o.tension,o.trust,o.Loyalty(true),o.Trust(true)}.Any(i=>i < -30 || i > 30))
                        throw new FormatException("Invalid resolution " + c.id);
                if (c.Report && c.IsCase)throw new FormatException("Unsigned report "+c.id);
                if (c.IsCase) n++;
                if (c.Report)
                {
                    if(n!=(day==1?8:4))throw new FormatException("Invalid quota on day "+day);
                    n=0;day++;
                }
            }
            if(calendar!=null)
                for(int d=1;d<=DayCount;d++)
                {
                    var e=At(d);
                    var lead=Array.Find(cards,c=>c.Day==d&&c.id==e.topic);
                    if((d>1 && (e.offers==null || e.offers.Length!=2 || e.offers.Any(string.IsNullOrWhiteSpace))) ||
                       string.IsNullOrWhiteSpace(e.visitor) || string.IsNullOrWhiteSpace(e.opening) ||
                       string.IsNullOrWhiteSpace(e.after) || lead==null || e.headlines==null || e.headlines.Length!=lead.options.Length ||
                       e.headlines.Distinct().Count()!=e.headlines.Length ||
                       e.headlines.Any(h=>string.IsNullOrWhiteSpace(h)||h.Split('\n').Length>2||h.Split('\n').Any(line=>line.Length>15)))
                        throw new FormatException("Incomplete encounter on day "+d);
                }
            if (day!=DayCount+1 || cards.First().id!="arrival" || !cards.Last().Report)
                throw new FormatException("Expected check-in, eight cases and a report");
        }
    }

    [Serializable] public sealed class Chapter
    {
        public int area;
        public string title,source,news,rumour,update;
        public string visitor,topic,opening,after;
        // The improvement as posted, what it says, why it says so, and why it really happened.
        public string decree,rule,reason,pencil;
        public string[] offers,headlines;
    }

    [Serializable] public sealed class Card
    {
        public string id, title, body, speaker, link;
        public int day;
        public int Day=>day==0?1:day;
        public bool Report=>id=="report" || id=="close."+Day;
        public Option[] options;
        public bool IsCase => string.IsNullOrEmpty(speaker);
    }

    [Serializable] public sealed class Option
    {
        public string label, reply, echo;
        public int patron, rank;
        public int cost, stability, loyalty, services, tension, trust;
        // What this was worth on top in a ledger begun before the price of flattery was reviewed.
        public int loyaltyBefore, trustBefore;
        public int Loyalty(bool earlier)=>loyalty+(earlier?loyaltyBefore:0);
        public int Trust(bool earlier)=>trust+(earlier?trustBefore:0);
        // Without a phrasebook the names are the plain ones used in logs and validation.
        public string Forecast(int rebate=0,int heat=0,int trustBonus=0,Phrasebook words=null,bool earlier=false)
        {
            var parts = new List<string>();
            void Add(string id, string plain, int value) { if (value != 0) parts.Add((words==null?plain:words.Get(id)) + " " + value.ToString("+0;-0")); }
            Add("effect.credits","Cr",-cost+rebate); Add("effect.order","Order",stability); Add("effect.loyalty","Loyalty",Loyalty(earlier));
            Add("effect.services","Services",services); Add("effect.heat","Heat",tension+heat); Add("effect.trust","Trust",Trust(earlier)+trustBonus);
            if(patron==1)Add("patron.ceremony","Ceremony",4);else if(patron==2)Add("patron.works","Works",4);else if(patron==3)Add("patron.ledger","Ledger",4);
            return string.Join("    ", parts);
        }
    }

    public enum District { Morning, Jubilee, Blackout, NightLine }
    public enum Ending { Pending, Ascension, Consolidation, Betrayal, Collapse }
    public sealed class Shift
    {
        public int Seed { get; }
        public bool Legacy { get; }
        public int Day { get; }=1;
        public int StartIndex { get; }
        public int Local=>Position-StartIndex;
        public int Quota=>Day==1?8:4;
        public int Grade { get; }
        // Written into every save, so these never change. The interface has its own names for them.
        public string Rank=>Grade==2?"Director":Grade==1?"Commissioner":"Clerk";
        public int Ceremony { get; }=35;
        public int Works { get; }=35;
        public int Ledger { get; }=35;
        public int Standing=>Math.Max(Ceremony,Math.Max(Works,Ledger));
        public string SponsorId=>Standing==Ceremony?"patron.ceremony":Standing==Works?"patron.works":"patron.ledger";
        public District Yesterday { get; }
        // Final balance (D47): new campaigns ask for 64 Loyalty and 52 Trust before the chair (was 62 and 48).
        // Saved campaigns begun before this change keep the old thresholds; Records must save them as version 8.
        public bool Balanced { get; }
        public Ending Outcome=>Day!=10||!Signed?Ending.Pending:
            Stability<35||Services<29||Tension>=78?Ending.Collapse:
            Loyalty<40 || (Trust<42 && Ceremony>Ledger) ? Ending.Betrayal :
            Grade==2 && Loyalty>=(Balanced?64:62) && Standing>=55 && Trust>=(Balanced?52:48)?Ending.Ascension:Ending.Consolidation;
        public int Credits { get; } = 12;
        public int Stability { get; } = 55;
        public int Loyalty { get; } = 45;
        public int Services { get; } = 50;
        public int Tension { get; } = 34;
        public int Trust { get; } = 40;
        public string Tape { get; } = "";
        // One digit per finished tube delivery. Empty when the player has never sorted one.
        public string Commend { get; private set; } = "";
        // One bit per carbon sheet picked up, by the day it was left out. Never affects the week.
        public int Found { get; private set; }
        public int Sheets {get{int n=0;for(int f=Found;f!=0;f&=f-1)n++;return n;}}
        public bool Has(int day)=>(Found>>(day-1)&1)!=0;
        internal Shift Keep(int found){var s=(Shift)MemberwiseClone();s.Found=found;return s;}
        // Mid-shift duties take turns. The seed decides which kind falls on day three.
        public bool AirOn(int day)=>day==2||(day>2&&(((Variant(613)>>7)+day)&1)==0);
        // The complaints window opens every third day and takes that day's turn.
        public bool AtWindow=>Day%3==0;
        public bool OnAir=>AirOn(Day)&&!AtWindow;
        int Cited(int day)=>day<=Commend.Length?Commend[day-1]-'0':0;
        internal Shift Cite(string record){var s=(Shift)MemberwiseClone();s.Commend=record;return s;}
        public int Position => Tape.Length;
        public int Cases { get; }
        public bool Signed { get; }
        public int Minutes => 480 + Cases * (Day==1?55:105) + (Local - Cases) * (Day==1?10:20);
        public string Clock => $"{Minutes/60:00}:{Minutes%60:00}";
        public District Street => !Signed ? Yesterday : Outcome==Ending.Collapse?District.Blackout:Outcome==Ending.Ascension?District.Jubilee:Outcome==Ending.Betrayal?District.Blackout:
            Services < 36 || Stability < 36 || Tension >= 65 ? District.Blackout :
            Loyalty > Services ? District.Jubilee : District.NightLine;

        public Shift(int seed,bool legacy=false,bool biscuits=true,bool earlier=false,bool balanced=true) { Seed = seed; Legacy=legacy; Biscuits=biscuits&&!legacy; Earlier=earlier||!Biscuits; Balanced=balanced&&!legacy&&!Earlier; }

        // A ledger keeps the prices it was begun with, so a saved week never changes behind the player.
        public bool Earlier { get; }

        // Sable's biscuits are bought with whatever is left in the tin at the end of the day. One
        // evening without them is a warning. After that he takes it out on the city every morning
        // until somebody leaves enough. Ledgers begun before 0.6.1 keep their old terms.
        public const int Tin=2;
        public bool Biscuits { get; }
        public int Hungry { get; }
        public bool Empty=>Biscuits&&Credits<Tin;
        public int Sulk=>Empty?Math.Min(Hungry,2)*3:0;

        // The first call and the opening reply determine which of two rival envelopes arrives.
        // This is a rebate after filing. The office must still cover the up-front cost.
        public int Bid=>Legacy||Day==1||Local==0?-1:(Variant(173+Day)+Tape[StartIndex]-'0')&1;
        public bool OfferAt(Card card)=>Bid>=0 && card.IsCase && Cases==Quota-1;
        // The receipt and choice chips must use the change the reducer can actually
        // apply, not the nominal option numbers (which may hit a 0/100 cap).
        // Affordability and rank remain separate gates; locked options are hypothetical.
        public ChoiceImpact Impact(Card card,int index)
        {
            var next=new Shift(this,card,index);
            return new ChoiceImpact(next.Credits-Credits,next.Stability-Stability,
                next.Loyalty-Loyalty,next.Services-Services,next.Tension-Tension,next.Trust-Trust,
                next.Ceremony-Ceremony,next.Works-Works,next.Ledger-Ledger,OfferAt(card)&&index==Bid);
        }
        public string Preview(Card card,int index,Phrasebook words=null)
        {
            var d=Impact(card,index);
            var parts=new List<string>();
            void Add(string id,string plain,int value){if(value!=0)parts.Add((words==null?plain:words.Get(id))+" "+value.ToString("+0;-0"));}
            Add("effect.credits","Cr",d.Credits);Add("effect.order","Order",d.Stability);
            Add("effect.loyalty","Loyalty",d.Loyalty);Add("effect.services","Services",d.Services);
            Add("effect.heat","Heat",d.Tension);Add("effect.trust","Trust",d.Trust);
            // The compact receipt shows the chosen patron, not all three factions.
            // Impact exposes the other two actual losses for the UI owner too.
            int patron=card.options[index].patron;
            if(patron==1)Add("patron.ceremony","Ceremony",d.Ceremony);
            else if(patron==2)Add("patron.works","Works",d.Works);
            else if(patron==3)Add("patron.ledger","Ledger",d.Ledger);
            string impact=string.Join("    ",parts);
            return !d.Rebate?impact:words==null?"REBATE    "+impact:words.Get("effect.rebate",impact);
        }
        static int Clamp(int v)=>Math.Max(0,Math.Min(100,v));
        internal Shift(Shift prev) : this(prev.Seed,prev.Legacy,prev.Biscuits,prev.Earlier,prev.Balanced)
        {
            Day=prev.Day+1; Tape=prev.Tape;StartIndex=prev.Position;Yesterday=prev.Street;
            // A bad week can cost a grade. A new appropriation always leaves a route back.
            Grade=prev.Grade;
            if(prev.Stability<32 || prev.Tension>77)Grade=Math.Max(0,Grade-1);
            else if(Day>=7 && Grade>=1 && prev.Standing>=48 && prev.Loyalty+prev.Trust>=91)Grade=2;
            else if(Day>=3 && prev.Loyalty+prev.Trust+prev.Stability>=112)Grade=Math.Max(1,Grade);
            Credits=Math.Min(Legacy?22:14,prev.Credits+(Legacy?5:1)+Grade+Variant(501+Day)%3+(Legacy?0:prev.Cited(prev.Day)));
            Commend=prev.Commend;Found=prev.Found;
            int Carry(int v,int target)=>Clamp((v*9+target)/10);
            Stability=Carry(prev.Stability,50)-3;Loyalty=Carry(prev.Loyalty,45)-4;
            Services=Carry(prev.Services,50)-4;Tension=Carry(prev.Tension,45)+3;Trust=Carry(prev.Trust,50)-3;
            Hungry=prev.Empty?prev.Hungry+1:0;
            Loyalty=Clamp(Loyalty-prev.Sulk);Services=Clamp(Services-prev.Sulk);Tension=Clamp(Tension+prev.Sulk);
            Ceremony=Carry(prev.Ceremony,35);Works=Carry(prev.Works,35);Ledger=Carry(prev.Ledger,35);
        }
        internal Shift(Shift prev, Card c, int pick) : this(prev.Seed,prev.Legacy,prev.Biscuits,prev.Earlier,prev.Balanced)
        {
            Day=prev.Day;StartIndex=prev.StartIndex;Grade=prev.Grade;Yesterday=prev.Yesterday;
            var o = c.options[pick];
            Tape = prev.Tape + pick;Hungry=prev.Hungry;Commend=prev.Commend;Found=prev.Found;
            Cases = prev.Cases + (c.IsCase ? 1 : 0);
            Signed = c.Report;
            int Favor(int v,int p)=>Clamp(v+(o.patron==0?0:o.patron==p?4:-1));
            Ceremony=Favor(prev.Ceremony,1); Works=Favor(prev.Works,2);Ledger=Favor(prev.Ledger,3);
            bool offered=prev.OfferAt(c), paid=offered && prev.Bid==pick;
            Credits = Clamp(prev.Credits - o.cost+(paid?3:0));
            Stability = Clamp(prev.Stability + o.stability);
            Loyalty = Clamp(prev.Loyalty + o.Loyalty(Earlier));
            Services = Clamp(prev.Services + o.services);
            Tension = Clamp(prev.Tension + o.tension+(paid?2:0));
            Trust = Clamp(prev.Trust + o.Trust(Earlier)+(offered&&!paid?2:0));
        }
        public Option Decision(Book book, int i) => book.cards[i].options[Tape[i]-'0'];
        public int Flag(Book book, string id)
        {
            int i = Array.FindIndex(book.cards, c => c.id == id);
            return i < 0 || i >= Position ? -1 : Tape[i]-'0';
        }
        public int Variant(int salt)
        {
            uint x = unchecked((uint)(Seed + salt * 7919));
            x ^= x << 13; x ^= x >> 17; x ^= x << 5;
            return (int)(x & 0x7fffffff);
        }
    }

    public readonly struct ChoiceImpact
    {
        public readonly int Credits,Stability,Loyalty,Services,Tension,Trust,Ceremony,Works,Ledger;
        public readonly bool Rebate;
        public ChoiceImpact(int credits,int stability,int loyalty,int services,int tension,int trust,
            int ceremony,int works,int ledger,bool rebate)
        {Credits=credits;Stability=stability;Loyalty=loyalty;Services=services;Tension=tension;Trust=trust;
            Ceremony=ceremony;Works=works;Ledger=ledger;Rebate=rebate;}
    }
    public readonly struct FileDecision
    {
        public readonly string CardId;
        public readonly int Index;
        public FileDecision(string id, int index) { CardId = id; Index = index; }
    }

    public readonly struct Receipt
    {
        public readonly Shift State;
        // A refusal and an aside are phrase ids. An accepted ruling carries its own reply.
        public readonly string Id, Message, Aside;
        public bool Accepted => Id != null;
        public Receipt(Shift state, string message, string id = null, string aside = null) { State=state; Message=message; Id=id; Aside=aside; }
    }

    public readonly struct StartShift { public readonly int Day; public StartShift(int day){Day=day;} }

    public static class Office
    {
        public static Receipt Advance(Book book, Shift s, StartShift c)
        {
            if(!s.Signed || c.Day!=s.Day+1 || c.Day>book.DayCount || book.Start(c.Day)!=s.Position)
                return new Receipt(s,"office.cannot-open");
            var next=new Shift(s);
            return new Receipt(next,"",$"{next.Day}/opening");
        }
        public static Receipt File(Book book, Shift s, FileDecision command)
        {
            if (s.Signed || s.Position >= book.cards.Length) return new Receipt(s,"office.already-signed");
            var c = book.cards[s.Position];
            int n = command.Index;
            if (command.CardId != c.id || n < 0 || n >= c.options.Length || c.Day!=s.Day || (c.Report && s.Cases!=s.Quota))
                return new Receipt(s,"office.stale-docket");
            var o = c.options[n];
            if (o.rank>s.Grade)return new Receipt(s,"office.higher-rank");
            if (o.cost > s.Credits) return new Receipt(s,"office.insufficient-credits");
            string aside=s.OfferAt(c)?(n==s.Bid?
                "office.envelope-heavier":
                "office.envelope-unopened"):null;
            return new Receipt(new Shift(s,c,n),o.reply,$"{s.Day}/{c.id}/{n}",aside);
        }

        // The tube pays out overnight, so a grade never changes the shift that earned it.
        public static Receipt Award(Shift s,int grade)
        {
            if(s.Legacy||s.Signed||s.Local==0||grade<0||grade>2||s.Commend.Length>=s.Day)return new Receipt(s,"office.no-delivery");
            return new Receipt(s.Cite(s.Commend.PadRight(s.Day-1,'0')+grade),"",$"{s.Day}/tube/{grade}");
        }

        // A sheet is only ever out on its own day.
        public static Receipt PickUp(Shift s)=>s.Has(s.Day)?new Receipt(s,"office.nothing-there"):
            new Receipt(s.Keep(s.Found|1<<(s.Day-1)),"",$"{s.Day}/carbon");
        public static Shift Restore(Shift s,int found)
        {
            if(found<0||found>>s.Day!=0)throw new FormatException("Carbon record is ahead of the shift");
            return s.Keep(found);
        }

        public static Shift Replay(Book b, int seed, string tape,bool legacy=false,string commend="",bool biscuits=true,bool earlier=false,bool balanced=true)
        {
            if (tape == null || tape.Length > b.cards.Length) throw new FormatException("Invalid ledger length");
            commend??="";
            if(commend.Any(c=>c<'0'||c>'2')||(legacy&&commend.Length>0))throw new FormatException("Invalid tube record");
            var s = new Shift(seed,legacy,biscuits,earlier,balanced);
            foreach (char pick in tape)
            {
                if(s.Signed)s=Advance(b,s.Cite(commend.Substring(0,Math.Min(commend.Length,s.Day))),new StartShift(s.Day+1)).State;
                var r = File(b,s,new FileDecision(b.cards[s.Position].id,pick-'0'));
                if (!r.Accepted) throw new FormatException(r.Message);
                s = r.State;
            }
            if(commend.Length>s.Day||(commend.Length==s.Day&&s.Local==0))throw new FormatException("Tube record is ahead of the shift");
            return commend.Length>0?s.Cite(commend):s;
        }
    }
}
