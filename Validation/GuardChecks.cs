using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

// D50 guards: invalid time, frame-rate independent Rush, and validator failures with FormatException.
static class GuardChecks
{
    const string Dir = "Assets/DepartmentOfOrder/Content/Resources/";
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly JsonSerializerOptions Opt = new() { IncludeFields = true };
    static int checks;

    static T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(Dir + file), Opt);
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("GuardChecks: " + what); }
    static void Rejects(Action act, string what)
    {
        checks++;
        try { act(); }
        catch (FormatException) { return; }
        catch (Exception ex) { throw new Exception("GuardChecks: " + what + " threw " + ex.GetType().Name + " instead of FormatException: " + ex.Message); }
        throw new Exception("GuardChecks: " + what + " was accepted");
    }
    static void Bad<T>(string file, Action<T> mutate, Action<T> validate, string what)
    {
        var obj = Load<T>(file);
        mutate(obj);
        Rejects(() => validate(obj), what);
    }

    static string RSig(Rush r)
    {
        var sb = new StringBuilder();
        sb.Append(r.Elapsed.ToString("R", Inv)).Append('|').Append(r.Over).Append('|').Append(r.Orders).Append('|').Append(r.Jams)
          .Append('|').Append(r.Streak).Append('|').Append(r.Right).Append('|').Append(r.Wrong).Append('|').Append(r.Grade).Append('|');
        foreach (var f in r.Queue) sb.Append($"{f.Seal},{f.Topic},{f.Fee},{(f.Damp ? 1 : 0)},{(f.Urgent ? 1 : 0)};");
        return sb.ToString();
    }
    static string WSig(Wire w)
    {
        var sb = new StringBuilder();
        sb.Append(w.Elapsed.ToString("R", Inv)).Append('|').Append(w.Over).Append('|').Append(w.Standby.ToString("R", Inv))
          .Append('|').Append(w.Rules).Append('|').Append(w.Right).Append('|').Append(w.Wrong).Append('|').Append(w.Slips)
          .Append('|').Append(w.Streak).Append('|').Append(w.Best).Append('|').Append(w.Jams).Append('|').Append(w.Grade).Append('|');
        foreach (var word in w.Words) sb.Append($"{word.At.ToString("R", Inv)},{word.Length.ToString("R", Inv)},{(word.Banned ? 1 : 0)},{(word.Cut ? 1 : 0)},{(word.Slipped ? 1 : 0)};");
        return sb.ToString();
    }

    static List<float> Schedule(float dt, float length)
    {
        var list = new List<float>();
        double sum = 0;
        while (sum < length - 1e-7)
        {
            float step = dt;
            if (sum + step > length) step = (float)(length - sum);
            if (step <= 0) break;
            list.Add(step); sum += step;
        }
        list.Add(0.01f); // guarantees the final tick reaches the Length clamp for every float sum
        return list;
    }
    static List<float> Irregular(float length, int seed)
    {
        var rng = new Random(seed); var list = new List<float>(); double sum = 0;
        while (sum < length - 1e-7)
        {
            float step = 0.001f + (float)rng.NextDouble() * 0.45f;
            if (sum + step > length) step = (float)(length - sum);
            if (step <= 0) break;
            list.Add(step); sum += step;
        }
        list.Add(0.01f);
        return list;
    }
    static string RunRush(TubeDay day, int seed, bool relaxed, List<float> steps)
    {
        var r = new Rush(day, seed, relaxed);
        foreach (float dt in steps) r.Tick(dt);
        return RSig(r);
    }

    public static void Run()
    {
        var book = Load<Book>("Docket.json"); book.Validate();
        // Keep the free Clerk option intact. Only the other choice is impossible:
        // a day-four Director cannot exist, even with perfect scores.
        void InvalidCard(Action<Card> change, string expected)
        {
            var copy = Load<Book>("Docket.json");
            var card = copy.cards.Single(c => c.id == "spoon");
            change(card);
            checks++;
            try { copy.Validate(); }
            catch (FormatException ex) when (ex.Message == expected) { return; }
            throw new Exception("D26 accepted " + expected);
        }
        InvalidCard(c => c.options[1].rank = 2, "Invalid resolution spoon");
        InvalidCard(c => c.id = "arrival", "Invalid or duplicate card arrival");
        InvalidCard(c => c.link = "missing-case", "Invalid or duplicate card spoon");
        InvalidCard(c => c.link = "bill", "Invalid or duplicate card spoon");
        Console.WriteLine("PASS D26: early Director, duplicate id, missing link and forward link rejected");

        var tubes = Load<TubeBook>("Tubes.json"); tubes.Validate(10);
        var air = Load<AirBook>("Speeches.json"); air.Validate(10);
        var griev = Load<GrievanceBook>("Grievances.json"); griev.Validate(10);
        var carbon = Load<CarbonBook>("Carbons.json"); carbon.Validate(book);
        var phrases = Load<Phrasebook>("Phrases.json"); phrases.Validate();
        Load<CreditForm>("Credits.json").Validate();

        // 1. Invalid time is inert in Rush and Wire (as Grievance already does).
        float[] badTimes = { float.NaN, float.PositiveInfinity, float.NegativeInfinity, 0f, -0.001f, -1000f };
        foreach (var day in tubes.days)
        foreach (bool relaxed in new[] { false, true })
        foreach (float dt in badTimes)
        {
            var r = new Rush(day, 0, relaxed);
            string before = RSig(r);
            Require(!r.Tick(dt) && RSig(r) == before, $"Rush.Tick({dt}) changed state");
            r.Tick(0.1f); Require(r.Elapsed > 0, "Rush normal Tick after invalid dt did not advance");
            var w = new Wire(air.speeches[0], 0, relaxed);
            string wb = WSig(w);
            Require(!w.Tick(dt) && WSig(w) == wb, $"Wire.Tick({dt}) changed state");
            w.Tick(0.1f); Require(w.Elapsed > 0, "Wire normal Tick after invalid dt did not advance");
        }
        foreach (var day in griev.days)
        {
            var g = new Grievance(day, 0, false);
            foreach (float dt in badTimes) Require(!g.Tick(dt) && g.Elapsed == 0 && g.Index == 0, $"Grievance.Tick({dt}) changed state");
        }

        // 2. Rush idle state is identical for every frame schedule (1 ms to one giant step, irregular too).
        var schedules = new List<(string name, Func<float, List<float>> make)>
        {
            ("0.001", t => Schedule(0.001f, t)), ("1/60", t => Schedule(1f / 60f, t)), ("0.02", t => Schedule(0.02f, t)),
            ("0.05", t => Schedule(0.05f, t)), ("0.25", t => Schedule(0.25f, t)), ("1", t => Schedule(1f, t)),
            ("10", t => Schedule(10f, t)), ("irregular", t => Irregular(t, 4242)), ("one step", t => new List<float> { t }),
        };
        for (int d = 0; d < tubes.days.Length; d++)
        for (int seed = 0; seed < 5; seed++)
        foreach (bool relaxed in new[] { false, true })
        {
            float length = relaxed ? 60f : 40f;
            string reference = RunRush(tubes.days[d], seed, relaxed, Schedule(0.02f, length));
            foreach (var (name, make) in schedules)
                Require(RunRush(tubes.days[d], seed, relaxed, make(length)) == reference, $"Rush frame mismatch day {d + 1} seed {seed} relaxed={relaxed} schedule {name}");
        }
        // One giant step catches up: day 1 seed 0 standard idle has jams and 3 orders (old code had 0 orders, 0 jams).
        {
            var one = new Rush(tubes.days[0], 0, false);
            Require(one.Tick(1000f), "Rush one-step should report a jam");
            Require(one.Over && one.Orders == 3 && one.Jams == 4 && one.Queue.Count == 3, $"Rush one-step catch-up state orders={one.Orders} jams={one.Jams} queue={one.Queue.Count}");
        }
        // 60 fps difficulty reference: old Rush produced 35,000 idle jams over 10 days x 500 seeds x 2 speeds (3.5/round).
        {
            long jams = 0; int rounds = 0;
            foreach (var day in tubes.days)
            for (int seed = 0; seed < 500; seed++)
            foreach (bool relaxed in new[] { false, true })
            {
                var r = new Rush(day, seed, relaxed);
                while (!r.Over) r.Tick(1f / 60f);
                jams += r.Jams; rounds++;
                Require(r.Orders == 3, "Rush 60 fps idle did not reach 3 orders");
            }
            Require(rounds == 10000 && jams == 35000, $"Rush 60 fps idle jams {jams} (expected old reference 35000)");
        }

        // 3. Null entries, empty words, doubled spaces and empty brace choices are FormatExceptions.
        Bad<Book>("Docket.json", b => b.cards[0] = null, b => b.Validate(), "Book null card");
        Bad<Book>("Docket.json", b => b.cards[2].options[0] = null, b => b.Validate(), "Book null option");
        Bad<TubeBook>("Tubes.json", t => t.days[0] = null, t => t.Validate(10), "Tube null day");
        Bad<TubeBook>("Tubes.json", t => t.days[0].orders[0] = null, t => t.Validate(10), "Tube null order");
        Bad<TubeBook>("Tubes.json", t => t.days[0].topics[0] = null, t => t.Validate(10), "Tube null topic");
        Bad<GrievanceBook>("Grievances.json", g => g.days[0] = null, g => g.Validate(10), "Grievance null day");
        Bad<GrievanceBook>("Grievances.json", g => g.days[0].slips[0] = null, g => g.Validate(10), "Grievance null slip");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0] = null, c => c.Validate(book), "Carbon null sheet");
        Bad<CreditForm>("Credits.json", c => c.pages[0] = null, c => c.Validate(), "Credits null page");
        Bad<CreditForm>("Credits.json", c => c.pages[1].entries[0].text = "A person did it all.", c => c.Validate(), "Credits hide the assistants");
        Bad<CreditForm>("Credits.json", c => c.pages[3].entries[0].text = "Made with an engine.", c => c.Validate(), "Credits drop the Unity notice");
        Bad<CreditForm>("Credits.json", c => c.pages[3].entries[2].text = "A typeface.", c => c.Validate(), "Credits drop the type licence");
        Bad<Phrasebook>("Phrases.json", p => p.phrases[0] = null, p => p.Validate(), "Phrase null phrase");

        Bad<AirBook>("Speeches.json", a => a.speeches[0] = null, a => a.Validate(10), "Air null speech");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[0] = null, a => a.Validate(10), "Air null rule");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[0] += " ", a => a.Validate(10), "Air part trailing space");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[0] = " " + a.speeches[0].parts[0], a => a.Validate(10), "Air part leading space");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[0] = a.speeches[0].parts[0].Replace(" the ", "  the "), a => a.Validate(10), "Air part doubled space");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[1] = "The Director was mistaken for a salesman. He now stands on the step for {nine|ten|} minutes in full uniform, holding a {pie|cake|goose}.", a => a.Validate(10), "Air empty brace choice right");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[1] = "The Director was mistaken for a salesman. He now stands on the step for {|ten|forty} minutes in full uniform, holding a {pie|cake|goose}.", a => a.Validate(10), "Air empty brace choice left");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].parts[0] = "—", a => a.Validate(10), "Air punctuation-only empty word");
        // Direct Wire constructor calls must also throw FormatException, never TypeInitialization/IndexOutOfRange/NullReference.
        Rejects(() => new Wire(null, 0), "Wire null speech");
        {
            var a = Load<AirBook>("Speeches.json"); a.speeches[0].parts[0] += " ";
            Rejects(() => new Wire(a.speeches[0], 0), "Wire trailing space");
            a = Load<AirBook>("Speeches.json"); a.speeches[0].parts[1] = "The Director was mistaken for a salesman. He now stands on the step for {nine|ten|} minutes in full uniform, holding a {pie|cake|goose}.";
            Rejects(() => new Wire(a.speeches[0], 0), "Wire empty brace choice");
            a = Load<AirBook>("Speeches.json"); a.speeches[0].rules[0] = null;
            Rejects(() => new Wire(a.speeches[0], 0), "Wire null rule");
        }

        // 4. Validators reject content that lies to the player, bad carbon poses and missing phrases.
        Bad<TubeBook>("Tubes.json", t => t.days[0].orders[0].text = "LOAF to Ceremony. His slice is an appearance fee.", t => t.Validate(10), "Tube topic tray text lies");
        Bad<TubeBook>("Tubes.json", t => t.days[0].orders[1].text = "DAMP to Ledger. Keep the steps dry until he waves.", t => t.Validate(10), "Tube damp tray text lies");
        Bad<TubeBook>("Tubes.json", t => t.days[0].orders[0].tray = 1, t => t.Validate(10), "Tube tray field lies");
        Bad<TubeBook>("Tubes.json", t => { var o = t.days[1].orders.First(x => x.kind == "fee"); o.over = 49; }, t => t.Validate(10), "Tube fee number lies");
        Bad<TubeBook>("Tubes.json", t => { var o = t.days[1].orders.First(x => x.kind == "fee"); o.over = 89; o.text = "Over 89 Cr to Ledger. The bell only cost nine."; }, t => t.Validate(10), "Tube fee over beyond fee table");
        Bad<TubeBook>("Tubes.json", t => { var o = t.days[2].orders.First(x => x.kind == "seal"); o.text = "SQUARE seal to Ceremony. He won the walk in a car."; }, t => t.Validate(10), "Tube seal text lies");
        Bad<TubeBook>("Tubes.json", t => t.days[0].orders[2].text = "PIGEON to Works. It got into both photographs.", t => t.Validate(10), "Tube second tray text lies");
        Bad<TubeBook>("Tubes.json", t => t.days[3].orders[0].value = t.days[3].topics[1], t => t.Validate(10), "Tube topic value lies");

        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[0].text = "Cut NOTHING. This rule is a lie.", a => a.Validate(10), "Air word rule text lies");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[1].text = "Cut words starting with Z. He was fully dressed.", a => a.Validate(10), "Air starts rule letter lies");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[2].text = "Over 9 letters sounds expensive. Cut it.", a => a.Validate(10), "Air long rule length lies");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[0].text = "Cut REN. The word is wrong.", a => a.Validate(10), "Air word rule wrong word");
        Bad<AirBook>("Speeches.json", a => a.speeches[0].rules[1].text = "Cut words beginning with T. He was fully dressed.", a => a.Validate(10), "Air beginning-with lies");

        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].x = float.NaN, c => c.Validate(book), "Carbon x NaN");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].y = float.PositiveInfinity, c => c.Validate(book), "Carbon y Infinity");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].z = 1e6f, c => c.Validate(book), "Carbon z far away");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].x = -1e6f, c => c.Validate(book), "Carbon x far away");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].tilt = float.NaN, c => c.Validate(book), "Carbon tilt NaN");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].turn = float.NegativeInfinity, c => c.Validate(book), "Carbon turn Infinity");
        Bad<CarbonBook>("Carbons.json", c => c.sheets[0].x = 26f, c => c.Validate(book), "Carbon x beyond 25");

        void DeletePhrase(string id) => Bad<Phrasebook>("Phrases.json", p => p.phrases = p.phrases.Where(x => x.id != id).ToArray(), p => p.Validate(), "Phrase missing id " + id);
        DeletePhrase("air.cut"); DeletePhrase("tube.left"); DeletePhrase("effect.credits"); DeletePhrase("office.no-delivery"); DeletePhrase("record.recovered"); DeletePhrase("patron.works");
        Bad<Phrasebook>("Phrases.json", p => p.phrases[0].text = "   ", p => p.Validate(), "Phrase blank text");
        Bad<Phrasebook>("Phrases.json", p => p.phrases[0].id = " ", p => p.Validate(), "Phrase blank id");
        Bad<Phrasebook>("Phrases.json", p => p.phrases.First(x => x.id == "flow.no-improvement-has").text = "Broken {0}", p => p.Validate(), "Phrase gap arity changed");
        Bad<Phrasebook>("Phrases.json", p => p.phrases.First(x => x.id == "effect.credits").text = "Cr {0}", p => p.Validate(), "Phrase format arity changed");

        Console.WriteLine($"PASS core guards: {checks} checks (invalid dt inert, Rush frame-invariant + 60 fps reference, FormatException content audits, phrase ids)");
    }
}
