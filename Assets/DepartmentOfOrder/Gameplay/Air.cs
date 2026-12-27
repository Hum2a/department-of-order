using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Veyr.Letterpress;

namespace Veyr
{
    // The other mid-shift duty. A live speech, a needle and one button. It shares the tube's
    // phases, saved grade and overnight bonus.
    public sealed partial class Session
    {
        const float Tape=390;   // Page units per second of speech.
        AirBook speeches;
        Wire wire;
        Task<float[][]> takes;
        AudioSource announcer;
        int spoken,rulesSeen,slipsSeen;

        void OpenAir()
        {
            var day=speeches.For(state.Day);
            wire=new Wire(day,state.Variant(907+state.Day),prefs.tube==1);
            rushPhase=0;praised=false;flashAt=-9;spoken=-1;rulesSeen=1;slipsSeen=0;
            // The speaker mumbles each word in their own voice, so a cut really is a hole.
            var who=System.Array.Find(Switchboard.Load().cast,c=>c.name==day.voice);
            var lines=new string[wire.Words.Count];
            for(int i=0;i<lines.Length;i++)lines[i]=wire.Words[i].Text;
            takes=Task.Run(()=>System.Array.ConvertAll(lines,t=>Voice.Level(Voice.Murmur(t,who))));
            Show(Mode.Rush);speech.Cue("air.start");Draw();
        }
        void Hush()
        {
            if(!announcer)return;
            announcer.Stop();
            if(announcer.clip){var old=announcer.clip;announcer.clip=null;Destroy(old);}
        }
        void Mumble(int i)
        {
            if(!announcer){announcer=gameObject.AddComponent<AudioSource>();announcer.playOnAwake=false;}
            Hush();
            if(prefs.dialogue<=0||!takes.IsCompleted||takes.IsFaulted||takes.Result[i].Length==0)return;
            var data=takes.Result[i];
            announcer.clip=AudioClip.Create("Word",data.Length,1,Voice.Rate,false);
            announcer.clip.SetData(data,0);
            // Fit the syllables into the space the word has on the tape.
            announcer.pitch=Mathf.Clamp(data.Length/(Voice.Rate*(wire.Words[i].Length+.1f)),.85f,1.5f);
            announcer.volume=prefs.dialogue*.8f;announcer.Play();
        }

        void AirCut()
        {
            var verdict=wire.Cut();
            if(verdict==Verdict.None)return;
            Hush();audioBus.Bleep(verdict==Verdict.Caught);
            if(verdict==Verdict.Caught)
            {
                Jolt(4);
                if(wire.Streak%5==0)Announce(wire.Streak+"  CLEAN  CUTS",false);
                if(wire.Streak>=8&&!praised){praised=true;speech.Cue("air.streak");}
            }
            else {Jolt(8);Announce("THAT  WORD  WAS  FINE",true);}
            Draw();
        }
        void AirFrame(float dt)
        {
            bool flooded=wire.Tick(dt);
            for(int i=spoken+1;i<wire.Words.Count&&wire.Words[i].At<=wire.Elapsed;i++)
            {spoken=i;if(!wire.Words[i].Cut)Mumble(i);}
            if(wire.Slips>slipsSeen)
            {
                slipsSeen=wire.Slips;audioBus.Ring();Jolt(7);
                if(!flooded)Announce("IT  WENT  OUT",true);
            }
            if(flooded){Hush();audioBus.Klaxon();Jolt(18);Announce("SWITCHBOARD  FLOODED",true);speech.Cue("air.jam");}
            if(wire.Rules>rulesSeen){rulesSeen=wire.Rules;audioBus.Call();Jolt(5);}
            audioBus.rush=wire.Left<8?2:1;
            if(wire.Over)
            {
                rushPhase=2;focus=0;EndRush(wire.Grade);
                audioBus.Slam();stampTime=Time.unscaledTime;Jolt(12);speech.Cue("air."+wire.Grade);
            }
            Draw();
        }

