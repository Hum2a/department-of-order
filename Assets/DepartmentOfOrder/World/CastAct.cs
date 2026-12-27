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
        public Transform tails;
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
            if(c.onAir)return;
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
        void Paint(Expression mood,float speak,float vowel,float close,float gaze,float up,float accent)
        {
            if(!features)return;
            if(!live){live=new Mesh{name="Living print"};live.MarkDynamic();features.sharedMesh=live;}
            face.Draw(live,style,mood,speak,vowel,close,gaze,up,accent);painted=mood;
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
                if(cool<=0||clockTalk>1.55f){clockTalk=0;beatTime=0;beat++;}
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
                float u=quiet?1:Hold(beatTime*speed,.24f);
                sal=gesture==2?u:0;idle=gesture==1?u:0;
                a=gesture==3?u:0;b=gesture==4?u:0;react=gesture==5?u:0;
            }else if(quiet){sal=near?.55f:0;idle=0;a=talk>.02f&&first?.6f:0;b=talk>.02f&&!first?.6f:0;}
            if(expression==Expression.Alarmed)react=Max(react,quiet?1:Hold(beatTime,.16f));
            float accent=Max(Max(a,b),Max(react,sal));
            eyes=Lerp(eyes,gaze,1-Exp(-28*dt));
            headAim=LerpAngle(headAim,eyes,1-Exp(-speed*8*dt));
            turnAim=LerpAngle(turnAim,headAim,1-Exp(-speed*4.2f*dt));
            hands=Lerp(hands,accent,1-Exp(-speed*8*dt));
            breath=quiet?0:Sin(clock*(style==7?2.6f:style==11?1.1f:1.9f));
            float follow=quiet?0:Ease(beatTime*speed,0,.07f,.02f,.22f)*accent;
            Pose(c,weight,swing,bank,sal,idle,a,b,react,follow);

            blinkClock+=dt;
            if(blinkClock>blink+.18f){blinkClock=0;blink=style==7?1.9f:style==10?4.7f:3.2f;}
            float close=quiet?0:Ease(blinkClock,blink,.05f,.035f,.085f);
            Expression state=expression;
            if(gesture==0&&state==Expression.Neutral&&near&&entered<.37f){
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
            switch(style)
            {
                case 5: // Ilk: measure a proof sideways, cock her visor and chop the column.
                    pitch=19+walk*4+idle*3;roll=-7+swing*5+b*6;hx-=9-idle*10+11*b;hy+=13*idle-13*a;hz+=9+10*sal;
                    l=swing*11-54-13*idle-21*b;ly=-11;lr=-15-12*b;el=-82+22*b;ez=4-12*b;
                    r=-swing*25-5-42*sal-64*a-19*react;ry=20-33*a;rr=11+30*a;er=-24-37*sal+25*a;fz=-12;
                    hx-=react*17;hz-=react*12;break;
                case 6: // Voss: wipe a sleeve, call the whole room with the ladle, then count.
                    pitch=-7+react*9;roll=swing*1.5f-5*a+8*b;hx-=sal*8+4;hy+=idle*18;hz-=b*8;
                    l=swing*11+1-25*idle-48*b;lr=-12-17*react;ly=25*b;el=-35-70*idle-48*b;ez=-14;
                    r=-swing*8-64-22*a-14*sal-19*react;rr=29+12*a+9*react;ry=-15;er=-48+27*a-14*react;fz=-34;
                    hx-=a*3+react*20;break;
                case 7: // Quen: tap watch, snap salute, punch ticket, fling a late departure.
                    pitch=11+walk*6+react*10;roll=bank*5+swing*7;yaw+=29*(1-walk)+10*walk;hy-=29*(1-walk)+10*walk;hx+=32*idle-16*react;hy-=idle*20;hz+=8*sal;
                    l=swing*34-11-48*idle-35*b;lr=-13-24*idle;ly=34*idle;el=-23-74*idle-49*b;ez=25*idle;
                    r=-swing*30-17-57*sal-29*a-70*react;rr=16+32*react;ry=15*a;er=-45-43*sal+44*a;fz=-20*a;
                    break;
                case 8: // Avra: weight of the keys, a timid cuff, a small apology, then grief.
                    pitch=15+walk*4+idle*3+react*8;roll=15+swing*2-react*7;hx+=9+idle*12+b*13;hy-=sal*7;hz-=24+react*13;
                    l=swing*4+8-9*a;lr=-23;ly=11;el=-7-12*a;ez=12;
                    r=-swing*11-15-33*sal-20*b-43*react;rr=11+12*b;ry=-16;er=-22-36*sal-55*b-23*react;
                    break;
                case 9: // Esch: listen to the fork, show its note, set it down and open both hands.
                    pitch=17+walk*2;roll=swing*2-4*b;hx-=14-5*idle;hy-=idle*15;hz+=5+9*idle+9*sal;
                    l=swing*4-57-7*idle+20*a-6*sal;lr=17-9*react;ly=29-14*a;el=-108-7*idle+31*a;ez=-56;
                    r=-swing*5-2-23*b-40*react;rr=9+20*b+22*react;ry=18*b;er=-35+9*b-18*react;fz=-9;
                    hx-=react*11;break;
                case 10: // Veil folds an invisible crease; the still hand is the joke.
                    pitch=1+walk*2;roll=-3+bank;hx-=sal*3;hy+=2*idle;hz+=5+3*b;
                    l=swing*5-14-8*sal-15*a;lr=-9;ly=0;el=-25-13*a;ez=8*idle;
                    r=-swing*5-23-7*idle-16*b;rr=9+8*b;ry=0;er=-31-8*b;fz=-7*idle;
                    hx+=react*7;hy-=react*16;rr+=4*react;break;
                case 11: // Sable adjusts a decoration, awaits applause, displays a biscuit, pouts.
                    pitch=-1+walk*.5f-react*2;roll=bank+idle;hx-=sal*11+react*4;hy+=11*idle;hz+=6*a-9*react;
                    l=swing*3-8-37*sal-34*idle-48*b;lr=-12-12*sal;ly=-11;el=-26-54*idle-35*b;
                    r=-swing*3-15-23*a-17*react;rr=17+16*react;ry=17*a;er=-48-55*a+17*react;fz=12;
                    break;
            }
            Quaternion tilt=Quaternion.Euler(pitch,yaw,roll+overshoot*(style==7?8:style==6?5:2));
            // Rotate over each silhouette's hip, not the ground, and let the
            // eyes settle first. Reduced motion has no spring or breathing.
            float bob=style==11?.002f:.012f;
            c.coat.localPosition=Vector3.up*(.005f*breath+bob*(walk-swing*swing)+c.left.localPosition.y-Design.Hip*.001f)+
                (Vector3.up-tilt*Vector3.up)*(Design.Hip*.001f);
            c.coat.localRotation=tilt;
            c.head.localRotation=Quaternion.Euler(hx+breath*.8f-overshoot*4,hy,hz);
            if(tails)tails.localRotation=Quaternion.Euler(-9-11*walk-6*swing,13*swing+10*(1-walk),4*bank);
            c.armL.localRotation=Quaternion.Euler(l,ly,lr);
            c.armR.localRotation=Quaternion.Euler(r,ry,rr);
            c.handL.localRotation=Quaternion.Euler(el,0,ez);
            c.handR.localRotation=Quaternion.Euler(er,0,fz);
        }
    }
}
