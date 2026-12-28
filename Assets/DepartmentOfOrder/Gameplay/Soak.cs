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
            Album("Evidence-Soak-"+Screen.height);
            Debug.Log($"DOO START soak {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName}");
            float began=Time.realtimeSinceStartup;
            var all=new List<float>();
            long settled=0,last=0;int shapes=0,lastShapes=0;
            Application.targetFrameRate=120;
            // Arrive over and over and set off in the same instant.
            for(int n=0;n<120;n++)
            {
                int place=new[]{1,2,5,1,4,6}[n%6];
                state=Office.Replay(book,391,week.Substring(0,n%3==0?0:n%week.Length));
                yield return Travel(place,n%2==1&&place!=1);
                for(int i=0;i<24;i++)Walk(Vector2.up*.3f,Vector2.zero,true);
                Require(walker.transform.position.y>-.1f,"No floor on arrival "+n+" in "+place);
                yield return null;
            }
            // The one recorded fall came here: a finished city, the title, then a new campaign at a run.
            quickRoute=true;
            for(int n=0;n<60;n++)
            {
                state=Office.Replay(book,391,week);
                yield return Travel(new[]{1,5,6}[n%3],true);
                yield return Travel(1,false,true);
                state=new Shift(391);staged.Clear();
                yield return Travel(1);
                yield return Route(6.1f,"door");
                Require(walker.transform.position.y>-.1f,"No floor in a new campaign "+n);
                if(n==0)
                {
                    for(int i=0;i<90;i++){Walk(Vector2.up,Vector2.zero,true);yield return null;}
                    Require(eye.transform.position.z<7.9f&&target?.id=="door","Eyes inside the Ministry doors");
                    Debug.Log($"DOO GROUND pressed against the doors at {eye.transform.position.z:F2}");
                }
            }
            // And if it ever happens again, the clerk is put back at the door and walks on.
            yield return Travel(1);
            dropped=true;Position(new Vector3(0,-3,0),0,0);Walk(Vector2.up,Vector2.zero,true);dropped=false;
            Require((walker.transform.position-entry).magnitude<.01f&&mode==Mode.Walk,"Put back at the door");
            yield return Route(6.1f,"door");Debug.Log("DOO GROUND a dropped clerk was put back and reached the door");
            quickRoute=false;
            Debug.Log($"DOO ARRIVALS 120 and 60 new campaigns, ground late {lateGround} times");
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
                        {ulong before=Cycles();int swept=System.GC.CollectionCount(0);long usual=0,count=0;
                        for(float start=Time.realtimeSinceStartup,t=0;t<5;t=Time.realtimeSinceStartup-start)
                        {
                            float along=Mathf.PingPong(t/2.5f,1);
                            walker.transform.position=new Vector3(0,.07f,open?Mathf.Lerp(-12,5,along):Mathf.Lerp(-5.5f,1.5f,along));
                            yaw=(t<2.5f?0:180)+Mathf.Sin(t*1.3f)*60;pitch=0;Look();
                            yield return null;float ms=Time.unscaledDeltaTime*1000;times.Add(ms);
                            ulong now=Cycles();int gone=System.GC.CollectionCount(0);usual+=(long)(now-before);count++;
                            if(ms>16.7f)Debug.Log($"DOO SOAK slow in {place} at {t:F1} s: {ms:F1} ms, own work {(now-before)/(double)(usual/count):F1}x usual, collections {gone-swept}");
                            before=now;swept=gone;
                        }}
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
