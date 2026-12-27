using System;
using System.IO;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session
    {
        void Show(Mode next,int index=0)
        {
            mode=next;focus=index;
            string cue=null;
            if(next==Mode.Card)cue=Current.id;
            else if(next==Mode.Stamp)cue=book.cards[state.Position-1].id+"."+state.Tape[state.Position-1];
            else if(next==Mode.Note&&title==Today.visitor&&state.Flag(book,Today.topic)<0)cue="visit."+state.Day;
            else if(next==Mode.Review&&!Outside&&state.Outcome!=Ending.Pending)cue="end."+state.Outcome;
            speech.Cue(cue);
            if(next==Mode.Card){if(Current.IsCase)audioBus.Type();else audioBus.Call();}
            if(next==Mode.Journal||next==Mode.Note||next==Mode.Review||next==Mode.Carbon)audioBus.Paper();
            bool walking=mode==Mode.Walk;
            bool stopped=mode==Mode.Pause||mode==Mode.Options||mode==Mode.Confirm||mode==Mode.Bindings;
            audioBus.paused=stopped;Time.timeScale=stopped?0:1;
            if(!testing){Cursor.lockState=walking?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!walking;}
            Draw();
        }
        void Note(string heading,string text){title=heading;body=text;Show(Mode.Note);}
        // Nothing is ever repealed. The list on the staff board only grows.
        string InForce()
        {
            var all=new System.Text.StringBuilder();
            for(int d=1;d<=state.Day;d++)all.Append(d>1?"     /     ":"").Append(Sentence(book.At(d).decree));
            return all+"\n\nNo improvement has ever been withdrawn. The form for it was improved.";
        }
        void Use()
        {
            if(!target)return;
            audioBus.Key();
            switch(target.id)
            {
                case "door":StartCoroutine(Travel(2));break;
                case "check":
                    if(state.Local==0) Show(Mode.Card);
                    else Note("Attendance registered",state.Signed?"Oren looks at your cuffs. 'Looks like they let you keep the pen.'":"Oren nods at the lift. 'Seventh floor. If it says six, wait for the extra bump.'");
                    break;
                case "back":
                    if(area==4){destination=2;StartCoroutine(Travel(3));}
                    else StartCoroutine(Travel(Today.area,true));
                    break;
                case "up":
                    if(state.Local==0){Note("Unregistered badge","Oren Malk has your badge at the check-in counter to the left of the carpet.");break;}
                    destination=4;StartCoroutine(Travel(3));break;
                case "carbon":PickSheet();break;
                case "ride":StartCoroutine(Ride());break;
                case "vale":
                    if(Current?.id=="brief"||Current?.Report==true)Show(Mode.Card);
                    else if(state.Signed)Show(Mode.Review);
                    else Note("Irena Vale","'Desk four. Straight down the carpet. If you have a question, the answer is on the other side of the page.'");
                    break;
                case "desk":
                    if(state.Signed)Show(Mode.Review);
                    else if(state.Position==1)Note("Badge locked","Introduce yourself to Irena Vale at the supervisor's booth.");
                    else NextFile();
                    break;
                case "oren":Note("Oren Malk",state.Flag(book,"copy")==1?"Malk clears a space on his shelf. \"For our joint memoirs. The first volume will be a list of corrections.\"":state.Flag(book,"copy")==0?"\"Enjoy the window. Venn said the drafts were murder on the neck.\"":target.note);break;
                case "source":
                    Note(Today.visitor,book.Encounter(state,state.Day));break;
                case "decree":Note("Public improvement "+state.Day,Today.rule+"\n\nREASON GIVEN      "+Today.reason+"\n\nIN PENCIL      "+Today.pencil);break;
                case "post":
                    if(state.Day==1)goto default;
                    Note("Improvements still in force",InForce());break;
                case "ticker":
                    if(state.Signed)Show(Mode.Review);
                    else Note(Today.title,Today.news+"\n"+Today.source+"    /    "+CityWire(state.Day));
                    break;
                default:Note(target.label,target.note);break;
            }
        }
        void Back()
        {
            notice="";
            switch(mode)
            {
                case Mode.Title:break;
                case Mode.Dossier:Show(Mode.Journal,3);break;
                case Mode.Carbon:if(fromFloor)Show(Mode.Walk);else Show(Mode.Journal,4);break;
                case Mode.Bindings:listening=-1;SavePrefs();Show(Mode.Options,8);break;
                case Mode.Journal:Show(returnTo,returnFocus);break;
                case Mode.Confirm:Show(Mode.Title);break;
                case Mode.Options:SavePrefs();Show(optionsFrom);break;
                case Mode.Pause:Show(pauseFrom,priorFocus);break;
                case Mode.Credits:Show(Mode.Review);break;
                case Mode.Note:case Mode.Review:Show(Mode.Walk);break;
                default:pauseFrom=mode;priorFocus=focus;Show(Mode.Pause);break;
            }
        }
        void Begin(bool resume)
        {
            notice="";
            state=resume?saved:new Shift(seeds[seedChoice]);
            queued=resume?"recap":"intro";staged.Clear();
            if(!resume)Persist("start");
            else if(!File.Exists(file))Persist(state.Position==0?"start":state.Local==0?$"{state.Day}/opening":$"{state.Day}/{book.cards[state.Position-1].id}/{state.Tape[state.Position-1]}");
            StartCoroutine(Travel(state.Signed||state.Local==0?Today.area:state.Local==1?2:4,state.Signed));
        }
        void Persist(string eventId)
        {
            try{Records.Save(file,state,eventId,fromBackup);saved=state;fromBackup=false;}
            catch(Exception){notice="Could not save. Check local disk space and permissions.";}
        }
        void SavePrefs()
        {
            try{Records.Write(settings,JsonUtility.ToJson(prefs));}
            catch(Exception){notice="Settings could not be written.";}
        }
        void Adjust(int d)
        {
            float Cycle(float v,float min,float max,float step)
            {
                v+=d*step;return v>max+.001f?min:v<min-.001f?max:v;
            }
            switch(focus)
            {
                case 0:prefs.low=!prefs.low;break;
                case 1:prefs.fov=Cycle(prefs.fov,55,90,5);break;
                case 2:prefs.sense=Cycle(prefs.sense,.04f,.32f,.02f);break;
                case 3:prefs.scale=Cycle(prefs.scale,.9f,1.2f,.1f);break;
                case 4:prefs.fx=Cycle(prefs.fx,0,1,.1f);break;
                case 5:prefs.room=Cycle(prefs.room,0,1,.1f);break;
                case 6:prefs.calm=!prefs.calm;break;
                case 7:prefs.contrast=!prefs.contrast;break;
                case 8:Show(Mode.Bindings);return;
                case 9:prefs.toggle=!prefs.toggle;break;
                case 10:prefs.score=Cycle(prefs.score,0,1,.05f);break;
                case 11:prefs.invert=!prefs.invert;break;
                case 12:prefs.hideHints=!prefs.hideHints;break;
                case 13:RestoreLayout(!prefs.leftHand);break;
                case 14:prefs.dialogue=Cycle(prefs.dialogue,0,1,.1f);break;
                case 15:prefs.tube=(prefs.tube+d+3)%3;break;
                default:Back();return;
            }
            Apply();Draw();
        }
        int LastPage=>state.Local==0?state.Position:state.Position-1;
        void Page(int delta){page=Mathf.Clamp(page+delta,0,LastPage);Draw();}
        void Choose()
        {
            audioBus.Key();notice="";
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
                        if(saved==null){notice="No valid local ledger.";Draw();} else Begin(true);
                    }
                    if(focus==2){optionsFrom=mode;Show(Mode.Options);}
                    if(focus==3){SelectSlot(slot%3+1);Draw();}
                    if(focus==4)Application.Quit();
                    break;
                case Mode.Confirm:if(focus==0)Back();else Begin(false);break;
                case Mode.Pause:
                    if(focus==0)Back();
                    else if(focus==1){optionsFrom=mode;Show(Mode.Options);}
                    else if(focus==2)Show(Mode.Walk);
                    else if(focus==3)ReturnTitle();
                    else Application.Quit();
                    break;
                case Mode.Dossier:Back();break;
                case Mode.Bindings:Bind();break;
                case Mode.Options:Adjust(1);break;
                case Mode.Card:
                    if(focus==Current.options.Length){Show(Mode.Walk);break;}
                    var r=Office.File(book,state,new FileDecision(Current.id,focus));
                    if(!r.Accepted){notice=r.Message;Draw();break;}
                    lastForecast=state.Preview(Current,focus);ledgerBefore=prefs.calm?null:state;
                    state=r.State;lastEvent=r.Id;reply=r.Message;
                    Persist(r.Id);if(state.Outcome!=Ending.Pending){prefs.endings|=1<<(int)state.Outcome;SavePrefs();}audioBus.Key(true);audioBus.Slam();Jolt(14);audioBus.heat=state.Tension;audioBus.ending=(int)state.Outcome;
                    quarter.Apply(state,prefs.calm,book);stampTime=Time.unscaledTime;
                    Show(Mode.Stamp);break;
                case Mode.Stamp:
                    if(state.Signed)Show(Mode.Review);
                    else if(FirstBrief&&state.Day>1&&focus==1)StartCoroutine(Travel(4));
                    else if(FirstBrief || focus==1)Show(Mode.Walk);
                    else NextFile();
                    break;
                case Mode.Rush:ChooseRush();break;
                case Mode.Note:Show(Mode.Walk);break;
                case Mode.Review:
                    if(Outside && focus==0){if(state.Day==book.DayCount)Colophon();else NextMorning();}
                    else if(!Outside&&focus==1&&state.Day>1)StartCoroutine(Travel(Today.area,true));
                    else Show(Mode.Walk);
                    break;
                case Mode.Credits:ReturnTitle();break;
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
            if(area==3) return destination==4?"07    /    Open onto Records":"G    /    Return to the lobby";
            if(state.Signed) return Outside?"Read the bulletin or open the journal":
                area==4?"Leave by the lift behind you":"Follow EXIT to the square";
            if(Outside)return state.Day==1?"Enter the Ministry across the square":DistrictName+"    /    Enter the Ministry";
            if(state.Local==0)return "Check in at counter 01 on the left";
            if(area==2)return "Take the lift beneath the gold seal";
            if(state.Position==1)return "Report to Irena Vale on the left";
            return Current.Report?"Sign with Vale or at desk 04":"Clear the docket at desk 04";
        }
        string Result()
        {
            switch(state.Street)
            {
                case District.Blackout:return "The tower goes dark. So do the shops. Your orders left the grid with no margin. The Director's office has sent down a candle and an invoice.";
                case District.Jubilee:return "The square wears Ministry red. Your standing upstairs bought a jubilee. Passengers who came for the night tram are staying for the speeches. The gates open afterwards.";
                default:return (state.Flag(book,"power")==1?"The night line has a current and a crew.":"The night line has a crew. They borrowed the current and won't say from whom.")+" The transit office puts your initials on the carriage manifest. Tonight every fare is a small vote for your promotion.";
            }
        }
        string Briefing()
        {
            if(state.Day>1)return (state.Local==0?Today.news+"  ":"")+book.Context(state);
            switch(Current.id)
            {
                case "copy":return state.Flag(book,"arrival")==1?"Malk taps his carbon of your transfer.  ":"Malk takes Venn's cup back out.  ";
                case "sable":return state.Flag(book,"power")==0?"The Director's seal crackles over the line.  ":"Somewhere upstairs a fuse clicks out.  ";
                case "report":return state.Trust>=48?"Oren has already countersigned.  ":"Oren's signature is missing.  ";
                case "loaf":return state.Flag(book,"brief")==0?"Vale has pencilled a little crown in the margin.  ":"Transit has attached a claim for breakfast rations.  ";
                case "glass":return state.Flag(book,"minutes")==0?"The second bell shakes water out of the ceiling.  ":"At eleven fifty-nine the floor starts to ripple.  ";
                case "ink":return state.Flag(book,"copy")==1?"Malk sends a note on your shared stationery.  ":"Venn's promotion form is still wet.  ";
                case "chair":return state.Flag(book,"sable")==0?"The Director encloses a tailor's card.  ":"The Director has underlined his name twice.  ";
                default:return "";
            }
        }

        void Draw()
        {
            ui.ResetPage();
            void Choices(float x,float y,float w,float h,params string[] labels)
            {for(int i=0;i<labels.Length;i++)ui.Choice(labels[i],focus,x,y+(h+6)*i,w,h);}
            string header=$"DAY   {state.Day:00}      /      {state.Clock}      /      {state.Rank.ToUpperInvariant()}       +       {state.Cases}  OF  {state.Quota}   FILED";
            var was=mode==Mode.Stamp&&ledgerBefore!=null?ledgerBefore:state;
            string scores=$"Cr   {Rolled(was.Credits,state.Credits)}       Order   {Rolled(was.Stability,state.Stability)}       Loyalty   {Rolled(was.Loyalty,state.Loyalty)}       Services   {Rolled(was.Services,state.Services)}       Heat   {Rolled(was.Tension,state.Tension)}       Trust   {Rolled(was.Trust,state.Trust)}";
            string controls=pad?"D-pad   Select       A   Confirm       B   Back":"Arrows   Select       Enter   Confirm       Esc   Back";
            switch(mode)
            {
                case Mode.Title:
                    ui.Box(-1100,-730,1597,2200,Base);ui.Box(494,-750,5,2200,Gold);
                    ui.Logo(54,63,49);ui.Type("V E Y R      /      M C C      0 4",130,66,333,43,16,Gold,true);
                    ui.Type("Department\nof Order",50,135,425,171,71,Cream,true);
                    ui.Type("Make the city slightly worse. Get promoted.",55,310,397,30,19,Gold,true);
                    if(prefs.endings!=0||prefs.carbons!=0)ui.Type($"ON RECORD     /     {Bits(prefs.endings)} of 4 endings     /     {Bits(prefs.carbons)} of 10 carbons",55,338,397,26,15,Teal,true);
                    Choices(54,368,385,46,"New campaign    <  "+seeds[seedChoice]+"  >",saved==null?"Continue   /   No file":"Continue   /   Day "+saved.Day+"   "+saved.Clock,"Settings","Switch ledger      /      "+slot+" of 3","Quit");
                    ui.Type("ARCHIVE QUARTER     /     v"+Application.version+"     /     "+revision,54,641,408,28,15,Muted,true);
                    break;
                case Mode.Walk:
                    ui.Box(26,25,528,81,Base);ui.Box(26,25,5,81,Gold);
                    ui.Type(header,48,33,488,26,15,Gold,true);
                    ui.Type(Goal(),48,60,488,37,20,Cream,true);
                    ui.Box(637,357,6,6,Cream);
                    if(target)
                    {
                        ui.Box(424,509,432,54,Base);
                        ui.Type("[ "+UseKey+" ]    "+target.Prompt,428,509,424,54,21,Gold,true,true);
                    }
                    string guide=pad?"Left stick   Walk      Right stick   Look      A   Use      Y   Journal      B   Pause":
                        $"{WalkKeys}   Walk    {KeyLabel(RunIndex)}   Run    Mouse / Arrows   Look    {UseKey}   Use    {KeyLabel(LogIndex)}   Journal    Esc   Pause    {KeyLabel(HintsIndex)}   Hide";
                    if(!prefs.hideHints){ui.Box(161,654,958,42,Base);ui.Type(guide,165,654,950,42,17,Cream,false,true);}
                    break;
                case Mode.Scene:DrawScene();break;
                case Mode.Rush:DrawRush();break;
                case Mode.Dossier:Dossier();break;
                case Mode.Bindings:BindingPage();break;
                case Mode.Options:
                    ui.Box(227,17,826,686,Base);ui.Type("PREFERENCES   /   LEFT   +   RIGHT",262,35,759,48,23,Gold,true);
                    string Yes(bool v)=>v?"On":"Off";
                    Choices(262,82,757,29,"Graphics      /      "+(prefs.low?"Low":"Medium"),"Field of view      /      "+prefs.fov,
                        "Sensitivity      /      "+prefs.sense.ToString("0.00"),"Text size      /      "+prefs.scale.ToString("P0"),
                        "Effects      /      "+prefs.fx.ToString("P0"),"Atmosphere      /      "+prefs.room.ToString("P0"),
                        "Reduced motion      /      "+Yes(prefs.calm),"High contrast      /      "+Yes(prefs.contrast),
                        "Keyboard bindings      /      Use    "+KeyLabel(UseIndex),"Sprint      /      "+(prefs.toggle?"Toggle":"Hold"),
                        "Score      /      "+prefs.score.ToString("P0"),"Invert look      /      "+Yes(prefs.invert),
                        "Walking guide      /      "+Yes(!prefs.hideHints),"Switch to "+(prefs.leftHand?"WASD":"IJKL")+" defaults",
                        "Dialogue      /      "+(prefs.dialogue<.01f?"Muted":prefs.dialogue.ToString("P0"))+(speech.Bridge?"":"     /     Wordless murmur, captions carry the words"),
                        "Desk rush      /      "+(prefs.tube==0?"Standard":prefs.tube==1?"Relaxed    Slower tube, slower speeches":"Off"),"Save and return");
                    break;
                case Mode.Confirm:
                    ui.Paper("PERSONNEL     /     REPLACEMENT","Replace the active ledger?","A new shift replaces the current checkpoint. Your preferences will be kept.");
                    Choices(186,369,902,60,"Keep current ledger","Replace and start");break;
                case Mode.Pause:
                    ui.Paper(header,"On recess",Goal());
                    Choices(186,298,902,51,"Resume","Settings",pauseFrom==Mode.Rush&&rushPhase==1?"Return to walking      /      "+(wire!=null?"the broadcast":"the delivery")+" starts again":"Return to walking","Title screen","Quit to desktop");ui.Foot(controls);break;
                case Mode.Card:
                    var c=Current;
                    bool offer=state.OfferAt(c);
                    ui.Paper(offer?header:c.IsCase?"DESK   04       /       "+header:c.speaker+"       /       "+state.Clock,c.title,Briefing()+c.body,offer?85:133);
                    if(offer)
                    {
                        ui.Box(186,282,905,40,Dim);
                        ui.Box(186,282,6,40,Gold);
                        ui.Type("BID    /    "+Today.offers[state.Bid],205,282,874,40,19,Gold,true);
                    }
                    ui.Type(scores,187,327,740,32,18,Teal,true);
                    ui.Type(Watch,939,326,153,34,16,Alarm?Error:Gold,true,true);
                    if(!c.IsCase||offer)
                    {
                        ui.Box(849,61,244,42,offer?Red:Dim);
                        ui.Type(offer?"PRIVATE  /  3 Cr":c.Report?"SIGNATURE":"DIRECT LINE",849,61,244,42,17,Cream,true,true);
                    }
                    for(int i=0;i<c.options.Length;i++)
                    {
                        var o=c.options[i];bool can=o.cost<=state.Credits && o.rank<=state.Grade;
                        string fee=offer&&state.Bid==i&&o.cost>0?"Pay "+o.cost+" first    ":"";
                        ui.Choice((o.rank==2?"DIRECTOR     /     ":o.rank==1?"COMMISSIONER     /     ":"")+o.label,focus,186,368+i*63,905,59,(can?"":o.rank>state.Grade?"RANK LOCKED    ":"OVER BUDGET    ")+fee+state.Preview(c,i),can);
                    }
                    ui.Choice(c.IsCase?"Stand up and keep this file open":"Return to the floor",focus,186,368+c.options.Length*63,905,40);
                    ui.Foot(offer?"Net effects shown.    Take rebate   +3 Cr   +2 Heat       /       Refuse   +2 Trust":state.Day>1?PatronLine+"      /      Other offices lose 1":controls+"       "+(pad?"Y":KeyLabel(LogIndex))+"   Journal"); break;
                case Mode.Stamp:
                    var chosen=state.Decision(book,state.Position-1);
                    ui.Paper(header,chosen.label,reply);
                    ui.Type(lastForecast,186,337,904,43,22,Teal,true);
                    ui.Type(scores,186,390,903,36,18,Muted);
                    if(!state.Signed&&state.OfferAt(Current))
                        ui.Type("NEXT FILE    /    "+Today.offers[state.Bid],186,424,907,38,18,Gold,true);
                    else if(Alarm&&!state.Signed)ui.Type(Liability,186,424,907,38,18,Error,true);
                    else if(state.Position>3) ui.Type("DISPATCH     /     "+state.Decision(book,state.Position-4).echo,186,424,907,38,18,Gold);
                    ui.Seal(state.Position,stampTime,prefs.calm);
                    if(FirstBrief&&state.Day>1)Choices(186,470,906,55,Goal(),"Use the staff pass    /    Go straight to Records");
                    else if(FirstBrief||state.Signed)Choices(186,470,906,55,state.Signed?"Read appraisal":Goal());
                    else Choices(186,470,906,55,Current.IsCase?"Open next case":"Take the call    /    "+Current.speaker,"Stand up");
                    break;
                case Mode.Review:Appraisal(scores);break;
                case Mode.Credits:
                    ui.Paper("DEPARTMENT OF ORDER     /     "+state.Outcome.ToString().ToUpperInvariant(),"End of the register",
                        "Veyr, its people and its offices are fictional.\nAn original production for Hum2a, made with Codex and Unity.\nOriginal geometry, writing, sound design and score.");
                    ui.Type("10 shifts     /     44 files     /     "+state.Rank+"     /     Seed "+state.Seed,186,363,904,51,23,Teal);
                    ui.Type(Afterword(),186,416,904,58,20,Gold);
                    Choices(186,484,902,55,"Return to title");break;
                case Mode.Carbon:DrawSheet();break;
                case Mode.Journal:
                    bool fresh=page==state.Position;
                    int day=fresh?state.Day:book.cards[page].Day;
                    var entry=book.At(day);
                    ui.Paper($"LEDGER   /   DAY {day:00}    /    {entry.title}    /    {state.Seed}",fresh?entry.visitor:book.cards[page].title,
                        fresh?entry.news:state.Decision(book,page).label+"\n"+state.Decision(book,page).reply,85);
                    if(!fresh)
                    {
                        var prior=Office.Replay(book,state.Seed,state.Tape.Substring(0,page),state.Legacy,
                            page==0||state.Commend==""?"":state.Commend.Substring(0,Mathf.Min(state.Commend.Length,book.cards[page-1].Day-(book.cards[page-1].Report?0:1))));
                        if(prior.Signed)prior=Office.Advance(book,prior,new StartShift(day)).State;
                        int pick=state.Tape[page]-'0';
                        int credits=Office.File(book,prior,new FileDecision(book.cards[page].id,pick)).State.Credits;
                        string reason=prior.OfferAt(book.cards[page])?(prior.Bid==pick?"ENVELOPE TAKEN":"ENVELOPE RETURNED"):"FILED";
                        ui.Type(reason+"   /   "+prior.Clock+"   /   "+prior.Credits+" Cr   >   "+credits+" Cr",186,277,900,37,17,Gold,true);
                    }
                    string witness=!fresh&&book.cards[page].id==entry.topic?entry.after:book.Encounter(state,day);
                    ui.Type(entry.visitor+"    /    "+witness,186,313,901,72,20,Teal);
                    Choices(186,388,902,31,"Previous entry","Next entry","Close ledger","Read Vale's confidential brief",state.Found==0?"Loose papers      /      none yet":$"Venn's carbons      /      {state.Sheets} of {book.DayCount}");
                    if(state.Signed && Outside)ui.Choice("Read the closing bulletin",focus,186,573,902,31);
                    ui.Foot(PatronLine+"      /      Left + Right    Browse");break;
                case Mode.Note:
                    ui.Paper("ARCHIVE   /   FIELD NOTE",title,body,285);Choices(186,493,902,59,"Close");break;
            }
            var line=speech.Caption;
            bool face=booth.Connect(line?.speaker);
            if(line!=null&&notice=="")
            {
                // The side margin holds a picture of the caller at every supported aspect.
                ui.Box(7,533,130,184,Gold);ui.Box(10,536,124,154,Base);
                if(face)ui.Picture(booth.Tube,12,538,120,144);
                else {ui.Logo(40,568,64);}
                ui.Type(face?"LINE  OPEN":"TANNOY",10,690,124,26,14,Base,true,true);
                ui.Box(141,666,998,51,Base);ui.Box(141,666,9,51,Gold);
                ui.Type(line.speaker.ToUpperInvariant(),167,667,173,49,16,Gold,true);
                ui.Type(line.text,345,667,668,49,19,Cream,true);
                if(!playing)ui.Type(pad?"X   Skip":KeyLabel(SkipIndex)+"   Skip",1017,667,108,49,15,Muted,true,true);
            }
            if(notice!=""){ui.Box(193,663,894,48,Red);ui.Type(notice,200,663,880,48,19,Cream,true,true);}
        }
    }
}
