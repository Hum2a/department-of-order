using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Veyr.Letterpress;

namespace Veyr
{
    // D57 Ascension ending and the personnel file page shared by every ending.
    public sealed partial class Session
    {
        FinalesBook finalesBook;
        Stage stage;
        bool ascending, openFinaleAfterScene;
        string ascensionPrompt = "";
        // How much of the score an ending lets through. The player's own setting is never touched.
        float hush = 1;
        int finalePage;
        bool FinaleReview => state != null && book != null && Outside && state.Day == book.DayCount && state.Signed;

        static readonly (float start, float end, string id)[] AscensionLines =
        {
            (2.0f, 6.2f, "scene.Ascension.1"),
            (11.0f, 14.8f, "end.Ascension"),
            (28.0f, 32.2f, "scene.Ascension.2"),
            (36.2f, 41.8f, "scene.Ascension.3"),
            (45.0f, 47.08f, "scene.Ascension.4"),
            (47.1f, 51.5f, "scene.Ascension.5"),
            (56.0f, 60.8f, "scene.Ascension.6")
        };

        static string AscensionLineAt(float t)
        {
            foreach (var line in AscensionLines)
                if (t >= line.start && t < line.end) return line.id;
            return "";
        }

        void EnsureFinales()
        {
            if (finalesBook != null) return;
            var asset = Resources.Load<TextAsset>("Finales");
            if (!asset) throw new System.FormatException("Finales.json is missing");
            finalesBook = JsonUtility.FromJson<FinalesBook>(asset.text);
            if (finalesBook == null) throw new System.FormatException("Finales.json is empty");
            finalesBook.Validate(book);
        }

        void FinaleEnter() => finalePage = 0;

        bool FinaleBack()
        {
            if (!FinaleReview || finalePage == 0) return false;
            finalePage = 0; focus = 0; audioBus.Paper(); Draw(); return true;
        }

        void FinaleChoose()
        {
            if (!FinaleReview) return;
            if (finalePage == 0)
            {
                if (focus == 0) { finalePage = 1; focus = 0; audioBus.Paper(); Draw(); }
                else Show(Mode.Walk);
            }
            else
            {
                if (focus == 0) Colophon();
                else if (focus == 1) { finalePage = 0; focus = 0; audioBus.Paper(); Draw(); }
                else Show(Mode.Walk);
            }
        }

        void DrawFinalePage()
        {
            EnsureFinales();
            var page = Finale.Build(book, state, finalesBook);
            ui.Backdrop();
            ui.Sheet(76, 22, 1128, 678);
            ui.Logo(1122, 574, 62, "d9ccae", "f6ecd4");
            // Kicker and title slab.
            ui.Slab(122, 52, 650, 32, Red, 6, 1);
            ui.Type(page.kicker, 138, 53, 620, 30, Letterpress.ScaleCaption, Cream, true);
            ui.Slab(108, 96, 1038, 72, Red, 12, 5);
            ui.Slab(116, 90, 1038, 72, Base, 12, 5);
            ui.Headline(page.title, 148, 94, 960, 64, 42, Cream, 1, false, .5f, Red);
            if (finalePage == 0)
            {
                ui.Type(page.rankLine, 136, 168, 860, 30, Letterpress.ScaleNumber, Gold, true);
                ui.Type(page.epitaph, 136, 198, 980, 46, 18, Cream);
                ui.Type(page.memoriesHeading, 132, 250, 760, 28, Letterpress.ScaleChoice, Red, true);
                float y = 281f;
                for (int i = 0; i < page.memories.Length && i < 4; i++)
                {
                    ui.Box(138, y + 12, 9, 4, Red);
                    ui.Type(page.memories[i].text, 160, y, 966, 42, 17, Cream);
                    y += 43f;
                }
                ui.Type(page.worstHeading, 132, 465, 450, 27, Letterpress.ScaleChoice, Red, true);
                ui.Type(page.worst, 136, 493, 452, 54, 17, Cream);
                ui.Type(page.lossHeading, 648, 465, 450, 27, Letterpress.ScaleChoice, Red, true);
                ui.Type(page.loss, 652, 493, 452, 54, 17, Cream);
                ui.Type(page.remainingHeading, 132, 550, 450, 27, Letterpress.ScaleChoice, Red, true);
                ui.Type(page.remaining, 136, 575, 540, 58, 15, Cream);
                ui.Type(page.footer, 132, 638, 520, 28, 15, Muted);
                ui.Choice(T("finale.turn-to-figures"), focus, 700, 584, 442, 42);
                ui.Choice(T("campaign.stay-in-the"), focus, 700, 630, 442, 42);
            }
            else
            {
                ui.Slab(108, 96, 1038, 70, Red, 12, 5);
                ui.Slab(116, 90, 1038, 70, Base, 12, 5);
                ui.Headline(page.figuresHeading, 148, 94, 760, 62, 40, Cream, 1, false, .5f, Red);
                ui.Type(page.figuresNote, 136, 168, 980, 38, 18, Gold);
                var figures = page.figures;
                for (int i = 0; i < figures.Length && i < 15; i++)
                {
                    int col = i / 5, row = i % 5;
                    float x = 138 + col * 350f, y = 216 + row * 64f;
                    ui.Type(figures[i].label, x, y, 300, 25, 15, Muted);
                    ui.Type(figures[i].value, x, y + 23, 310, 36, Letterpress.ScaleBody, Cream, true);
                }
                ui.Choice(T("campaign.read-the-colophon"), focus, 138, 556, 430, 42);
                ui.Choice(T("finale.back-to-file"), focus, 580, 556, 430, 42);
                ui.Choice(T("campaign.stay-in-the"), focus, 138, 608, 872, 42);
            }
        }

