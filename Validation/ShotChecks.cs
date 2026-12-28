using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

// D57 round 7-8: the three remaining finales as one compact shot file, checked without Unity.
// Also re-proves ShotLab on the Ascension fixture: the four faults already seen in real evidence must be reported.
static class ShotChecks
{
    const string ShotPath = "Assets/DepartmentOfOrder/Content/Resources/Shots.json";
    const string LinePath = "Assets/DepartmentOfOrder/Content/Resources/Lines.json";
    const string AscensionPath = "tools/ShotLab/Ascension.shots.json";
    const int MaxShotBytes = 200 * 1024;
    static int checks;

    static void Require(bool ok, string what)
    {
        checks++;
        if (!ok) throw new Exception("ShotChecks: " + what);
    }

    public static void Run(Book docket)
    {
        var lines = JsonDocument.Parse(File.ReadAllText(LinePath)).RootElement;
        var existing = new Dictionary<string, (string speaker, string text)>(StringComparer.Ordinal);
        foreach (var line in lines.GetProperty("lines").EnumerateArray())
            existing[line.GetProperty("id").GetString()!] = (line.GetProperty("speaker").GetString()!, line.GetProperty("text").GetString()!);
        var cast = new HashSet<string>(lines.GetProperty("cast").EnumerateArray().Select(c => c.GetProperty("name").GetString()!), StringComparer.Ordinal);

        // ---- real stand-ins: the game's own character numbers, carried once in Core, not repeated in the file ----
        var sable = ShotCast.Find("Sable")!; var malk = ShotCast.Find("Malk")!; var vale = ShotCast.Find("Vale")!; var nima = ShotCast.Find("Nima")!;
        Require(sable.height == 1.85f && sable.coat == "27323a" && sable.style == "sable", "Sable cast traits drifted from Tailor style 11");
        Require(malk.height == 1.69f && malk.coat == "193448" && malk.style == "malk", "Malk cast traits drifted from CutPaper/CounterUniforms cardigan");
        Require(vale.height == 1.96f && vale.coat == "8b1823" && vale.hair == "171325" && vale.style == "vale", "Vale cast traits drifted from CutPaper jacket and chignon");
        Require(nima.height == 1.87f && nima.coat == "42675b" && nima.style == "nima", "Nima cast traits drifted from Tailor style 6");
        Require(new[] { sable, malk, vale, nima }.Select(c => c.style).Distinct().Count() == 4, "the four named cast styles must be distinct");
        Require(vale.height > nima.height && nima.height > sable.height && sable.height > malk.height, "real heights order should be Vale > Nima > Sable > Malk");
        Require(File.Exists(ShotPath), "shot data missing");
        long bytes = new FileInfo(ShotPath).Length;
        Require(bytes < MaxShotBytes, $"Shots.json is {bytes} bytes, over the {MaxShotBytes} byte budget");

        var book = Shots.Load(File.ReadAllText(ShotPath));
        book.Validate(docket);
        Require(book.version == "2", "Shots.json should use the compact v2 format");
        Require(book.endings.Length == 3, "the shot file should hold the three new endings only");
        Require(book.endings.Select(e => e.id).SequenceEqual(new[] { "Consolidation", "Betrayal", "Collapse" }), "unexpected ending order");

        var expect = new (string id, float duration, string moment, string prompt, float start, float end, float auto, string[] keys, string light, int wide)[]
        {
            ("Consolidation", 54f, "Four locks, one turn", "Turn the key", 17.2f, 20.0f, 20.2f, new[] { "desk", "plate", "rent" }, "lamp-night", 3),
            ("Betrayal", 58f, "The name comes off", "Hand over the badge", 33.2f, 36.0f, 36.6f, new[] { "tin", "call", "press" }, "morning-sun", 2),
            ("Collapse", 60f, "One raindrop hisses on the coal", "Pass the form", 33.2f, 36.0f, 36.6f, new[] { "salt", "call.7", "call.6" }, "fire-night", 1)
        };
        var moments = new HashSet<string>(StringComparer.Ordinal);
        int newLines = 0, samples = 0, faceChecks = 0, wideShots = 0, beats = 0, strips = 0;
        foreach (var e in expect)
        {
            var ending = book.Find(e.id) ?? throw new Exception("ShotChecks: missing " + e.id);
            Require(Math.Abs(ending.duration - e.duration) < .001f, $"{e.id} duration changed");
            Require(ending.shots.Length == 7, $"{e.id} should have 7 shots");
            Require(ending.momentTitle == e.moment, $"{e.id} moment title changed");
            Require(moments.Add(ending.momentTitle), $"{e.id} reuses another ending's moment");
            Require(ending.moment.Contains("Not silence", StringComparison.Ordinal), $"{e.id} moment should say what happens instead of silence");
            Require(ending.feelingStart != ending.feelingTurn && ending.feelingTurn != ending.feelingLast && ending.feelingStart != ending.feelingLast, $"{e.id} needs three different feeling sentences");
            Require(ending.handPrompt == e.prompt, $"{e.id} hand prompt changed");
            Require(Math.Abs(ending.handStart - e.start) < .001f && Math.Abs(ending.handEnd - e.end) < .001f && Math.Abs(ending.handAuto - e.auto) < .001f, $"{e.id} hand action times changed");
            var handShot = ending.shots[ending.handShot - 1];
            Require(handShot.start <= ending.handStart && ending.handAuto <= handShot.end && ending.handEnd <= ending.handAuto, $"{e.id} hand action outside its shot or after auto time");
            Require(ending.PromptAt((ending.handStart + ending.handEnd) * .5f) && !ending.PromptAt(ending.handStart - .1f) && !ending.PromptAt(ending.handEnd + .1f), $"{e.id} prompt window does not match hand times");
            Require(ending.remembered.Select(r => r.key).SequenceEqual(e.keys), $"{e.id} remembered keys changed");
            foreach (var r in ending.remembered)
            {
                var thing = ending.shots[r.shotIndex - 1].things.Single(t => t.role == "remembered" && t.rememberedKey == r.key);
                Require(Shots.IsFocus(thing), $"{e.id} remembered {r.key} must be a focus target");
                Require(Regex.IsMatch(r.variants, @"[a-z]+\.[0-9]"), $"{e.id} remembered {r.key} should name its saved-choice cards and fallback");
            }

            int suggestedHere = 0;
            foreach (var line in ending.lines)
            {
                Require(cast.Contains(line.speaker), $"{e.id} speaker '{line.speaker}' is not in Lines.json cast");
                if (line.suggested)
                {
                    suggestedHere++;
                    Require(line.id.StartsWith("new.", StringComparison.Ordinal) && !existing.ContainsKey(line.id), $"{e.id} suggested line {line.id} must be a new.* id");
                    Require(line.text != existing.Values.FirstOrDefault(v => v.speaker == line.speaker && v.text == line.text).text, $"{e.id} suggested line repeats an existing line");
                }
                else
                {
                    Require(existing.TryGetValue(line.id, out var real), $"{e.id} line {line.id} missing from Lines.json");
                    Require(real.speaker == line.speaker && real.text == line.text, $"{e.id} line {line.id} no longer matches Lines.json");
                }
            }
            Require(suggestedHere <= 3, $"{e.id} suggests more than three new lines");
            newLines += suggestedHere;

            Require(ending.sounds.Length >= 4 && ending.sounds.All(s => s.duration > 0), $"{e.id} sound list short or zero duration");
            Require(ending.sounds.Select(s => s.feeling).Distinct().Count() >= 4, $"{e.id} sound feelings repetitive");
            foreach (var shot in ending.shots)
            {
                Require(ending.sounds.Any(s => s.t <= shot.end && s.t + s.duration >= shot.start), $"{e.id} shot {shot.order} has no sound under it");
                bool hasFaces = shot.faces != null && shot.faces.Length > 0;
                bool hasWide = !string.IsNullOrWhiteSpace(shot.wideReason);
                Require(hasFaces != hasWide, $"{e.id} shot {shot.order} must either require faces or opt out as a wide shot with a reason");
                if (hasFaces)
                {
                    Require(shot.faces.All(f => f.minPx >= 70f), $"{e.id} shot {shot.order} face check below 70 px");
                    faceChecks += shot.faces.Length;
                }
                else
                {
                    Require(shot.wideReason.Trim().Length >= 12, $"{e.id} shot {shot.order} wide reason too thin");
                    wideShots++;
                }
                beats += shot.beats.Length;
            }
            Require(wideShots >= 0, "count");
            Require(ending.shots.Count(s => s.lighting == e.light) >= 2, $"{e.id} needs at least two shots promising {e.light}");
            Require(ending.shots.All(s => s.camera.All(c => c.fov >= 30f)), $"{e.id} has an implausibly narrow lens");
            var foundEarly = ending.shots.SelectMany(s => s.beats).Select(b => b.t).OrderBy(t => t).ToList();
            float prevBeat = 0f;
            foreach (var b in foundEarly) { Require(b - prevBeat <= 5.01f, $"{e.id} has no human beat between {prevBeat:0.0} and {b:0.0} s"); prevBeat = b; }
            Require(ending.duration - prevBeat <= 5.01f, $"{e.id} has no human beat near the end");

            var findings = Shots.Scan(ending, .5f);
            samples += (int)Math.Floor(ending.duration / .5f) + 1;
            Require(findings.Count == 0, $"{e.id} has {findings.Count} shot findings: " + string.Join(" | ", findings.Select(f => f.Describe())));
            Console.WriteLine($"PASS {e.id} shots: {ending.shots.Length} shots, {ending.duration:0} s, {ending.lines.Length} lines ({suggestedHere} suggested), " +
                              $"{ending.remembered.Length} remembered, {ending.sounds.Length} sounds, 0 findings");
        }
        Require(faceChecks == 25 && wideShots == 6, $"expected 25 required face checks and 6 wide opt-outs, got {faceChecks} and {wideShots}");
        Require(book.Find("Consolidation")!.shots.Count(s => s.wideReason != null && s.wideReason.Length > 0) == 3, "Consolidation wide-shot count changed");
        Require(book.Find("Betrayal")!.shots.Count(s => s.wideReason != null && s.wideReason.Length > 0) == 2, "Betrayal wide-shot count changed");
        Require(book.Find("Collapse")!.shots.Count(s => s.wideReason != null && s.wideReason.Length > 0) == 1, "Collapse wide-shot count changed");
        Console.WriteLine($"PASS shot sheets: 347 samples scanned at 0.5 s, {faceChecks} required faces checked at the moment that counts (70 px and lit), {wideShots} wide opt-outs with reasons, {beats} human beats (max gap 5 s); {newLines} new line suggestions");

        // Betrayal's name strip uses the game's wording for the player's post and is checked wherever it hangs, falls or lies.
        var betrayal = book.Find("Betrayal")!;
        foreach (int n in new[] { 1, 2, 3, 7 })
        {
            var strip = betrayal.shots[n - 1].things.FirstOrDefault(t => t.role == "name");
            Require(strip != null && strip.text == "ACTING\nCLERK", $"Betrayal shot {n} needs the readable ACTING CLERK name strip");
            strips++;
        }
        var coll = book.Find("Collapse")!;
        // Approved 27 December: the lane may not be watched from one spot for a minute. Every shot opens somewhere new.
        for (int n = 2; n <= 7; n++)
        {
            var was = coll.shots[n - 2].camera[^1]; var now = coll.shots[n - 1].camera[0];
            Require(Math.Abs(was.x - now.x) + Math.Abs(was.y - now.y) + Math.Abs(was.z - now.z) > .4f, $"Collapse shot {n} opens where the last one ended");
        }
        Require(coll.shots[6].things.Count(t => t.name.StartsWith("Queue ")&&t.type=="person") >= 15, "The raindrop should light a long queue");
        var cons = book.Find("Consolidation")!;
        Require(cons.shots[1].camera.All(c => Math.Abs(c.x) < .001f && Math.Abs(c.y - 3.05f) < .001f), "Consolidation overhead insert camera should stay locked");

        // ---- tamper refusals ----
        Require(Rejects(Mutate(ShotPath, b => { b.endings[0].momentTitle = ""; }), docket), "validator accepted an ending with no moment title");
        Require(Rejects(Mutate(ShotPath, b =>
        {
            for (int i = 0; i < 4; i++)
                b.endings[0].lines = b.endings[0].lines.Append(new ShotLine { id = "new.Consolidation." + i, speaker = "Irena Vale", text = "Extra suggestion " + i, suggested = true, start = 46f + i * 2f, end = 47.5f + i * 2f }).ToArray();
        }), docket), "validator accepted four suggested lines");
        Require(Rejects(Mutate(ShotPath, b => { b.endings[1].shots[2].start += 1f; }), docket), "validator accepted a gap in the shots");
        Require(Rejects(Mutate(ShotPath, b => { b.endings[2].remembered[0].key = "missing"; }), docket), "validator accepted a remembered key with no remembered thing");
        Require(Rejects(Mutate(ShotPath, b => { b.endings[0].shots[1].wideReason = ""; b.endings[0].shots[1].faces = Array.Empty<ShotFaceCheck>(); }), docket), "validator accepted a shot with neither faces nor a wide reason");
        Require(Rejects(Mutate(ShotPath, b => { b.endings[0].shots[1].wideReason = "too short"; }), docket), "validator accepted a thin wide reason");
        Require(Rejects(Mutate(ShotPath, b => { b.endings[0].shots[0].beats = Array.Empty<ShotBeat>(); b.endings[0].shots[1].beats = Array.Empty<ShotBeat>(); }), docket), "validator accepted a 14 s stretch with no human beat");
        Console.WriteLine("PASS shot data refusals: missing moment, 4 suggested lines, shot gap, unknown remembered key, no face check or wide reason, thin wide reason, 14 s without a human beat");

        // ---- Ascension proof fixture: the four faults found in real Evidence-720 must still be reported ----
        var ascension = Shots.Load(File.ReadAllText(AscensionPath)).Find("Ascension") ?? throw new Exception("ShotChecks: Ascension fixture missing");
        var asc = Shots.Scan(ascension, .5f);
        var chin = asc.FirstOrDefault(f => f.target == "Malk" && f.other != null && f.other.Contains("Oren's hand and pen sleeve") && f.firstShot == 2 && f.lastShot == 2);
        Require(chin != null && chin.first >= 11.5f && chin.first <= 13.5f, "Ascension fixture did not report the hand over Malk's chin in shot 2");
        var legHidden = asc.FirstOrDefault(f => f.target == "Desk leg caught in doors" && f.kind == "hidden" && f.other == "Malk" && f.firstShot == 4 && f.maxPercent >= 70f);
        Require(legHidden != null && legHidden.first >= 25.5f && legHidden.last <= 28.0f, "Ascension fixture did not report the hidden caught desk leg in shot 4");
        var seal = asc.FirstOrDefault(f => f.target == "01 / ENTRANCE" && f.other == "Seal" && f.firstShot == 1 && f.lastShot == 7);
        Require(seal != null && seal.maxPercent >= 10f, "Ascension fixture did not report the seal covering ENTRANCE across shots 1-7");
        var dawn = asc.FirstOrDefault(f => f.kind == "lighting" && f.note != null && f.note.Contains("'sunrise' reads dark/dusk, not sunrise") && f.firstShot == 7 && f.first >= 51.5f);
        Require(dawn != null, "Ascension fixture did not report shot 7 reading dusk instead of sunrise");
        Require(asc.Count > 4, "Ascension fixture should also carry its honest extra findings");
        string Elide(ShotFinding f) => f.Describe().Length > 112 ? f.Describe()[..112] + "..." : f.Describe();
        Console.WriteLine($"PASS Ascension proof fixture: {asc.Count} findings, including the four expected faults:");
        Console.WriteLine("  - " + Elide(chin!));
        Console.WriteLine("  - " + Elide(legHidden!));
        Console.WriteLine("  - " + Elide(seal!));
        Console.WriteLine("  - " + Elide(dawn!));
        Console.WriteLine($"PASS shot checks: {checks} assertions; Shots.json {bytes} bytes (budget {MaxShotBytes}); {strips} readable ACTING CLERK strips in Betrayal");
    }

    static ShotBook Mutate(string path, Action<ShotBook> change)
    {
        var copy = Shots.Load(File.ReadAllText(path));
        change(copy);
        return copy;
    }

    static bool Rejects(ShotBook copy, Book docket)
    {
        try { copy.Validate(docket); return false; }
        catch (FormatException) { return true; }
    }
}
