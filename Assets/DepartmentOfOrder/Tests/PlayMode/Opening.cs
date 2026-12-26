using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    public sealed class Opening
    {
        [UnityTest] public IEnumerator TitleAndDistrictLoad()
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            Assert.IsNotNull(session);
            for(int i=0;i<600 && !session.Ready;i++)yield return null;
            Assert.IsTrue(session.Ready);
            Assert.AreEqual(1,session.Location);
            Assert.IsTrue(Camera.main && Camera.main.isActiveAndEnabled);
            var q=Object.FindAnyObjectByType<Quarter>();
            Assert.Greater(q.blocks.Count,1000);
            Assert.IsTrue(System.Array.Exists(q.points,t=>t.id=="door"));
            Assert.AreEqual(4,q.variants.Length);
            var book=Records.Open();
            Assert.IsFalse(q.pageant.activeSelf);
            var night=Office.Replay(book,391,"0000000110221");
            q.Apply(night,true,book);
            Assert.AreEqual(book.Headline(night,1),q.headline.text);
            Assert.IsTrue(q.variants[(int)District.NightLine].activeSelf);
            Assert.IsFalse(q.variants[(int)District.Morning].activeSelf);
        }

        // A planted sole should stay where it landed. Drift is measured in world space
        // for each whole stance, on every resident with a walking route.
        [UnityTest] public IEnumerator PlantedFeetDoNotSkate()
        {
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
            var walkers=System.Array.FindAll(Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude),c=>c.distance>0);
            Assert.Greater(walkers.Length,0);
            var foot=new int[walkers.Length];var from=new Vector3[walkers.Length];
            for(int i=0;i<foot.Length;i++)foot[i]=-1;
            float worst=0,walked=0;int samples=0,steps=0;
            var body=System.Array.ConvertAll(walkers,w=>w.transform.position);
            Time.captureDeltaTime=1f/60;
            try
            {
                for(int f=0;f<600;f++)
                {
                    yield return null;
                    for(int i=0;i<walkers.Length;i++)
                    {
                        var w=walkers[i];
                        walked+=Vector3.Distance(w.transform.position,body[i]);body[i]=w.transform.position;
                        if(w.Turning||w.Stance<0){foot[i]=-1;continue;}
                        var sole=w.Sole(w.Stance==0);sole.y=0;
                        if(foot[i]!=w.Stance){steps++;foot[i]=w.Stance;from[i]=sole;continue;}
                        worst=Mathf.Max(worst,Vector3.Distance(sole,from[i]));samples++;
                    }
                }
            }
            finally {Time.captureDeltaTime=0;}
            Debug.Log($"DOO GAIT {walkers.Length} walkers, {samples} planted samples, {steps} steps, {walked:F1} m walked, worst drift {worst*1000:F3} mm");
            // Without these two a crowd standing still would pass.
            Assert.Greater(walked,20);Assert.Greater(steps,40);
            Assert.Greater(samples,300);
            Assert.Less(worst,.03f);
        }

        [UnityTest] public IEnumerator SpeakingOpensTheMouth()
        {
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
            yield return null;
            var person=Object.FindAnyObjectByType<Citizen>();
            float rest=person.maw.localScale.y;
            for(int i=0;i<30;i++){person.talk=1;yield return null;}
            Assert.Greater(person.maw.localScale.y,rest*3);
            person.talk=0;
            float began=Time.time;
            while(Time.time-began<.6f)yield return null;
            Assert.Less(person.maw.localScale.y,rest*2);
        }
    }
}
