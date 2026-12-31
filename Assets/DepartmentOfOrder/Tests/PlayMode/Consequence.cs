using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    // The clerk's choices in the real streets: built once, taken away whole, and never in anybody's way.
    public sealed class Consequence
    {
        const string Evening="0000000110221";
        static readonly int[] Wards={1,5,6};
        static readonly AftermathPlace[] None={};
        Book book;Phrasebook words;List<AftermathPlace> all;Quarter q;GameObject[] cast;

        IEnumerator Open(int ward)
        {
            book=Records.Open();words=Records.OpenPhrases();var copy=Records.OpenAftermath(book);
            all=CityPlan.Samples(book,copy).Concat(CityPlan.Samples(book,copy,true)).Where(p=>p.ward==ward).ToList();
            yield return SceneManager.LoadSceneAsync(ward,LoadSceneMode.Single);
            yield return null;
            q=Object.FindAnyObjectByType<Quarter>();
            q.Apply(Office.Replay(book,391,""),false,book,words);
            // The street builds itself a little each frame. Count nothing until it has finished.
            yield return q.Settle();
            StandIn();
        }
        // Anybody awake in the street will do; the session brings the real cast. Preparing a street puts some
        // of its people away, and a copy of somebody put away is put away too.
        void StandIn()
        {
            var person=Object.FindObjectsByType<Citizen>().First(c=>!c.GetComponent<CounterAct>()).gameObject;
            cast=Enumerable.Repeat(person,12).ToArray();
        }
        Transform Show(bool calm,params AftermathPlace[] places)=>Consequences.Show(q,places,words,cast,calm)?.Root;
        static int Meshes()=>Resources.FindObjectsOfTypeAll<Mesh>().Length;
        static int Things()=>Resources.FindObjectsOfTypeAll<GameObject>().Length;

        [UnityTest] public IEnumerator EachIsBuiltOnceAndLeavesNothingBehind([ValueSource(nameof(Wards))] int ward)
        {
            yield return Open(ward);
            Show(false,all[0]);Show(false,None);Quarter.Release();yield return null;
            int meshes=Meshes(),things=Things();
            foreach(var p in all)
            {
                string name=p.id+" "+p.option+" "+p.stage+" "+p.reaction;
                var root=Show(false,p);
                Assert.IsTrue(root&&root.gameObject.activeInHierarchy,name);
                Assert.AreEqual(1,root.childCount,name);
                Assert.AreEqual(p.id,root.GetChild(0).name);
                int built=Meshes();
                // The same street again is the same street. Quiet mode alone does not rebuild it.
                Assert.AreSame(root,Show(true,p),name+" was built again");
                Assert.AreEqual(built,Meshes(),name);
                var people=root.GetComponentsInChildren<Citizen>();
                foreach(var person in people)Assert.IsTrue(person.calm&&person.distance==0,name+" moves in quiet mode");
                Assert.AreEqual(new CityPlan(p,id=>words.Get(id)).people.Count,people.Length,name);
                foreach(var sign in root.GetComponentsInChildren<Canvas>())
                    Assert.IsTrue(sign.sortingOrder==0&&!sign.overrideSorting&&sign.renderMode==RenderMode.WorldSpace,name+" is painted over the menus");
                foreach(var letters in root.GetComponentsInChildren<Lettering>())Assert.Greater(letters.Cap*.005f,.1f,name+" is too small to read: "+letters.Words);
                Assert.AreEqual(1,q.GetComponents<Consequences>().Length);
                yield return null;
                Assert.IsNull(Show(false,None),name);
                // Shapes are kept on purpose for the next visit. Once let go, none may remain.
                Quarter.Release();yield return null;
                Assert.AreEqual(meshes,Meshes(),name+" left meshes behind");
                Assert.AreEqual(things,Things(),name+" left something behind");
            }
        }

        [UnityTest] public IEnumerator EverybodyCanStillGetPast([ValueSource(nameof(Wards))] int ward)
        {
            yield return Open(ward);
            var cases=all.Select(p=>new[]{p}).ToList();
            cases.Add(CityPlan.Fullest(all,ward,0));cases.Add(CityPlan.Fullest(all,ward,1));
            foreach(string tape in new[]{"",Evening})
            {
                var state=Office.Replay(book,391,tape);
                q.Apply(state,true,book,words);Show(true,None);yield return null;StandIn();
                var start=new Vector3(0,0,state.Signed?5.47f:Quarter.Arrival(ward));
                foreach(var places in cases)
                {
                    // The evening tram stands across the middle by itself, so compare with the same street without the change.
                    q.Improve(places[0].day);Show(true,None);Physics.SyncTransforms();
                    var before=Sweep.Flood(start,ward);
                    Assert.IsTrue(before.ContainsKey(new Vector2Int(0,-48))&&before.ContainsKey(new Vector2Int(0,21)),"The plain street is already shut");
                    Show(true,places);Physics.SyncTransforms();
                    string name=string.Join("+",places.Select(p=>p.id+p.option+p.stage))+(state.Signed?" in the evening":" in the morning");
                    foreach(var at in new[]{new Vector3(0,.07f,Quarter.Arrival(ward)),new Vector3(0,.07f,5.47f),new Vector3(-1.75f,.07f,-13)})
                        Assert.IsFalse(Physics.CheckCapsule(at+Vector3.up*.37f,at+Vector3.up*1.52f,.31f),name+" stands on an arrival at "+at);
                    var seen=Sweep.Flood(start,ward);
                    for(int z=-48;z<=21;z++)Assert.IsTrue(seen.ContainsKey(new Vector2Int(0,z))||!before.ContainsKey(new Vector2Int(0,z)),name+" shuts the street at "+z*.25f);
                    foreach(var spot in q.points)Assert.IsTrue(Sweep.InReach(seen,spot.transform.position,null),name+" hides "+spot.id);
                    foreach(var s in Records.OpenCarbons(book).sheets)
                        if(s.area==ward)
                        {
                            var face=Quaternion.Euler(s.tilt,s.turn,0)*Vector3.back;
                            Assert.IsTrue(Sweep.InReach(seen,new Vector3(s.x,s.y,s.z)+face*.03f,q),name+" hides the carbon of day "+s.day);
                        }
                    yield return null;
                }
            }
        }
    }
}
