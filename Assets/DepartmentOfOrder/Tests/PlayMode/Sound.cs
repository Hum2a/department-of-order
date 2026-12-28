using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    public sealed class Sound
    {
        // The rooms still have to come round without a click. The score is proof-read in Scores.
        [UnityTest] public IEnumerator TheRoomsLoopWithoutAClick()
        {
            var clerk=new GameObject("Clerk",typeof(AudioListener));clerk.AddComponent<Foley>();
            try
            {
                yield return null;
                var clips=clerk.GetComponents<AudioSource>().Where(a=>a.loop&&a.clip).Select(a=>a.clip).ToList();
                Assert.GreaterOrEqual(clips.Count,4);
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

        // Only a few seconds of a tune are kept. After the reel has gone round, it must hold the right ones.
        [UnityTest] public IEnumerator TheReelKeepsUpWithTheScore()
        {
            var clerk=new GameObject("Clerk",typeof(AudioListener));var bus=clerk.AddComponent<Foley>();
            try
            {
                yield return null;bus.Perform("lift");
                float began=Time.realtimeSinceStartup;
                while(bus.Playing!="lift"&&Time.realtimeSinceStartup-began<12)yield return null;
                var source=clerk.GetComponents<AudioSource>().Single(a=>a.clip&&a.clip.name=="lift 0");
                Assert.AreEqual(Foley.Reel,source.clip.samples);
                int last=0,turns=0;began=Time.realtimeSinceStartup;
                while((turns<2||last<Band.Rate)&&Time.realtimeSinceStartup-began<25)
                {
                    int needle=source.timeSamples;if(needle<last-Foley.Reel/2)turns++;last=needle;yield return null;
                }
                Assert.AreEqual(2,turns,"The music stopped going round");
                // Seventeen seconds of tune, so this is past its own end as well as the reel's.
                var band=Score.Find("lift").Write(0);band.Begin();
                var page=new float[Band.Rate*2];long place=0,ahead=2L*Foley.Reel+(last/Band.Rate+2)*Band.Rate;
                while(place<=ahead){band.Read(page,Band.Rate);place+=Band.Rate;}
                var held=new float[page.Length];source.clip.GetData(held,(int)(ahead%Foley.Reel));
                float worst=0,loud=0;
                for(int i=0;i<page.Length;i++){worst=Mathf.Max(worst,Mathf.Abs(page[i]-held[i]));loud=Mathf.Max(loud,Mathf.Abs(held[i]));}
                Debug.Log($"DOO REEL {ahead/(float)Band.Rate:F0} s in, furthest from the score {worst:F5}, loudest {loud:F3}, holding {bus.Held/1048576f:F1} MiB");
                Assert.Greater(loud,.01f);Assert.Less(worst,.001f);Assert.Less(bus.Held,24*1048576);
            }
            finally{Object.Destroy(clerk);}
        }

        [UnityTest] public IEnumerator TheBandFollowsTheGameAndPacksUpAfterItself()
        {
            var clerk=new GameObject("Clerk",typeof(AudioListener));
            var bus=clerk.AddComponent<Foley>();
            IEnumerator Until(string cue)
            {
                float began=Time.realtimeSinceStartup;
                while(bus.Playing!=cue&&Time.realtimeSinceStartup-began<12)yield return null;
                Assert.AreEqual(cue,bus.Playing);
                Debug.Log($"DOO MUSIC {cue} took {Time.realtimeSinceStartup-began:F2} s to come in");
            }
            IEnumerator Wait(float seconds){for(float t=0;t<seconds;t+=Time.unscaledDeltaTime)yield return null;}
            try
            {
                yield return null;
                int quiet=clerk.GetComponents<AudioSource>().Length;
                bus.Perform("title");yield return Until("title");
                Assert.AreEqual(1,bus.Layers);
                // Through one door and straight back is not a change of tune.
                bus.Perform("lift");yield return null;yield return null;bus.Perform("title");
                yield return Wait(.6f);Assert.AreEqual("title",bus.Playing);Assert.AreEqual(1,bus.Turns);
                foreach(var cue in new[]{"archive","lantern","iron","office","lift","sable","air","window"})
                {bus.Perform(cue);yield return Until(cue);}
                // A good run brings in the band, and trouble brings in the rest.
                bus.Perform("tube");yield return Until("tube");Assert.AreEqual(1,bus.Layers);
                bus.Perform("tube",.3f);yield return Wait(2.4f);Assert.AreEqual(2,bus.Layers);
                bus.Perform("tube",1,1);yield return Wait(2.4f);Assert.AreEqual(4,bus.Layers);
                bus.Perform("tube");yield return Wait(2.4f);Assert.AreEqual(1,bus.Layers);
                foreach(var cue in new[]{"Ascension","Consolidation","Betrayal","Collapse","credits"})
                {bus.Perform(cue);yield return Until(cue);}
                foreach(var cue in Score.Book.Where(c=>c.sting))bus.Sting(cue.id);
                yield return Wait(2.5f);
                // One cue at a time. Everything already played has been put away.
                Assert.AreEqual(quiet+1,clerk.GetComponents<AudioSource>().Length);
                var playing=clerk.GetComponents<AudioSource>().Single(a=>a.clip&&a.clip.name=="credits 0");
                Assert.IsTrue(playing.isPlaying);
                // The first scene of the game is played in silence.
                bus.Perform("");yield return Wait(1.6f);
                Assert.IsNull(bus.Playing);Assert.AreEqual(quiet,clerk.GetComponents<AudioSource>().Length);
                bus.Perform("credits");yield return Wait(1);Assert.IsNull(bus.Playing,"The music did not wait");
                yield return Until("credits");playing=clerk.GetComponents<AudioSource>().Single(a=>a.clip&&a.clip.name=="credits 0");
                bus.music=0;yield return Wait(1);Assert.AreEqual(0,playing.volume,"The score setting is ignored");
            }
            finally{Object.Destroy(clerk);}
        }
    }
}
