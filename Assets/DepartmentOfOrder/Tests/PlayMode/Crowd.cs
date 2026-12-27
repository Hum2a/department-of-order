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
    }
}
