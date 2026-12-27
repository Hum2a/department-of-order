using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Veyr.Letterpress;

namespace Veyr
{
    // One delivery of pneumatic post in the middle of each shift. Skippable, never a fail
    // state, and worth at most two credits the next morning.
    public sealed partial class Session
    {
        struct Flight {public Form form;public int tray;public bool ok;public float at;}
        string[] trays,seals;
        string[] Trays=>trays??=new[]{T("tube.ceremony"),T("tube.works"),T("tube.ledger")};
        string[] Seals=>seals??=new[]{T("tube.square"),T("tube.diamond"),T("tube.bars")};
        static readonly string[] Inks={Red,"2f7f73","3b5f86"};
        TubeBook tubes;
        Rush rush;
        int rushPhase,ordersSeen;
        float formAt,flashAt=-9;
        string flash="";
        bool flashBad,praised;
        readonly List<Flight> flights=new List<Flight>();

        bool RushDue=>prefs.tube<2&&!state.Legacy&&!state.Signed&&state.Commend.Length<state.Day&&state.Cases==(state.Day==1?4:2);
        void NextFile()
        {
            if(!RushDue){Show(Mode.Card);return;}
            wire=null;grille=null;
            if(state.AtWindow){OpenGrille();return;}
            if(state.OnAir){OpenAir();return;}
            rush=new Rush(tubes.days[state.Day-1],state.Variant(907+state.Day),prefs.tube==1);
            rushPhase=0;ordersSeen=0;praised=false;flights.Clear();flashAt=-9;
            Show(Mode.Rush);speech.Cue("rush.start");Draw();
        }
        string Checkpoint=>state.Position==0?"start":state.Local==0?$"{state.Day}/opening":
            $"{state.Day}/{book.cards[state.Position-1].id}/{state.Tape[state.Position-1]}";

        void EndRush(int grade)
        {
            Log("game",state.Day,wire!=null?"broadcast":grille!=null?"window":"tube",rushPhase==0?"skipped":grade.ToString());
            state=Office.Award(state,grade).State;
            Persist(Checkpoint);
            Hush();
        }
        void ChooseRush()
        {
            if(rushPhase==0)
            {
                if(focus==1){EndRush(0);Show(Mode.Card);return;}
                rushPhase=1;formAt=Time.unscaledTime;audioBus.Pop();if(wire!=null)speech.Skip();
            }
            else if(rushPhase==2){Show(Mode.Card);return;}
            Draw();
        }
        void Announce(string text,bool bad){flash=text;flashBad=bad;flashAt=Time.unscaledTime;}

        void RushSort(int tray)
        {
            if(rush.Queue.Count==0)return;
            var form=rush.Queue[0];
            bool ok=rush.Sort(tray);
            flights.Add(new Flight {form=form,tray=tray,ok=ok,at=Time.unscaledTime});
            if(flights.Count>5)flights.RemoveAt(0);
            formAt=Time.unscaledTime;
            if(ok)
            {
                audioBus.Blip(rush.Streak);
                if(rush.Streak%5==0)Announce(rush.Streak+T("tube.in-a-row"),false);
                if(rush.Streak>=10&&!praised){praised=true;speech.Cue("rush.streak");}
            }
            else
            {
                audioBus.Buzz();Jolt(9);
                Announce(T("tube.that-was")+Trays[rush.Tray(form)],true);
            }
        }
        void RushFrame(float dt)
        {
            if(wire!=null){AirFrame(dt);return;}
            if(grille!=null){GrilleFrame(dt);return;}
            int before=rush.Queue.Count;
            bool jam=rush.Tick(dt);
            if(jam)
            {
                audioBus.Klaxon();Jolt(18);Announce(T("tube.tube-jam"),true);speech.Cue("rush.jam");
                formAt=Time.unscaledTime;
            }
            else if(rush.Queue.Count>before)
            {
                audioBus.Pop();
                if(before==0)formAt=Time.unscaledTime;
            }
            if(rush.Orders>ordersSeen){ordersSeen=rush.Orders;audioBus.Call();Jolt(5);}
            if(rush.Over)
            {
                rushPhase=2;focus=0;flights.Clear();
                EndRush(rush.Grade);
                audioBus.Slam();stampTime=Time.unscaledTime;Jolt(12);ui.Shout(rush.Grade==2?T("tube.commended"):rush.Grade==1?T("tube.accepted"):T("tube.noted"));Applaud(rush.Grade);
                speech.Cue("rush."+rush.Grade);
            }
            Draw();
        }

