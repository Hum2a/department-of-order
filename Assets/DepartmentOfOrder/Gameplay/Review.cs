using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Veyr
{
    // Opt-in standalone acceptance run. No network or player ledger access.
    public sealed partial class Session
    {
#if UNITY_EDITOR
        // PlayMode uses the player's actual eyes and volume stack. Skip the title
        // and route, without opening a new ledger or capturing the desktop cursor.
        public IEnumerator VisitCounterForProof(bool upstairs)
        {
            testing=true;
            yield return Travel(upstairs?4:2);
            Position(new Vector3(-2.62f,.07f,-1.06f),0,upstairs?4:8);
            eye.fieldOfView=36;
            FindTarget();
        }
#endif
        string evidence;
        bool failed, keyTest, quickRoute;
        float smallest=99;
        void Unfolded()
        {
            foreach(var line in ui.Folded)Debug.Log("DOO FOLDED "+line.Replace("\n"," | "));
            Require(ui.Folded.Count==0,ui.Folded.Count+" lines folded and shrank for no reason");
        }
        void Require(bool condition,string reason)
        {
            if(condition)return;
            failed=true;
            Debug.LogError("DOO FAIL "+reason+" "+mode+" "+area+" "+walker.transform.position);
            Application.Quit(9);
            throw new InvalidOperationException(reason);
        }
        IEnumerator Shot(string name,int frames=0)
        {
            for(int i=0;i<16&&frames>=0;i++)yield return null;
            if(frames>0)
            {
                var times=new List<float>();
                double start=Time.realtimeSinceStartupAsDouble;
                for(int i=0;i<frames;i++) {yield return null;times.Add(Time.unscaledDeltaTime*1000);}
                double elapsed=Time.realtimeSinceStartupAsDouble-start;
                times.Sort();
                Debug.Log($"DOO PERF {name} {frames} frames {1000*elapsed/frames:F2} ms mean {times[(int)(.95f*frames)]:F2} ms p95 {times[times.Count-1]:F2} ms max {frames/elapsed:F1} fps allocated {Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB");
            }
            yield return new WaitForEndOfFrame();
            string lost=ui.Clipped(out float least);
            Require(lost==null,"Clipped text on "+name+": "+lost);
            smallest=Mathf.Min(smallest,least);
            // With -veyBlind nothing is photographed, to tell the game's own pauses from the camera's.
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyBlind")>=0)yield break;
            Texture2D img;
            if(proofSurface)
            {
                var previous=RenderTexture.active;
                RenderTexture.active=proofSurface;
                img=new Texture2D(proofSurface.width,proofSurface.height,TextureFormat.RGB24,false);
                img.ReadPixels(new Rect(0,0,img.width,img.height),0,0,false);
                img.Apply(false);
                RenderTexture.active=previous;
            }
            else img=ScreenCapture.CaptureScreenshotAsTexture();
            Require(img!=null,"Capture failed");
            var bytes=img.EncodeToPNG();

            File.WriteAllBytes(Path.Combine(evidence,name+".png"),bytes);Destroy(img);
            Debug.Log("DOO SHOT "+name+" bytes="+bytes.Length);
            Require(bytes.Length>60000,"Unexpectedly blank frame");
        }
        IEnumerator Route(float z,string id,float heading=0,float tilt=0)
        {
            float start=Time.realtimeSinceStartup;
            while(busy){Require(Time.realtimeSinceStartup-start<30,"Load timeout");yield return null;}
            Require(mode==Mode.Walk,"Expected walking");
            float delta=z-walker.transform.position.z;
            yaw=delta<0?180:0;pitch=0;Look();
            while(Mathf.Abs(delta)>.11f)
            {
                Require(Time.realtimeSinceStartup-start<20,"Walking blocked before "+id);
                // Extra campaign passes use multiple character-controller steps per frame.
                for(int step=0;step<(quickRoute?8:1)&&Mathf.Abs(delta)>.11f;step++)
                {
                    Walk(Vector2.up*Mathf.Min(1,Mathf.Abs(delta)*3),Vector2.zero,true);
                    delta=z-walker.transform.position.z;
                }
                yield return null;
            }
            yaw=heading;pitch=tilt;Look();FindTarget();
            Require(target!=null&&target.id==id,"Wanted "+id+", found "+target?.id);
            Debug.Log("DOO REACHED "+id);
        }
        void Press(int i=0){Require(i>=0&&i<ui.Count,"No choice "+i);Select(i);Choose();}
        IEnumerator WaitReady(){yield return null;while(busy)yield return null;}
        IEnumerator InputChecks()
        {
            // Only feed the local Unity Input System, never the desktop.
            var keyboard=InputSystem.AddDevice<Keyboard>();
            var controller=InputSystem.AddDevice<Gamepad>();
            keyTest=true;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.S));
            yield return null;yield return null;
            Require(focus==1,"Keyboard focus");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;
            InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(GamepadButton.DpadUp));
            yield return null;yield return null;
            Require(focus==0,"Controller focus");
            InputSystem.QueueStateEvent(controller,new GamepadState());
            yield return null;
            Press(2);Press(BindingsRow);Press(UseIndex);
            Require(mode==Mode.Bindings&&listening==UseIndex,"Start rebind");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
            yield return null;yield return null;
            Require(listening==UseIndex&&notice.Length>0,"Reject duplicate binding");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Require(listening<0&&prefs.keys[UseIndex]==Key.F,"Map Use to F");
            Require(JsonUtility.FromJson<Preferences>(File.ReadAllText(settings)).keys[UseIndex]==Key.F,"Persist Use key");
            yield return Shot("00-keyboard");
            Back();Back();
            Require(mode==Mode.Title,"Leave key settings");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            float called=Time.realtimeSinceStartup;
            while(!playing&&Time.realtimeSinceStartup-called<20)yield return null;
            Require(playing&&beatIndex==0,"Opening scene");
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Require(playing&&beatIndex==1,"Use advances one beat");
            InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(GamepadButton.East));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(controller,new GamepadState());
            yield return WaitReady();
            Require(mode==Mode.Walk&&!playing,"Keyboard start and skipped scene");
            Require((eye.transform.localPosition-Vector3.up*1.63f).sqrMagnitude<.0001f,"Eye returned to clerk");
            float initial=walker.transform.position.z;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
            float elapsed=0;
            while(elapsed<.35f){elapsed+=Time.deltaTime;yield return null;}
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;
            Require(walker.transform.position.z>initial+.45f,"Actual walk input");
            InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(GamepadButton.North));
            yield return null;yield return null;
            Require(mode==Mode.Journal,"Gamepad journal");
            InputSystem.QueueStateEvent(controller,new GamepadState());
            yield return null;
            Press(3);Require(mode==Mode.Dossier,"Read confidential brief");
            yield return Shot("01-briefing");Back();
            InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(GamepadButton.East));
            yield return null;yield return null;
            Require(mode==Mode.Walk,"Gamepad dismiss");
            RestoreLayout(false);keyTest=false;
            InputSystem.RemoveDevice(controller);InputSystem.RemoveDevice(keyboard);
            Debug.Log("DOO INPUT key remap and persistence, duplicate rejection, gamepad journal, briefing and forward walk passed");
        }
        // Photograph the improvement from the pavement it was put on.
        IEnumerator Works(int day)
        {
            var parts=quarter.works[day-1].GetComponentsInChildren<MeshRenderer>();
            var box=parts[0].bounds;foreach(var part in parts)box.Encapsulate(part.bounds);
            Vector3 at=eye.transform.position;var turn=eye.transform.rotation;float lens=eye.fieldOfView;
            bool high=box.center.y>3;
            eye.transform.position=high?new Vector3(-1.5f,1.7f,box.center.z-3):new Vector3(box.center.x*.35f,1.63f,box.min.z-(day==5?.6f:3));
            eye.transform.rotation=Quaternion.LookRotation(box.center-eye.transform.position);eye.fieldOfView=62;
            yield return Shot("17-improvement-"+day.ToString("00"));
            eye.transform.SetPositionAndRotation(at,turn);eye.fieldOfView=lens;
        }
        IEnumerator CampaignRun(string tape,Ending outcome,bool complete,bool carryOn=false)
        {
            quickRoute=true;
            if(carryOn)Press(1);
            else {Press(3);Press();if(mode==Mode.Confirm)Press(1);}
            yield return WaitReady();
            if(carryOn)Require(state.Day>1&&state.Tape==tape.Substring(0,state.Position),"Campaign carried on from title");
            else Require(state.Position==0&&state.Day==1,"New campaign from title");
            while(true)
            {
                int day=state.Day;
                Require(area==Today.area && state.Local==0,"Wake in correct district");
                Require(!quarter.pageant.activeSelf,"Morning flags block the view");
                if(complete)yield return SheetCheck();
                for(int i=0;i<quarter.works.Length;i++)Require(!quarter.works[i]||quarter.works[i].activeSelf==i<day,"Improvement "+(i+1)+" on day "+day);
                Require(quarter.works[day-1],"Nothing built on day "+day);
                if(complete)yield return Works(day);
                if(complete&&(day==2||day==3)) yield return Shot("10-"+DistrictName,150);
                if(complete)
                {
                    // Check the contact, walking lanes and an off-axis street view.
                    var origin=walker.transform.position;
                    Position(new Vector3(-1.07f,.07f,-5.96f),-60,0);FindTarget();
                    Require(target!=null&&target.id=="source","Ward contact");
                    yield return Shot("10-contact-"+day);
                    Use();Require(mode==Mode.Note&&title==Today.visitor&&body==Today.opening,"Resident note");Back();
                    Position(origin,0,-9);
                }
                yield return Route(6.1f,"door");Use();yield return WaitReady();
                if(complete)yield return SheetCheck();
                yield return Route(-1.62f,"check",-64);Use();
                if(complete&&day==2)yield return Shot("11-calendar");
                Press(tape[state.Position]-'0');
                bool express=day>1&&!complete;
                Press(express?1:0);
                if(!express)
                {
                    yield return Route(5.4f,"up");Use();yield return WaitReady();
                    if(complete)yield return SheetCheck();
                    yield return Route(-.68f,"ride");Use();yield return WaitReady();
                }
                else yield return WaitReady();
                Require(area==4&&quarter.readout&&quarter.hour,"Office equipment");
                if(complete)yield return SheetCheck();
                Require(quarter.tiers.Length==3&&quarter.tiers[state.Grade].activeSelf,"Grade decor");
                if(day==1){yield return Route(-1.5f,"vale",-66);Use();Press(tape[state.Position]-'0');Press();}
                yield return Route(2.1f,"desk",0,6);
                if(complete&&(day==3||day==7))yield return Shot("12-"+day+"-"+state.Rank);
                Use();
                while(!state.Signed)
                {
                    Require(mode==Mode.Card,"Card for "+state.Position);
                    if(complete&&day==4&&state.OfferAt(Current))yield return Shot("13-offer");
                    if(complete&&day==7&&state.Local==1)
                    {
                        float former=prefs.scale;
                        prefs.scale=1.2f;prefs.contrast=true;Apply();Draw();
                        yield return Shot("13-rank");
                        prefs.scale=former;prefs.contrast=false;Apply();Draw();
                    }
                    if(complete&&day==5&&state.Local==3)
                    {
                        returnTo=mode;page=state.Position-1;Show(Mode.Journal);
                        Press(0);yield return Shot("13-journal");Back();
                    }
                    Press(tape[state.Position]-'0');
                    Require(mode==Mode.Stamp,"Unexpected rejection at "+state.Position);
                    int inTray=0;
                    foreach(var sheet in quarter.folders)if(sheet.activeSelf)inTray++;
                    Require(inTray==state.Quota-state.Cases,"Folio count");
                    Press();yield return null;
                    if(mode==Mode.Rush)yield return RushRun(complete||day%2==0);
                }
                Require(mode==Mode.Review && state.Tape==tape.Substring(0,state.Position),"Appraisal");
                var read=Records.Load(book,file,out string issue);
                Require(read!=null && issue=="" && read.Day==day && read.Tape==state.Tape,"Restore day "+day);
                if(state.Empty&&day<10&&filmed.Add(state.Sulk>0?"tin-sulk":"tin-warning"))
                {
                    Require(state.Biscuits,"New terms");yield return Shot(state.Sulk>0?"27-tin-sulk":"27-tin-warning");
                    Debug.Log($"DOO TIN day {day} {state.Credits} Cr, cost {state.Sulk}");
                }
                Debug.Log($"DOO DAY {day} {state.Rank} {state.Cases} {DistrictName} {state.Street} {state.Credits} Cr");
                Press(express?1:0);
                if(!express)
                {
                    yield return Route(-5.5f,"back",180);Use();yield return WaitReady();
                    yield return Route(-.68f,"ride");Use();yield return WaitReady();
                    yield return Route(-5.5f,"back",180);Use();yield return WaitReady();
                }
                else yield return WaitReady();
                if(complete&&day==3)yield return Shot("13-dusk");
                Require(area==Today.area&&quarter.look==state.Street,"Return to street");
                Require(quarter.headline.text==book.Headline(state,state.Day),"Street headline");
                if(day==10)
                {
                    // The personnel file opens as soon as the last ending scene has finished.
                    Require(mode==Mode.Review&&FinaleReview,"Personnel file after ending");
                    Require(state.Outcome==outcome && state.Tape==tape && quarter.finals[(int)outcome].activeSelf,"Ending "+outcome);
                    File.Copy(file,Path.Combine(evidence,"Replay-"+outcome+".json"),true);
                    yield return Shot("15-personnel-1-"+outcome);
                    if(outcome==Ending.Ascension)
                    {
                        float keepScale=prefs.scale;
                        prefs.scale=1.2f;ui.size=prefs.scale;Draw();
                        yield return Shot("15-personnel-1-Ascension-120");
                        prefs.scale=keepScale;ui.size=prefs.scale;Draw();
                    }
                    Require(complete?state.Sheets==book.DayCount:state.Sheets==0,"Carbon count");
                    Press(0);yield return Shot("15-personnel-2-"+outcome);
                    Press(0);yield return WaitReady();Require(mode==Mode.Credits,"Credits");
                    if(complete)yield return Shot("16-credits");
                    Press();yield return WaitReady();Require(mode==Mode.Title,"Return to title");
                    Debug.Log("DOO ENDING "+outcome+" "+tape+" 10 shifts "+(carryOn?"carried on":complete?"normal":"staff pass"));
                    break;
                }
                if(complete)
                {
                    var origin=walker.transform.position;
                    Position(new Vector3(-1.07f,.07f,-5.96f),-60,0);FindTarget();
                    Require(target!=null&&target.id=="source","Evening contact");
                    Use();Require(mode==Mode.Note&&body==book.Encounter(state,day)&&body.EndsWith(Today.after),"Evening reaction");
                    if(day==4||day==9)yield return Shot("14-visitor-"+day);
                    Back();Position(origin,180,0);
                    Debug.Log("DOO VISITOR "+day+" "+Today.visitor+" "+Today.topic+" "+state.Flag(book,Today.topic));
                }
                yield return Route(-1.48f,"ticker",90);Use();
                Require(mode==Mode.Review,"Closing notice");
                Press();yield return WaitReady();
                Require(state.Day==day+1 && Records.Load(book,file,out _).Day==state.Day,"Next shift");
            }
        }

        // Opening an earlier ledger proves little if its last days cannot be worked. Cut the same choices at the
        // start of day 9, offer them from the older folder, and play on to the ending those old terms give.
        IEnumerator VeteranRun(int age,string old,Shift veteran)
        {
            bool tube=age<2,tin=age==0;
            string cited=tube?"02020202":"";
            Shift Under(string tape,string commend)=>Office.Replay(book,391,tape,false,commend,tin,tin,false);
            int cut=0;foreach(var card in book.cards)if(card.Day<9)cut++;
            var ninth=Office.Advance(book,Under(veteran.Tape.Substring(0,cut),cited),new StartShift(9)).State;
            string ledger=Records.Text(ninth,"9/opening");
            Require(ledger.Contains("\"version\":"+(tin?6:tube?4:3)+","),"Old terms kept in the ledger");
            Records.Write(old,ledger);
            string slot3=Path.Combine(Path.GetDirectoryName(file),"campaign-3.json");
            // The verification ledger only. The import above made it a moment ago.
            foreach(string stale in Directory.GetFiles(Path.GetDirectoryName(slot3),"campaign-3.json*"))File.Delete(stale);
            SelectSlot(3);
            Require(saved!=null&&saved.Day==9&&saved.Tape==ninth.Tape,"Earlier ledger offered on day 9");
            // These ledgers stop at the last case. The final report is still to sign, so give it its first answer.
            string whole=veteran.Tape.PadRight(book.cards.Length,'0');
            // This run jams the tube on day 9 and is commended on day 10.
            var expected=Under(whole,(tube?cited:"00000000")+"02").Outcome;
            yield return CampaignRun(whole,expected,false,true);
            // The title has already put a blank shift in memory. Read the finished ledger back from the disk.
            var closed=Records.Load(book,file,out string fault);
            Require(closed!=null&&fault==""&&closed.Tape==whole&&closed.Outcome==expected,"Finished ledger reads back");
            Require(closed.Biscuits==tin&&closed.Earlier&&!closed.Balanced,"Old terms kept to the end");
            Require(File.ReadAllText(old)==ledger,"Original unchanged at the end");
            Debug.Log("DOO VETERAN "+Path.GetFileName(earlier[age])+" day 9 to "+expected+", original unchanged");
        }

        // One opening, one lift ride and one doorway at the speed a player sees them.
        IEnumerator FilmRun()
        {
            film=true;Press();if(mode==Mode.Confirm)Press(1);
            float began=Time.realtimeSinceStartup;
            yield return WaitReady();
            float length=Time.realtimeSinceStartup-began;
            Require(length>15&&length<45&&mode==Mode.Walk,"Opening length "+length);
            while(ui.Veil>0)yield return null;
            film=false;
            Back();Press(3);yield return WaitReady();
        }

        // An empty folder, so no picture from an older build is mistaken for this one.
        void Album(string name)
        {
            evidence=Path.GetFullPath(name);Directory.CreateDirectory(evidence);
            foreach(var old in Directory.GetFiles(evidence,"*.png"))File.Delete(old);
        }
        IEnumerator ReviewRun()
        {
            Album("Evidence-"+Screen.height);
            Debug.Log($"DOO START {SystemInfo.processorType} {SystemInfo.systemMemorySize} MB {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} low={prefs.low}");
            yield return Shot("00-title");
            speech.Measuring=true;
            var pitches=new Dictionary<string,List<float>>();
            float quiet=0,loud=-99;
            foreach(var line in Switchboard.Load().lines)
            {
                int before=speech.Rendered;
                speech.Cue(line.id);Draw();
                float start=Time.realtimeSinceStartup;
                while(speech.Rendered==before&&Time.realtimeSinceStartup-start<8)yield return null;
                Require(speech.Rendered>before,"Voice timeout");
                Require(speech.Caption!=null&&speech.Caption.text==line.text&&speech.Caption.speaker==line.speaker,"Missing subtitle");
                quiet=Mathf.Min(quiet,speech.LastLevel);loud=Mathf.Max(loud,speech.LastLevel);
                if(!pitches.TryGetValue(line.speaker,out var heard))
                {
                    pitches.Add(line.speaker,heard=new List<float>());
                    // Let the first sentence play into the tube, then photograph it mid-word.
                    float widest=0,since=Time.realtimeSinceStartup;
                    while(Time.realtimeSinceStartup-since<1.2f){widest=Mathf.Max(widest,speech.Mouth);yield return null;}
                    Require(widest>.15f,"Still mouth "+line.speaker);
                    since=Time.realtimeSinceStartup;
                    while(speech.Mouth<.35f&&Time.realtimeSinceStartup-since<.8f)yield return null;
                    yield return Shot("00-call-"+line.speaker,-1);
                }
                heard.Add(speech.LastPitch);
                speech.Skip();Require(speech.Caption==null,"Skip");
            }
            speech.Measuring=false;Draw();
            foreach(var pair in pitches){pair.Value.Sort();Debug.Log($"DOO VOICE {pair.Key} median {pair.Value[pair.Value.Count/2]:F0} Hz over {pair.Value.Count} lines");}
            Debug.Log($"DOO VOICES {speech.Rendered} renders of {speech.Processed} jobs, level {quiet:F1} to {loud:F1} dB");
            Require(loud-quiet<1.5f&&speech.Rendered==speech.Processed,"Uneven dialogue level");
            speech.Volume=0;speech.Cue("arrival");
            Require(speech.Caption!=null&&!speech.Active,"Mute leaves captions");
            speech.Skip();speech.Volume=prefs.dialogue;
            int scanned=0;
            foreach(var rend in FindObjectsByType<Renderer>())
            {
                if(!rend.enabled)continue;
                Require(rend.sharedMaterial && rend.sharedMaterial.name!="Default-Material","Unstyled material "+rend.name);
                scanned++;
            }
            Debug.Log("DOO MATERIALS "+scanned+" checked");
            int n=0;
            foreach(var tape in new[]{"0000000000000","0000000000020","0000000110221"})
            {
                if(n==0)yield return InputChecks();
                else {Press();if(mode==Mode.Confirm)Press(1);}
                yield return WaitReady();
                if(n==0)
                {
                    yield return Shot("01-street",180);
                    Back();Require(mode==Mode.Pause,"Pause");Press(1);Press(MotionRow);Press(MotionRow);yield return Shot("01-settings");Back();Back();
                    Require(mode==Mode.Walk && File.Exists(settings),"Resume");
                }
                yield return Route(6.1f,"door");Use();yield return WaitReady();
                if(n==0)yield return Shot("02-lobby",120);
                yield return Route(-1.62f,"check",-64);
                if(n==0)
                {
                    Vector3 before=walker.transform.position;
                    Position(new Vector3(-2.62f,.07f,-1.06f),0,8);
                    float lens=eye.fieldOfView;
                    eye.fieldOfView=36;yield return Shot("02-malk");eye.fieldOfView=lens;
                    Position(before,-64,0);FindTarget();
                }
                Use();if(n==0)yield return Shot("02-badge");Press();Press();
                yield return Route(5.4f,"up");Use();yield return WaitReady();
                if(n==0)yield return Shot("03-lift");
                yield return Route(-.68f,"ride");Use();yield return WaitReady();
                if(n==0)yield return Shot("04-office",120);
                yield return Route(-1.5f,"vale",-66);
                if(n==0)
                {
                    yield return Shot("05-vale");
                    Vector3 before=walker.transform.position;
                    Position(new Vector3(-2.62f,.07f,-1.06f),0,4);
                    float lens=eye.fieldOfView;
                    eye.fieldOfView=36;yield return Shot("05-portrait");eye.fieldOfView=lens;
                    Position(before,-66,0);FindTarget();
                }
                Use();Press();Press();
                yield return Route(2.1f,"desk",0,6);
                if(n==0)yield return Shot("06-crt");
                Use();
                for(int i=2;i<tape.Length;i++)
                {
                    if(n==0 && i==2)yield return Shot("07-terminal",90);
                    Require(mode==Mode.Card,"Card "+i);
                    Press(tape[i]-'0');Require(mode==Mode.Stamp,"Stamp "+i);
                    if(n==0 && i==2)yield return Shot("07-stamped");
                    if(n==0 && i==4)
                    {
                        Press(1);Back();Press(3);yield return WaitReady();
                        saved=Records.Load(book,file,out notice);
                        Require(saved!=null && saved.Tape==tape.Substring(0,5),"Checkpoint mismatch");
                        Press(1);yield return WaitReady();
                        yield return Route(2.1f,"desk",0,6);Use();
                        Debug.Log("DOO CONTINUE "+state.Tape);
                    }
                    else Press();
                    if(mode==Mode.Rush)yield return RushRun(n!=1);
                    yield return null;
                }
                Require(mode==Mode.Review && state.Signed && state.Tape==tape,"Review mismatch");
                yield return Shot("08-review-"+state.Street);Press();
                yield return Route(-5.5f,"back",180);Use();yield return WaitReady();
                yield return Route(-.68f,"ride");Use();yield return WaitReady();
                yield return Route(-5.5f,"back",180);Use();yield return WaitReady();
                Require(area==1 && quarter.look==state.Street,"District mismatch");
                yield return Shot("09-square-"+state.Street,90);
                Debug.Log($"DOO PASS {tape} {state.Street} {state.Clock} {state.Cases}");
                Back();Press(3);yield return WaitReady();n++;
            }
            // The filmed opening uses another slot so the recovery check keeps its own history.
            SelectSlot(2);yield return FilmRun();SelectSlot(1);Draw();
            Press(1);yield return WaitReady();
            Back();Press(3);yield return WaitReady();
            File.WriteAllText(file,"{damaged");
            var recovered=Records.Load(book,file,out string warning);
            Require(recovered!=null && recovered.Position==12 && !string.IsNullOrEmpty(warning),"Backup recovery");
            Debug.Log("DOO BACKUP RECOVERED "+recovered.Position);
            // Ledgers written by the real 0.7.0, 0.4.0, 0.3.1 and 0.3.0 players open in an empty slot and their
            // own files stay as they were. The oldest is tried alone, then each newer one beside it,
            // which has to win. The 0.3.1 one is damaged and has to come back from its own backup.
            string[] genuine=
            {
                "{\"version\":6,\"seed\":391,\"day\":10,\"found\":0,\"tape\":\"012110201122111000101001101101000111101200200020010010012000011101010110121\",\"rank\":\"Director\",\"last\":\"10/name10/1\",\"commend\":\"0202020202\"}",
                "{\"version\":4,\"seed\":391,\"day\":10,\"tape\":\"102101102101012011100201100020002101000111100021000011110000100110011011100\",\"rank\":\"Clerk\",\"last\":\"10/name10/0\",\"commend\":\"0202020202\"}",
                "{\"version\":3,\"seed\":391,\"day\":10,\"tape\":\"100010211120000011001100111100111012100000101100001010002111101110001001000\",\"rank\":\"Director\",\"last\":\"10/name10/0\"}",
                "{\"version\":3,\"seed\":391,\"day\":10,\"tape\":\"002011200011011010001001001021000000011100100101110010111001000110000100021\",\"rank\":\"Director\",\"last\":\"10/name10/1\"}"
            };
            int home=slot;
            for(int age=earlier.Length-1;age>=0;age--)
            {
                string old=Path.Combine(earlier[age],"campaign-3.json");
                string original=age==2?"{damaged":genuine[age];
                Records.Write(old,original);
                if(age==2)File.WriteAllText(old+".bak",genuine[age]);
                var veteran=Records.Load(book,old,out _);
                Require(veteran!=null&&veteran.Day==10&&genuine[age].Contains(veteran.Tape),"Genuine ledger "+earlier[age]);
                // The verification ledger only. The run made it a moment ago.
                foreach(string stale in Directory.GetFiles(Path.GetDirectoryName(file),"campaign-3.json*"))File.Delete(stale);
                SelectSlot(3);
                Require(saved!=null&&saved.Tape==veteran.Tape&&!File.Exists(file),"Earlier ledger offered");
                Press(1);yield return WaitReady();
                Require(File.Exists(file)&&state.Tape==veteran.Tape&&File.ReadAllText(old)==original&&(age!=2||File.ReadAllText(old+".bak")==genuine[age]),"Earlier ledger copied, not moved");
                Back();Press(3);yield return WaitReady();SelectSlot(home);Draw();
                yield return VeteranRun(age,old,veteran);SelectSlot(home);Draw();
                Debug.Log("DOO IMPORT "+Path.GetFileName(earlier[age])+" "+(age==2?"backup":"ledger")+" copied, original unchanged");
            }
            const string rise="1010102120101000010002111001201020110100000000200001110101021111100111200020";
            const string fall="1021011021010120111002011000200021010001111000210000111100001001100110111000";
            if(Screen.height<900)yield return CampaignRun(fall,Ending.Collapse,true);
            else yield return CampaignRun(rise,Ending.Ascension,true);
            yield return CampaignRun("1000102111200000110011001111001110121000001011000010100021111011100010010000",Ending.Betrayal,false);
            yield return CampaignRun("0121102011221110001010011011010001111012002000200100100120000111010101101210",Ending.Consolidation,false);
            if(Screen.height<900)yield return CampaignRun(rise,Ending.Ascension,false);
            else yield return CampaignRun(fall,Ending.Collapse,false);
            yield return LiveChecks();
            Debug.Log($"DOO TEXT nothing clipped, smallest {smallest:F1} page pixels");
            Unfolded();
            Debug.Log("DOO FINISH");
            Application.Quit(failed?9:0);
        }
        IEnumerator LiveChecks()
        {
            yield return AscensionLiveCheck();
            yield return ShotsLiveCheck(Ending.Consolidation,"0121102011221110001010011011010001111012002000200100100120000111010101101210",false);
            yield return ShotsLiveCheck(Ending.Betrayal,"1000102111200000110011001111001110121000001011000010100021111011100010010000",false);
            yield return ShotsLiveCheck(Ending.Collapse,"1021011021010120111002011000200021010001111000210000111100001001100110111000",true);
        }
    }
}
