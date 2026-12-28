using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// D78. Overheard remarks: content, tiered fitting, no repeats, quiet gaps, silence, captions.
static class OverheardChecks
{
    const string Dir = "Assets/DepartmentOfOrder/Content/Resources/";
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    static int checks;
    static void Require(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException("OverheardChecks: " + why); }

    static string Norm(string s) => Regex.Replace((s ?? "").ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
    static string[] Shingles(string s, int n = 5)
    {
        var w = Norm(s).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var list = new List<string>();
        for (int i = 0; i + n <= w.Length; i++) list.Add(string.Join(" ", w, i, n));
        return list.ToArray();
    }
    static T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(Dir + file), Json)!;
    static OverheardBook Fresh() => Load<OverheardBook>("Overheard.json");
    static void Reject(Action act, string why)
    {
        checks++;
        try { act(); }
        catch (FormatException) { return; }
        throw new Exception("OverheardChecks: " + why + " was accepted");
    }

    sealed class Heard
    {
        public float Time;
        public int Day, Area, Position, Turn;
        public string Id, Speaker, Voice, Text, Caption;
        public Shift State;
    }

    static float LineSeconds(OverheardTurn line) => 1.1f + line.text.Length * 0.056f;

    // Tick through a walk, calling LineFinished when the simulated caption/voice would finish.
    static void Walk(Overheard picker, Book book, AftermathBook city, Shift state, int area, float seconds, float dt,
        List<Heard> log, Func<float, bool> blocked)
    {
        float time = 0, lineLeft = 0;
        while (time < seconds - 0.0001f)
        {
            float step = Math.Min(dt, seconds - time);
            bool allowed = blocked == null || !blocked(time);
            if (!allowed)
            {
                bool was = picker.Active || picker.RemarkId != "";
                picker.Tick(state, step, false, area);
                if (was) Require(!picker.Active && picker.Current == null && picker.Caption == "", "overheard spoke while not allowed");
                lineLeft = 0;
            }
            else
            {
                bool started = picker.Tick(state, step, true, area);
                if (started)
                {
                    if (log != null)
                        log.Add(new Heard
                        {
                            Time = time + step, Day = state.Day, Area = area, Position = state.Position,
                            Id = picker.RemarkId, Turn = picker.TurnIndex, Speaker = picker.Current.speaker,
                            Voice = picker.Current.voice, Text = picker.Current.text, Caption = picker.Caption, State = state
                        });
                    lineLeft = LineSeconds(picker.Current);
                }
                else if (picker.Active)
                {
                    lineLeft -= step;
                    if (lineLeft <= 0.0001f)
                    {
                        picker.LineFinished();
                        lineLeft = 0;
                    }
                }
            }
            time += step;
        }
        // Leaving the walk cancels a half-heard line or waiting exchange.
        picker.Tick(state, 0.01f, false, area);
    }

    static void CheckFits(Book book, AftermathBook city, OverheardBook oh, Heard h, string campaign)
    {
        var remark = oh.remarks.FirstOrDefault(r => r.id == h.Id);
        Require(remark != null, $"{campaign}: unknown remark selected {h.Id}");
        Require(remark.lines.Any(l => l.text == h.Text && l.speaker == h.Speaker && l.voice == h.Voice),
            $"{campaign}: {h.Id} selected a line not in the file");
        Require(h.Caption == h.Text, $"{campaign}: caption on did not show {h.Id}");
        Require(h.Day >= remark.fromDay && h.Day <= remark.toDay, $"{campaign}: {h.Id} on wrong day {h.Day}");
        string ward = OverheardBook.WardName(h.Area);
        if (!string.IsNullOrEmpty(remark.ward))
            Require(remark.ward == ward, $"{campaign}: {h.Id} in wrong ward {ward}");
        if (!string.IsNullOrEmpty(remark.rank))
            Require(remark.rank == h.State.Rank, $"{campaign}: {h.Id} at wrong rank {h.State.Rank}");
        if (!string.IsNullOrEmpty(remark.card))
        {
            Require(h.State.Flag(book, remark.card) == remark.option,
                $"{campaign}: {h.Id} mentions unchosen card {remark.card}={remark.option}");
            int ci = Array.FindIndex(book.cards, c => c.id == remark.card);
            Require(ci >= 0 && ci < h.State.Position, $"{campaign}: {h.Id} mentions a card not yet reached");
        }
        if (!string.IsNullOrEmpty(remark.aftermath))
        {
            var place = Aftermath.InWard(book, h.State, city, h.Day, h.Area).FirstOrDefault(p => p.id == remark.aftermath);
            Require(place != null, $"{campaign}: {h.Id} mentions city change {remark.aftermath} not present");
            if (remark.variant >= 0) Require(place.option == remark.variant, $"{campaign}: {h.Id} mentions wrong variant");
            if (remark.minStage > 0) Require(place.stage >= remark.minStage, $"{campaign}: {h.Id} mentions an early stage");
        }
    }

