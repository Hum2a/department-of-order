using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        static void Hall(bool office)
        {
            float h=office?4.55f:7.7f;
            B(Tile,0,-.23f,0,16,.46f,18,true);
            B(Chalk,0,h,0,16,.36f,18);
            foreach(int s in new[]{-1,1})
            {
                B(Stone,0,h/2,s*8.5f,16,h,.5f,true);
                B(Stone,s*7.74f,h/2,0,.43f,h,17,true);
                B(Wood,s*7.5f,.67f,0,.16f,1.34f,16.7f);
                B(Brass,s*7.39f,1.34f,0,.09f,.11f,16.7f);
                B(Brass,s*2.01f,.009f,0,.035f,.016f,16.44f);
                for(int k=-3;k<=3;k++)
                {
                    B(Zinc,s*5.4f,h-.44f,k*2.41f,5,.49f,.3f);
                    B(Coal,s*1.68f,h-.29f,k*2.41f,2.13f,.26f,.61f);
                    B(Lamp,s*1.68f,h-.44f,k*2.41f,1.87f,.09f,.34f);
                    B(Zinc,s*4,.009f,k*2.42f,7.93f,.014f,.032f);
                }
                for(int k=-2;k<=2;k++)
                {
                    float z=k*3.45f;
                    B(office?Wood:Chalk,s*6.75f,h/2,z,.86f,h,.64f,true);
                    B(Brass,s*6.75f,.39f,z,1,.78f,.78f);
                    B(Brass,s*6.75f,h-.58f,z,.99f,.17f,.74f);
                }
                LightAt(s*2.71f,h-1.23f,-4.25f,h+3,office?9:20);
                LightAt(s*2.71f,h-1.23f,3.9f,h+3,office?9:22,office&&s>0);
            }
            for(int i=-2;i<=2;i++) B(Zinc,i*2.42f,.009f,0,.033f,.014f,16.33f);
            // Entrance and return route
            B(Coal,0,1.78f,-7.97f,4.63f,3.56f,.59f,true);
            foreach(int s in new[]{-1,1})
            {
                B(Zinc,.95f*s,1.56f,-7.61f,1.86f,3.12f,.14f);
                B(Lit,2.16f*s,1.68f,-7.59f,.077f,3.18f,.11f);
            }
            Sign(office?"LIFT   /   G":"EXIT   /   PLAZA",0,3.34f,-7.58f,3,.33f,180);
            Spot("back",office?"Take lift to ground floor":"Leave for the square",0,1.6f,-7.42f);
            B(office?Green:Red,0,.024f,0,3.61f,.039f,15.7f);
            foreach(int s in new[]{-1,1}) B(Brass,s*1.67f,.046f,0,.038f,.013f,15.54f);
            if(!office)
            {
                B(Coal,0,3.91f,7.92f,7.61f,7.83f,.68f,true);
                Seal(0,5.71f,7.39f,1.46f,Brass);
                B(Brass,0,1.82f,7.34f,4.42f,3.64f,.51f,true);
                foreach(int s in new[]{-1,1})
                {
                    B(Zinc,s*.96f,1.55f,7,1.89f,3.1f,.34f);
                    B(Lamp,s*1.9f,1.6f,6.78f,.076f,3.14f,.1f);
                    B(Red,s*4.93f,5.2f,7.7f,1.68f,4.5f,.22f);
                    Sign("M\nC\nC",s*4.93f,5.31f,7.55f,1.35f,3);
                    for(int j=-1;j<=1;j++)
                    {
                        B(Pane,s*7.42f,4.17f,j*4,.23f,4.72f,3.41f);
                        for(int a=-1;a<=1;a++) B(Brass,s*7.24f,4.17f,j*4+a*.99f,.12f,4.89f,.07f);
                    }
                }
                Sign("LIFT      /      RECORDS    07",0,3.36f,6.96f,3.4f,.35f);
                Spot("up","Call lift to Records",0,1.55f,6.74f);
                LightAt(0,3.74f,5.3f,5,5);
                Counter(false);
                // Brass ribs link the queue to the call board. Keep the whole carpet free.
                for(int k=-2;k<=2;k++)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        B(Brass,4.71f*side,6.55f,k*3.45f,4.96f,.1f,.27f,false,0,24*side);
                        B(Coal,4.71f*side,6.72f,k*3.45f,4.98f,.3f,.33f,false,0,24*side);
                    }
                    B(Brass,0,5.58f,k*3.45f,5.11f,.13f,.32f);
                }
                B(Ink,3.97f,3.64f,.24f,3.66f,1.07f,.29f);
                foreach(int side in new[]{-1,1})
                {
                    B(Brass,3.97f+side*1.42f,3.01f,.26f,.058f,.65f,.081f);
                    B(Brass,3.97f,3.64f+.5f*side,.06f,3.66f,.07f,.06f);
                }
                q.callboard=Sign("NOW CALLING",3.97f,3.64f,.068f,3.4f,.86f,0,Lit);
                // A self-inking number press. The red handle and a half-printed ticket.
                B(Ink,-3.97f,1.19f,-.1f,.54f,.13f,.58f);
                B(Brass,-3.97f,1.39f,.1f,.39f,.4f,.11f);
                B(Red,-3.97f,1.55f,-.038f,.44f,.16f,.4f);
                B(Paper,-3.97f,1.264f,-.38f,.28f,.02f,.41f);
                B(Rust,-3.97f,1.28f,-.51f,.22f,.02f,.045f);
                B(Wood,4,1.74f,.28f,2.88f,2.24f,.22f,true);
                foreach(int a in new[]{-1,1}) B(Coal,4+a, .38f,.28f,.11f,.76f,.16f,true);
                for(int i=0;i<5;i++) for(int j=0;j<2;j++) B(i==3?Ochre:Paper,3+i*.49f,1.29f+j*.74f,.12f,.43f,.61f,.13f,false,0,i*2-4);
                for(int k=0;k<5;k++)for(int j=0;j<2;j++)
                {
                    float x=3+k*.49f,y=1.29f+j*.74f;
                    B(Ink,x,y+.17f,.043f,.24f,.039f,.026f);
                    for(int row=0;row<4;row++) B(Zinc,x,y+.046f-row*.057f,.043f,.26f,.012f,.023f);
                    B(Red,x+.094f,y-.193f,.038f,.065f,.06f,.032f);
                }
                Sign("V A C A N C I E S",4,2.57f,.1f,2.6f,.23f);
                Spot("post","Examine staff notices",4,1.55f,.03f,"VACANCY. Acting clerk required. Apply yesterday. Experience of your own dismissal is desirable but can be supplied on appointment.");
                Person(4,5.52f,-6,0,4.5f);Person(3,-4.6f,4.7f,117);
            }
            else
            {
                B(Coal,0,2.04f,7.94f,11.9f,4.07f,.64f);
                for(int j=-5;j<=5;j++)
                {
                    B(Pane,j,2.32f,7.55f,.94f,2.87f,.13f);
                    for(int k=0;k<4;k++)
                    {
                        float height=random.Next(7,25)*.1f;
                        B(Zinc,j-.32f+k*.21f,.88f+height*.5f,7.44f,.19f,height,.06f);
                        for(int n=0;n<(height-.15f)/.22f;n++) B(random.Next(4)==0?Lit:Stone,j-.32f+k*.21f,1+n*.22f,7.37f,.073f,.104f,.055f);
                    }
                    B(Brass,j+.5f,2.33f,7.36f,.07f,3,.11f);
                }
                B(Wood,0,.88f,7.48f,11.6f,.16f,.76f,true);
                Sign("07    /    RECORDS",3.34f,3.76f,7.35f,4.1f,.34f);
                Spot("window","Look across the roofs",3,1.53f,7.04f,"Seven floors below, the plaza is the size of a desk blotter. From here the tram rails seem to meet. A great many orders rely on that impression.");
                Counter(true);
                RecordsClock();
                // Brass message tubes. A dispatch lamp and stacked pneumatic canisters.
                foreach(int side in new[]{-1,1})
                {
                    for(int pipe=0;pipe<3;pipe++)
                    {
                        float pole=side*(2.44f+.21f*pipe);
                        B(pipe==1?Zinc:Brass,pole,3.93f,.22f,.11f,.11f,15.7f);
                        B(pipe==1?Zinc:Brass,pole,2.42f,6.36f,.115f,3.11f,.115f);
                        for(int n=0;n<8;n++)B(Ink,pole,3.93f,n*2-7,.16f,.16f,.105f);
                        for(int n=0;n<4;n++)B(Ink,pole,3.85f-n*.81f,6.36f,.155f,.13f,.16f);
                    }
                    B(Wood,side*2.65f,.52f,6.36f,.91f,1.04f,.6f,true);
                    B(Coal,side*2.65f,1.31f,6.36f,.86f,.61f,.41f);
                    for(int n=-1;n<=1;n++)B(n==side?Lit:Red,side*2.65f+n*.22f,1.47f,6.13f,.13f,.095f,.09f);
                    Sign(side<0?"IN":"OUT",side*2.65f,1.19f,6.126f,.76f,.23f);
                }
                Desk(0,4.3f,true); Desk(4.31f,3.99f,false);Desk(-4.3f,4.29f,false);
                Desk(4.31f,-1.64f,false);
                for(int i=0;i<3;i++) Shelves(-4.83f+i*4.83f,-6.82f,i==1);
                Shelves(4.75f,.43f,false);
                Spot("ledger","Inspect Venn's ledger",4.24f,.99f,-2.17f,"Expense claim, rejected. One return ticket to the end of the line. In the margin, in Vale's hand, 'The Ministry paid for the outward journey.'");
                Spot("shelf","Open drawer B / 12",-4.65f,1.5f,-6.51f,"A whole drawer for calendars that include the abolished month. Someone has kept a small white glove in the gap between summer and winter.");
                Person(0,5.1f,5.52f,196);
                Spot("oren","Speak with Malk",5.1f,1.53f,5.49f,"Malk lowers his voice. 'When the phone rings, let it finish the first bell. Makes them think you're busy.'");
            }
        }
        static void Counter(bool office)
        {
            float x=-2.97f;
            B(Wood,x,.53f,0,3.33f,1.06f,1.14f,true);
            B(Brass,x,.21f,0,3.4f,.088f,1.2f);
            B(Chalk,x,1.08f,0,3.55f,.107f,1.33f);
            B(Coal,x,2.62f,0,3.51f,.52f,.98f);
            foreach(int s in new[]{-1,1}) B(Brass,x+s*1.63f,1.84f,-.49f,.078f,1.62f,.078f);
            Sign(office?"I.  VALE      /      SUPERVISOR":"01      /      CHECK   IN",x,2.61f,-.533f,3.19f,.33f);
            B(Paper,x+.4f,1.165f,0,.61f,.067f,.39f);
            B(Red,x+.39f,1.21f,-.1f,.18f,.026f,.12f);
            B(Lamp,x,2.34f,0,2.88f,.07f,.31f);
            Person(office?1:0,x+.34f,.93f,180);
            B(Coal,x+.34f,.37f,1,.63f,.74f,.75f,true);
            Sign(office?"VALE":"MALK",x,.78f,-.603f,1.5f,.25f);
            foreach(int a in new[]{-1,1}) B(Brass,x+a*.95f, .78f,-.594f,.055f,.372f,.063f);
            LightAt(x,2.16f,-.24f,4,3);
            Spot(office?"vale":"check",office?"Speak with Irena Vale":"Check in with Oren Malk",x+.37f,1.58f,-.44f);
        }
        static void Shelves(float x,float z,bool gap)
        {
            if(gap)return;
            B(Wood,x,1.41f,z,2.94f,2.82f,.68f,true);
            for(int j=0;j<5;j++)for(int i=0;i<10;i++)
            {
                float a=x-1.31f+.29f*i,b=.36f+.52f*j;
                B(random.Next(3)==0?Rust:Green,a,b,z+.24f,.24f,.44f,.31f);
                B(Paper,a,b+.046f,z+.409f,.12f,.13f,.023f);
            }
        }
        static void Desk(float x,float z,bool yours)
        {
            B(Wood,x,.81f,z,2.72f,.15f,1.31f,true);
            if(!yours)
            {
                B(Wood,x,.49f,z-1.21f,.72f,.14f,.61f,true);
                B(Green,x,.91f,z-1.48f,.71f,.72f,.086f,true);
                foreach(int s in new[]{-1,1}) foreach(int t in new[]{-1,1})
                    B(Coal,x+.28f*s,.25f,z-1.21f+.22f*t,.056f,.5f,.056f);
            }
            foreach(int s in new[]{-1,1}) B(Coal,x+1.03f*s,.37f,z,.46f,.74f,1.21f,true);
            B(Green,x,.91f,z,1.46f,.051f,1);
            B(Chalk,x,1.38f,z+.14f,1.05f,.84f,.81f);
            B(Ink,x,1.4f,z-.286f,.92f,.69f,.085f);
            B(yours?Mint:Pane,x,1.4f,z-.338f,.8f,.55f,.046f);
            if(yours)q.readout=Sign("DESK   04\nINSERT   BADGE",x,1.4f,z-.37f,.72f,.39f,0,Ink);
            B(Chalk,x,.97f,z-.48f,.88f,.092f,.29f);
            for(int i=-5;i<=5;i++)for(int j=0;j<3;j++) B(Zinc,x+i*.074f,1.032f,z-.57f+j*.074f,.066f,.035f,.059f);
            B(Paper,x-.93f,.95f,z,.58f,.14f,.7f);
            B(Red,x-.94f,1.026f,z,.12f,.024f,.65f);
            B(Brass,x+.93f,1.21f,z,.064f,.67f,.064f); B(Brass,x+.93f,.93f,z,.36f,.08f,.36f);
            B(Green,x+.93f,1.55f,z,.5f,.19f,.42f);
            B(Lamp,x+.93f,1.43f,z,.42f,.066f,.33f);
            LightAt(x+.86f,1.33f,z-.21f,2.62f,1.94f);
            if(!yours)return;
            q.folders=new GameObject[8];
            for(int i=0;i<8;i++)
            {
                var leaf=q.folders[i]=Child(q.transform,"In tray "+i,new Vector3(x-.93f,1.067f+i*.052f,z));
                leaf.transform.localRotation=Quaternion.Euler(0,((i*5)%7-3)*2,0);
                Solid(leaf.transform,"Folio",Vector3.zero,new Vector3(.62f,.044f,.66f),i%3==1?Ochre:Paper);
                Solid(leaf.transform,"Tab",new Vector3((i%3-1)*.18f,0,-.345f),new Vector3(.14f,.039f,.069f),i%2==0?Red:Green);
            }
            B(Ink,x+.94f,.983f,z-.459f,.35f,.17f,.29f);
            B(Brass,x+.94f,1.1f,z-.459f,.23f,.07f,.19f);
            B(Red,x+.94f,1.18f,z-.459f,.091f,.138f,.091f);
            B(Red,x+.94f,1.264f,z-.459f,.21f,.08f,.152f);
            for(int n=0;n<8;n++)B(Zinc,x+.46f,1.13f+n*.072f,z-.34f,.045f,.023f,.049f);
            Spot("desk","Use terminal 04",x,1.38f,z-.37f);
            B(Coal,x,2.68f,z,.96f,.5f,.15f);Sign("0 4",x,2.68f,z-.097f,.82f,.36f);
            B(Brass,x,3.54f,z,.034f,1.47f,.034f);
        }
        static void RecordsClock()
        {
            // Both hands advance on a signed command, never on wall time.
            const float x=-1.78f,y=3.32f,z=7.25f;
            B(Brass,x,y,z,1.65f,1.66f,.17f);
            B(Coal,x,y,z-.086f,1.55f,1.56f,.06f);
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                B(i%3==0?Lit:Paper,x+.633f*Mathf.Sin(a),y+.633f*Mathf.Cos(a),z-.131f,.052f,.12f,.035f,false,0,-i*30);
            }
            q.hour=Child(q.transform,"Hours",new Vector3(x,y,z-.165f)).transform;
            q.minute=Child(q.transform,"Minutes",new Vector3(x,y,z-.201f)).transform;
            Solid(q.hour,"Hour hand",new Vector3(0,.176f,0),new Vector3(.074f,.371f,.038f),Lit);
            Solid(q.minute,"Minute hand",new Vector3(0,.244f,0),new Vector3(.044f,.526f,.032f),Paper);
            B(Red,x,y,z-.24f,.111f,.11f,.049f);
        }
        static void Cabin()
        {
            B(Tile,0,-.13f,0,3.9f,.26f,4,true);
            B(Coal,0,3.04f,0,3.9f,.19f,4);
            foreach(int s in new[]{-1,1})
            {
                B(Wood,1.8f*s,1.49f,0,.17f,3.08f,4,true);
                B(Brass,1.65f*s,1,0,.081f,.095f,3.81f);
                B(Zinc,0,1.49f,1.93f*s,3.7f,3.08f,.19f,true);
                B(Coal,s*.64f,1.46f,1.78f,1.27f,2.92f,.17f);
                B(Brass,s*1.31f,1.46f,1.7f,.055f,2.94f,.13f);
                B(Lit,s*1.55f,1.54f,1.69f,.084f,2.26f,.09f);
            }
            B(Lamp,0,2.91f,0,1.54f,.11f,1.54f);LightAt(0,2.64f,0,5,5);
            Seal(0,1.69f,1.58f,.43f,Brass);
            q.liftFace=Sign("G    /    07",0,2.53f,1.65f,2.33f,.31f);
            for(int k=-4;k<=4;k++)
            {
                B(Brass,k*.274f,2.29f,1.646f,.031f,.071f,.045f);
                B(Zinc,k*.274f,.66f,1.628f,.069f,.5f,.034f);
            }
            B(Wood,0,.178f,1.67f,3.51f,.29f,.097f);
            B(Brass,0,2.79f,1.67f,3.04f,.06f,.064f);
            Sign("CAPACITY    6    /    OR ONE CABINET",0,1.055f,1.623f,2.12f,.135f);
            Spot("ride","Open lift doors",0,1.61f,1.56f);
        }
    }
}
