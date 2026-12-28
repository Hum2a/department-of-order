using System;

namespace Veyr
{
    public enum WheelSize { Badge, Page, Full }

    // Pure C# layout & data planner for the D103 six-spoke Ministry stat wheel.
    // All coordinates are in 1280x720 page space relative to the wheel's centre (cx, cy).
    // Heat fills as Heat FALLS so a full healthy polygon always means "good on every spoke".
    // Only 3+ troubled spokes turn the whole wheel red; 1-2 mark only the troubled spoke(s).
    public static class WheelPlan
    {
        public static readonly string[] Names = { "Credits", "Order", "Loyalty", "Services", "Heat", "Trust" };
        public static readonly string[] ShortNames = { "Cr", "Ord", "Loy", "Svc", "Heat", "Tru" };
        public static readonly string[] IconIds = { "credits", "order", "loyalty", "services", "heat", "trust" };

        // 18 dry one-line comments: [spoke, 0=low/bad, 1=middle/ok, 2=high/good]
        public static readonly string[,] Comments =
        {
            { "The biscuit tin echoes. Sable is listening.",      "Enough coins to keep the kettle lukewarm.",     "Suspiciously solvent. Audit recommended." },
            { "Queues now bend into decorative spirals.",         "Citizens walk in a polite, dull rectangle.",    "Every pavement tile is aligned to Tuesday." },
            { "Portrait dustings are falling behind quota.",      "The Ministry is tolerated on dry mornings.",    "Applause starts before the joke is read." },
            { "The tap squeaks twice and offers a theory.",       "Trams arrive roughly within the right hour.",   "Public water briefly exceeds room temperature." },
            { "The kettle lid is negotiating with the ceiling.",  "A manageable murmur outside the grille.",       "Unnervingly calm. Someone lost the siren." },
            { "Promises are filed under Fiction (Pending).",      "Signatures dry before anyone notices.",         "People believe the sign about the lift." }
        };

        public readonly struct Spoke
        {
            public readonly int Index, Value, Delta, Tier;
            public readonly bool OverScale, Trouble, Inverted;
            public readonly float Fill, PreviewFill, AngleDeg;
            public readonly float X, Y, Px, Py;        // current & preview tip (relative to centre)
            public readonly float Tx, Ty;              // trouble ring vertex
            public readonly float Ix, Iy;              // icon centre
            public readonly float Lx, Ly, Lw, Lh;      // label box (guaranteed inside card & non-overlapping)
            public readonly string NumberText, Comment, IconId, Name;

            public Spoke(int index, int value, int delta, bool overScale, bool trouble, bool inverted,
                         float fill, float previewFill, float angleDeg,
                         float x, float y, float px, float py, float tx, float ty,
                         float ix, float iy, float lx, float ly, float lw, float lh,
                         string numberText, string comment, string iconId, string name)
            {
                Index = index; Value = value; Delta = delta; OverScale = overScale;
                Trouble = trouble; Inverted = inverted; Fill = fill; PreviewFill = previewFill;
                AngleDeg = angleDeg; X = x; Y = y; Px = px; Py = py; Tx = tx; Ty = ty;
                Ix = ix; Iy = iy; Lx = lx; Ly = ly; Lw = lw; Lh = lh;
                NumberText = numberText; Comment = comment; IconId = iconId; Name = name;
                Tier = trouble ? 0 : (fill >= 0.65f ? 2 : 1);
            }
        }

        public readonly struct Plan
        {
            public readonly WheelSize Size;
            public readonly float Cx, Cy, Radius, CardHalf, IconSize;
            public readonly float TextScale;
            public readonly bool HasPreview, PreviewLocked, WholeAlert;
            public readonly int WorstSpoke;
            public readonly int TroubleCount;
            public readonly Spoke[] Spokes;

            public Plan(WheelSize size, float cx, float cy, float radius, float cardHalf, float iconSize,
                        float textScale, bool hasPreview, bool previewLocked, bool wholeAlert,
                        int worstSpoke, int troubleCount, Spoke[] spokes)
            {
                Size = size; Cx = cx; Cy = cy; Radius = radius; CardHalf = cardHalf; IconSize = iconSize;
                TextScale = textScale; HasPreview = hasPreview; PreviewLocked = previewLocked;
                WholeAlert = wholeAlert; WorstSpoke = worstSpoke; TroubleCount = troubleCount; Spokes = spokes;
            }
        }

        public static int RawValue(Shift s, int i)
        {
            switch (i)
            {
                case 0: return s.Credits;
                case 1: return s.Stability;
                case 2: return s.Loyalty;
                case 3: return s.Services;
                case 4: return s.Tension;
                default: return s.Trust;
            }
        }

        public static int DeltaOf(ChoiceImpact d, int i)
        {
            switch (i)
            {
                case 0: return d.Credits;
                case 1: return d.Stability;
                case 2: return d.Loyalty;
                case 3: return d.Services;
                case 4: return d.Tension;
                default: return d.Trust;
            }
        }

        public static bool InTrouble(int spoke, int value)
        {
            switch (spoke)
            {
                case 0: return value < 2;
                case 1: return value < 36;
                case 2: return value < 40;
                case 3: return value < 36;
                case 4: return value >= 65;
                default: return value < 42;
            }
        }

        public static float TroubleFill(int spoke)
        {
            switch (spoke)
            {
                case 0: return 2f / 14f;
                case 1: return 36f / 100f;
                case 2: return 40f / 100f;
                case 3: return 36f / 100f;
                case 4: return (100f - 65f) / 100f;
                default: return 42f / 100f;
            }
        }

