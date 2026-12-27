using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Veyr.Letterpress;

namespace Veyr
{
    // The third mid-shift duty. A small request, three printed excuses and one stamp. It shares
    // the tube's phases, keys, saved grade and overnight bonus.
    public sealed partial class Session
    {
        GrievanceBook complaints;
        Grievance grille;
        float settledFor;
        bool grilleReady;

        void OpenGrille()
        {
            grille=new Grievance(complaints.For(state.Day),state.Variant(907+state.Day),prefs.tube==1);
            rushPhase=0;settledFor=0;grilleReady=false;flashAt=-9;
            Show(Mode.Rush);speech.Cue("window.start");Draw();
        }
        void GrilleStamp(int lane)
        {
            var was=grille.Result;
            var now=grille.Stamp(lane);
            if(now==was)return;
            settledFor=0;
            if(now==StampResult.Refused){audioBus.Slam();Jolt(7);}
            else {audioBus.Buzz();Jolt(9);}
            Draw();
        }
        void GrilleFrame(float dt)
        {
            // A settled paper stays long enough to read, and to be spoiled, then moves along.
            if(grille.Result!=StampResult.Waiting)
            {
                settledFor+=dt;
                if(settledFor>(prefs.tube==1?2.2f:1.4f))dt=grille.TurnLeft+.001f;
            }
            int turn=grille.Index;
            if(grille.Tick(dt))
            {
                settledFor=0;grilleReady=false;
                if(grille.ResultAt(turn)==StampResult.Missed){audioBus.Ring();Jolt(5);Announce(T("window.nobody-refused"),true);}
                else audioBus.Pop();
            }
            if(grille.Ready&&!grilleReady){grilleReady=true;audioBus.Key();}
            audioBus.rush=1;
            if(grille.Over)
            {
                rushPhase=2;focus=0;EndRush(grille.Grade);
                audioBus.Slam();stampTime=Time.unscaledTime;Jolt(12);speech.Cue("window."+grille.Grade);
            }
            Draw();
        }

