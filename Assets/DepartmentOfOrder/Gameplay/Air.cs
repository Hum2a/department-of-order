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
            // Each word is spoken alone, in the official language, so a cut really is a hole.
            var who=System.Array.Find(Switchboard.Load().cast,c=>c.name==day.voice);
            var words=new System.Collections.Generic.List<Word>(wire.Words).ToArray();
            takes=Task.Run(()=>System.Array.ConvertAll(words,w=>Gibberish.Say(w.Text,who,w.Length+.09f)));
            Show(Mode.Rush);speech.Cue("air.start");Draw();
        }
        void Hush()
        {
            sounding=-1;
            if(!announcer)return;
            Waits.Time("word stop",announcer.Stop);
            if(announcer.clip){var old=announcer.clip;Waits.Time("word unload",()=>announcer.clip=null);Destroy(old);}
        }
        void Mumble(int i)
        {
            if(!announcer){announcer=gameObject.AddComponent<AudioSource>();announcer.playOnAwake=false;}
            Hush();
            if(prefs.dialogue<=0||!takes.IsCompleted||takes.IsFaulted||takes.Result[i].Length==0)return;
            var data=takes.Result[i];
            AudioClip made=null;Waits.Time("word create",()=>made=AudioClip.Create("Word",data.Length,1,Voice.Rate,false));
            Waits.Time("word fill",()=>made.SetData(data,0));
            announcer.volume=prefs.dialogue*.8f;Waits.Time("word play",()=>{announcer.clip=made;announcer.Play();});sounding=i;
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
            // The first word waits until there is a voice to say it.
            if(wire.Elapsed<=0&&prefs.dialogue>0&&!takes.IsCompleted)return;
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
            if(wire.Over)
            {
                rushPhase=2;focus=0;EndRush(wire.Grade);
                audioBus.Slam();stampTime=Time.unscaledTime;Jolt(12);ui.Shout(wire.Grade==2?T("air.commended"):wire.Grade==1?T("air.accepted"):T("air.noted"));Applaud(wire.Grade);speech.Cue("air."+wire.Grade);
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
                ui.Slip(188,310,900,112,Red,"fffaf0");
                ui.Type(T("air.first-on-the"),212,318,500,28,ScaleLabel,Red,true);
                ui.Type(wire.Rule(0).text,212,346,560,70,ScaleBody,Base,true);
                ui.Slab(804,326,262,80,Red,12,4);ui.Headline(cut+T("air.cut"),816,336,238,60,40,Cream,.6f,true,2);
                ui.Type(last?T("air.there-is-no"):T("air.a-clean-broadcast"),186,432,904,40,ScaleNumber,Teal);
                ui.Choice(T("air.go-live"),focus,186,482,902,55);
                ui.Choice(T("air.let-malk-mind"),focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=wire.Grade;
                ui.Paper(T("air.live-broadcast-as"),g==2?T("air.nothing-was-said"):g==1?T("air.little-was-said"):T("air.everything-was-said"),
                    g==2?T("air.the-speech-has"):g==1?T("air.a-few-words"):
                    T("air.the-city-has"),62,true);
                ui.Slip(188,256,900,92,Red,"fffaf0");
                ui.Type("\""+wire.Quote()+"\"",212,262,864,84,ScaleBody,Base,true);
                ui.Type(T("air.cut-got-out",wire.Right,wire.Slips,wire.Wrong,wire.Best),186,362,904,42,ScaleBody,Cream,true);
                ui.Type(g==0?T("air.no-bonus-no"):last?T("air.it-goes-on"):T("air.up-to-cr",g),186,408,904,38,ScaleChoice,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?T("air.commended"):g==1?T("air.accepted"):T("air.noted"));
                // Broadcast ending mini-scene: neat reel (G2), tangled loop (G1), smoking switchboard (G0).
                float rx=920,ry=360;
                ui.Box(rx,ry,160,92,Dim);
                if(g==2){ui.Box(rx+28,ry+18,44,44,Teal);ui.Box(rx+88,ry+18,44,44,Teal);ui.Box(rx+50,ry+38,60,6,Cream);}
                else if(g==1){ui.Box(rx+24,ry+24,48,48,Gold);ui.Box(rx+68,ry+12,60,12,Cream);ui.Box(rx+58,ry+58,72,10,Cream);}
                else{ui.Box(rx+16,ry+16,128,60,Red);ui.Box(rx+32,ry-10,20,26,Cream);ui.Box(rx+96,ry-18,28,34,Gold);}
                ui.Choice(T("air.back-to-the"),focus,186,484,902,58);
                return;
            }
            float now=Time.unscaledTime;
            bool hurry=wire.Left<8;
            int visit=state.Day>=7?2:state.Day>=4?1:0;
            RushRoom(wire.Title,hurry,wire.Left/wire.Length);
            // Dark acoustic studio wall slats + glowing overhead red lamp cone.
            for(int a=0;a<16;a++)ui.Box(152+a*62,100,26,208,"1b1e24");
            bool lampLit=!hurry||prefs.calm||Mathf.Repeat(now,.6f)<.4f;
            ui.Poly(lampLit?"c4291c22":"24282d22",560,96,360,308,760,308);
            if(visit>=1)ui.Box(162,102,48,14,Gold);
            if(visit>=2){ui.Box(1070,104,54,18,Red);ui.Box(1070,126,54,18,Gold);}
            ui.Type(T("air.cut-2",wire.Right),572,28,140,50,ScaleChoice,Cream,true);
            if(wire.Streak>1){ui.Slab(716,30,146,44,Teal,7,2);ui.Headline(T("air.run",wire.Streak),726,36,126,32,26,Cream,0,true);}
            bool blink=prefs.calm||Mathf.Repeat(now,1)<.72f;
            ui.Slab(884,34,132,36,blink?Red:Dim,7,2);ui.Type(T("air.on-air"),884,36,136,34,ScaleNumber,Cream,true,true);
            Clock(wire.Left,hurry);

            // The tape with brass booth rails, sprocket holes, and quiet VU level bars.
            const float needle=560,top=158,tall=112;
            bool worn=state.Day>=6;
            ui.Box(-1200,top-12,3680,tall+24,worn?Gold:Red);ui.Box(-1200,top-6,3680,tall+12,Cream);
            for(int s=-1;s<18;s++){float sx=s*84-(prefs.calm?0:Mathf.Repeat(wire.Elapsed*Tape,84));ui.Box(sx,top-10,14,4,Base);ui.Box(sx,top+tall+6,14,4,Base);}
            for(int v=0;v<10;v++){float vh=prefs.calm?14:10+Mathf.Abs(Mathf.Sin(now*7.4f+v*1.3f))*22;ui.Box(152+v*14,top-16-vh,9,vh,hurry?Error:Red);}
            for(int i=0;i<wire.Words.Count;i++)
            {
                var w=wire.Words[i];
                float x=needle+(w.At-wire.Elapsed)*Tape,wide=w.Length*Tape;
                if(x>1900||x+wide<-660)continue;
                bool under=wire.Elapsed>=w.At&&wire.Elapsed<w.End;
                if(w.Cut)
                {
                    ui.Box(x+5,top+16,wide-10,tall-32,w.Banned?Base:Red);
                    ui.Type(w.Banned?T("air.beep"):T("air.oops"),x+5,top+16,wide-10,tall-32,ScaleDisplay,Cream,true,true);
                    continue;
                }
                if(w.Slipped)ui.Box(x+4,top+tall-20,wide-8,7,Red);
                if(under)ui.Box(x+2,top+8,wide-4,tall-16,"ffffff");
                // Funny mistake: an innocent word that got accidentally clipped puffs larger and shakes red.
                float pop=w.Slipped&&!prefs.calm?Mathf.Sin(now*40)*4:0;
                ui.Type(w.Text,x+9+pop,top+(w.Slipped?-6:4),wide-18,tall+(w.Slipped?8:-12),ScaleDisplay,w.Slipped?Red:Base,true,true);
            }
            if(wire.Standby>0)
            {
                ui.Box(-1200,top-6,3680,tall+12,Red);
                ui.Type(T("air.please-stand-for"),142,top,996,tall,ScaleDisplay,Cream,true,true);
            }
            // Giant censor's thumb / rubber stamp silhouette hovering over the needle, slamming down on cut!
            float cutAge=now-flashAt;
            float slamY=cutAge<.18f&&!prefs.calm?18:0;
            ui.Box(needle-24,top-86+slamY,48,46,Dim);
            ui.Box(needle-32,top-46+slamY,64,14,Red);
            ui.Box(needle-3,top-30,6,tall+60,Red);ui.Box(needle-15,top-40,30,16,Red);ui.Box(needle-15,top+tall+24,30,16,Red);
            ui.Type(T("air.needle"),needle+22,top-42,120,24,ScaleCaption,Gold,true);

            // The list on the left, and on the right the public.
            ui.Slab(144,322,300,30,Red,6,2);ui.Type(T("air.cut-these"),160,322,280,30,ScaleLabel,Cream,true);
            for(int k=0;k<wire.Rules;k++)
            {
                bool fresh=k==wire.Rules-1&&wire.RuleAge<3.4f;
                float y=356+k*50;
                ui.Slab(150,y,600,45,fresh?Cream:Dim,6);ui.Slab(150,y,9,45,Red,6);
                ui.Type(wire.Rule(k).text,170,y,574,45,ScaleChoice,fresh?Base:Cream,true);
            }
            ui.Slab(784,322,300,30,Red,6,2);ui.Type(T("air.complaints"),800,322,280,30,ScaleLabel,Cream,true);
            for(int i=0;i<Wire.Lines;i++)
            {
                bool lit=wire.Standby>0||i<wire.Slips%Wire.Lines;
                float x=790+i*88,shake=lit&&!prefs.calm?Mathf.Sin(now*46+i*2)*2.4f:0;
                ui.Box(x,356,80,95,lit?Red:Dim);
                ui.Box(x+16+shake,378,48,13,lit?Cream:Line);ui.Box(x+12+shake,384,14,15,lit?Cream:Line);ui.Box(x+54+shake,384,14,15,lit?Cream:Line);
                ui.Box(x+20,402,40,28,lit?Cream:Line);ui.Box(x+33,409,14,14,lit?Red:Dim);
            }
            ui.Slab(788,456,346,30,Base,5);ui.Type(T("air.four-lit-lines"),802,456,322,30,ScaleCaption,Cream);
            Blurt(420,96,430,50);
            ui.Zone(150,528,988,92);
            ui.Slab(156,534,988,92,Cream,14);ui.Slab(150,528,988,92,Red,14);
            ui.Slab(172,540,96,68,Cream,10,2);ui.Headline(cut,180,550,80,48,44,Red,0,true);
            ui.Headline(T("air.cut-the-word"),290,540,824,68,46,Cream,.5f,true);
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
            Require(!announcer||!announcer.isPlaying,"The announcer talks through the pause");
            for(int i=0;i<20;i++)yield return null;
            Back();Require(mode==Mode.Rush&&rushPhase==1&&Mathf.Abs(wire.Left-left)<.001f,"Speech stops on pause");
            keyTest=false;InputSystem.RemoveDevice(keyboard);
        }
    }
}
