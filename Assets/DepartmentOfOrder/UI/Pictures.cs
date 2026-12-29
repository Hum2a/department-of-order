using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Draws flat cut-paper case posters loaded from Resources/Pictures.json through Letterpress.
    // Cards without an entry render identically to plain dossiers.
    public sealed class Pictures
    {
        [Serializable] public sealed class Deck { public CardPicture[] pictures; }
        [Serializable] public sealed class CardPicture
        {
            public string id, title, ward, layout, evidence, bg, border;
            public int day;
            public float width, height;
            public DrawOp[] shapes;
            public FiledState[] states;
        }
        [Serializable] public sealed class FiledState
        {
            public int option;
            public string tag;
            public DrawOp[] shapes;
        }
        [Serializable] public sealed class DrawOp
        {
            public string t, c, s;
            public float x, y, w, h, rx, ry, lean, rot;
            public int px;
            public bool center;
            public float[] p;
        }

        readonly Dictionary<string, CardPicture> byId = new Dictionary<string, CardPicture>();
        static readonly Vector2[] ovalScratch = new Vector2[16];

        public static Pictures Load()
        {
            var res = new Pictures();
            var asset = Resources.Load<TextAsset>("Pictures");
            if (!asset) return res;
            var deck = JsonUtility.FromJson<Deck>(asset.text);
            if (deck?.pictures == null) return res;
            foreach (var pic in deck.pictures)
                if (!string.IsNullOrEmpty(pic?.id))
                    res.byId[pic.id] = pic;
            return res;
        }

        public bool TryGet(string id, out CardPicture pic) => byId.TryGetValue(id ?? "", out pic);

        const float Foot = 376;
        public static Vector2 Place(CardPicture pic, bool stamped, out float scale)
        {
            if (stamped)
            {
                // Filed state is the hero after the headline: at least 2.5x old width.
                if (pic.layout == "left-margin")
                {
                    scale = 1.48f;
                    return new Vector2(822, 180);
                }
                float maxW = 450f, maxH = 264f;
                scale = Mathf.Min(maxW / pic.width, maxH / pic.height);
                return new Vector2(1098 - pic.width * scale, 186);
            }
            // While choosing, the sheet shifts left. Pictures stand beside it and end above the stat wheel.
            if (pic.layout == "left-margin")
            {
                scale = 1.38f;
                return new Vector2(1078, Mathf.Min(174, Foot - pic.height * scale));
            }
            float cScale = Mathf.Max(1.52f * (pic.width > 180 ? 0.78f : 0.92f), 268f / pic.width);
            scale = Mathf.Min(cScale, 286f / pic.width, 200f / pic.height);
            float x = 1266 - pic.width * scale;
            switch (pic.layout)
            {
                case "right-plate":      return new Vector2(x, 198);
                case "pinned-corner":    return new Vector2(x, 128);
                case "top-right-stamp":  return new Vector2(x, 86);
                default:                 return new Vector2(x, 198);
            }
        }

        public void Draw(Letterpress ui, CardPicture pic, bool stamped, int option = -1, bool calm = false)
        {
            if (pic == null) return;
            var at = Place(pic, stamped, out float scale);
            float w = pic.width * scale, h = pic.height * scale;
            float x0 = Mathf.Clamp(at.x, 8, 1272 - w);
            float y0 = Mathf.Clamp(at.y, 12, 708 - h);
            int first = ui.Mark;

            // Hard offset shadow and border frame in the dossier's own cut-paper language.
            ui.Box(x0 + 6, y0 + 7, w, h, Letterpress.Base);
            ui.Box(x0 - 3, y0 - 3, w + 6, h + 6, string.IsNullOrEmpty(pic.border) ? Letterpress.Base : pic.border);
            ui.Box(x0, y0, w, h, string.IsNullOrEmpty(pic.bg) ? Letterpress.Cream : pic.bg);

            DrawOps(ui, pic.shapes, x0, y0, scale);

            if (stamped && pic.states != null && option >= 0)
            {
                for (int i = 0; i < pic.states.Length; i++)
                {
                    if (pic.states[i].option == option)
                    {
                        DrawOps(ui, pic.states[i].shapes, x0, y0, scale);
                        break;
                    }
                }
            }

            if (!calm)
                ui.Slide(first, 0, 12, Lettering.Now, 0.14f);
        }

        // Flat gives every shape one colour, for a thing not yet seen.
        public static void DrawOps(Letterpress ui, DrawOp[] ops, float ox, float oy, float s, string flat = null)
        {
            if (ops == null) return;
            for (int i = 0; i < ops.Length; i++)
            {
                var op = ops[i];
                if (op == null || string.IsNullOrEmpty(op.c)) continue;
                switch (op.t)
                {
                    case "rect":
                        ui.Box(ox + op.x * s, oy + op.y * s, op.w * s, op.h * s, flat ?? op.c);
                        break;
                    case "slab":
                        ui.Slab(ox + op.x * s, oy + op.y * s, op.w * s, op.h * s, op.c, op.lean * s);
                        break;
                    case "poly":
                        if (op.p == null || op.p.Length < 6) break;
                        float[] scaled = new float[op.p.Length];
                        for (int k = 0; k < op.p.Length; k += 2)
                        {
                            scaled[k] = ox + op.p[k] * s;
                            scaled[k + 1] = oy + op.p[k + 1] * s;
                        }
                        ui.Poly(flat ?? op.c, scaled);
                        break;
                    case "oval":
                        float cx = ox + op.x * s, cy = oy + op.y * s;
                        float rx = op.rx * s, ry = op.ry * s;
                        for (int k = 0; k < ovalScratch.Length; k++)
                        {
                            float a = k * Mathf.PI * 2f / ovalScratch.Length;
                            ovalScratch[k] = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
                        }
                        ui.Shape(cx - rx, cy - ry, rx * 2f, ry * 2f, flat ?? op.c, ovalScratch);
                        break;
                    case "text":
                        if (!string.IsNullOrEmpty(op.s))
                            ui.Type(op.s, ox + op.x * s, oy + op.y * s, op.w * s, op.h * s, Letterpress.Nearest(Mathf.Round(op.px * s)), op.c, true, op.center);
                        break;
                }
            }
        }
    }
}
