using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    public sealed class Sound
    {
        // Every continuous part has to come round without a click, stay under full scale and sit
        // within reach of the others. The score's ward parts must be exactly as long as the score.
        [UnityTest] public IEnumerator LoopsJoinAndTheBandFollowsTheWard()
        {
            var clerk=new GameObject("Clerk",typeof(AudioListener));
            var bus=clerk.AddComponent<Foley>();
            try
            {
                yield return null;
                var loops=clerk.GetComponents<AudioSource>().Where(a=>a.loop&&a.clip).ToList();
                Assert.GreaterOrEqual(loops.Count,7);
                var clips=loops.Select(a=>a.clip).ToList();
                var tune=clerk.GetComponents<AudioSource>().Single(a=>a.loop&&!a.clip);
                var score=loops.Single(a=>a.clip.name=="Wire");
                bus.street=true;
                foreach(var (ward,name) in new[]{(1,"Reed"),(5,"Pluck"),(6,"Anvil")})
                {
                    bus.ward=ward;
                    float began=Time.realtimeSinceStartup;
                    while((!tune.clip||tune.clip.name!=name||tune.volume<.3f)&&Time.realtimeSinceStartup-began<8)yield return null;
                    Assert.AreEqual(name,tune.clip.name);Assert.Greater(tune.volume,.3f);
                    Assert.AreEqual(score.clip.samples,tune.clip.samples);
                    clips.Add(tune.clip);
                }
                bus.rush=1;
                for(float t=0;t<2;t+=Time.unscaledDeltaTime)yield return null;
                Assert.AreEqual(0,tune.volume,"The band plays over the desk rush");
                bus.rush=0;bus.street=false;bus.ward=4;
                for(float t=0;t<1;t+=Time.unscaledDeltaTime)yield return null;
                Assert.IsNull(tune.clip,"The street band followed the clerk indoors");
                foreach(var clip in clips)
                {
                    var data=new float[clip.samples];clip.GetData(data,0);
                    float peak=0,power=0,jump=0;
                    for(int i=0;i<data.Length;i++)
                    {
                        peak=Mathf.Max(peak,Mathf.Abs(data[i]));power+=data[i]*data[i];
                        if(i>0)jump=Mathf.Max(jump,Mathf.Abs(data[i]-data[i-1]));
                    }
                    float seam=Mathf.Abs(data[0]-data[data.Length-1]),rms=Mathf.Sqrt(power/data.Length);
                    Debug.Log($"DOO LOOP {clip.name} {clip.length:F1} s peak {peak:F3} rms {rms:F3} seam {seam:F4} largest step {jump:F4}");
                    Assert.Less(peak,.98f,clip.name);Assert.Greater(rms,.008f,clip.name);
                    Assert.LessOrEqual(seam,jump+1e-4f,clip.name+" clicks where it joins");
                }
            }
            finally{Object.Destroy(clerk);}
        }
    }
}
