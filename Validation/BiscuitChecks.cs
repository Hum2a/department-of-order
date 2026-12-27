using System.Text.Json;
using Veyr;

// D22 / D47. Exercise the public reducer. Only NetPrice deducts the rebate when ranking prices.
static class BiscuitChecks
{
    const int Runs = 400;
    static readonly int[] Menu = { 391, 1607, 4871, 9031 };
    enum Habit { Expensive, NetPrice, LastTie, Cheap, First, Random, KeepTwo, AlternateDays, PriceCycle, Careful, IgnoreTin }

    static void Expect(bool ok, string reason)
    {
        if (!ok) throw new InvalidOperationException("Biscuit check: " + reason);
    }

    // The only eligibility gates besides a valid card/position are rank and up-front cash.
    // This verifies a continuation for every resource state, even a zero-credit Clerk.
    static void CheckProgress(Book b)
    {
        int position = 0;
        for (int day = 1; day <= b.DayCount; day++)
        {
            int cases = 0;
            Expect(position == b.Start(day), $"start {day}");
            while (position < b.cards.Length)
            {
                var c = b.cards[position++];
                Expect(c.Day == day && c.options.Any(o => o.cost <= 0 && o.rank == 0), c.id);
                if (c.IsCase) cases++;
                Expect(c.Report == (position == b.cards.Length || b.cards[position].Day != day), "close " + c.id);
                if (c.Report) break;
            }
            Expect(cases == (day == 1 ? 8 : 4), "quota " + day);
        }
        Expect(position == b.cards.Length, "calendar coverage");
    }

    static string State(Shift s) => $"{s.Grade},{s.Credits},{s.Stability},{s.Loyalty},{s.Services},{s.Tension}," +
        $"{s.Trust},{s.Ceremony},{s.Works},{s.Ledger},{s.Street},{s.Outcome}";

