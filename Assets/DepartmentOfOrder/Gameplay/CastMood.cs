using System;
using System.Linq;
using UnityEngine;

namespace Veyr
{
    public sealed partial class Session
    {
        MoodBook performances;
        Switchboard.Line stagedLine,telephoneLine; string telephoneSitter;
        Quarter stagedQuarter;

        void LoadMoods()
        {
            var asset=Resources.Load<TextAsset>("Moods");
            performances=(asset?JsonUtility.FromJson<MoodBook>(asset.text):null)
                ??throw new FormatException("Moods.json is missing or empty");
            performances.Validate(Switchboard.Load().lines.Select(line=>(line.id,line.speaker)));
        }

        (Expression expression,string gesture) Performance(Switchboard.Line line)
        {
            if(line==null||!MoodBook.HasFace(line.speaker))return (Expression.Neutral,"");
            var mood=performances.Find(line.id);
            // Say() generates dynamic choice-dependent text with no stable authored id.
            // It gets a restrained speaking pose, rather than inheriting the last cue.
            if(mood==null)return (Expression.Neutral,"talkA");
            return (Enum.Parse<Expression>(mood.expression),MoodBook.Channel(line.speaker,mood.gesture));
        }

        void StageMood(Switchboard.Line line)
        {
            if(stagedQuarter==quarter && ReferenceEquals(stagedLine,line))return;
            stagedQuarter=quarter;stagedLine=line;
            var (expression,gesture)=Performance(line);
            quarter.SetMood(line?.speaker,expression,gesture);
        }

        void TelephoneMood(Switchboard.Line line)
        {
            if(!booth)return;
            // A new caption can arrive before Draw has connected its new sitter.
            if(line!=null&&line.speaker!=booth.Sitter)return;
            if(ReferenceEquals(telephoneLine,line)&&telephoneSitter==booth.Sitter)return;
            telephoneLine=line;telephoneSitter=booth.Sitter;

            var (expression,gesture)=Performance(line);
            booth.SetMood(expression,gesture);
        }
    }
}

