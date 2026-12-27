using UnityEngine;

namespace Veyr
{
    // A stationary named person can be given one authored wordless habit for this visit.
    // No autonomous spawn, path, colliders, light, sound, gameplay command or new asset.
    public sealed class CastLifeAct : MonoBehaviour
    {
        public CastLifePlan.Moment Moment {get;private set;}
        Citizen person;
        CounterAct pair;
        CastAct cast;
        GameObject prop;
        Transform[] parts;
        float elapsed,paintDue,forearm,hip;
        bool interrupted,cueActive;
        Expression lastMood;

        public static CastLifeAct Attach(Citizen c,string key,Mesh block,Material[] palette)
        {
            var moment=CastLifePlan.Find(key);
            if(!c||moment==null||!block||palette==null||palette.Length<20)
                throw new System.ArgumentException("Bad named moment "+key);
            var pair=c.GetComponent<CounterAct>();
            var cast=c.GetComponent<CastAct>();
            string name=pair?(pair.supervisor?"Vale":"Malk"):cast?cast.Design.Name:"";
            if(name!=moment.Actor||c.distance>.001f||c.onAir)
                throw new System.ArgumentException("Moment needs the stationary "+moment.Actor+" rig");
            var act=c.GetComponent<CastLifeAct>();
            if(!act)act=c.gameObject.AddComponent<CastLifeAct>();
            c.life=act;
            if(act.Moment==moment&&act.prop)return act;
            act.ClearProp();act.person=c;act.pair=pair;act.cast=cast;act.Moment=moment;
            act.forearm=pair?.257f:cast.Design.Forearm*.001f;
            act.hip=pair?(pair.supervisor?.897f:.762f):cast.Design.Hip*.001f;
            act.elapsed=act.paintDue=0;act.interrupted=false;act.cueActive=false;
            act.prop=new GameObject("Habit: "+moment.Prop);act.prop.transform.SetParent(c.transform,false);
            act.prop.SetActive(false);act.parts=new Transform[moment.Pieces.Count];int index=0;
            foreach(var p in moment.Pieces)
            {
                var piece=new GameObject("Cut prop",typeof(MeshFilter),typeof(MeshRenderer));
                act.parts[index++]=piece.transform;piece.layer=c.gameObject.layer;piece.transform.SetParent(act.prop.transform,false);
                piece.transform.localPosition=Vector(p.At)*.001f;
                piece.transform.localRotation=Turn(p.Turn);piece.transform.localScale=Vector(p.Size)*.001f;
                piece.GetComponent<MeshFilter>().sharedMesh=block;
                var renderer=piece.GetComponent<MeshRenderer>();renderer.sharedMaterial=palette[p.Finish];
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            return act;
        }
        public static void Detach(Citizen c)
        {
            if(!c||!c.life)return;
            var act=c.life;act.Moment=null;act.ClearProp();c.life=null;
            if(act.pair)act.pair.LifeGreeting();if(act.cast)act.cast.LifeGreeting();
        }
        void ClearProp(){if(prop){prop.SetActive(false);Destroy(prop);prop=null;}parts=null;}
        internal void Cue(bool active){cueActive=active;}
        void OnDisable(){if(prop)prop.SetActive(false);}
        void OnDestroy(){ClearProp();}
        static Vector3 Vector(CastLifePlan.V v)=>new Vector3(v.X,v.Y,v.Z);
        static Quaternion Turn(CastLifePlan.V v)=>Quaternion.Euler(v.X,v.Y,v.Z);

        // Citizen's ordinary planted feet are already updated. Keep the hip compensated against
        // any change in torso rotation, and leave the authored lower-body gait completely alone.
        public static void ApplyPose(Citizen c,CastLifePlan.Pose p,float hip)
        {
            var next=Turn(p.Body);
            c.coat.localPosition+=(c.coat.localRotation*Vector3.up-next*Vector3.up)*hip;
            c.coat.localRotation=next;
            c.head.localRotation=Turn(p.Head);
            c.armL.localRotation=Turn(p.ArmL);c.armR.localRotation=Turn(p.ArmR);
            c.handL.localRotation=Turn(p.ElbowL);c.handR.localRotation=Turn(p.ElbowR);
        }
        public static Vector3 GripOffset(float forearm)=>new Vector3(0,-forearm-.032f,.035f);
        public static float PropClearance=>.063f;

        // Artist's score can be interrupted by the real player heading towards the person.
        // Hysteresis prevents rapid popping on the boundary; the original gaze/greeting takes over.
        // Caller passes the visitor in actor coordinates, not the arbitrary world origin.
        internal bool Step(float dt,Vector3 visitor)
        {
            if(Moment==null||!prop||person.onAir||person.distance>.001f)return false;
            float reach=interrupted?2.8f:2.1f;
            bool close=visitor.sqrMagnitude<=reach*reach&&visitor.z>-.2f&&Mathf.Abs(visitor.x)<reach;
            if(close||cueActive||person.talk>.02f){
                if(!interrupted){
                    interrupted=true;elapsed=0;paintDue=0;prop.SetActive(false);
                    if(pair)pair.LifeGreeting();else if(cast)cast.LifeGreeting();
                }
                return false;
            }
            interrupted=false;
            if(!prop.activeSelf){elapsed=0;prop.SetActive(true);}
            elapsed=(elapsed+dt)%Moment.Duration;
            var pose=Moment.PoseAt(elapsed,person.calm);
            if(pair)pair.Rest(person);else cast.Rest(person);
            ApplyPose(person,pose,hip);
            var hand=Moment.HeldBy==CastLifePlan.Anchor.Left?person.handL:person.handR;
            prop.transform.position=hand.TransformPoint(GripOffset(forearm))+person.transform.forward*PropClearance;
            prop.transform.rotation=person.transform.rotation*Turn(pose.PropTurn);
            for(int i=0;i<parts.Length;i++){
                var piece=Moment.PartAt(i,elapsed,person.calm);
                parts[i].localPosition=Vector(piece.At)*.001f;parts[i].localRotation=Turn(piece.Turn);
            }
            var mood=(Expression)pose.Mood;
            paintDue-=dt;
            if(mood!=lastMood||paintDue<=0){
                paintDue=.10f;lastMood=mood;
                float blink=person.calm?0:elapsed%3.1f>2.98f?1:0;
                if(pair)pair.LifeFace(mood,blink);else cast.LifeFace(mood,blink);
            }
            return true;
        }
    }
}
