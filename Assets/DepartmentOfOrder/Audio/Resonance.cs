using UnityEngine;

namespace Veyr
{
    public sealed partial class Foley
    {
        AudioSource score, glass, station;
        AudioClip rustle, clack, ring, door;
        public float music=.45f;
        public int chapter=1;
        public bool interior;
        float signal;

        // The Fourteenth Bell. An original two-layer miniature rendered once into memory.
        // Overlapping low strings and damped porcelain resonate against the length of a minute.
        AudioClip Score(bool upper)
        {
            int[] notes=upper?new[]{60,66,58,63,55,62,61,53,59,55,63,54}:new[]{36,31,39,34,40,33};
            int[] beats=upper?new[]{1,5,10,12,17,23,25,31,33,39,42,46}:new[]{0,8,16,24,32,40};
            var data=new float[36*Rate];
            for(int k=0;k<beats.Length;k++)
            {
                int start=(int)(beats[k]*.75f*Rate);
                float hz=440*Mathf.Pow(2,(notes[k]-69)/12f);
                float length=upper?4.5f:9f;
                for(int j=0;j<(int)(length*Rate);j++)
                {
                    float t=(float)j/Rate;
                    float env=upper?(1-Mathf.Exp(-40*t))*Mathf.Exp(-1.28f*t)*Mathf.Clamp01(length-t):
                        Mathf.SmoothStep(0,1,t*.52f)*Mathf.SmoothStep(0,1,(length-t)*.33f);
                    float partial=upper ? .34f*Tone(hz*2.013f,t)+.12f*Tone(hz*3.27f,t):
                        .6f*Tone(hz*1.009f,t)+.28f*Tone(hz*2.003f,t);
                    data[(j+start)%data.Length]+=.083f*(Tone(hz,t)+partial)*env;
                }
            }
            var result=AudioClip.Create(upper?"Porcelain":"Wire",data.Length,1,Rate,false);
            result.SetData(data,0);
            return result;
        }

        void Prepare()
        {
            score=Loop(Score(false));glass=Loop(Score(true));
            var tone=Sound("Tram winding",2.6f,(t,n)=>.15f*(Tone(240,t)+.46f*Tone(486,t)+.64f*n)*Mathf.Sin(t*1.207f));
            station=new GameObject("Rail resonance").AddComponent<AudioSource>();
            station.playOnAwake=false;station.spatialBlend=1;station.maxDistance=28;station.minDistance=4;
            station.clip=tone;station.transform.position=new Vector3(3,1,-7);
            rustle=Sound("Onion paper",.34f,(t,n)=>n*.24f*(1-Mathf.Exp(-120*t))*Mathf.Exp(-9*t)*
                (.9f+.55f*Tone(12,t)+.29f*Tone(33,t)));
            ring=Sound("Switchboard",.79f,(t,n)=>.093f*(Tone(538,t)+Tone(831,t))*Mathf.Exp(-7*(t%.38f))*Mathf.Clamp01((.79f-t)*20));
            clack=Sound("Carriage",.38f,(t,n)=>n*.31f*Mathf.Exp(-83*(t%.078f))*Mathf.Exp(-5*t));
            door=Sound("Gate",.63f,(t,n)=>(.088f*n+.037f*Tone(141,t))*Mathf.Sin(t*4.98f)
                +(t>.49f?.31f*Tone(82,t)*Mathf.Exp(-29*(t-.49f)):0));
        }

        public void Paper()=>keys.PlayOneShot(rustle,effects);
        public void Call()=>keys.PlayOneShot(ring,effects);
        public void Type()=>keys.PlayOneShot(clack,effects);
        public void Gate()=>keys.PlayOneShot(door,effects);
        void Mix()
        {
            float dt=Time.unscaledDeltaTime;
            float gain=music*(paused?.16f:1);
            score.volume=Mathf.MoveTowards(score.volume,gain*(lift?.48f:.77f),dt);
            glass.volume=Mathf.MoveTowards(glass.volume,gain*Mathf.Clamp01(.27f+heat*.008f+chapter*.02f),dt);
            station.volume=street&&!paused?ambience*.5f:0;
            if(street&&!paused && (signal-=dt)<=0)
            {
                station.pitch=.86f+.02f*chapter;
                station.Play();signal=19+chapter%4;
            }
        }
    }
}
