using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Who has a face, which moods it has been drawn in, and which scraps of paper make it. Likeness puts them together.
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

        public int Width { get; private set; } = 160;
        public int Height { get; private set; } = 190;
        public IReadOnlyList<PortraitDef> All => portraits;
        readonly List<PortraitDef> portraits = new List<PortraitDef>();
        readonly Dictionary<string, PortraitDef> byId = new Dictionary<string, PortraitDef>(StringComparer.Ordinal);
        readonly Dictionary<string, FrameDef> frames = new Dictionary<string, FrameDef>(StringComparer.Ordinal);
        readonly Dictionary<string, string> publicMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        readonly List<string> publicIds = new List<string>();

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

        // The scraps for one mood, and the frame they are pinned in. The face takes any size it is given.
        public Likeness Draw(Letterpress ui, string id, string mood, float x, float y, float width, float height, bool chip = false)
        {
            var p = Find(id);
            if (p == null || p.moods == null || p.moods.Length == 0) return null;
            string resolved = MoodFor(p.id, mood);
            var definition = p.moods[0];
            foreach (var m in p.moods) if (m.mood == resolved) { definition = m; break; }
            if (!frames.TryGetValue(p.frame ?? "", out var frame) && !frames.TryGetValue("counter", out frame)) return null;
            var face = ui.Portrait(x, y, width, height);
            face.Set(definition.shapes, frame, chip, p.faceless, Width, Height);
            return face;
        }
        // The name plate, in type large enough to read: who they are, then what the Ministry thinks of them.
        public string Label(string id)
        {
            var p = Find(id);
            if (p?.joke == null) return "";
            foreach (var op in p.joke)
                if (op.t == "text" && !string.IsNullOrEmpty(op.s))
                    return op.s.Replace(" — ", "\n").Replace(" / ", "\n").Replace(" · ", "\n");
            return "";
        }

        internal static bool Bounds(DrawOp op, out float x0, out float y0, out float x1, out float y1)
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

        internal static (float x, float y, float side) ChipBox(DrawOp[] shapes, bool faceless)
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
}
