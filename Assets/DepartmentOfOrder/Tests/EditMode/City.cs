using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Veyr.Tests
{
    // The measurements of everything the clerk's choices build, taken before any of it is built.
    public sealed class City
    {
        // Half the width of the lane kept clear from the tram to the door, and how high it is clear.
        const float Lane=1.72f,Head=2.2f;
        Book book;AftermathBook copy;Phrasebook words;
        List<AftermathPlace> all;
        [OneTimeSetUp] public void Open()
        {
            book=Records.Open();copy=Records.OpenAftermath(book);words=Records.OpenPhrases();
            all=CityPlan.Samples(book,copy).Concat(CityPlan.Samples(book,copy,true)).ToList();
        }
        CityPlan Plan(AftermathPlace p)=>new CityPlan(p,id=>words.Get(id));
        static string Name(AftermathPlace p)=>p.id+" "+p.option+" "+p.stage+" "+p.reaction;

        [Test] public void EveryStageAnswerAndPairIsDrawn()
        {
            foreach(var rule in copy.consequences)
            {
                int wanted=rule.variants!=null&&rule.variants.Length>0?rule.variants.Length:rule.stages.Length;
                Assert.AreEqual(wanted,all.Where(p=>p.id==rule.id&&!p.reacting).Select(p=>p.option+"/"+p.stage).Distinct().Count(),rule.id);
            }
            foreach(var pair in copy.pairs)Assert.AreEqual(2,all.Where(p=>p.reaction==pair.id).Select(p=>p.id).Distinct().Count(),pair.id);
            foreach(var p in all)
            {
                var plan=Plan(p);
                Assert.AreEqual(p.ward,book.At(p.day).area,Name(p)+" is photographed in the wrong street");
                Assert.IsTrue(plan.parts.Count>10&&plan.parts.Count<130,Name(p)+" has "+plan.parts.Count+" parts");
                Assert.IsNotEmpty(plan.solids,Name(p));
                Assert.LessOrEqual(plan.people.Count,p.crowd,Name(p));
                Assert.IsTrue(plan.notices.Any(n=>n.text==p.label.Replace(" / ","\n")),Name(p)+" does not carry its words");
                foreach(var n in plan.notices)Assert.IsTrue(Lettering.Can(n.text),n.text);
            }
        }
        [Test] public void NothingStandsInTheLaneOrOnAnArrival()
        {
            foreach(var p in all)
            {
                var plan=Plan(p);
                foreach(var part in plan.parts)
                {
                    var box=Box(part);
                    // A sheet of paper on the ground is only litter.
                    if(box.max.y<.05f||box.min.y>Head)continue;
                    Assert.IsTrue(box.min.x>=Lane||box.max.x<=-Lane,Name(p)+" reaches into the lane at "+box.center);
                }
                foreach(var wall in plan.solids)Assert.IsTrue(wall.min.x>=Lane||wall.max.x<=-Lane,Name(p)+" blocks the lane");
                foreach(var f in plan.people)Assert.Greater(Mathf.Abs(f.at.x),Lane+.3f,Name(p)+" has somebody in the lane");
            }
        }
        [Test] public void EverythingInOneStreetFitsTogether()
        {
            foreach(int ward in new[]{1,5,6})
                foreach(int answer in new[]{0,1})
                {
                    var places=CityPlan.Fullest(all,ward,answer);
                    var plans=places.Select(Plan).ToArray();
                    Assert.AreEqual(copy.consequences.Count(r=>r.ward==ward),places.Length);
                    Assert.LessOrEqual(plans.Sum(q=>q.people.Count),12,"Too many people in ward "+ward);
                    for(int i=0;i<plans.Length;i++)
                        for(int j=0;j<plans.Length;j++)
                        {
                            if(i==j)continue;
                            foreach(var a in plans[i].solids)
                            {
                                foreach(var b in plans[j].solids)Assert.IsFalse(a.Intersects(b),places[i].id+" runs into "+places[j].id);
                                foreach(var f in plans[j].people)
                                    Assert.IsFalse(a.Intersects(new Bounds(f.at+Vector3.up*.9f,new Vector3(.5f,1.7f,.5f))),"Somebody from "+places[j].id+" stands inside "+places[i].id);
                            }
                        }
                }
        }
        static Bounds Box(CityPlan.Part part)
        {
            var box=new Bounds(part.at,Vector3.zero);
            for(int i=0;i<8;i++)box.Encapsulate(part.at+part.turn*Vector3.Scale(part.size*.5f,new Vector3((i&1)*2-1,(i&2)-1,(i&4)/2-1)));
            return box;
        }
    }
}
