using UnityEngine;

namespace Veyr
{
    public sealed class Citizen : MonoBehaviour
    {
        public Transform coat, head, left, right, armL, armR, shinL, shinR, footL, footR, handL, handR;
        public float distance, phase, posture;
        public bool calm;
        Vector3 start;
        Quaternion facing;
        Transform visitor;
        float clock, attention, greeting, gaze;

        void Awake()
        {
            start=transform.position; facing=transform.rotation; clock=phase;
            var lens=Camera.main??FindAnyObjectByType<Camera>();
            if(lens)visitor=lens.transform;
        }

        // During stance each ankle moves back by exactly the distance travelled.
        // For the return stroke use a low arc and solve the two equal bones in the sagittal plane.
        static void Plant(Transform thigh,Transform knee,Transform boot,float cycle,float stride,float weight)
        {
            float u=Mathf.Repeat(cycle,1f);
            bool swing=u>=.5f;
            float t=swing?(u-.5f)*2:u*2;
            float arc=swing?Mathf.Sin(t*Mathf.PI)*weight:0;
            float z=(swing?Mathf.SmoothStep(-.5f,.5f,t):.5f-t)*stride*weight;
            const float bone=.413f;
            float drop=.762f-.128f*arc;
            float tilt=-Mathf.Atan2(z,drop)*Mathf.Rad2Deg;
            float bend=Mathf.Acos(Mathf.Clamp01(Mathf.Sqrt(z*z+drop*drop)/(2*bone)))*Mathf.Rad2Deg;
            thigh.localRotation=Quaternion.Euler(tilt-bend,0,0);
            knee.localRotation=Quaternion.Euler(2*bend,0,0);
            boot.localRotation=Quaternion.Euler(-tilt-bend+arc*12,0,0);
        }

        void Update()
        {
            float dt=Time.deltaTime;
            if(dt==0)return;
            clock+=dt;
            float cycle=0,weight=0,bank=0;
            const float stride=.535f;
            if(distance>0)
            {
                float pace=(1.08f+posture*.014f);
                float seconds=distance/pace;
                float a=clock%((seconds+.85f)*2);
                bool back=a>=seconds+.85f;
                if(back)a-=seconds+.85f;
                float along=Mathf.Min(seconds,a)*pace;
                float turn=Mathf.SmoothStep(0,1,(a-seconds)/.85f);
                bank=Mathf.Sin(turn*Mathf.PI);
                transform.SetPositionAndRotation(start+facing*Vector3.forward*(back?distance-along:along),
                    facing*Quaternion.Euler(0,(back?180:0)+180*turn,0));
                cycle=along/(2*stride*transform.lossyScale.z);
                weight=Mathf.Clamp01(Mathf.Min(a,seconds-a)*7);
            }
            Plant(left,shinL,footL,cycle,stride,weight);
            Plant(right,shinR,footR,cycle+.5f,stride,weight);
            float swing=Mathf.Cos(cycle*2*Mathf.PI)*weight;
            Vector3 local=visitor?transform.InverseTransformPoint(visitor.position):Vector3.back;
            bool near=local.z>.1f && local.sqrMagnitude<25 && Mathf.Abs(local.x)<local.z*1.8f;
            if(near && attention<.04f)greeting=1;
            attention=Mathf.MoveTowards(attention,near?1:0,dt*3);
            greeting=Mathf.Max(0,greeting-dt*1.05f);
            float gesture=calm?0:Mathf.Sin(greeting*Mathf.PI)*attention;
            float face=near?Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-42,42):0;
            gaze=Mathf.LerpAngle(gaze,face,1-Mathf.Exp(-6*dt));
            float breathe=calm?0:Mathf.Sin(clock*2.1f);
            coat.localPosition=Vector3.up*(.009f*breathe+.026f*(weight-swing*swing));
            coat.localRotation=Quaternion.Euler(posture+3*weight,4*swing,1.7f*swing+bank*3);
            head.localRotation=Quaternion.Euler(gesture*11+2*breathe-posture,gaze+(1-attention)*(calm?0:12)*Mathf.Sin(clock*.83f),-2*swing);
            armL.localRotation=Quaternion.Euler(swing*18+4,0,-7);
            armR.localRotation=Quaternion.Euler(-swing*18+4-gesture*20,0,7);
            handL.localRotation=Quaternion.Euler(-13+swing*5,0,0);
            handR.localRotation=Quaternion.Euler(-14-swing*5-gesture*46,0,0);
        }
    }
}
