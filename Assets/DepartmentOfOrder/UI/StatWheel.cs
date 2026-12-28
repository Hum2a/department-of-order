using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Thin drawer for the D103 six-spoke Ministry stat wheel + D104 change animations.
    // Uses Letterpress public calls + D102 Icons only; creates no textures.
    public sealed class StatWheel
    {
        readonly Icons icons;
        readonly Queue<string> recentStamps = new Queue<string>();
        WheelShow.Show activeShow;
        float showStart;

        public StatWheel(Icons icons = null) { this.icons = icons; }

        public bool Busy => activeShow != null && (Lettering.Now - showStart) < activeShow.Duration;
        public WheelShow.Show ActiveShow => activeShow;

        public void Play(Shift before, Shift after, WheelReason reason, bool reducedMotion = false)
        {
            if (after == null) return;
            if (Busy)
            {
                // Start seamlessly from whatever values are currently on screen.
                var mid = WheelShow.Evaluate(activeShow, Lettering.Now - showStart);
                var snap = new int[6];
                for (int i = 0; i < 6; i++) snap[i] = mid.Spokes[i].DisplayedValue;
                activeShow = WheelShow.Create(snap, after, reason, reducedMotion, recentStamps);
            }
            else if (before != null)
            {
                activeShow = WheelShow.Create(before, after, reason, reducedMotion, recentStamps);
            }
            showStart = Lettering.Now;
        }

        public void Finish()
        {
            if (activeShow != null) showStart = Lettering.Now - activeShow.Duration - 1f;
        }

        public void DrawShow(Letterpress ui, Shift fallback, float cx = -1f, float cy = -1f, float textScale = 1f)
        {
            if (ui == null) return;
            if (activeShow == null || !Busy) { Page(ui, fallback, null, false, cx, cy, textScale); return; }
            var frame = WheelShow.Evaluate(activeShow, Lettering.Now - showStart);
            float x = cx < 0 ? PageSpot.x : cx, y = cy < 0 ? PageSpot.y : cy;

            // Torn backing flash behind the wheel during slap/settle (never full-screen flash).
            if (frame.PaperBehindAlpha > 0.05f)
            {
                ui.Poly(Letterpress.Red, x - 122, y - 98, x + 124, y - 108, x + 114, y + 110, x - 118, y + 102);
            }

            Page(ui, fallback, null, false, x + frame.OffsetX, y + frame.OffsetY, textScale);

            // Paper tags (+6 / -4 with cut-paper triangle arrow) and trouble indicators
            float r = 64f * frame.Scale;
            for (int i = 0; i < 6; i++)
            {
                var sf = frame.Spokes[i];
                if (!sf.Changed || sf.TagAlpha <= 0.05f) continue;
                float rad = (-93f + i * 60f) * Mathf.Deg2Rad;
                float tx = x + Mathf.Cos(rad) * (r + 54f);
                float ty = y + Mathf.Sin(rad) * (r + 54f) + sf.TagLift;
                string bg = sf.Good ? "17594d" : Letterpress.Red;
                ui.Box(tx - 32, ty - 11, 64, 22, Letterpress.Base);
                ui.Box(tx - 30, ty - 9, 60, 18, bg);
                // Cut-paper triangle arrow so up/down differ by shape & direction, never colour alone.
                if (sf.Delta > 0)
                    ui.Poly(Letterpress.Cream, tx - 22, ty + 4, tx - 17, ty - 5, tx - 12, ty + 4);
                else
                    ui.Poly(Letterpress.Cream, tx - 22, ty - 4, tx - 17, ty + 5, tx - 12, ty - 4);
                ui.Type(sf.TagText, tx - 10, ty - 9, 38, 18, Letterpress.ScaleCaption, Letterpress.Cream, true, true);
            }

            if (frame.ShowStamp && !string.IsNullOrEmpty(frame.StampWord))
            {
                ui.Box(x - 84, y - 134, 168, 30, Letterpress.Base);
                ui.Box(x - 81, y - 131, 162, 24, Letterpress.Red);
                ui.Type(frame.StampWord, x - 80, y - 130, 160, 22, Letterpress.ScaleCaption, Letterpress.Cream, true, true);
            }
        }

        // Recommended page positions (1280x720) — clears right-side picture (x>=980) and options (y>=368).
        public static readonly Vector2 BadgeSpot = new Vector2(1214f, 650f);
        public static readonly Vector2 PageSpot = new Vector2(1148f, 540f); // Layout A: bottom-right safe dock
        public static readonly Vector2 FullSpot = new Vector2(440f, 368f);

        public void Badge(Letterpress ui, Shift s, float cx = -1f, float cy = -1f)
        {
            if (ui == null || s == null) return;
            var p = WheelPlan.Build(s, WheelSize.Badge, cx < 0 ? BadgeSpot.x : cx, cy < 0 ? BadgeSpot.y : cy);
            DrawWheel(ui, p, null);
        }

        public void Page(Letterpress ui, Shift s, ChoiceImpact? impact = null, bool locked = false,
                         float cx = -1f, float cy = -1f, float textScale = 1f)
        {
            if (ui == null || s == null) return;
            var p = WheelPlan.Build(s, WheelSize.Page, cx < 0 ? PageSpot.x : cx, cy < 0 ? PageSpot.y : cy,
                                    impact, locked, textScale);
            DrawWheel(ui, p, null);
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
            DrawWheel(ui, p, morning);

            // Right-hand dry report panel: 6 measures + comments + patrons + delta since morning.
            float rx = 740f, ry = 128f;
            ui.Box(rx, ry, 456, 466, Letterpress.Base);
            ui.Box(rx + 4, ry + 4, 448, 458, Letterpress.Cream);
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float y = ry + 18 + i * 64;
                if (icons != null) icons.Draw(ui, sp.IconId, rx + 14, y + 6, 30, IconMode.Still);
                string tag = sp.Trouble ? " [TROUBLE]" : "";
                string dMorning = morning != null ? FormatDelta(WheelPlan.RawValue(s, i) - WheelPlan.RawValue(morning, i)) : "";
                ui.Type($"{sp.Name}  {sp.NumberText}{dMorning}{tag}", rx + 52, y, 386, 22,
                        Letterpress.ScaleLabel, sp.Trouble ? Letterpress.Red : Letterpress.Base, true);
                ui.Type(sp.Comment, rx + 52, y + 22, 386, 32,
                        Letterpress.ScaleCaption, Letterpress.Dim, false);
            }

            // Three patrons row at bottom of report card
            ui.Box(rx + 14, ry + 408, 428, 2, Letterpress.Base);
            ui.Type($"Ceremony {s.Ceremony}   Works {s.Works}   Ledger {s.Ledger}",
                    rx + 18, ry + 418, 420, 28, Letterpress.ScaleNumber, Letterpress.Base, true, true);
            ui.Type(WheelPlan.Describe(p), 74, 622, 1130, 26, Letterpress.ScaleCaption, Letterpress.Dim, false, true);
        }

        void DrawWheel(Letterpress ui, WheelPlan.Plan p, Shift morning)
        {
            float cx = p.Cx, cy = p.Cy, r = p.Radius;

            // Paper backing plate with hard offset shadow
            float pad = p.Size == WheelSize.Badge ? 44f : (p.Size == WheelSize.Page ? 106f : 236f);
            ui.Box(cx - pad + 5, cy - pad + 6, pad * 2f, pad * 2f, Letterpress.Base);
            ui.Box(cx - pad - 2, cy - pad - 2, pad * 2f + 4, pad * 2f + 4, Letterpress.Base);
            ui.Box(cx - pad, cy - pad, pad * 2f, pad * 2f, Letterpress.Cream);

            // Outer hexagon ring
            float[] outerPts = new float[12];
            float[] troublePts = new float[12];
            float[] valuePts = new float[12];
            float[] prevPts = new float[12];
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float rad = sp.AngleDeg * Mathf.Deg2Rad;
                outerPts[i * 2] = cx + Mathf.Cos(rad) * r;
                outerPts[i * 2 + 1] = cy + Mathf.Sin(rad) * r;
                troublePts[i * 2] = cx + sp.Tx;
                troublePts[i * 2 + 1] = cy + sp.Ty;
                valuePts[i * 2] = cx + sp.X;
                valuePts[i * 2 + 1] = cy + sp.Y;
                prevPts[i * 2] = cx + sp.Px;
                prevPts[i * 2 + 1] = cy + sp.Py;
            }

            ui.Poly(Letterpress.Dim, outerPts);
            // Trouble band (darker red-brown hatch ring inside)
            ui.Poly("c4291c33", troublePts);

            // Value fill polygon — shifts colour if any spoke in trouble, plus explicit marks (never colour alone)
            string fillCol = p.TroubleCount > 0 ? "c4291cc8" : "17594dc8";
            ui.Poly(fillCol, valuePts);

            // Spoke axes & trouble notch ticks
            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float ox = outerPts[i * 2], oy = outerPts[i * 2 + 1];
                DrawSegment(ui, cx, cy, ox, oy, p.Size == WheelSize.Badge ? 1.5f : 2f, Letterpress.Base);
                if (sp.Trouble)
                {
                    ui.Box(cx + sp.X - 5, cy + sp.Y - 5, 10, 10, Letterpress.Red);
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

            // Icons & numbers (skip numbers on Badge)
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
                    ui.Type(lbl, cx + sp.Lx, cy + sp.Ly, sp.Lw, sp.Lh,
                            p.Size == WheelSize.Full ? Letterpress.ScaleLabel : Letterpress.ScaleCaption,
                            sp.Trouble ? Letterpress.Red : Letterpress.Base, true, true);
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
