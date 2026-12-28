using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session : MonoBehaviour
    {
        [Serializable] sealed class Preferences
        {
            public float dialogue=.8f;
            public float sense=.12f,fov=68,scale=1,fx=.7f,room=.6f,score=.45f;
            public bool low,calm,contrast,swap,toggle,invert,hideHints,leftHand,hideHands;
            public int use;
            public int endings,carbons;    // What this player has seen, across every campaign.
            public int tube;    // 0 standard, 1 relaxed, 2 off.
            public int display,limit,screenWidth,screenHeight;    // See DisplayPlan. Nought is the screen's own.
            public Key[] keys;
        }
        // Assigned by the generator. The picture telephone reuses the same tailored cast.
        public GameObject[] cast=Array.Empty<GameObject>();
        public Mesh block;
        public Material wall,trim;
        Booth booth;
        enum Mode {Title,Walk,Card,Stamp,Review,Note,Journal,Pause,Options,Confirm,Credits,Bindings,Dossier,Scene,Rush,Carbon,Form,Honours,Screen}
        Mode mode,returnTo,optionsFrom,pauseFrom;
        int area, focus, returnFocus, page, priorFocus, destination;
        bool busy=true, fast, testing, pad;
        string revision="LOCAL", file, settings, notice="", title, body, reply, lastForecast, lastEvent;
        float settle,yaw,pitch,stepDistance,stampTime;
        Camera eye;
        CharacterController walker;
        Quarter quarter;
        Target target;
        Letterpress ui;
        Foley audioBus;
        Switchboard speech;
        RenderTexture proofSurface;
        Preferences prefs=new Preferences();
        Book book;
        Shift state, saved;
        InputAction move, aim, act, menu, log, run;
        int slot=1;
        bool Outside=>area==1||area>=5;
        Chapter Today=>book.At(state.Day);
        Phrasebook words;
        string T(string id)=>words.Get(id);
        string T(string id,params object[] values)=>words.Get(id,values);
        string DistrictName=>Today.area==5?T("session.lantern-ward"):Today.area==6?T("session.iron-ring"):T("session.archive-quarter");
        bool FirstBrief=>state.Day==1?state.Position<=2:state.Local==1;
        Card Current=>state.Signed ? null : book.cards[state.Position];
        string UseKey=>pad?"A":KeyLabel(UseIndex);
        string CancelKey=>pad?"B":T("session.esc");
        public bool Ready=>!busy && quarter;
        public int Location=>area;

        IEnumerator Start()
        {
            string[] args=Environment.GetCommandLineArgs();
            var clock=System.Diagnostics.Stopwatch.StartNew();float engine=Time.realtimeSinceStartup;string opening="";long before=0;
            void Step(string what){opening+=$", {what} {clock.ElapsedMilliseconds-before}";before=clock.ElapsedMilliseconds;}
            // Writing out where each ordinary line came from costs more than the line.
            Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
            string manifest=Path.Combine(Application.dataPath,"..","source.txt");
            if(!Application.isEditor && File.Exists(manifest)) {
                string hash=File.ReadAllText(manifest).Trim();if(hash.Length==40)revision=hash.Substring(0,8);
            }
            testing=Array.IndexOf(args,"-veyReview")>=0;smooth=testing&&Array.IndexOf(args,"-veySmooth")>=0;
            string path=testing ? Path.Combine(Application.persistentDataPath,"Verification","PublicHours",Guid.NewGuid().ToString("N"))
                : Path.Combine(Application.persistentDataPath,"PublicHours");
            string shelf=testing?path:Application.persistentDataPath;
            // Newest first. Each player that cannot read the next one's ledger keeps a folder to itself.
            earlier=new[]{Path.Combine(shelf,"CarbonCopy"),Path.Combine(shelf,"Overtime"),Path.Combine(shelf,"Briefing"),Path.Combine(shelf,"Switchboard")};
            settings=Path.Combine(path,"campaign-preferences.json");
            if(testing) Application.runInBackground=true;
            book=Records.Open();words=Records.OpenPhrases();tubes=Records.OpenTubes(book);speeches=Records.OpenSpeeches(book);complaints=Records.OpenGrievances(book);carbons=Records.OpenCarbons(book);form=Records.OpenCredits();aftermath=Records.OpenAftermath(book);remarks=Records.OpenOverheard(book,aftermath);
            Step("words");
            SelectSlot(1);
            state=new Shift(391);
            // Older preferences are read once and only ever written to the new folder.
            LoadPreferences();
            if(testing) prefs=new Preferences{low=Screen.height<900,calm=false};
            Tidy();SetupInput();
            walker=new GameObject("Clerk",typeof(CharacterController)).GetComponent<CharacterController>();
            walker.height=1.83f;walker.radius=.31f;walker.center=new Vector3(0,.92f,0);
            walker.stepOffset=.28f;walker.minMoveDistance=0;
            eye=new GameObject("Eye",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            eye.tag="MainCamera";eye.transform.SetParent(walker.transform,false);eye.transform.localPosition=Vector3.up*1.63f;
            eye.nearClipPlane=.055f;eye.farClipPlane=108;eye.clearFlags=CameraClearFlags.SolidColor;
            var data=eye.GetUniversalAdditionalCameraData();
            data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            var vol=gameObject.AddComponent<Volume>();vol.isGlobal=true;vol.priority=9;
            var bloom=vol.profile.Add<Bloom>();bloom.intensity.Override(.17f);bloom.threshold.Override(.87f);
            var vignette=vol.profile.Add<Vignette>();vignette.intensity.Override(.19f);
            var grade=vol.profile.Add<ColorAdjustments>();grade.contrast.Override(7f);grade.saturation.Override(-6f);
            Step("settings and eye");
            audioBus=walker.gameObject.AddComponent<Foley>();
            Step("sounds");
            ui=new GameObject("Ministry press",typeof(RectTransform)).AddComponent<Letterpress>();ui.Init();ui.audit=testing&&!smooth;
            hands=PlayerHands.Create(ui.GetComponent<Canvas>());
            Step("press and hands");
            speech=gameObject.AddComponent<Switchboard>();
            LoadMoods();
            booth=new GameObject("Picture telephone").AddComponent<Booth>();
            booth.Init(cast,block,wall,trim);
            eye.cullingMask&=~(1<<Booth.Layer);
            Step("voices and booth");
            if(testing)
            {
                AudioListener.volume=0;
                if(Application.isBatchMode)
                {
                    proofSurface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
                    proofSurface.Create();eye.targetTexture=proofSurface;eye.enabled=false;
                    var canvas=ui.GetComponent<Canvas>();
                    canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=eye;canvas.planeDistance=.16f;
                    Debug.Log($"DOO Offscreen camera {proofSurface.width} x {proofSurface.height}");
                }
            }
            Apply();
            // Unpack the drawings now. The first case used to stop the game for a moment while it read them all.
            pictures=Pictures.Load();letterheads=Letterheads.Load();LoadHonourArt();
            Step("drawings");
            yield return Travel(1,false,true);
            Step("first street");
            if(testing)Debug.Log($"DOO OPENING engine {engine*1000:F0} ms{opening}");
            if(testing) StartCoroutine(smooth?SmoothRun():Array.IndexOf(args,"-veyHands")>=0?HandsRun():Array.IndexOf(args,"-veySoak")>=0?SoakRun():Array.IndexOf(args,"-veyCity")>=0?CityRun():Array.IndexOf(args,"-veyProbe")>=0?ProbeRun():Array.IndexOf(args,"-veyReel")>=0?ReelRun():ReviewRun());
        }

        // A settings file can be readable and still hold nonsense.
        void Tidy()
        {
            var usual=new Preferences();
            float Keep(float v,float low,float high,float normal)=>float.IsNaN(v)?normal:Mathf.Clamp(v,low,high);
            prefs.fov=Keep(prefs.fov,55,90,usual.fov);prefs.scale=Keep(prefs.scale,.9f,1.22f,usual.scale);
            prefs.sense=Keep(prefs.sense,.04f,.32f,usual.sense);
            prefs.fx=Keep(prefs.fx,0,1,usual.fx);prefs.room=Keep(prefs.room,0,1,usual.room);
            prefs.score=Keep(prefs.score,0,1,usual.score);prefs.dialogue=Keep(prefs.dialogue,0,1,usual.dialogue);
            if(prefs.swap){prefs.use=1;prefs.swap=false;}
            prefs.use=Mathf.Clamp(prefs.use,0,2);prefs.tube=Mathf.Clamp(prefs.tube,0,2);
            ValidateBindings();
        }

        bool ReadPreferences(string path)
        {
            if(!File.Exists(path))return false;
            try
            {
                string json=File.ReadAllText(path).Trim();
                if(json.Length<2||json[0]!='{'||json[json.Length-1]!='}')return false;
                var loaded=new Preferences();
                JsonUtility.FromJsonOverwrite(json,loaded);
                prefs=loaded;
                return true;
            }
            catch(Exception){return false;}
        }

        string KeepDamagedPreferences(string path)
        {
            string keep=path+".damaged";
            for(int n=1;File.Exists(keep);n++)keep=path+".damaged."+n;
            try{File.Move(path,keep);return keep;}catch(Exception){return null;}
        }

        void LoadPreferences()
        {
            bool hadPrimary=File.Exists(settings);
            if(hadPrimary)
            {
                if(ReadPreferences(settings))return;
                string kept=KeepDamagedPreferences(settings);
                if(ReadPreferences(settings+".bak"))
                {
                    if(kept!=null)try{File.Copy(settings+".bak",settings,true);}catch(Exception){}
                    notice=T("session.preferences-recovered");
                    return;
                }
            }
            else if(ReadPreferences(settings+".bak"))
            {
                try{File.Copy(settings+".bak",settings,true);}catch(Exception){}
                notice=T("session.preferences-recovered");
                return;
            }
            foreach(string folder in earlier)
            {
                string old=Path.Combine(folder,"campaign-preferences.json");
                if(ReadPreferences(old)||ReadPreferences(old+".bak"))return;
            }
            prefs=new Preferences();
            if(hadPrimary)notice=T("session.unreadable-preferences-defaults");
        }

        // Corner shading is the dearest thing on a built-in graphics chip. Low goes without.
        static void Shade(UniversalRenderPipelineAsset pipe,bool on)
        {
            foreach(var data in pipe.rendererDataList)foreach(var part in data.rendererFeatures)if(part is ScreenSpaceAmbientOcclusion)part.SetActive(on);
        }
        // Low draws the world with about as many dots as a 1520 x 855 picture, however big the screen. Words stay sharp.
        static float Fewer(bool low)=>low?Mathf.Clamp(Mathf.Sqrt(1300000f/Mathf.Max(1,Screen.width*Screen.height)),.45f,.78f):1;
        void Apply()
        {
            ApplyScreen();
            var pipe=(UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
            if(!Application.isEditor && pipe) {pipe.renderScale=Fewer(prefs.low);pipe.shadowDistance=prefs.low?18:44;pipe.shadowCascadeCount=prefs.low?1:4;Shade(pipe,!prefs.low);}
            eye.fieldOfView=prefs.fov;eye.GetUniversalAdditionalCameraData().renderPostProcessing=!prefs.low;
            speech.Volume=prefs.dialogue;
            audioBus.music=prefs.score;audioBus.effects=prefs.fx;audioBus.ambience=prefs.room;
            ui.size=prefs.scale;ui.contrast=prefs.contrast;
            if(quarter){quarter.Apply(state,prefs.calm,book,words);Remember();Populate(false);}
        }
        void SetupInput()
        {
            move=new InputAction("Walk",InputActionType.Value);
            move.AddCompositeBinding("2DVector").With("Up",KeyboardPath(0))
                .With("Down",KeyboardPath(1)).With("Left",KeyboardPath(2)).With("Right",KeyboardPath(3));
            move.AddBinding("<Gamepad>/leftStick");
            aim=new InputAction("Look",InputActionType.Value,"<Gamepad>/rightStick");
            aim.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow").With("Down","<Keyboard>/downArrow")
                .With("Left","<Keyboard>/leftArrow").With("Right","<Keyboard>/rightArrow");
            InputAction Button(string name,string keyboard,string gamepad)
            {
                var a=new InputAction(name,InputActionType.Button,keyboard);
                a.AddBinding("<Gamepad>/"+gamepad);a.Enable();return a;
            }
            act=Button("Use",KeyboardPath(UseIndex),"buttonSouth");
            menu=Button("Back","<Keyboard>/escape","buttonEast");
            log=Button("Ledger",KeyboardPath(LogIndex),"buttonNorth");
            run=Button("Sprint",KeyboardPath(RunIndex),"leftStickPress");
            move.Enable();aim.Enable();
        }
        void DisposeInput()
        {
            foreach(var a in new[]{move,aim,act,menu,log,run})a?.Dispose();
        }
        void OnDestroy(){FinishSave();CloseDiary("quit");DisposeInput();Time.timeScale=1;
            if(proofSurface){proofSurface.Release();Destroy(proofSurface);}
            if(!testing){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}

        IEnumerator Travel(int next,bool reverse=false,bool menuScene=false)
        {
            speech.Skip();
            bool lift=next==3||area==3;
            if(area>0 && next!=area)audioBus.Gate();
            busy=true;Time.timeScale=1;target=null;walker.enabled=false;fast=false;
            if(area>0)yield return Fade(1,.16f);
            ui.ResetPage();ui.Box(-1200,-500,3600,1800,Base);ui.Poly(Red,-1200,560,2480,130,2480,480,-1200,820);ui.Dots(860,-60,420,330,19,"c4291c90");ui.Slab(150,268,980,176,Base,22,14);
            ui.Headline(next==3?T("session.civic-lift")+(destination==4?"07":"G"):(next==1||next>=5)?DistrictName.ToUpperInvariant()+"     /     "+Today.title.ToUpperInvariant():T("session.ministry-continuity"),200,286,880,140,58,Cream,1,true,3,Red);
            ui.Veil=0;
            if(area!=next)
            {
                bool ready=coming!=null&&comingTo==next;
                if(!ready){yield return Leave(area);Fetch(next);}
                coming.allowSceneActivation=true;yield return coming;coming=null;
                var scene=SceneManager.GetSceneByBuildIndex(next);
                using(Frames.Mark("area.active"))SceneManager.SetActiveScene(scene);
                if(ready)yield return Leave(area);
                area=next;Log("place",area);quarter=null;
                foreach(var root in scene.GetRootGameObjects())if(!quarter)quarter=root.GetComponentInChildren<Quarter>();
                KeepClear();
            }
            // A little each frame, all of it behind the curtain.
            quarter.Stage();
            quarter.bare=menuScene;quarter.Apply(state,prefs.calm,book,words);Remember();Populate(true);
            yield return quarter.Settle();
            LeaveSheet();if(menuScene)ReleaseSetup();
            audioBus.chapter=state.Day;audioBus.ward=next;
            audioBus.street=Outside;audioBus.lift=area==3;audioBus.heat=state.Tension;
            if(area==3)
            {
                audioBus.Ding();
                quarter.Floor(destination==4?T("session.07-records"):T("session.g-lobby"));
            }
            entry=new Vector3(menuScene?-1.75f:0,.07f,menuScene?-13:Outside?reverse?5.47f:-12:area==3?-.68f:reverse?5.52f:-5.96f);
            float facing=menuScene? -5 : reverse?180:0,tilted=menuScene?-13:Outside&&!reverse?-9:0;
            Position(entry,facing,tilted);
            // A new street can take a moment to become solid. Nobody walks on it before then.
            int waited=0;
            while(!Grounded(entry)&&waited<240){waited++;yield return new WaitForFixedUpdate();Physics.SyncTransforms();}
            if(waited>0){lateGround++;Debug.Log($"DOO GROUND waited {waited} steps in {area}");Position(entry,facing,tilted);}
            settle=lift&&!prefs.calm?1:0;
            eye.fieldOfView=prefs.fov-3*settle;
            string act=queued??(reverse&&Outside&&state.Signed&&!menuScene?state.Outcome==Ending.Pending?"dusk":"final":null);
            // The evening and the ending play once. Walking back out is only walking.
            if(queued==null&&act!=null&&!staged.Add(act+state.Day))act=null;
            queued=null;
            if(act!=null)yield return Play(act);
            ui.Veil=1;
            // The first pictures of a new place are the slowest. Nobody needs to see them being made.
            if(!testing||lively)for(int i=0;i<3;i++)yield return null;
            busy=false;Show(menuScene?Mode.Title:Mode.Walk);
            StartCoroutine(Fade(0,.32f));
        }
        // The lift knows where it is going, so the next floor is read from the disk on the way.
        AsyncOperation coming;
        int comingTo;
        void Fetch(int next)
        {
            using var cost=Frames.Mark("area.load");
            coming=SceneManager.LoadSceneAsync(next,LoadSceneMode.Additive);coming.allowSceneActivation=false;comingTo=next;
        }
        IEnumerator Leave(int place)
        {
            if(place==0)yield break;
            ParkExtras();
            if(SceneManager.GetActiveScene().buildIndex==place)SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(0));
            AsyncOperation gone;using(Frames.Mark("area.unload"))gone=SceneManager.UnloadSceneAsync(place);
            yield return gone;
        }
        // What a stamp does to the world outside waits until the seal has landed.
        int filing;
        IEnumerator Consequence()
        {
            int mine=++filing;
            if(!testing||lively)for(float t=0;t<.8f&&!busy;t+=Time.unscaledDeltaTime)yield return null;
            // Walking off sets everything up again anyway, and a later stamp covers an earlier one.
            if(busy||mine!=filing||!quarter)yield break;
            bool spread=!testing||lively;
            if(spread)quarter.Stage();
            quarter.Apply(state,prefs.calm,book,words);Populate(false);
            if(spread)yield return quarter.Settle();
        }
        Vector3 entry;
        int lateGround;
        bool dropped;
        bool Grounded(Vector3 at)
        {
            walker.enabled=false;
            bool solid=Physics.Raycast(at+Vector3.up*.9f,Vector3.down,1.4f,~0,QueryTriggerInteraction.Ignore);
            walker.enabled=true;return solid;
        }
        void Position(Vector3 pos,float direction,float tilt)
        {
            walker.enabled=false;walker.transform.position=pos;
            yaw=direction;pitch=tilt;Look();walker.enabled=true;Physics.SyncTransforms();
        }
        void Look()
        {
            walker.transform.rotation=Quaternion.Euler(0,yaw,0);
            eye.transform.localRotation=Quaternion.Euler(pitch,0,0);
        }
        // Doors, shop fronts, posts and trims stand proud of the walls behind them. Nobody gets their eyes inside one.
        void KeepClear()
        {
            // They hold back bodies only. Layer 2 leaves sight lines alone, so a sheet pinned to the wall stays in view.
            var stops=new GameObject("Stops"){layer=2};stops.transform.SetParent(quarter.transform,false);
            void Stop(float x,float y,float z,float w,float h,float d)
            {var stop=stops.AddComponent<BoxCollider>();stop.center=new Vector3(x,y,z);stop.size=new Vector3(w,h,d);}
            float side=area==6?7.26f:Outside?9.28f:area==3?0:7.36f;
            foreach(int s in new[]{-1,1})
            {
                if(side>0)Stop(s*(side+.5f),2.4f,-4,1,4.8f,40);
                if(area==2)Stop(s*1.9f,1.6f,6.78f,.08f,3.14f,.1f);
                if(area==6)Stop(s*6.28f,2.4f,9.4f,2.9f,4.8f,3.11f);
            }
            if(Outside)Stop(0,2.4f,8.4f,5,4.8f,1);
            foreach(var part in quarter.GetComponentsInChildren<MeshRenderer>(true))
                if((part.name=="Shutter"||part.name=="Standard")&&!part.GetComponent<Collider>())part.gameObject.AddComponent<BoxCollider>();
        }
        void Walk(Vector2 input,Vector2 turn,bool sprint)
        {
            yaw+=turn.x;pitch=Mathf.Clamp(pitch-turn.y,-76,76);Look();
            var dir=walker.transform.TransformDirection(new Vector3(input.x,0,input.y));
            float speed=sprint?5.65f:3.44f;
            var start=walker.transform.position;
            walker.Move(Citizen.GoRound(start,(Vector3.ClampMagnitude(dir,1)*speed-Vector3.up*3.7f)*Mathf.Min(.05f,Time.deltaTime)));
            var aside=Vector3.ClampMagnitude(Citizen.Elbow(walker.transform.position),6*Mathf.Min(.05f,Time.deltaTime));
            if(aside!=Vector3.zero)walker.Move(Citizen.GoRound(walker.transform.position,aside));
            // Sliding along a wall can still end inside somebody. Step back to where there was room.
            var ended=walker.transform.position;
            if(Citizen.Crowds(start,ended))walker.Move(Vector3.ProjectOnPlane(start-ended,Vector3.up));
            if(walker.transform.position.y<-1)
            {
                // There is nothing down there. Start again from the door.
                Debug.Log($"DOO GROUND fell from {start}, floor under the door {Grounded(entry)}, walker {walker.enabled}, floors {FindObjectsByType<BoxCollider>(FindObjectsSortMode.None).Length}, scenes {SceneManager.sceneCount}");
                if(testing&&!dropped)Require(false,"Fell through the floor");
                Position(entry,yaw,0);return;
            }
            stepDistance+=Vector3.ProjectOnPlane(walker.transform.position-start,Vector3.up).magnitude;
            if(stepDistance>(sprint?1.67f:1.48f)){stepDistance=0;audioBus.Step();}
            FindTarget();
        }
        void FindTarget()
        {
            Target best=null;float score=-99;
            foreach(var t in quarter.points)
            {
                Vector3 v=t.transform.position-eye.transform.position;
                float d=v.magnitude, alignment=Vector3.Dot(eye.transform.forward,v.normalized);
                if(d>3.28f || alignment<(d<1.5f?.12f:.52f))continue;
                float priority=alignment-.14f*d;
                if(priority<=score)continue;
                score=priority;best=t;
            }
            if(target!=best) {target=best;Draw();}
        }

        // A batch player skips automatic presentation. Drive the same URP camera once
        // per frame and composite the actual UGUI canvas into its offscreen target.
        void LateUpdate()
        {
            // Lips follow the waveform in the scene and on the picture telephone alike.
            var line=speech&&!speech.Passing?speech.Caption:null;
            float level=line==null?0:speech.Mouth;
            if(quarter&&(!busy||playing))
            {
                StageMood(speech.Finished?null:line);
                quarter.Speak(line?.speaker,level);
            }
            if(booth){TelephoneMood(speech.Finished?null:line);booth.Speak(level,prefs.calm);}
            if(hands)hands.SetPageSettled(!ui.Moving&&HandRoom);
            if(!proofSurface)return;
            Canvas.ForceUpdateCanvases();
            eye.Render();
        }

        void Update()
        {
            Clocked();
            if(playing||riding)SceneInput();
            Music();RetrySave();
            if(!testing||keyTest)Mutter(Mathf.Min(.1f,Time.unscaledDeltaTime));
            if(playing)audioBus.music=prefs.score*hush*(speech.Active?.57f:1);
            if(busy)return;
            audioBus.music=prefs.score*hush*(speech.Active&&!speech.Passing?.57f:1);
            if(settle>0)
            {
                settle=prefs.calm||mode!=Mode.Walk?0:Mathf.Max(0,settle-Time.unscaledDeltaTime*3.7f);
                eye.fieldOfView=prefs.fov-3*settle*settle;
            }
            SaveClock();Recoil();ScreenTrialClock();
            if(smooth)return;
            // A test's controller comes and goes between checks. Nobody is holding it then.
            if(testing&&!keyTest){pad=false;return;}
            var k=Keyboard.current;var g=Gamepad.current;var mouse=Mouse.current;
            if(mode==Mode.Bindings&&listening>=0){rowHold.Wait();sideHold.Wait();Capture(k,g);return;}
            bool down(Key key)=>k!=null&&k[key].wasPressedThisFrame;
            Device(k,g,mouse);
            if(down(prefs.keys[HintsIndex])&&mode==Mode.Walk){prefs.hideHints=!prefs.hideHints;SavePrefs();Draw();}
            if(speech.Caption!=null&&(down(prefs.keys[SkipIndex])||(g!=null&&g.buttonWest.wasPressedThisFrame)))
            {Log("voice-skipped",state.Day);speech.Skip();Draw();return;}
            bool escape=menu.WasPressedThisFrame() || (g!=null&&g.startButton.wasPressedThisFrame);
            if(escape){Back();return;}
            if(log.WasPressedThisFrame() && (mode==Mode.Walk||mode==Mode.Journal||mode==Mode.Card))
            {
                if(mode==Mode.Journal)Back();
                else {returnTo=mode;returnFocus=focus;page=LastPage;Show(Mode.Journal);}
                return;
            }
            bool ok=act.WasPressedThisFrame()||down(Key.Enter)||down(Key.NumpadEnter);
            if(mode==Mode.Walk)
            {
                rowHold.Wait();sideHold.Wait();
                if(run.WasPressedThisFrame())fast=!fast;
                var turn=aim.ReadValue<Vector2>()*(112*Time.deltaTime);
                if(mouse!=null) turn+=mouse.delta.ReadValue()*prefs.sense;
                if(prefs.invert)turn.y=-turn.y;
                Walk(move.ReadValue<Vector2>(),turn,prefs.toggle?fast:run.IsPressed());
                if(ok || (mouse!=null&&mouse.leftButton.wasPressedThisFrame))Use();
                return;
            }
            var stick=g!=null?g.leftStick.ReadValue():Vector2.zero;
            bool held(Key a,Key b)=>k!=null&&(k[a].isPressed||k[b].isPressed);
            int upright=(held(prefs.keys[1],Key.DownArrow)||(g!=null&&g.dpad.down.isPressed)||stick.y<-.6f?1:0)-(held(prefs.keys[0],Key.UpArrow)||(g!=null&&g.dpad.up.isPressed)||stick.y>.6f?1:0);
            int across=(held(prefs.keys[3],Key.RightArrow)||(g!=null&&g.dpad.right.isPressed)||stick.x>.6f?1:0)-(held(prefs.keys[2],Key.LeftArrow)||(g!=null&&g.dpad.left.isPressed)||stick.x<-.6f?1:0);
            bool up=down(prefs.keys[0])||down(Key.UpArrow)||(g!=null&&g.dpad.up.wasPressedThisFrame);
            bool dn=down(prefs.keys[1])||down(Key.DownArrow)||(g!=null&&g.dpad.down.wasPressedThisFrame);
            bool left=down(Key.LeftArrow)||down(prefs.keys[2])||(g!=null&&g.dpad.left.wasPressedThisFrame);
            bool right=down(Key.RightArrow)||down(prefs.keys[3])||(g!=null&&g.dpad.right.wasPressedThisFrame);
            bool working=mode==Mode.Rush&&rushPhase==1;
            int rowStep=rowHold.Step(upright,up||dn,working),sideStep=sideHold.Step(across,left||right,working);
            if(!working)
            {
                // A held direction runs on, but stops at the end of the list. A fresh press goes round.
                bool fresh=up||dn||rowHold.Fresh;
                up=rowStep<0&&(fresh||focus>0);dn=rowStep>0&&(fresh||focus<ui.Count-1);
                left=sideStep<0;right=sideStep>0;
            }
            if(mode==Mode.Title&&focus==0&&(left||right)){seedChoice=(seedChoice+(right?1:seeds.Length-1))%seeds.Length;Draw();return;}
            if(mode==Mode.Rush&&rushPhase==1)
            {
                RushFrame(Mathf.Min(.1f,Time.unscaledDeltaTime));
                if(rushPhase!=1)return;
                if(wire!=null)
                {
                    // One job, one button. Any of them will do.
                    if(ok||left||dn||right||(mouse!=null&&mouse.leftButton.wasPressedThisFrame))AirCut();
                    return;
                }
                if(grille!=null)
                {
                    // Every separate press counts, so leaning on the desk spoils the paper.
                    if(left)GrilleStamp(0);
                    if(dn)GrilleStamp(1);
                    if(right)GrilleStamp(2);
                    if(mouse!=null&&mouse.leftButton.wasPressedThisFrame)
                    {int lane=ui.Hit(mouse.position.ReadValue());if(lane>=0)GrilleStamp(lane);}
                    return;
                }
                if(left)RushSort(0);else if(dn)RushSort(1);else if(right)RushSort(2);
                else if(mouse!=null&&mouse.leftButton.wasPressedThisFrame)
                {int tray=ui.Hit(mouse.position.ReadValue());if(tray>=0)RushSort(tray);}
                return;
            }
            if(mode==Mode.Options&&(left||right)){Adjust(right?1:-1);return;}
            if(mode==Mode.Screen&&!Trying&&focus<3&&(left||right)){AdjustScreen(right?1:-1);return;}
            if(mode==Mode.Carbon&&(left||right)){TurnSheet(right?1:-1);return;}
            if(mode==Mode.Form&&(left||right)){TurnForm(right?1:-1);return;}
            if(mode==Mode.Journal&&(left||right)){Page(right?1:-1);return;}
            if(mode==Mode.Honours&&(left||right||up||dn)){MoveHonours(right?1:left?-1:0,dn?1:-1);return;}
            if(mouse!=null && (mouse.delta.IsActuated()||mouse.leftButton.wasPressedThisFrame))
            {
                int hit=ui.Hit(mouse.position.ReadValue());
                if(hit>=0 && hit!=focus){focus=hit;audioBus.Flick(hit);Draw();}
                if(hit>=0 && mouse.leftButton.wasPressedThisFrame)ok=true;
            }
            if(up||dn) Select(focus+(dn?1:-1));
            if(ok)Choose();
        }
        // Holding a direction repeats it. One already held when a page opens waits to be let go.
        struct Hold
        {
            int dir;float next;
            public bool Fresh {get;private set;}
            public void Wait(){dir=9;}
            public int Step(int now,bool pressed,bool blocked)
            {
                float t=Time.unscaledTime;Fresh=false;
                if(blocked){dir=9;return 0;}
                if(now==0){dir=0;return 0;}
                if(pressed||(dir!=now&&dir!=9)){dir=now;next=t+.34f;Fresh=true;return now;}
                if(dir==9||t<next)return 0;
                next=t+.075f;return now;
            }
        }
        Hold rowHold,sideHold;
        // Filing has weight. The desk, the page and the eye all take the blow.
        float recoil;
        Shift ledgerBefore;
        void Jolt(float strength){if(!prefs.calm){ui.Shake(strength);recoil=Mathf.Max(recoil,strength*.09f);}}
        void Recoil()
        {
            if(recoil>0)
            {
                recoil=prefs.calm?0:Mathf.Max(0,recoil-Time.unscaledDeltaTime*(1.2f+recoil*5));
                eye.transform.localRotation=Quaternion.Euler(pitch+recoil*1.7f,0,Mathf.Sin(Time.unscaledTime*39)*recoil*.5f);
                if(mode!=Mode.Walk)eye.fieldOfView=prefs.fov-recoil*2.4f;
            }
            // Balances run up or down to the new figure after the seal lands.
            if(mode==Mode.Stamp&&ledgerBefore!=null)
            {
                if(Time.unscaledTime-stampTime>.75f)ledgerBefore=null;
                // Only the figures move, so only the figures are drawn, and no oftener than the eye can read.
                if(ledgerBefore!=null&&Time.unscaledTime<rollNext)return;
                rollNext=Time.unscaledTime+.033f;
                string now=Scores();
                if(now==rolledTo)return;
                rolledTo=now;
                using var cost=Frames.Mark("roll");
                if(!ui.UpdateLive(rollRegion,RollFigures))Draw();
            }
        }
        int rollRegion=-1;
        float rollY,rollNext;
        string rolledTo;
        void RollFigures(Letterpress l)=>l.Type(rolledTo,198,rollY,878,34,ScaleNumber,Cream,true);
        int Rolled(int from,int to)
        {
            float u=Mathf.Clamp01((Time.unscaledTime-stampTime-.12f)/.55f);
            return Mathf.RoundToInt(Mathf.Lerp(from,to,1-(1-u)*(1-u)));
        }
        void Select(int i)
        {
            if(ui.Count==0)return;
            focus=(i+ui.Count)%ui.Count;notice="";audioBus.Flick(focus);Draw();
        }
        void OnApplicationFocus(bool hasFocus)
        {
            if(!hasFocus && !testing && !busy && (mode==Mode.Walk||(mode==Mode.Rush&&rushPhase==1))) Back();
        }
    }
}
