using UnityEngine;

namespace Veyr
{
    public sealed class CastCrowdAct : MonoBehaviour
    {
        public int family;
        public CastCrowdRig rig;
        public CastCrowdRig[] cuts;
        Citizen citizen;
        bool assigned;
        readonly CastRankPlan.Encounter rankEncounter=new();
        bool rankConfigured,rankActive,dissenter;
        int rank,rankSeed,rankWard,rankDay;
        float rankAge;
        CastRankPlan.Mood mood;
        CastRankPlan.Reaction reaction;
        public CastRankPlan.Reaction CurrentReaction=>reaction;
        public CastRankPlan.Mood RankMood=>mood;
        public int ReactionCount=>rankEncounter.Count;
        public bool Dissenter=>dissenter;
        // Early courtesy uses the EXISTING full-stride stop. No new route, collision or teleport.
        internal float GiveWayDistance=>CastRankPlan.GiveWayDistance(rank,rankConfigured,dissenter);
        public int Variant=>rig?rig.id:family*4;
        public float Stride=>CastCrowdPlan.Of(Variant).Stride;
        public void Init(Citizen c)
        {
            citizen=c;
            if(rig)rig.Bind(c);
        }
        void Start()
        {
            // This fallback makes existing scenes useful before seed wiring.
            // Explicit assignment before Start avoids even a temporary swap.
            if(assigned)return;
            int slot=unchecked((Mathf.RoundToInt(transform.position.x*1009)^Mathf.RoundToInt(transform.position.z*3023)^Mathf.RoundToInt(citizen.phase*7919))&int.MaxValue);
            Assign(0,slot);
        }
        // Supply a hierarchy/author order which is stable on a revisit. Family
        // ordinals restart for each independent ward, not for each visible frame.
        public static void AssignOrdered(int seed,System.Collections.Generic.IEnumerable<Citizen> stableOrder)
        {
            int[] ordinals=new int[3];
            foreach(var person in stableOrder){
                if(!person)continue;
                var actor=person.GetComponent<CastCrowdAct>();
                if(actor)actor.Assign(seed,ordinals[actor.family]++);
            }
        }
        public void Assign(int campaignSeed,int familyOrdinal)
        {
            if(!citizen)citizen=GetComponent<Citizen>();
            assigned=true;
            int id=CastCrowdPlan.Choose(campaignSeed,family,familyOrdinal);
            Replace(id);
            if(rankConfigured)reaction=CastRankPlan.Choose(rank,mood,family,Variant,dissenter);
        }
        // Existing root, route, distance, phase and scene references never move.
        void Replace(int id)
        {
            if(rig&&rig.id==id){rig.Bind(citizen);return;}
            int i=id-family*4;
            if(cuts==null||i<0||i>=cuts.Length||!cuts[i])return;
            var old=rig;
            if(old)old.gameObject.SetActive(false);
            rig=Instantiate(cuts[i],transform,false);
            rig.Bind(citizen);
            if(old){
                // Existing city figures sometimes carry an external, scene-authored
                // load attached to a hand. These mesh rigs own no hand children.
                CarryChildren(old.handL,rig.handL);CarryChildren(old.handR,rig.handR);
                Destroy(old.gameObject);
            }
            Plant(0,0,citizen);
            Rest(citizen);
        }
        static void CarryChildren(Transform from,Transform to){while(from.childCount>0)from.GetChild(0).SetParent(to,false);}
        // Same stable active authored order as the ward, plus its consequence figures. Call once
        // after saved state and all active visitors are joined; no named/phone/stage actors.
        public static void ConfigureRankOrdered(int seed,int ward,int day,int grade,int heat,int trust,int services,
            System.Collections.Generic.IEnumerable<Citizen> stableOrder,bool beginVisit=false)
        {
            if(ward!=1&&ward!=5&&ward!=6)return;
            var all=new System.Collections.Generic.List<CastCrowdAct>();
            foreach(var c in stableOrder){
                if(!c||!c.gameObject.activeInHierarchy||c.onAir)continue;
                var a=c.GetComponent<CastCrowdAct>();
                if(a&&!all.Contains(a))all.Add(a);
            }
            int rare=CastRankPlan.Dissenter(seed,ward,all.Count);
            // A new consequence figure on the same visit must not replace an already present refusal.
            if(!beginVisit)for(int i=0;i<all.Count;i++){
                var a=all[i];if(a.rankConfigured&&a.dissenter&&a.rankSeed==seed&&a.rankWard==ward&&a.rankDay==day){rare=i;break;}
            }
            for(int i=0;i<all.Count;i++)all[i].ConfigureRank(seed,ward,day,grade,heat,trust,services,i==rare,beginVisit);
        }
        // Placement helper only. Call before activating/awakening a new walker, after the
        // WHOLE swept route has certified spare clearance. Never apply this to an active actor.
        public static Vector3 CertifiedStart(Vector3 authored,float spare,int grade,int heat,int trust,int services,bool rare)
            =>authored+Vector3.right*CastRankPlan.RouteOffset(authored.x,spare,grade,CastRankPlan.MoodOf(heat,trust,services),rare);
        public void ConfigureRank(int seed,int ward,int day,int grade,int heat,int trust,int services,bool rare,bool beginVisit=false)
        {
            if(grade<0||grade>2)throw new System.ArgumentOutOfRangeException(nameof(grade));
            bool reset=!rankConfigured||beginVisit||seed!=rankSeed||ward!=rankWard||day!=rankDay;
            if(reset){rankEncounter.Reset();rankAge=0;rankActive=false;}
            rankConfigured=true;rankSeed=seed;rankWard=ward;rankDay=day;
            rank=grade;mood=CastRankPlan.MoodOf(heat,trust,services);dissenter=rare;
            reaction=CastRankPlan.Choose(rank,mood,family,Variant,dissenter);
        }
        // Title/finale copies keep the D64 habits but do not salute the camera.
        public void ClearRank()
        {
            rankConfigured=rankActive=dissenter=false;rankAge=0;rankEncounter.Reset();
            reaction=CastRankPlan.Reaction.Ignore;
        }
        internal void RankStep(float dt,Vector3 local,bool eligible)
        {
            if(!rankConfigured)return;
            float distance=local.magnitude*transform.lossyScale.z;
            bool inView=local.z>.1f&&Mathf.Abs(local.x)<local.z*1.8f;
            rankActive=rankEncounter.Update(dt,distance,inView,eligible&&reaction!=CastRankPlan.Reaction.Ignore);
            rankAge=rankActive?rankAge+dt:0;
        }
        public void Plant(float cycle,float weight,Citizen c)
        {
            var p=CastCrowdPlan.Of(Variant);
            SetLeg(c.left,c.shinL,c.footL,CastCrowdPlan.Step(p,cycle,weight));
            SetLeg(c.right,c.shinR,c.footR,CastCrowdPlan.Step(p,cycle+.5f,weight));
            c.ShapeHem(weight);
        }
        static void SetLeg(Transform thigh,Transform knee,Transform boot,CastCrowdPlan.Leg l)
        {
            thigh.localPosition=new Vector3(thigh.localPosition.x,l.HipY,0);
            thigh.localRotation=Quaternion.Euler(l.Thigh,0,0);
            knee.localRotation=Quaternion.Euler(l.Knee,0,0);
            boot.localRotation=Quaternion.Euler(l.Boot,0,0);
        }
        public void Rest(Citizen c)=>Pose(c,0,0,0,0,0,0);
        public void Act(Citizen c,float clock,float face,float weight,float swing,float bank)
        {
            // One tiny habit whether moving or waiting. No mesh updates or allocations.
            float phase=Mathf.Repeat(clock+Variant*1.17f,6.7f+Variant*.17f);
            float habit=c.calm?0:Mathf.Sin(Mathf.Clamp01((phase-3.1f)/.92f)*Mathf.PI);
            float blink=c.calm?0:Mathf.Sin(Mathf.Clamp01(Mathf.Repeat(clock+Variant*.47f,3.9f+Variant*.13f)/.16f)*Mathf.PI);
            Pose(c,face,weight,swing,bank,habit,c.calm?0:Mathf.Sin(clock*1.4f+Variant),blink);
        }
        static Quaternion Turn(CastRankPose.Angles a)=>Quaternion.Euler(a.X,a.Y,a.Z);
        void Pose(Citizen c,float face,float walk,float swing,float bank,float habit,float breath,float blink=0)
        {
            var p=CastCrowdPlan.Of(Variant);
            float weight=rankConfigured&&rankActive?(c.calm?1:rankEncounter.Weight):0;
            // Do not stack the ordinary habit's raised prop over a rank gesture.
            habit*=1-weight;
            var pose=CastRankPose.Build(p,face,walk,swing,bank,habit,blink,rankConfigured,rank,mood,reaction,weight,rankAge,c.calm,dissenter);
            Quaternion tilt=Turn(pose.Body);
            c.coat.localRotation=tilt;
            c.coat.localPosition=Vector3.up*(c.left.localPosition.y-p.Hip*.001f+.004f*breath)+
                (Vector3.up-tilt*Vector3.up)*(p.Hip*.001f);
            c.head.localRotation=Turn(pose.Head);
            c.armL.localRotation=Turn(pose.ArmL);c.armR.localRotation=Turn(pose.ArmR);
            c.handL.localRotation=Turn(pose.ElbowL);c.handR.localRotation=Turn(pose.ElbowR);
            if(rig.eyes)rig.eyes.localScale=new Vector3(1,pose.Eyes,1);
        }
    }
}
