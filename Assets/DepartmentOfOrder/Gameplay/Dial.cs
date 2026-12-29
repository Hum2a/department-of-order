using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // The stat wheel and the little paper icons. Both live on their own layers over the page, so they can move
    // while the page itself is left alone.
    public sealed partial class Session
    {
        const int WheelIndex=9;
        static readonly string[] measures={"effect.credits","effect.order","effect.loyalty","effect.services","effect.heat","effect.trust"};
        Icons iconSet;
        Icons IconSet=>iconSet??=Icons.Load();
        StatWheel dial;
        StatWheel DialOf=>dial??=new StatWheel(IconSet,i=>i==0?T("wheel.credits"):T(measures[i]));

        // A change waiting for its moment. Until then the wheel still shows how things were.
        Shift weighed;
        WheelReason weighing;
        float weighAfter,weighAt;
        bool weighSeen;
        void Weigh(Shift before,WheelReason reason,float after)
        {
            if(testing&&!lively)return;
            weighed=before;weighing=reason;weighAfter=after;weighSeen=false;
        }
        // Leaving the page settles whatever was still moving on it.
        void SettleDial(){dial?.Finish();if(weighSeen)weighed=null;}

        bool DialPage=>mode==Mode.Card||mode==Mode.Stamp||mode==Mode.Journal||(mode==Mode.Review&&!FinaleReview);
        Vector2 DialHome=>mode==Mode.Walk?new Vector2(1216,68):mode==Mode.Card?new Vector2(1154,522):new Vector2(1154,300);
        bool Large=>mode!=Mode.Walk||DialOf.Busy;
        int dialRegion=-1;
        float dialNext;
        void DrawDial()
        {
            dialRegion=-1;
            if(bare||(!DialPage&&mode!=Mode.Walk))return;
            if(weighed!=null&&!weighSeen){weighSeen=true;weighAt=Lettering.Now+weighAfter;}
            dialRegion=ui.Live(PaintDial);PoseDial();
        }
        void PaintDial(Letterpress l)
        {
            var at=DialHome;var shown=weighed??state;
            if(!Large){DialOf.Badge(l,shown,at.x,at.y);return;}
            ChoiceImpact? impact=null;bool locked=false;
            if(mode==Mode.Card&&weighed==null&&focus<Current.options.Length)
            {
                var o=Current.options[focus];impact=state.Impact(Current,focus);locked=o.cost>state.Credits||o.rank>state.Grade;
            }
            DialOf.Dial(l,shown,at.x,at.y,1,impact,locked);
            string word=DialOf.Word;
            if(word!="")DialOf.Stamp(l,T(StampId(word)),at.x,at.y);
            else if(mode!=Mode.Walk)
            {
                l.Slab(at.x+56,at.y+124,58,26,Red,4,1);
                l.Headline(pad?"RB":KeyLabel(WheelIndex),at.x+58,at.y+125,54,24,13,Cream,0,true);
            }
        }
        // Thrown out over the page, held there while the figures change, then dropped back where it lives.
        void PoseDial()
        {
            var sheet=ui.Region(dialRegion);if(!sheet)return;
            Vector2 home=DialHome,at=home;float size=1,lean=Large?-3:0;
            bool walking=mode==Mode.Walk;
            if(DialOf.Busy)
            {
                var f=DialOf.Frame;float rest=walking?.36f:1;
                if(ui.still){size=1;if(walking)at=new Vector2(1150,150);}
                else
                {
                    bool small=DialOf.Playing.News==WheelNews.Small;
                    float t=DialOf.Elapsed,u=DialOf.Progress;
                    float rise=1-Mathf.Pow(1-Mathf.Clamp01(t/.13f),3),fall=Mathf.SmoothStep(0,1,(u-.76f)/.24f),k=rise*(1-fall);
                    if(small&&!walking)k*=.3f;
                    at=Vector2.Lerp(home,walking?new Vector2(1010,270):new Vector2(820,350),k)+new Vector2(f.OffsetX,f.OffsetY);
                    size=Mathf.Lerp(rest,walking?1.3f:1.62f,k)*f.Scale;lean=f.RotationDeg;
                }
            }
            var turn=Quaternion.Euler(0,0,-lean);
            Vector3 from=new Vector3(home.x-640,360-home.y),to=new Vector3(at.x-640,360-at.y);
            sheet.localScale=new Vector3(size,size,1);sheet.localRotation=turn;sheet.anchoredPosition=to-turn*(from*size);
        }

        // A small animated icon on a scrap of cream paper, so it reads on any colour of page.
        struct Pin {public string id;public float x,y,size;public int row;}
        readonly List<Pin> pins=new List<Pin>();
        int pinRegion=-1,pinRow=-1;
        float pinsAt=-9,pinHit=-9,pinNext;
        (Mode,int,int,UnityEngine.Object) pinned;
        void PinUp(string id,float x,float y,float size,int row=-1)
        {
            if(id!=null)pins.Add(new Pin{id=id,x=x+ui.across,y=y,size=size,row=row});
        }
        void PinRows(float right,float y,float pitch,float size,params string[] ids)
        {
            for(int i=0;i<ids.Length;i++)PinUp(ids[i],right-size,y+pitch*i,size,i);
        }
        void DrawPins()
        {
            pinRegion=-1;if(bare||pins.Count==0)return;
            var now=(mode,mode==Mode.Walk?0:state.Position,mode==Mode.Rush?rushPhase:0,mode==Mode.Walk?target:null as UnityEngine.Object);
            if(!now.Equals(pinned)){pinned=now;pinsAt=Lettering.Now;pinRow=focus;}
            else if(pinRow!=focus){pinRow=focus;pinHit=Lettering.Now;}
            pinRegion=ui.Live(PaintPins);
        }
        void PaintPins(Letterpress l)
        {
            float now=Lettering.Now;l.bake=true;
            for(int i=0;i<pins.Count;i++)
            {
                var p=pins[i];
                // Slapped on once the line under it has stopped.
                float t=l.still?1:Mathf.Clamp01((now-pinsAt-.2f-.03f*Mathf.Max(0,p.row))/.16f);
                if(t<=0)continue;
                float s=p.size*(1+.5f*(1-t)*(1-t)-.12f*Mathf.Sin(t*Mathf.PI)),x=p.x+(p.size-s)/2,y=p.y+(p.size-s)/2;
                l.Slab(x+3,y+4,s,s,Base,s*.05f,i%2==0?-2:2);
                l.Slab(x,y,s,s,Cream,s*.05f,i%2==0?-2:2);
                bool chosen=p.row<0||p.row==focus,hit=p.row>=0&&p.row==focus&&now-pinHit<.36f;
                IconSet.Draw(l,p.id,x+s*.08f,y+s*.08f,s*.84f,hit?IconMode.Hit:chosen?IconMode.Idle:IconMode.Still,hit?now-pinHit:-1);
            }
            l.bake=false;
        }

        void DialClock()
        {
            if(testing&&!lively)return;
            float now=Lettering.Now;
            if(weighed!=null&&weighSeen&&now>=weighAt&&!ui.Shouting)
            {
                var before=weighed;weighed=null;
                DialOf.Play(before,state,weighing,prefs.calm);
                dialNext=0;dialMoving=true;
            }
            if(dialMoving)
            {
                using var cost=Frames.Mark("wheel");
                while(DialOf.Cue(out var cue))Sound(cue);
                bool over=!DialOf.Busy;
                if(over||now>=dialNext){dialNext=now+.03f;ui.UpdateLive(dialRegion,PaintDial);}
                PoseDial();
                if(over){DialOf.Finish();dialMoving=false;}
            }
            if(ui.still)return;
            // Cut paper moves in jerks, twelve to the second. It is also a good deal less work.
            if(!dialMoving&&dialRegion>=0&&mode!=Mode.Walk&&now>=dialNext&&!ui.Moving)
            {
                bool bad=false;for(int i=0;i<6;i++)bad|=WheelPlan.InTrouble(i,WheelPlan.RawValue(state,i));
                dialNext=now+1/12f;
                if(bad){using var cost=Frames.Mark("wheel");ui.UpdateLive(dialRegion,PaintDial);}
            }
            if(pinRegion>=0&&now>=pinNext)
            {
                bool quick=now-pinsAt<.7f||now-pinHit<.4f;pinNext=now+(quick?1/40f:1/12f);
                using var cost=Frames.Mark("icons");ui.UpdateLive(pinRegion,PaintPins);
            }
        }
        bool dialMoving;
        // Measuring runs only: the same game without the wheel or the icons, to see what they cost.
        readonly bool bare=Array.IndexOf(Environment.GetCommandLineArgs(),"-veyBare")>=0;
        // In the order of WheelShow.StampWords.
        static readonly string[] stampIds={
            "wheel.stamp-0","wheel.stamp-1","wheel.stamp-2","wheel.stamp-3","wheel.stamp-4","wheel.stamp-5","wheel.stamp-6","wheel.stamp-7",
            "wheel.stamp-8","wheel.stamp-9","wheel.stamp-10","wheel.stamp-11","wheel.stamp-12","wheel.stamp-13","wheel.stamp-14","wheel.stamp-15",
            "wheel.stamp-16","wheel.stamp-17","wheel.stamp-18","wheel.stamp-19","wheel.stamp-20","wheel.stamp-21","wheel.stamp-22","wheel.stamp-23",
            "wheel.stamp-24","wheel.stamp-25","wheel.stamp-26","wheel.stamp-27"};
        // Three for each measure: in trouble, getting by, and suspiciously well.
        static readonly string[] lineIds={
            "wheel.line-0-0","wheel.line-0-1","wheel.line-0-2","wheel.line-1-0","wheel.line-1-1","wheel.line-1-2",
            "wheel.line-2-0","wheel.line-2-1","wheel.line-2-2","wheel.line-3-0","wheel.line-3-1","wheel.line-3-2",
            "wheel.line-4-0","wheel.line-4-1","wheel.line-4-2","wheel.line-5-0","wheel.line-5-1","wheel.line-5-2"};
        static string StampId(string word)=>stampIds[Array.IndexOf(WheelShow.StampWords,word)];
        static string LineId(int i,int value)=>lineIds[i*3+WheelPlan.TierFor(i,value)];
        void Sound(WheelShow.Cue cue)
        {
            switch(cue.Name)
            {
                case "slap":audioBus.Slap();break;
                case "tick":int d=DialOf.Playing.Deltas[cue.Spoke];audioBus.Tally(cue.Spoke==4?d<0:d>0);break;
                case "tear":audioBus.Buzz();break;
                case "plaster":audioBus.Pop();break;
                case "settle":audioBus.Key();break;
            }
        }

        string PromptIcon(string id)
        {
            switch(id)
            {
                case "ride":case "up":return "play-lift";
                case "door":case "back":return "play-exit";
                case "carbon":return "play-carbon";
                case "oren":case "source":return "play-talk";
                case "check":case "vale":return "play-case";
                case "desk":return state.Signed||Current==null||Current.IsCase?"play-case":"play-call";
                case "decree":case "post":case "ticker":return "play-journal";
                default:return null;
            }
        }
        string JobIcon=>wire!=null?"job-broadcast":grille!=null?"job-window":"job-tube";
        string RankIcon=>state.Grade==2?"rank-director":state.Grade==1?"rank-commissioner":"rank-clerk";

        // The whole dial, with what each figure means in practice.
        Mode dialFrom;
        int dialFocus;
        void OpenDial()
        {
            if(mode==Mode.Wheel){CloseDial();return;}
            dialFrom=mode;dialFocus=focus;way=1;audioBus.Paper();
            if(mode==Mode.Walk)Show(Mode.Wheel);
            // The page underneath keeps its voice and its place.
            else{SettleDial();mode=Mode.Wheel;focus=0;Draw();}
        }
        void CloseDial()
        {
            way=-1;audioBus.Slap();
            if(dialFrom==Mode.Walk)Show(Mode.Walk);
            else{mode=dialFrom;focus=dialFocus;Draw();}
            way=1;
        }
        void DialSheet()
        {
            ui.Backdrop();
            ui.Sheet(48,42,1184,636);
            ui.Slab(40,58,1010,56,Red,9,3);ui.Slab(46,52,1010,56,Base,9,3);
            ui.Headline(T("wheel.title",state.Day,RankName(state.Grade)),86,60,900,40,28,Cream,.6f);
            DialOf.Dial(ui,state,322,376,1.86f);
            var dawn=Before(state.Position-state.Local);
            for(int i=0;i<6;i++)
            {
                float y=130+62*i;int value=WheelPlan.RawValue(state,i),change=value-WheelPlan.RawValue(dawn,i);bool bad=WheelPlan.InTrouble(i,value);
                ui.Slab(590,y,606,56,i%2==0?"eadfc2":"f3e8cd",4);
                ui.Slab(590,y,8,56,bad?Red:"3f9c88",4);
                PinUp(WheelPlan.IconIds[i],608,y+6,44);
                ui.Headline(i==0?T("wheel.credits"):T(measures[i]),668,y+4,190,26,17,Base);
                ui.Headline(value.ToString(),850,y+4,60,26,20,bad?Red:Base,0,true);
                if(change!=0)ui.Type(T("wheel.since",(change>0?"+":"")+change),914,y+3,160,26,ScaleCaption,(i==4?change<0:change>0)?Teal:Error,true);
                if(bad){ui.Slab(1080,y+4,106,24,Red,4,1);ui.Type(T("wheel.trouble"),1082,y+4,102,24,ScaleCaption,Cream,true,true);}
                ui.Type(T(LineId(i,value)),668,y+29,520,25,ScaleLabel,Base);
            }
            string[] keys={"patron.ceremony","patron.works","patron.ledger"},marks={"patron-ceremony","patron-works","patron-ledger"};
            int[] worth={state.Ceremony,state.Works,state.Ledger};
            for(int i=0;i<3;i++)
            {
                float x=590+204*i;
                ui.Slab(x,512,196,54,Base,5,1);PinUp(marks[i],x+8,517,44);
                ui.Type(T(keys[i]),x+56,514,100,50,ScaleLabel,Cream,true);ui.Headline(worth[i].ToString(),x+155,514,38,50,16,Gold,0,true);
            }
            PinUp(RankIcon,1080,44,72);
            ui.Choice(T("flow.close"),focus,590,582,606,50);
        }

        // Real filings, a night, a promotion and reduced motion, photographed as they happen.
        System.Collections.IEnumerator DialFilm()
        {
            lively=true;prefs.calm=false;speech.Skip();notice="";
            System.Collections.IEnumerator Film(string name,params float[] at)
            {
                float began=Lettering.Now;
                foreach(float t in at)
                {
                    // The clock is walked up to each moment, so nothing on the way is skipped.
                    for(float now=Mathf.Max(began,Lettering.Now);now<began+t;now+=.03f){Lettering.Held=now;yield return null;}
                    yield return Shot(name+"-"+Mathf.RoundToInt(t*100).ToString("000"),-1);
                }
                Lettering.Held=0;
            }
            System.Collections.IEnumerator Settle(){for(float t=0;t<.8f;t+=Time.unscaledDeltaTime)yield return null;}
            void Desk(int n){state=Office.Replay(book,391,week.Substring(0,n));if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;weighed=null;focus=0;Show(Mode.Card);}
            Desk(2);yield return Settle();yield return Shot("50-dial-card");
            Choose();Require(mode==Mode.Stamp&&weighed!=null,"A filing is weighed");
            yield return Film("50-dial-filed",.3f,.66f,.8f,1.0f,1.3f,1.7f,2.1f);
            Require(weighed==null&&!DialOf.Busy,"The wheel came to rest");
            // A press in the middle of it all goes straight on.
            Desk(20);yield return Settle();Choose();for(float t=0;t<.8f;t+=Time.unscaledDeltaTime)yield return null;
            Require(DialOf.Busy,"Wheel moving");NextFile();yield return null;Require(!DialOf.Busy&&weighed==null,"A press settles the wheel");
            Desk(30);yield return Settle();yield return Shot("50-dial-card-later");
            var was=state;state=Office.Replay(book,391,week.Substring(0,book.Start(3)));
            var after=Office.Advance(book,state,new StartShift(3)).State;
            was=state;state=after;weighed=null;Show(Mode.Walk);yield return Settle();yield return Shot("50-dial-badge");
            Weigh(was,WheelReason.Morning,.1f);Draw();yield return Film("50-dial-morning",.4f,.9f,1.5f,2.1f);
            state=was;Show(Mode.Walk);state=after;Weigh(was,WheelReason.Promotion,.1f);Draw();yield return Film("50-dial-promotion",.25f,.7f);
            weighed=null;SettleDial();
            OpenDial();Require(mode==Mode.Wheel,"Full wheel opens");yield return Settle();yield return Shot("50-dial-full");
            Back();Require(mode==Mode.Walk,"Full wheel closes");
            prefs.calm=true;Desk(2);Choose();yield return Film("50-dial-calm",.5f);
            for(float t=0;t<1.2f;t+=Time.unscaledDeltaTime)yield return null;
            Require(!DialOf.Busy&&weighed==null,"Reduced motion comes to rest");
            weighed=null;SettleDial();prefs.calm=false;Apply();
            // The pen crossing a page, the same words in every setting, and a line being spoken.
            int Card(string id)=>Array.FindIndex(book.cards,c=>c.id==id);
            Desk(2);yield return Settle();Desk(1);yield return Film("51-ink-card",.24f,.32f,.4f,.7f);
            Require(ui.Marks.Find(Current.body).Length==2,"Marks on the page");
            prefs.ink=1;Apply();Draw();yield return Settle();yield return Shot("51-ink-plain");
            prefs.ink=2;Apply();Draw();yield return Settle();yield return Shot("51-ink-off");
            prefs.ink=0;prefs.contrast=true;prefs.scale=1.2f;Apply();Draw();yield return Settle();yield return Shot("51-ink-contrast");
            prefs.contrast=false;prefs.scale=1;Apply();
            foreach(string id in new[]{"loaf","bill","margin"}){Desk(Card(id));yield return Settle();yield return Shot("51-ink-"+id);}
            Desk(2);speech.Cue("copy");Draw();yield return Settle();yield return Shot("51-ink-caption");speech.Skip();
            Show(Mode.Walk);Note(T("flow.public-improvement")+2,book.At(2).rule+T("flow.reason-given")+book.At(2).reason);yield return Settle();yield return Shot("51-ink-note");
            optionsFrom=Mode.Walk;Show(Mode.Options);focus=InkRow;Draw();yield return Settle();yield return Shot("51-ink-settings");
            Require(InkLetters.Strays==0,"Marked letters stand on their own words, "+InkLetters.Strays+" astray");
            // Every page with a face or a mess beside it, and faces caught in the act.
            Desk(1);yield return Settle();yield return Shot("52-face-call");
            Choose();yield return Settle();while(ui.Shouting||DialOf.Busy||weighed!=null)yield return null;yield return Shot("52-face-answered");
            for(int i=0;i<3;i++){Desk(new[]{3,12,25}[i]);if(!Current.IsCase)Desk(new[]{4,13,26}[i]);yield return Settle();if(i==0)yield return Shot("52-face-case");Choose();yield return Film("52-face-filed-"+i,.35f);while(ui.Shouting||DialOf.Busy||weighed!=null)yield return null;yield return Settle();yield return Shot("52-face-filed-"+i+"-after");}
            Desk(2);
            foreach(var m in new[]{Mode.Pause,Mode.Dossier,Mode.Carbon,Mode.Journal,Mode.Honours,Mode.Confirm,Mode.Options,Mode.Bindings,Mode.Credits})
            {
                sheet=0;page=state.Position;if(m==Mode.Honours)OpenHonours();else Show(m);
                yield return Settle();yield return Shot("52-face-"+m.ToString().ToLowerInvariant());
            }
            for(int i=0;i<form.pages.Length;i++){sheet=i;Show(Mode.Form,2);yield return Settle();yield return Shot("52-face-form-"+i);}
            sheet=0;Note("Irena Vale",T("flow.desk-four-straight"));yield return Settle();yield return Shot("52-face-note");
            Desk(1);speech.Cue("copy");Draw();yield return Settle();
            for(int i=0;i<4;i++){for(float t=0;t<.12f;t+=Time.unscaledDeltaTime)yield return null;yield return Shot("52-face-talk-"+i,-1);}
            speech.Skip();
            // Honours dropping in over the street and over a page, then hanging in the case.
            merits=new AchievementRecord();prefs.endings=0;Desk(1);Show(Mode.Walk);yield return Settle();
            Merit(null);Require(Merits.Earned.Length>0&&File.Exists(HonoursFile),"First honour kept");
            yield return Film("53-award-walk",.04f);Require(slip!=null,"First honour announced");
            yield return Film("53-award-walk",.12f,.6f);
            for(float t=0;t<4;t+=Time.unscaledDeltaTime)yield return null;Require(slip==null,"The announcement leaves");
            Desk(2);yield return Settle();awards.Add(new[]{"commissioner","post-commended","first-carbon","empty-tin"});
            for(float t=0;t<.8f;t+=Time.unscaledDeltaTime)yield return null;yield return Shot("53-award-many");
            for(float t=0;t<4;t+=Time.unscaledDeltaTime)yield return null;
            OpenHonours();for(int i=0;i<Citations.All.Length;i++)if(i%3!=1)honours.Add(Citations.All[i].id);
            focus=11;Draw();yield return Settle();yield return Shot("53-award-case");focus=13;Draw();yield return Settle();yield return Shot("53-award-case-not");
            Show(Mode.Walk);
        }
    }
}
