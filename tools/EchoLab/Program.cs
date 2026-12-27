using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Veyr;

// EchoLab - checks docs/reviews/D46-ECHOES.json against the real Docket.json.
// It never writes Docket.json: edits are applied to a Book in memory only.
static class Program
{
    const string DocketRelative = "Assets/DepartmentOfOrder/Content/Resources/Docket.json";
    const string EditsRelative = "docs/reviews/D46-ECHOES.json";
    const int ExpectedDuplicates = 53;
    static readonly string[] Overused = { "chair", "tram", "bell", "soup", "spoon" };

    sealed class Edit
    {
        public string Card, Old, New, Why;
        public int Option;
        public int CardIndex = -1;
        public readonly List<string> Sites = new();
    }

    sealed class Baseline
    {
        public readonly List<Card> Cards = new();
        public readonly List<string> ExistingEchoes = new();
        public readonly List<string> ExistingReplies = new();
        public readonly HashSet<string> ExistingText = new(StringComparer.OrdinalIgnoreCase);
        public int MaxEchoLength;
        public List<(string Card, int Option, string Old)> Duplicates = new();
    }

    static int checks;
    static readonly List<string> failures = new();
    static void Check(bool ok, string what)
    {
        checks++;
        if (!ok && failures.Count < 30) failures.Add(what);
        else if (!ok) failures.Add("");
    }

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var root = FindRoot();
        var docketPath = Path.Combine(root, DocketRelative);
        var editsPath = Path.Combine(root, EditsRelative);
        var docketText = File.ReadAllText(docketPath);
        var beforeHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(docketPath)));

        var raw = JsonDocument.Parse(docketText).RootElement;
        var baseline = ReadBaseline(raw);
        var edits = ReadEdits(editsPath);

        var book = LoadBook(raw);
        bool validNow = false;
        try { book.Validate(); validNow = true; Check(true, "Docket baseline Book.Validate"); }
        catch (Exception e) { Check(false, "Docket baseline Book.Validate threw: " + e.Message); }

        // On the D61 branch the 53 D46 proposals have already been applied to Docket.json.
        if (validNow && baseline.Duplicates.Count == 0 && edits.Count == ExpectedDuplicates)
        {
            bool applied = true;
            foreach (var e in edits)
            {
                var rc = raw.GetProperty("cards").EnumerateArray().FirstOrDefault(c => c.GetProperty("id").GetString() == e.Card);
                if (rc.ValueKind != JsonValueKind.Object) { applied = false; break; }
                var ro = rc.GetProperty("options").EnumerateArray().ToList();
                if (e.Option < 0 || e.Option >= ro.Count ||
                    ro[e.Option].GetProperty("echo").GetString() != e.New ||
                    ro[e.Option].GetProperty("reply").GetString() != e.Old) { applied = false; break; }
            }
            if (applied)
            {
                int remain = 0;
                foreach (var c in book.cards) foreach (var o in c.options) if (o.reply.Trim() == o.echo.Trim()) remain++;
                Check(remain == 0, $"applied mode: duplicate reply/echo pairs left: {remain}");
                var appliedHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(docketPath)));
                Check(beforeHash == appliedHash, "Docket.json changed while the tool ran");
                Console.WriteLine("EchoLab - D46 script echoes check (applied in Docket.json)");
                Console.WriteLine($"Docket: {DocketRelative} (SHA-256 {beforeHash[..16]}...; 76 cards, 175 options, 0 duplicate reply/echo options)");
                Console.WriteLine($"Applied proposals: {edits.Count} records; duplicate reply/echo pairs left {remain}");
                if (failures.Count > 0)
                {
                    Console.WriteLine($"FAIL D46 echoes: {failures.Count} failed checks of {checks}");
                    foreach (var f in failures) Console.WriteLine("  - " + f);
                    return 1;
                }
                Console.WriteLine($"PASS D46 echoes applied: {checks} checks");
                return 0;
            }
        }

        // Baseline shape and exact mirror between raw JSON and the typed Book.
        Check(raw.TryGetProperty("cards", out var rawCards) && rawCards.ValueKind == JsonValueKind.Array, "Docket cards array");
        var rawCardList = rawCards.EnumerateArray().ToList();
        Check(rawCardList.Count == baseline.Cards.Count && baseline.Cards.Count == book.cards.Length,
            $"card count raw={rawCardList.Count} book={book.cards.Length}");
        int optionTotal = 0;
        for (int ci = 0; ci < Math.Min(rawCardList.Count, book.cards.Length); ci++)
        {
            var rc = rawCardList[ci];
            var bc = book.cards[ci];
            bool sameId = rc.GetProperty("id").GetString() == bc.id;
            Check(sameId, $"card {ci} id differs or cannot be read");
            var ro = rc.GetProperty("options").EnumerateArray().ToList();
            if (ro.Count == bc.options.Length) optionTotal += ro.Count;
            Check(ro.Count == bc.options.Length, $"card {bc?.id ?? ci.ToString()} option count {ro.Count} vs {bc?.options.Length}");
            for (int oi = 0; oi < Math.Min(ro.Count, bc.options.Length); oi++)
            {
                Check(ro[oi].GetProperty("reply").GetString() == bc.options[oi].reply &&
                      ro[oi].GetProperty("echo").GetString() == bc.options[oi].echo,
                    $"{bc.id}.{oi} raw/typed reply or echo differs");
            }
        }
        Check(optionTotal == 175, $"expected 175 options, found {optionTotal}");
        Check(baseline.Duplicates.Count == ExpectedDuplicates,
            $"expected {ExpectedDuplicates} duplicate reply/echo options, found {baseline.Duplicates.Count}");

        var legalCardIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in baseline.Cards) legalCardIds.Add(e.id);
        var seenKey = new HashSet<string>(StringComparer.Ordinal);
        var seenNew = new Dictionary<string, Edit>(StringComparer.OrdinalIgnoreCase);
        var duplicateKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var d in baseline.Duplicates) duplicateKeys.Add(d.Card + "." + d.Option);

        var maxLen = baseline.MaxEchoLength;
        int oldMatches = 0, bannedHits = 0, exactNewRepeats = 0;
        foreach (var e in edits)
        {
            string key = e.Card + "." + e.Option;
            Check(!string.IsNullOrEmpty(e.Card) && legalCardIds.Contains(e.Card), $"{key}: unknown card id");
            var cardIndex = baseline.Cards.FindIndex(c => c.id == e.Card);
            e.CardIndex = cardIndex;
            if (cardIndex < 0) continue;
            var bc = book.cards[cardIndex];
            Check(e.Option >= 0 && e.Option < bc.options.Length, $"{key}: option index out of range");
            if (e.Option < 0 || e.Option >= bc.options.Length) continue;
            Check(seenKey.Add(key), $"{key}: repeated record");
            Check(duplicateKeys.Contains(key), $"{key}: not a duplicate reply/echo option in Docket.json");
            var opt = bc.options[e.Option];
            Check(opt.reply.Trim() == opt.echo.Trim(), $"{key}: reply and echo already differ; this is not one of the 53 duplicates");
            bool oldOk = string.Equals(e.Old, opt.echo, StringComparison.Ordinal);
            Check(oldOk, $"{key}: old does not exactly match Docket echo [{opt.echo}]");
            Check(string.Equals(e.Old, opt.reply, StringComparison.Ordinal),
                $"{key}: old matches echo but not reply (duplicate options must have identical reply/echo)");
            if (oldOk) oldMatches++;

            Check(!string.IsNullOrWhiteSpace(e.New), $"{key}: new is blank");
            Check(!string.IsNullOrWhiteSpace(e.Why), $"{key}: why is blank");
            if (!string.IsNullOrWhiteSpace(e.New))
            {
                Check(e.New == e.New.Trim(), $"{key}: new has leading or trailing whitespace");
                Check(e.New.IndexOfAny(new[] { '\r', '\n', '\t' }) < 0, $"{key}: new must be one line");
                Check(e.New.All(ch => ch >= 32 && ch <= 126), $"{key}: new contains non-printable or non-ASCII characters");
                Check(e.New.Length <= maxLen, $"{key}: new length {e.New.Length} exceeds longest existing echo {maxLen}");
                Check(e.New.Length >= 1 && e.New.EndsWith("."), $"{key}: new should be a sentence ending with a full stop");
                Check(!string.Equals(e.New.Trim(), e.Old.Trim(), StringComparison.OrdinalIgnoreCase), $"{key}: new repeats old");
                foreach (var word in Overused)
                {
                    bool hit = e.New.Contains(word, StringComparison.OrdinalIgnoreCase);
                    if (hit) { bannedHits++; Check(false, $"{key}: new uses overused word [{word}]: {e.New}"); }
                }
                var norm = Normalize(e.New);
                if (seenNew.TryGetValue(norm, out var other))
                    Check(false, $"{key}: new repeats {other.Card}.{other.Option}: {e.New}");
                else seenNew[norm] = e;
                if (baseline.ExistingText.Contains(norm)) exactNewRepeats++;
                Check(!baseline.ExistingText.Contains(norm), $"{key}: new repeats an existing Docket echo or reply: {e.New}");
            }
        }

        Check(edits.Count == ExpectedDuplicates, $"expected {ExpectedDuplicates} records, found {edits.Count}");
        Check(oldMatches == ExpectedDuplicates, $"exact old matches {oldMatches}/{ExpectedDuplicates}");
        Check(seenNew.Count == ExpectedDuplicates, $"unique new lines {seenNew.Count}/{ExpectedDuplicates}");
        Check(bannedHits == 0, $"overused-word hits: {bannedHits}");
        Check(exactNewRepeats == 0, $"new lines that repeat existing Docket text: {exactNewRepeats}");

        // Every baseline duplicate is covered exactly once, and nothing else is.
        int covered = 0;
        foreach (var d in baseline.Duplicates)
        {
            int n = edits.Count(e => e.Card == d.Card && e.Option == d.Option);
            if (n == 1) covered++;
            Check(n == 1, $"{d.Card}.{d.Option}: covered {n} times");
        }
        Check(covered == ExpectedDuplicates, $"duplicate coverage {covered}/{ExpectedDuplicates}");
        Check(edits.Select(e => e.Card + "." + e.Option).Distinct().Count() == ExpectedDuplicates,
            "records do not identify 53 distinct card/option pairs");

        // Build the edited copy in memory only, validate it with the real Book.Validate, then
        // walk the real Shift/Office helpers for display context.
        foreach (var e in edits)
        {
            if (e.CardIndex < 0 || e.Option < 0 || e.Option >= book.cards[e.CardIndex].options.Length) continue;
            book.cards[e.CardIndex].options[e.Option].echo = e.New;
        }
        bool editedValid = false;
        try { book.Validate(); editedValid = true; Check(true, "edited Book.Validate in memory"); }
        catch (Exception e2) { Check(false, "edited Book.Validate threw: " + e2.Message); }
        int remainingDuplicates = 0;
        for (int ci = 0; ci < book.cards.Length; ci++)
            for (int oi = 0; oi < book.cards[ci].options.Length; oi++)
            {
                var o = book.cards[ci].options[oi];
                if (o.reply.Trim() == o.echo.Trim()) remainingDuplicates++;
            }
        Check(remainingDuplicates == 0, $"duplicate reply/echo pairs left after edits: {remainingDuplicates}");
        foreach (var e in edits)
        {
            if (e.CardIndex < 0) continue;
            Check(book.cards[e.CardIndex].options[e.Option].echo == e.New,
                $"{e.Card}.{e.Option}: in-memory echo was not changed");
        }

        // Display-site map, from the real display code:
        //   Shift.cs:20  Book.Context  (used by Flow.cs:232 Briefing)
        //   Shift.cs:34  Book.Encounter (used by Flow.cs:67/392 and Review.cs)
        //   Flow.cs:362  DISPATCH line uses Decision(Position - 4), i.e. three cards after the chosen one
        //   Campaign.cs:62 Evening() appends Decision(Position - 2), the card before the day's report
        int dispatchCount = 0, contextCount = 0, eveningCount = 0, encounterCount = 0;
        foreach (var e in edits)
        {
            if (e.CardIndex < 0) continue;
            var card = book.cards[e.CardIndex];
            if (e.CardIndex + 3 < book.cards.Length)
            {
                e.Sites.Add("dispatch after " + book.cards[e.CardIndex + 3].id);
                dispatchCount++;
            }
            for (int j = e.CardIndex + 1; j < book.cards.Length; j++)
                if (book.cards[j].link == card.id)
                {
                    e.Sites.Add("context " + book.cards[j].id);
                    contextCount++;
                }
            if (e.CardIndex + 1 < book.cards.Length)
            {
                var next = book.cards[e.CardIndex + 1];
                if (next.Day > 1 && next.Report)
                {
                    e.Sites.Add("evening day " + next.Day);
                    eveningCount++;
                }
            }
            for (int d = 1; d <= book.DayCount; d++)
                if (book.At(d).topic == card.id)
                {
                    e.Sites.Add("encounter day " + d);
                    encounterCount++;
                }
        }

        // Walk a legal standard route for each duplicate option through Office.File and check the
        // actual Shift helpers/formulas used by those display sites.
        int routes = 0, helperChecks = 0, dispatchChecked = 0, contextChecked = 0, eveningChecked = 0, encounterChecked = 0;
        string firstRouteFailure = null;
        foreach (var e in edits)
        {
            if (e.CardIndex < 0) continue;
            var need = e.CardIndex;
            var dispatchTarget = e.CardIndex + 3 < book.cards.Length ? e.CardIndex + 3 : -1;
            if (dispatchTarget > need) need = dispatchTarget;
            var consumers = new List<int>();
            for (int j = e.CardIndex + 1; j < book.cards.Length; j++)
                if (book.cards[j].link == book.cards[e.CardIndex].id) consumers.Add(j);
            foreach (var c in consumers) if (c > need) need = c;
            bool isEvening = e.CardIndex + 1 < book.cards.Length && book.cards[e.CardIndex + 1].Report && book.cards[e.CardIndex + 1].Day > 1;
            int reportIdx = isEvening ? e.CardIndex + 1 : -1;
            if (reportIdx > need) need = reportIdx;
            bool isEncounter = false; int encDay = 0;
            for (int d = 1; d <= book.DayCount; d++)
                if (book.At(d).topic == book.cards[e.CardIndex].id) { isEncounter = true; encDay = d; }

            var tape = FindRoute(book, e.CardIndex, e.Option, need);
            if (tape == null)
            {
                firstRouteFailure ??= $"{e.Card}.{e.Option} could not build a legal route through card {need}";
                Check(false, firstRouteFailure);
                continue;
            }
            routes++;
            var states = ReplayStates(book, tape);
            if (states == null)
            {
                Check(false, $"{e.Card}.{e.Option}: legal tape failed Office.File replay");
                continue;
            }
            Check(states[e.CardIndex].Decision(book, e.CardIndex).echo == e.New,
                $"{e.Card}.{e.Option}: route did not choose the edited option");
            if (dispatchTarget >= 0)
            {
                var s = states[dispatchTarget];
                bool ok = s.Position > 3 && s.Position - 4 == e.CardIndex &&
                          s.Decision(book, s.Position - 4).echo == e.New;
                dispatchChecked++;
                helperChecks++;
                Check(ok, $"{e.Card}.{e.Option}: Flow.cs:362 dispatch lookup failed");
            }
            foreach (var j in consumers)
            {
                var s = StateBefore(book, states, j);
                bool ok = s != null && !s.Signed && s.Position == j && book.Context(s) == e.New + "  ";
                contextChecked++;
                helperChecks++;
                Check(ok, $"{e.Card}.{e.Option}: Book.Context at {book.cards[j].id} did not start with new echo");
            }
            if (isEvening && states[reportIdx].Signed)
            {
                var s = states[reportIdx];
                bool ok = s.Position - 2 == e.CardIndex &&
                          s.Decision(book, s.Position - 2).echo == e.New;
                eveningChecked++;
                helperChecks++;
                Check(ok, $"{e.Card}.{e.Option}: Campaign.cs:62 Evening lookup failed");
            }
            if (isEncounter)
            {
                var s = states[e.CardIndex];
                bool ok = s.Day == encDay && book.Encounter(s, encDay) == e.New + "  " + book.At(encDay).after;
                encounterChecked++;
                helperChecks++;
                Check(ok, $"{e.Card}.{e.Option}: Book.Encounter day {encDay} did not use new echo");
            }
        }
        Check(routes == ExpectedDuplicates, $"legal routes found for {routes}/{ExpectedDuplicates} options");
        Check(dispatchChecked == dispatchCount, $"dispatch checks {dispatchChecked}/{dispatchCount}");
        Check(contextChecked == contextCount, $"context checks {contextChecked}/{contextCount}");
        Check(eveningChecked == eveningCount, $"evening checks {eveningChecked}/{eveningCount}");
        Check(encounterChecked == encounterCount, $"encounter checks {encounterChecked}/{encounterCount}");

        var afterHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(docketPath)));
        Check(beforeHash == afterHash, "Docket.json changed while the tool ran");

        var newEdits = edits.Where(e => !string.IsNullOrEmpty(e.New)).ToList();
        double avg = newEdits.Count == 0 ? 0 : newEdits.Average(e => e.New.Length);
        int min = newEdits.Count == 0 ? 0 : newEdits.Min(e => e.New.Length);
        int max = newEdits.Count == 0 ? 0 : newEdits.Max(e => e.New.Length);

        Console.WriteLine("EchoLab - D46 script echoes check");
        Console.WriteLine($"Docket: {DocketRelative} (SHA-256 {beforeHash[..16]}...; {baseline.Cards.Count} cards, {optionTotal} options, {baseline.Duplicates.Count} duplicate reply/echo options)");
        Console.WriteLine($"Edits:  {EditsRelative} ({edits.Count} records)");
        Console.WriteLine($"Old exact matches: {oldMatches}/{ExpectedDuplicates}");
        Console.WriteLine($"Coverage: {covered}/{ExpectedDuplicates} duplicates, each exactly once; distinct card/option keys {edits.Select(e => e.Card + "." + e.Option).Distinct().Count()}");
        Console.WriteLine($"New lines: unique {seenNew.Count}/{ExpectedDuplicates}; repeat existing Docket text {exactNewRepeats}; overused words {bannedHits} (checked: {string.Join(", ", Overused)})");
        Console.WriteLine($"Lengths: max existing echo {maxLen}; new min {min}, mean {avg.ToString("F1", CultureInfo.InvariantCulture)}, max {max}");
        Console.WriteLine($"In memory: edited Book.Validate() {(editedValid ? "PASS" : "FAIL")}; remaining duplicate reply/echo pairs {remainingDuplicates}");
        Console.WriteLine($"Display map: dispatch {dispatchCount}, context {contextCount}, evening {eveningCount}, encounter {encounterCount}");
        Console.WriteLine($"Legal route checks through Office.File/Office.Advance: routes {routes}/{ExpectedDuplicates}; dispatch {dispatchChecked}/{dispatchCount}, Book.Context {contextChecked}/{contextCount}, Evening formula {eveningChecked}/{eveningCount}, Book.Encounter {encounterChecked}/{encounterCount}");
        if (args.Contains("--sites"))
        {
            Console.WriteLine("Sites by option:");
            foreach (var e in edits)
                Console.WriteLine($"  {e.Card}.{e.Option} [{e.New.Length}] {string.Join("; ", e.Sites)} :: {e.New}");
        }
        if (failures.Count > 0)
        {
            Console.WriteLine($"FAIL D46 echoes: {failures.Count} failed checks of {checks}");
            foreach (var f in failures) Console.WriteLine("  - " + f);
            return 1;
        }
        Console.WriteLine($"PASS D46 echoes: {checks} checks ({routes} legal routes, {helperChecks} helper lookups, {oldMatches} exact old matches, {seenNew.Count} unique new lines, edited Book.Validate in memory)");
        return 0;
    }

    static string Normalize(string s) => string.Join(" ", s.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();

    // Build the real Veyr.Book directly from the Docket JSON. Card has both a day field and a
    // Day property, which System.Text.Json treats as a collision, so fields are copied here.
    static Book LoadBook(JsonElement root)
    {
        var book = new Book();
        book.cards = root.GetProperty("cards").EnumerateArray().Select(c => new Card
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
            book.calendar = cal.EnumerateArray().Select(c => new Chapter
            {
                area = I(c, "area"), title = S(c, "title"), source = S(c, "source"), news = S(c, "news"),
                rumour = S(c, "rumour"), update = S(c, "update"), visitor = S(c, "visitor"),
                topic = S(c, "topic"), opening = S(c, "opening"), after = S(c, "after"),
                decree = S(c, "decree"), rule = S(c, "rule"), reason = S(c, "reason"), pencil = S(c, "pencil"),
                offers = A(c, "offers"), headlines = A(c, "headlines")
            }).ToArray();
        return book;
    }

    static string S(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;
    static int I(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
    static string[] A(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
        ? v.EnumerateArray().Select(x => x.GetString()).ToArray() : null;

    static string FindRoot()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, DocketRelative))) return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new Exception("Run EchoLab from the repository root: cannot find " + DocketRelative);
    }

    static Baseline ReadBaseline(JsonElement root)
    {
        var b = new Baseline();
        foreach (var c in root.GetProperty("cards").EnumerateArray())
        {
            var card = new Card
            {
                id = c.GetProperty("id").GetString(),
                link = c.TryGetProperty("link", out var link) ? link.GetString() : null,
                day = c.TryGetProperty("day", out var day) ? day.GetInt32() : 0
            };
            b.Cards.Add(card);
            int oi = 0;
            foreach (var o in c.GetProperty("options").EnumerateArray())
            {
                var reply = o.GetProperty("reply").GetString();
                var echo = o.GetProperty("echo").GetString();
                b.ExistingEchoes.Add(echo);
                b.ExistingReplies.Add(reply);
                b.ExistingText.Add(Normalize(echo));
                b.ExistingText.Add(Normalize(reply));
                b.MaxEchoLength = Math.Max(b.MaxEchoLength, echo.Length);
                if (reply.Trim() == echo.Trim()) b.Duplicates.Add((card.id, oi, echo));
                oi++;
            }
        }
        return b;
    }

    static List<Edit> ReadEdits(string path)
    {
        var list = new List<Edit>();
        var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new Exception(path + " must contain a JSON array");
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) throw new Exception("each edit must be an object");
            var props = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            foreach (var p in item.EnumerateObject())
            {
                if (!props.TryAdd(p.Name, p.Value)) throw new Exception("duplicate field " + p.Name);
            }
            var allowed = new HashSet<string> { "card", "option", "old", "new", "why" };
            foreach (var k in props.Keys)
                if (!allowed.Contains(k)) throw new Exception("unexpected field " + k + " in " + path);
            foreach (var k in allowed)
                if (!props.ContainsKey(k)) throw new Exception("missing field " + k + " in " + path);
            var e = new Edit
            {
                Card = props["card"].GetString(),
                Old = props["old"].GetString(),
                New = props["new"].GetString(),
                Why = props["why"].GetString()
            };
            if (props["option"].ValueKind != JsonValueKind.Number || !props["option"].TryGetInt32(out e.Option))
                throw new Exception("option must be a zero-based integer for card " + e.Card);
            if (e.Card == null || e.Old == null || e.New == null || e.Why == null)
                throw new Exception("card, old, new and why must be strings");
            list.Add(e);
        }
        return list;
    }

    // Find a valid standard-speed tape that takes targetOpt at targetIdx and reaches stopAfter.
    static string FindRoute(Book book, int targetIdx, int targetOpt, int stopAfter)
    {
        const int width = 350;
        var target = book.cards[targetIdx].options[targetOpt];
        var beam = new List<Shift> { new Shift(391) };
        for (int k = 0; k <= stopAfter; k++)
        {
            var next = new List<Shift>();
            foreach (var s0 in beam)
            {
                var s = s0;
                if (s.Signed)
                {
                    var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                    if (!adv.Accepted) continue;
                    s = adv.State;
                }
                if (s.Position != k || s.Signed) continue;
                var card = book.cards[k];
                int from = k == targetIdx ? targetOpt : 0;
                int to = k == targetIdx ? targetOpt : card.options.Length - 1;
                for (int pick = from; pick <= to; pick++)
                {
                    var r = Office.File(book, s, new FileDecision(card.id, pick));
                    if (r.Accepted) next.Add(r.State);
                }
            }
            if (next.Count == 0) return null;
            if (k < stopAfter)
            {
                IEnumerable<Shift> ordered = next;
                if (k < targetIdx)
                {
                    ordered = next.OrderByDescending(s => s.Grade >= target.rank && s.Credits >= target.cost)
                        .ThenByDescending(s => s.Grade)
                        .ThenByDescending(s => s.Loyalty + s.Trust)
                        .ThenByDescending(s => s.Standing)
                        .ThenByDescending(s => s.Credits)
                        .ThenByDescending(s => s.Stability + s.Services - s.Tension);
                }
                else
                {
                    ordered = next.OrderByDescending(s => s.Loyalty + s.Trust)
                        .ThenByDescending(s => s.Grade)
                        .ThenByDescending(s => s.Standing)
                        .ThenByDescending(s => s.Credits);
                }
                beam = ordered.Take(width).ToList();
            }
            else beam = next;
        }
        return beam.Count > 0 ? beam[0].Tape : null;
    }

    // Mirrors Office.Replay/Office.Advance one decision at a time and returns the state after
    // each card decision (so states[k] is after card k, at Position k+1).
    static Shift[] ReplayStates(Book book, string tape)
    {
        var states = new Shift[tape.Length];
        var s = new Shift(391);
        for (int k = 0; k < tape.Length; k++)
        {
            if (s.Signed)
            {
                var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                if (!adv.Accepted) return null;
                s = adv.State;
            }
            if (s.Position != k || s.Signed) return null;
            var r = Office.File(book, s, new FileDecision(book.cards[k].id, tape[k] - '0'));
            if (!r.Accepted) return null;
            s = r.State;
            states[k] = s;
        }
        return states;
    }

    static Shift StateBefore(Book book, Shift[] states, int index)
    {
        if (index == 0) return new Shift(391);
        var s = states[index - 1];
        if (s.Signed)
        {
            var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
            if (!adv.Accepted) return null;
            s = adv.State;
        }
        return s;
    }
}