        void DrawAscensionScene()
        {
            ui.Poly(Red, -1200, -560, 2480, -560, 2480, 113, -1200, 13);
            ui.Poly("050608", -1200, -560, 2480, -560, 2480, 104, -1200, 8);
            ui.Poly(Red, -1200, 686, 2480, 606, 2480, 1300, -1200, 1300);
            ui.Poly("050608", -1200, 694, 2480, 614, 2480, 1300, -1200, 1300);
            ui.Type(T("curtain.next-skip-scene", UseKey, CancelKey), 880, 16, 374, 32, Letterpress.ScaleCaption, Muted, false, true);
            if (ascensionPrompt.Length > 0)
            {
                ui.Slip(398, 522, 486, 54);
                ui.Slab(390, 515, 62, 60, Cream, 7, 2);
                ui.Headline(UseKey, 396, 527, 50, 36, 30, Red, 0, true);
                ui.Type(ascensionPrompt, 472, 522, 392, 54, 21, Cream, true);
            }
        }

        void PoseAscension(float t, float signProgress, bool signed, bool calm)
        {
            if (!stage) return;
            stage.Pose(t, signProgress, signed, calm);
            string speaker = speech.Caption != null ? speech.Caption.speaker : "";
            stage.SetTalk(speaker, speech.Caption != null ? speech.Mouth : 0f);
            stage.SetMoods(speaker, t);
            int shot = Stage.ShotAt(t);
            audioBus.street = shot == 1 || shot == 7;
            audioBus.lift = false;
            audioBus.heat = state.Tension;
        }

        IEnumerator PlayAscension()
        {
            EnsureFinales();
            FileCitations();
            var places = Finale.Stage(book, state, finalesBook);
            mode = Mode.Scene; playing = true; ascending = true; nextBeat = false; leaveScene = false;
            staging = "final"; stagings++; Time.timeScale = 1; audioBus.paused = false;
            speech.Skip();
            stage = new GameObject("Ascension stage").AddComponent<Stage>();
            stage.Build(quarter, cast, words, places, eye, prefs.calm);
            audioBus.street = false; audioBus.lift = false; audioBus.heat = state.Tension;
            float savedScore = prefs.score;
            float muteAt = 42f - Mathf.Clamp(savedScore / .8f + .15f, .15f, 1.5f);
            bool muted = false;
            bool live = !testing || keyTest || film;
            float began = Time.realtimeSinceStartup;
            try
            {
                if (!live)
                {
                    yield return AscensionEvidence();
                }
                else
                {
                    float t = 0f, prev = 0f;
                    audioBus.Rig();
                    bool signed = false, signSound = false;
                    float signAt = -1f;
                    ascensionPrompt = "";
                    lastCaption = "";
                    stage.Pose(0f, 0f, false, prefs.calm);
                    stage.SetMoods("", 0f);
                    ui.Veil = 0f; Draw();
                    while (t < Stage.Total && !leaveScene)
                    {
                        float dt = Mathf.Min(.1f, Time.unscaledDeltaTime);
                        float next = t + dt;
                        bool jumped = false;
                        if (nextBeat)
                        {
                            nextBeat = false;
                            if (!signed && t >= 17.0f && t < 19.4f)
                            {
                                signed = true; signAt = t;
                            }
                            else
                            {
                                int shot = Stage.ShotAt(t);
                                speech.Skip(); audioBus.Cut();
                                if (shot >= 7) { t = Stage.Total; break; }
                                next = Stage.Opens[shot];
                                jumped = true;
                            }
                        }
                        if (!signed && t >= 19.4f) { signed = true; signAt = 19.4f; }
                        if (jumped) prev = next;
                        t = next;
                        if (!muted && t >= muteAt) { hush = 0f; muted = true; }
                        if (!jumped)
                        {
                            foreach (var line in AscensionLines)
                            {
                                if (prev < line.start && t >= line.start) speech.Cue(line.id, line.end - line.start);
                                if (prev < line.end && t >= line.end && speech.Caption != null && speech.Caption.id == line.id) speech.Skip();
                            }
                            audioBus.Follow(prev, t);
                        }
                        // Skipping past the ledger signs it without a sound.
                        if (signed && !signSound && t >= signAt)
                        {
                            if (t < signAt + .5f) { audioBus.Key(); audioBus.Sign(); }
                            signSound = true;
                        }
                        float progress = signed ? Mathf.Clamp01((t - signAt) / .8f) : 0f;
                        string wantPrompt = !signed && t >= 17.0f && t < 19.4f ? T("finale.sign-the-ledger") : "";
                        if (wantPrompt != ascensionPrompt) { ascensionPrompt = wantPrompt; Draw(); }
                        string capId = speech.Caption != null ? speech.Caption.id : "";
                        PoseAscension(t, progress, signed, prefs.calm);
                        if (capId != lastCaption) { lastCaption = capId; Draw(); }
                        prev = t;
                        yield return null;
                    }
                }
            }
            finally
            {
                speech.Skip(); audioBus.Clear();
                hush = 1f;
                audioBus.street = true;
                if (testing && stage && stage.FramesObserved > 0)
                    Debug.Log($"DOO ASCENSION STAGE {stage.FramesObserved} frames, worst {stage.WorstFrameMs:F2} ms, {stage.SlowFrames} over 16.7 ms, allocated {stage.MemoryBefore / 1048576f:F1} to {stage.PeakAllocated / 1048576f:F1} MiB (+{(stage.PeakAllocated - stage.MemoryBefore) / 1048576f:F2})");
                if (stage) { stage.Dispose(); stage = null; }
                ascending = false; ascensionPrompt = ""; playing = false; staging = ""; beat = null;
                if (state != null && state.Outcome != Ending.Pending) openFinaleAfterScene = true;
                ui.Veil = 1f;
                if (eye)
                {
                    eye.transform.localPosition = Vector3.up * 1.63f;
                    eye.fieldOfView = prefs.fov;
                    Look();
                }
            }
            Log("scene", "final", state.Day, (int)((Time.realtimeSinceStartup - began) * 1000), OnOff(leaveScene));
        }

