using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// D57: prove the finale logic against real completed campaigns, old-rule saves and tampered copy.
static class FinaleChecks
{
    const string Path = "Assets/DepartmentOfOrder/Content/Resources/Finales.json";
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    static int checks;
    static int stagePlaces, stageRemembered, stageMismatchTests;

    static void Require(bool ok, string what)
    {
        checks++;
        if (!ok) throw new Exception("FinaleChecks: " + what);
    }

    static string Norm(string s) => Regex.Replace((s ?? "").Trim(), @"\s+", " ").ToUpperInvariant();

    static void Word(string s, int max, string where)
    {
        Require(!string.IsNullOrWhiteSpace(s), "empty text: " + where);
        Require(s == s.Trim() && s.IndexOfAny(new[] { '\r', '\n', '\t' }) < 0, "not one trimmed line: " + where);
        Require(s.Length <= max, $"{where} length {s.Length} > {max}");
    }

    static void MustReject(string json, string what)
    {
        var copy = JsonSerializer.Deserialize<FinalesBook>(json, Json);
        switch (what)
        {
            case "duplicate text": copy.memories[1].text = copy.memories[0].text; break;
            case "overlong label": copy.labels.footer = new string('x', copy.limits.footer + 1); break;
            case "missing card": copy.memories[0].card = "not.a.card"; break;
            case "stage unknown card": copy.stages[0].things[0].card = "not.a.card"; break;
            default: throw new Exception("unknown tamper " + what);
        }
        bool threw = false;
        try { copy.Validate(LoadBook()); }
        catch (FormatException) { threw = true; }
        Require(threw, "Finales.Validate accepted " + what);
    }

