using System;
using System.IO;
using UnityEngine;
using static Veyr.Letterpress;
using Gesture=Veyr.PlayerHandsPlan.Action;

namespace Veyr
{
    public sealed partial class Session
    {
        void Show(Mode next,int index=0)
        {
            if(next==Mode.Walk&&openFinaleAfterScene){openFinaleAfterScene=false;next=Mode.Review;index=0;}
            SettleDial();
            var before=mode;mode=next;focus=index;Reach(Gesture.None,false);
            if(next==Mode.Review&&FinaleReview)FinaleEnter();
            string cue=null;
            if(next==Mode.Card)cue=Current.id;
            else if(next==Mode.Stamp)cue=book.cards[state.Position-1].id+"."+state.Tape[state.Position-1];
            else if(next==Mode.Note&&title==Today.visitor&&state.Flag(book,Today.topic)<0)cue="visit."+state.Day;
            else if(next==Mode.Review&&!Outside&&state.Outcome!=Ending.Pending)cue="end."+state.Outcome;
            speech.Cue(cue);
            if(next==Mode.Card){if(Current.IsCase)audioBus.Type();else audioBus.Call();}
            if(next==Mode.Journal||next==Mode.Note||next==Mode.Review||next==Mode.Carbon)audioBus.Paper();
            bool walking=mode==Mode.Walk;
            bool stopped=mode==Mode.Pause||mode==Mode.Options||mode==Mode.Confirm||mode==Mode.Bindings||mode==Mode.Screen;
            audioBus.paused=stopped;Time.timeScale=stopped?0:1;
            if(announcer){if(stopped)announcer.Pause();else if(mode==Mode.Rush)announcer.UnPause();else Hush();}
            if(!testing){Cursor.lockState=walking?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!walking;}
            Draw();LogScreen();
            if(next==Mode.Stamp)Reach(Gesture.Stamp,true);
            else if(next==Mode.Card&&!Current.IsCase&&(before==Mode.Walk||before==Mode.Stamp||before==Mode.Rush))Reach(Gesture.Telephone,true);
        }
        void Note(string heading,string text){title=heading;body=text;Show(Mode.Note);}
        // Nothing is ever repealed. The list on the staff board only grows.
        string InForce()
        {
            var all=new System.Text.StringBuilder();
            for(int d=1;d<=state.Day;d++)all.Append(d>1?"     /     ":"").Append(Sentence(book.At(d).decree));
            return all+T("flow.no-improvement-has");
        }
        void Use()
        {
            if(!target)return;
            audioBus.Key();
            var gesture=PlayerHandsPlan.ForTarget(target.id,area);
            if(target.id=="up"&&state.Local==0||target.id=="check"&&state.Local>0)gesture=Gesture.None;
            bool rings=target.id=="desk";
            switch(target.id)
            {
                case "door":StartCoroutine(Travel(2));break;
                case "check":
                    if(state.Local==0) Show(Mode.Card);
                    else Note(T("flow.attendance-registered"),state.Signed?T("flow.oren-looks-at"):T("flow.oren-nods-at"));
                    break;
                case "back":
                    if(area==4){destination=2;StartCoroutine(Travel(3));}
                    else StartCoroutine(Travel(Today.area,true));
                    break;
                case "up":
                    if(state.Local==0){Note(T("flow.unregistered-badge"),T("flow.oren-malk-has"));break;}
                    destination=4;StartCoroutine(Travel(3));break;
                case "carbon":PickSheet();break;
                case "ride":StartCoroutine(Ride());break;
                case "vale":
                    if(Current?.id=="brief"||Current?.Report==true)Show(Mode.Card);
                    else if(state.Signed)Show(Mode.Review);
                    else Note(T("flow.irena-vale"),T("flow.desk-four-straight"));
                    break;
                case "desk":
                    if(state.Signed)Show(Mode.Review);
                    else if(state.Position==1)Note(T("flow.badge-locked"),T("flow.introduce-yourself-to"));
                    else NextFile();
                    break;
                case "oren":Note(T("flow.oren-malk"),state.Flag(book,"copy")==1?T("flow.malk-clears-a"):state.Flag(book,"copy")==0?T("flow.enjoy-the-window"):target.note);break;
                case "source":
                    Note(Today.visitor,book.Encounter(state,state.Day));break;
                case "decree":Note(T("flow.public-improvement")+state.Day,Today.rule+T("flow.reason-given")+Today.reason+T("flow.in-pencil")+Today.pencil);break;
                case "post":
                    if(state.Day==1){Note(target.label,target.note+"\n"+T("flow.improvements-still-in")+":  "+InForce());break;}
                    Note(T("flow.improvements-still-in"),InForce());break;
                case "ticker":
                    if(state.Signed)Show(Mode.Review);
                    else Note(Today.title,Today.news+"\n"+Today.source+"    /    "+CityWire(state.Day));
                    break;
                default:Note(target.label,target.note);break;
            }
            // The desk rings for itself. Everything else is a hand on the thing in front of you.
            if(!rings||mode!=Mode.Card)Reach(gesture,mode!=Mode.Walk);
        }
        void Back()
        {
            notice="";way=mode==Mode.Walk||mode==Mode.Card||mode==Mode.Rush?1:-1;
            switch(mode)
            {
                case Mode.Title:break;
                case Mode.Wheel:CloseDial();break;
                case Mode.Dossier:Show(Mode.Journal,3);break;
                case Mode.Carbon:if(fromFloor)Show(Mode.Walk);else Show(Mode.Journal,4);break;
                case Mode.Bindings:listening=-1;SavePrefs();Show(Mode.Options,BindingsRow);break;
                case Mode.Journal:Show(returnTo,returnFocus);break;
                case Mode.Confirm:Show(Mode.Title);break;
                case Mode.Screen:if(Trying){ReturnScreen();break;}SavePrefs();Show(Mode.Options,ScreenRow);break;
                case Mode.Options:SavePrefs();Log("comfort",TextSize,OnOff(prefs.contrast),OnOff(prefs.calm));Show(optionsFrom);break;
                case Mode.Pause:Show(pauseFrom,priorFocus);break;
                case Mode.Credits:Show(Mode.Review);break;
                case Mode.Form:Show(formFrom,formRow);break;
                case Mode.Honours:Show(Mode.Title,HonoursRow);break;
                case Mode.Review:if(FinaleBack())break;Show(Mode.Walk);break;
                case Mode.Note:Show(Mode.Walk);break;
                default:pauseFrom=mode;priorFocus=focus;Show(Mode.Pause);break;
            }
            way=1;
        }
        void Begin(bool resume)
        {
            FinishSave();
            notice="";weighed=null;
            state=resume?saved:new Shift(seeds[seedChoice]);
            queued=resume?"recap":"intro";staged.Clear();
            if(!resume)Persist("start");
            else if(!File.Exists(file))Persist(state.Position==0?"start":state.Local==0?$"{state.Day}/opening":$"{state.Day}/{book.cards[state.Position-1].id}/{state.Tape[state.Position-1]}");
            if(resume)Merit(null,true);
            StartCoroutine(Travel(state.Signed||state.Local==0?Today.area:state.Local==1?2:4,state.Signed));
        }
        void Persist(string eventId)
        {
            using var cost=Frames.Mark("save");
            FinishSave();
            string path=file;bool keep=fromBackup;filed=state;filedAs=eventId;
            if(testing&&!lively)
            {
                try{Records.Save(path,filed,eventId,keep);Filed(null);}
                catch(Exception e){Filed(e);}
                return;
            }
            // A disk can take several frames to answer. The words are settled now and written elsewhere.
            string words=Records.Text(filed,eventId);
            writing=System.Threading.Tasks.Task.Run(()=>Records.Write(path,words,keep));
        }
        System.Threading.Tasks.Task writing;
        Shift filed;
        string filedAs;
        void Filed(Exception fault)
        {
            if(fault==null){saved=filed;fromBackup=false;unsaved=null;}
            else{unsaved=filedAs;retryAt=Time.unscaledTime+3;}
        }
        // One at a time and in order. Leaving, or opening another ledger, waits for the last.
        void FinishSave()
        {
            if(writing==null)return;
            var last=writing;writing=null;
            try{last.Wait();Filed(null);}catch(Exception e){Filed(e);}
        }
        void SaveClock()
        {
            if(writing==null||!writing.IsCompleted)return;
            bool was=unsaved!=null;FinishSave();if(was!=(unsaved!=null))Draw();
        }
        // A checkpoint the disk refused. It stays on every page, and is tried again, until it is written.
        string unsaved;
        float retryAt;
        void RetrySave()
        {
            if(unsaved==null||writing!=null||state==null||Time.unscaledTime<retryAt)return;
            Persist(unsaved);if(unsaved==null)Draw();
        }
        void SavePrefs()
        {
            using var cost=Frames.Mark("settings");
            try{Records.Write(settings,JsonUtility.ToJson(prefs));}
            catch(Exception){notice=T("flow.settings-could-not");}
        }
        // Settings rows that other code needs to find.
        const int InkRow=9,BindingsRow=13,MotionRow=15,DiaryRow=19;
        void Adjust(int d)
        {
            float Cycle(float v,float min,float max,float step)
            {
                v+=d*step;return v>max+.001f?min:v<min-.001f?max:v;
            }
            switch(focus)
            {
                // PICTURE (0-4)
                case 0:prefs.low=!prefs.low;break;
                case 1:prefs.fov=Cycle(prefs.fov,55,90,5);break;
                case 2:prefs.scale=Cycle(prefs.scale,.9f,1.2f,.1f);break;
                case 3:prefs.contrast=!prefs.contrast;break;
                case ScreenRow:OpenScreen();return;
                // SOUND (5-8)
                case 5:prefs.score=Cycle(prefs.score,0,1,.05f);break;
                case 6:prefs.fx=Cycle(prefs.fx,0,1,.1f);break;
                case 7:prefs.room=Cycle(prefs.room,0,1,.1f);break;
                case 8:prefs.dialogue=Cycle(prefs.dialogue,0,1,.1f);break;
                // READING (9)
                case InkRow:prefs.ink=(prefs.ink+d+3)%3;break;
                // CONTROLS (10-14)
                case 10:prefs.sense=Cycle(prefs.sense,.04f,.32f,.02f);break;
                case 11:prefs.invert=!prefs.invert;break;
                case 12:prefs.toggle=!prefs.toggle;break;
                case BindingsRow:Show(Mode.Bindings);return;
                case 14:RestoreLayout(!prefs.leftHand);break;
                // COMFORT (15-17)
                case MotionRow:prefs.calm=!prefs.calm;break;
                case 16:prefs.hideHints=!prefs.hideHints;break;
                case 17:prefs.hideHands=!prefs.hideHands;break;
                // GAME (18-19)
                case 18:prefs.tube=(prefs.tube+d+3)%3;break;
                case DiaryRow:ToggleDiary();break;
                default:Back();return;
            }
            Apply();Draw();
        }
        int LastPage=>state.Local==0?state.Position:state.Position-1;
        // Which way the next page is thrown. Back is the other way.
        int way=1;
        void Page(int delta){page=Mathf.Clamp(page+delta,0,LastPage);way=delta<0?-1:1;Draw();way=1;}
        void Choose()
        {
            audioBus.Slap();ui.Press();notice="";
            switch(mode)
            {
                case Mode.Title:
                    if(focus==0)
                    {
                        if(saved!=null||File.Exists(file)||File.Exists(file+".bak")) Show(Mode.Confirm);
                        else Begin(false);
                    }
                    if(focus==1 && mode==Mode.Title && !busy)
                    {
                        if(saved==null){notice=T("flow.no-valid-local");Draw();} else Begin(true);
                    }
                    if(focus==2){optionsFrom=mode;Show(Mode.Options);}
                    if(focus==3){SelectSlot(slot%3+1);Draw();}
                    if(focus==4)OpenForm();
                    else if(focus==HonoursRow)OpenHonours();
                    else if(focus==6)Application.Quit();
                    break;
                case Mode.Honours:if(focus==Citations.All.Length)Back();break;
                case Mode.Confirm:if(focus==0)Back();else Begin(false);break;
                case Mode.Pause:
                    if(focus==0)Back();
                    else if(focus==1){optionsFrom=mode;Show(Mode.Options);}
                    else if(focus==2)Show(Mode.Walk);
                    else if(focus==3)ReturnTitle();
                    else Application.Quit();
                    break;
                case Mode.Dossier:case Mode.Wheel:Back();break;
                case Mode.Bindings:Bind();break;
                case Mode.Options:Adjust(1);break;
                case Mode.Screen:AdjustScreen(1);break;
                case Mode.Card:
                    if(focus==Current.options.Length){Show(Mode.Walk);break;}
                    var r=Office.File(book,state,new FileDecision(Current.id,focus));
                    if(!r.Accepted){notice=T(r.Message);Draw();break;}
                    lastForecast=state.Preview(Current,focus,words);var had=state;bool bought=state.OfferAt(Current)&&state.Bid==focus;
                    LogChoice(Current.id,state.Day,focus);
                    state=r.State;lastEvent=r.Id;if(state.Outcome!=Ending.Pending)Log("ending",state.Outcome);
                    reply=r.Aside==null?r.Message:r.Message+T(r.Aside);
                    Persist(r.Id);if(state.Outcome!=Ending.Pending){prefs.endings|=1<<(int)state.Outcome;SavePrefs();}Merit(had);audioBus.Key(true);audioBus.Slam();Jolt(14);audioBus.heat=state.Tension;
                    stampTime=Time.unscaledTime;Weigh(had,bought?WheelReason.Envelope:WheelReason.Filed,prefs.calm?.1f:.5f);
                    Show(Mode.Stamp);StartCoroutine(Consequence());ui.Shout(Outcry(state.Position));break;
                case Mode.Stamp:
                    if(state.Signed)Show(Mode.Review);
                    else if(FirstBrief&&state.Day>1&&focus==1)StartCoroutine(Travel(4));
                    else if(FirstBrief || focus==1)Show(Mode.Walk);
                    else NextFile();
                    break;
                case Mode.Rush:ChooseRush();break;
                case Mode.Note:Show(Mode.Walk);break;
                case Mode.Review:
                    if(FinaleReview){FinaleChoose();break;}
                    if(Outside && focus==0){if(state.Day==book.DayCount)Colophon();else NextMorning();}
                    else if(!Outside&&focus==1&&state.Day>1)StartCoroutine(Travel(Today.area,true));
                    else Show(Mode.Walk);
                    break;
                case Mode.Credits:if(focus==1)OpenForm();else ReturnTitle();break;
                case Mode.Form:if(focus==2)Back();else TurnForm(focus==0?1:-1);break;
                case Mode.Carbon:if(focus==2)Back();else TurnSheet(focus==0?-1:1);break;
                case Mode.Journal:
                    if(focus==2)Back();
                    else if(focus==3)Show(Mode.Dossier);
                    else if(focus==4){fromFloor=false;sheet=state.Day-1;Show(Mode.Carbon,2);}
                    else if(focus==5)Show(Mode.Review);
                    else Page(focus==0?-1:1);
                    break;
            }
        }

