using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

// D58 Part 2: the city remembers saved choices without changing a single saved field.
static class AftermathChecks
{
    const string Resource = "Assets/DepartmentOfOrder/Content/Resources/Aftermath.json";
    const string TypeFolder = "Assets/DepartmentOfOrder/UI/Resources/Type/";
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    static int tampered, oldViews;

    static void Require(bool ok, string why)
    {
        if (!ok) throw new Exception("Aftermath check failed: " + why);
    }

    static HashSet<int> ReadGlyphs(string path)
    {
        var b = File.ReadAllBytes(path);
        int U16(int at) => b[at] << 8 | b[at + 1];
        int U32(int at) => U16(at) << 16 | U16(at + 2);
        int map = -1;
        for (int i = 0; i < U16(4); i++)
            if (Encoding.ASCII.GetString(b, 12 + i * 16, 4) == "cmap") map = U32(12 + i * 16 + 8);
        if (map < 0) throw new Exception("No character map in " + path);
        var set = new HashSet<int>();
        for (int i = 0; i < U16(map + 2); i++)
        {
            int at = map + U32(map + 4 + i * 8 + 4);
            if (U16(at) != 4) continue;
            int n = U16(at + 6) / 2;
            for (int k = 0; k < n; k++)
                for (int c = U16(at + 16 + n * 2 + k * 2); c <= U16(at + 14 + k * 2) && c < 0xffff; c++) set.Add(c);
        }
        return set;
    }

    static int CardDay(Book book, string card)
    {
        int i = Array.FindIndex(book.cards, c => c.id == card);
        if (i < 0) throw new Exception("Missing card " + card);
        return book.cards[i].Day;
    }

    static int WardAt(Book book, int day) => book.At(day > book.DayCount ? book.DayCount : day).area;

    static string Fingerprint(Shift s) => string.Join("|",
        s.Seed, s.Legacy, s.Earlier, s.Biscuits, s.Day, s.Position, s.Tape, s.Credits,
        s.Stability, s.Loyalty, s.Services, s.Tension, s.Trust, s.Ceremony, s.Works, s.Ledger,
        s.Grade, s.Signed, s.Found, s.Commend, s.Outcome, s.Street);

    static List<AftermathPlace[]> Expected(Book book, Shift state, AftermathBook copy, int day)
    {
        var expected = new List<AftermathPlace[]>();
        foreach (var rule in copy.consequences)
        {
            int ci = Array.FindIndex(book.cards, c => c.id == rule.card);
            if (ci < 0 || ci >= state.Position) continue;
            if (state.Tape[ci] - '0' != rule.option) continue;
            int cardDay = book.cards[ci].Day;
            if (day <= cardDay) continue;
            int elapsed = day - cardDay;
            int stage = 1;
            for (int i = 1; i < rule.stages.Length; i++)
                if (elapsed >= rule.stages[i].after) stage = i + 1;
            expected.Add(new[]
            {
                new AftermathPlace
                {
                    id = rule.id, card = rule.card, option = rule.option, wardName = Aftermath.WardName(rule.ward),
                    spot = rule.spot, label = rule.label, look = rule.stages[stage - 1].look,
                    stage = stage, cardDay = cardDay, firstDay = cardDay + 1, day = day, daysSinceChoice = elapsed,
                    x = rule.x, y = rule.y, z = rule.z, yaw = rule.yaw
                }
            });
        }
        return expected;
    }

    static void MustReject(Book book, string raw, string name, Action<AftermathBook> change, Func<char, bool> glyph)
    {
        var c = JsonSerializer.Deserialize<AftermathBook>(raw, Json);
        change(c);
        bool rejected = false;
        try { c.Validate(book, glyph); }
        catch (FormatException) { rejected = true; }
        Require(rejected, "tampered copy was accepted: " + name);
        tampered++;
    }

