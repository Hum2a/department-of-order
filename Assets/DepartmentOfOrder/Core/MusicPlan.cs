using System;

namespace Veyr
{
    // How the score enters, leaves and ducks. Pure C#, so the timing can be checked without Unity.
    // Conductor applies the plan; it keeps none of the fade or timing rules itself.
    public sealed class MusicPlan
    {
        public const float SilenceFade=1.2f;      // A tune asked to stop is gone after this.
        public const float StartupRise=2.5f;      // First tune after start-up.
        public const float AfterIntroWait=3f;     // Quiet after the intro before a tune may start.
        public const float AfterIntroRise=4f;     // How long that tune takes to rise.
        public const float SwitchMin=.8f,SwitchMax=1.7f,SwitchPoint=.4f;
        public const float ReleaseRate=.8f;       // A leaving tune's tail after the handover.
        public const float Debounce=.25f;         // A door opened and closed is not a change of tune.
        public const float SpeechDuck=.35f;       // About -9.1 dB under main speech.
        public const float PauseGain=.16f;
        public const float MasterRise=2f;         // Per second, towards the chosen player level.
        public const float DefaultScore=.45f;
        public const float TitleTrimDb=4f;

        public float Clock{get;private set;}
        public string Asked{get;private set;}="";
        public string Wanted{get;private set;}="";
        public float WaitLeft{get;private set;}
        public bool StartupPending{get;private set;}=true;
        public bool AfterIntroPending{get;private set;}
        public string Current{get;private set;}="";
        public float Level{get;private set;}
        public float CurrentBar{get;private set;}=1f;
        public float CurrentRise{get;private set;}
        public bool Stopping{get;private set;}
        public bool StartPending{get;private set;}
        public float PendingRise{get;private set;}
        public bool ReleasePending{get;private set;}
        bool tuneRequested;
        float askedAt;

        // What the player actually hears at their saved Score level, before any sting or note mix.
        public static float Mix(float score,bool mainSpeech,bool paused)
        {
            if(!(score>0))return 0;
            return score*(mainSpeech?SpeechDuck:1f)*(paused?PauseGain:1f);
        }
        // Street mutters borrow a cast voice but are Passing; only main speech lowers the music.
        public static bool MainSpeech(bool active,bool passing)=>active&&!passing;
        public static float SwitchSeconds(float barSeconds)=>barSeconds<SwitchMin?SwitchMin:barSeconds>SwitchMax?SwitchMax:barSeconds;
        public static float GainDb(float level)=>20f*(float)Math.Log10(level<=0?1e-9:level);
        public static int PhraseStart(int place,int phraseFrames,int length)
        {
            if(length<=0||phraseFrames<=0)return 0;
            return (int)((long)(place/phraseFrames)*phraseFrames%length);
        }

        public void Ask(string cue)
        {
            if(cue==null)cue="";
            if(cue==Asked)return;
            Asked=cue;askedAt=Clock;
        }

        void Settle()
        {
            if(Asked==Wanted)return;
            // Silence is immediate. A tune returning after silence starts its wait at once.
            // A change from one tune to another waits a moment so a passing menu does not flicker.
            if(Asked==""||Wanted==""||Clock-askedAt>=Debounce)SetWanted(Asked);
        }
        void SetWanted(string cue)
        {
            if(cue==Wanted)return;
            Wanted=cue;
            if(cue=="")
            {
                WaitLeft=0;
                if(tuneRequested||Current!=""){AfterIntroPending=true;StartupPending=false;}
                return;
            }
            tuneRequested=true;
            WaitLeft=AfterIntroPending?AfterIntroWait:0;
        }

        public void Update(float dt,Func<string,bool> ready)
        {
            if(dt<0)dt=0;
            Clock+=dt;
            Settle();
            if(Wanted!=""&&WaitLeft>0)WaitLeft=Math.Max(0,WaitLeft-dt);
            StartPending=false;
            if(Current=="")
            {
                Stopping=false;
                if(Wanted!=""&&WaitLeft<=0&&ready!=null&&ready(Wanted)&&!ReleasePending)
                {
                    PendingRise=StartupPending?StartupRise:AfterIntroPending?AfterIntroRise:0;
                    StartPending=true;
                }
                return;
            }
            if(Wanted=="")
            {
                Stopping=true;
                FadeToSilence(dt);
                return;
            }
            if(Wanted==Current)
            {
                if(Stopping){FadeToSilence(dt);return;}
                Recover(dt);
                return;
            }
            if(Stopping){FadeToSilence(dt);return;}
            if(ready==null||!ready(Wanted))
            {
                Recover(dt);
                return;
            }
            Level-=dt/SwitchSeconds(CurrentBar);
            if(Level<=SwitchPoint)
            {
                if(Level<0)Level=0;
                PendingRise=0;
                StartPending=true;
            }
        }
        // Called back half way through leaving, a tune climbs again. It never jumps.
        void Recover(float dt)=>Level=Math.Min(1,Level+dt/(CurrentRise>0?CurrentRise:SwitchSeconds(CurrentBar)));
        void FadeToSilence(float dt)
        {
            Level-=dt/SilenceFade;
            if(Level<=0){Level=0;ReleasePending=true;}
        }

        public void Started(string cue,float barSeconds)
        {
            Current=cue;CurrentBar=barSeconds>0?barSeconds:1f;CurrentRise=PendingRise;
            Level=CurrentRise>0?0:1;
            Stopping=false;StartPending=false;ReleasePending=false;
            StartupPending=false;AfterIntroPending=false;WaitLeft=0;PendingRise=0;
        }
        public void Released()
        {
            Current="";Level=0;CurrentRise=0;
            Stopping=false;StartPending=false;ReleasePending=false;
        }
    }
}
