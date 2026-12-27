using System;
using System.Collections.Generic;

namespace Veyr
{
    // The score of Veyr. One tune, "The Ministry Regrets", in a great many coats.
    // It climbs three steps, admires itself, and leaves a rest at the end of the line for the stamp.
    public static class Score
    {
        const string Tune=
            "A4:1 D5:.75 E5:.25 F5:1.5 E5:.5 | E5:.75 D5:.25 C#5:.5 D5:.5 E5:2 | A4:1 D5:.75 E5:.25 F5:1 A5:1 | G5:1.5 F5:.5 E5:1 r:1 |"+
            "Bb4:1 G5:.75 F5:.25 G5:1.5 Bb5:.5 | A5:1 F5:.5 D5:.5 A4:2 | Bb4:.5 B4:.5 C#5:.5 D5:.5 F5:1 E5:.5 C#5:.5 | D5!:.5 r:.5 A4:.5 r:.5 D5!:.5 r:1.5";
        // The trio. The part of the parade that goes past the good houses.
        const string Trio=
            "C5:1.5 D5:.5 C5:1 A4:1 | F5:1.5 G5:.5 F5:1 C5:1 | D5:1 F5:.5 D5:.5 Bb4:1 D5:1 | C5:3 r:1 |"+
            "Bb4:1.5 C5:.5 D5:1 G5:1 | F5:1.5 E5:.5 D5:2 | E5:1 G#4:.5 B4:.5 D5:1 E5:1 | C#5:1 E5:.5 G5:.5 A5:1 r:1";
        // Two chords to a bar.
        const string TuneChords="Dm Dm A7 A7 Dm Dm Gm A7 Gm Gm Dm Dm Bb7 A7 Dm Dm";
        const string TrioChords="F F F F Bb Bb F C7 Gm Gm Dm Dm E7 E7 A7 A7";

        static readonly Dictionary<string,int[]> chords=new Dictionary<string,int[]>
        {
            {"Dm",new[]{38,57,62,65}},{"A7",new[]{33,55,61,64}},{"Gm",new[]{31,58,62,67}},{"Bb7",new[]{34,56,62,65}},
            {"F",new[]{29,57,60,65}},{"Bb",new[]{34,58,62,65}},{"C7",new[]{36,58,60,64}},{"E7",new[]{40,56,62,64}}
        };
        static int[] Chord(string all,int half){var list=all.Split(' ');return chords[list[half%list.Length]];}

        // Oom on the beat, pah behind it.
        static void March(Band b,float at,int bars,string song,Voicing low,Voicing high,float loud)
        {
            for(int h=0;h<bars*2;h++)
            {
                var c=Chord(song,h);float t=at+h*2;
                b.Note(low,t,.7f,c[0]+(h%2==1&&Chord(song,h-1)==c?7:0),loud);
                for(int k=1;k<4;k++)b.Note(high,t+1,.34f,c[k],loud*.5f,(k-2)*.12f);
            }
        }
        // The bass with its tie loosened. It pushes into the third beat.
        static void Strut(Band b,float at,int bars,string song,float loud)
        {
            for(int h=0;h<bars*2;h++)
            {
                var c=Chord(song,h);float t=at+h*2;int root=c[0]<33?c[0]+12:c[0];
                b.Note(Voicing.Bass,t,.7f,root,loud);
                b.Note(Voicing.Bass,t+.75f,.2f,root+12,loud*.62f);
                b.Note(Voicing.Bass,t+1.5f,.42f,h%2==0?root+7:Chord(song,h+1)[0]%12+(root/12)*12-1,loud*.8f);
            }
        }
        static void Stabs(Band b,float at,int bars,string song,Voicing v,float loud)
        {
            for(int h=0;h<bars*2;h++)
            {
                var c=Chord(song,h);float t=at+h*2;
                for(int k=1;k<4;k++){b.Note(v,t+.5f,.2f,c[k],loud*.5f,(k-2)*.15f);b.Note(v,t+1.25f,.2f,c[k],loud*.42f,(k-2)*.15f);}
            }
        }
        static void Office(Band b,float at,int bars,float loud,bool full)
        {
            float[] keys={1,.45f,.7f,.5f, 0,.6f,.85f,.4f, 1,0,.75f,.55f, .3f,.8f,.6f,.9f};
            for(int bar=0;bar<bars;bar++)
            {
                float t=at+bar*4;
                for(int k=0;k<16;k++)if(keys[k]>0)b.Type(t+k*.25f,loud*keys[k]);
                if(!full)continue;
                b.Kick(t,loud);b.Kick(t+1.75f,loud*.55f);b.Kick(t+2.5f,loud*.8f);
                b.Stamp(t+1,loud*.8f);b.Stamp(t+3,loud);
                for(int k=0;k<4;k++)b.Brush(t+k+.5f,loud);
            }
        }