        void DrawGrille()
        {
            bool last=state.Day==book.DayCount;
            string[] keys=pad?new[]{T("tube.d-pad-left"),T("tube.d-pad-down"),T("tube.d-pad-right")}:new[]{T("tube.left")+KeyLabel(2),T("tube.down")+KeyLabel(1),T("tube.right")+KeyLabel(3)};
            if(rushPhase==0)
            {
                ui.Paper(T("window.complaints-window-day",state.Day,prefs.tube==1?T("tube.relaxed"):T("tube.standard")),grille.Title,
                    T("window.six-people-want"),112);
                string[] rules={T("window.read-the-request"),T("window.find-the-excuse"),T("window.stamp-it-once")};
                for(int i=0;i<3;i++)
                {
                    float x=186+i*303;
                    ui.Box(x,312,296,112,Cream);ui.Box(x,312,296,8,Inks[i]);
                    ui.Type((i+1).ToString(),x+12,326,46,90,44,Inks[i],true,true);
                    ui.Type(rules[i],x+66,326,222,90,21,Base,true);
                }
                ui.Type(last?T("tube.there-is-no"):T("tube.a-clean-run"),186,432,904,40,18,Teal);
                ui.Choice(T("window.lift-the-shutter"),focus,186,482,902,55);
                ui.Choice(T("window.let-malk-refuse"),focus,186,543,902,50);
                return;
            }
            if(rushPhase==2)
            {
                int g=grille.Grade,missed=0,spoiled=0;
                for(int i=0;i<Grievance.Count;i++)
                {
                    if(grille.ResultAt(i)==StampResult.Missed)missed++;
                    else if(grille.ResultAt(i)!=StampResult.Refused)spoiled++;
                }
                ui.Paper(T("window.complaints-window-return"),grille.Right==Grievance.Count?T("window.nobody-was-helped"):g==2?T("window.almost-nobody-was"):g==1?T("window.few-were-helped"):T("window.somebody-may-have"),
                    g==2?T("window.the-queue-has"):g==1?T("window.some-people-left"):T("window.the-queue-went"),96);
                ui.Type(T("window.refused-spoiled-ignored",grille.Right,spoiled,missed),186,320,904,50,24,Cream,true);
                ui.Type(g==0?T("tube.no-bonus-no"):last?T("tube.it-goes-on"):T("tube.up-to-cr",g),186,380,904,42,22,Teal,true);
                ui.Seal(state.Position,stampTime,prefs.calm,g==2?T("tube.commended"):g==1?T("tube.accepted"):T("tube.noted"));
                ui.Choice(T("tube.back-to-the"),focus,186,484,902,58);
                return;
            }
            var result=grille.Result;
            bool open=result==StampResult.Waiting,hurry=open&&grille.TurnLeft<2;
            ui.Box(-1200,-560,3680,1840,"081219c4");
            ui.Box(142,24,996,58,Base);ui.Box(142,24,9,58,hurry?Red:Gold);
            ui.Type(grille.Title.ToUpperInvariant(),168,28,440,50,22,Gold,true);
            ui.Type(T("window.refused",grille.Right),620,28,220,50,22,Cream,true);
            // One mark for each person in the queue. The shape carries the result as well as the colour.
            for(int i=0;i<Grievance.Count;i++)
            {
                var r=grille.ResultAt(i);float x=880+i*41;
                ui.Box(x,38,32,32,i==grille.Index?Gold:Line);if(i!=grille.Index)ui.Box(x+2,40,28,28,Base);
                ui.Type(r==StampResult.Refused?T("window.no"):r==StampResult.Waiting?"":"X",x,38,32,32,r==StampResult.Refused?16:22,i==grille.Index?Base:r==StampResult.Refused?Teal:Error,true,true);
            }
            ui.Box(142,84,996,8,Dim);ui.Box(142,84,996*grille.TurnLeft/grille.TurnLength,8,hurry?Error:Gold);

            // The person at the glass.
            ui.Box(142,112,996,196,Gold);ui.Box(148,118,984,184,Cream);
            ui.Type(T("window.at-the-window",grille.Index+1,Grievance.Count),172,124,560,30,17,"4d5b5c",true);
            ui.Type("\""+grille.Complaint+"\"",172,154,936,138,36,Base,true);

            string verdict=result==StampResult.Refused?T("window.refused-correctly"):result==StampResult.Mismatch?T("window.wrong-excuse"):
                result==StampResult.TooSoon?T("window.too-soon"):result==StampResult.Smudged?T("window.stamped-twice"):
                grille.Ready?T("window.stamp-one"):T("window.stamp-rising");
            bool good=result==StampResult.Refused,bad=!open&&!good;
            ui.Box(142,320,996,46,bad?Red:good?Teal:grille.Ready?Gold:Dim);
            if(open&&!grille.Ready)ui.Box(142,358,996*Mathf.Clamp01(grille.Age/grille.ReadTime),8,Gold);
            ui.Type(verdict,142,320,996,open&&!grille.Ready?38:46,24,open&&!grille.Ready||bad?Cream:Base,true,true);

            for(int i=0;i<Grievance.Lanes;i++)
            {
                float x=142+i*337;
                bool answer=grille.Reveal==i,mine=grille.Selected==i;
                ui.Zone(x,380,322,232);
                ui.Box(x,380,322,232,answer?Teal:mine&&bad?Red:Inks[i]);ui.Box(x+6,386,310,220,Cream);
                ui.Type(grille.Refusal(i),x+20,392,284,152,25,Base,true);
                ui.Box(x+6,554,310,52,answer?Teal:mine&&bad?Red:Base);
                ui.Type(answer?T("window.this-one"):mine&&bad?T("window.your-stamp"):keys[i],x+12,554,298,52,20,answer?Base:Cream,true,true);
            }
            float shout=Time.unscaledTime-flashAt;
            if(shout<.9f&&open){ui.Box(420,96,440,50,Base);ui.Type(flash,420,96,440,50,26,flashBad?Error:Gold,true,true);}
        }

