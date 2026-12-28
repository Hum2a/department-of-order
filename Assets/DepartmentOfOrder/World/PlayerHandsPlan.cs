using System;
using System.Collections.Generic;
using System.Numerics;

namespace Veyr
{
    // D68: original paper-cut foreground hands. The same projection is used by the player and offline proof.
    // No camera kick, world interaction, collider, physics, input capture, text or gameplay delay.
    public static class PlayerHandsPlan
    {
        public enum Action { None, Door, Lift, Paper, Stamp, Telephone, Biscuit, Bulletin, Drawer }
        public const int MaxPieces=32;
        public const int MaxFaces=MaxPieces*6;
        public const int TriangleCap=MaxFaces*2;
        public readonly struct Face
        {
            public readonly Vector2 A,B,C,D;
            public readonly float Depth;
            public readonly uint Colour;
            public Face(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float depth,uint colour)
            { A=a; B=b; C=c; D=d; Depth=depth; Colour=colour; }
        }

        // Every scene Target is deliberately mapped; gaze/talk interactions have no physical prop.
        public static bool TryTarget(string id,int area,out Action action)
        {
            action=id switch {
                "door"=>Action.Door, "back"=>area==4?Action.Lift:Action.Door,
                "up" or "ride"=>Action.Lift, "check" or "desk" or "ledger" or "carbon"=>Action.Paper,
                "post" or "ticker" or "decree" or "stone" or "pot" or "bell"=>Action.Bulletin,
                "shelf"=>Action.Drawer, "biscuit"=>Action.Biscuit, "window" or "source" or "oren" or "vale"=>Action.None,
                _=>Action.None
            };
            return action!=Action.None||id is "window" or "source" or "oren" or "vale";
        }
        public static Action ForTarget(string id,int area)=>TryTarget(id,area,out var a)?a:Action.None;
        public static float Duration(Action a)=>a switch {
            Action.Door=>.42f, Action.Lift=>.34f, Action.Paper=>.54f, Action.Stamp=>.38f,
            Action.Telephone=>.64f, Action.Biscuit=>.72f, Action.Bulletin=>.52f, Action.Drawer=>.47f,_=>0
        };

