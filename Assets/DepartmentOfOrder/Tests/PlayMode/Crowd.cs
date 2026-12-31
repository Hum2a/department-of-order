using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is=UnityEngine.TestTools.Constraints.Is;

namespace Veyr.Tests
{
    // Everyone on the pavement moves every frame, so none of them may leave work for the collector.
    public sealed class Crowd
    {
        [UnityTest] public IEnumerator PeopleAllocateNothingWhileTheyMove([Values(1,2,4,5,6)] int area)
        {
            yield return SceneManager.LoadSceneAsync(area,LoadSceneMode.Single);
            var q=UnityEngine.Object.FindAnyObjectByType<Quarter>();
            var book=Records.Open();
            q.Apply(Office.Replay(book,391,"0000000110221"),false,book,Records.OpenPhrases());
            for(int i=0;i<5;i++)yield return null;
            Assert.Greater(UnityEngine.Time.deltaTime,0);
            var move=typeof(Citizen).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic);
            var flags=typeof(Quarter).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic);
            var sway=(Action)Delegate.CreateDelegate(typeof(Action),q,flags);
            sway();Assert.That(()=>{for(int i=0;i<120;i++)sway();},Is.Not.AllocatingGCMemory());
            var people=UnityEngine.Object.FindObjectsByType<Citizen>();
            Assert.Greater(people.Length,0);
            foreach(var person in people)
            {
                var step=(Action)Delegate.CreateDelegate(typeof(Action),person,move);
                step();
                Assert.That(()=>{for(int i=0;i<240;i++)step();},Is.Not.AllocatingGCMemory(),person.name);
            }
            UnityEngine.Debug.Log($"DOO CROWD {SceneManager.GetActiveScene().name} {people.Length} people, 240 steps each, no managed allocation");
        }

        // Whoever stands in for Malk or Vale takes over their walk, and nobody's walk goes through anybody else.
        [UnityTest] public IEnumerator EverybodyKeepsToTheirOwnWalk([Values(1,5,6)] int area)
        {
            yield return SceneManager.LoadSceneAsync(area,LoadSceneMode.Single);
            var q=UnityEngine.Object.FindAnyObjectByType<Quarter>();
            var book=Records.Open();
            q.Apply(Office.Replay(book,391,""),false,book,Records.OpenPhrases());yield return q.Settle();
            // Long enough for them to have set off.
            for(int i=0;i<30;i++)yield return null;
            var before=System.Linq.Enumerable.ToArray(q.Residents);
            var walks=Array.ConvertAll(before,p=>p&&p.distance>0&&p.isActiveAndEnabled?(p.Begins,p.Ends):default);
            var person=Array.Find(before,p=>p&&p.isActiveAndEnabled&&!p.GetComponent<CounterAct>()).gameObject;
            var cast=new UnityEngine.GameObject[12];Array.Fill(cast,person);
            q.Unname(cast);yield return null;
            var after=System.Linq.Enumerable.ToArray(q.Residents);int swapped=0;
            for(int i=0;i<after.Length;i++)
            {
                if(walks[i]==default)continue;
                if(after[i]!=before[i])swapped++;
                Assert.Less((after[i].Begins-walks[i].Item1).magnitude,.01f,after[i].name+" begins somewhere else");
                Assert.Less((after[i].Ends-walks[i].Item2).magnitude,.01f,after[i].name+" ends somewhere else");
            }
            if(area==1)Assert.Greater(swapped,0,"Nobody was replaced");
            for(int ending=0;ending<Math.Max(1,q.finals.Length);ending++)
            {
                q.Final(ending);yield return null;
                var everybody=UnityEngine.Object.FindObjectsByType<Citizen>();
                for(int i=0;i<everybody.Length;i++)for(int j=i+1;j<everybody.Length;j++)
                    Assert.GreaterOrEqual(Citizen.Apart(everybody[i],everybody[j]),Citizen.Shoulders,everybody[i].name+" and "+everybody[j].name+" in ending "+ending);
            }
        }
    }
}
