using UnityEngine;
using System;

namespace Veyr
{
    public sealed partial class Foley : MonoBehaviour
    {
        AudioSource bed, motor, keys, shoes;
        AudioClip click, thump, step, bell;
        float rain, wind;
        public float effects=.7f, ambience=.55f;
        public bool street, lift, paused;
        public int heat;
        const int Rate=22050;

        // Short synthetic effects plus continuous rain and ventilation. No sampled recordings.
        AudioClip Sound(string name, float seconds, Func<float,float,float> sample)
        {
            var rng=new System.Random(179);
            int n=(int)(seconds*Rate);var data=new float[n];
            for(int i=0;i<n;i++)
            {
                float t=(float)i/Rate;
                float fade=Mathf.Min(1,Mathf.Min(i,n-i)/58f);
                data[i]=sample(t,(float)rng.NextDouble()*2-1)*fade;
            }
            var clip=AudioClip.Create(name,n,1,Rate,false);clip.SetData(data,0);return clip;
        }
        // A continuous bed. The recording runs on past its end and that tail is folded into
        // the opening, so a loop has no silent notch. Hiss is uncorrelated and needs equal power.
        AudioClip Bed(string name,float seconds,bool hiss,Func<float,float,float> sample)
        {
            var rng=new System.Random(179);
            int n=(int)(seconds*Rate),fold=Rate/2;
            var data=new float[n+fold];
            for(int i=0;i<data.Length;i++)data[i]=sample((float)i/Rate,(float)rng.NextDouble()*2-1);
            for(int i=0;i<fold;i++)
            {
                float u=(float)i/fold;
                float rise=hiss?Mathf.Sin(u*Mathf.PI/2):u,fall=hiss?Mathf.Cos(u*Mathf.PI/2):1-u;
                data[i]=data[i]*rise+data[n+i]*fall;
            }
            Array.Resize(ref data,n);
            var clip=AudioClip.Create(name,n,1,Rate,false);clip.SetData(data,0);return clip;
        }
        static float Tone(float f,float t)=>Mathf.Sin(f*t*Mathf.PI*2);
        AudioSource Loop(AudioClip clip)
        {
            var a=gameObject.AddComponent<AudioSource>();a.clip=clip;a.loop=true;a.volume=0;a.Play();return a;
        }
        void Awake()
        {
            Prepare();Percussion();
            bed=Loop(Bed("Gutter",7,true,(t,n)=>{
                rain=rain*.73f+n*.27f;wind=wind*.989f+n*.011f;
                return (.12f*rain+.28f*wind+.024f*n)*(.82f+.15f*Tone(1f/7,t));
            }));
            motor=Loop(Bed("Duct",6,false,(t,n)=>.069f*Tone(56,t)+.026f*Tone(113,t)+.012f*n+.014f*Tone(169,t)*Tone(.5f,t)));
            keys=gameObject.AddComponent<AudioSource>();shoes=gameObject.AddComponent<AudioSource>();
            shoes.spatialBlend=.55f;
            click=Sound("Ratchet",.085f,(t,n)=>(n*.34f+Tone(1370,t)*.21f)*Mathf.Exp(-95*t));
            thump=Sound("Seal",.27f,(t,n)=>(n*.56f+Tone(105,t)*.58f)*Mathf.Exp(-28*t)+
                (t>.052f?.24f*n*Mathf.Exp(-49*(t-.052f)):0));
            bell=Sound("Lift",1.1f,(t,n)=>(Tone(718,t)+.35f*Tone(1452,t))*.23f*Mathf.Exp(-4*t));
            step=Sound("Sole",.21f,(t,n)=>(n*.18f+Tone(87,t)*.23f)*Mathf.Exp(-24*t));
        }
        public void Step(){shoes.pitch=UnityEngine.Random.Range(.88f,1.12f)*(street?.84f:lift?1.26f:1);shoes.PlayOneShot(step,effects*.52f);}
        public void Key(bool stamp=false)=>keys.PlayOneShot(stamp?thump:click,effects*.83f);
        public void Ding()=>keys.PlayOneShot(bell,effects);
        AudioSource toy,drums,desk;
        AudioClip flick,slap,sweep,pop,buzz,klaxon,slam,bleep,complaint;
        // 0 quiet, 1 the tube is open, 2 the last few seconds.
        public int rush;
        void Percussion()
        {
            toy=gameObject.AddComponent<AudioSource>();desk=gameObject.AddComponent<AudioSource>();
            flick=Sound("Index card",.06f,(t,n)=>(n*.2f+Tone(1180-3800*t,t)*.24f)*Mathf.Exp(-105*t));
            slap=Sound("Palm on desk",.2f,(t,n)=>(n*.5f*Mathf.Exp(-75*t)+Tone(96+150*Mathf.Exp(-40*t),t)*.5f*Mathf.Exp(-26*t))
                +(t>.045f?(n*.12f+Tone(1500,t)*.1f)*Mathf.Exp(-80*(t-.045f)):0));
            float air=0;
            sweep=Sound("Thrown page",.24f,(t,n)=>{air+=(n-air)*(.08f+2.2f*t);return air*.42f*Mathf.Pow(Mathf.Sin(Mathf.PI*t/.24f),2);});
            pop=Sound("Tube",.16f,(t,n)=>(Tone(210+900*t,t)*.42f+n*.2f)*Mathf.Exp(-26*t));
            buzz=Sound("Misfile",.3f,(t,n)=>(Mathf.Sign(Tone(97,t))*.16f+Mathf.Sign(Tone(103,t))*.13f)*Mathf.Exp(-7*t));
            klaxon=Sound("Jam",.92f,(t,n)=>(float)Math.Tanh(3*Tone(t%.46f<.23f?392:311,t))*.21f*Mathf.Clamp01((.92f-t)*9));
            slam=Sound("Great seal",.62f,(t,n)=>Tone(38+52*Mathf.Exp(-26*t),t)*.85f*Mathf.Exp(-7*t)+n*.5f*Mathf.Exp(-60*t)
                +(t>.09f?.2f*n*Mathf.Exp(-34*(t-.09f)):0));
            bleep=Sound("Delay key",.3f,(t,n)=>Tone(1000,t)*.26f);
            complaint=Sound("Complaint",.5f,(t,n)=>(Tone(853,t)+Tone(1031,t))*.12f*(.55f+.45f*Mathf.Sign(Tone(23,t)))*(t<.2f||t>.27f?1:0));
            // Two bars at 150. Typewriter hats, a mailbag kick and a duct for a bass.
            const float beat=.4f;
            float[] low={49,49,58.3f,49,65.4f,58.3f,49,43.7f};
            drums=Loop(Sound("Overtime",beat*8,(t,n)=>{
                float b=t%beat,h=t%(beat/2),off=(t+beat/2)%beat;int k=(int)(t/beat)%8;
                float kick=Tone(47+80*Mathf.Exp(-38*b),b)*.42f*Mathf.Exp(-13*b);
                float snare=k%2==1?n*.2f*Mathf.Exp(-24*b):0,hat=n*.075f*Mathf.Exp(-90*h);
                float bass=(float)Math.Tanh(2.2f*Tone(low[k],t))*.13f*Mathf.Exp(-6*off);
                float bell=k==7?Tone(1046,b)*.05f*Mathf.Exp(-9*b):0;
                return kick+snare+hat+bass+bell;
            }));
        }
        void Desk(AudioClip clip,float pitch,float level){desk.pitch=pitch;desk.PlayOneShot(clip,effects*level);}
        // Each line of a menu sounds a little higher than the one below it.
        public void Flick(int row)=>Desk(flick,1.16f-.035f*Mathf.Min(row,12),.7f);
        public void Slap()=>keys.PlayOneShot(slap,effects*.8f);
        public void Sweep(int way)=>toy.PlayOneShot(sweep,effects*(way<0?.4f:.6f));
        void Toy(AudioClip clip,float pitch,float level=1){toy.pitch=pitch;toy.PlayOneShot(clip,effects*level);}
        // A streak climbs a pentatonic scale and stops at the top rather than shrieking.
        public void Blip(int streak)
        {
            int[] scale={0,2,4,7,9};int n=Mathf.Min(streak-1,14);
            Toy(pop,Mathf.Pow(2,(scale[n%5]+12*(n/5))/12f)*.9f);
        }
        public void Pop()=>keys.PlayOneShot(pop,effects*.35f);
        public void Buzz()=>Toy(buzz,1);
        public void Klaxon()=>Toy(klaxon,1,.8f);
        public void Bleep(bool deserved)=>Toy(bleep,deserved?1:.72f,.62f);
        public void Ring()=>keys.PlayOneShot(complaint,effects*.55f);
        public void Slam()=>keys.PlayOneShot(slam,effects);
        void Update()
        {
            Mix();
            drums.volume=Mathf.MoveTowards(drums.volume,rush>0&&!paused?music*1.5f:0,Time.unscaledDeltaTime*1.8f);
            drums.pitch=Mathf.MoveTowards(drums.pitch,rush>1?1.13f:1,Time.unscaledDeltaTime*.3f);
            float v=ambience*(paused?.33f:1);
            bed.volume=Mathf.Lerp(bed.volume,v*(street?1:.12f),Time.unscaledDeltaTime*4);
            motor.volume=Mathf.Lerp(motor.volume,v*(lift?.92f:street?.23f:.52f),Time.unscaledDeltaTime*4);
            motor.pitch=Mathf.Lerp(motor.pitch,(lift?1.45f:1)+heat*.001f,Time.unscaledDeltaTime*3);
        }
    }
}
