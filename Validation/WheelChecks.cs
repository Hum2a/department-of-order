using System;
using System.Collections.Generic;
using Veyr;

// Pure validation checks for D103 stat wheel (Core/WheelPlan.cs).
public static class WheelChecks
{
    public static void Run(Book book)
    {
        void Require(bool ok, string msg) { if (!ok) throw new Exception("WheelChecks FAIL: " + msg); }

        // 1. Trouble zones match Core/Shift.cs thresholds
        Require(WheelPlan.InTrouble(0, 1) && !WheelPlan.InTrouble(0, 2), "Credits trouble < 2");
        Require(WheelPlan.InTrouble(1, 35) && !WheelPlan.InTrouble(1, 36), "Order trouble < 36");
        Require(WheelPlan.InTrouble(2, 39) && !WheelPlan.InTrouble(2, 40), "Loyalty trouble < 40");
        Require(WheelPlan.InTrouble(3, 35) && !WheelPlan.InTrouble(3, 36), "Services trouble < 36");
        Require(!WheelPlan.InTrouble(4, 64) && WheelPlan.InTrouble(4, 65), "Heat trouble >= 65");
        Require(WheelPlan.InTrouble(5, 41) && !WheelPlan.InTrouble(5, 42), "Trust trouble < 42");

        // 2. Heat spoke fills as Heat FALLS; Credits saturates at 14 with '+' above
        Require(WheelPlan.FillFor(4, 0) > WheelPlan.FillFor(4, 50) && WheelPlan.FillFor(4, 50) > WheelPlan.FillFor(4, 100), "Heat direction inverted");
        Require(WheelPlan.FillFor(0, 14) == 1f && WheelPlan.FillFor(0, 20) == 1f, "Credits full at 14");

        // 3. No label box overlaps AND every label & icon stays STRICTLY inside card bounds at 90%, 100%, 122%
        var start = new Shift(391);
        Require(!WheelPlan.Build(start, WheelSize.Page, 1144, 548).WholeAlert, "Day 1 wheel must NOT be whole-alert red");
        foreach (var size in new[] { WheelSize.Page, WheelSize.Full })
        {
            foreach (var ts in new[] { 0.90f, 1.00f, 1.22f })
            {
                var p = WheelPlan.Build(start, size, 640, 360, null, false, ts);
                for (int i = 0; i < 6; i++)
                {
                    var a = p.Spokes[i];
                    Require(a.Lx >= -p.CardHalf && a.Lx + a.Lw <= p.CardHalf &&
                            a.Ly >= -p.CardHalf && a.Ly + a.Lh <= p.CardHalf,
                            $"Label out of card bounds {size} ts={ts} spoke={a.Name}");
                    float ih = p.IconSize * 0.5f;
                    Require(a.Ix - ih >= -p.CardHalf && a.Ix + ih <= p.CardHalf &&
                            a.Iy - ih >= -p.CardHalf && a.Iy + ih <= p.CardHalf,
                            $"Icon out of card bounds {size} ts={ts} spoke={a.Name}");
                    for (int j = i + 1; j < 6; j++)
                    {
                        var b = p.Spokes[j];
                        bool overlap = a.Lx < b.Lx + b.Lw && a.Lx + a.Lw > b.Lx &&
                                       a.Ly < b.Ly + b.Lh && a.Ly + a.Lh > b.Ly;
                        Require(!overlap, $"Label overlap {size} ts={ts} between {a.Name} and {b.Name}");
                    }
                }
            }
        }

        // 4. Random real campaign states produce finite plans & non-empty descriptions
        var rng = new Random(403);
        int checkedStates = 0;
        for (int run = 0; run < 20; run++)
        {
            var s = new Shift(100 + run);
            for (int day = 1; day <= book.DayCount; day++)
            {
                if (s.Signed) s = Office.Advance(book, s, new StartShift(day)).State;
                while (!s.Signed)
                {
                    var c = book.cards[s.Position];
                    var legal = new List<int>();
                    for (int k = 0; k < c.options.Length; k++)
                        if (Office.File(book, s, new FileDecision(c.id, k)).Accepted) legal.Add(k);
                    var pick = legal[rng.Next(legal.Count)];
                    var imp = s.Impact(c, pick);
                    var plan = WheelPlan.Build(s, WheelSize.Page, 1148, 540, imp, false, 1.22f);
                    Require(plan.Spokes.Length == 6 && !string.IsNullOrEmpty(WheelPlan.Describe(plan)), "Plan valid");
                    foreach (var sp in plan.Spokes)
                        Require(!float.IsNaN(sp.X) && !float.IsNaN(sp.Y) && sp.Fill >= 0f && sp.Fill <= 1f, "Spoke finite");
                    s = Office.File(book, s, new FileDecision(c.id, pick)).State;
                    checkedStates++;
                }
            }
        }

        // 5. On a page no block of words lands on the dial itself or runs off the narrower sides
        var laid = WheelPlan.Build(start, WheelSize.Page, 0, 0);
        foreach (var one in laid.Spokes)
        {
            Require(one.Lx >= -WheelPlan.PageHalfWidth && one.Lx + one.Lw <= WheelPlan.PageHalfWidth, "Block off the side " + one.Name);
            for (float x = one.Lx; x <= one.Lx + one.Lw; x += 2) for (float y = one.Ly; y <= one.Ly + one.Lh; y += 2)
            {
                float ax = Math.Abs(x), ay = Math.Abs(y), side = laid.Radius * 0.8660254f;
                Require(ax > side || ay > laid.Radius - ax * 0.57735f, "Block on the dial " + one.Name);
            }
        }

        // 6. D104 WheelShow: 24+ stamp words (<= 14 chars), no repeat within 6 stamps
        Require(WheelShow.StampWords.Length >= 24, "At least 24 stamp words");
        var recent = new Queue<string>();
        var lastSeen = new Dictionary<string, int>();
        for (int n = 0; n < 40; n++)
        {
            string w = WheelShow.PickStamp(n, recent, WheelNews.Big);
            Require(w.Length <= 14, $"Stamp word '{w}' > 14 chars");
            if (lastSeen.TryGetValue(w, out int prev)) Require(n - prev >= 6, $"Stamp '{w}' repeated within 6");
            lastSeen[w] = n;
        }

        // 7. D104 WheelShow: 100 random campaigns — final frame matches real state, max 1.1 s, skipping safe
        int showSteps = 0;
        for (int run = 0; run < 100; run++)
        {
            var s = new Shift(200 + run);
            for (int day = 1; day <= book.DayCount; day++)
            {
                if (s.Signed)
                {
                    var prev = s;
                    s = Office.Advance(book, s, new StartShift(day)).State;
                    var sh = WheelShow.Create(prev, s, WheelReason.Morning);
                    Require(sh.Duration <= 1.101f, $"Morning show duration {sh.Duration} > 1.1 s");
                    var end = WheelShow.Evaluate(sh, 99f);
                    Require(end.Finished, "Skip to end finished");
                    for (int i = 0; i < 6; i++) Require(end.Spokes[i].DisplayedValue == WheelPlan.RawValue(s, i), "Morning final matches state");
                    showSteps++;
                }
                while (!s.Signed)
                {
                    var c = book.cards[s.Position];
                    var legal = new List<int>();
                    for (int k = 0; k < c.options.Length; k++)
                        if (Office.File(book, s, new FileDecision(c.id, k)).Accepted) legal.Add(k);
                    var prev = s;
                    s = Office.File(book, s, new FileDecision(c.id, legal[rng.Next(legal.Count)])).State;
                    var sh = WheelShow.Create(prev, s, WheelReason.Filed);
                    Require(sh.Duration <= 1.101f, $"Show duration {sh.Duration} > 1.1 s");
                    var mid = WheelShow.Evaluate(sh, sh.Duration * 0.4f);
                    Require(mid.Spokes.Length == 6, "No spoke lost mid-show");
                    var end = WheelShow.Evaluate(sh, sh.Duration + 0.1f);
                    Require(end.Finished, "Show finishes cleanly");
                    for (int i = 0; i < 6; i++) Require(end.Spokes[i].DisplayedValue == WheelPlan.RawValue(s, i), "Final matches real state");
                    showSteps++;
                }
            }
        }

        // 8. Mid-animation frame MUST differ from final frame (fills, rotation, scale)
        var sA = new Shift(391);
        var sB = Office.File(book, sA, new FileDecision(book.cards[sA.Position].id, 0)).State;
        var sample = WheelShow.Create(sA, sB, WheelReason.Filed);
        if (sample.News != WheelNews.None)
        {
            var midF = WheelShow.Evaluate(sample, sample.Duration * 0.35f);
            var endF = WheelShow.Evaluate(sample, sample.Duration + 0.1f);
            bool anyDiff = Math.Abs(midF.RotationDeg - endF.RotationDeg) > 0.1f ||
                           Math.Abs(midF.Scale - endF.Scale) > 0.01f;
            for (int i = 0; i < 6; i++)
                if (Math.Abs(midF.Spokes[i].Fill - endF.Spokes[i].Fill) > 0.005f) anyDiff = true;
            Require(anyDiff, "Mid-animation frame must differ from final frame");
        }

        // Export real WheelShow.Evaluate frames for single-source-of-truth HTML preview
        ExportFrames();

        Console.WriteLine($"PASS D103/D104 stat wheel & reactions: 6 spokes, Heat inverted, 0 overlaps, {WheelShow.StampWords.Length} stamps, {checkedStates} plans, {showSteps} animated transitions.");
    }

