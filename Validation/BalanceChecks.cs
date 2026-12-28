using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Veyr;

// D47 final balance. New campaigns ask for 64 Loyalty and 52 Trust at the top floor;
// ledgers begun before that change keep 62 and 48. These checks fail if a blind fixed
// pattern reaches 40% Ascension, if careful play falls below 85%, if ordinary random
// play loses an ending, or if early ordinary play is locked out of a good ending
// without the warning the briefing already shows.
static class BalanceChecks
{
    const int FixedRuns = 600;
    const int RandomRuns = 2000;
    const int LockoutRuns = 120;
    const int BeamWidth = 24;
    const string OldRise = "0020112000110110100010010010210000000111001001011100101110010001100001000211";
    const string LegacyWeek = "0010100100200111010011001101210000021000101001011111110100010111100101110000";

    static void Require(bool ok, string why)
    {
        if (!ok) throw new InvalidOperationException("Balance check: " + why);
    }

    sealed class Move
    {
        public int Index, Cost;
        public Shift After;
    }

    sealed class Habit
    {
        public string Name;
        public Func<Shift, Card, List<Move>, int, int, int> Pick;
    }

    static int Hash(int seed, int position, int salt) => unchecked((seed * 73856093) ^ (position * 19349663) ^ (salt * 83492791));

    static int BestBy(List<Move> moves, Func<Move, int> score)
    {
        int best = 0, bestScore = score(moves[0]);
        for (int i = 1; i < moves.Count; i++)
        {
            int value = score(moves[i]);
            if (value > bestScore) { bestScore = value; best = i; }
        }
        return moves[best].Index;
    }

    static int WorstBy(List<Move> moves, Func<Move, int> score)
    {
        int worst = 0, worstScore = score(moves[0]);
        for (int i = 1; i < moves.Count; i++)
        {
            int value = score(moves[i]);
            if (value < worstScore) { worstScore = value; worst = i; }
        }
        return moves[worst].Index;
    }

    static int Expensive(List<Move> moves) => BestBy(moves, x => x.Cost);
    static int Cheap(List<Move> moves) => WorstBy(moves, x => x.Cost);

    static List<Move> Legal(Book book, Shift s, Card c)
    {
        var list = new List<Move>(c.options.Length);
        for (int i = 0; i < c.options.Length; i++)
        {
            var r = Office.File(book, s, new FileDecision(c.id, i));
            if (r.Accepted) list.Add(new Move { Index = i, Cost = c.options[i].cost, After = r.State });
        }
        return list;
    }

    // The same one-step Safety heuristic as tools/BalanceLab: margins over the good-ending
    // floors plus the tin reserve. It knows no future cards or random grants.
    static int Safety(Shift s)
    {
        static int Loss(int gap) => gap > 0 ? gap * gap : 0;
        int loss = Loss(41 - s.Stability) + Loss(35 - s.Services) + Loss(s.Tension - 71)
            + Loss(68 - s.Loyalty) + Loss(54 - s.Trust);
        if (s.Day < 10) loss += 25 * Math.Max(0, 2 - s.Credits) * (1 + s.Hungry);
        return 3 * Math.Min(5, s.Credits) - 10 * loss;
    }

