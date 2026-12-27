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
        public void Plant(float cycle,float weight,Citizen c)
        {
            var p=CastCrowdPlan.Of(Variant);
            SetLeg(c.left,c.shinL,c.footL,CastCrowdPlan.Step(p,cycle,weight));
            SetLeg(c.right,c.shinR,c.footR,CastCrowdPlan.Step(p,cycle+.5f,weight));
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
            if(rig.eyes)rig.eyes.localScale=new Vector3(1,Mathf.Max(.04f,1-blink),1);
            Pose(c,face,weight,swing,bank,habit,c.calm?0:Mathf.Sin(clock*1.4f+Variant));
        }
        void Pose(Citizen c,float face,float walk,float swing,float bank,float habit,float breath)
        {
            var p=CastCrowdPlan.Of(Variant);
            float roll=bank*2+swing*1.4f,pitch=p.Posture+walk*2;
            float l=swing*18-3,r=-swing*18-3,lr=-9,rr=9,el=-18,er=-18;
            float hx=4,hy=face*.45f;
            if(family==0){
                // Roof height is regulated; check the clearance, not the rain.
                // Holding arm stays fixed against the canopy's handle.
                r=0;rr=0;er=-90;l=swing*13-5;el=-22;
                hx=5-12*habit;hy+=7*habit;roll+=habit*3;
            }else if(family==1){
                // An already-valid permit must be checked yet again.
                r=-36-habit*30;rr=14;er=-51-habit*17;
                l=swing*12-4;el=-24;hx=10+habit*16;
            }else{
                // The form for a yawn interrupts the very rest it describes.
                l=-32;lr=-14;el=-55-habit*9;
                r=-swing*9-7-habit*33;rr=10;er=-18-quietBend(habit);
                hx=8+habit*7;
            }
            Quaternion tilt=Quaternion.Euler(pitch,0,roll);
            c.coat.localRotation=tilt;
            c.coat.localPosition=Vector3.up*(c.left.localPosition.y-p.Hip*.001f+.004f*breath)+
                (Vector3.up-tilt*Vector3.up)*(p.Hip*.001f);
            c.head.localRotation=Quaternion.Euler(hx,hy,0);
            c.armL.localRotation=Quaternion.Euler(l,0,lr);c.armR.localRotation=Quaternion.Euler(r,0,rr);
            c.handL.localRotation=Quaternion.Euler(el,0,0);c.handR.localRotation=Quaternion.Euler(er,0,0);
        }
        static float quietBend(float habit)=>habit*36;
    }
}
