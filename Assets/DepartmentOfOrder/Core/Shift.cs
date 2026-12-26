using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class Book
    {
        public Card[] cards;
        public void Validate()
        {
            var ids = new HashSet<string>();
            int n = 0;
            if (cards == null || cards.Length < 12) throw new FormatException("Incomplete docket");
            foreach (var c in cards)
            {
                if (c == null || string.IsNullOrWhiteSpace(c.id) || !ids.Add(c.id) ||
                    string.IsNullOrWhiteSpace(c.body) || string.IsNullOrWhiteSpace(c.title) ||
                    c.options == null || c.options.Length < 2 || c.options.Length > 3 ||
                    !c.options.Any(o => o.cost <= 0))
                    throw new FormatException("Invalid or duplicate card " + c?.id);
                foreach (var o in c.options)
                    if (string.IsNullOrWhiteSpace(o.label) || string.IsNullOrWhiteSpace(o.reply) ||
                        string.IsNullOrWhiteSpace(o.echo) || o.cost < -20 || o.cost > 20 ||
                        new[]{o.stability,o.loyalty,o.services,o.tension,o.trust}.Any(i=>i < -30 || i > 30))
                        throw new FormatException("Invalid resolution " + c.id);
                if (c.IsCase) n++;
            }
            if (n != 8 || cards.First().id != "arrival" || cards.Last().id != "report")
                throw new FormatException("Expected check-in, eight cases and a report");
        }
    }

    [Serializable] public sealed class Card
    {
        public string id, title, body, speaker;
        public Option[] options;
        public bool IsCase => string.IsNullOrEmpty(speaker);
    }

    [Serializable] public sealed class Option
    {
        public string label, reply, echo;
        public int cost, stability, loyalty, services, tension, trust;
        public string Forecast()
        {
            var parts = new List<string>();
            void Add(string key, int value) { if (value != 0) parts.Add(key + " " + value.ToString("+0;-0")); }
            Add("Cr", -cost); Add("Order", stability); Add("Loyalty", loyalty);
            Add("Services", services); Add("Heat", tension); Add("Trust", trust);
            return string.Join("    ", parts);
        }
    }

    public enum District { Morning, Jubilee, Blackout, NightLine }
    public sealed class Shift
    {
        public int Seed { get; }
        public int Day => 1;
        public string Rank => "Clerk";
        public int Credits { get; } = 12;
        public int Stability { get; } = 55;
        public int Loyalty { get; } = 45;
        public int Services { get; } = 50;
        public int Tension { get; } = 34;
        public int Trust { get; } = 40;
        public string Tape { get; } = "";
        public int Position => Tape.Length;
        public int Cases { get; }
        public bool Signed { get; }
        public int Minutes => 480 + Cases * 55 + (Position - Cases) * 10;
        public string Clock => $"{Minutes/60:00}:{Minutes%60:00}";
        public District Street => !Signed ? District.Morning :
            Services < 36 || Stability < 36 || Tension >= 65 ? District.Blackout :
            Loyalty > Services ? District.Jubilee : District.NightLine;

        public Shift(int seed) { Seed = seed; }
        internal Shift(Shift prev, Card c, int pick) : this(prev.Seed)
        {
            int Clamp(int v) => Math.Max(0, Math.Min(100,v));
            var o = c.options[pick];
            Tape = prev.Tape + pick;
            Cases = prev.Cases + (c.IsCase ? 1 : 0);
            Signed = c.id == "report";
            Credits = Clamp(prev.Credits - o.cost);
            Stability = Clamp(prev.Stability + o.stability);
            Loyalty = Clamp(prev.Loyalty + o.loyalty);
            Services = Clamp(prev.Services + o.services);
            Tension = Clamp(prev.Tension + o.tension);
            Trust = Clamp(prev.Trust + o.trust);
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

    public readonly struct FileDecision
    {
        public readonly string CardId;
        public readonly int Index;
        public FileDecision(string id, int index) { CardId = id; Index = index; }
    }

    public readonly struct Receipt
    {
        public readonly Shift State;
        public readonly string Id, Message;
        public bool Accepted => Id != null;
        public Receipt(Shift state, string message, string id = null) { State=state; Message=message; Id=id; }
    }

    public static class Office
    {
        public static Receipt File(Book book, Shift s, FileDecision command)
        {
            if (s.Signed || s.Position >= book.cards.Length) return new Receipt(s,"Report already signed.");
            var c = book.cards[s.Position];
            int n = command.Index;
            if (command.CardId != c.id || n < 0 || n >= c.options.Length || (c.id == "report" && s.Cases != 8))
                return new Receipt(s,"Stale or invalid docket.");
            var o = c.options[n];
            if (o.cost > s.Credits) return new Receipt(s,"Insufficient credits. Choose a different disposition.");
            return new Receipt(new Shift(s,c,n),o.reply,$"1/{c.id}/{n}");
        }

        public static Shift Replay(Book b, int seed, string tape)
        {
            if (tape == null || tape.Length > b.cards.Length) throw new FormatException("Invalid ledger length");
            var s = new Shift(seed);
            foreach (char pick in tape)
            {
                var r = File(b,s,new FileDecision(b.cards[s.Position].id,pick-'0'));
                if (!r.Accepted) throw new FormatException(r.Message);
                s = r.State;
            }
            return s;
        }
    }
}
