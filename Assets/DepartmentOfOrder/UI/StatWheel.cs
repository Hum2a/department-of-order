using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Thin drawer for the D103 six-spoke Ministry Brass & Seal Dial + D104 real-frame animations.
    // DrawShow reads EVERY field of WheelShow.Frame & SpokeFrame directly (never calls Page() during playback).
    public sealed class StatWheel
    {
        readonly Icons icons;
        readonly Queue<string> recentStamps = new Queue<string>();
        WheelShow.Show activeShow;
        float showStart;

        public StatWheel(Icons icons = null) { this.icons = icons; }

        public bool Busy => activeShow != null && (Lettering.Now - showStart) < activeShow.Duration;
        public WheelShow.Show ActiveShow => activeShow;

        public static readonly Vector2 BadgeSpot = new Vector2(1214f, 650f);
        public static readonly Vector2 PageSpot = new Vector2(1144f, 548f);
        public static readonly Vector2 FullSpot = new Vector2(400f, 368f);

        public void Play(Shift before, Shift after, WheelReason reason, bool reducedMotion = false)
        {
            if (after == null) return;
            if (Busy)
            {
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

        public void Badge(Letterpress ui, Shift s, float cx = -1f, float cy = -1f)
        {
            if (ui == null || s == null) return;
            DrawDial(ui, WheelPlan.Build(s, WheelSize.Badge, cx < 0 ? BadgeSpot.x : cx, cy < 0 ? BadgeSpot.y : cy), null);
        }

        public void Page(Letterpress ui, Shift s, ChoiceImpact? impact = null, bool locked = false,
                         float cx = -1f, float cy = -1f, float textScale = 1f)
        {
            if (ui == null || s == null) return;
            DrawDial(ui, WheelPlan.Build(s, WheelSize.Page, cx < 0 ? PageSpot.x : cx, cy < 0 ? PageSpot.y : cy,
                                         impact, locked, textScale), null);
        }

        // Draws the REAL WheelShow.Frame: scale, rotation, offset, per-spoke Fill, DisplayedValue,
        // IconHitTime, torn spoke strips, crooked beige plasters, and shouted rubber stamp.
        public void DrawShow(Letterpress ui, Shift fallback, float cx = -1f, float cy = -1f, float textScale = 1f)
        {
            if (ui == null) return;
            if (activeShow == null || !Busy) { Page(ui, fallback, null, false, cx, cy, textScale); return; }
            var frame = WheelShow.Evaluate(activeShow, Lettering.Now - showStart);
            float x = (cx < 0 ? PageSpot.x : cx) + frame.OffsetX;
            float y = (cy < 0 ? PageSpot.y : cy) + frame.OffsetY;

            // Torn backing burst behind the wheel during slap/settle (never full-screen flash).
            if (frame.PaperBehindAlpha > 0.05f)
            {
                string burstCol = activeShow.News == WheelNews.Promotion ? Letterpress.Gold : Letterpress.Red;
                ui.Poly(burstCol, x - 138 * frame.Scale, y - 112 * frame.Scale,
                                  x + 142 * frame.Scale, y - 124 * frame.Scale,
                                  x + 132 * frame.Scale, y + 126 * frame.Scale,
                                  x - 134 * frame.Scale, y + 116 * frame.Scale);
            }

            var basePlan = WheelPlan.Build(fallback, WheelSize.Page, x, y, null, false, textScale);
            DrawDial(ui, basePlan, frame);

            // Paper tags (+6 / -4) with cut-paper triangle arrow (shape + direction, never colour alone)
            float r = basePlan.Radius * frame.Scale;
            for (int i = 0; i < 6; i++)
            {
                var sf = frame.Spokes[i];
                if (!sf.Changed || sf.TagAlpha <= 0.05f) continue;
                float rad = (-90f + frame.RotationDeg + i * 60f) * Mathf.Deg2Rad;
                float tx = x + Mathf.Cos(rad) * (r + 58f);
                float ty = y + Mathf.Sin(rad) * (r + 58f) + sf.TagLift;
                string bg = sf.Good ? "17594d" : Letterpress.Red;
                ui.Box(tx - 32, ty - 11, 64, 22, Letterpress.Base);
                ui.Box(tx - 30, ty - 9, 60, 18, bg);
                if (sf.Delta > 0)
                    ui.Poly(Letterpress.Cream, tx - 22, ty + 4, tx - 17, ty - 5, tx - 12, ty + 4);
                else
                    ui.Poly(Letterpress.Cream, tx - 22, ty - 4, tx - 17, ty + 5, tx - 12, ty - 4);
                ui.Type(sf.TagText, tx - 10, ty - 9, 38, 18, Letterpress.ScaleCaption, Letterpress.Cream, true, true);
            }

            if (frame.ShowStamp && !string.IsNullOrEmpty(frame.StampWord))
            {
                ui.Box(x - 94, y - 156, 188, 34, Letterpress.Base);
                ui.Box(x - 90, y - 152, 180, 26, activeShow.News == WheelNews.Promotion ? Letterpress.Gold : Letterpress.Red);
                ui.Type(frame.StampWord, x - 88, y - 151, 176, 24, Letterpress.ScaleLabel,
                        activeShow.News == WheelNews.Promotion ? Letterpress.Base : Letterpress.Cream, true, true);
            }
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
            DrawDial(ui, p, null);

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

        void DrawDial(Letterpress ui, WheelPlan.Plan p, WheelShow.Frame? anim)
        {
            float scale = anim.HasValue ? anim.Value.Scale : 1f;
            float rotDeg = anim.HasValue ? anim.Value.RotationDeg : -3f;
            float cx = p.Cx, cy = p.Cy, r = p.Radius * scale, pad = p.CardHalf * scale;
            float bevel = pad * 0.14f;

            float[] Oct(float ox, float oy, float half, float cut) => new[] {
                ox - half + cut, oy - half,  ox + half - cut, oy - half,
                ox + half, oy - half + cut,  ox + half, oy + half - cut,
                ox + half - cut, oy + half,  ox - half + cut, oy + half,
                ox - half, oy + half - cut,  ox - half, oy - half + cut
            };

            ui.Poly(Letterpress.Base, Oct(cx + 5, cy + 6, pad, bevel));
            ui.Poly(Letterpress.Base, Oct(cx, cy, pad + 1, bevel));
            ui.Poly(Letterpress.Gold, Oct(cx, cy, pad - 4, bevel * 0.9f));
            ui.Poly(Letterpress.Cream, Oct(cx, cy, pad - 10, bevel * 0.8f));

            float[] outerPts = new float[12], midPts = new float[12], troublePts = new float[12];
            float[] valuePts = new float[12], prevPts = new float[12];
            int troubleNow = 0;

            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                float rad = (-90f + rotDeg + i * 60f) * Mathf.Deg2Rad;
                float cs = Mathf.Cos(rad), sn = Mathf.Sin(rad);
                float fill = anim.HasValue ? anim.Value.Spokes[i].Fill : sp.Fill;
                int val = anim.HasValue ? anim.Value.Spokes[i].DisplayedValue : sp.Value;
                if (WheelPlan.InTrouble(i, val)) troubleNow++;

                outerPts[i * 2] = cx + cs * r; outerPts[i * 2 + 1] = cy + sn * r;
                float mr = r * WheelPlan.VisualRadius(0.65f);
                midPts[i * 2] = cx + cs * mr; midPts[i * 2 + 1] = cy + sn * mr;
                float tr = r * WheelPlan.VisualRadius(WheelPlan.TroubleFill(i));
                troublePts[i * 2] = cx + cs * tr; troublePts[i * 2 + 1] = cy + sn * tr;
                float vr = r * WheelPlan.VisualRadius(fill);
                valuePts[i * 2] = cx + cs * vr; valuePts[i * 2 + 1] = cy + sn * vr;
                prevPts[i * 2] = cx + sp.Px * scale; prevPts[i * 2 + 1] = cy + sp.Py * scale;
            }

            ui.Poly(Letterpress.Dim, outerPts);
            ui.Poly("343a40", midPts);
            ui.Poly("c4291c33", troublePts);
            ui.Poly(troubleNow >= 3 ? "c4291cc8" : "17594dc8", valuePts);

            for (int i = 0; i < 6; i++)
            {
                var sp = p.Spokes[i];
                bool enterT = anim.HasValue && anim.Value.Spokes[i].EnteringTrouble;
                bool leaveT = anim.HasValue && anim.Value.Spokes[i].LeavingTrouble;
                int val = anim.HasValue ? anim.Value.Spokes[i].DisplayedValue : sp.Value;
                bool trb = WheelPlan.InTrouble(i, val);
                float vx = valuePts[i * 2], vy = valuePts[i * 2 + 1];

                DrawSegment(ui, cx, cy, outerPts[i * 2], outerPts[i * 2 + 1], trb ? 3f : 1.8f, trb ? Letterpress.Red : Letterpress.Base);
                if (enterT)
                {
                    // Jagged torn spoke strip when entering trouble
                    ui.Poly(Letterpress.Red, vx - 12, vy - 6, vx, vy + 9, vx + 14, vy - 7, vx + 4, vy + 10);
                }
                else if (leaveT)
                {
                    // Crooked beige paper plaster when leaving trouble
                    ui.Slab(vx - 14, vy - 6, 28, 12, "d9c49c", 4f);
                    ui.Box(vx - 5, vy - 3, 10, 6, Letterpress.Cream);
                }
                else if (trb)
                {
                    ui.Box(vx - 5.5f, vy - 5.5f, 11, 11, Letterpress.Red);
                    ui.Box(vx - 2, vy - 2, 4, 4, Letterpress.Cream);
                }
                else
                {
                    ui.Box(vx - 3, vy - 3, 6, 6, Letterpress.Gold);
                }
            }

            if (p.HasPreview && !anim.HasValue)
            {
                string pCol = p.PreviewLocked ? Letterpress.Muted : Letterpress.Gold;
                for (int i = 0; i < 6; i++)
                {
                    int j = (i + 1) % 6;
                    DrawDashed(ui, prevPts[i * 2], prevPts[i * 2 + 1], prevPts[j * 2], prevPts[j * 2 + 1], 2.5f, pCol);
                }
            }

            if (p.Size != WheelSize.Badge)
            {
                for (int i = 0; i < 6; i++)
                {
                    var sp = p.Spokes[i];
                    float hitT = anim.HasValue ? anim.Value.Spokes[i].IconHitTime : -1f;
                    int val = anim.HasValue ? anim.Value.Spokes[i].DisplayedValue : sp.Value;
                    bool trb = WheelPlan.InTrouble(i, val);
                    if (icons != null)
                        icons.Draw(ui, sp.IconId, cx + sp.Ix * scale - p.IconSize * 0.5f, cy + sp.Iy * scale - p.IconSize * 0.5f,
                                   p.IconSize, hitT >= 0f ? IconMode.Hit : (trb ? IconMode.Idle : IconMode.Still), hitT >= 0f ? hitT : -1f);
                    string num = (i == 0 && val > 14) ? $"{val}+" : val.ToString();
                    string lbl = p.Size == WheelSize.Full ? $"{sp.Name} {num}" : num + (trb ? "!" : "");
                    float lx = cx + sp.Lx * scale, ly = cy + sp.Ly * scale, lw = sp.Lw * scale, lh = sp.Lh * scale;
                    if (trb) ui.Box(lx, ly, lw, lh, Letterpress.Red);
                    ui.Type(lbl, lx, ly, lw, lh, p.Size == WheelSize.Full ? Letterpress.ScaleLabel : Letterpress.ScaleCaption,
                            trb ? Letterpress.Cream : Letterpress.Base, true, true);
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