        void SealMark(int seal,float x,float y,float d,string ink,Vector2 pivot,float turn)
        {
            void Part(float px,float py,float w,float h,float angle=0)=>Letterpress.Turn(ui.Box(px,py,w,h,ink),pivot,turn,angle);
            void Hole(float px,float py,float w,float h,float angle=0)=>Letterpress.Turn(ui.Box(px,py,w,h,Cream),pivot,turn,angle);
            if(seal==0){Part(x,y,d,d);Hole(x+d*.24f,y+d*.24f,d*.52f,d*.52f);Part(x+d*.38f,y+d*.38f,d*.24f,d*.24f);}
            else if(seal==1){Part(x+d*.12f,y+d*.12f,d*.76f,d*.76f,45);Hole(x+d*.3f,y+d*.3f,d*.4f,d*.4f,45);}
            else for(int i=0;i<3;i++)Part(x+d*(.06f+i*.34f),y,d*.2f,d);
        }
        void Slip(Form f,float x,float y,float turn,float scale)
        {
            float w=316*scale,h=226*scale;
            var pivot=new Vector2(x+w/2,y+h/2);
            RectTransform Set(RectTransform r){Letterpress.Turn(r,pivot,turn,0);return r;}
            Set(ui.Box(x+5,y+7,w,h,"00000066"));Set(ui.Box(x,y,w,h,Cream));Set(ui.Box(x,y,w,9*scale,Inks[f.Seal]));
            SealMark(f.Seal,x+20*scale,y+34*scale,86*scale,Inks[f.Seal],pivot,turn);
            if(scale<.7f)return;
            Set(ui.Type(f.Topic,x+122*scale,y+28*scale,182*scale,54*scale,ScaleDisplay,Base,true));
            Set(ui.Type(f.Fee+T("tube.cr"),x+122*scale,y+82*scale,182*scale,40*scale,ScaleBody,f.Fee>50?Red:Base,f.Fee>50));
            Set(ui.Type(Seals[f.Seal]+T("tube.seal"),x+20*scale,y+130*scale,280*scale,26*scale,ScaleCaption,"4d5b5c",true));
            if(f.Damp){Set(ui.Box(x+20*scale,y+166*scale,128*scale,40*scale,"3d7fa0"));Set(ui.Type(T("tube.damp"),x+20*scale,y+166*scale,128*scale,40*scale,ScaleChoice,Cream,true,true));}
            if(f.Urgent){Set(ui.Box(x+168*scale,y+166*scale,128*scale,40*scale,Red));Set(ui.Type(T("tube.urgent"),x+168*scale,y+166*scale,128*scale,40*scale,ScaleChoice,Cream,true,true));}
        }

        // The three desk games share a dark room, a header and a way of being told off.
        void RushRoom(string name,bool hurry,float left)
        {
            ui.Box(-1200,-560,3680,1840,"0d0f12c8");
            ui.Poly("c4291c4c",-1200,690,2480,-200,2480,190,-1200,920);
            ui.Slip(142,24,996,56,hurry?Error:Red);
            ui.Headline(name,166,32,370,40,28,Cream);
            ui.Slab(142,85,996,9,Dim,2);ui.Slab(142,85,996*Mathf.Clamp01(left),9,hurry?Error:Red,2);
        }
        void Clock(float left,bool hurry)
        {
            ui.Slab(1036,12,98,84,hurry?Red:Cream,9,3);
            ui.Headline(Mathf.CeilToInt(left).ToString("00"),1042,24,86,60,52,Cream,0,true,3);
        }
        void Blurt(float x,float y,float w,float h)
        {
            float age=Time.unscaledTime-flashAt;
            if(age>=.9f)return;
            var pop=Vector3.one*(prefs.calm?1:1+.25f*Mathf.Pow(1-Mathf.Clamp01(age/.12f),2));
            ui.Slab(x+6,y+7,w,h,flashBad?Base:Red,12,4).localScale=pop;
            ui.Slab(x,y,w,h,flashBad?Red:Cream,12,4).localScale=pop;
            ui.Headline(flash,x+16,y+6,w-32,h-12,h*.62f,Cream,.7f,true,2).localScale=pop;
        }

