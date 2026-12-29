using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // What the public says when it thinks a clerk is only passing.
    public sealed partial class Session
    {
        OverheardBook remarks;
        Overheard street;
        Switchboard.Line muttered;
        int mutterSeed,mutterDay;

        // A small slip with a trade on it. The telephone is only for people who have the number.
        bool Muttering=>muttered!=null&&ReferenceEquals(speech.Caption,muttered);
        void Mutter(float dt)
        {
            if(remarks==null||state==null||aftermath==null)return;
            if(street==null||mutterSeed!=state.Seed||state.Day<mutterDay){street=new Overheard(book,aftermath,remarks,state.Seed);mutterSeed=state.Seed;}
            mutterDay=state.Day;
            bool quietEnough=!busy&&!playing&&!riding&&mode==Mode.Walk&&Outside&&!quarter.bare&&notice==""&&(Muttering||speech.Finished);
            if(street.Active&&quietEnough&&(!Muttering||speech.Finished))
            {
                if(Muttering){speech.Skip();Draw();}
                muttered=null;street.LineFinished();
            }
            if(street.Tick(state,dt,quietEnough,area))
            {
                var turn=street.Current;
                muttered=speech.Overhear(turn.speaker,turn.voice,turn.text);Draw();
            }
            else if(!quietEnough&&muttered!=null)
            {
                bool showing=Muttering;muttered=null;
                if(showing){speech.Skip();if(!busy)Draw();}
            }
        }
        void DrawMutter(Switchboard.Line line)
        {
            ui.Slip(230,664,820,42,Gold);
            Sit(FaceOf(line.speaker)??portraits.PublicForText(line.text),180,656,50,tilt:0,chip:true);
            ui.Type(line.speaker,246,664,140,42,ScaleLabel,Gold,true);
            ui.Type(line.text,392,664,646,42,ScaleNumber,Cream);
        }
    }
}
