using System.Collections.Generic;
using UnityEngine;
using static Veyr.CastEndingPlan;

namespace Veyr
{
    // One component on an ending-only copy. Stage owns its root and schedules
    // Apply after ordinary Update (or disables Citizen). No autonomous Update.
    public sealed class CastEndingAct : MonoBehaviour
    {
        sealed class Wrist
        {
            public GameObject Original;
            public CastEndingInsert Insert;
            public Hand Current;
            public bool Supported=>Original&&Insert;
            public void Set(Hand hand,bool ladle)
            {
                Current=hand;
                if(!Supported)return;
                bool old=hand==Hand.Rest||ladle&&hand==Hand.Fire;
                if(Original.activeSelf!=old)Original.SetActive(old);
                if(Insert.gameObject.activeSelf==old)Insert.gameObject.SetActive(!old);
                if(!old)Insert.SetGrip(hand);
            }
        }
        Citizen citizen;
        CounterAct pair;
        CastAct cast;
        Wrist left,right;
        bool ready,hasFace,lastCalm;
        string lastEnding;int lastShot;float lastTime,lastX,lastY,lastTalk;Face lastMood;
        static Vector3 Vec(V v)=>new(v.X,v.Y,v.Z);
        static Quaternion Rot(V v)=>Quaternion.Euler(Vec(v));
        void Init(Citizen c,Actor role)
        {
            if(ready)return;
            ready=true;citizen=c;pair=GetComponent<CounterAct>();cast=GetComponent<CastAct>();
            float forearm=cast?cast.Design.Forearm*.001f:.223f;
            if(role==Actor.Sable)forearm*=1.22f; // past the intentionally overlong velvet cuff
            int pigment=cast?cast.Design.Skin:pair&&pair.supervisor?0:12;
            float scale=role==Actor.Sable?.72f:role==Actor.Malk?.9f:1f;
            left=BuildWrist(c.handL,true,forearm,scale,pigment);
            right=BuildWrist(c.handR,false,forearm,scale,pigment);
        }
        static Wrist BuildWrist(Transform elbow,bool left,float forearm,float scale,int pigment)
        {
            var result=new Wrist();if(!elbow)return result;
            foreach(Transform child in elbow)if(child.name.EndsWith("Ending original hand",System.StringComparison.Ordinal)){
                result.Original=child.gameObject;break;}
            if(!result.Original)return result; // old/unrebuilt prefab: never double-print its hands
            var material=elbow.GetComponent<MeshRenderer>().sharedMaterial;
            var insert=CastEndingInsert.Create(elbow,Hand.Open,left,pigment,material);
            insert.transform.localPosition=new Vector3(0,-forearm+.005f,0);
            insert.transform.localRotation=Quaternion.Euler(90,0,0);
            insert.transform.localScale=Vector3.one*scale;
            insert.gameObject.SetActive(false);result.Insert=insert;return result;
        }
        public static bool Apply(Citizen c,string ending,int shot,Actor actor,float seconds,bool calm,bool mirrored=false)
        {
            if(!c)return false;
            var track=CastEndingPlan.Find(ending,shot,actor);
            // Detached inserts have their own local set placement and should not
            // alter an off-camera named actor at all.
            if(track==null||track.HandsOnly||!TryPose(ending,shot,actor,seconds,calm,out var pose))return false;
            if(!c.TryGetComponent<CastEndingAct>(out var act))act=c.gameObject.AddComponent<CastEndingAct>();
            act.Init(c,actor);
            if(act.lastEnding!=ending||act.lastShot!=shot||act.lastCalm!=calm||seconds<act.lastTime)act.hasFace=false;
            act.lastEnding=ending;act.lastShot=shot;act.lastTime=seconds;act.lastCalm=calm;
            act.Paint(actor,mirrored?pose.Mirrored():pose);return true;
        }
        void Paint(Actor role,CastEndingPlan.Pose p)
        {
            var c=citizen;
            // Original hips and root remain planted. Recompute only the upper body
            // tilt around its own hip so neither stance nor overall camera mark drifts.
            if(cast)cast.Plant(0,0,c);
            var tilt=Rot(p.Body);float hip=cast?cast.Design.Hip*.001f:.89f;
            float lower=cast?c.left.localPosition.y-hip:0;
            c.coat.localRotation=tilt;c.coat.localPosition=Vector3.up*lower+(Vector3.up-tilt*Vector3.up)*hip;
            c.head.localRotation=Rot(p.Head);
            c.armL.localRotation=Rot(p.ArmL);c.armR.localRotation=Rot(p.ArmR);
            c.handL.localRotation=Rot(p.ElbowL);c.handR.localRotation=Rot(p.ElbowR);
            bool repaint=c.enabled||!hasFace||lastMood!=p.Mood||Mathf.Abs(lastX-p.EyeX)>=.01f||Mathf.Abs(lastY-p.EyeY)>=.01f||Mathf.Abs(lastTalk-p.Talk)>=.02f;
            if(repaint){
            hasFace=true;lastMood=p.Mood;lastX=p.EyeX;lastY=p.EyeY;lastTalk=p.Talk;
            bool worn=p.Mood==Face.WornSmile; var mood=worn?Expression.Neutral:(Expression)(int)p.Mood;
            if(pair)pair.EndingFace(mood,p.Talk,p.EyeX,p.EyeY);
            else if(cast)cast.EndingFace(mood,p.Talk,p.EyeX,p.EyeY,worn);
            else{
                // Generic NewClerk: real legacy head and eyelids, no substitute named face.
                if(c.pupilL)c.pupilL.localPosition=c.pupilR.localPosition=new Vector3(p.EyeX*.008f,p.EyeY*.006f,0);
                float open=mood==Expression.Alarmed?.9f:mood==Expression.Smug?.36f:.57f;
                if(c.lidL)c.lidL.localScale=c.lidR.localScale=new Vector3(1,1-open,1);
                if(c.browL){float b=mood==Expression.Alarmed?16:mood==Expression.Smug?-6:3;c.browL.localRotation=Quaternion.Euler(0,0,-b);c.browR.localRotation=Quaternion.Euler(0,0,b);}
                if(c.maw)c.maw.localScale=new Vector3(1,.35f+p.Talk*3.9f,1);
            }
            }
            left.Set(p.Left,false);right.Set(p.Right,role==Actor.Nima);
        }
        // External props are staged by Claude. This socket is their contact, not
        // their centre. Return false for legacy Rest/Fire or unreconstructed hand.
        public static bool TrySocket(Citizen c,bool left,out Transform socket)
        {
            socket=null;var act=c?c.GetComponent<CastEndingAct>():null;
            if(!act||!act.ready)return false;
            var wrist=left?act.left:act.right;
            if(!wrist.Supported||!wrist.Insert.gameObject.activeSelf)return false;
            socket=wrist.Insert.Socket;return true;
        }
        public static void Clear(Citizen c)
        {
            var act=c?c.GetComponent<CastEndingAct>():null;if(!act||!act.ready)return;
            act.hasFace=false;act.left.Set(Hand.Rest,false);act.right.Set(Hand.Rest,false);
            if(act.pair)act.pair.SetMood(Expression.Neutral,"");
            if(act.cast)act.cast.SetMood(Expression.Neutral,"");
        }
    }

}
