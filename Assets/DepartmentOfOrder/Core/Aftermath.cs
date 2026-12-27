using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class AftermathLimits
    {
        public int text, spot, label, labelWords, stageLook;
    }

    // A consequence worsens in place after the listed mornings. The first stage is always 1.
    [Serializable] public sealed class AftermathStage
    {
        public int after;
        public string look;
    }

    [Serializable] public sealed class AftermathRule
    {
        public string id, card, spot, label;
        public int option, ward;
        public float x, y, z, yaw;
        public AftermathStage[] stages;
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

        static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);

        static void Words(AftermathLimits limits, string text, int max, string where, Func<char, bool> hasGlyph)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException(where + " is empty");
            if (text.Length > max) throw new FormatException(where + " is too long (" + text.Length + " > " + max + ")");
            if (hasGlyph != null)
                foreach (char c in text)
                    if (c >= ' ' && c != '\uFEFF' && !hasGlyph(c))
                        throw new FormatException(where + " prints '" + c + "' which the reading font lacks");
        }

        static int WordCount(string text) =>
            text.Split(default(char[]), StringSplitOptions.RemoveEmptyEntries).Length;

        public void Validate(Book book, Func<char, bool> hasGlyph = null)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (limits == null) throw new FormatException("Aftermath limits are missing");
            foreach (int n in new[] { limits.text, limits.spot, limits.label, limits.labelWords, limits.stageLook })
                if (n <= 0 || n > 512) throw new FormatException("Aftermath limit must be between 1 and 512");
            if (consequences == null || consequences.Length == 0) throw new FormatException("Aftermath consequences are missing");
            if (pairs == null) pairs = Array.Empty<AftermathPair>();

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var spots = new HashSet<string>(StringComparer.Ordinal);
            foreach (var r in consequences)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id)) throw new FormatException("Unreadable consequence");
                if (!ids.Add(r.id)) throw new FormatException("Duplicate consequence id " + r.id);
                Words(limits, r.id, limits.spot, "consequence id", null);
                Words(limits, r.card, limits.spot, "consequence card " + r.id, null);
                int ci = Array.FindIndex(book.cards, c => c.id == r.card);
                if (ci < 0) throw new FormatException("Unknown card on consequence " + r.id + ": " + r.card);
                if (r.option < 0 || r.option >= book.cards[ci].options.Length)
                    throw new FormatException("Unknown option on consequence " + r.id + ": " + r.option);
                if (r.ward != 1 && r.ward != 5 && r.ward != 6)
                    throw new FormatException("Unknown ward on consequence " + r.id + ": " + r.ward);
                Words(limits, r.spot, limits.spot, "spot on consequence " + r.id, hasGlyph);
                if (!spots.Add(r.ward + "/" + r.spot))
                    throw new FormatException("Two consequences use the same spot: " + r.ward + "/" + r.spot);
                Words(limits, r.label, limits.label, "label on consequence " + r.id, hasGlyph);
                if (WordCount(r.label) > limits.labelWords)
                    throw new FormatException("Label on consequence " + r.id + " has more than " + limits.labelWords + " words");
                if (!Finite(r.x) || !Finite(r.y) || !Finite(r.z) || !Finite(r.yaw) ||
                    Math.Abs(r.x) > 25 || Math.Abs(r.y) > 25 || Math.Abs(r.z) > 25 || Math.Abs(r.yaw) > 360)
                    throw new FormatException("Bad position on consequence " + r.id);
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
                        throw new FormatException("Consequence " + r.id + " must first appear on the morning after its choice");
                    last = st.after;
                    Words(limits, st.look, limits.stageLook, "stage look on consequence " + r.id, hasGlyph);
                }
            }
            if (consequences.Length < 15) throw new FormatException("Aftermath needs at least fifteen consequences");

            // Every playable day and every ward must have a consequence somewhere in the city.
            for (int d = 1; d <= book.DayCount; d++)
                if (!consequences.Any(r => book.cards[Array.FindIndex(book.cards, c => c.id == r.card)].Day == d))
                    throw new FormatException("No consequence comes from day " + d);
            foreach (int ward in book.calendar.Select(e => e.area).Distinct())
                if (!consequences.Any(r => r.ward == ward))
                    throw new FormatException("No consequence is placed in ward " + ward);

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
                Words(limits, p.a, limits.spot, "pair " + p.id, null);
                Words(limits, p.b, limits.spot, "pair " + p.id, null);
                Words(limits, p.look, limits.text, "pair look " + p.id, hasGlyph);
            }
        }
    }

    // What a scene can read for one consequence that is standing in the city on a given day.
    [Serializable] public sealed class AftermathPlace
    {
        public string id, card, wardName, spot, label, look, reaction, reactionLook;
        public int option, stage, cardDay, firstDay, day, daysSinceChoice;
        public float x, y, z, yaw;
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

        static AftermathStage StageAt(AftermathRule rule, int elapsed)
        {
            AftermathStage current = rule.stages[0];
            for (int i = 1; i < rule.stages.Length; i++)
                if (elapsed >= rule.stages[i].after) current = rule.stages[i];
            return current;
        }

        // Pure read: only the book and the saved tape decide what stands where. Passing day views
        // that morning's city (1..DayCount plus the morning after the last shift, DayCount+1).
        public static AftermathPlace[] View(Book book, Shift state, AftermathBook copy, int day)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (copy == null) throw new ArgumentNullException(nameof(copy));
            if (copy.consequences == null) throw new InvalidOperationException("Aftermath consequences are missing");
            if (day < 1 || day > book.DayCount + 1) throw new ArgumentOutOfRangeException(nameof(day));

            var places = new List<AftermathPlace>();
            foreach (var rule in copy.consequences)
            {
                if (rule == null) continue;
                int ci = CardIndex(book, rule.card);
                if (ci < 0 || ci >= state.Position) continue;
                if (state.Tape[ci] - '0' != rule.option) continue;
                int cardDay = book.cards[ci].Day;
                if (day <= cardDay) continue;
                int elapsed = day - cardDay;
                var st = StageAt(rule, elapsed);
                if (st == null) continue;
                places.Add(new AftermathPlace
                {
                    id = rule.id, card = rule.card, option = rule.option, wardName = WardName(rule.ward),
                    spot = rule.spot, label = rule.label, look = st.look, reaction = "", reactionLook = "",
                    stage = Array.IndexOf(rule.stages, st) + 1, cardDay = cardDay, firstDay = cardDay + 1,
                    day = day, daysSinceChoice = elapsed, x = rule.x, y = rule.y, z = rule.z, yaw = rule.yaw,
                    reacting = false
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
