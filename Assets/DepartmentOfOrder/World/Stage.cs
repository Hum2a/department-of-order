using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Veyr
{
    // D57 Ascension stage. Built at runtime from simple shapes and the existing palette,
    // prefabs and models; nothing here rewrites the generated scenes.
    public sealed class Stage : MonoBehaviour
    {
        public const float Total = 62f;
        public static readonly float[] Opens = { 0f, 8f, 16f, 25f, 34f, 42f, 52f, 62f };
        public static readonly Vector3 Interior = new Vector3(0f, -80f, 0f);
        public static readonly Vector3 MalkSpot = new Vector3(-0.42f, 0f, -0.05f);
        public static readonly Vector3 TraySpot = new Vector3(0.72f, 1.10f, -0.02f);
        public static readonly Vector3 WallSpot = new Vector3(0.10f, 1.43f, -4.87f);
        public static readonly Vector3[] QueueBase = {
            new Vector3(-1.15f, 0f, 2.30f), new Vector3(-1.38f, 0f, 2.85f), new Vector3(-1.18f, 0f, 3.40f),
            new Vector3(-1.40f, 0f, 3.95f), new Vector3(-1.20f, 0f, 4.50f), new Vector3(-1.40f, 0f, 5.05f),
            new Vector3(-1.20f, 0f, 5.60f)
        };

        public struct FrameTarget
        {
            public string name;
            public Vector3 position;
            public float radius;
        }

        static readonly int Stone = 0, Chalk = 1, Coal = 2, Zinc = 3, Pane = 4, Brass = 5, Red = 6, Paper = 7, Wood = 8,
            Tile = 9, Lit = 10, Mint = 11, Ink = 12, Lamp = 13, Skin = 14, Rust = 15, Ochre = 16, Blue = 17, Green = 18, Scarlet = 19;

        Quarter q;
        Camera eye;
        Transform ext, inside;
        GameObject sableExt, badgeExt, sableDoor, sableInt, malkInt, valeInt, clerkExt;
        GameObject[] queue = Array.Empty<GameObject>();
        GameObject ticket, trayRemembered, wallRemembered, notice, gate, doorGrille, deskRoot, ledger, inkLine, stampMark;
        GameObject pen, stampArm, playerHand, thumb, badgeInt, badgeWorn, cup, form, clipboard;
        GameObject outsider, badgeOutsider, doorSeal, sealExt;
        Light lightSeal, lightCounter, lightLift, lightCabin, lightDawn, lightSealDoor, lightDoor;
        Transform liftDoorL, liftDoorR, liftIndicator, strayLeg;
        GameObject[] liftPips = Array.Empty<GameObject>();
        CounterAct actMalk, actVale;
        Citizen citSableExt, citSableInt, citSableDoor, citMalk, citVale;
        readonly List<GameObject> hidden = new List<GameObject>();
        readonly List<bool> hiddenWas = new List<bool>();
        bool oldPageant, oldRain;
        bool[] oldFinals = Array.Empty<bool>();
        ParticleSystem rain;
        Color oldBg, oldAmbSky, oldAmbEq, oldAmbGround, oldFog, oldSunColor;
        AmbientMode oldAmbMode;
        bool oldFogOn, oldSunOn;
        FogMode oldFogMode;
        Light oldRenderSun;
        float oldFogDensity, oldSunIntensity;
        Quaternion oldSunRot;
        float oldRainRate;
        bool built;
        int sableBeat = -1;
        public int FramesObserved { get; private set; }
        public float WorstFrameMs { get; private set; }
        public int SlowFrames { get; private set; }
        public long MemoryBefore { get; private set; }
        public long PeakAllocated { get; private set; }
        public int CurrentShot { get; private set; }
        public float CurrentTime { get; private set; }
        public bool SignVisible => inkLine && inkLine.activeSelf;
        int warmup = 2;
        bool skipNext;
        public void SkipNextFrame() => skipNext = true;

        public GameObject SableInt => sableInt;
        public GameObject MalkInt => malkInt;
        public GameObject ValeInt => valeInt;
        public CounterAct MalkAct => actMalk;
        public CounterAct ValeAct => actVale;
        public GameObject Notice => notice;
        public GameObject Ticket => ticket;
        public GameObject WallRemembered => wallRemembered;
        public GameObject TrayRemembered => trayRemembered;

        static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
        static float Pulse(float t, float at, float rise, float fall)
        {
            if (t <= at) return 0f;
            if (t < at + rise) return Smooth((t - at) / rise);
            if (t < at + rise + fall) return 1f - Smooth((t - at - rise) / fall);
            return 0f;
        }

        public static int ShotAt(float t)
        {
            for (int i = 0; i < 7; i++) if (t >= Opens[i] && t < Opens[i + 1]) return i + 1;
            return 7;
        }

        public static Vector3 SableWalk(float t)
        {
            float u = Smooth(t / 7.6f);
            return Vector3.Lerp(new Vector3(-0.62f, 0f, 3.15f), new Vector3(-0.12f, 0f, 5.85f), u);
        }

        public static Vector3 ValeWalk(float lt)
        {
            float u = Smooth(Mathf.Clamp01((lt - 0.55f) / 5.3f));
            return new Vector3(Mathf.Lerp(-1.95f, 0.95f, u), 0f, -2.35f);
        }

        public static Vector3 QueueShift(float t)
        {
            float s = Smooth(Mathf.Clamp01((t - 54.4f) / 2.8f));
            return new Vector3(0f, 0f, .20f * s);
        }

        public static Vector3 LocalPoint(int shot, Vector3 p) =>
            shot >= 2 && shot <= 6 ? p + Interior : p;

        // Camera definition in world space for a scene time. Shared by the stage and the framing check.
        // Reduced motion holds a composed still frame and lets light, sound and the performers carry the beat.
        public static void CameraWorld(int shot, float t, out Vector3 position, out Vector3 aim, out float fov, bool calm = false)
        {
            Vector3 p, a;
            if (calm)
                t = shot == 1 ? 4.4f : shot == 2 ? 12f : shot == 3 ? 16f : shot == 4 ? 33f : shot == 5 ? 38.5f : shot == 7 ? 61f : t;
            if (shot == 1)
            {
                float u = Smooth(Mathf.Clamp01(t / 8f));
                p = Vector3.Lerp(new Vector3(2.65f, 1.12f, -8.6f), new Vector3(1.15f, 1.36f, -6.2f), u);
                a = Vector3.Lerp(new Vector3(0f, 3.5f, 8.4f), new Vector3(0f, 3.9f, 8.2f), u);
                fov = 44f;
            }
            else if (shot == 2)
            {
                float u = Smooth(Mathf.Clamp01((t - 8f) / 8f));
                p = Vector3.Lerp(new Vector3(0.25f, 1.56f, 1.72f), new Vector3(0.10f, 1.51f, 1.30f), u);
                a = new Vector3(0f, 1.25f, -1.15f);
                fov = 50f;
            }
            else if (shot == 3)
            {
                p = new Vector3(0.06f, 2.42f, 0.98f);
                float u = Smooth(Mathf.Clamp01((t - 21.2f) / 3.8f));
                a = Vector3.Lerp(new Vector3(-0.17f, 1.10f, 0.02f), new Vector3(-0.08f, 1.38f, -0.55f), u);
                fov = 46f;
            }
            else if (shot == 4)
            {
                p = new Vector3(0.22f, 1.55f, 1.35f);
                // Eases in on the lift while Sable talks, in time to see what the doors are hitting. Any closer cuts off the floor number.
                float u = Smooth(Mathf.Clamp01((t - 28.4f) / 2.8f));
                a = new Vector3(1.80f, Mathf.Lerp(1.36f, 1.50f, u), -4.78f);
                fov = Mathf.Lerp(46f, 41f, u);
            }
            else if (shot == 5)
            {
                p = new Vector3(0.0f, 1.60f, 1.60f);
                float u = Smooth(Mathf.Clamp01((t - 34.2f) / 4.3f));
                a = Vector3.Lerp(new Vector3(0.8f, 2.30f, -4.80f), new Vector3(-1.80f, 1.65f, -4.80f), u);
                fov = 54f;
            }
            else if (shot == 6)
            {
                p = new Vector3(0.10f, 1.51f, 1.30f);
                a = new Vector3(0f, 1.25f, -1.15f);
                fov = 50f;
            }
            else
            {
                float u = Smooth(Mathf.Clamp01((t - 52f) / 5.5f));
                p = Vector3.Lerp(new Vector3(0f, 1.18f, -0.30f), new Vector3(0f, 1.52f, -9.2f), u);
                a = Vector3.Lerp(new Vector3(0f, 2.95f, 8.1f), new Vector3(0f, 3.85f, 8.2f), u);
                fov = 50f;
            }
            Vector3 off = shot >= 2 && shot <= 6 ? Interior : Vector3.zero;
            position = p + off; aim = a + off;
        }

        // Face, sign and remembered-object anchors used by the editor framing check.
        public static List<FrameTarget> FrameSubjects(int shot, float t)
        {
            var list = new List<FrameTarget>();
            Vector3 I = Interior;
            void Add(string name, int s, Vector3 local, float radius) => list.Add(new FrameTarget { name = name, position = local + (s >= 2 && s <= 6 ? I : Vector3.zero), radius = radius });
            if (shot == 1)
            {
                Vector3 sw = SableWalk(t);
                Add("Sable face", 1, sw + Vector3.up * SableFace, .34f);
                Add("Seal", 1, new Vector3(0f, 4.49f, 7.82f), .45f);
            }
            else if (shot == 2)
            {
                float z = Mathf.Lerp(-1.55f, -1.15f, Smooth(Mathf.Clamp01((t - 8f) / 2.2f)));
                Add("Sable face", 2, new Vector3(0f, SableFace, z), .32f);
                Add("Malk face", 2, MalkSpot + Vector3.up * 1.48f, .30f);
                Add("Remembered tray thing", 2, TraySpot + Vector3.up * .12f, .20f);
            }
            else if (shot == 3)
            {
                // A top-down counter insert: no face, sign or remembered object is in this beat.
            }
            else if (shot == 4)
            {
                float z = SableDeskZ(t);
                Add("Sable face", 4, new Vector3(1.80f, SableFace, z), .32f);
                Add("Malk face", 4, new Vector3(1.10f, 1.48f, -0.20f), .32f);
                Add("Remembered wall thing", 4, WallSpot, .46f);
                if (t > 31f) Add("Leg in the doors", 4, new Vector3(1.39f, .55f, -3.74f), .14f);
                Add("Lift indicator", 4, new Vector3(1.80f, 2.95f, -4.76f), .25f);
            }
            else if (shot == 5)
            {
                Vector3 vp = ValeWalk(t - 34f);
                Add("Vale face", 5, vp + Vector3.up * 1.48f, .32f);
                Add("Door seal", 5, new Vector3(-2.06f, 3.34f, -4.76f), .39f);
                Add("Applicant badge", 5, new Vector3(-1.67f, 1.72f, -4.72f), .24f);
            }
            else if (shot == 6)
            {
                Add("Sable face", 6, new Vector3(0f, SableFace, -1.06f), .32f);
                Add("Malk face", 6, MalkSpot + Vector3.up * 1.48f, .30f);
            }
            else
            {
                Vector3 sh = QueueShift(t);
                Add("Sable door face", 7, new Vector3(0f, SableFace, 8.02f), .26f);
                for (int i = 0; i < QueueBase.Length; i++)
                {
                    Add("Queue " + (i + 1) + " face", 7, QueueBase[i] + sh + Vector3.up * 1.48f, .29f);
                    if (i == 2) Add("Remembered ticket", 7, QueueBase[i] + sh + new Vector3(.30f, 1.29f, .08f), .21f);
                }
                if (t > 53.7f)
                {
                    Add("Clerk face", 7, new Vector3(1.20f, 1.48f, .35f), .30f);
                    Add("New notice", 7, new Vector3(2.00f, 1.40f, .60f), .39f);
                }
                Add("Seal", 7, new Vector3(0f, 4.49f, 7.82f), .45f);
            }
            return list;
        }

        static float SableDeskZ(float t)
        {
            return Mathf.Lerp(-3.05f, -6.08f, Smooth(Mathf.Clamp01((t - 25f) / 5.0f)));
        }

        public void Build(Quarter quarter, GameObject[] cast, Phrasebook words, FinaleScenePlace[] remembered, Camera lens, bool calm)
        {
            q = quarter; eye = lens;
            oldBg = lens.backgroundColor; oldAmbMode = RenderSettings.ambientMode;
            oldAmbSky = RenderSettings.ambientSkyColor; oldAmbEq = RenderSettings.ambientEquatorColor; oldAmbGround = RenderSettings.ambientGroundColor;
            oldFog = RenderSettings.fogColor; oldFogOn = RenderSettings.fog; oldFogDensity = RenderSettings.fogDensity;
            oldFogMode = RenderSettings.fogMode; oldRenderSun = RenderSettings.sun;
            oldSunOn = q.sun && q.sun.enabled; oldSunColor = q.sun ? q.sun.color : Color.white;
            oldSunIntensity = q.sun ? q.sun.intensity : 1f; oldSunRot = q.sun ? q.sun.transform.rotation : Quaternion.identity;
            oldPageant = q.pageant && q.pageant.activeSelf;
            oldFinals = new bool[q.finals.Length];
            for (int i = 0; i < q.finals.Length; i++) oldFinals[i] = q.finals[i] && q.finals[i].activeSelf;
            foreach (var c in FindObjectsByType<Citizen>(FindObjectsInactive.Exclude))
            {
                if (!c) continue; hidden.Add(c.gameObject); hiddenWas.Add(c.gameObject.activeSelf);
                c.gameObject.SetActive(false);
            }
            var loose = q.transform.Find("Carbon sheet");
            if (loose) { hidden.Add(loose.gameObject); hiddenWas.Add(loose.gameObject.activeSelf); loose.gameObject.SetActive(false); }
            // The shots are composed for the bare street, so what the player did to it waits outside.
            var changes = q.transform.Find("Consequences");
            if (changes) { hidden.Add(changes.gameObject); hiddenWas.Add(changes.gameObject.activeSelf); changes.gameObject.SetActive(false); }
            if (q.pageant) q.pageant.SetActive(false);
            for (int i = 0; i < q.finals.Length; i++) if (q.finals[i]) q.finals[i].SetActive(false);
            var rainGo = q.transform.Find("Rain");
            rain = rainGo ? rainGo.GetComponent<ParticleSystem>() : null;
            if (rain) { oldRain = rain.emission.enabled; oldRainRate = rain.emission.rateOverTime.constant; var em = rain.emission; em.enabled = false; }
            MemoryBefore = Profiler.GetTotalAllocatedMemoryLong();
            PeakAllocated = MemoryBefore;

            ext = new GameObject("Exterior stage").transform;
            ext.SetParent(transform, false);
            inside = new GameObject("Interior stage").transform;
            inside.SetParent(transform, false);
            inside.localPosition = Interior;

            BuildExterior(cast, words, remembered, calm);
            BuildInterior(cast, words, remembered, calm);
            built = true;
        }

        GameObject Cast(GameObject[] cast, string name, Transform parent, Vector3 localPos, Quaternion rot, bool calm)
        {
            GameObject prefab = null;
            foreach (var g in cast) if (g && g.name == name) { prefab = g; break; }
            if (!prefab && cast.Length > 0) prefab = cast[0];
            var go = prefab ? Instantiate(prefab, parent) : new GameObject(name);
            if (!prefab) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = rot;
            var c = go.GetComponent<Citizen>();
            if (c)
            {
                c.distance = 0;
                c.haste = 1;
                c.calm = calm;
                c.phase = (localPos.x + localPos.z) * .17f + .4f;
                c.Watch(eye ? eye.transform : null);
            }
            return go;
        }

        static Bounds LocalBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(new Vector3(0, .9f, 0), new Vector3(.6f, 1.8f, .4f));
            var t = go.transform;
            var b = new Bounds(t.InverseTransformPoint(rs[0].bounds.center), Vector3.zero);
            foreach (var r in rs)
            {
                var bb = r.bounds;
                for (int i = 0; i < 8; i++)
                {
                    b.Encapsulate(t.InverseTransformPoint(new Vector3(
                        (i & 1) == 0 ? bb.min.x : bb.max.x, (i & 2) == 0 ? bb.min.y : bb.max.y,
                        (i & 4) == 0 ? bb.min.z : bb.max.z)));
                }
            }
            return b;
        }

        GameObject Box(Transform p, string name, Vector3 at, Vector3 size, int finish, Quaternion? rot = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name; g.transform.SetParent(p, false); g.transform.localPosition = at;
            g.transform.localRotation = rot ?? Quaternion.identity; g.transform.localScale = size;
            var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.GetComponent<Renderer>().sharedMaterial = q.palette[finish];
            return g;
        }

        GameObject Cyl(Transform p, string name, Vector3 at, float diameter, float height, int finish, Quaternion? rot = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            g.name = name; g.transform.SetParent(p, false); g.transform.localPosition = at;
            g.transform.localRotation = rot ?? Quaternion.identity; g.transform.localScale = new Vector3(diameter, height * .5f, diameter);
            var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.GetComponent<Renderer>().sharedMaterial = q.palette[finish];
            return g;
        }
        GameObject Ball(Transform p, string name, Vector3 at, Vector3 size, int finish)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = name; g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = size;
            var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.GetComponent<Renderer>().sharedMaterial = q.palette[finish];
            return g;
        }

        Transform Label(Transform p, string text, Vector3 at, float w, float h, Quaternion rot, string ink = "f6ecd4")
        {
            var g = new GameObject("Stage sign", typeof(RectTransform), typeof(Canvas));
            g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localRotation = rot; g.transform.localScale = Vector3.one * .005f;
            var canvas = g.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)g.transform; rt.sizeDelta = new Vector2(w * 200f, h * 200f);
            var child = new GameObject("Letters", typeof(RectTransform), typeof(CanvasRenderer));
            child.transform.SetParent(g.transform, false);
            var cr = (RectTransform)child.transform; cr.sizeDelta = rt.sizeDelta;
            var cut = child.AddComponent<Lettering>(); cut.raycastTarget = false;
            ColorUtility.TryParseHtmlString("#" + ink, out var c); cut.color = c;
            cut.Set(text, h * 200f * .64f, true, 0, default(Color32), default(Color32));
            return g.transform;
        }

        void BuildExterior(GameObject[] cast, Phrasebook words, FinaleScenePlace[] places, bool calm)
        {
            sableExt = Cast(cast, "Sable", ext, new Vector3(-0.62f, 0, 3.15f), Quaternion.identity, calm);
            citSableExt = sableExt.GetComponent<Citizen>();
            var sb = LocalBounds(sableExt);
            badgeExt = Box(sableExt.transform, "Warm badge", new Vector3(sb.max.x + .06f, sb.center.y - .10f, sb.center.z + .08f),
                new Vector3(.13f, .085f, .018f), Brass);
            Box(badgeExt.transform, "Warm patch", new Vector3(0, 0, .55f), new Vector3(.42f, .42f, .08f), Lit);
            badgeExt.transform.localRotation = Quaternion.Euler(8, 100, -6);

            // Outer gate bars the final pull-back passes.
            gate = new GameObject("Gate bars");
            gate.transform.SetParent(ext, false);
            foreach (float x in new[] { -2.4f, -1.75f, -1.15f, 1.15f, 1.75f, 2.4f })
                Cyl(gate.transform, "Gate bar", new Vector3(x, 1.35f, -0.60f), .07f, 2.7f, Coal);
            Box(gate.transform, "Gate lintel", new Vector3(0f, 2.72f, -0.60f), new Vector3(5.2f, .12f, .12f), Brass);
            Box(gate.transform, "Gate panel L", new Vector3(-1.78f, .13f, -0.60f), new Vector3(1.1f, .06f, .08f), Coal);
            Box(gate.transform, "Gate panel R", new Vector3(1.78f, .13f, -0.60f), new Vector3(1.1f, .06f, .08f), Coal);

            // Ministry seal above the doors.
            var seal = new GameObject("Ministry seal"); seal.transform.SetParent(ext, false);
            // Between the ENTRANCE sign and the canopy, touching neither.
            seal.transform.localPosition = new Vector3(0f, 4.49f, 7.82f); seal.transform.localScale = Vector3.one * .55f;
            Box(seal.transform, "Seal rim", Vector3.zero, new Vector3(1.46f, 1.46f, .07f), Scarlet);
            Box(seal.transform, "Seal dark", new Vector3(0, 0, -.04f), new Vector3(1.08f, 1.08f, .06f), Coal);
            Box(seal.transform, "Seal red", new Vector3(0, 0, -.075f), new Vector3(.76f, .76f, .05f), Scarlet);
            Box(seal.transform, "Seal ink", new Vector3(0, 0, -.105f), new Vector3(.45f, .45f, .04f), Coal);
            Box(seal.transform, "Seal heart", new Vector3(0, 0, -.13f), new Vector3(.22f, .22f, .035f), Lamp);
            sealExt = seal;
            lightSeal = new GameObject("Seal light").AddComponent<Light>();
            lightSeal.transform.SetParent(ext, false); lightSeal.transform.localPosition = new Vector3(0, 4.3f, 7.0f);
            lightSeal.type = LightType.Point; lightSeal.range = 8f; lightSeal.color = new Color(1f, .36f, .20f); lightSeal.intensity = 0f;
            lightDoor = new GameObject("Door glow").AddComponent<Light>();
            lightDoor.transform.SetParent(ext, false); lightDoor.transform.localPosition = new Vector3(0, 1.8f, 8.05f);
            lightDoor.type = LightType.Point; lightDoor.range = 3.8f; lightDoor.color = new Color(1f, .62f, .30f); lightDoor.intensity = 0f;

            // Queue outside, facing the Ministry.
            queue = new GameObject[QueueBase.Length];
            for (int i = 0; i < queue.Length; i++)
            {
                string[] names = { "Porter", "Conductor", "Reader", "Ilk", "Voss", "Quen", "Avra" };
                queue[i] = Cast(cast, names[i % names.Length], ext, QueueBase[i], Quaternion.identity, calm);
                queue[i].SetActive(false);
            }
            BuildTicket(places != null && places.Length > 2 ? places[2] : null);
            sableDoor = Cast(cast, "Sable", ext, new Vector3(0, 0, 8.04f), Quaternion.Euler(0, 180, 0), calm);
            citSableDoor = sableDoor.GetComponent<Citizen>();
            sableDoor.SetActive(false);
            doorGrille = new GameObject("Door grille");
            doorGrille.transform.SetParent(ext, false);
            Box(doorGrille.transform, "Doorway glow", new Vector3(0, 1.55f, 8.32f), new Vector3(2.2f, 2.8f, .08f), Lit);
            foreach (float x in new[] { -1.42f, -.72f, .72f, 1.42f })
                Cyl(doorGrille.transform, "Door grille bar", new Vector3(x, 1.35f, 7.88f), .06f, 2.7f, Coal);
            Box(doorGrille.transform, "Door grille top", new Vector3(0, 2.70f, 7.88f), new Vector3(3.1f, .10f, .10f), Brass);
            doorGrille.SetActive(false);
            // Clerk pasting a fresh morning notice on a small square notice board, visible from the pull-back.
            clerkExt = Cast(cast, "Reader", ext, new Vector3(1.20f, 0f, .35f), Quaternion.Euler(0, 72f, 0), calm);
            clerkExt.SetActive(false);
            notice = new GameObject("New morning notice");
            notice.transform.SetParent(ext, false);
            notice.transform.localPosition = new Vector3(2.00f, 1.40f, .60f);
            Box(notice.transform, "Notice board", new Vector3(0, 0, .035f), new Vector3(1.00f, .64f, .05f), Coal);
            Box(notice.transform, "Notice post L", new Vector3(-.38f, -.70f, .035f), new Vector3(.07f, 1.40f, .07f), Wood);
            Box(notice.transform, "Notice post R", new Vector3(.38f, -.70f, .035f), new Vector3(.07f, 1.40f, .07f), Wood);
            Box(notice.transform, "Notice paper", Vector3.zero, new Vector3(.86f, .50f, .025f), Paper);
            Label(notice.transform, "APPLICATIONS OPEN", new Vector3(0, 0, -.03f), .78f, .22f, Quaternion.identity, "0d0f12");
            notice.SetActive(false);

            sableExt.SetActive(false); badgeExt.SetActive(false); gate.SetActive(false); seal.SetActive(false); notice.SetActive(false);
            lightSeal.gameObject.SetActive(false); lightDoor.gameObject.SetActive(false);
        }

        void BuildTicket(FinaleScenePlace place)
        {
            var g = new GameObject("Remembered queue ticket");
            g.transform.SetParent(queue[2].transform, false);
            var b = LocalBounds(queue[2]);
            g.transform.localPosition = new Vector3(b.max.x + .10f, b.center.y + b.extents.y * .38f, b.center.z - .04f);
            g.transform.localRotation = Quaternion.Euler(0, 0f, 4f);
            if (place != null && place.remembered && place.card == "call.3" && place.option == 0)
            {
                Box(g.transform, "Audit ticket", Vector3.zero, new Vector3(.075f, .38f, .012f), Paper);
                for (int i = 0; i < 7; i++) Box(g.transform, "Audit rule", new Vector3(0, .14f - i * .045f, -.009f), new Vector3(.052f, .007f, .004f), Ink);
            }
            else if (place != null && place.remembered && place.card == "call.3" && place.option == 1)
            {
                Box(g.transform, "March ticket", Vector3.zero, new Vector3(.17f, .23f, .012f), Paper);
                Box(g.transform, "March overprint", new Vector3(0, .06f, -.009f), new Vector3(.135f, .045f, .004f), Red);
                Label(g.transform, "MARCH", new Vector3(0, -.035f, -.012f), .13f, .07f, Quaternion.identity, "0d0f12");
            }
            else
            {
                Box(g.transform, "Folded ticket", Vector3.zero, new Vector3(.13f, .075f, .03f), Paper);
            }
            ticket = g;
        }

        void BuildInterior(GameObject[] cast, Phrasebook words, FinaleScenePlace[] places, bool calm)
        {
            Box(inside, "Floor", new Vector3(0, -.06f, -1.2f), new Vector3(9.8f, .12f, 9.8f), Tile);
            Box(inside, "Ceiling", new Vector3(0, 4.18f, -1.2f), new Vector3(9.8f, .16f, 9.8f), Coal);
            Box(inside, "Left wall", new Vector3(-4.86f, 2.06f, -1.2f), new Vector3(.18f, 4.12f, 9.8f), Stone);
            Box(inside, "Right wall", new Vector3(4.86f, 2.06f, -1.2f), new Vector3(.18f, 4.12f, 9.8f), Stone);
            Box(inside, "Back wall", new Vector3(0, 2.06f, 3.56f), new Vector3(9.8f, 4.12f, .18f), Stone);
            Box(inside, "Far wall L", new Vector3(-3.82f, 2.06f, -4.98f), new Vector3(2.15f, 4.12f, .18f), Stone);
            Box(inside, "Far wall M", new Vector3(-0.02f, 2.06f, -4.98f), new Vector3(1.65f, 4.12f, .18f), Stone);
            Box(inside, "Far wall R", new Vector3(3.85f, 2.06f, -4.98f), new Vector3(2.10f, 4.12f, .18f), Stone);
            Box(inside, "Far wall top", new Vector3(0f, 3.62f, -4.98f), new Vector3(9.8f, 1.0f, .18f), Stone);
            Box(inside, "Carpet", new Vector3(0, .015f, -1.4f), new Vector3(1.25f, .02f, 6.4f), Red);

            // Check-in counter and grille.
            Box(inside, "Counter", new Vector3(0, .53f, 0f), new Vector3(3.8f, 1.06f, .56f), Wood);
            Box(inside, "Counter top", new Vector3(0, 1.075f, 0f), new Vector3(3.92f, .05f, .66f), Chalk);
            Box(inside, "Counter brass rail", new Vector3(0, .17f, -.31f), new Vector3(3.86f, .06f, .05f), Brass);
            Box(inside, "Grille top", new Vector3(0, 2.50f, -.23f), new Vector3(3.8f, .10f, .12f), Brass);
            Box(inside, "Grille sill", new Vector3(0, 1.14f, -.23f), new Vector3(3.8f, .07f, .10f), Brass);
            foreach (float x in new[] { -1.78f, -1.34f, -.90f, -.48f, .48f, .90f, 1.34f, 1.78f })
                Cyl(inside, "Grille bar", new Vector3(x, 1.82f, -.23f), .055f, 1.36f, Coal);

            // Counter lamp and tray.
            Box(inside, "Hanging shade", new Vector3(-0.65f, 2.63f, -.05f), new Vector3(.62f, .11f, .34f), Lamp);
            Cyl(inside, "Lamp cord", new Vector3(-0.65f, 3.4f, -.05f), .025f, 1.5f, Coal);
            lightCounter = new GameObject("Counter lamp").AddComponent<Light>();
            lightCounter.transform.SetParent(inside, false); lightCounter.transform.localPosition = new Vector3(-0.65f, 2.32f, -.10f);
            lightCounter.type = LightType.Point; lightCounter.range = 6.5f; lightCounter.color = new Color(1f, .70f, .40f); lightCounter.intensity = 2.6f;
            lightLift = new GameObject("Lobby fill").AddComponent<Light>();
            lightLift.transform.SetParent(inside, false); lightLift.transform.localPosition = new Vector3(-1.8f, 3.2f, -2.2f);
            lightLift.type = LightType.Point; lightLift.range = 7f; lightLift.color = new Color(.58f, .75f, 1f); lightLift.intensity = 1.1f;

            var tray = new GameObject("Grille tray"); tray.transform.SetParent(inside, false); tray.transform.localPosition = TraySpot;
            Box(tray.transform, "Tray", Vector3.zero, new Vector3(.52f, .025f, .32f), Brass);
            BuildTrayMemory(places != null && places.Length > 0 ? places[0] : null, tray.transform);

            ledger = new GameObject("Ledger"); ledger.transform.SetParent(inside, false); ledger.transform.localPosition = new Vector3(-.27f, 1.11f, -.02f);
            Box(ledger.transform, "Ledger cover", Vector3.zero, new Vector3(.60f, .025f, .42f), Red);
            Box(ledger.transform, "Pages", new Vector3(0, .018f, 0), new Vector3(.55f, .012f, .37f), Paper);
            Box(ledger.transform, "Spine", new Vector3(-.295f, .02f, 0), new Vector3(.025f, .025f, .41f), Ink);
            for (int i = 0; i < 5; i++) Box(ledger.transform, "Ruled line", new Vector3(.02f, .025f, .15f - i * .07f), new Vector3(.40f, .002f, .006f), Blue);
            Box(ledger.transform, "Old title", new Vector3(.03f, .026f, -.10f), new Vector3(.26f, .004f, .018f), Ink);
            Box(ledger.transform, "Old title strike", new Vector3(.03f, .028f, -.10f), new Vector3(.29f, .004f, .012f), Red);
            inkLine = new GameObject("Signature ink"); inkLine.transform.SetParent(ledger.transform, false);
            // It starts on the player's left and climbs, as a signature should.
            inkLine.transform.localPosition = new Vector3(.124f, .027f, .164f);
            Box(inkLine.transform, "Ink stroke", new Vector3(.13f, 0, 0), new Vector3(.26f, .004f, .018f), Ink);
            inkLine.transform.localRotation = Quaternion.Euler(0, 168f, 0);
            inkLine.SetActive(false);
            stampMark = new GameObject("Acting clerk stamp mark"); stampMark.transform.SetParent(ledger.transform, false);
            stampMark.transform.localPosition = new Vector3(-.06f, .030f, -.10f);
            Box(stampMark.transform, "Stamp border", Vector3.zero, new Vector3(.36f, .003f, .13f), Red);
            Box(stampMark.transform, "Stamp paper", new Vector3(0, .001f, 0), new Vector3(.33f, .003f, .10f), Paper);
            Label(stampMark.transform, "ACTING CLERK", new Vector3(0, .01f, 0), .31f, .085f, Quaternion.Euler(0, 180, 0) * Quaternion.Euler(90, 0, 0), "c4291c");
            stampMark.SetActive(false);

            // Props for the hand beats; only one shot's props are active at a time.
            pen = Hand("Oren hand and pen", Grips.Writing, 1.15f, true, Blue, Chalk);
            playerHand = Hand("Your signing hand", Grips.Writing, 1.35f, false, Coal, Red);
            stampArm = Hand("Oren stamp hand", Grips.Stamping, 1.25f, true, Blue, Chalk);
            thumb = Hand("Sable taking hand", Grips.Taking, 1.25f, false, Red, Brass);

            badgeInt = new GameObject("Badge on tray"); badgeInt.transform.SetParent(inside, false);
            Box(badgeInt.transform, "Badge", Vector3.zero, new Vector3(.13f, .018f, .085f), Brass);
            Box(badgeInt.transform, "Warm patch", new Vector3(0, .011f, -.018f), new Vector3(.045f, .004f, .035f), Lit);
            cup = new GameObject("Spare cup"); cup.transform.SetParent(inside, false);
            Cyl(cup.transform, "Cup", Vector3.zero, .095f, .13f, Paper);
            Cyl(cup.transform, "Tea", new Vector3(0, .068f, 0), .073f, .01f, Wood);
            boxHandle(cup.transform);
            form = new GameObject("First form"); form.transform.SetParent(inside, false);
            Box(form.transform, "Form paper", new Vector3(0, .012f, 0), new Vector3(.32f, .012f, .22f), Paper);
            Box(form.transform, "Form header", new Vector3(0, .020f, .075f), new Vector3(.25f, .003f, .018f), Red);

            // Sable and Malk at the counter.
            sableInt = Cast(cast, "Sable", inside, new Vector3(0, 0, -1.15f), Quaternion.identity, calm);
            citSableInt = sableInt.GetComponent<Citizen>();
            var sb = LocalBounds(sableInt);
            badgeWorn = new GameObject("Worn badge"); badgeWorn.transform.SetParent(sableInt.transform, false);
            badgeWorn.transform.localPosition = new Vector3(sb.center.x + .10f, sb.center.y + .26f, sb.max.z * .85f + .04f);
            Box(badgeWorn.transform, "Worn brass", Vector3.zero, new Vector3(.12f, .085f, .018f), Brass);
            Box(badgeWorn.transform, "Worn warm patch", new Vector3(0, 0, .012f), new Vector3(.045f, .045f, .004f), Lit);
            badgeWorn.SetActive(false);

            malkInt = Cast(cast, "Malk", inside, MalkSpot, Quaternion.Euler(0, 18f, 0), calm);
            citMalk = malkInt.GetComponent<Citizen>(); actMalk = malkInt.GetComponent<CounterAct>();
            if (actMalk) actMalk.expression = Expression.Neutral;

            // Desk carried into the lift.
            deskRoot = new GameObject("Old desk"); deskRoot.transform.SetParent(inside, false);
            Box(deskRoot.transform, "Desk top", new Vector3(0, 1.03f, 0), new Vector3(1.42f, .09f, .82f), Wood);
            Box(deskRoot.transform, "Desk apron", new Vector3(0, .91f, 0), new Vector3(1.28f, .16f, .74f), Wood);
            Box(deskRoot.transform, "Desk left drawer", new Vector3(-.37f, .62f, .39f), new Vector3(.46f, .26f, .05f), Ochre);
            Box(deskRoot.transform, "Desk right drawer", new Vector3(.37f, .62f, .39f), new Vector3(.46f, .26f, .05f), Ochre);
            Cyl(deskRoot.transform, "Desk knob L", new Vector3(-.37f, .62f, .43f), .05f, .07f, Brass, Quaternion.Euler(90, 0, 0));
            Cyl(deskRoot.transform, "Desk knob R", new Vector3(.37f, .62f, .43f), .05f, .07f, Brass, Quaternion.Euler(90, 0, 0));
            foreach (float x in new[] { -.59f, .59f })
                foreach (float z in new[] { -.34f, .36f })
                    Box(deskRoot.transform, "Desk leg", new Vector3(x, .47f, z), new Vector3(.09f, .94f, .09f), Wood);
            // One leg has come loose and sticks straight out in front. It is the only part that does not fit in the lift.
            strayLeg = new GameObject("Stray leg").transform; strayLeg.SetParent(deskRoot.transform, false);
            strayLeg.localPosition = new Vector3(.12f, .80f, .36f);
            // It crosses the doors at their middle and lolls to one side, so its length can be seen from the counter.
            Vector3 loll = new Vector3(-.53f, -.25f, 1.26f); var lie = Quaternion.LookRotation(loll);
            Box(strayLeg, "Protruding leg", loll * .5f, new Vector3(.16f, .16f, loll.magnitude), Chalk, lie);
            Box(strayLeg, "Leg foot", loll, new Vector3(.26f, .26f, .12f), Brass, lie);

            // Lift on the far wall, right of the frosted entrance, doors and red indicator.
            Box(inside, "Lift back", new Vector3(1.80f, 1.45f, -6.45f), new Vector3(2.0f, 2.9f, .12f), Coal);
            Box(inside, "Lift side L", new Vector3(.80f, 1.45f, -5.49f), new Vector3(.10f, 2.9f, 2.04f), Wood);
            Box(inside, "Lift side R", new Vector3(2.80f, 1.45f, -5.49f), new Vector3(.10f, 2.9f, 2.04f), Wood);
            Box(inside, "Lift ceiling", new Vector3(1.80f, 2.86f, -5.49f), new Vector3(2.0f, .10f, 2.04f), Lamp);
            Box(inside, "Lift floor", new Vector3(1.80f, .02f, -5.49f), new Vector3(2.0f, .04f, 2.04f), Tile);
            foreach (float x in new[] { .76f, 2.84f })
                Box(inside, "Lift jamb", new Vector3(x, 1.42f, -4.79f), new Vector3(.13f, 2.84f, .16f), Brass);
            Box(inside, "Lift lintel", new Vector3(1.80f, 2.84f, -4.79f), new Vector3(2.20f, .14f, .16f), Brass);
            liftDoorL = new GameObject("Lift door L").transform; liftDoorL.SetParent(inside, false);
            liftDoorR = new GameObject("Lift door R").transform; liftDoorR.SetParent(inside, false);
            Box(liftDoorL, "Door panel L", Vector3.zero, new Vector3(DoorShut, 2.55f, .08f), Zinc);
            Box(liftDoorR, "Door panel R", Vector3.zero, new Vector3(DoorShut, 2.55f, .08f), Zinc);
            Box(liftDoorL, "Door brass band L", new Vector3(0, -.55f, .047f), new Vector3(.80f, .08f, .02f), Brass);
            Box(liftDoorR, "Door brass band R", new Vector3(0, -.55f, .047f), new Vector3(.80f, .08f, .02f), Brass);
            lightCabin = new GameObject("Lift warm interior").AddComponent<Light>();
            lightCabin.transform.SetParent(inside, false); lightCabin.transform.localPosition = new Vector3(1.80f, 2.25f, -5.20f);
            lightCabin.type = LightType.Point; lightCabin.range = 3.8f; lightCabin.color = new Color(1f, .66f, .35f); lightCabin.intensity = 2.2f;
            liftIndicator = new GameObject("Lift indicator").transform; liftIndicator.SetParent(inside, false);
            Box(liftIndicator, "Indicator box", new Vector3(1.80f, 2.99f, -4.77f), new Vector3(.60f, .24f, .12f), Coal);
            Label(liftIndicator, "07", new Vector3(1.80f, 3.00f, -4.70f), .38f, .16f, Quaternion.Euler(0, 180, 0), "ffcb73");
            liftPips = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                liftPips[i] = Box(liftIndicator, "Indicator pip " + i, new Vector3(1.42f + i * .07f, 3.00f, -4.70f), new Vector3(.04f, .10f, .03f), i == 0 ? Lit : Coal);
            }

            // Remembered object on the wall beside the lift.
            wallRemembered = new GameObject("Remembered wall thing");
            wallRemembered.transform.SetParent(inside, false);
            wallRemembered.transform.localPosition = WallSpot;
            wallRemembered.transform.localScale = Vector3.one * 1.35f;
            BuildWallMemory(places != null && places.Length > 1 ? places[1] : null, wallRemembered.transform);

            // Frosted entrance doors, left of the lift, and the red seal above them.
            Box(inside, "Door lintel", new Vector3(-1.80f, 3.05f, -4.83f), new Vector3(2.24f, .16f, .22f), Coal);
            Box(inside, "Door jamb L", new Vector3(-2.85f, 1.48f, -4.83f), new Vector3(.14f, 2.96f, .22f), Coal);
            Box(inside, "Door jamb R", new Vector3(-.75f, 1.48f, -4.83f), new Vector3(.14f, 2.96f, .22f), Coal);
            Box(inside, "Frost L", new Vector3(-2.25f, 1.48f, -4.87f), new Vector3(.90f, 2.64f, .06f), Chalk);
            Box(inside, "Frost R", new Vector3(-1.35f, 1.48f, -4.87f), new Vector3(.90f, 2.64f, .06f), Chalk);
            Box(inside, "Door split", new Vector3(-1.80f, 1.48f, -4.84f), new Vector3(.045f, 2.7f, .07f), Coal);
            foreach (float x in new[] { -2.55f, -2.02f, -1.58f, -1.05f })
                Box(inside, "Frost handle", new Vector3(x, 1.32f, -4.79f), new Vector3(.05f, .32f, .08f), Brass);
            doorSeal = new GameObject("Door seal"); doorSeal.transform.SetParent(inside, false);
            doorSeal.transform.localPosition = new Vector3(-2.06f, 3.36f, -4.79f);
            Box(doorSeal.transform, "Door seal rim", Vector3.zero, new Vector3(.76f, .52f, .06f), Scarlet);
            Box(doorSeal.transform, "Door seal inner", new Vector3(0, 0, .04f), new Vector3(.64f, .40f, .04f), Red);
            Label(doorSeal.transform, "MCC", new Vector3(0, 0, .07f), .55f, .30f, Quaternion.Euler(0, 180, 0), "f6ecd4");
            lightSealDoor = new GameObject("Door seal light").AddComponent<Light>();
            lightSealDoor.transform.SetParent(inside, false); lightSealDoor.transform.localPosition = new Vector3(-2.06f, 3.2f, -4.2f);
            lightSealDoor.type = LightType.Point; lightSealDoor.range = 3.5f; lightSealDoor.color = new Color(1f, .30f, .18f); lightSealDoor.intensity = .9f;
            lightDawn = new GameObject("Frost dawn light").AddComponent<Light>();
            lightDawn.transform.SetParent(inside, false); lightDawn.transform.localPosition = new Vector3(-1.80f, 1.7f, -4.25f);
            lightDawn.type = LightType.Point; lightDawn.range = 6.0f; lightDawn.color = new Color(.48f, .70f, 1f); lightDawn.intensity = 1.5f;

            // Applicant as a shadow on the frosted doors.
            outsider = new GameObject("Applicant shadow"); outsider.transform.SetParent(inside, false);
            outsider.transform.localPosition = new Vector3(-2.05f, 0, -4.735f);
            Ball(outsider.transform, "Shadow head", new Vector3(0, 1.68f, 0), new Vector3(.24f, .30f, .03f), Coal);
            Box(outsider.transform, "Shadow body", new Vector3(0, 1.00f, 0), new Vector3(.44f, .92f, .03f), Coal);
            Box(outsider.transform, "Shadow legs", new Vector3(0, .38f, 0), new Vector3(.32f, .62f, .03f), Coal);
            Box(outsider.transform, "Shadow arm", new Vector3(.28f, .95f, -.03f), new Vector3(.13f, .66f, .03f), Coal, Quaternion.Euler(0, 0, -18));
            badgeOutsider = Box(outsider.transform, "Applicant badge", new Vector3(.38f, 1.28f, -.065f), new Vector3(.12f, .085f, .025f), Brass);
            outsider.SetActive(false);

            // Vale crossing the lobby.
            valeInt = Cast(cast, "Vale", inside, new Vector3(-1.65f, 0, -2.35f), Quaternion.Euler(0, 90, 0), calm);
            citVale = valeInt.GetComponent<Citizen>(); actVale = valeInt.GetComponent<CounterAct>();
            clipboard = new GameObject("Vale clipboard"); clipboard.transform.SetParent(valeInt.transform, false);
            var vb = LocalBounds(valeInt);
            clipboard.transform.localPosition = new Vector3(vb.center.x + .05f, vb.center.y + .12f, vb.max.z * .68f + .08f);
            Box(clipboard.transform, "Clipboard backing", Vector3.zero, new Vector3(.28f, .38f, .025f), Wood);
            Box(clipboard.transform, "Clipboard paper", new Vector3(0, 0, .022f), new Vector3(.23f, .32f, .012f), Paper);
            Box(clipboard.transform, "Clipboard clip", new Vector3(0, .17f, .03f), new Vector3(.14f, .045f, .02f), Brass);
            valeInt.SetActive(false);

            // Interior fill light.
            Box(inside, "Ceiling strip A", new Vector3(-1.5f, 4.09f, -2.0f), new Vector3(2.6f, .05f, .18f), Lamp);
            Box(inside, "Ceiling strip B", new Vector3(1.5f, 4.09f, -2.0f), new Vector3(2.6f, .05f, .18f), Lamp);
            sableInt.SetActive(false); malkInt.SetActive(false); pen.SetActive(false); playerHand.SetActive(false);
            stampArm.SetActive(false); thumb.SetActive(false); badgeInt.SetActive(false); cup.SetActive(false); form.SetActive(false);
            deskRoot.SetActive(false); outsider.SetActive(false); liftDoorL.gameObject.SetActive(true); liftDoorR.gameObject.SetActive(true);
            // The lift is built closed; shot 4 opens it.
            PlaceLiftDoors(DoorShut);
        }

        void boxHandle(Transform cupRoot)
        {
            Box(cupRoot, "Cup handle", new Vector3(.062f, .01f, 0), new Vector3(.035f, .085f, .028f), Paper);
        }

        // The origin of a hand is whatever it is holding, so a pose says where the nib, the stamp or the badge is.
        GameObject Hand(string name, Grips.Piece[] pieces, float size, bool left, int sleeve, int cuff)
        {
            var g = new GameObject(name); g.transform.SetParent(inside, false); g.transform.localScale = Vector3.one * size;
            float side = left ? -1f : 1f;
            foreach (var piece in pieces)
            {
                Vector3 a = piece.from, b = piece.to; a.x *= side; b.x *= side;
                Vector3 along = b - a;
                Box(g.transform, piece.name, (a + b) * .5f, new Vector3(piece.wide, piece.thick, along.magnitude),
                    piece.finish == Grips.Sleeve ? sleeve : piece.finish == Grips.Cuff ? cuff : piece.finish,
                    Quaternion.LookRotation(along, Mathf.Abs(along.normalized.y) > .95f ? Vector3.forward : Vector3.up));
            }
            g.SetActive(false);
            return g;
        }

        void BuildTrayMemory(FinaleScenePlace place, Transform tray)
        {
            trayRemembered = new GameObject("Remembered tray thing"); trayRemembered.transform.SetParent(tray, false);
            trayRemembered.transform.localPosition = new Vector3(0, .035f, 0);
            if (place != null && place.remembered && place.card == "copy" && place.option == 0)
            {
                for (int i = 0; i < 5; i++)
                    Box(trayRemembered.transform, "Promotion file leaf", new Vector3(0, i * .015f, 0), new Vector3(.36f, .012f, .24f), i == 4 ? Paper : Paper,
                        Quaternion.Euler(0, (i - 2) * 3f, 0));
                Box(trayRemembered.transform, "Carbon sheet corner", new Vector3(.04f, .045f, -.04f), new Vector3(.31f, .004f, .25f), Blue,
                    Quaternion.Euler(0, 12f, 0));
                Box(trayRemembered.transform, "File binding", new Vector3(-.17f, .04f, 0), new Vector3(.035f, .08f, .25f), Red);
            }
            else if (place != null && place.remembered && place.card == "copy" && place.option == 1)
            {
                Box(trayRemembered.transform, "Carbon copy", Vector3.zero, new Vector3(.36f, .012f, .25f), Paper, Quaternion.Euler(0, -5f, 0));
                Box(trayRemembered.transform, "First signature", new Vector3(-.07f, .012f, .04f), new Vector3(.10f, .003f, .015f), Ink, Quaternion.Euler(0, -10f, 0));
                Box(trayRemembered.transform, "Second signature", new Vector3(.06f, .012f, -.04f), new Vector3(.11f, .003f, .015f), Ink, Quaternion.Euler(0, 12f, 0));
                Box(trayRemembered.transform, "Carbon edge", new Vector3(0, .011f, .12f), new Vector3(.34f, .005f, .012f), Blue);
            }
            else
            {
                Box(trayRemembered.transform, "Blank form", Vector3.zero, new Vector3(.34f, .012f, .23f), Paper, Quaternion.Euler(0, 4f, 0));
                Box(trayRemembered.transform, "Form line", new Vector3(0, .01f, .05f), new Vector3(.26f, .003f, .012f), Blue);
            }
        }

        void BuildWallMemory(FinaleScenePlace place, Transform g)
        {
            // The wall faces +z towards the camera; labels face the camera with yaw 180.
            if (place != null && place.remembered && place.card == "chair" && place.option == 0)
            {
                Box(g, "Director door plate", Vector3.zero, new Vector3(.58f, .28f, .045f), Brass);
                Label(g, "DIRECTOR", new Vector3(0, 0, .035f), .50f, .16f, Quaternion.Euler(0, 180, 0), "0d0f12");
            }
            else if (place != null && place.remembered && place.card == "chair" && place.option == 1)
            {
                Cyl(g, "Fern pot", new Vector3(0, -.18f, 0), .25f, .22f, Brass);
                for (int i = 0; i < 6; i++)
                    Box(g, "Fern leaf", new Vector3(-.13f + i * .05f, .04f + (i % 2) * .06f, .02f), new Vector3(.075f, .34f, .026f), Green,
                        Quaternion.Euler(0, 0, -28f + i * 11f));
            }
            else if (place != null && place.remembered && place.card == "chair" && place.option == 2)
            {
                Box(g, "Fares sign", new Vector3(0, 0, 0), new Vector3(.60f, .26f, .04f), Paper);
                Label(g, "ADVANCE FARES ONLY", new Vector3(0, 0, .035f), .54f, .17f, Quaternion.Euler(0, 180, 0), "c4291c");
            }
            else
            {
                Box(g, "Coat hook", new Vector3(0, 0, 0), new Vector3(.15f, .20f, .08f), Wood);
                Cyl(g, "Coat hook peg", new Vector3(0, .06f, .11f), .045f, .16f, Brass, Quaternion.Euler(90, 0, 0));
            }
        }

        // How far each folding lift door reaches across. Shut is half the opening; the leg stops them just short of that.
        // A small face in a very large coat, which needs its own room behind the desk.
        const float SableFace = 1.36f, CoatRoom = .72f;
        public const float DoorShut = .95f, DoorLeg = .85f, DoorOpen = .14f;
        static readonly (float at, float reach)[] Doors =
        {
            (30.60f, DoorOpen), (31.60f, DoorLeg), (31.72f, DoorLeg), (32.02f, .42f), (32.35f, DoorLeg),
            (32.47f, DoorLeg), (32.70f, .56f), (32.95f, DoorLeg), (33.12f, DoorLeg), (33.75f, .46f)
        };

        // Doors, leg. Doors, leg. Doors. Leg. Then they give up. The knocks in Foley land on the same three moments.
        public static float DoorReach(float t)
        {
            if (t <= Doors[0].at) return Doors[0].reach;
            for (int i = 1; i < Doors.Length; i++)
            {
                if (t > Doors[i].at) continue;
                float u = (t - Doors[i - 1].at) / (Doors[i].at - Doors[i - 1].at);
                // They gather speed as they close and ease off as they open.
                u = Doors[i].reach > Doors[i - 1].reach ? u * u : Smooth(u);
                return Mathf.Lerp(Doors[i - 1].reach, Doors[i].reach, u);
            }
            return Doors[Doors.Length - 1].reach;
        }

        void PlaceLiftDoors(float reach)
        {
            // They fold up against the sides of the shaft, so the desk can pass between them.
            if (liftDoorL) { liftDoorL.localPosition = new Vector3(.85f + reach * .5f, 1.36f, -4.72f); liftDoorL.localScale = new Vector3(reach / DoorShut, 1f, 1f); }
            if (liftDoorR) { liftDoorR.localPosition = new Vector3(2.75f - reach * .5f, 1.36f, -4.72f); liftDoorR.localScale = new Vector3(reach / DoorShut, 1f, 1f); }
        }

        public void Pose(float t, float signProgress, bool signed, bool calm)
        {
            if (!built) return;
            int shot = ShotAt(t);
            CurrentShot = shot; CurrentTime = t;
            float lt = t - Opens[shot - 1];
            bool inner = shot >= 2 && shot <= 6;
            if (rain)
            {
                var emission = rain.emission;
                emission.enabled = shot == 1 && oldRain;
                if (emission.enabled) emission.rateOverTime = Mathf.Lerp(calm ? 0f : 1900f, 0f, Smooth(Mathf.Clamp01(t / 4.8f)));
            }
            if (inside.gameObject.activeSelf != inner) inside.gameObject.SetActive(inner);
            if (ext.gameObject.activeSelf != !inner) ext.gameObject.SetActive(!inner);
            CameraWorld(shot, t, out var cp, out var ca, out float fov, calm);
            if (eye)
            {
                eye.transform.position = cp;
                eye.transform.rotation = Quaternion.LookRotation(ca - cp, shot == 3 ? Vector3.back : Vector3.up);
                eye.fieldOfView = fov;
            }
            Look(shot, t, calm);
            if (sableInt) sableInt.SetActive(false);
            if (malkInt) malkInt.SetActive(false);
            if (valeInt) valeInt.SetActive(false);
            if (badgeWorn) badgeWorn.SetActive(false);
            if (badgeInt) badgeInt.SetActive(false);
            if (pen) pen.SetActive(false);
            if (playerHand) playerHand.SetActive(false);
            if (stampArm) stampArm.SetActive(false);
            if (thumb) thumb.SetActive(false);
            if (cup) cup.SetActive(false);
            if (form) form.SetActive(false);
            if (deskRoot) deskRoot.SetActive(false);
            if (outsider) outsider.SetActive(false);
            if (inner && shot != 4) PlaceLiftDoors(DoorShut);
            switch (shot)
            {
                case 1:
                    PoseShot1(t);
                    break;
                case 2:
                    PoseShot2(t, lt);
                    break;
                case 3:
                    PoseShot3(lt, signProgress, signed);
                    break;
                case 4:
                    PoseShot4(t, lt);
                    break;
                case 5:
                    PoseShot5(t, lt);
                    break;
                case 6:
                    PoseShot6(lt);
                    break;
                case 7:
                    PoseShot7(t);
                    break;
            }
        }

        void Look(int shot, float t, bool calm)
        {
            var cam = eye;
            Color sky;
            if (shot >= 2 && shot <= 6)
            {
                sky = new Color(.025f, .035f, .055f);
                if (cam) cam.backgroundColor = sky;
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = new Color(.12f, .15f, .21f);
                RenderSettings.ambientEquatorColor = new Color(.08f, .09f, .12f);
                RenderSettings.ambientGroundColor = new Color(.04f, .05f, .07f);
                RenderSettings.fog = false;
                if (q.sun) q.sun.enabled = false;
                RenderSettings.sun = null;
                float amber = shot == 5 ? Mathf.Lerp(.6f, 1f, Smooth(Mathf.Clamp01((t - 34f) / 8f))) : 1f;
                if (lightCounter) { lightCounter.intensity = 2.6f * amber; lightCounter.color = new Color(1f, .70f, .40f); }
                if (lightLift) lightLift.intensity = shot == 5 ? .7f : 1.1f;
                if (lightCabin) lightCabin.intensity = shot == 4 ? 2.4f : 1.7f;
                if (lightDawn)
                {
                    if (shot == 5)
                    {
                        float u = Smooth(Mathf.Clamp01((t - 34.4f) / 6.5f));
                        lightDawn.color = Color.Lerp(new Color(.45f, .68f, 1f), new Color(1f, .70f, .42f), u);
                        lightDawn.intensity = Mathf.Lerp(1.3f, 3.0f, u);
                    }
                    else { lightDawn.color = new Color(.42f, .62f, .92f); lightDawn.intensity = 1.15f; }
                }
                if (lightSealDoor) lightSealDoor.intensity = .9f;
                return;
            }
            if (q.sun) q.sun.enabled = true;
            RenderSettings.sun = q.sun;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            if (shot == 1)
            {
                float u = Smooth(Mathf.Clamp01(t / 7.5f));
                sky = Color.Lerp(new Color(.17f, .23f, .32f), new Color(.30f, .38f, .46f), u);
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = sky * .95f; RenderSettings.ambientEquatorColor = sky * .70f; RenderSettings.ambientGroundColor = sky * .46f;
                RenderSettings.fogColor = sky; RenderSettings.fogDensity = .022f;
                if (cam) cam.backgroundColor = sky;
                if (q.sun)
                {
                    q.sun.color = new Color(.64f, .78f, 1f); q.sun.intensity = Mathf.Lerp(.36f, .70f, u);
                    q.sun.transform.rotation = Quaternion.Euler(8f, 26f, 0f);
                }
                if (lightSeal) lightSeal.intensity = SealFlicker(t, calm);
                if (lightDoor) lightDoor.intensity = .3f;
            }
            else
            {
                float u = Smooth(Mathf.Clamp01((t - 52f) / 5.5f));
                // The sun clears the roofs while the camera backs away, so the square is brightest when the gate comes into view.
                sky = Color.Lerp(new Color(.62f, .45f, .37f), new Color(1f, .73f, .52f), u);
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = sky; RenderSettings.ambientEquatorColor = sky * .84f; RenderSettings.ambientGroundColor = sky * .58f;
                RenderSettings.fogColor = sky; RenderSettings.fogDensity = .019f;
                if (cam) cam.backgroundColor = sky;
                if (q.sun)
                {
                    q.sun.color = new Color(1f, .77f, .52f); q.sun.intensity = Mathf.Lerp(1.55f, 2.2f, u);
                    q.sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(15f, 24f, u), 31f, 0f);
                }
                if (lightSeal) lightSeal.intensity = 2.6f;
                if (lightDoor) lightDoor.intensity = 2.1f;
            }
        }

        static float SealFlicker(float t, bool calm)
        {
            if (t < .8f) return 0f;
            float on = Mathf.Clamp01((t - .8f) / .9f);
            float flick = !calm && t < 2.2f ? (Mathf.Sin(t * 27f) * .5f + .5f > .34f ? 1f : .25f) : 1f;
            return 2.7f * on * flick;
        }

        void PoseShot1(float t)
        {
            sableExt.SetActive(true); badgeExt.SetActive(true); gate.SetActive(false); notice.SetActive(false); doorGrille.SetActive(false);
            sableDoor.SetActive(false); clerkExt.SetActive(false); sealExt.SetActive(true); lightSeal.gameObject.SetActive(true); lightDoor.gameObject.SetActive(true);
            foreach (var g in queue) if (g) g.SetActive(false);
            var p = SableWalk(t);
            sableExt.transform.localPosition = p + Vector3.up * (.012f * Mathf.Abs(Mathf.Sin(t * 5.1f)));
            sableExt.transform.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.4f) * 1.2f, -6f + Mathf.Sin(t * 1.3f) * 4f, 0f);
        }

        void CommonInteriorActivity()
        {
            bool showSable = true;
        }

        void PoseShot2(float t, float lt)
        {
            ShowInteriorActors(sable: true, malk: true, vale: false, outsiderOn: false, desk: false);
            SetActorsActive(sableInt, true); SetActorsActive(malkInt, true); SetActorsActive(valeInt, false);
            sableInt.transform.localPosition = new Vector3(0f, 0f, Mathf.Lerp(-1.56f, -1.15f, Smooth(Mathf.Clamp01(lt / 2.2f))));
            sableInt.transform.localRotation = Quaternion.Euler(0, 0, 0);
            malkInt.transform.localPosition = MalkSpot;
            float lookTray = Pulse(lt, 3.9f, .45f, .65f);
            malkInt.transform.localRotation = Quaternion.Euler(0, 20f + 42f * lookTray, 0);
            badgeWorn.SetActive(false); badgeInt.SetActive(true); pen.SetActive(true); thumb.SetActive(false);
            // Sable puts the badge on the tray.
            float put = Smooth(Mathf.Clamp01((lt - 2.3f) / 1.1f));
            Vector3 from = new Vector3(-.05f, 1.08f, Mathf.Lerp(-1.25f, -1.05f, Smooth(Mathf.Clamp01(lt / 2.2f))));
            Vector3 to = TraySpot + new Vector3(0f, .055f, 0f);
            badgeInt.transform.localPosition = Vector3.Lerp(from, to, put);
            badgeInt.transform.localRotation = Quaternion.Euler(Mathf.Lerp(35f, 0f, put), 0, Mathf.Lerp(-18f, 0, put));
            // Oren turns the ledger and offers the pen.
            float turn = Smooth(Mathf.Clamp01((lt - 4.1f) / 1.0f));
            ledger.transform.localPosition = new Vector3(-.27f - .04f * turn, 1.11f, -.02f + .06f * turn);
            ledger.transform.localRotation = Quaternion.Euler(0, 12f - 18f * turn, 0);
            // He puts the nib on the line, below his own chin, and taps it twice.
            pen.transform.localPosition = Vector3.Lerp(new Vector3(-.34f, 1.20f, .02f), new Vector3(-.13f, 1.143f, .19f), Smooth(Mathf.Clamp01((lt - 4.2f) / 1.0f)))
                + Vector3.up * (.022f * (Pulse(lt, 5.5f, .1f, .1f) + Pulse(lt, 5.8f, .1f, .1f)));
            pen.transform.localRotation = Quaternion.Euler(0f, 42f, 0f);
            pen.SetActive(lt > 4.2f);
            inkLine.SetActive(false); stampMark.SetActive(false); stampArm.SetActive(false); playerHand.SetActive(false);
        }

        void PoseShot3(float lt, float signProgress, bool signed)
        {
            ShowInteriorActors(false, false, false, false, false);
            pen.SetActive(false); thumb.SetActive(false); playerHand.SetActive(true); stampArm.SetActive(false);
            badgeInt.SetActive(true); badgeWorn.SetActive(false);
            ledger.transform.localPosition = new Vector3(-.31f, 1.11f, .04f);
            ledger.transform.localRotation = Quaternion.Euler(0, -6f, 0);
            bool mark = lt >= 5.2f;
            stampMark.SetActive(mark); inkLine.SetActive(signProgress > 0f);
            inkLine.transform.localScale = new Vector3(Mathf.Clamp01(signProgress), 1f, 1f);
            // The nib comes in from the player's right, follows the ink, and leaves the way it came.
            float into = Smooth(Mathf.Clamp01((lt - .5f) / .5f));
            Vector3 away = new Vector3(-.62f, 1.24f, .86f);
            Vector3 nib = inside.InverseTransformPoint(inkLine.transform.TransformPoint(new Vector3(.26f, .002f, 0f)));
            if (signProgress > 0f && signProgress < 1f) nib += new Vector3(0f, 0f, .010f * Mathf.Sin(signProgress * 44f));
            else if (signProgress <= 0f) nib += Vector3.up * .035f;
            float lifting = Smooth(Mathf.Clamp01((lt - 4.1f) / .6f));
            playerHand.transform.localPosition = Vector3.Lerp(Vector3.Lerp(away, nib, into), away, lifting);
            playerHand.transform.localRotation = Quaternion.Euler(0, 164f, 0);
            playerHand.SetActive(lifting < 1f);
            // The stamp lands on its own mark.
            float stampDown = Pulse(lt, 4.9f, .28f, .35f);
            Vector3 mark0 = inside.InverseTransformPoint(stampMark.transform.position);
            stampArm.transform.localPosition = Vector3.Lerp(new Vector3(-.34f, 1.95f, -.40f), mark0 + Vector3.up * .004f, stampDown);
            stampArm.transform.localRotation = Quaternion.Euler(0, -6f, 0);
            stampArm.SetActive(lt > 4.85f && lt < 5.55f);
            // Warm badge slides out into the clear; Sable's hand comes down on it and takes it back.
            float slide = Smooth(Mathf.Clamp01((lt - 6.1f) / 1.4f));
            Vector3 b0 = TraySpot + new Vector3(0, .055f, 0);
            Vector3 b1 = new Vector3(.17f, 1.112f, -.05f);
            badgeInt.transform.localPosition = Vector3.Lerp(b0, b1, slide) + Vector3.up * (.08f * Pulse(lt, 6.0f, .25f, .4f));
            badgeInt.transform.localRotation = Quaternion.Euler(0, 0, 0);
            float th = Smooth(Mathf.Clamp01((lt - 7.35f) / .45f)), back = Smooth(Mathf.Clamp01((lt - 8.1f) / .8f));
            Vector3 taking = Vector3.Lerp(Vector3.Lerp(new Vector3(.17f, 1.36f, -.62f), b1, th), new Vector3(.17f, 1.30f, -.80f), back);
            thumb.transform.localPosition = taking;
            thumb.transform.localRotation = Quaternion.identity;
            thumb.SetActive(lt >= 7.3f);
            if (back > 0f) badgeInt.transform.localPosition = taking;
        }

        void PoseShot4(float t, float lt)
        {
            ShowInteriorActors(true, true, false, false, true);
            SetActorsActive(sableInt, true); SetActorsActive(malkInt, true); SetActorsActive(valeInt, false);
            deskRoot.SetActive(true); badgeWorn.SetActive(true); badgeInt.SetActive(false); pen.SetActive(false);
            playerHand.SetActive(false); stampArm.SetActive(false); thumb.SetActive(false);
            float go = Smooth(Mathf.Clamp01(lt / 5.0f));
            float sz = SableDeskZ(t);
            float sx = Mathf.Lerp(1.66f, 1.80f, go);
            sableInt.transform.localPosition = new Vector3(sx, 0, sz);
            float lookWall = Pulse(lt, 2.7f, .35f, .75f);
            sableInt.transform.localRotation = Quaternion.Euler(0, 28f * lookWall, 0);
            deskRoot.transform.localPosition = new Vector3(sx, 0, sz + CoatRoom);
            deskRoot.transform.localRotation = Quaternion.Euler(0, 0, 0);
            malkInt.transform.localPosition = new Vector3(1.10f, 0, -.20f);
            malkInt.transform.localRotation = Quaternion.Euler(0, 150f, 0);
            PlaceLiftDoors(DoorReach(t));
            // The leg jumps each time it is hit.
            float jolt = Pulse(t, 31.58f, .04f, .22f) + Pulse(t, 32.33f, .04f, .22f) + Pulse(t, 32.93f, .04f, .22f);
            strayLeg.localRotation = Quaternion.Euler(-4f * jolt, 0f, 5f * jolt);
            bool caught = t >= 31.6f;
            for (int i = 0; i < liftPips.Length; i++) liftPips[i].SetActive(!caught || i < 1);
            liftIndicator.localScale = Vector3.one * (caught ? 1f : 1f);
        }

        void PoseShot5(float t, float lt)
        {
            ShowInteriorActors(false, false, true, true, false);
            SetActorsActive(sableInt, false); SetActorsActive(malkInt, false); SetActorsActive(valeInt, true);
            var vp = ValeWalk(lt);
            valeInt.transform.localPosition = vp + Vector3.up * (.010f * Mathf.Abs(Mathf.Sin((lt + .4f) * 6.4f)));
            valeInt.transform.localRotation = Quaternion.Euler(0, 90f, 0);
            clock5(lt);
            float climb = Mathf.Clamp01(lt / 4.2f);
            int pips = Mathf.Clamp((int)(climb * 4.99f), 1, 4);
            for (int i = 0; i < liftPips.Length; i++) liftPips[i].SetActive(i < pips);
            // The fresh applicant lifts a brass badge to the glass.
            float rise = Smooth(Mathf.Clamp01((lt - 4.2f) / 1.7f));
            badgeOutsider.transform.localPosition = new Vector3(.38f, Mathf.Lerp(.98f, 1.70f, rise), -.065f);
            outsider.transform.localPosition = new Vector3(-2.05f, 0, -4.735f);
            outsider.SetActive(true);
            lightDawn.intensity = Mathf.Lerp(1.4f, 3.1f, Smooth(Mathf.Clamp01((lt - .4f) / 6.5f)));
            lightCabin.intensity = Mathf.Lerp(2.2f, 1.0f, Pulse(lt, 1.3f, 1.0f, 1.2f));
            liftDoorL.gameObject.SetActive(true); liftDoorR.gameObject.SetActive(true);
        }

        static float clock5(float t) => t;

        void PoseShot6(float lt)
        {
            ShowInteriorActors(true, true, false, false, false);
            SetActorsActive(sableInt, true); SetActorsActive(malkInt, true); SetActorsActive(valeInt, false);
            float lean = Smooth(Mathf.Clamp01((lt - .35f) / 2.3f));
            sableInt.transform.localPosition = new Vector3(0, 0, Mathf.Lerp(-1.15f, -.93f, lean));
            sableInt.transform.localRotation = Quaternion.Euler(0, 0, 0);
            malkInt.transform.localPosition = MalkSpot;
            malkInt.transform.localRotation = Quaternion.Euler(0, 20f + 10f * Pulse(lt, 6.6f, .5f, 1.0f), 0);
            badgeWorn.SetActive(true); badgeInt.SetActive(false); pen.SetActive(false); playerHand.SetActive(false);
            stampArm.SetActive(false); thumb.SetActive(false); inkLine.SetActive(false); stampMark.SetActive(false);
            ledger.transform.localPosition = new Vector3(-.27f, 1.11f, -.02f);
            ledger.transform.localRotation = Quaternion.Euler(0, 0, 0);
            float tap = Pulse(lt, 2.4f, .18f, .55f);
            float offer = Smooth(Mathf.Clamp01((lt - 3.1f) / .8f));
            float raise = Smooth(Mathf.Clamp01((lt - 1.9f) / .45f));
            if (citSableInt && citSableInt.armR && citSableInt.handR)
            {
                Quaternion chestArm = Quaternion.Euler(-24f - 10f * tap, 0f, -12f);
                Quaternion offerArm = Quaternion.Euler(-74f, 4f, 6f);
                citSableInt.armR.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Slerp(chestArm, offerArm, offer), raise);
                Quaternion chestHand = Quaternion.Euler(-116f - 10f * tap, 0f, 0f);
                Quaternion offerHand = Quaternion.Euler(-6f, 0f, 0f);
                citSableInt.handR.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Slerp(chestHand, offerHand, offer), raise);
            }
            cup.SetActive(true); form.SetActive(true);
            float slide = Smooth(Mathf.Clamp01((lt - 6.9f) / 1.3f));
            Vector3 c0 = new Vector3(-.10f, 1.145f, .10f), c1 = new Vector3(.05f, 1.145f, -.36f);
            cup.transform.localPosition = Vector3.Lerp(c0, c1, slide) + Vector3.up * (.018f * Mathf.Sin(Mathf.Clamp01(slide) * Mathf.PI));
            float take = Smooth(Mathf.Clamp01((lt - 8.25f) / .65f));
            cup.transform.localPosition += new Vector3(.07f * take, .13f * take, -.06f * take);
            cup.SetActive(lt < 9.45f);
            form.transform.localPosition = new Vector3(Mathf.Lerp(-.16f, .02f, take), .011f + .14f * take, Mathf.Lerp(-.04f, -.42f, take));
            form.transform.localRotation = Quaternion.Euler(0, -8f, 0);
            badgeWorn.transform.localScale = Vector3.one * (1f - .10f * tap);
        }

        void PoseShot7(float t)
        {
            sableExt.SetActive(false); badgeExt.SetActive(false); sealExt.SetActive(true); lightSeal.gameObject.SetActive(true); lightDoor.gameObject.SetActive(true);
            gate.SetActive(true); notice.SetActive(true); sableDoor.SetActive(true); doorGrille.SetActive(true);
            sableDoor.transform.localPosition = new Vector3(0, 0, 8.04f);
            sableDoor.transform.localRotation = Quaternion.Euler(0, 180, 0);
            clerkExt.SetActive(true);
            clerkExt.transform.localPosition = new Vector3(1.20f, 0f, .35f);
            clerkExt.transform.localRotation = Quaternion.Euler(0, 72f, 0);
            float hold = Mathf.Min(t, 57.5f);
            Vector3 sh = QueueShift(hold);
            for (int i = 0; i < queue.Length; i++)
            {
                queue[i].SetActive(true);
                var b = QueueBase[i];
                float shuffle = sh.z;
                queue[i].transform.localPosition = new Vector3(b.x, 0, b.z + shuffle) + Vector3.up * (.006f * Mathf.Sin(hold * 2.2f + i));
                float look = 0f;
                if (i == 1) look = -34f * Pulse(hold, 53.4f, .8f, 1.5f);
                if (i == 2) look = 16f * Pulse(hold, 53.2f, .8f, 2.0f);
                queue[i].transform.localRotation = Quaternion.Euler(0, look, 0);
            }
            float paste = Smooth(Mathf.Clamp01((hold - 53.8f) / .9f));
            notice.transform.localScale = new Vector3(1f, 1f, 1f) * Mathf.Lerp(.82f, 1f, paste);
            notice.transform.localRotation = Quaternion.Euler(0, 0f, Mathf.Lerp(-5f, 0f, paste));
            clerkExt.transform.localPosition = new Vector3(1.20f, 0f, .35f);
            float tap = Pulse(hold, 53.5f, .3f, .5f);
            clerkExt.transform.localRotation = Quaternion.Euler(0, 72f - 10f * tap, 5f * tap);
        }

        void ShowInteriorActors(bool sable, bool malk, bool vale, bool outsiderOn, bool desk)
        {
            // Nothing extra: Pose sets active flags explicitly for each shot.
        }

        void SetActorsActive(GameObject go, bool on)
        {
            if (go && go.activeSelf != on) go.SetActive(on);
        }

        public void SetTalk(string speaker, float level)
        {
            if (!built) return;
            string family = speaker ?? "";
            void Say(Citizen c, string name)
            {
                if (!c || !c.gameObject.activeInHierarchy) return;
                c.talk = family.EndsWith(name) ? level : 0f;
            }
            Say(citSableExt, "Sable"); Say(citSableDoor, "Sable"); Say(citSableInt, "Sable");
            Say(citMalk, "Malk"); Say(citVale, "Vale");
        }

        public void SetMoods(string speaker, float time)
        {
            if (!built) return;
            Expression calmNeutral = Expression.Neutral;
            // Malk listens to every line and reacts in small, deadpan ways.
            if (actMalk && malkInt && malkInt.activeInHierarchy)
            {
                Expression mood = Expression.Neutral;
                if (time >= 10.9f && time < 14.3f) mood = Expression.Suspicious;
                if (time >= 27.8f && time < 32.2f) mood = Expression.Smug;
                if (time >= 36.0f && time < 41.8f) mood = Expression.Alarmed;
                if (time >= 45.0f && time < 52f) mood = time < 47f ? Expression.Alarmed : Expression.Sulking;
                if (actMalk.expression != mood) actMalk.expression = mood;
            }
            if (citSableInt && sableInt.activeInHierarchy)
            {
                // Told once per change, because each telling starts the gesture again.
                int beat = time < 11f ? 0 : time < 16f ? 1 : time < 34f ? 2 : time < 45f ? 0 : 3;
                if (beat != sableBeat)
                {
                    sableBeat = beat;
                    citSableInt.SetMood(beat == 1 ? Expression.Sulking : beat == 2 ? Expression.Exhausted : beat == 3 ? Expression.Alarmed : Expression.Neutral,
                        beat == 1 ? "react" : beat == 2 ? "talkB" : beat == 3 ? "talkA" : "");
                }
            }
            if (actVale && valeInt && valeInt.activeInHierarchy)
            {
                Expression mood = time >= 34f && time < 42f ? Expression.Exhausted : Expression.Neutral;
                if (actVale.expression != mood) actVale.expression = mood;
            }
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
            if ((FramesObserved & 7) == 0)
            {
                long now = Profiler.GetTotalAllocatedMemoryLong();
                if (now > PeakAllocated) PeakAllocated = now;
            }
        }

        public void Dispose()
        {
            if (!built) return;
            built = false;
            gameObject.SetActive(false);
            for (int i = 0; i < q.finals.Length; i++) if (q.finals[i]) q.finals[i].SetActive(i < oldFinals.Length && oldFinals[i]);
            for (int i = 0; i < hidden.Count; i++) if (hidden[i]) hidden[i].SetActive(hiddenWas[i]);
            if (rain) { var em = rain.emission; em.enabled = oldRain; em.rateOverTime = oldRainRate; }
            if (q.sun) { q.sun.enabled = oldSunOn; q.sun.color = oldSunColor; q.sun.intensity = oldSunIntensity; q.sun.transform.rotation = oldSunRot; }
            RenderSettings.ambientMode = oldAmbMode; RenderSettings.ambientSkyColor = oldAmbSky; RenderSettings.ambientEquatorColor = oldAmbEq;
            RenderSettings.ambientGroundColor = oldAmbGround; RenderSettings.fog = oldFogOn; RenderSettings.fogColor = oldFog; RenderSettings.fogDensity = oldFogDensity;
            RenderSettings.fogMode = oldFogMode; RenderSettings.sun = oldRenderSun;
            if (eye) eye.backgroundColor = oldBg;
            if (q.pageant) q.pageant.SetActive(oldPageant);
            Destroy(gameObject);
        }
    }
}