    static void CheckPlaces(Book book, Shift state, AftermathBook copy, int day, AftermathPlace[] places,
        int[] pairSeen, bool countPairs, ref int lenses, ref int activeCount)
    {
        var expected = Expected(book, state, copy, day);
        Require(expected.Count == places.Length, $"day {day}: expected {expected.Count} visible, found {places.Length}");
        var spots = new HashSet<string>(StringComparer.Ordinal);
        var byId = new Dictionary<string, AftermathPlace>(StringComparer.Ordinal);
        for (int i = 0; i < places.Length; i++)
        {
            var p = places[i];
            var e = expected[i][0];
            Require(p.id == e.id && p.card == e.card && p.option == e.option && p.wardName == e.wardName,
                $"day {day}: wrong rule identity for {p.id}");
            Require(p.spot == e.spot && p.label == e.label && p.look == e.look, $"day {day}: wrong copy for {p.id}");
            Require(p.stage == e.stage && p.cardDay == e.cardDay && p.firstDay == e.firstDay &&
                    p.day == day && p.daysSinceChoice == e.daysSinceChoice, $"day {day}: wrong stage for {p.id}");
            Require(p.x == e.x && p.y == e.y && p.z == e.z && p.yaw == e.yaw, $"day {day}: wrong pose for {p.id}");
            Require(!string.IsNullOrWhiteSpace(p.spot) && !string.IsNullOrWhiteSpace(p.label) &&
                    !string.IsNullOrWhiteSpace(p.look), $"day {day}: blank text for {p.id}");
            Require(p.label.Length <= copy.limits.label && p.label.Split(default(char[]), StringSplitOptions.RemoveEmptyEntries).Length <= copy.limits.labelWords,
                $"day {day}: label too long for {p.id}");
            Require(p.look.Length <= copy.limits.stageLook && p.spot.Length <= copy.limits.spot,
                $"day {day}: text too long for {p.id}");
            Require(p.cardDay < day && p.firstDay == p.cardDay + 1, $"day {day}: {p.id} appeared early or late");
            Require(spots.Add(p.wardName + "/" + p.spot), $"day {day}: two consequences share spot {p.wardName}/{p.spot}");
            byId[p.id] = p;
            lenses = Math.Min(lenses, p.label.Length);
        }

        foreach (var pair in copy.pairs)
        {
            bool both = byId.ContainsKey(pair.a) && byId.ContainsKey(pair.b);
            foreach (var id in new[] { pair.a, pair.b })
                if (byId.TryGetValue(id, out var p))
                {
                    Require(p.reacting == both, $"day {day}: {id} reaction flag wrong for pair {pair.id}");
                    Require(p.reaction == (both ? pair.id : "") && p.reactionLook == (both ? pair.look : ""),
                        $"day {day}: {id} reaction text wrong for pair {pair.id}");
                }
            if (both && countPairs && pairSeen != null)
            {
                int pi = Array.IndexOf(copy.pairs, pair);
                if (pi >= 0) pairSeen[pi] = 1;
            }
        }
        activeCount = places.Length;
    }

    static Shift Complete(Book book, Random rng, Shift start, List<(int day, string tape)> snapshots = null)
    {
        var s = start;
        for (int d = 1; d <= book.DayCount; d++)
        {
            int filed = 0;
            while (!s.Signed)
            {
                var c = book.cards[s.Position];
                var legal = new List<int>();
                for (int i = 0; i < c.options.Length; i++)
                    if (Office.File(book, s, new FileDecision(c.id, i)).Accepted) legal.Add(i);
                Require(legal.Count > 0, $"no legal option on {c.id}");
                var r = Office.File(book, s, new FileDecision(c.id, legal[rng.Next(legal.Count)]));
                Require(r.Accepted, "legal filing refused");
                s = r.State;
                filed++;
                if (snapshots != null && filed == 2) snapshots.Add((s.Day, s.Tape));
            }
            if (snapshots != null) snapshots.Add((s.Day, s.Tape));
            if (d < book.DayCount)
            {
                var adv = Office.Advance(book, s, new StartShift(d + 1));
                Require(adv.Accepted, "advance refused after day " + d);
                s = adv.State;
            }
        }
        return s;
    }

