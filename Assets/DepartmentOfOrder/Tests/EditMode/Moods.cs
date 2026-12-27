using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Veyr.Tests
{
    public sealed class Moods
    {
        [Test] public void EachScriptedCharacterHasAnAuthoredPerformance()
        {
            var script=Switchboard.Load();
            var asset=Resources.Load<TextAsset>("Moods");
            Assert.IsNotNull(asset);
            var book=JsonUtility.FromJson<MoodBook>(asset.text);
            Assert.IsNotNull(book);
            book.Validate(script.lines.Select(l=>(l.id,l.speaker)));
            foreach(var l in script.lines)
            {
                var cue=book.Find(l.id);
                if(!MoodBook.HasFace(l.speaker)){Assert.IsNull(cue,l.id);continue;}
                Assert.IsNotNull(cue,l.id);
                Assert.IsTrue(Enum.TryParse<Expression>(cue.expression,out _),l.id);
                Assert.IsNotNull(MoodBook.Channel(l.speaker,cue.gesture),l.id);
                Assert.IsNull(MoodBook.Channel(l.speaker== "Oren Malk"?"Irena Vale":"Oren Malk",cue.gesture),l.id);
            }
        }
    }
}

