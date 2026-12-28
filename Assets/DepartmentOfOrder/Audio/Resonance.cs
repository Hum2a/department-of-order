using UnityEngine;

namespace Veyr
{
    public sealed partial class Foley
    {
        AudioSource station;
        AudioClip rustle, clack, ring, door;
        public float music=.45f;
        public int chapter=1;
        public int ward;
        AudioSource market,foundry;
        float signal;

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

        void ReleaseResonance()
        {
            var loops=new[]{market,foundry};
            var clips=new AudioClip[]{market?market.clip:null,foundry?foundry.clip:null,station?station.clip:null,rustle,ring,clack,door};
            if(station)station.Stop();
            foreach(var a in loops)if(a)a.Stop();
            foreach(var a in loops)if(a)a.clip=null;
            if(station)station.clip=null;
            if(station)Destroy(station.gameObject);
            foreach(var c in clips)if(c)Destroy(c);
            market=foundry=station=null;
            rustle=ring=clack=door=null;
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
            Conduct(dt);
            station.volume=street&&!paused?ambience*.5f:0;
            if(street&&!paused && (signal-=dt)<=0)
            {
                station.pitch=.86f+.02f*chapter;
                station.Play();signal=19+chapter%4;
            }
        }
    }
}