    static List<Habit> FixedHabits()
    {
        var habits = new List<Habit>
        {
            new() { Name = "First", Pick = (s, c, l, prev, seed) => l[0].Index },
            new() { Name = "Middle", Pick = (s, c, l, prev, seed) => l[(l.Count - 1) / 2].Index },
            new() { Name = "Last", Pick = (s, c, l, prev, seed) => l[^1].Index },
            new() { Name = "MostExpensive", Pick = (s, c, l, prev, seed) => Expensive(l) },
            new() { Name = "Cheapest", Pick = (s, c, l, prev, seed) => Cheap(l) },
            new() { Name = "CopyPrevious", Pick = (s, c, l, prev, seed) => l.Any(x => x.Index == prev) ? prev : l[0].Index },
        };
        for (int k = 2; k <= 4; k++)
        {
            int total = 1 << k;
            for (int mask = 0; mask < total; mask++)
            {
                if (mask == 0 || mask == total - 1) continue;
                var pattern = new char[k];
                for (int b = 0; b < k; b++) pattern[b] = (mask & (1 << (k - 1 - b))) != 0 ? 'E' : 'C';
                string echelon = new string(pattern);
                habits.Add(new Habit
                {
                    Name = $"Cycle{k}-{echelon}",
                    Pick = (s, c, l, prev, seed) => echelon[s.Position % echelon.Length] == 'E' ? Expensive(l) : Cheap(l)
                });
            }
        }
        habits.Add(new Habit { Name = "OddDaysExpensive", Pick = (s, c, l, prev, seed) => s.Day % 2 == 1 ? Expensive(l) : Cheap(l) });
        habits.Add(new Habit { Name = "EvenDaysExpensive", Pick = (s, c, l, prev, seed) => s.Day % 2 == 1 ? Cheap(l) : Expensive(l) });
        return habits;
    }

