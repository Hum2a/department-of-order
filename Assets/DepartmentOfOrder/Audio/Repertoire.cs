using System;
using System.Collections.Generic;

namespace Veyr
{
    // One entry in the band's book.
    public sealed class Cue
    {
        public string id,about;
        public int layers=1;
        public float bar=4;         // Beats. Layers only come and go on a bar line.
        public float gain=1;        // Measured by tools/ScoreLab, so every cue sits at its own agreed level.
        public float level=-17.7f;  // That level, in dB.
        public bool sting;
        public Func<int,Band> write;
        public Band Write(int layer){var b=write(layer);b.gain=gain;return b;}
    }

    // The rest of the book. The same tune is in most of these, wearing something else.
    public static partial class Score
    {
        public static readonly Cue[] Book=
        {
            new Cue{id="title",write=Title,gain=0.858f,level=-21.7f,about="Strut in D minor. The Ministry Regrets, with typewriters."},
            new Cue{id="archive",write=Archive,gain=1.635f,bar=3,level=-19.5f,about="Slow waltz for organ and wire. Archive Quarter."},
            new Cue{id="lantern",write=Lantern,gain=0.986f,level=-19.5f,about="Market beguine in F for wood and pipe. Lantern Ward."},
            new Cue{id="iron",write=Iron,gain=0.908f,bar=3.5f,level=-19f,about="Seven-eight stomp in G for girders and low brass. Iron Ring."},
            new Cue{id="office",write=Desk,gain=1.532f,level=-21.5f,about="After-hours electric piano. Every floor of the Ministry."},
            new Cue{id="lift",write=Lift,gain=0.899f,level=-21.5f,about="Lift music. It is what it says."},
            new Cue{id="tube",write=Tube,gain=0.998f,layers=4,level=-19.5f,about="Runaway bass. Layers follow the run and the queue."},
            new Cue{id="air",write=Air,gain=0.973f,layers=4,level=-19.5f,about="Radio dance band, twelve-bar blues in B flat. Layers follow clean cuts and complaints."},
            new Cue{id="window",write=Window,gain=0.920f,layers=4,level=-19.5f,about="Tango in A minor for squeezebox and stamp. Layers follow refusals and mistakes."},
            new Cue{id="sable",write=Sable,gain=1.358f,level=-19.5f,about="Gavotte in G. The Director's own tune, by his own request."},
            new Cue{id="Ascension",write=Ascension,gain=1.348f,level=-17f,about="Anthem in D major that goes up a key because it can."},
            new Cue{id="Consolidation",write=Consolidation,gain=1.025f,level=-19f,about="Machine music. The paperwork goes on for ever."},
            new Cue{id="Betrayal",write=Betrayal,gain=1.599f,level=-20.5f,about="One muted trumpet, one bass, nobody else in the room."},
            new Cue{id="Collapse",write=Collapse,gain=1.501f,level=-20.5f,about="The tune on a musical box that is running down."},
            new Cue{id="credits",write=Credits,gain=0.926f,level=-19.5f,about="Fast polka. Everybody leaves at once."},
            new Cue{id="promotion",write=Promotion,gain=1.725f,sting=true,level=-17f,about="Fanfare."},
            new Cue{id="demotion",write=Demotion,gain=1.907f,sting=true,level=-18f,about="The same fanfare, going downstairs."},
            new Cue{id="morning",write=Morning,gain=1.423f,sting=true,level=-20f,about="Day begins."},
            new Cue{id="evening",write=Evening,gain=2.122f,sting=true,level=-20f,about="Day ends."},
            new Cue{id="perfect",write=Perfect,gain=2.268f,sting=true,level=-17f,about="A commended duty."},
            new Cue{id="disaster",write=Disaster,gain=1.804f,sting=true,level=-17f,about="A duty that went badly."},
        };
        public static Cue Find(string id)=>Array.Find(Book,c=>c.id==id);

        // ---- Harmony ----
        static readonly Dictionary<string,int[]> kinds=new Dictionary<string,int[]>
        {
            {"",new[]{0,4,7}},{"m",new[]{0,3,7}},{"6",new[]{0,4,7,9}},{"m6",new[]{0,3,7,9}},{"7",new[]{0,4,7,10}},{"m7",new[]{0,3,7,10}},
            {"maj7",new[]{0,4,7,11}},{"m9",new[]{0,3,7,10,14}},{"7b9",new[]{0,4,7,10,13}},{"m7b5",new[]{0,3,6,10}}
        };
        struct Harmony {public int root;public int[] steps;}
        static Harmony Read(string name)
        {
            int cut=name.Length>1&&(name[1]=='b'||name[1]=='#')?2:1;
            return new Harmony{root=Band.Pitch(name.Substring(0,cut)+"0")%12,steps=kinds[name.Substring(cut)]};
        }
        // The nearest of that note at or above a floor.
        static int Above(int note,int floor)=>floor+(((note-floor)%12)+12)%12;
        static string At(string song,int bar){var all=song.Split(new[]{' ','|'},StringSplitOptions.RemoveEmptyEntries);return all[bar%all.Length];}
        // Chords in close order from a floor. "0:.5 1.5:.5" is where in the bar, and for how long.
        static void Comp(Band b,Voicing v,float at,int bars,float bar,string song,string rhythm,int floor,float loud,int shift=0)
        {
            var hits=rhythm.Split(' ');
            for(int i=0;i<bars;i++)
            {
                var c=Read(At(song,i));int skip=c.steps.Length>3?1:0,n=c.steps.Length-skip;
                foreach(string hit in hits)
                {
                    int colon=hit.IndexOf(':');float when=Band.Number(hit.Substring(0,colon)),length=Band.Number(hit.Substring(colon+1));
                    for(int k=0;k<n;k++)b.Note(v,at+i*bar+when,length,Above(c.root+c.steps[k+skip],floor)+(c.steps[k+skip]>11?12:0)+shift,loud*(float)Math.Pow(n,-.6),(k-(n-1)*.5f)*.16f);
                }
            }
        }
        // A bass figure. Steps are semitones from the root, or T and F for the chord's own third and fifth.
        static void Walk(Band b,Voicing v,float at,int bars,float bar,string song,string figure,int floor,float loud,int shift=0)
        {
            var steps=figure.Split(' ');
            for(int i=0;i<bars;i++)
            {
                var c=Read(At(song,i));int root=Above(c.root,floor);
                foreach(string step in steps)
                {
                    var p=step.Split(':');int up=p[1]=="T"?c.steps[1]:p[1]=="F"?c.steps[2]:p[1]=="N"?Above(Read(At(song,i+1)).root,floor)-1-root:int.Parse(p[1]);
                    b.Note(v,at+i*bar+Band.Number(p[0]),Band.Number(p[2]),root+up+shift,loud);
                }
            }
        }

