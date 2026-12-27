using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// RepeatLab - path-level repeat simulation for D61, using the real Book/Shift/Office helpers.
// Before = current Docket with D61-ECHOES.json old echoes restored; After = current Docket.
// Journal text is excluded: it is a record and may repeat on purpose.
static class Program
{
    const string DocketRelative = "Assets/DepartmentOfOrder/Content/Resources/Docket.json";
    const string EditsRelative = "docs/reviews/D61-ECHOES.json";
    const int Campaigns = 600;
    static readonly Regex Boundary = new(@"(?<=[.!?])(?=\s)|(?<=[.!?][""'\u2019\u201D])(?=\s)", RegexOptions.Compiled);

    sealed class Event { public string Surface, Text, Card; public int Option; public int CardIndex; }
    sealed class Edit { public string Card, Old, New, Why; public int Option; }

    static string Norm(string s) => Regex.Replace(s.Trim(), @"\s+", " ").ToLowerInvariant();
    static string[] Sentences(string text) => Boundary.Split(text.Trim()).Select(Norm).Where(s => s.Length > 0).ToArray();

    static string FindRoot()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var d = new DirectoryInfo(start);
            while (d != null)
            {
                if (File.Exists(Path.Combine(d.FullName, DocketRelative))) return d.FullName;
                d = d.Parent;
            }
        }
        throw new Exception("Run RepeatLab from the repository root");
    }

    static string S(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;
    static int I(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
    static string[] A(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Array ? v.EnumerateArray().Select(x => x.GetString()).ToArray() : null;

    static Book LoadBook(JsonElement root)
    {
        var b = new Book();
        b.cards = root.GetProperty("cards").EnumerateArray().Select(c => new Card
        {
            id = S(c, "id"), title = S(c, "title"), body = S(c, "body"), speaker = S(c, "speaker"),
            link = S(c, "link"), day = I(c, "day"),
            options = c.GetProperty("options").EnumerateArray().Select(o => new Option
            {
                label = S(o, "label"), reply = S(o, "reply"), echo = S(o, "echo"),
                patron = I(o, "patron"), rank = I(o, "rank"), cost = I(o, "cost"),
                stability = I(o, "stability"), loyalty = I(o, "loyalty"), services = I(o, "services"),
                tension = I(o, "tension"), trust = I(o, "trust")
            }).ToArray()
        }).ToArray();
        if (root.TryGetProperty("calendar", out var cal) && cal.ValueKind == JsonValueKind.Array)
            b.calendar = cal.EnumerateArray().Select(c => new Chapter
            {
                area = I(c, "area"), title = S(c, "title"), source = S(c, "source"), news = S(c, "news"),
                rumour = S(c, "rumour"), update = S(c, "update"), visitor = S(c, "visitor"),
                topic = S(c, "topic"), opening = S(c, "opening"), after = S(c, "after"),
                decree = S(c, "decree"), rule = S(c, "rule"), reason = S(c, "reason"), pencil = S(c, "pencil"),
                offers = A(c, "offers"), headlines = A(c, "headlines")
            }).ToArray();
        return b;
    }

    static List<Edit> ReadEdits(string path)
    {
        var list = new List<Edit>();
        foreach (var e in JsonDocument.Parse(File.ReadAllText(path)).RootElement.EnumerateArray())
            list.Add(new Edit
            {
                Card = e.GetProperty("card").GetString(), Option = e.GetProperty("option").GetInt32(),
                Old = e.GetProperty("old").GetString(), New = e.GetProperty("new").GetString(), Why = e.GetProperty("why").GetString()
            });
        return list;
    }

    // Mirrors Briefing.cs Alarm and Flow.cs Current/dispatch branches.
    static bool Alarm(Shift s) => s.Stability < 35 || s.Services < 29 || s.Tension >= 78 || s.Loyalty < 40 ||
                                  (s.Trust < 42 && s.Ceremony > s.Ledger);

    static List<Shift> PlayTape(Book book, int seed, string tape)
    {
        var states = new List<Shift>();
        var s = new Shift(seed);
        int k = 0;
        while (true)
        {
            if (s.Signed)
            {
                if (s.Day == book.DayCount) break;
                var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                if (!adv.Accepted) throw new Exception("advance failed");
                s = adv.State;
            }
            var c = book.cards[s.Position];
            int pick = tape[k++] - '0';
            var r = Office.File(book, s, new FileDecision(c.id, pick));
            if (!r.Accepted) throw new Exception("tape file failed " + c.id + " " + pick);
            s = r.State;
            states.Add(s);
        }
        if (k != tape.Length) throw new Exception("tape length mismatch");
        return states;
    }

    static void Record(List<Event> events, string surface, string text, string card, int option, int ci)
    {
        if (!string.IsNullOrWhiteSpace(text)) events.Add(new Event { Surface = surface, Text = text, Card = card, Option = option, CardIndex = ci });
    }

    // Real non-journal display rules: Stamp reply, Flow.cs dispatch line, Flow.cs Briefing
    // Book.Context, Flow.cs source Note Book.Encounter, Campaign.cs Evening lookup.
    static List<Event> CampaignEvents(Book book, int seed, string tape)
    {
        var ev = new List<Event>();
        var states = PlayTape(book, seed, tape);
        // Build states per decision by replaying again with position tracking.
        var s = new Shift(seed);
        int k = 0;
        for (int day = 1; day <= book.DayCount; day++)
        {
            bool encountered = false;
            while (!s.Signed)
            {
                var c = book.cards[s.Position];
                if (s.Day > 1 && !s.Signed && s.Position > 0)
                {
                    string ctx = book.Context(s);
                    if (ctx.Length > 0)
                    {
                        int li = Array.FindIndex(book.cards, x => x.id == c.link);
                        var chosen = s.Decision(book, li);
                        Record(ev, $"context:{c.id}", ctx.Trim(), c.link, s.Tape[li] - '0', li);
                    }
                }
                int pick = tape[k++] - '0';
                var r = Office.File(book, s, new FileDecision(c.id, pick));
                s = r.State;
                Record(ev, $"stamp-reply:{c.id}", s.Decision(book, s.Position - 1).reply, c.id, pick, s.Position - 1);
                bool offer = !s.Signed && s.OfferAt(book.cards[s.Position]);
                bool alarm = Alarm(s) && !s.Signed;
                if (!offer && !alarm && book.Dispatch(s) != "")
                {
                    int di = s.Position - 4;
                    Record(ev, $"dispatch:after:{book.cards[s.Position - 1].id}", book.Dispatch(s),
                        book.cards[di].id, s.Tape[di] - '0', di);
                }
                // Optional source Note (Flow.cs:67) once per day after the day's topic is chosen;
                // the Journal is deliberately excluded because it is a record.
                if (!encountered && s.Flag(book, book.At(s.Day).topic) >= 0)
                {
                    encountered = true;
                    int ti = Array.FindIndex(book.cards, x => x.id == book.At(s.Day).topic);
                    Record(ev, $"encounter-note:day{s.Day}", s.Decision(book, ti).echo,
                        book.cards[ti].id, s.Tape[ti] - '0', ti);
                }
            }
            if (s.Day >= 2 && s.Day <= 9 && book.Evening(s) != "")
            {
                int ei = s.Position - 1;
                Record(ev, $"evening:day{s.Day}", book.Evening(s), book.cards[ei].id, s.Tape[ei] - '0', ei);
            }
            if (day < book.DayCount)
            {
                var adv = Office.Advance(book, s, new StartShift(day + 1));
                if (!adv.Accepted) throw new Exception("day advance failed at " + day);
                s = adv.State;
            }
        }
        return ev;
    }

    // Tape construction against the active Book (legality depends only on numbers/rank,
    // identical in before and after).
    static string MakeTape(Book book, int campaign, int[] menu)
    {
        var rng = new Random(9000 + campaign * 37);
        int seed = campaign < menu.Length * 4 ? menu[campaign % 4] : 391 + campaign * 101;
        var sb = new System.Text.StringBuilder();
        var s = new Shift(seed);
        int policy = campaign % 4;
        while (true)
        {
            if (s.Signed)
            {
                if (s.Day == book.DayCount) break;
                s = Office.Advance(book, s, new StartShift(s.Day + 1)).State;
            }
            var c = book.cards[s.Position];
            var legal = new List<int>();
            for (int i = 0; i < c.options.Length; i++)
                if (Office.File(book, s, new FileDecision(c.id, i)).Accepted) legal.Add(i);
            int pick = policy switch
            {
                0 => legal[0],
                1 => legal[^1],
                2 => legal[rng.Next(legal.Count)],
                _ => legal[(s.Position + s.Day + campaign) % legal.Count]
            };
            sb.Append(pick);
            s = Office.File(book, s, new FileDecision(c.id, pick)).State;
        }
        return sb.ToString();
    }

    sealed class Summary
    {
        public int Campaigns, WithRepeat, TotalRepeatedSentenceOccurrences, DistinctRepeatedSentences;
        public int RepeatReplyEcho, RepeatSameEcho, RepeatOther;
        public Dictionary<string, (int Campaigns, int Extra)> Repeated = new();
        public HashSet<string> TouchedEchoes = new();
    }

    static Summary Simulate(Book book, List<(int seed, string tape)> tapes, HashSet<string> editedKeys)
    {
        var sum = new Summary { Campaigns = tapes.Count };
        var allRepeated = new Dictionary<string, (int Campaigns, int Extra)>();
        foreach (var (seed, tape) in tapes)
        {
            var ev = CampaignEvents(book, seed, tape);
            var occ = new Dictionary<string, List<Event>>();
            foreach (var e in ev)
                foreach (var sent in Sentences(e.Text).Distinct())
                {
                    if (!occ.TryGetValue(sent, out var list)) occ[sent] = list = new List<Event>();
                    list.Add(e);
                }
            bool any = false;
            foreach (var pair in occ)
            {
                if (pair.Value.Count < 2) continue;
                any = true;
                sum.TotalRepeatedSentenceOccurrences += pair.Value.Count - 1;
                if (!allRepeated.ContainsKey(pair.Key)) allRepeated[pair.Key] = (0, 0);
                allRepeated[pair.Key] = (allRepeated[pair.Key].Campaigns + 1, allRepeated[pair.Key].Extra + pair.Value.Count - 1);
                // Classify: reply/echo overlap within one option vs same echo shown more than once.
                var options = pair.Value.Select(x => (x.Card, x.Option)).Distinct().ToList();
                bool sameEcho = pair.Value.Count(e => e.Surface.StartsWith("stamp-reply:") == false) >= 2;
                bool replyEcho = pair.Value.Any(e => e.Surface.StartsWith("stamp-reply:")) &&
                                 pair.Value.Any(e => !e.Surface.StartsWith("stamp-reply:"));
                if (replyEcho) sum.RepeatReplyEcho++;
                else if (sameEcho) sum.RepeatSameEcho++;
                else sum.RepeatOther++;
            }
            if (any) sum.WithRepeat++;
            foreach (var e in ev)
            {
                string key = e.Card + "." + e.Option;
                if (editedKeys.Contains(key)) sum.TouchedEchoes.Add(key);
            }
        }
        sum.DistinctRepeatedSentences = allRepeated.Count;
        sum.Repeated = allRepeated;
        return sum;
    }

    static void Report(string label, Summary s, Book book, Dictionary<(string card, int opt), Edit> edits)
    {
        Console.WriteLine($"== {label} ==");
        Console.WriteLine($"Campaigns: {s.Campaigns}; campaigns with a repeated non-journal reaction sentence: {s.WithRepeat} ({Pct(s.WithRepeat, s.Campaigns)}%)");
        Console.WriteLine($"Repeated sentence extra occurrences: {s.TotalRepeatedSentenceOccurrences}; distinct sentences repeated: {s.DistinctRepeatedSentences}");
        Console.WriteLine($"Classification (repeated sentence-campaign cases): reply/echo overlap {s.RepeatReplyEcho}; same echo shown twice+ {s.RepeatSameEcho}; other {s.RepeatOther}");
        Console.WriteLine($"Edited option choices touched by these {s.Campaigns} campaigns: {s.TouchedEchoes.Count} of {edits.Count}");
        Console.WriteLine("Top repeated sentences:");
        foreach (var pair in s.Repeated.OrderByDescending(p => p.Value.Extra).ThenBy(p => p.Key).Take(12))
            Console.WriteLine($"  {pair.Value.Extra,5} extra / {pair.Value.Campaigns,4} campaigns: {pair.Key}");
        Console.WriteLine();
    }

    static string Pct(int a, int b) => b == 0 ? "0.0" : (100.0 * a / b).ToString("F1", CultureInfo.InvariantCulture);

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var root = FindRoot();
        var docketText = File.ReadAllText(Path.Combine(root, DocketRelative));
        var raw = JsonDocument.Parse(docketText).RootElement;
        var afterBook = LoadBook(raw);
        afterBook.Validate();
        var edits = ReadEdits(Path.Combine(root, EditsRelative));
        var beforeBook = LoadBook(raw);
        var editMap = new Dictionary<(string, int), Edit>();
        int matchedNew = 0, matchedOld = 0;
        foreach (var e in edits)
        {
            var c = afterBook.cards.First(x => x.id == e.Card);
            int ci = Array.IndexOf(afterBook.cards, c);
            var cur = c.options[e.Option].echo;
            if (cur == e.New) matchedNew++;
            if (cur == e.Old) matchedOld++;
            beforeBook.cards[ci].options[e.Option].echo = e.Old;
            editMap[(e.Card, e.Option)] = e;
        }
        beforeBook.Validate();
        Console.WriteLine("RepeatLab - D61 campaign repeat simulation (journal excluded)");
        Console.WriteLine($"Docket: {edits.Count} edits; current echoes matching new: {matchedNew}; matching old: {matchedOld}");
        if (matchedOld > 0)
        {
            Console.WriteLine("WARNING: Docket still has baseline echoes; rerun after applying D65 edits to compare before/after.");
        }
        int[] menu = { 391, 1607, 4871, 9031 };
        var tapes = Enumerable.Range(0, Campaigns).Select(c => (c < menu.Length * 4 ? menu[c % 4] : 391 + c * 101, MakeTape(afterBook, c, menu))).ToList();
        var editedKeys = new HashSet<string>(edits.Select(e => e.Card + "." + e.Option));
        var before = Simulate(beforeBook, tapes, editedKeys);
        var after = Simulate(afterBook, tapes, editedKeys);
        Report("BEFORE (D61 old echoes restored)", before, beforeBook, editMap);
        Report("AFTER (current Docket)", after, afterBook, editMap);
        Console.WriteLine("After top repeated sentences by source:");
        foreach (var pair in after.Repeated.OrderByDescending(p => p.Value.Extra).Take(12))
        {
            Console.WriteLine($"  {pair.Value.Extra,5} extra / {pair.Value.Campaigns,4} campaigns: {pair.Key}");
        }
    }
}
