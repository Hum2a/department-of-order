using UnityEngine;

namespace Veyr
{
    public sealed class Citizen : MonoBehaviour
    {
        public CastHemRig hem;
        public void ShapeHem(float weight){if(hem)hem.Apply(weight);}
        public Transform coat, head, left, right, armL, armR, shinL, shinR, footL, footR, handL, handR;
        public Transform maw, lip, lidL, lidR, browL, browR, pupilL, pupilR;
        public float distance, phase, posture, brow;
        public bool calm;
        [System.NonSerialized] public float haste=1;
        // Set each frame by the exchange while this person is speaking.
        [System.NonSerialized] public float talk;
        [System.NonSerialized] public bool onAir;
        Vector3 start;
        Quaternion facing;
        Transform visitor;
        float route, ease=1, hold, clock, attention, greeting, gaze, jaw, speech, blink=1.3f, dart;
        Vector2 glance;
        System.Random nerves;
        CounterAct performer;
        CastAct cast;
        CastCrowdAct crowd;
        internal CastLifeAct life;

        bool awake;
        void Awake()
        {
            awake=true;
            start=transform.position; facing=transform.rotation; clock=route=phase;
            performer=GetComponent<CounterAct>();
            cast=GetComponent<CastAct>();
            crowd=GetComponent<CastCrowdAct>();if(crowd)crowd.Init(this);
            nerves=new System.Random(name.Length*31+(int)(phase*70));
            var lens=Camera.main??FindAnyObjectByType<Camera>();
            if(lens)visitor=lens.transform;
        }
        // The two ends of the line this person walks. The same spot for anybody standing.
        public Vector3 Begins=>distance>0&&awake?start:transform.position;
        public Vector3 Ends=>Begins+Heading*Vector3.forward*distance;
        public Quaternion Heading=>distance>0&&awake?facing:transform.rotation;
        // Two people closer than this, middle to middle, are inside one another.
        public const float Shoulders=.55f;
        // The nearest two people can ever come. Nobody turns off their line, so it holds whatever the
        // timing, however long the clerk has held one of them up.
        public static float Apart(Citizen p,Citizen q)
        {
            Vector3 a=p.Begins,b=p.Ends,c=q.Begins,d=q.Ends;
            a.y=b.y=c.y=d.y=0;Vector3 u=b-a,v=d-c,w=a-c;
            float Cross(Vector3 m,Vector3 n)=>m.x*n.z-m.z*n.x;
            float k=Cross(u,v);
            if(Mathf.Abs(k)>1e-6f){float s=Cross(v,w)/k,t=Cross(u,w)/k;if(s>=0&&s<=1&&t>=0&&t<=1)return 0;}
            float To(Vector3 at,Vector3 from,Vector3 to)
            {var l=to-from;float m=l.sqrMagnitude;return (at-from-l*(m<1e-8f?0:Mathf.Clamp01(Vector3.Dot(at-from,l)/m))).magnitude;}
            return Mathf.Min(Mathf.Min(To(a,c,d),To(b,c,d)),Mathf.Min(To(c,a,b),To(d,a,b)));
        }
        public void Watch(Transform lens)=>visitor=lens;
        static readonly System.Collections.Generic.List<Citizen> about=new System.Collections.Generic.List<Citizen>();
        void OnEnable()=>about.Add(this);
        void OnDisable()=>about.Remove(this);
        // How far to step aside so nobody ends up inside anybody. It leans to one side, so walking straight
        // at a person goes round them and never sticks.
        public static Vector3 Elbow(Vector3 at,float room=.5f)
        {
            var push=Vector3.zero;
            foreach(var person in about)
            {
                var away=at-person.transform.position;
                if(person.onAir||Mathf.Abs(away.y)>1.2f)continue;
                away.y=0;float d=away.magnitude;
                if(d<room)push+=Quaternion.Euler(0,20,0)*(d>.001f?away/d:Vector3.right)*(room-d);
            }
            return push;
        }
        // The push above can lose when a wall or a second person pushes back. A step itself never goes
        // closer than this: whatever pointed inward is turned aside, to the same side the push leans.
        public const float Closest=.42f;
        public static Vector3 GoRound(Vector3 at,Vector3 step)
        {
            var go=new Vector3(step.x,0,step.z);
            for(int pass=0;pass<3;pass++)foreach(var person in about)
            {
                if(!Between(at,person,out var away))continue;
                float d=away.magnitude,next=(away+go).magnitude;
                if(d<.001f||next>=Closest||next>=d)continue;
                var outward=away/d;float excess=-Vector3.Dot(go,outward)-Mathf.Max(0,d-Closest);
                if(excess<=0)continue;
                go+=outward*excess;
                if(pass>0)continue;
                var side=Quaternion.Euler(0,90,0)*outward;
                go+=side*(Vector3.Dot(go,side)<-.2f*step.magnitude?-.5f:.5f)*excess;
            }
            if(Crowds(at,at+go))go=Vector3.zero;
            return new Vector3(go.x,step.y,go.z);
        }
        // True when moving from one spot to another ends too close to somebody, and closer than before.
        public static bool Crowds(Vector3 from,Vector3 to)
        {
            foreach(var person in about)
            {
                if(!Between(to,person,out var away))continue;
                Between(from,person,out var was);
                if(away.magnitude<Closest-.005f&&away.magnitude<was.magnitude-.0005f)return true;
            }
            return false;
        }
        static bool Between(Vector3 at,Citizen person,out Vector3 away)
        {
            away=at-person.transform.position;bool level=!person.onAir&&Mathf.Abs(away.y)<=1.2f;
            away.y=0;return level;
        }
        // A caption can reach an inactive resident before Awake; use the existing rigs.
        public void SetMood(Expression mood,string gesture)
        {
            if(!performer&&!cast){performer=GetComponent<CounterAct>();cast=GetComponent<CastAct>();}
            if(life)life.Cue(mood!=Expression.Neutral||!string.IsNullOrEmpty(gesture));
            if(performer)performer.SetMood(mood,gesture);else if(cast)cast.SetMood(mood,gesture);
        }
        public void Sit(Transform lens){visitor=lens;onAir=true;start=transform.position;facing=transform.rotation;}
        public Vector3 Sole(bool leftFoot)=>(leftFoot?footL:footR).position;
        public bool Turning {get; private set;}
        // Standing aside for somebody in the lane.
        public bool Waiting {get; private set;}
        // One planted foot, or neither at a turn. Lets a test measure drift against the pavement.
        public int Stance {get; private set;}

