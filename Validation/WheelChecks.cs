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

        // 5. All 18 dry comments present
        for (int i = 0; i < 6; i++)
            for (int t = 0; t < 3; t++)
                Require(!string.IsNullOrWhiteSpace(WheelPlan.Comments[i, t]), $"Comment [{i},{t}] empty");

        Console.WriteLine($"PASS D103 stat wheel: 6 spokes, Heat inverted, 0 label overlaps (90%/100%/122%), 18 comments, {checkedStates} real campaign states.");
    }
}
