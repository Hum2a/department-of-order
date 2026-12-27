using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Veyr
{
    // D57 round 7-8: plain data and a small, package-free lens for the ending shots.
    // Every picture ShotLab draws comes from this file; Unity can later read the same numbers.
    [Serializable]
    public sealed class ShotBook
    {
        public string version = "2";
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
        [NonSerialized] public bool compact;

        public ShotFrame FrameAt(float t)
        {
            if (shots == null) return null;
            foreach (var s in shots) if (t >= s.start - .001f && t < s.end - .001f) return s;
            return t >= duration - .001f && shots.Length > 0 ? shots[shots.Length - 1] : null;
        }

        public ShotLine LineAt(float t)
        {
            if (lines == null) return null;
            foreach (var l in lines) if (t >= l.start - .001f && t < l.end - .001f) return l;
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
            var beatTimes = new List<float>();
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
                    if (!string.IsNullOrEmpty(light.rim)) Color(light.rim, "rim");
                    if (light.fillI < 0 || light.keyI < 0 || light.exposure <= 0 || light.rimI < 0) throw new FormatException("Light strengths are out of range");
                    if (!Finite(light.keyYaw, light.keyPitch, light.fillI, light.keyI, light.exposure, light.rimI)) throw new FormatException("Light key is not finite");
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
                if (compact)
                {
                    if (shot.faces == null) shot.faces = Array.Empty<ShotFaceCheck>();
                    if (shot.beats == null) shot.beats = Array.Empty<ShotBeat>();
                    if (shot.beats.Length == 0) throw new FormatException($"Ending {id} shot {shot.order} needs at least one human beat");
                    float bt = shot.start - 1f;
                    foreach (var beat in shot.beats)
                    {
                        if (beat == null || string.IsNullOrWhiteSpace(beat.what)) throw new FormatException($"Ending {id} shot {shot.order} has an empty beat");
                        if (beat.t < shot.start - .02f || beat.t > shot.end + .02f || beat.t < bt - .001f)
                            throw new FormatException($"Ending {id} shot {shot.order} beat times must be ordered and inside the shot");
                        bt = beat.t; beatTimes.Add(beat.t);
                    }
                    if (shot.faces.Length == 0)
                    {
                        if (string.IsNullOrWhiteSpace(shot.wideReason) || shot.wideReason.Trim().Length < 12)
                            throw new FormatException($"Ending {id} shot {shot.order} needs a face check (70 px at the moment that counts) or a stated wide-shot reason");
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(shot.wideReason))
                            throw new FormatException($"Ending {id} shot {shot.order} cannot both require faces and opt out as a wide shot");
                        foreach (var fc in shot.faces)
                        {
                            if (fc == null || string.IsNullOrWhiteSpace(fc.who)) throw new FormatException($"Ending {id} shot {shot.order} has an empty face check");
                            if (fc.at < shot.start - .001f || fc.at > shot.end - .001f) throw new FormatException($"Ending {id} shot {shot.order} face check for {fc.who} is outside the shot");
                            if (fc.minPx < 70f) throw new FormatException($"Ending {id} shot {shot.order} face check for {fc.who} must ask for at least 70 px");
                            ShotThing actor = null;
                            foreach (var thing in shot.things) if (thing.type == "person" && thing.name == fc.who) { actor = thing; break; }
                            if (actor == null) throw new FormatException($"Ending {id} shot {shot.order} face check '{fc.who}' has no person in the shot");
                            if (string.IsNullOrEmpty(actor.cast)) throw new FormatException($"Ending {id} shot {shot.order} face check '{fc.who}' must be a cast actor");
                        }
                    }
                }
                cursor = shot.end;
            }
            if (Math.Abs(cursor - duration) > .02f) throw new FormatException($"Ending {id} duration {duration} does not match last shot end {cursor}");
            if (compact)
            {
                // Something small and human must change every four or five seconds.
                beatTimes.Sort();
                float prev = 0f;
                foreach (var b in beatTimes)
                {
                    if (b - prev > 5.01f) throw new FormatException($"Ending {id} has no human beat between {prev:0.0} and {b:0.0} s (max gap 5 s)");
                    prev = b;
                }
                if (duration - prev > 5.01f) throw new FormatException($"Ending {id} has no human beat after {prev:0.0} s (max gap 5 s)");
            }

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

        public static void Color(string hex, string what)
        {
            if (!ShotRgb.TryParse(hex, out _)) throw new FormatException("Bad colour '" + hex + "' for " + what);
        }

        public static bool Finite(params float[] values)
        {
            foreach (var v in values) if (float.IsNaN(v) || float.IsInfinity(v)) return false;
            return true;
        }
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
    public sealed class ShotFaceCheck
    {
        public string who;
        public float at, minPx = 70f;
    }

    [Serializable]
    public sealed class ShotBeat
    {
        public float t;
        public string what;
    }

    [Serializable]
    public sealed class ShotMoodKey
    {
        public float t;
        public string mood;
    }

    [Serializable]
    public sealed class ShotLookKey
    {
        public float t, yaw, pitch;
    }

    [Serializable]
    public sealed class ShotTalkKey
    {
        public float t, amount;
    }

    [Serializable]
    public sealed class ShotFrame
    {
        public int order;
        public float start, end, calmAt;
        public string title, place, action, cameraStyle, focusNote, lighting, up = "y";
        public string wideReason = "";
        public ShotFaceCheck[] faces = Array.Empty<ShotFaceCheck>();
        public ShotBeat[] beats = Array.Empty<ShotBeat>();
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
        public string sky, fill, key, rim = "";
        public float rimI;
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
        public string rememberedKey = "", text = "", color = "#b4ad9c", ink = "", skin = "";
        public bool focus = true, watch, emissive, face = true, rim = true, back;
        public float x, y, z, w, h, d, radius, yaw, thickness, minPx, faceY, faceRadius;
        public float visibleFrom = -1, visibleTo = -1;
        public ShotThingKey[] keys = Array.Empty<ShotThingKey>();
        // Round 8: cast people and articulated hands carry only what cannot be derived.
        public string cast = "", style = "", hair = "", pose = "open", plane = "front", sleeve = "";
        public float headW, browBase, turn, side = 1f, sleeveLen, shadowX, shadowLen;
        public ShotMoodKey[] moods = Array.Empty<ShotMoodKey>();
        public ShotLookKey[] looks = Array.Empty<ShotLookKey>();
        public ShotTalkKey[] talks = Array.Empty<ShotTalkKey>();

        public void Validate()
        {
            if (type != "box" && type != "cylinder" && type != "sign" && type != "person" && type != "hand")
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
            if (type == "person")
            {
                if (w <= 0 || h <= 0 || faceRadius <= 0) throw new FormatException("Person '" + name + "' needs height, width and a face");
                if (!string.IsNullOrEmpty(cast) && ShotCast.Find(cast) == null) throw new FormatException("Person '" + name + "' has unknown cast '" + cast + "'");
                if (!string.IsNullOrEmpty(hair)) ShotEnding.Color(hair, name + " hair");
                if (!string.IsNullOrEmpty(skin)) ShotEnding.Color(skin, name + " skin");
            }
            if (type == "hand")
            {
                if (w <= 0 || h <= 0 || d <= 0) throw new FormatException("Hand '" + name + "' needs positive size");
                if (pose != "open" && pose != "grip" && pose != "pinch" && pose != "flat" && pose != "point" && pose != "hold")
                    throw new FormatException("Hand '" + name + "' has unknown pose " + pose);
                if (plane != "front" && plane != "top") throw new FormatException("Hand '" + name + "' has unknown plane " + plane);
                if (!string.IsNullOrEmpty(sleeve)) ShotEnding.Color(sleeve, name + " sleeve");
            }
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
            CheckKeys(moods == null ? null : moods.Select(m => m == null ? float.NaN : m.t).ToArray(), "mood", name, true);
            CheckKeys(looks == null ? null : looks.Select(m => m == null ? float.NaN : m.t).ToArray(), "look", name, true);
            CheckKeys(talks == null ? null : talks.Select(m => m == null ? float.NaN : m.t).ToArray(), "talk", name, true);
            if (moods != null) foreach (var m in moods) if (m == null || string.IsNullOrWhiteSpace(m.mood)) throw new FormatException("Empty mood on '" + name + "'");
            if (looks != null) foreach (var l in looks) if (l == null || !ShotEnding.Finite(l.t, l.yaw, l.pitch)) throw new FormatException("Bad look key on '" + name + "'");
            if (talks != null) foreach (var l in talks) if (l == null || !ShotEnding.Finite(l.t, l.amount)) throw new FormatException("Bad talk key on '" + name + "'");
        }

        static void CheckKeys(float[] times, string what, string name, bool ordered)
        {
            if (times == null || times.Length == 0) return;
            float last = float.MinValue;
            foreach (var t in times)
            {
                if (float.IsNaN(t) || float.IsInfinity(t)) throw new FormatException("Bad " + what + " key on '" + name + "'");
                if (t < last - .001f) throw new FormatException(what + " keys out of order on '" + name + "'");
                last = t;
            }
        }
    }

    // Real character numbers, taken from the game's own character code:
    // Editor/Tailor.cs (MakePerson styles 0..11; Sable=11, Malk=0, Vale=1, Nima Voss=6),
    // Editor/CutPaper.cs + CounterUniforms.cs + CharacterHeads.cs (Vale and Malk's tailored heads and clothes),
    // World/Expression.cs (faces, brows, moods). Heights are metres to the top of hair/hat.
    public sealed class ShotCastDef
    {
        public string name, coat, skin, hair, style, hat = "";
        public float height, width, faceH, faceY, headW = .72f;
        public int brow;
    }

    public static class ShotCast
    {
        static readonly ShotCastDef[] Defs =
        {
            // Sable (Tailor style 11): Coal coat, red sash, round belly, three brass buttons, grey hair, white moustache. Hair top 1.832 m.
            new ShotCastDef { name = "Sable", coat = "27323a", skin = "bb8061", hair = "747c80", style = "sable", height = 1.85f, width = .58f, faceH = .31f, faceY = 1.62f, headW = .78f, brow = 13 },
            // Malk (CutPaper, cardigan): head pivot 1.513 m, Portrait.Malk crown +0.146 m -> 1.659 m; cardigan half-width 0.207 m -> 0.50 m with arms.
            new ShotCastDef { name = "Malk", coat = "193448", skin = "ecaa79", hair = "9dada8", style = "malk", height = 1.69f, width = .50f, faceH = .316f, faceY = 1.50f, headW = .80f, brow = -4 },
            // Vale (CutPaper, jacket + ink skirt): head pivot 1.710 m, Portrait.Vale crown +0.156 m, chignon to ~1.95 m; jacket half-width 0.256 m -> 0.55 m.
            new ShotCastDef { name = "Vale", coat = "8b1823", skin = "b96643", hair = "171325", style = "vale", height = 1.96f, width = .55f, faceH = .313f, faceY = 1.71f, headW = .68f, brow = 9 },
            // Nima Voss (Tailor style 6): green coat, paper apron (half-width 0.19 m -> 0.52 m), ochre kerchief over grey curls, top 1.870 m.
            new ShotCastDef { name = "Nima", coat = "42675b", skin = "bb8061", hair = "747c80", style = "nima", height = 1.87f, width = .52f, faceH = .31f, faceY = 1.615f, headW = .74f, brow = 5 },
            // New clerk: citizen extra in a dark coat, standard citizen body (tailor coat rows 0.779..1.481 m + head ~0.31 m).
            new ShotCastDef { name = "NewClerk", coat = "27323a", skin = "bb8061", hair = "151d24", style = "clerk", height = 1.78f, width = .47f, faceH = .30f, faceY = 1.56f, brow = 0 },
            new ShotCastDef { name = "WorkerL", coat = "53636b", skin = "bb8061", hair = "151d24", style = "worker", hat = "cap", height = 1.78f, width = .46f, faceH = .30f, faceY = 1.55f, brow = 0 },
            new ShotCastDef { name = "WorkerR", coat = "ce893b", skin = "bb8061", hair = "151d24", style = "worker", hat = "cap", height = 1.76f, width = .46f, faceH = .30f, faceY = 1.53f, brow = -2 },
            new ShotCastDef { name = "Passer", coat = "42675b", skin = "b96643", hair = "151d24", style = "clerk", height = 1.74f, width = .46f, faceH = .30f, faceY = 1.52f, brow = 2 },
            new ShotCastDef { name = "Minister", coat = "1b2530", skin = "bb8061", hair = "27323a", style = "minister", hat = "bowler", height = 1.80f, width = .50f, faceH = .30f, faceY = 1.56f, brow = -3 },
            new ShotCastDef { name = "QueueA", coat = "53636b", skin = "bb8061", hair = "151d24", style = "citizen", hat = "cap", height = 1.72f, width = .44f, faceH = .29f, faceY = 1.49f, brow = 0 },
            new ShotCastDef { name = "QueueB", coat = "77492e", skin = "b96643", hair = "27323a", style = "citizen", hat = "scarf", height = 1.60f, width = .40f, faceH = .28f, faceY = 1.39f, brow = -4 },
            new ShotCastDef { name = "QueueC", coat = "355066", skin = "bb8061", hair = "747c80", style = "citizen", hat = "bowler", height = 1.82f, width = .48f, faceH = .30f, faceY = 1.59f, brow = 4 },
            new ShotCastDef { name = "QueueD", coat = "42675b", skin = "bb8061", hair = "5c3b28", style = "citizen", hat = "", height = 1.55f, width = .42f, faceH = .28f, faceY = 1.35f, brow = 0 },
            new ShotCastDef { name = "QueueE", coat = "6f3e2c", skin = "bb8061", hair = "27323a", style = "citizen", hat = "cap", height = 1.68f, width = .44f, faceH = .29f, faceY = 1.46f, brow = -2 }
        };

        public static ShotCastDef Find(string name)
        {
            foreach (var d in Defs) if (d.name == name) return d;
            return null;
        }

        public static IReadOnlyList<ShotCastDef> All => Defs;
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
        public string mood = "Neutral";
        public float lookYaw, lookPitch, talk;
    }

    public sealed class ShotLightState
    {
        public ShotRgb sky, fill, key, rim;
        public float fillI, keyI, keyYaw, keyPitch, exposure, rimI;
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
                case "face too small": return "FACE " + target + " is smaller than 70 px at the moment that counts: " + note + " " + range;
                case "face too dark": return "FACE " + target + " is not lit enough to read: " + note + " " + range;
                case "name too small": return "NAME text too small to read: " + target + " " + note + " " + range;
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
                case "face too small": return "FACE too small: " + target + " " + note + " " + range;
                case "face too dark": return "FACE not lit enough: " + target + " " + note + " " + range;
                case "name too small": return "NAME text too small: " + target + " " + note + " " + range;
                case "cut off": return target + " is cut off by the frame edge " + range;
                case "hidden": return target + " hidden behind " + other + pc + " " + range;
                case "covered": return target + " partly covered by " + other + pc + " " + range;
                default: return target + " " + kind + pc + " " + range;
            }
        }
    }

    // Camera, interpolation, shading, projection and the tiny z-buffer that checks visibility.
    public static partial class Shots
    {
        public const int SheetW = 1280, SheetH = 720;
        const int Aw = 480, Ah = 270;
        const float Eps = .035f;
        const float MinFacePx = 70f;
        const float FaceLitLuma = .16f, FaceMinLit = .50f, FaceMinVisible = .82f;
        static readonly JsonSerializerOptions LegacyJson = new() { IncludeFields = true, ReadCommentHandling = JsonCommentHandling.Skip };

        public static ShotBook Load(string json)
        {
            var doc = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            string ver = doc.RootElement.TryGetProperty("version", out var v) ? (v.GetString() ?? "") : "";
            if (ver == "2") return ReadCompact(doc.RootElement);
            var legacy = JsonSerializer.Deserialize<ShotBook>(json, LegacyJson);
            if (legacy == null) throw new FormatException("Empty shot file");
            legacy.version = "1";
            return legacy;
        }

        // ---- compact v2 reader: sets are shared world blocks, cast is derived from ShotCast, defaults are omitted ----
        static float Num(JsonElement e, string key, float fallback = 0f) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.Number ? p.GetSingle() : fallback;
        static bool Has(JsonElement e, string key) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out _);
        static string Str(JsonElement e, string key, string fallback = "") =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.String ? (p.GetString() ?? fallback) : fallback;
        static float F(JsonElement a, int i) => a[i].GetSingle();
        static ShotThing Clone(ShotThing t)
        {
            var c = new ShotThing();
            foreach (var f in typeof(ShotThing).GetFields()) if (f.DeclaringType == typeof(ShotThing)) f.SetValue(c, f.GetValue(t));
            return c;
        }

        static ShotThing ReadThing(JsonElement e, bool inSet)
        {
            string type = Str(e, "t", "box");
            if (type == "cyl") type = "cylinder"; else if (type == "s") type = "sign"; else if (type == "b") type = "box";
            var th = new ShotThing { type = type, name = Str(e, "n"), color = Str(e, "c", "#b4ad9c"), ink = Str(e, "ink", ""), text = Str(e, "text", "") };
            th.focus = inSet ? false : true;
            th.role = Str(e, "role", type == "hand" ? "hand" : "prop");
            th.rememberedKey = Str(e, "rk", "");
            if (Has(e, "f")) th.focus = Num(e, "f") != 0;
            th.watch = Num(e, "watch") != 0;
            th.emissive = Num(e, "e") != 0;
            th.x = Num(e, "x"); th.y = Num(e, "y"); th.z = Num(e, "z");
            if (e.TryGetProperty("p", out var pa)) { th.x = F(pa, 0); th.y = F(pa, 1); th.z = F(pa, 2); }
            th.w = Num(e, "w"); th.h = Num(e, "h"); th.d = Num(e, "d"); th.radius = Num(e, "r");
            if (e.TryGetProperty("s", out var sa)) { th.w = F(sa, 0); th.h = F(sa, 1); th.d = F(sa, 2); }
            th.yaw = Num(e, "yaw"); th.minPx = Num(e, "min");
            th.visibleFrom = Num(e, "from", -1f); th.visibleTo = Num(e, "to", -1f);
            th.pose = Str(e, "pose", "open"); th.plane = Str(e, "plane", "front");
            th.turn = Num(e, "turn"); th.side = Num(e, "side", 1f); th.sleeve = Str(e, "sleeve", ""); th.sleeveLen = Num(e, "slen");
            th.cast = Str(e, "who", ""); th.hair = Str(e, "hair", ""); th.skin = Str(e, "skin", "");
            if (e.TryGetProperty("k", out var ka))
            {
                var list = new List<ShotThingKey>();
                foreach (var a in ka.EnumerateArray())
                {
                    int n = a.GetArrayLength();
                    list.Add(new ShotThingKey { t = F(a, 0), x = F(a, 1), y = F(a, 2), z = F(a, 3), w = n > 4 ? F(a, 4) : 0, h = n > 5 ? F(a, 5) : 0, d = n > 6 ? F(a, 6) : 0 });
                }
                th.keys = list.ToArray();
            }
            return th;
        }

        static ShotThing ReadActor(JsonElement e)
        {
            string who = Str(e, "who");
            if (string.IsNullOrEmpty(who)) throw new FormatException("Actor needs a cast name in 'who'");
            var def = ShotCast.Find(who);
            var th = new ShotThing
            {
                type = "person", name = Str(e, "name", who), role = "person", cast = who,
                style = Str(e, "style", def?.style ?? "clerk"), color = Str(e, "c", def?.coat ?? "27323a"),
                skin = Str(e, "skin", def?.skin ?? "bb8061"), hair = Str(e, "hair", def?.hair ?? "151d24"),
                h = Num(e, "h", def?.height ?? 1.75f), w = Num(e, "w", def?.width ?? .46f),
                faceRadius = (Num(e, "fh", def?.faceH ?? .30f)) * .5f,
                headW = Num(e, "hw", def?.headW ?? .72f),
                browBase = Num(e, "brow", (def?.brow ?? 0) * 1f),
                faceY = Num(e, "fy", def?.faceY ?? (Num(e, "h", def?.height ?? 1.75f) - .20f)),
                rim = Num(e, "rim", 1f) != 0f, focus = false
            };
            if (e.TryGetProperty("sh", out var sh)) { th.shadowX = F(sh, 0); th.shadowLen = F(sh, 1); }
            th.x = Num(e, "x"); th.y = Num(e, "y"); th.z = Num(e, "z");
            if (e.TryGetProperty("keys", out var ka))
            {
                var list = new List<ShotThingKey>();
                foreach (var a in ka.EnumerateArray())
                    list.Add(new ShotThingKey { t = F(a, 0), x = F(a, 1), y = a.GetArrayLength() > 2 ? F(a, 2) : 0f, z = a.GetArrayLength() > 3 ? F(a, 3) : F(a, 2) });
                th.keys = list.ToArray();
                if (th.keys.Length > 0) { th.x = th.keys[0].x; th.y = th.keys[0].y; th.z = th.keys[0].z; }
            }
            if (e.TryGetProperty("mood", out var ma))
            {
                var list = new List<ShotMoodKey>();
                foreach (var a in ma.EnumerateArray()) list.Add(new ShotMoodKey { t = F(a, 0), mood = a[1].GetString() ?? "Neutral" });
                th.moods = list.ToArray();
            }
            if (e.TryGetProperty("look", out var la))
            {
                var list = new List<ShotLookKey>();
                foreach (var a in la.EnumerateArray()) list.Add(new ShotLookKey { t = F(a, 0), yaw = F(a, 1), pitch = F(a, 2) });
                th.looks = list.ToArray();
            }
            if (e.TryGetProperty("talk", out var ta))
            {
                var list = new List<ShotTalkKey>();
                foreach (var a in ta.EnumerateArray()) list.Add(new ShotTalkKey { t = F(a, 0), amount = F(a, 1) });
                th.talks = list.ToArray();
            }
            th.back = Num(e, "back") != 0;
            th.visibleFrom = Num(e, "from", -1f); th.visibleTo = Num(e, "to", -1f);
            if (who == "NewClerk") th.name = string.IsNullOrEmpty(th.name) ? "New clerk" : th.name;
            return th;
        }

        static ShotBook ReadCompact(JsonElement root)
        {
            var book = new ShotBook { version = "2" };
            var sets = new Dictionary<string, ShotThing[]>(StringComparer.Ordinal);
            if (root.TryGetProperty("sets", out var se))
                foreach (var p in se.EnumerateObject())
                {
                    var list = new List<ShotThing>();
                    foreach (var te in p.Value.EnumerateArray()) list.Add(ReadThing(te, true));
                    sets[p.Name] = list.ToArray();
                }
            var endings = new List<ShotEnding>();
            if (!root.TryGetProperty("endings", out var ee)) throw new FormatException("Shot book has no endings");
            foreach (var en in ee.EnumerateArray())
            {
                var e = new ShotEnding { compact = true, id = Str(en, "id"), title = Str(en, "title"), duration = Num(en, "duration") };
                if (en.TryGetProperty("feel", out var fe)) { e.feelingStart = fe[0].GetString() ?? ""; e.feelingTurn = fe[1].GetString() ?? ""; e.feelingLast = fe[2].GetString() ?? ""; }
                if (en.TryGetProperty("moment", out var mo)) { e.momentTitle = mo[0].GetString() ?? ""; e.moment = mo[1].GetString() ?? ""; }
                if (en.TryGetProperty("hand", out var ha))
                {
                    e.handPrompt = ha[0].GetString() ?? ""; e.handMeaning = ha[1].GetString() ?? "";
                    e.handStart = F(ha, 2); e.handEnd = F(ha, 3); e.handAuto = F(ha, 4); e.handShot = (int)F(ha, 5);
                }
                e.cameraStyle = Str(en, "cameraStyle"); e.lightPromise = Str(en, "light");
                var rem = new List<ShotRemembered>();
                if (en.TryGetProperty("remembered", out var ra))
                    foreach (var a in ra.EnumerateArray())
                        rem.Add(new ShotRemembered { key = a[0].GetString() ?? "", place = a[1].GetString() ?? "", variants = a[2].GetString() ?? "", fallback = a[3].GetString() ?? "", shotIndex = (int)F(a, 4) });
                e.remembered = rem.ToArray();
                var lines = new List<ShotLine>();
                if (en.TryGetProperty("lines", out var la))
                    foreach (var a in la.EnumerateArray())
                        lines.Add(new ShotLine { id = a[0].GetString() ?? "", speaker = a[1].GetString() ?? "", text = a[2].GetString() ?? "", start = F(a, 3), end = F(a, 4), suggested = a.GetArrayLength() > 5 && F(a, 5) != 0 });
                e.lines = lines.ToArray();
                var sounds = new List<ShotSound>();
                if (en.TryGetProperty("sounds", out var sa))
                    foreach (var a in sa.EnumerateArray())
                        sounds.Add(new ShotSound { t = F(a, 0), duration = F(a, 1), sound = a[2].GetString() ?? "", feeling = a[3].GetString() ?? "" });
                e.sounds = sounds.ToArray();
                var shots = new List<ShotFrame>();
                if (!en.TryGetProperty("shots", out var ss)) throw new FormatException("Ending " + e.id + " has no shots");
                int order = 0;
                foreach (var sn in ss.EnumerateArray())
                {
                    var s = new ShotFrame
                    {
                        order = ++order, start = Num(sn, "start"), end = Num(sn, "end"), calmAt = Num(sn, "calm"),
                        title = Str(sn, "title"), place = Str(sn, "place"), action = Str(sn, "action"), cameraStyle = Str(sn, "cameraStyle"),
                        focusNote = Str(sn, "focus"), lighting = Str(sn, "lighting", "any"), up = Str(sn, "up", "y"), wideReason = Str(sn, "wide", "")
                    };
                    var things = new List<ShotThing>();
                    if (Has(sn, "set"))
                    {
                        var setEl = sn.GetProperty("set");
                        if (setEl.ValueKind == JsonValueKind.String) { var nm = setEl.GetString(); if (nm != "none") things.AddRange(sets[nm].Select(Clone)); }
                        else foreach (var snm in setEl.EnumerateArray()) things.AddRange(sets[snm.GetString() ?? ""].Select(Clone));
                    }
                    if (sn.TryGetProperty("things", out var tha)) foreach (var te in tha.EnumerateArray()) things.Add(ReadThing(te, false));
                    if (sn.TryGetProperty("actors", out var aca)) foreach (var ae in aca.EnumerateArray()) things.Add(ReadActor(ae));
                    s.things = things.ToArray();
                    if (sn.TryGetProperty("faces", out var fce))
                    {
                        var fc = new List<ShotFaceCheck>();
                        foreach (var a in fce.EnumerateArray())
                        {
                            string who = a.ValueKind == JsonValueKind.String ? (a.GetString() ?? "") : (a[0].GetString() ?? "");
                            float at = a.ValueKind == JsonValueKind.String ? s.calmAt : (a.GetArrayLength() > 1 ? F(a, 1) : s.calmAt);
                            fc.Add(new ShotFaceCheck { who = who, at = at, minPx = MinFacePx });
                        }
                        s.faces = fc.ToArray();
                    }
                    if (sn.TryGetProperty("beats", out var bea))
                    {
                        var bc = new List<ShotBeat>();
                        foreach (var a in bea.EnumerateArray()) bc.Add(new ShotBeat { t = F(a, 0), what = a[1].GetString() ?? "" });
                        s.beats = bc.ToArray();
                    }
                    var cams = new List<ShotCameraKey>();
                    if (sn.TryGetProperty("cam", out var ca))
                        foreach (var a in ca.EnumerateArray())
                            cams.Add(new ShotCameraKey { t = F(a, 0), x = F(a, 1), y = F(a, 2), z = F(a, 3), ax = F(a, 4), ay = F(a, 5), az = F(a, 6), fov = F(a, 7) });
                    s.camera = cams.ToArray();
                    var lights = new List<ShotLightKey>();
                    if (sn.TryGetProperty("light", out var li))
                        foreach (var a in li.EnumerateArray())
                        {
                            int n = a.GetArrayLength();
                            lights.Add(new ShotLightKey
                            {
                                t = F(a, 0), sky = a[1].GetString() ?? "000000", fill = a[2].GetString() ?? "000000", key = a[3].GetString() ?? "000000",
                                fillI = F(a, 4), keyI = F(a, 5), keyYaw = F(a, 6), keyPitch = F(a, 7), exposure = F(a, 8),
                                rim = n > 9 ? (a[9].GetString() ?? "") : "", rimI = n > 10 ? F(a, 10) : 0f
                            });
                        }
                    s.lights = lights.ToArray();
                    shots.Add(s);
                }
                e.shots = shots.ToArray();
                endings.Add(e);
            }
            book.endings = endings.ToArray();
            return book;
        }

        // ---- motion, light and camera sampling ----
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
            state.mood = MoodAt(th, t);
            LookAt(th, t, out state.lookYaw, out state.lookPitch);
            state.talk = TalkAt(th, t);
            return state;
        }

        static void Apply(ShotThingState state, ShotThing th, ShotThingKey a, ShotThingKey b, float u)
        {
            state.x = a.x + (b.x - a.x) * u; state.y = a.y + (b.y - a.y) * u; state.z = a.z + (b.z - a.z) * u;
            if (th.type == "box" || th.type == "sign")
            {
                float aw = a.w > 0 ? a.w : th.w, bw = b.w > 0 ? b.w : th.w;
                float ah = a.h > 0 ? a.h : th.h, bh = b.h > 0 ? b.h : th.h;
                float ad = a.d > 0 ? a.d : th.d, bd = b.d > 0 ? b.d : th.d;
                state.w = aw + (bw - aw) * u; state.h = ah + (bh - ah) * u; state.d = ad + (bd - ad) * u;
            }
            else if (th.type == "cylinder" && a.h > 0 && b.h > a.h) state.h = a.h + (b.h - a.h) * u;
        }

        public static string MoodAt(ShotThing th, float t)
        {
            string mood = "Neutral";
            if (th.moods == null) return mood;
            foreach (var m in th.moods) { if (m.t <= t + .0001f) mood = m.mood; else break; }
            return mood;
        }

        public static void LookAt(ShotThing th, float t, out float yaw, out float pitch)
        {
            yaw = 0; pitch = 0;
            if (th.looks == null || th.looks.Length == 0) return;
            var a = th.looks[0]; var b = th.looks[th.looks.Length - 1];
            if (t <= a.t) { yaw = a.yaw; pitch = a.pitch; return; }
            if (t >= b.t) { yaw = b.yaw; pitch = b.pitch; return; }
            for (int i = 0; i < th.looks.Length - 1; i++)
                if (t >= th.looks[i].t && t <= th.looks[i + 1].t)
                {
                    float u = Smooth((t - th.looks[i].t) / Math.Max(1e-5f, th.looks[i + 1].t - th.looks[i].t));
                    yaw = th.looks[i].yaw + (th.looks[i + 1].yaw - th.looks[i].yaw) * u;
                    pitch = th.looks[i].pitch + (th.looks[i + 1].pitch - th.looks[i].pitch) * u;
                    return;
                }
        }

        public static float TalkAt(ShotThing th, float t)
        {
            if (th.talks == null || th.talks.Length == 0) return 0f;
            var a = th.talks[0]; var b = th.talks[th.talks.Length - 1];
            if (t <= a.t) return a.amount;
            if (t >= b.t) return b.amount;
            for (int i = 0; i < th.talks.Length - 1; i++)
                if (t >= th.talks[i].t && t <= th.talks[i + 1].t)
                {
                    float u = Smooth((t - th.talks[i].t) / Math.Max(1e-5f, th.talks[i + 1].t - th.talks[i].t));
                    return th.talks[i].amount + (th.talks[i + 1].amount - th.talks[i].amount) * u;
                }
            return b.amount;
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
            if (right.Length < .5f) right = new ShotVec(1, 0, 0);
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

        static ShotLightState MakeLight(ShotLightKey a, ShotLightKey b, float u)
        {
            var none = new ShotRgb(0, 0, 0);
            ShotRgb ra = string.IsNullOrWhiteSpace(a.rim) ? none : ShotRgb.Parse(a.rim);
            ShotRgb rb = string.IsNullOrWhiteSpace(b.rim) ? none : ShotRgb.Parse(b.rim);
            return new ShotLightState
            {
                sky = ShotRgb.Lerp(ShotRgb.Parse(a.sky), ShotRgb.Parse(b.sky), u),
                fill = ShotRgb.Lerp(ShotRgb.Parse(a.fill), ShotRgb.Parse(b.fill), u),
                key = ShotRgb.Lerp(ShotRgb.Parse(a.key), ShotRgb.Parse(b.key), u),
                rim = ShotRgb.Lerp(ra, rb, u),
                fillI = a.fillI + (b.fillI - a.fillI) * u, keyI = a.keyI + (b.keyI - a.keyI) * u,
                keyYaw = a.keyYaw + (b.keyYaw - a.keyYaw) * u, keyPitch = a.keyPitch + (b.keyPitch - a.keyPitch) * u,
                exposure = a.exposure + (b.exposure - a.exposure) * u,
                rimI = a.rimI + (b.rimI - a.rimI) * u
            };
        }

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

        public static string UiAt(float px, float py, bool caption, bool prompt)
        {
            if (caption && px >= 4 && px <= 116 && py >= 528 && py <= 712) return "speaker picture";
            if (caption && px >= 118 && px <= 1148 && py >= 654 && py <= 708) return "caption strip";
            if (prompt && px >= 430 && px <= 850 && py >= 560 && py <= 602) return "Use prompt";
            if (py < 52f - 12f * (px / SheetW)) return "top bar";
            if (py > 650f - 18f * (px / SheetW)) return "bottom bar";
            return null;
        }

        static bool CastActor(ShotThing th) => th.type == "person" && !string.IsNullOrEmpty(th.cast);

        public static bool IsFocus(ShotThing th)
        {
            if (th.type == "person" && th.face && th.focus) return true;
            if (th.type == "sign" && th.focus) return true;
            if (th.role == "remembered" || th.role == "name" || th.watch) return true;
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
            var stats = LightingStats(scene, light, cam);
            CheckLight(shot, light, stats, issues, t);
            // Name strips must carry readable text whenever they are in frame.
            foreach (var thing in shot.things)
            {
                if (thing.role != "name" || string.IsNullOrWhiteSpace(thing.text)) continue;
                var st = StateAt(thing, t);
                if (!st.visible) continue;
                float fs = SignFontPx(cam, st, thing.text);
                if (fs < 14f)
                    issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "name too small", note = $"{fs:0} px lettering, needs 14 px" });
            }
            foreach (var thing in shot.things)
            {
                if (!IsFocus(thing)) continue;
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                AnalyzeTarget(ending, shot, thing, state, faces, scene, cam, light, line, prompt, issues, t);
            }
            return issues;
        }

        public static float SignFontPx(in ShotCamera cam, ShotThingState st, string text)
        {
            var c = new ShotVec(st.x, st.y, st.z);
            if (!Project(cam, c, SheetW, SheetH, out float cx, out float cy, out float depth) || depth <= .05f) return 0f;
            float focal = (SheetH * .5f) / cam.tanHalf;
            float pxW = st.w / depth * focal;
            float pxH = st.h / depth * focal;
            if (pxW <= 1 || pxH <= 1) return 0f;
            var lines = (text ?? "").Split('\n');
            int longest = Math.Max(1, lines.Max(l => l.Length));
            return Math.Min(pxH * .86f / lines.Length, pxW * .88f / (longest * .62f));
        }

        public sealed class ShotFace
        {
            public ShotVec[] pts;
            public ShotRgb color;
            public string owner;
            public bool soft;
        }

        static readonly ShotVec AX = new ShotVec(1, 0, 0), AY = new ShotVec(0, 1, 0), AZ = new ShotVec(0, 0, 1);

        static void RawPoly(List<ShotFace> faces, string owner, ShotRgb color, bool soft, params ShotVec[] pts) =>
            faces.Add(new ShotFace { pts = pts, color = color, owner = owner, soft = soft });

        static void ShadePoly(List<ShotFace> faces, string owner, ShotRgb baseColor, ShotVec normal, ShotLightState light, bool soft, params ShotVec[] pts) =>
            faces.Add(new ShotFace { pts = pts, color = Shade(baseColor, normal, baseColor, false, light), owner = owner, soft = soft });

        static void OBox(List<ShotFace> faces, string owner, ShotRgb baseColor, ShotVec c, ShotVec u, ShotVec v, ShotVec n,
            float hu, float hv, float hn, ShotLightState light, bool emissive = false, bool soft = false)
        {
            void Q(ShotVec nn, ShotVec p0, ShotVec p1, ShotVec p2, ShotVec p3) =>
                faces.Add(new ShotFace { pts = new[] { p0, p1, p2, p3 }, color = Shade(baseColor, nn, baseColor, emissive, light), owner = owner, soft = soft });
            Q(n, c + u * hu + v * hv + n * hn, c - u * hu + v * hv + n * hn, c - u * hu - v * hv + n * hn, c + u * hu - v * hv + n * hn);
            Q(n * -1f, c + u * hu + v * hv - n * hn, c + u * hu - v * hv - n * hn, c - u * hu - v * hv - n * hn, c - u * hu + v * hv - n * hn);
            Q(u, c + u * hu + v * hv + n * hn, c + u * hu - v * hv + n * hn, c + u * hu - v * hv - n * hn, c + u * hu + v * hv - n * hn);
            Q(u * -1f, c - u * hu + v * hv + n * hn, c - u * hu - v * hv - n * hn, c - u * hu - v * hv + n * hn, c - u * hu + v * hv - n * hn);
            Q(v, c + u * hu + v * hv + n * hn, c - u * hu + v * hv + n * hn, c - u * hu + v * hv - n * hn, c + u * hu + v * hv - n * hn);
            Q(v * -1f, c + u * hu - v * hv + n * hn, c + u * hu - v * hv - n * hn, c - u * hu - v * hv - n * hn, c - u * hu - v * hv + n * hn);
        }

        static void AxisBox(List<ShotFace> faces, string owner, ShotRgb color, float cx, float cy, float cz, float w, float h, float d,
            ShotLightState light, bool emissive = false, bool soft = false) =>
            OBox(faces, owner, color, new ShotVec(cx, cy, cz), AX, AY, AZ, w * .5f, h * .5f, d * .5f, light, emissive, soft);

        static ShotVec[] EllipseXY(float cx, float cy, float z, float rx, float ry, int n = 12)
        {
            var pts = new ShotVec[n];
            for (int i = 0; i < n; i++)
            {
                float a = (float)(2 * Math.PI * i / n);
                pts[i] = new ShotVec(cx + (float)Math.Cos(a) * rx, cy + (float)Math.Sin(a) * ry, z);
            }
            return pts;
        }

        static void RibbonXY(List<ShotFace> faces, string owner, ShotRgb color, float z, IList<(float x, float y)> pts, float half,
            ShotLightState light, bool raw = false)
        {
            for (int i = 0; i < pts.Count - 1; i++)
            {
                float dx = pts[i + 1].x - pts[i].x, dy = pts[i + 1].y - pts[i].y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < 1e-6f) continue;
                float nx = -dy / len * half, ny = dx / len * half;
                var q = new[]
                {
                    new ShotVec(pts[i].x - nx, pts[i].y - ny, z), new ShotVec(pts[i].x + nx, pts[i].y + ny, z),
                    new ShotVec(pts[i + 1].x + nx, pts[i + 1].y + ny, z), new ShotVec(pts[i + 1].x - nx, pts[i + 1].y - ny, z)
                };
                if (raw) faces.Add(new ShotFace { pts = q, color = color, owner = owner, soft = true });
                else faces.Add(new ShotFace { pts = q, color = Shade(color, AZ, color, false, light), owner = owner, soft = true });
            }
        }

        static void AddThingFaces(List<ShotFace> faces, ShotThing thing, ShotThingState st, ShotLightState light)
        {
            if (thing.type == "box")
            {
                AxisBox(faces, thing.name, ShotRgb.Parse(thing.color), st.x, st.y, st.z, st.w, st.h, st.d, light, thing.emissive);
            }
            else if (thing.type == "cylinder")
            {
                AddCylinder(faces, thing, new ShotVec(st.x, st.y, st.z), st.radius, st.h, light, 12, thing.name, thing.color, thing.emissive);
            }
            else if (thing.type == "sign")
            {
                AxisBox(faces, thing.name, ShotRgb.Parse(thing.color), st.x, st.y, st.z, st.w, st.h, Math.Max(.03f, st.d), light, thing.emissive);
            }
            else if (thing.type == "person")
            {
                AddPerson(faces, thing, st, light);
            }
            else if (thing.type == "hand")
            {
                AddHand(faces, thing, st, light);
            }
        }

        // ---- articulated hand: palm, four fingers and a thumb, in a front plane or flat on a top-view plane ----
        static void HandAxes(string plane, float turnDeg, out ShotVec u, out ShotVec v, out ShotVec n)
        {
            if (plane == "top") { u = AX; v = AZ; n = AY; }
            else { u = AY; v = AX; n = AZ; }
            float a = turnDeg * (float)Math.PI / 180f;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            ShotVec nu = u * c + ShotVec.Cross(n, u) * s;
            ShotVec nv = v * c + ShotVec.Cross(n, v) * s;
            u = nu.Normalized; v = nv.Normalized;
        }

        static void AddHand(List<ShotFace> faces, ShotThing thing, ShotThingState st, ShotLightState light)
        {
            string owner = thing.name;
            var skin = ShotRgb.Parse(thing.color);
            var rimC = RimColor(light);
            HandAxes(thing.plane, thing.turn, out var u, out var v, out var n);
            float w = st.w, h = st.h, d = st.d;
            var c = new ShotVec(st.x, st.y, st.z);
            float side = thing.side >= 0 ? 1f : -1f;
            string pose = thing.pose ?? "open";
            // sleeve first (behind the wrist along -u)
            if (!string.IsNullOrWhiteSpace(thing.sleeve) && thing.sleeveLen > 0)
            {
                var sc = ShotRgb.Parse(thing.sleeve);
                OBox(faces, owner, sc, c - u * (h * .5f + thing.sleeveLen * .5f) - u * .01f, u, v, n, thing.sleeveLen * .5f, w * .72f, d * .68f, light);
                if (rimC.HasValue)
                    RawPoly(faces, owner, rimC.Value, true,
                        c - u * (h * .5f + thing.sleeveLen) + v * (w * .78f) + n * (d * .62f),
                        c - u * (h * .5f + thing.sleeveLen) + v * (w * .78f) - n * (d * .62f),
                        c - u * (h * .5f + thing.sleeveLen * .1f) + v * (w * .78f) - n * (d * .62f),
                        c - u * (h * .5f + thing.sleeveLen * .1f) + v * (w * .78f) + n * (d * .62f));
            }
            // rim sliver behind palm (right/top edge)
            if (rimC.HasValue)
                OBox(faces, owner, rimC.Value, c + v * (w * .05f) + u * (h * .03f) + n * (d * .55f), u, v, n, h * .52f, w * .56f, d * .30f, light, true);
            float palmHU = h * .5f, palmHV = w * .5f, palmHN = d * .5f;
            OBox(faces, owner, skin, c, u, v, n, palmHU, palmHV, palmHN, light);
            // fingers: from the far edge of the palm along +u
            float[] baseV = { -.33f, -.11f, .11f, .33f };
            float[] lenK = { .86f, 1.0f, .95f, .78f };
            float fw = w * .19f, thick = d * .84f;
            bool point = pose == "point";
            for (int i = 0; i < 4; i++)
            {
                float k = lenK[i];
                bool shortFinger = pose == "grip" || (point && i != 0);
                float len = shortFinger ? w * .30f : w * (.72f + .25f * k);
                float drift = pose == "open" ? (i - 1.5f) * .06f : 0f;
                var fc = c + u * (h * .5f + len * .5f) + v * (w * baseV[i] + drift * w);
                if (shortFinger)
                {
                    // curled finger: knuckle bumps at the palm edge, tips folded across the front
                    var kc = c + u * (h * .5f - w * .04f) + v * (w * baseV[i]) - n * (d * .42f);
                    OBox(faces, owner, skin, kc, u, v, n, len * .52f, fw * .5f, d * .36f, light);
                    OBox(faces, owner, skin, c + u * (h * .5f - len * .45f) + v * (w * baseV[i]) - n * (d * .62f), u, v, n, w * .16f, fw * .46f, d * .24f, light);
                }
                else
                {
                    OBox(faces, owner, skin, fc, u, v, n, len * .5f, fw * .5f, thick * .5f, light);
                    // second phalanx tip
                    OBox(faces, owner, skin, fc + u * (len * .30f) - n * (d * .12f), u, v, n, len * .22f, fw * .46f, thick * .42f, light);
                }
            }
            // thumb: side depends on left/right hand
            if (pose == "grip")
            {
                var tc = c + u * (h * .08f) - v * side * (w * .10f) - n * (d * .72f);
                OBox(faces, owner, skin, tc, u, v, n, w * .11f, w * .58f, d * .36f, light);
            }
            else if (pose == "pinch")
            {
                var tc = c + u * (h * .35f) + v * side * (w * .18f) - n * (d * .10f);
                OBox(faces, owner, skin, tc, u, v, n, w * .34f, w * .18f, d * .50f, light);
            }
            else
            {
                var tc = c + u * (h * .10f) + v * side * (w * .62f) - n * (d * .08f);
                OBox(faces, owner, skin, tc, u * .80f + v * side * .45f, v * .45f - u * .45f, n, w * .30f, w * .20f, d * .46f, light);
            }
        }

        static ShotRgb? RimColor(ShotLightState light)
        {
            if (light.rimI <= 0.001f) return null;
            float k = Math.Min(1f, light.rimI);
            return new ShotRgb(Math.Min(1f, light.rim.r * k), Math.Min(1f, light.rim.g * k), Math.Min(1f, light.rim.b * k));
        }

        static ShotRgb Mix(ShotRgb a, ShotRgb b, float u) => new ShotRgb(a.r + (b.r - a.r) * u, a.g + (b.g - a.g) * u, a.b + (b.b - a.b) * u);
        static ShotRgb Dim(ShotRgb c, float f) => new ShotRgb(c.r * f, c.g * f, c.b * f);

        // ---- cast people: real silhouettes from the game's character code, with moods on the face ----
        static void AddPerson(List<ShotFace> faces, ShotThing thing, ShotThingState st, ShotLightState light)
        {
            string owner = thing.name;
            string style = thing.style ?? "clerk";
            var coat = ShotRgb.Parse(thing.color);
            var skin = ShotRgb.Parse(string.IsNullOrWhiteSpace(thing.skin) ? "bb8061" : thing.skin);
            var hair = ShotRgb.Parse(string.IsNullOrWhiteSpace(thing.hair) ? "151d24" : thing.hair);
            float x = st.x, y = st.y, z = st.z, w = st.w, h = st.h;
            float fh = st.faceRadius * 2f, fw = fh * (thing.headW > 0 ? thing.headW : .72f);
            float fy = st.faceY > 0 ? st.faceY : y + h * .89f;
            float hemY = y + h * .43f, waistY = y + h * .575f, shoulderY = y + h * .785f;
            float zf = z - w * .25f - .025f;
            var rimC = thing.rim ? RimColor(light) : null;

            // optional cast shadow on the ground, away from the sun
            if (thing.shadowLen > .01f)
            {
                float dx = thing.shadowX, dz = -.75f, len = thing.shadowLen;
                float sl = (float)Math.Sqrt(dx * dx + dz * dz);
                if (sl < .01f) { dx = -.7f; dz = .7f; sl = .99f; }
                dx /= sl; dz /= sl;
                var sh = new ShotRgb(.20f, .18f, .20f);
                float sw = w * .40f;
                float px = -dz * sw, pz = dx * sw;
                RawPoly(faces, owner, sh, true,
                    new ShotVec(x - sw, y + .012f, z), new ShotVec(x + sw, y + .012f, z),
                    new ShotVec(x + sw + dx * len + px, y + .012f, z + dz * len + pz),
                    new ShotVec(x - sw + dx * len - px, y + .012f, z + dz * len - pz));
            }

            // rim backing slivers behind the coat (thin blue edge on the lit side)
            if (rimC.HasValue)
            {
                // thin rain-light rim: one sliver behind the shoulders and one behind the head, never a halo
                AxisBox(faces, owner, rimC.Value, x + w * .05f, (hemY + shoulderY) * .5f + h * .015f, z + .02f, w * .88f, (shoulderY - hemY) + h * .015f, w * .32f, light, true);
                RawPoly(faces, owner, rimC.Value, true,
                    EllipseXY(x + fw * .05f, fy + fh * .03f, zf + .030f, fw * .515f, fh * .525f, 12));
                RawPoly(faces, owner, rimC.Value, true,
                    EllipseXY(x + w * .04f, hemY + (waistY - hemY) * .5f, z + .02f, w * .44f, (waistY - hemY) * .50f, 10));
            }

            // legs and boots
            var trouser = ShotRgb.Parse("1c232b"); var boot = ShotRgb.Parse("0f1318");
            for (int s = -1; s <= 1; s += 2)
            {
                AxisBox(faces, owner, trouser, x + s * w * .15f, (y + .07f + hemY) * .5f, z, w * .15f, Math.Max(.05f, hemY - y - .05f), w * .17f, light);
                AxisBox(faces, owner, boot, x + s * w * .15f, y + .04f, z - w * .03f, w * .16f, .08f, w * .25f, light);
            }

            // coat: lower and upper
            bool longSkirt = style == "vale";
            var lower = longSkirt ? ShotRgb.Parse("171325") : coat;
            AxisBox(faces, owner, lower, x, (hemY + waistY) * .5f, z, w * .84f, waistY - hemY + .02f, w * .38f, light);
            if (style == "sable")
                AxisBox(faces, owner, coat, x, (hemY + waistY) * .5f + h * .015f, z - w * .015f, w * .98f, waistY - hemY + h * .05f, w * .45f, light);
            AxisBox(faces, owner, coat, x, (waistY + shoulderY) * .5f, z, w * .88f, shoulderY - waistY + .02f, w * .42f, light);
            AxisBox(faces, owner, coat, x, shoulderY - h * .012f, z, w * .80f, h * .035f, w * .38f, light);

            // style decoration on the chest / skirt (front-facing actors only; backs show a plain coat)
            float zFront = z - w * .21f - .045f;
            if (!thing.back)
            {
            if (style == "sable")
            {
                // red sash from his right shoulder to left hip, and three brass buttons
                var sash = ShotRgb.Parse("942e26");
                RawPoly(faces, owner, Shade(sash, AZ, sash, false, light), false,
                    new ShotVec(x - w * .30f, shoulderY - h * .01f, zFront + .005f), new ShotVec(x - w * .17f, shoulderY - h * .005f, zFront + .005f),
                    new ShotVec(x + w * .30f, waistY - h * .015f, zFront + .005f), new ShotVec(x + w * .17f, waistY - h * .02f, zFront + .005f));
                var brass = ShotRgb.Parse("b58342");
                for (int k = 0; k < 3; k++)
                    AxisBox(faces, owner, brass, x + w * .13f + k * w * .055f, waistY + h * .045f + k * h * .006f, zFront + .01f, w * .035f, h * .022f, .02f, light);
                // white moustache is drawn with the face
            }
            else if (style == "malk")
            {
                // cream bow tie and three carbon slips pinned to the cardigan
                var cream = ShotRgb.Parse("d8d0b9");
                float bowY = shoulderY - h * .008f, bowZ = zFront + .012f;
                RawPoly(faces, owner, Shade(cream, AZ, cream, false, light), false,
                    new ShotVec(x - w * .15f, bowY, bowZ), new ShotVec(x - w * .03f, bowY + h * .012f, bowZ), new ShotVec(x - w * .03f, bowY - h * .012f, bowZ));
                RawPoly(faces, owner, Shade(cream, AZ, cream, false, light), false,
                    new ShotVec(x + w * .15f, bowY, bowZ), new ShotVec(x + w * .03f, bowY - h * .012f, bowZ), new ShotVec(x + w * .03f, bowY + h * .012f, bowZ));
                var paper = ShotRgb.Parse("d6cbb1"); var ink = ShotRgb.Parse("151d24");
                for (int k = 0; k < 3; k++)
                {
                    float sx = x - w * .24f + k * w * .045f, sy = waistY + h * (.055f + k * .012f);
                    AxisBox(faces, owner, paper, sx, sy, zFront + .012f, w * .085f, h * .10f, .012f, light);
                    AxisBox(faces, owner, ink, sx, sy + h * .012f, zFront + .020f, w * .055f, h * .010f, .008f, light);
                }
            }
            else if (style == "nima")
            {
                var paper = ShotRgb.Parse("d6cbb1"); var red = ShotRgb.Parse("942e26"); var brass = ShotRgb.Parse("b58342");
                // apron skirt/bib on the front, red pocket, brass ladle tucked in the waistband
                AxisBox(faces, owner, paper, x, (hemY + waistY) * .5f - h * .012f, zFront + .004f, w * .48f, waistY - hemY + h * .01f, .022f, light);
                AxisBox(faces, owner, paper, x, (waistY + shoulderY) * .5f - h * .015f, zFront + .006f, w * .40f, shoulderY - waistY - h * .012f, .022f, light);
                AxisBox(faces, owner, paper, x, shoulderY - .005f, zFront + .008f, w * .50f, .028f, .022f, light);
                AxisBox(faces, owner, red, x, waistY - h * .045f, zFront + .018f, w * .22f, h * .032f, .018f, light);
                AxisBox(faces, owner, brass, x + w * .07f, waistY + h * .025f, zFront + .022f, .016f, h * .11f, .016f, light);
                AxisBox(faces, owner, paper, x, (waistY + shoulderY) * .5f + h * .02f, zFront + .012f, w * .125f, h * .10f, .018f, light);
            }
            else if (style == "vale")
            {
                var paper = ShotRgb.Parse("d6cbb1"); var brass = ShotRgb.Parse("b58342");
                RawPoly(faces, owner, Shade(paper, AZ, paper, false, light), false,
                    new ShotVec(x - w * .09f, shoulderY, zFront + .006f), new ShotVec(x + w * .09f, shoulderY, zFront + .006f), new ShotVec(x, waistY + h * .13f, zFront + .006f));
                AxisBox(faces, owner, brass, x + w * .14f, shoulderY - h * .045f, zFront + .016f, w * .055f, w * .055f, .018f, light);
                AxisBox(faces, owner, brass, x, waistY - h * .005f, zFront + .014f, w * .06f, w * .06f, .018f, light);
            }
            else
            {
                var paper = ShotRgb.Parse("d6cbb1");
                RawPoly(faces, owner, Shade(paper, AZ, paper, false, light), false,
                    new ShotVec(x - w * .10f, shoulderY - h * .005f, zFront + .008f), new ShotVec(x, waistY + h * .14f, zFront + .008f), new ShotVec(x + w * .10f, shoulderY - h * .005f, zFront + .008f));
            }
            }

            // arms with sleeves and small hands
            var handSkin = skin;
            for (int s = -1; s <= 1; s += 2)
            {
                float ax = x + s * w * .54f;
                float topY = shoulderY - h * .015f, bottomY = hemY + h * .02f;
                AxisBox(faces, owner, coat, ax, (topY + bottomY) * .5f, z + .01f, w * .16f, topY - bottomY, w * .21f, light);
                float wristY = bottomY - .015f;
                AxisBox(faces, owner, handSkin, ax, wristY - .040f, z - w * .115f, w * .085f, .075f, .05f, light);
                for (int k = 0; k < 4; k++)
                    AxisBox(faces, owner, handSkin, ax + (k - 1.5f) * w * .023f, wristY - .095f, z - w * .125f, w * .019f, .050f, .024f, light);
                AxisBox(faces, owner, handSkin, ax - s * w * .055f, wristY - .040f, z - w * .125f, w * .028f, .045f, .028f, light);
            }

            // neck (never a floating head)
            float chinY = fy - fh * .46f;
            float neckTop = chinY + fh * .10f, neckBottom = shoulderY - h * .02f;
            AxisBox(faces, owner, Dim(skin, .82f), x, (neckTop + neckBottom) * .5f, z - .03f, Math.Max(.06f, fw * .36f), Math.Max(.05f, neckTop - neckBottom), Math.Max(.06f, fw * .36f), light);

            // back hair silhouette, head, ears, face, front hair
            if (!thing.back)
            {
                RawPoly(faces, owner, Shade(Dim(hair, .82f), AZ, Dim(hair, .82f), false, light), false,
                    EllipseXY(x, fy + fh * .05f, zf + .030f, fw * .56f, fh * .555f, 12));
            }
            if (thing.back)
            {
                RawPoly(faces, owner, Shade(hair, AZ, hair, false, light), false,
                    EllipseXY(x, fy + fh * .5f, zf - .01f, fw * .58f, fh * .60f, 12));
                AxisBox(faces, owner, Dim(skin, .8f), x, (fy - fh * .5f + neckBottom) * .5f, z - .03f, fw * .34f, .07f, fw * .34f, light);
                // back of coat collar and ears
                RawPoly(faces, owner, Shade(Dim(skin, .86f), AZ, Dim(skin, .86f), false, light), false,
                    EllipseXY(x - fw * .55f, fy, zf - .03f, fw * .085f, fh * .14f, 8));
                RawPoly(faces, owner, Shade(Dim(skin, .86f), AZ, Dim(skin, .86f), false, light), false,
                    EllipseXY(x + fw * .55f, fy, zf - .03f, fw * .085f, fh * .14f, 8));
                AddHairBackOrHat(faces, owner, x, fy, zf, fw, fh, hair, coat, style, thing.cast, light);
                return;
            }
            // ears
            var ear = Dim(skin, .86f);
            RawPoly(faces, owner, Shade(ear, AZ, ear, false, light), false, EllipseXY(x - fw * .51f, fy - fh * .005f, zf - .002f, fw * .09f, fh * .145f, 10));
            RawPoly(faces, owner, Shade(ear, AZ, ear, false, light), false, EllipseXY(x + fw * .51f, fy - fh * .005f, zf - .002f, fw * .09f, fh * .145f, 10));
            // head: rounded jaw polygon
            float hw = fw * .5f, hh = fh * .5f, yb = fy - hh * .02f;
            ShadePoly(faces, owner, skin, AZ, light, false,
                new ShotVec(x - hw * .72f, yb + hh * .80f, zf), new ShotVec(x - hw * .20f, yb + hh * 1.00f, zf), new ShotVec(x + hw * .30f, yb + hh * .98f, zf),
                new ShotVec(x + hw * .78f, yb + hh * .70f, zf), new ShotVec(x + hw * 1.00f, yb + hh * .08f, zf), new ShotVec(x + hw * .86f, yb - hh * .40f, zf),
                new ShotVec(x + hw * .48f, yb - hh * .86f, zf), new ShotVec(x, yb - hh * 1.00f, zf), new ShotVec(x - hw * .48f, yb - hh * .86f, zf),
                new ShotVec(x - hw * .86f, yb - hh * .40f, zf), new ShotVec(x - hw * 1.00f, yb + hh * .08f, zf));
            AddFace(faces, owner, x, fy, zf, fw, fh, skin, hair, coat, style, st.mood, st.lookYaw, st.lookPitch, st.talk, thing.browBase, light);
            AddHairFront(faces, owner, x, fy, zf, fw, fh, hair, coat, skin, style, thing.cast, light);
        }

        // placeholder helpers filled in below
        static readonly ShotRgb ColInk = new ShotRgb(.078f, .098f, .114f);

        static void AddFace(List<ShotFace> faces, string owner, float x, float fy, float zBase, float fw, float fh, ShotRgb skin, ShotRgb hair, ShotRgb coat,
            string style, string mood, float lookYaw, float lookPitch, float talk, float browBase, ShotLightState light)
        {
            float zf = zBase - .050f;
            string m = (mood ?? "Neutral").ToLowerInvariant();
            float eyeOpen = .92f, browLift = 0f, browInner = 0f, browOuter = 0f, smile = .15f, open = 0f, asym = 0f;
            bool happy = false, roundMouth = false;
            switch (m)
            {
                case "smug": eyeOpen = .70f; browLift = .15f; browInner = .10f; browOuter = .35f; smile = .62f; asym = .7f; break;
                case "delighted": happy = true; browLift = .55f; browInner = .20f; browOuter = .30f; smile = 1.0f; open = .55f; asym = .10f; break;
                case "alarmed": eyeOpen = 1.30f; browLift = .90f; browInner = .55f; browOuter = .25f; smile = -.10f; open = .60f; roundMouth = true; break;
                case "sulking": eyeOpen = .62f; browLift = -.15f; browInner = .35f; browOuter = -.30f; smile = -.75f; open = 0f; break;
                case "suspicious": eyeOpen = .75f; browLift = .12f; browInner = -.20f; browOuter = .10f; smile = -.10f; asym = .85f; break;
                case "exhausted": eyeOpen = .34f; browLift = -.10f; browInner = .22f; browOuter = -.22f; smile = -.42f; open = .16f; break;
            }
            var sclera = ShotRgb.Parse("cfc4b0");
            var iris = ShotRgb.Parse("4b6b55");
            var pupil = ShotRgb.Parse("14181c");
            var browCol = Dim(hair, .88f);
            var lip = style == "vale" ? ShotRgb.Parse("9c2f35") : ShotRgb.Parse("8a4638");
            float eyeY = fy + fh * .072f, edx = fw * .215f, erx = fw * .108f, ery = fh * .062f;
            float lx = Math.Clamp(lookYaw / 30f, -1f, 1f), ly = Math.Clamp(lookPitch / 28f, -1f, 1f);
            bool teary = false;

            for (int s = -1; s <= 1; s += 2)
            {
                float ex = x + s * edx;
                float localOpen = eyeOpen;
                if (m == "suspicious" && s > 0) localOpen *= .55f;
                localOpen *= 1f - .14f * talk;
                if (happy || localOpen <= .08f)
                {
                    var arc = new List<(float x, float y)>();
                    for (int i = 0; i <= 8; i++)
                    {
                        float u = i / 8f;
                        arc.Add((ex + (u * 2f - 1f) * erx * .82f, eyeY + (float)Math.Sin(u * Math.PI) * fh * .040f - fh * .006f));
                    }
                    RibbonXY(faces, owner, ColInk, zf + .014f, arc, fh * .016f, light);
                    continue;
                }
                float ry = Math.Max(fh * .012f, ery * localOpen);
                RawPoly(faces, owner, Shade(sclera, AZ, sclera, false, light), true, EllipseXY(ex, eyeY, zf + .010f, erx, ry, 12));
                float ir = Math.Min(erx * .58f, ry * .82f);
                float ix = ex + lx * erx * .32f;
                float iy = eyeY - ly * Math.Max(0f, ry - ir * .75f) * .70f;
                RawPoly(faces, owner, Shade(iris, AZ, iris, false, light), true, EllipseXY(ix, iy, zf + .014f, ir, ir, 10));
                RawPoly(faces, owner, pupil, true, EllipseXY(ix, iy, zf + .018f, ir * .50f, ir * .50f, 8));
                RawPoly(faces, owner, ShotRgb.Parse("fff7e6"), true, EllipseXY(ix - ir * .28f, iy + ir * .28f, zf + .020f, ir * .17f, ir * .17f, 6));
                var lid = new List<(float x, float y)>();
                for (int i = 0; i <= 6; i++)
                {
                    float u = i / 6f, a = (float)Math.PI * (1f - u);
                    lid.Add((ex + (float)Math.Cos(a) * erx * 1.03f, eyeY + (float)Math.Sin(a) * ry * 1.02f));
                }
                RibbonXY(faces, owner, Dim(skin, .55f), zf + .022f, lid, fh * .011f, light);
            }

            // brows
            for (int s = -1; s <= 1; s += 2)
            {
                float liftS = browLift + ((m == "smug" || m == "suspicious") ? (s > 0 ? asym * .85f : 0f) : 0f);
                float baseY = eyeY + ery * 1.58f + browBase * fh * .0045f + liftS * fh * .060f + talk * fh * .008f;
                float innerX = x + s * (edx - erx * .95f), outerX = x + s * (edx + erx * 1.02f);
                float innerY = baseY + browInner * fh * .055f, outerY = baseY + browOuter * fh * .055f;
                float midX = innerX + (outerX - innerX) * .58f, midY = innerY + (outerY - innerY) * .62f + (browInner < 0 ? 0 : fh * .012f);
                var pts = new List<(float x, float y)> { (innerX, innerY), (midX, midY), (outerX, outerY) };
                RibbonXY(faces, owner, browCol, zf + .024f, pts, fh * (style == "malk" ? .019f : .016f), light);
            }

            // nose
            {
                float noseTop = eyeY - ery * .15f, noseBot = fy - fh * .085f;
                var pts = new List<(float x, float y)> { (x + .004f * fw, noseTop), (x - .004f * fw, fy - fh * .13f), (x + .010f * fw, noseBot), (x + .045f * fw, noseBot - fh * .006f) };
                RibbonXY(faces, owner, Dim(skin, .72f), zf + .016f, pts, fh * .010f, light);
            }

            // mouth
            float mouthY = fy - fh * .185f;
            float mw = fw * (.30f + .06f * open);
            float mouthOpen = Math.Max(open, talk * .32f);
            float smileC = smile;
            float asymC = m == "smug" ? .55f : 0f;
            float Y(float u) => mouthY - smileC * fh * .050f * (1f - u * u) + asymC * fh * .018f * u;
            float MX(float u) => x + u * mw;
            float lipH = fh * (style == "vale" ? .016f : .015f);
            if (mouthOpen < .09f)
            {
                var line = new List<(float x, float y)>();
                for (int i = 0; i <= 8; i++) { float u = i / 4f - 1f; line.Add((MX(u), Y(u))); }
                RibbonXY(faces, owner, lip, zf + .020f, line, lipH, light);
            }
            else if (roundMouth)
            {
                RawPoly(faces, owner, Shade(lip, AZ, lip, false, light), true, EllipseXY(x, mouthY, zf + .016f, mw * .62f, fh * .090f * mouthOpen + fh * .012f, 10));
                RawPoly(faces, owner, ShotRgb.Parse("2a1414"), true, EllipseXY(x, mouthY, zf + .020f, mw * .52f, fh * .075f * mouthOpen, 10));
            }
            else
            {
                var top = new List<(float x, float y)>(); var bot = new List<(float x, float y)>();
                for (int i = 0; i <= 10; i++)
                {
                    float u = i / 5f - 1f;
                    float hh = fh * .070f * mouthOpen * (float)Math.Sqrt(Math.Max(0f, 1f - u * u));
                    top.Add((MX(u), Y(u) + hh + .006f * fh * (1 - u * u)));
                    bot.Add((MX(u), Y(u) - hh));
                }
                var dark = new List<ShotVec>();
                foreach (var p in top) dark.Add(new ShotVec(p.x, p.y, zf + .018f));
                for (int i = bot.Count - 1; i >= 0; i--) dark.Add(new ShotVec(bot[i].x, bot[i].y, zf + .018f));
                RawPoly(faces, owner, ShotRgb.Parse("2a1414"), true, dark.ToArray());
                if (mouthOpen > .28f)
                {
                    var teeth = new List<ShotVec>();
                    var tc = ShotRgb.Parse("f3ead6");
                    for (int i = 2; i <= 8; i++)
                    {
                        float u = i / 5f - 1f;
                        float hh = fh * .070f * mouthOpen * (float)Math.Sqrt(Math.Max(0f, 1f - u * u));
                        teeth.Add(new ShotVec(MX(u), Y(u) + hh + .006f * fh * (1 - u * u) - .002f, zf + .0195f));
                        teeth.Add(new ShotVec(MX(u), Y(u) + hh * .18f, zf + .0195f));
                    }
                    // simple row of small tooth quads
                    for (int i = 2; i < 8; i++)
                    {
                        float u0 = (i - 2) / 5f - 1f, u1 = (i - 1) / 5f - 1f;
                        float h0 = fh * .070f * mouthOpen * (float)Math.Sqrt(Math.Max(0f, 1f - u0 * u0));
                        float h1 = fh * .070f * mouthOpen * (float)Math.Sqrt(Math.Max(0f, 1f - u1 * u1));
                        RawPoly(faces, owner, Shade(tc, AZ, tc, false, light), true,
                            new ShotVec(MX(u0), Y(u0) + h0 * .92f, zf + .019f), new ShotVec(MX(u1), Y(u1) + h1 * .92f, zf + .019f),
                            new ShotVec(MX(u1), Y(u1) + h1 * .25f, zf + .019f), new ShotVec(MX(u0), Y(u0) + h0 * .25f, zf + .019f));
                    }
                }
                RibbonXY(faces, owner, lip, zf + .022f, top, lipH * .55f, light);
                RibbonXY(faces, owner, lip, zf + .022f, bot, lipH * .70f, light);
            }

            // moustaches for Sable (white, full) and Malk (grey, narrow)
            if (style == "sable" || style == "malk")
            {
                var mpt = new List<(float x, float y)>();
                float my = mouthY + fh * .072f, mww = fw * (style == "sable" ? .33f : .25f);
                for (int i = 0; i <= 8; i++)
                {
                    float u = i / 4f - 1f;
                    mpt.Add((x + u * mww, my + fh * .014f * (1f - u * u) - fh * .040f * (float)Math.Pow(Math.Abs(u), 2.4)));
                }
                RibbonXY(faces, owner, Dim(hair, .98f), zf + .027f, mpt, fh * (style == "sable" ? .023f : .016f), light);
            }

            // Malk's round brass spectacles
            if (style == "malk")
            {
                var brass = ShotRgb.Parse("b58342");
                float gz = zf + .030f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float ex = x + s * edx, rx = erx * 1.42f, ry = ery * 1.56f;
                    int n = 12;
                    for (int i = 0; i < n; i++)
                    {
                        float a0 = (float)(2 * Math.PI * i / n), a1 = (float)(2 * Math.PI * (i + 1) / n);
                        float irx = rx - fh * .011f, iry = ry - fh * .011f;
                        RawPoly(faces, owner, Shade(brass, AZ, brass, false, light), true,
                            new ShotVec(ex + (float)Math.Cos(a0) * rx, eyeY + (float)Math.Sin(a0) * ry, gz),
                            new ShotVec(ex + (float)Math.Cos(a1) * rx, eyeY + (float)Math.Sin(a1) * ry, gz),
                            new ShotVec(ex + (float)Math.Cos(a1) * irx, eyeY + (float)Math.Sin(a1) * iry, gz),
                            new ShotVec(ex + (float)Math.Cos(a0) * irx, eyeY + (float)Math.Sin(a0) * iry, gz));
                    }
                    RawPoly(faces, owner, Shade(brass, AZ, brass, false, light), true,
                        new ShotVec(ex + s * rx, eyeY + fh * .018f, gz), new ShotVec(x + s * fw * .55f, eyeY + fh * .012f, gz - .004f),
                        new ShotVec(x + s * fw * .55f, eyeY - fh * .006f, gz - .004f), new ShotVec(ex + s * rx, eyeY - fh * .012f, gz));
                }
                RawPoly(faces, owner, Shade(brass, AZ, brass, false, light), true,
                    new ShotVec(x - edx + erx * 1.52f, eyeY + fh * .016f, gz), new ShotVec(x + edx - erx * 1.52f, eyeY + fh * .016f, gz),
                    new ShotVec(x + edx - erx * 1.52f, eyeY - fh * .010f, gz), new ShotVec(x - edx + erx * 1.52f, eyeY - fh * .010f, gz));
            }
            if (teary) { }
        }

        static void AddHat(List<ShotFace> faces, string owner, float x, float fy, float zBase, float fw, float fh, ShotRgb coat, ShotRgb hair, string cast, ShotLightState light)
        {
            float zf = zBase - .060f;
            var def = ShotCast.Find(cast);
            string hat = def?.hat ?? "";
            if (string.IsNullOrEmpty(hat)) return;
            if (hat == "cap")
            {
                var cap = Dim(coat, .92f); var peak = new ShotRgb(.10f, .12f, .14f);
                ShadePoly(faces, owner, cap, AZ, light, false,
                    new ShotVec(x - fw * .56f, fy + fh * .33f, zf + .012f), new ShotVec(x - fw * .50f, fy + fh * .50f, zf + .004f),
                    new ShotVec(x, fy + fh * .56f, zf), new ShotVec(x + fw * .50f, fy + fh * .50f, zf + .004f),
                    new ShotVec(x + fw * .56f, fy + fh * .33f, zf + .012f));
                ShadePoly(faces, owner, peak, AZ, light, false,
                    new ShotVec(x - fw * .42f, fy + fh * .325f, zf + .035f), new ShotVec(x + fw * .42f, fy + fh * .325f, zf + .035f),
                    new ShotVec(x + fw * .34f, fy + fh * .285f, zf + .05f), new ShotVec(x - fw * .34f, fy + fh * .285f, zf + .05f));
            }
            else if (hat == "bowler")
            {
                var dark = new ShotRgb(.12f, .14f, .17f);
                RawPoly(faces, owner, Shade(dark, AZ, dark, false, light), true, EllipseXY(x, fy + fh * .50f, zf + .008f, fw * .56f, fh * .14f, 12));
                RawPoly(faces, owner, Shade(Dim(dark, .85f), AZ, Dim(dark, .85f), false, light), true, EllipseXY(x, fy + fh * .39f, zf + .020f, fw * .76f, fh * .050f, 12));
            }
            else if (hat == "scarf")
            {
                var kerchief = ShotRgb.Parse("8b1823");
                RawPoly(faces, owner, Shade(kerchief, AZ, kerchief, false, light), true,
                    new ShotVec(x - fw * .56f, fy + fh * .16f, zf + .01f), new ShotVec(x - fw * .46f, fy + fh * .40f, zf + .004f),
                    new ShotVec(x, fy + fh * .52f, zf), new ShotVec(x + fw * .46f, fy + fh * .40f, zf + .004f),
                    new ShotVec(x + fw * .56f, fy + fh * .16f, zf + .01f), new ShotVec(x + fw * .30f, fy + fh * .28f, zf + .02f),
                    new ShotVec(x, fy + fh * .32f, zf + .022f), new ShotVec(x - fw * .30f, fy + fh * .28f, zf + .02f));
            }
        }

        static void AddHairBackOrHat(List<ShotFace> faces, string owner, float x, float fy, float zf, float fw, float fh, ShotRgb hair, ShotRgb coat, string style, string cast, ShotLightState light)
        {
            AddHat(faces, owner, x, fy, zf, fw, fh, coat, hair, cast, light);
        }

        static void AddHairFront(List<ShotFace> faces, string owner, float x, float fy, float zBase, float fw, float fh, ShotRgb hair, ShotRgb coat, ShotRgb skin, string style, string cast, ShotLightState light)
        {
            float zf = zBase - .060f;
            var hairL = Shade(hair, AZ, hair, false, light);
            float z = zf + .012f;
            if (style == "vale")
            {
                var bun = ShotRgb.Parse("171325");
                RawPoly(faces, owner, Shade(bun, AZ, bun, false, light), true, EllipseXY(x + fw * .02f, fy + fh * .60f, zf - .018f, fw * .29f, fh * .165f, 12));
                var pen = ShotRgb.Parse("dfaf53");
                RibbonXY(faces, owner, Shade(pen, AZ, pen, false, light), zf + .004f, new List<(float x, float y)> { (x - fw * .32f, fy + fh * .70f), (x + fw * .26f, fy + fh * .53f) }, fh * .013f, light);
                RawPoly(faces, owner, Shade(pen, AZ, pen, false, light), true, EllipseXY(x - fw * .34f, fy + fh * .71f, zf, fh * .030f, fh * .030f, 8));
                ShadePoly(faces, owner, hair, AZ, light, false,
                    new ShotVec(x - fw * .54f, fy + fh * .10f, z), new ShotVec(x - fw * .50f, fy + fh * .34f, z), new ShotVec(x - fw * .26f, fy + fh * .52f, z),
                    new ShotVec(x + fw * .12f, fy + fh * .54f, z), new ShotVec(x + fw * .46f, fy + fh * .42f, z), new ShotVec(x + fw * .54f, fy + fh * .12f, z),
                    new ShotVec(x + fw * .38f, fy + fh * .28f, z), new ShotVec(x + fw * .08f, fy + fh * .33f, z), new ShotVec(x - fw * .20f, fy + fh * .24f, z));
                ShadePoly(faces, owner, hair, AZ, light, false,
                    new ShotVec(x - fw * .56f, fy + fh * .18f, z), new ShotVec(x - fw * .46f, fy + fh * .16f, z), new ShotVec(x - fw * .42f, fy - fh * .12f, z), new ShotVec(x - fw * .52f, fy - fh * .06f, z));
            }
            else if (style == "malk")
            {
                ShadePoly(faces, owner, hair, AZ, light, false,
                    new ShotVec(x - fw * .42f, fy + fh * .40f, z), new ShotVec(x - fw * .20f, fy + fh * .49f, z), new ShotVec(x + fw * .24f, fy + fh * .48f, z),
                    new ShotVec(x + fw * .44f, fy + fh * .37f, z), new ShotVec(x + fw * .26f, fy + fh * .38f, z), new ShotVec(x, fy + fh * .41f, z), new ShotVec(x - fw * .24f, fy + fh * .36f, z));
                RawPoly(faces, owner, hairL, true, EllipseXY(x - fw * .48f, fy + fh * .12f, zf + .006f, fw * .115f, fh * .155f, 10));
                RawPoly(faces, owner, hairL, true, EllipseXY(x + fw * .48f, fy + fh * .12f, zf + .006f, fw * .115f, fh * .155f, 10));
            }
            else if (style == "sable")
            {
                ShadePoly(faces, owner, hair, AZ, light, false,
                    new ShotVec(x - fw * .56f, fy + fh * .13f, z), new ShotVec(x - fw * .52f, fy + fh * .36f, z), new ShotVec(x - fw * .28f, fy + fh * .53f, z),
                    new ShotVec(x + fw * .10f, fy + fh * .55f, z), new ShotVec(x + fw * .46f, fy + fh * .44f, z), new ShotVec(x + fw * .56f, fy + fh * .15f, z),
                    new ShotVec(x + fw * .40f, fy + fh * .37f, z), new ShotVec(x + fw * .04f, fy + fh * .42f, z), new ShotVec(x - fw * .34f, fy + fh * .34f, z));
                RawPoly(faces, owner, hairL, true, EllipseXY(x - fw * .54f, fy + fh * .15f, zf + .006f, fw * .12f, fh * .17f, 10));
                RawPoly(faces, owner, hairL, true, EllipseXY(x + fw * .54f, fy + fh * .15f, zf + .006f, fw * .12f, fh * .17f, 10));
            }
            else if (style == "nima")
            {
                var kerchief = ShotRgb.Parse("ce893b"); var red = ShotRgb.Parse("942e26");
                // grey curls peeking out at the forehead
                for (int k = -1; k <= 1; k++)
                    RawPoly(faces, owner, hairL, true, EllipseXY(x + k * fw * .24f, fy + fh * .285f, zf + .011f, fw * .115f, fh * .060f, 10));
                ShadePoly(faces, owner, kerchief, AZ, light, false,
                    new ShotVec(x - fw * .56f, fy + fh * .15f, zf + .016f), new ShotVec(x - fw * .50f, fy + fh * .38f, zf + .012f), new ShotVec(x - fw * .22f, fy + fh * .51f, zf + .008f),
                    new ShotVec(x + fw * .22f, fy + fh * .52f, zf + .008f), new ShotVec(x + fw * .50f, fy + fh * .38f, zf + .012f), new ShotVec(x + fw * .56f, fy + fh * .15f, zf + .016f),
                    new ShotVec(x + fw * .34f, fy + fh * .30f, zf + .020f), new ShotVec(x, fy + fh * .35f, zf + .022f), new ShotVec(x - fw * .34f, fy + fh * .30f, zf + .020f));
                var kc = Shade(kerchief, AZ, kerchief, false, light);
                RawPoly(faces, owner, kc, true, EllipseXY(x + fw * .40f, fy + fh * .42f, zf + .024f, fw * .14f, fh * .10f, 10));
                var rc = Shade(red, AZ, red, false, light);
                RawPoly(faces, owner, rc, true, EllipseXY(x + fw * .48f, fy + fh * .36f, zf + .030f, fw * .075f, fh * .065f, 8));
            }
            else
            {
                ShadePoly(faces, owner, hair, AZ, light, false,
                    new ShotVec(x - fw * .52f, fy + fh * .12f, z), new ShotVec(x - fw * .47f, fy + fh * .36f, z), new ShotVec(x - fw * .20f, fy + fh * .51f, z),
                    new ShotVec(x + fw * .20f, fy + fh * .51f, z), new ShotVec(x + fw * .47f, fy + fh * .36f, z), new ShotVec(x + fw * .52f, fy + fh * .12f, z),
                    new ShotVec(x + fw * .38f, fy + fh * .35f, z), new ShotVec(x, fy + fh * .40f, z), new ShotVec(x - fw * .38f, fy + fh * .35f, z));
            }
            AddHat(faces, owner, x, fy, zf, fw, fh, coat, hair, cast, light);
        }

        static void AddBox(List<ShotFace> faces, ShotThing thing, ShotVec c, float x, float y, float z, ShotLightState light)
        {
            AxisBox(faces, thing.name, ShotRgb.Parse(thing.color), c.x, c.y, c.z, x * 2f, y * 2f, z * 2f, light, thing.emissive);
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
                faces.Add(new ShotFace { pts = new[] { p0, p1, q1, q0 }, color = Shade(baseColor, n, baseColor, emissive, light), owner = owner });
            }
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * 2f * (float)Math.PI / sides, a1 = (i + 1) * 2f * (float)Math.PI / sides;
                var p0 = new ShotVec(c.x + (float)Math.Cos(a0) * radius, y0, c.z + (float)Math.Sin(a0) * radius);
                var p1 = new ShotVec(c.x + (float)Math.Cos(a1) * radius, y0, c.z + (float)Math.Sin(a1) * radius);
                var q0 = new ShotVec(p0.x, y1, p0.z); var q1 = new ShotVec(p1.x, y1, p1.z);
                faces.Add(new ShotFace { pts = new[] { new ShotVec(c.x, y1, c.z), q0, q1 }, color = Shade(baseColor, new ShotVec(0, 1, 0), baseColor, emissive, light), owner = owner });
                faces.Add(new ShotFace { pts = new[] { new ShotVec(c.x, y0, c.z), p0, p1 }, color = Shade(baseColor, new ShotVec(0, -1, 0), baseColor, emissive, light), owner = owner });
            }
        }

        public sealed class ZBuffer
        {
            public readonly float[] depth = new float[Aw * Ah];
            public readonly string[] owner = new string[Aw * Ah];
            public readonly ShotRgb[] color = new ShotRgb[Aw * Ah];
        }

        static void Rasterize(ZBuffer buf, ShotVec[] pts, ShotRgb color, string owner, in ShotCamera cam)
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
            // fan from the first inside vertex so polygons with a vertex outside still rasterize their inside part
            int first = 0; while (first < n && !inside[first]) first++;
            if (first >= n) return;
            int prev = -1;
            for (int i = 1; i < n - 1; i++)
            {
                int k = (first + i) % n;
                if (!inside[k]) { prev = -1; continue; }
                if (prev < 0) { prev = k; continue; }
                Tri(buf, sx[first], sy[first], sz[first], sx[prev], sy[prev], sz[prev], sx[k], sy[k], sz[k], color, owner);
                prev = k;
            }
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

        static void AnalyzeTarget(ShotEnding ending, ShotFrame shot, ShotThing thing, ShotThingState state,
            List<ShotFace> faces, ZBuffer scene, ShotCamera cam, ShotLightState light, ShotLine line, bool prompt,
            List<ShotIssue> issues, float t)
        {
            bool isFace = thing.type == "person";
            bool isSign = thing.type == "sign";
            bool castActor = CastActor(thing);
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
            float scale = SheetW / (float)Aw;
            float bw = (maxX - minX) * scale, bh = (maxY - minY) * scale;
            float metric = isSign ? bh : Math.Max(bw, bh);
            bool small = metric < min;
            if (!isFace && !isSign && Math.Min(bw, bh) < min * .42f) small = true;
            if (visible > 0 && small && !castActor)
                issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "too small", note = $"{bw:0}x{bh:0} px, needs {min:0} px" });
        }

        static void AddCutOff(List<ShotIssue> issues, ShotThing thing, float t, ShotFrame shot)
        {
            issues.Add(new ShotIssue { t = t, shot = shot.order, target = thing.name, kind = "cut off" });
        }

        // ---- required faces: 70 px high at 1280x720 at the moment that counts, lit enough to read ----
        public sealed class ShotFaceReading
        {
            public string who;
            public float at, px, minPx, luma, lit, occluded, uiCovered;
            public bool cutOff, ok;
            public string reason = "";
            public string Describe()
            {
                string cover = occluded > .005f ? $", covered {occluded:P0}" : "";
                string ui = uiCovered > .005f ? $", under UI {uiCovered:P0}" : "";
                return $"{who} @{at:0.0} s: {px:0} px (needs {minPx:0}), luma {luma:0.00}, lit {lit:P0}{cover}{ui} {(ok ? "OK" : "FAIL " + reason)}";
            }
        }

        public static ShotFaceReading ReadFaceCheck(ShotEnding ending, ShotFrame shot, ShotFaceCheck check)
        {
            float t = check.at;
            var cam = CameraAt(shot, t);
            var light = LightAt(shot, t);
            var line = ending.LineAt(t);
            bool prompt = ending.PromptAt(t);
            var faces = new List<ShotFace>();
            ShotThing actor = null; ShotThingState st = null;
            foreach (var thing in shot.things)
            {
                var state = StateAt(thing, t);
                if (!state.visible) continue;
                AddThingFaces(faces, thing, state, light);
                if (thing.type == "person" && thing.name == check.who) { actor = thing; st = state; }
            }
            var reading = new ShotFaceReading { who = check.who, at = t, minPx = check.minPx <= 0 ? MinFacePx : check.minPx, ok = false, reason = "missing" };
            if (actor == null || st == null) return reading;
            var scene = new ZBuffer();
            foreach (var f in faces) Rasterize(scene, f.pts, f.color, f.owner, cam);
            float faceH = st.faceRadius * 2f, faceW = faceH * (actor.headW > 0 ? actor.headW : .72f);
            var center = new ShotVec(st.x, st.y + st.faceY, st.z - st.w * .25f - .025f);
            float depth = ShotVec.Dot(center - cam.position, cam.forward);
            if (depth <= .05f) { reading.cutOff = true; reading.reason = "behind camera"; return reading; }
            float focal720 = (SheetH * .5f) / cam.tanHalf;
            reading.px = faceH / depth * focal720;
            float focal = (Ah * .5f) / cam.tanHalf;
            float cx = Aw * .5f + ShotVec.Dot(center - cam.position, cam.right) / depth * focal;
            float cy = Ah * .5f - ShotVec.Dot(center - cam.position, cam.up) / depth * focal;
            float rx = faceW * .5f / depth * focal, ry = faceH * .5f / depth * focal;
            int x0 = Math.Max(0, (int)Math.Floor(cx - rx)), x1 = Math.Min(Aw - 1, (int)Math.Ceiling(cx + rx));
            int y0 = Math.Max(0, (int)Math.Floor(cy - ry)), y1 = Math.Min(Ah - 1, (int)Math.Ceiling(cy + ry));
            reading.cutOff = (cx - rx) < 0 || (cx + rx) > Aw || (cy - ry) < 0 || (cy + ry) > Ah;
            int total = 0, owned = 0, lit = 0;
            var occ = new Dictionary<string, int>(StringComparer.Ordinal);
            var ui = new Dictionary<string, int>(StringComparer.Ordinal);
            float lumaSum = 0f;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = ((x + .5f) - cx) / Math.Max(.001f, rx), dy = ((y + .5f) - cy) / Math.Max(.001f, ry);
                    if (dx * dx + dy * dy > 1f) continue;
                    total++;
                    int i = y * Aw + x;
                    float sx = (x + .5f) * SheetW / Aw, sy = (y + .5f) * SheetH / Ah;
                    string region = UiAt(sx, sy, line != null, prompt);
                    if (region != null) { if (!ui.ContainsKey(region)) ui[region] = 0; ui[region]++; continue; }
                    string so = scene.owner[i];
                    if (so == actor.name)
                    {
                        owned++;
                        float lu = scene.color[i].Luma;
                        lumaSum += lu;
                        if (lu >= FaceLitLuma) lit++;
                    }
                    else if (scene.depth[i] > 0 && scene.depth[i] < depth - .02f)
                    {
                        if (!occ.ContainsKey(so)) occ[so] = 0;
                        occ[so]++;
                    }
                }
            if (total == 0) { reading.reason = "nothing in face area"; return reading; }
            int uiCount = ui.Values.Sum(); int occCount = occ.Values.Sum();
            reading.occluded = occCount / (float)total;
            reading.uiCovered = uiCount / (float)total;
            reading.luma = owned > 0 ? lumaSum / owned : 0f;
            reading.lit = owned > 0 ? lit / (float)owned : 0f;
            var reasons = new List<string>();
            if (reading.px < reading.minPx - .01f) reasons.Add("too small");
            if (reading.cutOff) reasons.Add("cut off");
            if (uiCount > 0 && ui.Values.Max() / (float)total >= .03f) reasons.Add("under UI");
            if (occludedOk(occCount, total) == false) reasons.Add("covered by " + occ.OrderByDescending(p => p.Value).First().Key);
            if (reading.luma < FaceLitLuma || reading.lit < FaceMinLit) reasons.Add("too dark");
            reading.ok = reasons.Count == 0;
            reading.reason = string.Join(", ", reasons);
            return reading;
        }

        static bool occludedOk(int covered, int total) => total <= 0 || covered / (float)total < .16f;

        public static List<ShotFinding> Scan(ShotEnding ending, float step = .5f)
        {
            var map = new Dictionary<string, ShotFinding>(StringComparer.Ordinal);
            var order = new List<string>();
            void Add(ShotIssue issue)
            {
                string otherKey = issue.kind == "lighting" ? "promise" : issue.kind == "too small" || issue.kind == "face too small" || issue.kind == "face too dark" || issue.kind == "name too small" ? "size" : issue.other ?? "";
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
                    if (issue.t < f.first) f.first = issue.t;
                    if (issue.t > f.last) f.last = issue.t;
                    f.lastShot = issue.shot;
                    if (issue.percent > f.maxPercent) f.maxPercent = issue.percent;
                    f.other = issue.other ?? f.other;
                    if (!string.IsNullOrEmpty(issue.note)) f.note = issue.note;
                }
            }
            int frames = (int)Math.Floor(ending.duration / step) + 1;
            for (int i = 0; i < frames; i++)
            {
                float t = Math.Min(ending.duration - .001f, i * step);
                foreach (var issue in Analyze(ending, t)) Add(issue);
            }
            // Required faces: checked at the exact moment that counts, not on the 0.5 s grid.
            foreach (var shot in ending.shots)
            {
                if (shot.faces == null) continue;
                foreach (var fc in shot.faces)
                {
                    var rd = ReadFaceCheck(ending, shot, fc);
                    if (rd.ok) continue;
                    AddFaceIssues(ending, shot, fc, rd, Add);
                }
            }
            return order.Select(k => map[k]).ToList();
        }

        static void AddFaceIssues(ShotEnding ending, ShotFrame shot, ShotFaceCheck check, ShotFaceReading rd, Action<ShotIssue> add)
        {
            float t = check.at;
            if (rd.px < rd.minPx - .01f)
                add(new ShotIssue { t = t, shot = shot.order, target = check.who, kind = "face too small", note = $"{rd.px:0} px, needs {rd.minPx:0} px" });
            if (rd.cutOff)
                add(new ShotIssue { t = t, shot = shot.order, target = check.who, kind = "cut off" });
            if (rd.uiCovered >= .03f)
            {
                // report the named UI region from the same geometry
                string region = FaceUiRegion(ending, shot, check);
                string kind = region == "Use prompt" ? "behind Use prompt" : "behind " + region;
                if (region == "top bar") kind = "under top bar";
                if (region == "bottom bar") kind = "under bottom bar";
                add(new ShotIssue { t = t, shot = shot.order, target = check.who, kind = kind, percent = rd.uiCovered * 100f });
            }
            if (rd.occluded >= .16f)
            {
                string other = FaceTopOccluder(ending, shot, check, out float frac);
                string kind = frac >= .55f ? "hidden" : "covered";
                add(new ShotIssue { t = t, shot = shot.order, target = check.who, kind = kind, other = other, percent = frac * 100f });
            }
            if (rd.luma < FaceLitLuma || rd.lit < FaceMinLit)
                add(new ShotIssue { t = t, shot = shot.order, target = check.who, kind = "face too dark", note = $"mean luma {rd.luma:0.00}, lit {rd.lit:P0}; needs luma {FaceLitLuma:0.00} and {FaceMinLit:P0} lit" });
        }

        static string FaceUiRegion(ShotEnding ending, ShotFrame shot, ShotFaceCheck check)
        {
            float t = check.at; var cam = CameraAt(shot, t); var light = LightAt(shot, t);
            ShotThing actor = null; ShotThingState st = null;
            foreach (var thing in shot.things) { var s = StateAt(thing, t); if (thing.type == "person" && thing.name == check.who) { actor = thing; st = s; } }
            if (actor == null) return "UI";
            float faceH = st.faceRadius * 2f, faceW = faceH * (actor.headW > 0 ? actor.headW : .72f);
            var center = new ShotVec(st.x, st.y + st.faceY, st.z - st.w * .25f - .025f);
            float depth = ShotVec.Dot(center - cam.position, cam.forward);
            float focal = (Ah * .5f) / cam.tanHalf;
            float cx = Aw * .5f + ShotVec.Dot(center - cam.position, cam.right) / depth * focal;
            float cy = Ah * .5f - ShotVec.Dot(center - cam.position, cam.up) / depth * focal;
            float rx = faceW * .5f / depth * focal, ry = faceH * .5f / depth * focal;
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            var line = ending.LineAt(t); bool prompt = ending.PromptAt(t);
            for (int y = Math.Max(0, (int)(cy - ry)); y <= Math.Min(Ah - 1, (int)(cy + ry)); y++)
                for (int x = Math.Max(0, (int)(cx - rx)); x <= Math.Min(Aw - 1, (int)(cx + rx)); x++)
                {
                    float dx = ((x + .5f) - cx) / Math.Max(.001f, rx), dy = ((y + .5f) - cy) / Math.Max(.001f, ry);
                    if (dx * dx + dy * dy > 1f) continue;
                    string region = UiAt((x + .5f) * SheetW / Aw, (y + .5f) * SheetH / Ah, line != null, prompt);
                    if (region != null) { if (!counts.ContainsKey(region)) counts[region] = 0; counts[region]++; }
                }
            return counts.OrderByDescending(p => p.Value).Select(p => p.Key).FirstOrDefault() ?? "UI";
        }

        static string FaceTopOccluder(ShotEnding ending, ShotFrame shot, ShotFaceCheck check, out float frac)
        {
            float t = check.at; var cam = CameraAt(shot, t); var light = LightAt(shot, t);
            var faces = new List<ShotFace>(); ShotThing actor = null; ShotThingState st = null;
            foreach (var thing in shot.things)
            {
                var s = StateAt(thing, t); if (!s.visible) continue;
                AddThingFaces(faces, thing, s, light);
                if (thing.type == "person" && thing.name == check.who) { actor = thing; st = s; }
            }
            frac = 0f; if (actor == null) return "something";
            var scene = new ZBuffer();
            foreach (var f in faces) Rasterize(scene, f.pts, f.color, f.owner, cam);
            float faceH = st.faceRadius * 2f, faceW = faceH * (actor.headW > 0 ? actor.headW : .72f);
            var center = new ShotVec(st.x, st.y + st.faceY, st.z - st.w * .25f - .025f);
            float depth = ShotVec.Dot(center - cam.position, cam.forward);
            float focal = (Ah * .5f) / cam.tanHalf;
            float cx = Aw * .5f + ShotVec.Dot(center - cam.position, cam.right) / depth * focal;
            float cy = Ah * .5f - ShotVec.Dot(center - cam.position, cam.up) / depth * focal;
            float rx = faceW * .5f / depth * focal, ry = faceH * .5f / depth * focal;
            int total = 0; var occ = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int y = Math.Max(0, (int)(cy - ry)); y <= Math.Min(Ah - 1, (int)(cy + ry)); y++)
                for (int x = Math.Max(0, (int)(cx - rx)); x <= Math.Min(Aw - 1, (int)(cx + rx)); x++)
                {
                    float dx = ((x + .5f) - cx) / Math.Max(.001f, rx), dy = ((y + .5f) - cy) / Math.Max(.001f, ry);
                    if (dx * dx + dy * dy > 1f) continue;
                    total++;
                    int i = y * Aw + x; string so = scene.owner[i];
                    if (so != actor.name && scene.depth[i] > 0 && scene.depth[i] < depth - .02f) { if (!occ.ContainsKey(so)) occ[so] = 0; occ[so]++; }
                }
            if (total == 0 || occ.Count == 0) return "something";
            var top = occ.OrderByDescending(p => p.Value).First();
            frac = top.Value / (float)total;
            return top.Key;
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
    }
}
