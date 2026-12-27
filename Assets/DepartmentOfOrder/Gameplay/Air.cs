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
        int spoken,sounding=-1,rulesSeen,slipsSeen;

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
            sounding=-1;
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
            announcer.volume=prefs.dialogue*.8f;announcer.Play();sounding=i;
        }

        void AirCut()
        {
            var verdict=wire.Cut();
            if(verdict==Verdict.None)return;
            // An early or late press belongs to a neighbouring word. Whoever is speaking now carries on.
            if(wire.LastCutIndex==sounding)Hush();
            audioBus.Bleep(verdict==Verdict.Caught);
            if(verdict==Verdict.Caught)
            {
                Jolt(4);
                if(wire.Streak%5==0)Announce(wire.Streak+T("air.clean-cuts"),false);
                if(wire.Streak>=8&&!praised){praised=true;speech.Cue("air.streak");}
            }
            else {Jolt(8);Announce(T("air.that-word-was"),true);}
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
                if(!flooded)Announce(T("air.it-went-out"),true);
            }
            if(flooded){Hush();audioBus.Klaxon();Jolt(18);Announce(T("air.switchboard-flooded"),true);speech.Cue("air.jam");}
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
                ui.Paper(T("air.live-broadcast-day",state.Day,prefs.tube==1?T("air.relaxed"):T("air.standard")),wire.Title,
                    T("air.in-a-moment",wire.By),112);
                ui.Box(186,312,902,112,Cream);ui.Box(186,312,9,112,Red);
                ui.Type(T("air.first-on-the"),212,318,500,28,16,Red,true);
                ui.Type(wire.Rule(0).text,212,346,560,70,28,Base,true);
                ui.Box(804,328,262,80,Red);ui.Type(cut+T("air.cut"),804,328,262,80,34,Cream,true,true);
                ui.Type(last?T("air.there-is-no"):T("air.a-clean-broadcast"),186,432,904,40,18,Teal);
                ui.Choice(T("air.go-live"),focus,186,482,902,55);
                ui.Choice(T("air.let-malk-mind"),focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=wire.Grade;
                ui.Paper(T("air.live-broadcast-as"),g==2?T("air.nothing-was-said"):g==1?T("air.little-was-said"):T("air.everything-was-said"),
                    g==2?T("air.the-speech-has"):g==1?T("air.a-few-words"):
                    T("air.the-city-has"),62);
                ui.Box(186,258,904,92,Cream);ui.Box(186,258,9,92,Red);
                ui.Type("\""+wire.Quote()+"\"",212,262,864,84,25,Base,true);
                ui.Type(T("air.cut-got-out",wire.Right,wire.Slips,wire.Wrong,wire.Best),186,362,904,42,24,Cream,true);
                ui.Type(g==0?T("air.no-bonus-no"):last?T("air.it-goes-on"):T("air.up-to-cr",g),186,408,904,38,22,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?T("air.commended"):g==1?T("air.accepted"):T("air.noted"));
                ui.Choice(T("air.back-to-the"),focus,186,484,902,58);
                return;
            }
            float now=Time.unscaledTime;
            bool hurry=wire.Left<8;
            ui.Box(-1200,-560,3680,1840,"081219c4");
            ui.Box(142,24,996,58,Base);ui.Box(142,24,9,58,hurry?Red:Gold);
            ui.Type(wire.Title.ToUpperInvariant(),168,28,390,50,22,Gold,true);
            ui.Type(T("air.cut-2",wire.Right),572,28,140,50,22,Cream,true);
            ui.Type(wire.Streak>1?T("air.run",wire.Streak):"",716,28,140,50,24,Teal,true);
            bool blink=prefs.calm||Mathf.Repeat(now,1)<.72f;
            ui.Box(884,36,136,34,blink?Red:Dim);ui.Type(T("air.on-air"),884,36,136,34,19,Cream,true,true);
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
                    ui.Type(w.Banned?T("air.beep"):T("air.oops"),x+5,top+16,wide-10,tall-32,30,Cream,true,true);
                    continue;
                }
                if(w.Slipped)ui.Box(x+4,top+tall-20,wide-8,7,Red);
                if(under)ui.Box(x+2,top+8,wide-4,tall-16,"ffffff");
                ui.Type(w.Text,x+9,top+4,wide-18,tall-12,40,w.Slipped?Red:Base,true,true);
            }
            if(wire.Standby>0)
            {
                ui.Box(-1200,top-6,3680,tall+12,Red);
                ui.Type(T("air.please-stand-for"),142,top,996,tall,42,Cream,true,true);
            }
            ui.Box(needle-3,top-30,6,tall+60,Red);ui.Box(needle-15,top-40,30,16,Red);ui.Box(needle-15,top+tall+24,30,16,Red);
            ui.Type(T("air.needle"),needle+22,top-42,120,24,14,Gold,true);

            // The list on the left, and on the right the public.
            ui.Type(T("air.cut-these"),150,326,300,28,17,Gold,true);
            for(int k=0;k<wire.Rules;k++)
            {
                bool fresh=k==wire.Rules-1&&wire.RuleAge<3.4f;
                float y=356+k*50;
                ui.Box(150,y,600,45,fresh?Gold:Dim);ui.Box(150,y,7,45,Red);
                ui.Type(wire.Rule(k).text,170,y,574,45,22,fresh?Base:Cream,true);
            }
            ui.Type(T("air.complaints"),790,326,300,28,17,Gold,true);
            for(int i=0;i<Wire.Lines;i++)
            {
                bool lit=wire.Standby>0||i<wire.Slips%Wire.Lines;
                float x=790+i*88,shake=lit&&!prefs.calm?Mathf.Sin(now*46+i*2)*2.4f:0;
                ui.Box(x,356,80,95,lit?Red:Dim);
                ui.Box(x+16+shake,378,48,13,lit?Cream:Line);ui.Box(x+12+shake,384,14,15,lit?Cream:Line);ui.Box(x+54+shake,384,14,15,lit?Cream:Line);
                ui.Box(x+20,402,40,28,lit?Cream:Line);ui.Box(x+33,409,14,14,lit?Red:Dim);
            }
            ui.Type(T("air.four-lit-lines"),790,455,350,30,16,Muted);
            float shout=now-flashAt;
            if(shout<.9f){ui.Box(420,100,430,46,Base);ui.Type(flash,420,100,430,46,27,flashBad?Error:Gold,true,true);}
            ui.Zone(150,528,988,92);
            ui.Box(150,528,988,92,Red);ui.Box(156,534,976,80,Base);
            ui.Type(cut+T("air.cut-the-word"),156,534,976,80,30,Cream,true,true);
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
            float hand=0;bool shot=false;int turn=0,late=-1;
            // One word is cut a moment late, on purpose, to hear the next one survive.
            if(first&&careful)
            {
                while(!takes.IsCompleted)yield return null;
                for(int i=Mathf.Max(spoken+1,0);i+1<wire.Words.Count&&late<0;i++)
                    if(wire.Words[i].Banned&&!wire.Words[i+1].Banned&&wire.Words[i+1].At<wire.Words[i].End+.12f)late=i;
                Require(late>=0,"No word to cut late");
            }
            while(rushPhase==1)
            {
                AirFrame(.05f);hand+=.05f;
                if(rushPhase!=1)break;
                var w=wire.Current;
                if(late>=0&&spoken==late+1)
                {
                    AirCut();Require(wire.Words[late].Cut&&wire.Wrong==0,"Late cut");
                    Require(prefs.dialogue<=0||takes.Result[spoken].Length==0||sounding==spoken,"The next word was silenced");
                    Debug.Log("DOO AIR late cut left the next word speaking");late=-1;continue;
                }
                if(late>=0&&w==wire.Words[late])w=null;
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
