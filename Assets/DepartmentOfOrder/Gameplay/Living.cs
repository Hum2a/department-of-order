using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gesture=Veyr.PlayerHandsPlan.Action;

namespace Veyr
{
    // The parts of a place that answer to the clerk: a crowd that knows their rank, named people
    // with something small of their own to do, and the clerk's own hands.
    public sealed partial class Session
    {
        readonly List<Citizen> habits=new List<Citizen>();
        readonly List<GameObject> extras=new List<GameObject>();
        string habitsFor="";
        PlayerHands hands;

        // After the street and everything the clerk has done to it are standing. A new visit
        // starts everybody afresh. A filing only changes how they look at you.
        readonly Dictionary<string,GameObject> resting=new Dictionary<string,GameObject>();
        Citizen[] knownCrowd;
        Transform knownCity;
        void ParkExtras()
        {
            foreach(var c in habits)if(c)CastLifeAct.Detach(c);
            foreach(var g in extras)if(g)
            {
                g.SetActive(false);g.transform.SetParent(transform,false);
                if(resting.ContainsKey(g.name))Destroy(g);else resting.Add(g.name,g);
            }
            habits.Clear();extras.Clear();habitsFor="";
        }
        public void ReleaseSetup()
        {
            foreach(var g in resting.Values)if(g)Destroy(g);
            resting.Clear();Quarter.Release();
        }
        void Populate(bool arriving)=>quarter.Schedule(PreparePeople(arriving));
        IEnumerator PreparePeople(bool arriving)
        {
            using var cost=Frames.Mark("people");
            bool live=!quarter.bare&&state.Outcome==Ending.Pending;
            if(Outside)
            {
                StreetPrints.Show(quarter,area,quarter.bare?0:state.Day);
                yield return null;
                if(arriving)foreach(var step in quarter.Recast(cast))yield return step;
                var city=quarter.GetComponent<Consequences>();
                var root=city?city.Root:null;
                if(arriving||knownCrowd==null||!object.ReferenceEquals(root,knownCity))
                {
                    knownCrowd=quarter.GetComponentsInChildren<Citizen>(true);
                    knownCity=root;
                }
                var crowd=knownCrowd;
                if(live)CastCrowdAct.ConfigureRankOrdered(state.Seed,area,state.Day,state.Grade,state.Tension,state.Trust,state.Services,crowd,arriving);
                else foreach(var c in crowd)if(c&&c.gameObject.activeInHierarchy&&c.TryGetComponent<CastCrowdAct>(out var a))a.ClearRank();
            }
            string due=live?area+"/"+state.Day:"";
            if(arriving||due!=habitsFor)
            {
                ParkExtras();habitsFor=due;
                if(live)foreach(var p in CastLifePlaces.For(state.Day,area))
                {
                    yield return null;
                    // A missing habit is a quieter street. It must never leave the clerk behind the curtain.
                    try{Occupy(p);}
                    catch(Exception e) when(!testing){Debug.LogWarning("Habit left out "+p.Moment+": "+e.Message);}
                }
            }
            foreach(var c in habits)if(c){c.calm=prefs.calm;c.haste=state.Day>=Quarter.Unhurried?.55f:1;}
        }
        void Occupy(CastLifePlaces.Place p)
        {
            Citizen who=null;
            if(CastLifePlaces.NeedsSpawn(p))
            {
                var prefab=Array.Find(cast,g=>g&&Booth.Same(p.Person,g.name));
                if(!prefab)throw new ArgumentException("Nobody to play "+p.Person);
                var at=new Vector3(p.X,0,p.Z);
                if(!resting.TryGetValue(p.Person,out var g)||!g)
                    g=Quarter.Stand(prefab,transform,at,p.Yaw,1,0,p.Day*1.3f);
                else
                {
                    resting.Remove(p.Person);
                    g.GetComponent<Citizen>().phase=p.Day*1.3f;
                }
                g.transform.SetParent(quarter.transform,false);
                g.transform.localPosition=at;
                g.transform.localRotation=Quaternion.Euler(0,p.Yaw,0);
                g.SetActive(true);
                g.name=p.Person;extras.Add(g);who=g.GetComponent<Citizen>();
            }
            else if(p.Kind==CastLifePlaces.Anchor.DailyVisitor)
            {
                var guest=quarter.visitors[p.Day-1];
                if(guest)who=guest.GetComponentInChildren<Citizen>();
                if(who&&Mathf.Abs(who.transform.localPosition.x-p.X)<.2f)
                {var at=who.transform.localPosition;at.x=p.X;who.transform.localPosition=at;}
            }
            else
            {
                float near=2;
                foreach(var c in quarter.Residents)
                {
                    if(!c||!c.gameObject.activeInHierarchy)continue;
                    float away=Vector2.Distance(new Vector2(c.transform.localPosition.x,c.transform.localPosition.z),new Vector2(p.X,p.Z));
                    if(away<near&&c.TryGetComponent<CounterAct>(out var act)&&act.supervisor==(p.Kind==CastLifePlaces.Anchor.RecordsCounter)){near=away;who=c;}
                }
            }
            if(!who)throw new ArgumentException("Nobody at "+p.Moment);
            CastLifeAct.Attach(who,p.Moment,quarter.stone,quarter.palette);
            habits.Add(who);
        }