        // During stance each ankle moves back by exactly the distance travelled.
        // For the return stroke use a low arc and solve the two equal bones in the sagittal plane.
        static void Plant(Transform thigh,Transform knee,Transform boot,float cycle,float stride,float weight,bool tailored)
        {
            float u=Mathf.Repeat(cycle,1f);
            bool swing=u>=.5f;
            float t=swing?(u-.5f)*2:u*2;
            float arc=swing?Mathf.Sin(t*Mathf.PI)*weight:0;
            float z=(swing?Mathf.SmoothStep(-.5f,.5f,t):.5f-t)*stride*weight;
            float bone=tailored?-knee.localPosition.y:.413f;
            // Malk's hips sit low and back. Solve to exactly the same pavement
            // targets as the upright gait, even at a sudden stop.
            if(tailored)z-=thigh.localPosition.z;
            float drop=(tailored?thigh.localPosition.y-.079f:.762f)-.128f*arc;
            float tilt=-Mathf.Atan2(z,drop)*Mathf.Rad2Deg;
            float bend=Mathf.Acos(Mathf.Clamp01(Mathf.Sqrt(z*z+drop*drop)/(2*bone)))*Mathf.Rad2Deg;
            thigh.localRotation=Quaternion.Euler(tilt-bend,0,0);
            knee.localRotation=Quaternion.Euler(2*bend,0,0);
            boot.localRotation=Quaternion.Euler(-tilt-bend+arc*12,0,0);
        }

