using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    // Walks a clerk-sized capsule over every reachable quarter metre of each scene. Every
    // object with a prompt must be in reach and there must be no way out of the set.
    public sealed class Sweep
    {
        const float Cell=.25f,Radius=.31f,Reach=3.28f,Step=.28f;
        static readonly int[] Areas={1,2,3,4,5,6};

        [UnityTest] public IEnumerator EverythingWithAPromptCanBeReached([ValueSource(nameof(Areas))] int area)
        {
            yield return SceneManager.LoadSceneAsync(area,LoadSceneMode.Single);
            yield return null;
            var q=Object.FindAnyObjectByType<Quarter>();
            var book=Records.Open();
            // An arrival, then the busiest evening, when the tram stands in the square. Then both
            // again on the last day, with every improvement in the way.
            foreach(var (state,built) in new[]{(Office.Replay(book,391,""),1),(Office.Replay(book,391,"0000000110221"),2),(Office.Replay(book,391,""),10),(Office.Replay(book,391,"0000000110221"),10)})
            {
                q.Apply(state,true,book,Records.OpenPhrases());q.Improve(built);Physics.SyncTransforms();
                var start=new Vector3(0,0,area==1||area>=5?state.Signed?5.47f:Quarter.Arrival(area):area==3?-.68f:-5.96f);
                var seen=Flood(start,area);
                Debug.Log($"DOO SWEEP {SceneManager.GetActiveScene().name} {(state.Signed?"evening":"morning")} improvements to day {built} {seen.Count} cells, {seen.Count*Cell*Cell:F0} square metres, {q.points.Length} prompts");
                Assert.Greater(seen.Count,area==3?20:200);
                // Nor may the clerk stand inside anything the Ministry built. People still give way instead.
                var ghosts=new SortedSet<string>();
                if(built==10)for(int i=0;i<q.works.Length;i++)
                    if(q.works[i])foreach(var part in q.works[i].GetComponentsInChildren<MeshRenderer>())
                    {
                        var b=part.bounds;
                        if(part.GetComponentInParent<Citizen>()||b.max.y<.4f||b.min.y>1.5f)continue;
                        foreach(var foot in seen.Values)
                        {
                            float dx=Mathf.Max(0,Mathf.Abs(foot.x-b.center.x)-b.extents.x),dz=Mathf.Max(0,Mathf.Abs(foot.z-b.center.z)-b.extents.z);
                            if(dx*dx+dz*dz<.02f)ghosts.Add($"day {i+1} at {b.center.x:F1} {b.center.y:F1} {b.center.z:F1}");
                        }
                    }
                Assert.IsEmpty(ghosts,"The clerk can stand inside "+string.Join(", ",ghosts));
                foreach(var t in q.points)Assert.IsTrue(InReach(seen,t.transform.position,null),t.id+" out of reach");
                foreach(var s in Records.OpenCarbons(book).sheets)
                    if(s.area==area)
                    {
                        var face=Quaternion.Euler(s.tilt,s.turn,0)*Vector3.back;
                        Assert.IsTrue(InReach(seen,new Vector3(s.x,s.y,s.z)+face*.03f,q),"Carbon "+s.day+" out of reach");
                    }
            }
        }
        internal static bool InReach(Dictionary<Vector2Int,Vector3> seen,Vector3 at,Quarter sight)
        {
            foreach(var foot in seen.Values)
            {
                var gap=at-(foot+Vector3.up*1.63f);
                if(gap.magnitude<Reach-.1f&&(!sight||!Physics.Raycast(at-gap,gap.normalized,gap.magnitude)&&!sight.Hidden(at-gap,at)))return true;
            }
            return false;
        }
        internal static Dictionary<Vector2Int,Vector3> Flood(Vector3 start,int area)
        {
            var seen=new Dictionary<Vector2Int,Vector3>();var open=new Queue<Vector2Int>();
            var first=new Vector2Int(0,Mathf.RoundToInt(start.z/Cell));
            seen.Add(first,new Vector3(0,.0f,first.y*Cell));open.Enqueue(first);
            while(open.Count>0)
            {
                var c=open.Dequeue();var from=seen[c];
                foreach(var d in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})
                {
                    var n=c+d;
                    if(seen.ContainsKey(n))continue;
                    var at=new Vector3(n.x*Cell,from.y+Step+.05f,n.y*Cell);
                    if(!Physics.Raycast(at+Vector3.up*.1f,Vector3.down,out var ground,1.2f))
                    {
                        // Nothing underfoot is a hole unless a wall already stands in the way.
                        Assert.IsTrue(Physics.CheckCapsule(at+Vector3.up*.31f,at+Vector3.up*1.3f,Radius),$"Hole in area {area} at {at}");
                        continue;
                    }
                    var foot=new Vector3(at.x,ground.point.y,at.z);
                    if(foot.y>from.y+Step||Physics.CheckCapsule(foot+Vector3.up*(Radius+.06f),foot+Vector3.up*(1.83f-Radius),Radius))continue;
                    Assert.Less(Mathf.Abs(foot.x),14,"Left the set in area "+area);
                    Assert.IsTrue(foot.z>-17.5f&&foot.z<10.5f,$"Left the set in area {area} at {foot}");
                    seen.Add(n,foot);open.Enqueue(n);
                }
            }
            return seen;
        }
    }
}