    // Frozen outputs from the pre-biscuit reducer at e6a6416, independent of current Replay.
    // This checks domain state, not Unity's file reader.
    static void CheckHistory(Book b)
    {
        void Fixture(string name, string expected)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(
                $"Assets/DepartmentOfOrder/Tests/EditMode/Fixtures/{name}.json"));
            var j = doc.RootElement;
            string tape = j.GetProperty("tape").GetString();
            string grades = j.TryGetProperty("commend", out var g) ? g.GetString() : "";
            var s = Office.Replay(b, j.GetProperty("seed").GetInt32(), tape, commend: grades, biscuits: false);
            Expect(s.Tape == tape && s.Commend == grades && !s.Biscuits && s.Hungry == 0 &&
                   s.Day == j.GetProperty("day").GetInt32() && s.Rank == j.GetProperty("rank").GetString() &&
                   State(s) == expected, name);
        }
        Fixture("0.3.0-finished", "2,2,52,47,54,60,76,70,39,73,NightLine,Consolidation");
        Fixture("0.3.0-last-day", "2,7,65,63,34,72,53,65,44,71,Blackout,Pending");
        Fixture("0.3.1-finished", "2,5,68,68,34,73,50,69,43,70,Jubilee,Ascension");
        Fixture("0.3.1-last-day", "2,2,52,39,61,63,74,59,57,66,NightLine,Pending");
        Fixture("0.4.0-last-day", "0,4,52,69,22,84,68,86,30,65,Blackout,Pending");
        Fixture("format-2-day-one-backup", "0,2,58,71,70,41,34,35,35,35,Morning,Pending");

        // Campaigns with the biscuit rule from before six favours were repriced (d74b227).
        void Priced(string tape,string expected)
        {
            var s=Office.Replay(b,391,tape,earlier:true);
            Expect(s.Earlier&&s.Biscuits&&State(s)==expected,"earlier prices "+expected);
        }
        Priced("0020112000110110100010010010210000000111001001011100101110010001100001000211","2,5,68,65,31,76,50,69,43,70,Jubilee,Ascension");
        Priced("1000102111200000110011001111001110121000001011000010100021111011100010010000","2,2,50,37,62,62,79,58,56,70,Blackout,Betrayal");
        Priced("0121102011221110001010011011010001111012002000200100100120000111010101101210","2,2,52,44,51,63,76,70,39,73,NightLine,Consolidation");

        // A full campaign on the older generous budget, and a signed day on modern terms
        // with carbon sheets but no biscuit rule. Sheet ownership must not change the score.
        var legacy = Office.Replay(b, 1607, "0010100100200111010011001101210000021000101001011111110100010111100101110000", legacy: true);
        Expect(legacy.Legacy && !legacy.Biscuits && State(legacy) == "2,1,77,70,61,42,48,68,36,80,Jubilee,Ascension", "legacy");
        var sheets = Office.Restore(Office.Replay(b, 391, "0010100100200121010010001211000021020010101001011110111100020110110101100101",
            biscuits: false), 1023);
        Expect(sheets.Sheets == 10 && !sheets.Biscuits && State(sheets) == "2,1,93,83,34,64,28,73,23,87,Blackout,Consolidation", "sheets");
    }

    sealed class Nights
    {
        // Totals for the 1st, 2nd, 3rd and later consecutive shortages.
        readonly int[] streak = new int[4];
        int resetAtTwo, resetAboveTwo, warnedAgain;
        bool sawLimit;
        public int Transitions { get; private set; }

        public Shift Next(Book b, Shift s, ref int shortNights, ref bool reset)
        {
            var next = Office.Advance(b, s, new StartShift(s.Day + 1));
            Expect(next.Accepted && next.State.Day == s.Day + 1, "day transition");
            if (s.Biscuits && s.Credits >= 2 && shortNights > 0)
            {
                if (s.Credits == 2) resetAtTwo++;
                else resetAboveTwo++;
                reset = true;
            }
            shortNights = s.Biscuits && s.Credits < 2 ? shortNights + 1 : 0;
            int cost = shortNights switch { 0 or 1 => 0, 2 => 3, _ => 6 };
            if (shortNights > 0)
            {
                streak[Math.Min(4, shortNights) - 1]++;
                if (reset) { warnedAgain++; reset = false; }
            }
            var m = next.State;
            Expect(m.Biscuits == s.Biscuits && s.Empty == (shortNights > 0) &&
                   s.Sulk == cost && m.Hungry == shortNights, "streak or rate");
            // Compare actual numbers after ordinary overnight drift, including saturation.
            int After(int value, int target, int delta) => Math.Clamp((9 * value + target) / 10 + delta, 0, 100);
            Expect(m.Loyalty == After(s.Loyalty, 45, -4 - cost) &&
                   m.Services == After(s.Services, 50, -4 - cost) &&
                   m.Tension == After(s.Tension, 45, 3 + cost), "morning effects");
            if (!sawLimit && cost > 0 && (m.Services == 0 || m.Loyalty == 0 || m.Tension == 100))
            {
                int services = After(s.Services, 50, -4), loyalty = After(s.Loyalty, 45, -4), heat = After(s.Tension, 45, 3);
                if (services < cost || loyalty < cost || heat + cost > 100)
                {
                    Console.WriteLine($"Clamped morning: seed {s.Seed}, tape {s.Tape}, awards '{s.Commend}', " +
                        $"rate {cost}, applied L/S/H {m.Loyalty-loyalty}/{m.Services-services}/{m.Tension-heat}");
                    sawLimit = true;
                }
            }
            Transitions++;
            return m;
        }

        public void Finish()
        {
            Expect(streak.All(n => n > 0) && resetAtTwo > 0 && resetAboveTwo > 0 && warnedAgain > 0, "coverage");
            Console.WriteLine($"PASS {Transitions} mornings, 0/3/6/6 tier observations {string.Join("/", streak)}, " +
                $"resets at 2 / above 2: {resetAtTwo}/{resetAboveTwo}, fresh warnings after reset {warnedAgain}");
        }
    }

    // One-step heuristic. Penalise squared shortfalls against five ending thresholds
    // plus a six-point buffer. No knowledge of future cards or random grants.
    static int Safety(Shift s, bool reserve)
    {
        static int Loss(int gap) => gap > 0 ? gap * gap : 0;
        int loss = Loss(41 - s.Stability) + Loss(35 - s.Services) + Loss(s.Tension - 71)
            + Loss(68 - s.Loyalty) + Loss(54 - s.Trust);
        if (reserve && s.Day < 10) loss += 25 * Math.Max(0, 2 - s.Credits) * (1 + s.Hungry);
        return 3 * Math.Min(5, s.Credits) - 10 * loss;
    }

    static Shift Play(Book book, int seed, Habit habit, bool biscuits, Nights nights, int bonus = 0)
    {
        var s = new Shift(seed, biscuits: biscuits);
        var random = habit == Habit.Random ? new Random(seed) : null;
        int shortNights = 0;
        bool reset = false;
        foreach (var card in book.cards)
        {
            if (s.Signed) s = nights.Next(book, s, ref shortNights, ref reset);
            Shift winner = null;
            int best = int.MinValue;
            for (int i = 0; i < card.options.Length; i++)
            {
                var opt = card.options[i];
                var candidate = Office.File(book, s, new FileDecision(card.id, i));
                Expect(candidate.Accepted == (s.Grade >= opt.rank && s.Credits >= opt.cost), "eligibility");
                if (!candidate.Accepted) continue;
                var after = candidate.State;
                int value = habit switch
                {
                    Habit.Expensive or Habit.LastTie => opt.cost,
                    Habit.NetPrice => -after.Credits,
                    Habit.Cheap => -opt.cost,
                    Habit.First => -i,
                    Habit.Random => random.Next(),
                    Habit.KeepTwo => opt.cost - (s.Credits - opt.cost < 2 ? 100 : 0),
                    Habit.AlternateDays => s.Day % 2 == 1 ? opt.cost : -opt.cost,
                    Habit.PriceCycle => s.Position % 3 == 1 ? -opt.cost : opt.cost,
                    Habit.Careful or Habit.IgnoreTin => Safety(after, habit == Habit.Careful),
                    _ => throw new ArgumentException(nameof(habit))
                };
                if (value > best || (value == best && habit == Habit.LastTie))
                {
                    best = value;
                    winner = after;
                }
            }
            Expect(winner != null && winner.Position == s.Position + 1 && winner.Hungry == shortNights, "progress");
            s = winner;
            if (bonus > 0 && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
            {
                var award = Office.Award(s, bonus);
                Expect(award.Accepted && award.State.Credits == s.Credits, "deferred award");
                s = award.State;
            }
        }
        Expect(s.Outcome != Ending.Pending && s.Biscuits == biscuits, "finish");
        var replay = Office.Replay(book, seed, s.Tape, commend: s.Commend, biscuits: biscuits);
        Expect(State(replay) == State(s) && replay.Hungry == s.Hungry && replay.Tape == s.Tape &&
               replay.Commend == s.Commend && replay.Biscuits == biscuits, "replay");
        return s;
    }

    public static void Run(Book book)
    {
        CheckProgress(book);
        CheckHistory(book);
        var nights = new Nights();
        var outcomes = new HashSet<Ending>();
        int runs = 0;
        void Panel(Habit habit, bool biscuits, bool spaced = false, int bonus = 0)
        {
            var tally = new int[5];
            Shift example = null;
            for (int i = 0; i < Runs; i++)
            {
                int seed = spaced ? 391 + i * 104729 : i;
                var end = Play(book, seed, habit, biscuits, nights, bonus);
                if (biscuits) outcomes.Add(end.Outcome);
                tally[(int)end.Outcome]++;
                if (end.Outcome == Ending.Ascension) example ??= end;
                runs++;
            }
            string group = spaced ? "spaced" : "0..399";
            Console.WriteLine($"Tin {group} {(biscuits ? "new" : "old")} +{bonus} {habit}: " +
                $"{tally[1]}/{tally[2]}/{tally[3]}/{tally[4]}");
            if (biscuits && !spaced && bonus == 0 && tally[1] > Runs / 5 && habit != Habit.Careful && habit != Habit.IgnoreTin)
                Console.WriteLine($"Over 20% {habit} seed {example.Seed}, tape {example.Tape}");
        }
        Console.WriteLine("Tin counts per 400: Ascension / Consolidation / Betrayal / Collapse");
        foreach (var habit in Enum.GetValues<Habit>())
        {
            Panel(habit, false);
            Panel(habit, true);
            Panel(habit, true, spaced: true);
        }
        Panel(Habit.Expensive, false, spaced: true);
        Panel(Habit.NetPrice, false, spaced: true);
        Panel(Habit.Expensive, true, bonus: 1);
        Panel(Habit.Expensive, true, bonus: 2);
        foreach (var habit in new[] { Habit.Expensive, Habit.NetPrice, Habit.AlternateDays, Habit.PriceCycle, Habit.Careful })
        {
            var menu = Menu.Select(seed => Play(book, seed, habit, true, nights)).ToArray();
            Console.WriteLine($"Menu {habit}: {string.Join(", ", menu.Select(s => s.Outcome))}");
            var win = menu.FirstOrDefault(s => s.Outcome == Ending.Ascension);
            if (win != null) Console.WriteLine($"Menu witness {habit} seed {win.Seed}, tape {win.Tape}");
            runs += menu.Length;
        }
        Expect(outcomes.Count == 4 && nights.Transitions == runs * 9, "outcomes and mornings");
        nights.Finish();
        Console.WriteLine($"PASS {runs} campaigns + replays, all endings, 8 pre-biscuit snapshots and every card's fallback");
    }
}
