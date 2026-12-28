using System.Linq;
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
            q.Apply(night,true,book,Records.OpenPhrases());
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

        // Mark every phrase, open every scene, and look for a sign or prompt the mark did not reach.
        [UnityTest] public IEnumerator NewWordingReachesEverySignWithoutNewScenes()
        {
            var book=Records.Open();var words=Records.OpenPhrases();
            foreach(var p in words.phrases)p.text="~"+p.text;
            words.Validate();
            var signed=Office.Replay(book,391,"000000000000");
            int signs=0,prompts=0;
            foreach(var scene in new[]{"District_Archive","District_Lantern","District_Iron","Ministry_Lobby","Lift","RecordsOffice"})
            {
                yield return SceneManager.LoadSceneAsync(scene,LoadSceneMode.Single);
                var q=Object.FindAnyObjectByType<Quarter>();
                foreach(var s in new[]{new Shift(391),signed})
                {
                    q.Apply(s,true,book,words);
                    foreach(var text in q.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                    {
                        if(text==q.decree||text==q.headline&&s==signed)continue;
                        Assert.IsTrue(text.text.StartsWith("~"),scene+" sign "+text.text);signs++;
                    }
                    foreach(var spot in q.points)
                        if(spot){Assert.IsTrue(spot.label.StartsWith("~")&&(spot.note==""||spot.note.StartsWith("~")),scene+" prompt "+spot.label);prompts++;}
                }
            }
            Debug.Log($"DOO WORDS {signs} signs and {prompts} prompts followed the file");
            Assert.Greater(signs,150);Assert.Greater(prompts,20);
        }

        // Every sign, on every day, stands in the Ministry's own letters and loses none of them.
        [UnityTest] public IEnumerator EverySignIsCutFromTheMinistrysLetters()
        {
            const string week="1010102120101000010002111001201020110100000000200001110101021111100111200020";
            var book=Records.Open();var words=Records.OpenPhrases();
            int signs=0;float least=9;string smallest="";
            foreach(var scene in new[]{"District_Archive","District_Lantern","District_Iron","Ministry_Lobby","Lift","RecordsOffice"})
            {
                yield return SceneManager.LoadSceneAsync(scene,LoadSceneMode.Single);
                var q=Object.FindAnyObjectByType<Quarter>();
                for(int n=0;n<=week.Length;n++)
                {
                    q.Apply(Office.Replay(book,391,week.Substring(0,n)),true,book,words);
                    foreach(var sign in q.GetComponentsInChildren<Placard>(true))
                    {
                        var type=sign.GetComponent<UnityEngine.UI.Text>();var set=sign.Letters;
                        Assert.IsNotNull(set,scene+" "+type.text);Assert.IsFalse(type.enabled,type.text);
                        Assert.AreEqual(type.text.Count(char.IsLetter),set.Placed,scene+" "+type.text);
                        float size=set.Cap*.005f;
                        if(size<least){least=size;smallest=type.text;}
                        signs++;
                    }
                }
            }
            Debug.Log($"DOO SIGNS {signs} readings, smallest letters {least*100:F1} cm on {smallest}");
            Assert.Greater(least,.03f,smallest);
        }

        // Step in front of every walker in turn. They stop short, keep their feet still, and go on.
        [UnityTest] public IEnumerator WalkersGiveWay()
        {
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
            var lens=new GameObject("Eye",typeof(Camera)){tag="MainCamera"}.transform;
            lens.position=Vector3.up*40;
            foreach(var w in Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude))w.Watch(lens);
            var walkers=System.Array.FindAll(Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude),c=>c.distance>0);
            Assert.Greater(walkers.Length,0);
            Time.captureDeltaTime=1f/60;
            float closest=9,drift=0;
            try
            {
                foreach(var w in walkers)
                {
                    // Wait for a clear stretch of the route.
                    int guard=0;Vector3 was=w.transform.position;int moving=0;
                    while(moving<50&&guard++<1500){yield return null;moving=!w.Turning&&(w.transform.position-was).sqrMagnitude>1e-6f?moving+1:0;was=w.transform.position;}
                    lens.position=w.transform.position+w.transform.forward*1.7f+Vector3.up*1.63f;
                    guard=0;
                    while(!w.Waiting&&guard++<120)yield return null;
                    if(!w.Waiting){lens.position=Vector3.up*40;Debug.Log("DOO GIVEWAY turned first "+w.name);continue;}
                    var foot=lens.position;foot.y=w.transform.position.y;
                    closest=Mathf.Min(closest,Vector3.Distance(foot,w.transform.position));
                    var body=w.transform.position;Vector3 l=w.Sole(true),r=w.Sole(false);
                    for(int i=0;i<60;i++)yield return null;
                    Assert.Less(Vector3.Distance(body,w.transform.position),.01f,"Kept walking "+w.name);
                    drift=Mathf.Max(drift,Mathf.Max(Vector3.Distance(l,w.Sole(true)),Vector3.Distance(r,w.Sole(false))));
                    lens.position=Vector3.up*40;
                    // Near the end of a lane there may be only a step or two left before the turn.
                    float walked=0;bool turned=false;var last=w.transform.position;
                    for(int i=0;i<60;i++)
                    {
                        yield return null;walked+=Vector3.Distance(last,w.transform.position);last=w.transform.position;
                        turned|=w.Turning&&walked>.1f;
                    }
                    if(walked<=.5f)Debug.Log($"DOO GIVEWAY {w.name} walked {walked:F2} m, turned {turned}");
                    Assert.IsTrue(walked>.5f||turned,"Never set off again "+w.name);
                    stopped++;
                }
            }
            finally {Time.captureDeltaTime=0;}
            Debug.Log($"DOO GIVEWAY {stopped} of {walkers.Length} stopped, closest {closest:F2} m, feet moved {drift*1000:F2} mm while waiting");
            Assert.GreaterOrEqual(stopped,walkers.Length-1);
            Assert.Greater(closest,.75f);Assert.Less(drift,.01f);
        }
        int stopped;
        [UnityTest] public IEnumerator WalkersHaltForSomebodyWhoStepsInLate()
        {
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
            var lens=new GameObject("Eye",typeof(Camera)){tag="MainCamera"}.transform;
            var away=Vector3.up*40;lens.position=away;
            foreach(var c in Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude))c.Watch(lens);
            var w=System.Array.Find(Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude),c=>c.distance>0);
            Time.captureDeltaTime=1f/60;
            try
            {
                // Watch one full lap to learn where the two turns are.
                var ends=new System.Collections.Generic.List<Vector3>();
                for(int i=0;i<6000&&ends.Count<2;i++)
                {
                    var was=w.transform.position;yield return null;
                    if(w.Turning&&(w.transform.position-was).sqrMagnitude<1e-9f&&!ends.Exists(p=>Vector3.Distance(p,w.transform.position)<.1f))ends.Add(w.transform.position);
                }
                Assert.AreEqual(2,ends.Count);
                foreach(float gap in new[]{.3f,.6f,1.1f})
                    foreach(var end in ends)
                    {
                        int guard=0;
                        // On the way in, with less than the gap left before the turn.
                        while(guard++<6000&&!(Vector3.Distance(w.transform.position,end)<gap&&Vector3.Distance(w.transform.position,end)>gap-.1f&&Vector3.Dot(w.transform.forward,(end-w.transform.position).normalized)>.95f))yield return null;
                        Assert.Less(guard,6000,"Never came back");
                        var at=w.transform.position;
                        lens.position=at+w.transform.forward*.45f+Vector3.up*1.63f;
                        for(int i=0;i<90;i++)yield return null;
                        Assert.IsTrue(w.Waiting,"Did not halt "+gap);
                        Assert.Less(Vector3.Distance(at,w.transform.position),.05f,"Walked into the clerk "+gap);
                        // Feet together, or both flat at the end of a whole step, which is how everybody normally stops.
                        float apart=Vector3.Distance(w.Sole(true),w.Sole(false)),lifted=Mathf.Abs(w.Sole(true).y-w.Sole(false).y);
                        Assert.IsTrue(apart<.45f||lifted<.005f,$"Left standing mid-stride: {w.name}, feet {apart:F3} m apart, one {lifted*1000:F1} mm up");
                        lens.position=away;float walked=0;var last=w.transform.position;bool turned=false;
                        for(int i=0;i<90;i++){yield return null;walked+=Vector3.Distance(last,w.transform.position);last=w.transform.position;turned|=w.Turning;}
                        Assert.IsTrue(walked>.5f||turned,"Never set off again");
                    }
            }
            finally{Time.captureDeltaTime=0;}
        }

        [UnityTest] public IEnumerator SpeakingOpensTheMouth()
        {
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
            yield return null;
            // The background crowd is drawn without a moving mouth. Only named people speak.
            var person=System.Array.Find(Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude),c=>c.maw);
            Assert.IsNotNull(person,"Nobody here can speak");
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
