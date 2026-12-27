using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class AftermathLimits
    {
        public int text, spot, label, labelWords, stageLook, rankLabel;
    }

    // A consequence worsens in place on later ward visits. "after" counts days since the first visible day.
    [Serializable] public sealed class AftermathStage
    {
        public int after;
        public string look;
    }

    // Some cards answer the same civic problem two ways; each saved answer gets its own large picture.
    [Serializable] public sealed class AftermathVariant
    {
        public int option;
        public string label, look;
    }

    [Serializable] public sealed class AftermathRule
    {
        public string id, card, spot, label, suffers, effect, loss;
        public int option, ward, crowd;
        public float x, y, z, yaw, height;
        public AftermathStage[] stages;
        public AftermathVariant[] variants;
    }

    // Two chosen consequences change how each other reads while both are in the city.
    [Serializable] public sealed class AftermathPair
    {
        public string id, a, b, look;
    }

    [Serializable] public sealed class AftermathBook
    {
        public AftermathLimits limits;
        public AftermathRule[] consequences;
        public AftermathPair[] pairs;

        public const string LongestRank = "COMMISSIONER";
        static readonly string[] Effects = { "", "queue", "detour", "standing" };
        static readonly string[] Losses = { "", "missing", "moved", "shut" };

        static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        static int WordCount(string text) => text.Split(default(char[]), StringSplitOptions.RemoveEmptyEntries).Length;

        static void Template(string raw, string where)
        {
            if (raw == null) throw new FormatException(where + " is empty");
            var rest = raw.Replace("{rank}", "");
            if (rest.IndexOf('{') >= 0 || rest.IndexOf('}') >= 0)
                throw new FormatException(where + " has an unknown template token");
        }

        static void Display(string raw, int max, string where, Func<char, bool> hasGlyph, AftermathLimits limits = null)
        {
            Template(raw, where);
            string longest = raw.Replace("{rank}", LongestRank);
            if (string.IsNullOrWhiteSpace(longest)) throw new FormatException(where + " is empty");
            if (longest.Length > max) throw new FormatException(where + " is too long (" + longest.Length + " > " + max + ")");
            if (limits != null && raw.Contains("{rank}") && longest.Length > limits.rankLabel)
                throw new FormatException(where + " rank does not fit the rank plate (" + longest.Length + " > " + limits.rankLabel + ")");
            if (hasGlyph != null)
                foreach (char c in longest)
                    if (c >= ' ' && c != '\uFEFF' && !hasGlyph(c))
                        throw new FormatException(where + " prints '" + c + "' which the reading font lacks");
        }

        static void Key(string text, int max, string where)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException(where + " is empty");
            if (text.Length > max) throw new FormatException(where + " is too long");
        }

        public void Validate(Book book, Func<char, bool> hasGlyph = null)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (limits == null) throw new FormatException("Aftermath limits are missing");
            foreach (int n in new[] { limits.text, limits.spot, limits.label, limits.labelWords, limits.stageLook, limits.rankLabel })
                if (n <= 0 || n > 512) throw new FormatException("Aftermath limit must be between 1 and 512");
            if (limits.rankLabel < LongestRank.Length)
                throw new FormatException("The rank plate must fit " + LongestRank);
            if (consequences == null || consequences.Length == 0) throw new FormatException("Aftermath consequences are missing");
            if (pairs == null) pairs = Array.Empty<AftermathPair>();

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var spots = new HashSet<string>(StringComparer.Ordinal);
            var crowdByWard = new Dictionary<int, int>();

            foreach (var r in consequences)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id)) throw new FormatException("Unreadable consequence");
                if (!ids.Add(r.id)) throw new FormatException("Duplicate consequence id " + r.id);
                Key(r.id, limits.spot, "consequence id");
                Key(r.card, limits.spot, "consequence card " + r.id);
                int ci = Array.FindIndex(book.cards, c => c.id == r.card);
                if (ci < 0) throw new FormatException("Unknown card on consequence " + r.id + ": " + r.card);
                var card = book.cards[ci];
                if (r.ward != 1 && r.ward != 5 && r.ward != 6)
                    throw new FormatException("Unknown ward on consequence " + r.id + ": " + r.ward);

                int firstDay = card.Day == book.DayCount ? card.Day : card.Day + 1;
                if (firstDay < 1 || firstDay > book.DayCount)
                    throw new FormatException("Consequence " + r.id + " has no visible first day");
                if (r.ward != book.At(firstDay).area)
                    throw new FormatException("Consequence " + r.id + " is not in the ward visited on its first day");

                Display(r.spot, limits.spot, "spot on consequence " + r.id, hasGlyph);
                if (!spots.Add(r.ward + "/" + r.spot))
                    throw new FormatException("Two consequences use the same spot: " + r.ward + "/" + r.spot);
                Display(r.suffers, limits.text, "suffering on consequence " + r.id, hasGlyph);
                if (!Effects.Contains(r.effect)) throw new FormatException("Unknown effect on consequence " + r.id);
                if (!Losses.Contains(r.loss)) throw new FormatException("Unknown loss on consequence " + r.id);
                if (!Finite(r.x) || !Finite(r.y) || !Finite(r.z) || !Finite(r.yaw) || !Finite(r.height) ||
                    Math.Abs(r.x) > 25 || Math.Abs(r.y) > 25 || Math.Abs(r.z) > 25 || Math.Abs(r.yaw) > 360 ||
                    r.height <= 0 || r.height > 10)
                    throw new FormatException("Bad position or height on consequence " + r.id);
                if (r.crowd < 0 || r.crowd > 12)
                    throw new FormatException("Crowd count on consequence " + r.id + " must be 0..12");
                crowdByWard[r.ward] = crowdByWard.GetValueOrDefault(r.ward) + r.crowd;
                if (crowdByWard[r.ward] > 12)
                    throw new FormatException("More than 12 extra people in ward " + r.ward);

                bool anyVariant = r.variants != null && r.variants.Length > 0;
                if (anyVariant)
                {
                    if (r.option != -1) throw new FormatException("A variant consequence must use option -1: " + r.id);
                    if (r.stages != null && r.stages.Length > 0)
                        throw new FormatException("A variant consequence cannot also have stages: " + r.id);
                    if (r.variants.Length != card.options.Length)
                        throw new FormatException("Consequence " + r.id + " must cover every option of " + r.card);
                    var used = new HashSet<int>();
                    foreach (var v in r.variants)
                    {
                        if (v == null || v.option < 0 || v.option >= card.options.Length || !used.Add(v.option))
                            throw new FormatException("Bad variant option on consequence " + r.id);
                        if (string.IsNullOrWhiteSpace(v.label) || string.IsNullOrWhiteSpace(v.look))
                            throw new FormatException("Unreadable variant on consequence " + r.id);
                        Display(v.label, limits.label, "variant label on consequence " + r.id, hasGlyph, limits);
                        if (WordCount(v.label.Replace("{rank}", LongestRank)) > limits.labelWords)
                            throw new FormatException("Variant label on consequence " + r.id + " has too many words");
                        Display(v.look, limits.stageLook, "variant look on consequence " + r.id, hasGlyph);
                    }
                }
                else
                {
                    if (r.option < 0 || r.option >= card.options.Length)
                        throw new FormatException("Unknown option on consequence " + r.id + ": " + r.option);
                    Display(r.label, limits.label, "label on consequence " + r.id, hasGlyph, limits);
                    if (WordCount(r.label.Replace("{rank}", LongestRank)) > limits.labelWords)
                        throw new FormatException("Label on consequence " + r.id + " has too many words");
                    if (r.stages == null || r.stages.Length == 0 || r.stages.Length > 8)
                        throw new FormatException("Consequence " + r.id + " needs 1 to 8 stages");
                    int last = 0;
                    for (int i = 0; i < r.stages.Length; i++)
                    {
                        var st = r.stages[i];
                        if (st == null) throw new FormatException("Unreadable stage on consequence " + r.id);
                        if (st.after <= last || st.after > 60)
                            throw new FormatException("Stage days on consequence " + r.id + " must rise within 1..60");
                        if (i == 0 && st.after != 1)
                            throw new FormatException("Consequence " + r.id + " must start its first stage on its first visible day");
                        last = st.after;
                        Display(st.look, limits.stageLook, "stage look on consequence " + r.id, hasGlyph);
                        if (!StageCanBeSeen(book, r, firstDay, i))
                            throw new FormatException("Consequence " + r.id + " has a stage nobody can ever see (" + (i + 1) + ")");
                    }
                }
            }
            if (consequences.Length < 15) throw new FormatException("Aftermath needs at least fifteen consequences");

            // Every source day, every ward, and every playable morning has a consequence.
            for (int d = 1; d <= book.DayCount; d++)
                if (!consequences.Any(r => book.cards[Array.FindIndex(book.cards, c => c.id == r.card)].Day == d))
                    throw new FormatException("No consequence comes from day " + d);
            foreach (int ward in book.calendar.Select(e => e.area).Distinct())
                if (!consequences.Any(r => r.ward == ward))
                    throw new FormatException("No consequence is placed in ward " + ward);
            for (int d = 2; d <= book.DayCount; d++)
                if (!consequences.Any(r => FirstDay(book, r) == d && r.ward == book.At(d).area))
                    throw new FormatException("No consequence first appears in the ward visited on day " + d);
            if (!consequences.Any(r => book.cards[Array.FindIndex(book.cards, c => c.id == r.card)].Day == book.DayCount &&
                                       FirstDay(book, r) == book.DayCount))
                throw new FormatException("A day-10 choice must show on the same evening");

            var pairIds = new HashSet<string>(StringComparer.Ordinal);
            var paired = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in pairs)
            {
                if (p == null || string.IsNullOrWhiteSpace(p.id)) throw new FormatException("Unreadable consequence pair");
                if (!pairIds.Add(p.id)) throw new FormatException("Duplicate pair id " + p.id);
                if (!ids.Contains(p.a) || !ids.Contains(p.b) || p.a == p.b)
                    throw new FormatException("Pair " + p.id + " needs two known consequences");
                if (!paired.Add(p.a) || !paired.Add(p.b))
                    throw new FormatException("A consequence may belong to only one pair: " + p.a + " / " + p.b);
                Key(p.id, limits.spot, "pair id " + p.id);
                Key(p.a, limits.spot, "pair " + p.id);
                Key(p.b, limits.spot, "pair " + p.id);
                Display(p.look, limits.text, "pair look " + p.id, hasGlyph);
            }
        }

        static int FirstDay(Book book, AftermathRule rule)
        {
            int ci = Array.FindIndex(book.cards, c => c.id == rule.card);
            int cardDay = book.cards[ci].Day;
            return cardDay == book.DayCount ? cardDay : cardDay + 1;
        }

        static bool StageCanBeSeen(Book book, AftermathRule rule, int firstDay, int index)
        {
            int from = rule.stages[index].after;
            int until = index + 1 < rule.stages.Length ? rule.stages[index + 1].after : int.MaxValue;
            for (int d = firstDay; d <= book.DayCount; d++)
            {
                if (book.At(d).area != rule.ward) continue;
                int showing = d - firstDay + 1;
                if (showing >= from && showing < until) return true;
            }
            return false;
        }

        public static string Format(string text, Shift state) =>
            text.Replace("{rank}", state.Rank.ToUpperInvariant());
    }

    // What a scene can read for one consequence that is standing in the city on a given day.
    [Serializable] public sealed class AftermathPlace
    {
        public string id, card, wardName, spot, label, look, suffers, effect, loss;
        public string reaction, reactionLook;
        public int option, stage, cardDay, firstDay, day, daysSinceChoice, daysShowing, ward, crowd;
        public float x, y, z, yaw, height;
        public bool reacting;
    }

    public static class Aftermath
    {
        public static string WardName(int ward) => ward == 1 ? "Archive" : ward == 5 ? "Lantern" : ward == 6 ? "Iron Ring" : "";

        static int CardIndex(Book book, string id)
        {
            for (int i = 0; i < book.cards.Length; i++)
                if (book.cards[i].id == id) return i;
            return -1;
        }

        static int FirstDay(Book book, int ci)
        {
            int cardDay = book.cards[ci].Day;
            return cardDay == book.DayCount ? cardDay : cardDay + 1;
        }

        static AftermathStage StageAt(AftermathRule rule, int daysShowing)
        {
            AftermathStage current = rule.stages[0];
            for (int i = 1; i < rule.stages.Length; i++)
                if (daysShowing >= rule.stages[i].after) current = rule.stages[i];
            return current;
        }

        // Pure read: only the book and the saved tape decide what stands where. Pass a playable day 1..DayCount.
        // Days 1..DayCount-1 show a choice the following morning; a day-10 choice shows that same evening.
        public static AftermathPlace[] View(Book book, Shift state, AftermathBook copy, int day)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (copy == null) throw new ArgumentNullException(nameof(copy));
            if (copy.consequences == null) throw new InvalidOperationException("Aftermath consequences are missing");
            if (day < 1 || day > book.DayCount) throw new ArgumentOutOfRangeException(nameof(day));

            var places = new List<AftermathPlace>();
            foreach (var rule in copy.consequences)
            {
                if (rule == null) continue;
                int ci = CardIndex(book, rule.card);
                if (ci < 0 || ci >= state.Position) continue;
                int chosen = state.Tape[ci] - '0';
                int firstDay = FirstDay(book, ci);
                if (day < firstDay) continue;

                bool anyVariant = rule.variants != null && rule.variants.Length > 0;
                string label, look;
                int stage;
                if (anyVariant)
                {
                    AftermathVariant variant = null;
                    foreach (var v in rule.variants)
                        if (v != null && v.option == chosen) { variant = v; break; }
                    if (variant == null) continue;
                    label = AftermathBook.Format(variant.label, state);
                    look = AftermathBook.Format(variant.look, state);
                    stage = 1;
                }
                else
                {
                    if (chosen != rule.option) continue;
                    int daysShowing = day - firstDay + 1;
                    var st = StageAt(rule, daysShowing);
                    if (st == null) continue;
                    label = AftermathBook.Format(rule.label, state);
                    look = AftermathBook.Format(st.look, state);
                    stage = Array.IndexOf(rule.stages, st) + 1;
                }

                places.Add(new AftermathPlace
                {
                    id = rule.id, card = rule.card, option = chosen, ward = rule.ward,
                    wardName = WardName(rule.ward), spot = rule.spot, label = label, look = look,
                    suffers = rule.suffers, effect = rule.effect, loss = rule.loss,
                    height = rule.height, crowd = rule.crowd, reaction = "", reactionLook = "",
                    stage = stage, cardDay = book.cards[ci].Day, firstDay = firstDay, day = day,
                    daysSinceChoice = day - book.cards[ci].Day, daysShowing = day - firstDay + 1,
                    x = rule.x, y = rule.y, z = rule.z, yaw = rule.yaw, reacting = false
                });
            }

            if (copy.pairs != null && places.Count > 1)
            {
                var byId = new Dictionary<string, AftermathPlace>(StringComparer.Ordinal);
                foreach (var p in places) byId[p.id] = p;
                foreach (var pair in copy.pairs)
                {
                    if (pair == null || !byId.TryGetValue(pair.a, out var a) || !byId.TryGetValue(pair.b, out var b)) continue;
                    a.reaction = pair.id; a.reactionLook = pair.look; a.reacting = true;
                    b.reaction = pair.id; b.reactionLook = pair.look; b.reacting = true;
                }
            }
            return places.ToArray();
        }

        public static AftermathPlace[] InWard(Book book, Shift state, AftermathBook copy, int day, int ward) =>
            View(book, state, copy, day).Where(p => WardName(ward) == p.wardName).ToArray();
    }
}
