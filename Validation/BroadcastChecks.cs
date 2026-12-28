using System.Text.Json;
using Veyr;

// D47 fair broadcast: Wire lead-in/gap pair, RuleAge and broadcast length checks.
static class BroadcastChecks
{
    static readonly JsonSerializerOptions Opt = new() { IncludeFields = true };
    static int checks;
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("BroadcastChecks: " + what); }

    static void TickWithCuts(Wire w, float seconds)
    {
        while (seconds > 1e-6f && !w.Over)
        {
            float step = Math.Min(0.02f, seconds);
            w.Tick(step); seconds -= step;
            if (w.Over) break;
            var cur = w.Current;
            if (cur != null && cur.Banned && !cur.Cut && !cur.Slipped) w.Cut();
        }
    }

    public static void Run()
    {
        var air = JsonSerializer.Deserialize<AirBook>(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Speeches.json"), Opt);
        air.Validate(10);
        Require(Wire.DefaultLead == 3.3f && Wire.DefaultGap == 3.3f, $"Wire default pair changed: {Wire.DefaultLead}/{Wire.DefaultGap}");
        foreach (var sp in air.speeches)
        for (int seed = 0; seed < 5; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            float slow = relaxed ? 1.5f : 1f;
            var probe = new Wire(sp, seed, relaxed);
            var first = new float[3];
            for (int k = 0; k < 3; k++) first[k] = probe.Words.First(x => x.Part == k).At;
            var w = new Wire(sp, seed, relaxed);
            for (int k = 1; k < 3; k++)
            {
                float reveal = first[k] - Wire.DefaultLead * slow;
                // before the reveal, the rule is not active yet
                if (reveal - 0.02f > w.Elapsed) TickWithCuts(w, reveal - 0.02f - w.Elapsed);
                Require(w.Rules == k, $"day {sp.day} seed {seed} relaxed={relaxed}: Rules {w.Rules} before rule {k} reveal at {reveal}");
                TickWithCuts(w, 0.04f); // cross the reveal by up to 0.02
                Require(w.Rules >= k + 1, $"day {sp.day} seed {seed} relaxed={relaxed}: rule {k} not active after reveal {reveal} (elapsed {w.Elapsed})");
                int r = w.Rules;
                float expected = w.Elapsed - (first[r - 1] - Wire.DefaultLead * slow);
                Require(Math.Abs(w.RuleAge - expected) < 0.002f, $"day {sp.day} seed {seed} relaxed={relaxed}: RuleAge {w.RuleAge} != {expected}");
                // 3.4 s highlight window is driven by RuleAge: still fresh just before, stale just after.
                TickWithCuts(w, 1.0f);
                r = w.Rules;
                expected = w.Elapsed - (first[r - 1] - Wire.DefaultLead * slow);
                Require(Math.Abs(w.RuleAge - expected) < 0.002f, $"day {sp.day} seed {seed} relaxed={relaxed}: RuleAge {w.RuleAge} != {expected} after 1 s");
            }
        }
        // Length gained by the chosen pair: 2 * (3.3 - 1.9) = 2.8 s standard, 4.2 s relaxed, on every day/seed.
        for (int d = 2; d <= 10; d++)
        for (int seed = 0; seed < 5; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            float before = new Wire(air.For(d), seed, relaxed, 1.5f, 1.9f).Length;
            float after = new Wire(air.For(d), seed, relaxed).Length;
            float gain = relaxed ? 4.2f : 2.8f;
            Require(Math.Abs(after - before - gain) < 0.002f, $"day {d} seed {seed} relaxed={relaxed}: length gain {after - before:F3} != {gain}");
        }
        Console.WriteLine($"PASS fair broadcast: {checks} checks (Wire 3.3/3.3 lead/gap, RuleAge at every reveal, +2.8 s standard / +4.2 s relaxed)");
    }
}
