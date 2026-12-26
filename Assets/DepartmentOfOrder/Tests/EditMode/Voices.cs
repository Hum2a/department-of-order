using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Veyr.Tests
{
    // Runs on the built-in murmur, so the result does not depend on installed Windows voices.
    public sealed class Voices
    {
        static float[] Read(Cast who,string text)=>Voice.Shape(Voice.Murmur(text,who),who);

        [Test] public void EveryLineHasACastVoiceAtOneLevel()
        {
            var script=Switchboard.Load();
            var cast=script.cast.ToDictionary(c=>c.name);
            float low=1,high=0;
            foreach(var line in script.lines)
            {
                var data=Read(cast[line.speaker],line.text);
                float level=Voice.Loudness(data);
                low=System.Math.Min(low,level);high=System.Math.Max(high,level);
                Assert.Less(data.Max(System.Math.Abs),.95f,line.id);
                Assert.Greater(Voice.Envelope(data).Max(),.3f,line.id);
            }
            Assert.Greater(low,Voice.Target*.85f);Assert.Less(high,Voice.Target*1.15f);
        }

        [Test] public void NoTwoSpeakersShareAPitchAndTimbre()
        {
            var script=Switchboard.Load();
            var heard=new List<(string name,float hz,float centre)>();
            foreach(var who in script.cast)
            {
                var m=Voice.Measure(Read(who,"The Ministry thanks you for waiting. Please continue to wait."));
                foreach(var other in heard)
                    Assert.IsTrue(System.Math.Abs(m.hz/other.hz-1)>.04f||System.Math.Abs(m.centre/other.centre-1)>.12f,
                        who.name+" sounds like "+other.name);
                heard.Add((who.name,m.hz,m.centre));
            }
        }
    }
}
