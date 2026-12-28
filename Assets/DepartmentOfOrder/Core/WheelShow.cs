using System;
using System.Collections.Generic;

namespace Veyr
{
    public enum WheelReason { Filed, Job, Envelope, Morning, Promotion, Demotion, Other }
    public enum WheelNews { None, Small, Big, Trouble, Healed, Mixed, Morning, Promotion, Demotion }

    // Pure C# timeline evaluator for D104 dynamic stat-wheel reactions (max 1.1 s).
    // Deterministic: same inputs + time t always return the same pose & cues.
    public static class WheelShow
    {
        // 28 petty-office shouted rubber-stamp words (all <= 14 chars). Loss = success; gain = suspicious.
        public static readonly string[] StampWords =
        {
            "CONTAINED",      "QUOTA MET",      "VERY TIDY",      "ON SCHEDULE",
            "APPROVED LOSS",  "NOTED TWICE",    "SUSPICIOUS",     "AUDIT SOON",
            "TOO POPULAR",    "MILD CONCERN",   "STILL FINE",     "FILING ERROR",
            "LESS STEAM",     "NO COMMENT",     "WELL TRIMMED",   "DULY SHRUNK",
            "EXPECTED",       "UNUSUAL GAIN",   "CALM DOWN",      "RECLASSIFIED",
            "IN TRIPLICATE",  "ACTING ORDER",   "SLIGHTLY BAD",   "ALL IN ORDER",
            "MORNING TAX",    "PROMOTED!",      "REASSIGNED",     "MIND THE LID"
        };

        public readonly struct Cue
        {
            public readonly string Name; // "slap", "tick", "tear", "plaster", "settle"
            public readonly float Time;
            public readonly int Spoke;
            public Cue(string name, float time, int spoke = -1) { Name = name; Time = time; Spoke = spoke; }
        }

        public readonly struct SpokeFrame
        {
            public readonly int Index, Delta, DisplayedValue;
            public readonly float Fill, TagAlpha, TagLift, IconHitTime;
            public readonly bool Changed, EnteringTrouble, LeavingTrouble, Good;
            public readonly string TagText;
            public SpokeFrame(int index, int delta, int displayedValue, float fill,
                              float tagAlpha, float tagLift, float iconHitTime,
                              bool changed, bool enteringTrouble, bool leavingTrouble,
                              bool good, string tagText)
            {
                Index = index; Delta = delta; DisplayedValue = displayedValue; Fill = fill;
                TagAlpha = tagAlpha; TagLift = tagLift; IconHitTime = iconHitTime;
                Changed = changed; EnteringTrouble = enteringTrouble; LeavingTrouble = leavingTrouble;
                Good = good; TagText = tagText;
            }
        }

        public readonly struct Frame
        {
            public readonly float Scale, RotationDeg, OffsetX, OffsetY, PaperBehindAlpha;
            public readonly bool Finished, ShowStamp;
            public readonly string StampWord;
            public readonly SpokeFrame[] Spokes;
            public Frame(float scale, float rotationDeg, float offsetX, float offsetY,
                         float paperBehindAlpha, bool finished, bool showStamp, string stampWord,
                         SpokeFrame[] spokes)
            {
                Scale = scale; RotationDeg = rotationDeg; OffsetX = offsetX; OffsetY = offsetY;
                PaperBehindAlpha = paperBehindAlpha; Finished = finished;
                ShowStamp = showStamp; StampWord = stampWord; Spokes = spokes;
            }
        }

        public sealed class Show
        {
            public readonly WheelReason Reason;
            public readonly WheelNews News;
            public readonly float Duration;
            public readonly int[] Before, After, Deltas, Order;
            public readonly bool[] EnterTrouble, LeaveTrouble;
            public readonly string StampWord;
            public readonly Cue[] Cues;
            public readonly bool ReducedMotion;

            public Show(WheelReason reason, WheelNews news, float duration,
                        int[] before, int[] after, int[] deltas, int[] order,
                        bool[] enterTrouble, bool[] leaveTrouble,
                        string stampWord, Cue[] cues, bool reducedMotion)
            {
                Reason = reason; News = news; Duration = duration;
                Before = before; After = after; Deltas = deltas; Order = order;
                EnterTrouble = enterTrouble; LeaveTrouble = leaveTrouble;
                StampWord = stampWord; Cues = cues; ReducedMotion = reducedMotion;
            }
        }

        // Picks a stamp word that has not appeared in the last 6 stamps.
        public static string PickStamp(int seed, Queue<string> recent, WheelNews news)
        {
            if (news == WheelNews.Promotion) return Remember(recent, "PROMOTED!");
            if (news == WheelNews.Demotion) return Remember(recent, "REASSIGNED");
            if (news == WheelNews.Morning) return Remember(recent, "MORNING TAX");
            int n = StampWords.Length - 3; // exclude the 3 special words from general rotation
            int start = Math.Abs(seed) % n;
            for (int k = 0; k < n; k++)
            {
                string w = StampWords[(start + k) % n];
                if (recent == null || !recent.Contains(w)) return Remember(recent, w);
            }
            return Remember(recent, StampWords[start]);
        }