    public static void Run(Book book)
    {
        var raw = File.ReadAllText(Resource);
        var copy = JsonSerializer.Deserialize<AftermathBook>(raw, Json);
        var regular = ReadGlyphs(TypeFolder + "IBMPlexMono-Regular.ttf");
        var bold = ReadGlyphs(TypeFolder + "IBMPlexMono-Bold.ttf");
        bool HasGlyph(char c) => regular.Contains(c) && bold.Contains(c);
        copy.Validate(book, HasGlyph);

        Require(copy.consequences.Length == 15, "the fifteen recommended consequences must be the checked set");
        int worsening = copy.consequences.Count(r => r.stages.Length > 1);
        Require(worsening >= 4, "at least four consequences must worsen over several days");
        Require(copy.pairs.Length >= 3, "at least three reacting pairs are required");

        // Coverage: all ten source days, all three wards, and a new arrival in the ward visited each morning 2..11.
        for (int d = 1; d <= book.DayCount; d++)
            Require(copy.consequences.Any(r => CardDay(book, r.card) == d), "no consequence from day " + d);
        foreach (int ward in new[] { 1, 5, 6 })
            Require(copy.consequences.Any(r => r.ward == ward), "no consequence in ward " + ward);
        for (int d = 2; d <= book.DayCount + 1; d++)
        {
            int ward = WardAt(book, d);
            Require(copy.consequences.Any(r => CardDay(book, r.card) == d - 1 && r.ward == ward),
                $"no consequence arrives on the morning of day {d} in ward {ward}");
        }

        // Tampered copies must all be refused.
        MustReject(book, raw, "unknown card", c => c.consequences[0].card = "not.a.card", HasGlyph);
        MustReject(book, raw, "unknown option", c => c.consequences[0].option = 9, HasGlyph);
        MustReject(book, raw, "label too long", c => c.consequences[0].label = new string('X', c.limits.label + 1), HasGlyph);
        MustReject(book, raw, "too many label words", c => c.consequences[0].label = "ONE TWO THREE FOUR FIVE SIX SEVEN EIGHT NINE", HasGlyph);
        MustReject(book, raw, "look too long", c => c.consequences[0].stages[0].look = new string('x', c.limits.stageLook + 1), HasGlyph);
        MustReject(book, raw, "font lacks character", c => c.consequences[0].label = "BAD \u25B2", HasGlyph);
        MustReject(book, raw, "misspelled spot text", c => c.consequences[0].spot = "spot\u25B2", HasGlyph);
        MustReject(book, raw, "same spot twice", c =>
        {
            c.consequences[1].ward = c.consequences[0].ward;
            c.consequences[1].spot = c.consequences[0].spot;
        }, HasGlyph);
        MustReject(book, raw, "late first stage", c => c.consequences[0].stages[0].after = 2, HasGlyph);
        MustReject(book, raw, "stages not rising", c => c.consequences[0].stages[1].after = c.consequences[0].stages[0].after, HasGlyph);
        MustReject(book, raw, "missing day", c =>
        {
            c.consequences = c.consequences.Where(r => r.id != "sealed").ToArray();
            c.pairs = c.pairs.Where(p => p.a != "sealed" && p.b != "sealed").ToArray();
        }, HasGlyph);
        MustReject(book, raw, "missing ward", c =>
        {
            c.consequences = c.consequences.Where(r => r.ward != 1).ToArray();
            var left = new HashSet<string>(c.consequences.Select(r => r.id));
            c.pairs = c.pairs.Where(p => left.Contains(p.a) && left.Contains(p.b)).ToArray();
        }, HasGlyph);
        MustReject(book, raw, "unknown pair end", c => c.pairs[0].b = "missing", HasGlyph);
        Console.WriteLine($"PASS aftermath copy: {copy.consequences.Length} consequences, {worsening} worsening, " +
                          $"{copy.pairs.Length} reacting pairs, all 10 days and 3 wards; {tampered} tampered copies rejected");

        // Complete campaigns, every day from the empty first morning to the morning after the last shift.
        const int campaigns = 512;
        var rng = new Random(5851);
        var pairSeen = new int[copy.pairs.Length];
        long seenTotal = 0, seenFinal = 0, seenDay10 = 0;
        int minFinal = int.MaxValue, maxFinal = 0, minLabel = int.MaxValue, checks = 0;
        var seenByDay = new int[book.DayCount + 2];
        var firstByDay = new int[book.DayCount + 2];
        for (int n = 0; n < campaigns; n++)
        {
            var done = Complete(book, rng, new Shift(391 + n * 1049));
            string before = Fingerprint(done);
            var byDay = new AftermathPlace[book.DayCount + 2][];
            for (int day = 1; day <= book.DayCount + 1; day++)
            {
                byDay[day] = Aftermath.View(book, done, copy, day);
                CheckPlaces(book, done, copy, day, byDay[day], pairSeen, true, ref minLabel, ref checks);
                seenByDay[day] += byDay[day].Length;
                foreach (var p in byDay[day])
                    if (p.firstDay == day) firstByDay[day]++;
            }
            foreach (var rule in copy.consequences)
            {
                int ci = Array.FindIndex(book.cards, c => c.id == rule.card);
                bool chosen = ci < done.Position && done.Tape[ci] - '0' == rule.option;
                int cardDay = book.cards[ci].Day;
                for (int day = 1; day <= book.DayCount + 1; day++)
                {
                    var p = byDay[day].FirstOrDefault(x => x.id == rule.id);
                    bool should = chosen && day >= cardDay + 1;
                    Require((p != null) == should,
                        $"campaign {n} day {day}: {rule.id} appears without its choice, late, or disappears");
                    if (p != null)
                    {
                        int elapsed = day - cardDay;
                        int stage = 1;
                        for (int i = 1; i < rule.stages.Length; i++)
                            if (elapsed >= rule.stages[i].after) stage = i + 1;
                        Require(p.stage == stage && p.look == rule.stages[stage - 1].look,
                            $"campaign {n} day {day}: {rule.id} stage/look mismatch");
                        Require(Aftermath.InWard(book, done, copy, day, rule.ward).Any(x => x.id == rule.id),
                            $"campaign {n} day {day}: {rule.id} missing from its ward view");
                    }
                }
            }
            Require(Fingerprint(done) == before, "Aftermath.View changed a saved shift");
            seenFinal += byDay[book.DayCount + 1].Length;
            seenDay10 += byDay[book.DayCount].Length;
            minFinal = Math.Min(minFinal, byDay[book.DayCount + 1].Length);
            maxFinal = Math.Max(maxFinal, byDay[book.DayCount + 1].Length);
            for (int day = 1; day <= book.DayCount + 1; day++) seenTotal += byDay[day].Length;
            checks++;
        }

        // Legacy, earlier-rule and shorter old saves: a prefix of the tape shows only what had been chosen by then.
        const int oldCampaigns = 48;
        for (int k = 0; k < oldCampaigns; k++)
        {
            bool legacy = k % 3 == 0;
            bool biscuits = k % 3 != 1 || legacy;
            bool earlier = k % 3 == 2 || legacy;
            int seed = 9101 + k * 173;
            var snaps = new List<(int day, string tape)>();
            Complete(book, rng, new Shift(seed, legacy, biscuits, earlier), snaps);
            var picks = new[] { 0, snaps.Count / 3, (2 * snaps.Count) / 3, snaps.Count - 1 }
                .Distinct().Select(i => snaps[i]).ToArray();
            foreach (var snap in picks)
            {
                var old = Office.Replay(book, seed, snap.tape, legacy, "", biscuits, earlier);
                Require(old.Tape == snap.tape, "old save replay changed the tape");
                string before = Fingerprint(old);
                foreach (int day in new[] { snap.day, Math.Min(book.DayCount + 1, snap.day + 1), book.DayCount + 1 }.Distinct())
                {
                    var places = Aftermath.View(book, old, copy, day);
                    int dummy = 0, count = 0;
                    CheckPlaces(book, old, copy, day, places, null, false, ref dummy, ref count);
                    foreach (var rule in copy.consequences)
                    {
                        int ci = Array.FindIndex(book.cards, c => c.id == rule.card);
                        bool chosen = ci < old.Position && old.Tape[ci] - '0' == rule.option;
                        bool shown = places.Any(p => p.id == rule.id);
                        Require(shown == (chosen && book.cards[ci].Day < day),
                            $"old save day {day}: wrong visibility for {rule.id}");
                    }
                    Require(Fingerprint(old) == before, "Aftermath.View changed an old save");
                    oldViews++;
                }
            }
        }

        int pairsSeen = pairSeen.Sum();
        Require(pairsSeen >= 3, "fewer than three reacting pairs were observed");
        string avgFinal = ((double)seenFinal / campaigns).ToString("0.0", CultureInfo.InvariantCulture);
        string avgDay10 = ((double)seenDay10 / campaigns).ToString("0.0", CultureInfo.InvariantCulture);
        Console.WriteLine($"PASS aftermath city: {campaigns} complete campaigns plus {oldCampaigns} legacy/earlier " +
                          $"campaigns ({oldViews} old-save views); typical campaign shows {avgFinal} of {copy.consequences.Length} " +
                          $"by final dawn (range {minFinal}-{maxFinal}; {avgDay10} on day 10); " +
                          $"{pairsSeen} reacting pairs seen; no unearned, late, vanished or duplicate placement");
    }
}
