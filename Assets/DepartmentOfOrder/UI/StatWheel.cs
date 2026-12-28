using System;
using UnityEngine;

namespace Veyr
{
    // Thin drawer for the D103 six-spoke Ministry Brass & Seal Dial (Design A chosen).
    // Uses Letterpress public calls + D102 Icons only; creates no textures.
    public sealed class StatWheel
    {
        readonly Icons icons;
        public StatWheel(Icons icons = null) { this.icons = icons; }

        // Recommended page positions (1280x720) — clears right-side case picture and Flow.cs choices (x 100..1005).
        public static readonly Vector2 BadgeSpot = new Vector2(1214f, 650f);
        public static readonly Vector2 PageSpot = new Vector2(1144f, 548f);
        public static readonly Vector2 FullSpot = new Vector2(400f, 368f);

        public void Badge(Letterpress ui, Shift s, float cx = -1f, float cy = -1f)
        {
            if (ui == null || s == null) return;
            var p = WheelPlan.Build(s, WheelSize.Badge, cx < 0 ? BadgeSpot.x : cx, cy < 0 ? BadgeSpot.y : cy);
            DrawDial(ui, p);
        }

        public void Page(Letterpress ui, Shift s, ChoiceImpact? impact = null, bool locked = false,
                         float cx = -1f, float cy = -1f, float textScale = 1f)
        {
            if (ui == null || s == null) return;
            var p = WheelPlan.Build(s, WheelSize.Page, cx < 0 ? PageSpot.x : cx, cy < 0 ? PageSpot.y : cy,
                                    impact, locked, textScale);
            DrawDial(ui, p);
        }

        public void Full(Letterpress ui, Shift s, Shift morning = null, ChoiceImpact? impact = null,
                         bool locked = false, float textScale = 1f)
        {
            if (ui == null || s == null) return;
            ui.Backdrop();
            ui.Sheet(48, 42, 1184, 636, Letterpress.Cream);
            ui.Box(68, 58, 1144, 48, Letterpress.Base);
            ui.Headline("CITY LEDGER / DAY " + s.Day + " / " + s.Rank.ToUpperInvariant(),
                        86, 66, 900, 34, 24, Letterpress.Cream);

            var p = WheelPlan.Build(s, WheelSize.Full, FullSpot.x, FullSpot.y, impact, locked, textScale);
            DrawDial(ui, p);

            float rx = 716f, ry = 128f;
            ui.Box(rx, ry, 480, 466, Letterpress.Base);
            ui.Box(rx + 4, ry + 4, 472, 458, Letterpress.Cream);
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float y = ry + 18 + i * 64;
                if (icons != null) icons.Draw(ui, sp.IconId, rx + 14, y + 6, 30, IconMode.Still);
                string tag = sp.Trouble ? " [TROUBLE]" : "";
                string dMorning = morning != null ? FormatDelta(WheelPlan.RawValue(s, i) - WheelPlan.RawValue(morning, i)) : "";
                ui.Type($"{sp.Name}  {sp.NumberText}{dMorning}{tag}", rx + 52, y, 408, 22,
                        Letterpress.ScaleLabel, sp.Trouble ? Letterpress.Red : Letterpress.Base, true);
                ui.Type(sp.Comment, rx + 52, y + 22, 408, 32,
                        Letterpress.ScaleCaption, Letterpress.Dim, false);
            }

            ui.Box(rx + 14, ry + 408, 452, 2, Letterpress.Base);
            ui.Type($"Ceremony {s.Ceremony}   Works {s.Works}   Ledger {s.Ledger}",
                    rx + 18, ry + 418, 444, 28, Letterpress.ScaleNumber, Letterpress.Base, true, true);
            ui.Type(WheelPlan.Describe(p), 74, 622, 1130, 26, Letterpress.ScaleCaption, Letterpress.Dim, false, true);
        }

        // Design A: Octagonal dented Brass & Seal Dial with rivets, concentric rings, and crooked inspection tab.
        void DrawDial(Letterpress ui, WheelPlan.Plan p)
        {
            float cx = p.Cx, cy = p.Cy, r = p.Radius, pad = p.CardHalf;
            float bevel = pad * 0.14f;
            float[] Oct(float ox, float oy, float half, float cut) => new[] {
                ox - half + cut, oy - half,  ox + half - cut, oy - half,
                ox + half, oy - half + cut,  ox + half, oy + half - cut,
                ox + half - cut, oy + half,  ox - half + cut, oy + half,
                ox - half, oy + half - cut,  ox - half, oy - half + cut
            };

            // Hard offset shadow -> Black ink rim -> Brass bezel -> Cream dial face
            ui.Poly(Letterpress.Base, Oct(cx + 5, cy + 6, pad, bevel));
            ui.Poly(Letterpress.Base, Oct(cx, cy, pad + 1, bevel));
            ui.Poly(Letterpress.Gold, Oct(cx, cy, pad - 4, bevel * 0.9f));
            ui.Poly(Letterpress.Cream, Oct(cx, cy, pad - 10, bevel * 0.8f));

            // Four tiny brass corner rivets (never look like buttons)
            if (p.Size != WheelSize.Badge)
            {
                float rv = pad - 16f;
                foreach (var (dx, dy) in new[] { (-rv + 12, -rv + 12), (rv - 12, -rv + 12), (rv - 12, rv - 12), (-rv + 12, rv - 12) })
                {
                    ui.Box(cx + dx - 3, cy + dy - 3, 6, 6, Letterpress.Base);
                    ui.Box(cx + dx - 1.5f, cy + dy - 1.5f, 3, 3, Letterpress.Gold);
                }
            }

            // Hex rings: outer (100), mid (65), trouble band
            float[] outerPts = new float[12], midPts = new float[12], troublePts = new float[12];
            float[] valuePts = new float[12], prevPts = new float[12];
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float rad = sp.AngleDeg * Mathf.Deg2Rad;
                outerPts[i * 2] = cx + Mathf.Cos(rad) * r;
                outerPts[i * 2 + 1] = cy + Mathf.Sin(rad) * r;
                float mr = r * WheelPlan.VisualRadius(0.65f);
                midPts[i * 2] = cx + Mathf.Cos(rad) * mr;
                midPts[i * 2 + 1] = cy + Mathf.Sin(rad) * mr;
                troublePts[i * 2] = cx + sp.Tx;
                troublePts[i * 2 + 1] = cy + sp.Ty;
                valuePts[i * 2] = cx + sp.X;
                valuePts[i * 2 + 1] = cy + sp.Y;
                prevPts[i * 2] = cx + sp.Px;
                prevPts[i * 2 + 1] = cy + sp.Py;
            }