    // Minimal typed Book loader so the check can run without Unity. Mirrors Program.cs's book.
    static Book LoadBook()
    {
        var raw = JsonDocument.Parse(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Docket.json")).RootElement;
        string S(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;
        int I(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
        string[] A(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Array
            ? v.EnumerateArray().Select(x => x.GetString()).ToArray() : null;
        var b = new Book();
        b.cards = raw.GetProperty("cards").EnumerateArray().Select(c => new Card
        {
            id = S(c, "id"), title = S(c, "title"), body = S(c, "body"), speaker = S(c, "speaker"),
            link = S(c, "link"), day = I(c, "day"),
            options = c.GetProperty("options").EnumerateArray().Select(o => new Option
            {
                label = S(o, "label"), reply = S(o, "reply"), echo = S(o, "echo"),
                patron = I(o, "patron"), rank = I(o, "rank"), cost = I(o, "cost"),
                stability = I(o, "stability"), loyalty = I(o, "loyalty"), services = I(o, "services"),
                tension = I(o, "tension"), trust = I(o, "trust"), loyaltyBefore = I(o, "loyaltyBefore"), trustBefore = I(o, "trustBefore")
            }).ToArray()
        }).ToArray();
        if (raw.TryGetProperty("calendar", out var cal) && cal.ValueKind == JsonValueKind.Array)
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

    static Shift Finish(Book book, Shift start, Random rng)
    {
        var s = start;
        for (int guard = 0; guard < 200 && s.Outcome == Ending.Pending; guard++)
        {
            if (s.Signed)
            {
                var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                Require(adv.Accepted, "campaign day advance");
                s = adv.State;
            }
            var c = book.cards[s.Position];
            var legal = new List<int>();
            for (int i = 0; i < c.options.Length; i++)
                if (Office.File(book, s, new FileDecision(c.id, i)).Accepted) legal.Add(i);
            Require(legal.Count > 0, "legal option on " + c.id);
            var r = Office.File(book, s, new FileDecision(c.id, legal[rng.Next(legal.Count)]));
            Require(r.Accepted, "random campaign file " + c.id);
            s = r.State;
        }
        Require(s.Outcome != Ending.Pending, "campaign did not finish");
        return s;
    }

    static FinaleWorstRule ChosenWorst(Book book, Shift s, FinalesBook f)
    {
        FinaleWorstRule top = null;
        foreach (var r in f.worst)
        {
            if (r == null || s.Flag(book, r.card) != r.option) continue;
            if (top == null || r.weight > top.weight || (r.weight == top.weight && string.CompareOrdinal(r.id, top.id) < 0)) top = r;
        }
        return top;
    }

    static FinaleLossRule ChosenLoss(Book book, Shift s, FinalesBook f, int skipCard, int skipOption)
    {
        FinaleLossRule top = null;
        foreach (var r in f.losses)
        {
            if (r == null || s.Flag(book, r.card) != r.option) continue;
            if (Finale.CardIndex(book, r.card) == skipCard && r.option == skipOption) continue;
            if (top == null || r.weight > top.weight || (r.weight == top.weight && string.CompareOrdinal(r.id, top.id) < 0)) top = r;
        }
        return top;
    }

    static bool IsChosen(Book book, Shift s, string card, int option) => option >= 0 && s.Flag(book, card) == option;

    static void Same(FinalePage a, FinalePage b, string where)
    {
        Require(a.outcome == b.outcome && a.outcomeName == b.outcomeName && a.kicker == b.kicker &&
                a.title == b.title && a.rank == b.rank && a.rankLine == b.rankLine && a.epitaph == b.epitaph &&
                a.memoriesHeading == b.memoriesHeading && a.worstHeading == b.worstHeading &&
                a.lossHeading == b.lossHeading && a.remainingHeading == b.remainingHeading &&
                a.worst == b.worst && a.loss == b.loss && a.remaining == b.remaining && a.footer == b.footer &&
                a.figuresHeading == b.figuresHeading && a.figuresNote == b.figuresNote,
            here("same save gave different page text") + where);
        Require(a.memories != null && b.memories != null && a.memories.Length == b.memories.Length,
            here("same save gave different memory count") + where);
        for (int i = 0; i < a.memories.Length; i++)
            Require(a.memories[i].kind == b.memories[i].kind && a.memories[i].id == b.memories[i].id &&
                    a.memories[i].card == b.memories[i].card && a.memories[i].option == b.memories[i].option &&
                    a.memories[i].text == b.memories[i].text, here($"same save gave different memory {i}") + where);
        Require(a.figures != null && b.figures != null && a.figures.Length == b.figures.Length,
            here("same save gave different figure count") + where);
        for (int i = 0; i < a.figures.Length; i++)
            Require(a.figures[i].label == b.figures[i].label && a.figures[i].value == b.figures[i].value,
                here($"same save gave different figure {i}") + where);
    }

    static string here(string s) => s + ": ";

    static void CheckPage(Book book, Shift s, FinalesBook f, ref int maxMemory, ref int memoryCount, ref int pageCount)
    {
        var where = $"day {s.Day} outcome {s.Outcome} seed {s.Seed} ";
        int stability = s.Stability, loyalty = s.Loyalty, services = s.Services, tension = s.Tension, trust = s.Trust;
        int ceremony = s.Ceremony, works = s.Works, ledger = s.Ledger, credits = s.Credits, grade = s.Grade, credits2 = s.Credits;
        int standing = s.Standing; string sponsor = s.SponsorId; string tape = s.Tape; int found = s.Found; string commend = s.Commend;
        var p = Finale.Build(book, s, f);
        var q = Finale.Build(book, s, f);
        pageCount++;
        Require(stability == s.Stability && loyalty == s.Loyalty && services == s.Services && tension == s.Tension &&
                trust == s.Trust && ceremony == s.Ceremony && works == s.Works && ledger == s.Ledger &&
                credits == s.Credits && credits2 == s.Credits && grade == s.Grade && standing == s.Standing &&
                sponsor == s.SponsorId && tape == s.Tape && found == s.Found && commend == s.Commend,
            where + "Finale.Build changed state");
        Same(p, q, where);
        Require(p.outcome == s.Outcome && p.outcomeName == s.Outcome.ToString(), where + "outcome mismatch");
        var lim = f.limits;
        var ending = f.endings.First(e => e.id == s.Outcome.ToString());
        Require(p.kicker == f.labels.kicker && p.title == ending.title && p.rank == s.Rank &&
                p.epitaph == ending.epitaph && p.memoriesHeading == f.labels.memoriesHeading &&
                p.worstHeading == f.labels.worstHeading && p.lossHeading == f.labels.lossHeading &&
                p.remainingHeading == f.labels.remainingHeading && p.footer == f.labels.footer &&
                p.figuresHeading == f.labels.figuresHeading && p.figuresNote == f.labels.figuresNote,
            where + "fixed labels changed");
        Require(p.rankLine == f.labels.rankLine.Replace("{rank}", s.Rank).Replace("{ending}", ending.kicker),
            where + "rank line mismatch");
        Word(p.kicker, lim.kicker, where + "kicker");
        Word(p.title, lim.title, where + "title");
        Word(p.rankLine, lim.rankLine, where + "rankLine");
        Word(p.epitaph, lim.epitaph, where + "epitaph");
        Word(p.memoriesHeading, lim.heading, where + "memoriesHeading");
        Word(p.worstHeading, lim.heading, where + "worstHeading");
        Word(p.lossHeading, lim.heading, where + "lossHeading");
        Word(p.remainingHeading, lim.heading, where + "remainingHeading");
        Word(p.footer, lim.footer, where + "footer");
        Word(p.figuresHeading, lim.figuresHeading, where + "figuresHeading");
        Word(p.figuresNote, lim.figuresNote, where + "figuresNote");

        Require(p.memories != null && p.memories.Length >= 3, where + "fewer than three memories");
        int patron = s.SponsorId == "patron.ceremony" ? 1 : s.SponsorId == "patron.works" ? 2 : 3;
        Require(s.Standing == Math.Max(s.Ceremony, Math.Max(s.Works, s.Ledger)), where + "standing is not the max");
        var dept = f.departments.First(d => d.patron == patron);
        Require(dept != null && patron == (s.Standing == s.Ceremony ? 1 : s.Standing == s.Works ? 2 : 3), where + "patron department mismatch");
        var seenMemory = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        bool sawPatron = false;
        foreach (var m in p.memories)
        {
            memoryCount++;
            Word(m.text, lim.memory, where + "memory " + m.id);
            maxMemory = Math.Max(maxMemory, m.text.Length);
            Require(seenMemory.Add(Norm(m.text)), where + "two memories say the same thing: " + m.text);
            if (m.kind == "patron")
            {
                Require(!sawPatron && m.id == dept.id && m.text == dept.text && m.card == "" && m.option == -1,
                    where + "patron memory mismatch");
                sawPatron = true;
            }
            else if (m.kind == "record")
            {
                Require(IsChosen(book, s, m.card, m.option), where + "fallback memory is not a saved choice");
                Require(m.text == f.labels.memoryFallback.Replace("{label}", book.cards[Finale.CardIndex(book, m.card)].options[m.option].label),
                    where + "fallback memory wording mismatch");
            }
            else
            {
                var rule = f.memories.FirstOrDefault(r => r.id == m.id);
                Require(rule != null && rule.kind == m.kind && rule.card == m.card && rule.option == m.option && rule.text == m.text,
                    where + "memory does not match its rule: " + m.id);
                Require(IsChosen(book, s, m.card, m.option), where + "memory is not a saved choice: " + m.id);
            }
        }
        Require(sawPatron, where + "favoured department missing from memories");

        // Worst: top chosen rule, or the deterministically most harmful saved option when no rule applies.
        var worstRule = ChosenWorst(book, s, f);
        int worstCard = -1, worstOption = -1;
        if (worstRule != null)
        {
            worstCard = Finale.CardIndex(book, worstRule.card);
            worstOption = worstRule.option;
            Require(p.worst == worstRule.text && IsChosen(book, s, worstRule.card, worstRule.option), where + "worst rule mismatch");
        }
        else
        {
            int bi = -1, bp = -1, bh = int.MinValue;
            for (int i = 0; i < book.cards.Length && i < s.Position && i < s.Tape.Length; i++)
            {
                char ch = s.Tape[i];
                if (ch < '0' || ch > '9') continue;
                int pick = ch - '0';
                var o = book.cards[i].options[pick];
                int harm = -(o.services + o.stability + o.Loyalty(s.Earlier) + o.Trust(s.Earlier)) + o.tension;
                if (harm > bh) { bh = harm; bi = i; bp = pick; }
            }
            worstCard = bi; worstOption = bp;
            Require(bi >= 0 && p.worst == f.labels.worstFallback.Replace("{label}", book.cards[bi].options[bp].label),
                where + "worst fallback mismatch");
        }
        Word(p.worst, lim.worst, where + "worst");

        // Loss: best chosen rule from a different act than worst, or the first true state-conditioned fallback.
        var lossRule = ChosenLoss(book, s, f, worstCard, worstOption);
        if (lossRule != null)
        {
            Require(p.loss == lossRule.text && IsChosen(book, s, lossRule.card, lossRule.option), where + "loss rule mismatch");
        }
        else
        {
            FinaleLossFallback pick = null;
            foreach (var fb in f.lossFallbacks)
                if (fb.always || (s.Services <= fb.maxServices && s.Stability <= fb.maxStability && s.Tension >= fb.minTension))
                { pick = fb; break; }
            Require(pick != null && p.loss == pick.text, where + "loss fallback mismatch");
            Require(pick.always || (s.Services <= pick.maxServices && s.Stability <= pick.maxStability && s.Tension >= pick.minTension),
                where + "loss fallback condition is false");
        }
        Word(p.loss, lim.loss, where + "loss");

        // Remaining endings: the other three titles, in Finales.json/endings order.
        var others = f.endings.Where(e => e.id != ending.id).Select(e => e.title).ToList();
        string expectOthers = others.Count <= 1 ? string.Join("", others) :
            string.Join(", ", others.Take(others.Count - 1)) + " and " + others[others.Count - 1];
        Require(p.remaining == ending.remaining.Replace("{others}", expectOthers), where + "remaining line mismatch");
        Require(p.remaining.Contains(expectOthers), where + "remaining line misses endings");
        foreach (var other in others) Require(p.remaining.Contains(other), where + "remaining line misses " + other);
        Word(p.remaining, lim.remaining, where + "remaining");

        // Exact figures page.
        var expected = new (string label, string value)[]
        {
            (f.labels.figureEnding, ending.id), (f.labels.figureRank, s.Rank),
            (f.labels.figureGrade, s.Grade.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureDays, s.Day.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureSeed, s.Seed.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureCredits, s.Credits.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureStability, s.Stability.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureLoyalty, s.Loyalty.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureServices, s.Services.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureTension, s.Tension.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureTrust, s.Trust.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureCeremony, s.Ceremony.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureWorks, s.Works.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureLedger, s.Ledger.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            (f.labels.figureSheets, s.Sheets.ToString(System.Globalization.CultureInfo.InvariantCulture))
        };
        Require(p.figures != null && p.figures.Length == expected.Length, where + "figure count mismatch");
        for (int i = 0; i < expected.Length; i++)
        {
            Word(p.figures[i].label, lim.figureLabel, where + "figure label " + i);
            Word(p.figures[i].value, lim.figureValue, where + "figure value " + i);
            Require(p.figures[i].label == expected[i].label && p.figures[i].value == expected[i].value,
                where + "figure mismatch at " + i);
        }
        // The record lines must not repeat each other.
        var pageLines = new List<string> { p.worst, p.loss, p.remaining, p.footer };
        foreach (var m in p.memories) pageLines.Add(m.text);
        var distinct = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in pageLines)
            Require(distinct.Add(Norm(line)), where + "two page lines say the same thing: " + line);

        CheckStages(book, s, f, where);
    }

    static void CheckStages(Book book, Shift s, FinalesBook f, string where)
    {
        var places = Finale.Stage(book, s, f);
        Require(places != null && places.Length == 3, where + "expected exactly three remembered places on screen");
        int remembered = 0;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in places)
        {
            stagePlaces++;
            Require(p.ending == s.Outcome.ToString(), where + "stage place has wrong ending");
            Word(p.place, f.limits.stageText, where + "stage place");
            Word(p.shot, f.limits.stageText, where + "stage shot");
            Word(p.where, f.limits.stageText, where + "stage where");
            Word(p.thing, f.limits.stageText, where + "stage thing " + p.place);
            Require(p.seconds > 0 && p.seconds <= 30f, where + "stage seconds for " + p.place);
            Require(seen.Add(p.place), where + "same place twice: " + p.place);
            Require(Finale.Matches(book, s, p), where + "stage thing does not match the saved choice: " + p.place);
            var spec = f.stages.FirstOrDefault(x => x != null && x.ending == p.ending && x.place == p.place);
            Require(spec != null && spec.shot == p.shot && spec.where == p.where && Math.Abs(spec.seconds - p.seconds) < 0.0001f,
                where + "stage place differs from Finales.json: " + p.place);
            if (p.remembered)
            {
                remembered++;
                stageRemembered++;
                var rule = spec.things.FirstOrDefault(t => t.card == p.card && t.option == p.option && t.thing == p.thing);
                Require(rule != null, where + "remembered stage thing has no rule: " + p.place);
                Require(IsChosen(book, s, p.card, p.option), where + "remembered stage thing is not a saved choice: " + p.place);
            }
            else
            {
                Require(p.thing == spec.fallback && p.card == "" && p.option == -1,
                    where + "fallback used when a thing matched, or fallback text is wrong: " + p.place);
            }
        }
        Require(remembered >= 3, where + "fewer than three remembered things on screen (" + remembered + ")");

        // A returned stage thing whose choice was not made must fail Finale.Matches.
        var real = places.FirstOrDefault(p => p.remembered);
        Require(real != null, where + "no remembered stage thing to tamper");
        if (real != null)
        {
            var opts = book.cards[Finale.CardIndex(book, real.card)].options;
            var bad = new FinaleScenePlace
            {
                ending = real.ending, place = real.place, shot = real.shot, where = real.where, seconds = real.seconds,
                thing = real.thing, remembered = true, card = real.card, option = (real.option + 1) % opts.Length
            };
            Require(!Finale.Matches(book, s, bad), where + "a stage thing that does not match the save was accepted");
            stageMismatchTests++;
        }
    }

    public static void Run(Book book)
    {
        string raw = File.ReadAllText(Path);
        var finales = JsonSerializer.Deserialize<FinalesBook>(raw, Json);
        finales.Validate(book);
        MustReject(raw, "duplicate text");
        MustReject(raw, "overlong label");
        MustReject(raw, "missing card");
        MustReject(raw, "stage unknown card");
        Console.WriteLine("PASS finale copy: 4 endings, 3 departments, " + finales.memories.Length + " memory rules, " +
                          finales.worst.Length + " worst rules, " + finales.losses.Length + " loss rules, " + finales.lossFallbacks.Length +
                          " loss fallbacks, " + finales.stages.Length + " remembered stage places; 4 tampered copies rejected");

        var seen = new Dictionary<Ending, int>();
        int campaigns = 0, pages = 0, memoryCount = 0, maxMemory = 0;
        Shift sampleAscension = null;
        var rng = new Random(5719);
        for (int n = 0; n < 2048 && (n < 512 || seen.Count < 4); n++)
        {
            var start = new Shift(391 + n * 97);
            var done = Finish(book, start, rng);
            seen.TryGetValue(done.Outcome, out int count);
            seen[done.Outcome] = count + 1;
            CheckPage(book, done, finales, ref maxMemory, ref memoryCount, ref pages);
            if (done.Outcome == Ending.Ascension && sampleAscension == null) sampleAscension = done;
            campaigns++;
        }
        Require(seen.Count == 4 && seen.ContainsKey(Ending.Ascension) && seen.ContainsKey(Ending.Consolidation) &&
                seen.ContainsKey(Ending.Betrayal) && seen.ContainsKey(Ending.Collapse),
            "campaign sample did not cover all four endings: " + string.Join(", ", seen.Keys));

        int oldPages = 0;
        for (int kind = 0; kind < 2; kind++)
        {
            for (int i = 0; i < 24; i++)
            {
                int seed = 9001 + kind * 1000 + i * 53;
                var start = kind == 0 ? new Shift(seed, legacy: true) : new Shift(seed, false, true, true);
                var done = Finish(book, start, rng);
                CheckPage(book, done, finales, ref maxMemory, ref memoryCount, ref pages);
                oldPages++;
            }
        }
        // When no stage rule matches, the place must show its fallback and still pass Matches.
        Require(sampleAscension != null, "no Ascension sample for the fallback check");
        var wall = finales.stages.First(p => p.ending == "Ascension" && p.place.StartsWith("Wall beside the lift"));
        var originalThings = wall.things;
        int ascChosen = sampleAscension.Flag(book, wall.things[0].card);
        wall.things = wall.things.Where(t => t.option != ascChosen).ToArray();
        var fallbackPlaces = Finale.Stage(book, sampleAscension, finales);
        var fallbackPlace = fallbackPlaces.First(p => p.place == wall.place);
        Require(!fallbackPlace.remembered && fallbackPlace.card == "" && fallbackPlace.option == -1 &&
                fallbackPlace.thing == wall.fallback, "stage fallback did not show when nothing matched");
        Require(Finale.Matches(book, sampleAscension, fallbackPlace), "stage fallback failed Finale.Matches");
        wall.things = originalThings;

        Console.WriteLine($"PASS finale stages: {pages * 3} stage placements across {pages} pages ({stageRemembered} remembered from saved choices, 0 fallbacks on full saves); " +
                          $"{stageMismatchTests} tampered placements rejected by Finale.Matches; no-match fallback test passed");
        Console.WriteLine($"PASS finales: {campaigns} complete campaigns ({seen[Ending.Ascension]} Ascension, {seen[Ending.Consolidation]} Consolidation, " +
                          $"{seen[Ending.Betrayal]} Betrayal, {seen[Ending.Collapse]} Collapse) plus {oldPages} legacy/earlier-rule campaigns; " +
                          $"{pages} pages deterministic, memories matched saved choices ({memoryCount} memories, max {maxMemory} chars), lengths fit, exact figures match");
    }
}
