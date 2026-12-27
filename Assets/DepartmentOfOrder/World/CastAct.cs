using UnityEngine;
using static UnityEngine.Mathf;

namespace Veyr
{
    // Seven individual performance scores. The feet
    // always belong to Citizen's planted gait; everything here is above the hips.
    public sealed class CastAct : MonoBehaviour
    {
        public int style;
        public MeshFilter features;
        public Transform tails,finger;
        public Expression expression;
        public float Stride=>CastDesign.Of(style).Stride;
        public CastDesign.Profile Design=>CastDesign.Of(style);

        readonly CastFace face=new();
        Mesh live;
        Expression painted;
        int gesture,beat;
        float due,blink=3,blinkClock,clockTalk,syllable,breath,eyes,headAim,turnAim,hands;
        float entered=10,beatTime=10,cool,now;
        bool wasNear;

        void Start()
        {
            var c=GetComponent<Citizen>();
            if(c.onAir||style>=12)return;
            var light=new GameObject("Paper bounce").AddComponent<Light>();
            light.transform.SetParent(transform,false);
            light.transform.localPosition=new Vector3(.39f,Design.HeadY*.001f+.14f,.82f);
            light.type=LightType.Point;light.range=1.42f;
            light.color=new Color(.65f,.85f,1);
            light.intensity=style==8||style==10?.4f:.33f;
        }
        void OnDestroy(){if(live)Destroy(live);}

        // Preview/presentation hook; ordinary gameplay still uses automatic cues.
        public void SetMood(Expression mood,string key)
        {
            expression=mood;
            gesture=key switch {"idle"=>1,"greet"=>2,"talkA"=>3,"talkB"=>4,"react"=>5,_=>0};
            beatTime=0;due=0;
        }
        // Wordless street beats use the existing face; do not overwrite caption moods.
        internal void LifeFace(Expression mood,float blink){Paint(mood,0,0,blink,0,0,0);}
        internal void LifeGreeting(){wasNear=false;entered=10;due=0;}
        public void Rest(Citizen c)
        {
            c.maw.localScale=new Vector3(1,.35f,1);
            Plant(0,0,c);Pose(c,0,0,0,0,0,0,0,0,0);
        }
        public void Show(Citizen c,Expression mood,float speak=0)
        {
            expression=mood;eyes=headAim=turnAim=breath=0;
            Plant(0,0,c);Pose(c,0,0,0,0,0,0,0,0,0);
            c.maw.localScale=new Vector3(1,.35f+3.9f*Clamp01(speak),1);
            Paint(mood,speak,0,0,0,0,0);
        }
        public void EndingFace(Expression mood,float talk,float x,float y,bool wornSmile=false) => Paint(mood,talk,.5f,0,x*15,y*12,0,wornSmile);

        void Paint(Expression mood,float speak,float vowel,float close,float gaze,float up,float accent,bool wornSmile=false)
        {
            if(!features)return;
            if(!live){live=new Mesh{name="Living print"};live.MarkDynamic();features.sharedMesh=live;}
            face.Draw(live,style,mood,speak,vowel,close,gaze,up,accent,wornSmile);painted=mood;
        }
        static float Ease(float t,float delay,float rise,float hold,float fall)
        {
            t-=delay;
            return t<rise?SmoothStep(0,1,t/rise):1-SmoothStep(0,1,(t-rise-hold)/fall);
        }
        static float Hold(float t,float rise)=>SmoothStep(0,1,t/rise);

