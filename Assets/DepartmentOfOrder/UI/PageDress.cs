using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Thin drawer for D109 living-page dressings (Resources/PageLife.json).
    // Uses Letterpress public calls + D102 Icons only; hides completely in High Contrast mode.
    public sealed class PageDress
    {
        readonly Dictionary<string, PageLife.PageDef> byId = new Dictionary<string, PageLife.PageDef>(StringComparer.Ordinal);
        readonly Icons icons;
        string lastJoke;

        public PageDress(Icons icons = null) { this.icons = icons; }

        public static PageDress Load(Icons icons = null)
        {
            var res = new PageDress(icons);
            var asset = Resources.Load<TextAsset>("PageLife");
            if (!asset) return res;
            var deck = JsonUtility.FromJson<PageLife.Deck>(asset.text);
            if (deck?.pages == null) return res;
            for (int i = 0; i < deck.pages.Length; i++)
                if (!string.IsNullOrEmpty(deck.pages[i]?.id))
                    res.byId[deck.pages[i].id] = deck.pages[i];
            return res;
        }

        public void Behind(Letterpress ui, string pageId, Shift s, float time = -1f) => DrawLayer(ui, pageId, s, "behind", time);
        public void Front(Letterpress ui, string pageId, Shift s, float time = -1f) => DrawLayer(ui, pageId, s, "front", time);

        void DrawLayer(Letterpress ui, string pageId, Shift s, string layer, float time)
        {
            if (ui == null || ui.contrast || !byId.TryGetValue(pageId ?? "", out var def)) return;
            int day = s != null ? s.Day : 1;
            int ord = s != null ? s.Stability : 50;
            int heat = s != null ? s.Tension : 34;
            int loy = s != null ? s.Loyalty : 45;
            float t = time >= 0f ? time : Lettering.Now;

            var props = PageLife.Pick(def, day, ord, heat, loy, lastJoke);
            int liveIdx = 0;
            for (int i = 0; i < props.Count; i++)
            {
                var pr = props[i];
                if (pr.layer != layer) continue;
                bool isLive = !string.IsNullOrEmpty(pr.motion) && pr.motion != "none";
                var pose = PageLife.Evaluate(pr, isLive ? liveIdx++ : 0, t, ui.still, ord);
                if (!string.IsNullOrEmpty(pr.joke) && layer == "front") lastJoke = pr.joke;

                float x = pr.x + pose.Dx, y = pr.y + pose.Dy;
                switch (pr.t)
                {
                    case "rect":
                        {
                            var rt = ui.Box(x, y, pr.w, pr.h, pr.c);
                            if (Mathf.Abs(pose.RotDeg) > 0.1f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.RotDeg);
                            break;
                        }
                    case "slab":
                        {
                            var rt = ui.Slab(x, y, pr.w, pr.h, pr.c, 6f);
                            if (Mathf.Abs(pose.RotDeg) > 0.1f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.RotDeg);
                            break;
                        }
                    case "oval":
                        {
                            var pts = new Vector2[16];
                            float rx = pr.w * 0.5f, ry = pr.h * 0.5f;
                            for (int k = 0; k < 16; k++)
                            {
                                float a = k * Mathf.PI * 2f / 16f;
                                pts[k] = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
                            }
                            var rt = ui.Shape(x - rx, y - ry, pr.w, pr.h, pr.c, pts);
                            if (Mathf.Abs(pose.RotDeg) > 0.1f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.RotDeg);
                            break;
                        }
                    case "poly":
                        if (pr.p != null && pr.p.Length >= 6) ui.Poly(pr.c, pr.p);
                        break;
                    case "icon":
                        if (icons != null && !string.IsNullOrEmpty(pr.icon))
                            icons.Draw(ui, pr.icon, x, y, pr.w, ui.still ? IconMode.Still : IconMode.Idle, t);
                        break;
                }
            }
        }
    }
}