        // ---- The streets ----
        // Archive Quarter. The city's oldest forms, dancing very slowly with one another.
        static Band Archive(int layer)
        {
            const string first=
                "A4:1 D5:1 E5:1 | F5:2 E5:1 | E5:2 C#5:1 | A4:3 | A4:1 D5:1 F5:1 | A5:2 F#5:1 | G5:2 F5:1 | D5:3 |"+
                "Bb5:1 G5:1 E5:1 | A5:1 G5:1 C#5:1 | F5:2 E5:1 | D5:3 | Bb4:1 D5:1 E5:1 | G5:1 E5:1 C#5:1 | D5:3 | r:3";
            const string second=
                "C5:2 D5:1 | E5:1 G5:1 Bb5:1 | A5:3 | C5:1 F5:1 A5:1 | D6:2 Bb5:1 | A5:2 F5:1 | G5:1 Bb5:1 D5:1 | C#5:3 |"+
                "D5:1 F5:1 A5:1 | G5:2 D5:1 | E5:1 G5:1 C5:1 | F5:3 | D5:1 F5:1 Bb5:1 | G5:2 E5:1 | A5:1 G5:1 E5:1 | C#5:2 r:1";
            const string under="r:3 | A4:2 A4:1 | G4:2 G4:1 | E4:3 | r:3 | F#4:2 A4:1 | Bb4:2 A4:1 | Bb4:3 | D5:1 Bb4:1 G4:1 | C#5:1 Bb4:1 G4:1 | A4:2 G4:1 | F4:3 | G4:3 | A4:3 | F4:3 | r:3";
            const string a="Dm Dm A7 A7 Dm D7 Gm Gm Em7b5 A7 Dm Bb Em7b5 A7 Dm A7",c="F C7 F F Bb F Gm A7 Dm Gm C7 F Bb Em7b5 A7 A7";
            var b=new Band(92,144);
            for(int part=0;part<3;part++)
            {
                float t=part*48;string song=part==1?c:a;
                Walk(b,Voicing.Bass,t,16,3,song,"0:0:2.4",31,.75f);
                Comp(b,part==1?Voicing.Wire:Voicing.Organ,t,16,3,song,"1:.5 2:.5",57,part==1?.62f:.55f);
                for(int bar=0;bar<16;bar++)
                {
                    b.Brush(t+bar*3+1,.6f);b.Brush(t+bar*3+2,.45f);
                    if(part>0&&bar%2==1)b.Type(t+bar*3+2.5f,.5f);
                }
                if(part>0)for(int bar=0;bar<16;bar+=2)b.Kick(t+bar*3,.55f);
                if(part==0){b.Play(Voicing.Organ,t,first,1.1f,.1f);b.Bell(t,"D4",.7f);b.Bell(t+24,"G3",.6f);}
                if(part==1){b.Play(Voicing.Celesta,t,second,.9f,-.1f,12);b.Play(Voicing.Muted,t,second,.62f,-.2f);b.Bell(t,"F4",.6f);}
                if(part==2){b.Play(Voicing.Muted,t,first,.95f);b.Play(Voicing.Organ,t,under,.9f,-.2f);b.Play(Voicing.Celesta,t+24,"Bb5:1 G5:1 E5:1 | A5:1 G5:1 C#5:1 | F5:2 E5:1 | D5:3",.5f,.3f,12);b.Bell(t+42,"D4",.8f);b.Ding(t+45,.8f);}
            }
            return b;
        }
        // Lantern Ward. Everything is for sale and nothing has a receipt.
        static Band Lantern(int layer)
        {
            const string first=
                "C5:1 F5:.75 G5:.25 A5:1.5 G5:.5 | G5:.5 r:.5 E5:.5 F5:.5 C5:2 | D5:1 G5:.75 A5:.25 Bb5:1.5 A5:.5 | Bb5:.5 A5:.5 G5:.5 E5:.5 C5:2 |"+
                "C6:1.5 A5:.5 E5:1 A5:1 | C6:.5 B5:.5 A5:.5 F#5:.5 D5:2 | Bb5:1.5 G5:.5 D5:1 G5:1 | E5:.5 G5:.5 Bb5:.5 D6:.5 C6:1 r:1";
            const string second=
                "D5:.5 F5:.5 A5:1 r:.5 A5:.5 F5:1 | D5:3 r:1 | C5:.5 E5:.5 G5:1 r:.5 G5:.5 E5:1 | F#5:1 A5:1 C6:1 A5:1 |"+
                "Bb5:1.5 A5:.5 G5:1 D5:1 | E5:1 G5:.5 Bb5:.5 D6:1 C6:1 | A5:1.5 F5:.5 C5:2 | r:2 E5:.5 G5:.5 Bb5:1";
            const string a="Fmaj7 Fmaj7 Gm7 C7 Am7 D7 Gm7 C7",c="Bbmaj7 Bbmaj7 Am7 D7 Gm7 C7 Fmaj7 C7";
            var b=new Band(126,192);
            for(int part=0;part<6;part++)
            {
                float t=part*32;string song=part==3?c:a;bool rest=part==4;
                Walk(b,Voicing.Bass,t,8,4,song,"0:0:1.3 1.5:F:.4 2:F:1.2 3.5:0:.4",29,.85f);
                Comp(b,Voicing.Piano,t,8,4,song,rest?"0:3":"0:.4 1.5:.4 3:.4",57,.6f);
                for(int k=0;k<32;k++)
                {
                    b.Brush(t+k,k%2==0?.5f:.8f);b.Brush(t+k+.5f,.55f);
                    if(k%4==0)b.Kick(t+k,.5f);if(k%4==2)b.Kick(t+k,.38f);
                }
                foreach(float hit in new[]{0,1.5f,3,5,6.5f})for(int k=0;k<4;k++)b.Cup(t+k*8+hit,.9f);
                if(part==0)b.Play(Voicing.Wood,t,first,.95f);
                if(part==1){b.Play(Voicing.Wood,t,first,.85f);b.Play(Voicing.Wood,t,first,.4f,-.5f,-12);}
                if(part==2){b.Play(Voicing.Pipe,t,first,1.1f,0,12);b.Play(Voicing.Wood,t,"A4:.5 C5:.5 F5:.5 C5:.5 A4:.5 C5:.5 E5:.5 C5:.5 | A4:.5 C5:.5 E5:.5 C5:.5 A4:.5 C5:.5 E5:.5 C5:.5 | Bb4:.5 D5:.5 F5:.5 D5:.5 Bb4:.5 D5:.5 F5:.5 D5:.5 | Bb4:.5 C5:.5 E5:.5 C5:.5 Bb4:.5 C5:.5 E5:.5 C5:.5 | C5:.5 E5:.5 G5:.5 E5:.5 C5:.5 E5:.5 G5:.5 E5:.5 | C5:.5 D5:.5 F#5:.5 D5:.5 C5:.5 D5:.5 F#5:.5 D5:.5 | Bb4:.5 D5:.5 F5:.5 D5:.5 Bb4:.5 D5:.5 F5:.5 D5:.5 | Bb4:.5 C5:.5 E5:.5 G5:.5 Bb5:.5 G5:.5 E5:.5 C5:.5",.42f);}
                if(part==3){b.Play(Voicing.Pipe,t,second,1);b.Play(Voicing.Vibes,t,second,.55f,.2f);}
                // Somebody is haggling.
                if(rest){b.Play(Voicing.Wood,t,"r:2 A5:.25 A5:.25 G5:.5 r:1 | r:2 F5:.25 F5:.25 E5:.5 r:1 | r:2 Bb5:.25 Bb5:.25 A5:.5 r:1 | r:1 C6:.25 C6:.25 Bb5:.5 r:1 G5:.5 r:.5",.8f);b.Play(Voicing.Wood,t+16,"r:2 E5:.25 E5:.25 D5:.5 r:1 | r:2 F#5:.25 F#5:.25 E5:.5 r:1 | r:1 G5:.25 A5:.25 Bb5:.5 r:1 D6!:1 | r:2 C6:.25 r:.25 C6:.25 r:.25 C6!:.5 r:.5",.9f);b.Ding(t+27.5f,1.2f);}
                if(part==5){b.Play(Voicing.Wood,t,first,.8f);b.Play(Voicing.Pipe,t,first,.8f,0,12);b.Play(Voicing.Muted,t,"r:3 F4+A4:.5 r:.5 | r:3 E4+G4:.5 r:.5 | r:3 G4+Bb4:.5 r:.5 | r:3 G4+Bb4:.5 r:.5 | r:3 G4+C5:.5 r:.5 | r:3 F#4+C5:.5 r:.5 | r:3 F4+Bb4:.5 r:.5 | r:2 E4+Bb4:.5 r:.5 E4+Bb4!:.5 r:.5",.75f);}
            }
            return b;
        }
        // Iron Ring. Seven beats to the bar, because the eighth was cut.
        static Band Iron(int layer)
        {
            const string first=
                "D4:1 G4:.5 Ab4:.5 Bb4:1.5 | Ab4:1 G4:1 F4:1.5 | D4:1 G4:.5 Ab4:.5 Bb4:1 D5:.5 | C5:2 r:1.5 |"+
                "Eb5:1 C5:1 G4:1.5 | D5:1 Bb4:1 G4:1.5 | Ab4:.5 Bb4:.5 C5:1 Ab4:1.5 | G4:2 r:1.5";
            const string second="G4:3.5 | Bb4:2 C5:1.5 | D5:3.5 | C5:2 A4:1.5 | C5:3.5 | Eb5:2 D5:1.5 | C5:2 Ab4:1.5 | G4:3.5";
            const string a="Gm Fm Gm F Cm Gm Ab Gm",c="Gm Gm Gm F Cm Cm Ab Gm";
            var b=new Band(128,210);float t=0;
            void Works(float at,int bars,string song,float loud,bool bass)
            {
                if(bass)Walk(b,Voicing.Bass,at,bars,3.5f,song,"0:0:.4 .5:0:.4 1:12:.4 1.5:0:.4 2:10:.4 2.5:12:.4 3:7:.4",28,loud);
                for(int i=0;i<bars;i++)
                {
                    float s=at+i*3.5f;
                    b.Kick(s,1.1f*loud);b.Kick(s+2,.9f*loud);if(i%2==1)b.Kick(s+3,.6f*loud);
                    b.Clang(s+1,loud);b.Clang(s+3,.7f*loud,410,-.3f);if(i%4==3)b.Clang(s+2.5f,.8f*loud,520,.1f);
                    for(int k=0;k<7;k++)b.Type(s+k*.5f,k==0||k==4?1:.5f);
                }
            }
            Works(0,4,"Gm",.9f,true);b.Boom(0,"G1",1);
            t=14;Works(t,8,a,1,true);b.Play(Voicing.Low,t,first,1.15f);
            t=42;Works(t,8,a,1,true);b.Play(Voicing.Brass,t,first,.8f);b.Play(Voicing.Low,t,first,.8f,0,-12);
            // The furnace is being asked to economise.
            t=70;Works(t,8,"Gm",.55f,false);
            for(int i=0;i<8;i++){b.Boom(t+i*3.5f,i%4==3?"Ab1":"G1",.8f);b.Clang(t+i*3.5f+(i%2==0?1.5f:2.5f),.9f,250+60*(i%3),i%2==0?-.5f:.5f);}
            t=98;Works(t,8,c,.8f,true);b.Play(Voicing.Organ,t,second,1.4f);b.Play(Voicing.Choir,t,second,1,0,-12);
            t=126;Works(t,8,c,.9f,true);b.Play(Voicing.Choir,t,second,1.1f);b.Play(Voicing.Brass,t,second,.45f,0,-12);Comp(b,Voicing.Organ,t,8,3.5f,c,"1:.4 3:.4",55,.7f);
            t=154;Works(t,8,a,1.05f,true);b.Play(Voicing.Brass,t,first,.85f);Comp(b,Voicing.Muted,t,8,3.5f,a,"1:.3 3:.3",58,.6f);
            t=182;Works(t,8,a,1.05f,true);b.Play(Voicing.Low,t,first,1.2f);b.Play(Voicing.Brass,t,second,.6f,.2f);b.Bell(t,"G3",1);b.Boom(t,"G1",1);
            return b;
        }

