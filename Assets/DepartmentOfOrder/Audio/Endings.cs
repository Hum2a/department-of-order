using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Props tables for the three planned endings. Same rules as Ascension's: seconds, shot, sound, level, air.
    public sealed partial class Foley
    {
        // Everything locks. Nothing opens.
        public static readonly (float at,int shot,string sound,float level,bool air)[] Consolidation=
        {
            ( 0.40f,1,"paper",       .45f,false),
            ( 5.60f,1,"glass",       .30f,false),
            ( 8.10f,2,"key scrape",  .50f,false),
            ( 8.60f,2,"key scrape",  .46f,false),
            ( 8.90f,2,"drawer",      .36f,false),
            (12.30f,2,"key scrape",  .60f,false),
            (13.10f,2,"drawer",      .60f,false),
            (15.00f,3,"lock low",    .70f,false),
            (15.80f,3,"lock mid",    .72f,false),
            (16.60f,3,"lock high",   .76f,false),
            (20.15f,3,"deadbolt",    .95f,false),
            (23.10f,4,"door clack",  .95f,false),
            (23.80f,4,"door clack",  .82f,false),
            (24.10f,4,"lamp pop",    .50f,false),
            (24.50f,4,"door clack",  .70f,false),
            (25.00f,4,"lamp pop",    .44f,false),
            (25.20f,4,"door clack",  .58f,false),
            (25.90f,4,"door far",    .80f,false),
            (26.60f,4,"door far",    .66f,false),
            (26.80f,4,"shutter",     .85f,false),
            (27.50f,4,"lamp pop",    .36f,false),
            (28.60f,4,"creak",       .50f,false),
            (32.20f,5,"key scrape",  .55f,false),
            (32.80f,5,"lamp pop",    .60f,false),
            (34.00f,5,"lock low",    .55f,false),
            (36.00f,6,"tick",        .90f,false),
            (38.50f,6,"key scrape",  .45f,false),
            (43.60f,6,"deadbolt",   1.00f,false),
            (43.72f,6,"lamp pop",    .80f,false),
            (52.50f,7,"door far",    .50f,false)
        };
        // Fresh air, sunlight and your name coming off a hook.
        public static readonly (float at,int shot,string sound,float level,bool air)[] Betrayal=
        {
            ( 0.30f,1,"creak",       .50f,false),
            ( 1.50f,1,"cloth",       .55f,true),
            ( 5.80f,1,"cloth",       .60f,true),
            ( 8.20f,2,"ping",       1.00f,false),
            ( 8.80f,2,"flutter",     .80f,false),
            (12.60f,2,"cloth",       .60f,true),
            (14.20f,3,"creak",       .55f,false),
            (17.80f,3,"tin tap",     .36f,false),
            (21.00f,3,"tin tap",     .60f,false),
            (22.40f,4,"stone step",  .60f,false),
            (23.05f,4,"stone step",  .56f,false),
            (23.70f,4,"stone step",  .50f,false),
            (25.80f,4,"badge",       .55f,false),
            (28.80f,4,"glass",       .40f,false),
            (31.20f,5,"cloth",       .45f,true),
            (36.55f,5,"badge",      1.00f,false),
            (37.60f,5,"glass",       .35f,false),
            (38.60f,6,"cloth",       .60f,true),
            (43.50f,6,"flutter",     .40f,false),
            (45.60f,6,"cloth",       .55f,true),
            (48.60f,7,"wet step",    .50f,false),
            (50.00f,7,"stone step",  .45f,false),
            (50.70f,7,"stone step",  .40f,false),
            (51.40f,7,"stone step",  .34f,false),
            (54.00f,7,"cloth",       .60f,true)
        };
        // One pot, one fire, and the grid going out a street at a time.
        public static readonly (float at,int shot,string sound,float level,bool air)[] Collapse=
        {
            ( 1.20f,1,"ladle",       .60f,false),
            ( 6.60f,1,"ladle",       .50f,false),
            ( 9.30f,2,"relay",       .60f,false),
            (10.50f,2,"relay",       .55f,false),
            (11.70f,2,"relay",       .62f,false),
            (12.90f,2,"relay",       .75f,false),
            (13.90f,2,"relay",      1.00f,false),
            (17.40f,3,"knock",       .75f,false),
            (18.30f,3,"cup down",    .60f,false),
            (23.20f,3,"shuffle",     .50f,false),
            (24.80f,4,"paper",       .50f,false),
            (27.00f,4,"wet step",    .40f,false),
            (28.40f,4,"wet stair",   .40f,false),
            (30.20f,4,"cup down",    .50f,false),
            (32.40f,5,"pour",        .80f,false),
            (36.50f,5,"paper",       .70f,false),
            (38.20f,6,"cup down",    .45f,false),
            (43.80f,6,"paper",       .36f,false),
            (47.00f,6,"ladle",       .40f,false),
            (50.60f,7,"shuffle",     .40f,false),
            (55.80f,7,"tss",        1.00f,false)
        };
        public static (float at,int shot,string sound,float level,bool air)[] Table(string scene)=>
            scene=="Consolidation"?Consolidation:scene=="Betrayal"?Betrayal:scene=="Collapse"?Collapse:Ascension;

        string scene="Ascension";

        AudioClip Ground()
        {
            float a=0,b=0,c=0;var luck=new System.Random(61);
            if(scene=="Consolidation")
            {
                // A corridor clock, and the building behind it.
                var low=Body(620,.006f);var high=Body(2100,.004f);
                return Bed("Corridor",8,false,(t,n)=>{
                    a+=(n-a)*.03f;float s=t%2;
                    return .012f*Tone(50,t)+.05f*a+low(Tap(s,.5f)*.10f)+high(Tap(s,.5f)*.10f)+low(Tap(s,1.5f)*.075f)+high(Tap(s,1.5f)*.05f);
                });
            }
            if(scene=="Betrayal")
                return Bed("High wind",9,true,(t,n)=>{
                    a+=(n-a)*(.045f+.02f*Tone(1f/3,t));b+=(a-b)*.004f;
                    return (a-b)*(.62f+.26f*Tone(2f/9,t)+.12f*Tone(5f/9,t));
                });
            var wood=Body(900,.004f);var spark=Body(2600,.003f);
            return Bed("Rain and fire",9,true,(t,n)=>{
                a+=(n-a)*.35f;b+=(a-b)*.05f;c+=(n-c)*.02f;
                float crack=luck.NextDouble()<11f/Rate?.1f+.35f*(float)(luck.NextDouble()*luck.NextDouble()):0;
                return (a-b)*.085f+c*.26f*(.8f+.2f*Tone(4f/9,t))+wood(crack)*.5f+spark(crack)*.35f;
            });
        }
        // How loud the room is. Betrayal's wind drops for the ping. Collapse ends under its own weather.
        float Presence(float t)=>
            scene=="Consolidation"?t<44?.75f:1:
            scene=="Betrayal"?t>7.6f&&t<8.8f?.18f:t<48?.8f:1:
            t>37&&t<38?.7f:t>55.2f&&t<57?.35f:.9f;

        AudioClip More(string name)
        {
            var luck=new System.Random(name.Length*53+name[0]);
            float a=0,b=0,phase=0,hit=0;
            Func<float,float> low,mid,high;
            switch(name)
            {
                case "key scrape":
                    mid=Body(2900,.008f);high=Body(4700,.012f);
                    return Sound(name,.40f,(t,n)=>{
                        phase+=(34-30*t)/Rate*(.6f+.8f*hit);float tap=0;
                        if(phase>=1){phase-=1;hit=(float)luck.NextDouble();tap=(.3f+.7f*hit)*Bump(t,0,.38f);}
                        a+=(n-a)*.5f;return mid(tap*.12f+a*.006f*Bump(t,0,.3f))+high(tap*.10f);
                    });
                case "drawer":
                    low=Body(120,.03f);mid=Body(310,.02f);
                    return Sound(name,.55f,(t,n)=>{
                        a+=(n-a)*.10f;return a*.55f*Bump(t,0,.40f)*(.8f+.2f*Tone(37,t))+low(Tap(t,.40f)*.5f)+mid(Tap(t,.405f)*.3f);
                    });
                case "lock low":case "lock mid":case "lock high":
                    float pitch=name=="lock low"?1:name=="lock mid"?1.19f:1.42f;
                    low=Body(205*pitch,.022f);mid=Body(880*pitch,.018f);high=Body(2350*pitch,.010f);
                    return Sound(name,.42f,(t,n)=>{
                        // In, round, home.
                        float tap=.3f*Tap(t,.004f)+.25f*Tap(t,.10f)+Tap(t,.24f)+.5f*Tap(t,.262f);
                        return low(tap*.34f)+mid(tap*.30f)+high(tap*.15f);
                    });
                case "deadbolt":
                    low=Body(64,.09f);mid=Body(148,.05f);high=Body(690,.02f);
                    return Sound(name,1.1f,(t,n)=>{
                        a+=(n-a)*.08f;float tap=.25f*Tap(t,.004f)+Tap(t,.12f)+.35f*Tap(t,.17f);
                        return (float)Math.Tanh(low(tap*.75f)+mid(tap*.5f)+high(tap*.22f)+a*.22f*Mathf.Exp(-9*Mathf.Max(0,t-.12f))*(t>.12f?1:0))*.9f;
                    });
                case "door clack":case "door far":
                    bool far=name=="door far";
                    low=Body(far?92:104,.05f);mid=Body(far?210:260,.03f);high=Body(1050,.012f);
                    return Sound(name,.8f,(t,n)=>{
                        // Two doors, very nearly together.
                        float tap=Tap(t,.003f)+.8f*Tap(t,.031f)+.3f*Tap(t,.15f)+.12f*Tap(t,.29f);a+=(n-a)*.05f;
                        return low(tap*.5f)+mid(tap*.36f)+high(tap*(far?.02f:.14f))+a*.18f*Mathf.Exp(-8*t);
                    });
                case "lamp pop":
                    low=Body(410,.008f);high=Body(3400,.03f);
                    return Sound(name,.5f,(t,n)=>low(Tap(t,.002f)*.5f)+high(Tap(t,.002f)*.10f)+n*.12f*Mathf.Exp(-160*t)+.05f*Tone(100,t)*Mathf.Exp(-22*t));
                case "shutter":
                    low=Body(170,.02f);mid=Body(540,.016f);high=Body(1700,.01f);
                    return Sound(name,.95f,(t,n)=>{
                        phase+=t<.52f?(26+42*t)/Rate:0;float tap=0;
                        if(phase>=1){phase-=1;tap=.35f+.35f*(float)luck.NextDouble();}
                        tap+=1.5f*Tap(t,.54f)+.5f*Tap(t,.60f);return low(tap*.30f)+mid(tap*.22f)+high(tap*.09f);
                    });
                case "creak":
                    mid=Body(420,.012f);high=Body(1150,.008f);
                    return Sound(name,.9f,(t,n)=>{
                        phase+=(40+34*Mathf.Sin(t*3.6f))/Rate;float tap=0;if(phase>=1){phase-=1;tap=(.5f+.5f*(float)luck.NextDouble())*Bump(t,0,.88f);}
                        return mid(tap*.22f)+high(tap*.10f);
                    });
                case "tick":
                    mid=Body(1500,.007f);high=Body(3900,.006f);
                    return Sound(name,.2f,(t,n)=>mid(Tap(t,.002f)*.4f)+high(Tap(t,.002f)*.25f)+mid(Tap(t,.06f)*.12f));
                case "ping":
                    // Small, clean and by itself.
                    return Sound(name,1.7f,(t,n)=>(.16f*Tone(3120,t)*Mathf.Exp(-4.2f*t)+.09f*Tone(5230,t)*Mathf.Exp(-7f*t)+.05f*Tone(8110,t)*Mathf.Exp(-13f*t))*Mathf.Clamp01(t*900)+n*.10f*Mathf.Exp(-400*t));
                case "flutter":
                    return Sound(name,2.5f,(t,n)=>{
                        phase+=(13+5*Tone(.9f,t))/Rate;float beat=Mathf.Pow(Mathf.Abs(Tone(.5f,phase)),3);
                        a+=(n-a)*.45f;b+=(a-b)*.10f;return (a-b)*.30f*beat*Bump(t,0,2.45f);
                    });
                case "cloth":
                    return Sound(name,1.0f,(t,n)=>{
                        a+=(n-a)*.13f;b+=(a-b)*.02f;
                        return (a-b)*(.9f*Bump(t,0,.55f)+.6f*Bump(t,.5f,.95f))+n*.20f*Mathf.Exp(-130*Mathf.Abs(t-.42f));
                    });
                case "tin tap":
                    low=Body(510,.02f);mid=Body(1340,.045f);high=Body(2630,.09f);
                    return Sound(name,.7f,(t,n)=>{float tap=Tap(t,.002f)+.4f*Tap(t,.07f);return low(tap*.25f)+mid(tap*.26f)+high(tap*.12f);});
                case "stone step":
                    low=Body(118,.018f);high=Body(1900,.004f);
                    return Sound(name,.26f,(t,n)=>{a+=(n-a)*.3f;return low((Tap(t,.002f)+.6f*Tap(t,.075f))*.6f)+high((Tap(t,.002f)+.8f*Tap(t,.075f))*.2f)+a*.10f*Mathf.Exp(-28*t);});
                case "ladle":
                    low=Body(330,.05f);mid=Body(790,.10f);high=Body(1910,.05f);
                    return Sound(name,.95f,(t,n)=>{float tap=Tap(t,.002f)+.45f*Tap(t,.21f)+.3f*Tap(t,.48f);a+=(n-a)*.2f;return low(tap*.22f)+mid(tap*.22f)+high(tap*.08f)+a*.05f*Bump(t,.05f,.8f);});
                case "relay":
                    // The grid, giving up a street.
                    low=Body(58,.12f);mid=Body(240,.03f);
                    return Sound(name,1.2f,(t,n)=>{
                        float hum=(Tone(100,t)+.4f*Tone(200,t)+.2f*Tone(300,t))*.09f*(t<.05f?1:Mathf.Exp(-6*(t-.05f)));
                        return low((Tap(t,.05f)+.4f*Tap(t,.09f))*.95f)+mid((Tap(t,.05f)+.4f*Tap(t,.09f))*.4f)+hum;
                    });
                case "cup down":
                    low=Body(260,.012f);mid=Body(1120,.02f);high=Body(2480,.03f);
                    return Sound(name,.3f,(t,n)=>{float tap=Tap(t,.002f)+.3f*Tap(t,.05f);return low(tap*.34f)+mid(tap*.24f)+high(tap*.10f);});
                case "pour":
                    return Sound(name,3.2f,(t,n)=>{
                        // The note climbs as the cup fills.
                        a+=(n-a)*.35f;b+=(a-b)*.06f;phase+=(520+330*t/3.2f+70*Tone(7.3f,t)+90*a)/Rate;
                        return ((a-b)*.16f+Tone(1,phase)*.030f*(.6f+.4f*Tone(11,t)))*Bump(t,-.25f,3.2f)*Mathf.Clamp01(t*8);
                    });
                case "tss":
                    return Sound(name,2.0f,(t,n)=>{
                        a+=(n-a)*.6f;b+=(n-b)*.05f;
                        return (n-a)*.30f*Mathf.Exp(-5.5f*t)*Mathf.Clamp01(t*160)+b*.50f*Bump(t,.05f,1.3f);
                    });
            }
            return Prop(name);
        }
    }
}
