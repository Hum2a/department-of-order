using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

namespace GuardLab;

// Exact copy of the pre-guard Rush clock (D53-cut-signs) for before/after measurement only.
sealed class OldRush
{
    public const int Capacity = 6;
    const float Grace = 1.1f;
    static readonly int[] fees = { 3, 9, 14, 27, 42, 64, 88 };
    static readonly float[] arrivals = { .19f, .44f, .7f };
    readonly TubeDay day;
    readonly Random rng;
    readonly bool relaxed;
    float due = .6f;
    public readonly List<Form> Queue = new List<Form>();
    public int Spawns;
    public float Length => relaxed ? 60 : 40;
    public float Elapsed { get; private set; }
    public float Left => Math.Max(0, Length - Elapsed);
    public bool Over => Elapsed >= Length;
    public int Right { get; private set; }
    public int Wrong { get; private set; }
    public int Streak { get; private set; }
    public int Best { get; private set; }
    public int Jams { get; private set; }
    public int Orders { get; private set; }
    public int Grade => Accuracy >= .85f && Jams == 0 && Right >= (relaxed ? 9 : 14) ? 2 : Accuracy >= .6f && Right >= (relaxed ? 5 : 8) ? 1 : 0;
    float Accuracy => Right + Wrong == 0 ? 0 : (float)Right / (Right + Wrong);
    public OldRush(TubeDay day, int seed, bool relaxed = false)
    {
        this.day = day; this.relaxed = relaxed; rng = new Random(seed); Add(); Add();
    }
    int Tray(Form f, int count)
    {
        for (int i = count - 1; i >= 0; i--) if (day.orders[i].Covers(f)) return day.orders[i].tray;
        return f.Seal;
    }
    public int Tray(Form f) => Tray(f, Orders);
    void Add()
    {
        Form f = default;
        for (int tries = 0; tries < 12; tries++)
        {
            f = new Form(rng.Next(3), day.topics[rng.Next(5)], fees[rng.Next(fees.Length)], rng.Next(5) == 0, rng.Next(5) == 0);
            if (Orders == 0 || Newest() == null || rng.Next(2) == 0 || Newest().Covers(f)) break;
        }
        Queue.Add(f); Spawns++;
    }
    TubeOrder Newest() => Orders == 0 ? null : day.orders[Orders - 1];
    public bool Tick(float dt)
    {
        if (Over) return false;
        Elapsed = Math.Min(Length, Elapsed + dt);
        if (Over) return false;
        while (Orders < day.orders.Length && Elapsed >= arrivals[Orders] * Length) Orders++;
        if (Queue.Count == 0) due = Math.Min(due, .12f);
        due -= dt;
        if (due > 0) return false;
        float u = Elapsed / Length;
        due = relaxed ? 3.3f : 2.2f - 1.05f * u;
        if (Queue.Count < Capacity) { Add(); return false; }
        var keep = Queue[0]; Queue.Clear(); Queue.Add(keep);
        Jams++; Streak = 0; return true;
    }
    public bool Sort(int tray)
    {
        if (Over || Queue.Count == 0) return false;
        var f = Queue[0]; Queue.RemoveAt(0);
        float age = Orders == 0 ? 99 : Elapsed - arrivals[Orders - 1] * Length;
        bool ok = tray == Tray(f) || (age < Grace && tray == Tray(f, Orders - 1));
        if (ok) { Right++; Streak++; Best = Math.Max(Best, Streak); } else { Wrong++; Streak = 0; }
        return ok;
    }
}

sealed class Profile
{
    public string Name; public double RtMean, RtSd, Wpm, Misread, ChangeLag;
}

