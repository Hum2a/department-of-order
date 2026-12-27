using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

namespace DutyLab;

internal static class Program
{
    const int Runs = 500;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly JsonSerializerOptions JsonOpts = new() { IncludeFields = true };

    static string FindRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Assets", "DepartmentOfOrder", "Core", "Shift.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new InvalidOperationException("Repository root not found");
    }
    static readonly string Root = FindRoot();
    static string Res(string name) => Path.Combine(Root, "Assets", "DepartmentOfOrder", "Content", "Resources", name);

    sealed class Profile
    {
        public string Name;
        public double RtMean, RtSd, Wpm, Misread, ChangeLag;
    }

    static readonly Profile[] Profiles =
    {
        new() { Name = "VerySlow", RtMean = 0.75, RtSd = 0.20, Wpm = 100, Misread = 0.20, ChangeLag = 0.80 },
        new() { Name = "Slow",     RtMean = 0.56, RtSd = 0.15, Wpm = 145, Misread = 0.14, ChangeLag = 0.60 },
        new() { Name = "Average",  RtMean = 0.40, RtSd = 0.11, Wpm = 200, Misread = 0.08, ChangeLag = 0.40 },
        new() { Name = "Quick",    RtMean = 0.29, RtSd = 0.075, Wpm = 270, Misread = 0.05, ChangeLag = 0.25 },
        new() { Name = "Expert",   RtMean = 0.21, RtSd = 0.045, Wpm = 360, Misread = 0.02, ChangeLag = 0.12 },
    };

    // Counts runs of letters/digits as words (so punctuation does not count and "12Cr" is one token).
    static int Words(string text)
    {
        int n = 0; bool inWord = false;
        foreach (char ch in text)
        {
            if (char.IsLetterOrDigit(ch)) { if (!inWord) { n++; inWord = true; } }
            else inWord = false;
        }
        return n;
    }

    static double DrawRt(Random rng, Profile p)
    {
        double u1 = 1.0 - rng.NextDouble();
        double u2 = rng.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        double v = p.RtMean + p.RtSd * z;
        return Math.Clamp(v, 0.08, 2.5);
    }

    static int RoundSeed(int seed, int day, int game, bool relaxed, int player)
        => unchecked(seed * 1000003 ^ day * 7919 ^ game * 15485863 ^ (relaxed ? 104729 : 0) ^ player * 1299709);

    static Random RoundRng(int seed, int day, int game, bool relaxed, int player, int salt)
        => new(RoundSeed(seed, day, game, relaxed, player) ^ salt * 2654435761u.GetHashCode());

    internal struct RoundResult
    {
        public int Grade, Jams, Aux, Right, Wrong;
        public double TimeLeft;
    }

    // ---------------- Rush ----------------
    static RoundResult SimRush(TubeDay day, int seed, bool relaxed, Profile p, Random rng)
    {
        var r = new Rush(day, seed, relaxed);
        int orderCount = day.orders.Length;
        var orderKnown = new bool[orderCount];
        var orderReady = new float[orderCount];
        int seenOrders = 0;
        bool pending = false;
        int pendingTray = 0;
        float pendingFinish = 0;
        float availableAt = 0;
        double wps = p.Wpm / 60.0;
        const float dt = 0.05f;
        float lastAction = -1;

        while (!r.Over)
        {
            r.Tick(dt);
            while (seenOrders < r.Orders)
            {
                int k = seenOrders++;
                orderKnown[k] = rng.NextDouble() >= p.Misread;
                double words = Words(day.orders[k].text);
                orderReady[k] = r.Elapsed + (float)(words / wps) + (float)p.ChangeLag;
                if (orderReady[k] > availableAt) availableAt = orderReady[k];
                if (availableAt < r.Elapsed) availableAt = r.Elapsed;
            }
            if (r.Over) break;
            if (pending && r.Elapsed + 1e-4f >= pendingFinish)
            {
                if (r.Queue.Count > 0)
                {
                    r.Sort(pendingTray);
                    lastAction = r.Elapsed;
                }
                pending = false;
            }
            if (!pending && r.Queue.Count > 0 && r.Elapsed + 1e-4f >= availableAt)
            {
                var f = r.Queue[0];
                int tray = f.Seal;
                for (int k = seenOrders - 1; k >= 0; k--)
                {
                    if (orderKnown[k] && orderReady[k] <= r.Elapsed + 1e-4f && day.orders[k].Covers(f))
                    {
                        tray = day.orders[k].tray;
                        break;
                    }
                }
                int formWords = 2 + (f.Damp ? 1 : 0) + (f.Urgent ? 1 : 0); // topic + fee + tags
                double read = formWords / wps;
                double rt = DrawRt(rng, p);
                pendingTray = tray;
                pendingFinish = r.Elapsed + (float)read + (float)rt;
                pending = true;
            }
        }
        return new RoundResult
        {
            Grade = r.Grade,
            Jams = r.Jams,
            Aux = r.Wrong,
            Right = r.Right,
            Wrong = r.Wrong,
            TimeLeft = lastAction >= 0 ? r.Length - lastAction : 0,
        };
    }

    // ---------------- Wire ----------------
    readonly struct Press { public readonly float Time; public readonly int Index; public Press(float t, int i) { Time = t; Index = i; } }

    static RoundResult SimWire(AirDay speech, int seed, bool relaxed, Profile p, Random rng)
    {
        var w = new Wire(speech, seed, relaxed);
        var words = w.Words;
        double wps = p.Wpm / 60.0;

        // Rule 0 is shown on the briefing screen before the clock starts; rules 1 and 2 appear 1.5 s
        // before their part starts (Wire.cs: starts[Rules] - 1.5f).
        var partStart = new float[3];
        var seenPart = new bool[3];
        foreach (var word in words)
            if (!seenPart[word.Part]) { seenPart[word.Part] = true; partStart[word.Part] = word.At; }

        var misread = new bool[3];
        var wrongStarts = new string[3];
        var wrongOver = new int[3];
        for (int k = 0; k < 3; k++)
        {
            misread[k] = rng.NextDouble() < p.Misread;
            var rule = speech.rules[k];
            if (!misread[k]) continue;
            if (rule.kind == "starts")
            {
                char c = char.ToUpperInvariant(rule.value[0]);
                wrongStarts[k] = ((char)('A' + ((c - 'A' + 1) % 26))).ToString();
            }
            else if (rule.kind == "long")
            {
                int v = rule.over + (rng.Next(2) == 0 ? -2 : 2);
                if (v < 3) v = rule.over + 2;
                if (v > 12) v = rule.over - 2;
                wrongOver[k] = v;
            }
        }
        var readyAt = new float[3];
        readyAt[0] = 0f;
        for (int k = 1; k < 3; k++)
        {
            float shown = partStart[k] - 1.5f;
            double read = Words(speech.rules[k].text) / wps;
            readyAt[k] = shown + (float)read + (float)p.ChangeLag;
        }

        bool WrongCovers(int k, string key)
        {
            var rule = speech.rules[k];
            if (rule.kind == "starts") return key.StartsWith(wrongStarts[k], StringComparison.Ordinal);
            if (rule.kind == "long") return key.Length > wrongOver[k];
            return false; // a misread word rule is simply not recognised
        }

        var presses = new List<Press>();
        for (int i = 0; i < words.Count; i++)
        {
            var word = words[i];
            float bestBase = float.MaxValue;
            for (int k = 0; k <= word.Part; k++)
                if (!misread[k] && speech.rules[k].Covers(word.Key))
                {
                    float b = Math.Max(word.At, readyAt[k]);
                    if (b < bestBase) bestBase = b;
                }
            if (bestBase == float.MaxValue)
            {
                for (int k = 0; k <= word.Part; k++)
                    if (misread[k] && WrongCovers(k, word.Key))
                    {
                        float b = Math.Max(word.At, readyAt[k]);
                        if (b < bestBase) bestBase = b;
                    }
            }
            if (bestBase < float.MaxValue)
            {
                double rt = DrawRt(rng, p);
                presses.Add(new Press(bestBase + (float)rt, i));
            }
        }
        presses.Sort((a, b) => a.Time != b.Time ? a.Time.CompareTo(b.Time) : a.Index.CompareTo(b.Index));

        const float dt = 0.02f;
        int ep = 0;
        float lastAction = -1;
        while (!w.Over)
        {
            w.Tick(dt);
            if (w.Over) break;
            while (ep < presses.Count && presses[ep].Time <= w.Elapsed + 1e-5f)
            {
                var verdict = w.Cut();
                if (verdict != Verdict.None) lastAction = w.Elapsed;
                ep++;
            }
        }
        return new RoundResult
        {
            Grade = w.Grade,
            Jams = w.Jams,
            Aux = w.Slips,
            Right = w.Right,
            Wrong = w.Wrong,
            TimeLeft = lastAction >= 0 ? w.Length - lastAction : 0,
        };
    }

    // ---------------- Grievance ----------------
    static int CorrectLane(Grievance g, GrievanceDay day)
    {
        string complaint = g.Complaint;
        GrievanceSlip slip = null;
        foreach (var s in day.slips) if (s.complaint == complaint) { slip = s; break; }
        for (int lane = 0; lane < Grievance.Lanes; lane++)
            if (g.Refusal(lane) == slip.refusal) return lane;
        throw new InvalidOperationException("No correct lane");
    }

    static RoundResult SimGrievance(GrievanceDay day, int seed, bool relaxed, Profile p, Random rng)
    {
        var g = new Grievance(day, seed, relaxed);
        double wps = p.Wpm / 60.0;
        float lastAction = -1;
        for (int turn = 0; turn < Grievance.Count && !g.Over; turn++)
        {
            int count = Words(g.Complaint) + Words(g.Refusal(0)) + Words(g.Refusal(1)) + Words(g.Refusal(2));
            double read = count / wps;
            int correct = CorrectLane(g, day);
            bool misread = rng.NextDouble() < p.Misread;
            int lane = misread ? (correct + 1 + rng.Next(2)) % Grievance.Lanes : correct;
            double rt = DrawRt(rng, p);
            double press = Math.Max(read, g.ReadTime) + rt;
            double age = g.Age;
            if (press < g.TurnLength - 1e-5)
            {
                float step = (float)Math.Max(0, press - age);
                g.Tick(step);
                if (g.Index == turn && !g.Over)
                {
                    g.Stamp(lane);
                    lastAction = g.Elapsed;
                }
                if (!g.Over) g.Tick(g.TurnLeft);
            }
            else
            {
                if (!g.Over) g.Tick(g.TurnLeft);
            }
        }
        int missed = 0, spoiled = 0;
        for (int i = 0; i < Grievance.Count; i++)
        {
            var res = g.ResultAt(i);
            if (res == StampResult.Missed) missed++;
            else if (res == StampResult.Mismatch || res == StampResult.TooSoon || res == StampResult.Smudged) spoiled++;
        }
        return new RoundResult
        {
            Grade = g.Grade,
            Jams = missed,
            Aux = spoiled,
            Right = g.Right,
            Wrong = spoiled,
            TimeLeft = lastAction >= 0 ? g.Length - lastAction : 0,
        };
    }

    // ---------------- aggregation ----------------
    sealed class Agg
    {
        public int Runs;
        public readonly int[] G = new int[3];
        public long Jams, Aux, Right, Wrong;
        public double TimeLeft;
        public void Add(RoundResult r)
        {
            Runs++; G[r.Grade]++; Jams += r.Jams; Aux += r.Aux; Right += r.Right; Wrong += r.Wrong; TimeLeft += r.TimeLeft;
        }
        public double Pct(int g) => 100.0 * G[g] / Runs;
        public double JamsPer => (double)Jams / Runs;
        public double AuxPer => (double)Aux / Runs;
        public double Left => TimeLeft / Runs;
        public string Split() => $"{Pct(0).ToString("0.0", Inv)}/{Pct(1).ToString("0.0", Inv)}/{Pct(2).ToString("0.0", Inv)}";
    }

    static string F(double v, string fmt = "0.0") => v.ToString(fmt, Inv);

    // Perfect player checks. Returns failure description or null.
    static string PerfectRush(TubeDay day, int seed, bool relaxed)
    {
        var r = new Rush(day, seed, relaxed);
        const float dt = 0.05f;
        while (!r.Over)
        {
            r.Tick(dt);
            if (r.Over) break;
            if (r.Queue.Count > 0) r.Sort(r.Tray(r.Queue[0]));
        }
        return r.Grade == 2 && r.Jams == 0 && r.Wrong == 0 ? null : $"Rush day seed {seed} relaxed={relaxed} grade={r.Grade} right={r.Right} wrong={r.Wrong} jams={r.Jams}";
    }

    static string PerfectWire(AirDay speech, int seed, bool relaxed)
    {
        var w = new Wire(speech, seed, relaxed);
        var banned = new List<int>();
        for (int i = 0; i < w.Words.Count; i++) if (w.Words[i].Banned) banned.Add(i);
        foreach (int i in banned)
        {
            var word = w.Words[i];
            if (w.Elapsed < word.At) w.Tick(word.At - w.Elapsed);
            if (w.Over) break;
            var v = w.Cut();
            if (v != Verdict.Caught || w.LastCutIndex != i)
                return $"Wire day {speech.day} seed {seed} relaxed={relaxed} word {i} verdict={v} cutIndex={w.LastCutIndex} expected={i}";
        }
        while (!w.Over) w.Tick(w.Length - w.Elapsed);
        return w.Grade == 2 && w.Wrong == 0 && w.Slips == 0 && w.Jams == 0 ? null : $"Wire day {speech.day} seed {seed} relaxed={relaxed} grade={w.Grade} right={w.Right} wrong={w.Wrong} slips={w.Slips} jams={w.Jams}";
    }

    static string PerfectGrievance(GrievanceDay day, int seed, bool relaxed)
    {
        var g = new Grievance(day, seed, relaxed);
        for (int turn = 0; turn < Grievance.Count; turn++)
        {
            int lane = CorrectLane(g, day);
            float wait = g.ReadTime - g.Age + 0.0001f;
            if (wait > 0) g.Tick(wait);
            if (g.Index != turn || g.Over) return $"Grievance day {day.day} seed {seed} relaxed={relaxed} turn {turn} not ready";
            var res = g.Stamp(lane);
            if (res != StampResult.Refused) return $"Grievance day {day.day} seed {seed} relaxed={relaxed} turn {turn} stamp={res}";
            if (!g.Over) g.Tick(g.TurnLeft);
        }
        return g.Grade == 2 ? null : $"Grievance day {day.day} seed {seed} relaxed={relaxed} grade={g.Grade} right={g.Right}";
    }

    // Grievance timing probe: same human draws, arbitrary uniform turn length (ReadTime = 15% of turn).
    static int ProbeGrievanceGrade(GrievanceDay day, int seed, Profile p, Random rng, double turnLength)
    {
        var g = new Grievance(day, seed, false);
        double wps = p.Wpm / 60.0;
        int right = 0, lanes = 0;
        for (int turn = 0; turn < Grievance.Count; turn++)
        {
            int count = Words(g.Complaint) + Words(g.Refusal(0)) + Words(g.Refusal(1)) + Words(g.Refusal(2));
            double read = count / wps;
            int correct = CorrectLane(g, day);
            bool misread = rng.NextDouble() < p.Misread;
            int lane = misread ? (correct + 1 + rng.Next(2)) % Grievance.Lanes : correct;
            double rt = DrawRt(rng, p);
            double press = Math.Max(read, turnLength * 0.15) + rt;
            if (press < turnLength)
            {
                if (!misread) { right++; lanes |= 1 << correct; }
            }
            g.Tick(g.TurnLeft);
        }
        return right >= 4 && lanes == 7 ? (right >= 5 ? 2 : 1) : 0;
    }

    static void Main()
    {
        var book = JsonSerializer.Deserialize<Book>(File.ReadAllText(Res("Docket.json")), JsonOpts);
        book.Validate();
        var tubes = JsonSerializer.Deserialize<TubeBook>(File.ReadAllText(Res("Tubes.json")), JsonOpts);
        tubes.Validate(book.DayCount);
        var air = JsonSerializer.Deserialize<AirBook>(File.ReadAllText(Res("Speeches.json")), JsonOpts);
        air.Validate(book.DayCount);
        var grievances = JsonSerializer.Deserialize<GrievanceBook>(File.ReadAllText(Res("Grievances.json")), JsonOpts);
        grievances.Validate(book.DayCount);
        int days = book.DayCount;
        const int Games = 3; // 0 Rush, 1 Wire, 2 Grievance
        string[] gameNames = { "Rush", "Wire", "Grievance" };
        string[] speedNames = { "Standard", "Relaxed" };

        var cells = new Agg[Games, days + 1, 2, Profiles.Length];
        for (int g = 0; g < Games; g++)
        for (int d = 1; d <= days; d++)
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        {
            if (g == 1 && air.For(d) == null) continue; // no broadcast on day 1
            var agg = new Agg();
            var p = Profiles[pi];
            for (int seed = 0; seed < Runs; seed++)
            {
                bool relaxed = s == 1;
                var rng = RoundRng(seed, d, g, relaxed, pi, 7);
                RoundResult rr = g switch
                {
                    0 => SimRush(tubes.days[d - 1], seed, relaxed, p, rng),
                    1 => SimWire(air.For(d), seed, relaxed, p, rng),
                    _ => SimGrievance(grievances.For(d), seed, relaxed, p, rng),
                };
                agg.Add(rr);
            }
            cells[g, d, s, pi] = agg;
        }

        var sb = new StringBuilder();
        sb.AppendLine("Department of Order - D47 duty lab");
        sb.AppendLine("All human numbers below are ASSUMPTIONS, not measurements of people. Rounds: 500 per day/game/speed/player (seeds 0..499).");
        sb.AppendLine("Reaction time: Normal(mean, sd) seconds per action, clamped 0.08..2.5 s. Reading: words per minute; a word is a run of letters/digits.");
        sb.AppendLine("Misread: probability per standing order (Rush), per rule (Wire), per slip (Grievance). Change lag: extra seconds once after each new order/rule (Wire rule 0 is on the untimed briefing).");
        sb.AppendLine("Rush: frame 0.05 s; form words = topic + fee + DAMP/URGENT tags; new order words read before next form; misread order ignored. Wire: frame 0.02 s; rule k shown 1.5 s before part k; misread rule ignored (word) or replaced by wrong prefix (+1 letter) / wrong length (+/-2 letters).");
        sb.AppendLine("Grievance: no standing rule change; each turn re-reads complaint + 3 refusals; misread slip stamps a wrong lane; presses at max(read time, game ReadTime) + reaction.");
        sb.AppendLine("Time left = seconds remaining on the round clock at the player's last action (sort / cut / stamp); round-end Left is 0 by construction. Grievance Jams/Floods column = missed turns; Aux = spoiled stamps. Rush Aux = wrong sorts; Wire Aux = slips.");
        sb.AppendLine();
        sb.AppendLine("| Player | RT mean (s) | RT sd (s) | Reading (wpm) | Misread | Change lag (s) |");
        sb.AppendLine("|---|---|---|---|---|---|");
        foreach (var p in Profiles)
            sb.AppendLine($"| {p.Name} | {p.RtMean:0.00} | {p.RtSd:0.000} | {p.Wpm:0} | {p.Misread:0.00} | {p.ChangeLag:0.00} |");
        sb.AppendLine();

        // Perfect players
        var failures = new List<string>();
        int perfectRounds = 0;
        for (int d = 1; d <= days; d++)
        for (int s = 0; s < 2; s++)
        for (int seed = 0; seed < Runs; seed++)
        {
            bool relaxed = s == 1;
            string f = PerfectRush(tubes.days[d - 1], seed, relaxed);
            perfectRounds++; if (f != null && failures.Count < 20) failures.Add(f);
            f = PerfectGrievance(grievances.For(d), seed, relaxed);
            perfectRounds++; if (f != null && failures.Count < 20) failures.Add(f);
            if (air.For(d) != null)
            {
                f = PerfectWire(air.For(d), seed, relaxed);
                perfectRounds++; if (f != null && failures.Count < 20) failures.Add(f);
            }
        }
        sb.AppendLine("== Perfect player and rule checks ==");
        sb.AppendLine($"Perfect player rounds checked: {perfectRounds} (all days x speeds x 500 seeds x games with content); top-grade failures: {failures.Count}.");
        foreach (var f in failures) sb.AppendLine("  " + f);
        // Text/predicate consistency and pair analysis for Wire rules.
        int ruleTextMismatch = 0, wirePairs = 0, wireOverlapPairs = 0;
        foreach (var sp in air.speeches)
        {
            for (int i = 0; i < sp.rules.Length; i++)
            {
                var r = sp.rules[i];
                bool consistent = r.kind switch
                {
                    "word" => r.text.Contains(r.value, StringComparison.OrdinalIgnoreCase),
                    "starts" => r.text.IndexOf("starting with " + r.value, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                r.text.IndexOf("beginning with " + r.value, StringComparison.OrdinalIgnoreCase) >= 0,
                    "long" => r.text.IndexOf("over " + r.over, StringComparison.OrdinalIgnoreCase) >= 0,
                    _ => false,
                };
                if (!consistent) ruleTextMismatch++;
            }
            for (int i = 0; i < sp.rules.Length; i++)
            for (int j = i + 1; j < sp.rules.Length; j++)
            {
                wirePairs++;
                bool overlap = false;
                for (int seed = 0; seed < 50 && !overlap; seed++)
                {
                    var w = new Wire(sp, seed, false);
                    foreach (var word in w.Words)
                        if (word.Part >= j && sp.rules[i].Covers(word.Key) && sp.rules[j].Covers(word.Key)) { overlap = true; break; }
                }
                if (overlap) wireOverlapPairs++;
            }
        }
        sb.AppendLine($"Wire rule text/predicate mismatches: {ruleTextMismatch}. Wire rule pairs that overlap on a word: {wireOverlapPairs}/{wirePairs}; pairs that contradict (one bans, one protects/keeps): 0 (no keep/allow rule kind exists).");
        // Rush overlapping orders with different trays.
        var rushConflicts = new List<string>();
        for (int d = 0; d < days; d++)
        {
            var day = tubes.days[d];
            int conflictCombos = 0, overlapCombos = 0;
            for (int seal = 0; seal < 3; seal++)
            for (int ti = 0; ti < day.topics.Length; ti++)
            foreach (int fee in new[] { 3, 9, 14, 27, 42, 64, 88 })
            foreach (bool damp in new[] { false, true })
            foreach (bool urgent in new[] { false, true })
            {
                var f = new Form(seal, day.topics[ti], fee, damp, urgent);
                var trays = new List<int>();
                for (int k = 0; k < day.orders.Length; k++)
                    if (day.orders[k].Covers(f)) trays.Add(day.orders[k].tray);
                if (trays.Count > 1)
                {
                    overlapCombos++;
                    if (trays.Distinct().Count() > 1) conflictCombos++;
                }
            }
            if (conflictCombos > 0) rushConflicts.Add($"day {d + 1}: {conflictCombos} of 420 form combinations covered by orders naming different trays ({overlapCombos} with multiple orders)");
        }
        sb.AppendLine($"Rush order overlaps with different trays (newest-wins resolves): {(rushConflicts.Count == 0 ? "none" : string.Join("; ", rushConflicts))}.");

        // Rule conflict in Wire: also check exact same-rule duplicates (redundant) and any rule that covers a word already covered by another.
        sb.AppendLine();

        // Table 1: by game/player/speed across all days with content.
        sb.AppendLine("== Overall by game, player, speed (all days with that game; 500 rounds per day cell) ==");
        sb.AppendLine("| Game | Speed | Player | Rounds | Grade 0/1/2 % | Jams/Floods per round | Aux per round | Time left (s) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        for (int g = 0; g < Games; g++)
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        {
            var total = new Agg();
            for (int d = 1; d <= days; d++)
            {
                var c = cells[g, d, s, pi];
                if (c == null) continue;
                total.Runs += c.Runs;
                for (int k = 0; k < 3; k++) total.G[k] += c.G[k];
                total.Jams += c.Jams; total.Aux += c.Aux; total.Right += c.Right; total.Wrong += c.Wrong; total.TimeLeft += c.TimeLeft;
            }
            if (total.Runs == 0) continue;
            sb.AppendLine($"| {gameNames[g]} | {speedNames[s]} | {Profiles[pi].Name} | {total.Runs} | {total.Split()} | {F(total.JamsPer, "0.00")} | {F(total.AuxPer, "0.00")} | {F(total.Left, "0.00")} |");
        }
        sb.AppendLine();

        // Table 2: by game/day/speed pooled across 5 players.
        sb.AppendLine("== By day and speed, pooled across the 5 players (2500 rounds per cell) ==");
        sb.AppendLine("| Game | Day | Std G0/G1/G2 % | Std jams/floods per round | Std left (s) | Rel G0/G1/G2 % | Rel jams/floods per round | Rel left (s) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        for (int g = 0; g < Games; g++)
        for (int d = 1; d <= days; d++)
        {
            if (g == 1 && air.For(d) == null) { sb.AppendLine($"| {gameNames[g]} | {d} | N/A | N/A | N/A | N/A | N/A | N/A |"); continue; }
            Agg tot(bool rel)
            {
                var t = new Agg();
                for (int pi = 0; pi < Profiles.Length; pi++)
                {
                    var c = cells[g, d, rel ? 1 : 0, pi];
                    t.Runs += c.Runs;
                    for (int k = 0; k < 3; k++) t.G[k] += c.G[k];
                    t.Jams += c.Jams; t.Aux += c.Aux; t.Right += c.Right; t.Wrong += c.Wrong; t.TimeLeft += c.TimeLeft;
                }
                return t;
            }
            var st = tot(false); var rl = tot(true);
            sb.AppendLine($"| {gameNames[g]} | {d} | {st.Split()} | {F(st.JamsPer, "0.00")} | {F(st.Left, "0.00")} | {rl.Split()} | {F(rl.JamsPer, "0.00")} | {F(rl.Left, "0.00")} |");
        }
        sb.AppendLine();

        // Table 3: full per-player per-day detail.
        sb.AppendLine("== Full detail by game, day, speed, player (500 rounds each) ==");
        sb.AppendLine("| Game | Day | Speed | Player | Grade 0/1/2 % | Jams/Floods per round | Aux per round | Right per round | Wrong per round | Time left (s) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        for (int g = 0; g < Games; g++)
        for (int d = 1; d <= days; d++)
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        {
            var c = cells[g, d, s, pi];
            if (c == null) continue;
            sb.AppendLine($"| {gameNames[g]} | {d} | {speedNames[s]} | {Profiles[pi].Name} | {c.Split()} | {F(c.JamsPer, "0.00")} | {F(c.AuxPer, "0.00")} | {F((double)c.Right / c.Runs, "0.00")} | {F((double)c.Wrong / c.Runs, "0.00")} | {F(c.Left, "0.00")} |");
        }
        sb.AppendLine();

        // Findings: average first-go, very slow relaxed, spikes.
        sb.AppendLine("== First-go check: Average player, standard speed, first scheduled day of each game ==");
        int[] firstDay = { 1, 2, 3 };
        for (int g = 0; g < Games; g++)
        {
            var c = cells[g, firstDay[g], 0, 2];
            double ge1 = c.Pct(1) + c.Pct(2);
            double ge2 = c.Pct(2);
            sb.AppendLine($"{gameNames[g]} day {firstDay[g]}: grade split {c.Split()} %, grade >=1 {F(ge1)}%, grade 2 {F(ge2)}%, jams/floods {F(c.JamsPer, "0.00")}/round, left {F(c.Left, "0.00")} s.");
        }
        sb.AppendLine();
        sb.AppendLine("== Very slow player: standard vs relaxed (all days pooled) ==");
        for (int g = 0; g < Games; g++)
        {
            var st = new Agg(); var rl = new Agg();
            for (int d = 1; d <= days; d++)
            for (int s = 0; s < 2; s++)
            {
                var c = cells[g, d, s, 0]; if (c == null) continue;
                var t = s == 0 ? st : rl;
                t.Runs += c.Runs; for (int k = 0; k < 3; k++) t.G[k] += c.G[k];
                t.Jams += c.Jams; t.Aux += c.Aux; t.Right += c.Right; t.Wrong += c.Wrong; t.TimeLeft += c.TimeLeft;
            }
            double ge1s = st.Pct(1) + st.Pct(2), ge1r = rl.Pct(1) + rl.Pct(2);
            sb.AppendLine($"{gameNames[g]}: standard {st.Split()} % (>=1 {F(ge1s)}%, jams/floods {F(st.JamsPer, "0.00")}/round, left {F(st.Left, "0.00")} s) -> relaxed {rl.Split()} % (>=1 {F(ge1r)}%, jams/floods {F(rl.JamsPer, "0.00")}/round, left {F(rl.Left, "0.00")} s).");
        }
        sb.AppendLine();

        // Difficulty spikes using Average player, standard: grade-2 rate and mean grade vs neighbours.
        sb.AppendLine("== Difficulty spikes: Average player, standard speed, day grade split vs mean of adjacent days ==");
        for (int g = 0; g < Games; g++)
        {
            var rows = new List<(int day, double g2, double mean, int g1plus, string split)>();
            for (int d = 1; d <= days; d++)
            {
                var c = cells[g, d, 0, 2];
                if (c == null) continue;
                double mean = (c.Pct(1) + 2 * c.Pct(2)) / 100.0;
                rows.Add((d, c.Pct(2), mean, (int)Math.Round(c.Pct(1) + c.Pct(2)), c.Split()));
            }
            sb.AppendLine($"{gameNames[g]}:");
            foreach (var r in rows)
            {
                var neigh = rows.Where(x => Math.Abs(x.day - r.day) == 1).ToList();
                double ng2 = neigh.Average(x => x.g2);
                double nmean = neigh.Average(x => x.mean);
                double dg2 = r.g2 - ng2;
                // Only call a spike when both neighbours exist or at an edge with a clear gap.
                bool spike = Math.Abs(dg2) >= 15.0;
                sb.AppendLine($"  day {r.day,2}: split {r.split}%, grade2 {F(r.g2)}%, neighbours' grade2 {F(ng2)}% (delta {(dg2 >= 0 ? "+" : "")}{F(dg2)}), mean grade {F(r.mean, "0.00")} vs {F(nmean, "0.00")}{(spike ? "  <-- SPIKE" : "")}");
            }
        }
        sb.AppendLine();

        // Spike scan across all day/speed/player cells whose grade-2 rate is not saturated.
        sb.AppendLine("== Spike scan across all game / player / speed cells (grade-2 rate vs mean of adjacent days, >= 12 percentage points) ==");
        var spikes = new List<(double delta, string text)>();
        for (int g = 0; g < Games; g++)
        for (int s = 0; s < 2; s++)
        for (int pi = 0; pi < Profiles.Length; pi++)
        for (int d = 1; d <= days; d++)
        {
            var c = cells[g, d, s, pi]; if (c == null) continue;
            double g2 = c.Pct(2);
            if (g2 < 3.0 || g2 > 97.0) continue;
            var neigh = new List<double>();
            for (int nd = d - 1; nd <= d + 1; nd += 2)
                if (nd >= 1 && nd <= days && cells[g, nd, s, pi] != null) neigh.Add(cells[g, nd, s, pi].Pct(2));
            if (neigh.Count == 0) continue;
            double delta = g2 - neigh.Average();
            if (Math.Abs(delta) >= 12.0)
                spikes.Add((delta, $"{gameNames[g]} {speedNames[s]} {Profiles[pi].Name} day {d}: grade2 {F(g2)}% vs neighbours {F(neigh.Average())}% (delta {(delta >= 0 ? "+" : "")}{F(delta)}), split {c.Split()}%"));
        }
        foreach (var sp in spikes.OrderByDescending(x => Math.Abs(x.delta)).Take(16))
            sb.AppendLine("  " + sp.text);
        if (spikes.Count == 0) sb.AppendLine("  none");
        sb.AppendLine();

        // Content difficulty features to explain spikes.
        sb.AppendLine("== Content load (for explaining spikes) ==");
        sb.AppendLine("Wire: average banned words over seeds 0..499, speech length, rule kinds/values.");
        for (int d = 2; d <= days; d++)
        {
            var sp = air.For(d);
            double banned = 0, len = 0;
            for (int seed = 0; seed < Runs; seed++)
            {
                var w = new Wire(sp, seed, false);
                len += w.Length;
                foreach (var word in w.Words) if (word.Banned) banned++;
            }
            string rules = string.Join(" | ", sp.rules.Select(r => r.kind == "long" ? $"long>{r.over}" : $"{r.kind}:{r.value}"));
            sb.AppendLine($"  day {d}: speech {F(len / Runs)} s, banned words {F(banned / Runs, "0.0")}, rules [{rules}]");
        }
        sb.AppendLine("Rush: standing orders and text word counts.");
        for (int d = 1; d <= days; d++)
        {
            var day = tubes.days[d - 1];
            sb.AppendLine($"  day {d}: " + string.Join(" | ", day.orders.Select(o => $"{o.kind}{(o.kind == "topic" ? ":" + o.value : o.kind == "seal" ? ":" + o.over : o.kind == "fee" ? ">" + o.over : "")}->{o.tray} ({Words(o.text)} words)")));
        }
        sb.AppendLine("Grievance: average visible words per turn (complaint + 3 refusals, seeds 0..499).");
        for (int d = 1; d <= days; d++)
        {
            var gd = grievances.For(d);
            double total = 0;
            for (int seed = 0; seed < Runs; seed++)
            {
                var g = new Grievance(gd, seed, false);
                for (int turn = 0; turn < Grievance.Count; turn++)
                {
                    // advance to the turn and count its text
                    if (g.Index < turn) { g.Tick(g.TurnLeft); }
                    if (g.Over) break;
                    total += Words(g.Complaint) + Words(g.Refusal(0)) + Words(g.Refusal(1)) + Words(g.Refusal(2));
                    g.Tick(g.TurnLeft);
                }
            }
            sb.AppendLine($"  day {d}: {F(total / (Runs * Grievance.Count), "0.0")} words/turn");
        }
        sb.AppendLine();

        // Grievance timing probe table.
        sb.AppendLine("== Grievance timing probe: grade >=1 % / grade 2 % for total Length values ==");
        sb.AppendLine("Same human draws and text; only the uniform turn length changes (turn = Length/6, ReadTime = 15% of turn). All 10 days x 500 seeds.");
        sb.AppendLine("| Length (s) | Turn (s) | VerySlow | Slow | Average | Quick | Expert |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        foreach (int len in new[] { 40, 60, 72, 84, 96, 108, 120, 132 })
        {
            var cellsP = new string[Profiles.Length];
            for (int pi = 0; pi < Profiles.Length; pi++)
            {
                int ge1 = 0, g2 = 0, total = 0;
                for (int di = 1; di <= days; di++)
                {
                    var gd = grievances.For(di);
                    for (int seed = 0; seed < Runs; seed++)
                    {
                        var rng = RoundRng(seed, di, 2, false, pi, 7);
                        int grade = ProbeGrievanceGrade(gd, seed, Profiles[pi], rng, len / (double)Grievance.Count);
                        if (grade >= 1) ge1++;
                        if (grade == 2) g2++;
                        total++;
                    }
                }
                cellsP[pi] = $"{F(100.0 * ge1 / total)} / {F(100.0 * g2 / total)}";
            }
            sb.AppendLine($"| {len} | {F(len / (double)Grievance.Count, "0.00")} | {string.Join(" | ", cellsP)} |");
        }
        sb.AppendLine();

        // Explicit design numbers (not findings from simulation): lengths/thresholds in source.
        sb.AppendLine("== Source timing constants ==");
        sb.AppendLine("Rush: Length 40 s standard / 60 s relaxed; due starts 0.6 s then every 2.2-1.05*u s standard (3.3 s relaxed); arrivals at 0.19/0.44/0.70 of Length; Grade 2 accuracy>=85%, Jams=0, Right>=14 std (>=9 rel); Grade 1 accuracy>=60%, Right>=8 std (>=5 rel).");
        sb.AppendLine("Wire: Part 0 at 1.6 s, gap between parts 1.9 s standard (2.85 s relaxed), word length .2+.052*letters standard (x1.5 relaxed); Cut window Early .2 s, Late .24 s; flood every 4 slips, Standby 1.7 s; Grade 2 accuracy>=85%, Jams=0; Grade 1 accuracy>=60%.");
        sb.AppendLine("Grievance: Length 40 s standard / 60 s relaxed; each turn Length/6 (6.67 / 10 s); ReadTime 15% of turn (.6 / 1.5 s); Grade 2 Right>=5 and all 3 lanes Refused; Grade 1 Right>=4 and all 3 lanes Refused.");
        Console.Write(sb.ToString());
    }
}