    static Shift Play(Book book, int seed, Func<Shift, Card, List<Move>, int, int, int> pick, int bonusGrade)
    {
        var s = new Shift(seed);
        int prevPick = -1;
        for (int guard = 0; guard < 400; guard++)
        {
            if (s.Outcome != Ending.Pending) break;
            if (s.Signed)
            {
                var advance = Office.Advance(book, s, new StartShift(s.Day + 1));
                if (!advance.Accepted) break;
                s = advance.State;
                continue;
            }
            var card = book.cards[s.Position];
            var legal = Legal(book, s, card);
            if (legal.Count == 0) break;
            int p = pick(s, card, legal, prevPick, seed);
            var chosen = legal.FirstOrDefault(x => x.Index == p);
            if (chosen == null) throw new InvalidOperationException("Balance check: habit picked an ineligible option");
            prevPick = p;
            s = chosen.After;
            if (bonusGrade >= 0 && !s.Signed && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
            {
                var award = Office.Award(s, bonusGrade);
                if (!award.Accepted) throw new InvalidOperationException("Balance check: award refused");
                s = award.State;
            }
            if (s.Outcome != Ending.Pending) break;
            if (s.Signed && s.Day >= book.DayCount) break;
        }
        if (s.Outcome == Ending.Pending) throw new InvalidOperationException("Balance check: campaign stuck on day " + s.Day);
        return s;
    }

    static int RandomPick(Shift s, Card c, List<Move> legal, int prev, int seed) =>
        legal[new Random(Hash(seed, s.Position, 0x1111)).Next(legal.Count)].Index;

    static int CarefulPick(Shift s, Card c, List<Move> legal, int prev, int seed) => BestBy(legal, x => Safety(x.After));

    static bool Warned(Shift s) => s.Stability < 35 || s.Services < 29 || s.Tension >= 78 ||
        s.Loyalty < 40 || (s.Trust < 42 && s.Ceremony > s.Ledger);

    // A bounded forward search for any good ending (Ascension or Consolidation).
    // Ignoring desk awards can only make a path harder, so "none" is a conservative
    // statement that no good ending was found, never a claim that none exists.
    static string GoodPath(Book book, Shift start)
    {
        var beam = new List<Shift> { start };
        for (int step = 0; step < 120 && beam.Count > 0; step++)
        {
            var next = new List<Shift>();
            foreach (var s in beam)
            {
                if (s.Outcome == Ending.Ascension || s.Outcome == Ending.Consolidation) return s.Outcome.ToString();
                if (s.Outcome != Ending.Pending) continue;
                if (s.Signed)
                {
                    var advance = Office.Advance(book, s, new StartShift(s.Day + 1));
                    if (advance.Accepted) next.Add(advance.State);
                    continue;
                }
                var card = book.cards[s.Position];
                for (int i = 0; i < card.options.Length; i++)
                {
                    var r = Office.File(book, s, new FileDecision(card.id, i));
                    if (r.Accepted) next.Add(r.State);
                }
            }
            if (next.Count == 0) break;
            var seen = new HashSet<string>();
            beam = next
                .Select(x => new { State = x, Score = PathScore(x) })
                .OrderByDescending(x => x.Score)
                .Where(x => seen.Add(PathKey(x.State)))
                .Take(BeamWidth)
                .Select(x => x.State)
                .ToList();
        }
        return "none";
    }

    static string PathKey(Shift s) =>
        $"{s.Day},{s.Local},{s.Cases},{(s.Signed ? 1 : 0)},{s.Grade},{s.Credits},{s.Stability},{s.Loyalty},{s.Services},{s.Tension},{s.Trust},{s.Ceremony},{s.Works},{s.Ledger},{s.Hungry},{s.Commend},{s.Bid}";

    static double PathScore(Shift x)
    {
        double bad = 0;
        if (x.Stability < 35) bad += 1000; else if (x.Stability < 41) bad += 41 - x.Stability;
        if (x.Services < 29) bad += 1000; else if (x.Services < 35) bad += 35 - x.Services;
        if (x.Tension >= 78) bad += 1000; else if (x.Tension > 71) bad += x.Tension - 71;
        if (x.Loyalty < 40) bad += 1000; else if (x.Loyalty < 64) bad += (64 - x.Loyalty) * 3;
        if (x.Trust < 42 && x.Ceremony > x.Ledger) bad += 1000; else if (x.Trust < 52) bad += (52 - x.Trust) * 2;
        if (x.Standing < 55) bad += (55 - x.Standing) * 2;
        bad -= Math.Min(x.Credits, 6) * 2;
        if (x.Biscuits && x.Empty) bad += 8 * (1 + x.Hungry);
        return -bad + x.Loyalty * .1 + x.Trust * .1;
    }

    public static void Run(Book book)
    {
        var fixedHabits = FixedHabits();
        int campaigns = 0;
        foreach (int bonus in new[] { 0, 1, 2 })
        {
            int worstCount = -1;
            string worst = "";
            int total = 0;
            foreach (var habit in fixedHabits)
            {
                int ascension = 0;
                for (int i = 0; i < FixedRuns; i++)
                {
                    if (Play(book, i, habit.Pick, bonus).Outcome == Ending.Ascension) ascension++;
                    campaigns++;
                }
                total++;
                if (ascension > worstCount) { worstCount = ascension; worst = habit.Name; }
                double pct = 100.0 * ascension / FixedRuns;
                Require(pct < 40.0, $"{habit.Name} at duty grade {bonus}: Ascension {pct:0.0}% is not under 40%");
            }
            Require(total == 30, "all 30 fixed blind patterns covered");
            double worstPct = 100.0 * worstCount / FixedRuns;

            int careful = 0;
            for (int i = 0; i < FixedRuns; i++)
            {
                if (Play(book, i, CarefulPick, bonus).Outcome == Ending.Ascension) careful++;
                campaigns++;
            }
            double carefulPct = 100.0 * careful / FixedRuns;
            Require(carefulPct > 85.0, $"Careful play at duty grade {bonus}: Ascension {carefulPct:0.0}% is not above 85%");

            var endings = new int[5];
            for (int i = 0; i < RandomRuns; i++)
            {
                var end = Play(book, i, RandomPick, bonus);
                endings[(int)end.Outcome]++;
                campaigns++;
            }
            int largest = 0;
            for (int e = 1; e <= 4; e++)
            {
                double share = 100.0 * endings[e] / RandomRuns;
                Require(share >= 3.0, $"ordinary random play at duty grade {bonus}: {(Ending)e} only {share:0.0}%");
                largest = Math.Max(largest, endings[e]);
            }
            double largestShare = 100.0 * largest / RandomRuns;
            Require(largestShare <= 60.0, $"ordinary random play at duty grade {bonus}: one ending has {largestShare:0.0}%");
            Console.WriteLine($"Balance grade {bonus}: best fixed {worst} {worstPct:0.0}%, Careful {carefulPct:0.0}%, " +
                $"Random {100.0 * endings[1] / RandomRuns:0.0}/{100.0 * endings[2] / RandomRuns:0.0}/" +
                $"{100.0 * endings[3] / RandomRuns:0.0}/{100.0 * endings[4] / RandomRuns:0.0}");
        }

        // Old saves keep the thresholds they started with. This real 62-Loyalty Ascension
        // tape was the reference rising campaign; under the new terms it is a Consolidation.
        var oldRules = Office.Replay(book, 391, OldRise, balanced: false);
        Require(!oldRules.Balanced && oldRules.Outcome == Ending.Ascension && oldRules.Loyalty == 62,
            "old terms keep the 62-Loyalty rising campaign as Ascension");
        var newRules = Office.Replay(book, 391, OldRise);
        Require(newRules.Balanced && newRules.Outcome == Ending.Consolidation,
            "new terms move that rising campaign to Consolidation");
        Require(!new Shift(391, legacy: true).Balanced && !new Shift(391, biscuits: false).Balanced &&
            !new Shift(391, earlier: true).Balanced && !Office.Replay(book, 1607, LegacyWeek, legacy: true).Balanced &&
            new Shift(391).Balanced, "only new campaigns take the new terms");

        string phrases = File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Phrases.json");
        Require(phrases.Contains("finish as Director with 64 Loyalty, 52 Trust and one office at 55"),
            "the briefing phrase states the new thresholds");
        Require(!phrases.Contains("62 Loyalty, 48 Trust"), "no live phrase still promises the old thresholds");

        // Ordinary uneven play is not locked out of a good ending before day six without
        // the warning the briefing already shows (the five bad-outcome floors).
        int snapshots = 0, goodPaths = 0, noPathWarned = 0, noPathSilent = 0, earlySilent = 0;
        int[] byDay = new int[8];
        for (int seed = 0; seed < LockoutRuns; seed++)
        {
            var s = new Shift(seed);
            for (int guard = 0; guard < 400 && s.Outcome == Ending.Pending; guard++)
            {
                if (s.Signed)
                {
                    var advance = Office.Advance(book, s, new StartShift(s.Day + 1));
                    if (!advance.Accepted) break;
                    s = advance.State;
                    continue;
                }
                if (s.Local == 0 && s.Day >= 2 && s.Day <= 6)
                {
                    snapshots++;
                    byDay[s.Day]++;
                    string path = GoodPath(book, s);
                    if (path == "Ascension" || path == "Consolidation") goodPaths++;
                    else if (Warned(s)) noPathWarned++;
                    else
                    {
                        noPathSilent++;
                        if (s.Day < 6) earlySilent++;
                    }
                }
                var card = book.cards[s.Position];
                var legal = Legal(book, s, card);
                if (legal.Count == 0) break;
                s = legal.First(x => x.Index == RandomPick(s, card, legal, -1, seed)).After;
                if (s.Outcome != Ending.Pending) break;
            }
        }
        Require(snapshots > 0 && noPathSilent == 0,
            $"ordinary play locked out before day 6 without a warning ({noPathSilent} silent, {earlySilent} before day 6)");
        Console.WriteLine($"Balance lockout: {snapshots} ordinary morning snapshots on days 2-6 " +
            $"(days {string.Join("/", byDay.Skip(2).Take(5))}): {goodPaths} still have a good path, " +
            $"{noPathWarned} have none and show a warning, {noPathSilent} silent");
        Console.WriteLine($"PASS final balance: {campaigns} campaigns, 30 fixed patterns under 40%, Careful above 85%, " +
            "all four endings for ordinary play, old saves on 62/48, new saves on 64/52, brief wording matches");
    }
}
