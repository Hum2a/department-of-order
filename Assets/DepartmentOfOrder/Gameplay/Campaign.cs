using System;
using System.IO;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session
    {
        readonly int[] seeds={391,1607,4871,9031};
        int seedChoice;
        bool fromBackup;
        string[] earlier;
        void SelectSlot(int n)
        {
            slot=n;
            string dir=Path.GetDirectoryName(settings);
            file=Path.Combine(dir,"campaign-"+slot+".json");
            saved=Records.Load(book,file,out notice);
            fromBackup=saved!=null&&notice!="";
            if(saved!=null || File.Exists(file)||File.Exists(file+".bak"))return;
            // An older ledger can be continued. It is copied on the first save and never changed.
            foreach(string folder in earlier)
            {
                saved=Records.Load(book,Path.Combine(folder,"campaign-"+slot+".json"),out notice);
                if(saved!=null){notice="Continue to copy your earlier campaign into slot "+slot+".";return;}
            }
            notice="";
            if(n!=1)return;
            // The first slot offers read-only import. Never write to the original ledger.
            saved=Records.Load(book,Path.Combine(dir,"ledger.json"),out notice);
            if(saved!=null)notice="Continue to copy your original Day One into slot 1.";
        }

        string PatronLine=>$"Ceremony  {state.Ceremony}      Works  {state.Works}      Ledger  {state.Ledger}";
        string ReportName=>state.Outcome switch {
            Ending.Ascension=>"The long appointment",
            Ending.Consolidation=>"Three keys, one lock",
            Ending.Betrayal=>"An acting appointment",
            Ending.Collapse=>"The unlit office",
            _=>state.Street==District.Blackout?"Under investigation":state.Street==District.Jubilee?"Shortlisted by Sable":"A seat on Transit"
        };
        string CityWire(int day)
        {
            if(day==1)return book.At(day).rumour;
            string grant=(state.Variant(501+day)%3) switch {
                2=>"Unclaimed wages add 2 Cr.",
                1=>"A licence refund adds 1 Cr.",
                _=>"No supplementary grant."
            };
            return grant+"  "+book.At(day).rumour;
        }

        string Evening()
        {
            if(state.Day==1)return Result();
            string line=state.Street switch {
                District.Blackout=>state.Services<36?"The grid order came back without a current.":state.Stability<36?"The ministries cannot agree who owns the switch.":"The square is louder than the evening bell. The shutters come down.",
                District.Jubilee=>"The cabinet rates loyalty above the service returns. The flags go up before the accounts are dry.",
                _=>"Works has enough current to keep the tram running through dinner."
            };
            return line+"  "+state.Decision(book,state.Position-2).echo;
        }

        string Closing()
        {
            switch(state.Outcome)
            {
                case Ending.Ascension:return state.Sponsor+" carries your motion. The cabinet trusts you just enough to let you keep the seal. At dawn Sable comes down to the grille with a brass badge in his hand. You sign him in as acting clerk.";
                case Ending.Consolidation:return "No single office can afford your departure. "+state.Sponsor+" keeps the books open, Vale keeps the minutes and you keep the deciding key. The cabinet votes to abolish your day off.";
                case Ending.Betrayal:return state.Loyalty<40?
                    "Sable reads out your loyalty return. The signatures on your motion quietly become signatures on your transfer. By the time you reach the grille your badge is already warm.":
                    "Ceremony paid for your ascent. Too few witnesses are prepared to sign for it. Sable thanks you for acting on his behalf. Malk has been told to keep your cup.";
                case Ending.Collapse:return (state.Services<29?"The grid has no current left. ":state.Stability<35?"The cabinet has lost its quorum. ":"The square can drown out the bells. ")+"The lift stops between floors. For the first time the Ministry cannot tell you which way is up. Somewhere below, Nima is selling hot water for signatures.";
                default:return Evening();
            }
        }

        void NextMorning()
        {
            string old=state.Rank;
            var n=Office.Advance(book,state,new StartShift(state.Day+1));
            if(!n.Accepted){notice=n.Message;Draw();return;}
            state=n.State;
            Persist(n.Id);
            if(old!=state.Rank)audioBus.Ding();
            queued="morning";StartCoroutine(Travel(Today.area));
        }

        void ReturnTitle(){state=new Shift(391);StartCoroutine(Travel(1,false,true));}

        void Appraisal(string scores)
        {
            bool final=state.Day==book.DayCount;
            ui.Paper("VALE    /    PERSONNEL REVIEW      +      "+state.Clock,ReportName,Closing());
            ui.Type(scores,186,326,910,36,18,Teal,true);
            string news;
            if(final)news=Today.update+"     /     "+state.Rank+"     /     "+state.Sponsor+" leads";
            else
            {
                var tomorrow=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                string change=tomorrow.Grade>state.Grade?"Promotion":tomorrow.Grade<state.Grade?"Demotion":"Posting";
                if(tomorrow.Credits>0&&state.Commend.Length==state.Day&&state.Commend[state.Day-1]>'0')change="Commended.    "+change;
                string gossip=state.Day==1?(state.Trust>=48?"Malk has left you a spare key.":"Malk has begun clearing the desk."):Today.update;
                news=gossip+"\n"+change+"    /    "+tomorrow.Rank+"    /    "+tomorrow.Credits+" Cr    /    "+book.At(tomorrow.Day).title;
            }
            ui.Type(news,186,368,908,98,21);
            if(Outside)
            {
                ui.Choice(final?"Read the colophon":"Begin day "+(state.Day+1),focus,186,477,902,52);
                ui.Choice("Stay in the square",focus,186,535,902,52);
            }
            else if(state.Day>1)
                {ui.Choice("Walk back through the Ministry",focus,186,477,902,52);ui.Choice("Take the staff exit to "+DistrictName,focus,186,535,902,52);}
            else ui.Choice("Walk back to the square",focus,186,507,902,55);
            ui.Foot(Outside?PatronLine:"Read the bulletin across the square to close this shift.");
        }
    }
}