    static void ExportFrames()
    {
        var outDir = System.IO.Path.Combine("tools", "PictureLab", "out", "wheel-show");
        System.IO.Directory.CreateDirectory(outDir);
        var sb = new System.Text.StringBuilder();
        sb.Append("{\"scenarios\":[");
        var defs = new[] {
            ("small","Small (0.5 s)", new[]{12,55,45,50,34,40}, new[]{12,57,44,52,32,41}, WheelReason.Filed),
            ("big","Big (1.1 s)", new[]{12,55,45,50,34,40}, new[]{9,63,45,59,28,44}, WheelReason.Filed),
            ("trouble","Enter trouble", new[]{12,40,42,40,60,44}, new[]{10,32,37,33,69,39}, WheelReason.Filed),
            ("healed","Leave trouble", new[]{1,32,37,33,69,39}, new[]{4,44,44,42,58,46}, WheelReason.Filed),
            ("mixed","Mixed (tips)", new[]{12,55,45,50,34,40}, new[]{9,46,56,41,44,49}, WheelReason.Filed),
            ("morning","Morning (sad)", new[]{12,55,45,50,34,40}, new[]{13,49,40,44,41,37}, WheelReason.Morning),
            ("promo","Promotion", new[]{12,55,45,50,34,40}, new[]{14,62,54,54,30,48}, WheelReason.Promotion),
            ("demo","Demotion", new[]{12,34,42,44,72,38}, new[]{10,28,36,38,79,32}, WheelReason.Demotion),
        };
        for (int si = 0; si < defs.Length; si++)
        {
            var (id, name, b, a, r) = defs[si];
            if (si > 0) sb.Append(',');
            float dur = id == "small" ? 0.5f : 1.1f;
            var sh = new WheelShow.Show(r,
                id=="small"?WheelNews.Small:id=="big"?WheelNews.Big:id=="trouble"?WheelNews.Trouble:id=="healed"?WheelNews.Healed:id=="mixed"?WheelNews.Mixed:id=="morning"?WheelNews.Morning:id=="promo"?WheelNews.Promotion:WheelNews.Demotion,
                dur, b, a,
                new[]{a[0]-b[0],a[1]-b[1],a[2]-b[2],a[3]-b[3],a[4]-b[4],a[5]-b[5]},
                new[]{1,3,4,2,5,0},
                new[]{a[0]<2&&b[0]>=2,a[1]<36&&b[1]>=36,a[2]<40&&b[2]>=40,a[3]<36&&b[3]>=36,a[4]>=65&&b[4]<65,a[5]<42&&b[5]>=42},
                new[]{a[0]>=2&&b[0]<2,a[1]>=36&&b[1]<36,a[2]>=40&&b[2]<40,a[3]>=36&&b[3]<36,a[4]<65&&b[4]>=65,a[5]>=42&&b[5]<42},
                WheelShow.PickStamp(si * 3, null, id=="trouble"?WheelNews.Trouble:id=="healed"?WheelNews.Healed:id=="morning"?WheelNews.Morning:id=="promo"?WheelNews.Promotion:id=="demo"?WheelNews.Demotion:WheelNews.Big, id=="big"),
                Array.Empty<WheelShow.Cue>(), false);
            sb.Append($"{{\"id\":\"{id}\",\"name\":\"{name}\",\"dur\":{dur:0.00},\"stamp\":\"{sh.StampWord}\",\"frames\":[");
            int steps = 24;
            for (int k = 0; k <= steps; k++)
            {
                if (k > 0) sb.Append(',');
                var f = WheelShow.Evaluate(sh, dur * k / steps);
                sb.Append($"{{\"t\":{dur*k/steps:0.000},\"sc\":{f.Scale:0.000},\"rot\":{f.RotationDeg:0.00},\"ox\":{f.OffsetX:0.0},\"oy\":{f.OffsetY:0.0},\"pa\":{f.PaperBehindAlpha:0.00},\"st\":{(f.ShowStamp?"true":"false")},\"sp\":[");
                for (int i = 0; i < 6; i++)
                {
                    if (i > 0) sb.Append(',');
                    var sp = f.Spokes[i];
                    sb.Append($"{{\"f\":{sp.Fill:0.000},\"v\":{sp.DisplayedValue},\"d\":{sp.Delta},\"g\":{(sp.Good?"true":"false")},\"et\":{(sp.EnteringTrouble?"true":"false")},\"lt\":{(sp.LeavingTrouble?"true":"false")}}}");
                }
                sb.Append("]}");
            }
            sb.Append("]}");
        }
        sb.Append("]}");
        System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "frames.json"), sb.ToString());
    }
}