        string Goal()
        {
            if(area==3) return destination==4?T("flow.07-open-onto"):T("flow.g-return-to");
            if(state.Signed) return Outside?T("flow.read-the-bulletin"):
                area==4?T("flow.leave-by-the"):T("flow.follow-exit-to");
            if(Outside)return state.Day==1?T("flow.enter-the-ministry"):DistrictName+T("flow.enter-the-ministry-2");
            if(state.Local==0)return T("flow.check-in-at");
            if(area==2)return T("flow.take-the-lift");
            if(state.Position==1)return T("flow.report-to-irena");
            return Current.Report?T("flow.sign-with-vale"):T("flow.clear-the-docket");
        }
        string Result()
        {
            switch(state.Street)
            {
                case District.Blackout:return T("flow.the-tower-goes");
                case District.Jubilee:return T("flow.the-square-wears");
                default:return (state.Flag(book,"power")==1?T("flow.the-night-line"):T("flow.the-night-line-has"))+T("flow.the-transit-office");
            }
        }
        string Briefing()
        {
            if(state.Day>1)return (state.Local==0?Today.news+"  ":"")+book.Context(state);
            switch(Current.id)
            {
                case "copy":return state.Flag(book,"arrival")==1?T("flow.malk-taps-his"):T("flow.malk-takes-venns");
                case "sable":return state.Flag(book,"power")==0?T("flow.the-directors-seal"):T("flow.somewhere-upstairs-a");
                case "report":return state.Trust>=(state.Balanced?52:48)?T("flow.oren-has-already"):T("flow.orens-signature-is");
                case "loaf":return state.Flag(book,"brief")==0?T("flow.vale-has-pencilled"):T("flow.transit-has-attached");
                case "glass":return state.Flag(book,"minutes")==0?T("flow.the-second-bell"):T("flow.at-eleven-fifty");
                case "ink":return state.Flag(book,"copy")==1?T("flow.malk-sends-a"):T("flow.venns-promotion-form");
                case "chair":return state.Flag(book,"sable")==0?T("flow.the-director-encloses"):T("flow.the-director-has");
                default:return "";
            }
        }