        // ---- Indoors ----
        // The office. Room to read, and to reconsider having read it.
        static Band Desk(int layer)
        {
            const string first=
                "r:1 A4:.5 D5:.5 E5:.5 F5:1.5 | r:4 | r:1 Bb4:.5 D5:.5 F5:1 D5:1 | C#5:2 r:2 |"+
                "r:1 A4:.5 D5:.5 F5:.5 A5:1.5 | r:4 | r:1 G5:1 Bb4:1 D5:1 | C#5:1.5 E5:.5 r:2";
            const string second=
                "C5:1 E5:1 A5:2 | r:2 F5:.5 D5:1.5 | r:1 E5:.5 G5:.5 Bb5:2 | A5:1 G5:.5 E5:.5 C#5:2 |"+
                "r:1 D5:.5 F5:.5 A5:1 C6:1 | B5:3 r:1 | A5:1 F5:1 D5:2 | C#5:2 r:2";
            const string a="Dm9 Dm9 Gm7 A7b9 Dm9 Bbmaj7 Em7b5 A7b9",c="Fmaj7 Bbmaj7 Em7b5 A7b9 Dm9 G7 Bbmaj7 A7b9";
            var b=new Band(76,128,.3f);
            for(int part=0;part<4;part++)
            {
                float t=part*32;string song=part==2?c:a;
                Walk(b,Voicing.Bass,t,8,4,song,part==0?"0:0:2.6":"0:0:1.4 2:F:1 3.5:N:.4",31,.7f);
                Comp(b,Voicing.Piano,t,8,4,song,part%2==0?"0:3.2":"0:1.4 2.5:1.2",55,.85f);
                for(int bar=0;bar<8;bar++)
                {
                    b.Brush(t+bar*4+1,.6f);b.Brush(t+bar*4+3,.7f);b.Brush(t+bar*4+2.5f,.3f);
                    if(part>0)b.Kick(t+bar*4,.35f);
                    // A typist two rooms away.
                    if(bar%4==2)for(int k=0;k<5;k++)b.Type(t+bar*4+2+k*.25f,.3f,.7f);
                }
                if(part==1)b.Play(Voicing.Muted,t,first,.6f);
                if(part==2)b.Play(Voicing.Vibes,t,second,1);
                if(part==3){b.Play(Voicing.Vibes,t,"r:4 | r:2 F5:.5 E5:1.5 | r:4 | r:2 Bb5:.5 A5:1.5 | r:4 | r:2 D5:.5 F5:1.5 | r:4 | r:1 E5:.5 G5:.5 C#6:2",.8f);b.Ding(t+30,.35f);}
            }
            return b;
        }
        static Band Lift(int layer)
        {
            const string song="Fmaj7 Dm7 Gm7 C7";
            var b=new Band(112,32,.1f);
            Walk(b,Voicing.Bass,0,8,4,song,"0:0:1.3 1.5:F:.4 2:F:1.2 3.5:0:.4",29,.7f);
            Comp(b,Voicing.Piano,0,8,4,song,"0:.5 1.5:.5 3:.5",57,.7f);
            b.Play(Voicing.Vibes,0,"A5:1.5 C6:.5 A5:1 F5:1 | F5:1.5 A5:.5 F5:1 D5:1 | Bb5:1.5 A5:.5 G5:1 F5:1 | E5:3 r:1 | A5:1.5 C6:.5 D6:1 C6:1 | A5:1 F5:1 D5:1 F5:1 | G5:1 Bb5:1 A5:1 G5:1 | F5:3 r:1",1.1f);
            b.Play(Voicing.Pipe,16,"C6:4 | A5:4 | Bb5:4 | G5:2 E5:1 r:1",.5f);
            for(int k=0;k<32;k++){b.Brush(k,.5f);b.Brush(k+.5f,.35f);if(k%8==0||k%8==3||k%8==6)b.Cup(k,.6f);}
            b.Ding(28,.6f,.3f,1568);
            return b;
        }
        // The Director. He asked for something modest and then for more of it.
        static Band Sable(int layer)
        {
            const string tune=
                "D5:1 G5:.75 A5:.25 B5:1.5 A5:.5 | A5:.25 B5:.25 A5:.25 G5:.25 F#5:.5 G5:.5 A5:2 | D5:1 G5:.75 A5:.25 B5:1 D6:1 | C6:.5 B5:.5 A5:.5 G5:.5 F#5:1 r:1 |"+
                "E6:1 C6:.5 B5:.5 C6:1.5 A5:.5 | D6:1 B5:.5 A5:.5 B5:1.5 G5:.5 | E5:.5 A5:.5 C6:.5 B5:.5 A5:.5 G5:.5 F#5:.5 A5:.5 | G5:.5 r:.5 D5:.25 E5:.25 F#5:.5 G5:1 r:1";
            const string song="G D7 G D7 Am G D7 G";
            var b=new Band(98,64);
            for(int part=0;part<2;part++)
            {
                float t=part*32;
                Walk(b,part==0?Voicing.Bass:Voicing.Low,t,8,4,song,"0:0:.8 1:T:.8 2:F:.8 3:T:.8",31,.75f);
                Comp(b,Voicing.Wire,t,8,4,song,"1:.4 1.5:.4 3:.4",55,.6f);
                b.Play(part==0?Voicing.Wire:Voicing.Celesta,t,tune,part==0?1.1f:.8f);
                if(part==1){b.Play(Voicing.Brass,t,tune,.62f,0,-12);for(int bar=0;bar<8;bar++){b.Stamp(t+bar*4+3,.35f);b.Kick(t+bar*4,.5f);}b.Boom(t+28,"G1",.7f);}
                // Applause, budgeted.
                b.Play(Voicing.Celesta,t+31,"D6:.25 E6:.25 F#6:.25 G6:.25",.6f);b.Ding(t+30,.7f);
            }
            return b;
        }