        // 1280x720 reference coordinates with CanvasScaler Expand. UI sheets occupy almost
        // all centre space. Their hand strip is narrower, but widens on a wider canvas.
        public readonly struct Frame
        {
            public readonly float Width,Height,Left,Top,Right,Bottom;
            public Frame(float w,float h,bool page)
            {
                Width=w;Height=h;
                float extra=(w-1280)/2;
                Left=page?1185:906;Top=page?228:310;
                Right=1280+extra; Bottom=page?620:642;
            }
        }
        public static Frame Layout(float aspect,bool page)
        {
            float w=Math.Max(1280,720*aspect),h=Math.Max(720,1280/aspect);
            return new Frame(w,h,page);
        }
        static float Ease(float x){x=Math.Clamp(x,0,1);return x*x*(3-2*x);}
        static Vector3 V(UnityEngine.Vector3 v)=>new Vector3(v.x,v.y,v.z);
        static uint Shade(uint c,float f)
        {
            uint r=(uint)Math.Clamp(((c>>24)&255)*f,0,255);
            uint g=(uint)Math.Clamp(((c>>16)&255)*f,0,255);
            uint b=(uint)Math.Clamp(((c>>8)&255)*f,0,255);
            return (r<<24)|(g<<16)|(b<<8)|(c&255);
        }
        static uint Colour(int finish,int rank,bool ink,string name)
        {
            if(finish==Grips.Sleeve)return rank==2?0x822820ffu:rank==1?0x315762ffu:0x414950ffu;
            if(finish==Grips.Cuff)return rank==2?0xd3a852ffu:rank==1?0xe5dcc3ffu:0x858479ffu;
            return finish switch{
                2=>0x182228ffu,5=>0xd9af5dffu,6=>0xbf392dffu,7=>0xe9dfc5ffu,
                8=>0x88543fff,12=>0x15242bffu,14=>ink&&name.Contains("tip")?0x535d60ffu:0xbd8265ffu,
                17=>0x355066ffu,19=>0xe8b66bffu,_=>0x8b9a95ffu
            };
        }
        readonly struct Part
        {
            public readonly string Name;public readonly Vector3 From,To;public readonly float Width,Thick;public readonly int Finish;
            public Part(string n,Vector3 a,Vector3 b,float w,float h,int finish){Name=n;From=a;To=b;Width=w;Thick=h;Finish=finish;}
        }
        public sealed class Drawing
        {
            readonly Part[] parts=new Part[MaxPieces];
            readonly Vector3[] corners=new Vector3[8];
            readonly Vector2[] projected=new Vector2[8];
            readonly Face[] faces=new Face[MaxFaces];
            static readonly int[,] Sides={{0,2,3,1},{4,5,7,6},{0,1,5,4},{2,6,7,3},{0,4,6,2},{1,3,7,5}};
            static readonly float[] Light={.70f,1,.78f,1.14f,.86f,.96f};
            const float Arm=1.5f;
            int count;
            public int Count{get;private set;}
            public int Pieces=>count;
            public Face this[int i]=>faces[i];
            void Add(string n,Vector3 a,Vector3 b,float w,float h,int f)
            {
                if(count>=MaxPieces)throw new InvalidOperationException("D68 hand budget exceeded");
                parts[count++]=new Part(n,a,b,w,h,f);
            }
            void Rod(string n,float ax,float ay,float az,float bx,float by,float bz,float w,float h,int f)
                =>Add(n,new Vector3(ax,ay,az),new Vector3(bx,by,bz),w,h,f);
            void Assemble(Action action,int rank,bool ink,float reach)
            {
                count=0;
                var grip=action==Action.Stamp?Grips.Stamping:Grips.Taking;
                foreach(var p in grip)
                {
                    Vector3 a=V(p.from),b=V(p.to);
                    // Downward grasp closes the digits around the prop. Pressing straightens just
                    // the index, and the other fingers curl into the palm.
                    bool index=p.name.StartsWith("Index",StringComparison.Ordinal);
                    bool other=p.name.StartsWith("Middle",StringComparison.Ordinal)||p.name.StartsWith("Ring",StringComparison.Ordinal)||p.name.StartsWith("Little",StringComparison.Ordinal);
                    bool tip=p.name.EndsWith("tip",StringComparison.Ordinal);
                    if(action is Action.Lift or Action.Bulletin){
                        if(index){b.Z+=tip?.075f:.038f;a.Z+=tip?.038f:0;b.Y+=tip?.015f:0;}
                        if(other){b.Z-=tip?.042f:.017f;a.Z-=tip?.017f:0;b.Y-=tip?.018f:0;}
                    }else if(action==Action.Door){
                        if(index||other){a.X*=1.13f;b.X*=1.27f;b.Z+=tip?.04f:.02f;a.Z+=tip?.02f:0;b.Y+=tip?.025f:0;}
                    }else if(action is Action.Biscuit or Action.Telephone or Action.Drawer){
                        if(tip){b.Z-=.016f*reach;b.Y-=.008f*reach;}
                    }
                    // A foreground hand is close to the eye; compress the cut-off sleeve behind its cuff.
                    float Fold(float z)=>z<-.205f?-.205f+(z+.205f)*.45f:z;
                    a.Z=Fold(a.Z);b.Z=Fold(b.Z);
                    Add(p.name,a,b,p.wide*(p.finish==Grips.Sleeve?.84f:1),p.thick,p.finish);
                }
                // Fray, pressed seam, or far too many insignia. Never change player skin or gait with rank.
                float cy=action==Action.Stamp?.169f:.105f;
                float cz=action==Action.Stamp?-.186f:-.192f;
                if(rank==0){
                    for(int i=0;i<3;i++)Rod("Frayed lining",-.027f+i*.027f,cy+.035f,cz-.025f,-.038f+i*.032f,cy+.031f,cz+.012f,.010f,.009f,7);
                    Rod("Thread",.041f,cy+.02f,cz-.026f,.063f,cy+.005f,cz+.019f,.006f,.006f,7);
                }else if(rank==1){
                    Rod("Pressed seam",-.041f,cy+.04f,cz-.029f,.041f,cy+.04f,cz-.029f,.008f,.006f,2);
                    Rod("One button",.029f,cy+.044f,cz-.018f,.029f,cy+.044f,cz+.005f,.021f,.014f,5);
                }else{
                    float braidY=action==Action.Stamp?.235f:.197f;
                    for(int i=0;i<3;i++)Rod("Gold braid",-.055f,braidY+i*.014f,cz-.020f-i*.026f,.055f,braidY+i*.014f,cz-.020f-i*.026f,.013f,.012f,5);
                    Rod("Director seal",-.006f,braidY+.047f,cz-.082f,.006f,braidY+.047f,cz-.082f,.049f,.018f,6);
                    Rod("Seal rim",-.02f,braidY+.055f,cz-.102f,.02f,braidY+.055f,cz-.102f,.009f,.008f,5);
                }
                switch(action)
                {
                    case Action.Paper:
                        Rod("Carbon",-.09f,-.009f,.03f,.10f,-.009f,.03f,.225f,.009f,17);
                        Rod("Report",-.09f,-.002f,.024f,.10f,-.002f,.024f,.208f,.010f,7);
                        for(int i=0;i<3;i++)Rod("Printed line",-.047f,.005f,-.025f+i*.025f,.052f,.005f,-.025f+i*.025f,.005f,.002f,12);
                        break;
                    case Action.Telephone:
                        Rod("Handset",-.01f,.006f,-.14f,-.01f,.006f,.13f,.067f,.050f,2);
                        Rod("Near receiver",-.01f,.010f,-.17f,-.01f,.013f,-.105f,.120f,.095f,2);
                        Rod("Far receiver",-.01f,.010f,.108f,-.01f,.013f,.174f,.118f,.095f,2);
                        Rod("Rim",-.01f,.064f,.125f,-.01f,.064f,.153f,.096f,.009f,5);
                        break;
                    case Action.Biscuit:
                        Rod("Biscuit",-.051f,.029f,.091f,.051f,.029f,.091f,.065f,.028f,19);
                        Rod("Biscuit corners",-.037f,.030f,.043f,.037f,.030f,.139f,.078f,.025f,19);
                        Rod("Baked edge",-.044f,.016f,.091f,.044f,.016f,.091f,.076f,.009f,8);
                        for(int i=0;i<3;i++)Rod("Crumb",-.022f+i*.022f,.044f,.081f,-.022f+i*.022f,.044f,.095f,.008f,.004f,8);
                        break;
                }
            }
            static Vector2 Project(Vector3 p)=>new Vector2(p.X/p.Z,-p.Y/p.Z);
            static float Cross(Vector2 a,Vector2 b,Vector2 c)=>(b.X-a.X)*(c.Y-a.Y)-(b.Y-a.Y)*(c.X-a.X);
            // Output all visible faces in depth order. Bounds are from the complete model, not selected outlines.
            public void Draw(Action action,int rank,bool ink,float time,Frame frame)
            {
                Count=0;if(action==Action.None||time<=0||time>=1)return;
                rank=Math.Clamp(rank,0,2);
                float up=Ease(time/.29f),down=Ease((time-.66f)/.34f),reach=up*(1-down);
                // Approach, contact, recoil. All movement stays in the reserved strip.
                float hit=action==Action.Stamp?Ease((time-.28f)/.17f)*(1-Ease((time-.49f)/.18f)):0;
                Assemble(action,rank,ink,reach);
                float pitch=action switch{Action.Door=>-.69f-reach*.29f,Action.Lift=>-.46f-reach*.34f,Action.Telephone=>-.25f-reach*.72f,Action.Stamp=>-.76f+hit*.56f,Action.Bulletin=>-.49f-reach*.10f,Action.Drawer=>-.37f+reach*.22f,Action.Paper=>-.37f-reach*.18f,_=>-.40f-reach*.32f};
                float yaw=action switch{Action.Paper=>-.70f+reach*.22f,Action.Biscuit=>-.17f-reach*.18f,Action.Telephone=>-.79f+reach*.20f,Action.Bulletin=>-.28f,Action.Drawer=>-.71f,_=>-.63f};
                bool page=frame.Left>1000;
                if(page){yaw=-.12f;pitch=-1.04f+(action==Action.Stamp?hit*.15f:0);}
                var rotate=Quaternion.CreateFromYawPitchRoll(yaw,pitch,page?.04f:action==Action.Biscuit?-.29f:action==Action.Bulletin?-.42f:-.13f);
                // Fit a fixed-size projection into the safe strip, using all prism vertices.
                float minX=float.MaxValue,maxX=float.MinValue,minY=float.MaxValue,maxY=float.MinValue;
                for(int k=0;k<count;k++){
                    var p=parts[k];Vector3 along=p.To-p.From;
                    Vector3 f=Vector3.Normalize(along),right=Vector3.Normalize(Vector3.Cross(Math.Abs(f.Y)>.95f?Vector3.UnitZ:Vector3.UnitY,f));
                    Vector3 top=Vector3.Cross(f,right);
                    for(int i=0;i<8;i++){
                        Vector3 v=((i&4)==0?p.From:p.To)+right*p.Width*((i&1)==0?-.5f:.5f)+top*p.Thick*((i&2)==0?-.5f:.5f);
                        corners[i]=Vector3.Transform(v,rotate)+new Vector3(0,0,2.4f);
                        projected[i]=Project(corners[i]);
                        var u=projected[i];
                        // Over a page the elbow carries on past the foot of the screen, outside the fitted strip.
                        if(page&&(i&4)==0&&p.Name=="Elbow"){corners[i]+=Vector3.Transform(-f*Arm,rotate);projected[i]=Project(corners[i]);}
                        minX=Math.Min(minX,u.X);maxX=Math.Max(maxX,u.X);minY=Math.Min(minY,u.Y);maxY=Math.Max(maxY,u.Y);
                    }
                    for(int side=0;side<6;side++){
                        int a=Sides[side,0],b=Sides[side,1],c=Sides[side,2],d=Sides[side,3];
                        if(Cross(projected[a],projected[b],projected[c])>=-.000001f)continue;
                        float z=(corners[a].Z+corners[b].Z+corners[c].Z+corners[d].Z)/4;
                        faces[Count++]=new Face(projected[a],projected[b],projected[c],projected[d],z,Shade(Colour(p.Finish,rank,ink,p.Name),Light[side]));
                    }
                }
                float scale=Math.Min((frame.Right-frame.Left-8)/(maxX-minX),(frame.Bottom-frame.Top-8)/(maxY-minY));
                // The cuff emerges from the right edge; never crop the fingers. Inactive poses travel only within
                // the defined strip, using alpha for entry/exit so the silhouette cannot spill into prompts.
                scale*=.18f+.82f*reach;
                float width=(maxX-minX)*scale,height=(maxY-minY)*scale;
                float x=frame.Right-width;
                x=Math.Clamp(x,frame.Left+3,frame.Right-width);
                float y=frame.Bottom-height-3+(1-reach)*(frame.Bottom-frame.Top-height-5);
                y=Math.Clamp(y,frame.Top+3,frame.Bottom-height-3);
                // Most motion follows the right edge; contact hits the left side of its reserved strip.
                if(action==Action.Stamp)y-=Math.Min(Math.Max(0,y-frame.Top-3),(reach-hit)*54);
                else y-=Math.Min(Math.Max(0,y-frame.Top-3),reach*26);
                uint alpha=(uint)Math.Clamp(reach*1700,0,255);
                Vector2 Put(Vector2 p)=>new Vector2(x+(p.X-minX)*scale,y+(p.Y-minY)*scale);
                for(int i=0;i<Count;i++){var p=faces[i];faces[i]=new Face(Put(p.A),Put(p.B),Put(p.C),Put(p.D),p.Depth,(p.Colour&0xffffff00)|alpha);}
                // Insertion sort on a bounded small array, stable for exact ties. No comparer or allocations.
                for(int i=1;i<Count;i++){var p=faces[i];int j=i;while(j>0&&faces[j-1].Depth<p.Depth){faces[j]=faces[j-1];j--;}faces[j]=p;}
            }
        }
    }
}
