using UnityEngine.InputSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // Short staged sequences on the live set. Every beat can be advanced and the whole
    // sequence left at any point. Reduced motion keeps the framing and drops the moves.
    public sealed partial class Session
    {
        sealed class Beat
        {
            public string cue,speaker,line,kicker="",title="";
            public string[] list;
            public Vector3 from,to,aim,until;
            public float seconds=4,lens=50;
            public bool still;
        }
        const string Radio="Veyr Radio";
        string queued;
        bool playing,nextBeat,leaveScene,film,lively;
        Beat beat;
        int beatIndex,stagings;
        readonly HashSet<string> filmed=new HashSet<string>(),staged=new HashSet<string>();
        // Prompts follow whichever device was touched last, in scenes as well as menus.
        void Device(UnityEngine.InputSystem.Keyboard k,UnityEngine.InputSystem.Gamepad g,UnityEngine.InputSystem.Mouse mouse)
        {
            bool was=pad;
            if(g==null||!g.added||!g.enabled)
            {
                // Pulled out, or the battery went. Stop the clock until somebody is ready.
                if(pad&&!playing&&!riding&&(mode==Mode.Walk||mode==Mode.Rush&&rushPhase==1))
                {pad=false;Back();notice=T("session.controller-unplugged");Draw();return;}
                pad=false;
            }
            else if(g.leftStick.IsActuated(.25f)||g.dpad.IsActuated()||g.buttonSouth.wasPressedThisFrame||g.buttonWest.wasPressedThisFrame||
                g.buttonEast.wasPressedThisFrame||g.buttonNorth.wasPressedThisFrame||g.startButton.wasPressedThisFrame)pad=true;
            if((k!=null&&k.anyKey.wasPressedThisFrame)||(mouse!=null&&(mouse.delta.IsActuated()||
                mouse.leftButton.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame||mouse.middleButton.wasPressedThisFrame)))pad=false;
            if(pad!=was)Draw();
        }
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);

        // Content checks use this list to find missing and orphaned scene lines.
        public static IEnumerable<string> SceneCues()
        {
            for(int i=1;i<=4;i++)yield return "scene.intro."+i;
            for(int d=2;d<=10;d++){yield return "scene.day."+d;yield return "scene.decree."+d;}
            foreach(var note in new[]{"start","jam","streak","0","1","2"}){yield return "rush."+note;yield return "air."+note;}
            foreach(var note in new[]{"start","0","1","2"})yield return "window."+note;
            for(int i=1;i<=3;i++)yield return "scene.carbons."+i;
            foreach(var street in new[]{District.Blackout,District.Jubilee,District.NightLine})yield return "scene.dusk."+street;
            yield return "scene.dusk.Borrowed";
            foreach(Ending ending in Enum.GetValues(typeof(Ending)))
                if(ending!=Ending.Pending)for(int i=1;i<=3;i++)yield return $"scene.{ending}.{i}";
            yield return "scene.Ascension.4";
            yield return "scene.Ascension.5";
            yield return "scene.Ascension.6";
            yield return "scene.Betrayal.4";
            yield return "scene.Collapse.4";
        }

        static string Sentence(string headline)
        {
            string s=headline.Replace('\n',' ').ToLowerInvariant();
            return char.ToUpperInvariant(s[0])+s.Substring(1);
        }

        List<Beat> Script(string name)
        {
            var beats=new List<Beat>();
            var guest=V(-3.54f,1.56f,-4.68f);
            switch(name)
            {
                case "intro":
                    beats.Add(new Beat {cue="scene.intro.1",kicker=T("curtain.veyr-07-58"),title=T("curtain.rain-as-scheduled"),
                        from=V(-3.4f,17,-15.5f),to=V(-1.2f,8.5f,-14.5f),aim=V(0,21,12),until=V(0,12,10),seconds=6.5f,lens=58});
                    beats.Add(new Beat {cue="scene.intro.2",from=V(-1.25f,1.72f,-6.95f),to=V(-2.05f,1.65f,-6.05f),aim=guest,until=guest,seconds=5,lens=46});
                    beats.Add(new Beat {cue="scene.intro.3",from=V(2.4f,1.4f,-9.4f),to=V(.4f,2.3f,-7.2f),aim=V(0,8.2f,9),until=V(0,6.2f,8),seconds=5.5f,lens=62});
                    beats.Add(new Beat {cue="scene.intro.4",kicker=T("curtain.department-of-order"),title=T("curtain.ten-days-to"),
                        from=V(0,1.75f,-.8f),to=V(0,1.72f,2.2f),aim=V(0,2.5f,8.4f),until=V(0,2.15f,8.4f),seconds=5.5f,lens=56});
                    break;
                case "morning":
                    // Vary the ten morning establishing moves across three distinct camera tracks.
                    int track=state.Day%3;
                    Vector3 mFrom=track==0?V(-2.6f,1.25f,-14.8f):track==1?V(2.2f,2.1f,-15.2f):V(-.8f,3.1f,-15.6f);
                    Vector3 mTo=track==0?V(-.5f,2.6f,-13.1f):track==1?V(.4f,2.4f,-12.8f):V(.3f,2.0f,-12.5f);
                    Vector3 mAim=track==0?V(.6f,6.4f,9):track==1?V(-.5f,5.6f,9):V(0,5.2f,9);
                    beats.Add(new Beat {cue="scene.day."+state.Day,kicker=T("curtain.day",state.Day,DistrictName.ToUpperInvariant()),title=Today.title,
                        from=mFrom,to=mTo,aim=mAim,until=V(0,4.6f,9),seconds=5.5f,lens=62});
                    beats.Add(new Beat {cue="scene.decree."+state.Day,from=V(1.9f,1.52f,-12.6f),to=V(2.75f,1.48f,-11.35f),aim=V(3.35f,1.42f,-8.6f),until=V(3.35f,1.4f,-8.6f),seconds=4,lens=50});
                    beats.Add(new Beat {kicker=T("curtain.waiting-in-the"),title=Today.visitor,
                        from=V(-1.25f,1.72f,-6.95f),to=V(-1.95f,1.66f,-6.05f),aim=guest,until=guest,seconds=2.6f,lens=46});
                    break;
                case "dusk":
                    beats.Add(new Beat {cue="scene.dusk."+(state.Day==1&&state.Street==District.NightLine&&state.Flag(book,"power")!=1?"Borrowed":state.Street.ToString()),kicker=T("curtain.day",state.Day,state.Clock),title=ReportName,
                        from=V(1.6f,3.6f,3.1f),to=V(.8f,2.2f,.6f),aim=V(0,2.8f,-12),until=V(0,2.3f,-12),seconds=4.5f,lens=62});
                    beats.Add(new Beat {speaker=Radio,line=T("curtain.in-tonights-bulletin")+Sentence(book.Headline(state,state.Day))+".",
                        from=V(2.15f,1.82f,3.05f),to=V(2.75f,1.62f,1.65f),aim=V(3.41f,1.46f,-1.22f),until=V(3.41f,1.46f,-1.22f),seconds=3.6f,lens=54});
                    break;
                case "final":
                    string end="scene."+state.Outcome+".";
                    beats.Add(new Beat {cue=end+"1",kicker=T("curtain.day-10")+state.Clock,title=ReportName,
                        from=V(2.4f,2.9f,4.8f),to=V(0,1.9f,1.3f),aim=V(0,2.4f,-4),until=V(0,2.4f,-3.6f),seconds=5.5f,lens=62});
                    // An acting appointment ends on two banners and nobody between them.
                    if(state.Outcome==Ending.Betrayal)
                        beats.Add(new Beat {cue=end+"2",from=V(.3f,1.35f,1.8f),to=V(0,1.5f,.5f),aim=V(0,1.7f,-3.6f),until=V(0,1.6f,-3.6f),seconds=5,lens=52});
                    else beats.Add(new Beat {cue=end+"2",from=V(.7f,1.5f,-1.2f),to=V(-.5f,1.65f,-2.1f),aim=V(-1.4f,1.7f,-3.9f),until=V(-1.85f,1.6f,-3.9f),seconds=5,lens=46});
                    beats.Add(new Beat {cue=end+"3",kicker=EndingName(state.Outcome).ToUpperInvariant(),title=T("curtain.ten-days-one"),
                        from=V(0,2.2f,-7),to=V(0,9.5f,-15.4f),aim=V(0,7,9),until=V(0,15,10),seconds=6.5f,lens=60});
                    break;
                case "carbons":
                    beats.Add(new Beat {cue="scene.carbons.1",kicker=T("curtain.night-line-terminus"),title=T("curtain.a-damp-coat"),
                        from=V(3.4f,1.5f,-12.6f),to=V(2.2f,1.45f,-11.4f),aim=V(-1,1.3f,-5),until=V(-.4f,1.5f,-5),seconds=5.5f,lens=50});
                    beats.Add(new Beat {cue="scene.carbons.2",from=V(-6.4f,1.8f,-9.4f),to=V(-5.6f,2.6f,-10.2f),aim=V(0,9,9),until=V(0,12,9),seconds=5.5f,lens=58});
                    beats.Add(new Beat {cue="scene.carbons.3",kicker=T("curtain.the-third-copy"),title=T("curtain.for-the-record"),
                        from=V(0,5.7f,-5.2f),to=V(0,9.6f,-8.9f),aim=V(0,5.5f,9),until=V(0,10.5f,9),seconds=8,lens=62});
                    break;
                case "recap":
                    var recent=new List<string>();
                    for(int d=Mathf.Max(1,state.Day-3);d<state.Day;d++)recent.Add(T("curtain.day-2",d,Sentence(book.Headline(state,d))));
                    if(recent.Count==0)break;
                    beats.Add(new Beat {speaker=Radio,line=T("curtain.previously-in-veyr")+Sentence(book.Headline(state,state.Day-1))+T("curtain.it-could-have"),
                        kicker=T("curtain.previously-in-veyr-2"),title=T("curtain.as-the-record"),list=recent.ToArray(),still=true,seconds=5});
                    break;
            }
            return beats;
        }

        void Frame(Beat b,float t)
        {
            if(b.still)return;
            float u=prefs.calm?.7f:Mathf.SmoothStep(0,1,Mathf.Clamp01(t/b.seconds));
            var at=Vector3.Lerp(b.from,b.to,u);
            if(!prefs.calm)at+=V(.012f*Mathf.Sin(t*1.3f),.009f*Mathf.Sin(t*1.9f+1),0);
            eye.transform.SetPositionAndRotation(at,Quaternion.LookRotation(Vector3.Lerp(b.aim,b.until,u)-at));
            eye.fieldOfView=b.lens;
        }

        IEnumerator Play(string name)
        {
            if(name=="final"&&state.Outcome==Ending.Ascension){yield return PlayAscension();yield break;}
            if(name=="final"&&state.Outcome!=Ending.Pending){yield return PlayShots(state.Outcome);yield break;}
            var beats=Script(name);
            if(beats.Count==0)yield break;
            staging=name;if(name=="morning"&&!promoted)audioBus.Sting("morning");else if(name=="dusk")audioBus.Sting("evening");
            promoted=false;stagings++;playing=true;leaveScene=false;mode=Mode.Scene;Time.timeScale=1;audioBus.paused=false;
            float began=Time.realtimeSinceStartup;
            bool live=!testing||keyTest||film;
            for(beatIndex=0;beatIndex<beats.Count&&!leaveScene;beatIndex++)
            {
                beat=beats[beatIndex];nextBeat=false;
                string proof=name+"-"+(name=="morning"?state.Day+"-":name=="dusk"?state.Street+"-":name=="final"?state.Outcome+"-":"")+(beatIndex+1);
                if(!live&&!filmed.Add(proof))continue;
                Frame(beat,0);
                if(beat.line!=null)speech.Say(beat.speaker,beat.line);else speech.Cue(beat.cue);
                Draw();
                if(!live)
                {
                    // Evidence run. Photograph the resting composition once per distinct beat.
                    Frame(beat,beat.seconds*.8f);ui.Veil=0;
                    float wait=Time.realtimeSinceStartup;
                    while(speech.Caption!=null&&speech.Mouth<.3f&&Time.realtimeSinceStartup-wait<1.5f)yield return null;
                    yield return Shot("20-"+proof);
                    continue;
                }
                float t=0;
                while(!nextBeat&&!leaveScene&&(t<beat.seconds||(!speech.Finished&&t<beat.seconds+7)))
                {
                    t+=Mathf.Min(.1f,Time.unscaledDeltaTime);
                    Frame(beat,t);
                    ui.Veil=beatIndex==0?1-t/.6f:0;
                    yield return null;
                }
            }
            Log("scene",name,state.Day,(int)((Time.realtimeSinceStartup-began)*1000),OnOff(leaveScene));
            if(live)Debug.Log($"DOO SCENE {name} {beats.Count} beats {Time.realtimeSinceStartup-began:F1} s {(leaveScene?"skipped":"complete")}");
            if(name=="final"&&state.Outcome!=Ending.Pending)openFinaleAfterScene=true;
            speech.Skip();beat=null;playing=false;staging="";ui.Veil=1;
            eye.transform.localPosition=Vector3.up*1.63f;eye.fieldOfView=prefs.fov;Look();
        }

        void SceneInput()
        {
            if(testing&&!keyTest)return;
            var k=UnityEngine.InputSystem.Keyboard.current;var g=UnityEngine.InputSystem.Gamepad.current;var mouse=UnityEngine.InputSystem.Mouse.current;
            Device(k,g,mouse);
            if(menu.WasPressedThisFrame()||(g!=null&&g.startButton.wasPressedThisFrame)){leaveScene=true;return;}
            if(act.WasPressedThisFrame()||(k!=null&&(k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame||k[prefs.keys[SkipIndex]].wasPressedThisFrame))||
                (g!=null&&g.buttonWest.wasPressedThisFrame)||(mouse!=null&&mouse.leftButton.wasPressedThisFrame))nextBeat=true;
        }

        void DrawScene()
        {
            if(ascending){DrawAscensionScene();return;}
            ui.Poly(Red,-1200,-560,2480,-560,2480,113,-1200,13);ui.Poly("050608",-1200,-560,2480,-560,2480,104,-1200,8);
            ui.Poly(Red,-1200,686,2480,606,2480,1300,-1200,1300);ui.Poly("050608",-1200,694,2480,614,2480,1300,-1200,1300);
            ui.Type(T("curtain.next-skip-scene",UseKey,CancelKey),880,16,374,32,ScaleCaption,Muted,false,true);
            if(beat==null||beat.title=="")return;
            float x=161,y=beat.list==null?545:398,w=640,h=beat.list==null?88:235;
            ui.Slip(x,y,w,h);
            ui.Slab(x+8,y-16,w*.72f,30,Red,6,2);
            ui.Type(beat.kicker,x+24,y-16,w*.72f-30,30,ScaleCaption,Cream,true);
            ui.Headline(beat.title,x+27,y+22,w-50,56,44,Cream,1,false,1,Red);
            if(beat.list==null)return;
            for(int i=0;i<beat.list.Length;i++)ui.Type(beat.list[i],x+27,y+92+i*44,w-40,40,ScaleChoice,i==beat.list.Length-1?Teal:Muted,true);
        }

        IEnumerator Fade(float target,float seconds)
        {
            if(testing&&!film){ui.Veil=target;yield break;}
            float start=ui.Veil,t=0;
            while(t<1){t+=Mathf.Min(.05f,Time.unscaledDeltaTime)/seconds;ui.Veil=Mathf.Lerp(start,target,t);yield return null;}
        }

        // Seven floors with a counter, a sway and one bad landing at six.
        IEnumerator Ride()
        {
            busy=riding=true;nextBeat=leaveScene=false;target=null;Draw();
            bool up=destination==4;
            string label=up?T("curtain.records"):T("curtain.lobby");
            float length=testing&&!film?(quickRoute?0:.35f):2.6f,t=0;
            audioBus.Gate();Fetch(destination);
            while(t<length&&!nextBeat&&!leaveScene)
            {
                t+=Mathf.Min(.05f,Time.unscaledDeltaTime);
                float u=Mathf.SmoothStep(0,1,t/length);
                int floor=Mathf.Clamp(Mathf.RoundToInt(up?u*7:7-u*7),0,7);
                quarter.Floor((floor==0?"G":floor.ToString("00"))+"     /     "+label);
                if(!prefs.calm)
                {
                    // It hesitates at six, exactly as advertised.
                    float bump=floor==6?Mathf.Sin(t*47)*.012f:0;
                    eye.transform.localPosition=V(.004f*Mathf.Sin(t*9),1.63f+.005f*Mathf.Sin(t*21)+bump,0);
                }
                yield return null;
            }
            eye.transform.localPosition=Vector3.up*1.63f;riding=false;
            audioBus.Ding();
            yield return Travel(destination,destination==2);
        }
        bool riding;
    }
}
