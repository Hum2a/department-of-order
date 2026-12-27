using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Veyr
{
    // Consolidation, Betrayal and Collapse, played from the approved plans in Shots.json.
    public sealed partial class Session
    {
        static ShotBook shotsBook;
        ShotStage shots;
        bool handUsed;

        static ShotEnding PlanFor(Ending outcome)
        {
            if (shotsBook == null)
            {
                var asset = Resources.Load<TextAsset>("Shots");
                if (!asset) throw new System.FormatException("Shots.json is missing");
                shotsBook = Shots.Load(asset.text);
            }
            return shotsBook.Find(outcome.ToString()) ?? throw new System.FormatException("Shots.json has no " + outcome);
        }

        // Petty honours are counted once, as the last scene begins.
        void FileCitations()
        {
            if (string.IsNullOrEmpty(file)) return;
            CitationStore.Award(Path.Combine(Path.GetDirectoryName(file), Citations.FileName), book, state);
        }

        static string LineAt(ShotEnding plan, float t)
        {
            foreach (var line in plan.lines) if (t >= line.start && t < line.end) return line.id;
            return "";
        }

        void PoseShots(ShotEnding plan, float t, float hand)
        {
            shots.SetTalk(speech.Caption != null ? speech.Caption.speaker : "", speech.Caption != null ? speech.Mouth : 0);
            shots.Pose(t, hand);
            audioBus.street = plan.id == "Collapse";
            audioBus.lift = false;
            audioBus.heat = state.Tension;
        }

        IEnumerator PlayShots(Ending outcome)
        {
            EnsureFinales();
            FileCitations();
            var plan = PlanFor(outcome);
            var places = Finale.Stage(book, state, finalesBook);
            mode = Mode.Scene; playing = true; ascending = true; nextBeat = false; leaveScene = false; handUsed = false;
            staging = "final"; stagings++; Time.timeScale = 1; audioBus.paused = false;
            speech.Skip(); ascensionPrompt = "";
            shots = new GameObject(outcome + " stage").AddComponent<ShotStage>();
            shots.Build(quarter, cast, plan, places, eye, prefs.calm);
            bool live = !testing || keyTest || film;
            float began = Time.realtimeSinceStartup;
            try
            {
                if (!live) yield return ShotsEvidence(plan);
                else
                {
                    float t = 0, prev = 0, lead = 0, hand = 0;
                    // The musical box runs out of notes before the hot water does.
                    float quietAt = outcome == Ending.Collapse ? 36.2f : float.MaxValue;
                    lastCaption = "";
                    audioBus.Rig(plan.id);
                    PoseShots(plan, 0, 0);
                    ui.Veil = 0; Draw();
                    while (t < plan.duration && !leaveScene)
                    {
                        float dt = Mathf.Min(.1f, Time.unscaledDeltaTime);
                        float next = t + dt; bool jumped = false;
                        if (nextBeat)
                        {
                            nextBeat = false;
                            if (!handUsed && t >= plan.handStart && t < plan.handAuto) handUsed = true;
                            else
                            {
                                int shot = ShotStage.ShotAt(plan, t);
                                speech.Skip(); audioBus.Cut();
                                if (shot >= plan.shots.Length) break;
                                next = plan.shots[shot].start; jumped = true;
                            }
                        }
                        if (jumped) prev = next;
                        t = next;
                        // Your hand obeys you at once. Everybody else keeps their place in the scene.
                        float was = hand;
                        if (handUsed) lead += dt * 2.6f;
                        hand = Mathf.Max(t, Mathf.Min(plan.handAuto + .05f, t + lead));
                        if (!jumped)
                        {
                            foreach (var line in plan.lines)
                            {
                                if (prev < line.start && t >= line.start) speech.Cue(line.id, line.end - line.start);
                                if (prev < line.end && t >= line.end && speech.Caption != null && speech.Caption.id == line.id) speech.Skip();
                            }
                            audioBus.Follow(prev, t, plan.handStart, plan.handAuto);
                            audioBus.Hand(was, hand, plan.handStart, plan.handAuto);
                        }
                        if (t >= quietAt) hush = Mathf.MoveTowards(hush, 0, dt * 1.4f);
                        string want = !handUsed && t >= plan.handStart && t < plan.handEnd ? plan.handPrompt : "";
                        if (want != ascensionPrompt) { ascensionPrompt = want; Draw(); }
                        PoseShots(plan, t, hand);
                        string caption = speech.Caption != null ? speech.Caption.id : "";
                        if (caption != lastCaption) { lastCaption = caption; Draw(); }
                        prev = t;
                        yield return null;
                    }
                }
            }
            finally
            {
                speech.Skip(); audioBus.Clear(); hush = 1; audioBus.street = true;
                if (testing && shots && shots.FramesObserved > 0)
                    Debug.Log($"DOO {plan.id.ToUpperInvariant()} STAGE {shots.FramesObserved} frames, worst {shots.WorstFrameMs:F2} ms, {shots.SlowFrames} over 16.7 ms, allocated {shots.MemoryBefore / 1048576f:F1} to {shots.PeakAllocated / 1048576f:F1} MiB, {shots.Remembered} remembered");
                if (shots) { shots.Dispose(); shots = null; }
                ascending = false; ascensionPrompt = ""; playing = false; staging = ""; beat = null;
                if (state != null && state.Outcome != Ending.Pending) openFinaleAfterScene = true;
                ui.Veil = 1;
                if (eye)
                {
                    eye.transform.localPosition = Vector3.up * 1.63f; eye.fieldOfView = prefs.fov;
                    Look();
                }
            }
            Log("scene", "final", state.Day, (int)((Time.realtimeSinceStartup - began) * 1000), OnOff(leaveScene));
        }

        static float[] Stills(string id) =>
            id == "Consolidation" ? new[] { 4.6f, 10.4f, 20.1f, 25.4f, 34.6f, 41.6f, 51f } :
            id == "Betrayal" ? new[] { 4.4f, 9.7f, 18.6f, 26.6f, 36.2f, 41f, 51f } :
            new[] { 4.6f, 11.6f, 21f, 29f, 36.2f, 42f, 56.2f };

        IEnumerator ShotsEvidence(ShotEnding plan)
        {
            string shown = "";
            IEnumerator Still(float t, string name)
            {
                string want = LineAt(plan, t);
                if (want != shown) { if (want == "") speech.Skip(); else speech.Cue(want); shown = want; }
                ascensionPrompt = t >= plan.handStart && t < plan.handEnd ? plan.handPrompt : "";
                PoseShots(plan, t, t); ui.Veil = 0; Draw();
                yield return Shot(name);
                if (shots) shots.SkipNextFrame();
            }
            var stills = Stills(plan.id);
            for (int i = 0; i < stills.Length; i++) yield return Still(stills[i], $"20-final-{plan.id}-{i + 1}");
            if (Screen.height < 900)
            {
                speech.Skip(); shown = "";
                for (int f = 0; f < plan.duration / 2; f++)
                    yield return Still(1 + f * 2, "21-" + plan.id.ToLowerInvariant() + "-film-" + (f + 1).ToString("00"));
            }
            speech.Skip(); ascensionPrompt = "";
        }

        // Review only. One ending played by hand: captions, the hand, skipping, reduced motion and the way out.
        IEnumerator ShotsLiveCheck(Ending outcome, string tape, bool calm)
        {
            if (!testing || area != 1 || quarter == null) { Debug.Log("DOO " + outcome + " LIVE skipped outside Review"); yield break; }
            var keyboard = InputSystem.AddDevice<Keyboard>();
            bool oldKey = keyTest, oldCalm = prefs.calm;
            state = Office.Replay(book, 391, tape);
            Require(state.Outcome == outcome, "Live " + outcome + " replay");
            var plan = PlanFor(outcome);
            quarter.bare = false; quarter.Apply(state, prefs.calm, book, words);
            prefs.calm = calm; busy = true; keyTest = true; openFinaleAfterScene = false;
            IEnumerator Press(Key key)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                yield return null; yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }
            IEnumerator Until(System.Func<bool> ready, float seconds)
            {
                float from = Time.realtimeSinceStartup;
                while (!ready() && Time.realtimeSinceStartup - from < seconds) yield return null;
            }
            StartCoroutine(PlayShots(outcome));
            yield return Until(() => playing && shots, 3);
            Require(playing && shots, outcome + " live start");
            yield return Until(() => speech.Caption != null && speech.Caption.id == plan.lines[0].id, 5);
            Require(speech.Caption != null && speech.Caption.id == plan.lines[0].id, outcome + " first caption");
            for (int shot = 2; shot <= plan.handShot; shot++)
            {
                yield return Press(prefs.keys[UseIndex]);
                yield return Until(() => shots && shots.CurrentShot == shot, 2);
                Require(shots && shots.CurrentShot == shot, outcome + " advances to shot " + shot);
            }
            if (calm)
            {
                yield return null; var held = eye.transform.position;
                yield return new WaitForSecondsRealtime(.3f);
                Require((eye.transform.position - held).sqrMagnitude < .0001f, outcome + " holds the camera in reduced motion");
            }
            yield return Until(() => ascensionPrompt.Length > 0, 6);
            Require(ascensionPrompt.Length > 0, outcome + " hand prompt");
            yield return Press(prefs.keys[UseIndex]);
            yield return Until(() => shots && shots.HandTime >= plan.handAuto, 2.5f);
            Require(shots && shots.HandTime >= plan.handAuto && shots.CurrentShot == plan.handShot && ascensionPrompt.Length == 0, outcome + " hand obeys");
            for (int shot = plan.handShot + 1; shot <= plan.shots.Length; shot++)
            {
                yield return Press(prefs.keys[UseIndex]);
                yield return Until(() => shots && shots.CurrentShot == shot, 2);
                Require(shots && shots.CurrentShot == shot, outcome + " advances to shot " + shot);
            }
            yield return Press(prefs.keys[UseIndex]);
            yield return Until(() => !playing, 2);
            Require(!playing && !shots && openFinaleAfterScene, outcome + " returns to the personnel file");
            Require((eye.transform.localPosition - Vector3.up * 1.63f).sqrMagnitude < .0001f && hush == 1, outcome + " puts the street back");
            busy = false; openFinaleAfterScene = false; prefs.calm = oldCalm; keyTest = oldKey;
            InputSystem.RemoveDevice(keyboard);
            state = new Shift(391); quarter.bare = true; quarter.Apply(state, prefs.calm, book, words);
            mode = Mode.Title; focus = 0; ui.Veil = 1; Draw();
            Debug.Log($"DOO {outcome.ToString().ToUpperInvariant()} LIVE caption, skip, hand{(calm ? ", reduced motion" : "")} and return passed");
        }
    }
}