        string lastCaption = "";

        IEnumerator AscensionEvidence()
        {
            float[] stills = { 4.2f, 12.8f, 21.36f, 29.0f, 38.8f, 47.72f, 61.0f };
            string shown = "";
            for (int i = 0; i < stills.Length; i++)
            {
                float t = stills[i];
                bool signed = t >= 19.4f;
                SetEvidenceSpeech(t, ref shown);
                PoseAscension(t, signed ? 1f : 0f, signed, prefs.calm);
                ascensionPrompt = "";
                ui.Veil = 0f;
                Draw();
                yield return Shot("20-final-Ascension-" + (i + 1));
                if (stage) stage.SkipNextFrame();
                yield return null;
            }
            speech.Skip(); shown = "";
            for (int f = 0; f < 31; f++)
            {
                float t = Mathf.Min(61.5f, 1f + f * 2f);
                bool signed = t >= 19.4f;
                SetEvidenceSpeech(t, ref shown);
                PoseAscension(t, signed ? 1f : 0f, signed, prefs.calm);
                ascensionPrompt = !signed && t >= 17.0f && t < 19.4f ? T("finale.sign-the-ledger") : "";
                ui.Veil = 0f;
                Draw();
                yield return Shot("21-ascension-film-" + (f + 1).ToString("00"));
                if (stage) stage.SkipNextFrame();
            }
            speech.Skip(); ascensionPrompt = ""; ui.Veil = 1f;
        }

        void SetEvidenceSpeech(float t, ref string shown)
        {
            string want = AscensionLineAt(t);
            if (want == shown) return;
            if (want.Length == 0) speech.Skip(); else speech.Cue(want);
            shown = want;
        }