        // ---- The other two duties ----
        // The broadcast. The house band, live, and very nearly in agreement.
        static Band Air(int layer)
        {
            const string song="Bb7 Eb7 Bb7 Bb7 Eb7 Eb7 Bb7 G7 Cm7 F7 Bb7 F7";
            const string head=
                "F5:.5 G5:.5 Bb5:1 G5:.5 F5:1 r:.5 | Db5:.5 Eb5:.5 G5:1 Eb5:.5 Db5:1 r:.5 | F5:.5 G5:.5 Bb5:1 D6:.5 Bb5:1 r:.5 | Ab5:1.5 F5:.5 D5:1 r:1 |"+
                "G5:.5 Bb5:.5 Db6:1 Bb5:.5 G5:1 r:.5 | Eb5:.5 G5:.5 Bb5:1 G5:.5 Eb5:1 r:.5 | F5:.5 G5:.5 Bb5:1 G5:.5 F5:1 r:.5 | B4:.5 D5:.5 F5:1 Ab5:.5 G5:1 r:.5 |"+
                "Eb5:.5 G5:.5 Bb5:1 G5:.5 Eb5:1 r:.5 | A4:.5 C5:.5 Eb5:1 G5:.5 F5:1 r:.5 | Bb4:.5 D5:.5 F5:.5 r:.5 Bb5!:1 r:1 | r:1 F5:.5 F5:.5 r:1 F5!:1";
            var b=new Band(176,96,.32f);
            if(layer==0)
            {
                for(int i=0;i<24;i++)Walk(b,Voicing.Bass,i*4,1,4,At(song,i),i%2==0?"0:0:.85 1:T:.85 2:F:.85 3:9:.85":"0:12:.85 1:10:.85 2:F:.85 3:T:.85",34,.85f);
                for(int k=0;k<96;k++){b.Brush(k,k%2==1?1.2f:.8f);if(k%2==1)b.Brush(k+.5f,.7f);if(k%4==0)b.Kick(k,.55f);if(k%4==3)b.Stamp(k,.3f);}
                Comp(b,Voicing.Piano,0,24,4,song,"1.5:.4 3:.4",56,.75f);
            }
            if(layer==1)
            {
                Comp(b,Voicing.Muted,0,24,4,song,"0:.3 .5:.3 2.5:.6",58,.8f);
                for(int i=0;i<24;i++){b.Stamp(i*4+1,.55f);b.Stamp(i*4+3,.6f);if(i%4==3){b.Stamp(i*4+3.5f,.45f);b.Kick(i*4+2.5f,.7f);}}
            }
            if(layer==2)
            {
                b.Play(Voicing.Brass,0,head,1);b.Play(Voicing.Brass,48,head,1);b.Play(Voicing.Brass,48,head,.5f,-.4f,-12);
                b.Play(Voicing.Pipe,48,"r:3 F6:.5 D6:.5 | r:4 | r:3 F6:.5 Ab6:.5 | F6:2 r:2 | r:3 G6:.5 Eb6:.5 | r:4 | r:3 F6:.5 D6:.5 | r:4 | r:3 Eb6:.5 G6:.5 | F6:2 r:2 | r:4 | r:4",.6f,.3f);
                b.Crash(0,.8f);b.Crash(48,1);b.Ding(44);
            }
            // The switchboard is lighting up.
            if(layer==3)for(int i=0;i<24;i++)
            {
                for(int k=0;k<4;k++)b.Note(Voicing.Celesta,i*4+k*.5f+(i%2)*2,.3f,k%2==0?90:87,.75f,i%2==0?.5f:-.5f);
                b.Note(Voicing.Low,i*4,3.5f,Above(Read(At(song,i)).root+6,34),.75f);
            }
            return b;
        }
        // The complaints window. A dance in which one partner always says no.
        static Band Window(int layer)
        {
            const string song="Am Am E7 E7 E7 E7 Am Am A7 Dm G7 C F Am E7 Am";
            const string tune=
                "E5:.75 D#5:.25 E5:.5 C5:.5 A4:1 r:1 | E5:.75 D#5:.25 E5:.5 A5:.5 C6:1 r:1 | B5:.75 A#5:.25 B5:.5 G#5:.5 E5:1 r:1 | D5:.5 F5:.5 E5:.5 D5:.5 B4:1 r:1 |"+
                "E5:.75 D#5:.25 E5:.5 G#5:.5 B5:1 r:1 | D6:.5 C6:.5 B5:.5 A5:.5 G#5:1 r:1 | A5:.75 G#5:.25 A5:.5 E5:.5 C5:1 r:1 | A4:1 r:3 |"+
                "C#5:.5 E5:.5 G5:.5 Bb5:.5 A5:2 | F5:.5 E5:.5 F5:.5 A5:.5 D5:2 | B4:.5 D5:.5 F5:.5 A5:.5 G5:2 | E5:.5 D#5:.5 E5:.5 G5:.5 C5:2 |"+
                "A5:1 G5:.5 F5:.5 C5:1 F5:1 | E5:1 D5:.5 C5:.5 A4:1 C5:1 | B4:.5 C5:.5 D5:.5 F5:.5 E5:.5 D5:.5 B4:.5 G#4:.5 | A4!:.5 r:.5 E5!:.5 r:.5 A4!:.5 r:1.5";
            var b=new Band(122,64);
            if(layer==0)
            {
                Walk(b,Voicing.Bass,0,16,4,song,"0:0:1.2 1.5:F:.4 2:12:.8 3:F:.8",28,.9f);
                Comp(b,Voicing.Piano,0,16,4,song,"0:.3 1:.3 2:.3 3:.3",57,.8f);
                // The last quaver of the bar is a stamp being raised.
                for(int i=0;i<16;i++){b.Kick(i*4,.8f);b.Kick(i*4+2,.6f);b.Stamp(i*4+3,.6f);b.Brush(i*4+3.5f,1.2f);b.Cup(i*4+1.5f,.7f);}
            }
            if(layer==1)
            {
                Comp(b,Voicing.Squeeze,0,16,4,song,"0:.35 1.5:.35 2:.35 3:.35 3.5:.35",60,.9f);
                for(int i=0;i<16;i++)for(int k=0;k<8;k++){var c=Read(At(song,i));b.Note(Voicing.Wire,i*4+k*.5f,.4f,Above(c.root+c.steps[k%3],64),.42f);}
            }
            if(layer==2){b.Play(Voicing.Squeeze,0,tune,1.6f);b.Play(Voicing.Muted,32,"C#5:.5 E5:.5 G5:.5 Bb5:.5 A5:2 | F5:.5 E5:.5 F5:.5 A5:.5 D5:2 | B4:.5 D5:.5 F5:.5 A5:.5 G5:2 | E5:.5 D#5:.5 E5:.5 G5:.5 C5:2",.6f);b.Crash(0,.6f);b.Boom(60,"A1",.8f);}
            // Somebody is about to be helped.
            if(layer==3)for(int i=0;i<16;i++){b.Boom(i*4,"A1",.8f);b.Boom(i*4+2.5f,"Bb1",.6f);b.Note(Voicing.Choir,i*4,3.8f,i%2==0?70:69,.8f);b.Note(Voicing.Choir,i*4,3.8f,64,.7f);}
            return b;
        }

