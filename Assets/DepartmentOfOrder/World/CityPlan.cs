using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // What each saved choice does to the street, as plain shapes, words, people and barriers.
    // Nothing here touches the scene, so every measurement can be checked without running it.
    // Metres. A frame's near side faces whoever walks up from the terminus, as in the street itself.
    public sealed class CityPlan
    {
        public struct Part {public Vector3 at,size;public Quaternion turn;public int finish;public bool round;}
        public struct Notice {public string text;public Vector3 at;public Quaternion turn;public float wide,high;public int ink;public bool pasted;}
        public struct Figure {public int model,cloth,holds;public Vector3 at,load;public float yaw;}
        public readonly List<Part> parts=new List<Part>();
        public readonly List<Notice> notices=new List<Notice>();
        public readonly List<Figure> people=new List<Figure>();
        public readonly List<Bounds> solids=new List<Bounds>();
        // Where somebody walking past would stop and stare. For photographs.
        public Vector3 view;

        const int Stone=0,Chalk=1,Coal=2,Zinc=3,Brass=5,Red=6,Paper=7,Wood=8,
            Lit=10,Ink=12,Lamp=13,Rust=15,Ochre=16,Blue=17,Green=18,Scarlet=19;
        // Carbon pink is tinted paper. Glass is the street's own rain, tinted.
        public const int Pink=20,Glass=21;
        // Only people without a name join a crowd. The named cast have their own days.
        const int Porter=2,Conductor=3,Reader=4;

        // Every stage, answer and rank the city can show, on the first day it can be seen there.
        public static IEnumerable<AftermathPlace> Samples(Book book,AftermathBook copy,bool reacting=false)
        {
            foreach(var r in copy.consequences)
            {
                string pair="";
                foreach(var p in copy.pairs)if(p.a==r.id||p.b==r.id)pair=p.id;
                if(reacting&&pair=="")continue;
                int chosen=0;
                foreach(var c in book.cards)if(c.id==r.card)chosen=c.Day;
                int first=chosen==book.DayCount?chosen:chosen+1;
                bool answers=r.variants!=null&&r.variants.Length>0;
                var ranks=!answers&&r.label.Contains("{rank}")?new[]{"CLERK","COMMISSIONER","DIRECTOR"}:new[]{""};
                for(int i=0;i<(answers?r.variants.Length:r.stages.Length);i++)
                {
                    int day=first+(answers?0:r.stages[i].after-1);
                    while(day<book.DayCount&&book.At(day).area!=r.ward)day++;
                    foreach(string rank in ranks)
                        yield return new AftermathPlace {id=r.id,card=r.card,ward=r.ward,spot=r.spot,x=r.x,y=r.y,z=r.z,yaw=r.yaw,
                            height=r.height,crowd=r.crowd,effect=r.effect,loss=r.loss,option=answers?r.variants[i].option:r.option,
                            stage=answers?1:i+1,label=(answers?r.variants[i].label:r.label).Replace("{rank}",rank),day=day,
                            reacting=reacting,reaction=reacting?pair:""};
                }
            }
        }
        // As much as one street can ever hold: the last stage of everything, pairs included.
        public static AftermathPlace[] Fullest(IEnumerable<AftermathPlace> samples,int ward,int answer)
        {
            var last=new Dictionary<string,AftermathPlace>();
            int late=0;
            foreach(var p in samples)
            {
                if(p.ward!=ward)continue;
                late=Math.Max(late,p.day);
                // A pairing never lowers the stage, and an answer that was not asked for is the other one's.
                if(!last.TryGetValue(p.id,out var was)||p.stage>was.stage||p.stage==was.stage&&(p.option==answer||was.option!=answer))last[p.id]=p;
            }
            var all=new List<AftermathPlace>(last.Values);
            foreach(var p in all)p.day=late;
            return all.ToArray();
        }

        readonly AftermathPlace p;
        readonly Func<string,string> word;
        readonly string label;
        Vector3 origin;
        Quaternion face=Quaternion.identity;

        public CityPlan(AftermathPlace place,Func<string,string> words)
        {
            p=place;word=words;label=p.label.Replace(" / ","\n");
            switch(p.id)
            {
                case "bath":Bath();Seen(-3.1f,-3.4f);break;
                case "carbon":Carbon();Seen(1.5f,-12.4f);break;
                case "ruler":Ruler();Seen(-2.8f,-9.9f);break;
                case "desk":Desk();Seen(-1.4f,-14.6f);break;
                case "portrait":Portrait();Seen(4.9f,-1.6f);break;
                case "autograph":Autograph();Seen(2.6f,-12.8f);break;
                case "seal":Seal();Seen(-1.9f,-4.4f);break;
                case "edition":Edition();Seen(-1.3f,1.5f);break;
                case "shares":Shares();Seen(1.6f,-.2f);break;
                case "hollow":Hollow();Seen(-1.1f,.9f);break;
                case "jar":Jar();Seen(3.6f,-.5f);break;
                case "sunrise":Sunrise();Seen(-8.2f,.4f);break;
                case "title":Title();Seen(1.2f,2.2f);break;
                case "facsimile":Facsimile();Seen(-4.4f,-2.5f);break;
                case "sealed":Sealed();Seen(2,-12.6f);break;
                default:throw new FormatException("Nothing built for consequence "+p.id);
            }
        }

        void Seen(float x,float z)=>view=new Vector3(x,1.63f,z);
        void At(float x,float z,float yaw=0){origin=new Vector3(x,0,z);face=Quaternion.Euler(0,yaw,0);}
        void Put(int m,bool round,float x,float y,float z,float w,float h,float d,float yaw,float roll,float pitch)=>
            parts.Add(new Part {at=origin+face*new Vector3(x,y,z),size=new Vector3(w,h,d),turn=face*Quaternion.Euler(pitch,yaw,roll),finish=m,round=round});
        void B(int m,float x,float y,float z,float w,float h,float d,float yaw=0,float roll=0,float pitch=0)=>Put(m,false,x,y,z,w,h,d,yaw,roll,pitch);
        // A drum standing on its end, or a disc facing the reader.
        void Drum(int m,float x,float y,float z,float wide,float high,float roll=0,float pitch=0)=>Put(m,true,x,y,z,wide,high,wide,0,roll,pitch);
        void Disc(int m,float x,float y,float z,float wide,float thick)=>Put(m,true,x,y,z,wide,thick,wide,0,0,90);
        void Say(string text,float x,float y,float z,float w,float h,int ink,bool back=false,float roll=0,bool pasted=false)=>
            notices.Add(new Notice {text=text,at=origin+face*new Vector3(x,y,z),turn=face*Quaternion.Euler(0,back?180:0,roll),wide=w,high=h,ink=ink,pasted=pasted});
        // A framed board that reads the same on the way in and on the way home.
        void Board(string text,float x,float y,float z,float w,float h,int board,int ink)
        {
            B(board,x,y,z,w,h,.09f);
            B(Brass,x,y+h/2+.02f,z,w+.08f,.05f,.13f);B(Brass,x,y-h/2-.02f,z,w+.08f,.05f,.13f);
            Say(text,x,y,z-.055f,w-.12f,h-.08f,ink);Say(text,x,y,z+.055f,w-.12f,h-.08f,ink,true);
        }
        // Whatever the clerk could otherwise walk through, squared up to the street.
        void Solid(float x,float y,float z,float w,float h,float d)
        {
            var box=new Bounds(origin+face*new Vector3(x,y,z),Vector3.zero);
            foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1})foreach(int c in new[]{-1,1})
                box.Encapsulate(origin+face*new Vector3(x+a*w/2,y+b*h/2,z+c*d/2));
            solids.Add(box);
        }
        // People stand where the street says, whatever the frame.
        void Stand(int model,int cloth,float x,float z,float yaw,int holds,float w,float h,float d)=>
            people.Add(new Figure {model=model,cloth=cloth,at=new Vector3(x,0,z),yaw=yaw,holds=holds,load=new Vector3(w,h,d)});

        // Day 2. The soup queue's pavement, reclassified.
        void Bath()
        {
            At(-6.58f,-1.36f);
            bool ticket=p.reacting;
            foreach(int s in new[]{-1,1})foreach(int e in new[]{-1,1})B(Coal,s*1.1f,1.3f,e*1.05f,.09f,2.6f,.09f);
            for(int k=-4;k<=4;k++)
            {
                B(k%2==0?Red:Paper,k*.236f,1.22f,1.03f,.236f,2.1f,.05f);
                B(k%2==0?Paper:Red,-1.1f,1.1f,k*.225f,.05f,1.85f,.225f);
            }
            Board(label,0,2.35f,-1.08f,2.2f,.46f,Blue,Lamp);
            B(Brass,0,.95f,-1.02f,2.16f,.05f,.05f);
            for(int k=-2;k<=2;k++)B(k%2==0?Paper:Red,k*.42f,.72f,-1.02f,.3f,.5f,.08f);
            void Tub(float x,float z,float wide)
            {
                Drum(Zinc,x,.33f,z,wide,.62f);Drum(Brass,x,.65f,z,wide+.05f,.06f);Drum(Paper,x,.68f,z,wide-.1f,.08f);
                B(Paper,x+.12f,.77f,z,.26f,.16f,.24f,30);B(Paper,x-.13f,.75f,z+.08f,.2f,.13f,.2f,10);
            }
            Tub(-.58f,-.4f,.85f);Tub(.5f,-.4f,.85f);if(p.stage>1)Tub(.42f,.52f,.82f);
            float tall=p.stage>1?2:1.5f,top=p.stage>2?3.65f:p.stage>1?3:2.6f;const float bx=-.66f,bz=.55f;
            Drum(Coal,bx,.1f,bz,.72f,.2f);Drum(Brass,bx,.2f+tall/2,bz,.62f,tall);Drum(Brass,bx,.25f+tall,bz,.4f,.14f);
            Drum(Rust,bx,.2f+tall*.3f,bz,.66f,.07f);Drum(Rust,bx,.2f+tall*.75f,bz,.66f,.07f);
            Drum(Brass,bx,(.3f+tall+top)/2,bz,.13f,top-tall-.3f);B(Brass,bx+.13f,top,bz,.4f,.14f,.14f);
            for(int k=0;k<p.stage+1;k++)B(Chalk,bx+.42f+.13f*k,top+.12f+.26f*k,bz,.26f+.07f*k,.22f+.03f*k,.26f,k*30);
            if(p.stage>2)
            {
                for(int k=-4;k<=4;k++)
                {
                    B(k%2==0?Red:Paper,k*.26f,2.93f,-.57f,.26f,.06f,1.24f,0,0,-20);
                    B(k%2==0?Red:Paper,k*.26f,2.93f,.57f,.26f,.06f,1.24f,0,0,20);
                }
                Drum(Brass,.6f,3.1f,.5f,.11f,.9f);B(Brass,.6f,3.56f,.5f,.3f,.1f,.12f);
                B(Chalk,.72f,3.78f,.5f,.3f,.24f,.26f,20);
            }
            if(ticket)
            {
                B(Pink,-.7f,1.64f,-1.12f,.7f,.66f,.03f);Say(word("flow.shout-no-refunds"),-.7f,1.64f,-1.14f,.6f,.5f,Ink);
            }
            Solid(0,1.3f,-.02f,2.3f,2.6f,2.3f);
            // The lamp post hides the front from the tram, so the side that faces the market says it too.
            At(-6.58f,-1.36f,-90);Board(label,0,2.35f,-1.13f,2,.46f,Blue,Lamp);
            // By the seventh day nobody has lit the soup.
            if(p.stage>2){At(-3.28f,0);B(Zinc,0,1.9f,0,1.25f,.09f,1.05f,23);B(Coal,0,1.99f,0,.3f,.1f,.1f,23);}
            float first=p.stage>2?-3.1f:-3,step=p.stage>2?1.1f:p.stage>1?.8f:.56f;
            int hold=ticket?Pink:Paper;
            Stand(Porter,Blue,-6.65f,first,0,Paper,.24f,.42f,.1f);Stand(Conductor,Rust,-6.65f,first-step,0,hold,.24f,.42f,.1f);
            Stand(Reader,Wood,-6.65f,first-step*2,0,hold,.24f,.42f,.1f);
        }

        // Day 2. The notice, buried by its own copies.
        void Carbon()
        {
            At(3.35f,-8.6f);
            if(p.option==0)
            {
                B(Pink,-.05f,1.2f,-.29f,2.3f,2.2f,.05f,0,1);B(Paper,0,1.15f,-.33f,2.16f,2.1f,.02f,0,-1);
                B(Pink,.05f,1.08f,-.37f,2.24f,2,.04f,0,-1);B(Pink,-.66f,2.32f,-.29f,.8f,.2f,.05f,0,1);
                foreach(int s in new[]{-1,1}){B(Coal,s*.75f,2.06f,-.37f,.34f,.16f,.14f);B(Brass,s*.75f,2.19f,-.37f,.2f,.14f,.05f);}
                Say(label,.05f,1.42f,-.395f,1.95f,.86f,Ink);
                for(int k=0;k<5;k++)B(Ink,.05f-k*.05f,.82f-k*.13f,-.392f,1.7f-k*.1f,.035f,.01f);
            }
            else foreach(int s in new[]{-1,1})
            {
                B(Pink,s*.6f,1.12f,-.32f,1.12f,2.16f,.05f,0,s);B(Coal,s*.6f,2.14f,-.33f,.34f,.16f,.14f);B(Brass,s*.6f,2.26f,-.33f,.2f,.12f,.05f);
                Say(label,s*.6f,1.45f,-.355f,.98f,.8f,Ink,false,s);
                for(int k=0;k<5;k++)B(Ink,s*.6f,.84f-k*.13f,-.348f,.86f-k*.05f,.035f,.01f,0,s);
            }
            // Duplicates of the duplicates, all the way to the kerb.
            for(int k=0;k<9;k++)B(Pink,1.05f+.13f*k,.016f+.006f*k,-.1f-.27f*(k%4),.36f,.01f,.5f,k*41);
            Solid(0,1.17f,-.26f,2.4f,2.34f,.44f);
            Stand(Reader,Blue,4.95f,-8.55f,-108,Pink,.26f,.36f,.02f);Stand(Porter,Zinc,4.7f,-9.5f,-67,Pink,.26f,.36f,.02f);
        }

        // Day 3. It was bought to measure the shutter.
        void Ruler()
        {
            void Lay(float x,float lean)
            {
                origin=new Vector3(x,1.6f,-9.73f);face=Quaternion.Euler(0,-90,0)*Quaternion.Euler(0,0,lean);
                B(Paper,0,0,0,.46f,3.35f,.08f);
                for(int i=-8;i<=8;i++){float n=i%4==0?.2f:.11f;B(Ink,-.23f+n/2,i*.196f,-.042f,n,.04f,.02f);}
                foreach(int s in new[]{-1,1})B(Brass,0,s*1.62f,0,.5f,.11f,.12f);
                Say(label,.1f,0,-.05f,2.9f,.24f,Ink,false,90);
            }
            Lay(-7.26f,28);if(p.stage>1)Lay(-7.12f,-28);
            At(-7.26f,-9.73f,-90);Solid(0,1.58f,0,2.05f,3.16f,.5f);
            Stand(Porter,Rust,-6.3f,-8.8f,-150,Ochre,.3f,.2f,.18f);
            if(p.stage>1)Stand(Conductor,Zinc,-6.4f,-11.2f,-30,Zinc,.28f,.2f,.18f);
        }

        // Day 4. An office that can go anywhere, and has.
        void Desk()
        {
            At(-4.1f,-11.05f);
            B(Wood,0,.38f,0,1.3f,.12f,1.1f);
            foreach(int s in new[]{-1,1})foreach(int e in new[]{-1,1})
            {
                Drum(Coal,s*.62f,.2f,e*.36f,.4f,.1f,90);Drum(Brass,s*.62f,.2f,e*.36f,.16f,.13f,90);
                B(Brass,s*.6f,1.36f,e*.5f,.06f,1.88f,.06f);
            }
            for(int k=-2;k<=2;k++)
            {
                B(k%2==0?Green:Paper,k*.27f,2.33f,0,.27f,.1f,1.2f);B(k%2==0?Green:Paper,k*.27f,2.2f,-.6f,.27f,.2f,.04f);
            }
            B(Wood,0,1.2f,.5f,1.2f,1.56f,.05f);B(Green,0,.72f,-.5f,1.18f,.56f,.05f);B(Wood,0,1.02f,-.42f,1.22f,.08f,.5f);
            Drum(Ink,.3f,1.3f,-.36f,.42f,.48f);Drum(Brass,.3f,1.57f,-.36f,.3f,.08f);
            if(p.reacting)for(int k=-1;k<=1;k++)Drum(Paper,.3f+k*.08f,1.82f,-.36f,.08f,.5f,-k*12);
            else B(Chalk,.38f,1.86f,-.36f,.05f,.62f,.13f,0,-12);
            B(Paper,-.3f,1.15f,-.42f,.34f,.18f,.28f);B(Paper,-.28f,1.28f,-.42f,.3f,.08f,.26f,12);B(Red,-.3f,1.34f,-.42f,.2f,.04f,.2f,-8);
            // The sign is the roof. Later it is lit, so the queue can be seen waiting.
            B(p.stage>1?Lit:Red,0,2.64f,0,1.28f,.5f,1);
            int ink=p.stage>1?Ink:Lamp;
            Say(label,0,2.64f,-.515f,1.18f,.42f,ink);Say(label,0,2.64f,.515f,1.18f,.42f,ink,true);
            Solid(0,1.45f,0,1.4f,2.9f,1.24f);
            At(-4.1f,-11.05f,-90);Say(label,0,2.64f,-.655f,.92f,.42f,ink);
            float step=p.stage>1?.8f:.6f,first=p.stage>1?-12.3f:-12.2f;
            if(p.stage>1)
            {
                for(int j=0;j<2;j++)
                {
                    B(Wood,0,1.1f+j*.46f,-.79f,.94f,.05f,.28f);
                    for(int k=-3;k<=3;k++)B(new[]{Red,Blue,Ochre}[(k+j+6)%3],k*.125f,1.28f+j*.46f,-.79f,.1f,.3f,.2f);
                }
                foreach(int s in new[]{-1,1})B(Coal,s*.46f,1.2f,-.79f,.04f,1.2f,.28f);
                Solid(0,1.2f,-.8f,.98f,1.3f,.3f);
                At(-4.1f,-13.1f);
                foreach(int s in new[]{-1,1})for(int k=-1;k<=1;k++)
                {
                    B(Brass,s*.5f,.47f,k*1.1f,.05f,.94f,.05f);Drum(Brass,s*.5f,.03f,k*1.1f,.24f,.05f);Drum(Brass,s*.5f,.97f,k*1.1f,.1f,.08f);
                    if(k<1){B(Red,s*.5f,.77f,k*1.1f+.28f,.045f,.045f,.56f,0,0,12);B(Red,s*.5f,.77f,k*1.1f+.82f,.045f,.045f,.56f,0,0,-12);}
                }
                Solid(0,.6f,0,1.1f,1.2f,2.3f);
            }
            Stand(Conductor,Ochre,-4.1f,first,0,Paper,.22f,.3f,.02f);Stand(Reader,Green,-4.1f,first-step,0,Paper,.22f,.3f,.02f);
            Stand(Porter,Wood,-4.1f,first-step*2,0,Paper,.22f,.3f,.02f);
        }

        // Day 5. The seat is kept for a picture of somebody.
        void Portrait()
        {
            At(7,1.8f);
            B(Paper,0,1.7f,0,1.5f,2.06f,.05f);
            foreach(int s in new[]{-1,1})
            {
                B(Brass,s*.79f,1.7f,0,.14f,2.2f,.14f);B(Brass,0,1.7f+s*1.03f,0,1.72f,.14f,.15f);
                foreach(int e in new[]{-1,1})B(Ochre,s*.79f,1.7f+e*1.03f,-.01f,.2f,.2f,.18f,0,45);
            }
            if(p.reacting)
            {
                B(Blue,0,1.7f,-.03f,1.46f,1.98f,.02f);B(Stone,0,1.02f,-.045f,.92f,.3f,.02f);B(Coal,0,1.24f,-.045f,.74f,.17f,.02f);
                B(Brass,0,1.8f,-.045f,.66f,.66f,.02f,0,45);B(Coal,0,1.8f,-.06f,.43f,.43f,.02f,0,45);B(Red,0,1.8f,-.075f,.21f,.21f,.02f);
            }
            foreach(int s in new[]{-1,1})
            {
                foreach(float z in new[]{-.64f,.56f}){B(Brass,s*1.08f,.46f,z,.05f,.92f,.05f);Drum(Brass,s*1.08f,.03f,z,.24f,.05f);Drum(Brass,s*1.08f,.95f,z,.1f,.08f);}
                B(Red,s*1.08f,.76f,-.34f,.045f,.045f,.62f,0,0,12);B(Red,s*1.08f,.76f,.26f,.045f,.045f,.62f,0,0,-12);
                B(Red,s*.54f,.86f,-.64f,1.08f,.045f,.045f,0,s*7);
            }
            Board(label,0,.53f,-.66f,1.5f,.44f,Red,Lamp);
            Solid(0,.6f,-.04f,2.3f,1.2f,1.4f);Solid(0,1.7f,0,1.76f,2.3f,.3f);
            Stand(Reader,Rust,8.5f,1.25f,-65,Paper,.18f,.24f,.02f);
        }

        // Day 5. Blank paper, by the inch.
        void Autograph()
        {
            At(5.55f,-8.9f);
            B(Wood,0,.15f,0,1.7f,.3f,1.2f);B(Coal,0,.4f,.1f,1.62f,.2f,.9f);
            B(Paper,0,1.5f,.1f,1.5f,1.94f,.05f);
            foreach(int s in new[]{-1,1}){B(Brass,s*.79f,1.5f,.1f,.1f,2,.12f);B(Ochre,s*.79f,2.5f,.09f,.18f,.18f,.15f,0,45);}
            B(Brass,0,2.5f,.1f,1.68f,.1f,.12f);B(Brass,0,.54f,.1f,1.68f,.1f,.12f);
            if(p.reacting)
            {
                B(Ochre,0,1.5f,.065f,1.46f,1.86f,.02f);B(Scarlet,0,2.17f,.052f,1.46f,.5f,.02f);
                Disc(Lit,0,1.35f,.035f,.84f,.02f);
                for(int k=-2;k<=2;k++){float a=k*30*Mathf.Deg2Rad;B(Lamp,.62f*Mathf.Sin(a),1.35f+.62f*Mathf.Cos(a),.035f,.06f,.26f,.02f,0,-k*30);}
                B(Blue,0,1.02f,.015f,1.46f,.68f,.02f);
                for(int k=0;k<4;k++)B(Ink,.48f+(k%2)*.05f,1.26f-k*.09f,0,.32f,.025f,.01f,0,k*7-9);
            }
            // A quill for somebody four metres tall.
            Drum(Ink,.94f,.16f,-.3f,.24f,.32f);Drum(Brass,.94f,.33f,-.3f,.17f,.05f);Drum(Paper,.95f,1.4f,-.3f,.045f,2.2f,-1);
            B(Chalk,.9f,1.95f,-.3f,.13f,1.05f,.025f,0,5);B(Chalk,1.01f,1.9f,-.3f,.13f,1.1f,.025f,0,-6);
            B(Ochre,0,.4f,-.37f,1.6f,.13f,.03f);
            for(int k=-7;k<=7;k++)B(Ink,k*.105f,.4f,-.39f,.02f,k%7==0?.12f:.07f,.01f);
            Board(label,0,.62f,-.57f,1.66f,.5f,Red,Lamp);
            if(p.stage>1)
            {
                foreach(int s in new[]{-1,1})
                {
                    B(Coal,s*.93f,1.6f,.34f,.07f,3.2f,.07f);
                    for(int k=0;k<12;k++)B(k%2==0?Paper:Red,s*.93f,.7f+k*.17f,.29f,.1f,.17f,.03f);
                }
                Board(label,0,2.92f,.3f,2,.6f,Red,Lamp);
            }
            if(p.stage>2)
            {
                // A little deeper than the frame, or its back and the glass share a face and flicker.
                B(Glass,0,1.5f,-.02f,1.78f,2.12f,.39f);
                foreach(int s in new[]{-1,1}){B(Brass,s*.89f,1.5f,-.2f,.05f,2.14f,.05f);B(Brass,0,1.5f+s*1.05f,-.2f,1.8f,.05f,.05f);}
                B(Scarlet,0,1.68f,-.25f,1.86f,.44f,.03f,0,12);Say(word("sign.sold"),0,1.68f,-.275f,1.5f,.38f,Ink,false,12);
            }
            Solid(.09f,p.stage>1?1.6f:1.3f,.02f,2.06f,p.stage>1?3.2f:2.6f,1.3f);
            Stand(Porter,Green,5.75f,p.stage>1?-10.3f:-10.2f,0,Paper,.2f,.24f,.02f);
            Stand(Conductor,Wood,5.75f,p.stage>1?-11.6f:-10.8f,0,Brass,.16f,.16f,.04f);
        }

        // Day 6. The seal is safe from use. So is the bell.
        void Seal()
        {
            // The wheel already stands three and a half metres, so the case has to be taller than it.
            At(-3.28f,0);
            foreach(int s in new[]{-1,1})
            {
                foreach(int e in new[]{-1,1})B(Brass,s*1.41f,1.8f,e*.98f,.1f,3.6f,.1f);
                B(Glass,s*1.41f,1.8f,0,.03f,3.4f,1.84f);B(Brass,s*1.41f,1.2f,0,.06f,.06f,1.86f);
            }
            B(Coal,0,3.63f,0,2.96f,.1f,2.14f);B(Brass,0,1.2f,-.98f,2.72f,.06f,.06f);
            B(Glass,0,1.8f,.98f,2.7f,3.4f,.03f);
            Board(label,0,3.28f,-1.03f,2.7f,.46f,Red,Lamp);
            if(p.option==0)
            {
                B(Glass,0,2.1f,-.98f,2.7f,1.76f,.03f);
                Disc(Brass,0,2.14f,-1.06f,1.5f,.1f);Disc(Red,0,2.14f,-1.12f,1.2f,.06f);Disc(Brass,0,2.14f,-1.15f,.9f,.06f);
                B(Red,0,2.14f,-1.18f,.5f,.5f,.05f,0,45);B(Brass,0,2.14f,-1.21f,.3f,.3f,.05f);
                for(int k=0;k<12;k++){float a=k*30*Mathf.Deg2Rad;B(Coal,.675f*Mathf.Sin(a),2.14f+.675f*Mathf.Cos(a),-1.115f,.07f,.07f,.04f,0,-k*30);}
            }
            else
            {
                for(int k=-5;k<=5;k++)B(Brass,k*.25f,2.1f,-.98f,.06f,1.78f,.06f);
                foreach(int s in new[]{-1,1})for(int k=-7;k<=7;k++)
                    B(Zinc,k*.18f,2.1f+s*k*.105f,-1.06f-(s>0?.05f:0),.22f,k%2==0?.12f:.05f,k%2==0?.04f:.1f,0,s*30);
                B(Brass,.72f,1.72f,-1.2f,.5f,.44f,.14f);foreach(int s in new[]{-1,1})B(Zinc,.72f+s*.15f,2.04f,-1.2f,.07f,.26f,.07f);
                B(Zinc,.72f,2.17f,-1.2f,.37f,.07f,.07f);B(Ink,.72f,1.7f,-1.275f,.07f,.15f,.02f);
                B(Paper,-.62f,2.06f,-1.22f,1.08f,1.4f,.04f,0,4);B(Red,-.65f,1.5f,-1.245f,.98f,.12f,.02f,0,4);
                Disc(Ink,-.66f,2.62f,-1.245f,.13f,.02f);B(Red,-.68f,2.86f,-1.2f,.03f,.46f,.03f,0,4);
                Say(label,-.62f,2.06f,-1.25f,.94f,.84f,Ink,false,4);
            }
            // Open below the waist at the front, so the maker's plate can still be read under the glass.
            Solid(0,2.42f,-.05f,2.92f,2.54f,2.34f);
            if(p.reacting)
            {
                At(-5.8f,-.95f);
                foreach(int s in new[]{-1,1})B(Coal,s*.7f,.5f,.05f,.07f,1,.07f);
                B(Paper,0,.95f,0,1.8f,.4f,.05f);
                for(int k=-8;k<=8;k++)B(Ink,k*.105f,1.11f,-.026f,.025f,k%4==0?.1f:.06f,.02f);
                Say(word("sign.keep-off"),0,.9f,-.032f,1.6f,.24f,Ink);
                Solid(0,.6f,0,1.8f,1.2f,.2f);
            }
            Stand(Conductor,Rust,-5.2f,-.35f,90,Zinc,.28f,.2f,.18f);Stand(Porter,Blue,-5.3f,.45f,90,Ochre,.3f,.2f,.18f);
        }

        // Day 6. Good news, and nowhere to sit and read it.
        void Edition()
        {
            void Page(float w,float h,float y)
            {
                B(Paper,0,y,0,w,h,.05f);B(Ink,0,y+h/2-.24f,-.025f,w-.1f,.36f,.03f);
                Say(label,0,y+h/2-.24f,-.045f,w-.18f,.3f,Lamp);
            }
            if(p.option==0)
            {
                At(-5.75f,1.75f,-60);
                foreach(int s in new[]{-1,1}){B(Coal,s*.92f,1.2f,.02f,.1f,2.4f,.1f);B(Coal,s*.92f,.08f,.02f,.24f,.16f,.5f);}
                B(Wood,0,1.27f,.06f,1.76f,2.16f,.06f);Page(1.72f,2.12f,1.27f);
                B(Zinc,-.42f,1.42f,-.025f,.72f,.6f,.02f);B(Brass,-.42f,1.42f,-.037f,.3f,.3f,.02f,0,45);
                for(int k=0;k<9;k++){B(Ink,.42f,1.68f-k*.14f,-.024f,.7f,.04f,.01f);if(k>4)B(Ink,-.42f,1.68f-k*.14f,-.024f,.7f,.04f,.01f);}
                for(int k=-3;k<=3;k++)B(Brass,k*.27f,1.02f,-.16f,.05f,1.6f,.05f);
                B(Brass,0,1.82f,-.16f,1.86f,.07f,.09f);B(Brass,0,.24f,-.16f,1.86f,.07f,.09f);
                foreach(int s in new[]{-1,1})for(int k=-4;k<=4;k++)B(Zinc,k*.17f,1.02f+s*k*.13f,-.21f-(s>0?.05f:0),.2f,k%2==0?.11f:.05f,k%2==0?.04f:.09f,0,s*37);
                B(Brass,0,1,-.33f,.3f,.28f,.1f);
                Solid(0,1.2f,-.08f,1.94f,2.4f,.4f);
            }
            else
            {
                At(-6.7f,1.8f);
                int[] across={4,4,3,3,2,2,1,1},deep={3,3,3,2,2,2,2,1};
                for(int k=0;k<8;k++)for(int i=0;i<across[k];i++)for(int j=0;j<deep[k];j++)
                {
                    float x=(i-(across[k]-1)*.5f)*.49f+(k%2)*.04f,z=(j-(deep[k]-1)*.5f)*.49f,turn=(i*37+j*23+k*17)%13-6;
                    B((i+j+k)%5==0?Chalk:Paper,x,.15f+k*.3f,z,.47f,.285f,.47f,turn);B((i+k)%2==0?Red:Coal,x,.15f+k*.3f,z,.07f,.295f,.48f,turn);
                }
                At(-5.52f,1.5f,-60);Page(1.5f,1.1f,.62f);
                for(int k=0;k<4;k++)B(Ink,0,.62f-k*.12f,-.024f,1.3f,.04f,.01f);
                Solid(0,.6f,0,1.5f,1.2f,.1f);
                At(-6.7f,1.8f);Solid(0,1.2f,0,2,2.4f,1.5f);
                for(int k=0;k<6;k++)B(Paper,1.45f+(k%3)*.32f,.014f+.004f*k,-.1f+.24f*k,.34f,.01f,.46f,k*53);
            }
            Stand(Reader,Green,-4.7f,2.8f,-130,Paper,.24f,.32f,.03f);Stand(Conductor,Wood,-4,3.4f,-130,Paper,.24f,.32f,.03f);
        }

        // Day 7. No tea. Part ownership of a hole.
        void Shares()
        {
            At(6.33f,2.2f,90);
            for(int k=0;k<5;k++)B(k%2==0?Zinc:Coal,0,1.05f+.2f*k,-.84f,3.84f,.2f,.05f);
            foreach(int s in new[]{-1,1})for(int k=0;k<5;k++)B(k%2==0?Zinc:Coal,s*1.975f,1.05f+.2f*k,-.13f,.05f,.2f,1.4f);
            B(Red,0,1.55f,-.875f,3.5f,.72f,.03f);Say(label,0,1.55f,-.895f,3.3f,.58f,Lamp);
            B(Brass,0,1.08f,-.9f,.26f,.24f,.09f);
            Solid(0,1,-.16f,4.04f,2,1.5f);
            At(4.33f,3.5f);
            Drum(Coal,0,.12f,0,.62f,.24f);B(Brass,0,1.2f,0,.24f,2,.24f);B(Wood,0,2.19f,0,.5f,.26f,.5f);
            Drum(Brass,0,2.46f,0,.2f,.28f);Drum(Glass,0,2.53f,0,.44f,.42f);Drum(Brass,0,2.77f,0,.2f,.08f);
            Board(label,0,1.62f,-.16f,.96f,.6f,Red,Lamp);
            // The tape goes on. Nobody is reading it.
            foreach(int s in new[]{-1,1}){B(Paper,s*.265f,1.2f,.1f,.012f,2,.1f,0,s*1);B(Paper,s*.12f,1.02f,.265f,.1f,2.02f,.012f);}
            for(int k=0;k<12;k++)B(Paper,-.34f+.06f*k,.016f+.005f*k,-.42f-.13f*(k%5),.46f,.01f,.1f,k*47);
            for(int k=0;k<7;k++)B(Paper,.9f+(k%2)*.05f,.014f+.002f*k,-.7f-k*.42f,.1f,.01f,.46f,k%2==0?6:-6);
            if(p.reacting)for(int k=0;k<4;k++){B(Paper,-.36f,.05f+k*.07f,-.3f,.42f,.06f,.3f,k*9);B(Red,-.36f,.086f+k*.07f,-.3f,.1f,.008f,.1f,k*9);}
            Solid(0,1.4f,0,1.04f,2.8f,.62f);
            Stand(Porter,Zinc,6.8f,-.35f,0,Paper,.3f,.22f,.02f);Stand(Reader,Ochre,6.8f,-.95f,0,Paper,.3f,.22f,.02f);
            Stand(Conductor,Red,6.8f,-1.55f,0,Paper,.3f,.22f,.02f);
        }

        // Day 7. In honour of what is not there, on what used to be a bench.
        void Hollow()
        {
            At(-3.55f,3.4f);
            if(p.option==0)
            {
                for(int j=-1;j<=1;j++){B(Wood,0,.5f,j*.16f,2,.09f,.13f);B(Wood,0,.84f+j*.13f,.51f,2,.1f,.09f);}
                foreach(int s in new[]{-1,1})B(Coal,s*.88f,.24f,.02f,.1f,.48f,.39f);
                B(Coal,0,.28f,0,1.6f,.56f,.92f);B(Stone,0,.62f,0,1.72f,.12f,1);
                foreach(int s in new[]{-1,1})
                {
                    B(Brass,s*.7f,1.64f,0,.24f,1.94f,.36f);B(Rust,s*.7f,1.64f,-.19f,.1f,1.8f,.03f);
                    B(Brass,s*.5f,2.5f,0,.46f,.13f,.32f,0,s*-42);Drum(Ink,s*.13f,.685f,-.12f,.17f,.02f);B(Ink,s*.13f,.685f,-.26f,.13f,.02f,.18f);
                }
                B(Brass,0,2.72f,0,1.66f,.24f,.37f);B(Rust,0,2.9f,0,1.34f,.14f,.42f);
                B(Red,0,.29f,-.47f,1.5f,.44f,.03f);Say(label,0,.29f,-.49f,1.4f,.38f,Lamp);
                B(Red,0,.29f,.47f,1.5f,.44f,.03f);Say(label,0,.29f,.49f,1.4f,.38f,Lamp,true);
                Solid(0,1.5f,.05f,2,3,1.1f);
            }
            else
            {
                for(int k=0;k<4;k++)for(int i=0;i<4-k;i++)
                {
                    float z=(i-(3-k)*.5f)*.44f,y=.21f+.38f*k,x=((i*5+k*3)%4-1.5f)*.05f;
                    Drum((i+k)%3==0?Rust:Brass,x,y,z,.42f,1.8f,90);
                    foreach(int s in new[]{-1,1})Drum(Ink,x+s*.9f,y,z,.3f,.02f,90);
                }
                Drum(Brass,-.5f,1.62f,.12f,.2f,2.72f,5);Drum(Rust,.1f,1.5f,-.1f,.17f,2.6f,-7);Drum(Brass,.56f,1.4f,.16f,.24f,2.4f,-4);
                B(Brass,-.72f,2.94f,.12f,.4f,.2f,.2f);B(Brass,.64f,2.66f,.05f,.24f,.24f,.46f);
                for(int k=0;k<5;k++)B(k%2==0?Rust:Brass,-.8f+k*.38f,.09f,-.98f,.2f,.18f,.2f,k*31);
                B(Wood,.1f,.72f,.93f,1.9f,.1f,.13f,0,7);
                Board(label,0,.98f,-.98f,1.76f,.56f,Red,Lamp);
                Solid(0,1.5f,-.03f,2,3,2.06f);
            }
            Stand(Porter,Green,-5.06f,3.2f,180,Ochre,.26f,.2f,.16f);
        }

        // Day 8. The loading bay is closed for appreciation.
        void Jar()
        {
            At(7,-1.25f,90);
            B(Coal,0,1.3f,.42f,2.24f,2.6f,.06f);
            if(p.option==0)
            {
                B(Stone,0,.16f,0,1.7f,.32f,.66f);B(Glass,0,1.3f,0,1.3f,1.96f,.54f);
                foreach(int s in new[]{-1,1})
                {
                    foreach(int e in new[]{-1,1})B(Brass,s*.65f,1.3f,e*.27f,.06f,1.96f,.06f);
                    B(Red,s*.17f,1.88f,.02f,.24f,.78f,.04f,0,s*13);
                    B(Brass,s*1.05f,.5f,-.36f,.06f,1,.06f);
                }
                B(Brass,0,2.31f,0,1.42f,.08f,.66f);B(Glass,0,2.47f,0,.9f,.24f,.4f);B(Brass,0,2.65f,0,.34f,.14f,.24f);
                Disc(Brass,0,1.3f,-.02f,1,.1f);Disc(Ochre,0,1.3f,-.08f,.78f,.04f);B(Brass,0,1.3f,-.11f,.4f,.4f,.04f);B(Brass,0,1.3f,-.115f,.4f,.4f,.04f,0,45);
                B(Brass,0,.97f,-.36f,2.16f,.06f,.06f);Board(label,0,.56f,-.36f,2,.46f,Red,Lamp);
            }
            else
            {
                foreach(int s in new[]{-1,1})B(Zinc,s*1.12f,1.24f,0,.07f,2.46f,.56f);
                foreach(float y in new[]{.08f,1.25f,2.4f})B(Zinc,0,y,0,2.3f,.07f,.6f);
                for(int j=0;j<2;j++)for(int i=0;i<4;i++)
                {
                    float x=-.81f+i*.54f,y=.12f+j*1.17f;
                    Drum(Glass,x,y+.42f,0,.48f,.82f);Drum(Zinc,x,y+.88f,0,.36f,.09f);Drum(Brass,x,y+.01f,0,.49f,.03f);B(Paper,x,y+.42f,-.25f,.22f,.18f,.01f);
                }
                Board(label,0,2.63f,-.2f,2.2f,.38f,Red,Lamp);
            }
            Solid(0,1.35f,.02f,2.3f,2.7f,.88f);
            Stand(Reader,Rust,5.75f,.35f,143,Glass,.16f,.26f,.16f);Stand(Porter,Zinc,5.75f,.95f,180,Glass,.16f,.26f,.16f);
            Stand(Conductor,Blue,5.75f,1.55f,180,p.option==0?Brass:Glass,.16f,.2f,.16f);
        }

        // Day 9. Dawn, delivered flat. By the tenth day there are two.
        void Sunrise()
        {
            At(-6.11f,5.72f);
            void Dawn(float low,float high,float sun,float ray)
            {
                float mid=(low+high)/2,tall=high-low,band=(high-sun)/3;
                B(Wood,0,mid,0,3.04f,tall,.06f);
                for(int k=0;k<3;k++)B(new[]{Ochre,Scarlet,Red}[k],0,sun+(k+.5f)*band,-.035f,2.96f,band,.03f);
                Disc(Lit,0,sun,-.07f,ray*1.3f,.03f);
                for(int k=-3;k<=3;k++){float a=k*24*Mathf.Deg2Rad;B(Lamp,ray*Mathf.Sin(a),sun+ray*Mathf.Cos(a),-.06f,.09f,ray*.5f,.02f,0,-k*24);}
                B(Blue,0,(low+sun)/2,-.095f,2.96f,sun-low,.03f);
                for(int k=0;k<5;k++)B(Paper,-1.1f+k*.52f,sun-.1f-(k%2)*.13f,-.115f,.4f,.035f,.02f);
                foreach(int s in new[]{-1,1}){B(Brass,s*1.54f,mid,-.05f,.12f,tall+.12f,.16f);B(Brass,0,mid+s*(tall/2+.02f),-.05f,3.2f,.1f,.17f);}
            }
            Dawn(.14f,3.2f,1.3f,1.1f);
            // A stretch lower than the first. The Ministry's own name hangs above it and has to stay readable.
            if(p.stage>1)Dawn(3.4f,4.76f,3.78f,.62f);
            Board(label,0,2.98f,-.19f,2.7f,.44f,Red,Lamp);
            float reach=p.stage>1?-1.25f:-.72f;
            foreach(int s in new[]{-1,1})
            {
                foreach(float x in new[]{1.67f,1.9f})foreach(float z in new[]{-.16f,reach})Drum(Zinc,s*x,1.7f,z,.06f,3.4f);
                foreach(float y in new[]{1.05f,2.2f})B(Wood,s*1.78f,y,(reach-.16f)/2,.34f,.06f,.16f-reach+.1f);
                B(Zinc,s*1.92f,1.7f,(reach-.16f)/2,.04f,.04f,2.2f,0,0,p.stage>1?-60:-72);
            }
            for(int k=0;k<8;k++)B(Wood,-1.78f,.35f+k*.36f,reach-.05f,.3f,.045f,.045f);
            float line=p.stage>1?-1.45f:-1.05f;
            foreach(int s in new[]{-1,1}){B(Coal,-.2f+s*.95f,.45f,line,.07f,.9f,.07f,0,s*8);B(Coal,-.2f+s*.95f,.45f,line,.07f,.9f,.07f,0,s*-8);}
            for(int k=-4;k<=4;k++)B(k%2==0?Red:Paper,-.2f+k*.27f,.9f,line-.05f,.27f,.2f,.05f);
            Solid(0,1.7f,(reach-.1f)/2,3.9f,3.4f,.2f-reach);Solid(-.2f,.6f,line,2.44f,1.2f,.2f);
            if(p.stage>1){Stand(Porter,Paper,-7.75f,3.85f,180,Scarlet,.1f,.4f,.04f);Stand(Conductor,Paper,-4.3f,4.05f,180,Ochre,.1f,.4f,.04f);}
            else {Stand(Porter,Paper,-7.4f,4.3f,180,Scarlet,.1f,.4f,.04f);Stand(Conductor,Paper,-4.4f,4.5f,180,Ochre,.1f,.4f,.04f);}
        }

        // Day 10. Your rank, at the largest size the pier would take.
        void Title()
        {
            At(6.11f,5.72f);
            B(Ink,0,2.05f,0,2.9f,3.6f,.08f);
            foreach(int s in new[]{-1,1}){B(Brass,s*1.46f,2.05f,-.02f,.1f,3.7f,.14f);B(Brass,0,2.05f+s*1.8f,-.02f,3.02f,.1f,.15f);B(Brass,0,3.13f+s*.58f,-.05f,2.7f,.05f,.04f);}
            // High enough to be read over the deckchair notice, which got here a day earlier and is lower paid.
            Say(label,0,3.13f,-.05f,2.6f,1.02f,Lamp,false,0,true);
            for(int i=1;i<=3;i++)foreach(int s in new[]{-1,1})
            {
                float a=.115f*i;B(Red,s*a,1.52f,-.05f,.035f,2*a,.04f);B(Red,0,1.52f+s*a,-.05f,2*a+.035f,.035f,.04f);
            }
            for(int k=-5;k<=5;k++)B(k%2==0?Red:Paper,k*.25f,.86f,-.05f,.25f,.34f,.03f);
            // Held down so that it cannot be moved. The rank can.
            B(Coal,0,.17f,-.33f,2.7f,.34f,.58f);
            foreach(int s in new[]{-1,1}){Drum(Brass,s*1.02f,.44f,-.33f,.42f,.2f);Drum(Coal,s*1.02f,.58f,-.33f,.14f,.1f);}
            B(Coal,0,.42f,-.42f,.46f,.22f,.26f,0,0,-30);B(Lit,0,.5f,-.3f,.36f,.06f,.16f,0,0,-30);
            Solid(0,1.96f,-.28f,3.04f,3.92f,.74f);
            Stand(Conductor,Zinc,7.3f,4.5f,-90,Paper,.2f,.26f,.02f);
        }

        // Day 10. The copy was finished first.
        void Facsimile()
        {
            At(-6.7f,.1f);
            B(Stone,0,.36f,0,2.2f,.72f,2);B(Coal,0,.91f,0,1.82f,.4f,1.7f);
            B(Brass,0,2.21f,0,1.8f,1.8f,.55f,0,45);B(Coal,0,2.21f,-.33f,1.16f,1.16f,.17f,0,45);B(Red,0,2.21f,-.45f,.56f,.56f,.17f);
            Disc(Brass,0,2.21f,.3f,.9f,.06f);Disc(Red,0,2.21f,.34f,.6f,.04f);
            foreach(int s in new[]{-1,1}){B(Red,0,.36f,s*1.02f,2.06f,.56f,.05f);Say(label,0,.36f,s*1.05f,1.96f,.5f,Lamp,s>0);}
            B(Pink,.62f,1.32f,-.9f,.52f,.62f,.02f,0,-6);for(int k=0;k<4;k++)B(Ink,.62f,1.46f-k*.09f,-.915f,.36f,.025f,.01f,0,-6);
            Solid(0,1.75f,0,2.24f,3.5f,2.1f);
            Stand(Reader,Blue,-8.1f,-1.3f,40,Paper,.22f,.3f,.02f);Stand(Porter,Wood,-7.7f,-2,30,Paper,.22f,.3f,.02f);
        }

        // Day 10, that same evening. Filed, and that is the end of it.
        void Sealed()
        {
            At(3.35f,-8.6f);
            foreach(int s in new[]{-1,1}){B(Coal,s*1.1f,1.5f,-.12f,.14f,3,.52f);B(Rust,s*1.1f,.07f,-.12f,.34f,.14f,.66f);}
            B(Coal,0,2.92f,-.12f,2.36f,.16f,.56f);
            foreach(int s in new[]{-1,1})
            {
                float z=-.12f+s*.2f;
                for(int k=0;k<13;k++)B(k%2==0?Zinc:Coal,0,.17f+.21f*k,z,2.08f,.21f,.06f);
                Disc(Brass,0,1.82f,z+s*.08f,1.24f,.1f);Disc(Red,0,1.82f,z+s*.14f,.96f,.05f);Disc(Brass,0,1.82f,z+s*.17f,.68f,.05f);
                B(Red,0,1.82f,z+s*.2f,.36f,.36f,.05f,0,45);Drum(Zinc,0,1.82f,z+s*.23f,.16f,.1f,0,90);
                B(Red,0,.68f,z+s*.05f,1.96f,.64f,.05f);Say(label,0,.68f,z+s*.08f,1.84f,.54f,Lamp,s>0);
            }
            Solid(0,1.5f,-.12f,2.4f,3,.66f);
        }
    }
}
