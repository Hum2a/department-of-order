using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    // One object for each public improvement, left standing on every later visit to its ward.
    // Three marks stay clear of the walking lanes: the left kerb, the right kerb and the far right.
    public static partial class WorldBuilder
    {
        static void Works(Book book,int area)
        {
            q.works=new GameObject[book.DayCount];
            for(int d=0;d<book.DayCount;d++)
            {
                if(book.calendar[d].area!=area)continue;
                var p=(q.works[d]=Child(q.transform,"Improvement "+(d+1),Vector3.zero)).transform;
                switch(d+1)
                {
                    case 1:Umbrellas(p,-3.3f,-8.9f);break;
                    case 2:Doorbell(p,-3.3f,-8.9f);break;
                    case 3:Pace(p,-3.3f,-8.9f);break;
                    case 4:Soup(p,3.3f,-5.2f);break;
                    case 5:Queues(p,-3.1f,2.3f);break;
                    case 6:Permits(p,3.3f,-5.2f);break;
                    case 7:Bricked(p);break;
                    case 8:Reserved(p,3.4f,4.1f);break;
                    case 9:Sunday(p,3.4f,3.9f);break;
                    case 10:Cake(p,3.3f,-5.2f);break;
                    default:throw new System.FormatException("Nothing built for improvement "+(d+1));
                }
            }
        }
        static GameObject Mass(Transform p,string name,float x,float y,float z,float w,float h,float d,int m)
        {
            var g=Solid(p,name,new Vector3(x,y,z),new Vector3(w,h,d),m);g.AddComponent<BoxCollider>();return g;
        }
        static GameObject Bit(Transform p,float x,float y,float z,float w,float h,float d,int m,float yaw=0,float roll=0,float pitch=0)
        {
            var g=Solid(p,"Fitting",new Vector3(x,y,z),new Vector3(w,h,d),m);
            g.transform.localRotation=Quaternion.Euler(pitch,yaw,roll);return g;
        }
        // An unseen barrier for something the clerk could otherwise walk through.
        static void Block(Transform p,float x,float z,float w,float d)
        {
            var c=new GameObject("Barrier").AddComponent<BoxCollider>();c.transform.SetParent(p,false);
            c.center=new Vector3(x,.6f,z);c.size=new Vector3(w,1.2f,d);
        }
        // A framed board that reads the same on the way in and on the way home.
        static void Board(Transform p,string line,float x,float y,float z,float w,float h,int face,int ink)
        {
            Mass(p,"Board",x,y,z,w,h,.09f,face);
            Bit(p,x,y+h/2+.03f,z,w+.08f,.06f,.13f,Brass);Bit(p,x,y-h/2-.03f,z,w+.08f,.06f,.13f,Brass);
            Sign(line,x,y,z-.055f,w-.12f,h-.1f,0,ink,p);Sign(line,x,y,z+.055f,w-.12f,h-.1f,180,ink,p);
        }

        // Day 1. A bar at shoulder height with the umbrellas parked underneath it.
        static void Umbrellas(Transform p,float x,float z)
        {
            Block(p,x,z,2,.5f);
            foreach(int s in new[]{-1,1})Mass(p,"Gauge post",x+s*1.18f,1.02f,z,.1f,2.04f,.1f,Coal);
            Bit(p,x,1.42f,z,2.3f,.07f,.09f,Scarlet);
            for(int k=-4;k<=4;k++)Bit(p,x+k*.26f,1.42f,z,.09f,.1f,.11f,Paper);
            Board(p,"sign.umbrellas-no-higher-than",x,1.79f,z,2.24f,.44f,Red,Lamp);
            for(int k=-1;k<=1;k++)
            {
                float a=x+k*.74f;int cloth=k==0?Ochre:k<0?Blue:Green;
                Bit(p,a,.52f,z,.035f,.96f,.035f,Wood);
                Bit(p,a,.86f,z,.5f,.05f,.5f,cloth,45);Bit(p,a,.92f,z,.35f,.06f,.35f,cloth,45);
                Bit(p,a,.98f,z,.18f,.06f,.18f,cloth,45);Bit(p,a,1.05f,z,.03f,.1f,.03f,Brass);
                Bit(p,a+.05f,.05f,z,.13f,.035f,.035f,Wood);
            }
        }
        // Day 2. One bell, four horns, four verses.
        static void Doorbell(Transform p,float x,float z)
        {
            Mass(p,"Bell post",x,.84f,z,.62f,1.68f,.44f,Wood);
            Bit(p,x,.1f,z,.8f,.2f,.6f,Coal);Bit(p,x,1.7f,z,.74f,.08f,.56f,Brass);
            Bit(p,x,1.28f,z-.24f,.36f,.36f,.06f,Brass,0,45);Bit(p,x,1.28f,z-.29f,.17f,.17f,.07f,Scarlet);
            Sign("sign.ring-once",x,.92f,z-.226f,.54f,.13f,0,Lamp,p);
            foreach(int s in new[]{-1,1})for(int k=0;k<2;k++)
            {
                float y=2.02f+k*.42f;
                Bit(p,x+s*.16f,y,z,.3f,.1f,.1f,Coal);Bit(p,x+s*.39f,y,z,.2f,.22f,.22f,Brass);Bit(p,x+s*.56f,y,z,.16f,.36f,.36f,Brass);
                Bit(p,x+s*.647f,y,z,.02f,.27f,.27f,Ink);
            }
            Bit(p,x,2.16f,z,.08f,.9f,.08f,Coal);
            Board(p,"sign.please-stand-for-all",x,2.88f,z,2.1f,.46f,Blue,Lamp);
        }
        // Day 3. The legal walking speed, posted and painted on the ground.
        static void Pace(Transform p,float x,float z)
        {
            Mass(p,"Limit post",x,.4f,z,.11f,.8f,.11f,Coal);Bit(p,x,1.72f,z,.11f,.26f,.11f,Coal);
            Bit(p,x,2.32f,z,.98f,.98f,.05f,Scarlet,0,45);Bit(p,x,2.32f,z,.98f,.98f,.052f,Scarlet);
            Bit(p,x,2.32f,z,.76f,.76f,.08f,Paper);
            Sign("sign.1",x,2.33f,z-.05f,.6f,.68f,0,Ink,p);Sign("sign.1",x,2.33f,z+.05f,.6f,.68f,180,Ink,p);
            Board(p,"sign.pace-a-second-do",x,1.2f,z,1.62f,.72f,Ink,Lamp);
            for(int k=0;k<5;k++)Bit(p,0,.018f,z+1.4f+k*.62f,3.2f,.02f,.17f,k%2==0?Ochre:Paper);
        }
        // Day 4. A municipal pot with a guard rail and a thermometer that stops early.
        static void Soup(Transform p,float x,float z)
        {
            Mass(p,"Counter",x,.44f,z,1.62f,.88f,.78f,Wood);Bit(p,x,.91f,z,1.72f,.07f,.88f,Zinc);
            Bit(p,x-.3f,1.15f,z,.66f,.42f,.56f,Coal);Bit(p,x-.3f,1.15f,z,.56f,.42f,.66f,Coal);
            Bit(p,x-.3f,1.37f,z,.5f,.03f,.5f,Ochre);Bit(p,x-.2f,1.56f,z+.05f,.04f,.5f,.04f,Brass,0,-14);
            for(int k=0;k<3;k++){Bit(p,x+.3f+k*.17f,1.0f,z-.2f,.14f,.09f,.14f,Paper);Bit(p,x+.3f+k*.17f,1.03f,z-.2f,.1f,.05f,.1f,Rust);}
            Bit(p,x+.62f,1.36f,z+.12f,.2f,.86f,.05f,Paper);Bit(p,x+.62f,1.14f,z+.1f,.06f,.32f,.05f,Scarlet);
            for(int k=0;k<6;k++)Bit(p,x+.68f,1.06f+k*.12f,z+.09f,.06f,.014f,.04f,Ink);
            Sign("sign.safely-lukewarm",x,.56f,z-.396f,1.5f,.24f,0,Lamp,p);
            foreach(int s in new[]{-1,1})Bit(p,x+s*.78f,1.5f,z+.36f,.06f,1.2f,.06f,Coal);
            Board(p,"sign.no-steam-beyond-this",x,2.22f,z+.36f,1.74f,.46f,Red,Lamp);
        }
        // Day 5. A queue, and the queue for it.
        static void Queues(Transform p,float x,float z)
        {
            Block(p,x,z+1.56f,1.16f,3.2f);
            for(int k=0;k<5;k++)
            {
                foreach(int s in new[]{-1,1})
                {
                    float a=x+s*.52f,t=z+k*.78f;
                    Bit(p,a,.5f,t,.06f,1,.06f,Brass);Bit(p,a,.03f,t,.26f,.05f,.26f,Brass,45);Bit(p,a,1.03f,t,.11f,.09f,.11f,Brass);
                    if(k<4&&k!=1){Bit(p,a,.82f,t+.2f,.045f,.045f,.4f,Red,0,0,14);Bit(p,a,.82f,t+.58f,.045f,.045f,.4f,Red,0,0,-14);}
                }
            }
            foreach(int s in new[]{-1,1})Bit(p,x+s*.52f,1.5f,z+.1f,.05f,1.05f,.05f,Coal);
            Board(p,"sign.queue-for-the-queue",x,2.1f,z+.1f,1.14f,.44f,Ink,Lamp);
            foreach(int s in new[]{-1,1})Bit(p,x+s*.52f,1.6f,z+1.66f,.05f,1.25f,.05f,Coal);
            Board(p,"sign.queue",x,2.36f,z+1.66f,1.14f,.34f,Red,Lamp);
            Person(1,x,z+.44f,0,0,p);Person(3,x,z+1.2f,0,0,p);Person(2,x,z+2.5f,0,0,p);
        }
        // Day 6. A kiosk for permits to laugh. It is shut, for reasons of tone.
        static void Permits(Transform p,float x,float z)
        {
            Mass(p,"Kiosk",x,1.1f,z,1.5f,2.2f,1.02f,Green);
            Bit(p,x,.1f,z,1.62f,.2f,1.14f,Coal);Bit(p,x,2.24f,z,1.74f,.1f,1.28f,Brass);
            Bit(p,x,1.34f,z-.5f,1.1f,.74f,.08f,Ink);Bit(p,x,.95f,z-.6f,1.22f,.06f,.3f,Wood);
            for(int k=-3;k<=3;k++)Bit(p,x+k*.15f,1.34f,z-.56f,.03f,.72f,.03f,Brass);
            Bit(p,x,1.31f,z-.585f,.86f,.3f,.02f,Red);
            Sign("sign.closed-please-be-serious",x,1.31f,z-.6f,.8f,.26f,0,Lamp,p);
            Sign("sign.forms-in-triplicate",x,.56f,z-.52f,1.1f,.36f,0,Lamp,p);
            Board(p,"sign.laughter-permits",x,2.62f,z,1.6f,.62f,Red,Lamp);
            Board(p,"sign.laugh-after-the-director",x,3.12f,z,1.6f,.24f,Ink,Lamp);
        }
        // Day 7. The right-hand balconies, by order of number nine's geraniums.
        static void Bricked(Transform p)
        {
            for(int j=1;j<4;j++)for(int n=1;n<3;n++)
            {
                float z=-14+j*5.4f,y=1.41f+2.91f*n,x=8.2f;
                Bit(p,x,y-.13f,z,.2f,2.62f,5.1f,Rust);
                for(int k=0;k<7;k++)Bit(p,x-.102f,y-1.3f+k*.37f,z,.02f,.035f,5.1f,Chalk);
                for(int k=0;k<6;k++)for(int c=-2;c<=2;c++)Bit(p,x-.102f,y-1.115f+k*.37f,z+c*1.02f+(k%2)*.5f-.25f,.018f,.335f,.035f,Chalk);
                if(n==1)
                {
                    Bit(p,x-.13f,y,z,.05f,.62f,3.1f,Paper);
                    Sign(j==2?"sign.number-nine-view-withdrawn":"sign.view-withdrawn",x-.165f,y,z,2.9f,.54f,90,Red,p);
                }
            }
            // The geraniums were allowed to stay outside, where nobody can water them.
            for(int k=-3;k<=3;k++)
            {
                Bit(p,7.96f,2.99f,-3.2f+k*.5f,.24f,.2f,.36f,Wood);Bit(p,7.96f,3.15f,-3.2f+k*.5f,.18f,.16f,.3f,Green,20);
                Bit(p,7.94f,3.27f,-3.2f+k*.5f,.14f,.12f,.16f,Scarlet,45);
            }
        }
        // Day 8. The stop has moved. The space it left is taken.
        static void Reserved(Transform p,float x,float z)
        {
            Mass(p,"Ministerial car",x,.6f,z,1.42f,.56f,3,Ink);Mass(p,"Cabin",x,1.1f,z+.2f,1.24f,.52f,1.5f,Ink);
            Bit(p,x,1.12f,z+.2f,1.27f,.34f,1.24f,Pane);Bit(p,x,1.12f,z+.2f,1.1f,.34f,1.54f,Pane);
            Bit(p,x,.42f,z,1.48f,.07f,3.06f,Brass);Bit(p,x,.66f,z-1.51f,.62f,.34f,.05f,Brass);
            foreach(int s in new[]{-1,1})
            {
                Bit(p,x+s*.52f,.7f,z-1.52f,.22f,.2f,.06f,Lit);Bit(p,x+s*.52f,.7f,z+1.52f,.2f,.12f,.05f,Scarlet);
                foreach(int e in new[]{-1,1}){Bit(p,x+s*.66f,.3f,z+e*.94f,.2f,.58f,.58f,Coal);Bit(p,x+s*.768f,.3f,z+e*.94f,.02f,.28f,.28f,Brass,0,0,45);}
                Bit(p,x+s*.6f,1.0f,z-1.36f,.025f,.4f,.025f,Brass);Bit(p,x+s*.6f,1.13f,z-1.24f,.02f,.15f,.22f,Red);
            }
            Mass(p,"Stop",x-1.12f,1.3f,z-1.5f,.06f,2.6f,.06f,Coal);
            Board(p,"sign.tram-stop-40-metres",x-1.12f,2.36f,z-1.5f,1.36f,.5f,Blue,Lamp);
            Board(p,"sign.reserved",x-1.12f,1.86f,z-1.5f,1.1f,.26f,Red,Lamp);
        }
        // Day 9. Sunday, roped off until the hours stated.
        static void Sunday(Transform p,float x,float z)
        {
            foreach(int s in new[]{-1,1})Mass(p,"Leg",x+s*.8f,1.1f,z+.5f,.08f,2.2f,.08f,Coal);
            Board(p,"sign.sunday-afternoon-now-tuesday",x,1.8f,z+.5f,1.7f,.8f,Green,Lamp);
            Block(p,x,z-.225f,1.44f,1.05f);
            // A deckchair nobody may use yet.
            foreach(int s in new[]{-1,1})
            {
                Bit(p,x+s*.3f,.46f,z-.1f,.05f,1.24f,.05f,Wood,0,0,46);Bit(p,x+s*.27f,.34f,z-.1f,.05f,.98f,.05f,Wood,0,0,-52);
            }
            for(int k=0;k<6;k++)Bit(p,x-.225f+k*.09f,.5f,z-.07f,.09f,1.02f,.02f,k%2==0?Red:Paper,0,0,46);
            for(int c=0;c<4;c++)
            {
                float a=x+(c%2==0?-.72f:.72f),t=z+(c<2?-.75f:.3f);
                Bit(p,a,.45f,t,.05f,.9f,.05f,Brass);Bit(p,a,.03f,t,.22f,.05f,.22f,Brass);
            }
            Bit(p,x,.78f,z-.75f,1.44f,.05f,.04f,Scarlet);foreach(int s in new[]{-1,1})Bit(p,x+s*.72f,.78f,z-.225f,.04f,.05f,1.05f,Scarlet);
        }
        // Day 10. One cake for everybody, addressed to one person.
        static void Cake(Transform p,float x,float z)
        {
            Mass(p,"Plinth",x,.3f,z,1.56f,.6f,1.3f,Coal);Bit(p,x,.62f,z,1.66f,.06f,1.4f,Brass);
            for(int k=0;k<3;k++)
            {
                float w=1.3f-k*.36f,y=.84f+k*.38f;
                Bit(p,x,y,z,w,.36f,w*.84f,k==1?Paper:Chalk);Bit(p,x,y+.17f,z,w+.05f,.06f,w*.84f+.05f,Red);
                for(int c=-2;c<=2;c++)Bit(p,x+c*w*.21f,y+.1f,z-w*.42f-.03f,.09f,.13f,.05f,Red);
            }
            Bit(p,x,1.99f,z,.07f,.38f,.07f,Paper);Bit(p,x,2.22f,z,.05f,.1f,.05f,Lit,45);
            Sign("sign.many-happy-returns-to",x,.31f,z-.66f,1.44f,.36f,0,Lamp,p);
            Sign("sign.and-everybody",x,.31f,z+.66f,1.44f,.24f,180,Lamp,p);
            LightAt(x,2.4f,z-.5f,2.6f,2,false,p);
        }
    }
}
