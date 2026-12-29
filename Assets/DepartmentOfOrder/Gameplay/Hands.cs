using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Veyr
{
    // A whole first day through a virtual keyboard, a virtual controller, and a virtual mouse with the walking keys.
    // Nothing here calls a menu or moves the clerk directly. Largest text, high contrast.
    public sealed partial class Session
    {
        struct Hand
        {
            public Vector2 move,look;
            public bool use,back,log,up,down,left,right,run;
        }
        Keyboard board;Gamepad padOnly;
        int presses;
        Mouse noise,hand;
        Vector2 point;
        void Send(Hand h)
        {
            InputSystem.QueueStateEvent(noise,new MouseState{delta=new Vector2(40,25)}.WithButton(MouseButton.Left));
            Require(!noise.enabled&&noise.delta.ReadValue()==Vector2.zero&&!noise.leftButton.isPressed,"Another device got in");
            if(padOnly!=null)
            {
                var s=new GamepadState{leftStick=h.move,rightStick=h.look};
                void Set(bool on,GamepadButton b){if(on)s=s.WithButton(b);}
                Set(h.use,GamepadButton.South);Set(h.back,GamepadButton.East);Set(h.log,GamepadButton.North);Set(h.run,GamepadButton.LeftStick);
                Set(h.up,GamepadButton.DpadUp);Set(h.down,GamepadButton.DpadDown);Set(h.left,GamepadButton.DpadLeft);Set(h.right,GamepadButton.DpadRight);
                InputSystem.QueueStateEvent(padOnly,s);return;
            }
            if(hand!=null)
            {
                // The mouse looks, points and presses. The keys only walk, run, and open or close the file.
                var m=new MouseState{position=point,delta=h.look*4};
                InputSystem.QueueStateEvent(hand,h.use?m.WithButton(MouseButton.Left):m);
                h.look=Vector2.zero;h.use=h.up=h.down=h.left=h.right=false;
            }
            var keys=new System.Collections.Generic.List<Key>();
            void Add(bool on,Key k){if(on)keys.Add(k);}
            Add(h.move.y>.1f,prefs.keys[0]);Add(h.move.y<-.1f,prefs.keys[1]);
            Add(h.look.x<-.1f||h.left,Key.LeftArrow);Add(h.look.x>.1f||h.right,Key.RightArrow);
            Add(h.look.y>.1f||h.up,Key.UpArrow);Add(h.look.y<-.1f||h.down,Key.DownArrow);
            Add(h.use,prefs.keys[UseIndex]);Add(h.back,Key.Escape);Add(h.log,prefs.keys[LogIndex]);Add(h.run,prefs.keys[RunIndex]);
            InputSystem.QueueStateEvent(board,new KeyboardState(keys.ToArray()));
        }
        IEnumerator Tap(Hand h){presses++;Send(h);yield return null;yield return null;Send(default);yield return null;yield return null;}
        IEnumerator Settled()
        {
            float began=Time.realtimeSinceStartup;
            while(busy)
            {
                Require(Time.realtimeSinceStartup-began<60,"Stuck in a scene");
                // A player in a hurry presses Use through the staging.
                if(playing||riding)yield return Tap(new Hand{use=true});
                yield return null;
            }
        }
        IEnumerator PickRow(int row)
        {
            Require(row<ui.Count,"No row "+row);
            if(hand!=null){yield return Point(row);Require(focus==row,"Cannot point at row "+row);yield return Tap(new Hand{use=true});yield break;}
            for(int i=0;focus!=row;i++){Require(i<20,"Cannot reach row "+row);yield return Tap(new Hand{down=true});}
            yield return Tap(new Hand{use=true});
        }
        IEnumerator Point(int row)
        {
            // Offscreen, the page hangs from the camera and follows it a frame late.
            bool working=mode==Mode.Rush&&rushPhase==1;
            yield return null;yield return null;if(working&&rushPhase!=1)yield break;point=ui.Spot(row);
            InputSystem.QueueStateEvent(hand,new MouseState{position=point,delta=Vector2.one});
            yield return null;yield return null;
            // The round can end while the mouse is on its way. Its trays are gone, and there is nothing left to point at.
            if(working&&rushPhase!=1)yield break;
            Require(Mouse.current==hand&&hand.enabled&&(hand.position.ReadValue()-point).sqrMagnitude<1&&ui.Hit(point)==row,
                $"Mouse at {hand.position.ReadValue()} of {point}, current {Mouse.current==hand}, enabled {hand.enabled}, over row {ui.Hit(point)} not {row}");
        }
        // The other two desk games, played through at their real speed by pointing and clicking.
        IEnumerator MouseDuties()
        {
            foreach(bool window in new[]{false,true})
            {
                for(int n=0;;n++)
                {
                    Require(n<week.Length,"No such duty");
                    state=Office.Replay(book,391,week.Substring(0,n));
                    if(RushDue&&(window?state.AtWindow:state.OnAir&&!state.AtWindow))break;
                }
                NextFile();Require(mode==Mode.Rush&&rushPhase==0&&(window?grille!=null:wire!=null),"Duty opens");
                yield return PickRow(0);
                float began=Time.realtimeSinceStartup;int answered=-1,clicks=0;
                while(rushPhase==1)
                {
                    Require(Time.realtimeSinceStartup-began<90,"Duty never ends");
                    int lane=-1;
                    if(window){if(grille.Ready&&grille.Index!=answered&&grille.Result==StampResult.Waiting){answered=grille.Index;lane=GrilleAnswer();}}
                    else if(wire.Current!=null&&wire.Current.Banned&&!wire.Current.Cut)lane=0;
                    if(lane<0){yield return null;continue;}
                    yield return Point(lane);if(rushPhase!=1)break;
                    yield return Tap(new Hand{use=true});clicks++;
                }
                Require(window?grille.Grade==2:wire.Grade==2&&wire.Wrong==0,"Duty by mouse");
                Debug.Log($"DOO MOUSE {(window?"window":"broadcast")} day {state.Day}, {clicks} clicks, top grade, {Time.realtimeSinceStartup-began:F0} s");
                yield return PickRow(0);Require(mode==Mode.Card,"Back to docket");
            }
        }
        IEnumerator Aim(Vector3 at,string id)
        {
            float began=Time.realtimeSinceStartup;
            while(id==null||target==null||target.id!=id)
            {
                Require(Time.realtimeSinceStartup-began<15,"Cannot aim at "+id);
                var look=Quaternion.LookRotation(at-eye.transform.position).eulerAngles;
                float x=Mathf.DeltaAngle(yaw,look.y),y=id==null?0:-Mathf.DeltaAngle(pitch,look.x);
                if(Mathf.Abs(x)<2.5f&&Mathf.Abs(y)<2.5f){if(id==null)break;x=y=0;}
                float Turn(float d)=>Mathf.Abs(d)<2?0:padOnly==null?Mathf.Sign(d):Mathf.Clamp(d/25,-1,1)+.2f*Mathf.Sign(d);
                Send(new Hand{look=Vector2.ClampMagnitude(new Vector2(Turn(x),Turn(y)),1)});
                yield return null;
            }
            Send(default);yield return null;yield return null;
        }
        IEnumerator GoTo(float x,float z)
        {
            var goal=new Vector3(x,0,z);float began=Time.realtimeSinceStartup;
            Vector3 Gap(){var g=goal-walker.transform.position;g.y=0;return g;}
            yield return Aim(new Vector3(x,eye.transform.position.y,z),null);
            var way=Gap().normalized;
            while(Vector3.Dot(Gap(),way)>.12f)
            {
                Require(Time.realtimeSinceStartup-began<25,"Walk blocked");
                float off=Mathf.DeltaAngle(yaw,Quaternion.LookRotation(Gap()).eulerAngles.y);
                bool far=Gap().magnitude>1;
                Send(new Hand{move=Vector2.up,run=far,look=far&&Mathf.Abs(off)>2?Vector2.right*Mathf.Sign(off)*.5f:Vector2.zero});
                yield return null;
            }
            Send(default);yield return null;yield return null;
        }
        IEnumerator Touch(string id)
        {
            Require(mode==Mode.Walk,"Not walking before "+id);
            var t=System.Array.Find(quarter.points,p=>p.id==id);
            Require(t,"No "+id+" here");
            yield return Aim(t.transform.position,id);
            yield return Tap(new Hand{use=true});
        }
        IEnumerator HandsDay(string tag)
        {
            float began=Time.realtimeSinceStartup;presses=0;
            yield return PickRow(0);if(mode==Mode.Confirm)yield return PickRow(1);
            yield return Settled();
            yield return Tap(new Hand{log=true});Require(mode==Mode.Journal,"Journal by hand");
            yield return Shot("30-"+tag+"-journal");
            yield return PickRow(4);Require(mode==Mode.Carbon,"Carbon page");yield return Shot("30-"+tag+"-hint");
            yield return Tap(new Hand{back=true});yield return Tap(new Hand{log=true});Require(mode==Mode.Walk,"Close the journal");
            yield return GoTo(0,6.1f);yield return Touch("door");yield return Settled();
            yield return GoTo(0,-1.62f);yield return Touch("check");yield return PickRow(0);yield return PickRow(0);
            yield return GoTo(0,5.4f);yield return Touch("up");yield return Settled();
            yield return Touch("carbon");Require(mode==Mode.Carbon&&state.Sheets==1,"Carbon by hand");
            yield return Shot("30-"+tag+"-carbon");yield return PickRow(2);
            yield return Touch("ride");yield return Settled();
            yield return GoTo(0,-1.5f);yield return Touch("vale");yield return PickRow(0);yield return PickRow(0);
            yield return GoTo(0,2.1f);yield return Touch("desk");
            bool left=false;
            while(!state.Signed)
            {
                if(mode==Mode.Card)
                {
                    if(!left)
                    {
                        // Walk away with a file open, look out of the window, and come back to it.
                        left=true;string open=Current.id;
                        yield return Shot("30-"+tag+"-card");
                        yield return PickRow(Current.options.Length);
                        yield return GoTo(2.4f,-.4f);yield return GoTo(0,2.1f);yield return Touch("desk");
                        Require(mode==Mode.Card&&Current.id==open,"Same file on return");
                    }
                    yield return PickRow(0);
                }
                else if(mode==Mode.Stamp)yield return PickRow(0);
                else if(mode==Mode.Rush)yield return HandsRush(tag);
                else Require(false,"Lost at the desk");
            }
            yield return PickRow(0);Require(mode==Mode.Review,"Appraisal by hand");
            yield return Shot("30-"+tag+"-review");
            yield return PickRow(0);
            yield return GoTo(0,-5.5f);yield return Touch("back");yield return Settled();
            yield return Touch("ride");yield return Settled();
            yield return GoTo(0,-5.5f);yield return Touch("back");yield return Settled();
            // The evening has played. Going back in and out again must not play it twice.
            int evenings=stagings;
            yield return Touch("door");yield return Settled();
            yield return GoTo(0,-5.5f);yield return Touch("back");yield return Settled();
            Require(Outside&&stagings==evenings,"Evening played twice");
            // Somebody mutters as the clerk passes, and stops the moment the clerk is busy.
            for(int i=0;i<600&&!Muttering;i++)Mutter(.1f);
            Require(Muttering&&speech.Passing&&speech.Caption.text==street.Current.text,"Nobody muttered");
            yield return Shot("30-"+tag+"-overheard");
            yield return GoTo(0,-1.48f);yield return Touch("ticker");Require(mode==Mode.Review,"Bulletin by hand");
            yield return null;Require(!Muttering&&!street.Active,"Muttering over the bulletin");
            yield return PickRow(0);yield return Settled();
            Require(state.Day==2&&state.Local==0&&Records.Load(book,file,out _).Day==2,"Second morning by hand");
            yield return Tap(new Hand{back=true});Require(mode==Mode.Pause,"Pause by hand");
            yield return PickRow(3);yield return Settled();Require(mode==Mode.Title,"Title by hand");
            // The credits open from the title, turn by row and by direction, and hand the title back.
            yield return PickRow(4);yield return Settled();Require(mode==Mode.Form&&sheet==0,"Credits by hand");
            yield return PickRow(0);Require(sheet==1,"Next credits page");
            yield return PickRow(1);Require(sheet==0,"Previous credits page");
            for(int i=0;i<form.pages.Length;i++)TurnForm(1);
            Require(sheet==form.pages.Length-1,"Last credits page");
            yield return Tap(new Hand{back=true});Require(mode==Mode.Title&&focus==4,"Credits closed by hand");
            // The display case opens from the title, moves by shelf and by case, and hands the title back.
            yield return PickRow(HonoursRow);yield return Settled();Require(mode==Mode.Honours&&focus==0,"Honours by hand");
            MoveHonours(1,0);MoveHonours(0,1);Require(focus==1+HonoursWide,"One case along, one shelf down");
            MoveHonours(0,1);MoveHonours(0,1);Require(focus==Citations.All.Length,"The way out is under the last shelf");
            yield return Tap(new Hand{back=true});Require(mode==Mode.Title&&focus==HonoursRow,"Honours closed by hand");
            Debug.Log($"DOO HANDS {tag} first day, {presses} presses, {Time.realtimeSinceStartup-began:F0} s");
        }
        IEnumerator HandsRush(string tag)
        {
            yield return Shot("30-"+tag+"-tube-brief");
            yield return PickRow(0);
            // Leave halfway. The menu says it starts again, and coming back does exactly that.
            for(int i=0;i<40;i++)yield return null;
            yield return Tap(new Hand{back=true});Require(mode==Mode.Pause,"Pause the tube");
            yield return Shot("30-"+tag+"-tube-pause");
            yield return PickRow(2);Require(mode==Mode.Walk&&Records.Load(book,file,out _).Commend=="","Leave the tube");
            yield return Touch("desk");Require(mode==Mode.Rush&&rushPhase==0&&rush.Elapsed==0,"Tube starts again");
            yield return PickRow(0);
            bool shot=false;
            while(rushPhase==1)
            {
                if(!shot&&rush.Orders==2){shot=true;yield return Shot("30-"+tag+"-tube",-1);}
                if(rush.Queue.Count>0)
                {
                    int tray=rush.Tray(rush.Queue[0]);
                    if(hand!=null){yield return Point(tray);if(rushPhase!=1)break;yield return Tap(new Hand{use=true});}
                    else yield return Tap(new Hand{left=tray==0,down=tray==1,right=tray==2});
                }
                for(int i=0;i<12&&rushPhase==1;i++)yield return null;
            }
            Require(rush.Grade==2,"Tube by hand graded "+rush.Grade);
            yield return Shot("30-"+tag+"-tube-return");
            yield return PickRow(0);
        }
        // Later screens that a first day never shows, at the same large size.
        const string week="1010102120101000010002111001201020110100000000200001110101021111100111200020";
        // A thriftless one, for the evenings when the biscuit tin is empty twice running.
        const string lean="0020112000110110100010010010210000000111001001011100101110010001100001000211";
        IEnumerator LargeType(string set)
        {
            var desk=state;
            for(int d=1;d<=book.DayCount;d++)
                for(int turn=0;turn<Grievance.Count;turn++)
                {
                    wire=null;grille=new Grievance(complaints.For(d),391);focus=0;mode=Mode.Rush;
                    if(turn==0)
                    {
                        rushPhase=0;Draw();yield return null;string over=ui.Clipped(out float tiny);smallest=Mathf.Min(smallest,tiny);Require(over==null,"Clipped window brief "+over);
                        rushPhase=2;Draw();yield return null;over=ui.Clipped(out tiny);smallest=Mathf.Min(smallest,tiny);Require(over==null,"Clipped window return "+over);
                    }
                    rushPhase=1;grille.Tick(turn*grille.TurnLength+2);Draw();
                    if(d==1&&turn==0)yield return Shot(set+"window");
                    else {yield return null;string over=ui.Clipped(out float tiny);smallest=Mathf.Min(smallest,tiny);Require(over==null,"Clipped complaint "+over);}
                }
            grille=null;state=desk;
            foreach(var speech in speeches.speeches)
                foreach(int phase in new[]{0,1,2})
                {
                    wire=new Wire(speech,391);rushPhase=phase;focus=0;mode=Mode.Rush;
                    if(phase>0)while(!wire.Over&&(phase==2||wire.Rules<3||wire.RuleAge<2))
                    {wire.Tick(.05f);if(wire.Current?.Banned==true&&!wire.Current.Cut&&wire.Words.Count%2==0)wire.Cut();}
                    Draw();
                    if(speech.day==2||speech.day==10)yield return Shot(set+$"air-{speech.day}-{phase}");
                    else {yield return null;string lost=ui.Clipped(out float least);smallest=Mathf.Min(smallest,least);Require(lost==null,"Clipped speech "+lost);}
                }
            var kept=state;fromFloor=true;
            state=Office.Restore(Office.Replay(book,391,week),1023);
            for(sheet=0;sheet<book.DayCount;sheet++)
            {
                mode=Mode.Carbon;Draw();
                if(sheet==0||sheet==7)yield return Shot(set+"sheet-"+(sheet+1));
                else {yield return null;string lost=ui.Clipped(out float least);smallest=Mathf.Min(smallest,least);Require(lost==null,"Clipped sheet "+lost);}
            }
            mode=Mode.Walk;
            foreach(var remark in remarks.remarks)foreach(var turn in remark.lines)
            {speech.Overhear(turn.speaker,turn.voice,turn.text);Draw();yield return null;string lost=ui.Clipped(out float least);smallest=Mathf.Min(smallest,least);Require(lost==null,"Clipped remark "+lost);}
            speech.Skip();
            page=LastPage;mode=Mode.Journal;Draw();yield return Shot(set+"journal-full");
            // Every case, reply and decree in the game has to fit at the largest size.
            IEnumerator Fits(string what){yield return null;string lost=ui.Clipped(out float least);smallest=Mathf.Min(smallest,least);Require(lost==null,"Clipped "+what+" "+lost);}
            speech.Skip();notice="";
            for(int n=0;n<week.Length;n++)
            {
                state=Office.Replay(book,391,week.Substring(0,n));
                if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                if(state.Local==0)
                {
                    if(state.Day==1)
                    {
                        // The board itself hangs in the lobby, so its day-one page is laid out here.
                        Note(T("spot.examine-staff-notices"),T("spot.vacancy-acting-clerk-required")+"\n"+T("flow.improvements-still-in")+":  "+InForce());yield return Shot(set+"in-force-first");
                    }
                    Note("Public improvement "+state.Day,"");target=System.Array.Find(quarter.points,p=>p.id=="decree");Use();
                    if(state.Day==3)yield return Shot(set+"decree");else yield return Fits("decree");
                    if(state.Day==10){Note("Improvements still in force",InForce());yield return Shot(set+"in-force");}
                }
                var card=Current;focus=0;mode=Mode.Card;Draw();
                if(card.id=="salt"||card.id=="hammer")yield return Shot(set+"card-"+card.id);else yield return Fits("card "+card.id);
                mode=Mode.Stamp;
                var before=state;
                for(int k=0;k<card.options.Length;k++)
                {
                    var filed=Office.File(book,before,new FileDecision(card.id,k));
                    // One the clerk cannot afford here still gets its reply measured.
                    state=filed.Accepted?filed.State:Office.Replay(book,391,week.Substring(0,n+1));
                    reply=card.options[k].reply;Draw();yield return Fits("reply "+card.id+"."+k);
                }
            }
            target=null;
            state=Office.Replay(book,391,lean.Substring(0,book.Start(8)));focus=0;
            Require(state.Signed&&state.Day==7&&state.Empty&&state.Sulk==0,"First hungry evening");
            mode=Mode.Review;Draw();yield return Shot(set+"tin-low");
            // The second hungry evening in a row, which the recorded campaigns never reach.
            state=Office.Replay(book,391,lean.Substring(0,book.Start(9)));focus=0;
            Require(state.Signed&&state.Day==8&&state.Sulk==3,"Hungry evening");
            mode=Mode.Review;Draw();yield return Shot(set+"tin-sulk");
            mode=Mode.Wheel;Draw();yield return Shot(set+"wheel");
            mode=Mode.Dossier;Draw();yield return Shot(set+"brief");
            mode=Mode.Credits;focus=0;Draw();yield return Shot(set+"credits");
            mode=Mode.Form;for(sheet=0;sheet<form.pages.Length;sheet++){Draw();yield return Shot(set+"form-"+(sheet+1));}sheet=0;
            honours=new System.Collections.Generic.HashSet<string>();for(int i=0;i<Citations.All.Length;i+=2)honours.Add(Citations.All[i].id);
            mode=Mode.Honours;focus=4;Draw();yield return Shot(set+"honours-won");focus=5;Draw();yield return Shot(set+"honours-not");focus=0;
            prefs.endings=30;prefs.carbons=1023;state=kept;mode=Mode.Title;Draw();yield return Shot(set+"title-record");
        }
        // Ten seconds of walking in each scene on the last evening, with every improvement built, at the
        // 120 frame cap players get. Offscreen, so it shows what the game costs and not what a monitor displays.
        IEnumerator Patrol()
        {
            state=Office.Replay(book,391,week);
            Require(state.Signed&&state.Day==10,"Last evening");
            var all=new List<float>();Application.targetFrameRate=120;
            int swept=System.GC.CollectionCount(0);
            foreach(int place in new[]{1,2,4,5,6})
            {
                yield return Travel(place);mode=Mode.Walk;Draw();
                for(int i=0;i<30;i++)yield return null;
                var times=new List<float>();
                float began=Time.realtimeSinceStartup,t=0;
                bool open=place==1||place>=5;
                while(t<10)
                {
                    // There and back again, looking around.
                    float along=Mathf.PingPong(t/5,1);
                    walker.transform.position=new Vector3(0,.07f,open?Mathf.Lerp(-12,5,along):Mathf.Lerp(-5.5f,1.5f,along));
                    yaw=(t<5?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();
                    yield return null;times.Add(Time.unscaledDeltaTime*1000);t=Time.realtimeSinceStartup-began;
                }
                all.AddRange(times);Patrolled("scene "+place,times);
            }
            Patrolled("all",all);Application.targetFrameRate=-1;
            Debug.Log($"DOO PATROL {System.GC.CollectionCount(0)-swept} memory collections");
        }
        void Patrolled(string name,List<float> times)
        {
            float sum=0;int slow=0;foreach(float ms in times){sum+=ms;if(ms>16.7f)slow++;}
            times.Sort();
            Debug.Log($"DOO PATROL {name} {times.Count} frames {sum/times.Count:F2} ms mean {times[(int)(.95f*times.Count)]:F2} p95 {times[(int)(.99f*times.Count)]:F2} p99 {times[times.Count-1]:F1} worst {slow} over 16.7 ms");
        }
        // The page in motion. Everything else in these runs is drawn at rest.
        IEnumerator Motion()
        {
            var desk=state;prefs.scale=1;prefs.contrast=false;Apply();speech.Skip();
            state=Office.Replay(book,391,week.Substring(0,1));
            foreach(bool calm in new[]{false,true})
            {
                prefs.calm=calm;lively=true;string tag=calm?"calm":"lively";
                mode=Mode.Walk;Draw();yield return null;
                focus=0;mode=Mode.Card;Draw();Require(ui.Moving==!calm,"Page entry "+tag);
                int rows=ui.Count;
                for(float t=0;t<.07f;t+=Time.unscaledDeltaTime)yield return null;
                yield return Shot("32-turn-"+tag,-1);
                for(float t=0;t<.6f;t+=Time.unscaledDeltaTime)yield return null;
                Require(!ui.Moving&&ui.Count==rows,"Page settled "+tag);
                Select(1);Require(ui.Moving==!calm,"Focus "+tag);
                for(float t=0;t<.3f;t+=Time.unscaledDeltaTime)yield return null;
                Require(!ui.Moving,"Focus settled "+tag);
                ui.Shout(Outcry(2));Require(ui.Shouting==!calm,"Shout "+tag);
                for(float t=0;t<.2f;t+=Time.unscaledDeltaTime)yield return null;
                yield return Shot("32-shout-"+tag,-1);
                for(float t=0;t<.6f;t+=Time.unscaledDeltaTime)yield return null;
                Require(!ui.Shouting,"Shout gone "+tag);
                // The menu itself: down two, up one before the bar has landed, then a press.
                pauseFrom=Mode.Walk;Show(Mode.Pause);
                for(float t=0;t<.6f;t+=Time.unscaledDeltaTime)yield return null;
                int seen=ui.Turned;
                Select(1);Select(3);Require(focus==3,"Two moves in a frame "+tag);
                yield return Strip("34-move-"+tag,calm?1:3,.03f);
                Select(2);yield return Strip("34-back-"+tag,1,.03f);
                for(float t=0;t<.3f;t+=Time.unscaledDeltaTime)yield return null;
                Require(!ui.Moving,"Menu settled "+tag);
                focus=1;Draw();for(float t=0;t<.3f;t+=Time.unscaledDeltaTime)yield return null;
                Choose();Require(mode==Mode.Options&&ui.Count>10&&ui.Turned==seen+1,"A press waits for nothing "+tag);
                yield return Strip("34-press-"+tag,calm?1:6,.035f);
                for(float t=0;t<.8f;t+=Time.unscaledDeltaTime)yield return null;
                Require(!ui.Moving,"Press settled "+tag);
                Back();yield return Strip("34-return-"+tag,calm?1:4,.045f);
                for(float t=0;t<.6f;t+=Time.unscaledDeltaTime)yield return null;
                Require(mode==Mode.Pause&&!ui.Moving,"Return settled "+tag);
            }
            yield return DialFilm();
            prefs.calm=false;lively=false;state=desk;
        }
        // Pictures a set time apart. Saving one takes longer than a frame, so the clock is held.
        IEnumerator Strip(string name,int count,float step)
        {
            float began=Time.unscaledTime;
            for(int i=1;i<=count;i++){Lettering.Held=began+i*step;yield return null;yield return Shot(name+"-"+i,-1);}
            Lettering.Held=0;
        }
        IEnumerator HandsRun()
        {
            Album("Evidence-Hands-"+Screen.height);
            Debug.Log($"DOO START hands {Screen.width}x{Screen.height}");
            // Only the device under test may speak. Anything really plugged in is ignored for this run,
            // and a virtual mouse shakes throughout to prove it.
            noise=InputSystem.AddDevice<Mouse>();
            foreach(var d in InputSystem.devices)InputSystem.DisableDevice(d);
            prefs.scale=1.2f;prefs.contrast=true;Apply();Draw();keyTest=true;film=false;
            bool alone=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-veyMishaps")>=0;
            if(!alone)yield return Motion();
            yield return Mishaps();
            if(alone){Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            mode=Mode.Title;focus=0;prefs.scale=1.2f;prefs.contrast=true;Apply();Draw();
            yield return Shot("30-title");
            board=InputSystem.AddDevice<Keyboard>();hand=InputSystem.AddDevice<Mouse>();
            Require(diary==null&&Directory.GetFiles(Path.GetDirectoryName(settings),"play-log-*").Length==0,"The play log is on before anybody asked");
            ToggleDiary();Require(diary!=null,"The play log would not open");
            yield return HandsDay("mouse");
            InputSystem.RemoveDevice(hand);InputSystem.RemoveDevice(board);hand=null;
            board=InputSystem.AddDevice<Keyboard>();
            yield return HandsDay("keys");
            InputSystem.RemoveDevice(board);
            padOnly=InputSystem.AddDevice<Gamepad>();
            yield return HandsDay("pad");
            InputSystem.RemoveDevice(padOnly);padOnly=null;
            board=InputSystem.AddDevice<Keyboard>();hand=InputSystem.AddDevice<Mouse>();
            yield return MouseDuties();
            InputSystem.RemoveDevice(hand);InputSystem.RemoveDevice(board);hand=null;keyTest=false;
            // Every later screen in high contrast, then again in the usual inks.
            yield return LargeType("31-");
            prefs.contrast=false;Apply();yield return LargeType("33-");
            Debug.Log($"DOO CONTRAST weakest line {ui.Faintest:F1} to 1");
            yield return Patrol();
            Debug.Log($"DOO TEXT nothing clipped at 120 percent, smallest {smallest:F1} page pixels");
            Unfolded();
            string kept=Path.Combine(Path.GetDirectoryName(settings),diaryName);
            Require(diary!=null,"The play log stopped");CloseDiary("off");Log("place",1);
            string told=File.ReadAllText(kept);int entries=PlayLog.Check(told);
            foreach(string part in new[]{"\tscreen\t","\tchoice\t","\tgame\t","\tscene\t","\tplace\t"})Require(told.Contains(part),"The play log has no"+part.Replace('\t',' '));
            Require(told.TrimEnd().EndsWith("reason=off"),"The play log ran on after it was closed");
            Debug.Log($"DOO DIARY {entries} entries, {new FileInfo(kept).Length/1024} KiB");
            Debug.Log($"DOO MEMORY music at most {audioBus.Held/1048576} MiB, letters {ui.Sheets}, scripts {System.GC.GetTotalMemory(false)/1048576} MiB");
            Debug.Log("DOO FINISH");
            Application.Quit(failed?9:0);
        }
    }
}