        // ---- The endings ----
        static Band Ascension(int layer)
        {
            const string tune=
                "A4:1 D5:.75 E5:.25 F#5:1.5 E5:.5 | E5:.75 D5:.25 C#5:.5 D5:.5 E5:2 | A4:1 D5:.75 E5:.25 F#5:1 A5:1 | B5:1.5 A5:.5 F#5:1 r:1 |"+
                "B5:1 G5:.75 F#5:.25 G5:1.5 B5:.5 | A5:1 F#5:.5 D5:.5 A4:2 | B4:.5 C#5:.5 D5:.5 E5:.5 G5:1 F#5:.5 E5:.5 | D5!:3 r:1";
            const string song="D A7 D Bm G D A7 D";
            var b=new Band(92,64);
            for(int part=0;part<2;part++)
            {
                float t=part*32;int up=part*2;
                Walk(b,Voicing.Low,t,8,4,song,"0:0:.9 2:F:.9",31,.9f,up);Comp(b,Voicing.Choir,t,8,4,song,"0:3.8",57,1.2f,up);
                Comp(b,Voicing.Organ,t,8,4,song,"1:.5 3:.5",57,.7f,up);
                b.Play(Voicing.Brass,t,tune,part==0?.85f:1.05f,0,up);
                if(part==1){b.Play(Voicing.Brass,t,tune,.5f,-.4f,up-12);b.Play(Voicing.Pipe,t,tune,.7f,.3f,up+12);}
                for(int bar=0;bar<8;bar++)
                {
                    b.Kick(t+bar*4,.9f);b.Kick(t+bar*4+2,.7f);b.Stamp(t+bar*4+1,.6f);b.Stamp(t+bar*4+3,.7f);b.Stamp(t+bar*4+3.5f,.4f);b.Stamp(t+bar*4+3.75f,.45f);
                    if(bar%2==0)b.Bell(t+bar*4,part==0?"D4":"E4",.9f);if(part==1&&bar%2==1)b.Bell(t+bar*4,"B3",.8f,.4f);
                }
                b.Crash(t,1);b.Crash(t+16,.7f);b.Boom(t,part==0?"D2":"E2",1);b.Boom(t+28,part==0?"D2":"E2",1);
            }
            // The roll that lifts it, whether or not it needed lifting.
            for(int k=0;k<8;k++)b.Stamp(30+k*.25f,.35f+k*.07f);
            return b;
        }
        static Band Consolidation(int layer)
        {
            const string song="Dm Dm Bb Bb F F C C Dm Dm Bb Bb F F C C Gm Gm A7 A7";
            var b=new Band(132,80);
            for(int i=0;i<20;i++)
            {
                var c=Read(At(song,i));float t=i*4;int root=Above(c.root,50);
                int[] run={0,7,12,14,c.steps[1]+12,14,12,7};
                for(int k=0;k<8;k++){b.Note(Voicing.Pulse,t+k*.5f,.35f,root+run[k],k%4==0?1:.75f,k%2==0?-.25f:.25f);b.Note(Voicing.Bass,t+k*.5f,.4f,Above(c.root,29),k%2==0?.8f:.55f);}
                for(int k=0;k<4;k++){b.Kick(t+k,.8f);b.Brush(t+k+.5f,1.1f);}b.Stamp(t+1,.5f);b.Stamp(t+3,.5f);
                for(int k=0;k<16;k++)b.Type(t+k*.25f,k%4==0?.7f:.35f);
                if(i%4==3)b.Carriage(t+3.2f,.8f);if(i%4==0)b.Ding(t,.7f);
            }
            const string tune=
                "A4:2 D5:1.5 E5:.5 F5:4 | F5:1.5 D5:.5 F5:2 Bb5:4 | A5:2 G5:1.5 F5:.5 C5:4 | E5:2 D5:1.5 C5:.5 G5:4 |"+
                "A4:2 D5:1.5 E5:.5 F5:4 | F5:1.5 D5:.5 F5:2 Bb5:4 | A5:2 G5:1.5 F5:.5 C6:4 | G5:2 E5:1.5 D5:.5 C5:4 | Bb5:2 A5:1.5 G5:.5 D5:4 | C#5:2 E5:2 A5:4";
            b.Play(Voicing.Vibes,0,tune,1.1f);b.Play(Voicing.Choir,32,"D5:8 | D5:8 | C5:8 | C5:8 | D5:8 | C#5:8",.9f);
            return b;
        }
        static Band Betrayal(int layer)
        {
            const string song="Dm6 Dm6 Gm6 A7b9 Dm6 Bbmaj7 Em7b5 A7b9 Dm6 Dm6";
            var b=new Band(64,40,.25f);
            Walk(b,Voicing.Bass,0,10,4,song,"0:0:1.6 2:F:.9 3:N:.8",31,.8f);
            Comp(b,Voicing.Piano,0,10,4,song,"1:2.6",55,.42f);
            b.Play(Voicing.Muted,0,"A4:1 D5:.75 E5:.25 F5:2 | r:4 | Bb4:1 D5:.5 E5:.5 G5:2 | F5:.5 E5:1.5 C#5:2 | r:1 A4:.5 D5:.5 F5:1 A5:1 | A5:.5 G5:.5 F5:1 D5:2 | E5:1 D5:.5 Bb4:.5 G4:2 | A4:1 C#5:1 E5:1 G5:1 | F5:3 r:1 | D4:3 r:1",.95f);
            // Two banners and nobody between them.
            for(int i=1;i<10;i+=2){b.Brush(i*4+1,.5f);b.Brush(i*4+3,.5f);}
            b.Bell(4,"D3",.8f);b.Bell(36,"A3",.7f,.4f);
            return b;
        }
        static Band Collapse(int layer)
        {
            var b=new Band(84,52);float t=0,gone=0;
            foreach(string item in Tune.Split(new[]{' ','|'},StringSplitOptions.RemoveEmptyEntries))
            {
                var p=item.Split(':');float beats=Band.Number(p[1]),slow=1+gone*gone*1.3f;
                if(p[0]!="r")
                {
                    // It sags as it slows, and a few teeth have come off the comb.
                    float note=Band.Pitch(p[0].TrimEnd('!'))+12-gone*.8f;
                    if((int)(t*4)%11!=7)b.Note(Voicing.Celesta,t,1.6f,note,1-.25f*gone);
                }
                t+=beats*slow;gone+=beats/32;
            }
            for(int i=0;i<13;i++){b.Note(Voicing.Low,i*4,3.9f,i%4==3?37:38,.75f);b.Note(Voicing.Choir,i*4,4,i%2==0?57:56,.7f);b.Cup(i*4+1.3f+.4f*(i%3),.9f,860,i%2==0?.6f:-.6f);}
            b.Boom(0,"D2",.9f);b.Boom(26,"C#2",.8f);b.Bell(48,"D3",1);
            return b;
        }
        static Band Credits(int layer)
        {
            var b=new Band(164,192);
            for(int part=0;part<6;part++)
            {
                float t=part*32;bool trio=part==2||part==4;string song=trio?TrioChords:TuneChords;int up=part==4?2:0;
                for(int h=0;h<16;h++)
                {
                    var c=Chord(song,h);float s=t+h*2;
                    b.Note(Voicing.Low,s,.6f,c[0]+up+(h%2==1&&Chord(song,h-1)==c?7:0),1);b.Note(Voicing.Bass,s,.7f,(c[0]<33?c[0]+12:c[0])+up,.7f);
                    for(int k=1;k<4;k++){b.Note(Voicing.Squeeze,s+1,.35f,c[k]+up,.55f,(k-2)*.12f);if(part!=0)b.Note(Voicing.Wire,s+1.5f,.3f,c[k]+up,.35f,(k-2)*.12f);}
                    b.Kick(s,.9f);b.Stamp(s+1,.6f);b.Brush(s+.5f,.8f);b.Brush(s+1.5f,1);
                }
                if(trio){b.Play(Voicing.Squeeze,t,Trio,1.4f,0,up);b.Play(Voicing.Pipe,t,Trio,.9f,.3f,up+12);}
                else
                {
                    b.Play(part==0?Voicing.Squeeze:part==1?Voicing.Muted:Voicing.Brass,t,Tune,part==0?1.4f:1);
                    if(part==1)b.Play(Voicing.Wood,t,Tune,.7f,-.2f,12);
                    if(part>=3){b.Play(Voicing.Brass,t,Tune,.45f,-.4f,-12);b.Play(Voicing.Pipe,t,Tune,.7f,.3f,12);}
                }
                b.Crash(t,part==0?.4f:.9f);b.Ding(t+31,1.2f);if(part%2==1)b.Carriage(t+30.2f,1.2f);
                for(int k=0;k<4;k++)b.Stamp(t+30+k*.5f,.4f+.12f*k);
            }
            return b;
        }