        // What the Ministry says out loud while the stamp is still coming down.
        string Outcry(int n)
        {
            switch(n%6)
            {
                case 0:return T("flow.shout-no-refunds");
                case 1:return T("flow.shout-so-ordered");
                case 2:return T("flow.shout-worse-but-tidy");
                case 3:return T("flow.shout-rules-are-rules");
                case 4:return T("flow.shout-not-our-fault");
                default:return T("flow.shout-tough-luck");
            }
        }

        Pictures pictures;
        Letterheads letterheads;
        UnityEngine.Object prompted;
        float promptedAt=-9;
        // The ledger as it stood just before one of its files was opened.
        Shift Before(int page)
        {
            var prior=Office.Replay(book,state.Seed,state.Tape.Substring(0,page),state.Legacy,
                page==0||state.Commend==""?"":state.Commend.Substring(0,Mathf.Min(state.Commend.Length,book.cards[page-1].Day-(book.cards[page-1].Report?0:1))),state.Biscuits,state.Earlier,state.Balanced);
            return prior.Signed?Office.Advance(book,prior,new StartShift(prior.Day+1)).State:prior;
        }
        void Draw()
        {
            using var cost=Frames.Mark("draw");
            ui.still=prefs.calm||(testing&&!lively);
            bool room=mode==Mode.Walk||mode==Mode.Scene;
            // Walking about, the same strip stays up whatever has been filed.
            bool turned=ui.Enter(room?-1-(int)mode:(int)mode*1000003+(mode==Mode.Rush?rushPhase:0)*7919+state.Position*131+page*17+sheet,way,room);
            ui.ResetPage();
            if(turned&&!room)audioBus.Sweep(way);
            void Choices(float x,float y,float w,float h,params string[] labels)
            {for(int i=0;i<labels.Length;i++)ui.Choice(labels[i],focus,x,y+(h+6)*i,w,h);}
            string header=T("flow.day-of-filed",state.Day,state.Clock,RankName(state.Grade).ToUpperInvariant(),state.Cases,state.Quota);
            pins.Clear();faces.Clear();dialRegion=pinRegion=dressRegion=-1;
            string controls=pad?T("flow.d-pad-select"):T("flow.arrows-select-enter");
            switch(mode)
            {
                case Mode.Title:
                    ui.Poly(Cream,-1200,-600,826,-600,298,1400,-1200,1400);
                    ui.Poly(Red,-1200,-600,816,-600,288,1400,-1200,1400);
                    ui.Poly(Base,-1200,-600,782,-600,254,1400,-1200,1400);
                    ui.Dots(-170,-60,620,330,19,"c4291c66");
                    ui.Logo(54,40,54,Red,Base);ui.Type("V E Y R      /      M C C      0 4",130,46,333,43,ScaleCaption,Cream,true);
                    ui.Poly(Red,-1200,262,604,166,592,212,-1200,322);
                    ui.Headline(T("flow.department-of-order"),50,116,516,176,74,Cream,1,false,3,Red);
                    ui.Slab(40,304,452,32,Cream,6,2);
                    ui.Type(T("flow.make-the-city"),58,304,420,32,ScaleNumber,Base,true);
                    if(prefs.endings!=0||prefs.carbons!=0)ui.Type(T("flow.on-record-of",Bits(prefs.endings),Bits(prefs.carbons)),58,339,397,26,ScaleCaption,Teal,true);
                    for(int i=0;i<7;i++)
                    {
                        string[] tLabels={T("flow.new-campaign")+seeds[seedChoice]+"  >",saved==null?T("flow.continue-no-file"):T("flow.continue-day")+saved.Day+"   "+saved.Clock,T("flow.settings"),T("flow.switch-ledger")+slot+T("flow.of-3"),T("flow.who-is-responsible"),T("honours.petty-honours"),T("flow.quit")};
                        ui.Choice(tLabels[i],focus,54,368+38.5f*i,392,35);
                    }
                    PinRows(47,369,38.5f,32,"menu-new","menu-continue","menu-settings","menu-ledger","menu-credits","menu-honours","menu-quit");
                    ui.Type(T("flow.archive-quarter-v")+Application.version+"     /     "+revision,54,641,408,28,ScaleCaption,Muted,true);
                    break;
                case Mode.Walk:
                    ui.Slip(30,40,532,60);
                    ui.Slab(38,18,474,30,Red,6,1);
                    ui.Type(header,54,18,448,30,ScaleCaption,Cream,true);
                    ui.Type(Goal(),54,51,494,46,ScaleChoice,Cream,true);
                    ui.Box(637,357,6,6,Cream).localRotation=Quaternion.Euler(0,0,45);
                    if(target!=prompted){prompted=target;promptedAt=Time.unscaledTime;}
                    if(target)
                    {
                        int first=ui.Mark;
                        ui.Slip(404,509,472,54);
                        ui.Slab(396,502,62,60,Cream,7,2);
                        ui.Headline(UseKey,402,514,50,36,30,Red,0,true);
                        ui.Type(target.Prompt,476,509,388,54,ScaleChoice,Cream,true);
                        ui.Slide(first,0,54,promptedAt,.15f);
                        PinUp(PromptIcon(target.id),850,498,66);
                    }
                    string guide=pad?T("flow.left-stick-walk"):
                        T("flow.walk-run-mouse",WalkKeys,KeyLabel(RunIndex),UseKey,KeyLabel(LogIndex),KeyLabel(HintsIndex),KeyLabel(WheelIndex));
                    if(!prefs.hideHints){ui.Slip(161,654,958,42);ui.Type(guide,165,654,950,42,ScaleLabel,Cream,false,true);}
                    break;
                case Mode.Scene:DrawScene();break;
                case Mode.Rush:DrawRush();break;
                case Mode.Dossier:Dossier();break;
                case Mode.Bindings:BindingPage();break;
                case Mode.Screen:ScreenPage();break;
                case Mode.Options:
                    ui.Backdrop();ui.Slab(113,26,1066,668,Red,14);ui.Slab(107,20,1066,668,Base,14);
                    ui.Headline(T("flow.preferences-left-right"),148,38,980,44,32,Cream,.6f);
                    string Yes(bool v)=>v?T("flow.on"):T("flow.off");
                    void Group(string icon,string name,float gx,float gy,float gw)
                    {
                        ui.Slab(gx,gy,gw,26,Red,6,1);
                        ui.Type(name,gx+14,gy,gw-24,26,ScaleCaption,Cream,true);
                        PinUp(icon,gx+gw-52,gy-9,38);
                    }
                    // Left column: PICTURE + SOUND + READING
                    Group("set-screen",T("flow.group-picture"),148,96,474);
                    ui.Choice(T("flow.graphics")+(prefs.low?T("flow.low"):T("flow.medium")),focus,148,128,474,40);
                    ui.Choice(T("flow.field-of-view")+prefs.fov,focus,148,170,474,40);
                    ui.Choice(T("flow.text-size")+prefs.scale.ToString("P0"),focus,148,212,474,40);
                    ui.Choice(T("flow.high-contrast")+Yes(prefs.contrast),focus,148,254,474,40);
                    ui.Choice(T("screen.row")+KindName(prefs.display),focus,148,296,474,40);
                    Group("set-sound",T("flow.group-sound"),148,343,474);
                    ui.Choice(T("flow.score")+prefs.score.ToString("P0"),focus,148,374,474,40);
                    ui.Choice(T("flow.effects")+prefs.fx.ToString("P0"),focus,148,416,474,40);
                    ui.Choice(T("flow.atmosphere")+prefs.room.ToString("P0"),focus,148,458,474,40);
                    ui.Choice(T("flow.dialogue")+(prefs.dialogue<.01f?T("flow.muted"):prefs.dialogue.ToString("P0")),focus,148,500,474,40);
                    Group("play-journal",T("flow.group-reading"),148,546,474);
                    ui.Choice(T("flow.highlights")+(prefs.ink==0?T("flow.ink-full"):prefs.ink==1?T("flow.ink-plain"):T("flow.off")),focus,148,577,474,40);
                    // Right column: CONTROLS + COMFORT + GAME
                    Group("set-controls",T("flow.group-controls"),654,96,474);
                    ui.Choice(T("flow.sensitivity")+prefs.sense.ToString("0.00"),focus,654,128,474,40);
                    ui.Choice(T("flow.invert-look")+Yes(prefs.invert),focus,654,170,474,40);
                    ui.Choice(T("flow.sprint")+(prefs.toggle?T("flow.toggle"):T("flow.hold")),focus,654,212,474,40);
                    ui.Choice(T("flow.keyboard-bindings-use")+KeyLabel(UseIndex),focus,654,254,474,40);
                    ui.Choice(T("flow.switch-to")+(prefs.leftHand?T("flow.wasd"):T("flow.ijkl"))+T("flow.defaults"),focus,654,296,474,40);
                    Group("set-comfort",T("flow.group-comfort"),654,343,474);
                    ui.Choice(T("flow.reduced-motion")+Yes(prefs.calm),focus,654,374,474,40);
                    ui.Choice(T("flow.walking-guide")+Yes(!prefs.hideHints),focus,654,416,474,40);
                    ui.Choice(T("flow.your-hands")+Yes(!prefs.hideHands),focus,654,458,474,40);
                    Group("menu-settings",T("flow.group-game"),654,504,474);
                    ui.Choice(T("flow.desk-rush")+(prefs.tube==0?T("flow.standard"):prefs.tube==1?T("flow.relaxed-slower-tube"):T("flow.off")),focus,654,535,474,40);
                    ui.Choice(T("flow.play-log")+Yes(diary!=null),focus,654,577,474,40);
                    // Save & return across the bottom (40px tall so it uses poster letters)
                    ui.Choice(T("flow.save-and-return"),focus,148,624,980,40);
                    break;
                case Mode.Confirm:
                    ui.Paper(T("flow.personnel-replacement"),T("flow.replace-the-active"),T("flow.a-new-shift"));PinUp("sign-warn",1010,46,58);
                    Choices(186,369,902,60,T("flow.keep-current-ledger"),T("flow.replace-and-start"));break;
                case Mode.Pause:
                    ui.Paper(header,T("flow.on-recess"),Goal());
                    Choices(186,298,902,51,T("flow.resume"),T("flow.settings"),pauseFrom==Mode.Rush&&rushPhase==1?T("flow.return-to-walking")+(wire!=null?T("flow.the-broadcast"):grille!=null?T("flow.the-window"):T("flow.the-delivery"))+T("flow.starts-again"):T("flow.return-to-walking-2"),T("flow.title-screen"),T("flow.quit-to-desktop"));PinRows(1082,302,57,43,"menu-continue","menu-settings","play-exit","menu-ledger","menu-quit");ui.Foot(controls);break;
                case Mode.Card:
                    var c=Current;
                    bool offer=state.OfferAt(c);
                    if(pictures==null)pictures=Pictures.Load();
                    bool hasPic=pictures.TryGet(c.id,out var cardPic);
                    const float sx=-96;
                    ui.Paper(offer?header:c.IsCase?T("flow.desk-04")+header:c.speaker+"       /       "+state.Clock,c.title,Briefing()+c.body,offer?85:Watch==""?160:133,false,sx,902);
                    PinUp(offer?"play-envelope":c.IsCase?"play-case":"play-call",824+sx,58,44);
                    if(hasPic)pictures.Draw(ui,cardPic,false,-1,prefs.calm);
                    else{ui.across=sx;(letterheads??=Letterheads.Load()).Draw(ui,c.id);ui.across=0;}
                    if(offer)
                    {
                        ui.Slab(182+sx,282,906,40,Base,6);
                        ui.Slab(182+sx,282,8,40,Gold,6);
                        ui.Type(T("flow.bid")+Today.offers[state.Bid],205+sx,282,874,40,ScaleNumber,Gold,true);
                    }
                    if(Watch!=""){ui.Slab(938+sx,325,152,36,Alarm?Red:Gold,6,2);ui.Type(Watch,942+sx,325,144,36,ScaleCaption,Cream,true,true);}
                    if(!c.IsCase||offer)
                    {
                        ui.Slab(849+sx,61,244,42,offer?Red:Base,8,2);
                        ui.Type(offer?T("flow.private-3-cr"):c.Report?T("flow.signature"):T("flow.direct-line"),849+sx,61,244,42,ScaleLabel,Cream,true,true);
                    }
                    for(int i=0;i<c.options.Length;i++)
                    {
                        var o=c.options[i];bool can=o.cost<=state.Credits && o.rank<=state.Grade;
                        int grant=offer&&state.Bid==i?3:0;
                        var d=state.Impact(c,i);
                        var chips=new System.Collections.Generic.List<StatChip>(6);
                        void Add(string name,int v,bool invert=false){if(v!=0)chips.Add(new StatChip(name+" "+(v>0?"+":"")+v,invert?v<0:v>0,Mathf.Abs(v)>=5));}
                        if(grant>0)chips.Add(new StatChip(T("flow.rebate-chip"),true,false,true));
                        Add(T("effect.credits"),d.Credits);
                        Add(T("effect.order"),d.Stability);
                        Add(T("effect.loyalty"),d.Loyalty);
                        Add(T("effect.services"),d.Services);
                        Add(T("effect.heat"),d.Tension,true);
                        Add(T("effect.trust"),d.Trust);
                        if(o.patron>0)Add(T(o.patron==1?"patron.ceremony":o.patron==2?"patron.works":"patron.ledger"),o.patron==1?d.Ceremony:o.patron==2?d.Works:d.Ledger);
                        string lead=(can?"":o.rank>state.Grade?T("flow.rank-locked").Trim():T("flow.over-budget").Trim());
                        if(lead.Length==0&&offer&&state.Bid==i&&o.cost>0)lead=(T("flow.pay")+o.cost+T("flow.first")).Trim();
                        ui.ChoiceChips((o.rank==2?T("flow.director"):o.rank==1?T("flow.commissioner"):"")+o.label,focus,186+sx,368+i*63,905,59,chips,lead,can);
                        if(!can)PinUp("sign-locked",1040+sx,376+i*63,42,i);
                    }
                    ui.Choice(c.IsCase?T("flow.stand-up-and"):T("flow.return-to-the"),focus,186+sx,368+c.options.Length*63,905,40);
                    ui.Foot(offer?T("flow.net-effects-shown"):state.Day>1?PatronLine+T("flow.other-offices-lose"):controls+"       "+(pad?"Y":KeyLabel(LogIndex))+T("flow.journal"));
                    break;
                case Mode.Stamp:
                    ui.across=-96;
                    var chosen=state.Decision(book,state.Position-1);
                    if(pictures==null)pictures=Pictures.Load();
                    var stampedCard=book.cards[state.Position-1];
                    int stampedPick=state.Tape[state.Position-1]-'0';
                    bool hasStampedPic=pictures.TryGet(stampedCard.id,out var stampedPic);
                    // A filed picture takes the right half down to y 450. Only the reply and forecast fold beside it;
                    // the ledger, the dispatch and the choices keep the whole page underneath.
                    float column=hasStampedPic?436:904,noteY=hasStampedPic?470:396,choiceY=hasStampedPic?524:456;
                    ui.Paper(header,chosen.label,reply,hasStampedPic?178:143,true,0,hasStampedPic?436:902);
                    ui.Type(hasStampedPic?Letterpress.Fold(lastForecast,26):lastForecast,186,hasStampedPic?374:337,column,hasStampedPic?78:43,ScaleChoice,Teal,true);
                    if(!state.Signed&&state.OfferAt(Current))
                        ui.Type(T("flow.next-file")+Today.offers[state.Bid],186,noteY,907,38,ScaleNumber,Gold,true);
                    else if(Alarm&&!state.Signed)ui.Type(Liability,186,noteY,907,38,ScaleNumber,Error,true);
                    else if(book.Dispatch(state)!="")ui.Type(T("flow.dispatch")+book.Dispatch(state),186,noteY,907,38,ScaleNumber,Gold);
                    ui.Seal(state.Position,stampTime,prefs.calm);
                    if(hasStampedPic)pictures.Draw(ui,stampedPic,true,stampedPick,prefs.calm);
                    else (letterheads??=Letterheads.Load()).Draw(ui,stampedCard.id);
                    if(FirstBrief&&state.Day>1)Choices(186,choiceY,906,55,Goal(),T("flow.use-the-staff"));
                    else if(FirstBrief||state.Signed)Choices(186,choiceY,906,55,state.Signed?T("flow.read-appraisal"):Goal());
                    else Choices(186,choiceY,906,55,Current.IsCase?T("flow.open-next-case"):T("flow.take-the-call")+Current.speaker,T("flow.stand-up"));
                    if(FirstBrief&&state.Day>1)PinRows(1086,choiceY+5,61,45,"play-exit","play-lift");
                    else if(FirstBrief||state.Signed)PinRows(1086,choiceY+5,61,45,state.Signed?"play-journal":"play-exit");
                    else PinRows(1086,choiceY+5,61,45,Current.IsCase?"play-case":"play-call","play-exit");
                    break;
                case Mode.Review:if(FinaleReview)DrawFinalePage();else Appraisal();break;
                case Mode.Credits:
                    ui.Paper(T("flow.department-of-order-2",EndingName(state.Outcome).ToUpperInvariant()),T("flow.end-of-the"),
                        T("flow.veyr-its-people"));
                    ui.Type(T("flow.10-shifts-44",RankName(state.Grade),state.Seed),186,363,904,51,ScaleBody,Teal);
                    ui.Type(Afterword(),186,416,904,58,ScaleChoice,Gold);
                    Choices(186,484,902,50,T("flow.return-to-title"),T("flow.who-is-responsible"));break;
                case Mode.Wheel:DialSheet();break;
                case Mode.Form:DrawForm();break;
                case Mode.Honours:DrawHonours();break;
                case Mode.Carbon:DrawSheet();break;
                case Mode.Journal:
                    ui.across=-96;PinUp("play-journal",824,58,44);
                    bool fresh=page==state.Position;
                    int day=fresh?state.Day:book.cards[page].Day;
                    var entry=book.At(day);
                    ui.Paper(T("flow.ledger-day",day,entry.title,state.Seed),fresh?entry.visitor:book.cards[page].title,
                        fresh?entry.news:state.Decision(book,page).label+"\n"+state.Decision(book,page).reply,85);
                    if(!fresh)
                    {
                        var prior=Before(page);
                        int pick=state.Tape[page]-'0';
                        int credits=Office.File(book,prior,new FileDecision(book.cards[page].id,pick)).State.Credits;
                        string reason=prior.OfferAt(book.cards[page])?(prior.Bid==pick?T("flow.envelope-taken"):T("flow.envelope-returned")):T("flow.filed");
                        ui.Type(reason+"   /   "+prior.Clock+"   /   "+prior.Credits+T("flow.cr")+credits+T("flow.cr-2"),186,277,900,37,ScaleLabel,Gold,true);
                    }
                    string witness=!fresh&&book.cards[page].id==entry.topic?entry.after:book.Encounter(state,day);
                    ui.Type(entry.visitor+"    /    "+witness,186,313,901,72,ScaleChoice,Teal);
                    Choices(186,388,902,31,T("flow.previous-entry"),T("flow.next-entry"),T("flow.close-ledger"),T("flow.read-vales-confidential"),state.Found==0?T("flow.loose-papers-none"):T("flow.venns-carbons-of",state.Sheets,book.DayCount));
                    if(state.Signed && Outside)ui.Choice(T("flow.read-the-closing"),focus,186,573,902,31);
                    ui.Foot(PatronLine+T("flow.left-right-browse"));break;
                case Mode.Note:
                    float by=ui.Memo(T("flow.archive-field-note"),title,body);
                    float nw=body.Length<=160?760:body.Length<=320?880:996;
                    float nx=(1280-nw)/2f+38;
                    ui.Choice(T("flow.close"),focus,nx,by,nw-82,54);break;
            }
            ui.across=0;
            if(mode==Mode.Rush&&rushPhase==0)PinUp(JobIcon,1010,46,58);
            DrawPins();DrawDial();SeatFaces();
            // The caller moves to the clear side of a page that has been pushed over.
            bool aside=DialPage&&mode!=Mode.Card;
            var line=speech.Caption;
            if(line!=null&&speech.Passing){if(notice=="")DrawMutter(line);line=null;}
            bool face=booth.Connect(line?.speaker);
            TelephoneMood(speech.Finished?null:line);
            if(line!=null&&notice=="")
            {
                // The side margin holds a picture of the caller at every supported aspect.
                if(aside)ui.across=1134;
                ui.Slab(4,529,138,190,Red,5,3);ui.Box(10,536,124,154,Base);
                if(face)ui.Picture(booth.Tube,12,538,120,144);
                else if(!bare&&FaceOf(line.speaker)!=null)Sit(line.speaker=="Veyr Radio"?"radio":FaceOf(line.speaker),11+ui.across,538,121,tilt:0);
                else ui.Logo(40,568,64,Red,Base);
                ui.Type(face?T("flow.line-open"):T("flow.tannoy"),10,690,124,26,ScaleCaption,Cream,true,true);
                if(aside)ui.across=-20;
                ui.Slab(156,661,986,55,Cream,8);ui.Slab(152,664,986,51,Base,8);
                ui.Slab(148,658,186,46,Red,8,2);
                ui.Headline(line.speaker,164,664,156,34,20,Cream,0,true);
                ui.Type(line.text,350,665,663,49,ScaleNumber,Cream,true);
                if(!playing)ui.Type(pad?T("flow.x-skip"):KeyLabel(SkipIndex)+T("flow.skip"),1017,667,108,49,ScaleCaption,Muted,true,true);
                ui.across=0;
            }
            DrawFaces();DrawSlip();
            if(unsaved!=null){ui.Slip(300,3,680,34,Cream,Red);ui.Type(T("flow.could-not-save"),306,3,668,34,ScaleCaption,Cream,true,true);}
            if(notice!=""){ui.Slip(193,663,894,48,Cream,Red);ui.Type(notice,200,663,880,48,ScaleNumber,Cream,true,true);}
        }
    }
}
