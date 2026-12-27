using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Veyr.Tests
{
    // The score is written in code, so it can be proof-read like code.
    public sealed class Scores
    {
        static float[] Play(Band b,int from=0)
        {
            b.Begin(from);var all=new float[b.Length*2];var page=new float[Band.Rate*2];
            for(int at=0;at<b.Length;at+=Band.Rate){int n=Math.Min(Band.Rate,b.Length-at);b.Read(page,n);Array.Copy(page,0,all,at*2,n*2);}
            return all;
        }

        [Test] public void AscensionSoundsAreInOrderAndInTheirOwnShots()
        {
            float last=0;
            foreach(var c in Foley.Ascension)
            {
                Assert.GreaterOrEqual(c.at,last,c.sound);last=c.at;
                Assert.Less(c.at,Stage.Total,c.sound);Assert.AreEqual(c.shot,Stage.ShotAt(c.at),c.sound+" at "+c.at);
                Assert.Greater(c.level,0,c.sound);Assert.LessOrEqual(c.level,1,c.sound);
                // Three seconds of nothing, and one tap.
                if(c.at>=42&&c.at<45)Assert.AreEqual("badge",c.sound);
            }
        }

        [Test] public void PlannedEndingSoundsAreInOrderAndInTheirOwnShots()
        {
            var plans=Shots.Load(UnityEngine.Resources.Load<UnityEngine.TextAsset>("Shots").text);
            foreach(var id in new[]{"Consolidation","Betrayal","Collapse"})
            {
                var plan=plans.Find(id);float last=0;bool hand=false;
                Assert.AreNotSame(Foley.Ascension,Foley.Table(id));
                foreach(var c in Foley.Table(id))
                {
                    string where=id+" "+c.sound+" at "+c.at;
                    Assert.GreaterOrEqual(c.at,last,where);last=c.at;Assert.Less(c.at,plan.duration,where);
                    Assert.AreEqual(c.shot,ShotStage.ShotAt(plan,c.at),where);Assert.That(c.level,Is.GreaterThan(0).And.LessThanOrEqualTo(1),where);
                    hand|=c.at>plan.handStart&&c.at<=plan.handAuto;
                }
                Assert.IsTrue(hand,id+" gives your hand no sound");
            }
        }

        [Test] public void EveryKnockIsTheLiftDoorsHittingTheLeg()
        {
            int knocks=0;
            foreach(var c in Foley.Ascension)if(c.sound=="knock")
            {
                knocks++;Assert.AreEqual(Stage.DoorLeg,Stage.DoorReach(c.at),.001f,"at "+c.at);
                Assert.Less(Stage.DoorReach(c.at-.12f),Stage.DoorLeg-.1f,"still closing before "+c.at);
            }
            Assert.AreEqual(3,knocks);
            for(float t=25;t<34;t+=.01f)Assert.LessOrEqual(Stage.DoorReach(t),Stage.DoorLeg+.0001f,"through the leg at "+t);
            Assert.Less(Stage.DoorReach(33.9f),.5f,"they give up open");
        }

        [Test] public void EveryCueJoinsKeepsItsLevelAndStaysUnderFullScale()
        {
            var faults=new List<string>();
            Parallel.ForEach(Score.Book,new ParallelOptions{MaxDegreeOfParallelism=4},cue=>
            {
                void Fault(string s){lock(faults)faults.Add(cue.id+" "+s);}
                float[] all=null;
                for(int layer=0;layer<cue.layers;layer++)
                {
                    var band=cue.Write(layer);var data=Play(band);
                    if(band.Notes==0)Fault("layer "+layer+" is empty");
                    if(band.Loop==cue.sting)Fault("loops the wrong way");
                    float step=0;for(int i=2;i<data.Length;i++)step=Math.Max(step,Math.Abs(data[i]-data[i-2]));
                    for(int side=0;side<2;side++)
                        // A sting may open on a bell. It never comes round again, so it only has to end in silence.
                        if(Math.Abs((cue.sting?0:data[side])-data[data.Length-2+side])>(cue.sting?1e-3f:step))Fault("clicks where it "+(cue.sting?"ends":"joins")+", layer "+layer);
                    if(data.Any(x=>!(Math.Abs(x)<.95f)))Fault("is over full scale, layer "+layer);
                    // Trouble is an extra, not part of the agreed level.
                    if(all==null)all=data;else if(data.Length!=all.Length)Fault("layers differ in length");else if(layer<3)for(int i=0;i<all.Length;i++)all[i]+=data[i];
                }
                double level=10*Math.Log10(all.Sum(x=>(double)x*x)/all.Length);
                if(Math.Abs(level-cue.level)>.5)Fault($"is at {level:F1} dB instead of {cue.level}");
            });
            Assert.IsEmpty(faults,string.Join("\n",faults));
        }

        [Test] public void LongRoomsHaveLongMusicAndEveryEndingHasItsOwn()
        {
            float Seconds(string id){var c=Score.Find(id);Assert.NotNull(c,id);return c.Write(0).Length/(float)Band.Rate;}
            foreach(var id in new[]{"archive","lantern","iron","office"})Assert.GreaterOrEqual(Seconds(id),90,id);
            foreach(var id in new[]{"title","credits"})Assert.GreaterOrEqual(Seconds(id),60,id);
            foreach(Ending e in Enum.GetValues(typeof(Ending)))if(e!=Ending.Pending)Assert.GreaterOrEqual(Seconds(e.ToString()),30,e.ToString());
            foreach(var id in new[]{"tube","air","window"})Assert.AreEqual(4,Score.Find(id).layers,id);
            foreach(var id in new[]{"sable","lift","promotion","demotion","morning","evening","perfect","disaster"})Assert.NotNull(Score.Find(id),id);
            Assert.AreEqual(Score.Book.Length,Score.Book.Select(c=>c.id).Distinct().Count());
        }

        // A room is picked up in the middle of its music. That has to be the same music.
        [Test] public void AResumedCueMatchesTheOriginal()
        {
            var cue=Score.Find("lantern");var band=cue.Write(0);int from=(int)(cue.bar*band.Frame)*16;
            var whole=Play(band);var later=Play(cue.Write(0),from);
            double error=0,power=0;
            for(int i=0;i<Band.Rate*20;i++){double d=later[i]-whole[(from*2+i)%whole.Length];error+=d*d;power+=whole[i]*whole[i];}
            Assert.Less(error/power,1e-3);
        }
    }
}