        float Chance(float low,float high)=>low+(high-low)*(float)nerves.NextDouble();
        void Face(float dt)
        {
            if(!maw)return;
            jaw=Mathf.Lerp(jaw,talk,1-Mathf.Exp(-26*dt));
            maw.localScale=new Vector3(1-.22f*jaw,.35f+3.9f*jaw,1);
            lip.localPosition=new Vector3(0,-.004f-.026f*jaw,0);
            blink-=dt;
            if(blink<-.13f)blink=nerves.Next(5)==0?.12f:Chance(1.6f,4.6f);
            float shut=blink<0?Mathf.Sin(Mathf.Clamp01(-blink/.13f)*Mathf.PI):0;
            float lid=Mathf.Max(shut,.16f-.1f*speech);
            lidL.localScale=lidR.localScale=new Vector3(1,lid,1);
            dart-=dt;
            if(dart<0){dart=Chance(.7f,2.4f);glance=new Vector2(Chance(-1,1),Chance(-1,1))*(attention>.5f||onAir?.0035f:.012f);}
            var eye=Vector3.Lerp(pupilL.localPosition,new Vector3(glance.x,glance.y*.5f,0),1-Mathf.Exp(-30*dt));
            pupilL.localPosition=pupilR.localPosition=eye;
            // Brows ride the loud syllables and lift for a new arrival.
            float raise=calm?0:.011f*jaw+.012f*Mathf.Sin(greeting*Mathf.PI);
            float knit=brow+(calm?0:5*speech*Mathf.Sin(clock*1.9f));
            browL.localPosition=browR.localPosition=new Vector3(0,raise,0);
            browL.localRotation=Quaternion.Euler(0,0,-knit);browR.localRotation=Quaternion.Euler(0,0,knit);
        }

