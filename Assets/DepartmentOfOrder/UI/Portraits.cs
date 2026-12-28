using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Draws cut-paper portraits from Resources/Portraits.json through Letterpress's public calls.
    // Bust is 150 x 180, Card 64 x 76 and Chip 34 x 34 (head only). Motion is applied to the
    // returned PortraitView with a PortraitPose from Core/PortraitMotion.cs; drawing itself only
    // happens when a page is drawn or its mood changes.
    public sealed class Portraits
    {
        [Serializable] public sealed class Deck
        {
            public int width = 160, height = 190, maxShapes = 45;
            public string[] moods, parts;
            public FrameDef[] frames;
            public PortraitDef[] portraits;
            public SpeakerDef[] publicMap;
        }
        [Serializable] public sealed class DrawOp
        {
            public string part, t, c, s;
            public float x, y, w, h, rx, ry, lean, rot;
            public int px;
            public bool center;
            public float[] p;
        }
        [Serializable] public sealed class FrameDef { public string id, bg; public DrawOp[] back, over; }
        [Serializable] public sealed class MoodDef { public string mood; public DrawOp[] shapes; }
        [Serializable] public sealed class MapDef { public string from, to; }
        [Serializable] public sealed class PortraitDef
        {
            public string id, name, kind, office, frame, habit;
            public bool faceless;
            public MoodDef[] moods;
            public MapDef[] moodMap;
            public DrawOp[] joke;
        }
        [Serializable] public sealed class SpeakerDef { public string speaker, portrait; }

        public const float BustWidth = 150f, BustHeight = 180f;
        public const float CardWidth = 64f, CardHeight = 76f;
        public const float ChipWidth = 34f, ChipHeight = 34f;

        public int Width { get; private set; } = 160;
        public int Height { get; private set; } = 190;
        public IReadOnlyList<PortraitDef> All => portraits;
        readonly List<PortraitDef> portraits = new List<PortraitDef>();
        readonly Dictionary<string, PortraitDef> byId = new Dictionary<string, PortraitDef>(StringComparer.Ordinal);
        readonly Dictionary<string, FrameDef> frames = new Dictionary<string, FrameDef>(StringComparer.Ordinal);
        readonly Dictionary<string, string> publicMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        readonly List<string> publicIds = new List<string>();

        static readonly Vector2[] ovalScratch = new Vector2[16];

        public static Portraits Load()
        {
            var res = new Portraits();
            var asset = Resources.Load<TextAsset>("Portraits");
            if (!asset) return res;
            var deck = JsonUtility.FromJson<Deck>(asset.text);
            if (deck == null) return res;
            res.Width = deck.width > 0 ? deck.width : 160;
            res.Height = deck.height > 0 ? deck.height : 190;
            if (deck.frames != null)
                foreach (var f in deck.frames)
                    if (f != null && !string.IsNullOrEmpty(f.id)) res.frames[f.id] = f;
            if (deck.portraits != null)
                foreach (var p in deck.portraits)
                    if (p != null && !string.IsNullOrEmpty(p.id) && !res.byId.ContainsKey(p.id))
                    {
                        res.portraits.Add(p); res.byId[p.id] = p;
                        if (p.kind == "public") res.publicIds.Add(p.id);
                    }
            if (deck.publicMap != null)
                foreach (var m in deck.publicMap)
                    if (m != null && !string.IsNullOrEmpty(m.speaker) && !string.IsNullOrEmpty(m.portrait))
                        res.publicMap[m.speaker] = m.portrait;
            return res;
        }

        public PortraitDef Find(string idOrName)
        {
            if (string.IsNullOrEmpty(idOrName)) return null;
            if (byId.TryGetValue(idOrName, out var exact)) return exact;
            foreach (var p in portraits)
                if (string.Equals(p.name, idOrName, StringComparison.OrdinalIgnoreCase)) return p;
            var key = idOrName.Trim().ToLowerInvariant().Replace(' ', '-');
            if (byId.TryGetValue(key, out var slug)) return slug;
            return null;
        }

        // The portrait for a speaker named in Lines/Overheard/Docket, or null when nobody has a face.
        public PortraitDef ForSpeaker(string speaker)
        {
            if (string.IsNullOrEmpty(speaker)) return null;
            var direct = Find(speaker);
            if (direct != null) return direct;
            string name = speaker.Trim();
            if (publicMap.TryGetValue(name, out var id) && byId.TryGetValue(id, out var mapped)) return mapped;
            return null;
        }
        public string IdForSpeaker(string speaker) => ForSpeaker(speaker)?.id;

        // Complaints have no speaker column, so a slip gets one of the twelve public faces by its
        // day/row or, for a moving queue, by the words on the complaint itself.
        public string PublicFor(int day, int row)
        {
            if (publicIds.Count == 0) return null;
            int i = ((day - 1) * 5 + row) % publicIds.Count;
            if (i < 0) i += publicIds.Count;
            return publicIds[i];
        }
        public string PublicForText(string text)
        {
            if (publicIds.Count == 0) return null;
            uint h = 2166136261u;
            foreach (char c in text ?? "") { h ^= c; h *= 16777619u; }
            return publicIds[(int)(h % (uint)publicIds.Count)];
        }

        public string MoodFor(string id, string expression)
        {
            var p = Find(id);
            if (p == null || p.moods == null || p.moods.Length == 0) return "Neutral";
            if (!string.IsNullOrEmpty(expression))
            {
                foreach (var m in p.moods) if (m != null && m.mood == expression) return m.mood;
                if (p.moodMap != null)
                    foreach (var map in p.moodMap)
                        if (map != null && map.from == expression && !string.IsNullOrEmpty(map.to))
                            foreach (var m in p.moods)
                                if (m != null && m.mood == map.to) return m.mood;
            }
            if (p.moodMap != null && string.IsNullOrEmpty(expression))
                foreach (var map in p.moodMap)
                    if (map != null && map.from == "Neutral")
                        foreach (var m in p.moods)
                            if (m != null && m.mood == map.to) return m.mood;
            return p.moods[0].mood;
        }

        public PortraitView Bust(Letterpress ui, string id, float x, float y, string mood = null, bool calm = false)
            => Draw(ui, id, mood, x, y, BustWidth, BustHeight, false, calm);
        public PortraitView Card(Letterpress ui, string id, float x, float y, string mood = null, bool calm = false)
            => Draw(ui, id, mood, x, y, CardWidth, CardHeight, false, calm);
        public PortraitView Chip(Letterpress ui, string id, float x, float y, string mood = null, bool calm = false)
            => Draw(ui, id, mood, x, y, ChipWidth, ChipHeight, true, calm);

        PortraitView Draw(Letterpress ui, string id, string mood, float x, float y, float width, float height, bool chip, bool calm)
        {
            var view = new PortraitView(id, mood, calm);
            if (ui == null) return view;
            var p = Find(id);
            if (p == null || p.moods == null || p.moods.Length == 0) return view;
            string resolved = MoodFor(p.id, mood);
            MoodDef definition = p.moods[0];
            foreach (var m in p.moods) if (m != null && m.mood == resolved) { definition = m; break; }
            FrameDef frame = null;
            if (string.IsNullOrEmpty(p.frame) || !frames.TryGetValue(p.frame, out frame)) frames.TryGetValue("counter", out frame);
            string bg = frame != null && !string.IsNullOrEmpty(frame.bg) ? frame.bg : "f6ecd4";
            ui.Box(x, y, width, height, bg);
            var shapes = definition.shapes ?? Array.Empty<DrawOp>();
            float s, ox, oy;
            if (chip)
            {
                var box = ChipBox(shapes, p.faceless);
                s = Mathf.Min(width, height) / Mathf.Max(1f, box.side);
                ox = x - box.x * s; oy = y - box.y * s;
            }
            else
            {
                s = Mathf.Min(width / Width, height / Height);
                ox = x + (width - Width * s) * .5f;
                oy = y + (height - Height * s) * .5f;
                if (frame != null && !chip) DrawStatic(ui, frame.back, ox, oy, s);
            }
            if (chip)
            {
                foreach (string part in new[] { "head", "eyes", "brows", "mouth" })
                    PlacePart(ui, view, shapes, part, ox, oy, s);
            }
            else
            {
                foreach (string part in new[] { "back", "body", "head", "eyes", "brows", "mouth", "prop" })
                    PlacePart(ui, view, shapes, part, ox, oy, s);
                if (frame != null) DrawStatic(ui, frame.over, ox, oy, s);
                DrawStatic(ui, p.joke, ox, oy, s);
            }
            view.Complete();
            return view;
        }

        static void PlacePart(Letterpress ui, PortraitView view, DrawOp[] shapes, string part, float ox, float oy, float s)
        {
            var placed = new List<PortraitView.Placed>();
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var op in shapes)
            {
                if (op == null || op.part != part || string.IsNullOrEmpty(op.c)) continue;
                if (!Bounds(op, out float bx0, out float by0, out float bx1, out float by1)) continue;
                x0 = Mathf.Min(x0, bx0); y0 = Mathf.Min(y0, by0); x1 = Mathf.Max(x1, bx1); y1 = Mathf.Max(y1, by1);
                var rect = DrawOne(ui, op, ox, oy, s);
                if (rect == null) continue;
                placed.Add(new PortraitView.Placed
                {
                    Rect = rect, Home = rect.anchoredPosition,
                    Gx = (bx0 + bx1) * .5f, Gy = (by0 + by1) * .5f
                });
            }
            if (placed.Count == 0) return;
            view.AddPart(part, (x0 + x1) * .5f, (y0 + y1) * .5f, s, placed);
        }

        static void DrawStatic(Letterpress ui, DrawOp[] ops, float ox, float oy, float s)
        {
            if (ops == null) return;
            foreach (var op in ops)
                if (op != null && !string.IsNullOrEmpty(op.c)) DrawOne(ui, op, ox, oy, s);
        }

        static RectTransform DrawOne(Letterpress ui, DrawOp op, float ox, float oy, float s)
        {
            switch (op.t)
            {
                case "rect":
                    return ui.Box(ox + op.x * s, oy + op.y * s, op.w * s, op.h * s, op.c);
                case "slab":
                    return ui.Slab(ox + op.x * s, oy + op.y * s, op.w * s, op.h * s, op.c, op.lean * s);
                case "poly":
                    if (op.p == null || op.p.Length < 6) return null;
                    var scaled = new float[op.p.Length];
                    for (int k = 0; k < op.p.Length; k += 2)
                    {
                        scaled[k] = ox + op.p[k] * s; scaled[k + 1] = oy + op.p[k + 1] * s;
                    }
                    return ui.Poly(op.c, scaled);
                case "oval":
                    float cx = ox + op.x * s, cy = oy + op.y * s;
                    float rx = op.rx * s, ry = op.ry * s;
                    for (int k = 0; k < ovalScratch.Length; k++)
                    {
                        float a = k * Mathf.PI * 2f / ovalScratch.Length;
                        ovalScratch[k] = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
                    }
                    return ui.Shape(cx - rx, cy - ry, rx * 2f, ry * 2f, op.c, ovalScratch);
                case "text":
                    if (string.IsNullOrEmpty(op.s)) return null;
                    return ui.Type(op.s, ox + op.x * s, oy + op.y * s, op.w * s, op.h * s,
                        Letterpress.Nearest(Mathf.Round(op.px * s)), op.c, true, op.center);
                default:
                    return null;
            }
        }

        static bool Bounds(DrawOp op, out float x0, out float y0, out float x1, out float y1)
        {
            x0 = y0 = x1 = y1 = 0;
            if (op.t == "oval") { x0 = op.x - op.rx; x1 = op.x + op.rx; y0 = op.y - op.ry; y1 = op.y + op.ry; return true; }
            if (op.t == "poly")
            {
                if (op.p == null || op.p.Length < 6) return false;
                x0 = y0 = float.MaxValue; x1 = y1 = float.MinValue;
                for (int i = 0; i < op.p.Length; i += 2)
                {
                    x0 = Mathf.Min(x0, op.p[i]); x1 = Mathf.Max(x1, op.p[i]);
                    y0 = Mathf.Min(y0, op.p[i + 1]); y1 = Mathf.Max(y1, op.p[i + 1]);
                }
                return true;
            }
            if (op.t == "text")
            {
                if (string.IsNullOrEmpty(op.s)) return false;
                x0 = op.x; y0 = op.y; x1 = op.x + op.w; y1 = op.y + op.h; return true;
            }
            if (op.w <= 0 || op.h <= 0) return false;
            float lean = op.t == "slab" ? Mathf.Abs(op.lean) : 0;
            x0 = op.x - lean; x1 = op.x + op.w + lean; y0 = op.y; y1 = op.y + op.h; return true;
        }

        static (float x, float y, float side) ChipBox(DrawOp[] shapes, bool faceless)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            bool any = false;
            foreach (var op in shapes)
            {
                if (op == null || string.IsNullOrEmpty(op.c)) continue;
                if (op.part != "head" && op.part != "eyes" && op.part != "brows" && op.part != "mouth") continue;
                if (!Bounds(op, out float bx0, out float by0, out float bx1, out float by1)) continue;
                any = true;
                x0 = Mathf.Min(x0, bx0); y0 = Mathf.Min(y0, by0); x1 = Mathf.Max(x1, bx1); y1 = Mathf.Max(y1, by1);
            }
            if (!any)
            {
                foreach (var op in shapes)
                    if (op != null && Bounds(op, out float bx0, out float by0, out float bx1, out float by1))
                    {
                        x0 = Mathf.Min(x0, bx0); y0 = Mathf.Min(y0, by0); x1 = Mathf.Max(x1, bx1); y1 = Mathf.Max(y1, by1);
                    }
            }
            if (x0 > x1) return (0, 0, 160);
            float side = Mathf.Max(x1 - x0, y1 - y0) + 4f;
            return ((x0 + x1) * .5f - side * .5f, (y0 + y1) * .5f - side * .5f, side);
        }
    }

    // The live handles for one drawn portrait. Parts move together without redrawing the page.
    public sealed class PortraitView
    {
        public sealed class Placed
        {
            public RectTransform Rect;
            public Vector2 Home;
            public float Gx, Gy;
        }
        sealed class Part
        {
            public string Name;
            public float PivotX, PivotY, Scale;
            public List<Placed> Shapes = new List<Placed>();
        }

        public string Id { get; }
        public string Mood { get; }
        public bool Calm { get; set; }
        public int ShapeCount { get; private set; }
        readonly List<Part> parts = new List<Part>();

        internal PortraitView(string id, string mood, bool calm)
        {
            Id = id; Mood = mood; Calm = calm;
        }
        internal void AddPart(string name, float pivotX, float pivotY, float scale, List<Placed> shapes)
        {
            parts.Add(new Part { Name = name, PivotX = pivotX, PivotY = pivotY, Scale = scale, Shapes = shapes });
            ShapeCount += shapes.Count;
        }
        internal void Complete() { }

        public void Pose(PortraitPose pose)
        {
            if (Calm) pose = PortraitPose.Rest;
            float sin = 0, cos = 1;
            if (Mathf.Abs(pose.PropRot) > .0001f)
            {
                float rad = pose.PropRot * Mathf.Deg2Rad;
                sin = Mathf.Sin(rad); cos = Mathf.Cos(rad);
            }
            foreach (var part in parts)
            {
                bool breathes = part.Name == "head" || part.Name == "eyes" || part.Name == "brows" || part.Name == "mouth";
                bool eyes = part.Name == "eyes", mouth = part.Name == "mouth", prop = part.Name == "prop";
                foreach (var shape in part.Shapes)
                {
                    float gx = shape.Gx, gy = shape.Gy;
                    if (breathes) gy += pose.HeadDy;
                    float scaleX = 1, scaleY = 1, rotZ = 0;
                    if (eyes)
                    {
                        scaleY = pose.EyeScaleY;
                        gy = part.PivotY + (gy - part.PivotY) * scaleY;
                    }
                    if (mouth)
                    {
                        scaleX = pose.MouthScaleX; scaleY = pose.MouthScaleY;
                        gx = part.PivotX + (gx - part.PivotX) * scaleX;
                        gy = part.PivotY + (gy - part.PivotY) * scaleY;
                    }
                    if (prop)
                    {
                        float dx = gx - part.PivotX, dy = gy - part.PivotY;
                        gx = part.PivotX + dx * cos - dy * sin + pose.PropDx;
                        gy = part.PivotY + dx * sin + dy * cos + pose.PropDy;
                        rotZ = -pose.PropRot;
                    }
                    gx += pose.GroupDx; gy += pose.GroupDy;
                    shape.Rect.anchoredPosition = shape.Home + new Vector2((gx - shape.Gx) * part.Scale, -(gy - shape.Gy) * part.Scale);
                    shape.Rect.localScale = new Vector3(scaleX, scaleY, 1f);
                    shape.Rect.localRotation = rotZ == 0 ? Quaternion.identity : Quaternion.Euler(0, 0, rotZ);
                }
            }
        }
        public void Rest() => Pose(PortraitPose.Rest);
    }
}
