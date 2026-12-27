using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

// D58 Part 2: the city remembers saved choices, and its large changes are impossible to miss.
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

    static int CardIndex(Book book, string card) => Array.FindIndex(book.cards, c => c.id == card);
    static int WardAt(Book book, int day) => book.At(day > book.DayCount ? book.DayCount : day).area;
    static int FirstDay(Book book, AftermathRule rule)
    {
        int d = book.cards[CardIndex(book, rule.card)].Day;
        return d == book.DayCount ? d : d + 1;
    }
    static bool IsVariant(AftermathRule rule) => rule.variants != null && rule.variants.Length > 0;
    static int WordCount(string text) => text.Split(default(char[]), StringSplitOptions.RemoveEmptyEntries).Length;

    static string Fingerprint(Shift s) => string.Join("|",
        s.Seed, s.Legacy, s.Earlier, s.Biscuits, s.Day, s.Position, s.Tape, s.Credits,
        s.Stability, s.Loyalty, s.Services, s.Tension, s.Trust, s.Ceremony, s.Works, s.Ledger,
        s.Grade, s.Signed, s.Found, s.Commend, s.Outcome, s.Street);

    static List<AftermathPlace> Expected(Book book, Shift state, AftermathBook copy, int day)
    {
        var expected = new List<AftermathPlace>();
        foreach (var rule in copy.consequences)
        {
            int ci = CardIndex(book, rule.card);
            if (ci < 0 || ci >= state.Position) continue;
            int chosen = state.Tape[ci] - '0';
            int firstDay = FirstDay(book, rule);
            if (day < firstDay) continue;
            if (IsVariant(rule))
            {
                var v = rule.variants.FirstOrDefault(x => x.option == chosen);
                if (v == null) continue;
                expected.Add(new AftermathPlace
                {
                    id = rule.id, card = rule.card, option = chosen, ward = rule.ward, wardName = Aftermath.WardName(rule.ward),
                    spot = rule.spot, label = AftermathBook.Format(v.label, state), look = AftermathBook.Format(v.look, state),
                    suffers = rule.suffers, effect = rule.effect, loss = rule.loss,
                    stage = 1, cardDay = book.cards[ci].Day, firstDay = firstDay, day = day,
                    daysSinceChoice = day - book.cards[ci].Day, daysShowing = day - firstDay + 1,
                    x = rule.x, y = rule.y, z = rule.z, yaw = rule.yaw, height = rule.height, crowd = rule.crowd
                });
            }
            else
            {
                if (chosen != rule.option) continue;
                int showing = day - firstDay + 1;
                int stage = 1;
                for (int i = 1; i < rule.stages.Length; i++)
                    if (showing >= rule.stages[i].after) stage = i + 1;
                expected.Add(new AftermathPlace
                {
                    id = rule.id, card = rule.card, option = chosen, ward = rule.ward, wardName = Aftermath.WardName(rule.ward),
                    spot = rule.spot, label = AftermathBook.Format(rule.label, state),
                    look = AftermathBook.Format(rule.stages[stage - 1].look, state),
                    suffers = rule.suffers, effect = rule.effect, loss = rule.loss,
                    stage = stage, cardDay = book.cards[ci].Day, firstDay = firstDay, day = day,
                    daysSinceChoice = day - book.cards[ci].Day, daysShowing = showing,
                    x = rule.x, y = rule.y, z = rule.z, yaw = rule.yaw, height = rule.height, crowd = rule.crowd
                });
            }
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

    static AftermathRule Rule(AftermathBook c, string id) => c.consequences.First(r => r.id == id);

    static void CheckPlaces(Book book, Shift state, AftermathBook copy, int day, AftermathPlace[] places,
        int[] pairSeen, bool countPairs, HashSet<string> stageSeen, HashSet<string> variantSeen, HashSet<string> ranks)
    {
        var expected = Expected(book, state, copy, day);
        Require(expected.Count == places.Length, $"day {day}: expected {expected.Count} visible, found {places.Length}");
        var spots = new HashSet<string>(StringComparer.Ordinal);
        var byId = new Dictionary<string, AftermathPlace>(StringComparer.Ordinal);
        for (int i = 0; i < places.Length; i++)
        {
            var p = places[i];
            var e = expected[i];
            Require(p.id == e.id && p.card == e.card && p.option == e.option && p.ward == e.ward && p.wardName == e.wardName,
                $"day {day}: wrong rule identity for {p.id}");
            Require(p.spot == e.spot && p.label == e.label && p.look == e.look && p.suffers == e.suffers &&
                    p.effect == e.effect && p.loss == e.loss && p.height == e.height && p.crowd == e.crowd,
                $"day {day}: wrong copy or picture size for {p.id}");
            Require(p.stage == e.stage && p.cardDay == e.cardDay && p.firstDay == e.firstDay &&
                    p.day == day && p.daysSinceChoice == e.daysSinceChoice && p.daysShowing == e.daysShowing,
                $"day {day}: wrong day or stage for {p.id}");
            Require(p.x == e.x && p.y == e.y && p.z == e.z && p.yaw == e.yaw, $"day {day}: wrong pose for {p.id}");
            Require(!string.IsNullOrWhiteSpace(p.spot) && !string.IsNullOrWhiteSpace(p.label) &&
                    !string.IsNullOrWhiteSpace(p.look) && !string.IsNullOrWhiteSpace(p.suffers),
                $"day {day}: blank text for {p.id}");
            Require(p.label.Length <= copy.limits.label && WordCount(p.label) <= copy.limits.labelWords,
                $"day {day}: label too long or too many words for {p.id}: {p.label}");
            Require(p.look.Length <= copy.limits.stageLook && p.spot.Length <= copy.limits.spot &&
                    p.suffers.Length <= copy.limits.text, $"day {day}: text too long for {p.id}");
            Require(p.height >= 0.5f && p.height <= 10f && p.crowd >= 0 && p.crowd <= 12, $"day {day}: bad height/crowd for {p.id}");
            bool evening = p.cardDay == book.DayCount && day == book.DayCount;
            Require((p.cardDay < day || evening) && p.firstDay == (p.cardDay == book.DayCount ? p.cardDay : p.cardDay + 1),
                $"day {day}: {p.id} appeared early or late");
            Require(spots.Add(p.wardName + "/" + p.spot), $"day {day}: two consequences share spot {p.wardName}/{p.spot}");
            byId[p.id] = p;
            stageSeen?.Add(p.id + "#" + p.stage);
            if (IsVariant(copy.consequences.First(r => r.id == p.id))) variantSeen?.Add(p.id + "#" + p.option);
            if (p.id == "title")
            {
                Require(p.label == state.Rank.ToUpperInvariant(), $"title label is {p.label}, expected saved rank {state.Rank.ToUpperInvariant()}");
                Require(p.label.Length <= copy.limits.rankLabel, $"title rank does not fit: {p.label.Length} > {copy.limits.rankLabel}");
                ranks?.Add(p.label);
            }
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

        Require(copy.consequences.Length == 15, "the fifteen reworked consequences must be the checked set");
        int effectCount = copy.consequences.Count(r => r.effect != "");
        int lossCount = copy.consequences.Count(r => r.loss != "");
        int tallCount = copy.consequences.Count(r => r.height >= 1.8f);
        int variantCount = copy.consequences.Count(IsVariant);
        int missing = copy.consequences.Count(r => r.loss == "missing");
        int moved = copy.consequences.Count(r => r.loss == "moved");
        int shut = copy.consequences.Count(r => r.loss == "shut");
        int queues = copy.consequences.Count(r => r.effect == "queue");
        int detours = copy.consequences.Count(r => r.effect == "detour");
        int standing = copy.consequences.Count(r => r.effect == "standing");
        Require(effectCount >= 4 && queues > 0 && detours > 0 && standing > 0,
            "need at least four behaviour changes including a queue, a detour and somebody standing");
        Require(lossCount >= 3 && missing > 0 && moved > 0 && shut > 0,
            "need at least three useful things missing, moved or shut, of all three kinds");
        Require(tallCount >= 3, "need at least three consequences as tall as a person");
        Require(variantCount >= 4, "need enough card-wide variants to keep the typical count");

        // Rank names used by Shift.Rank, including the longest, must fit the title plate.
        foreach (string rank in new[] { "CLERK", "COMMISSIONER", "DIRECTOR" })
            Require(rank.Length <= copy.limits.rankLabel, rank + " does not fit the title plate");
        Require(AftermathBook.LongestRank == "COMMISSIONER" && AftermathBook.LongestRank.Length == 12,
            "the longest rank should be COMMISSIONER (12 characters)");
        var titleRule = copy.consequences.First(r => r.id == "title");
        Require(titleRule.label.Contains("{rank}"), "title must print the saved rank");

        // Coverage: all ten source days, all three wards, every morning 2..10, and a day-10 rule visible that evening.
        for (int d = 1; d <= book.DayCount; d++)
            Require(copy.consequences.Any(r => book.cards[CardIndex(book, r.card)].Day == d), "no consequence from day " + d);
        foreach (int ward in new[] { 1, 5, 6 })
            Require(copy.consequences.Any(r => r.ward == ward), "no consequence in ward " + ward);
        for (int d = 2; d <= book.DayCount; d++)
            Require(copy.consequences.Any(r => FirstDay(book, r) == d && r.ward == WardAt(book, d)),
                $"no consequence first appears in the ward visited on day {d}");
        Require(copy.consequences.Any(r => book.cards[CardIndex(book, r.card)].Day == book.DayCount &&
                                           FirstDay(book, r) == book.DayCount),
            "no day-10 choice appears on the same evening");

        // A day 11 or later view is not a walkable city day.
        bool lateThrew = false;
        try { Aftermath.View(book, new Shift(391), copy, book.DayCount + 1); }
        catch (ArgumentOutOfRangeException) { lateThrew = true; }
        Require(lateThrew, "day 11 must not be a visible walk day");

        // Tampered copies must all be refused.
        MustReject(book, raw, "unknown card", c => Rule(c, "bath").card = "not.a.card", HasGlyph);
        MustReject(book, raw, "unknown option", c => Rule(c, "bath").option = 9, HasGlyph);
        MustReject(book, raw, "label too long", c => Rule(c, "bath").label = new string('X', c.limits.label + 1), HasGlyph);
        MustReject(book, raw, "too many label words", c => Rule(c, "bath").label = "ONE TWO THREE FOUR FIVE SIX SEVEN EIGHT NINE", HasGlyph);
        MustReject(book, raw, "look too long", c => Rule(c, "bath").stages[0].look = new string('x', c.limits.stageLook + 1), HasGlyph);
        MustReject(book, raw, "font lacks character", c => Rule(c, "bath").label = "BAD \u25B2", HasGlyph);
        MustReject(book, raw, "font lacks spot character", c => Rule(c, "bath").spot = "spot \u25B2", HasGlyph);
        MustReject(book, raw, "same spot twice", c =>
        {
            var a = Rule(c, "bath"); var b = Rule(c, "carbon");
            b.ward = a.ward; b.spot = a.spot;
        }, HasGlyph);
        MustReject(book, raw, "late first stage", c => Rule(c, "bath").stages[0].after = 2, HasGlyph);
        MustReject(book, raw, "stages not rising", c => Rule(c, "bath").stages[1].after = 1, HasGlyph);
        MustReject(book, raw, "stage nobody can see", c =>
        {
            var r = Rule(c, "bath");
            r.stages[1].after = 2;
            r.stages[2].after = 3;
        }, HasGlyph);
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
        MustReject(book, raw, "variant misses an option", c =>
        {
            var r = Rule(c, "carbon");
            r.variants = new[] { r.variants[0] };
        }, HasGlyph);
        MustReject(book, raw, "too many extra people in a ward", c => Rule(c, "hollow").crowd = 2, HasGlyph);
        MustReject(book, raw, "rank plate too long", c => Rule(c, "title").label = "{rank} EXTRA", HasGlyph);
        Console.WriteLine($"PASS aftermath copy: {copy.consequences.Length} consequences " +
                          $"({effectCount} change what people do: {queues} queues, {detours} detours, {standing} standing; " +
                          $"{lossCount} losses: {missing} missing, {moved} moved, {shut} shut; {tallCount} are 1.8 m or taller); " +
                          $"{variantCount} card-wide variants, {copy.pairs.Length} reacting pairs, max 12 extra people per ward; " +
                          $"{tampered} tampered copies rejected");

        // Complete campaigns, every walkable day.
        const int campaigns = 512;
        var rng = new Random(5851);
        var pairSeen = new int[copy.pairs.Length];
        var stageSeen = new HashSet<string>(StringComparer.Ordinal);
        var variantSeen = new HashSet<string>(StringComparer.Ordinal);
        var ranksSeen = new HashSet<string>(StringComparer.Ordinal);
        long seenFinal = 0;
        int minFinal = int.MaxValue, maxFinal = 0;
        for (int n = 0; n < campaigns; n++)
        {
            var done = Complete(book, rng, new Shift(391 + n * 1049));
            string before = Fingerprint(done);
            var byDay = new AftermathPlace[book.DayCount + 1][];
            for (int day = 1; day <= book.DayCount; day++)
            {
                byDay[day] = Aftermath.View(book, done, copy, day);
                CheckPlaces(book, done, copy, day, byDay[day], pairSeen, true, stageSeen, variantSeen, ranksSeen);
            }
            foreach (var rule in copy.consequences)
            {
                int ci = CardIndex(book, rule.card);
                bool chosen = ci < done.Position && done.Tape[ci] - '0' == rule.option;
                int firstDay = FirstDay(book, rule);
                int cardDay = book.cards[ci].Day;
                for (int day = 1; day <= book.DayCount; day++)
                {
                    var p = byDay[day].FirstOrDefault(x => x.id == rule.id);
                    bool should;
                    if (IsVariant(rule)) should = day >= firstDay;
                    else should = chosen && day >= firstDay;
                    if (IsVariant(rule))
                    {
                        int pick = done.Tape[ci] - '0';
                        should = day >= firstDay && rule.variants.Any(v => v.option == pick);
                    }
                    Require((p != null) == should,
                        $"campaign {n} day {day}: {rule.id} appears without its choice, late, or disappears");
                    if (p != null)
                    {
                        if (IsVariant(rule))
                            Require(p.stage == 1 && p.option == done.Tape[ci] - '0',
                                $"campaign {n} day {day}: {rule.id} variant mismatch");
                        else
                        {
                            int showing = day - firstDay + 1;
                            int stage = 1;
                            for (int i = 1; i < rule.stages.Length; i++)
                                if (showing >= rule.stages[i].after) stage = i + 1;
                            Require(p.stage == stage && p.look == AftermathBook.Format(rule.stages[stage - 1].look, done),
                                $"campaign {n} day {day}: {rule.id} stage/look mismatch");
                        }
                        Require(Aftermath.InWard(book, done, copy, day, rule.ward).Any(x => x.id == rule.id),
                            $"campaign {n} day {day}: {rule.id} missing from its ward view");
                    }
                    if (cardDay == book.DayCount && day == book.DayCount)
                    {
                        bool chosenDay10 = ci < done.Position && (IsVariant(rule) || done.Tape[ci] - '0' == rule.option) &&
                            (IsVariant(rule) || done.Tape[ci] - '0' == rule.option);
                        if (IsVariant(rule)) chosenDay10 = true;
                        Require((p != null) == chosenDay10,
                            $"campaign {n}: day-10 {rule.id} must appear on that same evening");
                    }
                }
            }
            Require(Fingerprint(done) == before, "Aftermath.View changed a saved shift");
            seenFinal += byDay[book.DayCount].Length;
            minFinal = Math.Min(minFinal, byDay[book.DayCount].Length);
            maxFinal = Math.Max(maxFinal, byDay[book.DayCount].Length);
        }

        // Every authored stage and every variant of every card-wide rule must actually be seen by some campaign.
        foreach (var rule in copy.consequences)
        {
            if (IsVariant(rule))
            {
                for (int o = 0; o < book.cards[CardIndex(book, rule.card)].options.Length; o++)
                    Require(variantSeen.Contains(rule.id + "#" + o), $"variant never seen: {rule.id} option {o}");
                Require(stageSeen.Contains(rule.id + "#1"), $"variant stage never seen: {rule.id}");
            }
            else
            {
                for (int s = 1; s <= rule.stages.Length; s++)
                    Require(stageSeen.Contains(rule.id + "#" + s), $"stage never seen by any campaign: {rule.id} stage {s}");
            }
        }

        Require(minFinal >= 4, $"a campaign showed fewer than four consequences: {minFinal}");
        double avgFinal = (double)seenFinal / campaigns;
        Require(avgFinal >= 9.0, $"typical campaign shows only {avgFinal:0.0} consequences; need 9");
        Require(ranksSeen.Count == 3, "title rank was not exercised for all three ranks: " + string.Join(",", ranksSeen.OrderBy(x => x)));
        Require(ranksSeen.All(r => r.Length <= copy.limits.rankLabel), "a rendered title rank exceeds the plate");
        int pairsSeen = pairSeen.Sum();
        Require(pairsSeen >= 3, "fewer than three reacting pairs were observed");

        // Legacy, earlier-rule and shorter old saves: a prefix only shows what had been filed by that day.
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
                foreach (int day in new[] { Math.Min(book.DayCount, snap.day), Math.Min(book.DayCount, snap.day + 1), book.DayCount }.Distinct())
                {
                    var places = Aftermath.View(book, old, copy, day);
                    CheckPlaces(book, old, copy, day, places, null, false, null, null, null);
                    foreach (var rule in copy.consequences)
                    {
                        int ci = CardIndex(book, rule.card);
                        int firstDay = FirstDay(book, rule);
                        bool chosen = ci < old.Position && (IsVariant(rule) || old.Tape[ci] - '0' == rule.option);
                        bool given = ci < old.Position;
                        bool shown = places.Any(p => p.id == rule.id);
                        bool should = given && day >= firstDay && (IsVariant(rule) || old.Tape[ci] - '0' == rule.option);
                        if (IsVariant(rule))
                            should = given && day >= firstDay && rule.variants.Any(v => v.option == old.Tape[ci] - '0');
                        Require(shown == should, $"old save day {day}: wrong visibility for {rule.id}");
                    }
                    Require(Fingerprint(old) == before, "Aftermath.View changed an old save");
                    oldViews++;
                }
            }
        }

        string avg = avgFinal.ToString("0.0", CultureInfo.InvariantCulture);
        Console.WriteLine($"PASS aftermath city: {campaigns} complete campaigns plus {oldCampaigns} legacy/earlier campaigns " +
                          $"({oldViews} old-save views); typical campaign shows {avg} of 15 by day 10 (range {minFinal}-{maxFinal}); " +
                          $"all stages and variants seen, {pairsSeen} reacting pairs seen; day-10 choices show the same evening; " +
                          $"title ranks CLERK/COMMISSIONER/DIRECTOR fit (longest 12); no unearned, late, vanished or duplicate placement");
    }
}
