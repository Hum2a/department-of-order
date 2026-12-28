using System;
using Mood=Veyr.CastRankPlan.Mood;
using Reaction=Veyr.CastRankPlan.Reaction;

namespace Veyr
{
    // The same little cut-paper actor faces the Ministry's rank in different ways.
    // Angles are above the ankle solver. No position, route, collision or game-rule changes.
    public static class CastRankPose
    {
        public readonly struct Angles
        {
            public readonly float X,Y,Z;
            public Angles(float x,float y,float z){X=x;Y=y;Z=z;}
        }
        public readonly struct Pose
        {
            public readonly Angles Body,Head,ArmL,ArmR,ElbowL,ElbowR;
            public readonly float Eyes;
            public Pose(Angles body,Angles head,Angles l,Angles r,Angles el,Angles er,float eyes)
            {Body=body;Head=head;ArmL=l;ArmR=r;ElbowL=el;ElbowR=er;Eyes=eyes;}
        }
        static float Mix(float a,float b,float t)=>a+(b-a)*Math.Clamp(t,0,1);
        public static Pose Build(CastCrowdPlan.Cut p,float face,float walk,float swing,float bank,float habit,
            float blink,bool configured,int rank,Mood mood,Reaction reaction,float weight,float age,bool calm,bool dissenter)
        {
            float roll=bank*2+swing*1.4f,pitch=p.Posture+walk*2,yaw=0;
            float l=swing*18-3,r=-swing*18-3,lr=-9,rr=9,el=-18,er=-18;
            float ly=0,ry=0,ez=0,fz=0,hx=4,hy=face*.45f,hz=0,eyes=Math.Max(.04f,1-blink);
            // The baseline D64 grip is exactly preserved. Porter canopy is fused to coat,
            // not the hand: its holding arm must NEVER be independently moved.
            if(p.Family==0){r=0;rr=0;er=-90;l=swing*13-5;el=-22;hx=5-12*habit;hy+=7*habit;roll+=habit*3;}
            else if(p.Family==1){r=-36-habit*30;rr=14;er=-51-habit*17;l=swing*12-4;el=-24;hx=10+habit*16;}
            else{l=-32;lr=-14;el=-55-habit*9;r=-swing*9-7-habit*33;rr=10;er=-18-habit*36;hx=8+habit*7;}
            if(configured){
                float side=face==0?(p.Id%2==0?1:-1):Math.Sign(face);
                if(!dissenter){
                    // A frightened population is visibly different even between encounters.
                    if(mood==Mood.Content){pitch-=1;hx-=5;}
                    else if(mood==Mood.Uneasy){pitch+=5;hx+=9;hz-=side*4;eyes*=.84f;}
                    else {pitch+=10;roll-=side*4;hx+=17;hz-=side*7;eyes*=.66f;}
                    if(rank==1){pitch-=3;hx-=3;}
                    if(rank==2){
                        // shoulders turn away from the player, but ankles remain on the authored route
                        yaw-=side*(mood==Mood.Content?9:16);roll-=side*(mood==Mood.Content?3:6);
                        if(p.Family==0)pitch+=5;  // umbrella inclines lower with the coat, grip unchanged
                        if(mood!=Mood.Content)hx+=8;
                    }
                }else{
                    // One person's refusal is neither a salute nor an exaggerated caricature.
                    pitch-=3;hx-=6;hy-=side*12;roll+=side*2;
                }
                float w=Math.Clamp(weight,0,1);
                if(calm&&w>.001f)w=1;
                // Calmer reactions hold one striking silhouette. Only the applause has a small repeated
                // motion; even that remains on the free arm, not on the fixed umbrella.
                float pulse=calm?1:.56f+.44f*MathF.Sin(age*10);
                float hand=0,fore=0,spread=0,twist=0,other=0;
                switch(reaction){
                    case Reaction.Impatient:
                        hx+=9*w;hy+=side*24*w;hz+=side*11*w;
                        hand=-55;fore=-60;spread=35;twist=side*12;break;
                    case Reaction.Straighten:
                        pitch=Mix(pitch,-3,w);roll=Mix(roll,0,w);yaw=Mix(yaw,0,w);
                        hx=Mix(hx,-8,w);hy=Mix(hy,face*.65f,w);
                        hand=-5;fore=-18;spread=8;break;
                    case Reaction.Hide:
                        pitch+=9*w;hx+=17*w;hy-=side*13*w;
                        if(p.Family==1){r=Mix(r,-16,w);rr=Mix(rr,-24,w);er=Mix(er,-109,w);fz=Mix(fz,-28,w);}
                        if(p.Family==2){l=Mix(l,-18,w);lr=Mix(lr,20,w);el=Mix(el,-105,w);ez=Mix(ez,28,w);}
                        hand=-30;fore=-64;spread=-16;break;
                    case Reaction.PresentPermit:
                        pitch=Mix(pitch,-1,w);hx=Mix(hx,-4,w);
                        if(p.Family==1){r=Mix(r,-70,w);rr=Mix(rr,-6,w);er=Mix(er,-25,w);fz=Mix(fz,8,w);}
                        if(p.Family==2){l=Mix(l,-65,w);lr=Mix(lr,5,w);el=Mix(el,-25,w);ez=Mix(ez,-8,w);}
                        hand=-8;fore=-26;spread=8;break;
                    case Reaction.StepAside:
                        yaw-=side*29*w;roll-=side*9*w;pitch+=5*w;hx+=10*w;hy+=side*17*w;
                        hand=-17;fore=-31;spread=4;break;
                    case Reaction.Bow:
                        // Shallow deliberate bow above the planted hips; canopy/prop remains attached.
                        pitch+=22*w;hx+=17*w;yaw-=side*7*w;hy-=side*9*w;
                        hand=-5;fore=-19;spread=5;
                        if(p.Family==1){r=Mix(r,-15,w);er=Mix(er,-70,w);rr=Mix(rr,-8,w);}
                        if(p.Family==2){l=Mix(l,-16,w);el=Mix(el,-74,w);lr=Mix(lr,8,w);}
                        break;
                    case Reaction.Applaud:
                        pitch-=4*w;hx-=9*w;hy+=side*9*w;
                        // One hand is occupied. This is a premature single palm against
                        // the held permit/form or against the coat by the umbrella grip.
                        hand=-60-8*pulse;fore=-69+22*pulse;spread=-19;twist=0;other=14;
                        if(p.Family==1){r=Mix(r,-52,w);rr=Mix(rr,-22,w);er=Mix(er,-55,w);}
                        if(p.Family==2){l=Mix(l,-50,w);lr=Mix(lr,22,w);el=Mix(el,-56,w);}
                        break;
                    case Reaction.Withdraw:
                        yaw-=side*38*w;roll-=side*12*w;pitch+=11*w;hx+=20*w;hy-=side*24*w;
                        hand=-14;fore=-40;spread=-8;
                        if(p.Family==1){r=Mix(r,-9,w);er=Mix(er,-72,w);rr=Mix(rr,-18,w);}
                        if(p.Family==2){l=Mix(l,-10,w);el=Mix(el,-74,w);lr=Mix(lr,18,w);}
                        eyes=Mix(eyes,.49f,w);break;
                    case Reaction.Refuse:
                        pitch=Mix(pitch,-7,w);roll=Mix(roll,side*4,w);yaw=Mix(yaw,side*12,w);
                        hx=Mix(hx,-11,w);hy-=side*38*w;hz+=side*8*w;
                        // Free palm is held out low at waist-height; never a salute.
                        hand=-42;fore=-16;spread=44;twist=side*18;break;
                }
                if(reaction!=Reaction.Ignore){
                    if(p.Family!=2){l=Mix(l,hand,w);lr=Mix(lr,-spread,w);el=Mix(el,fore,w);ly=Mix(ly,twist,w);ez=Mix(ez,other,w);}
                    else{r=Mix(r,hand,w);rr=Mix(rr,spread,w);er=Mix(er,fore,w);ry=Mix(ry,twist,w);fz=Mix(fz,-other,w);}
                }
            }
            // Canopies are coat geometry, so preserve their relative hand grip. Limit new
            // lean and eye poses to keep the short cut's brim/face readable.
            if(p.Family==0){pitch=Math.Clamp(pitch,-8,25);roll=Math.Clamp(roll,-15,15);r=rr=0;er=-90;ry=fz=0;}
            pitch=Math.Clamp(pitch,-12,35);roll=Math.Clamp(roll,-18,18);
            return new Pose(new Angles(pitch,yaw,roll),new Angles(Math.Clamp(hx,-22,35),Math.Clamp(hy,-55,55),hz),
                new Angles(l,ly,lr),new Angles(r,ry,rr),new Angles(el,0,ez),new Angles(er,0,fz),Math.Clamp(eyes,.04f,1));
        }
    }
}
