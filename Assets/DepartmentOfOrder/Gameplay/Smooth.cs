using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using Debug=UnityEngine.Debug;

namespace Veyr
{
    // Opt-in with -veyReview -veySmooth, in a real window. Plays one short route with the player's
    // own settings and says how long every frame took to reach the next, and what was in the slow ones.
    public sealed partial class Session
    {
        bool smooth;
        string stretch="start",passage="curtain";
        long lastTick;int lastSwept;
        readonly Dictionary<string,List<float>> stretches=new Dictionary<string,List<float>>();
        void Clocked()
        {
            if(Frames.Book==null)return;
            FrameTimingManager.CaptureFrameTimings();
            if(FrameTimingManager.GetLatestTimings(1,latest)==1&&latest[0].frameStartTimestamp!=seen){seen=latest[0].frameStartTimestamp;timings.Add(latest[0]);}
            long now=Stopwatch.GetTimestamp();int swept=GC.CollectionCount(0);
            if(lastTick!=0)
            {
                double ms=(now-lastTick)*1000.0/Stopwatch.Frequency;string at=lastPlace;
                Frames.Book.Frame(ms,swept-lastSwept,at);
                if(!stretches.TryGetValue(at,out var list))stretches[at]=list=new List<float>(4096);
                list.Add((float)ms);
            }
            lastTick=now;lastSwept=swept;lastPlace=busy&&!playing?passage:stretch;
        }
        string lastPlace="start";
        // What the machine itself says about each frame, a few frames late.
        readonly FrameTiming[] latest=new FrameTiming[1];
        readonly List<FrameTiming> timings=new List<FrameTiming>(8192);
        ulong seen;

