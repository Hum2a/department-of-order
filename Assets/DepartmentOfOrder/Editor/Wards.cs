using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        static void Lantern(int s)
        {
            for(int j=0;j<5;j++)
            {
                float z=-14+j*5.4f,x=9.9f*s;
                int roof=new[]{Ochre,Green,Red,Blue,Rust}[(j+1+s)%5];
                B(j%2==0?Rust:Wood,11*s,8,z,2.6f,16,5.36f,true);
                for(int n=0;n<5;n++)
                {
                    float y=1.41f+2.91f*n;
                    for(int i=-1;i<=1;i++)
                    {
                        float t=z+i*1.63f;
                        B(Coal,x-.36f*s,y,t,.44f,2.34f,1.58f);
                        B(random.Next(5)==0?Pane:Lit,x-.62f*s,y,t,.1f,1.92f,1.29f);
                        B(Wood,x-.69f*s,y,t,.15f,1.95f,.089f);
                        B(Wood,x-.69f*s,y+.38f,t,.15f,.069f,1.34f);
                    }
                    B(Brass,x-.73f*s,y+1.31f,z,1.66f,.18f,5.38f);
                    if(n==0)continue;
                    B(Coal,x-1.51f*s,y-.4f,z,.07f,.09f,5.36f);
                    for(int i=-6;i<=6;i++)B(Wood,x-1.51f*s,y-.95f,z+i*.41f,.067f,1.1f,.06f);
                    if(n%2==0) B(roof,x-1.56f*s,y-.84f,z-.64f,.036f,1,1.72f);
                }
                if(j==2||j==4)continue;
                // Canvas stalls open onto the pedestrian aisle.
                float cx=s*6.33f;
                B(Wood,cx,.47f,z,1.43f,.94f,3.92f,true);
                for(int k=-4;k<=4;k++)
                {
                    B(k%2==0?roof:Paper,cx,2.65f,z+k*.46f,3,.13f,.461f,false,0,s*13);
                    B(k%2==0?roof:Paper,cx-s*1.44f,2.21f,z+k*.46f,.09f,.34f,.457f);
                    for(int l=-1;l<=1;l++) B(new[]{Ochre,Rust,Green}[l+1],cx+s*l*.36f,1.06f,z+k*.39f,.31f,.27f,.32f,false,27,18);
                }
                for(int a=-1;a<=1;a+=2)B(Brass,cx-s*.6f,1.21f,z+a*1.94f,.07f,2.42f,.07f);
                Sign(j==0?"FIREPOT":j==1?"THE   VIEW":"LANTERN   TEA",cx-.75f*s,.61f,z,3.54f,.42f,s*90);
                LightAt(cx-.86f*s,2,z,4,3);
            }
        }

        static void Garlands()
        {
            for(int n=0;n<3;n++)
            {
                int z=-8+n*6;
                for(int k=-6;k<=6;k++)
                {
                    float x=k*1.37f,y=4.95f+.046f*k*k;
                    B(Ink,x,y,z,1.48f,.034f,.037f,false,0,k*3.9f);
                    B(Brass,x,y-.22f,z,.029f,.45f,.029f);
                    B(Red,x,y-.85f,z,.43f,.81f,.43f,false,45);
                    B(k%3==0?Lamp:Lit,x,y-.85f,z,.59f,.59f,.59f,false,45);
                    B(Brass,x,y-1.26f,z,.41f,.096f,.41f);
                    B(Rust,x,y-1.46f,z,.04f,.41f,.04f);
                }
            }
            LightAt(0,3,-8,6,4);
            Person(1,-3.53f,-8,116);
            Spot("source","Speak to Nima Voss",-3.54f,1.42f,-8);
            B(Red,0,8.2f,7.94f,6,2.2f,.24f);
            Sign("LANTERN   WARD\nAPARTMENTS     /     MARKET",0,8.2f,7.8f,5.72f,1.61f);
        }

        static void Foundry(int s)
        {
            for(int j=0;j<6;j++)
            {
                float z=-14+j*4.27f,x=s*8.7f;
                B(Coal,x,5.4f,z,2,10.8f,4.21f,true);
                B(Rust,x-s*1.2f,5.11f,z-2,.65f,10.2f,.6f);
                B(Ochre,x-s*1.26f,1,z-2,.71f,2,.68f);
                for(int n=0;n<5;n++)
                {
                    B(n%2==0?Zinc:Tile,x-s*1.08f,.31f+n*.57f,z,.21f,.48f,3.55f);
                    B(j%2==0?Lit:Mint,x-s*1.08f,4.39f+n*.51f,z,.16f,.39f,3.47f);
                }
                for(int k=-1;k<=1;k++) B(Ink,x-s*1.21f,5.42f,z+k*.87f,.13f,2.61f,.093f);
                B(Zinc,x-s*1.8f,6.92f,z,2.1f,.38f,4.26f);
                B(Brass,x-s*2.76f,7.94f,z,.054f,.098f,4.29f);
                B(Brass,x-s*2.76f,7.48f,z-2,.054f,1,.065f);
                B(Rust,x-s*1.3f,8.3f,z,1.26f,1.27f,4.32f);
                B(Coal,x-s*1.3f,8.3f,z,1.38f,1.4f,.31f);
                Sign("F  0"+(j+1),x-s*1.29f,3.48f,z,3,.56f,s*90);
                if(j%2==0)
                {
                    float h=j==2?28:19;
                    B(Rust,x,h*.5f,z,2,h,2,false,45);
                    for(int k=0;k<4;k++)B(k==0?Scarlet:Chalk,x,h-k*1.42f,z,2.12f,.45f,2.12f,false,45);
                    LightAt(x-s*2.25f,3.5f,z,6,6,true);
                }
            }
            for(int k=0;k<24;k++)B(Ochre,s*3.33f,.013f,k-15,.49f,.026f,.22f,false,30);
        }

        static void Gantry()
        {
            foreach(int z in new[]{-10,2})
            {
                B(Rust,0,8,z,18,.63f,1.1f);
                B(Zinc,0,5.85f,z,18,.42f,1.1f);
                for(int i=-5;i<=5;i++)B(Brass,i*1.41f,6.98f,z,.29f,2.52f,.46f,false,0,i%2==0?34:-34);
                B(Coal,0,5.77f,z,6,1.72f,1.23f);
                Sign("IRON   RING     /     07",0,5.77f,z-.63f,5.66f,.77f);
                Sign("WAY   OUT     /     07",0,5.77f,z+.63f,5.66f,.77f,180);
                B(Lamp,0,4.87f,z,3.8f,.08f,.28f);
            }
            // A riveted clock, with the new hand still under construction.
            for(int i=0;i<32;i++)
            {
                float a=i*Mathf.PI/16;
                B(i%8==0?Lit:Ochre,3.21f*Mathf.Sin(a),10.36f+3.21f*Mathf.Cos(a),7.35f,.29f,.71f,.41f,false,0,-i*11.25f);
            }
            B(Mint,0,11.74f,7.34f,.12f,2.76f,.26f);
            B(Mint,-.74f,10.36f,7.34f,1.62f,.15f,.23f);
            Person(3,-3.43f,-8,135);
            Spot("source","Speak to Lio Quen",-3.43f,1.46f,-8);
        }

        static void Grades()
        {
            q.tiers=new GameObject[3];
            for(int k=0;k<3;k++)
            {
                var tier=q.tiers[k]=Child(q.transform,"Grade "+k,Vector3.zero);
                if(k==0)continue;
                int cloth=k==2?Red:Blue;
                Solid(tier.transform,"Office",new Vector3(0,2.22f,4.27f),new Vector3(2.69f,.36f,.21f),cloth);
                Sign(k==2?"DIRECTOR":"COMMISSIONER",0,2.22f,4.13f,2.52f,.3f,0,Lamp,tier.transform);
                foreach(int s in new[]{-1,1})
                {
                    Solid(tier.transform,"Standard",new Vector3(s*1.61f,2.74f,5.67f),new Vector3(.86f,2.99f,.09f),cloth);
                    Solid(tier.transform,"Gilt",new Vector3(s*1.61f,1.22f,5.67f),new Vector3(.87f,.079f,.12f),Brass);
                    Sign(k==2?"V\nE\nY\nR":"M\nC\nC",s*1.61f,2.78f,5.6f,.62f,2.24f,0,Lamp,tier.transform);
                }
                if(k==2)Solid(tier.transform,"New runner",new Vector3(0,.056f,0),new Vector3(2.83f,.02f,15.56f),Red);
            }
        }

        static void Finale()
        {
            q.finals=new GameObject[5];
            for(int i=0;i<5;i++)
            {
                var g=q.finals[i]=Child(q.transform,"Afterword "+i,Vector3.zero);
                if(i==0)continue;
                var color=i==1?Red:i==2?Blue:Ink;
                Solid(g.transform,"Proclamation",new Vector3(0,3.13f,-3.4f),new Vector3(7.5f,1.11f,.26f),color);
                foreach(int s in new[]{-1,1})
                {
                    Solid(g.transform,"Columns",new Vector3(s*3.6f,1.44f,-3.4f),new Vector3(.21f,2.87f,.26f),Brass);
                    if(i<3)Person(s<0?1:0,s*1.85f,-3.94f,0,0,g.transform);
                }
                Sign(new[]{"","ALL   RISE","THE   COUNCIL   SITS","POSITION   VACANT","POWER   SUSPENDED"}[i],0,3.11f,-3.24f,7,.68f,180,i==3?Scarlet:Lamp,g.transform);
            }
        }
    }
}
