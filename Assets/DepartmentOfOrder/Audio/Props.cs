using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // The props table for the Ascension ending. Everything is made when the scene opens and thrown out after it.
    public sealed partial class Foley
    {
        // Seconds into the scene, shot, sound, level, and whether it is air (Atmosphere) or a noise (Effects).
        // The pen is not here. It follows the signature, whenever that comes.
        public static readonly (float at,int shot,string sound,float level,bool air)[] Ascension=
        {
            ( 0.00f,1,"last rain", .50f,true),
            ( 1.23f,1,"wet step",  .55f,false),
            ( 2.46f,1,"wet stair", .36f,false),     // The Radio is talking.
            ( 3.70f,1,"wet step",  .36f,false),
            ( 4.93f,1,"wet stair", .36f,false),
            ( 6.16f,1,"wet step",  .45f,false),
            ( 7.39f,1,"wet stair", .60f,false),
            (10.80f,2,"scrape",    .50f,false),     // Badge on the brass tray.
            (12.85f,2,"gulp",      .45f,false),     // Oren, between the Director's two sentences.
            (21.16f,3,"stamp",     .83f,false),
            (25.00f,4,"drag",      .80f,false),
            (31.35f,4,"bell",     1.00f,false),
            (31.60f,4,"knock",     .40f,false),     // Doors, leg. Sable is still talking.
            (32.35f,4,"knock",     .95f,false),     // Doors, leg.
            (32.95f,4,"knock",     .60f,false),     // Doors. Leg.
            (33.30f,4,"give up",   .60f,false),
            (34.58f,5,"clipboard", .60f,false),
            (35.05f,5,"rattle",    .50f,false),
            (35.56f,5,"clipboard", .60f,false),
            (36.55f,5,"clipboard", .38f,false),     // Vale is talking.
            (37.53f,5,"clipboard", .36f,false),
            (38.51f,5,"clipboard", .34f,false),
            (39.49f,5,"clipboard", .32f,false),
            (40.00f,5,"glass",     .30f,false),     // The next badge.
            (40.24f,5,"glass",     .26f,false),
            (41.20f,5,"glass",     .40f,false),
            (44.70f,6,"badge",     .40f,false),     // The only thing to happen for three seconds.
            (49.00f,6,"cup",       .40f,false),
            (52.00f,7,"morning",   .60f,true),
            (54.10f,7,"paper",    1.00f,false),
            (54.60f,7,"shuffle",   .55f,false),
            (55.20f,7,"shuffle",   .45f,false),
            (56.60f,7,"shuffle",   .22f,false)
        };
        AudioSource hands,lobby;
        Dictionary<string,AudioClip> props;
        float wet=1,room;

        // Something struck: put in a tap, get out its ring.
        static Func<float,float> Body(float hz,float ring)
        {
            float w=hz*Mathf.PI*2/Rate,r=Mathf.Exp(-1/(ring*Rate)),a=2*r*Mathf.Cos(w),b=r*r,gain=Mathf.Sin(w),y1=0,y2=0;
            return x=>{float y=a*y1-b*y2+x*gain;y2=y1;y1=y;return y;};
        }
        static float Bump(float t,float from,float to)=>t<=from||t>=to?0:Mathf.Sin((t-from)/(to-from)*Mathf.PI);
        // One tap.
        static float Tap(float t,float at)=>t<at||t>=at+.00012f?0:.4f;
        // A small bird a long way off: three falling notes.
        static float Bird(float t,float at)
        {
            float s=t-at;if(s<=0||s>=.45f)return 0;
            s%=.15f;return Mathf.Sin((3650*s-4200*s*s)*Mathf.PI*2)*Bump(s,0,.1f);
        }

        public void Rig(string ending="Ascension")
        {
            Clear();
            scene=ending;
            props=new Dictionary<string,AudioClip>();
            foreach(var c in Table(scene))
                if(c.sound!="stamp"&&c.sound!="bell"&&c.sound!="paper"&&!props.ContainsKey(c.sound))props.Add(c.sound,More(c.sound));
            if(scene=="Ascension")props.Add("pen",Prop("pen"));
            hands=gameObject.AddComponent<AudioSource>();hands.playOnAwake=false;
            if(scene!="Ascension"){lobby=Loop(Ground());return;}
            float air=0;
            lobby=Loop(Bed("Lobby",6,false,(t,n)=>{
                air+=(n-air)*.06f;
                return .016f*Tone(50,t)+.018f*Tone(100,t)+(.011f+.003f*Tone(1f/3,t))*Tone(200,t)+.004f*Tone(300,t)+.05f*air;
            }));
        }
        AudioClip Prop(string name)
        {
            var luck=new System.Random(name.Length*31);
            float a=0,b=0,phase=0,hit=0;
            Func<float,float> low,mid,high;
            switch(name)
            {
                case "last rain":
                    low=Body(1350,.009f);mid=Body(2300,.007f);high=Body(3700,.005f);
                    return Sound(name,7.8f,(t,n)=>{
                        float rate=46*Mathf.Pow(Mathf.Clamp01(1-t/7.6f),2.1f),drop=luck.NextDouble()<rate/Rate?.15f+.23f*(float)luck.NextDouble():0;
                        int stone=drop>0?luck.Next(3):0;
                        return low(stone==0?drop:0)+mid(stone==1?drop:0)+high(stone==2?drop*.6f:0);
                    });
                case "wet step":case "wet stair":
                    float sole=name=="wet step"?84:97,late=name=="wet step"?.05f:.07f;
                    return Sound(name,.32f,(t,n)=>{
                        a+=(n-a)*.42f;b+=(a-b)*.09f;
                        return Tone(sole,t)*.30f*Mathf.Exp(-30*t)+(a-b)*(.42f*Mathf.Exp(-40*t)+.30f*Bump(t,late,.25f)*Mathf.Exp(-9*t));
                    });
                case "scrape":
                    mid=Body(2650,.006f);high=Body(4300,.008f);
                    return Sound(name,.42f,(t,n)=>{
                        float drag=n*Bump(t,0,.36f)*(.7f+.3f*Tone(31,t))*Mathf.Exp(-4*t);
                        return mid(drag*.045f)+high(drag*.034f+Tap(t,.34f)*.3f);
                    });
                case "gulp":
                    return Sound(name,.4f,(t,n)=>{
                        phase+=(t<.17f?235-690*t:105+620*(t-.17f))/Rate;a+=(n-a)*.1f;
                        return (Tone(1,phase)+.35f*Tone(2,phase))*(.30f*Bump(t,.01f,.17f)+.26f*Bump(t,.2f,.37f))+a*.35f*Bump(t,.15f,.22f);
                    });
                case "pen":
                    mid=Body(3100,.0012f);
                    return Sound(name,.8f,(t,n)=>{
                        // Four strokes and an underline that costs more than the name.
                        float stroke=Bump(t,0,.13f)+.8f*Bump(t,.14f,.23f)+.95f*Bump(t,.25f,.38f)+.7f*Bump(t,.39f,.47f)+1.15f*Bump(t,.52f,.79f);
                        a+=(n-a)*.5f;return mid(a*stroke)*.10f*(.75f+.25f*Tone(47,t));
                    });
                case "drag":
                    low=Body(83,.05f);mid=Body(171,.035f);high=Body(395,.014f);
                    return Sound(name,4.9f,(t,n)=>{
                        // It sticks and slips at the pace the desk is moving, and drops behind the Director's line.
                        float u=t/5,pace=4*u*(1-u),polite=1-.72f*Mathf.SmoothStep(0,1,(t-2.4f)/.6f);
                        phase+=(5+15*pace)/Rate*(.75f+.5f*hit);float slip=0;
                        if(phase>=1){phase-=1;hit=(float)luck.NextDouble();slip=.5f+.5f*hit;}
                        a+=(n-a)*.11f;float rub=a*pace;
                        return (low(slip*.24f+rub*.008f)+mid(slip*.17f+rub*.009f)+high(slip*.10f+rub*.02f)+rub*.12f)*Mathf.Pow(pace,.6f)*polite;
                    });
                case "knock":
                    low=Body(138,.035f);mid=Body(327,.022f);high=Body(910,.03f);
                    return Sound(name,.36f,(t,n)=>{
                        // Tin door on oak leg, then the rest of the door catching up.
                        float tap=Tap(t,.003f)+.45f*Tap(t,.052f)+.22f*Tap(t,.093f)+.1f*Tap(t,.127f);
                        return low(tap*.42f)+mid(tap*.34f)+high(tap*.09f);
                    });
                case "give up":
                    return Sound(name,.62f,(t,n)=>{
                        phase+=(t<.2f?148+190*t:Mathf.Max(62,186-300*(t-.2f)))/Rate;
                        return (float)Math.Tanh(1.6f*(Tone(1,phase)+.4f*Tone(3,phase)))*.19f*(.8f+.2f*Tone(19,t))*Mathf.Clamp01(t*14)*Mathf.Clamp01((.62f-t)*2.6f);
                    });
                case "clipboard":
                    mid=Body(1650,.006f);high=Body(2900,.004f);
                    return Sound(name,.2f,(t,n)=>Tone(112,t)*.26f*Mathf.Exp(-38*t)+n*.10f*Mathf.Exp(-90*t)+mid(Tap(t,.002f)*.25f)+high(Tap(t,.074f)*.2f+Tap(t,.088f)*.12f));
                case "rattle":
                    low=Body(470,.012f);mid=Body(1130,.016f);high=Body(2450,.01f);
                    return Sound(name,.62f,(t,n)=>{
                        phase+=(24-10*t)/Rate*(.7f+.6f*hit);float tap=0;
                        if(phase>=1){phase-=1;hit=(float)luck.NextDouble();tap=(.4f+.6f*hit)*Mathf.Exp(-3.5f*t);}
                        return low(tap*.30f)+mid(tap*.20f)+high(tap*.10f);
                    });
                case "glass":
                    low=Body(640,.01f);mid=Body(1870,.018f);high=Body(3240,.012f);
                    return Sound(name,.16f,(t,n)=>{float tap=Tap(t,.002f);return low(tap*.22f)+mid(tap*.32f)+high(tap*.16f);});
                case "badge":
                    low=Body(310,.012f);mid=Body(1240,.011f);high=Body(2700,.008f);
                    return Sound(name,.14f,(t,n)=>{float tap=Tap(t,.002f);return low(tap*.30f)+mid(tap*.28f)+high(tap*.10f);});
                case "cup":
                    low=Body(760,.005f);mid=Body(1480,.008f);high=Body(2250,.045f);
                    return Sound(name,1.25f,(t,n)=>{
                        a+=(n-a)*.4f;float slide=a*Bump(t,0,1.12f)*(.8f+.2f*Tone(23,t));
                        return low(slide*.022f)+mid(slide*.022f)+high(slide*.002f+Tap(t,1.1f)*.18f);
                    });
                case "shuffle":
                    return Sound(name,.5f,(t,n)=>{
                        a+=(n-a)*.3f;b+=(a-b)*.06f;
                        return (a-b)*(.55f*Bump(t,0,.19f)+.42f*Bump(t,.21f,.48f))+Tone(78,t)*.10f*(Bump(t,.02f,.12f)+Bump(t,.24f,.34f));
                    });
                case "morning":
                    low=Body(1350,.012f);
                    return Sound(name,9.9f,(t,n)=>{
                        a+=(n-a)*.035f;b+=(a-b)*.004f;
                        // Two birds before the Radio and one after it, a long way off. A gutter still has something to say.
                        return (a-b)*(.30f+.10f*Tone(.17f,t))*Mathf.Clamp01(t*1.2f)*Mathf.Clamp01((9.9f-t)*.9f)+.012f*(Bird(t,1.9f)+Bird(t,3.3f)+Bird(t,9.05f))+low(Tap(t,1.3f)*.2f+Tap(t,3.1f)*.13f);
                    });
            }
            throw new ArgumentException(name);
        }

        // Everything due in this frame. A moment that was skipped is never due.
        public void Follow(float from,float to,float after=-1,float until=-1)
        {
            foreach(var c in Table(scene))
                if(!(c.at>after&&c.at<=until))
                    if(c.at>=from&&c.at<to)hands.PlayOneShot(Prepared(c.sound),(c.air?ambience:effects)*c.level);
            if(scene!="Ascension")
            {
                wet=scene=="Betrayal"?0:scene=="Collapse"&&to>=55.2f&&to<57?.4f:1;room=Presence(to);return;
            }
            // Rain stops with the picture. The lobby is all there is once the anthem has gone, and there is not much of it.
            wet=1-Mathf.SmoothStep(0,1,to/4.8f);
            room=to<8||to>=52?0:to<41.4f?1:.6f;
        }
        // Sounds your own hand makes keep time with the hand, not the clock.
        public void Hand(float from,float to,float after,float until)
        {
            foreach(var c in Table(scene))
                if(c.at>after&&c.at<=until&&c.at>=from&&c.at<to)hands.PlayOneShot(Prepared(c.sound),effects*c.level);
        }
        AudioClip Prepared(string sound)=>sound=="stamp"?thump:sound=="bell"?bell:sound=="paper"?rustle:props[sound];
        public void Sign()=>hands.PlayOneShot(props["pen"],effects*.55f);
        public void Cut()=>hands.Stop();
        void Air(float dt)
        {
            if(!hands)return;
            if(paused)hands.Pause();else hands.UnPause();
            lobby.volume=Mathf.MoveTowards(lobby.volume,paused?0:ambience*room,dt*.9f);
        }
        public void Clear()
        {
            if(!hands)return;
            hands.Stop();lobby.Stop();Destroy(lobby.clip);Destroy(hands);Destroy(lobby);
            foreach(var clip in props.Values)Destroy(clip);
            hands=lobby=null;props=null;wet=1;room=0;
        }
    }
}