        // A number given on the command line, as in -veySync 0.
        static int Given(string name,int otherwise)
        {
            var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,name);
            return at>=0&&at+1<args.Length&&int.TryParse(args[at+1],out int n)?n:otherwise;
        }
        IEnumerator SmoothRun()
        {
            bool brief=Array.IndexOf(Environment.GetCommandLineArgs(),"-veyBrief")>=0;
            lively=true;whole=Array.IndexOf(Environment.GetCommandLineArgs(),"-veyFull")>=0;prefs.low=Array.IndexOf(Environment.GetCommandLineArgs(),"-veyLow")>=0;prefs.tube=2;prefs.display=Given("-veyKind",0);Apply();
            QualitySettings.vSyncCount=Given("-veySync",QualitySettings.vSyncCount);Application.targetFrameRate=Given("-veyCap",Application.targetFrameRate);QualitySettings.maxQueuedFrames=Given("-veyQueue",QualitySettings.maxQueuedFrames);
            var shown=Screen.mainWindowDisplayInfo;
            yield return new WaitForSecondsRealtime(1);
            double hz=Screen.currentResolution.refreshRateRatio.value;
            Debug.Log($"DOO START smooth {Screen.width}x{Screen.height} {Screen.fullScreenMode} on {hz:F1} Hz, vsync {QualitySettings.vSyncCount}, limit {Application.targetFrameRate}, {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsDeviceType}, {(prefs.low?"low":"medium")}, queue {QualitySettings.maxQueuedFrames}, display {shown.width}x{shown.height} at {shown.refreshRate.value:F0}, first frame {Time.realtimeSinceStartup:F2} s after the engine");
            IEnumerator Hold(string name,float seconds,Action<float> move=null)
            {
                stretch=name;float began=Time.realtimeSinceStartup;
                for(float t=0;t<seconds;t=Time.realtimeSinceStartup-began){move?.Invoke(t);yield return null;}
            }
            Action<float> stroll=t=>{
                bool open=Outside;float along=Mathf.PingPong(t/5,1);
                walker.transform.position=new Vector3(0,.07f,open?Mathf.Lerp(-12,5,along):Mathf.Lerp(-5.5f,1.5f,along));
                yaw=(t%10<5?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();};
            yield return Hold("settling",1);
            Frames.Book=new FrameLedger(24000);lastTick=0;
            yield return Hold("title",brief?1:3);
            foreach(int round in brief?new[]{1}:new[]{1,2})
            {
                state=Office.Replay(book,391,week.Substring(0,round==1?0:30));
                foreach(int place in brief?new[]{1,4}:round==1?new[]{1,2,3,4}:new[]{5,2,6})
                {
                    destination=4;passage="curtain to "+place+(place==2?" again":"");if(round==1&&place==2)passage="curtain to 2";
                    yield return Travel(place);
                    yield return Hold("walk "+place,place==3?1.5f:5,stroll);
                }
            }
            if(brief)
            {
                // The same loop with nothing to draw or move. Whatever is late here is not the game's own work.
                quarter.gameObject.SetActive(false);eye.enabled=false;ui.gameObject.SetActive(false);
                yield return Hold("nothing at all",4);
                quarter.gameObject.SetActive(true);eye.enabled=true;ui.gameObject.SetActive(true);
            }
            else{
            passage="curtain to 2 again";yield return Travel(2);
            state=Office.Replay(book,391,week.Substring(0,30));
            for(int n=0;n<6;n++)
            {
                if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                way=1;Show(Mode.Card);yield return Hold("page",1.4f);
                for(int f=0;mode==Mode.Card&&f<Current.options.Length;f++){focus=f;stretch="stamp";Choose();}
                yield return Hold("stamp",1.5f);
            }
            foreach(var next in new[]{Mode.Journal,Mode.Options,Mode.Honours,Mode.Pause}){page=0;Show(next);yield return Hold("page",1);}
            Show(Mode.Walk);}
            var done=Frames.Book;Frames.Book=null;
            foreach(var s in stretches)
            {
                var v=s.Value.OrderBy(x=>x).ToArray();if(v.Length==0)continue;
                int worst=Mathf.Max(1,Mathf.CeilToInt(v.Length*.01f));
                Debug.Log($"DOO SMOOTH {s.Key}: {v.Length} frames, median {v[v.Length/2]:F1}, slowest 1% {v.Skip(v.Length-worst).Average():F1}, longest {v[v.Length-1]:F1} ms; over 16.7: {v.Count(x=>x>16.7f)}, 25: {v.Count(x=>x>25)}, 50: {v.Count(x=>x>50)}, 100: {v.Count(x=>x>100)}");
            }
            foreach(string line in done.Report(hz).Split('\n'))Debug.Log("DOO SMOOTH all "+line);
            // What the game itself did in each frame, leaving out the wait for the screen. Other programs
            // spoil the figures above far more than these.
            var own=timings.Select(t=>t.cpuMainThreadFrameTime-t.cpuMainThreadPresentWaitTime).OrderBy(t=>t).ToArray();
            if(own.Length>100)Debug.Log($"DOO SMOOTH own work {own.Length} frames: median {own[own.Length/2]:F1}, p99 {own[(int)(own.Length*.99f)]:F1}, most {own[own.Length-1]:F1} ms; over 10: {own.Count(t=>t>10)}, 16.7: {own.Count(t=>t>16.7)}, 25: {own.Count(t=>t>25)}, 50: {own.Count(t=>t>50)}");
            foreach(bool late in new[]{false,true})
            {
                var some=timings.Where(t=>t.cpuFrameTime>16.7==late).ToArray();if(some.Length==0)continue;
                Debug.Log($"DOO SMOOTH {(late?"late":"prompt")} frames {some.Length}: whole {some.Average(t=>t.cpuFrameTime):F1}, main {some.Average(t=>t.cpuMainThreadFrameTime):F1}, waiting to show {some.Average(t=>t.cpuMainThreadPresentWaitTime):F1}, render thread {some.Average(t=>t.cpuRenderThreadFrameTime):F1}, graphics chip {some.Average(t=>t.gpuFrameTime):F1} ms");
            }
            Debug.Log("DOO FINISH");Application.Quit(failed?9:0);
        }
    }
}