            ui.Poly(Letterpress.Dim, outerPts);
            ui.Poly("343a40", midPts);
            ui.Poly("c4291c33", troublePts);

            // Calm teal fill by default; whole wheel turns alert red ONLY when 3+ spokes are in trouble.
            string fillCol = p.WholeAlert ? "c4291cc8" : "17594dc8";
            ui.Poly(fillCol, valuePts);

            // Individual spoke axes & trouble markers (red ONLY on troubled spoke)
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float ox = outerPts[i * 2], oy = outerPts[i * 2 + 1];
                DrawSegment(ui, cx, cy, ox, oy, sp.Trouble ? 3f : 1.8f, sp.Trouble ? Letterpress.Red : Letterpress.Base);
                if (sp.Trouble)
                {
                    ui.Box(cx + sp.X - 5.5f, cy + sp.Y - 5.5f, 11, 11, Letterpress.Red);
                    ui.Box(cx + sp.X - 2, cy + sp.Y - 2, 4, 4, Letterpress.Cream);
                }
                else
                {
                    ui.Box(cx + sp.X - 3, cy + sp.Y - 3, 6, 6, Letterpress.Gold);
                }
            }

            // Option impact preview overlay (dashed segments)
            if (p.HasPreview)
            {
                string pCol = p.PreviewLocked ? Letterpress.Muted : Letterpress.Gold;
                for (int i = 0; i < 6; i++)
                {
                    int j = (i + 1) % 6;
                    DrawDashed(ui, prevPts[i * 2], prevPts[i * 2 + 1], prevPts[j * 2], prevPts[j * 2 + 1], 2.5f, pCol);
                }
            }

            // High-contrast number pills + icons (skip numbers on Badge)
            if (p.Size != WheelSize.Badge)
            {
                for (int i = 0; i < 6; i++)
                {
                    var sp = p.Spokes[i];
                    if (icons != null)
                        icons.Draw(ui, sp.IconId, cx + sp.Ix - p.IconSize * 0.5f, cy + sp.Iy - p.IconSize * 0.5f,
                                   p.IconSize, sp.Trouble ? IconMode.Idle : IconMode.Still);
                    string lbl = p.Size == WheelSize.Full ? $"{sp.Name} {sp.NumberText}" : sp.NumberText;
                    if (sp.Trouble && p.Size == WheelSize.Page) lbl += "!";
                    // Crisp dark pill for troubled spokes so numbers never blend into cream
                    if (sp.Trouble)
                    {
                        ui.Box(cx + sp.Lx, cy + sp.Ly, sp.Lw, sp.Lh, Letterpress.Red);
                        ui.Type(lbl, cx + sp.Lx, cy + sp.Ly, sp.Lw, sp.Lh,
                                p.Size == WheelSize.Full ? Letterpress.ScaleLabel : Letterpress.ScaleCaption,
                                Letterpress.Cream, true, true);
                    }
                    else
                    {
                        ui.Type(lbl, cx + sp.Lx, cy + sp.Ly, sp.Lw, sp.Lh,
                                p.Size == WheelSize.Full ? Letterpress.ScaleLabel : Letterpress.ScaleCaption,
                                Letterpress.Base, true, true);
                    }
                }
            }
        }

        static string FormatDelta(int d) => d == 0 ? "" : (d > 0 ? $" (+{d})" : $" ({d})");

        static void DrawSegment(Letterpress ui, float x1, float y1, float x2, float y2, float thick, string col)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 1f) return;
            float nx = -dy / len * (thick * 0.5f), ny = dx / len * (thick * 0.5f);
            ui.Poly(col, x1 + nx, y1 + ny, x2 + nx, y2 + ny, x2 - nx, y2 - ny, x1 - nx, y1 - ny);
        }

        static void DrawDashed(Letterpress ui, float x1, float y1, float x2, float y2, float thick, string col)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            int steps = Mathf.Max(2, Mathf.FloorToInt(len / 9f));
            for (int i = 0; i < steps; i += 2)
            {
                float t0 = (float)i / steps, t1 = Mathf.Min(1f, (float)(i + 1) / steps);
                DrawSegment(ui, x1 + dx * t0, y1 + dy * t0, x1 + dx * t1, y1 + dy * t1, thick, col);
            }
        }
    }
}