        void Update()
        {
            float dt=Time.deltaTime;
            if(dt==0)return;
            clock+=dt;
            speech=Mathf.MoveTowards(speech,talk>.02f?1:0,dt*(talk>.02f?6:1.4f));
            float cycle=0,weight=0,bank=0;
            float stride=cast?cast.Stride:crowd?crowd.Stride:.535f;
            Stance=-1;Turning=false;
            if(distance>0)
            {
                float pace=(1.08f+posture*.014f)*haste;
                float seconds=distance/pace;
                float half=seconds+.85f,a=route%(half*2),step=dt;
                bool back=a>=half;
                if(back)a-=half;
                // Give way to whoever is just ahead. Stop only where both soles are down, so
                // nobody freezes on one leg and no planted foot has to slide.
                Vector3 ahead=visitor&&!onAir?transform.InverseTransformPoint(visitor.position):Vector3.back;
                float pitch=stride*transform.lossyScale.z,gone=a*pace,rest=Mathf.Ceil(gone/pitch-.002f)*pitch;
                bool blocked=a<seconds&&rest<distance&&ahead.z>-.15f&&ahead.z<(crowd?crowd.GiveWayDistance:1.75f)&&Mathf.Abs(ahead.x)<.62f;
                // Somebody who steps in closer than the next full stride, or into the last short one
                // before the turn, gets an abrupt halt. The feet come together on the spot.
                float scale=transform.lossyScale.z,room=Mathf.Min(rest,distance)-gone;
                bool sudden=a<seconds&&room>.01f&&ahead.z>-.15f&&Mathf.Abs(ahead.x)<.62f&&ahead.z*scale<room+.5f;
                hold=Mathf.MoveTowards(hold,sudden?1:0,dt*5);
                Waiting=false;
                if(sudden||hold>0){step=0;ease=0;Waiting=hold>=1;}
                else if(blocked)
                {
                    float left=Mathf.Max(0,rest-gone);
                    step=Mathf.Min(left/pace,dt*Mathf.Clamp(left/.25f,.3f,1)*Mathf.Max(ease,.3f));
                    Waiting=left<.004f;
                    if(Waiting)ease=0;
                }
                else {ease=Mathf.MoveTowards(ease,1,dt*2.4f);step=dt*Mathf.Max(ease,.12f);}
                // Coming out of a turn they have not looked yet. Nobody sets off into somebody already there.
                if(step>0&&visitor&&!onAir)
                {
                    float Off(float r)
                    {
                        r%=half*2;bool home=r>=half;float far=Mathf.Min(seconds,home?r-half:r)*pace;
                        return Vector3.ProjectOnPlane(start+facing*Vector3.forward*(home?distance-far:far)-visitor.position,Vector3.up).magnitude;
                    }
                    float next=Off(route+step);
                    if(next<Closest+.03f&&next<Off(route)-.0001f){step=0;ease=0;}
                }
                route+=step;a+=step;
                if(a>=half){a-=half;back=!back;}
                float along=Mathf.Min(seconds,a)*pace;
                float turn=Mathf.SmoothStep(0,1,(a-seconds)/.85f);
                bank=Mathf.Sin(turn*Mathf.PI);
                transform.SetPositionAndRotation(start+facing*Vector3.forward*(back?distance-along:along),
                    facing*Quaternion.Euler(0,(back?180:0)+180*turn,0));
                cycle=along/(2*stride*transform.lossyScale.z);
                weight=Mathf.Clamp01(Mathf.Min(a,seconds-a)*7);
                Turning=weight<1;
                weight*=1-hold;
                Stance=Mathf.Repeat(cycle,1)<.5f?0:1;
            }
            // Vale stands to attention. Ease back into the standard stride height
            // when walking so the solver always has room to reach the planted foot.
            if(performer&&performer.supervisor){
                float height=Mathf.Lerp(.897f,.841f,weight);
                left.localPosition=new Vector3(left.localPosition.x,height,0);
                right.localPosition=new Vector3(right.localPosition.x,height,0);
            }
            if(cast)cast.Plant(cycle,weight,this);
            else if(crowd)crowd.Plant(cycle,weight,this);
            else {
                Plant(left,shinL,footL,cycle,stride,weight,performer);
                Plant(right,shinR,footR,cycle+.5f,stride,weight,performer);
                ShapeHem(weight);
            }
            float swing=Mathf.Cos(cycle*2*Mathf.PI)*weight;
            Vector3 local=visitor?transform.InverseTransformPoint(visitor.position):Vector3.back;
            bool near=onAir||local.z>.1f && local.sqrMagnitude<25 && Mathf.Abs(local.x)<local.z*1.8f;
            if(near && attention<.04f)greeting=1;
            attention=Mathf.MoveTowards(attention,near?1:0,dt*3);
            greeting=Mathf.Max(0,greeting-dt*1.05f);
            float gesture=calm?0:Mathf.Sin(greeting*Mathf.PI)*attention;
            float face=near?Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-42,42):0;
            if(life&&life.Step(dt,local))return;
            if(performer){
                performer.Act(this,dt,clock,face,near,weight,swing,bank);
                return;
            }
            if(cast){cast.Act(this,dt,clock,face,near,weight,swing,bank);return;}
            if(crowd){crowd.RankStep(dt,local,visitor&&!onAir);crowd.Act(this,clock,face,weight,swing,bank);return;}
            gaze=Mathf.LerpAngle(gaze,face,1-Mathf.Exp(-6*dt));
            float breathe=calm?0:Mathf.Sin(clock*2.1f);
            // Two unrelated rhythms keep a speaker's hands from looping with the sentence.
            float beat=calm?0:speech*(.5f+.5f*Mathf.Sin(clock*3.7f)),other=calm?0:speech*(.5f+.5f*Mathf.Sin(clock*2.3f+2));
            float nod=calm?0:speech*(4*Mathf.Sin(clock*4.6f)+5*jaw);
            coat.localPosition=Vector3.up*(.009f*breathe+.026f*(weight-swing*swing));
            coat.localRotation=Quaternion.Euler(posture+3*weight,4*swing+3*(beat-other),1.7f*swing+bank*3);
            head.localRotation=Quaternion.Euler(gesture*11+2*breathe-posture+nod,gaze+(1-attention)*(calm?0:12)*Mathf.Sin(clock*.83f),-2*swing+(calm?0:speech*4*Mathf.Sin(clock*1.7f)));
            armL.localRotation=Quaternion.Euler(swing*18+4-other*16,0,-7-other*5);
            armR.localRotation=Quaternion.Euler(-swing*18+4-gesture*20-beat*24,0,7+beat*4);
            handL.localRotation=Quaternion.Euler(-13+swing*5-other*42,0,0);
            handR.localRotation=Quaternion.Euler(-14-swing*5-gesture*46-beat*58,0,0);
            Face(dt);
        }
    }
}