        // Always after the thing itself has happened. Nobody waits for a hand.
        void Reach(Gesture which,bool page)
        {
            if(!hands)return;
            hands.Cancel();
            bool inked=state.Sulk>0||(state.Signed?state.Street:state.Yesterday)==District.Blackout&&(state.Signed||state.Day>1);
            hands.Configure(!prefs.hideHands&&(!testing||lively),prefs.calm,state.Grade,inked);
            if(which!=Gesture.None&&(!page||HandRoom))hands.Play(which,page);
        }
        // Only pages with nothing printed in the right margin.
        bool HandRoom=>mode==Mode.Note||mode==Mode.Stamp||mode==Mode.Card&&!Current.IsCase;

        // Opt-in, with the city album.
        IEnumerator LivingAlbum()
        {
            var was=state;
            foreach(int ward in new[]{1,5,6})
            {
                state=was;yield return Travel(ward);
                Citizen near=null;
                foreach(var c in quarter.GetComponentsInChildren<Citizen>())
                    if(c.GetComponent<CastCrowdAct>()&&c.distance<.01f&&(!near||Mathf.Abs(c.transform.position.x)<Mathf.Abs(near.transform.position.x)))near=c;
                if(!near)foreach(var c in quarter.GetComponentsInChildren<Citizen>())if(c.GetComponent<CastCrowdAct>()){near=c;break;}
                Require(near,"Crowd in "+ward);
                for(int k=0;k<4;k++)
                {
                    CastCrowdAct.ConfigureRankOrdered(391,ward,2,Mathf.Min(k,2),k==3?80:20,60,k==3?20:70,quarter.GetComponentsInChildren<Citizen>(),true);
                    Vector3 from(float far)=>near.transform.position+near.transform.forward*far+Vector3.up*1.63f;
                    eye.transform.position=from(7);for(int i=0;i<20;i++)yield return null;
                    for(float t=0;t<1.2f;t+=Time.deltaTime)
                    {eye.transform.position=from(2.7f);eye.transform.rotation=Quaternion.LookRotation(near.transform.position+Vector3.up-eye.transform.position);yield return null;}
                    yield return Shot("40-rank-"+ward+"-"+k,-1);
                }
            }
            foreach(int ward in new[]{1,5,6})
            {
                state=was;yield return Travel(ward);
                Stand();StreetPrints.Show(quarter,ward,10);
                foreach(var p in StreetPrints.All)
                {
                    if(p.ward!=ward)continue;
                    var at=new Vector3(p.x,p.y,p.z);var turn=Quaternion.Euler(0,p.yaw,0);
                    var from=at-turn*Vector3.forward*Mathf.Max(1.1f,p.h*1.9f);
                    if(quarter.Hidden(from,at-turn*Vector3.forward*.06f,quarter.transform.Find("Print "+p.id)))Debug.LogWarning("DOO PRINT something stands before "+p.id);
                    yield return Picture("43-print-"+p.id,from,at);
                }
                yield return Picture("44-prints-"+ward,new Vector3(0,1.63f,-1),new Vector3(0,2,7));
            }
            foreach(var p in CastLifePlaces.All)
            {
                state=At(p.Day);
                yield return Travel(p.Area);
                Require(habits.Count>0,"Habits on day "+p.Day);
                Citizen who=habits.Find(c=>c.TryGetComponent<CastLifeAct>(out var act)&&act.Moment!=null&&act.Moment.Key==p.Moment);
                Require(who,"Habit "+p.Moment);
                var at=who.transform.position;
                eye.transform.position=at+who.transform.forward*3.1f+Vector3.up*1.5f;
                eye.transform.rotation=Quaternion.LookRotation(at+Vector3.up*.95f-eye.transform.position);eye.fieldOfView=38;
                yield return Shot("41-habit-"+p.Day.ToString("00")+"-"+p.Moment,p.Area==2||p.Area==4?-1:260);
            }
            state=was;yield return Travel(1);
            eye.fieldOfView=prefs.fov;lively=true;
            foreach(Gesture g in Enum.GetValues(typeof(Gesture)))
            {
                if(g==Gesture.None)continue;
                bool paper=g==Gesture.Paper||g==Gesture.Stamp||g==Gesture.Telephone;
                if(paper){Note(T("flow.irena-vale"),T("flow.desk-four-straight"));while(ui.Moving)yield return null;}
                else Show(Mode.Walk);
                yield return null;
                Reach(g,paper);float began=Time.unscaledTime;
                while(Time.unscaledTime-began<PlayerHandsPlan.Duration(g)*.5f)yield return null;
                Require(hands.Acting,"Hand "+g);
                yield return Shot("42-hand-"+g,-1);
            }
            lively=false;Show(Mode.Walk);state=was;
        }
        // The first answer to everything, as far as the morning asked for.
        Shift At(int day)
        {
            var s=new Shift(391);
            while(s.Day<day)
            {
                if(s.Signed){s=Office.Advance(book,s,new StartShift(s.Day+1)).State;continue;}
                var card=book.cards[s.Position];Shift next=null;
                for(int i=0;i<card.options.Length&&next==null;i++){var r=Office.File(book,s,new FileDecision(card.id,i));if(r.Accepted&&r.State.Outcome==Ending.Pending)next=r.State;}
                if(next==null)throw new InvalidOperationException("No way to day "+day);
                s=next;
            }
            return s;
        }
    }
}
