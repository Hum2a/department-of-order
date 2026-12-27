using System;
using System.Collections.Generic;

namespace Veyr
{
    // One authored acting choice per recorded line, independent of audio and save state.
    [Serializable] public sealed class MoodCue
    {
        public string id,speaker,expression,gesture;
    }

    [Serializable] public sealed class MoodBook
    {
        public MoodCue[] cues;
        Dictionary<string,MoodCue> index;
        static readonly HashSet<string> Faces=new(StringComparer.Ordinal) {
            "Oren Malk","Irena Vale","Director Sable","Sera Ilk","Nima Voss",
            "Lio Quen","Pell Avra","Rusk Veil","Taro Esch"
        };
        static readonly HashSet<string> Expressions=new(StringComparer.Ordinal) {
            "Neutral","Smug","Delighted","Alarmed","Sulking","Suspicious","Exhausted"
        };
        // The five entries deliberately differ per performer. Only their private rig channels are shared.
        static readonly string[] Channels={"idle","greet","talkA","talkB","react"};
        static readonly Dictionary<string,string[]> Gestures=new(StringComparer.Ordinal) {
            {"Oren Malk",new[]{"Malk.checkCopy","Malk.flinchGreeting","Malk.offerReceipt","Malk.counterSign","Malk.hideInSleeves"}},
            {"Irena Vale",new[]{"Vale.inspectCuff","Vale.clipGreeting","Vale.pointSignature","Vale.dismissPage","Vale.lockElbows"}},
            {"Director Sable",new[]{"Sable.adjustMedal","Sable.awaitApplause","Sable.displayBiscuit","Sable.waveEntourage","Sable.pout"}},
            {"Sera Ilk",new[]{"Ilk.measureProof","Ilk.cockVisor","Ilk.chopColumn","Ilk.turnProof","Ilk.recoilFromInk"}},
            {"Nima Voss",new[]{"Voss.wipeSleeve","Voss.callRoom","Voss.raiseLadle","Voss.countSpoons","Voss.brandishLadle"}},
            {"Lio Quen",new[]{"Quen.tapWatch","Quen.snapSalute","Quen.punchTicket","Quen.checkDeparture","Quen.flingDeparture"}},
            {"Pell Avra",new[]{"Avra.weighKeys","Avra.timidCuff","Avra.offerKey","Avra.smallApology","Avra.grief"}},
            {"Rusk Veil",new[]{"Veil.pressCrease","Veil.stillGreeting","Veil.presentFold","Veil.closeFold","Veil.withdraw"}},
            {"Taro Esch",new[]{"Esch.listenFork","Esch.tiltEar","Esch.showNote","Esch.setForkDown","Esch.openHands"}},
        };
        public static string Channel(string speaker,string gesture)
        {
            if(!Gestures.TryGetValue(speaker??"",out var own))return null;
            int i=Array.IndexOf(own,gesture);return i<0?null:Channels[i];
        }
        public static bool HasFace(string speaker)=>Faces.Contains(speaker??"");

        public void Validate(IEnumerable<(string id,string speaker)> lines)
        {
            if(cues==null || cues.Length==0) throw new FormatException("Moods.json has no cues");
            var expected=new Dictionary<string,string>(StringComparer.Ordinal);
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var line in lines)
            {
                if(string.IsNullOrWhiteSpace(line.id)||!seen.Add(line.id))
                    throw new FormatException("Duplicate or empty line id "+line.id);
                if(HasFace(line.speaker)) expected.Add(line.id,line.speaker);
                else if(line.speaker!="Veyr Radio")
                    throw new FormatException("Unrecognised performer "+line.speaker+" in "+line.id);
            }

            var verified=new Dictionary<string,MoodCue>(StringComparer.Ordinal);
            foreach(var cue in cues)
            {
                if(cue==null||string.IsNullOrWhiteSpace(cue.id)||!expected.TryGetValue(cue.id,out var speaker))
                    throw new FormatException("Mood for an absent or faceless line "+cue?.id);
                if(cue.speaker!=speaker) throw new FormatException("Wrong performer for mood "+cue.id);
                if(!Expressions.Contains(cue.expression??"")||Channel(speaker,cue.gesture)==null)
                    throw new FormatException("Unknown expression or gesture for "+cue.id);
                if(!verified.TryAdd(cue.id,cue)) throw new FormatException("Duplicate mood "+cue.id);
            }
            foreach(var line in expected)
                if(!verified.ContainsKey(line.Key)) throw new FormatException("Missing mood "+line.Key);
            index=verified;
        }

        public MoodCue Find(string id)
        {
            if(index==null) throw new InvalidOperationException("Validate the mood book first");
            return id!=null&&index.TryGetValue(id,out var cue)?cue:null;
        }
    }
}