static class Program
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
    static readonly Profile[] Profiles =
    {
        new() { Name = "VerySlow", RtMean = .75, RtSd = .20, Wpm = 100, Misread = .20, ChangeLag = .80 },
        new() { Name = "Slow", RtMean = .56, RtSd = .15, Wpm = 145, Misread = .14, ChangeLag = .60 },
        new() { Name = "Average", RtMean = .40, RtSd = .11, Wpm = 200, Misread = .08, ChangeLag = .40 },
        new() { Name = "Quick", RtMean = .29, RtSd = .075, Wpm = 270, Misread = .05, ChangeLag = .25 },
        new() { Name = "Expert", RtMean = .21, RtSd = .045, Wpm = 360, Misread = .02, ChangeLag = .12 },
    };
    static int Words(string text) { int n = 0; bool w = false; foreach (char c in text) { if (char.IsLetterOrDigit(c)) { if (!w) { n++; w = true; } } else w = false; } return n; }
    static double DrawRt(Random rng, Profile p)
    {
        double u1 = 1.0 - rng.NextDouble(), u2 = rng.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        return Math.Clamp(p.RtMean + p.RtSd * z, 0.08, 2.5);
    }
    static int Hash(int a, int b, int c) => unchecked(a * 73856093 ^ b * 19349663 ^ c * 83492791);

    interface IRush
    {
        void Tick(float dt); bool Over { get; } float Elapsed { get; } int Orders { get; } List<Form> Queue { get; }
        bool Sort(int tray); int Tray(Form f); int Jams { get; } int Grade { get; } float Length { get; } int Right { get; } int Wrong { get; }
    }
    sealed class NewWrap : IRush
    {
        public readonly Rush R; public NewWrap(Rush r) { R = r; }
        public void Tick(float dt) => R.Tick(dt);
        public bool Over => R.Over; public float Elapsed => R.Elapsed; public int Orders => R.Orders; public List<Form> Queue => R.Queue;
        public bool Sort(int tray) => R.Sort(tray); public int Tray(Form f) => R.Tray(f); public int Jams => R.Jams; public int Grade => R.Grade; public float Length => R.Length; public int Right => R.Right; public int Wrong => R.Wrong;
    }
    sealed class OldWrap : IRush
    {
        public readonly OldRush R; public OldWrap(OldRush r) { R = r; }
        public void Tick(float dt) => R.Tick(dt);
        public bool Over => R.Over; public float Elapsed => R.Elapsed; public int Orders => R.Orders; public List<Form> Queue => R.Queue;
        public bool Sort(int tray) => R.Sort(tray); public int Tray(Form f) => R.Tray(f); public int Jams => R.Jams; public int Grade => R.Grade; public float Length => R.Length; public int Right => R.Right; public int Wrong => R.Wrong;
    }

    static (int grade, int jams, int right, int wrong) HumanRush(IRush r, TubeDay day, Profile p, Random rng, float dt)
    {
        int orderCount = day.orders.Length;
        var orderKnown = new bool[orderCount];
        var orderReady = new float[orderCount];
        int seenOrders = 0; bool pending = false; int pendingTray = 0; float pendingFinish = 0, availableAt = 0;
        double wps = p.Wpm / 60.0;
        while (!r.Over)
        {
            r.Tick(dt);
            while (seenOrders < r.Orders)
            {
                int k = seenOrders++;
                orderKnown[k] = rng.NextDouble() >= p.Misread;
                orderReady[k] = r.Elapsed + (float)(Words(day.orders[k].text) / wps) + (float)p.ChangeLag;
                if (orderReady[k] > availableAt) availableAt = orderReady[k];
                if (availableAt < r.Elapsed) availableAt = r.Elapsed;
            }
            if (r.Over) break;
            if (pending && r.Elapsed + 1e-4f >= pendingFinish)
            {
                if (r.Queue.Count > 0) r.Sort(pendingTray);
                pending = false;
            }
            if (!pending && r.Queue.Count > 0 && r.Elapsed + 1e-4f >= availableAt)
            {
                var f = r.Queue[0];
                int tray = f.Seal;
                for (int k = seenOrders - 1; k >= 0; k--)
                    if (orderKnown[k] && orderReady[k] <= r.Elapsed + 1e-4f && day.orders[k].Covers(f)) { tray = day.orders[k].tray; break; }
                int words = 2 + (f.Damp ? 1 : 0) + (f.Urgent ? 1 : 0);
                pendingTray = tray;
                pendingFinish = r.Elapsed + (float)(words / wps) + (float)DrawRt(rng, p);
                pending = true;
            }
        }
        return (r.Grade, r.Jams, r.Right, r.Wrong);
    }

    static string Sig<T>(T r) where T : IRush
        => $"{r.Elapsed.ToString("0.######", Inv)}|{r.Over}|{r.Orders}|{r.Queue.Count}|{string.Join(";", r.Queue.ConvertAll(f => $"{f.Seal},{f.Topic},{f.Fee},{(f.Damp ? 1 : 0)},{(f.Urgent ? 1 : 0)}"))}|{r.Jams}|{r.Right}|{r.Wrong}|{r.Grade}";

    static List<float> Schedule(float dt, float length, bool oneStep = false)
    {
        var list = new List<float>();
        if (oneStep) { list.Add(length); return list; }
        double sum = 0;
        while (sum < length - 1e-6)
        {
            float step = dt;
            if (sum + step > length) step = (float)(length - sum);
            if (step <= 0) break;
            list.Add(step); sum += step;
        }
        // one tiny final frame so every float sum reaches the clamp
        list.Add(0.01f);
        return list;
    }

    static List<float> Irregular(float length, int seed)
    {
        var rng = new Random(seed); var list = new List<float>(); double sum = 0;
        while (sum < length)
        {
            float step = 0.001f + (float)rng.NextDouble() * 0.45f;
            if (sum + step > length) step = (float)(length - sum);
            if (step <= 0) break;
            list.Add(step); sum += step;
        }
        list.Add(0.01f);
        return list;
    }

    static void Main()
    {
        var sb = new StringBuilder();
        var book = JsonSerializer.Deserialize<Book>(File.ReadAllText(Res("Docket.json")), JsonOpts);
        var tubes = JsonSerializer.Deserialize<TubeBook>(File.ReadAllText(Res("Tubes.json")), JsonOpts);
        sb.AppendLine("GuardLab - Rush guards, frame invariance and 60 fps difficulty comparison");
        sb.AppendLine();
        // 1. New Rush: same final state at every frame schedule (idle), all days x seeds 0..4 x speeds x relaxed.
        var schedules = new List<(string name, Func<float, List<float>> make)>
        {
            ("0.001", t => Schedule(0.001f, t)), ("1/60", t => Schedule(1f / 60f, t)), ("0.02", t => Schedule(0.02f, t)),
            ("0.05", t => Schedule(0.05f, t)), ("0.25", t => Schedule(0.25f, t)), ("1.0", t => Schedule(1f, t)),
            ("10", t => Schedule(10f, t)), ("irregular", t => Irregular(t, 4242)), ("one step", t => Schedule(0, t, true)),
        };
        int totalCases = 0, diffCases = 0;
        foreach (var (name, _) in schedules.Skip(1))
        {
            int diff = 0;
            for (int d = 0; d < tubes.days.Length; d++)
            for (int seed = 0; seed < 5; seed++)
            foreach (bool relaxed in new[] { false, true })
            {
                string Run(Func<float, List<float>> make)
                {
                    var r = new Rush(tubes.days[d], seed, relaxed);
                    foreach (float dt in make(relaxed ? 60f : 40f)) r.Tick(dt);
                    return Sig(new NewWrap(r));
                }
                string reference = Run(schedules.First(s => s.name == "0.02").make);
                string sig = Run(schedules.First(s => s.name == name).make);
                if (sig != reference) { diff++; if (diff == 1 && d == 0 && seed == 0 && !relaxed) sb.AppendLine($"  first diff {name}: {sig} vs {reference}"); }
            }
            sb.AppendLine($"New Rush idle schedule {name}: {diff}/100 differ from 0.02");
            totalCases += 100; diffCases += diff;
        }
        sb.AppendLine();
        // 2. Old vs new at 60 fps: idle comparison over all days x seeds 0..499 x both speeds.
        int rounds = 0, jamSame = 0, queueSame = 0, ordersSame = 0, exactSame = 0, spawnSame = 0;
        long oldJams = 0, newJams = 0, oldSpawns = 0, newSpawns = 0; double oldJ = 0, newJ = 0;
        var oldJList = new List<int>(); var newJList = new List<int>(); int maxJ = 0;
        for (int d = 0; d < tubes.days.Length; d++)
        for (int seed = 0; seed < 500; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            var o = new OldRush(tubes.days[d], seed, relaxed);
            var n = new Rush(tubes.days[d], seed, relaxed);
            var rngO = new Random(Hash(seed, d, relaxed ? 1 : 0));
            var rngN = new Random(Hash(seed, d, relaxed ? 1 : 0));
            // Idle tick: no player input.
            float dt = 1f / 60f;
            while (!o.Over) o.Tick(dt);
            while (!n.Over) n.Tick(dt);
            rounds++; oldJ += o.Jams; newJ += n.Jams; oldSpawns += o.Spawns; newSpawns += n.Spawned;
            jamSame += o.Jams == n.Jams ? 1 : 0;
            spawnSame += o.Spawns == n.Spawned ? 1 : 0;
            ordersSame += o.Orders == n.Orders ? 1 : 0;
            bool qSame = o.Queue.Count == n.Queue.Count;
            if (qSame) for (int i = 0; i < o.Queue.Count; i++) qSame &= SameForm(o.Queue[i], n.Queue[i]);
            queueSame += qSame ? 1 : 0;
            bool exact = o.Jams == n.Jams && o.Orders == n.Orders && qSame;
            exactSame += exact ? 1 : 0;
            maxJ = Math.Max(maxJ, o.Jams);
        }
        sb.AppendLine($"60 fps idle comparison (10 days x 500 seeds x 2 speeds = {rounds} rounds):");
        sb.AppendLine($"  Old Rush: avg jams {oldJ / rounds:F4}, total jams {oldJ:F0}, avg spawns incl. initial 2 {oldSpawns / (double)rounds:F4}");
        sb.AppendLine($"  New Rush: avg jams {newJ / rounds:F4}, total jams {newJ:F0}, avg spawns incl. initial 2 {newSpawns / (double)rounds:F4}");
        sb.AppendLine($"  Same Jams {jamSame}/{rounds} ({100.0 * jamSame / rounds:F2}%), same Spawns {spawnSame}/{rounds} ({100.0 * spawnSame / rounds:F2}%), same Orders {ordersSame}/{rounds}, same final Queue {queueSame}/{rounds}, exact idle state {exactSame}/{rounds}.");
        foreach (bool rel in new[] { false, true })
        {
            double os = 0, ns = 0, oj2 = 0, nj2 = 0; int cnt = 0;
            for (int d = 0; d < tubes.days.Length; d++)
            for (int seed = 0; seed < 500; seed++)
            {
                var o = new OldRush(tubes.days[d], seed, rel); while (!o.Over) o.Tick(1f / 60f);
                var n = new Rush(tubes.days[d], seed, rel); while (!n.Over) n.Tick(1f / 60f);
                os += o.Spawns; ns += n.Spawned; oj2 += o.Jams; nj2 += n.Jams; cnt++;
            }
            sb.AppendLine($"    {(rel ? "relaxed" : "standard")}: old avg spawns {os / cnt:F4} jams {oj2 / cnt:F4}; new avg spawns {ns / cnt:F4} jams {nj2 / cnt:F4}");
        }
        sb.AppendLine();
        // 3. 60 fps human profiles: grade split old vs new across all days, seeds 0..99, both speeds, 5 profiles.
        sb.AppendLine("60 fps human profiles (DutyLab assumptions), old Rush vs new Rush; 10 days x 100 seeds x 2 speeds = 2,000 rounds per profile:");
        sb.AppendLine("| Profile | Old grade 0/1/2 % | New grade 0/1/2 % | Old avg jams | New avg jams | Old avg right | New avg right |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var p in Profiles)
        {
            int[] og = new int[3], ng = new int[3];
            double oj = 0, nj = 0, or = 0, nr = 0; int cnt = 0;
            for (int d = 0; d < tubes.days.Length; d++)
            for (int seed = 0; seed < 100; seed++)
            foreach (bool relaxed in new[] { false, true })
            {
                var ro = new OldWrap(new OldRush(tubes.days[d], seed, relaxed));
                var rn = new NewWrap(new Rush(tubes.days[d], seed, relaxed));
                int pi = Array.IndexOf(Profiles, p);
                var ho = HumanRush(ro, tubes.days[d], p, new Random(Hash(seed, d, pi * 2 + (relaxed ? 1 : 0))), 1f / 60f);
                var hn = HumanRush(rn, tubes.days[d], p, new Random(Hash(seed, d, pi * 2 + (relaxed ? 1 : 0))), 1f / 60f);
                og[ho.grade]++; ng[hn.grade]++; oj += ho.jams; nj += hn.jams; or += ho.right; nr += hn.right; cnt++;
            }
            sb.AppendLine($"| {p.Name} | {Pct(og, cnt)} | {Pct(ng, cnt)} | {oj / cnt:F2} | {nj / cnt:F2} | {or / cnt:F1} | {nr / cnt:F1} |");
        }
        sb.AppendLine();
        // 4. Fixed-cadence hand at 60 fps old vs new (one sort every N seconds, always right tray).
        sb.AppendLine("60 fps fixed-cadence hand (sorts the right tray every N seconds), old vs new, all days x 200 seeds x both speeds = 4,000 rounds per cadence:");
        sb.AppendLine("| Cadence (s) | Old grade 0/1/2 % | New grade 0/1/2 % | Old avg jams | New avg jams |");
        sb.AppendLine("|---|---|---|---|---|");
        foreach (float cadence in new[] { 1.7f, 2.2f, 2.8f, 3.4f, 4.2f, 5.5f })
        {
            int[] og = new int[3], ng = new int[3]; double oj = 0, nj = 0; int cnt = 0;
            for (int d = 0; d < tubes.days.Length; d++)
            for (int seed = 0; seed < 200; seed++)
            foreach (bool relaxed in new[] { false, true })
            {
                foreach (bool old in new[] { true, false })
                {
                    IRush r = old ? new OldWrap(new OldRush(tubes.days[d], seed, relaxed)) : new NewWrap(new Rush(tubes.days[d], seed, relaxed));
                    float next = 0; float dt = 1f / 60f;
                    while (!r.Over)
                    {
                        r.Tick(dt);
                        if (r.Over) break;
                        if (r.Elapsed + 1e-4f >= next && r.Queue.Count > 0)
                        {
                            r.Sort(r.Tray(r.Queue[0]));
                            next = r.Elapsed + cadence;
                        }
                    }
                    if (old) { og[r.Grade]++; oj += r.Jams; } else { ng[r.Grade]++; nj += r.Jams; }
                }
                cnt++;
            }
            sb.AppendLine($"| {cadence.ToString("0.00", Inv)} | {Pct(og, cnt)} | {Pct(ng, cnt)} | {oj / cnt:F2} | {nj / cnt:F2} |");
        }
        sb.AppendLine();
        // 5. Guards before/after table values.
        sb.AppendLine("Guard probe (day 1 Rush seed 0; Wire day 2 seed 0; Grievance day 1 seed 0):");
        var rNaN = new Rush(tubes.days[0], 0, false); rNaN.Tick(float.NaN);
        var rInf = new Rush(tubes.days[0], 0, false); bool inf = rInf.Tick(float.PositiveInfinity);
        var rNeg = new Rush(tubes.days[0], 0, false); bool neg = rNeg.Tick(-0.5f);
        var rZero = new Rush(tubes.days[0], 0, false); bool zero = rZero.Tick(0f);
        sb.AppendLine($"  Rush: Tick(NaN) -> Elapsed {rNaN.Elapsed}; Tick(+Inf) returns {inf}, Elapsed {rInf.Elapsed}; Tick(-0.5) returns {neg}, Elapsed {rNeg.Elapsed}; Tick(0) returns {zero}, Elapsed {rZero.Elapsed}");
        var air = JsonSerializer.Deserialize<AirBook>(File.ReadAllText(Res("Speeches.json")), JsonOpts);
        var wNaN = new Wire(air.speeches[0], 0, false); wNaN.Tick(float.NaN);
        var wInf = new Wire(air.speeches[0], 0, false); bool winf = wInf.Tick(float.PositiveInfinity);
        var wNeg = new Wire(air.speeches[0], 0, false); bool wneg = wNeg.Tick(-0.5f);
        var wZero = new Wire(air.speeches[0], 0, false); bool wzero = wZero.Tick(0f);
        sb.AppendLine($"  Wire: Tick(NaN) -> Elapsed {wNaN.Elapsed}; Tick(+Inf) returns {winf}, Elapsed {wInf.Elapsed}; Tick(-0.5) returns {wneg}, Elapsed {wNeg.Elapsed}; Tick(0) returns {wzero}, Elapsed {wZero.Elapsed}");
        var griev = JsonSerializer.Deserialize<GrievanceBook>(File.ReadAllText(Res("Grievances.json")), JsonOpts);
        var g = new Grievance(griev.days[0], 0, false);
        sb.AppendLine($"  Grievance: Tick(NaN/+Inf/-0.5/0) returns {g.Tick(float.NaN)}/{g.Tick(float.PositiveInfinity)}/{g.Tick(-0.5f)}/{g.Tick(0f)}, Elapsed {g.Elapsed}");
        Console.Write(sb.ToString());
    }
    static bool SameForm(Form a, Form b) => a.Seal == b.Seal && a.Topic == b.Topic && a.Fee == b.Fee && a.Damp == b.Damp && a.Urgent == b.Urgent;
    static string Pct(int[] c, int n) => $"{100.0 * c[0] / n:F1}/{100.0 * c[1] / n:F1}/{100.0 * c[2] / n:F1}";
}
