using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Veyr
{
    // Plays the approved shot plans in Shots.json with the real cast. The plan says where everything is and when.
    // This file gives it cloth, fire, rain, proper arms and proper light.
    public sealed partial class ShotStage : MonoBehaviour
    {
        // Well above the city, so no real roof can shade a set.
        public static readonly Vector3 Origin = new Vector3(0, 300, 0);

        sealed class Prop
        {
            public readonly List<(Body who, Grasp grasp)> held = new List<(Body, Grasp)>();
            public ShotThing thing;
            public Transform root, body, label;
            public Vector3 made;
            public bool moves, falls;
            public Cloth cloth;
        }
        sealed class Limb
        {
            public Transform upper, fore;
            public float upperLength, foreLength;
            public Vector3 foreAxis;
            public Quaternion upperRest, foreRest;
            public bool stretched;
        }
        sealed class Body
        {
            public GameObject go;
            public Citizen citizen;
            public CastAct cast;
            public CounterAct counter;
            public Transform gaze;
            public Limb left, right;
            public string mood = "";
            public bool still, shown, scored;
            public CastEndingPlan.Actor role;
        }
        sealed class Reach
        {
            public ShotThing hand;
            public bool left;
            public float opens, shuts;
        }
        sealed class Part
        {
            public ShotThing thing;
            public Body body;
            public float[] walked;
            public readonly List<Reach> reaches = new List<Reach>();
        }
        sealed class Lamp
        {
            public Light light;
            public float power, from, to, waver, phase;
            public bool flare;
        }
        sealed class Scene
        {
            public ShotFrame plan;
            public GameObject root;
            public readonly List<Prop> props = new List<Prop>();
            public readonly List<Part> parts = new List<Part>();
            public readonly List<Lamp> lamps = new List<Lamp>();
            public readonly List<Puff> puffs = new List<Puff>();
            public ShotLightState[] light;
        }

        Quarter q;
        Camera eye;
        Backstage backstage;
        ShotEnding plan;
        Scene[] scenes = Array.Empty<Scene>();
        readonly Dictionary<string, Body> company = new Dictionary<string, Body>();
        readonly Dictionary<string, Material> inks = new Dictionary<string, Material>();
        readonly List<UnityEngine.Object> made = new List<UnityEngine.Object>();
        GameObject[] prefabs;
        FinaleScenePlace[] places;
        bool built, calm;
        string speaker = "";
        float mouth;

        public int CurrentShot { get; private set; }
        public float CurrentTime { get; private set; }
        public float HandTime { get; private set; }
        public int FramesObserved { get; private set; }
        public float WorstFrameMs { get; private set; }
        public int SlowFrames { get; private set; }
        public long MemoryBefore { get; private set; }
        public long PeakAllocated { get; private set; }
        int warmup = 2;
        bool skipNext;
        public void SkipNextFrame() => skipNext = true;
        public int Remembered { get; private set; }

        static void Drop(UnityEngine.Object o)
        {
            if (!o) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }

        public static int ShotAt(ShotEnding ending, float t)
        {
            for (int i = 0; i < ending.shots.Length; i++) if (t < ending.shots[i].end) return i + 1;
            return ending.shots.Length;
        }

        public void Build(Quarter quarter, GameObject[] cast, ShotEnding ending, FinaleScenePlace[] remembered, Camera lens, bool reduced)
        {
            q = quarter; eye = lens; plan = ending; prefabs = cast; places = remembered; calm = reduced;
            MemoryBefore = PeakAllocated = Profiler.GetTotalAllocatedMemoryLong();
            backstage = new Backstage(q, lens);
            transform.position = Origin;
            soft = SoftInk(backstage.RainInk);
            scenes = new Scene[ending.shots.Length];
            for (int i = 0; i < scenes.Length; i++) scenes[i] = BuildScene(ending.shots[i], i + 1);
            foreach (var body in company.Values) body.go.SetActive(false);
            built = true;
        }

        // ---- sets and props ----
        static bool Shines(string name)
        {
            foreach (string word in new[] { "lamp", "sconce", "shade", "ember", "glow", "fire", "seal" })
                if (name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
        Material Ink(string hex, bool glows, string name = "")
        {
            string kind = glows ? Shines(name) ? "lamp" : "glow" : name.IndexOf("uddle", StringComparison.Ordinal) >= 0 ? "water" :
                name.StartsWith("Wet") || name.StartsWith("Lane floor") ? "wet" :
                name.IndexOf("key", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Brass", StringComparison.OrdinalIgnoreCase) >= 0 ? "brass" : "";
            string id = hex + kind;
            if (inks.TryGetValue(id, out var m)) return m;
            m = new Material(q.palette[glows ? 10 : kind == "brass" ? 5 : 2]) { name = "Stage " + id };
            ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out var c);
            // Lamps are drawn brighter than paper so the lens blooms round them.
            if (kind == "lamp") c = new Color(c.r * 1.7f, c.g * 1.7f, c.b * 1.7f, 1);
            m.SetColor("_BaseColor", c);
            if (kind == "water") m.SetFloat("_Smoothness", .94f);
            else if (kind == "wet") m.SetFloat("_Smoothness", .72f);
            inks.Add(id, m); made.Add(m);
            return m;
        }

        GameObject Solid(Transform p, string name, PrimitiveType shape, Vector3 at, Vector3 size, Material ink, Quaternion? turn = null)
        {
            var g = GameObject.CreatePrimitive(shape);
            g.name = name; g.transform.SetParent(p, false);
            g.transform.localPosition = at; g.transform.localRotation = turn ?? Quaternion.identity; g.transform.localScale = size;
            Drop(g.GetComponent<Collider>());
            var r = g.GetComponent<Renderer>(); r.sharedMaterial = ink;
            return g;
        }
        GameObject Box(Transform p, string name, Vector3 at, Vector3 size, string hex, Quaternion? turn = null, bool glows = false) =>
            Solid(p, name, PrimitiveType.Cube, at, size, Ink(hex, glows, name), turn);
        GameObject Rod(Transform p, string name, Vector3 at, float wide, float tall, string hex, Quaternion? turn = null, bool glows = false) =>
            Solid(p, name, PrimitiveType.Cylinder, at, new Vector3(wide, tall * .5f, wide), Ink(hex, glows, name), turn);

        static string Contrast(string hex)
        {
            ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out var c);
            return c.r * .3f + c.g * .59f + c.b * .11f > .42f ? "15191e" : "f6ecd4";
        }

        Transform Words(Transform p, string text, Vector3 at, float w, float h, string ink)
        {
            var g = new GameObject("Stage sign", typeof(RectTransform), typeof(Canvas));
            g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = Vector3.one * .005f;
            g.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)g.transform; rt.sizeDelta = new Vector2(w * 200f, h * 200f);
            var child = new GameObject("Letters", typeof(RectTransform), typeof(CanvasRenderer));
            child.transform.SetParent(g.transform, false);
            ((RectTransform)child.transform).sizeDelta = rt.sizeDelta;
            var cut = child.AddComponent<Lettering>(); cut.raycastTarget = false;
            ColorUtility.TryParseHtmlString("#" + ink.TrimStart('#'), out var c); cut.color = c;
            int lines = text.Split('\n').Length;
            float cap = h * 200f * (lines == 1 ? .56f : .74f / (lines * 1.2f));
            cut.Set(text, cap, true, 0, default, default);
            float wide = cut.Widest;
            if (wide > w * 200f * .88f) cut.Set(text, cap * w * 200f * .88f / wide, true, 0, default, default);
            return g.transform;
        }

        // Shapes the flat plan needed and a lit set does not, or that this file draws in its own way.
        static bool Replaced(string name) =>
            name.IndexOf("shadow", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("steam", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("sheen", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("flare", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.EndsWith("cuff") || name.EndsWith("sleeve") || (name.StartsWith("Red banner") && name.IndexOf(" fold", StringComparison.Ordinal) > 0) ||
            name == "Ladle handle" || name == "Ladle bowl" || name == "Saucer" || name == "Candle stub" || name == "Desk lamp glow";

        Scene BuildScene(ShotFrame shot, int number)
        {
            var s = new Scene { plan = shot, root = new GameObject("Shot " + number) };
            s.root.transform.SetParent(transform, false);
            s.light = new ShotLightState[shot.lights.Length];
            for (int i = 0; i < s.light.Length; i++) s.light[i] = Shots.LightAt(shot, shot.lights[i].t);
            foreach (var th in shot.things) if (th.type == "person") s.parts.Add(Enlist(th, shot));
            foreach (var th in shot.things)
            {
                if (th.type == "person") continue;
                if (th.type == "hand")
                {
                    if (!Arm(s, th)) s.props.Add(Hold(s.root.transform, th));
                    continue;
                }
                if (th.name.IndexOf("steam", StringComparison.OrdinalIgnoreCase) >= 0 && !th.name.EndsWith("2")) s.puffs.Add(Steam(s.root.transform, th));
                if (Replaced(th.name)) continue;
                s.props.Add(Make(s.root.transform, th, number));
                if (th.emissive && (th.name.StartsWith("Street lamp") || th.name.StartsWith("Corridor lamp")))
                    s.lamps.Add(Light(s.root.transform, new Vector3(th.x, th.y - .35f, th.z), "ffb968", th.name.StartsWith("Street") ? 7f : 6.5f,
                        th.name.StartsWith("Street") ? 5.5f : 4.6f, th.visibleFrom, th.visibleTo, false, 0));
            }
            foreach (var l in Rig)
                if (l.ending == plan.id && l.shot == number)
                {
                    var lamp = Light(s.root.transform, l.at, l.color, l.power, l.range, l.from, l.to, l.shade, l.waver);
                    lamp.flare = l.flare; s.lamps.Add(lamp);
                }
            Lend(s, number);
            Dress(s, number);
            s.root.SetActive(false);
            return s;
        }

        Lamp Light(Transform p, Vector3 at, string hex, float power, float range, float from, float to, bool shade, float waver)
        {
            var l = new GameObject("Stage lamp").AddComponent<Light>();
            l.transform.SetParent(p, false); l.transform.localPosition = at;
            l.type = LightType.Point; l.range = range;
            ColorUtility.TryParseHtmlString("#" + hex, out var c); l.color = c;
            l.shadows = shade ? LightShadows.Soft : LightShadows.None; l.shadowStrength = .8f;
            return new Lamp { light = l, power = power, from = from, to = to, waver = waver, phase = at.x * 3 + at.z };
        }

        Prop Make(Transform parent, ShotThing th, int number)
        {
            var p = new Prop { thing = th, made = new Vector3(th.w, th.h, th.d) };
            p.root = new GameObject(th.name).transform; p.root.SetParent(parent, false);
            bool flat = th.name.IndexOf("in the puddle", StringComparison.Ordinal) > 0;
            p.root.localPosition = new Vector3(th.x, flat ? .03f : th.y, th.z); p.root.localRotation = flat ? Quaternion.Euler(90, 7, 0) : Quaternion.Euler(0, th.yaw, 0);
            p.moves = th.keys != null && th.keys.Length > 0;
            p.falls = p.moves && th.role == "name";
            if (th.rememberedKey != "")
            {
                p.body = new GameObject("Remembered").transform; p.body.SetParent(p.root, false);
                Recall(p.body, th, number);
                return p;
            }
            if (th.name == Cup) Mug(p, th);
            else if (th.type == "cylinder")
                p.body = Rod(p.root, th.name, Vector3.zero, th.radius * 2, th.h, th.color, null, th.emissive).transform;
            else if (th.type == "box" && (th.name == "Red banner L" || th.name == "Red banner R"))
            {
                p.cloth = new Cloth(th.name.EndsWith("L") ? 0 : 2.4f); made.Add(p.cloth.mesh);
                var g = new GameObject("Cloth", typeof(MeshFilter), typeof(MeshRenderer));
                g.transform.SetParent(p.root, false); g.GetComponent<MeshFilter>().sharedMesh = p.cloth.mesh;
                g.GetComponent<MeshRenderer>().sharedMaterial = Ink(th.color, false, th.name);
                p.body = g.transform; p.body.localScale = new Vector3(th.w, th.h, 1);
            }
            else
                p.body = Box(p.root, th.name, Vector3.zero, new Vector3(th.w, th.h, th.type == "sign" ? Mathf.Max(.02f, th.d) : th.d), th.color, null, th.emissive).transform;
            if (th.type == "sign" && !string.IsNullOrEmpty(th.text))
                p.label = Words(p.root, th.text, new Vector3(0, 0, -Mathf.Max(.02f, th.d) * .5f - .006f), th.w, th.h, string.IsNullOrEmpty(th.ink) ? Contrast(th.color) : th.ink);
            // A card needs something to stand on.
            if (th.name.StartsWith("Counter sign")) Box(p.root, "Sign stick", new Vector3(0, -th.h * .5f - .14f, .02f), new Vector3(.03f, .3f, .03f), "6e452b", null, false);
            return p;
        }

        // A hand with nobody attached to it in the frame, which is usually yours.
        Prop Hold(Transform parent, ShotThing th)
        {
            var pieces = th.pose == "pinch" ? Grips.Writing : th.pose == "grip" ? Grips.Stamping : Grips.Taking;
            var p = new Prop { thing = th, moves = th.keys != null && th.keys.Length > 0, made = new Vector3(th.w, th.h, th.d) };
            p.root = new GameObject(th.name).transform; p.root.SetParent(parent, false);
            p.root.localPosition = new Vector3(th.x, th.y, th.z);
            float a = th.turn * Mathf.Deg2Rad;
            Vector3 u = th.plane == "top" ? Vector3.right : Vector3.up, n = th.plane == "top" ? Vector3.up : Vector3.forward;
            u = u * Mathf.Cos(a) + Vector3.Cross(n, u) * Mathf.Sin(a);
            p.root.localRotation = Quaternion.LookRotation(u, th.plane == "top" ? n : -n);
            float size = Mathf.Clamp(th.w / .092f * .86f, .85f, 1.6f), side = th.side >= 0 ? -1 : 1;
            var holder = new GameObject("Fingers").transform; holder.SetParent(p.root, false); holder.localScale = Vector3.one * size;
            Vector3 palm = Vector3.zero;
            foreach (var piece in pieces) if (piece.name == "Palm") palm = (piece.from + piece.to) * .5f;
            palm.x *= side; holder.localPosition = -palm * size;
            foreach (var piece in pieces)
            {
                if (piece.name == "Nib" || piece.name == "Barrel" || piece.name == "Rubber" || piece.name == "Block" || piece.name == "Stem" || piece.name == "Knob") continue;
                Vector3 from = piece.from, to = piece.to; from.x *= side; to.x *= side;
                var along = to - from;
                string hex = piece.finish == Grips.Sleeve ? th.sleeve == "" ? "312a3a" : th.sleeve : piece.finish == Grips.Cuff ? "e6dcc4" : th.color;
                Solid(holder, piece.name, PrimitiveType.Cube, (from + to) * .5f, new Vector3(piece.wide, piece.thick, along.magnitude), Ink(hex, false),
                    Quaternion.LookRotation(along, Mathf.Abs(along.normalized.y) > .95f ? Vector3.forward : Vector3.up));
            }
            p.body = holder;
            return p;
        }

        // ---- the company ----
        static readonly Dictionary<string, string> Players = new Dictionary<string, string>
        {
            {"Sable","Sable"},{"Malk","Malk"},{"Vale","Vale"},{"Nima","Voss"},{"NewClerk","NewClerk"},{"WorkerL","WorkerL"},{"WorkerR","WorkerR"},
            {"Passer","Quen"},{"Minister","Veil"},{"QueueA","Porter"},{"QueueB","Avra"},{"QueueC","Ilk"},{"QueueD","Quen"},{"QueueE","Conductor"}
        };

        Part Enlist(ShotThing th, ShotFrame shot)
        {
            string key = th.cast + "/" + th.name;
            if (!company.TryGetValue(key, out var body))
            {
                string want = Players.TryGetValue(th.cast, out var named) ? named : th.cast;
                // Only the two people at the front are close enough to be somebody in particular.
                if (th.name == "Queue 1" || th.name == "Queue 2") want = th.cast;
                GameObject prefab = null;
                foreach (var g in prefabs) if (g && g.name == want) prefab = g;
                if (!prefab) throw new InvalidOperationException("Nobody plays " + th.cast);
                body = new Body { go = Instantiate(prefab, transform) };
                body.go.name = th.name;
                body.citizen = body.go.GetComponent<Citizen>();
                body.cast = body.go.GetComponent<CastAct>(); body.counter = body.go.GetComponent<CounterAct>();
                body.gaze = new GameObject("Gaze of " + th.name).transform; body.gaze.SetParent(transform, false);
                var c = body.citizen;
                c.distance = 0; c.haste = 1; c.calm = calm; c.phase = th.x * .37f + th.z * .21f + .4f;
                c.Sit(body.gaze);
                body.left = Measure(body.go.transform, c.armL, c.handL); body.right = Measure(body.go.transform, c.armR, c.handR);
                body.scored = Enum.TryParse(th.cast, out body.role) && Enum.IsDefined(typeof(CastEndingPlan.Actor), body.role);
                // The far end of a long queue only has to stand there.
                body.still = th.z > 6.5f && !th.cast.StartsWith("Worker", StringComparison.Ordinal);
                if (body.still) c.enabled = false;
                company.Add(key, body);
            }
            var part = new Part { thing = th, body = body };
            if (th.keys != null && th.keys.Length > 1)
            {
                int n = Mathf.CeilToInt((shot.end - shot.start) * 20) + 1;
                part.walked = new float[n];
                var last = Where(th, shot.start);
                for (int i = 1; i < n; i++)
                {
                    var next = Where(th, shot.start + i * .05f);
                    var step = next - last; step.y = 0;
                    part.walked[i] = part.walked[i - 1] + step.magnitude; last = next;
                }
            }
            return part;
        }

        static Limb Measure(Transform root, Transform upper, Transform fore)
        {
            var l = new Limb { upper = upper, fore = fore, upperLength = Vector3.Distance(upper.position, fore.position), foreAxis = Vector3.down };
            float far = .25f;
            foreach (var f in fore.GetComponentsInChildren<MeshFilter>())
            {
                if (!f.sharedMesh) continue;
                var b = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                    far = Mathf.Max(far, -fore.InverseTransformPoint(f.transform.TransformPoint(corner)).y);
                }
            }
            l.foreLength = Mathf.Min(far, .52f) * fore.lossyScale.y - .07f;
            return l;
        }

        // The plan draws loose hands. If their owner is in the shot, their real arm does the reaching.
        bool Arm(Scene s, ShotThing th)
        {
            foreach (var part in s.parts)
            {
                if (part.thing.back || !th.name.StartsWith(part.thing.cast)) continue;
                float opens = th.visibleFrom < 0 ? s.plan.start - 1 : th.visibleFrom, shuts = th.visibleTo < 0 ? s.plan.end + 1 : th.visibleTo;
                float middle = Mathf.Clamp((opens + shuts) * .5f, s.plan.start, s.plan.end);
                // Everyone in these shots faces us, so their left is on our right.
                bool left = Where(th, middle).x > Where(part.thing, middle).x;
                if (th.name.IndexOf("left", StringComparison.Ordinal) > 0) left = false;
                if (th.name.IndexOf("right", StringComparison.Ordinal) > 0) left = true;
                if (Alone(part.body, Array.IndexOf(plan.shots, s.plan) + 1)) return true;
                bool? acted = Busy(part.body, Array.IndexOf(plan.shots, s.plan) + 1, middle);
                if (acted.HasValue) { part.reaches.Add(new Reach { hand = th, left = acted.Value, opens = opens, shuts = shuts }); return true; }
                foreach (var other in part.reaches) if (other.left == left && other.opens < shuts - .05f && opens < other.shuts - .05f) left = !left;
                part.reaches.Add(new Reach { hand = th, left = left, opens = opens, shuts = shuts });
                return true;
            }
            return false;
        }

        // ---- time ----
        static Vector3 Where(ShotThing th, float t)
        {
            Keyed(th, t, out var at, out _);
            return at;
        }
        static void Keyed(ShotThing th, float t, out Vector3 at, out Vector3 size)
        {
            at = new Vector3(th.x, th.y, th.z); size = new Vector3(th.w, th.h, th.d);
            var k = th.keys;
            if (k == null || k.Length == 0) return;
            int i = 0;
            while (i < k.Length - 1 && t > k[i + 1].t) i++;
            var a = k[i]; var b = k[Mathf.Min(i + 1, k.Length - 1)];
            float u = t <= a.t ? 0 : b.t <= a.t ? 1 : Shots.Smooth((t - a.t) / (b.t - a.t));
            at = Vector3.Lerp(new Vector3(a.x, a.y, a.z), new Vector3(b.x, b.y, b.z), u);
            if (th.type == "box" || th.type == "sign")
                size = Vector3.Lerp(new Vector3(a.w > 0 ? a.w : th.w, a.h > 0 ? a.h : th.h, a.d > 0 ? a.d : th.d),
                    new Vector3(b.w > 0 ? b.w : th.w, b.h > 0 ? b.h : th.h, b.d > 0 ? b.d : th.d), u);
        }
        static bool Shown(ShotThing th, float t) => (th.visibleFrom < 0 || t >= th.visibleFrom) && (th.visibleTo < 0 || t <= th.visibleTo);

        public void SetTalk(string who, float level) { speaker = who ?? ""; mouth = level; }

        static bool Speaks(string family, string cast) => family.Length > 0 && (cast == "Nima" ? family.StartsWith("Nima") : family.EndsWith(cast));

        public void Pose(float t) => Pose(t, t);
        // The second clock belongs to your own hand, which may be ahead of everybody else.
        public void Pose(float t, float hand)
        {
            if (!built) return;
            int shot = ShotAt(plan, t);
            CurrentTime = t; HandTime = hand;
            if (shot != CurrentShot)
            {
                CurrentShot = shot;
                for (int i = 0; i < scenes.Length; i++) scenes[i].root.SetActive(i == shot - 1);
                foreach (var body in company.Values)
                {
                    bool on = false;
                    foreach (var part in scenes[shot - 1].parts) on |= part.body == body;
                    if (body.go.activeSelf != on) body.go.SetActive(on);
                    body.mood = "";
                }
            }
            var s = scenes[shot - 1];
            Aim(s, t);
            Mix(s, t);
            float clock = t; if (shot == plan.handShot) t = hand;
            foreach (var p in s.props)
            {
                bool on = Shown(p.thing, t);
                if (p.root.gameObject.activeSelf != on) p.root.gameObject.SetActive(on);
                if (!on) continue;
                if (p.moves)
                {
                    Keyed(p.thing, t, out var at, out var size);
                    p.root.localPosition = at;
                    if (p.falls)
                    {
                        // Paper never comes down straight.
                        var drift = at - Where(p.thing, t - .05f);
                        float loose = Mathf.Clamp01(drift.magnitude * 14);
                        p.root.localRotation = Quaternion.Euler(loose * 34 * Mathf.Sin(t * 6.1f), loose * 26 * Mathf.Sin(t * 4.3f + 1), loose * 38 * Mathf.Sin(t * 5.2f));
                    }
                    if (p.thing.type == "box" || p.thing.type == "sign")
                    {
                        if (p.body && p.thing.rememberedKey == "") p.body.localScale = p.cloth != null ? new Vector3(size.x, size.y, 1) : new Vector3(size.x, size.y, Mathf.Max(.008f, size.z));
                        if (p.label) p.label.localScale = new Vector3(size.x / p.made.x, size.y / p.made.y, 1) * .005f;
                    }
                }
                p.cloth?.Hang(t, calm);
            }
            t = clock;
            foreach (var part in s.parts) Stand(s, part, t);
            foreach (var puff in s.puffs) puff.Rise(t, Shown(puff.thing, t), eye.transform.rotation);
            Weather(s, t);
            if (!Application.isPlaying) Finish(t);
        }

        void Aim(Scene s, float t)
        {
            float when = calm ? s.plan.calmAt : t;
            var k = s.plan.camera;
            int i = 0;
            while (i < k.Length - 1 && when > k[i + 1].t) i++;
            var a = k[i]; var b = k[Mathf.Min(i + 1, k.Length - 1)];
            float u = when <= a.t || b.t <= a.t ? 0 : Shots.Smooth((when - a.t) / (b.t - a.t));
            var at = Vector3.Lerp(new Vector3(a.x, a.y, a.z), new Vector3(b.x, b.y, b.z), u);
            var aim = Vector3.Lerp(new Vector3(a.ax, a.ay, a.az), new Vector3(b.ax, b.ay, b.az), u);
            // A held breath rather than a tripod.
            if (!calm) at += new Vector3(.007f * Mathf.Sin(t * 1.1f), .005f * Mathf.Sin(t * 1.7f + 1), 0);
            string up = (s.plan.up ?? "").Trim();
            eye.transform.SetPositionAndRotation(Origin + at, Quaternion.LookRotation(aim - at, up == "-z" || up == "back" ? Vector3.back : up == "z" ? Vector3.forward : Vector3.up));
            eye.fieldOfView = Mathf.Lerp(a.fov, b.fov, u);
            eye.nearClipPlane = .05f;
        }

        void Stand(Scene s, Part part, float t)
        {
            var th = part.thing; var body = part.body; var go = body.go;
            bool on = Shown(th, t);
            if (go.activeSelf != on) go.SetActive(on);
            if (!on) return;
            var at = Where(th, t);
            float home = th.back ? 0 : 180, yaw = home;
            if (part.walked != null && part.walked[part.walked.Length - 1] > .45f)
            {
                var way = Where(th, t + .12f) - Where(th, t - .12f); way.y = 0;
                float pace = Mathf.Clamp01(way.magnitude / .24f / .35f);
                if (way.sqrMagnitude > 1e-6f) yaw = Mathf.LerpAngle(home, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, Shots.Smooth(pace));
            }
            go.transform.localPosition = at; go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            Shots.LookAt(th, t, out float look, out float pitch);
            body.gaze.localPosition = at + Quaternion.Euler(0, yaw + (th.back ? look : -look), 0) * new Vector3(0, 0, 2.2f);
            string mood = Shots.MoodAt(th, t);
            float talk = Application.isPlaying ? Speaks(speaker, th.cast) ? mouth : 0 : Shots.TalkAt(th, t);
            if (!body.still && Application.isPlaying)
            {
                body.citizen.talk = talk;
                if (mood != body.mood) { body.mood = mood; Tell(body, mood); }
            }
            else if (!Application.isPlaying || mood != body.mood || !body.shown)
            {
                body.mood = mood; body.shown = true;
                Enum.TryParse(mood, out Expression e);
                if (body.cast) body.cast.Show(body.citizen, e, talk); else if (body.counter) body.counter.Show(body.citizen, e, talk);
            }
        }

        static void Tell(Body body, string mood)
        {
            Enum.TryParse(mood, out Expression e);
            if (body.cast) body.cast.expression = e; else if (body.counter) body.counter.expression = e;
        }

        // After the cast have moved themselves: feet that walk and arms that reach.
        void LateUpdate() { if (built) Finish(CurrentTime); }
        void Finish(float t)
        {
            if (CurrentShot < 1) return;
            var s = scenes[CurrentShot - 1];
            // Not everybody has an animation to put an arm down again.
            foreach (var body in company.Values) { Relax(body, body.left); Relax(body, body.right); }
            foreach (var part in s.parts)
            {
                var body = part.body;
                if (!body.go.activeSelf) continue;
                Act(body, t);
                if (part.walked != null && body.cast)
                {
                    float at = (t - s.plan.start) * 20; int i = Mathf.Clamp((int)at, 0, part.walked.Length - 1), j = Mathf.Min(i + 1, part.walked.Length - 1);
                    float pace = (part.walked[j] - part.walked[i]) * 20;
                    if (pace > .04f)
                        body.cast.Plant(Mathf.Lerp(part.walked[i], part.walked[j], at - i) / (2 * body.cast.Stride), Mathf.Clamp01(pace / .5f), body.citizen);
                }
                foreach (var r in part.reaches)
                {
                    float when = CurrentShot == plan.handShot ? HandTime : t;
                    float weight = Mathf.Clamp01((when - r.opens) / .28f) * Mathf.Clamp01((r.shuts - when) / .28f);
                    if (weight <= 0) continue;
                    Stretch(body.go.transform, r.left ? body.left : body.right, transform.TransformPoint(Where(r.hand, when)), Shots.Smooth(weight), r.left ? -1 : 1);
                }
            }
            Carry(s, CurrentShot == plan.handShot ? HandTime : t);
        }

        // The named cast follow a written performance. The set keeps their marks, their steps and whatever they reach for.
        void Act(Body body, float t)
        {
            if (!body.scored || body.still) return;
            bool written = CastEndingPlan.Find(plan.id, CurrentShot, body.role) is { HandsOnly: false };
            if (body.citizen.enabled == written) body.citizen.enabled = !written;
            if (written) CastEndingAct.Apply(body.citizen, plan.id, CurrentShot, body.role, t, calm, Mirrored(body, CurrentShot));
        }

        static void Relax(Body body, Limb l)
        {
            if (!l.stretched) return;
            l.stretched = false;
            if (Application.isPlaying && !body.still) return;
            l.upper.localRotation = l.upperRest; l.fore.localRotation = l.foreRest;
        }

        static void Stretch(Transform root, Limb l, Vector3 target, float weight, float outward)
        {
            Quaternion upper = l.upper.localRotation, fore = l.fore.localRotation;
            if (!l.stretched) { l.stretched = true; l.upperRest = upper; l.foreRest = fore; }
            Vector3 shoulder = l.upper.position, way = target - shoulder;
            float far = Mathf.Clamp(way.magnitude, Mathf.Abs(l.upperLength - l.foreLength) + .02f, l.upperLength + l.foreLength - .004f);
            way.Normalize();
            float along = (l.upperLength * l.upperLength + far * far - l.foreLength * l.foreLength) / (2 * far);
            float off = Mathf.Sqrt(Mathf.Max(0, l.upperLength * l.upperLength - along * along));
            var pole = Vector3.ProjectOnPlane(Vector3.down * 1.0f + root.right * outward * .7f - root.forward * .35f, way).normalized;
            var elbow = shoulder + way * along + pole * off;
            l.upper.rotation = Quaternion.FromToRotation(l.fore.position - shoulder, elbow - shoulder) * l.upper.rotation;
            l.fore.rotation = Quaternion.FromToRotation(l.fore.TransformDirection(l.foreAxis), shoulder + way * far - l.fore.position) * l.fore.rotation;
            l.upper.localRotation = Quaternion.Slerp(upper, l.upper.localRotation, weight);
            l.fore.localRotation = Quaternion.Slerp(fore, l.fore.localRotation, weight);
        }

        void Update()
        {
            if (!built) return;
            if (warmup > 0) { warmup--; skipNext = false; return; }
            if (skipNext) { skipNext = false; return; }
            float ms = Time.unscaledDeltaTime * 1000f;
            if (ms > WorstFrameMs) WorstFrameMs = ms;
            if (ms > 16.7f) { SlowFrames++; if (Application.isBatchMode) Debug.Log($"DOO STAGE slow frame {FramesObserved}: {ms:F1} ms, {System.GC.CollectionCount(0)} collections so far"); }
            FramesObserved++;
            if ((FramesObserved & 7) == 0) PeakAllocated = Math.Max(PeakAllocated, Profiler.GetTotalAllocatedMemoryLong());
        }

        public void Dispose()
        {
            if (!built) return;
            built = false;
            gameObject.SetActive(false);
            backstage.Restore();
            foreach (var o in made) Drop(o);
            made.Clear(); inks.Clear();
            Drop(gameObject);
        }
    }
}
