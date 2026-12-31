using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // The screen page. A new screen has to be agreed to, or it goes back by itself.
    public sealed partial class Session
    {
        const int ScreenRow=4;
        const float ScreenTrial=10;
        int draftKind,draftWidth,draftHeight,trialShown;
        float trialEnds;
        bool whole;    // A check that has been given the whole screen.
        (int kind,int width,int height) kept;
        bool Trying=>trialEnds>0;

        static DisplayPlan Planned(int kind,int limit,int width,int height)
        {
            // Whichever screen the game is on, not always the first.
            var own=Screen.mainWindowDisplayInfo;
            return new DisplayPlan(own.width,own.height,own.refreshRate.value,kind,limit,width,height);
        }
        // Checks run in the window they were given.
        void ApplyScreen()
        {
            var plan=Planned(prefs.display,prefs.limit,prefs.screenWidth,prefs.screenHeight);
            if(testing&&!smooth){QualitySettings.vSyncCount=Given("-veySync",0);Application.targetFrameRate=-1;return;}
            QualitySettings.vSyncCount=plan.VSync;Application.targetFrameRate=plan.Cap;
            if(testing&&!whole||Application.isEditor)return;
            var mode=plan.Mode==ScreenKind.Borderless?FullScreenMode.FullScreenWindow:plan.Mode==ScreenKind.Exclusive?FullScreenMode.ExclusiveFullScreen:FullScreenMode.Windowed;
            if(Screen.width!=plan.Width||Screen.height!=plan.Height||Screen.fullScreenMode!=mode)Screen.SetResolution(plan.Width,plan.Height,mode);
        }
        void OpenScreen()
        {
            draftKind=prefs.display;draftWidth=prefs.screenWidth;draftHeight=prefs.screenHeight;trialEnds=0;
            Show(Mode.Screen);
        }
        bool Redrawn=>draftKind!=prefs.display||draftKind!=0&&(draftWidth!=prefs.screenWidth||draftHeight!=prefs.screenHeight);
        static List<(int w,int h)> Sizes()
        {
            var list=new List<(int w,int h)>();var own=Screen.mainWindowDisplayInfo;
            foreach(var r in Screen.resolutions)
                if(r.width>=1280&&r.height>=720&&r.width<=own.width&&r.height<=own.height&&!list.Contains((r.width,r.height)))list.Add((r.width,r.height));
            if(!list.Contains((own.width,own.height)))list.Add((own.width,own.height));
            return list;
        }
        void AdjustScreen(int d)
        {
            if(Trying){if(focus==0)KeepScreen();else ReturnScreen();return;}
            switch(focus)
            {
                // Direct3D 12 has no exclusive screen and quietly gives a borderless one, so it is not offered.
                case 0:draftKind=draftKind==0?2:0;break;
                case 1:
                    if(draftKind==0)break;
                    var sizes=Sizes();var plan=Planned(draftKind,prefs.limit,draftWidth,draftHeight);
                    int at=sizes.IndexOf((plan.Width,plan.Height));
                    var next=sizes[at<0?sizes.Count-1:(at+d+sizes.Count)%sizes.Count];draftWidth=next.w;draftHeight=next.h;break;
                case 2:prefs.limit=(prefs.limit+d+4)%4;ApplyScreen();break;
                default:
                    if(!Redrawn){Back();return;}
                    kept=(prefs.display,prefs.screenWidth,prefs.screenHeight);
                    prefs.display=draftKind;prefs.screenWidth=draftWidth;prefs.screenHeight=draftHeight;
                    ApplyScreen();trialEnds=Time.unscaledTime+ScreenTrial;focus=1;break;
            }
            Draw();
        }
        void KeepScreen(){trialEnds=0;SavePrefs();Show(Mode.Options,ScreenRow);}
        void ReturnScreen()
        {
            trialEnds=0;(prefs.display,prefs.screenWidth,prefs.screenHeight)=kept;
            draftKind=prefs.display;draftWidth=prefs.screenWidth;draftHeight=prefs.screenHeight;
            ApplyScreen();focus=0;Draw();
        }
        void ScreenTrialClock()
        {
            if(!Trying)return;
            if(Time.unscaledTime>=trialEnds){ReturnScreen();return;}
            int left=Mathf.CeilToInt(trialEnds-Time.unscaledTime);
            if(left!=trialShown){trialShown=left;Draw();}
        }
        string KindName(int kind)=>kind==2?T("screen.window"):T("screen.full");
        string LimitName(int limit)=>limit==0?T("screen.match"):limit==1?T("screen.sixty"):limit==2?T("screen.half"):T("screen.unlimited");
        void ScreenPage()
        {
            ui.Backdrop();ui.Slab(206,118,880,440,Red,14);ui.Slab(200,112,880,440,Base,14);
            ui.Headline(Trying?T("screen.keep-this"):T("screen.heading"),240,136,790,56,40,Cream,.6f);
            if(Trying)
            {
                ui.Type(T("screen.goes-back",Mathf.Max(0,Mathf.CeilToInt(trialEnds-Time.unscaledTime))),240,204,796,60,ScaleNumber,Cream);
                ui.Choice(T("screen.keep"),focus,240,300,800,48);
                ui.Choice(T("screen.go-back"),focus,240,356,800,48);
                return;
            }
            var plan=Planned(draftKind,prefs.limit,draftWidth,draftHeight);
            ui.Type(T("screen.explain"),240,204,796,60,ScaleNumber,Cream);
            ui.Choice(T("screen.display")+KindName(draftKind),focus,240,286,800,48);
            ui.Choice(T("screen.size")+plan.Width+" x "+plan.Height+(draftKind==0?T("screen.own-size"):""),focus,240,342,800,48);
            ui.Choice(T("screen.limit")+LimitName(prefs.limit),focus,240,398,800,48);
            ui.Choice(Redrawn?T("screen.use"):T("screen.return"),focus,240,470,800,48);
        }
    }
}
