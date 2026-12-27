using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace Veyr
{
    // What the clerk's own choices have done to the city, and an album of all of it.
    public sealed partial class Session
    {
        AftermathBook aftermath;
        static readonly AftermathPlace[] Untouched={};

        // The title shows the square before anybody improved it.
        void Remember()=>Stand(Outside&&!quarter.bare?Aftermath.InWard(book,state,aftermath,state.Day,area):Untouched);
        Transform Stand(params AftermathPlace[] places)
        {
            var city=Consequences.Show(quarter,places,words,cast,prefs.calm);
            return city?city.Root:null;
        }

        // Opt-in with -veyReview -veyCity. Every stage, answer, rank and pairing alone, then each
        // street with all it can hold at once. Uses made-up places and never opens a save.
        IEnumerator CityRun()
        {
            Album("Evidence-City-"+Screen.height);
            var alone=new List<AftermathPlace>(CityPlan.Samples(book,aftermath));
            alone.AddRange(CityPlan.Samples(book,aftermath,true));
            foreach(int ward in new[]{5,6,1})
            {
                yield return Travel(ward);
                Require(area==ward&&mode==Mode.Walk,"Street "+ward);
                foreach(var p in alone)
                {
                    if(p.ward!=ward)continue;
                    quarter.Improve(p.day);
                    var root=Stand(p);
                    Require(root&&root.childCount==1,"One of "+p.id);
                    string name="30-city-"+p.id+"-"+(p.reacting?"with-"+p.reaction:p.option+"-"+p.stage+(p.id=="title"?"-"+p.label.ToLowerInvariant():""));
                    var parts=root.GetComponentsInChildren<MeshRenderer>();
                    var box=parts[0].bounds;
                    foreach(var part in parts)if(!part.GetComponentInParent<Citizen>())box.Encapsulate(part.bounds);
                    yield return Picture(name+"-near",new CityPlan(p,id=>words.Get(id)).view,box.center);
                    yield return Picture(name+"-far",new Vector3(0,1.63f,Mathf.Max(-14.5f,box.center.z-9.5f)),box.center);
                }
                foreach(int answer in new[]{0,1})
                {
                    Stand();
                    long before=Profiler.GetTotalAllocatedMemoryLong();
                    var all=CityPlan.Fullest(alone,ward,answer);
                    quarter.Improve(all[0].day);
                    var root=Stand(all);
                    Debug.Log($"DOO CITY {DistrictName} {all.Length} consequences, {root.GetComponentsInChildren<MeshRenderer>().Length} renderers, {root.GetComponentsInChildren<Citizen>().Length} people, {(Profiler.GetTotalAllocatedMemoryLong()-before)/1048576f:F2} MiB");
                    Require(root.childCount==all.Length,"All of "+DistrictName);
                    yield return Picture("31-city-full-"+ward+"-"+answer+"-arriving",new Vector3(0,1.63f,-14.5f),new Vector3(0,1.5f,0),150);
                    yield return Picture("31-city-full-"+ward+"-"+answer+"-leaving",new Vector3(0,1.63f,5.4f),new Vector3(0,1.5f,-9),150);
                }
                Require(!Stand(),"Street cleared");
            }
            yield return LivingAlbum();
            Debug.Log("DOO FINISH");
            Application.Quit(failed?9:0);
        }
        IEnumerator Picture(string name,Vector3 from,Vector3 at,int frames=0)
        {
            var was=eye.transform.position;var turn=eye.transform.rotation;float lens=eye.fieldOfView;
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(at-from));eye.fieldOfView=62;
            yield return Shot(name,frames);
            eye.transform.SetPositionAndRotation(was,turn);eye.fieldOfView=lens;
        }
    }
}