        // Eighty-eight bars a minute of confidence.
        public static float[] Title()
        {
            var b=new Band(108,160,.12f);float t=0;
            // Someone is typing. Someone else has noticed there is a bass.
            Office(b,t,4,.8f,false);Strut(b,t+8,2,"Dm Dm Dm A7",.8f);b.Bell(t,"D4",1);b.Bell(t+8,"A3",.8f);
            b.Play(Voicing.Muted,t+12,"r:1 A4:.5 r:.5 A4:.5 B4:.5 C#5!:.75 r:.25",.8f);b.Carriage(t+15.2f);b.Ding(t+15);
            // First time, modestly.
            t=16;Office(b,t,8,.85f,true);Strut(b,t,8,TuneChords,.95f);Stabs(b,t,8,TuneChords,Voicing.Wire,.7f);
            b.Play(Voicing.Muted,t,Tune,1);b.Ding(t+31);
            // Second time, having been congratulated.
            t=48;Office(b,t,8,1,true);Strut(b,t,8,TuneChords,1);March(b,t,8,TuneChords,Voicing.Low,Voicing.Organ,.9f);
            b.Play(Voicing.Brass,t,Tune,1);b.Play(Voicing.Brass,t,Tune,.42f,-.3f,-12);
            b.Play(Voicing.Muted,t,"r:4 | r:2 A5:.25 r:.25 G5:.25 r:.25 E5:.5 r:.5 | r:4 | r:3 A5:.25 A5:.25 A5!:.5 | r:4 | r:2 D6:.25 r:.25 C6:.25 r:.25 A5:.5 r:.5 | r:4 | r:4",.6f);
            b.Ding(t+31);b.Carriage(t+30.2f);
            // The good houses.
            t=80;Office(b,t,8,.7f,false);March(b,t,8,TrioChords,Voicing.Low,Voicing.Organ,.85f);Strut(b,t,8,TrioChords,.6f);
            b.Play(Voicing.Organ,t,Trio,1.3f,-.1f);b.Play(Voicing.Wire,t,Trio,.55f,.3f,12);
            for(int bar=0;bar<8;bar++){b.Kick(t+bar*4,.7f);b.Stamp(t+bar*4+3,.55f);}
            b.Bell(t,"F4",.9f);b.Bell(t+16,"G4",.8f);b.Bell(t+28,"A4",.9f);
            // Everybody, whether or not they were asked.
            t=112;Office(b,t,8,1.05f,true);Strut(b,t,8,TuneChords,1.05f);March(b,t,8,TuneChords,Voicing.Low,Voicing.Organ,1);
            Stabs(b,t,8,TuneChords,Voicing.Wire,.6f);
            b.Play(Voicing.Brass,t,Tune,1.08f);b.Play(Voicing.Muted,t,Tune,.5f,.35f,12);b.Play(Voicing.Brass,t,Tune,.45f,-.35f,-12);
            for(int bar=0;bar<8;bar+=2)b.Bell(t+bar*4,bar%4==0?"D4":"G4",.8f);
            b.Ding(t+31);
            // They remember themselves.
            t=144;Office(b,t,4,.75f,false);Strut(b,t,3,"Dm Dm Gm A7 Dm Dm",.85f);
            b.Play(Voicing.Muted,t,"D5:.5 r:3.5 | r:1 Bb4:.5 G4:.5 r:1 C#5:.5 r:.5 | D5:.5 r:3.5",.7f);b.Stamp(t+12,1.1f);b.Bell(t+12,"D3",1);b.Carriage(t+14.5f);b.Ding(t+15.4f);
            return b.Finish();
        }