        void DrawRush()
        {
            if(wire!=null){DrawAir();return;}
            if(grille!=null){DrawGrille();return;}
            if(rushPhase==0)
            {
                ui.Paper(T("tube.pneumatic-post-day",state.Day,rush.Length<50?T("tube.standard"):T("tube.relaxed")),rush.Title,
                    T("tube.the-tube-is",rush.Length),112);
                string[] keys=pad?new[]{T("tube.d-pad-left"),T("tube.d-pad-down"),T("tube.d-pad-right")}:new[]{T("tube.left")+KeyLabel(2),T("tube.down")+KeyLabel(1),T("tube.right")+KeyLabel(3)};
                for(int i=0;i<3;i++)
                {
                    float x=186+i*303;
                    ui.Slip(x+3,310,290,112,Inks[i],"fffaf0");
                    SealMark(i,x+16,330,70,Inks[i],Vector2.zero,0);
                    ui.Headline(Trays[i],x+104,322,180,42,24,Base);
                    ui.Type(keys[i],x+104,366,184,38,ScaleNumber,Inks[i],true);
                }
                ui.Type(state.Day==book.DayCount?T("tube.there-is-no"):T("tube.a-clean-run"),186,432,904,40,ScaleNumber,Teal);
                ui.Choice(T("tube.open-the-tube"),focus,186,482,902,55);
                ui.Choice(T("tube.let-malk-sort"),focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=rush.Grade;
                ui.Paper(T("tube.pneumatic-post-return"),g==2?T("tube.post-cleared"):g==1?T("tube.post-mostly-cleared"):T("tube.post-distributed"),
                    g==2?T("tube.every-form-is"):g==1?T("tube.the-trays-are"):
                    T("tube.there-are-forms"),96,true);
                ui.Type(T("tube.sorted-misfiled-best",rush.Right,rush.Wrong,rush.Best,rush.Jams),186,320,904,50,ScaleBody,Cream,true);
                ui.Type(g==0?T("tube.no-bonus-no"):state.Day==book.DayCount?T("tube.it-goes-on"):T("tube.up-to-cr",g),186,380,904,42,ScaleChoice,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?T("tube.commended"):g==1?T("tube.accepted"):T("tube.noted"));
                // End-of-round mini-scene: tidy stack (G2), crooked stack (G1), overflowing paper heap (G0).
                float sx=902,sy=320;
                ui.Box(sx,sy+100,180,10,Dim);
                if(g==2){for(int i=0;i<5;i++)ui.Box(sx+32,sy+84-i*14,116,12,i%2==0?Cream:Teal);ui.Box(sx+80,sy+14,20,86,Gold);}
                else if(g==1){for(int i=0;i<4;i++)ui.Box(sx+26+(i%2==0?12:-10),sy+84-i*16,112,13,i==3?Gold:Cream);}
                else{for(int i=0;i<6;i++){var h=ui.Box(sx+12+i*22,sy+88-(i%3)*18,64,20,i%2==0?Red:Cream);h.localRotation=Quaternion.Euler(0,0,(i%2==0?18:-22));}}
                ui.Choice(T("tube.back-to-the"),focus,186,484,902,58);
                return;
            }
            float now=Time.unscaledTime;
            bool hurry=rush.Left<9;
            int visit=state.Day>=5?2:state.Day>=3?1:0;
            RushRoom(rush.Title,hurry,rush.Left/rush.Length);
            // Brass pneumatic manifold pipes arching behind the desk from chute to all three trays.
            ui.Box(212,102,42,390,visit==2?"7a5828":"8f7344");
            ui.Box(254,442,740,22,visit==2?"7a5828":"8f7344");
            for(int t=0;t<3;t++)ui.Box(290+t*333,442,32,54,"5a4628");
            if(visit>=1){ui.Box(206,230,54,18,Dim);ui.Box(490,436,44,34,Dim);}
            if(visit>=2){ui.Slab(710,432,84,22,Red,4);ui.Box(210,330,46,16,Gold);}
            // Big round brass pressure dial with climbing needle.
            bool crowded=rush.Queue.Count>=Rush.Capacity-1;
            float fill=Mathf.Clamp01((float)rush.Queue.Count/Mathf.Max(1,Rush.Capacity));
            ui.Box(68,140,62,62,Gold);ui.Box(74,146,50,50,Base);
            ui.Box(74,196-50*fill,50,50*fill,crowded?Error:fill>.5f?Gold:Teal);
            if(hurry&&!prefs.calm){ui.Box(64,120,70,12,Error);ui.Box(58,104+Mathf.Sin(now*18)*4,18,12,Cream);}
            // Loose sheets thicken with the streak. Reduced motion leaves the air clear.
            if(!prefs.calm)
                for(int i=0;i<6+Mathf.Min(26,rush.Streak*2+rush.Jams*4);i++)
                {
                    float speed=90+i*37%140,x=(i*211%1500)-110+26*Mathf.Sin(now*1.7f+i),y=(now*speed+i*97)%900-90;
                    var leaf=ui.Box(x,y,30,40,i%5==0?"d6cbb16e":"f6e9cd3c");
                    leaf.localRotation=Quaternion.Euler(0,0,now*(40+i*13%70)+i*40);
                }
            ui.Type(T("tube.sorted",rush.Right),560,28,190,50,ScaleChoice,Cream,true);
            if(rush.Streak>1){ui.Slab(766,30,164,44,Teal,7,2);ui.Headline(T("tube.run",rush.Streak),776,36,144,32,26,Cream,0,true);}
            Clock(rush.Left,hurry);

            // The waiting tube. Brass flange, pressure gauge, height, count and colour all carry the pressure.
            bool crowded=rush.Queue.Count>=Rush.Capacity-1,worn=state.Day>=5;
            ui.Slab(146,118,158,356,worn?Gold:Line,6);
            ui.Slab(150,122,150,348,crowded?Red:Cream,5);ui.Slab(156,128,138,336,Base,5);
            for(int r=0;r<4;r++)ui.Box(152,156+r*84,146,3,worn?Gold:Dim);
            float fill=Mathf.Clamp01((float)rush.Queue.Count/Mathf.Max(1,Rush.Capacity));
            ui.Box(132,128,10,336,Dim);
            ui.Box(132,128+336*(1-fill),10,336*fill,crowded?Error:fill>.5f?Gold:Teal);
            ui.Type(crowded?T("tube.tube-full"):T("tube.tube"),156,130,138,30,ScaleLabel,crowded?Error:Gold,true,true);
            for(int i=1;i<rush.Queue.Count;i++)
            {
                float y=462-i*58;
                ui.Box(168,y,114,50,Cream);SealMark(rush.Queue[i].Seal,176,y+7,36,Inks[rush.Queue[i].Seal],Vector2.zero,0);
                ui.Type(rush.Queue[i].Topic,217,y,62,50,ScaleCaption,Base,true,true);
            }

            foreach(var flight in flights)
            {
                float u=(now-flight.at)/.24f;
                if(u>=1)continue;
                float tx=150+flight.tray*333+110;
                float fx=Mathf.Lerp(490,tx,u),fy=Mathf.Lerp(150,512,u*u);
                Slip(flight.form,fx,fy,flight.ok?(flight.tray-1)*-24*u:u*150,Mathf.Lerp(1,.35f,u));
                // Funny mistake: a jagged bite mark chunks out of a misfiled form in flight.
                if(!flight.ok)ui.Box(fx+44,fy+12,24,24,Base);
            }
            if(rush.Queue.Count>0)
            {
                float u=prefs.calm?1:Mathf.Clamp01((now-formAt)/.13f),ease=1-(1-u)*(1-u);
                Slip(rush.Queue[0],482,Mathf.Lerp(-40,150,ease),(1-ease)*16+((rush.Right+rush.Wrong)%2==0?1.6f:-1.8f),1);
            }
            // Drawn above the loose paper, because these are the rules.
            ui.Slab(836,112,300,30,Red,6,2);ui.Type(T("tube.standing-orders"),852,112,280,30,ScaleLabel,Cream,true);
            if(rush.Orders==0)ui.Type(T("tube.none-yet-trust"),842,146,296,40,ScaleNumber,Muted);
            for(int k=0;k<rush.Orders;k++)
            {
                var o=rush.Order(rush.Orders-1-k);
                bool fresh=k==0&&rush.OrderAge<3;
                float y=148+k*106;
                ui.Slab(842,y,296,98,fresh?Cream:Dim,6);ui.Slab(842,y,9,98,Inks[o.tray],6);
                ui.Type(k==0?T("tube.newest"):T("tube.still-in-force"),860,y+4,270,22,ScaleCaption,fresh?Base:Gold,true);
                ui.Type(o.text,860,y+26,270,68,ScaleChoice,fresh?Base:Cream,k==0);
            }

            Blurt(372,396,410,64);

            string[] use=pad?new[]{"<","v",">"}:new[]{"<    "+KeyLabel(2),"v    "+KeyLabel(1),KeyLabel(3)+"    >"};
            for(int i=0;i<3;i++)
            {
                float x=150+i*333;bool landed=false,bad=false;
                foreach(var f in flights)if(f.tray==i&&now-f.at<.3f){landed=true;bad=!f.ok;}
                ui.Zone(x,490,322,132);
                ui.Slab(x,490,322,132,landed?(bad?Error:Teal):Inks[i],9);ui.Slab(x+6,496,310,120,Base,9);
                ui.Box(x+18,510,80,80,Cream);SealMark(i,x+30,522,56,Inks[i],Vector2.zero,0);
                if(landed){ui.Box(x+278,498,34,34,bad?Error:Teal);ui.Type(bad?"X":"OK",x+278,498,34,34,ScaleCaption,Base,true,true);}
                ui.Headline(Trays[i],x+112,510,190,42,28,Cream);
                ui.Type(use[i],x+112,556,196,46,ScaleBody,Gold,true);
            }
        }

        // Harness. The careful run clears the post and the careless one guesses.
        IEnumerator RushRun(bool careful)
        {
            if(wire!=null){yield return AirRun(careful);yield break;}
            if(grille!=null){yield return GrilleRun(careful);yield break;}
            Require(rushPhase==0&&rush!=null,"Tube briefing");
            string own=$"{state.Day}-{(careful?"clean":"careless")}";
            bool first=filmed.Add("rush-"+(careful?"clean":"careless"));
            if(first&&careful)yield return Shot("21-tube-brief");
            Press(0);Require(rushPhase==1,"Tube open");
            if(first&&careful)yield return RushKeys();
            var guess=new System.Random(state.Day);
            float hand=0;bool shot=false;int turn=0;
            while(rushPhase==1)
            {
                RushFrame(.05f);hand+=.05f;
                if(rushPhase!=1)break;
                if(hand>(careful?.85f:1.5f)&&rush.Queue.Count>0)
                {hand=0;RushSort(careful?rush.Tray(rush.Queue[0]):guess.Next(3));}
                if(first&&!shot&&rush.Left<rush.Length*.27f){shot=true;Draw();yield return Shot("21-tube-"+own,careful?90:0);}
                if(++turn%(quickRoute?200:20)==0)yield return null;
            }
            Require(rushPhase==2&&state.Commend.Length==state.Day,"Tube return");
            Require(!careful||rush.Grade==2,"Clean run graded "+rush.Grade);
            if(first)yield return Shot("22-tube-return-"+own);
            var read=Records.Load(book,file,out _);
            Require(read!=null&&read.Commend==state.Commend&&read.Tape==state.Tape,"Tube bonus saved");
            Debug.Log($"DOO TUBE day {state.Day} {(careful?"careful":"careless")} right {rush.Right} wrong {rush.Wrong} best {rush.Best} jams {rush.Jams} grade {rush.Grade}");
            Press(0);Require(mode==Mode.Card,"Back to docket");
        }
        IEnumerator RushKeys()
        {
            var keyboard=InputSystem.AddDevice<Keyboard>();keyTest=true;
            var arrows=new[]{Key.LeftArrow,Key.DownArrow,Key.RightArrow};
            for(int i=0;i<3;i++)
            {
                while(rush.Queue.Count==0)yield return null;
                int was=rush.Right;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(i==1?prefs.keys[new[]{2,1,3}[rush.Tray(rush.Queue[0])]]:arrows[rush.Tray(rush.Queue[0])]));
                yield return null;yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
                Require(rush.Right==was+1,"Tube key "+i);
            }
            float left=rush.Left;
            Back();Require(mode==Mode.Pause,"Pause the tube");
            for(int i=0;i<20;i++)yield return null;
            Back();Require(mode==Mode.Rush&&rushPhase==1&&Mathf.Abs(rush.Left-left)<.001f,"Tube clock stops on pause");
            keyTest=false;InputSystem.RemoveDevice(keyboard);
        }
    }
}
