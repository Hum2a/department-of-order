using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Veyr
{
    // Opt-in with -veyReview -veyProbe. Says what a slow frame was made of and what the memory is spent on.
    public sealed partial class Session
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr GetCurrentThread();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(IntPtr thread,out ulong cycles);
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct Counts{public uint size,faults;public UIntPtr peakSet,set,peakPaged,paged,peakPool,pool,page,peakPage,own;}
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
        [System.Runtime.InteropServices.DllImport("kernel32.dll",EntryPoint="K32GetProcessMemoryInfo")] static extern bool Memory(IntPtr process,ref Counts counts,uint size);
        static float Private(){var c=new Counts();c.size=(uint)System.Runtime.InteropServices.Marshal.SizeOf<Counts>();return Memory(GetCurrentProcess(),ref c,c.size)?(ulong)c.own/1048576f:0;}
        // Every thread in the game, so a wait can be laid at the right door.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct Row{public uint size,usage,id,owner;public int basic,delta;public uint flags;}
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr CreateToolhelp32Snapshot(uint what,uint process);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool Thread32First(IntPtr shot,ref Row row);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool Thread32Next(IntPtr shot,ref Row row);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr OpenThread(uint access,bool inherit,uint id);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern int GetThreadDescription(IntPtr thread,out IntPtr words);
        [System.Runtime.InteropServices.DllImport("ntdll.dll")] static extern int NtQueryInformationThread(IntPtr thread,int kind,out IntPtr value,int size,IntPtr back);
        [System.Runtime.InteropServices.DllImport("kernel32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern bool GetModuleHandleExW(uint flags,IntPtr at,out IntPtr module);
        [System.Runtime.InteropServices.DllImport("kernel32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern uint GetModuleFileNameW(IntPtr module,System.Text.StringBuilder name,uint size);
        sealed class Labourer{public IntPtr handle;public string name;public ulong before;}
        readonly Dictionary<uint,Labourer> crew=new Dictionary<uint,Labourer>();
        void Muster()
        {
            var shot=CreateToolhelp32Snapshot(4,0);var row=new Row();row.size=(uint)System.Runtime.InteropServices.Marshal.SizeOf<Row>();uint own=GetCurrentProcessId();
            for(bool more=Thread32First(shot,ref row);more;more=Thread32Next(shot,ref row))
            {
                if(row.owner!=own||crew.ContainsKey(row.id))continue;
                var h=OpenThread(0x40,false,row.id);if(h==IntPtr.Zero)continue;
                string name="";if(GetThreadDescription(h,out var words)>=0&&words!=IntPtr.Zero)name=System.Runtime.InteropServices.Marshal.PtrToStringUni(words);
                if(NtQueryInformationThread(h,9,out var start,IntPtr.Size,IntPtr.Zero)>=0&&GetModuleHandleExW(6,start,out var module)){var b=new System.Text.StringBuilder(260);GetModuleFileNameW(module,b,260);name+=" ("+System.IO.Path.GetFileName(b.ToString())+")";}
                QueryThreadCycleTime(h,out var c);crew[row.id]=new Labourer{handle=h,name=name+" "+row.id,before=c};
            }
            CloseHandle(shot);
        }
        // Who has worked since the last call, busiest first.
        string Roll(bool say)
        {
            var list=new List<(string,ulong)>();
            foreach(var h in crew.Values){if(!QueryThreadCycleTime(h.handle,out var c))continue;if(say)list.Add((h.name,c-h.before));h.before=c;}
            return say?string.Join("; ",list.OrderByDescending(v=>v.Item2).Take(4).Select(v=>$"{v.Item1} {v.Item2/1e6:F0}")):"";
        }
        static ulong Cycles(){QueryThreadCycleTime(GetCurrentThread(),out var c);return c;}
#else
        void Muster(){}
        string Roll(bool say)=>"";
        static ulong Cycles()=>0;
        static float Private()=>0;
#endif
        readonly Dictionary<string,ProfilerRecorder> counters=new Dictionary<string,ProfilerRecorder>();

        IEnumerator ProbeRun()
        {
            Album("Evidence-Probe-"+Screen.height);
            using(var self=System.Diagnostics.Process.GetCurrentProcess())
                Debug.Log($"DOO PROBE start-up {(DateTime.Now-self.StartTime).TotalSeconds:F2} s from launch to the first run frame, engine clock {Time.realtimeSinceStartup:F2} s");
            Debug.Log($"DOO START probe {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} / {SystemInfo.processorType} / {SystemInfo.systemMemorySize} MB, incremental collection {UnityEngine.Scripting.GarbageCollector.isIncremental}, slice {UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds/1e6f:F1} ms");
            foreach(var n in new[]{"Total Used Memory","Total Reserved Memory","GC Used Memory","GC Reserved Memory","Gfx Used Memory","Gfx Reserved Memory","Audio Used Memory","System Used Memory"})
                counters[n]=ProfilerRecorder.StartNew(ProfilerCategory.Memory,n);
            foreach(var n in new[]{"Draw Calls Count","SetPass Calls Count","Triangles Count","Shadow Casters Count"})
                counters[n]=ProfilerRecorder.StartNew(ProfilerCategory.Render,n);
            Application.targetFrameRate=120;
            state=Office.Replay(book,391,week);Ledger("at the start");
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyLooks")>=0){yield return Looks();Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyPauses")>=0){yield return Pauses();Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veySkips")>=0){yield return Skips();Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyCases")>=0){yield return Cases();Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyEndings")>=0){yield return Finales();Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            foreach(int round in new[]{1,2})
                foreach(int place in new[]{1,2,3,4,5,6})
                {
                    float began=Time.realtimeSinceStartup,worst=0;var trip=StartCoroutine(Travel(place));
                    while(busy||area!=place){yield return null;worst=Mathf.Max(worst,Time.unscaledDeltaTime*1000);}
                    Debug.Log($"DOO PROBE load round {round} place {place} {Time.realtimeSinceStartup-began:F2} s, longest frame {worst:F0} ms");
                    if(round==2)Ledger("place "+place);
                }
            // The same loop with nothing to draw or move. Whatever is slow here is the computer, not the game.
            yield return Travel(1);mode=Mode.Walk;Draw();
            var room=quarter.gameObject;room.SetActive(false);eye.enabled=false;ui.gameObject.SetActive(false);
            yield return Sample("empty",30,null);
            room.SetActive(true);eye.enabled=true;ui.gameObject.SetActive(true);
            foreach(int round in new[]{1,2})
                foreach(int place in new[]{1,2,4,5,6})
                {
                    yield return Travel(place);mode=Mode.Walk;Draw();for(int i=0;i<30;i++)yield return null;
                    bool open=place==1||place>=5;
                    yield return Sample("place "+place+" round "+round,12,t=>{
                        float along=Mathf.PingPong(t/5,1);
                        walker.transform.position=new Vector3(0,.07f,open?Mathf.Lerp(-12,5,along):Mathf.Lerp(-5.5f,1.5f,along));
                        yaw=(t%10<5?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();});
                }
            yield return Travel(2);
            foreach(var next in new[]{Mode.Title,Mode.Card,Mode.Journal,Mode.Pause,Mode.Options,Mode.Bindings,Mode.Dossier,Mode.Carbon,Mode.Honours,Mode.Credits,Mode.Card,Mode.Options,Mode.Honours})
            {
                state=Office.Replay(book,391,next==Mode.Card?week.Substring(0,30):week);page=0;sheet=0;wire=null;grille=null;rush=null;
                bool opened=false;
                yield return Sample("page "+next,2,t=>{if(!opened){opened=true;ulong was=Cycles();Show(next);ulong shown=Cycles();Draw();Debug.Log($"DOO PROBE   opening {next}: {(shown-was)/1e6:F1} Mcycles to show, {(Cycles()-shown)/1e6:F1} to draw");}});
                mode=Mode.Walk;Draw();yield return null;
            }
            yield return Desks("");
            for(int sitting=1;sitting<=2;sitting++)
            {
                for(int n=0;n<week.Length;n++)
                {
                    state=Office.Replay(book,391,week.Substring(0,n));
                    if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                    if(state.Local==0){yield return Travel(new[]{1,5,6}[state.Day%3]);yield return Travel(2);}
                    focus=0;mode=Mode.Card;Draw();yield return null;
                    page=LastPage;mode=Mode.Journal;Draw();yield return null;mode=Mode.Walk;
                }
                yield return Travel(1);yield return Resources.UnloadUnusedAssets();GC.Collect();yield return null;
                Ledger("after ten days, sitting "+sitting);
            }
            foreach(var c in counters.Values)c.Dispose();counters.Clear();
            Debug.Log("DOO FINISH");Application.Quit(failed?9:0);
        }
        // Every ending as a player sees it: once at its own pace, then again hurried from cut to cut.
        // Names every slow frame while it runs: this thread's own work, everybody's work, and what the memory did.
        IEnumerator Trace(string tag,float over=14)
        {
            float mustered=0;int resting=0;
            var self=System.Diagnostics.Process.GetCurrentProcess();
            ulong before=Cycles();int swept=GC.CollectionCount(0);long heap=GC.GetTotalMemory(false);double all=self.TotalProcessorTime.TotalMilliseconds;
            while(true)
            {
                yield return null;
                float ms=Time.unscaledDeltaTime*1000;ulong now=Cycles();int gone=GC.CollectionCount(0);long full=GC.GetTotalMemory(false);double sum=self.TotalProcessorTime.TotalMilliseconds;
                bool slow=ms>over;string roll=Roll(slow);
                // Counting heads takes about 60 ms, so the two frames after it are not the game's.
                bool counted=resting>0;resting--;bool counting=Time.realtimeSinceStartup>mustered;
                if(counting){resting=2;mustered=Time.realtimeSinceStartup+20;Muster();}
                if(slow&&!counted)
                {
                    int shot=stage?stage.CurrentShot:shots?shots.CurrentShot:0;
                    Debug.Log($"DOO WATCH {tag} frame {Time.frameCount} at {Time.realtimeSinceStartup:F2} shot {shot}: {ms:F1} ms, own {(now-before)/1e6:F1} Mcycles, all threads {sum-all:F0} ms, collections {gone-swept}, heap {heap/1048576f:F1} to {full/1048576f:F1} MiB; {roll}");
                }
                before=now;swept=gone;heap=full;all=sum;
            }
        }
        // Every case as the player opens it, and again after each answer.
        IEnumerator Cases()
        {
            yield return Travel(2);int cases=0;
            for(int n=0;n<week.Length;n++)
            {
                state=Office.Replay(book,391,week.Substring(0,n));
                if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                var card=Current;if(!card.IsCase)continue;
                var before=state;string name=$"70-case-{card.Day:00}-{card.id}-";cases++;
                focus=0;page=0;Show(Mode.Card);Draw();yield return Shot(name+"open");
                for(int k=0;k<card.options.Length;k++)
                {
                    var filed=Office.File(book,before,new FileDecision(card.id,k));
                    if(!filed.Accepted)
                    {
                        // Beyond this clerk's purse or rank. Another career could have chosen it, so find one that did.
                        Shift found=null;
                        for(int seed=0;seed<4000&&found==null;seed++)found=Career(seed,n,k);
                        Require(found!=null,"Nobody could ever choose "+card.id+"."+k);
                        state=found;
                    }
                    else state=filed.State;
                    lastForecast=before.Preview(card,k,words);reply=card.options[k].reply;focus=0;stampTime=Time.unscaledTime-5;
                    Show(Mode.Stamp);Draw();yield return Shot(name+k);
                }
            }
            Debug.Log($"DOO CASES {cases} photographed");
        }
        // A clerk who picks at random up to file n and then answers it with k, or nobody if that is refused.
        Shift Career(int seed,int n,int k)
        {
            var dice=new System.Random(seed);var s=Office.Replay(book,391,"");
            for(int i=0;i<=n;i++)
            {
                if(s.Signed)s=Office.Advance(book,s,new StartShift(s.Day+1)).State;
                var card=book.cards[s.Position];int first=i==n?k:dice.Next(card.options.Length);StepResult(card,first);
                void StepResult(Card c,int pick)
                {
                    var r=Office.File(book,s,new FileDecision(c.id,pick));
                    for(int j=0;j<c.options.Length&&!r.Accepted&&i<n;j++)r=Office.File(book,s,new FileDecision(c.id,j));
                    s=r.Accepted?r.State:null;
                }
                if(s==null)return null;
            }
            return s;
        }
        // The endings pressed through by hand, as fast as the machine goes and then at a player's pace.
        IEnumerator Skips()
        {
            foreach(int cap in new[]{-1,120})
            {
                Application.targetFrameRate=cap;var watch=StartCoroutine(Trace("limit "+cap));
                yield return Travel(1);yield return LiveChecks();
                StopCoroutine(watch);
            }
        }
        IEnumerator Finales()
        {
            var tapes=new[]{week,
                "1000102111200000110011001111001110121000001011000010100021111011100010010000",
                "0121102011221110001010011011010001111012002000200100100120000111010101101210",
                "1021011021010120111002011000200021010001111000210000111100001001100110111000"};
            foreach(bool hurried in new[]{false,true})
                foreach(string tape in tapes)
                {
                    state=Office.Replay(book,391,tape);var ending=state.Outcome;
                    Require(ending!=Ending.Pending,"No ending to time");
                    yield return Travel(1);quarter.bare=false;quarter.Apply(state,prefs.calm,book,words);
                    for(int i=0;i<30;i++)yield return null;
                    busy=true;film=true;var times=new List<float>();var turns=new List<ulong>();var notes=new List<(int shot,float t,float ms,ulong cycles,int swept)>();
                    StartCoroutine(ending==Ending.Ascension?PlayAscension():PlayShots(ending));
                    ulong before=Cycles();int swept=GC.CollectionCount(0);float held=0;
                    while(playing)
                    {
                        yield return null;
                        if(!playing)break;
                        float ms=Time.unscaledDeltaTime*1000;ulong now=Cycles();int gone=GC.CollectionCount(0);
                        int shot=stage?stage.CurrentShot:shots?shots.CurrentShot:0;float t=stage?stage.CurrentTime:shots?shots.CurrentTime:0;
                        times.Add(ms);turns.Add(now-before);if(ms>14)notes.Add((shot,t,ms,now-before,gone-swept));
                        before=now;swept=gone;
                        held+=ms/1000;if(hurried&&held>1.5f){held=0;nextBeat=true;}
                    }
                    film=false;busy=false;openFinaleAfterScene=false;
                    double usual=Math.Max(1,turns.OrderBy(v=>v).ElementAt(turns.Count/2));
                    foreach(var n in notes)Debug.Log($"DOO PROBE   slow in {ending} shot {n.shot} at {n.t:F2} s: {n.ms:F1} ms, own work {n.cycles/usual:F1}x usual, collections {n.swept}");
                    Patrolled("ending "+ending+(hurried?" hurried":" in full"),times);
                }
        }
        IEnumerator Desks(string tag)
        {
            // The last of each desk job, opened and worked as the game does it.
            foreach(string job in new[]{"tube","broadcast","window"})
            {
                int at=-1;
                for(int n=week.Length-1;n>0&&at<0;n--)
                {
                    state=Office.Replay(book,391,week.Substring(0,n));
                    if(!state.Signed&&RushDue&&(state.AtWindow?"window":state.OnAir?"broadcast":"tube")==job)at=n;
                }
                Require(at>0,"No "+job+" to time");if(at<0)continue;
                yield return Travel(2);NextFile();for(int i=0;i<60;i++)yield return null;
                focus=0;ChooseRush();
                yield return Sample("desk job "+job+" on day "+state.Day+tag,8,t=>{if(mode==Mode.Rush&&rushPhase==1)RushFrame(Mathf.Min(.1f,Time.unscaledDeltaTime));});
                Hush();rush=null;wire=null;grille=null;rushPhase=0;mode=Mode.Walk;Draw();
            }
        }
        // Where do the odd long waits come from? The same quiet loop with and without the game's own limit.
        IEnumerator Pauses()
        {
            Font.textureRebuilt+=font=>Debug.Log($"DOO PROBE   letters redrawn for {font.name} at {Time.realtimeSinceStartup:F1}, {font.material.mainTexture.width}x{font.material.mainTexture.height}");
            yield return Travel(1);mode=Mode.Walk;Draw();
            foreach(int cap in new[]{120})
            {
                Application.targetFrameRate=cap;
                quarter.gameObject.SetActive(false);eye.enabled=false;ui.gameObject.SetActive(false);
                yield return Sample("nothing drawn, limit "+cap,16,null);
                quarter.gameObject.SetActive(true);eye.enabled=true;ui.gameObject.SetActive(true);
                bool opened=false;yield return Sample("card page, limit "+cap,8,t=>{if(!opened){opened=true;state=Office.Replay(book,391,week.Substring(0,30));Show(Mode.Card);Draw();}});
                mode=Mode.Walk;Draw();
            }
            foreach(int cap in new[]{120,-1,120})
            {
                Application.targetFrameRate=cap;
                yield return Desks(", limit "+cap);
            }
        }
        // As fast as the machine can go, one saving at a time, in the two heaviest streets.
        IEnumerator Looks()
        {
            var pipe=(UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
            foreach(int place in new[]{5,1})
            {
                prefs.low=false;Apply();yield return Travel(place);mode=Mode.Walk;Draw();for(int i=0;i<60;i++)yield return null;
                foreach(string look in new[]{"medium","medium no copies","medium two cascades","low","low one cascade","low one cascade no shade"})
                {
                    prefs.low=look.StartsWith("low");Apply();Application.targetFrameRate=-1;
                    bool copies=look=="medium"||look=="low";pipe.supportsCameraOpaqueTexture=copies;pipe.supportsCameraDepthTexture=copies;
                    pipe.shadowCascadeCount=look.Contains("cascade")?1:4;Shade(pipe,!look.Contains("no shade"));
                    if(look=="medium two cascades")pipe.shadowCascadeCount=2;
                    for(int i=0;i<20;i++)yield return null;
                    var times=new List<float>();float began=Time.realtimeSinceStartup;
                    for(float t=0;t<5;t=Time.realtimeSinceStartup-began)
                    {
                        walker.transform.position=new Vector3(0,.07f,Mathf.Lerp(-12,5,Mathf.PingPong(t/2.5f,1)));yaw=(t<2.5f?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();
                        yield return null;times.Add(Time.unscaledDeltaTime*1000);
                    }
                    Patrolled(look+", place "+place,times);
                    walker.transform.position=new Vector3(0,.07f,-6);yaw=0;Look();yield return Shot("50-"+place+"-"+look.Replace(' ','-'));
                }
            }
            prefs.low=false;pipe.supportsCameraOpaqueTexture=pipe.supportsCameraDepthTexture=false;pipe.shadowCascadeCount=4;Shade(pipe,true);Apply();
        }
        IEnumerator Sample(string name,float seconds,Action<float> move)
        {
            var times=new List<float>();var turns=new List<ulong>();var notes=new List<(float t,float ms,ulong cycles,int swept,long heap)>();
            float began=Time.realtimeSinceStartup;ulong before=Cycles();int swept=GC.CollectionCount(0);long heap=GC.GetTotalMemory(false),made=0;
            for(float t=0;t<seconds;t=Time.realtimeSinceStartup-began)
            {
                move?.Invoke(t);yield return null;
                float ms=Time.unscaledDeltaTime*1000;ulong now=Cycles();int gone=GC.CollectionCount(0);long full=GC.GetTotalMemory(false);
                if(full>heap)made+=full-heap;
                times.Add(ms);turns.Add(now-before);
                if(ms>(Application.targetFrameRate>0?14:8))notes.Add((t,ms,now-before,gone-swept,full-heap));
                before=now;swept=gone;heap=full;
            }
            var sorted=turns.OrderBy(v=>v).ToArray();double usual=Math.Max(1,sorted[sorted.Length/2]);
            string C(string n)=>counters.TryGetValue(n,out var r)&&r.Valid?r.LastValue.ToString():"-";
            Debug.Log($"DOO PROBE {name}: {made/1024f/times.Count:F2} KB made per frame, own work {usual/1e6:F2} Mcycles usual, {sorted[(int)(sorted.Length*.99f)]/1e6:F2} p99, {sorted[sorted.Length-1]/1e6:F2} most; draws {C("Draw Calls Count")}, passes {C("SetPass Calls Count")}, triangles {C("Triangles Count")}, casters {C("Shadow Casters Count")}");
            foreach(var n in notes)Debug.Log($"DOO PROBE   slow at {n.t:F2} s ({began+n.t:F1} on the clock): {n.ms:F1} ms, own work {n.cycles/usual:F1}x usual, collections {n.swept}, heap {n.heap/1024f:+0;-0} KB");
            Patrolled(name,times);
        }
        void Ledger(string when)
        {
            const float M=1048576f;
            string line="";foreach(var c in counters)if(c.Value.Valid&&c.Key.EndsWith("Memory"))line+=$", {c.Key.Replace(" Memory","")} {c.Value.CurrentValue/M:F0}";
            Debug.Log($"DOO PROBE memory {when}: private {Private():F0}, {line.TrimStart(',',' ')}, held {Profiler.GetTotalAllocatedMemoryLong()/M:F0}, driver {Profiler.GetAllocatedMemoryForGraphicsDriver()/M:F0}");
            void Kind<T>(string what,int show) where T:UnityEngine.Object
            {
                var found=Resources.FindObjectsOfTypeAll<T>().Select(o=>(o,Profiler.GetRuntimeMemorySizeLong(o))).OrderByDescending(p=>p.Item2).ToArray();
                Debug.Log($"DOO PROBE   {what} {found.Length}, {found.Sum(p=>p.Item2)/M:F1} MiB: "+string.Join("; ",found.Take(show).Select(p=>$"{p.o.name}{(p.o is Texture t?" "+t.width+"x"+t.height+" "+t.graphicsFormat:"")} {p.Item2/M:F1}")));
            }
            Kind<RenderTexture>("render targets",14);Kind<Texture2D>("pictures",8);Kind<Mesh>("meshes",8);Kind<AudioClip>("sounds",12);Kind<Font>("fonts",4);
        }
    }
}
