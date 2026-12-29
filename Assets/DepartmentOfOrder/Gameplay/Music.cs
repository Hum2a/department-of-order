using UnityEngine;

namespace Veyr
{
    // Tells the band what is going on.
    public sealed partial class Session
    {
        const string Director="Director Sable";
        string staging="",tuned="title";
        bool promoted;
        float vanity;       // How much longer the Director's tune is entitled to.

        void Music()
        {
            float good=0,bad=0;
            vanity-=Time.unscaledDeltaTime;
            if(speech&&speech.Caption?.speaker==Director)vanity=Mathf.Max(vanity,vanity>0?4:14);
            bool stopped=mode==Mode.Pause||mode==Mode.Options||mode==Mode.Confirm||mode==Mode.Bindings||mode==Mode.Screen;
            if(playing)
                tuned=staging=="intro"?"":staging=="final"?state.Outcome.ToString():staging=="carbons"?"archive":Room();
            // The title tune leaves with the title page, so the first scene opens in silence.
            else if(busy&&queued=="intro")tuned="";
            else if(mode==Mode.Rush&&rushPhase==1)
            {
                vanity=0;
                if(wire!=null){tuned="air";good=wire.Streak/8f;bad=(wire.Standby>0?3:wire.Slips%Wire.Lines)/3f;}
                else if(grille!=null)
                {
                    tuned="window";int lost=0;
                    for(int i=0;i<Grievance.Count;i++){var r=grille.ResultAt(i);if(r!=StampResult.Waiting&&r!=StampResult.Refused)lost++;}
                    good=grille.Right/4f;bad=lost/4f;
                }
                else {tuned="tube";good=rush.Streak/12f;bad=(rush.Queue.Count-1f)/(Rush.Capacity-1);}
            }
            // Between places, and behind a menu, whatever was playing carries on.
            else if(!busy&&!stopped)
                tuned=quarter&&quarter.bare?"title":mode==Mode.Credits||mode==Mode.Form&&formFrom==Mode.Credits?"credits":vanity>0&&state.Outcome==Ending.Pending?"sable":Room();
            else if(riding)tuned="lift";
            audioBus.Perform(tuned,good,bad,MusicPlan.MainSpeech(speech.Active,speech.Passing));
        }
        string Room()=>state.Outcome!=Ending.Pending?state.Outcome.ToString():
            area==1?"archive":area==5?"lantern":area==6?"iron":area==3?"lift":"office";
        void Applaud(int grade)
        {
            if(grade==2)audioBus.Sting("perfect");else if(grade==0)audioBus.Sting("disaster");
        }
    }
}
