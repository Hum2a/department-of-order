using UnityEngine;

namespace Veyr
{
    public sealed partial class Foley
    {
        AudioSource score, glass, station;
        AudioClip rustle, clack, ring, door;
        public float music=.45f;
        public int chapter=1;
        public int ward,ending;
        AudioSource market,foundry,tune;
        AudioClip[] wards;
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

        // Each ward answers the same slow bass in its own voice. The three parts are as long as the
        // score and start with it, so walking from one ward to the next changes the band, not the bar.
        AudioClip Ward(int which)
        {
            int[][] notes=
            {
                // Archive. A reed organ with a slow puncture.
                new[]{55,60, 50,59, 55,58, 53,58, 56,59, 52,57},
                // Lantern Ward. Plucked, a little too cheerful.
                new[]{72,79,76, 74,71,67, 75,79,70, 74,77,70, 76,71,68, 72,76,69},
                // Iron Ring. Whatever the foundry had to hand.
                new[]{48,43,48,55, 43,50,43,47, 51,46,51,55, 46,53,46,50, 52,47,52,56, 45,52,45,48}
            };
            float[][] beats={new[]{0f,4},new[]{1f,3,5.5f},new[]{0f,2,3,6}};
            float length=which==0?3.4f:which==1?1.5f:.9f;
            var part=notes[which];int bar=beats[which].Length;
            var data=new float[36*Rate];
            for(int k=0;k<part.Length;k++)
            {
                int start=(int)((k/bar*8+beats[which][k%bar])*.75f*Rate);
                float hz=440*Mathf.Pow(2,(part[k]-69)/12f);
                for(int j=0;j<(int)(length*Rate);j++)
                {
                    float t=(float)j/Rate,end=Mathf.Clamp01((length-t)*6),v;
                    if(which==0)v=(Tone(hz,t)+.4f*Tone(hz*2,t)+.22f*Tone(hz*3.005f,t))*Mathf.Clamp01(t*3)*Mathf.Clamp01((length-t)*1.4f)*(.86f+.14f*Tone(4.6f,t))*.055f;
                    else if(which==1)v=(Tone(hz,t)+.5f*Tone(hz*2,t)*Mathf.Exp(-3*t)+.3f*Tone(hz*3,t)*Mathf.Exp(-7*t))*(1-Mathf.Exp(-300*t))*Mathf.Exp(-3.6f*t)*end*.12f;
                    else v=(Tone(hz,t)+.7f*Tone(hz*2.76f,t)*Mathf.Exp(-5*t)+.4f*Tone(hz*5.4f,t)*Mathf.Exp(-11*t))*(1-Mathf.Exp(-500*t))*Mathf.Exp(-6*t)*end*.14f;
                    data[(j+start)%data.Length]+=v;
                }
            }
            var clip=AudioClip.Create(new[]{"Reed","Pluck","Anvil"}[which],data.Length,1,Rate,false);
            clip.SetData(data,0);return clip;
        }
        // The band changes over in silence, then picks up at the same bar as the score.
        void Follow(float dt,float gain)
        {
            var part=street?ward==5?wards[1]:ward==6?wards[2]:ward==1?wards[0]:null:null;
            if(tune.clip!=part&&tune.volume<=0)
            {
                tune.Stop();tune.clip=part;
                if(part){tune.Play();tune.timeSamples=score.timeSamples;}
            }
            tune.pitch=score.pitch;
            tune.volume=Mathf.MoveTowards(tune.volume,part&&tune.clip==part&&rush==0?gain*.8f:0,dt*.6f);
        }

        void Prepare()
        {
            market=Loop(Bed("Wind in the firepots",8,false,(t,n)=>{
                float swell=Mathf.Pow(.5f+.5f*Tone(.25f,t),5);
                return .038f*n*(.32f+swell)+.062f*Tone(314,t)*Mathf.Exp(-7*(t%4));
            }));
            foundry=Loop(Bed("Press seven",6,false,(t,n)=>{
                float phase=t%1.5f;
                return .058f*Tone(43,t)+(.25f*Tone(137,t)+.12f*n)*Mathf.Exp(-11*phase)
                    +.037f*n*Mathf.Pow(Mathf.Sin(phase*Mathf.PI/1.5f),8);
            }));
            score=Loop(Score(false));glass=Loop(Score(true));
            wards=new[]{Ward(0),Ward(1),Ward(2)};
            tune=gameObject.AddComponent<AudioSource>();tune.loop=true;tune.playOnAwake=false;tune.volume=0;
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
            float outside=street&&!paused?ambience:0;
            market.volume=Mathf.MoveTowards(market.volume,ward==5?outside:0,dt);
            foundry.volume=Mathf.MoveTowards(foundry.volume,ward==6?outside:0,dt);
            float gain=music*(paused?.16f:1);
            float speed=ending==1?1.12f:ending==3?.91f:ending==4?.77f:ending==2?1.03f:1;
            score.pitch=glass.pitch=Mathf.MoveTowards(score.pitch,speed,dt*.21f);
            score.volume=Mathf.MoveTowards(score.volume,gain*(rush>0?.2f:lift?.48f:.77f),dt);
            glass.volume=Mathf.MoveTowards(glass.volume,gain*Mathf.Clamp01(.27f+heat*.008f+chapter*.02f),dt);
            Follow(dt,gain);
            station.volume=street&&!paused?ambience*.5f:0;
            if(street&&!paused && (signal-=dt)<=0)
            {
                station.pitch=.86f+.02f*chapter;
                station.Play();signal=19+chapter%4;
            }
        }
    }
}
