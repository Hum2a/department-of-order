using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Veyr
{
    [Serializable] public sealed class FinaleEnding
    {
        public string id, kicker, title, epitaph, remaining;
    }

    [Serializable] public sealed class FinaleDepartment
    {
        public int patron;
        public string id, name, text;
    }

    [Serializable] public sealed class FinaleMemoryRule
    {
        public string id, kind, card, text;
        public int option, weight;
    }

    [Serializable] public sealed class FinaleWorstRule
    {
        public string id, card, text;
        public int option, weight;
    }

    [Serializable] public sealed class FinaleLossRule
    {
        public string id, card, text;
        public int option, weight;
    }

    [Serializable] public sealed class FinaleLossFallback
    {
        public string id, text;
        public int maxServices, maxStability, minTension;
        public bool always;
    }

    [Serializable] public sealed class FinaleLimits
    {
        public int kicker, title, rankLine, heading, epitaph, memory, worst, loss, remaining, footer;
        public int figuresHeading, figuresNote, figureLabel, figureValue, stageText;
    }

    [Serializable] public sealed class FinaleStageThing
    {
        public string card, thing;
        public int option;
    }

    [Serializable] public sealed class FinaleStagePlace
    {
        public string ending, place, shot, where, fallback;
        public float seconds;
        public FinaleStageThing[] things;
    }

    // Plain data for staging: what stands where, and which saved choice put it there.
    [Serializable] public sealed class FinaleScenePlace
    {
        public string ending, place, shot, where, thing, card;
        public int option;
        public float seconds;
        public bool remembered;
    }

    [Serializable] public sealed class FinaleLabels
    {
        public string kicker, rankLine, memoriesHeading, worstHeading, lossHeading, remainingHeading;
        public string figuresHeading, figuresNote, footer, worstFallback, memoryFallback;
        public string figureEnding, figureRank, figureGrade, figureDays, figureSeed, figureCredits;
        public string figureStability, figureLoyalty, figureServices, figureTension, figureTrust;
        public string figureCeremony, figureWorks, figureLedger, figureSheets;
    }

    // All wording lives in Content/Resources/Finales.json. The code only chooses what is true of this file.
    [Serializable] public sealed class FinalesBook
    {
        public FinaleLabels labels;
        public FinaleLimits limits;
        public FinaleEnding[] endings;
        public FinaleDepartment[] departments;
        public FinaleMemoryRule[] memories;
        public FinaleWorstRule[] worst;
        public FinaleLossRule[] losses;
        public FinaleLossFallback[] lossFallbacks;
        public FinaleStagePlace[] stages;

        static readonly string[] OutcomeIds = { "Ascension", "Consolidation", "Betrayal", "Collapse" };
        static readonly string[] MemoryKinds = { "improvement", "wrong", "promise", "cost" };

        public void Validate(Book book)
        {
            if (book == null || book.cards == null || book.cards.Length == 0)
                throw new FormatException("Finales requires a docket");
            if (labels == null || limits == null || endings == null || departments == null || memories == null ||
                worst == null || losses == null || lossFallbacks == null || stages == null)
                throw new FormatException("Finales.json is incomplete");
            foreach (int n in new[]{limits.kicker,limits.title,limits.rankLine,limits.heading,limits.epitaph,limits.memory,
                limits.worst,limits.loss,limits.remaining,limits.footer,limits.figuresHeading,limits.figuresNote,
                limits.figureLabel,limits.figureValue,limits.stageText})
                if (n <= 0 || n > 512) throw new FormatException("Finale limit must be between 1 and 512");

            var seenText = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            void Word(string s, int cap, string where)
            {
                if (string.IsNullOrWhiteSpace(s)) throw new FormatException("Empty finale text: " + where);
                if (s != s.Trim() || s.IndexOfAny(new[] { '\r', '\n', '\t' }) >= 0)
                    throw new FormatException("Finale text must be one trimmed line: " + where);
                if (s.Length > cap) throw new FormatException($"Finale text too long for {where}: {s.Length} > {cap}");
            }
            void Unique(string s, int cap, string where)
            {
                Word(s, cap, where);
                if (!seenText.Add(Regex.Replace(s.Trim(), @"\s+", " ")))
                    throw new FormatException("Two finale texts say the same thing: " + where);
            }

            Word(labels.kicker, limits.kicker, "labels.kicker");
            Word(labels.rankLine, limits.rankLine, "labels.rankLine");
            if (!labels.rankLine.Contains("{rank}") || !labels.rankLine.Contains("{ending}"))
                throw new FormatException("labels.rankLine needs {rank} and {ending}");
            Word(labels.memoriesHeading, limits.heading, "labels.memoriesHeading");
            Word(labels.worstHeading, limits.heading, "labels.worstHeading");
            Word(labels.lossHeading, limits.heading, "labels.lossHeading");
            Word(labels.remainingHeading, limits.heading, "labels.remainingHeading");
            Word(labels.figuresHeading, limits.figuresHeading, "labels.figuresHeading");
            Word(labels.figuresNote, limits.figuresNote, "labels.figuresNote");
            Word(labels.footer, limits.footer, "labels.footer");
            Word(labels.worstFallback, limits.worst, "labels.worstFallback");
            Word(labels.memoryFallback, limits.memory, "labels.memoryFallback");
            if (!labels.worstFallback.Contains("{label}")) throw new FormatException("labels.worstFallback needs {label}");
            if (!labels.memoryFallback.Contains("{label}")) throw new FormatException("labels.memoryFallback needs {label}");
            foreach (var pair in new[]{
                ("figureEnding",labels.figureEnding),("figureRank",labels.figureRank),("figureGrade",labels.figureGrade),
                ("figureDays",labels.figureDays),("figureSeed",labels.figureSeed),("figureCredits",labels.figureCredits),
                ("figureStability",labels.figureStability),("figureLoyalty",labels.figureLoyalty),
                ("figureServices",labels.figureServices),("figureTension",labels.figureTension),
                ("figureTrust",labels.figureTrust),("figureCeremony",labels.figureCeremony),
                ("figureWorks",labels.figureWorks),("figureLedger",labels.figureLedger),("figureSheets",labels.figureSheets)})
                Word(pair.Item2, limits.figureLabel, "labels." + pair.Item1);

            if (endings.Length != 4) throw new FormatException("Finales needs four endings");
            var endingIds = new HashSet<string>();
            foreach (var e in endings)
            {
                if (e == null || Array.IndexOf(OutcomeIds, e.id) < 0 || !endingIds.Add(e.id))
                    throw new FormatException("Finale ending ids must be Ascension, Consolidation, Betrayal and Collapse");
                Word(e.kicker, limits.kicker, "ending " + e.id + " kicker");
                Word(e.title, limits.title, "ending " + e.id + " title");
                Word(e.epitaph, limits.epitaph, "ending " + e.id + " epitaph");
                Word(e.remaining, limits.remaining, "ending " + e.id + " remaining");
                if (!e.remaining.Contains("{others}")) throw new FormatException("Ending remaining needs {others}");
            }
            if (endingIds.Count != OutcomeIds.Length) throw new FormatException("Duplicate ending ids");

            if (departments.Length != 3) throw new FormatException("Finales needs three departments");
            var patrons = new HashSet<int>();
            foreach (var d in departments)
            {
                if (d == null || d.patron < 1 || d.patron > 3 || !patrons.Add(d.patron))
                    throw new FormatException("Finale departments need patrons 1, 2 and 3");
                Word(d.id, 32, "department.id");
                Word(d.name, 32, "department.name");
                Unique(d.text, limits.memory, "department " + d.id);
            }

            var memoryIds = new HashSet<string>();
            foreach (var r in memories)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id) || !memoryIds.Add(r.id))
                    throw new FormatException("Memory rules need unique ids");
                if (Array.IndexOf(MemoryKinds, r.kind) < 0) throw new FormatException("Unknown memory kind: " + r.kind);
                ValidChoice(book, r.card, r.option, "memory " + r.id);
                Unique(r.text, limits.memory, "memory " + r.id);
            }
            var worstIds = new HashSet<string>();
            foreach (var r in worst)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id) || !worstIds.Add(r.id))
                    throw new FormatException("Worst rules need unique ids");
                ValidChoice(book, r.card, r.option, "worst " + r.id);
                Unique(r.text, limits.worst, "worst " + r.id);
            }
            var lossIds = new HashSet<string>();
            foreach (var r in losses)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id) || !lossIds.Add(r.id))
                    throw new FormatException("Loss rules need unique ids");
                ValidChoice(book, r.card, r.option, "loss " + r.id);
                Unique(r.text, limits.loss, "loss " + r.id);
            }
            if (lossFallbacks.Length == 0 || !lossFallbacks[lossFallbacks.Length - 1].always)
                throw new FormatException("Loss fallbacks must end with an always entry");
            var fallbackIds = new HashSet<string>();
            for (int i = 0; i < lossFallbacks.Length; i++)
            {
                var f = lossFallbacks[i];
                if (f == null || string.IsNullOrWhiteSpace(f.id) || !fallbackIds.Add(f.id))
                    throw new FormatException("Loss fallbacks need unique ids");
                if (i < lossFallbacks.Length - 1 && f.always) throw new FormatException("Only the last loss fallback may be always");
                if (f.maxServices < 0 || f.maxServices > 100 || f.maxStability < 0 || f.maxStability > 100 ||
                    f.minTension < 0 || f.minTension > 100)
                    throw new FormatException("Loss fallback thresholds must be 0..100");
                Unique(f.text, limits.loss, "loss fallback " + f.id);
            }

            // Three remembered places per ending, each with a small set of consequences and a fallback.
            foreach (var id in OutcomeIds)
            {
                int count = 0;
                var places = new HashSet<string>(StringComparer.Ordinal);
                foreach (var p in stages)
                {
                    if (p == null || p.ending != id) continue;
                    count++;
                    if (string.IsNullOrWhiteSpace(p.place) || !places.Add(p.place))
                        throw new FormatException("Finale stage places need unique names in " + id);
                    Word(p.place, limits.stageText, "stage place");
                    Word(p.shot, limits.stageText, "stage shot");
                    Word(p.where, limits.stageText, "stage where");
                    Word(p.fallback, limits.stageText, "stage fallback " + p.place);
                    if (!(p.seconds > 0f && p.seconds <= 30f)) throw new FormatException("Stage seconds must be 0.1..30 for " + p.place);
                    if (p.things == null || p.things.Length < 2 || p.things.Length > 4)
                        throw new FormatException("Stage place needs 2 to 4 things: " + p.place);
                    var choices = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var t in p.things)
                    {
                        if (t == null || !choices.Add(t.card + "." + t.option))
                            throw new FormatException("Stage things need distinct choices: " + p.place);
                        ValidChoice(book, t.card, t.option, "stage " + p.place);
                        Word(t.thing, limits.stageText, "stage thing " + p.place);
                    }
                }
                if (count != 3) throw new FormatException("Finale needs exactly three remembered places for " + id);
            }
            if (stages.Length != OutcomeIds.Length * 3) throw new FormatException("Finale stages must have 12 places");
        }

        static void ValidChoice(Book book, string card, int option, string where)
        {
            int i = Array.FindIndex(book.cards, c => c != null && c.id == card);
            if (i < 0) throw new FormatException(where + ": unknown card " + card);
            if (option < 0 || book.cards[i].options == null || option >= book.cards[i].options.Length)
                throw new FormatException(where + ": unknown option " + option + " on " + card);
        }
    }

    [Serializable] public sealed class FinaleRemembered
    {
        public string kind, id, card, text;
        public int option;
    }

    [Serializable] public sealed class FinaleFigure
    {
        public string label, value;
    }

    [Serializable] public sealed class FinalePage
    {
        public Ending outcome;
        public string outcomeName, kicker, title, rank, rankLine, epitaph;
        public string memoriesHeading, worstHeading, lossHeading, remainingHeading, footer;
        public FinaleRemembered[] memories;
        public string worst, loss, remaining;
        public string figuresHeading, figuresNote;
        public FinaleFigure[] figures;
    }

    public static class Finale
    {
        static string Norm(string s) => Regex.Replace((s ?? "").Trim(), @"\s+", " ").ToUpperInvariant();

        internal static int CardIndex(Book book, string id)
        {
            if (book == null || book.cards == null || id == null) return -1;
            return Array.FindIndex(book.cards, c => c != null && c.id == id);
        }

        internal static bool Chosen(Book book, Shift state, string card, int option)
        {
            int i = CardIndex(book, card);
            if (i < 0 || state == null || i >= state.Position || i >= state.Tape.Length || option < 0) return false;
            char ch = state.Tape[i];
            if (ch < '0' || ch > '9') return false;
            int pick = ch - '0';
            return pick == option && book.cards[i].options != null && pick < book.cards[i].options.Length;
        }

        static string OtherTitles(FinalesBook copy, string current)
        {
            var titles = new List<string>();
            foreach (var e in copy.endings) if (e != null && e.id != current) titles.Add(e.title);
            if (titles.Count == 0) return "";
            if (titles.Count == 1) return titles[0];
            return string.Join(", ", titles.Take(titles.Count - 1)) + " and " + titles[titles.Count - 1];
        }

        static FinaleWorstRule TopWorst(Book book, Shift state, FinalesBook copy)
        {
            FinaleWorstRule top = null;
            foreach (var r in copy.worst)
            {
                if (r == null || !Chosen(book, state, r.card, r.option)) continue;
                if (top == null || r.weight > top.weight ||
                    (r.weight == top.weight && string.CompareOrdinal(r.id, top.id) < 0)) top = r;
            }
            return top;
        }

        static FinaleLossRule TopLoss(Book book, Shift state, FinalesBook copy, int skipCard, int skipOption)
        {
            FinaleLossRule top = null;
            foreach (var r in copy.losses)
            {
                if (r == null || !Chosen(book, state, r.card, r.option)) continue;
                // Do not tell the same act twice: the worst thing and the city's loss come from different choices when possible.
                if (CardIndex(book, r.card) == skipCard && r.option == skipOption) continue;
                if (top == null || r.weight > top.weight ||
                    (r.weight == top.weight && string.CompareOrdinal(r.id, top.id) < 0)) top = r;
            }
            return top;
        }

        static int WorstFallbackIndex(Book book, Shift state, out int pick)
        {
            int bestIndex = -1, bestPick = -1, bestHarm = int.MinValue;
            for (int i = 0; i < book.cards.Length && i < state.Position && i < state.Tape.Length; i++)
            {
                char ch = state.Tape[i];
                if (ch < '0' || ch > '9') continue;
                int p = ch - '0';
                var c = book.cards[i];
                if (c == null || c.options == null || p < 0 || p >= c.options.Length) continue;
                var o = c.options[p];
                int harm = -(o.services + o.stability + o.Loyalty(state.Earlier) + o.Trust(state.Earlier)) + o.tension;
                if (harm > bestHarm) { bestHarm = harm; bestIndex = i; bestPick = p; }
            }
            pick = bestPick;
            return bestIndex;
        }

        static FinaleLossFallback PickLossFallback(Shift state, FinalesBook copy)
        {
            foreach (var f in copy.lossFallbacks)
            {
                if (f == null) continue;
                if (f.always || (state.Services <= f.maxServices && state.Stability <= f.maxStability &&
                                 state.Tension >= f.minTension)) return f;
            }
            return null;
        }

        public static FinalePage Build(Book book, Shift state, FinalesBook copy)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (copy == null) throw new ArgumentNullException(nameof(copy));
            if (state.Outcome == Ending.Pending)
                throw new ArgumentException("A finale needs a finished shift", nameof(state));
            string endingId = state.Outcome.ToString();
            var ending = copy.endings == null ? null : Array.Find(copy.endings, e => e != null && e.id == endingId);
            if (ending == null) throw new InvalidOperationException("No finale wording for " + endingId);
            var labels = copy.labels ?? throw new InvalidOperationException("Finales labels are missing");

            int patron = state.SponsorId == "patron.ceremony" ? 1 : state.SponsorId == "patron.works" ? 2 : 3;
            var dept = copy.departments == null ? null : Array.Find(copy.departments, d => d != null && d.patron == patron);
            if (dept == null) throw new InvalidOperationException("No finale wording for patron " + patron);

            int worstCard = -1, worstOption = -1;
            string worst;
            var worstRule = TopWorst(book, state, copy);
            if (worstRule != null)
            {
                worst = worstRule.text;
                worstCard = CardIndex(book, worstRule.card);
                worstOption = worstRule.option;
            }
            else
            {
                worstCard = WorstFallbackIndex(book, state, out worstOption);
                if (worstCard < 0) throw new InvalidOperationException("Finished shift has no choices to remember");
                worst = labels.worstFallback.Replace("{label}", book.cards[worstCard].options[worstOption].label);
            }

            int lossCard = -1, lossOption = -1;
            string loss;
            var lossRule = TopLoss(book, state, copy, worstCard, worstOption);
            if (lossRule != null)
            {
                loss = lossRule.text;
                lossCard = CardIndex(book, lossRule.card);
                lossOption = lossRule.option;
            }
            else
            {
                var fallback = PickLossFallback(state, copy) ?? throw new InvalidOperationException("No matching loss fallback");
                loss = fallback.text;
            }

            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Norm(dept.text), Norm(worst), Norm(loss)
            };
            var memories = new List<FinaleRemembered>
            {
                new FinaleRemembered { kind = "patron", id = dept.id, card = "", option = -1, text = dept.text }
            };
            var candidates = new List<FinaleMemoryRule>();
            if (copy.memories != null) candidates.AddRange(copy.memories.Where(r => r != null && Chosen(book, state, r.card, r.option)));
            candidates = candidates.OrderByDescending(r => r.weight).ThenBy(r => r.id, StringComparer.Ordinal).ToList();
            // Prefer memories that are not just the worst act or the loss again; fall back to them if needed.
            for (int pass = 0; pass < 2 && memories.Count < 4; pass++)
            {
                foreach (var r in candidates)
                {
                    if (memories.Count >= 4) break;
                    int ci = CardIndex(book, r.card);
                    if (pass == 0 && ((ci == worstCard && r.option == worstOption) ||
                                      (ci == lossCard && r.option == lossOption))) continue;
                    if (!used.Add(Norm(r.text))) continue;
                    memories.Add(new FinaleRemembered { kind = r.kind, id = r.id, card = r.card, option = r.option, text = r.text });
                }
            }
            // Old or shorter saves, or a docket without rules for a choice: state the signed order itself.
            for (int i = 0; i < book.cards.Length && i < state.Position && i < state.Tape.Length && memories.Count < 4; i++)
            {
                char ch = state.Tape[i];
                if (ch < '0' || ch > '9') continue;
                int pick = ch - '0';
                var c = book.cards[i];
                if (c == null || c.options == null || pick < 0 || pick >= c.options.Length) continue;
                string text = labels.memoryFallback.Replace("{label}", c.options[pick].label);
                if (!used.Add(Norm(text))) continue;
                memories.Add(new FinaleRemembered { kind = "record", id = "record." + c.id + "." + pick, card = c.id, option = pick, text = text });
            }
            if (memories.Count < 4) throw new InvalidOperationException("Finale could not find three remembered consequences");

            string remaining = ending.remaining.Replace("{others}", OtherTitles(copy, endingId));
            var figures = new List<FinaleFigure>
            {
                Figure(labels.figureEnding, endingId),
                Figure(labels.figureRank, state.Rank),
                Figure(labels.figureGrade, state.Grade.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureDays, state.Day.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureSeed, state.Seed.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureCredits, state.Credits.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureStability, state.Stability.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureLoyalty, state.Loyalty.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureServices, state.Services.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureTension, state.Tension.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureTrust, state.Trust.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureCeremony, state.Ceremony.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureWorks, state.Works.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureLedger, state.Ledger.ToString(CultureInfo.InvariantCulture)),
                Figure(labels.figureSheets, state.Sheets.ToString(CultureInfo.InvariantCulture))
            };

            return new FinalePage
            {
                outcome = state.Outcome,
                outcomeName = endingId,
                kicker = labels.kicker,
                title = ending.title,
                rank = state.Rank,
                rankLine = labels.rankLine.Replace("{rank}", state.Rank).Replace("{ending}", ending.kicker),
                epitaph = ending.epitaph,
                memoriesHeading = labels.memoriesHeading,
                memories = memories.ToArray(),
                worstHeading = labels.worstHeading,
                worst = worst,
                lossHeading = labels.lossHeading,
                loss = loss,
                remainingHeading = labels.remainingHeading,
                remaining = remaining,
                footer = labels.footer,
                figuresHeading = labels.figuresHeading,
                figuresNote = labels.figuresNote,
                figures = figures.ToArray()
            };
        }

        // Plain data a scene can read: three places for this ending, the thing in each from the
        // saved choices (or the place's fallback when nothing matches), and the choice it came from.
        public static FinaleScenePlace[] Stage(Book book, Shift state, FinalesBook copy)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (copy == null) throw new ArgumentNullException(nameof(copy));
            if (state.Outcome == Ending.Pending)
                throw new ArgumentException("A finale needs a finished shift", nameof(state));
            if (copy.stages == null) throw new InvalidOperationException("Finales stages are missing");
            string id = state.Outcome.ToString();
            var result = new List<FinaleScenePlace>();
            foreach (var p in copy.stages)
            {
                if (p == null || p.ending != id) continue;
                FinaleStageThing hit = null;
                if (p.things != null)
                    foreach (var t in p.things)
                        if (t != null && Chosen(book, state, t.card, t.option)) { hit = t; break; }
                if (hit != null)
                    result.Add(new FinaleScenePlace
                    {
                        ending = id, place = p.place, shot = p.shot, where = p.where, seconds = p.seconds,
                        thing = hit.thing, remembered = true, card = hit.card, option = hit.option
                    });
                else
                    result.Add(new FinaleScenePlace
                    {
                        ending = id, place = p.place, shot = p.shot, where = p.where, seconds = p.seconds,
                        thing = p.fallback, remembered = false, card = "", option = -1
                    });
            }
            return result.ToArray();
        }

        // False if a remembered stage thing does not come from the saved choice it names.
        public static bool Matches(Book book, Shift state, FinaleScenePlace place)
        {
            if (book == null || state == null || place == null) return false;
            if (state.Outcome == Ending.Pending || place.ending != state.Outcome.ToString()) return false;
            if (string.IsNullOrWhiteSpace(place.thing) || string.IsNullOrWhiteSpace(place.place)) return false;
            if (!place.remembered) return place.card == "" && place.option == -1;
            return Chosen(book, state, place.card, place.option);
        }

        static FinaleFigure Figure(string label, string value) => new FinaleFigure { label = label, value = value };
    }
}