        // ---- Stings ----
        static Band Promotion(int layer)
        {
            var b=new Band(124,8,0,false);
            b.Play(Voicing.Brass,0,"A4+F#4:.25 A4+F#4:.25 D5+A4:.5 F#5+D5:.5 A5+F#5!:2",1.1f);b.Play(Voicing.Low,0,"D3:1 A2:.5 D3:2",1);
            for(int k=0;k<6;k++)b.Stamp(k*.25f,.4f+.08f*k);b.Crash(1.5f,1.1f);b.Boom(1.5f,"D2",1);b.Bell(1.5f,"D5",1);b.Ding(3);return b;
        }
        static Band Demotion(int layer)
        {
            var b=new Band(104,8,0,false);
            b.Play(Voicing.Muted,0,"A4:.25 A4:.25 G#4:.5 G4:.5 F#4:.5 F4:2",1.2f,0,0,.98f);b.Play(Voicing.Low,0,"D3:1 C#3:1 C3:.5 A#2:1.5",1);
            b.Stamp(2,.8f);b.Boom(4,"A#1",.9f);b.Carriage(4.4f,1);return b;
        }
        static Band Morning(int layer)
        {
            var b=new Band(108,8,0,false);
            b.Play(Voicing.Celesta,0,"A4:.5 D5:.5 E5:.5 F#5:1 A5:.5 D6:2",1.2f);b.Play(Voicing.Piano,0,"D3+A3+F#4:3 G3+B3+D4:.5 D3+A3+F#4:2",1);b.Bell(0,"D4",.8f);b.Cup(3,.8f);b.Cup(3.5f,.7f);return b;
        }
        static Band Evening(int layer)
        {
            var b=new Band(84,8,0,false);
            b.Play(Voicing.Muted,0,"F5:.75 E5:.25 D5:1 A4:2.5",.7f);b.Play(Voicing.Piano,0,"D3+A3+C4+F4:2 G2+D3+Bb3+F4:1 A2+G3+C#4+E4:1 D3+A3+C4+F4:3",1);b.Bell(4,"D3",.8f);b.Brush(1,.6f);b.Brush(3,.6f);return b;
        }
        static Band Perfect(int layer)
        {
            var b=new Band(138,8,0,false);
            b.Play(Voicing.Brass,0,"D5:.25 E5:.25 F#5:.25 A5:.25 r:.25 F#5:.25 D6+A5+F#5!:2",1);b.Play(Voicing.Low,0,"D3:1 r:.5 D3:1.5",1);
            b.Stamp(0,.6f);b.Stamp(1,.7f);b.Crash(1.5f,1.1f);b.Kick(1.5f,1.2f);b.Ding(1.5f,1.5f);b.Ding(2,1.2f,.4f,2637);b.Carriage(3,1);return b;
        }
        static Band Disaster(int layer)
        {
            var b=new Band(112,8,0,false);
            b.Play(Voicing.Low,0,"D3+G#2:.5 C#3+G2:.5 C3+F#2:.5 B2+F2:2.5",1.2f);b.Play(Voicing.Muted,0,"G#4+A4:.5 G4+G#4:.5 F#4+G4:.5 F4+F#4:2",.8f);
            b.Crash(0,.8f);b.Boom(0,"D2",1);b.Boom(1.5f,"B1",1.1f);for(int k=0;k<5;k++)b.Clang(2+k*(.3f+.05f*k),.9f-.13f*k,330-22*k,k%2==0?.5f:-.5f);return b;
        }
    }
}