        static string Remember(Queue<string> recent, string word)
        {
            if (recent != null)
            {
                recent.Enqueue(word);
                while (recent.Count > 6) recent.Dequeue();
            }
            return word;
        }

        public static Show Create(int[] before, Shift afterShift, WheelReason reason,
                                  bool reducedMotion = false, Queue<string> recent = null)
        {
            int[] after = new int[6];
            int[] deltas = new int[6];
            bool[] enterT = new bool[6], leaveT = new bool[6];
            var changed = new List<int>();
            int maxAbs = 0, maxGood = 0, maxBad = 0;
            bool anyEnter = false, anyLeave = false;

            for (int i = 0; i < 6; i++)
            {
                after[i] = WheelPlan.RawValue(afterShift, i);
                deltas[i] = after[i] - before[i];
                int abs = Math.Abs(deltas[i]);
                if (abs > 0) changed.Add(i);
                if (abs > maxAbs) maxAbs = abs;

                bool tb = WheelPlan.InTrouble(i, before[i]);
                bool ta = WheelPlan.InTrouble(i, after[i]);
                enterT[i] = !tb && ta;
                leaveT[i] = tb && !ta;
                if (enterT[i]) anyEnter = true;
                if (leaveT[i]) anyLeave = true;

                bool good = (i == 4) ? deltas[i] < 0 : deltas[i] > 0;
                if (good && abs > maxGood) maxGood = abs;
                if (!good && abs > maxBad) maxBad = abs;
            }

            // Biggest change first (deterministic tie-break by spoke index)
            changed.Sort((a, b) =>
            {
                int cmp = Math.Abs(deltas[b]).CompareTo(Math.Abs(deltas[a]));
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

            WheelNews news;
            if (reason == WheelReason.Promotion) news = WheelNews.Promotion;
            else if (reason == WheelReason.Demotion) news = WheelNews.Demotion;
            else if (reason == WheelReason.Morning) news = WheelNews.Morning;
            else if (anyEnter) news = WheelNews.Trouble;
            else if (anyLeave) news = WheelNews.Healed;
            else if (maxGood >= 5 && maxBad >= 5) news = WheelNews.Mixed;
            else if (maxAbs >= 5) news = WheelNews.Big;
            else if (maxAbs > 0) news = WheelNews.Small;
            else news = WheelNews.None;

            float duration = reducedMotion ? 1.0f
                           : news == WheelNews.None ? 0.0f
                           : news == WheelNews.Small ? 0.50f
                           : 1.10f; // hard cap: never over 1.1 s

            int seed = afterShift.Seed + afterShift.Position * 31 + afterShift.Day * 7 + maxAbs;
            string word = PickStamp(seed, recent, news);

            var cues = new List<Cue>();
            if (!reducedMotion && news != WheelNews.None)
            {
                cues.Add(new Cue("slap", 0.02f));
                float span = Math.Max(0.20f, (duration == 0.50f ? 0.24f : 0.60f));
                float step = changed.Count > 0 ? span / changed.Count : 0f;
                for (int k = 0; k < changed.Count; k++)
                {
                    int sp = changed[k];
                    float at = (duration == 0.50f ? 0.12f : 0.15f) + k * step;
                    cues.Add(new Cue("tick", at, sp));
                    if (enterT[sp]) cues.Add(new Cue("tear", at + 0.04f, sp));
                    else if (leaveT[sp]) cues.Add(new Cue("plaster", at + 0.04f, sp));
                }
                cues.Add(new Cue("settle", duration * 0.72f));
            }

            return new Show(reason, news, duration, before, after, deltas, changed.ToArray(),
                            enterT, leaveT, word, cues.ToArray(), reducedMotion);
        }

        public static Show Create(Shift beforeShift, Shift afterShift, WheelReason reason,
                                  bool reducedMotion = false, Queue<string> recent = null)
        {
            var b = new int[6];
            for (int i = 0; i < 6; i++) b[i] = WheelPlan.RawValue(beforeShift, i);
            return Create(b, afterShift, reason, reducedMotion, recent);
        }

        public static Frame Evaluate(Show show, float time)
        {
            if (show == null) return EmptyFrame();
            bool done = time >= show.Duration || show.News == WheelNews.None;
            float t = done ? show.Duration : Math.Max(0f, time);

            // Reduced motion: zero movement; show final values & tags immediately for 1.0 s.
            if (show.ReducedMotion || done)
            {
                var finalSpokes = new SpokeFrame[6];
                for (int i = 0; i < 6; i++)
                {
                    int d = show.Deltas[i];
                    bool good = (i == 4) ? d < 0 : d > 0;
                    string tag = d == 0 ? "" : $"{(d > 0 ? "+" : "")}{d}";
                    finalSpokes[i] = new SpokeFrame(i, d, show.After[i], WheelPlan.FillFor(i, show.After[i]),
                        (show.ReducedMotion && !done && d != 0) ? 1f : 0f, 0f, -1f,
                        d != 0, show.EnterTrouble[i], show.LeaveTrouble[i], good, tag);
                }
                return new Frame(1f, -3f, 0f, 0f, 0f, done, show.ReducedMotion && !done && show.News != WheelNews.None, show.StampWord, finalSpokes);
            }

            // Phase 1 (0.00-0.15): wheel slaps onto page at an angle with torn paper behind.
            // Phase 2 (0.15-0.75): each changed spoke snaps past target & settles, biggest first.
            // Phase 3 (0.75-1.10): wheel rocks, settles, shrinks back.
            float dur = show.Duration;
            bool isSmall = show.News == WheelNews.Small;
            float p1End = isSmall ? 0.08f : 0.15f;
            float p2End = isSmall ? 0.36f : 0.75f;

            float scale = 1f, rot = -3f, ox = 0f, oy = 0f, paper = 0f;
            if (t < p1End)
            {
                float u = t / p1End;
                scale = isSmall ? Lerp(0.95f, 1.05f, u) : Lerp(1.38f, 1.08f, EaseOut(u));
                rot = show.News == WheelNews.Morning ? Lerp(-8f, -5f, u) : Lerp(-11f, -4f, u);
                ox = isSmall ? 0f : Lerp(22f, 0f, u);
                oy = isSmall ? 0f : Lerp(-18f, 0f, u);
                paper = isSmall ? 0.35f : 0.9f;
            }
            else if (t < p2End)
            {
                float u = (t - p1End) / (p2End - p1End);
                scale = isSmall ? 1.03f : 1.08f;
                float tiltBias = show.News == WheelNews.Mixed ? -6.5f : (show.News == WheelNews.Morning ? -5f : -2f);
                rot = tiltBias + (float)Math.Sin(u * Math.PI * 2f) * (isSmall ? 1.2f : 2.2f);
                paper = isSmall ? 0.25f : 0.75f;
            }
            else
            {
                float u = (t - p2End) / Math.Max(0.01f, dur - p2End);
                scale = Lerp(isSmall ? 1.03f : 1.08f, 1f, EaseOut(u));
                rot = Lerp(show.News == WheelNews.Morning ? -5f : -2f, -3f, EaseOut(u));
                paper = Lerp(0.75f, 0f, u);
            }

            float step = show.Order.Length > 0 ? (p2End - p1End) / show.Order.Length : 0.1f;
            var spokes = new SpokeFrame[6];
            for (int i = 0; i < 6; i++)
            {
                int ord = Array.IndexOf(show.Order, i);
                int d = show.Deltas[i];
                bool good = (i == 4) ? d < 0 : d > 0;
                if (ord < 0 || d == 0)
                {
                    spokes[i] = new SpokeFrame(i, 0, show.After[i], WheelPlan.FillFor(i, show.After[i]),
                        0f, 0f, -1f, false, false, false, false, "");
                    continue;
                }

                float sStart = p1End + ord * step;
                float sEnd = sStart + Math.Max(0.16f, step * 1.15f);
                float bf = WheelPlan.FillFor(i, show.Before[i]);
                float af = WheelPlan.FillFor(i, show.After[i]);
                float val, fill, tagA = 0f, tagLift = 0f, hitT = -1f;

                if (t < sStart)
                {
                    val = show.Before[i];
                    fill = bf;
                }
                else if (t < sEnd)
                {
                    float u = (t - sStart) / (sEnd - sStart);
                    // Snap past the new value and settle back
                    float over = u < 0.55f ? (u / 0.55f) * 1.18f : Lerp(1.18f, 1f, (u - 0.55f) / 0.45f);
                    val = Lerp(show.Before[i], show.After[i], Math.Min(1f, u * 1.15f));
                    fill = Math.Max(0f, Math.Min(1f, bf + (af - bf) * over));
                    tagA = 1f;
                    tagLift = u * -12f;
                    hitT = t - sStart;
                }
                else
                {
                    val = show.After[i];
                    fill = af;
                    tagA = Clamp01(1f - (t - sEnd) / 0.35f);
                    tagLift = -12f;
                }

                string tag = $"{(d > 0 ? "+" : "")}{d}";
                spokes[i] = new SpokeFrame(i, d, (int)Math.Round(val), fill, tagA, tagLift, hitT,
                    true, show.EnterTrouble[i], show.LeaveTrouble[i], good, tag);
            }

            bool showStamp = t >= p1End && t <= dur * 0.90f && show.News != WheelNews.Small;
            return new Frame(scale, rot, ox, oy, paper, false, showStamp, show.StampWord, spokes);
        }

        static Frame EmptyFrame()
        {
            var s = new SpokeFrame[6];
            for (int i = 0; i < 6; i++) s[i] = new SpokeFrame(i, 0, 0, 0f, 0f, 0f, -1f, false, false, false, false, "");
            return new Frame(1f, -3f, 0f, 0f, 0f, true, false, "", s);
        }

        static float Lerp(float a, float b, float u) => a + (b - a) * u;
        static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        static float EaseOut(float u) { float inv = 1f - Clamp01(u); return 1f - inv * inv; }
    }
}
