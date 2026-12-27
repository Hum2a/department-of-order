using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

namespace Veyr
{
    // Round and round the finished city for several minutes at the frame cap players get. Looks for
    // anything that slows down or piles up. Offscreen, like the other runs.
    public sealed partial class Session
    {
        IEnumerator SoakRun()
        {
            const int laps=7;
            evidence=Path.GetFullPath("Evidence-Soak-"+Screen.height);Directory.CreateDirectory(evidence);
            Debug.Log($"DOO START soak {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName}");
            float began=Time.realtimeSinceStartup;
            var all=new List<float>();
            long settled=0,last=0;int shapes=0,lastShapes=0;
            Application.targetFrameRate=120;
            for(int lap=1;lap<=laps;lap++)
            {
                var times=new List<float>();
                foreach(int place in new[]{1,2,3,4,5,6})
                {
                    state=Office.Replay(book,391,week);
                    yield return Travel(place);mode=Mode.Walk;Draw();
                    for(int i=0;i<30;i++)yield return null;
                    bool open=place==1||place>=5;
                    if(place!=3)
                        for(float start=Time.realtimeSinceStartup,t=0;t<5;t=Time.realtimeSinceStartup-start)
                        {
                            float along=Mathf.PingPong(t/2.5f,1);
                            walker.transform.position=new Vector3(0,.07f,open?Mathf.Lerp(-12,5,along):Mathf.Lerp(-5.5f,1.5f,along));
                            yaw=(t<2.5f?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();
                            yield return null;times.Add(Time.unscaledDeltaTime*1000);
                        }
                    // Leaf through the paperwork as well. Pages are where new shapes get made.
                    for(int n=2;n<40;n+=4)
                    {
                        state=Office.Replay(book,391,week.Substring(0,n));
                        if(state.Signed)continue;
                        focus=0;mode=Mode.Card;Draw();yield return null;
                        page=Mathf.Min(LastPage,n);mode=Mode.Journal;Draw();yield return null;
                    }
                    mode=Mode.Walk;
                }
                state=Office.Replay(book,391,week);
                yield return Resources.UnloadUnusedAssets();System.GC.Collect();yield return null;
                last=Profiler.GetTotalAllocatedMemoryLong();lastShapes=Resources.FindObjectsOfTypeAll<Mesh>().Length;
                if(lap==2){settled=last;shapes=lastShapes;}
                all.AddRange(times);Patrolled("lap "+lap,times);
                Debug.Log($"DOO SOAK lap {lap} {last/1048576f:F1} MiB held, {lastShapes} meshes, {Resources.FindObjectsOfTypeAll<Texture>().Length} textures, {Resources.FindObjectsOfTypeAll<GameObject>().Length} objects");
            }
            Patrolled("all",all);
            Debug.Log($"DOO SOAK {(Time.realtimeSinceStartup-began)/60:F1} minutes, {(last-settled)/1048576f:+0.0;-0.0} MiB and {lastShapes-shapes:+0;-0;0} meshes from lap 2 to lap {laps}");
            Require(last-settled<12*1048576,"Memory piles up");
            Require(lastShapes-shapes<20,"Meshes pile up");
            Debug.Log("DOO FINISH");Application.Quit(failed?9:0);
        }
    }
}
