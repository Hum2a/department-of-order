using System.Globalization;
using System.Text;
using System.Text.Json;
using Veyr;

namespace BalanceLab;

internal static class Program
{
    static int Runs = 1000;
    static int SeedBase = 0;
    static int PrimaryBonus = 0;
    const int CardCount = 76;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly JsonSerializerOptions JsonOpts = new() { IncludeFields = true };

    static string FindRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Assets", "DepartmentOfOrder", "Content", "Resources", "Docket.json")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new InvalidOperationException("Could not find repository root (Assets/DepartmentOfOrder/Content/Resources/Docket.json)");
    }

    static string Root = FindRoot();
    static string DocketPath => Path.Combine(Root, "Assets", "DepartmentOfOrder", "Content", "Resources", "Docket.json");
    static string DocketJson => File.ReadAllText(DocketPath);

    static Book LoadBook()
    {
        var book = JsonSerializer.Deserialize<Book>(DocketJson, JsonOpts);
        book.Validate();
        return book;
    }

    internal readonly struct Cand
    {
        public readonly int Index;
        public readonly Option Opt;
        public readonly Shift After;
        public Cand(int index, Option opt, Shift after) { Index = index; Opt = opt; After = after; }
    }

    internal sealed class Habit
    {
        public string Name;
        public Func<Shift, Card, List<Cand>, int, int, int> Pick; // state, card, legal, campaign seed, previous pick -> option index
        public string Rule = "";
    }

    static int Hash(int seed, int position, int salt) => unchecked((seed * 73856093) ^ (position * 19349663) ^ (salt * 83492791));

    static List<Cand> Legal(Book book, Shift s, Card c)
    {
        var list = new List<Cand>(c.options.Length);
        for (int i = 0; i < c.options.Length; i++)
        {
            var r = Office.File(book, s, new FileDecision(c.id, i));
            if (r.Accepted) list.Add(new Cand(i, c.options[i], r.State));
        }
        return list;
    }

    static int BestBy(List<Cand> legal, Func<Cand, int> score)
    {
        int best = 0, bestScore = score(legal[0]);
        for (int i = 1; i < legal.Count; i++)
        {
            int v = score(legal[i]);
            if (v > bestScore) { bestScore = v; best = i; }
        }
        return legal[best].Index;
    }

    static int WorstBy(List<Cand> legal, Func<Cand, int> score)
    {
        int best = 0, bestScore = score(legal[0]);
        for (int i = 1; i < legal.Count; i++)
        {
            int v = score(legal[i]);
            if (v < bestScore) { bestScore = v; best = i; }
        }
        return legal[best].Index;
    }

    static int Safety(Shift s, bool reserve, bool biscuits = true)
    {
        static int Loss(int gap) => gap > 0 ? gap * gap : 0;
        int loss = Loss(41 - s.Stability) + Loss(35 - s.Services) + Loss(s.Tension - 71)
            + Loss(68 - s.Loyalty) + Loss(54 - s.Trust);
        if (reserve && biscuits && s.Day < 10) loss += 25 * Math.Max(0, 2 - s.Credits) * (1 + s.Hungry);
        return 3 * Math.Min(5, s.Credits) - 10 * loss;
    }

    static int Expensive(List<Cand> legal) => BestBy(legal, x => x.Opt.cost);
    static int Cheap(List<Cand> legal) => WorstBy(legal, x => x.Opt.cost);

    static int NearestLimitPick(Shift s, List<Cand> legal)
    {
        int[] slack =
        {
            s.Stability - 35,
            s.Services - 29,
            77 - s.Tension,
            s.Loyalty - 40,
            s.Trust - 42,
        };
        int stat = 0;
        for (int i = 1; i < slack.Length; i++) if (slack[i] < slack[stat]) stat = i;
        return stat switch
        {
            0 => BestBy(legal, x => x.After.Stability),
            1 => BestBy(legal, x => x.After.Services),
            2 => WorstBy(legal, x => x.After.Tension),
            3 => BestBy(legal, x => x.After.Loyalty),
            _ => BestBy(legal, x => x.After.Trust),
        };
    }

    static List<Habit> BuildHabits()
    {
        var habits = new List<Habit>
        {
            new() { Name = "Random", Rule = "uniform over eligible options", Pick = (s, c, l, seed, prev) => l[new Random(Hash(seed, s.Position, 0x1111)).Next(l.Count)].Index },
            new() { Name = "First", Rule = "lowest eligible index", Pick = (s, c, l, seed, prev) => l[0].Index },
            new() { Name = "Middle", Rule = "lower median eligible index", Pick = (s, c, l, seed, prev) => l[(l.Count - 1) / 2].Index },
            new() { Name = "Last", Rule = "highest eligible index", Pick = (s, c, l, seed, prev) => l[^1].Index },
            new() { Name = "MostExpensive", Rule = "highest listed cost, ties lowest index", Pick = (s, c, l, seed, prev) => Expensive(l) },
            new() { Name = "Cheapest", Rule = "lowest listed cost, ties lowest index", Pick = (s, c, l, seed, prev) => Cheap(l) },
        };

        for (int k = 2; k <= 4; k++)
        {
            int total = 1 << k;
            for (int mask = 0; mask < total; mask++)
            {
                if (mask == 0 || mask == total - 1) continue; // all-cheap and all-expensive are the plain habits above
                var sb = new StringBuilder();
                for (int b = 0; b < k; b++) sb.Append((mask & (1 << (k - 1 - b))) != 0 ? 'E' : 'C');
                string pattern = sb.ToString();
                habits.Add(new Habit
                {
                    Name = $"Cycle{k}-{pattern}",
                    Rule = $"position % {k} -> {pattern}",
                    Pick = (s, c, l, seed, prev) =>
                    {
                        bool exp = pattern[s.Position % pattern.Length] == 'E';
                        return exp ? Expensive(l) : Cheap(l);
                    }
                });
            }
        }

        habits.Add(new Habit { Name = "MaxStability", Rule = "greedy resulting Stability", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Stability) });
        habits.Add(new Habit { Name = "MaxLoyalty", Rule = "greedy resulting Loyalty", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Loyalty) });
        habits.Add(new Habit { Name = "MaxServices", Rule = "greedy resulting Services", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Services) });
        habits.Add(new Habit { Name = "MinTension", Rule = "greedy lowest resulting Tension", Pick = (s, c, l, seed, prev) => WorstBy(l, x => x.After.Tension) });
        habits.Add(new Habit { Name = "MaxTrust", Rule = "greedy resulting Trust", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Trust) });
        habits.Add(new Habit { Name = "MaxCredits", Rule = "greedy resulting Credits", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Credits) });
        habits.Add(new Habit { Name = "MaxStanding", Rule = "greedy resulting max office standing", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Standing) });

        habits.Add(new Habit { Name = "ServeCeremony", Rule = "greedy Ceremony standing", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Ceremony) });
        habits.Add(new Habit { Name = "ServeWorks", Rule = "greedy Works standing", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Works) });
        habits.Add(new Habit { Name = "ServeLedger", Rule = "greedy Ledger standing", Pick = (s, c, l, seed, prev) => BestBy(l, x => x.After.Ledger) });

        habits.Add(new Habit
        {
            Name = "CopyPrevious",
            Rule = "previous option index if eligible, else lowest eligible index",
            Pick = (s, c, l, seed, prev) => l.Any(x => x.Index == prev) ? prev : l[0].Index
        });

        habits.Add(new Habit { Name = "Careful", Rule = "one-step Safety heuristic with tin reserve", Pick = (s, c, l, seed, prev) => BestBy(l, x => Safety(x.After, true)) });

        habits.Add(new Habit
        {
            Name = "SensibleHuman",
            Rule = "protect stat closest to its Outcome limit; 10% random eligible error",
            Pick = (s, c, l, seed, prev) =>
            {
                var rng = new Random(Hash(seed, s.Position, 0x2222));
                if (rng.NextDouble() < 0.10) return l[rng.Next(l.Count)].Index;
                return NearestLimitPick(s, l);
            }
        });

        habits.Add(new Habit { Name = "OddDaysExpensive", Rule = "expensive on odd days, cheap on even days", Pick = (s, c, l, seed, prev) => s.Day % 2 == 1 ? Expensive(l) : Cheap(l) });
        habits.Add(new Habit { Name = "EvenDaysExpensive", Rule = "cheap on odd days, expensive on even days", Pick = (s, c, l, seed, prev) => s.Day % 2 == 1 ? Cheap(l) : Expensive(l) });

        habits.Add(new Habit
        {
            Name = "KeepTin",
            Rule = "most expensive option leaving >=2 Cr; else cheapest",
            Pick = (s, c, l, seed, prev) =>
            {
                var ok = l.Where(x => x.After.Credits >= 2).ToList();
                return ok.Count > 0 ? BestBy(ok, x => x.Opt.cost) : Cheap(l);
            }
        });

        habits.Add(new Habit
        {
            Name = "ChaseRebate",
            Rule = "match bid when offered; else highest resulting Credits",
            Pick = (s, c, l, seed, prev) =>
            {
                if (s.OfferAt(c) && l.Any(x => x.Index == s.Bid)) return s.Bid;
                return BestBy(l, x => x.After.Credits);
            }
        });

        return habits;
    }

    internal sealed class Metrics
    {
        public int[] Endings = new int[5];
        public long Stability, Loyalty, Services, Tension, Trust, Credits, Grade, Standing;
        public long HungryEvenings, Demotions, BlockedOptions, BlockedDecisions, Decisions, Evenings;
        public bool Stuck;
        public int StuckDay;
        public int SumEndingScore;

        public void Add(Metrics other)
        {
            for (int i = 0; i < 5; i++) Endings[i] += other.Endings[i];
            Stability += other.Stability; Loyalty += other.Loyalty; Services += other.Services;
            Tension += other.Tension; Trust += other.Trust; Credits += other.Credits;
            Grade += other.Grade; Standing += other.Standing; HungryEvenings += other.HungryEvenings;
            Demotions += other.Demotions; BlockedOptions += other.BlockedOptions;
            BlockedDecisions += other.BlockedDecisions; Decisions += other.Decisions;
            Evenings += other.Evenings; SumEndingScore += other.SumEndingScore;
            if (other.Stuck) { Stuck = true; StuckDay = other.StuckDay; }
        }
    }

    static int EndingScore(Ending e) => e switch { Ending.Ascension => 3, Ending.Consolidation => 2, Ending.Betrayal => 1, Ending.Collapse => 0, _ => -1 };

    static Metrics PlayCampaign(Book book, int seed, Habit habit, int bonusGrade)
    {
        var m = new Metrics();
        var s = new Shift(seed);
        int prevPick = -1;
        try
        {
            for (int guard = 0; guard < 400; guard++)
            {
                if (s.Outcome != Ending.Pending) break;
                if (s.Signed)
                {
                    int oldGrade = s.Grade;
                    var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                    if (!adv.Accepted) { m.Stuck = true; m.StuckDay = s.Day; break; }
                    s = adv.State;
                    if (s.Grade < oldGrade) m.Demotions++;
                    continue;
                }
                var c = book.cards[s.Position];
                for (int i = 0; i < c.options.Length; i++)
                    if (c.options[i].rank <= s.Grade && c.options[i].cost > s.Credits) m.BlockedOptions++;
                int blockedHere = 0;
                for (int i = 0; i < c.options.Length; i++)
                    if (c.options[i].rank <= s.Grade && c.options[i].cost > s.Credits) blockedHere++;
                if (blockedHere > 0) m.BlockedDecisions++;
                m.Decisions++;
                var legal = Legal(book, s, c);
                if (legal.Count == 0) { m.Stuck = true; m.StuckDay = s.Day; break; }
                int pick = habit.Pick(s, c, legal, seed, prevPick);
                var chosen = legal.FirstOrDefault(x => x.Index == pick);
                if (!legal.Any(x => x.Index == pick)) throw new InvalidOperationException("habit picked illegal option " + habit.Name);
                prevPick = pick;
                s = chosen.After;
                if (s.Signed)
                {
                    m.Evenings++;
                    if (s.Credits < Shift.Tin) m.HungryEvenings++;
                }
                if (bonusGrade >= 0 && !s.Signed && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
                {
                    var aw = Office.Award(s, bonusGrade);
                    if (!aw.Accepted) throw new InvalidOperationException("award refused");
                    s = aw.State;
                }
                if (s.Outcome != Ending.Pending) break;
                if (s.Signed && s.Day >= book.DayCount) break;
            }
        }
        catch (Exception)
        {
            m.Stuck = true;
            m.StuckDay = s.Day;
            return m;
        }
        if (s.Outcome == Ending.Pending) { m.Stuck = true; m.StuckDay = s.Day; return m; }
        m.Endings[(int)s.Outcome]++;
        m.Stability += s.Stability; m.Loyalty += s.Loyalty; m.Services += s.Services;
        m.Tension += s.Tension; m.Trust += s.Trust; m.Credits += s.Credits;
        m.Grade += s.Grade; m.Standing += s.Standing;
        m.SumEndingScore += EndingScore(s.Outcome);
        return m;
    }

    static (double lo, double hi) Wilson(int k, int n)
    {
        const double z = 1.959963984540054;
        double p = k / (double)n;
        double den = 1 + z * z / n;
        double centre = (p + z * z / (2 * n)) / den;
        double half = z * Math.Sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / den;
        return (Math.Max(0, centre - half), Math.Min(1, centre + half));
    }

    static string Pct(int k, int n) => (100.0 * k / n).ToString("0.0", Inv);
    static string ShareCI(int k, int n)
    {
        var (lo, hi) = Wilson(k, n);
        return Pct(k, n) + " [" + (100 * lo).ToString("0.0", Inv) + "," + (100 * hi).ToString("0.0", Inv) + "]";
    }
    static string Avg(long sum, int n, string fmt = "0.0") => (sum / (double)n).ToString(fmt, Inv);

    static void PrintHabitTable(StringBuilder sb, string title, Book book, List<Habit> habits, int bonusGrade)
    {
        sb.AppendLine(title);
        sb.AppendLine("Endings: Ascension / Consolidation / Betrayal / Collapse, percent [95% Wilson CI].");
        sb.AppendLine("Final: avg Stability/Loyalty/Services/Tension/Trust/Credits, Grade, Standing. Hungry = avg evenings below 2 Cr (days 1-10).");
        sb.AppendLine("Demotions = avg per campaign. Blocked = avg money-blocked options per campaign / % of decisions with >=1 money-blocked option.");
        sb.AppendLine();
        sb.AppendLine("| Habit | Ascension | Consolidation | Betrayal | Collapse | Final S/L/Sv/T/Tr/Cr | Gr | St | Hungry | Demot | Blocked |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var h in habits)
        {
            var m = new Metrics();
            for (int i = 0; i < Runs; i++) m.Add(PlayCampaign(book, SeedBase + i, h, bonusGrade));
            var e = m.Endings;
            string finals = string.Join("/",
                new[] { Avg(m.Stability, Runs), Avg(m.Loyalty, Runs), Avg(m.Services, Runs), Avg(m.Tension, Runs), Avg(m.Trust, Runs), Avg(m.Credits, Runs) });
            sb.AppendLine($"| {h.Name} | {ShareCI(e[1], Runs)} | {ShareCI(e[2], Runs)} | {ShareCI(e[3], Runs)} | {ShareCI(e[4], Runs)} | {finals} | {Avg(m.Grade, Runs)} | {Avg(m.Standing, Runs)} | {Avg(m.HungryEvenings, Runs)} | {Avg(m.Demotions, Runs, "0.00")} | {Avg(m.BlockedOptions, Runs)} / {Pct((int)m.BlockedDecisions, (int)m.Decisions)}% |");
            if (m.Stuck) sb.AppendLine($"STUCK habit {h.Name} day {m.StuckDay}");
        }
        sb.AppendLine();
    }

    // ---------------- Swap analysis ----------------

    internal sealed class CardSens
    {
        public int Position, Day, Opps, Swaps, Flips, Down, Up;
        public long ScoreDelta; // sum of (alt ending score - baseline ending score) over swaps
        public string Id, Title;
    }

    static List<Metrics> RunSwapAnalysis(StringBuilder sb, Book book, Habit cycle, int bonusGrade, int runs)
    {
        var baseCampaigns = new List<Shift[]>();
        var basePicks = new List<int[]>();
        var baseOutcomes = new List<Ending>();
        for (int i = 0; i < runs; i++)
        {
            int seed = SeedBase + i;
            var states = new Shift[CardCount];
            var picks = new int[CardCount];
            var s = new Shift(seed);
            int prevPick = -1;
            for (int pos = 0; pos < CardCount; pos++)
            {
                if (s.Signed)
                {
                    s = Office.Advance(book, s, new StartShift(s.Day + 1)).State;
                }
                var c = book.cards[s.Position];
                states[pos] = s;
                var legal = Legal(book, s, c);
                int pick = cycle.Pick(s, c, legal, seed, prevPick);
                picks[pos] = pick;
                prevPick = pick;
                s = legal.First(x => x.Index == pick).After;
                if (!s.Signed && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
                    s = Office.Award(s, bonusGrade).State;
            }
            baseCampaigns.Add(states);
            basePicks.Add(picks);
            baseOutcomes.Add(s.Outcome);
        }

        var byCard = new Dictionary<int, CardSens>();
        for (int pos = 0; pos < CardCount; pos++)
        {
            var c = book.cards[pos];
            byCard[pos] = new CardSens { Position = pos, Day = c.Day, Id = c.id, Title = c.title };
        }

        for (int i = 0; i < runs; i++)
        {
            int seed = SeedBase + i;
            var baseline = baseOutcomes[i];
            int baseScore = EndingScore(baseline);
            for (int pos = 0; pos < CardCount; pos++)
            {
                var s = baseCampaigns[i][pos];
                if (s.Position != pos) throw new InvalidOperationException("swap position mismatch");
                var c = book.cards[pos];
                var legal = Legal(book, s, c);
                if (legal.Count < 2) continue;
                int pick = basePicks[i][pos];
                var sens = byCard[pos];
                sens.Opps++;
                foreach (var alt in legal)
                {
                    if (alt.Index == pick) continue;
                    sens.Swaps++;
                    var end = ContinueCampaign(book, seed, cycle, s, pos, alt, bonusGrade);
                    int altScore = EndingScore(end);
                    int delta = altScore - baseScore;
                    sens.ScoreDelta += delta;
                    if (end != baseline)
                    {
                        sens.Flips++;
                        if (baseline == Ending.Ascension && end != Ending.Ascension) sens.Down++;
                        else if (baseline != Ending.Ascension && end == Ending.Ascension) sens.Up++;
                    }
                }
            }
        }

        var list = byCard.Values.OrderByDescending(x => x.Down).ThenByDescending(x => Math.Abs(x.ScoreDelta)).ThenBy(x => x.Position).ToList();
        sb.AppendLine($"Swap sensitivity for {cycle.Name} (grade-{bonusGrade} duty bonus), seeds {SeedBase}..{SeedBase + runs - 1}:");
        sb.AppendLine("Each deciding card is swapped, one at a time, to every other eligible option, then the rest of the campaign is played with the same habit rule.");
        sb.AppendLine("Opps = campaigns where an alternative was eligible; Swaps = alternative options tried; Flip = ending changed; Down/Up = Ascension lost/gained.");
        sb.AppendLine("dScore = mean ending score change per swap (Ascension 3, Consolidation 2, Betrayal 1, Collapse 0).");
        sb.AppendLine();
        sb.AppendLine("| Pos | Day | Card | Title | Opps | Swaps | Flip% | Down | Up | dScore |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var x in list.Take(18))
        {
            string flip = x.Swaps > 0 ? Pct(x.Flips, x.Swaps) : "0.0";
            string ds = x.Swaps > 0 ? (x.ScoreDelta / (double)x.Swaps).ToString("+0.000;-0.000;0.000", Inv) : "0.000";
            sb.AppendLine($"| {x.Position} | {x.Day} | {x.Id} | {x.Title.Trim()} | {x.Opps} | {x.Swaps} | {flip} | {x.Down} | {x.Up} | {ds} |");
        }
        sb.AppendLine();
        var byDay = list.GroupBy(x => x.Day).OrderBy(g => g.Key).ToList();
        sb.AppendLine($"| Day | Opps | Swaps | Flips | Down | Up | Flip% | dScore |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var g in byDay)
        {
            int swaps = g.Sum(x => x.Swaps), flips = g.Sum(x => x.Flips), down = g.Sum(x => x.Down), up = g.Sum(x => x.Up);
            long dsum = g.Sum(x => x.ScoreDelta);
            string flip = swaps > 0 ? Pct(flips, swaps) : "0.0";
            string ds = swaps > 0 ? (dsum / (double)swaps).ToString("+0.000;-0.000;0.000", Inv) : "0.000";
            sb.AppendLine($"| {g.Key} | {g.Sum(x => x.Opps)} | {swaps} | {flips} | {down} | {up} | {flip} | {ds} |");
        }
        sb.AppendLine();
        return null;
    }

    // Plays from the state just before position, forcing 'alt' at position, then continuing with habit.
    static Ending ContinueCampaign(Book book, int seed, Habit habit, Shift before, int position, Cand alt, int bonusGrade)
    {
        var s = alt.After;
        int prevPick = alt.Index;
        if (s.Signed)
        {
            if (s.Day >= book.DayCount) return s.Outcome;
            s = Office.Advance(book, s, new StartShift(s.Day + 1)).State;
        }
        if (bonusGrade >= 0 && !s.Signed && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
            s = Office.Award(s, bonusGrade).State;
        for (int pos = position + 1; pos < CardCount; pos++)
        {
            if (s.Signed)
            {
                if (s.Day >= book.DayCount) break;
                s = Office.Advance(book, s, new StartShift(s.Day + 1)).State;
            }
            var c = book.cards[s.Position];
            var legal = Legal(book, s, c);
            int pick = habit.Pick(s, c, legal, seed, prevPick);
            prevPick = pick;
            s = legal.First(x => x.Index == pick).After;
            if (s.Signed) { if (s.Day >= book.DayCount) break; continue; }
            if (bonusGrade >= 0 && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
                s = Office.Award(s, bonusGrade).State;
        }
        return s.Outcome;
    }

    // ---------------- Remedies ----------------

    internal sealed class Remedy
    {
        public string Id;
        public string Change;
        public Action<Book> Apply;
    }

    static Card CardById(Book b, string id) => b.cards.First(c => c.id == id);

    static int[] Effect(Option o) => new[]
    {
        -o.cost, o.stability, o.loyalty, o.services, -o.tension, o.trust,
        o.patron == 1 ? 4 : o.patron == 0 ? 0 : -1,
        o.patron == 2 ? 4 : o.patron == 0 ? 0 : -1,
        o.patron == 3 ? 4 : o.patron == 0 ? 0 : -1,
    };

    static bool Dominates(Option a, Option b)
    {
        var va = Effect(a); var vb = Effect(b);
        bool strict = false;
        for (int i = 0; i < va.Length; i++)
        {
            if (va[i] < vb[i]) return false;
            if (va[i] > vb[i]) strict = true;
        }
        return strict;
    }

    static int DominancePairs(Book b)
    {
        int n = 0;
        foreach (var c in b.cards)
            for (int i = 0; i < c.options.Length; i++)
                for (int j = 0; j < c.options.Length; j++)
                    if (i != j && Dominates(c.options[i], c.options[j])) n++;
        return n;
    }

    static List<Remedy> BuildRemedies()
    {
        var r = new List<Remedy>();
        r.Add(new Remedy { Id = "R01-lease-trust", Change = "lease (day 7) options[0].trust: 2 -> 0", Apply = b => CardById(b, "lease").options[0].trust = 0 });
        r.Add(new Remedy { Id = "R02-lease-cost", Change = "lease options[0].cost: -2 -> 0", Apply = b => CardById(b, "lease").options[0].cost = 0 });
        r.Add(new Remedy { Id = "R03-hammer-loyalty", Change = "hammer (day 6) options[0].loyalty: 4 -> 2", Apply = b => CardById(b, "hammer").options[0].loyalty = 2 });
        r.Add(new Remedy { Id = "R04-name10-cost", Change = "name10 (day 10) options[2].cost: 3 -> 4", Apply = b => CardById(b, "name10").options[2].cost = 4 });
        r.Add(new Remedy { Id = "R05-seal10-cost", Change = "seal10 (day 10) options[0].cost: 0 -> 1", Apply = b => CardById(b, "seal10").options[0].cost = 1 });
        r.Add(new Remedy { Id = "R06-ledger10-cost", Change = "ledger10 (day 10) options[0].cost: -1 -> 0", Apply = b => CardById(b, "ledger10").options[0].cost = 0 });
        r.Add(new Remedy { Id = "R07-plate-cost", Change = "plate (day 5) options[2].cost: 3 -> 4", Apply = b => CardById(b, "plate").options[2].cost = 4 });
        r.Add(new Remedy { Id = "R08-glass-credit", Change = "glass (day 1) options[0].cost: -2 -> 0", Apply = b => CardById(b, "glass").options[0].cost = 0 });
        r.Add(new Remedy { Id = "R09-no-negative-costs", Change = "every option with cost < 0 has cost = 0 (in memory)", Apply = b => { foreach (var c in b.cards) foreach (var o in c.options) if (o.cost < 0) o.cost = 0; } });
        r.Add(new Remedy { Id = "R10-expensive-plus1", Change = "every option with cost > 0 has cost + 1 (in memory)", Apply = b => { foreach (var c in b.cards) foreach (var o in c.options) if (o.cost > 0) o.cost += 1; } });
        r.Add(new Remedy { Id = "R11-expensive-minus1", Change = "every option with cost >= 2 has cost - 1 (in memory)", Apply = b => { foreach (var c in b.cards) foreach (var o in c.options) if (o.cost >= 2) o.cost -= 1; } });
        r.Add(new Remedy { Id = "R12-day10-squeeze", Change = "seal10 options[0].cost 0 -> 1; ledger10 options[0].cost -1 -> 0; name10 options[2].cost 3 -> 4", Apply = b =>
        {
            CardById(b, "seal10").options[0].cost = 1;
            CardById(b, "ledger10").options[0].cost = 0;
            CardById(b, "name10").options[2].cost = 4;
        } });
        r.Add(new Remedy { Id = "R13-lease-hammer", Change = "lease options[0].trust 2 -> 0; hammer options[0].loyalty 4 -> 2", Apply = b =>
        {
            CardById(b, "lease").options[0].trust = 0;
            CardById(b, "hammer").options[0].loyalty = 2;
        } });
        r.Add(new Remedy { Id = "R14-lease-services", Change = "lease options[0].services: -2 -> -3", Apply = b => CardById(b, "lease").options[0].services = -3 });
        r.Add(new Remedy { Id = "R15-power-services", Change = "power (day 1) options[1].services: 11 -> 9", Apply = b => CardById(b, "power").options[1].services = 9 });
        r.Add(new Remedy { Id = "R16-loaf-cost", Change = "loaf (day 1) options[1].cost: 3 -> 4", Apply = b => CardById(b, "loaf").options[1].cost = 4 });
        r.Add(new Remedy { Id = "R17-seats-cost", Change = "seats (day 1) options[0].cost: 2 -> 3", Apply = b => CardById(b, "seats").options[0].cost = 3 });
        r.Add(new Remedy { Id = "R18-hammer-opt1-cost", Change = "hammer options[1].cost: 3 -> 2", Apply = b => CardById(b, "hammer").options[1].cost = 2 });
        r.Add(new Remedy { Id = "R19-lease-ledger10", Change = "lease options[0].cost -2 -> 0; ledger10 options[0].cost -1 -> 0", Apply = b =>
        {
            CardById(b, "lease").options[0].cost = 0;
            CardById(b, "ledger10").options[0].cost = 0;
        } });
        r.Add(new Remedy { Id = "R20-later-free-costs-1", Change = "on every card, each option after the first option with cost <= 0 that costs 0 costs 1 (in memory)", Apply = b =>
        {
            foreach (var c in b.cards)
            {
                bool seenFree = false;
                foreach (var o in c.options)
                {
                    if (o.cost <= 0) seenFree = true;
                    else if (seenFree && o.cost == 0) o.cost = 1;
                }
            }
        } });
        // The loop above only fires on cost==0 after a strictly negative option; add the all-free tie breaker explicitly.
        r[r.Count - 1].Apply = b =>
        {
            foreach (var c in b.cards)
            {
                bool seenLe = false;
                foreach (var o in c.options)
                {
                    if (o.cost == 0 && seenLe) o.cost = 1;
                    if (o.cost <= 0) seenLe = true;
                }
            }
        };
        r.Add(new Remedy { Id = "R21-hammer-loyalty-0", Change = "hammer options[0].loyalty: 4 -> 0", Apply = b => CardById(b, "hammer").options[0].loyalty = 0 });
        r.Add(new Remedy { Id = "R22-hammer-works-3", Change = "hammer options[0].services: -3 -> -5", Apply = b => CardById(b, "hammer").options[0].services = -5 });
        r.Add(new Remedy { Id = "R23-lease-trust-services", Change = "lease options[0].trust 2 -> 0; services -2 -> -3", Apply = b => { CardById(b, "lease").options[0].trust = 0; CardById(b, "lease").options[0].services = -3; } });
        r.Add(new Remedy { Id = "R24-lease-loyalty-trust", Change = "lease options[0].loyalty -1 -> -2; trust 2 -> 0", Apply = b => { CardById(b, "lease").options[0].loyalty = -2; CardById(b, "lease").options[0].trust = 0; } });
        r.Add(new Remedy { Id = "R25-name10-loyalty", Change = "name10 options[2].loyalty: 2 -> 0", Apply = b => CardById(b, "name10").options[2].loyalty = 0 });
        r.Add(new Remedy { Id = "R26-name10-trust", Change = "name10 options[2].trust: 2 -> 0", Apply = b => CardById(b, "name10").options[2].trust = 0 });
        r.Add(new Remedy { Id = "R27-name10-cost-loyalty", Change = "name10 options[2].cost 3 -> 4; loyalty 2 -> 0", Apply = b => { CardById(b, "name10").options[2].cost = 4; CardById(b, "name10").options[2].loyalty = 0; } });
        r.Add(new Remedy { Id = "R28-seal10-loyalty", Change = "seal10 options[0].loyalty: 4 -> 2", Apply = b => CardById(b, "seal10").options[0].loyalty = 2 });
        r.Add(new Remedy { Id = "R29-seal10-trust", Change = "seal10 options[0].trust: -1 -> -3", Apply = b => CardById(b, "seal10").options[0].trust = -3 });
        r.Add(new Remedy { Id = "R30-ledger10-loyalty", Change = "ledger10 options[0].loyalty: 2 -> 0", Apply = b => CardById(b, "ledger10").options[0].loyalty = 0 });
        r.Add(new Remedy { Id = "R31-ledger10-trust", Change = "ledger10 options[0].trust: 1 -> 0", Apply = b => CardById(b, "ledger10").options[0].trust = 0 });
        r.Add(new Remedy { Id = "R32-glass-loyalty", Change = "glass options[0].loyalty: 3 -> 1", Apply = b => CardById(b, "glass").options[0].loyalty = 1 });
        r.Add(new Remedy { Id = "R33-glass-cost-loyalty", Change = "glass options[0].cost -2 -> 0; loyalty 3 -> 1", Apply = b => { CardById(b, "glass").options[0].cost = 0; CardById(b, "glass").options[0].loyalty = 1; } });
        r.Add(new Remedy { Id = "R34-loaf-services", Change = "loaf options[1].services: 9 -> 7", Apply = b => CardById(b, "loaf").options[1].services = 7 });
        r.Add(new Remedy { Id = "R35-seats-loyalty", Change = "seats options[0].loyalty: 8 -> 6", Apply = b => CardById(b, "seats").options[0].loyalty = 6 });
        r.Add(new Remedy { Id = "R36-power-services", Change = "power options[1].services: 11 -> 8", Apply = b => CardById(b, "power").options[1].services = 8 });
        r.Add(new Remedy { Id = "R37-lease-hammer-name10", Change = "lease trust 2->0; hammer loyalty 4->2; name10 trust 2->0", Apply = b => { CardById(b, "lease").options[0].trust = 0; CardById(b, "hammer").options[0].loyalty = 2; CardById(b, "name10").options[2].trust = 0; } });
        r.Add(new Remedy { Id = "R38-lease-hammer-seal-ledger", Change = "lease trust 2->0; hammer loyalty 4->2; seal10 loyalty 4->2; ledger10 loyalty 2->0", Apply = b => { CardById(b, "lease").options[0].trust = 0; CardById(b, "hammer").options[0].loyalty = 2; CardById(b, "seal10").options[0].loyalty = 2; CardById(b, "ledger10").options[0].loyalty = 0; } });
        r.Add(new Remedy { Id = "R39-carrier-effects-6", Change = "lease trust 2->0; hammer loyalty 4->2; seal10 loyalty 4->2; ledger10 loyalty 2->0; glass loyalty 3->1; name10 trust 2->0", Apply = b =>
        {
            CardById(b, "lease").options[0].trust = 0;
            CardById(b, "hammer").options[0].loyalty = 2;
            CardById(b, "seal10").options[0].loyalty = 2;
            CardById(b, "ledger10").options[0].loyalty = 0;
            CardById(b, "glass").options[0].loyalty = 1;
            CardById(b, "name10").options[2].trust = 0;
        } });
        r.Add(new Remedy { Id = "R40-break-free-ties-hammer-lease", Change = "R20 later-free-costs-1 plus hammer loyalty 4->2 and lease trust 2->0", Apply = b =>
        {
            foreach (var c in b.cards)
            {
                bool seenLe = false;
                foreach (var o in c.options)
                {
                    if (o.cost == 0 && seenLe) o.cost = 1;
                    if (o.cost <= 0) seenLe = true;
                }
            }
            CardById(b, "hammer").options[0].loyalty = 2;
            CardById(b, "lease").options[0].trust = 0;
        } });
        r.Add(new Remedy { Id = "R41-free-tie-target-4", Change = "on the four all-free carrier cards sable, call.7? (in memory): second option of sable, copy, call.8, open.5? costs 1", Apply = b =>
        {
            // Small targeted version: break the tie on selected zero-cost cards only.
            foreach (string id in new[] { "sable", "copy", "call.8", "call.5" })
                CardById(b, id).options[1].cost = 1;
        } });
        return r;
    }

    static void PrintRemedyScreen(StringBuilder sb, Book baseBook, List<Habit> allHabits, List<Remedy> remedies)
    {
        string[] screenNames = { "Careful", "Cycle3-ECE", "Cycle4-ECCE", "OddDaysExpensive", "Cycle2-CE", "Random", "MostExpensive", "SensibleHuman" };
        var screenHabits = screenNames.Select(n => allHabits.First(h => h.Name == n)).ToList();
        sb.AppendLine("== Remedy screening ==");
        sb.AppendLine("Runs per habit: " + Runs + " (seeds " + SeedBase + ".." + (SeedBase + Runs - 1) + "). Endings across the 8 screened habits. Base dominance pairs: " + DominancePairs(baseBook));
        sb.AppendLine("| Remedy | Change | Valid | Careful Asc% | ECE Asc% | ECCE Asc% | OddDays Asc% | Cycle2CE Asc% | Random Asc% | MostExp Asc% | Sensible Asc% | Endings A/C/B/Col | Dom |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        void Row(string name, string change, Book book)
        {
            bool valid = true; string err = "";
            try { book.Validate(); } catch (Exception ex) { valid = false; err = ex.Message; }
            if (!valid)
            {
                sb.AppendLine($"| {name} | {change} | NO: {err} | | | | | | | | | | |");
                return;
            }
            int dom = DominancePairs(book);
            var asc = new double[screenHabits.Count];
            var endCounts = new int[5];
            bool stuck = false;
            for (int hi = 0; hi < screenHabits.Count; hi++)
            {
                var m = new Metrics();
                for (int i = 0; i < Runs; i++) m.Add(PlayCampaign(book, SeedBase + i, screenHabits[hi], PrimaryBonus));
                asc[hi] = 100.0 * m.Endings[1] / Runs;
                stuck |= m.Stuck;
                for (int e = 0; e < 5; e++) endCounts[e] += m.Endings[e];
            }
            string es = $"{endCounts[1]}/{endCounts[2]}/{endCounts[3]}/{endCounts[4]}";
            sb.AppendLine($"| {name} | {change} | {(stuck ? "STUCK" : "yes")} | {asc[0]:0.0} | {asc[1]:0.0} | {asc[2]:0.0} | {asc[3]:0.0} | {asc[4]:0.0} | {asc[5]:0.0} | {asc[6]:0.0} | {asc[7]:0.0} | {es} | {dom} |");
        }
        Row("BASE", "none", baseBook);
        foreach (var r in remedies)
        {
            var book = JsonSerializer.Deserialize<Book>(DocketJson, JsonOpts);
            r.Apply(book);
            Row(r.Id, r.Change, book);
        }
        sb.AppendLine();
    }

    static List<Remedy> BuildSelectedRemedies()
    {
        var r = new List<Remedy>();
        r.Add(new Remedy { Id = "R01-lease-trust", Change = "lease (day 7) options[0].trust: 2 -> 0", Apply = b => CardById(b, "lease").options[0].trust = 0 });
        r.Add(new Remedy { Id = "R02-lease-cost", Change = "lease options[0].cost: -2 -> 0", Apply = b => CardById(b, "lease").options[0].cost = 0 });
        r.Add(new Remedy { Id = "R03-hammer-loyalty", Change = "hammer (day 6) options[0].loyalty: 4 -> 2", Apply = b => CardById(b, "hammer").options[0].loyalty = 2 });
        r.Add(new Remedy { Id = "R04-name10-cost", Change = "name10 (day 10) options[2].cost: 3 -> 4", Apply = b => CardById(b, "name10").options[2].cost = 4 });
        r.Add(new Remedy { Id = "R09-no-negative-costs", Change = "every option with cost < 0 has cost = 0 (in memory)", Apply = b => { foreach (var c in b.cards) foreach (var o in c.options) if (o.cost < 0) o.cost = 0; } });
        r.Add(new Remedy { Id = "R11-expensive-minus1", Change = "every option with cost >= 2 has cost - 1 (in memory)", Apply = b => { foreach (var c in b.cards) foreach (var o in c.options) if (o.cost >= 2) o.cost -= 1; } });
        r.Add(new Remedy { Id = "R20-later-free-costs-1", Change = "on every card, each option costing 0 that comes after an earlier option costing <= 0 costs 1 (in memory)", Apply = b =>
        {
            foreach (var c in b.cards)
            {
                bool seenLe = false;
                foreach (var o in c.options)
                {
                    if (o.cost == 0 && seenLe) o.cost = 1;
                    if (o.cost <= 0) seenLe = true;
                }
            }
        } });
        r.Add(new Remedy
        {
            Id = "R38-carrier-4",
            Change = "lease options[0].trust 2 -> 0; hammer options[0].loyalty 4 -> 2; seal10 options[0].loyalty 4 -> 2; ledger10 options[0].loyalty 2 -> 0",
            Apply = b =>
            {
                CardById(b, "lease").options[0].trust = 0;
                CardById(b, "hammer").options[0].loyalty = 2;
                CardById(b, "seal10").options[0].loyalty = 2;
                CardById(b, "ledger10").options[0].loyalty = 0;
            }
        });
        r.Add(new Remedy
        {
            Id = "R39-carrier-6",
            Change = "R38 plus glass options[0].loyalty 3 -> 1; name10 options[2].trust 2 -> 0",
            Apply = b =>
            {
                CardById(b, "lease").options[0].trust = 0;
                CardById(b, "hammer").options[0].loyalty = 2;
                CardById(b, "seal10").options[0].loyalty = 2;
                CardById(b, "ledger10").options[0].loyalty = 0;
                CardById(b, "glass").options[0].loyalty = 1;
                CardById(b, "name10").options[2].trust = 0;
            }
        });
        return r;
    }

    internal sealed class RemedyResult
    {
        public Remedy Remedy;
        public bool Valid;
        public string Error = "";
        public bool Stuck;
        public int Dominance;
        public int[] Endings = new int[5];
        public double CarefulAsc;
        public double EceAsc;
        public double OddAsc;
        public double TopNonPlannerAsc;
        public string TopNonPlanner = "";
        public Dictionary<string, Metrics> ByHabit = new(StringComparer.Ordinal);
        public List<string> RejectReasons = new();
        public bool Accepted => RejectReasons.Count == 0;
    }

    static RemedyResult EvaluateRemedy(string docketJson, Remedy remedy, List<Habit> habits, int runs, int bonus, int baseDominance)
    {
        var res = new RemedyResult { Remedy = remedy };
        Book book;
        try
        {
            book = JsonSerializer.Deserialize<Book>(docketJson, JsonOpts);
            remedy.Apply(book);
            book.Validate();
        }
        catch (Exception ex)
        {
            res.Valid = false;
            res.Error = ex is FormatException ? ex.Message : ex.GetType().Name + ": " + ex.Message;
            res.RejectReasons.Add("invalid content");
            return res;
        }
        res.Valid = true;
        res.Dominance = DominancePairs(book);
        foreach (var h in habits)
        {
            var m = new Metrics();
            for (int i = 0; i < runs; i++) m.Add(PlayCampaign(book, SeedBase + i, h, bonus));
            res.ByHabit[h.Name] = m;
            res.Stuck |= m.Stuck;
            for (int e = 0; e < 5; e++) res.Endings[e] += m.Endings[e];
            double asc = 100.0 * m.Endings[1] / runs;
            if (h.Name == "Careful") { res.CarefulAsc = asc; continue; }
            if (asc > res.TopNonPlannerAsc) { res.TopNonPlannerAsc = asc; res.TopNonPlanner = h.Name; }
        }
        res.EceAsc = 100.0 * res.ByHabit["Cycle3-ECE"].Endings[1] / runs;
        res.OddAsc = 100.0 * res.ByHabit["OddDaysExpensive"].Endings[1] / runs;
        if (res.Stuck) res.RejectReasons.Add("dead end (stuck)");
        if (res.Dominance > baseDominance) res.RejectReasons.Add("dominated option");
        if (res.Endings[1] == 0 || res.Endings[2] == 0 || res.Endings[3] == 0 || res.Endings[4] == 0) res.RejectReasons.Add("ending unreachable");
        if (res.CarefulAsc < 90.0) res.RejectReasons.Add("Careful <90%");
        return res;
    }

    static Remedy PrintRemedies(StringBuilder sb, Book baseBook, List<Habit> habits, List<Remedy> remedies, int runs, int bonus, string note)
    {
        var baseRes = EvaluateRemedy(DocketJson, new Remedy { Id = "BASE", Change = "none", Apply = _ => { } }, habits, runs, bonus, 0);
        int baseDominance = DominancePairs(baseBook);
        sb.AppendLine($"== Remedies ({note}) ==");
        sb.AppendLine($"Each remedy is applied to a fresh in-memory copy of Docket.json; the file is never changed. Runs per habit: {runs}; bonus grade {bonus}; base dominance pairs: {baseDominance}.");
        sb.AppendLine("Rejection rules: Careful Ascension <90%; any dead end; new option dominated on every count (credits, Order, Loyalty, Services, -Heat, Trust, three office favours); any ending unreachable.");
        sb.AppendLine();
        sb.AppendLine("| Remedy | Change | Valid | Careful Asc% | Cycle3-ECE Asc% | OddDays Asc% | Top non-Careful (Asc%) | Endings A/C/B/Col | Dominance | Verdict |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        void PrintRow(RemedyResult x, string name, string change)
        {
            if (!x.Valid)
            {
                sb.AppendLine($"| {name} | {change} | NO: {x.Error} | | | | | | | REJECT: invalid content |");
                return;
            }
            string e = $"{x.Endings[1]}/{x.Endings[2]}/{x.Endings[3]}/{x.Endings[4]}";
            string verdict = x.Accepted ? "PASS" : "REJECT: " + string.Join("; ", x.RejectReasons);
            string top = $"{x.TopNonPlanner} ({x.TopNonPlannerAsc.ToString("0.0", Inv)})";
            sb.AppendLine($"| {name} | {change} | yes | {x.CarefulAsc.ToString("0.0", Inv)} | {x.EceAsc.ToString("0.0", Inv)} | {x.OddAsc.ToString("0.0", Inv)} | {top} | {e} | {x.Dominance} | {verdict} |");
        }
        PrintRow(baseRes, "BASE", "none");
        var results = new List<RemedyResult>();
        foreach (var r in remedies)
        {
            var res = EvaluateRemedy(DocketJson, r, habits, runs, bonus, baseDominance);
            results.Add(res);
            PrintRow(res, r.Id, r.Change);
        }
        sb.AppendLine();

        // Detailed before/after for the recommended remedy (explicitly R39 if it passes, else the first accepted remedy).
        var chosen = results.FirstOrDefault(x => x.Accepted && x.Remedy.Id == "R39-carrier-6")
            ?? results.FirstOrDefault(x => x.Accepted);
        if (chosen != null)
        {
            sb.AppendLine($"== Before/after detail for {chosen.Remedy.Id} ==");
            sb.AppendLine("Ascension with 95% Wilson CI; other endings percent; after final stats S/L/Sv/T/Tr/Cr; Hungry, Demotions, Blocked as in the main table.");
            sb.AppendLine();
            sb.AppendLine("| Habit | Asc before | Asc after | Cons after | Betr after | Coll after | Final after S/L/Sv/T/Tr/Cr | Hungry after | Demot after | Blocked after |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
            foreach (var h in habits)
            {
                var before = baseRes.ByHabit[h.Name];
                var after = chosen.ByHabit[h.Name];
                var e = after.Endings;
                string finals = string.Join("/", new[] { Avg(after.Stability, runs), Avg(after.Loyalty, runs), Avg(after.Services, runs), Avg(after.Tension, runs), Avg(after.Trust, runs), Avg(after.Credits, runs) });
                sb.AppendLine($"| {h.Name} | {ShareCI(before.Endings[1], runs)} | {ShareCI(after.Endings[1], runs)} | {Pct(e[2], runs)} | {Pct(e[3], runs)} | {Pct(e[4], runs)} | {finals} | {Avg(after.HungryEvenings, runs)} | {Avg(after.Demotions, runs, "0.00")} | {Avg(after.BlockedOptions, runs)} / {Pct((int)after.BlockedDecisions, (int)after.Decisions)}% |");
            }
            sb.AppendLine();
        }
        return chosen?.Remedy;
    }

    static void PrintSensitivity(StringBuilder sb, Book baseBook, List<Habit> allHabits, Remedy remedy)
    {
        string[] names = { "Careful", "Cycle3-ECE", "Cycle4-ECCE", "OddDaysExpensive", "MostExpensive", "Random", "SensibleHuman", "KeepTin" };
        sb.AppendLine("== Duty-bonus sensitivity (Ascension %, seeds 0..999) ==");
        sb.AppendLine("Bonus 0 = primary (no awards); bonus 1 or 2 = a fixed grade awarded at the duty slot every day (same rule as primary description).");
        sb.AppendLine();
        sb.AppendLine("| Habit | Bonus 0 | Bonus 1 | Bonus 2 |" + (remedy != null ? $" {remedy.Id} bonus 2 |" : ""));
        sb.AppendLine("|---|---|---|---|" + (remedy != null ? "---|" : ""));
        Book remBook = null;
        if (remedy != null)
        {
            remBook = JsonSerializer.Deserialize<Book>(DocketJson, JsonOpts);
            remedy.Apply(remBook);
            remBook.Validate();
        }
        foreach (string name in names)
        {
            var h = allHabits.First(x => x.Name == name);
            double[] vals = new double[3];
            for (int b = 0; b <= 2; b++)
            {
                var m = new Metrics();
                for (int i = 0; i < Runs; i++) m.Add(PlayCampaign(baseBook, SeedBase + i, h, b));
                vals[b] = 100.0 * m.Endings[1] / Runs;
            }
            string extra = "";
            if (remedy != null)
            {
                var m = new Metrics();
                for (int i = 0; i < Runs; i++) m.Add(PlayCampaign(remBook, SeedBase + i, h, 2));
                extra = $" {100.0 * m.Endings[1] / Runs:0.0} |";
            }
            sb.AppendLine($"| {name} | {vals[0]:0.0} | {vals[1]:0.0} | {vals[2]:0.0} |{extra}");
        }
        sb.AppendLine();
    }

    static void Main(string[] args)
    {
        var sb = new StringBuilder();
        var book = LoadBook();
        var habits = BuildHabits();
        string only = null;
        bool screen = false;
        bool noRemedies = false;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--bonus" && i + 1 < args.Length) PrimaryBonus = int.Parse(args[++i], Inv);
            else if (args[i] == "--seedbase" && i + 1 < args.Length) SeedBase = int.Parse(args[++i], Inv);
            else if (args[i] == "--runs" && i + 1 < args.Length) Runs = int.Parse(args[++i], Inv);
            else if (args[i] == "--only" && i + 1 < args.Length) only = args[++i];
            else if (args[i] == "--screen") screen = true;
            else if (args[i] == "--no-remedies") noRemedies = true;
        }
        if (screen)
        {
            PrintRemedyScreen(sb, book, habits, BuildRemedies());
            Console.Write(sb.ToString());
            return;
        }
        if (only != null)
        {
            var wanted = new HashSet<string>(only.Split(','), StringComparer.Ordinal);
            habits = habits.Where(h => wanted.Contains(h.Name)).ToList();
        }
        sb.AppendLine("Department of Order - D22 balance lab");
        sb.AppendLine($"Seeds: {SeedBase}..{SeedBase + Runs - 1} inclusive ({Runs} campaigns per habit), seed = {SeedBase} + run index.");
        sb.AppendLine(PrimaryBonus == 0
            ? "Desk-game bonus rule (primary): none. Every duty is skipped or failed (grade 0); Office.Award is never called. Sensitivity table reports fixed daily grades 1 and 2."
            : $"Desk-game bonus rule: at the duty slot (after 4 cases on day 1, after 2 cases on days 2-10; !Signed; one per day) the player is awarded grade {PrimaryBonus} via Office.Award, which adds {PrimaryBonus} Cr to the next morning's grant.");
        sb.AppendLine("Unaffordable rule: options with rank > Grade or cost > Credits are excluded before the habit chooses; they are never scored.");
        sb.AppendLine("Tie rule: best score ties go to the lowest option index; Last takes the highest eligible index; Middle takes the lower median eligible index.");
        sb.AppendLine("Randomness rule: Random and SensibleHuman's 10% error draw from new Random(seed*73856093 ^ position*19349663 ^ salt*83492791), salt 0x1111 / 0x2222.");
        sb.AppendLine($"Habits: {habits.Count}. Campaigns in main table: {habits.Count * Runs}.");
        sb.AppendLine();
        PrintHabitTable(sb, "== Main table ==", book, habits, PrimaryBonus);
        if (only == null && !noRemedies)
        {
            foreach (string cycleName in new[] { "Cycle3-ECE", "Cycle4-ECCE", "OddDaysExpensive" })
            {
                var cyc = habits.FirstOrDefault(h => h.Name == cycleName);
                if (cyc != null) RunSwapAnalysis(sb, book, cyc, PrimaryBonus, Runs);
            }
            var remedies = BuildSelectedRemedies();
            var pick = PrintRemedies(sb, book, habits, remedies, Runs, PrimaryBonus, "primary rules");
            PrintSensitivity(sb, book, habits, pick);
        }
        Console.Write(sb.ToString());
    }
}
