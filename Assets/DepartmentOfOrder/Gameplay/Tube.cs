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
        static readonly string[] Trays={"CEREMONY","WORKS","LEDGER"};
        static readonly string[] Seals={"SQUARE","DIAMOND","BARS"};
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
            wire=null;
            if(state.OnAir){OpenAir();return;}
            rush=new Rush(tubes.days[state.Day-1],state.Variant(907+state.Day),prefs.tube==1);
            rushPhase=0;ordersSeen=0;praised=false;flights.Clear();flashAt=-9;
            Show(Mode.Rush);speech.Cue("rush.start");Draw();
        }
        string Checkpoint=>state.Position==0?"start":state.Local==0?$"{state.Day}/opening":
            $"{state.Day}/{book.cards[state.Position-1].id}/{state.Tape[state.Position-1]}";

        void EndRush(int grade)
        {
            state=Office.Award(state,grade).State;
            Persist(Checkpoint);
            audioBus.rush=0;Hush();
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
                if(rush.Streak%5==0)Announce(rush.Streak+"  IN  A  ROW",false);
                if(rush.Streak>=10&&!praised){praised=true;speech.Cue("rush.streak");}
            }
            else
            {
                audioBus.Buzz();Jolt(9);
                Announce("THAT  WAS  "+Trays[rush.Tray(form)],true);
            }
        }
        void RushFrame(float dt)
        {
            if(wire!=null){AirFrame(dt);return;}
            int before=rush.Queue.Count;
            bool jam=rush.Tick(dt);
            if(jam)
            {
                audioBus.Klaxon();Jolt(18);Announce("TUBE  JAM",true);speech.Cue("rush.jam");
                formAt=Time.unscaledTime;
            }
            else if(rush.Queue.Count>before)
            {
                audioBus.Pop();
                if(before==0)formAt=Time.unscaledTime;
            }
            if(rush.Orders>ordersSeen){ordersSeen=rush.Orders;audioBus.Call();Jolt(5);}
            audioBus.rush=rush.Left<9?2:1;
            if(rush.Over)
            {
                rushPhase=2;focus=0;flights.Clear();
                EndRush(rush.Grade);
                audioBus.Slam();stampTime=Time.unscaledTime;Jolt(12);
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
            Set(ui.Type(f.Topic,x+122*scale,y+28*scale,182*scale,54*scale,38,Base,true));
            Set(ui.Type(f.Fee+"  Cr",x+122*scale,y+82*scale,182*scale,40*scale,27,f.Fee>50?Red:Base,f.Fee>50));
            Set(ui.Type(Seals[f.Seal]+"   SEAL",x+20*scale,y+130*scale,280*scale,26*scale,16,"4d5b5c",true));
            if(f.Damp){Set(ui.Box(x+20*scale,y+166*scale,128*scale,40*scale,"3d7fa0"));Set(ui.Type("DAMP",x+20*scale,y+166*scale,128*scale,40*scale,22,Cream,true,true));}
            if(f.Urgent){Set(ui.Box(x+168*scale,y+166*scale,128*scale,40*scale,Red));Set(ui.Type("URGENT",x+168*scale,y+166*scale,128*scale,40*scale,22,Cream,true,true));}
        }

        void DrawRush()
        {
            if(wire!=null){DrawAir();return;}
            if(rushPhase==0)
            {
                ui.Paper($"PNEUMATIC POST     /     DAY {state.Day:00}     /     {(rush.Length<50?"STANDARD":"RELAXED")}",rush.Title,
                    $"The tube is about to empty itself onto your desk for {rush.Length:0} seconds. The seal on each form decides its tray, until someone sends an order. The newest order wins.",112);
                string[] keys=pad?new[]{"D-pad left","D-pad down","D-pad right"}:new[]{"Left   /   "+KeyLabel(2),"Down   /   "+KeyLabel(1),"Right   /   "+KeyLabel(3)};
                for(int i=0;i<3;i++)
                {
                    float x=186+i*303;
                    ui.Box(x,312,296,112,Cream);
                    SealMark(i,x+16,330,70,Inks[i],Vector2.zero,0);
                    ui.Type(Trays[i],x+104,322,184,42,24,Base,true);
                    ui.Type(keys[i],x+104,366,184,38,19,Inks[i],true);
                }
                ui.Type(state.Day==book.DayCount?"There is no tomorrow to pay you in. Malk would still like to see it done properly.":"A clean run is worth up to 2 Cr tomorrow morning, a useful one 1. The purse never holds more than 14.",186,432,904,40,18,Teal);
                ui.Choice("Open the tube",focus,186,482,902,55);
                ui.Choice("Let Malk sort it      /      no bonus",focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=rush.Grade;
                ui.Paper("PNEUMATIC POST     /     RETURN",g==2?"Post cleared":g==1?"Post mostly cleared":"Post distributed",
                    g==2?"Every form is somewhere it can be denied. The other desks have stopped to stare.":g==1?"The trays are full and only a few of them are arguing. Malk calls it a personal best and doesn't say whose.":
                    "There are forms in the lamp. The Ministry will call this decentralisation.",96);
                ui.Type($"Sorted   {rush.Right}          Misfiled   {rush.Wrong}          Best run   {rush.Best}          Jams   {rush.Jams}",186,320,904,50,24,Cream,true);
                ui.Type(g==0?"No bonus. No penalty either.":state.Day==book.DayCount?"It goes on your record. There is no tomorrow to spend it in.":$"Up to {g} Cr more in tomorrow's grant. The purse never holds more than 14.",186,380,904,42,22,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?"COMMENDED":g==1?"ACCEPTED":"NOTED");
                ui.Choice("Back to the docket",focus,186,484,902,58);
                return;
            }
            float now=Time.unscaledTime;
            ui.Box(-1200,-560,3680,1840,"081219c4");
            // Loose sheets thicken with the streak. Reduced motion leaves the air clear.
            if(!prefs.calm)
                for(int i=0;i<6+Mathf.Min(26,rush.Streak*2+rush.Jams*4);i++)
                {
                    float speed=90+i*37%140,x=(i*211%1500)-110+26*Mathf.Sin(now*1.7f+i),y=(now*speed+i*97)%900-90;
                    var leaf=ui.Box(x,y,30,40,i%5==0?"d6cbb16e":"f6e9cd3c");
                    leaf.localRotation=Quaternion.Euler(0,0,now*(40+i*13%70)+i*40);
                }
            bool hurry=rush.Left<9;
            ui.Box(142,24,996,58,Base);ui.Box(142,24,9,58,hurry?Red:Gold);
            ui.Type(rush.Title.ToUpperInvariant(),168,28,330,50,22,Gold,true);
            ui.Type($"SORTED   {rush.Right}",512,28,190,50,22,Cream,true);
            ui.Type(rush.Streak>1?$"RUN   {rush.Streak}":"",706,28,150,50,24,Teal,true);
            ui.Type($"{Mathf.CeilToInt(rush.Left):00}",1040,28,84,50,34,hurry?Error:Cream,true,true);
            ui.Box(142,84,996,8,Dim);ui.Box(142,84,996*rush.Left/rush.Length,8,hurry?Error:Gold);

            // The waiting tube. Height, count and colour all carry the pressure.
            bool crowded=rush.Queue.Count>=Rush.Capacity-1;
            ui.Box(150,122,150,348,crowded?Red:Gold);ui.Box(156,128,138,336,Base);
            ui.Type(crowded?"TUBE  FULL":"TUBE",156,130,138,30,17,crowded?Error:Gold,true,true);
            for(int i=1;i<rush.Queue.Count;i++)
            {
                float y=462-i*58;
                ui.Box(168,y,114,50,Cream);SealMark(rush.Queue[i].Seal,176,y+7,36,Inks[rush.Queue[i].Seal],Vector2.zero,0);
                ui.Type(rush.Queue[i].Topic,217,y,62,50,14,Base,true,true);
            }

            foreach(var flight in flights)
            {
                float u=(now-flight.at)/.24f;
                if(u>=1)continue;
                float tx=150+flight.tray*333+110;
                Slip(flight.form,Mathf.Lerp(490,tx,u),Mathf.Lerp(150,512,u*u),flight.ok?(flight.tray-1)*-24*u:u*150,Mathf.Lerp(1,.35f,u));
            }
            if(rush.Queue.Count>0)
            {
                float u=prefs.calm?1:Mathf.Clamp01((now-formAt)/.13f),ease=1-(1-u)*(1-u);
                Slip(rush.Queue[0],482,Mathf.Lerp(-40,150,ease),(1-ease)*16+((rush.Right+rush.Wrong)%2==0?1.6f:-1.8f),1);
            }
            // Drawn above the loose paper, because these are the rules.
            ui.Type("STANDING ORDERS",842,116,296,28,17,Gold,true);
            if(rush.Orders==0)ui.Type("None yet. Trust the seal.",842,146,296,40,18,Muted);
            for(int k=0;k<rush.Orders;k++)
            {
                var o=rush.Order(rush.Orders-1-k);
                bool fresh=k==0&&rush.OrderAge<3;
                float y=148+k*106;
                ui.Box(842,y,296,98,fresh?Gold:Dim);ui.Box(842,y,7,98,Inks[o.tray]);
                ui.Type(k==0?"NEWEST":"STILL IN FORCE",860,y+4,270,22,14,fresh?Base:Gold,true);
                ui.Type(o.text,860,y+26,270,68,20,fresh?Base:Cream,k==0);
            }

            float shout=now-flashAt;
            if(shout<.9f){ui.Box(420,402,410,54,Base);ui.Type(flash,420,402,410,54,29,flashBad?Error:Gold,true,true);}

            string[] use=pad?new[]{"<","v",">"}:new[]{"<    "+KeyLabel(2),"v    "+KeyLabel(1),KeyLabel(3)+"    >"};
            for(int i=0;i<3;i++)
            {
                float x=150+i*333;bool landed=false,bad=false;
                foreach(var f in flights)if(f.tray==i&&now-f.at<.3f){landed=true;bad=!f.ok;}
                ui.Zone(x,490,322,132);
                ui.Box(x,490,322,132,landed?(bad?Error:Teal):Inks[i]);ui.Box(x+6,496,310,120,Base);
                ui.Box(x+18,510,80,80,Cream);SealMark(i,x+30,522,56,Inks[i],Vector2.zero,0);
                ui.Type(Trays[i],x+112,506,196,48,28,Cream,true);
                ui.Type(use[i],x+112,556,196,46,24,Gold,true);
            }
        }

        // Harness. The careful run clears the post and the careless one guesses.
        IEnumerator RushRun(bool careful)
        {
            if(wire!=null){yield return AirRun(careful);yield break;}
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
