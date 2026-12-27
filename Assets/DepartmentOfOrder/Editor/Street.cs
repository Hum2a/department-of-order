using UnityEngine;
using UnityEngine.Rendering;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        static void Street(int ward=1)
        {
            q.street=true;
            q.sun=Child(q.transform,"Three o'clock",Vector3.zero).AddComponent<Light>();
            q.sun.type=LightType.Directional;q.sun.color=new Color(1,.86f,.69f);
            q.sun.shadows=LightShadows.Soft;q.sun.transform.rotation=Quaternion.Euler(32,34,0);
            if(ward!=1) q.rain=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(Root+"Rain.mat");
            else {
            var rain=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            rain.SetFloat("_Surface",1);rain.SetFloat("_ZWrite",0);rain.SetFloat("_SrcBlend",5);rain.SetFloat("_DstBlend",10);
            rain.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");rain.renderQueue=3000;
            q.rain=Keep(rain,"Rain.mat");
            }
            B(Tile,0,-.21f,-3,28,.4f,30,true);
            B(Coal,0,1,-17,23,2,.6f,true);
            B(Stone,0,2,10,23,4,1,true);
            // The avenue
            for(int j=-8;j<5;j++) for(int i=-5;i<5;i++)
                B(ward==5?(i%2==0?Stone:Chalk):ward==6?(j%2==0?Zinc:Coal):random.Next(8)==0?Zinc:Tile,2*i+1,-.063f,2*j,1.986f,.126f,1.986f);
            foreach(int s in new[]{-1,1})
            {
                for(int a=-1;a<=1;a+=2) B(Zinc,s*5.15f,.012f,-7+a*.82f,10.3f,.034f,.085f);
                for(int j=0;j<24;j++)
                {
                    B(Brass,s*2.85f,.013f,j-15,.06f,.025f,.69f);
                    if(j%3==0) B(Chalk,s*2.62f,.013f,j-15,.31f,.022f,.09f);
                }
                for(int k=0;k<4;k++) B(Zinc,s*6.6f,k*.11f,7.85f+k*.43f,7,.16f,.45f,true);
                for(int i=0;i<12;i++)
                {
                    float z=random.Next(-17,25);
                    float h=random.Next(15,42);
                    B(Zinc,s*random.Next(16,33),h/2,z,5,h,6);
                    B(Stone,s*random.Next(6,24),h/2,random.Next(28,50),6,h,7);
                }
                B(Stone,12*s,5,-3,4,10,31,true);
                if(ward==5)Lantern(s);else if(ward==6)Foundry(s);
                else for(int i=0;i<5;i++) Shop(s,-14+i*5.4f,i);
                foreach(int z in new[]{-11,-3,4})
                {
                    float x=s*5.2f;
                    B(Coal,x,2.23f,z,.13f,4.46f,.13f,true);
                    B(Brass,x,.47f,z,.25f,.94f,.25f);
                    B(Coal,x-s*.51f,4.43f,z,1.19f,.14f,.26f);
                    B(Lamp,x-s*.88f,4.34f,z,.5f,.06f,.19f);
                    LightAt(x-s*.9f,4.1f,z,6,5);
                    B(ward==5?Green:ward==6?Rust:Red,x+s*.58f,3.12f,z,1.02f,2.33f,.06f);
                    B(Brass,x+s*.58f,2,z-.04f,1.04f,.095f,.04f);
                    Seal(x+s*.58f,3.62f,z-.068f,.32f,Paper);
                    Sign("V E Y R",x+s*.58f,2.62f,z-.06f,.87f,.2f);
                }
                for(int j=-1;j<2;j++)
                {
                    float z=1.8f+j*.16f;
                    B(Wood,7*s,.52f,z,2,.09f,.13f,j==0);
                    B(Wood,7*s,.85f+j*.14f,2,2,.11f,.09f);
                }
                foreach(int i in new[]{-1,1}) B(Coal,7*s+i*.76f,.26f,1.82f,.11f,.52f,.39f,true);
                if(ward!=6)Person(s==1?2:4,s*4.98f,-5.29f,0,6.9f);
                if(ward==1)Person(s==1?3:0,s*7,-4.2f,180,10);
                if(s>0)Person(4,1.82f,-5.18f,0,2.36f);
            }
            if(ward==1)for(int i=0;i<3;i++)
            {
                B(Coal,0,5.36f,-7+i*.47f,22,.025f,.025f);
                B(Coal,0,5.41f,-8+i*8,22,.027f,.027f);
            }
            if(ward==5)Garlands();else if(ward==6)Gantry();else Finale();
            // Ministry: narrow ribs carry the eye up past a broad, dry portico.
            if(ward==1){
            B(Stone,0,15,15,14,30,10);
            B(Zinc,0,30.7f,15,12,1.4f,9);
            B(Coal,0,32,15,3,2,2);
            B(Brass,0,35,15,.12f,7,.12f); B(Scarlet,0,38.5f,15,.23f,.3f,.23f);
            for(int i=-6;i<=6;i++)
            {
                B(Chalk,i*1.08f,17.65f,9.7f,.34f,23.7f,1.25f);
                if(i==6)continue;
                for(int j=0;j<10;j++)
                    B(random.Next(6)==0?Lit:Pane,i*1.08f+.54f,7.6f+j*2.22f,9.83f,.8f,1.88f,.39f);
            }
            B(Coal,0,12.3f,8.76f,4,12,.63f);
            B(Red,0,12.5f,8.37f,3.52f,11.5f,.15f);
            Seal(0,15.6f,8.23f,1.32f,Lamp);
            for(int i=-1;i<=1;i++)B(Brass,i*.44f,10.46f,8.24f,.09f,5.5f,.09f);
            }else Annex(ward);
            B(Stone,0,5.69f,8.18f,19.8f,1.55f,5.72f);
            B(Coal,0,5.63f,5.26f,18.8f,1.05f,.21f);
            Sign(ward==5?"L A N T E R N      /      M A R K E T":ward==6?"I R O N    R I N G     /     0 7":"M I N I S T R Y    O F    C I V I C    C O N T I N U I T Y",0,5.62f,5.135f,15,.69f);
            B(Brass,0,5.01f,5.22f,19.67f,.082f,.19f);
            B(Coal,0,2.4f,9.1f,20,4.8f,1,true);
            foreach(int s in new[]{-1,1})
            {
                for(int j=0;j<3;j++)
                {
                    float x=s*(3.4f+2.71f*j);
                    B(Chalk,x,2.43f,6.78f,.89f,4.92f,1.5f,true);
                    B(Brass,x,.43f,6.78f,.97f,.86f,1.59f);
                    B(Lit,x,4.51f,5.99f,.57f,.086f,.09f);
                }
                B(Brass,s*1.99f,1.88f,8.38f,.12f,3.76f,.45f);
                B(Pane,s*.94f,1.65f,8.42f,1.81f,3.3f,.27f);
                B(Brass,s*.22f,1.32f,8.22f,.062f,.71f,.13f);
                B(Lit,s*2.36f,2.2f,8.21f,.11f,2.6f,.1f);
                LightAt(s*1.74f,3.94f,7.27f,5,6);
            }
            Sign(ward==1?"01    /    ENTRANCE":"MINISTRY    /    ENTRY",0,3.8f,8.13f,3.9f,.47f);
            B(ward==5?Green:ward==6?Blue:Red,0,.019f,6.51f,4,.037f,3.99f);
            Spot("door","Enter the Ministry",0,1.65f,8.22f);
            if(ward!=1)DistrictFixture(ward);
            else {
            // Monument: one incomplete square, apparently held up by a wedge of red granite.
            B(Stone,-3, .36f,.1f,2.2f,.72f,2,true);
            B(Coal,-3,.91f,.1f,1.82f,.4f,1.7f);
            B(Brass,-3,2.21f,.1f,1.8f,1.8f,.55f,false,0,45);
            B(Coal,-3,2.21f,-.23f,1.16f,1.16f,.17f,false,0,45);
            B(Red,-3,2.21f,-.35f,.56f,.56f,.17f);
            Sign("IN  PERPETUITY",-3,.87f,-.77f,1.6f,.21f);
            Spot("stone","Read the dedication",-3,.95f,-.93f,"To all future administrations, from the last one. The dedication has been unscrewed and turned over. On the reverse someone has pencilled a price per kilo.");
            Seal(-3,2.21f,.436f,.64f,Brass);
            Sign("IN  PERPETUITY",-3,.87f,.965f,1.6f,.21f,180);
            }
            B(Coal,3.41f,1.23f,-1.6f,2.16f,2.46f,.36f,true);
            B(Brass,3.41f,2.48f,-1.6f,2.27f,.11f,.46f);
            Sign("BULLETIN     /     07",3.41f,2.15f,-1.8f,1.95f,.2f);
            Spot("ticker","Read bulletin",2.96f,1.52f,-1.6f,"The night service is guaranteed by the Office of Guarantees. A guarantee is valid for travel only when accompanied by a train.");
            // Whatever was improved this morning, posted where nobody arriving can miss it.
            foreach(int s in new[]{-1,1})B(Coal,3.35f+s*.93f,1.02f,-8.6f,.09f,2.04f,.09f);
            B(Coal,3.35f,1.36f,-8.63f,1.98f,1.26f,.13f,true);
            B(Paper,3.35f,1.26f,-8.71f,1.84f,.98f,.05f);
            B(Red,3.35f,1.86f,-8.72f,1.84f,.21f,.09f);
            Sign("PUBLIC   IMPROVEMENT",3.35f,1.86f,-8.775f,1.72f,.17f);
            q.decree=Sign("UNDER\nREVIEW",3.35f,1.27f,-8.745f,1.74f,.82f,0,Ink);
            Spot("decree","Read the public improvement",3.35f,1.45f,-8.76f);
            B(Stone,0,4,-19,26,8,4);
            for(int i=-5;i<=5;i++) B(i%3==0?Lit:Pane,i*2,4,-16.97f,1.6f,4,.19f);
            Sign(ward==5?"LANTERN   /   MARKET":ward==6?"RING   /   DEPOT":"ARCHIVE   /   TERMINUS",0,1.68f,-16.8f,9,.56f,180);
            // The pavement edition is set in type as soon as the lead ruling is made.
            B(Brass,3.41f,1.4f,-1.385f,2,1.91f,.1f);
            B(Ink,3.41f,1.4f,-1.307f,1.94f,1.84f,.08f);
            B(Red,3.41f,2.045f,-1.24f,1.93f,.43f,.067f);
            Sign("B U L L E T I N",3.41f,2.045f,-1.185f,1.77f,.274f,180,Lamp);
            q.headline=Sign("MORNING\nEDITION",3.41f,1.308f,-1.22f,1.83f,.8f,180,Lit);
            for(int i=-5;i<=5;i++)
            {
                B(i%2==0?Zinc:Brass,3.41f+i*.141f,.67f,-1.218f,.072f,.085f,.063f);
                B(Ink,3.41f+i*.148f,2.55f,-1.6f,.072f,.07f,.21f);
            }
            for(int k=-4;k<=4;k++)
            {
                B(Zinc,k*2.3f,.012f,-4.47f,1.79f,.017f,.44f);
                B(Brass,k*2.3f,.028f,-4.47f,1.67f,.018f,.068f);
                B(Stone,k*2.32f,3.85f,-16.65f,.18f,7.7f,.46f);
            }
            foreach(int s in new[]{-1,1})
            {
                B(Coal,s*5.2f,2.24f,-7,.16f,4.48f,.16f,true);
                B(Brass,s*5.2f,4.55f,-7,.34f,.36f,.34f);
                B(Coal,s*5.2f,4.97f,-7,.065f,.75f,.065f);
                for(int j=0;j<5;j++)
                {
                    B(Coal,s*9.2f,1.21f,-14+j*5.4f,.18f,2.42f,.13f);
                    B(Brass,s*9.2f,1.51f,-14.12f+j*5.4f,.11f,.41f,.059f);
                }
            }
            q.variants=new GameObject[4];
            for(int i=0;i<4;i++)
            {
                var v=q.variants[i]=Child(q.transform,((District)i).ToString(),Vector3.zero);
                var line=new[]{"SERVICE\nUNDER REVIEW","JUBILEE\nLIGHT THE SEAL","POWER CUT\nNO SERVICE","NIGHT LINE\nRESUMED"}[i];
                Sign(line,3.41f,1.35f,-1.815f,1.86f,1,0,i==2?Scarlet:Mint,v.transform);
                if(i==0) continue;
                if(i==2)
                {
                    // Clear of the stone ribs, whose faces stand at -16.42.
                    Solid(v.transform,"Emergency plate",new Vector3(0,4.38f,-16.3f),new Vector3(8.4f,2.91f,.16f),Ink);
                    Sign(line,0,4.38f,-16.19f,8,2.8f,180,Scarlet,v.transform);
                }
                if(i==2)
                {
                    for(int k=-4;k<=4;k++)
                        Solid(v.transform,"Shutter",new Vector3(k*2,1.52f,-15.96f),new Vector3(1.95f,3,.15f),Coal);
                    Sign("C L O S E D",0,1.68f,-15.86f,7,.87f,180,Scarlet,v.transform);
                    LightAt(0,2.8f,-14,7,4,true,v.transform);
                }
                if(i==1)
                {
                    // The truss and its ushers are struck overnight. Keep the amber sky.
                    v=q.pageant=Child(v.transform,"Evening procession",Vector3.zero);
                    Truss(v.transform);
                    q.pennants=new Transform[5];
                    for(int j=-2;j<=2;j++)
                    {
                        var hook=q.pennants[j+2]=Child(v.transform,"Flag pivot",new Vector3(j*3.1f,5.94f,-10)).transform;
                        Solid(hook,"Pennant",new Vector3(0,-1.9f,0),new Vector3(1.9f,3.8f,.08f),Red);
                        Solid(hook,"Weighted hem",new Vector3(0,-3.76f,0),new Vector3(1.9f,.09f,.103f),Brass);
                        Sign("V\nE\nY\nR",0,-1.9f,.065f,1.3f,3,180,Lamp,hook);
                        Sign("V\nE\nY\nR",0,-1.9f,-.065f,1.3f,3,0,Lamp,hook);
                        LightAt(j*3.1f,3,-9,5,5,false,v.transform);
                    }
                    Person(1,1,-4,180,0,v.transform);Person(2,-1,-5,160,0,v.transform);
                }
                if(i==3)
                {
                    v=q.carriage=Child(v.transform,"Departure",Vector3.zero);
                    void Tram(int m,float x,float y,float z,float w,float h,float d)
                        =>Solid(v.transform,"Night carriage",new Vector3(x,y,z),new Vector3(w,h,d),m);
                    Tram(Red,0,1.27f,-7,9,1.65f,2.32f);Tram(Coal,0,2.43f,-7,9,1.38f,2.3f);
                    Tram(Coal,0,3.53f,-7,2.12f,.45f,1.36f);
                    Tram(Zinc,0,4.44f,-7,.079f,1.79f,.079f);
                    Tram(Brass,0,5.29f,-7,1.69f,.11f,.11f);
                    Tram(Chalk,0,3.16f,-7,9.24f,.31f,2.55f);Tram(Brass,0,1.42f,-7,9.1f,.12f,2.41f);
                    for(int k=-4;k<=4;k++)
                    {
                        Tram(Lit,k,2.29f,-7,.78f,1.11f,2.34f);
                        Tram(Coal,k,.39f,-7,.51f,.73f,1.83f);
                        Tram(Brass,k,2.59f,-7,.83f,.06f,2.39f);
                        if(Mathf.Abs(k)==3)
                        {
                            Tram(Coal,k,1.65f,-7,.98f,2.7f,2.43f);
                            Tram(Pane,k,2.25f,-7,.84f,1.29f,2.53f);
                            Tram(Brass,k,1.65f,-7,.069f,2.74f,2.59f);
                        }
                    }
                    Sign("NIGHT LINE    /    04",0,1,-5.81f,4.33f,.36f,180,Lamp,v.transform);
                    var col=v.AddComponent<BoxCollider>();col.center=new Vector3(0,1.58f,-7);col.size=new Vector3(9,3.2f,2.4f);
                    LightAt(0,2,-5,6,6,false,v.transform);Person(3,3.81f,-4.9f,40,0,v.transform);
                }
            }
        }

        static void Truss(Transform p)
        {
            Solid(p,"Jubilee rig",new Vector3(0,6,-10),new Vector3(19.8f,.19f,.16f),Coal);
            Solid(p,"Jubilee header",new Vector3(0,6.96f,-10),new Vector3(15,1.85f,.17f),Red);
            Sign("F O U N D E R ' S     J U B I L E E",0,6.98f,-9.86f,13.7f,.95f,180,Lamp,p);
        }

        static void Shop(int s,float z,int i)
        {
            float x=s*9.9f;
            int color=i%2==0?Red:Green;
            float h=13+random.Next(0,6);
            B(i%2==0?Stone:Zinc,s*12,h/2,z,4.62f,h,5.37f);
            B(Chalk,x-.41f*s,3.95f,z,.85f,.42f,5.44f);
            B(Coal,x-.21f*s,1.81f,z,.46f,3.62f,5.27f,true);
            for(int k=-2;k<=2;k++)
            {
                B(k==0?Pane:Lit,x-.47f*s,1.52f,z+k*.93f,.09f,1.72f,.81f);
                B(Brass,x-.54f*s,1.62f,z+k*.93f,.12f,.069f,.89f);
                B(color,x-1.04f*s,2.79f,z+k*.99f,1.59f,.16f,.983f,false,0,s*13);
            }
            for(int k=0;k<4;k++)
            {
                B(Chalk,x-.39f*s,5+k*2.55f,z,.52f,.24f,5.29f);
                for(int j=-1;j<=1;j++)
                {
                    B(random.Next(4)==0?Lit:Pane,x-.27f*s,6.08f+k*2.55f,z+1.62f*j,.19f,1.79f,1.28f);
                    B(Zinc,x-.41f*s,6.08f+k*2.55f,z+1.62f*j,.15f,1.8f,.085f);
                }
            }
            Sign(new[]{"PAPER   /   09","BREAD","THE   PRESS","TEA   HOUSE","TRANSIT"}[i],x-.53f*s,3.4f,z,4.64f,.43f,s*90);
            if(i%2==0)LightAt(x-1.5f*s,2.21f,z,4,3);
        }
    }
}