        // Review-only live pass: keyboard signature, captions, the hand-off beat, reduced motion,
        // controller advance/leave and the return to the shared personnel file.
        IEnumerator AscensionLiveCheck()
        {
            const string rise="1010102120101000010002111001201020110100000000200001110101021111100111200020";
            if(!testing||area!=1||quarter==null){Debug.Log("DOO ASCENSION LIVE skipped outside Review");yield break;}
            var keyboard=InputSystem.AddDevice<Keyboard>();
            var controller=InputSystem.AddDevice<Gamepad>();
            bool oldKey=keyTest,oldCalm=prefs.calm;
            state=Office.Replay(book,391,rise);
            Require(state.Day==10&&state.Signed&&state.Outcome==Ending.Ascension,"Live Ascension replay");
            quarter.bare=false;quarter.Apply(state,prefs.calm,book,words);
            busy=true;keyTest=true;
            IEnumerator PressKey(Key key)
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
                yield return null;yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
            }
            IEnumerator PressPad(GamepadButton button)
            {
                InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(button));
                yield return null;yield return null;
                InputSystem.QueueStateEvent(controller,new GamepadState());
                yield return null;
            }
            IEnumerator Until(System.Func<bool> ready,float seconds)
            {
                float began=Time.realtimeSinceStartup;
                while(!ready()&&Time.realtimeSinceStartup-began<seconds)yield return null;
            }
            // 1. Normal motion, keyboard Use, caption, manual signature and a full skip to the end.
            prefs.calm=false;openFinaleAfterScene=false;
            StartCoroutine(PlayAscension());
            yield return Until(()=>playing&&stage!=null,2f);
            Require(playing&&stage!=null,"Ascension live start");
            yield return Until(()=>speech.Caption!=null&&speech.Caption.id=="scene.Ascension.1",5f);
            Require(speech.Caption!=null&&speech.Caption.id=="scene.Ascension.1","Ascension caption");
            yield return PressKey(prefs.keys[UseIndex]);
            yield return Until(()=>stage!=null&&stage.CurrentShot==2,2f);
            Require(stage!=null&&stage.CurrentShot==2,"Keyboard advances to shot 2");
            yield return PressKey(prefs.keys[UseIndex]);
            yield return Until(()=>stage!=null&&stage.CurrentShot==3,2f);
            Require(stage!=null&&stage.CurrentShot==3,"Keyboard advances to shot 3");
            yield return Until(()=>ascensionPrompt.Length>0,3f);
            Require(ascensionPrompt.Length>0,"Use prompt appears in sign window");
            yield return PressKey(prefs.keys[UseIndex]);
            yield return Until(()=>stage!=null&&stage.SignVisible,2f);
            Require(stage!=null&&stage.SignVisible,"Keyboard signs the ledger");
            Require(ascensionPrompt.Length==0,"Prompt clears after signing");
            for(int shot=4;shot<=7;shot++)
            {
                yield return PressKey(prefs.keys[UseIndex]);
                yield return Until(()=>stage!=null&&stage.CurrentShot==shot,2f);
                Require(stage!=null&&stage.CurrentShot==shot,"Keyboard advances to shot "+shot);
            }
            yield return PressKey(prefs.keys[UseIndex]);
            yield return Until(()=>!playing,2f);
            Require(!playing,"Ascension live completes");
            Require(stage==null&&openFinaleAfterScene,"Ascension returns to personnel file");
            Require((eye.transform.localPosition-Vector3.up*1.63f).sqrMagnitude<.0001f,"Ascension eye returns to clerk");
            busy=false;Show(Mode.Walk);
            Require(mode==Mode.Review&&FinaleReview,"Live Ascension opens the personnel file");
            // 2. Reduced motion, controller Use, automatic signing and controller leave.
            prefs.calm=true;openFinaleAfterScene=false;busy=true;
            StartCoroutine(PlayAscension());
            yield return Until(()=>playing&&stage!=null,2f);
            Require(playing&&stage!=null,"Calm Ascension live start");
            yield return null;
            Vector3 held=eye.transform.position;
            yield return new WaitForSecondsRealtime(.3f);
            Require((eye.transform.position-held).sqrMagnitude<.0001f,"Reduced motion holds the camera");
            yield return PressPad(GamepadButton.South);
            yield return Until(()=>stage!=null&&stage.CurrentShot==2,2f);
            Require(stage!=null&&stage.CurrentShot==2,"Controller advances to shot 2");
            Require(pad,"Controller prompts active");
            yield return PressPad(GamepadButton.South);
            yield return Until(()=>stage!=null&&stage.CurrentShot==3,2f);
            Require(stage!=null&&stage.CurrentShot==3,"Controller advances to shot 3");
            yield return Until(()=>stage!=null&&stage.SignVisible,6f);
            Require(stage!=null&&stage.SignVisible,"Ledger signs automatically");
            yield return PressPad(GamepadButton.East);
            yield return Until(()=>!playing,2f);
            Require(!playing,"Controller leaves the ending scene");
            Require(stage==null&&openFinaleAfterScene,"Scene leaves to the personnel file");
            busy=false;openFinaleAfterScene=false;prefs.calm=oldCalm;keyTest=oldKey;
            InputSystem.RemoveDevice(controller);InputSystem.RemoveDevice(keyboard);
            state=new Shift(391);quarter.bare=true;quarter.Apply(state,prefs.calm,book,words);
            mode=Mode.Title;focus=0;ui.Veil=1;Draw();
            Debug.Log("DOO ASCENSION LIVE keyboard signature, captions, controller Use, auto-sign, reduced motion and leave passed");
        }
    }
}
