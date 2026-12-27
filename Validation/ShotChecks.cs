using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// D57 round 7: the three remaining finales as one shot file, checked without Unity.
// Also re-proves ShotLab on the Ascension fixture: the four faults already seen in real evidence must be reported.
static class ShotChecks
{
    const string ShotPath = "Assets/DepartmentOfOrder/Content/Resources/Shots.json";
    const string LinePath = "Assets/DepartmentOfOrder/Content/Resources/Lines.json";
    const string AscensionPath = "tools/ShotLab/Ascension.shots.json";
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    static int checks;

    static void Require(bool ok, string what)
    {
        checks++;
        if (!ok) throw new Exception("ShotChecks: " + what);
    }

    static ShotBook Load(string path) =>
        JsonSerializer.Deserialize<ShotBook>(File.ReadAllText(path), Json)
        ?? throw new Exception("ShotChecks: empty shot book " + path);

    public static void Run(Book docket)
    {
        var lines = JsonDocument.Parse(File.ReadAllText(LinePath)).RootElement;
        var existing = new Dictionary<string, (string speaker, string text)>(StringComparer.Ordinal);
        foreach (var line in lines.GetProperty("lines").EnumerateArray())
            existing[line.GetProperty("id").GetString()!] = (line.GetProperty("speaker").GetString()!, line.GetProperty("text").GetString()!);
        var cast = new HashSet<string>(lines.GetProperty("cast").EnumerateArray().Select(c => c.GetProperty("name").GetString()!), StringComparer.Ordinal);

        var book = Load(ShotPath);
        book.Validate(docket);
        Require(book.endings.Length == 3, "the shot file should hold the three new endings only");
        var ids = book.endings.Select(e => e.id).ToArray();
        Require(ids.SequenceEqual(new[] { "Consolidation", "Betrayal", "Collapse" }), "unexpected ending order " + string.Join(",", ids));

        var expect = new (string id, float duration, string moment, string prompt, float start, float end, float auto, string[] keys, string light)[]
        {
            ("Consolidation", 54f, "Four locks, one turn", "Turn the key", 17.2f, 20.0f, 20.2f, new[] { "desk", "plate", "rent" }, "lamp-night"),
            ("Betrayal", 58f, "The name comes off", "Hand over the badge", 33.2f, 36.0f, 36.6f, new[] { "tin", "call", "press" }, "morning-sun"),
            ("Collapse", 60f, "One raindrop hisses on the coal", "Pass the form", 33.2f, 36.0f, 36.6f, new[] { "salt", "call.7", "call.6" }, "fire-night")
        };
        var moments = new HashSet<string>(StringComparer.Ordinal);
        int newLines = 0, samples = 0;
        foreach (var e in expect)
        {
            var ending = book.Find(e.id) ?? throw new Exception("ShotChecks: missing " + e.id);
            Require(Math.Abs(ending.duration - e.duration) < .001f, $"{e.id} duration {ending.duration} != {e.duration}");
            Require(ending.shots.Length == 7, $"{e.id} should have 7 shots, has {ending.shots.Length}");
            Require(ending.momentTitle == e.moment, $"{e.id} moment changed");
            Require(moments.Add(ending.momentTitle), $"{e.id} reuses another ending's moment");
            Require(ending.feelingStart != ending.feelingTurn && ending.feelingTurn != ending.feelingLast && ending.feelingStart != ending.feelingLast,
                $"{e.id} needs three different feeling sentences");
            Require(ending.moment.Contains("Not silence", StringComparison.Ordinal), $"{e.id} moment should say what it does instead of silence");
            Require(ending.handPrompt == e.prompt, $"{e.id} hand prompt changed");
            Require(Math.Abs(ending.handStart - e.start) < .001f && Math.Abs(ending.handEnd - e.end) < .001f && Math.Abs(ending.handAuto - e.auto) < .001f,
                $"{e.id} hand action times changed");
            var handShot = ending.shots[ending.handShot - 1];
            Require(handShot.start <= ending.handStart && ending.handAuto <= handShot.end && ending.handEnd <= ending.handAuto,
                $"{e.id} hand action must sit inside its shot and finish by auto time");
            Require(ending.PromptAt((ending.handStart + ending.handEnd) * .5f) && !ending.PromptAt(ending.handStart - .1f) && !ending.PromptAt(ending.handEnd + .1f),
                $"{e.id} prompt window does not match hand times");
            Require(ending.remembered.Select(r => r.key).SequenceEqual(e.keys), $"{e.id} remembered keys changed");
            foreach (var r in ending.remembered)
            {
                var thing = ending.shots[r.shotIndex - 1].things.Single(t => t.role == "remembered" && t.rememberedKey == r.key);
                Require(thing.focus, $"{e.id} remembered {r.key} must be checked as a focus target");
                Require(Regex.IsMatch(r.variants, @"[a-z]+\.[0-9]"), $"{e.id} remembered {r.key} should name its saved-choice card and fallback");
            }

            int suggestedHere = 0;
            foreach (var line in ending.lines)
            {
                Require(line.start >= 0 && line.end <= ending.duration, $"{e.id} line {line.id} outside the ending");
                Require(cast.Contains(line.speaker), $"{e.id} line {line.id} speaker '{line.speaker}' is not in Lines.json cast");
                if (line.suggested)
                {
                    suggestedHere++;
                    Require(line.id.StartsWith("new.", StringComparison.Ordinal), $"{e.id} suggested line {line.id} must use a new.* document id");
                    Require(!existing.ContainsKey(line.id), $"{e.id} suggested line {line.id} already exists in Lines.json");
                    Require(line.text != existing.Values.FirstOrDefault(v => v.speaker == line.speaker && v.text == line.text).text,
                        $"{e.id} suggested line {line.id} repeats an existing line word for word");
                }
                else
                {
                    Require(existing.TryGetValue(line.id, out var real), $"{e.id} line {line.id} is missing from Lines.json");
                    Require(real.speaker == line.speaker && real.text == line.text, $"{e.id} line {line.id} no longer matches Lines.json");
                }
            }
            Require(suggestedHere <= 3, $"{e.id} suggests more than three new lines");
            newLines += suggestedHere;

            Require(ending.sounds.Length >= 4, $"{e.id} sound list too short");
            Require(ending.sounds.Select(s => s.feeling).Distinct().Count() >= 4, $"{e.id} sound feelings are repetitive");
            Require(ending.sounds.All(s => s.duration > 0), $"{e.id} sound duration must be positive");
            Require(ending.sounds.Last().t + ending.sounds.Last().duration <= ending.duration + 1f, $"{e.id} sound runs past the ending");
            // every shot has at least one sound bed under it
            foreach (var shot in ending.shots)
                Require(ending.sounds.Any(s => s.t <= shot.end && s.t + s.duration >= shot.start), $"{e.id} shot {shot.order} has no sound");

            // Lighting promise is only worth having when it is checked where it matters.
            Require(ending.shots.Count(s => s.lighting == e.light) >= 2, $"{e.id} needs at least two shots promising {e.light}");
            Require(ending.shots.All(s => s.camera.All(c => c.fov >= 30f)), $"{e.id} has an implausibly narrow lens");

            var findings = Shots.Scan(ending, .5f);
            samples += (int)Math.Floor(ending.duration / .5f) + 1;
            Require(findings.Count == 0, $"{e.id} has {findings.Count} shot findings: " + string.Join(" | ", findings.Select(f => f.Describe())));
            Console.WriteLine($"PASS {e.id} shots: {ending.shots.Length} shots, {ending.duration:0} s, {ending.lines.Length} lines ({suggestedHere} suggested), " +
                              $"{ending.remembered.Length} remembered, {ending.sounds.Length} sounds, 0 findings");
        }
        Console.WriteLine($"PASS shot sheets: {samples} samples scanned across three endings at 0.5 s; {newLines} new line suggestions are suggestions only");

        // Tamper checks: the validator must refuse a missing moment, too many new lines and a gap in the shots.
        var bad = Load(ShotPath);
        bad.endings[0].momentTitle = "";
        Require(Rejects(bad, docket), "validator accepted an ending with no moment title");
        bad = Load(ShotPath);
        for (int i = 0; i < 4; i++)
            bad.endings[0].lines = bad.endings[0].lines.Append(new ShotLine
            {
                id = "new.Consolidation." + i, speaker = "Irena Vale", text = "Extra suggestion " + i, suggested = true,
                start = 46f + i * 2f, end = 47.5f + i * 2f
            }).ToArray();
        Require(Rejects(bad, docket), "validator accepted four suggested lines");
        bad = Load(ShotPath);
        bad.endings[1].shots[2].start += 1f;
        Require(Rejects(bad, docket), "validator accepted a gap in the shots");
        bad = Load(ShotPath);
        bad.endings[2].remembered[0].key = "missing";
        Require(Rejects(bad, docket), "validator accepted a remembered key with no remembered thing");
        Console.WriteLine("PASS shot data refusals: missing moment, 4 suggested lines, shot gap, unknown remembered key");

        // Ascension proof fixture: the four faults found in real Evidence-720 must be reported by the same lens.
        var ascension = Load(AscensionPath).Find("Ascension") ?? throw new Exception("ShotChecks: Ascension fixture missing");
        var asc = Shots.Scan(ascension, .5f);
        var chin = asc.FirstOrDefault(f => f.target == "Malk" && f.other != null && f.other.Contains("Oren's hand and pen sleeve") && f.firstShot == 2 && f.lastShot == 2);
        Require(chin != null && chin.first >= 11.5f && chin.last <= 13.5f, "Ascension fixture did not report the hand over Malk's chin in shot 2");
        var legHidden = asc.FirstOrDefault(f => f.target == "Desk leg caught in doors" && f.kind == "hidden" && f.other == "Malk" && f.firstShot == 4 && f.maxPercent >= 70f);
        Require(legHidden != null && legHidden.first >= 25.5f && legHidden.last <= 28.5f, "Ascension fixture did not report the hidden caught desk leg in shot 4");
        var seal = asc.FirstOrDefault(f => f.target == "01 / ENTRANCE" && f.other == "Seal" && f.firstShot == 1 && f.lastShot == 7);
        Require(seal != null && seal.maxPercent >= 10f, "Ascension fixture did not report the seal covering ENTRANCE across shots 1-7");
        var dawn = asc.FirstOrDefault(f => f.kind == "lighting" && f.note != null && f.note.Contains("'sunrise' reads dark/dusk, not sunrise") && f.firstShot == 7 && f.last >= 60f);
        Require(dawn != null, "Ascension fixture did not report shot 7 reading dusk instead of sunrise");
        Require(asc.Count > 4, "Ascension fixture should also carry its honest extra findings");
        string Elide(ShotFinding f) => f.Describe().Length > 110 ? f.Describe()[..110] + "..." : f.Describe();
        Console.WriteLine($"PASS Ascension proof fixture: {asc.Count} findings, including the four expected faults:");
        Console.WriteLine("  - " + Elide(chin!));
        Console.WriteLine("  - " + Elide(legHidden!));
        Console.WriteLine("  - " + Elide(seal!));
        Console.WriteLine("  - " + Elide(dawn!));
        Console.WriteLine($"PASS shot checks: {checks} assertions");
    }

    static bool Rejects(ShotBook copy, Book docket)
    {
        try { copy.Validate(docket); return false; }
        catch (FormatException) { return true; }
    }
}
