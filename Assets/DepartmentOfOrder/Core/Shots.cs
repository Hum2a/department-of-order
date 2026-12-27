using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Veyr
{
    // D57 round 7: plain data and a small, package-free lens for the ending shots.
    // Every picture ShotLab draws comes from these numbers; Unity can later read the same file.
    [Serializable]
    public sealed class ShotBook
    {
        public string version = "1";
        public ShotEnding[] endings = Array.Empty<ShotEnding>();

        public ShotEnding Find(string id)
        {
            if (endings == null) return null;
            foreach (var ending in endings) if (ending != null && ending.id == id) return ending;
            return null;
        }

        public void Validate(Book docket = null)
        {
            if (string.IsNullOrWhiteSpace(version)) throw new FormatException("Shot book needs a version");
            if (endings == null || endings.Length == 0) throw new FormatException("Shot book has no endings");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var ending in endings)
            {
                if (ending == null) throw new FormatException("Empty ending in shot book");
                if (string.IsNullOrWhiteSpace(ending.id) || !ids.Add(ending.id))
                    throw new FormatException("Shot endings need unique ids");
                ending.Validate(docket);
            }
        }
    }

    [Serializable]
    public sealed class ShotEnding
    {
        public string id, title, feelingStart, feelingTurn, feelingLast;
        public string momentTitle, moment, handPrompt, handMeaning;
        public string cameraStyle, lightPromise;
        public float duration, handStart, handEnd, handAuto;
        public int handShot;
        public ShotRemembered[] remembered = Array.Empty<ShotRemembered>();
        public ShotLine[] lines = Array.Empty<ShotLine>();
        public ShotSound[] sounds = Array.Empty<ShotSound>();
        public ShotFrame[] shots = Array.Empty<ShotFrame>();

        public ShotFrame FrameAt(float t)
        {
            if (shots == null || shots.Length == 0) return null;
            for (int i = 0; i < shots.Length; i++)
                if (t >= shots[i].start && (t < shots[i].end || i == shots.Length - 1 && t <= shots[i].end + .0001f)) return shots[i];
            return t < shots[0].start ? shots[0] : shots[shots.Length - 1];
        }

        public ShotLine LineAt(float t)
        {
            if (lines == null) return null;
            foreach (var line in lines) if (t >= line.start && t < line.end) return line;
            return null;
        }

        public bool PromptAt(float t) => !string.IsNullOrWhiteSpace(handPrompt) && handEnd > handStart && t >= handStart && t < handEnd;

        public void Validate(Book docket)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(feelingStart) ||
                string.IsNullOrWhiteSpace(feelingTurn) || string.IsNullOrWhiteSpace(feelingLast))
                throw new FormatException("Ending " + id + " needs a title and the three feeling sentences");
            if (string.IsNullOrWhiteSpace(momentTitle) || string.IsNullOrWhiteSpace(moment))
                throw new FormatException("Ending " + id + " needs its own moment");
            if (string.IsNullOrWhiteSpace(cameraStyle) || string.IsNullOrWhiteSpace(lightPromise))
                throw new FormatException("Ending " + id + " needs camera style and light promise");
            if (!(duration >= 45f && duration <= 90f)) throw new FormatException("Ending " + id + " must last 45..90 s");
            if (shots == null || shots.Length < 5 || shots.Length > 10)
                throw new FormatException("Ending " + id + " needs 5..10 shots");
            if (string.IsNullOrWhiteSpace(handPrompt) || string.IsNullOrWhiteSpace(handMeaning))
                throw new FormatException("Ending " + id + " needs one small hand action");
            if (handStart < 0 || handEnd <= handStart || handEnd > duration || handAuto < handStart || handAuto > duration)
                throw new FormatException("Ending " + id + " hand action times are outside the scene");
            if (handShot < 1 || handShot > shots.Length) throw new FormatException("Ending " + id + " hand shot is invalid");

            float cursor = 0f;
            var shotNames = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < shots.Length; i++)
            {
                var shot = shots[i] ?? throw new FormatException("Ending " + id + " has an empty shot");
                if (shot.order != i + 1) throw new FormatException("Ending " + id + " shot order must run 1..n");
                if (Math.Abs(shot.start - cursor) > .02f) throw new FormatException($"Ending {id} shot {shot.order} does not start at {cursor:0.0}");
                if (shot.end <= shot.start) throw new FormatException($"Ending {id} shot {shot.order} has no length");
                if (string.IsNullOrWhiteSpace(shot.title) || string.IsNullOrWhiteSpace(shot.place) ||
                    string.IsNullOrWhiteSpace(shot.action) || string.IsNullOrWhiteSpace(shot.cameraStyle))
                    throw new FormatException($"Ending {id} shot {shot.order} needs title, place, action and camera style");
                if (shot.calmAt < shot.start - .001f || shot.calmAt > shot.end + .001f)
                    throw new FormatException($"Ending {id} shot {shot.order} calmAt is outside the shot");
                if (shot.camera == null || shot.camera.Length == 0) throw new FormatException($"Ending {id} shot {shot.order} has no camera keys");
                float last = shot.start - 1f;
                foreach (var key in shot.camera)
                {
                    if (key == null) throw new FormatException("Empty camera key");
                    if (key.t < last - .001f) throw new FormatException("Camera keys out of order");
                    if (key.t < shot.start - .02f || key.t > shot.end + .02f) throw new FormatException("Camera key outside shot");
                    if (key.fov < 15f || key.fov > 110f) throw new FormatException("Camera fov must be 15..110");
                    if (!Finite(key.x, key.y, key.z, key.ax, key.ay, key.az)) throw new FormatException("Camera key is not finite");
                    last = key.t;
                }
                if (shot.camera[0].t > shot.start + .02f || shot.camera[shot.camera.Length - 1].t < shot.end - .02f)
                    throw new FormatException($"Ending {id} shot {shot.order} camera keys do not cover the shot");
                if (shot.lights == null || shot.lights.Length == 0) throw new FormatException($"Ending {id} shot {shot.order} has no light keys");
                last = shot.start - 1f;
                foreach (var light in shot.lights)
                {
                    if (light == null) throw new FormatException("Empty light key");
                    if (light.t < last - .001f) throw new FormatException("Light keys out of order");
                    if (light.t < shot.start - .02f || light.t > shot.end + .02f) throw new FormatException("Light key outside shot");
                    Color(light.sky, "sky"); Color(light.fill, "fill"); Color(light.key, "key");
                    if (light.fillI < 0 || light.keyI < 0 || light.exposure <= 0) throw new FormatException("Light strengths are out of range");
                    if (!Finite(light.keyYaw, light.keyPitch, light.fillI, light.keyI, light.exposure)) throw new FormatException("Light key is not finite");
                    last = light.t;
                }
                if (shot.lights[0].t > shot.start + .02f || shot.lights[shot.lights.Length - 1].t < shot.end - .02f)
                    throw new FormatException($"Ending {id} shot {shot.order} light keys do not cover the shot");
                if (shot.things == null || shot.things.Length == 0) throw new FormatException($"Ending {id} shot {shot.order} has nothing in it");
                foreach (var thing in shot.things)
                {
                    if (thing == null) throw new FormatException("Empty thing");
                    if (string.IsNullOrWhiteSpace(thing.name) || !shotNames.Add(shot.order + "|" + thing.name))
                        throw new FormatException($"Ending {id} shot {shot.order} has duplicate or empty thing name '{thing.name}'");
                    thing.Validate();
                }
                cursor = shot.end;
            }
            if (Math.Abs(cursor - duration) > .02f) throw new FormatException($"Ending {id} duration {duration} does not match last shot end {cursor}");

            if (remembered == null || remembered.Length < 3) throw new FormatException("Ending " + id + " needs three remembered objects");
            var rememberedKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var place in remembered)
            {
                if (place == null || string.IsNullOrWhiteSpace(place.key) || string.IsNullOrWhiteSpace(place.place) ||
                    string.IsNullOrWhiteSpace(place.variants) || string.IsNullOrWhiteSpace(place.fallback))
                    throw new FormatException("Remembered place needs key, place, variants and fallback");
                if (!rememberedKeys.Add(place.key)) throw new FormatException("Duplicate remembered key " + place.key);
                if (place.shotIndex < 1 || place.shotIndex > shots.Length) throw new FormatException("Remembered shotIndex is invalid");
                bool found = false;
                foreach (var thing in shots[place.shotIndex - 1].things)
                    if (thing.role == "remembered" && thing.rememberedKey == place.key) { found = true; break; }
                if (!found) throw new FormatException($"Remembered key '{place.key}' has no remembered thing in shot {place.shotIndex}");
            }
            foreach (var frame in shots)
                foreach (var thing in frame.things)
                    if (thing.role == "remembered" && !rememberedKeys.Contains(thing.rememberedKey))
                        throw new FormatException($"Remembered thing '{thing.name}' has unknown key '{thing.rememberedKey}'");

            if (lines == null) throw new FormatException("Ending " + id + " needs a lines array");
            float lineEnd = 0; int suggested = 0;
            foreach (var line in lines)
            {
                if (line == null || string.IsNullOrWhiteSpace(line.id) || string.IsNullOrWhiteSpace(line.speaker) || string.IsNullOrWhiteSpace(line.text))
                    throw new FormatException("Line needs id, speaker and text");
                if (line.start < 0 || line.end > duration || line.end <= line.start || line.start < lineEnd - .001f)
                    throw new FormatException("Line " + line.id + " is outside the ending or overlaps the previous line");
                if (line.text.Length > 180) throw new FormatException("Line " + line.id + " is too long");
                if (line.suggested) suggested++;
                lineEnd = line.end;
            }
            if (suggested > 3) throw new FormatException("Ending " + id + " suggests more than three new lines");
            if (sounds == null || sounds.Length < 4) throw new FormatException("Ending " + id + " needs a sound list");
            float soundT = -1;
            foreach (var sound in sounds)
            {
                if (sound == null || string.IsNullOrWhiteSpace(sound.sound) || string.IsNullOrWhiteSpace(sound.feeling))
                    throw new FormatException("Sound needs sound and feeling");
                if (sound.t < 0 || sound.t > duration || sound.duration < 0 || sound.t < soundT - .001f)
                    throw new FormatException("Sound timing out of order or outside the ending");
                soundT = sound.t;
            }
        }

        internal static void Color(string hex, string what)
        {
            if (!ShotRgb.TryParse(hex, out _)) throw new FormatException("Bad colour for " + what + ": " + hex);
        }
        internal static bool Finite(params float[] values) { foreach (var v in values) if (float.IsNaN(v) || float.IsInfinity(v)) return false; return true; }
    }

    [Serializable]
    public sealed class ShotRemembered
    {
        public string key, place, variants, fallback;
        public int shotIndex;
    }

    [Serializable]
    public sealed class ShotLine
    {
        public string id, speaker, text;
        public float start, end;
        public bool suggested;
    }

    [Serializable]
    public sealed class ShotSound
    {
        public float t, duration;
        public string sound, feeling;
    }

    [Serializable]
    public sealed class ShotFrame
    {
        public int order;
        public float start, end, calmAt;
        public string title, place, action, cameraStyle, focusNote, lighting, up = "y";
        public ShotCameraKey[] camera = Array.Empty<ShotCameraKey>();
        public ShotLightKey[] lights = Array.Empty<ShotLightKey>();
        public ShotThing[] things = Array.Empty<ShotThing>();
    }

    [Serializable]
    public sealed class ShotCameraKey
    {
        public float t, x, y, z, ax, ay, az, fov;
    }

    [Serializable]
    public sealed class ShotLightKey
    {
        public float t, fillI, keyI, keyYaw, keyPitch, exposure;
        public string sky, fill, key;
    }

    [Serializable]
    public sealed class ShotThingKey
    {
        public float t, x, y, z, w, h, d;
    }

    [Serializable]
    public sealed class ShotThing
    {
        public string type = "box", name = "thing", role = "prop";
        public string rememberedKey, text, color, ink, skin;
        public bool focus = true, watch, emissive, face = true;
        public float x, y, z, w, h, d, radius, yaw, thickness, minPx, faceY, faceRadius;
        public float visibleFrom = -1, visibleTo = -1;
        public ShotThingKey[] keys = Array.Empty<ShotThingKey>();

        public void Validate()
        {
            if (type != "box" && type != "cylinder" && type != "sign" && type != "person")
                throw new FormatException("Thing '" + name + "' has unknown type " + type);
            if (string.IsNullOrWhiteSpace(role)) throw new FormatException("Thing '" + name + "' needs a role");
            if (!ShotEnding.Finite(x, y, z)) throw new FormatException("Thing '" + name + "' has a non-finite position");
            ShotEnding.Color(color, name);
            if (type == "box" && (w <= 0 || h <= 0 || d <= 0)) throw new FormatException("Box '" + name + "' needs positive size");
            if (type == "cylinder" && (radius <= 0 || h <= 0)) throw new FormatException("Cylinder '" + name + "' needs radius and height");
            if (type == "sign")
            {
                if (w <= 0 || h <= 0 || string.IsNullOrWhiteSpace(text)) throw new FormatException("Sign '" + name + "' needs size and text");
                ShotEnding.Color(ink ?? "#f6ecd4", name + " ink");
            }
            if (type == "person" && (w <= 0 || h <= 0)) throw new FormatException("Person '" + name + "' needs width and height");
            if (role == "remembered" && string.IsNullOrWhiteSpace(rememberedKey))
                throw new FormatException("Remembered thing '" + name + "' needs rememberedKey");
            if (keys != null && keys.Length > 0)
            {
                float last = float.MinValue;
                foreach (var key in keys)
                {
                    if (key == null) throw new FormatException("Empty key on '" + name + "'");
                    if (key.t < last - .001f) throw new FormatException("Keys out of order on '" + name + "'");
                    if (!ShotEnding.Finite(key.t, key.x, key.y, key.z, key.w, key.h, key.d)) throw new FormatException("Non-finite key on '" + name + "'");
                    last = key.t;
                }
            }
            if (visibleTo >= 0 && visibleFrom >= 0 && visibleTo <= visibleFrom)
                throw new FormatException("Thing '" + name + "' visible window is empty");
        }
    }

    [Serializable]
    public struct ShotRgb
    {
        public float r, g, b;
        public ShotRgb(float r, float g, float b) { this.r = r; this.g = g; this.b = b; }
        public static ShotRgb operator *(ShotRgb a, float s) => new ShotRgb(a.r * s, a.g * s, a.b * s);
        public static ShotRgb Lerp(ShotRgb a, ShotRgb b, float u)
        {
            u = Math.Max(0f, Math.Min(1f, u));
            return new ShotRgb(a.r + (b.r - a.r) * u, a.g + (b.g - a.g) * u, a.b + (b.b - a.b) * u);
        }
        public static bool TryParse(string hex, out ShotRgb color)
        {
            color = new ShotRgb();
            if (string.IsNullOrEmpty(hex)) return false;
            hex = hex.Trim();
            if (hex.StartsWith("#")) hex = hex.Substring(1);
            if (hex.Length != 6) return false;
            if (!int.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int r) ||
                !int.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int g) ||
                !int.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int b)) return false;
            color = new ShotRgb(r / 255f, g / 255f, b / 255f);
            return true;
        }
        public static ShotRgb Parse(string hex) { if (!TryParse(hex, out var c)) throw new FormatException("Bad colour " + hex); return c; }
        public string Hex => "#" + ToByte(r).ToString("x2") + ToByte(g).ToString("x2") + ToByte(b).ToString("x2");
        static int ToByte(float v) => (int)Math.Round(Math.Max(0f, Math.Min(1f, v)) * 255f);
        public float Luma => .2126f * r + .7152f * g + .0722f * b;
    }

    public struct ShotVec
    {
        public float x, y, z;
        public ShotVec(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static ShotVec operator +(ShotVec a, ShotVec b) => new ShotVec(a.x + b.x, a.y + b.y, a.z + b.z);
        public static ShotVec operator -(ShotVec a, ShotVec b) => new ShotVec(a.x - b.x, a.y - b.y, a.z - b.z);
        public static ShotVec operator *(ShotVec a, float s) => new ShotVec(a.x * s, a.y * s, a.z * s);
        public static float Dot(ShotVec a, ShotVec b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static ShotVec Cross(ShotVec a, ShotVec b) => new ShotVec(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        public float Length => (float)Math.Sqrt(x * x + y * y + z * z);
        public ShotVec Normalized { get { float l = Length; return l > 1e-6f ? new ShotVec(x / l, y / l, z / l) : new ShotVec(0, 0, 1); } }
    }

    public struct ShotCamera
    {
        public ShotVec position, forward, right, up;
        public float fov, tanHalf, focal;
    }

    public sealed class ShotThingState
    {
        public ShotThing thing;
        public bool visible;
        public float x, y, z, w, h, d, radius, faceY, faceRadius;
    }

    public sealed class ShotLightState
    {
        public ShotRgb sky, fill, key;
        public float fillI, keyI, keyYaw, keyPitch, exposure;
    }

    public sealed class ShotIssue
    {
        public float t;
        public int shot;
        public string target, kind, other, note;
        public float percent;
        public string Text()
        {
            string range = "at " + t.ToString("0.0", CultureInfo.InvariantCulture) + " s (shot " + shot + ")";
            switch (kind)
            {
                case "lighting": return "LIGHTING: " + target + " " + note + " " + range;
                case "too small": return target + " too small to notice: " + note + " " + range;
                case "cut off": return target + " cut off by the frame edge " + range;
                case "hidden": return target + " hidden behind " + other + " (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                case "covered": return target + " partly covered by " + other + " (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                case "behind caption strip": return target + " behind the caption strip (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                case "behind speaker picture": return target + " behind the speaker picture (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                case "behind Use prompt": return target + " behind the Use prompt (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                case "under top bar": return target + " under the top bar (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
                default: return target + " under the bottom bar (" + percent.ToString("0", CultureInfo.InvariantCulture) + "%) " + range;
            }
        }
    }

    public sealed class ShotFinding
    {
        public float first, last, maxPercent;
        public int firstShot, lastShot;
        public string target, kind, other, note;
        public string Describe()
        {
            string range = Math.Abs(last - first) < .05f
                ? "at " + first.ToString("0.0", CultureInfo.InvariantCulture) + " s (shot " + firstShot + ")"
                : "at " + first.ToString("0.0", CultureInfo.InvariantCulture) + "-" + last.ToString("0.0", CultureInfo.InvariantCulture) + " s (shots " + firstShot + (firstShot == lastShot ? "" : "-" + lastShot) + ")";
            string pc = maxPercent > 0 ? " (up to " + maxPercent.ToString("0", CultureInfo.InvariantCulture) + "%)" : "";
            switch (kind)
            {
                case "lighting": return "LIGHTING " + target + ": " + note + " " + range;
                case "too small": return target + " is too small to notice: " + note + " " + range;
                case "cut off": return target + " is cut off by the frame edge " + range;
                case "hidden": return target + " hidden behind " + other + pc + " " + range;
                case "covered": return target + " partly covered by " + other + pc + " " + range;
                default: return target + " " + kind + pc + " " + range;
            }
        }
    }

    // Camera, interpolation, shading, projection and the tiny z-buffer that checks visibility.
    public static class Shots
    {
        public const int SheetW = 1280, SheetH = 720;
        const int Aw = 480, Ah = 270;
        const float Eps = .035f;

        public static ShotThingState StateAt(ShotThing th, float t)
        {
            var state = new ShotThingState
            {
                thing = th,
                visible = (th.visibleFrom < 0 || t >= th.visibleFrom) && (th.visibleTo < 0 || t <= th.visibleTo),
                x = th.x, y = th.y, z = th.z, w = th.w, h = th.h, d = th.d, radius = th.radius,
                faceY = th.faceY, faceRadius = th.faceRadius
            };
            if (th.keys != null && th.keys.Length > 0)
            {
                ShotThingKey a = th.keys[0], b = th.keys[th.keys.Length - 1];
                if (t <= a.t) Apply(state, th, a, a, 0f);
                else if (t >= b.t) Apply(state, th, b, b, 0f);
                else
                {
                    for (int i = 0; i < th.keys.Length - 1; i++)
                        if (t >= th.keys[i].t && t <= th.keys[i + 1].t)
                        {
                            float u = Smooth((t - th.keys[i].t) / Math.Max(1e-5f, th.keys[i + 1].t - th.keys[i].t));
                            Apply(state, th, th.keys[i], th.keys[i + 1], u);
                            break;
                        }
                }
            }
            return state;
        }

        static void Apply(ShotThingState state, ShotThing th, ShotThingKey a, ShotThingKey b, float u)
        {
            state.x = a.x + (b.x - a.x) * u; state.y = a.y + (b.y - a.y) * u; state.z = a.z + (b.z - a.z) * u;
            if (th.type == "box")
            {
                float aw = a.w > 0 ? a.w : th.w, bw = b.w > 0 ? b.w : th.w;
                float ah = a.h > 0 ? a.h : th.h, bh = b.h > 0 ? b.h : th.h;
                float ad = a.d > 0 ? a.d : th.d, bd = b.d > 0 ? b.d : th.d;
                state.w = aw + (bw - aw) * u; state.h = ah + (bh - ah) * u; state.d = ad + (bd - ad) * u;
            }
        }

        public static ShotCamera CameraAt(ShotFrame shot, float t)
        {
            var a = shot.camera[0]; var b = shot.camera[shot.camera.Length - 1];
            if (t <= a.t) return MakeCamera(shot, a, a, 0f);
            if (t >= b.t) return MakeCamera(shot, b, b, 0f);
            for (int i = 0; i < shot.camera.Length - 1; i++)
                if (t >= shot.camera[i].t && t <= shot.camera[i + 1].t)
                {
                    float u = Smooth((t - shot.camera[i].t) / Math.Max(1e-5f, shot.camera[i + 1].t - shot.camera[i].t));
                    return MakeCamera(shot, shot.camera[i], shot.camera[i + 1], u);
                }
            return MakeCamera(shot, b, b, 0f);
        }

        static ShotCamera MakeCamera(ShotFrame shot, ShotCameraKey a, ShotCameraKey b, float u)
        {
            var pos = new ShotVec(a.x + (b.x - a.x) * u, a.y + (b.y - a.y) * u, a.z + (b.z - a.z) * u);
            var aim = new ShotVec(a.ax + (b.ax - a.ax) * u, a.ay + (b.ay - a.ay) * u, a.az + (b.az - a.az) * u);
            var fwd = (aim - pos).Normalized;
            ShotVec hint = new ShotVec(0, 1, 0);
            string up = (shot.up ?? "y").Trim().ToLowerInvariant();
            if (up == "-z" || up == "back") hint = new ShotVec(0, 0, -1);
            else if (up == "z" || up == "forward") hint = new ShotVec(0, 0, 1);
            var right = ShotVec.Cross(hint, fwd).Normalized;
            var trueUp = ShotVec.Cross(fwd, right).Normalized;
            float fov = a.fov + (b.fov - a.fov) * u;
            return new ShotCamera { position = pos, forward = fwd, right = right, up = trueUp, fov = fov, tanHalf = (float)Math.Tan(fov * Math.PI / 360.0), focal = 1f };
        }

        public static ShotLightState LightAt(ShotFrame shot, float t)
        {
            var a = shot.lights[0]; var b = shot.lights[shot.lights.Length - 1];
            if (t <= a.t) return MakeLight(a, a, 0f);
            if (t >= b.t) return MakeLight(b, b, 0f);
            for (int i = 0; i < shot.lights.Length - 1; i++)
                if (t >= shot.lights[i].t && t <= shot.lights[i + 1].t)
                {
                    float u = Smooth((t - shot.lights[i].t) / Math.Max(1e-5f, shot.lights[i + 1].t - shot.lights[i].t));
                    return MakeLight(shot.lights[i], shot.lights[i + 1], u);
                }
            return MakeLight(b, b, 0f);
        }

        static ShotLightState MakeLight(ShotLightKey a, ShotLightKey b, float u) => new ShotLightState
        {
            sky = ShotRgb.Lerp(ShotRgb.Parse(a.sky), ShotRgb.Parse(b.sky), u),
            fill = ShotRgb.Lerp(ShotRgb.Parse(a.fill), ShotRgb.Parse(b.fill), u),
            key = ShotRgb.Lerp(ShotRgb.Parse(a.key), ShotRgb.Parse(b.key), u),
            fillI = a.fillI + (b.fillI - a.fillI) * u, keyI = a.keyI + (b.keyI - a.keyI) * u,
            keyYaw = a.keyYaw + (b.keyYaw - a.keyYaw) * u, keyPitch = a.keyPitch + (b.keyPitch - a.keyPitch) * u,
            exposure = a.exposure + (b.exposure - a.exposure) * u
        };

        public static float Smooth(float u)
        {
            u = Math.Max(0f, Math.Min(1f, u));
            return u * u * (3f - 2f * u);
        }

        public static bool Project(in ShotCamera cam, ShotVec p, float width, float height, out float sx, out float sy, out float depth)
        {
            var d = p - cam.position;
            float z = ShotVec.Dot(d, cam.forward);
            sx = sy = 0; depth = z;
            if (z <= .05f) return false;
            float xc = ShotVec.Dot(d, cam.right), yc = ShotVec.Dot(d, cam.up);
            float focal = (height * .5f) / cam.tanHalf;
            sx = width * .5f + xc / z * focal;
            sy = height * .5f - yc / z * focal;
            return true;
        }

        public static ShotRgb Shade(ShotRgb baseColor, ShotVec normal, ShotRgb lightColor, bool emissive, ShotLightState light)
        {
            if (emissive) return baseColor;
            ShotVec L = KeyDirection(light);
            float ndl = Math.Max(0f, ShotVec.Dot(normal, L));
            var fill = light.fill * light.fillI;
            var key = light.key * (light.keyI * (.20f + .80f * ndl));
            float r = baseColor.r * (fill.r * .42f + key.r * .42f) * light.exposure;
            float g = baseColor.g * (fill.g * .42f + key.g * .42f) * light.exposure;
            float b = baseColor.b * (fill.b * .42f + key.b * .42f) * light.exposure;
            return new ShotRgb(Math.Max(0f, Math.Min(1f, r)), Math.Max(0f, Math.Min(1f, g)), Math.Max(0f, Math.Min(1f, b)));
        }

        public static ShotVec KeyDirection(ShotLightState light)
        {
            float yaw = light.keyYaw * (float)Math.PI / 180f;
            float pitch = light.keyPitch * (float)Math.PI / 180f;
            return new ShotVec((float)(Math.Sin(yaw) * Math.Cos(pitch)), (float)Math.Sin(pitch), (float)(Math.Cos(yaw) * Math.Cos(pitch))).Normalized;
        }

        // UI areas in 1280x720 page pixels, matching the game's letterbox, caption strip and speaker tile.
        public static string UiAt(float px, float py, bool caption, bool prompt)
        {
            if (caption && px >= 4 && px <= 116 && py >= 528 && py <= 712) return "speaker picture";
            if (caption && px >= 118 && px <= 1148 && py >= 654 && py <= 708) return "caption strip";
            if (prompt && px >= 430 && px <= 850 && py >= 560 && py <= 602) return "Use prompt";
            if (py < 52f - 12f * (px / SheetW)) return "top bar";
            if (py > 650f - 18f * (px / SheetW)) return "bottom bar";
            return null;
        }

        // Focus targets: faces, signs, remembered objects and any story prop marked watch.
        public static bool IsFocus(ShotThing th)
        {
            if (th.type == "person" && th.face && th.focus) return true;
            if (th.type == "sign" && th.focus) return true;
            if (th.role == "remembered" || th.watch) return true;
            return false;
        }

        public static List<ShotIssue> Analyze(ShotEnding ending, float t)
        {
            var issues = new List<ShotIssue>();
            var shot = ending.FrameAt(t);
            if (shot == null) return issues;
            var cam = CameraAt(shot, t);
            var light = LightAt(shot, t);
            var line = ending.LineAt(t);
            bool prompt = ending.PromptAt(t);
            var faces = new List<ShotFace>();
            var owners = new List<string>();
            foreach (var thing in shot.things)
            {
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                if (!owners.Contains(thing.name)) owners.Add(thing.name);
                AddThingFaces(faces, thing, state, light);
            }
            var scene = new ZBuffer();
            foreach (var face in faces) Rasterize(scene, face.pts, face.color, face.owner, cam);
            // lighting readout
            var stats = LightingStats(scene, light, cam);
            CheckLight(shot, light, stats, issues, t);

            // UI covered grid (only computed if a focus target exists)
            foreach (var thing in shot.things)
            {
                if (!IsFocus(thing)) continue;
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                AnalyzeTarget(ending, shot, thing, state, faces, scene, cam, light, line, prompt, issues, t);
            }
            return issues;
        }

        static void CheckLight(ShotFrame shot, ShotLightState light, ShotLightReading stats, List<ShotIssue> issues, float t)
        {
            string promise = (shot.lighting ?? "").Trim();
            if (promise.Length == 0 || promise == "any") return;
            string fail = null;
            if (promise == "sunrise")
            {
                if (stats.luma < .40f || stats.bright < .38f || stats.warm < .30f)
                    fail = $"reads dark/dusk, not sunrise (mean luma {stats.luma:0.00}, bright {stats.bright:P0}, warm {stats.warm:P0})";
            }
            else if (promise == "morning-sun")
            {
                if (stats.luma < .42f || stats.bright < .46f)
                    fail = $"not hard morning daylight (mean luma {stats.luma:0.00}, bright {stats.bright:P0})";
            }
            else if (promise == "lamp-night")
            {
                if (stats.luma > .48f || stats.warm < .12f)
                    fail = $"not warm lamplight in a dark room (mean luma {stats.luma:0.00}, warm {stats.warm:P0})";
            }
            else if (promise == "fire-night")
            {
                if (stats.luma > .34f || stats.warm < .04f)
                    fail = $"not a small warm fire in the dark (mean luma {stats.luma:0.00}, warm {stats.warm:P0})";
            }
            else if (promise == "blackout")
            {
                if (stats.luma > .20f || stats.dark < .35f)
                    fail = $"too bright for the unlit ward (mean luma {stats.luma:0.00}, dark {stats.dark:P0})";
            }
            if (fail != null)
                issues.Add(new ShotIssue { t = t, shot = shot.order, target = "Lighting", kind = "lighting", note = $"for '{promise}' {fail}", other = "" });
        }

        public sealed class ShotLightReading
        {
            public float luma, bright, warm, dark;
            public string Describe() => $"luma {luma:0.00}, bright {bright:P0}, warm {warm:P0}, dark {dark:P0}";
        }

        public static ShotLightReading ReadLight(ShotFrame shot, float t)
        {
            var cam = CameraAt(shot, t); var light = LightAt(shot, t);
            var scene = new ZBuffer();
            foreach (var thing in shot.things)
            {
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                var faces = new List<ShotFace>();
                AddThingFaces(faces, thing, state, light);
                foreach (var face in faces) Rasterize(scene, face.pts, face.color, face.owner, cam);
            }
            return LightingStats(scene, light, cam);
        }

        static ShotLightReading LightingStats(ZBuffer scene, ShotLightState light, ShotCamera cam)
        {
            double luma = 0; int bright = 0, warm = 0, dark = 0;
            for (int y = 0; y < Ah; y++)
                for (int x = 0; x < Aw; x++)
                {
                    int i = y * Aw + x;
                    ShotRgb c = scene.depth[i] > 0 ? scene.color[i] : light.sky;
                    float l = c.Luma; luma += l;
                    if (l > .35f) bright++;
                    if (l > .08f && c.r - c.b > .06f) warm++;
                    if (l < .04f) dark++;
                }
            int n = Aw * Ah;
            return new ShotLightReading { luma = (float)(luma / n), bright = bright / (float)n, warm = warm / (float)n, dark = dark / (float)n };
        }

        public sealed class ShotFace
        {
            public ShotVec[] pts;
            public ShotRgb color;
            public string owner;
        }

        public static List<ShotFace> FacesAt(ShotFrame shot, float t, out ShotCamera cam, out ShotLightState light)
        {
            cam = CameraAt(shot, t);
            light = LightAt(shot, t);
            var faces = new List<ShotFace>();
            foreach (var thing in shot.things)
            {
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                AddThingFaces(faces, thing, state, light);
            }
            return faces;
        }

        static void AnalyzeTarget(ShotEnding ending, ShotFrame shot, ShotThing thing, ShotThingState state,
            List<ShotFace> faces, ZBuffer scene, ShotCamera cam, ShotLightState light, ShotLine line, bool prompt,
            List<ShotIssue> issues, float t)
        {
            bool isFace = thing.type == "person";
            bool isSign = thing.type == "sign";
            float min = thing.minPx > 0 ? thing.minPx : isSign ? 18f : thing.role == "remembered" ? 44f : isFace ? 20f : 24f;
            var target = new ZBuffer();
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            if (isFace)
            {
                float fy = state.y + (state.faceY > 0 ? state.faceY : state.h * .92f);
                var center = new ShotVec(state.x, fy, state.z);
                float depth = ShotVec.Dot(center - cam.position, cam.forward);
                if (depth <= .05f) { AddCutOff(issues, thing, t, shot); return; }
                float radius = state.faceRadius > 0 ? state.faceRadius : state.h * .115f;
                float focal = (Ah * .5f) / cam.tanHalf;
                float cx = Aw * .5f + ShotVec.Dot(center - cam.position, cam.right) / depth * focal;
                float cy = Ah * .5f - ShotVec.Dot(center - cam.position, cam.up) / depth * focal;
                float rpx = radius / depth * focal;
                int x0 = (int)Math.Floor(cx - rpx), x1 = (int)Math.Ceiling(cx + rpx);
                int y0 = (int)Math.Floor(cy - rpx), y1 = (int)Math.Ceiling(cy + rpx);
                minX = cx - rpx; maxX = cx + rpx; minY = cy - rpx; maxY = cy + rpx;
                for (int y = Math.Max(0, y0); y <= Math.Min(Ah - 1, y1); y++)
                    for (int x = Math.Max(0, x0); x <= Math.Min(Aw - 1, x1); x++)
                    {
                        float dx = (x + .5f) - cx, dy = (y + .5f) - cy;
                        if (dx * dx + dy * dy > rpx * rpx) continue;
                        int i = y * Aw + x;
                        target.depth[i] = depth; target.owner[i] = thing.name;
                    }
            }
            else
            {
                var tf = faces.Where(f => f.owner == thing.name).ToList();
                foreach (var f in tf)
                {
                    Rasterize(target, f.pts, f.color, f.owner, cam);
                    foreach (var p in f.pts)
                        if (Project(cam, p, Aw, Ah, out float px, out float py, out _))
                        { minX = Math.Min(minX, px); maxX = Math.Max(maxX, px); minY = Math.Min(minY, py); maxY = Math.Max(maxY, py); }
                }
            }
            if (target.depth.All(d => d <= 0))
            {
                // Behind the camera, or no visible area at all: if its corners are behind, call it cut off.
                AddCutOff(issues, thing, t, shot);
                return;
            }
            bool cut = minX < -0.5f || minY < -0.5f || maxX > Aw + .5f || maxY > Ah + .5f;
            if (cut) issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "cut off" });

            int total = 0, visible = 0;
            var occ = new Dictionary<string, int>(StringComparer.Ordinal);
            var ui = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int y = 0; y < Ah; y++)
                for (int x = 0; x < Aw; x++)
                {
                    int i = y * Aw + x;
                    float tz = target.depth[i];
                    if (tz <= 0) continue;
                    total++;
                    float sz = scene.depth[i];
                    string so = scene.owner[i];
                    if (so == thing.name || (!isFace && sz >= tz - Eps))
                    {
                        visible++;
                        continue;
                    }
                    if (sz > 0 && sz < tz - Eps)
                    {
                        if (!occ.ContainsKey(so)) occ[so] = 0;
                        occ[so]++;
                        continue;
                    }
                    float sx = (x + .5f) * SheetW / Aw, sy = (y + .5f) * SheetH / Ah;
                    string region = UiAt(sx, sy, line != null, prompt);
                    if (region != null) { if (!ui.ContainsKey(region)) ui[region] = 0; ui[region]++; }
                    else visible++;
                }
            if (total == 0) return;
            float pct(int n) => 100f * n / total;
            foreach (var pair in occ.OrderByDescending(p => p.Value))
            {
                float p = pct(pair.Value);
                if (p < (isFace ? 2f : 0.7f)) continue;
                if (p >= (isFace ? 55f : 60f))
                    issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "hidden", other = pair.Key, percent = p });
                else
                    issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "covered", other = pair.Key, percent = p });
            }
            foreach (var pair in ui.OrderByDescending(p => p.Value))
            {
                float p = pct(pair.Value);
                if (p < 2f) continue;
                string kind = pair.Key == "Use prompt" ? "behind Use prompt" : "behind " + pair.Key;
                if (pair.Key == "top bar") kind = "under top bar";
                if (pair.Key == "bottom bar") kind = "under bottom bar";
                issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = kind, percent = p });
            }
            // Size uses the projected extent at 1280x720, not the analysis grid.
            float scale = SheetW / (float)Aw;
            float bw = (maxX - minX) * scale, bh = (maxY - minY) * scale;
            float metric = isSign ? bh : Math.Max(bw, bh);
            bool small = metric < min;
            if (!isFace && !isSign && Math.Min(bw, bh) < min * .42f) small = true;
            if (visible > 0 && small)
                issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "too small", note = $"{bw:0}x{bh:0} px, needs {min:0} px" });
        }

        static void AddCutOff(List<ShotIssue> issues, ShotThing thing, float t, ShotFrame shot)
        {
            issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "cut off" });
        }

        static void AddThingFaces(List<ShotFace> faces, ShotThing thing, ShotThingState st, ShotLightState light)
        {
            if (thing.type == "box")
            {
                var c = new ShotVec(st.x, st.y, st.z);
                float x = st.w * .5f, y = st.h * .5f, z = st.d * .5f;
                AddBox(faces, thing, c, x, y, z, light);
            }
            else if (thing.type == "cylinder")
            {
                AddCylinder(faces, thing, new ShotVec(st.x, st.y, st.z), st.radius, st.h, light, 12, thing.name, thing.color, thing.emissive);
            }
            else if (thing.type == "sign")
            {
                float yaw = thing.yaw * (float)Math.PI / 180f;
                var c = new ShotVec(st.x, st.y, st.z);
                var r = new ShotVec((float)Math.Cos(yaw), 0, -(float)Math.Sin(yaw));
                var n = new ShotVec((float)Math.Sin(yaw), 0, -(float)Math.Cos(yaw));
                var up = new ShotVec(0, 1, 0);
                float hw = st.w * .5f, hh = st.h * .5f;
                var pts = new[] { c - r * hw - up * hh, c + r * hw - up * hh, c + r * hw + up * hh, c - r * hw + up * hh };
                var baseColor = ShotRgb.Parse(thing.color);
                var col = Shots.Shade(baseColor, n * -1f, baseColor, thing.emissive, light);
                faces.Add(new ShotFace { pts = pts, color = col, owner = thing.name });
            }
            else if (thing.type == "person")
            {
                AddPerson(faces, thing, st, light);
            }
        }

        static void AddBox(List<ShotFace> faces, ShotThing thing, ShotVec c, float x, float y, float z, ShotLightState light)
        {
            var baseColor = ShotRgb.Parse(thing.color);
            void Q(ShotVec n, params ShotVec[] p)
            {
                faces.Add(new ShotFace { pts = p, color = Shots.Shade(baseColor, n, baseColor, thing.emissive, light), owner = thing.name });
            }
            // +z, -z, +x, -x, +y, -y
            Q(new ShotVec(0, 0, 1), new ShotVec(c.x - x, c.y - y, c.z + z), new ShotVec(c.x + x, c.y - y, c.z + z), new ShotVec(c.x + x, c.y + y, c.z + z), new ShotVec(c.x - x, c.y + y, c.z + z));
            Q(new ShotVec(0, 0, -1), new ShotVec(c.x + x, c.y - y, c.z - z), new ShotVec(c.x - x, c.y - y, c.z - z), new ShotVec(c.x - x, c.y + y, c.z - z), new ShotVec(c.x + x, c.y + y, c.z - z));
            Q(new ShotVec(1, 0, 0), new ShotVec(c.x + x, c.y - y, c.z + z), new ShotVec(c.x + x, c.y - y, c.z - z), new ShotVec(c.x + x, c.y + y, c.z - z), new ShotVec(c.x + x, c.y + y, c.z + z));
            Q(new ShotVec(-1, 0, 0), new ShotVec(c.x - x, c.y - y, c.z - z), new ShotVec(c.x - x, c.y - y, c.z + z), new ShotVec(c.x - x, c.y + y, c.z + z), new ShotVec(c.x - x, c.y + y, c.z - z));
            Q(new ShotVec(0, 1, 0), new ShotVec(c.x - x, c.y + y, c.z + z), new ShotVec(c.x + x, c.y + y, c.z + z), new ShotVec(c.x + x, c.y + y, c.z - z), new ShotVec(c.x - x, c.y + y, c.z - z));
            Q(new ShotVec(0, -1, 0), new ShotVec(c.x - x, c.y - y, c.z - z), new ShotVec(c.x + x, c.y - y, c.z - z), new ShotVec(c.x + x, c.y - y, c.z + z), new ShotVec(c.x - x, c.y - y, c.z + z));
        }

        static void AddCylinder(List<ShotFace> faces, ShotThing thing, ShotVec c, float radius, float height, ShotLightState light, int sides, string owner, string colorHex, bool emissive)
        {
            var baseColor = ShotRgb.Parse(colorHex);
            float y0 = c.y - height * .5f, y1 = c.y + height * .5f;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * 2f * (float)Math.PI / sides, a1 = (i + 1) * 2f * (float)Math.PI / sides;
                var p0 = new ShotVec(c.x + (float)Math.Cos(a0) * radius, y0, c.z + (float)Math.Sin(a0) * radius);
                var p1 = new ShotVec(c.x + (float)Math.Cos(a1) * radius, y0, c.z + (float)Math.Sin(a1) * radius);
                var q0 = new ShotVec(p0.x, y1, p0.z); var q1 = new ShotVec(p1.x, y1, p1.z);
                float am = (a0 + a1) * .5f;
                var n = new ShotVec((float)Math.Cos(am), 0, (float)Math.Sin(am));
                faces.Add(new ShotFace { pts = new[] { p0, p1, q1, q0 }, color = Shots.Shade(baseColor, n, baseColor, emissive, light), owner = owner });
            }
            // caps as triangle fans
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * 2f * (float)Math.PI / sides, a1 = (i + 1) * 2f * (float)Math.PI / sides;
                var p0 = new ShotVec(c.x + (float)Math.Cos(a0) * radius, y0, c.z + (float)Math.Sin(a0) * radius);
                var p1 = new ShotVec(c.x + (float)Math.Cos(a1) * radius, y0, c.z + (float)Math.Sin(a1) * radius);
                var q0 = new ShotVec(p0.x, y1, p0.z); var q1 = new ShotVec(p1.x, y1, p1.z);
                faces.Add(new ShotFace { pts = new[] { new ShotVec(c.x, y1, c.z), q0, q1 }, color = Shots.Shade(baseColor, new ShotVec(0, 1, 0), baseColor, emissive, light), owner = owner });
                faces.Add(new ShotFace { pts = new[] { new ShotVec(c.x, y0, c.z), p0, p1 }, color = Shots.Shade(baseColor, new ShotVec(0, -1, 0), baseColor, emissive, light), owner = owner });
            }
        }

        static void AddPerson(List<ShotFace> faces, ShotThing thing, ShotThingState st, ShotLightState light)
        {
            float w = st.w, h = st.h, x = st.x, y = st.y, z = st.z;
            string owner = thing.name;
            var coat = ShotRgb.Parse(thing.color);
            var skin = ShotRgb.Parse(string.IsNullOrWhiteSpace(thing.skin) ? "#bb8061" : thing.skin);
            var dark = new ShotRgb(.09f, .10f, .12f);
            void FB(ShotVec c, float sx, float sy, float sz, ShotRgb col, ShotVec normal, bool em = false)
            {
                float hx = sx * .5f, hy = sy * .5f, hz = sz * .5f;
                void Q(ShotVec nn, params ShotVec[] p) => faces.Add(new ShotFace { pts = p, color = Shots.Shade(col, nn, col, em, light), owner = owner });
                Q(new ShotVec(0, 0, 1), new ShotVec(c.x - hx, c.y - hy, c.z + hz), new ShotVec(c.x + hx, c.y - hy, c.z + hz), new ShotVec(c.x + hx, c.y + hy, c.z + hz), new ShotVec(c.x - hx, c.y + hy, c.z + hz));
                Q(new ShotVec(0, 0, -1), new ShotVec(c.x + hx, c.y - hy, c.z - hz), new ShotVec(c.x - hx, c.y - hy, c.z - hz), new ShotVec(c.x - hx, c.y + hy, c.z - hz), new ShotVec(c.x + hx, c.y + hy, c.z - hz));
                Q(new ShotVec(1, 0, 0), new ShotVec(c.x + hx, c.y - hy, c.z + hz), new ShotVec(c.x + hx, c.y - hy, c.z - hz), new ShotVec(c.x + hx, c.y + hy, c.z - hz), new ShotVec(c.x + hx, c.y + hy, c.z + hz));
                Q(new ShotVec(-1, 0, 0), new ShotVec(c.x - hx, c.y - hy, c.z - hz), new ShotVec(c.x - hx, c.y - hy, c.z + hz), new ShotVec(c.x - hx, c.y + hy, c.z + hz), new ShotVec(c.x - hx, c.y + hy, c.z - hz));
                Q(new ShotVec(0, 1, 0), new ShotVec(c.x - hx, c.y + hy, c.z + hz), new ShotVec(c.x + hx, c.y + hy, c.z + hz), new ShotVec(c.x + hx, c.y + hy, c.z - hz), new ShotVec(c.x - hx, c.y + hy, c.z - hz));
                Q(new ShotVec(0, -1, 0), new ShotVec(c.x - hx, c.y - hy, c.z - hz), new ShotVec(c.x + hx, c.y - hy, c.z - hz), new ShotVec(c.x + hx, c.y - hy, c.z + hz), new ShotVec(c.x - hx, c.y - hy, c.z + hz));
            }
            // legs, body, arms, head (cylinder), optional simple hat/shoulders
            FB(new ShotVec(x - w * .18f, y + h * .19f, z), w * .22f, h * .38f, w * .28f, dark, new ShotVec(0, 0, 1));
            FB(new ShotVec(x + w * .18f, y + h * .19f, z), w * .22f, h * .38f, w * .28f, dark, new ShotVec(0, 0, 1));
            FB(new ShotVec(x, y + h * .57f, z), w, h * .42f, w * .55f, coat, new ShotVec(0, 0, 1));
            FB(new ShotVec(x - w * .56f, y + h * .56f, z), w * .18f, h * .36f, w * .24f, coat, new ShotVec(0, 0, 1));
            FB(new ShotVec(x + w * .56f, y + h * .56f, z), w * .18f, h * .36f, w * .24f, coat, new ShotVec(0, 0, 1));
            float fy = y + (st.faceY > 0 ? st.faceY : h * .92f);
            float visualR = Math.Min(w * .21f, h * .075f);
            float visualH = visualR * 2.25f;
            AddCylinder(faces, thing, new ShotVec(x, fy, z), visualR, visualH, light, 10, owner, skin.Hex, false);
            // hair / cap slab
            FB(new ShotVec(x, fy + visualR * .95f, z), visualR * 2.05f, visualR * .55f, visualR * 1.7f, new ShotRgb(.16f, .17f, .19f), new ShotVec(0, 1, 0));
        }

        static void Rasterize(ZBuffer buf, ShotVec[] pts, ShotRgb color, string owner, ShotCamera cam)
        {
            int n = pts.Length;
            if (n < 3) return;
            var sx = new float[n]; var sy = new float[n]; var sz = new float[n]; var inside = new bool[n];
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                inside[i] = Project(cam, pts[i], Aw, Ah, out sx[i], out sy[i], out sz[i]);
                if (inside[i]) count++;
            }
            if (count < 3) return;
            for (int i = 1; i < n - 1; i++)
                if (inside[0] && inside[i] && inside[i + 1]) Tri(buf, sx[0], sy[0], sz[0], sx[i], sy[i], sz[i], sx[i + 1], sy[i + 1], sz[i + 1], color, owner);
        }

        static void Tri(ZBuffer buf, float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2, ShotRgb color, string owner)
        {
            float area = (x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0);
            if (Math.Abs(area) < 1e-6f) return;
            float minX = Math.Min(x0, Math.Min(x1, x2)), maxX = Math.Max(x0, Math.Max(x1, x2));
            float minY = Math.Min(y0, Math.Min(y1, y2)), maxY = Math.Max(y0, Math.Max(y1, y2));
            int ix0 = Math.Max(0, (int)Math.Floor(minX)), ix1 = Math.Min(Aw - 1, (int)Math.Ceiling(maxX));
            int iy0 = Math.Max(0, (int)Math.Floor(minY)), iy1 = Math.Min(Ah - 1, (int)Math.Ceiling(maxY));
            if (ix0 > ix1 || iy0 > iy1) return;
            float iz0 = 1f / z0, iz1 = 1f / z1, iz2 = 1f / z2;
            for (int y = iy0; y <= iy1; y++)
                for (int x = ix0; x <= ix1; x++)
                {
                    float px = x + .5f, py = y + .5f;
                    float w0 = ((x1 - px) * (y2 - py) - (x2 - px) * (y1 - py)) / area;
                    float w1 = ((x2 - px) * (y0 - py) - (x0 - px) * (y2 - py)) / area;
                    float w2 = 1f - w0 - w1;
                    if (w0 < -1e-4f || w1 < -1e-4f || w2 < -1e-4f) continue;
                    float iz = w0 * iz0 + w1 * iz1 + w2 * iz2;
                    if (iz <= 1e-5f) continue;
                    float z = 1f / iz;
                    int idx = y * Aw + x;
                    if (z < buf.depth[idx] || buf.depth[idx] <= 0)
                    {
                        buf.depth[idx] = z; buf.owner[idx] = owner; buf.color[idx] = color;
                    }
                }
        }

        sealed class ZBuffer
        {
            public readonly float[] depth = new float[Aw * Ah];
            public readonly string[] owner = new string[Aw * Ah];
            public readonly ShotRgb[] color = new ShotRgb[Aw * Ah];
        }

        // Return grouped findings for an ending across a scan.
        public static List<ShotFinding> Scan(ShotEnding ending, float step = .5f)
        {
            var map = new Dictionary<string, ShotFinding>(StringComparer.Ordinal);
            var order = new List<string>();
            int frames = (int)Math.Floor(ending.duration / step) + 1;
            for (int i = 0; i < frames; i++)
            {
                float t = Math.Min(ending.duration - .001f, i * step);
                foreach (var issue in Analyze(ending, t))
                {
                    string otherKey = issue.kind == "lighting" ? "promise" : issue.kind == "too small" ? "size" : issue.other ?? "";
                    string key = issue.kind + "|" + issue.target + "|" + otherKey + "|" + issue.kind;
                    if (!map.TryGetValue(key, out var f))
                    {
                        f = new ShotFinding
                        {
                            target = issue.target, kind = issue.kind, other = issue.other, note = issue.note,
                            first = issue.t, last = issue.t, firstShot = issue.shot, lastShot = issue.shot, maxPercent = issue.percent
                        };
                        map[key] = f; order.Add(key);
                    }
                    else
                    {
                        f.last = issue.t; f.lastShot = issue.shot;
                        if (issue.percent > f.maxPercent) f.maxPercent = issue.percent;
                        f.other = issue.other; f.note = issue.note;
                    }
                }
            }
            return order.Select(k => map[k]).ToList();
        }
    }
}