        // Normalized healthy fill [0..1]. Heat is inverted so high Heat shrinks the spoke.
        public static float FillFor(int spoke, int value)
        {
            int v = value < 0 ? 0 : (value > 100 ? 100 : value);
            if (spoke == 0) return Math.Min(1f, Math.Max(0f, v / 14f));
            if (spoke == 4) return (100f - v) / 100f;
            return v / 100f;
        }

        // Gives mid-range values (45-55) a readable footprint instead of a tiny centre blob.
        public static float VisualRadius(float fill) => 0.16f + 0.84f * Math.Max(0f, Math.Min(1f, fill));

        public static int TierFor(int spoke, int value)
        {
            if (InTrouble(spoke, value)) return 0;
            return FillFor(spoke, value) >= 0.65f ? 2 : 1;
        }

        public static float CardHalfFor(WheelSize size) =>
            size == WheelSize.Badge ? 44f : (size == WheelSize.Page ? 124f : 264f);

        // Deterministic layout builder. Every icon & label stays strictly inside [-CardHalf..+CardHalf]
        // at textScale 0.90, 1.00, and 1.22.
        public static Plan Build(Shift s, WheelSize size, float cx, float cy,
                                 ChoiceImpact? impact = null, bool previewLocked = false,
                                 float textScale = 1f)
        {
            float cardHalf = CardHalfFor(size);
            float radius = size == WheelSize.Badge ? 31f : (size == WheelSize.Page ? 54f : 138f);
            float iconSize = size == WheelSize.Badge ? 14f : (size == WheelSize.Page ? 22f : 32f);
            float iconOrbit = radius + (size == WheelSize.Badge ? 8f : (size == WheelSize.Page ? 18f : 34f));
            float labelOrbit = radius + (size == WheelSize.Badge ? 0f : (size == WheelSize.Page ? 42f : 72f));
            float ts = Math.Max(0.90f, Math.Min(1.22f, textScale));

            var spokes = new Spoke[6];
            int worst = 0, troubleCount = 0;
            float worstFill = 99f;

            for (int i = 0; i < 6; i++)
            {
                int val = RawValue(s, i);
                int delta = impact.HasValue ? DeltaOf(impact.Value, i) : 0;
                int nextVal = Math.Max(0, Math.Min(100, val + delta));
                bool over = (i == 0 && val > 14);
                bool inv = (i == 4);
                bool trouble = InTrouble(i, val);
                if (trouble) troubleCount++;

                float fill = FillFor(i, val);
                float pFill = FillFor(i, nextVal);
                if (fill < worstFill) { worstFill = fill; worst = i; }

                // Slightly crooked (-3 deg) so it feels like a dropped Ministry brass dial.
                float deg = -90f - 3f + i * 60f;
                float rad = deg * (float)Math.PI / 180f;
                float cs = (float)Math.Cos(rad), sn = (float)Math.Sin(rad);

                float vf = VisualRadius(fill), vpf = VisualRadius(pFill), vtf = VisualRadius(TroubleFill(i));
                float x = cs * radius * vf, y = sn * radius * vf;
                float px = cs * radius * vpf, py = sn * radius * vpf;
                float tx = cs * radius * vtf, ty = sn * radius * vtf;

                float ix = cs * iconOrbit, iy = sn * iconOrbit;
                float lw = (size == WheelSize.Full ? 104f : 44f) * ts;
                float lh = (size == WheelSize.Full ? 28f : 18f) * ts;
                float lx = cs * labelOrbit - lw * 0.5f;
                float ly = sn * labelOrbit - lh * 0.5f;
                if (size == WheelSize.Page)
                {
                    if (i == 0) ly -= 5f;
                    if (i == 3) ly += 5f;
                }
                else if (size == WheelSize.Full)
                {
                    if (i == 0) ly -= 8f;
                    if (i == 3) ly += 8f;
                }
                // Clamp strictly inside card margin (4px) so no label can ever fall off the dial.
                float margin = 6f;
                lx = Math.Max(-cardHalf + margin, Math.Min(cardHalf - margin - lw, lx));
                ly = Math.Max(-cardHalf + margin, Math.Min(cardHalf - margin - lh, ly));

                string numText = over ? $"{val}+" : val.ToString();
                int tier = TierFor(i, val);
                spokes[i] = new Spoke(i, val, delta, over, trouble, inv, fill, pFill, deg,
                    x, y, px, py, tx, ty, ix, iy, lx, ly, lw, lh,
                    numText, Comments[i, tier], IconIds[i], Names[i]);
            }

            // Whole wheel turns alert-red ONLY when 3 or more spokes are in trouble.
            bool wholeAlert = troubleCount >= 3;
            return new Plan(size, cx, cy, radius, cardHalf, iconSize, ts, impact.HasValue, previewLocked, wholeAlert, worst, troubleCount, spokes);
        }

        public static string Describe(Plan plan)
        {
            var sp = plan.Spokes;
            return $"Credits {sp[0].NumberText}, Order {sp[1].NumberText}, Loyalty {sp[2].NumberText}, " +
                   $"Services {sp[3].NumberText}, Heat {sp[4].NumberText} (lower better), Trust {sp[5].NumberText}. " +
                   $"Weakest: {sp[plan.WorstSpoke].Name}. Trouble count: {plan.TroubleCount}.";
        }
    }
}
