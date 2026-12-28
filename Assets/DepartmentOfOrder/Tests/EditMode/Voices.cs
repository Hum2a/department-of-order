using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Voices
    {
        Switchboard.Script script;
        Dictionary<string,Cast> cast;
        float[][] takes;

        [OneTimeSetUp] public void ReadTheWholeScript()
        {
            script=Switchboard.Load();cast=script.cast.ToDictionary(c=>c.name);
            takes=new float[script.lines.Length][];
            Parallel.For(0,takes.Length,new ParallelOptions{MaxDegreeOfParallelism=4},
                i=>takes[i]=Gibberish.Speak(script.lines[i].text,cast[script.lines[i].speaker]));
        }

        [Test] public void EveryLineIsSpokenAtOneLevelAndReadingPace()
        {
            float low=1,high=0;
            for(int i=0;i<takes.Length;i++)
            {
                var line=script.lines[i];var data=takes[i];
                float level=Voice.Loudness(data);
                low=Math.Min(low,level);high=Math.Max(high,level);
                Assert.Less(data.Max(Math.Abs),.95f,line.id);
                Assert.Greater(Voice.Envelope(data).Max(),.3f,line.id);
                float length=(float)data.Length/Voice.Rate,read=1.1f+line.text.Length*.056f;
                Assert.That(length,Is.InRange(read*.4f,read*1.45f+1),line.id);
            }
            Assert.Less(20*Math.Log10(high/low),1.5);
        }

        [Test] public void TheSameLineAlwaysSoundsTheSame()
        {
            for(int i=0;i<takes.Length;i+=9)
                CollectionAssert.AreEqual(takes[i],Gibberish.Speak(script.lines[i].text,cast[script.lines[i].speaker]),script.lines[i].id);
        }

        [Test] public void AHurriedLineFitsItsSceneAndAShortOneIsLeftAlone()
        {
            foreach(var id in new[]{"scene.Ascension.1","scene.Ascension.2","scene.Ascension.6"})
            {
                int i=Array.FindIndex(script.lines,l=>l.id==id);var who=cast[script.lines[i].speaker];
                Assert.LessOrEqual((float)Gibberish.Speak(script.lines[i].text,who,4.2f).Length/Voice.Rate,4.2f,id);
                CollectionAssert.AreEqual(takes[i],Gibberish.Speak(script.lines[i].text,who,20),id);
            }
        }

        [Test] public void EveryPairDiffersInTwoOfPitchToneAndSpeed()
        {
            var heard=new List<(string name,double hz,double centre,double speed)>();
            foreach(var who in script.cast)
            {
                var pitches=new List<double>();double centre=0,seconds=0;int count=0,syllables=0;
                for(int i=0;i<takes.Length;i++)
                {
                    if(script.lines[i].speaker!=who.name)continue;
                    var m=Voice.Measure(takes[i]);if(m.hz>0)pitches.Add(m.hz);
                    centre+=m.centre;count++;seconds+=(double)takes[i].Length/Voice.Rate;
                    syllables+=script.lines[i].text.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries).Sum(w=>Gibberish.Word(w,who).Length);
                }
                pitches.Sort();
                (string name,double hz,double centre,double speed) now=(who.name,pitches[pitches.Count/2],centre/count,syllables/seconds);
                foreach(var other in heard)
                {
                    int apart=(Math.Abs(Math.Log(now.hz/other.hz))>.06?1:0)+(Math.Abs(Math.Log(now.centre/other.centre))>.12?1:0)+
                        (Math.Abs(Math.Log(now.speed/other.speed))>.1?1:0);
                    Assert.GreaterOrEqual(apart,2,now.name+" sounds like "+other.name);
                }
                heard.Add(now);
            }
        }

        [Test] public void EveryBroadcastWordFitsItsPlaceOnTheTape()
        {
            foreach(var day in Records.OpenSpeeches(Records.Open()).speeches)
            {
                var wire=new Wire(day,391);var who=cast[day.voice];
                foreach(var word in wire.Words)
                {
                    float length=(float)Gibberish.Say(word.Text,who,word.Length+.09f).Length/Voice.Rate;
                    Assert.Greater(length,.04f,word.Text);
                    Assert.LessOrEqual(length,word.Length+.1f,day.voice+" "+word.Text);
                }
            }
        }
    }
}
