using UnityEngine;
using static UnityEngine.Mathf;

namespace Veyr
{
    // Counter staff have a second, expressive rig above the same planted ankles.
    // Every pose is absolute. Quiet mode keeps the statement and removes the follow-through.
    public sealed class CounterAct : MonoBehaviour
    {
        public bool supervisor;
        public MeshFilter features;
        public Expression expression;
        readonly ExpressionPlate drawing=new();
        Mesh liveMesh;
        float breath, blink, nextBlink=2.4f, syllable, phrase, cool, nextDraw;
        float aim, focus, greet=10, pulse, hands, headBeat;
        int count,authoredGesture; float cueAge;
        bool listening,atDesk;
        Expression drawn;
        public void SetMood(Expression mood,string key)
        {
            expression=mood;
            authoredGesture=key switch {"idle"=>1,"greet"=>2,"talkA"=>3,"talkB"=>4,"react"=>5,_=>0};
            cueAge=0;nextDraw=0;
        }
        internal void LifeFace(Expression mood,float blink){Paint(mood,0,0,blink,0,0,0);}
        internal void LifeGreeting(){listening=false;greet=10;nextDraw=0;}
        public void Rest(Citizen c)
        {
            c.ShapeHem(0);c.maw.localScale=new Vector3(1,.35f,1);
            Pose(c,0,0,0,0,0,0,0,0,0);
        }
        // Counter bounce from the little reader lamp. Keep the light out of the
        // street, the other clerks' files and the telephone set below the map.
        void Start()
        {
            if(gameObject.scene.name!=(supervisor?"RecordsOffice":"Ministry_Lobby")||
               GetComponent<Citizen>().onAir)return;
            atDesk=true;
            var fill=new GameObject("Reading lamp bounce").AddComponent<Light>();
            fill.transform.SetParent(transform,false);
            fill.transform.localPosition=new Vector3(.36f,supervisor?1.77f:1.59f,.81f);
            fill.type=LightType.Point;fill.range=1.34f;
            fill.color=new Color(.65f,.86f,1f);fill.intensity=supervisor?.64f:.41f;
        }
        void OnDestroy(){if(liveMesh)Destroy(liveMesh);}

        // Still frame uses the same surfaces, lids, poses and draw call as the live tube.
        public void Show(Citizen c,Expression mood,float speak=0)
        {
            expression=mood;
            c.ShapeHem(0);headBeat=focus=breath=0;
            Pose(c,0,0,0,0,0,0,0,0,0);
            Paint(mood,speak,.8f,0,0,0,0);
        }
        public void EndingFace(Expression mood,float talk,float x,float y) => Paint(mood,talk,.5f,0,x*13,y*11,0);

        void Paint(Expression mood,float mouth,float shape,float shut,float eye,float up,float accent)
        {
            if(!liveMesh){
                liveMesh=new Mesh{name="Wet ink"};liveMesh.MarkDynamic();
                features.sharedMesh=liveMesh;
            }
            drawing.Draw(liveMesh,supervisor,mood,mouth,shape,shut,eye,up,accent);
            drawn=mood;
        }

