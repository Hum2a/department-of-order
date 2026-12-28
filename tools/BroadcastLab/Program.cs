using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

namespace BroadcastLab;

internal static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly JsonSerializerOptions JsonOpts = new() { IncludeFields = true };
    static string FindRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Assets", "DepartmentOfOrder", "Core", "Shift.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new InvalidOperationException("root not found");
    }
    static readonly string Root = FindRoot();
    static string Res(string n) => Path.Combine(Root, "Assets", "DepartmentOfOrder", "Content", "Resources", n);

    sealed class Profile { public string Name; public double RtMean, RtSd, Wpm, Misread, ChangeLag; }
    static readonly Profile[] Profiles =
    {
        new() { Name = "VerySlow", RtMean = .75, RtSd = .20, Wpm = 100, Misread = .20, ChangeLag = .80 },
        new() { Name = "Slow", RtMean = .56, RtSd = .15, Wpm = 145, Misread = .14, ChangeLag = .60 },
        new() { Name = "Average", RtMean = .40, RtSd = .11, Wpm = 200, Misread = .08, ChangeLag = .40 },
        new() { Name = "Quick", RtMean = .29, RtSd = .075, Wpm = 270, Misread = .05, ChangeLag = .25 },
        new() { Name = "Expert", RtMean = .21, RtSd = .045, Wpm = 360, Misread = .02, ChangeLag = .12 },
    };
    const int AvgIdx = 2, QuickIdx = 3;
    const float OldLead = 1.5f, OldGap = 1.9f;
    const int Seeds = 500;

    static int Words(string text) { int n = 0; bool w = false; foreach (char c in text) { if (char.IsLetterOrDigit(c)) { if (!w) { n++; w = true; } } else w = false; } return n; }
    static double DrawRt(Random rng, Profile p)
    {
        double u1 = 1.0 - rng.NextDouble(), u2 = rng.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        return Math.Clamp(p.RtMean + p.RtSd * z, 0.08, 2.5);
    }
    static int RoundSeed(int seed, int day, bool relaxed, int player) => unchecked(seed * 1000003 ^ day * 7919 ^ (relaxed ? 104729 : 0) ^ player * 1299709);
    static Random RoundRng(int seed, int day, bool relaxed, int player) => new(RoundSeed(seed, day, relaxed, player) ^ 7 * 2654435761u.GetHashCode());

    static int SimWire(AirDay speech, int seed, bool relaxed, Profile p, float lead, float gap)
    {
        var w = new Wire(speech, seed, relaxed, lead, gap);
        var words = w.Words;
        double wps = p.Wpm / 60.0;
        float slow = relaxed ? 1.5f : 1f;
        var partStart = new float[3]; var seenPart = new bool[3];
        foreach (var word in words) if (!seenPart[word.Part]) { seenPart[word.Part] = true; partStart[word.Part] = word.At; }
        var rng = RoundRng(seed, speech.day, relaxed, Array.IndexOf(Profiles, p));
        var misread = new bool[3]; var wrongStarts = new string[3]; var wrongOver = new int[3];
        for (int k = 0; k < 3; k++)
        {
            misread[k] = rng.NextDouble() < p.Misread;
            var rule = speech.rules[k];
            if (!misread[k]) continue;
            if (rule.kind == "starts") { char c = char.ToUpperInvariant(rule.value[0]); wrongStarts[k] = ((char)('A' + ((c - 'A' + 1) % 26))).ToString(); }
            else if (rule.kind == "long") { int v = rule.over + (rng.Next(2) == 0 ? -2 : 2); if (v < 3) v = rule.over + 2; if (v > 12) v = rule.over - 2; wrongOver[k] = v; }
        }
        var readyAt = new float[3];
        readyAt[0] = 0f;
        for (int k = 1; k < 3; k++)
        {
            float shown = partStart[k] - lead * slow;
            double read = Words(speech.rules[k].text) / wps;
            readyAt[k] = shown + (float)read + (float)p.ChangeLag;
        }
        bool WrongCovers(int k, string key)
        {
            var rule = speech.rules[k];
            if (rule.kind == "starts") return key.StartsWith(wrongStarts[k], StringComparison.Ordinal);
            if (rule.kind == "long") return key.Length > wrongOver[k];
            return false;
        }
        var presses = new List<float>();
        for (int i = 0; i < words.Count; i++)
        {
            var word = words[i];
            float best = float.MaxValue;
            for (int k = 0; k <= word.Part; k++)
                if (!misread[k] && speech.rules[k].Covers(word.Key)) { float b = Math.Max(word.At - 0.2f, readyAt[k]); if (b < best) best = b; }
            if (best == float.MaxValue)
                for (int k = 0; k <= word.Part; k++)
                    if (misread[k] && WrongCovers(k, word.Key)) { float b = Math.Max(word.At - 0.2f, readyAt[k]); if (b < best) best = b; }
            if (best < float.MaxValue) presses.Add(best + (float)DrawRt(rng, p));
        }
        presses.Sort();
        const float dt = 0.02f;
        int ep = 0;
        while (!w.Over)
        {
            w.Tick(dt);
            if (w.Over) break;
            while (ep < presses.Count && presses[ep] <= w.Elapsed + 1e-5f) { w.Cut(); ep++; }
        }
        LastRight = w.Right; LastWrong = w.Wrong; LastSlips = w.Slips; LastJams = w.Jams; LastLength = w.Length;
        LastDetail = string.Join(",", w.Words.Where(x => x.Slipped).Select(x => x.Key)) + " cuts:" + string.Join(",", w.Words.Where(x => x.Cut).Select(x => x.Key));
        return w.Grade;
    }
    static int LastRight, LastWrong, LastSlips, LastJams; static float LastLength; static string LastDetail;

    static int MisreadMask(AirDay speech, int seed, bool relaxed, int playerIdx)
    {
        var p = Profiles[playerIdx];
        var rng = RoundRng(seed, speech.day, relaxed, playerIdx);
        int mask = 0;
        for (int k = 0; k < 3; k++)
        {
            bool mis = rng.NextDouble() < p.Misread;
            var rule = speech.rules[k];
            if (!mis) continue;
            mask |= 1 << k;
            if (rule.kind == "long") rng.Next(2);
        }
        return mask;
    }

    static bool PerfectWire(AirDay speech, int seed, bool relaxed, float lead, float gap)
    {
        var w = new Wire(speech, seed, relaxed, lead, gap);
        var banned = new List<int>();
        for (int i = 0; i < w.Words.Count; i++) if (w.Words[i].Banned) banned.Add(i);
        foreach (int i in banned)
        {
            var word = w.Words[i];
            if (w.Elapsed < word.At) w.Tick(word.At - w.Elapsed);
            if (w.Over) break;
            if (w.Cut() != Verdict.Caught || w.LastCutIndex != i) return false;
        }
        while (!w.Over) w.Tick(w.Length - w.Elapsed);
        return w.Grade == 2 && w.Wrong == 0 && w.Slips == 0 && w.Jams == 0;
    }

    static int[] GradeCounts(AirBook air, float lead, float gap, int player, bool relaxed, int day, int seeds)
    {
        var c = new int[3]; var p = Profiles[player];
        for (int seed = 0; seed < seeds; seed++) c[SimWire(air.For(day), seed, relaxed, p, lead, gap)]++;
        return c;
    }
    static double PctGe1(int[] c, int n) => 100.0 * (c[1] + c[2]) / n;
    static double Pct2(int[] c, int n) => 100.0 * c[2] / n;
    static string Split(int[] c, int n) => $"{100.0 * c[0] / n:F1}/{100.0 * c[1] / n:F1}/{100.0 * c[2] / n:F1}";

    // In-memory only: sentence moves proposed for Dot to make in Speeches.json. Nothing on disk is edited.
    static AirBook ApplyMoves(AirBook original, List<string> moves)
    {
        var json = JsonSerializer.Serialize(original, JsonOpts);
        var air = JsonSerializer.Deserialize<AirBook>(json, JsonOpts);
        AirDay D(int day) => air.speeches.First(s => s.day == day);
        void Replace(int day, int part, string from, string to, string what)
        {
            var d = D(day);
            if (!d.parts[part].Contains(from, StringComparison.Ordinal)) throw new Exception("Move source not found: " + what);
            d.parts[part] = d.parts[part].Replace(from, to, StringComparison.Ordinal);
            moves.Add(what);
        }
        // Day 5: rule 2 starts W (5 W words -> 3) by moving "We went to see him." to part 1.
        Replace(5, 2, "We went to see him. ", "", "Day 5 part 2 -> part 1: move \"We went to see him.\" (takes WE, WENT out of rule 2's reach)");
        Replace(5, 1, "with no desk.", "with no desk. We went to see him.", "  appended to part 1");
        // Day 6: rule 1 starts C (6 C words -> 4) by moving the cough sentence to part 0.
        Replace(6, 1, "A cough went round the casting shed. ", "", "Day 6 part 1 -> part 0: move \"A cough went round the casting shed.\" (takes COUGH, CASTING out of rule 1's reach)");
        Replace(6, 0, "took his hat off.", "took his hat off. A cough went round the casting shed.", "  inserted after \"took his hat off.\" in part 0");
        // Day 7: rule 2 starts F (F 4 + wrong-prefix G 1 -> F 3 + G 1) by moving the judges sentence to part 1.
        Replace(7, 2, " The judges found nothing on the other side to trouble them.", "", "Day 7 part 2 -> part 1: move \"The judges found nothing on the other side to trouble them.\" (takes FOUND out of rule 2's reach)");
        Replace(7, 1, "they were painted on.", "they were painted on. The judges found nothing on the other side to trouble them.", "  appended to part 1");
        // Day 8: rule 1 starts P (5 -> 3) by moving the kerb sentence to part 0.
        Replace(8, 1, "Leave the flat patch by the post clear. ", "", "Day 8 part 1 -> part 0: move \"Leave the flat patch by the post clear.\" (takes PATCH, POST out of rule 1's reach)");
        Replace(8, 0, "at a comfortable trot.", "at a comfortable trot. Leave the flat patch by the post clear.", "  appended to part 0");
        // Day 10: rule 2 starts S (5 -> 3 long-ish S words, wrong-prefix T words 2 -> 0) and rule 1 word I (4 -> 3).
        Replace(10, 1, "I have therefore given you all my birthday. ", "", "Day 10 part 1 -> part 0: move \"I have therefore given you all my birthday.\" (takes one I out of rule 1)");
        Replace(10, 0, "across the {cake|trifle|buffet}.", "across the {cake|trifle|buffet}. I have therefore given you all my birthday.", "  appended to part 0");
        Replace(10, 2, "Some of you sent one card for both of us. ", "", "Day 10 part 2 -> part 1: move \"Some of you sent one card for both of us.\" (takes SOME, SENT out of rule 2)");
        Replace(10, 1, "I gather he got more cards", "Some of you sent one card for both of us. I gather the baker got more cards", "  prepended to part 1, with \"the baker\" (moved from part 2) replacing \"he\"");
        Replace(10, 2, "the baker ", "", "Day 10 part 2 -> part 1: move \"the baker\" into the first sentence (takes THE out of rule 2's wrong-prefix letter T)");
        Replace(10, 2, "The envelope. ", "", "Day 10 part 2 -> part 1: move \"The envelope.\" (takes THE out of rule 2's wrong-prefix letter T)");
        Replace(10, 1, "Think of the saving in {candles|icing|balloons}.", "Think of the saving in {candles|icing|balloons}. The envelope.", "  appended to part 1");
        return air;
    }

    static List<(float lead, float gap)> Screen(StringBuilder sb, AirBook air, string label, List<(float lead, float gap, string note)> candidates, int seeds)
    {
        sb.AppendLine($"== {label} ({seeds} seeds/day, standard speed) ==");
        sb.AppendLine("| Lead-in (s) | Gap (s) | Average min day grade >=1 % | Average grade >=1 % by day 2..10 | Quick grade 2 % by day 2..10 | Quick max neighbour move (pts) | Qualifies | Added std / rel seconds | Note |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
        var qualified = new List<(float lead, float gap)>();
        foreach (var (lead, gap, note) in candidates)
        {
            var avg = new double[11]; var quick2 = new double[11];
            for (int d = 2; d <= 10; d++)
            {
                avg[d] = PctGe1(GradeCounts(air, lead, gap, AvgIdx, false, d, seeds), seeds);
                quick2[d] = Pct2(GradeCounts(air, lead, gap, QuickIdx, false, d, seeds), seeds);
            }
            double avgMin = Enumerable.Range(2, 9).Min(d => avg[d]);
            double swing = 0; for (int d = 2; d < 10; d++) swing = Math.Max(swing, Math.Abs(quick2[d + 1] - quick2[d]));
            bool ok = avgMin >= 90.0 && swing <= 35.0;
            if (ok) qualified.Add((lead, gap));
            sb.AppendLine($"| {lead.ToString("0.0", Inv)} | {gap.ToString("0.0", Inv)} | {avgMin:F1} | {string.Join(" ", Enumerable.Range(2, 9).Select(d => avg[d].ToString("F0", Inv)))} | {string.Join(" ", Enumerable.Range(2, 9).Select(d => quick2[d].ToString("F0", Inv)))} | {swing:F1} | {(ok ? "YES" : "no")} | {2 * (gap - OldGap):F1} / {3 * (gap - OldGap):F1} | {note} |");
        }
        sb.AppendLine();
        return qualified;
    }

    static void Main()
    {
        var sb = new StringBuilder();
        var air = JsonSerializer.Deserialize<AirBook>(File.ReadAllText(Res("Speeches.json")), JsonOpts);
        air.Validate(10);
        sb.AppendLine("BroadcastLab - D47 fair broadcast: Wire lead-in and gap pairs");
        sb.AppendLine("Model: same five assumed profiles as DutyLab (reaction .75/.20, .56/.15, .40/.11, .29/.075, .21/.045 s; reading 100/145/200/270/360 wpm; misread .20/.14/.08/.05/.02 per rule; change lag .80/.60/.40/.25/.12 s once after each new rule). A misread starts rule uses the next letter (S->T); a misread long rule shifts the threshold +/-2.");
        sb.AppendLine("Difference from D47: reaction to a word can begin when it enters the cuttable window (Early = 0.2 s before it is spoken), because Air.cs draws upcoming words to the right of the needle; presses are still resolved by Wire.Cut at At - Early + RT. Lead-in and gap are standard-speed seconds and both scale by 1.5 in relaxed; lead-in <= gap so the rule appears during the pause after the previous part.");
        sb.AppendLine("Seeds 0..499 per day/speed/profile. Criteria: Average standard grade >=1 on >=90% of rounds every day; Quick standard top-grade rate moves <=35 points between neighbouring days; perfect play always grade 2.");
        sb.AppendLine();

        // Grid: for each gap, the largest legal lead-in (lead = gap) gives the most reading time; step 0.1 s from 2.4 to 4.4,
        // plus the proposed 3.8/4.8 and a few lead < gap pairs. All at 500 seeds.
        var candidates = new List<(float lead, float gap, string note)>();
        candidates.Add((OldLead, OldGap, "old baseline"));
        for (int i = 0; i <= 20; i++) { float v = 2.4f + i * 0.1f; candidates.Add((v, v, "L=G")); }
        candidates.Add((3.8f, 4.8f, "proposed 3.8 lead / 4.8 gap"));
        candidates.Add((3.2f, 4.2f, "L+1 gap"));
        candidates.Add((3.4f, 4.4f, "L+1 gap"));
        candidates.Add((3.0f, 4.0f, "L+1 gap"));
        sb.AppendLine("== Candidate pairs, current Speeches.json, 500 seeds/day at standard speed ==");
        sb.AppendLine("| Lead-in (s) | Gap (s) | Average min day grade >=1 % | Average grade >=1 % by day 2..10 | Quick grade 2 % by day 2..10 | Quick max neighbour move (pts) | Qualifies | Added std / rel seconds | Note |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
        var qualified = new List<(float lead, float gap)>();
        foreach (var (lead, gap, note) in candidates)
        {
            var avg = new double[11]; var quick2 = new double[11];
            for (int d = 2; d <= 10; d++)
            {
                avg[d] = PctGe1(GradeCounts(air, lead, gap, AvgIdx, false, d, Seeds), Seeds);
                quick2[d] = Pct2(GradeCounts(air, lead, gap, QuickIdx, false, d, Seeds), Seeds);
            }
            double avgMin = Enumerable.Range(2, 9).Min(d => avg[d]);
            double swing = 0; for (int d = 2; d < 10; d++) swing = Math.Max(swing, Math.Abs(quick2[d + 1] - quick2[d]));
            bool ok = avgMin >= 90.0 && swing <= 35.0;
            if (ok) qualified.Add((lead, gap));
            sb.AppendLine($"| {lead.ToString("0.0", Inv)} | {gap.ToString("0.0", Inv)} | {avgMin:F1} | {string.Join(" ", Enumerable.Range(2, 9).Select(d => avg[d].ToString("F0", Inv)))} | {string.Join(" ", Enumerable.Range(2, 9).Select(d => quick2[d].ToString("F0", Inv)))} | {swing:F1} | {(ok ? "YES" : "no")} | {2 * (gap - OldGap):F1} / {3 * (gap - OldGap):F1} | {note} |");
        }
        sb.AppendLine();
        if (qualified.Count == 0)
        {
            sb.AppendLine("No pair meets every criterion at 500 seeds; timing alone cannot do it.");
            Console.Write(sb.ToString());
            return;
        }
        var chosen = qualified.OrderBy(q => q.gap).ThenBy(q => q.lead).First();
        sb.AppendLine($"CHOSEN: lead-in {chosen.lead.ToString("0.0", Inv)} s, gap {chosen.gap.ToString("0.0", Inv)} s (shortest qualifying gap, then lead; 500 seeds).");
        sb.AppendLine($"Adding this pair lengthens every standard broadcast by {2 * (chosen.gap - OldGap):F1} s and every relaxed broadcast by {3 * (chosen.gap - OldGap):F1} s (two inter-part pauses).");
        sb.AppendLine();

        // Before/after: all nine days x five players x both speeds, 500 seeds per cell.
        sb.AppendLine("== Before/after by day, speed and player (500 seeds per cell): grade 0/1/2 % ==");
        sb.AppendLine("| Day | Speed | Player | Before (1.5/1.9) | After (" + chosen.lead.ToString("0.0", Inv) + "/" + chosen.gap.ToString("0.0", Inv) + ") | Before >=1 % | After >=1 % | Before grade2 % | After grade2 % |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
        var totB = new int[5, 2, 3]; var totA = new int[5, 2, 3];
        for (int d = 2; d <= 10; d++)
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        {
            var b = GradeCounts(air, OldLead, OldGap, pi, s == 1, d, Seeds);
            var a = GradeCounts(air, chosen.lead, chosen.gap, pi, s == 1, d, Seeds);
            for (int g = 0; g < 3; g++) { totB[pi, s, g] += b[g]; totA[pi, s, g] += a[g]; }
            sb.AppendLine($"| {d} | {(s == 1 ? "Relaxed" : "Standard")} | {Profiles[pi].Name} | {Split(b, Seeds)} | {Split(a, Seeds)} | {PctGe1(b, Seeds):F1} | {PctGe1(a, Seeds):F1} | {Pct2(b, Seeds):F1} | {Pct2(a, Seeds):F1} |");
        }
        sb.AppendLine();

        sb.AppendLine("== Overall by player and speed (9 days pooled, 4,500 rounds per cell) ==");
        sb.AppendLine("| Player | Speed | Before 0/1/2 % | After 0/1/2 % | Before >=1 / grade2 % | After >=1 / grade2 % |");
        sb.AppendLine("|---|---|---|---|---|---|");
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        {
            int n = 9 * Seeds;
            int[] b = { totB[pi, s, 0], totB[pi, s, 1], totB[pi, s, 2] }, a = { totA[pi, s, 0], totA[pi, s, 1], totA[pi, s, 2] };
            sb.AppendLine($"| {Profiles[pi].Name} | {(s == 1 ? "Relaxed" : "Standard")} | {Split(b, n)} | {Split(a, n)} | {PctGe1(b, n):F1} / {Pct2(b, n):F1} | {PctGe1(a, n):F1} / {Pct2(a, n):F1} |");
        }
        sb.AppendLine();

        sb.AppendLine("== Criterion detail after chosen pair (standard, 500 seeds/day) ==");
        sb.AppendLine("| Day | Average grade 0/1/2 % | Average grade >=1 % | Quick grade 0/1/2 % | Quick grade2 % | Quick move from previous day (pts) |");
        sb.AppendLine("|---|---|---|---|---|---|");
        double prevQ = -1;
        for (int d = 2; d <= 10; d++)
        {
            var ca = GradeCounts(air, chosen.lead, chosen.gap, AvgIdx, false, d, Seeds);
            var cq = GradeCounts(air, chosen.lead, chosen.gap, QuickIdx, false, d, Seeds);
            double q2 = Pct2(cq, Seeds);
            sb.AppendLine($"| {d} | {Split(ca, Seeds)} | {PctGe1(ca, Seeds):F1} | {Split(cq, Seeds)} | {q2:F1} | {(prevQ < 0 ? "-" : Math.Abs(q2 - prevQ).ToString("F1", Inv))} |");
            prevQ = q2;
        }
        sb.AppendLine();

        int pOld = 0, pOldFail = 0, pNew = 0, pNewFail = 0;
        for (int d = 2; d <= 10; d++)
        for (int seed = 0; seed < Seeds; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            pOld++; pNew++;
            if (!PerfectWire(air.For(d), seed, relaxed, OldLead, OldGap)) pOldFail++;
            if (!PerfectWire(air.For(d), seed, relaxed, chosen.lead, chosen.gap)) pNewFail++;
        }
        sb.AppendLine($"Perfect player: old 1.5/1.9 {pOld} rounds, {pOldFail} failures; chosen {pNew} rounds, {pNewFail} failures to grade 2.");
        sb.AppendLine();

        sb.AppendLine("== Seconds each broadcast gains (500 seeds averaged) ==");
        sb.AppendLine("| Day | Standard before | Standard after | Gain std | Relaxed before | Relaxed after | Gain rel |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        for (int d = 2; d <= 10; d++)
        {
            double bS = 0, aS = 0, bR = 0, aR = 0;
            for (int seed = 0; seed < Seeds; seed++)
            {
                bS += new Wire(air.For(d), seed, false, OldLead, OldGap).Length;
                aS += new Wire(air.For(d), seed, false, chosen.lead, chosen.gap).Length;
                bR += new Wire(air.For(d), seed, true, OldLead, OldGap).Length;
                aR += new Wire(air.For(d), seed, true, chosen.lead, chosen.gap).Length;
            }
            bS /= Seeds; aS /= Seeds; bR /= Seeds; aR /= Seeds;
            sb.AppendLine($"| {d} | {bS:F2} | {aS:F2} | {aS - bS:F2} | {bR:F2} | {aR:F2} | {aR - bR:F2} |");
        }
        sb.AppendLine();

        // RuleAge check: tick with perfect cuts so no Standby pauses, and verify RuleAge at each reveal and later.
        sb.AppendLine("== RuleAge check (all days x seeds 0..9 x both speeds) ==");
        int ageChecks = 0, ageFails = 0; string firstAgeFail = null;
        float slowF = 0;
        void AgeTick(Wire w, float seconds, float dt = 0.02f)
        {
            float left = seconds;
            while (left > 1e-6f && !w.Over)
            {
                float step = Math.Min(dt, left);
                w.Tick(step); left -= step;
                if (w.Over) break;
                var cur = w.Current;
                if (cur != null && cur.Banned && !cur.Cut && !cur.Slipped) w.Cut();
            }
        }
        for (int d = 2; d <= 10; d++)
        for (int seed = 0; seed < 10; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            slowF = relaxed ? 1.5f : 1f;
            var probe = new Wire(air.For(d), seed, relaxed, chosen.lead, chosen.gap);
            var reveals = new float[3];
            for (int k = 0; k < 3; k++) reveals[k] = probe.Words.First(x => x.Part == k).At - chosen.lead * slowF;
            var w = new Wire(air.For(d), seed, relaxed, chosen.lead, chosen.gap);
            for (int k = 1; k < 3; k++)
            {
                float need = reveals[k] - w.Elapsed;
                if (need > 0) AgeTick(w, need);
                ageChecks++;
                if (w.Rules < k + 1) { ageFails++; firstAgeFail ??= $"day {d} seed {seed} relaxed={relaxed} rule {k}: Rules {w.Rules} at reveal"; }
                AgeTick(w, 0.04f);
                ageChecks++;
                if (w.Rules < k + 1 || w.RuleAge < 0.02f || w.RuleAge > 0.09f) { ageFails++; firstAgeFail ??= $"day {d} seed {seed} relaxed={relaxed} rule {k}: RuleAge {w.RuleAge:F3} after +0.04 s"; }
                AgeTick(w, 1.0f);
                ageChecks++;
                if (Math.Abs(w.RuleAge - 1.04f) > 0.06f) { ageFails++; firstAgeFail ??= $"day {d} seed {seed} relaxed={relaxed} rule {k}: RuleAge {w.RuleAge:F3} after +1.04 s"; }
            }
        }
        sb.AppendLine($"RuleAge checks: {ageChecks}, failures: {ageFails}{(firstAgeFail != null ? " (first: " + firstAgeFail + ")" : "")}.");
        Console.Write(sb.ToString());
    }
}