using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Thin drawer for D102 animated Ministry icons (Resources/Icons.json).
    // Uses Letterpress public calls only; creates no new textures.
    public sealed class Icons
    {
        [Serializable] public sealed class Set { public IconDef[] icons; }
        [Serializable] public sealed class IconDef
        {
            public string id, group, name, joke;
            public float size = 64f, idleDuration = 2.4f, hitDuration = 0.3f;
            public ShapeOp[] shapes;
            public IconMotion.Keyframe[] idle;
            public IconMotion.Keyframe[] hit;
        }
        [Serializable] public sealed class ShapeOp
        {
            public string t, c, part;
            public float x, y, w, h, rx, ry, lean, rot;
            public float[] p;
        }

        readonly Dictionary<string, IconDef> byId = new Dictionary<string, IconDef>(StringComparer.Ordinal);
        static readonly Vector2[] ovalScratch = new Vector2[12];

        public static Icons Load()
        {
            var res = new Icons();
            var asset = Resources.Load<TextAsset>("Icons");
            if (!asset) return res;
            var set = JsonUtility.FromJson<Set>(asset.text);
            if (set?.icons == null) return res;
            for (int i = 0; i < set.icons.Length; i++)
            {
                var def = set.icons[i];
                if (!string.IsNullOrEmpty(def?.id))
                    res.byId[def.id] = def;
            }
            return res;
        }

        public bool TryGet(string id, out IconDef def) => byId.TryGetValue(id ?? "", out def);
        public IEnumerable<IconDef> All => byId.Values;

        public void Draw(Letterpress ui, string id, float x, float y, float size,
                         IconMode mode = IconMode.Idle, float time = -1f, string flat = null)
        {
            if (ui == null || !byId.TryGetValue(id ?? "", out var def) || def.shapes == null) return;
            if (ui.still) mode = IconMode.Still;
            float t = time >= 0f ? time : Lettering.Now;
            float s = size / (def.size > 0f ? def.size : 64f);
            float dur = mode == IconMode.Hit ? def.hitDuration : def.idleDuration;
            var keys = mode == IconMode.Hit ? def.hit : def.idle;
            var poses = IconMotion.EvaluateAll(keys, dur, t, mode);

            for (int i = 0; i < def.shapes.Length; i++)
            {
                var op = def.shapes[i];
                if (op == null || string.IsNullOrEmpty(op.c)) continue;
                var pose = (!string.IsNullOrEmpty(op.part) && poses.TryGetValue(op.part, out var p)) ? p : IconMotion.PartPose.Rest;
                string color = flat ?? op.c;

                float dx = pose.Dx * s, dy = pose.Dy * s;
                switch (op.t)
                {
                    case "rect":
                        {
                            float w = op.w * s * pose.Sx, h = op.h * s * pose.Sy;
                            float cx = x + (op.x + op.w * 0.5f) * s + dx;
                            float cy = y + (op.y + op.h * 0.5f) * s + dy;
                            var rt = ui.Box(cx - w * 0.5f, cy - h * 0.5f, w, h, color);
                            if (Mathf.Abs(pose.Rot) > 0.05f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.Rot);
                            break;
                        }
                    case "slab":
                        {
                            float w = op.w * s * pose.Sx, h = op.h * s * pose.Sy;
                            float cx = x + (op.x + op.w * 0.5f) * s + dx;
                            float cy = y + (op.y + op.h * 0.5f) * s + dy;
                            var rt = ui.Slab(cx - w * 0.5f, cy - h * 0.5f, w, h, color, op.lean * s);
                            if (Mathf.Abs(pose.Rot) > 0.05f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.Rot);
                            break;
                        }
                    case "poly":
                        {
                            if (op.p == null || op.p.Length < 6) break;
                            float cx = 0f, cy = 0f;
                            int n = op.p.Length / 2;
                            for (int k = 0; k < op.p.Length; k += 2) { cx += op.p[k]; cy += op.p[k + 1]; }
                            cx /= n; cy /= n;
                            float rad = -pose.Rot * Mathf.Deg2Rad;
                            float cs = Mathf.Cos(rad), sn = Mathf.Sin(rad);
                            float[] pts = new float[op.p.Length];
                            for (int k = 0; k < op.p.Length; k += 2)
                            {
                                float lx = (op.p[k] - cx) * pose.Sx;
                                float ly = (op.p[k + 1] - cy) * pose.Sy;
                                float rx = lx * cs - ly * sn;
                                float ry = lx * sn + ly * cs;
                                pts[k] = x + (cx + rx) * s + dx;
                                pts[k + 1] = y + (cy + ry) * s + dy;
                            }
                            ui.Poly(color, pts);
                            break;
                        }
                    case "oval":
                        {
                            float cx = x + op.x * s + dx, cy = y + op.y * s + dy;
                            float rx = op.rx * s * pose.Sx, ry = op.ry * s * pose.Sy;
                            for (int k = 0; k < ovalScratch.Length; k++)
                            {
                                float a = k * Mathf.PI * 2f / ovalScratch.Length;
                                ovalScratch[k] = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
                            }
                            var rt = ui.Shape(cx - rx, cy - ry, rx * 2f, ry * 2f, color, ovalScratch);
                            if (Mathf.Abs(pose.Rot) > 0.05f && rt) rt.localRotation = Quaternion.Euler(0, 0, -pose.Rot);
                            break;
                        }
                }
            }
        }
    }
}
