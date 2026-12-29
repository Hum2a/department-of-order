using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// D77: petty citations. Earned across all four endings from signed campaigns, a tiny separate file, no saves touched.
static class CitationChecks
{
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    static int checks;
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("CitationChecks: " + what); }

    static string Norm(string s) => Regex.Replace((s ?? "").ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
    static string[] Shingles(string s, int n = 6)
    {
        var w = Norm(s).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var list = new List<string>();
        for (int i = 0; i + n <= w.Length; i++) list.Add(string.Join(" ", w, i, n));
        return list.ToArray();
    }

    public static void Run(Book book)
    {
        Citations.Validate();
        Require(Citations.All.Length == 36, "expected 36 citations");
        Require(Citations.All.Select(c => c.kind).GroupBy(k => k).All(g => g.Count() == 12), "12 citations per kind");
        var rng = new Random(7717);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var final = Citations.All.Where(c => !Achievements.OnTheDay(c.id)).ToArray();
        foreach (var c in final) counts[c.id] = 0;
        const int campaigns = 4000;
        Shift replaySample = null;
        for (int i = 0; i < campaigns; i++)
        {
            var s = Finish(book, new Shift(1000 + i), rng);
            if (replaySample == null) replaySample = s;
            foreach (var id in Citations.Earned(book, s)) counts[id]++;
        }
        int min = counts.Values.Min(), max = counts.Values.Max();
        Require(min > 0, "a citation is never earned");
        Require(max < campaigns, "a citation is earned by everyone");
        Require(max < campaigns * 0.85, "a citation comes to more than 85% of random campaigns");
        foreach (var c in final)
        {
            int pct = (int)Math.Round(100.0 * counts[c.id] / campaigns);
            Require(pct >= 1, c.id + " below 1%");
        }
        // Strong repeated patterns must still be possible: deterministic seed hands/ledger campaign.
        var replay = Office.Replay(book, replaySample.Seed, replaySample.Tape);
        Require(Citations.Earned(book, replay).SequenceEqual(Citations.Earned(book, replaySample)), "citations differ after replay");
        // Old/legacy save path still evaluates without throwing and earns at least something across a small batch.
        int legacyEarned = 0;
        for (int i = 0; i < 64; i++)
        {
            var l = Finish(book, new Shift(3000 + i, true), rng);
            legacyEarned += Citations.Earned(book, l).Length;
        }
        Require(legacyEarned > 0, "legacy/old save path earned no citations at all");

        // Text does not repeat the script or itself.
        var script = new HashSet<string>(StringComparer.Ordinal);
        foreach (var path in new[] { "Assets/DepartmentOfOrder/Content/Resources/Lines.json", "Assets/DepartmentOfOrder/Content/Resources/Phrases.json" })
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            void Walk(JsonElement e)
            {
                if (e.ValueKind == JsonValueKind.Object) foreach (var p in e.EnumerateObject()) Walk(p.Value);
                else if (e.ValueKind == JsonValueKind.Array) foreach (var x in e.EnumerateArray()) Walk(x);
                else if (e.ValueKind == JsonValueKind.String) foreach (var sh in Shingles(e.GetString() ?? "")) script.Add(sh);
            }
            Walk(doc.RootElement);
        }
        var own = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in Citations.All)
            foreach (var text in new[] { c.title, c.reason, c.hint })
            {
                Require(!string.IsNullOrWhiteSpace(text) && text.IndexOfAny(new[] { '\r', '\n', '\t' }) < 0, "bad text on " + c.id);
                foreach (var sh in Shingles(text)) Require(script.Add(sh), $"citation {c.id} repeats script words: {sh}");
                Require(own.Add(Norm(text)), $"citation {c.id} repeats its own wording: {text}");
            }

        // Store: missing, duplicates, unknown ids, damaged file and unwritable path never harm a save.
        string dir = Path.Combine(Path.GetTempPath(), "d77-citations-" + Guid.NewGuid().ToString("N"));
        string file = Path.Combine(dir, "citations.json");
        try
        {
            Require(CitationStore.Load(file).Length == 0, "missing citation file should read empty");
            var fresh = new Shift(391);
            var sample = replaySample;
            var earned = Citations.Earned(book, sample);
            Require(earned.Length > 0, "sample campaign earned nothing");
            var gained = CitationStore.Award(file, book, sample);
            Require(gained.Length == earned.Length, "Award should return this campaign's new ids");
            var after = CitationStore.Load(file);
            Require(after.SequenceEqual(earned.OrderBy(x => x, StringComparer.Ordinal)), "saved citations differ");
            CitationStore.Award(file, book, sample);
            Require(CitationStore.Load(file).Length == after.Length, "re-award duplicated citations");
            File.WriteAllText(file, "{ this is not json");
            Require(CitationStore.Load(file).Length == 0, "damaged citation file should read empty, not throw");
            Require(CitationStore.Award(file, book, sample).Length == earned.Length, "Award should recover a damaged file");
            Require(File.Exists(file) && CitationStore.Load(file).Length == earned.Length, "recovered file missing citations");
            File.WriteAllText(file, "{\"version\":1,\"earned\":[\"not-a-citation\",\"queue-theory\",\"queue-theory\"]}");
            Require(CitationStore.Load(file).SequenceEqual(new[] { "queue-theory" }), "store should drop unknowns and duplicates");
            Require(!CitationStore.Save("", earned), "empty path should fail quietly");
            Require(!CitationStore.Save(Path.Combine(file, "child", "x.json"), earned), "unwritable path should fail quietly");
        }
        finally { try { if (Directory.Exists(dir)) Directory.Delete(dir, true); } catch (Exception) { } }

        Console.WriteLine("Citation frequency over " + campaigns + " seeded random campaigns (legal choices only):");
        foreach (var kind in new[] { "natural", "approach", "curious" })
        {
            var row = final.Where(c => c.kind == kind).Select(c => $"{c.id} {Math.Round(100.0 * counts[c.id] / campaigns, 1)}%");
            Console.WriteLine("  " + kind + ": " + string.Join(", ", row));
        }
        Console.WriteLine($"PASS citations: 36 petty citations (12 of each kind, 12 given on the day); frequencies {Math.Round(100.0 * min / campaigns, 1)}%-{Math.Round(100.0 * max / campaigns, 1)}%, none impossible and none for everyone; 64 legacy/old-rule campaigns evaluated; replay identical; store handles missing, damaged, duplicate, unknown and unwritable cases; no 6-word overlap with the script");
        Console.WriteLine($"PASS citation checks: {checks} assertions");
    }

    static Shift Finish(Book book, Shift s, Random rng)
    {
        for (int day = 1; day <= book.DayCount; day++)
        {
            if (s.Signed) { var next = Office.Advance(book, s, new StartShift(day)); if (!next.Accepted) break; s = next.State; }
            while (!s.Signed)
            {
                var c = book.cards[s.Position];
                var legal = new List<Shift>();
                for (int k = 0; k < c.options.Length; k++)
                {
                    var r = Office.File(book, s, new FileDecision(c.id, k));
                    if (r.Accepted) legal.Add(r.State);
                }
                if (legal.Count == 0) break;
                s = legal[rng.Next(legal.Count)];
            }
        }
        return s;
    }
}