        void DrawAir()
        {
            bool last=state.Day==book.DayCount;
            string cut=pad?"A":UseKey;
            if(rushPhase==0)
            {
                ui.Paper($"LIVE BROADCAST     /     DAY {state.Day:00}     /     {(prefs.tube==1?"RELAXED":"STANDARD")}",wire.Title,
                    $"In a moment {wire.By} goes out to the whole city on a short delay. You have the delay button. Cut the words on the list as they cross the needle and let everything else through. The list will grow.",112);
                ui.Box(186,312,902,112,Cream);ui.Box(186,312,9,112,Red);
                ui.Type("FIRST ON THE LIST",212,318,500,28,16,Red,true);
                ui.Type(wire.Rule(0).text,212,346,560,70,28,Base,true);
                ui.Box(804,328,262,80,Red);ui.Type(cut+"     CUT",804,328,262,80,34,Cream,true,true);
                ui.Type(last?"There is no tomorrow to pay you in. Sable would still like to sound his best.":"A clean broadcast is worth up to 2 Cr tomorrow morning, a passable one 1. A disaster is only heard by everybody.",186,432,904,40,18,Teal);
                ui.Choice("Go live",focus,186,482,902,55);
                ui.Choice("Let Malk mind the button      /      no bonus",focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=wire.Grade;
                ui.Paper("LIVE BROADCAST     /     AS HEARD",g==2?"Nothing was said":g==1?"Little was said":"Everything was said",
                    g==2?"The speech has been praised for its restraint. This is the part people are quoting:":g==1?"A few words escaped. They are being followed. This is the part people are quoting:":
                    "The city has started writing it on walls. This is the part people are quoting:",62);
                ui.Box(186,258,904,92,Cream);ui.Box(186,258,9,92,Red);
                ui.Type("\""+wire.Quote()+"\"",212,262,864,84,25,Base,true);
                ui.Type($"Cut   {wire.Right}          Got out   {wire.Slips}          Innocent   {wire.Wrong}          Best run   {wire.Best}",186,362,904,42,24,Cream,true);
                ui.Type(g==0?"No bonus. No penalty either.":last?"It goes on your record. There is no tomorrow to spend it in.":$"Up to {g} Cr more in tomorrow's grant. The purse never holds more than 14.",186,408,904,38,22,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?"COMMENDED":g==1?"ACCEPTED":"NOTED");
                ui.Choice("Back to the docket",focus,186,484,902,58);
                return;
            }
            float now=Time.unscaledTime;
            bool hurry=wire.Left<8;
            ui.Box(-1200,-560,3680,1840,"081219c4");
            ui.Box(142,24,996,58,Base);ui.Box(142,24,9,58,hurry?Red:Gold);
            ui.Type(wire.Title.ToUpperInvariant(),168,28,390,50,22,Gold,true);
            ui.Type($"CUT   {wire.Right}",572,28,140,50,22,Cream,true);
            ui.Type(wire.Streak>1?$"RUN   {wire.Streak}":"",716,28,140,50,24,Teal,true);
            bool blink=prefs.calm||Mathf.Repeat(now,1)<.72f;
            ui.Box(884,36,136,34,blink?Red:Dim);ui.Type("ON  AIR",884,36,136,34,19,Cream,true,true);
            ui.Type($"{Mathf.CeilToInt(wire.Left):00}",1040,28,84,50,34,hurry?Error:Cream,true,true);
            ui.Box(142,84,996,8,Dim);ui.Box(142,84,996*wire.Left/wire.Length,8,hurry?Error:Gold);

            // The tape. Anything still to the right of the needle can be stopped.
            const float needle=560,top=158,tall=112;
            ui.Box(-1200,top-12,3680,tall+24,Gold);ui.Box(-1200,top-6,3680,tall+12,"efe2c4");
            for(int i=0;i<wire.Words.Count;i++)
            {
                var w=wire.Words[i];
                float x=needle+(w.At-wire.Elapsed)*Tape,wide=w.Length*Tape;
                if(x>1900||x+wide<-660)continue;
                bool under=wire.Elapsed>=w.At&&wire.Elapsed<w.End;
                if(w.Cut)
                {
                    ui.Box(x+5,top+16,wide-10,tall-32,w.Banned?Base:Red);
                    ui.Type(w.Banned?"BEEP":"OOPS",x+5,top+16,wide-10,tall-32,30,Cream,true,true);
                    continue;
                }
                if(w.Slipped)ui.Box(x+4,top+tall-20,wide-8,7,Red);
                if(under)ui.Box(x+2,top+8,wide-4,tall-16,"ffffff");
                ui.Type(w.Text,x+9,top+4,wide-18,tall-12,40,w.Slipped?Red:Base,true,true);
            }
            if(wire.Standby>0)
            {
                ui.Box(-1200,top-6,3680,tall+12,Red);
                ui.Type("PLEASE  STAND  FOR  THE  ANTHEM",142,top,996,tall,42,Cream,true,true);
            }
            ui.Box(needle-3,top-30,6,tall+60,Red);ui.Box(needle-15,top-40,30,16,Red);ui.Box(needle-15,top+tall+24,30,16,Red);
            ui.Type("NEEDLE",needle+22,top-42,120,24,14,Gold,true);

            // The list on the left, and on the right the public.
            ui.Type("CUT  THESE",150,326,300,28,17,Gold,true);
            for(int k=0;k<wire.Rules;k++)
            {
                bool fresh=k==wire.Rules-1&&wire.RuleAge<3.4f;
                float y=356+k*50;
                ui.Box(150,y,600,45,fresh?Gold:Dim);ui.Box(150,y,7,45,Red);
                ui.Type(wire.Rule(k).text,170,y,574,45,22,fresh?Base:Cream,true);
            }
            ui.Type("COMPLAINTS",790,326,300,28,17,Gold,true);
            for(int i=0;i<Wire.Lines;i++)
            {
                bool lit=wire.Standby>0||i<wire.Slips%Wire.Lines;
                float x=790+i*88,shake=lit&&!prefs.calm?Mathf.Sin(now*46+i*2)*2.4f:0;
                ui.Box(x,356,80,95,lit?Red:Dim);
                ui.Box(x+16+shake,378,48,13,lit?Cream:Line);ui.Box(x+12+shake,384,14,15,lit?Cream:Line);ui.Box(x+54+shake,384,14,15,lit?Cream:Line);
                ui.Box(x+20,402,40,28,lit?Cream:Line);ui.Box(x+33,409,14,14,lit?Red:Dim);
            }
            ui.Type("Four lit lines flood the switchboard.",790,455,350,30,16,Muted);
            float shout=now-flashAt;
            if(shout<.9f){ui.Box(420,100,430,46,Base);ui.Type(flash,420,100,430,46,27,flashBad?Error:Gold,true,true);}
            ui.Zone(150,528,988,92);
            ui.Box(150,528,988,92,Red);ui.Box(156,534,976,80,Base);
            ui.Type(cut+"      CUT  THE  WORD  AT  THE  NEEDLE",156,534,976,80,30,Cream,true,true);
        }

        // Harness. The careful hand cuts what the list says. The careless one leans on the button.
        IEnumerator AirRun(bool careful)
        {
            Require(rushPhase==0&&state.OnAir&&wire.Rules==1,"Broadcast briefing");
            string own=$"{state.Day}-{(careful?"clean":"careless")}";
            bool first=filmed.Add("air-"+(careful?"clean":"careless"));
            if(first&&careful)yield return Shot("23-air-brief");
            Press(0);Require(rushPhase==1,"On air");
            if(first&&careful)yield return AirKeys();
            float hand=0;bool shot=false;int turn=0;
            while(rushPhase==1)
            {
                AirFrame(.05f);hand+=.05f;
                if(rushPhase!=1)break;
                var w=wire.Current;
                if(careful?w!=null&&w.Banned&&!w.Cut&&wire.Elapsed>w.At+.08f:hand>1.7f){hand=0;AirCut();}
                if(first&&!shot&&wire.Rules==3&&wire.RuleAge>2.6f&&(!careful||wire.Current?.Cut==true)){shot=true;Draw();yield return Shot("23-air-"+own,careful?90:0);}
                if(++turn%(quickRoute?200:20)==0)yield return null;
            }
            Require(rushPhase==2&&state.Commend.Length==state.Day,"Broadcast return");
            Require(!careful||(wire.Grade==2&&wire.Slips==0&&wire.Wrong==0),$"Clean broadcast {wire.Right} {wire.Slips} {wire.Wrong}");
            if(first)yield return Shot("24-air-return-"+own);
            var read=Records.Load(book,file,out _);
            Require(read!=null&&read.Commend==state.Commend&&read.Tape==state.Tape,"Broadcast bonus saved");
            Debug.Log($"DOO AIR day {state.Day} {(careful?"careful":"careless")} cut {wire.Right} slipped {wire.Slips} innocent {wire.Wrong} floods {wire.Jams} grade {wire.Grade} quote {wire.Quote()}");
            Press(0);Require(mode==Mode.Card,"Back to docket");
        }
        IEnumerator AirKeys()
        {
            var keyboard=InputSystem.AddDevice<Keyboard>();keyTest=true;
            float began=Time.realtimeSinceStartup;
            while(wire.Current==null||!wire.Current.Banned)
            {Require(Time.realtimeSinceStartup-began<20,"No word to cut");yield return null;}
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(prefs.keys[UseIndex]));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Require(wire.Right==1&&wire.Wrong==0,"Cut key");
            float left=wire.Left;
            Back();Require(mode==Mode.Pause,"Pause the broadcast");
            for(int i=0;i<20;i++)yield return null;
            Back();Require(mode==Mode.Rush&&rushPhase==1&&Mathf.Abs(wire.Left-left)<.001f,"Speech stops on pause");
            keyTest=false;InputSystem.RemoveDevice(keyboard);
        }
    }
}