        public void Act(Citizen c,float dt,float clock,float gaze,bool near,float weight,float swing,float bank)
        {
            now=clock;
            if(near&&!wasNear)entered=0;
            entered=Min(10,entered+dt);wasNear=near;
            bool quiet=c.calm;
            float talk=Clamp01(c.talk);
            syllable=Lerp(syllable,talk,1-Exp(-26*dt));
            c.maw.localScale=new Vector3(1-.17f*syllable,.35f+3.9f*syllable,1);
            if(talk>.04f){
                if(cool<=0||clockTalk>1.55f){clockTalk=0;if(gesture==0)beatTime=0;beat++;}
                cool=.43f;
            }
            cool-=dt;clockTalk+=dt;beatTime+=dt;
            float speed=style switch{5=>1.27f,7=>1.36f,8=>.76f,9=>.68f,10=>.82f,11=>.59f,_=>1};
            float sal=near?Ease(entered*speed,.04f,.21f,.21f,.46f):0;
            float beatShape=beat==0?0:Ease(beatTime*speed,.10f,.22f,.39f,.36f);
            float idle=weight>.02f?0:Ease(Repeat(clock+style*.43f,style==11?8.3f:style==9?7.4f:4.7f),1.2f,.32f,.24f,.52f);
            bool first=(beat&1)==1;
            float a=first?beatShape:0,b=first?0:beatShape,react=0;
            if(gesture!=0){
                float rise=style==9?.63f:style==10?.48f:style==11?.40f:.24f;
                float u=quiet?1:Hold(beatTime*speed,rise);
                sal=gesture==2?u:0;idle=gesture==1?u:0;
                a=gesture==3?u:0;b=gesture==4?u:0;react=gesture==5?u:0;
            }else if(quiet){sal=near&&talk<=.02f?1:0;idle=0;a=talk>.02f&&first?1:0;b=talk>.02f&&!first?1:0;}
            if(style>=13){sal=idle=a=b=react=0;}
            if(gesture==0&&expression==Expression.Alarmed&&style<13)react=Max(react,quiet?1:Hold(beatTime,.16f));
            float accent=Max(Max(a,b),Max(react,sal));
            eyes=Lerp(eyes,gaze,1-Exp(-28*dt));
            headAim=LerpAngle(headAim,eyes,1-Exp(-speed*8*dt));
            turnAim=LerpAngle(turnAim,headAim,1-Exp(-speed*4.2f*dt));
            hands=Lerp(hands,accent,1-Exp(-speed*8*dt));
            breath=quiet?0:Sin(clock*(style==7?2.6f:style==11?1.1f:style>=15?.8f:1.9f));
            float follow=quiet?0:Ease(beatTime*speed,0,style==6?.18f:.07f,style==6?.10f:.02f,style==9?.46f:.22f)*accent;
            Pose(c,weight,swing,bank,sal,idle,a,b,react,follow);

            blinkClock+=dt;
            if(blinkClock>blink+.18f){blinkClock=0;blink=style==7?1.9f:style==10?4.7f:3.2f;}
            float close=quiet?0:Ease(blinkClock,blink,.05f,.035f,.085f);
            // Esch listens with his eyes closed; this is not a different face model.
            if(style==9)close=Max(close,b*.98f);
            Expression state=expression;
            if(style==13||style==14){if(state==Expression.Neutral)state=Expression.Exhausted;}
            if(gesture==0&&state==Expression.Neutral&&near&&entered<.37f&&style<13){
                if(style==5||style==10)state=Expression.Suspicious;
                else if(style==7||style==11)state=Expression.Alarmed;
            }
            due-=dt;
            if(due>0&&painted==state)return;
            due=1f/(near||syllable>.02f?30:10);
            Paint(state,syllable,.5f+.5f*Sin(clock*speed*17),close,quiet?0:Clamp((eyes-headAim)*1.05f,-15,15),0,hands);
        }