        static float Ease(float elapsed,float delay,float rise,float hold,float fall)
        {
            float t=elapsed-delay;
            if(t<rise)return SmoothStep(0,1,t/rise);
            return 1-SmoothStep(0,1,(t-rise-hold)/fall);
        }
        public void Act(Citizen c,float dt,float clock,float face,bool near,float weight,float swing,float bank)
        {
            bool quiet=c.calm;
            if(near&&!listening)greet=0;
            listening=near;
            greet=Min(10,greet+dt);
            float salute=near?Ease(greet,.08f,.15f,.22f,.49f):0;
            float recoil=near&&!quiet?Ease(greet,.03f,.075f,.025f,.18f):0;
            float talk=Clamp01(c.talk);
            syllable=Lerp(syllable,talk,1-Exp(-27*dt));
            c.maw.localScale=new Vector3(1-.18f*syllable,.35f+3.9f*syllable,1);
            if(talk>.04f){
                if(cool<=0||phrase>1.67f){phrase=0;count++;}
                cool=.38f;
            }
            cool-=dt;phrase+=dt;
            pulse=count==0?0:Ease(phrase,.09f,.2f,.43f,.39f);
            bool first=(count&1)!=0;
            float idle=quiet||weight>.01f?0:Ease(Repeat(clock,supervisor?6.4f:4.3f),1.52f,.29f,.17f,.57f);
            cueAge+=dt;
            if(authoredGesture!=0){
                float hold=quiet?1:SmoothStep(0,1,cueAge/.22f);
                salute=authoredGesture==2?hold:0;
                idle=authoredGesture==1?hold:0;
                pulse=authoredGesture==3||authoredGesture==4?hold:0;
                first=authoredGesture==3;
                recoil=authoredGesture==5?hold:0;
            }
            float accent=Max(salute,pulse);
            aim=Lerp(aim,face,1-Exp(-29*dt));
            focus=LerpAngle(focus,aim,1-Exp(-(supervisor?6:10)*dt));
            hands=Lerp(hands,pulse,1-Exp(-8*dt));
            headBeat=Lerp(headBeat,focus,1-Exp(-5*dt));
            breath=quiet?0:Sin(clock*(supervisor?1.7f:2.7f));
            float bounce=quiet?0:Ease(phrase,0,.06f,.02f,.18f)*pulse;
            Pose(c,weight,swing,bank,salute,recoil,idle,first?hands:0,first?0:hands,bounce);

            blink+=dt;
            if(blink>nextBlink+.16f){blink=0;nextBlink=supervisor?3.7f:2.1f;}
            float close=quiet?0:Ease(blink,nextBlink,.05f,.03f,.08f);
            Expression state=expression;
            if(authoredGesture==0&&state==Expression.Neutral){
                if(!supervisor&&near&&greet<.44f)state=Expression.Alarmed;
                else if(pulse>.65f&&first)state=supervisor?Expression.Smug:Expression.Suspicious;
            }
            nextDraw-=dt;
            if(nextDraw>0&&drawn==state)return;
            nextDraw=1f/(near||syllable>.02f?36:12);
            float eyes=quiet?0:Clamp((aim-focus)*.7f+idle*(supervisor?-9:13),-13,13);
            Paint(state,syllable,.5f+.5f*Sin(clock*18),close,eyes,-idle*4,accent);
        }
        void Pose(Citizen c,float weight,float swing,float bank,float salute,float recoil,float idle,
                  float first,float second,float bounce)
        {
            bool shock=expression==Expression.Alarmed;
            float tip=expression switch {
                Expression.Smug=>-6,Expression.Delighted=>-4,Expression.Sulking=>7,
                Expression.Suspicious=>5,Expression.Exhausted=>11,Expression.Alarmed=>-5,_=>0};
            float lean=expression==Expression.Suspicious?-7:expression==Expression.Exhausted?8:0;
            float bodyYaw=headBeat*(supervisor?.12f:.24f);
            float stride=swing*(supervisor?9:21);
            float walk=weight-swing*swing;
            // Keep the wrists above the worktop. A street copy of the same person
            // has room to swing from the elbow and can let both hands fall.
            bool desk=atDesk||c.onAir;
            float pitch,roll;
            if(supervisor){
                // Cut the greeting short. Check a cuff. Point to the signature, then
                // dismiss the whole page with the opposite hand. Both elbows lock on alarm.
                pitch=weight*1.6f+first*2-(shock?4:0);
                roll=bank*2+swing;
                c.head.localRotation=Quaternion.Euler(tip+salute*5-recoil*2+first*4-second*3-bounce*7,
                    focus-bodyYaw-idle*7,lean-3+second*6);
                if(desk){
                    c.armL.localRotation=Quaternion.Euler(-8-50*first,9,-12-first*8);
                    c.armR.localRotation=Quaternion.Euler(-4-39*second,-12,9+second*15);
                    c.handL.localRotation=Quaternion.Euler(-108+21*first-21*idle-(shock?20:0),14,20+idle*12);
                    c.handR.localRotation=Quaternion.Euler(-112+9*second-salute*14-(shock?24:0),-12,-17);
                }else{
                    c.armL.localRotation=Quaternion.Euler(stride-4-26*first,15,-8-first*7);
                    c.armR.localRotation=Quaternion.Euler(-stride+10-24*second,-14,10+second*22);
                    c.handL.localRotation=Quaternion.Euler(-29-36*first-idle*65-(shock?51:0),13,13+idle*17);
                    c.handR.localRotation=Quaternion.Euler(-35-55*second-salute*16-(shock?38:0),-8,-16);
                }
            }else{
                // A flinch, a furtive check of the copy, a proffered receipt and the
                // counter-signature. On alarm the two sleeves try to hide the clerk.
                float flinch=Max(shock?1:0,recoil);
                pitch=3*weight+idle*4+second*3-flinch*6;
                roll=bank*4+swing*3-3;
                c.head.localRotation=Quaternion.Euler(tip+5+idle*7-flinch*6+first*4+breath-bounce*13,
                    focus-bodyYaw+idle*10,lean+6+flinch*6-second*8);
                if(desk){
                    c.armL.localRotation=Quaternion.Euler(-1-27*second,8,-20-flinch*12);
                    c.armR.localRotation=Quaternion.Euler(-3-22*first,-5,21+flinch*15);
                    c.handL.localRotation=Quaternion.Euler(-134+12*second-4*salute,10,10);
                    c.handR.localRotation=Quaternion.Euler(-133+14*first-idle*3,-6,-10);
                }else{
                    c.armL.localRotation=Quaternion.Euler(stride-5-23*second,14,-15-flinch*15);
                    c.armR.localRotation=Quaternion.Euler(-stride-8-first*32,-9,18+flinch*17);
                    c.handL.localRotation=Quaternion.Euler(-48-38*second-39*salute-flinch*21,11,25+idle*6);
                    c.handR.localRotation=Quaternion.Euler(-69+first*29-idle*30-flinch*20,-15,-25);
                }
            }
            var tilt=Quaternion.Euler(pitch,bodyYaw,roll);
            c.coat.localPosition=Vector3.up*(.004f*breath+.027f*walk)+
                (Vector3.up-tilt*Vector3.up)*.89f;
            c.coat.localRotation=tilt;
        }
    }
}