        // Harness. The careful clerk reads for the shared word. The careless one always stamps the middle.
        int GrilleAnswer()
        {
            var slip=System.Array.Find(complaints.For(state.Day).slips,s=>s.complaint==grille.Complaint);
            for(int i=0;i<Grievance.Lanes;i++)if(grille.Refusal(i)==slip.refusal)return i;
            return -1;
        }
        IEnumerator GrilleRun(bool careful)
        {
            Require(rushPhase==0&&state.AtWindow&&grille.Index==0,"Window briefing");
            string own=$"{state.Day}-{(careful?"clean":"careless")}";
            bool first=filmed.Add("window-"+(careful?"clean":"careless"));
            if(first&&careful)yield return Shot("28-window-brief");
            Press(0);Require(rushPhase==1,"Shutter up");
            if(first&&careful)yield return GrilleKeys();
            int turn=0,seen=-1;bool shown=false;
            while(rushPhase==1)
            {
                GrilleFrame(.05f);
                if(rushPhase!=1)break;
                if(first&&!shown&&grille.Index==3&&grille.Ready){shown=true;yield return Shot("28-window-open-"+own);}
                if(seen!=grille.Index&&grille.Ready&&grille.Age>(careful?3:1.2f))
                {
                    seen=grille.Index;GrilleStamp(careful?GrilleAnswer():1);
                    if(first&&seen==3){Draw();yield return Shot("28-window-stamped-"+own);}
                }
                if(++turn%(quickRoute?200:20)==0)yield return null;
            }
            Require(rushPhase==2&&state.Commend.Length==state.Day,"Window return");
            Require(careful?grille.Grade==2&&grille.Right==Grievance.Count:grille.Grade==0,$"Window graded {grille.Grade} with {grille.Right}");
            if(first)yield return Shot("29-window-return-"+own);
            var read=Records.Load(book,file,out _);
            Require(read!=null&&read.Commend==state.Commend&&read.Tape==state.Tape,"Window bonus saved");
            Debug.Log($"DOO WINDOW day {state.Day} {(careful?"careful":"careless")} refused {grille.Right} grade {grille.Grade}");
            Press(0);Require(mode==Mode.Card,"Back to docket");
        }
        // The first two people are refused with real key and controller events, with a pause between.
        IEnumerator GrilleKeys()
        {
            var keyboard=InputSystem.AddDevice<Keyboard>();var controller=InputSystem.AddDevice<Gamepad>();keyTest=true;
            var arrows=new[]{Key.LeftArrow,Key.DownArrow,Key.RightArrow};
            var dpad=new[]{GamepadButton.DpadLeft,GamepadButton.DpadDown,GamepadButton.DpadRight};
            for(int i=0;i<2;i++)
            {
                float began=Time.realtimeSinceStartup;
                while(grille.Index!=i||!grille.Ready)
                {Require(Time.realtimeSinceStartup-began<12,"Stamp never ready");yield return null;}
                int lane=GrilleAnswer();
                // Held for several frames. A held key is still one stamp.
                if(i==0)InputSystem.QueueStateEvent(keyboard,new KeyboardState(arrows[lane]));
                else InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(dpad[lane]));
                for(int f=0;f<6;f++)yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.QueueStateEvent(controller,new GamepadState());yield return null;
                Require(grille.Right==i+1&&grille.Result==StampResult.Refused,"Window key "+i);
                if(i>0)break;
                float left=grille.Left;
                Back();Require(mode==Mode.Pause,"Pause the window");
                for(int f=0;f<20;f++)yield return null;
                Back();Require(mode==Mode.Rush&&rushPhase==1&&Mathf.Abs(grille.Left-left)<.001f,"Queue stops on pause");
            }
            keyTest=false;InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(controller);
        }
    }
}