    static void CheckRepeatsTheCampaign(Book book, AftermathBook city, OverheardBook oh, IEnumerable<Heard> log, string campaign)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var h in log.Where(x => x.Turn == 0))
        {
            if (seen.Contains(h.Id))
            {
                var fit = oh.remarks.Where(r => OverheardBook.Fits(book, city, h.State, h.Area, r)).Select(r => r.id).ToList();
                var missing = fit.Where(id => !seen.Contains(id)).ToList();
                Require(missing.Count == 0, $"{campaign}: repeated {h.Id} while fit remarks unused: {string.Join(",", missing)}");
            }
            seen.Add(h.Id);
        }
    }

    static Shift RandomDay(Book book, Shift state, Random rng, int salt)
    {
        var s = state;
        while (!s.Signed)
        {
            var card = book.cards[s.Position];
            var legal = new List<Shift>();
            for (int i = 0; i < card.options.Length; i++)
            {
                var r = Office.File(book, s, new FileDecision(card.id, i));
                if (r.Accepted) legal.Add(r.State);
            }
            Require(legal.Count > 0, "a day had no legal choice");
            s = legal[rng.Next(legal.Count)];
        }
        return s;
    }

    static int Hash(int seed, int position, int salt) => unchecked((seed * 73856093) ^ (position * 19349663) ^ (salt * 83492791));

    public static void Run(Book book)
    {
        var city = Load<AftermathBook>("Aftermath.json");
        city.Validate(book);
        var oh = Fresh();
        oh.Validate(book, city);

        Require(oh.limit == 70, "caption limit must be 70");
        Require(oh.remarks.Length >= 120, "at least 120 remarks required");
        var allLines = oh.remarks.SelectMany(r => r.lines).ToList();
        Require(allLines.Count >= 120, "at least 120 spoken lines required");
        int maxLen = allLines.Max(l => l.text.Length), minLen = allLines.Min(l => l.text.Length);
        Require(maxLen <= 70, "a remark exceeded 70 characters");
        int singles = oh.remarks.Count(r => r.lines.Length == 1), exchanges = oh.remarks.Count(r => r.lines.Length == 2);
        int phasesG = oh.remarks.Count(r => r.phase == "grumble"), phasesA = oh.remarks.Count(r => r.phase == "adapt"), phasesH = oh.remarks.Count(r => r.phase == "habit");
        Require(phasesG > 0 && phasesA > 0 && phasesH > 0, "all three day arcs must be present");
        var cardIds = new HashSet<string>(oh.remarks.Where(r => !string.IsNullOrEmpty(r.card)).Select(r => r.card), StringComparer.Ordinal);
        int cardCount = oh.remarks.Count(r => !string.IsNullOrEmpty(r.card));
        int aftermathCount = oh.remarks.Count(r => !string.IsNullOrEmpty(r.aftermath));
        var aftermathIds = new HashSet<string>(oh.remarks.Where(r => !string.IsNullOrEmpty(r.aftermath)).Select(r => r.aftermath), StringComparer.Ordinal);
        Require(aftermathIds.Count == city.consequences.Length, "every city change must be overheard");
        int rankCount = oh.remarks.Count(r => !string.IsNullOrEmpty(r.rank));
        int wardCount = oh.remarks.Count(r => !string.IsNullOrEmpty(r.ward));
        int ordinary = oh.remarks.Count(r => string.IsNullOrEmpty(r.card) && string.IsNullOrEmpty(r.aftermath) && string.IsNullOrEmpty(r.rank) && string.IsNullOrEmpty(r.ward));
        int specific = oh.remarks.Count(r => !string.IsNullOrEmpty(r.card) || !string.IsNullOrEmpty(r.aftermath) || !string.IsNullOrEmpty(r.rank));
        Require(specific * 5 >= oh.remarks.Length * 3, "most remarks must answer a saved choice, city change or rank");
        var voiceUse = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var v in OverheardBook.Voices) voiceUse[v] = 0;
        foreach (var l in allLines) voiceUse[l.voice]++;
        Require(voiceUse.Values.Min() >= 4, "each of the nine voices must be used");

        // Length tamper and condition tamper checks.
        Reject(() => { var x = Fresh(); x.remarks[0].lines[0].text = new string('a', 71); x.Validate(book, city); }, "a 71-character line");
        Reject(() => { var x = Fresh(); x.remarks[1].id = x.remarks[0].id; x.Validate(book, city); }, "a duplicate remark id");
        Reject(() => { var x = Fresh(); x.remarks[0].lines[0].voice = "Unknown Voice"; x.Validate(book, city); }, "an unknown voice");
        Reject(() => { var x = Fresh(); x.remarks[0].lines[0].text = ""; x.Validate(book, city); }, "an empty line");
        Reject(() => { var x = Fresh(); x.remarks[0].aftermath = "not-a-change"; x.Validate(book, city); }, "an unknown city change");
        Reject(() => { var x = Fresh(); var r = x.remarks.First(z => z.lines.Length == 2); r.lines[1] = new OverheardTurn { speaker = r.lines[0].speaker, voice = r.lines[0].voice, text = "Another line." }; x.Validate(book, city); }, "an exchange with the same speaker and voice");

        // No line repeats any phrase from the whole script.
        var scriptFive = new HashSet<string>(StringComparer.Ordinal);
        var scriptFull = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in new[] { "Lines.json", "Phrases.json", "Docket.json", "Finales.json", "Grievances.json", "Tubes.json", "Speeches.json", "Aftermath.json", "Carbons.json", "Credits.json" })
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Dir + file));
            void WalkJson(JsonElement e)
            {
                if (e.ValueKind == JsonValueKind.Object) foreach (var p in e.EnumerateObject()) WalkJson(p.Value);
                else if (e.ValueKind == JsonValueKind.Array) foreach (var x in e.EnumerateArray()) WalkJson(x);
                else if (e.ValueKind == JsonValueKind.String)
                {
                    string text = e.GetString() ?? "";
                    string n = Norm(text);
                    if (n.Length > 0) scriptFull.Add(n);
                    foreach (var sh in Shingles(text)) scriptFive.Add(sh);
                }
            }
            WalkJson(doc.RootElement);
        }
        foreach (var line in allLines)
        {
            string n = Norm(line.text);
            Require(!scriptFull.Contains(n), "line repeats an existing script string: " + line.text);
            foreach (var sh in Shingles(line.text))
                Require(!scriptFive.Contains(sh), $"line repeats script words '{sh}': {line.text}");
        }
        var seenText = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in allLines) Require(seenText.Add(Norm(line.text)), "duplicate overheard line: " + line.text);

        // Timing, quiet gaps, silence and invalid time. Day 1 Archive, no interruptions.
        {
            var picker = new Overheard(book, city, oh, 777);
            var s = new Shift(391);
            int area = book.At(1).area;
            float dt = 0.25f, time = 0, lineLeft = 0, lastFinish = -1, exchangeStart = -1;
            string lastId = "";
            int starts = 0;
            while (time < 150f)
            {
                bool started = picker.Tick(s, dt, true, area);
                time += dt;
                if (started)
                {
                    starts++;
                    if (picker.TurnIndex == 0)
                    {
                        if (lastFinish < 0) Require(time >= Overheard.FirstMin - 0.001f, $"first remark too early at {time:0.00}");
                        else Require(time - lastFinish >= Overheard.GapMin - 0.001f, $"quiet gap too short: {time - lastFinish:0.00}");
                        lastId = picker.RemarkId;
                    }
                    else
                    {
                        Require(picker.RemarkId == lastId, "exchange second line came from another remark");
                        Require(time - exchangeStart >= Overheard.ExchangeGap - 0.001f && time - exchangeStart <= Overheard.ExchangeGap + dt + 0.001f,
                            $"exchange gap wrong: {time - exchangeStart:0.00}");
                    }
                    lineLeft = LineSeconds(picker.Current);
                }
                else if (picker.Active)
                {
                    lineLeft -= dt;
                    if (lineLeft <= 0.0001f)
                    {
                        bool waiting = picker.LineFinished();
                        if (waiting) exchangeStart = time;
                        else lastFinish = time;
                        lineLeft = 0;
                    }
                }
            }
            Require(starts >= 4, "a 150-second walk should hear at least four lines");
        }

        // Invalid time is inert.
        {
            var picker = new Overheard(book, city, oh, 778);
            var s = new Shift(391);
            foreach (float bad in new[] { 0f, -0.01f, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
                Require(!picker.Tick(s, bad, true, 1) && !picker.Active, "invalid dt started a remark");
            picker.Tick(new Shift(391), 0.2f, true, 1);
            Require(!picker.Active || picker.Current != null, "normal tick after invalid time broken");
        }

        // Silence while not allowed, and after interrupting an active line a fresh long gap.
        {
            var picker = new Overheard(book, city, oh, 779);
            var s = new Shift(391);
            int area = book.At(1).area;
            float dt = 0.25f, time = 0, lineLeft = 0;
            while (time < 40f)
            {
                Require(!picker.Tick(s, dt, false, area) && !picker.Active && picker.Caption == "", "spoke while not allowed");
                time += dt;
            }
            Require(time >= 40f, "silence time");
            // Now allowed: it still observes the first quiet delay.
            bool started = false;
            while (time < 70f && !started)
            {
                started = picker.Tick(s, dt, true, area);
                time += dt;
            }
            Require(started, "did not speak after allowed resumed");
            const float startAt = 40f;
            Require(time - startAt >= Overheard.FirstMin - dt - 0.001f, "first remark came before first delay after silence");
            // Interrupt an active line.
            lineLeft = LineSeconds(picker.Current);
            Require(picker.Tick(s, dt, false, area) == false && !picker.Active && picker.Current == null && picker.Caption == "",
                "active line survived a call/scene/prompt");
            float interruptedAt = time;
            bool next = false;
            while (time < interruptedAt + 80f && !next)
            {
                next = picker.Tick(s, dt, true, area);
                time += dt;
            }
            Require(next, "no remark after interruption");
            Require(time - interruptedAt >= Overheard.GapMin - 0.001f, $"interrupted gap too short: {time - interruptedAt:0.00}");
        }

        // Captions on and off produce the same remarks and timing; only Caption differs.
        {
            List<Heard> Run(bool captions)
            {
                var picker = new Overheard(book, city, oh, 780) { Captions = captions };
                var s = new Shift(391);
                var log = new List<Heard>();
                for (int day = 1; day <= 3; day++)
                {
                    Walk(picker, book, city, s, book.At(day).area, 80f, 0.25f, log, t => (t % 17f) < 1f);
                    if (day < 3) s = Office.Advance(book, s, new StartShift(day + 1)).State;
                }
                return log;
            }
            var on = Run(true);
            var off = Run(false);
            Require(on.Count > 0 && on.Count == off.Count, "captions changed the remark schedule");
            for (int i = 0; i < on.Count; i++)
            {
                Require(on[i].Id == off[i].Id && on[i].Text == off[i].Text && on[i].Turn == off[i].Turn, "caption setting changed a remark");
                Require(on[i].Caption == on[i].Text && off[i].Caption == "", "caption on/off value wrong");
            }
        }

        // Simulated walks across all ten days in many campaigns: fitting, no repeats, variety.
        var heardAll = new HashSet<string>(StringComparer.Ordinal);
        var endings = new HashSet<Ending>();
        var campaigns = new List<List<Heard>>();
        var missing = new List<string>();
        const int Campaigns = 90;
        for (int c = 0; c < Campaigns; c++)
        {
            int seed = 1000 + c;
            var picker = new Overheard(book, city, oh, seed);
            var log = new List<Heard>();
            var s = new Shift(seed);
            for (int day = 1; day <= book.DayCount; day++)
            {
                int area = book.At(day).area;
                Walk(picker, book, city, s, area, 95f, 0.25f, log, t => (t % 19f) < 1.25f);
                s = RandomDay(book, s, new Random(Hash(seed, day, 0x2222)), day);
                Walk(picker, book, city, s, area, 95f, 0.25f, log, t => (t % 23f) < 1f);
                if (day < book.DayCount) s = Office.Advance(book, s, new StartShift(day + 1)).State;
            }
            Require(s.Outcome != Ending.Pending, "a simulated campaign did not finish");
            endings.Add(s.Outcome);
            foreach (var h in log) CheckFits(book, city, oh, h, "campaign " + seed);
            CheckRepeatsTheCampaign(book, city, oh, log, "campaign " + seed);
            foreach (var h in log.Where(x => x.Turn == 0)) heardAll.Add(h.Id);
            campaigns.Add(log);
        }
        Require(endings.Count == 4, "simulated walks did not cover all four endings");
        foreach (var r in oh.remarks) if (!heardAll.Contains(r.id)) missing.Add(r.id);
        Require(missing.Count == 0, "never heard in simulated walks: " + string.Join(",", missing));

        // Old saves: all EditMode fixtures plus legacy/earlier/pre-biscuit replays.
        int oldHeard = 0;
        void CheckOld(Shift old, string label)
        {
            int area = old.Day >= 1 && old.Day <= book.DayCount ? book.At(old.Day).area : 1;
            var picker = new Overheard(book, city, oh, old.Seed + 5000);
            var log = new List<Heard>();
            Walk(picker, book, city, old, area, 100f, 0.25f, log, null);
            Require(log.Count > 0, label + ": old save heard nothing in 100 seconds");
            foreach (var h in log) CheckFits(book, city, oh, h, label);
            CheckRepeatsTheCampaign(book, city, oh, log, label);
            oldHeard += log.Count;
        }
        CheckOld(new Shift(391, legacy: true), "legacy new state");
        CheckOld(new Shift(391, biscuits: false), "pre-biscuit new state");
        CheckOld(Office.Replay(book, 391, "", legacy: true), "empty legacy ledger");
        CheckOld(Office.Replay(book, 391, "0020112000110110100010010010210000000111001001011100101110010001100001000211"), "replayed full ledger");
        CheckOld(Office.Replay(book, 391, "0020112000110110100010010010210000000111001001011100101110010001100001000211", earlier: true), "earlier-price ledger");
        foreach (var file in Directory.GetFiles("Assets/DepartmentOfOrder/Tests/EditMode/Fixtures", "*.json"))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            var j = doc.RootElement;
            int version = j.GetProperty("version").GetInt32();
            int seed = j.GetProperty("seed").GetInt32();
            int day = j.GetProperty("day").GetInt32();
            string tape = j.GetProperty("tape").GetString() ?? "";
            string commend = version > 3 && j.TryGetProperty("commend", out var cm) ? cm.GetString() ?? "" : "";
            var old = Office.Replay(book, seed, tape, version < 3 && day > 1, commend, version >= 6, version == 6);
            CheckOld(old, Path.GetFileName(file));
        }

        Console.WriteLine($"Overheard: {oh.remarks.Length} remarks ({singles} single, {exchanges} exchanges; {allLines.Count} lines), {minLen}-{maxLen} chars, " +
            $"phases {phasesG}/{phasesA}/{phasesH}, 9 voices, {aftermathIds.Count} city changes, {cardIds.Count} saved cards, " +
            $"conditions: {cardCount} card, {aftermathCount} city, {rankCount} rank, {wardCount} ward, {ordinary} ordinary");
        Console.WriteLine($"Simulated 10-day walks: {Campaigns} campaigns, {campaigns.Sum(x => x.Count)} lines heard, {heardAll.Count}/{oh.remarks.Length} remarks heard, all four endings; {oldHeard} lines on old saves");
        Console.WriteLine($"PASS overheard: {oh.remarks.Length} remarks ({exchanges} exchanges), no line over 70 chars, no repeats with the whole script, {heardAll.Count}/{oh.remarks.Length} heard in ten-day walks, no repeats until the fitting pool is used, quiet gaps, scenes/calls/prompts silent, captions on/off identical, old saves fit; {checks} checks");
    }
}
