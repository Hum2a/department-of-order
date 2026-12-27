using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Veyr
{
    // Light, weather, cloth and the things the city remembers, for the three planned endings.
    public sealed partial class ShotStage
    {
        struct Fixture
        {
            public string ending, color;
            public int shot;
            public Vector3 at;
            public float power, range, from, to, waver;
            public bool shade, flare;
            public Fixture(string ending, int shot, float x, float y, float z, string color, float power, float range,
                bool shade = false, float from = -1, float to = -1, float waver = 0, bool flare = false)
            {
                this.ending = ending; this.shot = shot; at = new Vector3(x, y, z); this.color = color; this.power = power; this.range = range;
                this.shade = shade; this.from = from; this.to = to; this.waver = waver; this.flare = flare;
            }
        }

        const string Con = "Consolidation", Bet = "Betrayal", Col = "Collapse";
        const string Fire = "ff9238", Amber = "ffc07c", Night = "5f9cff", Alarm = "ff4a2c";
        // Every lamp that is not itself in the plan. Times are seconds into the ending.
        static readonly Fixture[] Rig =
        {
            new Fixture(Con,1,-1.45f,1.60f,2.45f,Amber,7,5,true), new Fixture(Con,1,.9f,2.5f,1.3f,"ffb878",7,6,true), new Fixture(Con,1,2.1f,2.5f,6.6f,Night,5,4),
            new Fixture(Con,2,-1.3f,2.6f,2.1f,Amber,9,5,true), new Fixture(Con,2,1.4f,2.7f,3.8f,"ffd9b0",3,5),
            new Fixture(Con,3,-1.4f,2.15f,2.95f,Amber,4,3.4f), new Fixture(Con,3,.2f,2.2f,2.9f,Amber,4,3.4f),
            new Fixture(Con,3,.45f,2.6f,.7f,"ffc68c",8,5.5f,true), new Fixture(Con,3,-.72f,2.6f,3.0f,Alarm,2,1.6f),
            // The corridor lamps go out one by one. The window, the seal and one lamp behind us do not.
            new Fixture(Con,4,1.25f,2.3f,.95f,Night,7,5,true), new Fixture(Con,4,0,2.4f,16.2f,Alarm,9,9), new Fixture(Con,4,-.5f,2.1f,-1.3f,"ffa860",5,5.5f,true),
            new Fixture(Con,4,0,1.9f,9,Alarm,5,9,false,27.4f),
            new Fixture(Con,5,-1.25f,2.1f,2.2f,Amber,5,4,false,-1,32.8f), new Fixture(Con,5,1.25f,2.1f,2.2f,Amber,5,4,false,-1,32.8f),
            new Fixture(Con,5,.2f,2.3f,.8f,"ffd0a0",6,4.5f,true,-1,32.8f), new Fixture(Con,5,.1f,2.25f,1.9f,Alarm,6,4,true),
            new Fixture(Con,6,-1.4f,2.2f,3.1f,Amber,4,3.4f,false,-1,43.6f), new Fixture(Con,6,1.3f,2.4f,3.1f,Amber,4,3.4f,false,-1,43.6f),
            new Fixture(Con,6,.5f,2.6f,.5f,"ffc68c",9,5.5f,true,-1,43.6f), new Fixture(Con,6,-1.1f,2.0f,2.9f,Alarm,3,3),
            new Fixture(Con,6,-.9f,2.3f,.6f,Alarm,8,5,true,43.6f),
            new Fixture(Con,7,.35f,2.4f,.2f,"ff5a38",10,5,true), new Fixture(Con,7,0,2.2f,1.85f,Alarm,4,2.6f), new Fixture(Con,7,-1.2f,.9f,.2f,"7a2a4a",4,4),

            new Fixture(Col,1,-1.42f,1.80f,-.12f,Fire,9,6.5f,true,-1,-1,.12f), new Fixture(Col,2,-1.42f,1.80f,-.12f,Fire,9,7,true,-1,-1,.12f),
            new Fixture(Col,3,-1.42f,1.80f,-.12f,Fire,9,7,true,-1,-1,.14f), new Fixture(Col,4,-1.42f,1.80f,-.12f,Fire,9,7,true,-1,-1,.14f),
            new Fixture(Col,5,-.62f,1.75f,-.05f,Fire,5,3.2f,true,-1,-1,.10f), new Fixture(Col,5,.6f,2.3f,-.6f,"ffb878",3,3.4f),
            new Fixture(Col,6,-1.42f,1.80f,-.12f,Fire,8,6.5f,true,-1,-1,.16f), new Fixture(Col,7,-1.42f,1.80f,-.12f,Fire,6,6,true,-1,57.6f,.2f),
            new Fixture(Col,7,-1.3f,1.9f,-.3f,"ffa445",46,17,true,-1,-1,0,true), new Fixture(Col,7,-.9f,3.4f,4.5f,"ff9a3c",34,12,false,-1,-1,0,true),
            new Fixture(Col,7,-.9f,3.6f,9.5f,"ff8a34",34,12,false,-1,-1,0,true)
        };

        // One raindrop, one second.
        static float Flare(float t)
        {
            float u = t - 55.8f;
            return u < 0 ? 0 : u < .10f ? u / .10f : u < .75f ? 1 - .18f * Mathf.Sin(u * 31) * Mathf.Sin(u * 31) : u < 1.5f ? 1 - Shots.Smooth((u - .75f) / .75f) : 0;
        }

        static Color Paint(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }
        static Color Tone(ShotRgb c) => new Color(c.r, c.g, c.b);

        void Mix(Scene s, float t)
        {
            var k = s.light; var keys = s.plan.lights;
            int i = 0;
            while (i < k.Length - 1 && t > keys[i + 1].t) i++;
            int j = Mathf.Min(i + 1, k.Length - 1);
            float u = j == i || t <= keys[i].t ? 0 : Shots.Smooth((t - keys[i].t) / Mathf.Max(.0001f, keys[j].t - keys[i].t));
            var fill = Color.Lerp(Tone(k[i].fill) * k[i].fillI, Tone(k[j].fill) * k[j].fillI, u);
            var sky = Color.Lerp(Tone(k[i].sky), Tone(k[j].sky), u);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            var sun = q.sun;
            if (plan.id == Bet)
            {
                eye.backgroundColor = Paint("dfeaf2");
                RenderSettings.ambientSkyColor = Paint("9fb8d0") * .92f; RenderSettings.ambientEquatorColor = Paint("a9a299") * .78f; RenderSettings.ambientGroundColor = Paint("8c7d68") * .62f;
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Paint("e4edf3");
                SetFog(9, 60);
                if (sun)
                {
                    sun.enabled = true; sun.shadows = LightShadows.Soft; sun.color = Paint("fff0d2"); sun.intensity = 2.5f;
                    // Low, hard and over your left shoulder: long shadows run away from you, up the steps.
                    sun.transform.rotation = Quaternion.Euler(33, 32, 0);
                }
                RenderSettings.sun = sun;
            }
            else if (plan.id == Col)
            {
                bool insert = CurrentShot == 5;
                float flash = CurrentShot == 7 ? Flare(t) : 0;
                var deep = Color.Lerp(Paint("0b1420"), Paint("050a12"), CurrentShot <= 1 ? 0 : CurrentShot == 2 ? Mathf.Clamp01((t - 9.5f) / 4) : 1);
                eye.backgroundColor = Color.Lerp(deep, Paint("3a1d10"), flash * .7f);
                RenderSettings.ambientSkyColor = Color.Lerp(Paint("2a3d58") * (insert ? .6f : .82f), Paint("7a4a28"), flash);
                RenderSettings.ambientEquatorColor = Color.Lerp(Paint("1c2a40") * (insert ? .5f : .82f), Paint("5a341c"), flash);
                RenderSettings.ambientGroundColor = Color.Lerp(Paint("101826") * .8f, Paint("331c10"), flash);
                RenderSettings.fog = !insert; RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogColor = Color.Lerp(Paint("111d2e"), Paint("4a2513"), flash); RenderSettings.fogDensity = .034f;
                if (sun)
                {
                    // Rain light from the far end of the street. It draws a thin blue edge round everybody in the queue.
                    sun.enabled = !insert; sun.shadows = LightShadows.Soft; sun.color = Paint("6fa8ff"); sun.intensity = .62f;
                    sun.transform.rotation = Quaternion.Euler(38, 196, 0);
                }
                RenderSettings.sun = sun;
            }
            else
            {
                eye.backgroundColor = sky;
                RenderSettings.fog = false;
                var room = Color.Lerp(fill * .16f, Paint("26344a") * .75f, .55f);
                RenderSettings.ambientSkyColor = room; RenderSettings.ambientEquatorColor = room * .85f; RenderSettings.ambientGroundColor = room * .62f;
                if (sun) sun.enabled = false;
                RenderSettings.sun = null;
            }
            foreach (var lamp in s.lamps)
            {
                float on = 1;
                if (lamp.flare) on = Flare(t);
                else
                {
                    if (lamp.from >= 0) on *= Mathf.Clamp01((t - lamp.from) / .12f);
                    if (lamp.to >= 0) on *= Mathf.Clamp01((lamp.to + .08f - t) / .08f);
                }
                if (lamp.waver > 0 && !calm)
                    on *= 1 + lamp.waver * (Mathf.Sin(t * 9.1f + lamp.phase) * .5f + Mathf.Sin(t * 14.7f) * .3f + Mathf.Sin(t * 23.3f + 2) * .2f);
                bool lit = on > .002f;
                if (lamp.light.enabled != lit) lamp.light.enabled = lit;
                if (lit) lamp.light.intensity = lamp.power * on;
            }
        }
        static void SetFog(float from, float to) { RenderSettings.fogStartDistance = from; RenderSettings.fogEndDistance = to; }

        // ---- cloth ----
        sealed class Cloth
        {
            const int Across = 10, Down = 18;
            public readonly Mesh mesh = new Mesh { name = "Banner cloth" };
            readonly Vector3[] points = new Vector3[(Across + 1) * (Down + 1) * 2], normals = new Vector3[(Across + 1) * (Down + 1) * 2];
            readonly float phase;
            public Cloth(float phase)
            {
                this.phase = phase; mesh.MarkDynamic();
                Bend(0, .5f);
                mesh.vertices = points;
                var tris = new List<int>(); int n = points.Length / 2;
                for (int y = 0; y < Down; y++)
                    for (int x = 0; x < Across; x++)
                    {
                        int a = y * (Across + 1) + x, b = a + 1, c = a + Across + 1, d = c + 1;
                        tris.AddRange(new[] { a, b, c, b, d, c, n + a, n + c, n + b, n + b, n + c, n + d });
                    }
                mesh.SetTriangles(tris, 0); mesh.bounds = new Bounds(Vector3.zero, new Vector3(1.1f, 1.1f, 1));
                Apply();
            }
            float Wave(float u, float v, float t, float wind)
            {
                float loose = Mathf.Lerp(.25f, 1, v);
                return loose * (.060f * Mathf.Sin(u * 13 + phase) + wind * (.055f * Mathf.Sin(v * 7 - t * 2.6f + phase) + .030f * Mathf.Sin(u * 6 + v * 4 - t * 3.7f)));
            }
            void Bend(float t, float wind)
            {
                int n = points.Length / 2;
                for (int y = 0; y <= Down; y++)
                    for (int x = 0; x <= Across; x++)
                    {
                        float u = x / (float)Across, v = y / (float)Down; int i = y * (Across + 1) + x;
                        points[i] = points[n + i] = new Vector3(u - .5f, .5f - v, Wave(u, v, t, wind));
                        // The cloth is drawn at the banner's size, so slopes are measured there too.
                        float du = (Wave(u + .02f, v, t, wind) - Wave(u - .02f, v, t, wind)) / .04f, dv = (Wave(u, v + .02f, t, wind) - Wave(u, v - .02f, t, wind)) / .04f;
                        normals[i] = new Vector3(du, -dv, -1).normalized; normals[n + i] = -normals[i];
                    }
            }
            void Apply() { mesh.vertices = points; mesh.normals = normals; }
            public void Hang(float t, bool calm) { Bend(t, calm ? .35f : 1); Apply(); }
        }

        // ---- fire, steam and rain ----
        Material soft;
        Material SoftInk(Material from)
        {
            var m = new Material(from ? from : q.palette[10]) { name = "Soft light" };
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Soft round", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Clamp01(1 - new Vector2(x - 31.5f, y - 31.5f).magnitude / 31f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(255 * d * d * (3 - 2 * d)));
                }
            tex.SetPixels32(px); tex.Apply(false, true);
            m.mainTexture = tex; m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", Color.white);
            made.Add(m); made.Add(tex);
            return m;
        }

        sealed class Puff
        {
            public ShotThing thing;
            public Transform[] wisps;
            public Renderer[] skins;
            public Color tint;
            public float tall, wide, speed;
            public bool flame;
            static readonly int Base = Shader.PropertyToID("_BaseColor");
            static MaterialPropertyBlock block;
            public void Rise(float t, bool on, Quaternion toward)
            {
                block ??= new MaterialPropertyBlock();
                for (int i = 0; i < wisps.Length; i++)
                {
                    if (skins[i].enabled != on) skins[i].enabled = on;
                    if (!on) continue;
                    float life = Mathf.Repeat(t * speed + i / (float)wisps.Length, 1), sway = Mathf.Sin(t * 1.9f + i * 2.4f);
                    wisps[i].localPosition = flame ? new Vector3(sway * .035f, life * tall, 0) : new Vector3(sway * .05f * (.4f + life), life * tall, 0);
                    float w = flame ? wide * (1.05f - .75f * life) : wide * (.45f + life);
                    wisps[i].localScale = new Vector3(w, flame ? w * 1.7f : w * 1.25f, 1);
                    wisps[i].rotation = toward;
                    var c = tint; if (flame) c = Color.Lerp(tint, new Color(1, .28f, .06f), life);
                    c.a = tint.a * Mathf.Sin(Mathf.Clamp01(life * 1.02f) * Mathf.PI);
                    block.SetColor(Base, c); skins[i].SetPropertyBlock(block);
                }
            }
        }

        Puff Wisps(Transform parent, Vector3 at, ShotThing th, int count, Color tint, float tall, float wide, float speed, bool flame)
        {
            var root = new GameObject(flame ? "Flame" : "Steam").transform; root.SetParent(parent, false); root.localPosition = at;
            var p = new Puff { thing = th, tint = tint, tall = tall, wide = wide, speed = speed, flame = flame, wisps = new Transform[count], skins = new Renderer[count] };
            for (int i = 0; i < count; i++)
            {
                var g = Solid(root, "Wisp", PrimitiveType.Quad, Vector3.zero, Vector3.one, soft);
                p.wisps[i] = g.transform; p.skins[i] = g.GetComponent<Renderer>(); p.skins[i].shadowCastingMode = ShadowCastingMode.Off;
            }
            return p;
        }
        Puff Steam(Transform parent, ShotThing th) =>
            Wisps(parent, new Vector3(th.x, th.y - th.h * .6f, th.z), th, 6, new Color(.93f, .86f, .78f, .17f), .55f, .26f, .34f, false);

        sealed class Streaks { public Transform sheet; public float speed, tall; }
        readonly List<Streaks> storm = new List<Streaks>();
        Transform stormRoot, glow;

        void Weather(Scene s, float t)
        {
            bool wet = plan.id == Col && CurrentShot != 5;
            if (stormRoot && stormRoot.gameObject.activeSelf != wet) stormRoot.gameObject.SetActive(wet);
            if (wet && stormRoot)
                foreach (var r in storm)
                {
                    var p = r.sheet.localPosition; p.y = -Mathf.Repeat((calm ? t * .35f : t) * r.speed, r.tall); r.sheet.localPosition = p;
                }
            if (glow)
            {
                float f = CurrentShot == 7 ? Flare(t) : 0;
                glow.gameObject.SetActive(f > .01f);
                if (f > .01f) { glow.localScale = Vector3.one * (1.1f + .8f * f); glow.rotation = eye.transform.rotation; }
            }
        }

        static readonly ShotThing Always = new ShotThing();
        void Dress(Scene s, int number)
        {
            var root = s.root.transform;
            if (plan.id == Bet && number == 7)
            {
                // Rain left over from every other day.
                foreach (var (x, z, r) in new[] { (-.35f, 1.95f, 1.25f), (.42f, 1.62f, .72f), (-1.12f, 2.28f, .66f), (.10f, 2.45f, .80f) })
                    Rod(root, "Puddle", new Vector3(x, .006f + r * .004f, z), r * 1.5f, .006f, "6f93ab");
            }
            if (plan.id != Col) return;
            var pot = new Vector3(-1.5f, 1.50f, .06f);
            if (number != 5) s.puffs.Add(Wisps(root, pot, number == 7 ? new ShotThing { visibleTo = 57.4f } : Always, 6, new Color(1, .62f, .20f, .85f), .30f, .24f, 1.5f, true));
            if (number == 7)
            {
                var g = Solid(root, "Raindrop flare", PrimitiveType.Quad, new Vector3(-1.5f, 1.72f, -.02f), Vector3.one, soft);
                var block = new MaterialPropertyBlock(); block.SetColor("_BaseColor", new Color(1, .72f, .30f, .95f)); g.GetComponent<Renderer>().SetPropertyBlock(block);
                g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; glow = g.transform;
            }
            if (stormRoot) return;
            stormRoot = new GameObject("Rain").transform; stormRoot.SetParent(transform, false);
            var luck = new System.Random(57);
            for (int layer = 0; layer < 3; layer++)
            {
                const float tall = 6;
                var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = 0; i < 130; i++)
                {
                    float x = (float)luck.NextDouble() * 5.2f - 2.6f, y = (float)luck.NextDouble() * tall, z = -.4f + (float)luck.NextDouble() * 13;
                    // The stall has a roof, as far as anybody can tell from under it.
                    if (x < .25f && z < 1.1f) z += 2;
                    float len = .16f + .2f * (float)luck.NextDouble();
                    for (int copy = 0; copy < 2; copy++)
                    {
                        int n = v.Count; float h = y + copy * tall;
                        v.Add(new Vector3(x - .004f, h, z)); v.Add(new Vector3(x + .004f, h, z)); v.Add(new Vector3(x - .004f, h + len, z)); v.Add(new Vector3(x + .004f, h + len, z));
                        uv.Add(new Vector2(.5f, 0)); uv.Add(new Vector2(.5f, 0)); uv.Add(new Vector2(.5f, 1)); uv.Add(new Vector2(.5f, 1));
                        tri.AddRange(new[] { n, n + 2, n + 1, n + 1, n + 2, n + 3, n, n + 1, n + 2, n + 1, n + 3, n + 2 });
                    }
                }
                var m = new Mesh { name = "Rain sheet" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.bounds = new Bounds(new Vector3(0, 6, 5), new Vector3(8, 14, 16)); made.Add(m);
                var g = new GameObject("Rain sheet", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(stormRoot, false);
                g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = soft; r.shadowCastingMode = ShadowCastingMode.Off;
                var tint = new MaterialPropertyBlock(); tint.SetColor("_BaseColor", new Color(.60f, .76f, 1, .42f)); r.SetPropertyBlock(tint);
                storm.Add(new Streaks { sheet = g.transform, speed = 7.5f + layer * 1.6f, tall = tall });
            }
        }

        // ---- the things you did ----
        void Recall(Transform p, ShotThing th, int number)
        {
            FinaleScenePlace place = null;
            foreach (var r in plan.remembered) if (r.key == th.rememberedKey) number = r.shotIndex;
            foreach (var x in places ?? Array.Empty<FinaleScenePlace>()) if (x != null && x.ending == plan.id && x.shot == "Shot " + number) place = x;
            int o = place != null && place.remembered ? place.option : -1;
            string card = place != null && place.remembered ? place.card : "";
            if (o >= 0) Remembered++;
            float w = th.w, h = th.h;
            void Card(string text, string paper, string ink, float turn = 0, float wide = 1, float tall = 1)
            {
                var g = new GameObject("Card").transform; g.SetParent(p, false); g.localRotation = Quaternion.Euler(0, 0, turn);
                Box(g, "Card", Vector3.zero, new Vector3(w * wide, h * tall, .02f), paper);
                if (text != "") Words(g, text, new Vector3(0, 0, -.017f), w * wide, h * tall, ink);
            }
            void Ring(Vector3 at, float size)
            {
                for (int i = 0; i < 12; i++)
                    Box(p, "Brass ring", at + Quaternion.Euler(0, i * 30, 0) * new Vector3(0, 0, size), new Vector3(size * .55f, size * .16f, size * .16f), "e9bd58", Quaternion.Euler(0, i * 30, 0));
                for (int i = 0; i < 4; i++)
                {
                    var turn = Quaternion.Euler(0, 70 + i * 38, 0);
                    Box(p, "Commemorative key", at + turn * new Vector3(0, .01f + i * .008f, size * 2.1f), new Vector3(size * .24f, size * .14f, size * 1.9f), i == 1 ? "c62d22" : "d6a13e", turn);
                    Rod(p, "Commemorative key bow", at + turn * new Vector3(0, .01f + i * .008f, size * 1.25f), size * .8f, size * .16f, "e9bd58");
                    Box(p, "Commemorative key tooth", at + turn * new Vector3(size * .2f, .01f + i * .008f, size * 2.8f), new Vector3(size * .4f, size * .14f, size * .22f), "d6a13e", turn);
                }
            }
            void Wax(Vector3 at, float size)
            {
                Rod(p, "Saucer dish", at, size * 2.4f, size * .16f, "d9cdb4");
                Rod(p, "Wax", at + new Vector3(0, size * .16f, 0), size * 1.4f, size * .18f, "a82d24");
                Box(p, "Key print", at + new Vector3(0, size * .27f, 0), new Vector3(size * .22f, size * .03f, size * .9f), "6a1712");
                Rod(p, "Candle end", at + new Vector3(size * 1.6f, size * .5f, size * .2f), size * .5f, size, "e8dcc4");
                Rod(p, "Wick", at + new Vector3(size * 1.6f, size * 1.08f, size * .2f), size * .06f, size * .2f, "1b1b1b");
            }
            switch (th.rememberedKey)
            {
                case "desk":
                {
                    var at = new Vector3(0, -.09f, 0);
                    if (o == 0) Ring(at, .085f); else if (o == 1) Wax(at, .085f);
                    else for (int i = 0; i < 3; i++) Box(p, "Paperclip", at + new Vector3((i - 1) * .018f, 0, i * .01f), new Vector3(.008f, .008f, .13f - i * .025f), "aeb8bd");
                    break;
                }
                case "plate":
                    if (o == 0)
                    {
                        // Room left for a longer title.
                        Box(p, "Brass plate", Vector3.zero, new Vector3(w * 1.12f, h, .035f), "d1a043");
                        Words(p, "RECORDS", new Vector3(-w * .28f, h * .20f, -.022f), w * .52f, h * .42f, "1a130a");
                        for (int i = 0; i < 2; i++) Box(p, "Empty line", new Vector3(w * (i == 0 ? .28f : 0), h * (i == 0 ? .06f : -.26f), -.02f), new Vector3(w * (i == 0 ? .44f : .98f), .010f, .006f), "8a6424");
                    }
                    else if (o == 1) Card("R C RDS\nOFF CE", "b58a3a", "1a130a");
                    else if (o == 2)
                    {
                        Card("RECORDS\nOFFICE", "c8963f", "1a130a");
                        foreach (float x in new[] { -.245f, .04f }) for (int i = 0; i < 2; i++)
                            Rod(p, "Vowel hinge", new Vector3(w * x + (i - .5f) * .035f, h * .43f, -.03f), .022f, .03f, "f0d48a", Quaternion.Euler(0, 0, 90));
                    }
                    else Card("", "a88a52", "1a130a");
                    break;
                case "rent":
                    if (o == 0)
                    {
                        Box(p, "Brass coin box", new Vector3(0, .02f, 0), new Vector3(.12f, .26f, .20f), "c8963f");
                        Box(p, "Slot", new Vector3(-.064f, .06f, 0), new Vector3(.006f, .012f, .09f), "151515");
                        Rod(p, "Brass coin", new Vector3(-.09f, .09f, 0), .07f, .008f, "f0c25a", Quaternion.Euler(0, 0, 0));
                    }
                    else if (o == 1)
                    {
                        Box(p, "Line", new Vector3(.05f, .36f, 0), new Vector3(.008f, .008f, 1.1f), "d9cdb4");
                        Box(p, "Shirt", new Vector3(.03f, .12f, 0), new Vector3(.03f, .46f, .34f), "aeb4b6");
                        foreach (int side in new[] { -1, 1 }) Box(p, "Shirt sleeve end", new Vector3(.03f, .20f, side * .24f), new Vector3(.028f, .30f, .13f), "a2a9ac", Quaternion.Euler(side * -28, 0, 0));
                        foreach (int side in new[] { -1, 1 }) Box(p, "Peg", new Vector3(.03f, .36f, side * .1f), new Vector3(.02f, .06f, .02f), "b98a4e");
                    }
                    else if (o == 2)
                    {
                        Rod(p, "Umbrella stand", new Vector3(0, -.08f, 0), .20f, .28f, "8a6424");
                        for (int i = 0; i < 3; i++) Rod(p, "Umbrella", new Vector3(0, .12f, (i - 1) * .05f), .035f, .52f, i == 1 ? "1d2933" : "42342c", Quaternion.Euler((i - 1) * 9, 0, 6));
                        Rod(p, "Flag stick", new Vector3(-.03f, .24f, .03f), .012f, .55f, "d6cbb1"); Box(p, "Small flag", new Vector3(-.03f, .44f, .11f), new Vector3(.006f, .12f, .16f), "c62d22");
                    }
                    else Box(p, "Key print in dust", new Vector3(0, -.20f, 0), new Vector3(.03f, .006f, .16f), "8a8172");
                    break;
                case "tin":
                {
                    float r = th.radius;
                    Rod(p, "Collection tin", Vector3.zero, r * 2, th.h, "8f2a22"); Rod(p, "Brass rim", new Vector3(0, th.h * .5f, 0), r * 2.08f, .03f, "c8963f");
                    Rod(p, "Tin mouth", new Vector3(0, th.h * .5f + .012f, 0), r * 1.8f, .012f, "1a1210");
                    Words(p, "FOR THE\nBANNERS", new Vector3(0, 0, -r - .012f), r * 1.7f, th.h * .6f, "f6ecd4");
                    var top = new Vector3(0, th.h * .5f + .035f, 0);
                    if (o == 0) Ring(top, .07f); else if (o == 1) Wax(top, .075f);
                    else Box(p, "Blank slip", top + new Vector3(0, .05f, 0), new Vector3(.16f, .15f, .006f), "f4ead4", Quaternion.Euler(20, 12, 8));
                    break;
                }
                case "call":
                    if (o == 0) { Card("INVOICE\nTO:        ", "f1e8d2", "8c1d17", 3, .78f); for (int i = 0; i < 2; i++) Box(p, "Rule", new Vector3(0, -h * (.28f + i * .1f), -.02f), new Vector3(w * .55f, .006f, .004f), "8c1d17"); }
                    else if (o == 1)
                    {
                        Card("THE VEYR\nEAR", "ddd6c4", "15191e", -3);
                        // Yours. In the margin.
                        Rod(p, "Ear", new Vector3(w * .37f, -h * .12f, -.02f), .075f, .008f, "bb8061", Quaternion.Euler(90, 0, 0)); Rod(p, "Ear lobe", new Vector3(w * .35f, -h * .24f, -.02f), .045f, .008f, "bb8061", Quaternion.Euler(90, 0, 0));
                        Rod(p, "Ear inside", new Vector3(w * .365f, -h * .13f, -.026f), .038f, .008f, "7c4b36", Quaternion.Euler(90, 0, 0));
                    }
                    else Card("THE VEYR\nTIMES", "ddd6c4", "15191e", -3);
                    break;
                case "press":
                    if (o == 0) Card("WARD 6\nNOW WARD 6", "c8963f", "15191e", -2);
                    else if (o == 1) Card("NOTHING\nTO SEE", "f1e8d2", "a01d17", 2, 1.05f, 1.12f);
                    else Card("", "efe5cd", "15191e", -3);
                    break;
                case "salt":
                {
                    void Tower(float x, float s)
                    {
                        Box(p, "Salt block", new Vector3(x, -.12f * s, 0), new Vector3(.17f, .12f, .15f) * s, "e9e2d3"); Box(p, "Salt block", new Vector3(x, .03f * s, 0), new Vector3(.10f, .20f, .10f) * s, "f2ecde");
                        Box(p, "Salt block", new Vector3(x, .15f * s, 0), new Vector3(.13f, .025f, .12f) * s, "ded5c2"); Rod(p, "Salt grit", new Vector3(x, -.18f * s, 0), .26f * s, .012f, "f6f1e6");
                    }
                    if (o == 0) Tower(0, 1.25f);
                    else if (o == 1)
                    {
                        Rod(p, "Salt cellar", new Vector3(0, -.09f, 0), .13f, .16f, "dfe6ea"); Rod(p, "Salt cellar top", new Vector3(0, .01f, 0), .10f, .05f, "c8963f");
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI / 2 + .785f; var at = new Vector3(Mathf.Cos(a) * .17f, -.08f, Mathf.Sin(a) * .17f);
                            Rod(p, "Brass post", at, .02f, .2f, "d6a13e");
                            float b = a + Mathf.PI / 2; var to = new Vector3(Mathf.Cos(b) * .17f, -.08f, Mathf.Sin(b) * .17f);
                            Box(p, "Velvet rope", (at + to) * .5f + new Vector3(0, .035f, 0), new Vector3(.026f, .026f, (to - at).magnitude), "a01d2a", Quaternion.LookRotation(to - at));
                        }
                    }
                    else if (o == 2) { Tower(-.12f, .85f); Tower(.13f, .85f); }
                    else Rod(p, "Clean patch", new Vector3(0, -.19f, 0), .2f, .004f, "c79a6c");
                    break;
                }
                case "call.7":
                    Card(o == 0 ? "ROOF COUNCIL\nSUMMONS" : o == 1 ? "SOUP\nOPTIONAL" : "", "efe5cd", "a01d17", -2);
                    if (o == 1) Box(p, "Butter", new Vector3(0, -h * .18f, -.024f), new Vector3(w * .74f, .045f, .012f), "f0cf62", Quaternion.Euler(0, 0, 5));
                    Rod(p, "Nail", new Vector3(0, h * .42f, -.02f), .025f, .02f, "2a2f36", Quaternion.Euler(90, 0, 0));
                    break;
                case "call.6":
                    Card(o == 0 ? "HERE,\nAT LAST" : o == 1 ? "DELAYED BY\nRECORDS" : "", "f1e8d2", "15191e", 4, .8f, .62f);
                    break;
            }
        }
    }
}