        // The tune alone, then with its hat on. For meeting it.
        public static float[] Theme()
        {
            var b=new Band(96,68,.1f);
            b.Play(Voicing.Organ,0,Tune,1.3f);b.Stamp(31,1.1f);b.Ding(31.5f);
            Strut(b,32,8,TuneChords,.95f);March(b,32,8,TuneChords,Voicing.Low,Voicing.Organ,.9f);Office(b,32,8,.8f,true);
            b.Play(Voicing.Brass,32,Tune,1);b.Play(Voicing.Brass,32,Tune,.4f,-.3f,-12);b.Stamp(64,1.2f);b.Bell(64,"D3",1);
            return b.Finish(.13f,false);
        }

        // The pneumatic tube. A bass that has had too much coffee, and the tune in pieces.
        // Layer 0 always plays. 1 joins as the run grows, 2 when it is going very well, 3 when the tube is filling.
        public const float TubeBeats=64;
        public static float[] Tube(params float[] layers)
        {
            var b=new Band(152,TubeBeats);float On(int k)=>k<layers.Length?layers[k]:0;
            const string song="Dm Dm Dm Dm Gm Gm Dm Dm Bb7 Bb7 Gm Gm A7 A7 A7 A7";
            int[] run={0,12,0,7, 10,12,3,5, 0,12,0,7, 6,5,3,-2};
            for(int bar=0;bar<16;bar++)
            {
                float t=bar*4;var c=Chord(song,bar);int root=c[0]<33?c[0]+12:c[0];bool major=c==chords["A7"]||c==chords["Bb7"];
                if(On(0)>0)
                {
                    for(int k=0;k<8;k++){int step=run[(bar%2)*8+k];if(major&&step==3)step=4;if(major&&step==6)step=7;b.Note(Voicing.Bass,t+k*.5f,.4f,root+step,.85f*(k%2==0?1:.72f));}
                    b.Kick(t,1);b.Kick(t+1.5f,.7f);b.Kick(t+2,.9f);b.Stamp(t+1,.8f);b.Stamp(t+3,.9f);
                    for(int k=0;k<16;k++)b.Type(t+k*.25f,k%4==2?1.05f:k%2==0?.8f:.42f);
                }
                if(On(1)>0)
                {
                    foreach(float at in new[]{.5f,1.5f,2.5f,3.25f})for(int k=1;k<4;k++)b.Note(Voicing.Organ,t+at,.22f,c[k]+(bar%4==3?12:0),.62f*On(1));
                    for(int k=0;k<4;k++)b.Brush(t+k+.5f,1.4f*On(1));
                }
                if(On(3)>0){b.Bell(t,"D5",.7f*On(3),.4f);b.Bell(t+2,"Ab4",.7f*On(3),-.4f);b.Note(Voicing.Low,t,3.6f,38,.7f*On(3));b.Note(Voicing.Low,t,3.6f,44,.4f*On(3));}
            }
            if(On(2)>0)
            {
                b.Play(Voicing.Brass,0,"A4:.5 r:.5 D5:.75 E5:.25 F5!:.5 r:1 E5:.5 | F5:.25 E5:.25 D5:.5 r:3 | A4:.5 r:.5 D5:.75 E5:.25 F5:.5 r:.5 A5!:1 | r:4 |"+
                    "Bb4:.5 r:.5 G5:.75 F5:.25 G5!:.5 r:1 Bb5:.5 | A5:.5 F5:.5 D5:.5 r:2.5 | A5:.5 F5:.5 D5:.5 A4:.5 r:2 | D5:.25 D5:.25 D5!:.5 r:3 |"+
                    "D5:.5 r:.5 F5:.5 Ab5!:1 r:1.5 | Ab5:.5 F5:.5 D5:.5 r:2.5 | G5:.5 r:.5 Bb5:.5 D6!:1 r:1.5 | D6:.5 Bb5:.5 G5:.5 r:2.5 |"+
                    "E5:.5 E5:.5 G5:.5 A5!:1 r:1.5 | C#5:.5 E5:.5 G5:.5 A5:.5 Bb5:1 A5:1 | G5:.25 r:.25 G5:.25 r:.25 E5:.25 r:.25 E5:.25 r:.25 C#5:1 r:1 | A4:.25 B4:.25 C#5:.25 D5:.25 E5:.25 F5:.25 G5:.25 A5:.25 A5!:.5 r:1.5",.9f*On(2));
                b.Ding(31,1.2f);b.Carriage(62.6f,1.2f);b.Ding(63.5f,1.2f);
            }
            return b.Finish(.13f);
        }
    }
}