        // Separate stance design from the exact gait. During a full walking stride,
        // both feet travel the same authored pitch as Citizen's route clock. Lower
        // the hip only as far as necessary to keep the entire reach arc feasible.
        public void Plant(float cycle,float weight,Citizen c)
        {
            var p=Design;
            float bone=p.Bone*.001f,hipZ=p.HipZ*.001f,maxReach=2*bone-.001f;
            float l=p.Style switch{5=>.06f,6=>.012f,7=>.13f,8=>-.055f,9=>.045f,10=>.015f,11=>0,_=>0};
            float r=p.Style switch{5=>-.06f,6=>-.012f,7=>-.15f,8=>.075f,9=>-.045f,10=>-.015f,11=>0,_=>0};
            float reachStanding=Max(Abs(l-hipZ),Abs(r-hipZ));
            float reachWalk=p.Stride*.5f+Abs(hipZ);
            float available(float z)=>Sqrt(Max(.01f,maxReach*maxReach-z*z));
            float drop=Min(p.Hip*.001f-.079f,Lerp(available(reachStanding),available(reachWalk),weight));
            StandLeg(c.left,c.shinL,c.footL,cycle,p.Stride,weight,drop,bone,hipZ,l,0);
            StandLeg(c.right,c.shinR,c.footR,cycle+.5f,p.Stride,weight,drop,bone,hipZ,r,style==7?14:0);
            c.ShapeHem(weight);
        }
        static void StandLeg(Transform thigh,Transform knee,Transform boot,float cycle,float stride,float weight,float drop,
            float bone,float hipZ,float rest,float heel)
        {
            float u=Repeat(cycle,1),t=u>=.5f?(u-.5f)*2:u*2;
            float lift=u>=.5f?Sin(t*PI)*weight:0;
            float z=(u>=.5f?SmoothStep(-.5f,.5f,t):.5f-t)*stride*weight+rest*(1-weight)-hipZ;
            // The toe, not heel, remains on the pavement when Quen is about to leave.
            float raised=heel*(1-weight),ankleLift=.185f*Sin(raised*Deg2Rad);
            thigh.localPosition=new Vector3(thigh.localPosition.x,.079f+drop,hipZ);
            float y=drop-.128f*lift-ankleLift;
            float tilt=-Atan2(z,y)*Rad2Deg;
            float bend=Acos(Clamp01(Sqrt(z*z+y*y)/(2*bone)))*Rad2Deg;
            thigh.localRotation=Quaternion.Euler(tilt-bend,0,0);
            knee.localRotation=Quaternion.Euler(2*bend,0,0);
            boot.localRotation=Quaternion.Euler(-tilt-bend+lift*12+raised,0,0);
        }
        // The table is a score, not a shared animation with changed amplitudes.
        // Each row has a distinct idle, greeting, two talking gestures and a
        // big reaction. Hands and props never move the planted lower body.
        void Pose(Citizen c,float walk,float swing,float bank,float sal,float idle,float a,float b,float react,float overshoot)
        {
            float tip=expression switch{Expression.Smug=>-7,Expression.Delighted=>-6,
                Expression.Alarmed=>-8,Expression.Sulking=>8,Expression.Suspicious=>4,Expression.Exhausted=>12,_=>0};
            float lean=expression switch{Expression.Suspicious=>-9,Expression.Exhausted=>7,Expression.Sulking=>-5,_=>0};
            float pitch=0,roll=0,yaw=turnAim*.12f,hx=tip,hy=headAim-yaw,hz=lean;
            float l=-7,r=-7,lr=-12,rr=12,ly=0,ry=0,el=-19,er=-19,ez=0,fz=0;
            // Blend only one full-body statement at a time. An automatic greeting can
            // overlap the voice envelope, but it may not add two 90-degree arm swings.
            float amount=Max(1,sal+a+b+react);
            sal/=amount;a/=amount;b/=amount;react/=amount;
            idle*=1-Max(Max(sal,a),Max(b,react));
            switch(style)
            {
                case 5: // Ilk: measuring stick upright; jab a proof, cut it, or recoil.
                    pitch=19+walk*4+5*sal+3*a-8*b-20*react;roll=-7+swing*5+6*b+10*react;
                    yaw+=-15*sal+19*b;hx-=9+11*a+9*sal+9*react;hy-=yaw*.52f;hz+=9+7*sal;
                    l=swing*11-54-31*sal+24*a-15*b+31*react;ly=-11+30*b;lr=-15-18*sal-36*b+4*react;
                    el=-82+53*sal-12*a+36*b+27*react;ez=4+30*sal-69*b-11*react;
                    r=-swing*25-5-20*sal-102*a-70*b-112*react;ry=20-21*a+21*react;
                    rr=11+20*a+43*b+34*react;er=-24-37*sal+9*a+9*b-17*react;fz=-12;
                    break;
                case 6: // Voss: the biggest gestures in Veyr: raise, proclaim, bang, explode.
                    pitch=-7+12*sal+14*a+20*b-12*react+overshoot*7;
                    roll=swing*1.5f-13*sal+11*a-7*b+8*react+overshoot*9;
                    yaw+=-20*sal+18*a-30*b+8*react-overshoot*12;
                    hx-=4+14*sal+12*a+23*b+8*react;hy-=yaw*.62f;hz+=8*b-5*react;
                    l=swing*11+1-88*sal-64*a-137*b-39*react;
                    lr=-12-38*sal-59*a-19*b-64*react;ly=14*a+12*b;
                    el=-35-8*sal+18*a+17*b+12*react;ez=-14-17*a;
                    r=-swing*8-46-101*sal-23*a+71*b+12*react;
                    rr=23+6*sal+7*a+17*b+57*react;ry=-15-20*a+29*b;
                    er=-48+26*sal+29*a+41*b+19*react;fz=-24-64*sal-32*a-50*b+2*react;
                    break;
                case 7: // Quen is already leaving: snap salute, punch ahead, check watch, scatter.
                    pitch=11+walk*6+14*a-5*sal+12*react;roll=bank*5+swing*7-12*b+10*react;
                    yaw+=29*(1-walk)+10*walk+12*a-18*b-20*react;
                    hy-=29*(1-walk)+10*walk+12*a-18*b-20*react;hx+=19*idle+23*b-16*react;hz+=8*sal;
                    l=swing*34-11-9*sal-12*a-60*b-35*react;lr=-13-15*idle-24*b-63*react;
                    ly=14*b;el=-23-60*idle-37*b+5*react;ez=15*b;
                    r=-swing*30-17-102*sal-67*a-11*b-62*react;
                    rr=16+6*sal+9*a+24*b+61*react;ry=15*a-21*sal;er=-45-41*sal+31*a+14*b+17*react;fz=-20*a;
                    break;
                case 8: // Avra: one tiny greeting, the ring dragged away, an apology, and a flinch.
                    pitch=15+walk*4+idle*3+4*a+6*b+8*react;roll=15+swing*2+4*a+4*b-9*react;
                    hx+=9+idle*12+6*b-17*react;hy-=sal*7+8*b;hz-=24-4*sal+13*react;
                    l=swing*4+8-11*a+6*b-8*react;lr=-23-26*a-12*b;ly=11;el=-7-12*a;ez=12+6*a;
                    r=-swing*11-15-74*sal-29*a-58*b-104*react;
                    rr=11+22*sal+39*a-8*b+23*react;ry=-16+26*b;er=-22-23*sal+4*a-45*b-11*react;
                    break;
                case 9: // Esch's huge slow arms: stoop, span a girder, hear the fork, try to vanish.
                    pitch=17+walk*2+11*sal-8*a+4*b+14*react;
                    roll=swing*2-7*sal+8*b-9*react;yaw+=-10*sal+9*a-12*b;
                    hx-=14+3*idle+17*sal-7*a+6*b+9*react;hy-=yaw*.46f;hz+=5+10*b+9*sal;
                    l=swing*4-57+25*sal+31*a-6*b+25*react;
                    lr=17-38*sal-91*a+5*b+11*react;ly=29-21*a+3*b;
                    el=-108+54*sal+75*a-5*b-11*react;ez=-56+38*sal+48*a-8*b;
                    r=-swing*5-2-57*sal-32*a-10*b-54*react;
                    rr=9+17*sal+66*a+7*b-2*react;ry=11*sal-11*a+19*react;
                    er=-35-28*sal+22*a+12*b-57*react;fz=-9+23*a;
                    break;
                case 10: // Veil is nearly still; movement is a tiny, deliberate folded punctuation.
                    pitch=1+walk*2+3*sal-2*a+1*b+6*react;roll=-3+bank+3*b;
                    hx-=sal*3;hy+=2*idle-3*a-9*react;hz+=5+3*b-5*react;
                    l=swing*5-14-5*sal-17*a-2*b+9*react;
                    lr=-9-2*sal-7*a-14*b;ly=0;el=-25-5*sal-24*a+5*b-11*react;ez=8*idle+8*b;
                    r=-swing*5-23-16*sal-2*a-5*b+10*react;rr=9+3*sal+8*b+4*react;
                    ry=0;er=-31-16*sal-6*a+7*b-14*react;fz=-7*idle+8*sal;
                    break;
                case 11: // Sable's gigantic uniform salutes; biscuit, medals, and a ceremonial pout.
                    pitch=-1+walk*.5f-5*sal-6*a+6*b+5*react;roll=bank+idle-7*sal+6*b;
                    hx-=sal*11+react*4;hy+=11*idle;hz+=6*a-9*react;
                    l=swing*3-8-124*sal-12*a-82*b-33*react;
                    lr=-12-21*sal-8*a-9*b-56*react;ly=-11+18*b;
                    el=-26-14*sal-38*idle+14*a-56*b+10*react;
                    r=-swing*3-15-23*sal-118*a-28*b-31*react;
                    rr=17+12*sal+32*a-3*b+49*react;ry=17*a;er=-48+22*sal+29*a-32*b+17*react;fz=12;
                    break;
                case 12: // Painfully keen new official, jacket pressed, chin up; no villain sneer.
                    pitch=-3+3*walk+3*a;roll=-1+swing*2;hx-=3+4*a;hy-=yaw*.3f;
                    l=swing*21-6-34*a-12*sal;lr=-12-11*a;el=-23-31*a;
                    r=-swing*21-10-39*b-23*sal;rr=12+11*b;er=-30-42*b-34*sal;break;
                case 13: // Elder at the front of the cold queue, scarf gathered at chest.
                    pitch=15+walk*3;roll=-4+breath*1.4f;hx+=9;hy=-5;hz=9;
                    l=-28+swing*6;lr=-8;ly=9;el=-83;ez=20;
                    r=-22-swing*6;rr=8;ry=-7;er=-77;fz=-16;break;
                case 14: // Thin commuter folded over his own warm hands; patient, not defeated.
                    pitch=19+walk*2;roll=10-breath*1.2f;hx+=12;hy=8;hz=-12;
                    l=-38+swing*4;lr=-12;ly=8;el=-59;ez=10;
                    r=-31-swing*4;rr=12;ry=-8;er=-62;fz=-10;break;
                case 15: // Stocky worker straightens the lower seam without fuss. Stage owns props and placement.
                    pitch=5+walk*3;hx-=10;hy=-9;l=-70+breath*4;lr=-24;el=-43-breath*3;
                    r=-84-breath*4;rr=24;er=-31+breath*2;break;
                case 16: // Tall worker presses the upper edge, one slow glance to the other worker.
                    pitch=7+walk*2;roll=-3;hx-=12;hy=11+breath*2;l=-91-breath*3;lr=-20;el=-30;
                    r=-65+breath*3;rr=22;er=-48-breath*3;break;
            }
            if(c.onAir){
                // Deliberately let the telephone aperture crop wide theatrical limbs,
                // not heads. Keep the small head motions centred in their individual
                // lens framing and allow the acting hand or prop to enter the frame.
                float basePitch=style switch{5=>19,6=>-7,7=>11,8=>15,9=>17,10=>1,11=>-1,_=>0};
                float baseRoll=style switch{5=>-7,8=>15,10=>-3,_=>0};
                float baseYaw=style==7?29:0;
                float newPitch=basePitch+Clamp(pitch-basePitch,-8,8)*.6f;
                float newYaw=baseYaw+Clamp(yaw-baseYaw,-12,12)*.5f;
                hx+=pitch-newPitch;hy+=yaw-newYaw;
                pitch=newPitch;yaw=newYaw;roll=baseRoll+Clamp(roll-baseRoll,-9,9)*.55f;
                if(style==11){
                    // Hands rise into the centre of the telephone even when the
                    // oversized uniform occupies the entire image.
                    l=Lerp(l,-68,Max(sal,b));lr=Lerp(lr,18,Max(sal,b));el=Lerp(el,-66,Max(sal,b));
                    r=Lerp(r,-85,a);rr=Lerp(rr,-28,a);er=Lerp(er,-38,a);fz=Lerp(fz,-10,a);
                }
                if(style==10){
                    l=Lerp(l,-51,Max(a,b));lr=Lerp(lr,-9,Max(a,b));el=Lerp(el,-50,Max(a,b));
                    r=Lerp(r,-46,sal);er=Lerp(er,-41,sal);
                }
            }
            if(style==11&&walk>.01f){pitch=Lerp(pitch,Clamp(pitch,-2,2),walk);roll=Lerp(roll,Clamp(roll,-2,2),walk);}
            Quaternion tilt=Quaternion.Euler(pitch,yaw,roll+overshoot*(style==7?8:style==6?5:2));
            // Rotate over each silhouette's hip, not the ground, and let the
            // eyes settle first. Reduced motion has no spring or breathing.
            float bob=style==11?.002f:.012f;
            float compress=style==9&&!c.onAir?.045f*sal+.075f*react:0;
            c.coat.localPosition=Vector3.up*(.005f*breath+bob*(walk-swing*swing)-compress+c.left.localPosition.y-Design.Hip*.001f)+
                (Vector3.up-tilt*Vector3.up)*(Design.Hip*.001f);
            c.coat.localRotation=tilt;
            c.head.localRotation=Quaternion.Euler(hx+breath*.8f-overshoot*4,hy,hz);
            if(tails)tails.localRotation=Quaternion.Euler(-9-11*walk-6*swing,13*swing+10*(1-walk),4*bank);
            c.armL.localRotation=Quaternion.Euler(l,ly,lr);
            c.armR.localRotation=Quaternion.Euler(r,ry,rr);
            c.handL.localRotation=Quaternion.Euler(el,0,ez);
            c.handR.localRotation=Quaternion.Euler(er,0,fz);
            if(finger)finger.localRotation=Quaternion.Euler(68-52*a-36*b-26*sal+9*react,0,-11*b);
        }
    }
}
