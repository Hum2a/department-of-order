using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

namespace Veyr
{
    // Opt-in with -veyReview -veyProbe. Says what a slow frame was made of and what the memory is spent on.
    public sealed partial class Session
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr GetCurrentThread();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(IntPtr thread,out ulong cycles);
        static ulong Cycles(){QueryThreadCycleTime(GetCurrentThread(),out var c);return c;}
#else
        static ulong Cycles()=>0;
#endif
        static float Private(){using var p=System.Diagnostics.Process.GetCurrentProcess();return p.PrivateMemorySize64/1048576f;}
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
            state=Office.Replay(book,391,week);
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
                if(ms>14)notes.Add((t,ms,now-before,gone-swept,full-heap));
                before=now;swept=gone;heap=full;
            }
            var sorted=turns.OrderBy(v=>v).ToArray();double usual=Math.Max(1,sorted[sorted.Length/2]);
            string C(string n)=>counters.TryGetValue(n,out var r)&&r.Valid?r.LastValue.ToString():"-";
            Debug.Log($"DOO PROBE {name}: {made/1024f/times.Count:F2} KB made per frame, own work {usual/1e6:F2} Mcycles usual, {sorted[(int)(sorted.Length*.99f)]/1e6:F2} p99, {sorted[sorted.Length-1]/1e6:F2} most; draws {C("Draw Calls Count")}, passes {C("SetPass Calls Count")}, triangles {C("Triangles Count")}, casters {C("Shadow Casters Count")}");
            foreach(var n in notes)Debug.Log($"DOO PROBE   slow at {n.t:F2} s: {n.ms:F1} ms, own work {n.cycles/usual:F1}x usual, collections {n.swept}, heap {n.heap/1024f:+0;-0} KB");
            Patrolled(name,times);
        }
        void Ledger(string when)
        {
            const float M=1048576f;
            string line="";foreach(var c in counters)if(c.Value.Valid&&c.Key.EndsWith("Memory"))line+=$", {c.Key.Replace(" Memory","")} {c.Value.CurrentValue/M:F0}";
            Debug.Log($"DOO PROBE memory {when}: private {Private():F0} MiB{line}, held {Profiler.GetTotalAllocatedMemoryLong()/M:F0}, driver {Profiler.GetAllocatedMemoryForGraphicsDriver()/M:F0}");
            void Kind<T>(string what,int show) where T:UnityEngine.Object
            {
                var found=Resources.FindObjectsOfTypeAll<T>().Select(o=>(o,Profiler.GetRuntimeMemorySizeLong(o))).OrderByDescending(p=>p.Item2).ToArray();
                Debug.Log($"DOO PROBE   {what} {found.Length}, {found.Sum(p=>p.Item2)/M:F1} MiB: "+string.Join("; ",found.Take(show).Select(p=>$"{p.o.name}{(p.o is Texture t?" "+t.width+"x"+t.height+" "+t.graphicsFormat:"")} {p.Item2/M:F1}")));
            }
            Kind<RenderTexture>("render targets",14);Kind<Texture2D>("pictures",8);Kind<Mesh>("meshes",8);Kind<AudioClip>("sounds",12);Kind<Font>("fonts",4);
        }
    }
}
