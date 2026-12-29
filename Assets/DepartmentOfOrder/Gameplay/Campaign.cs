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
            FinishSave();retryAt=0;RetrySave();FinishSave();unsaved=null;
            slot=n;
            string dir=Path.GetDirectoryName(settings);
            file=Path.Combine(dir,"campaign-"+slot+".json");
            saved=Records.Load(book,file,out notice);
            fromBackup=saved!=null&&notice!="";if(notice!="")notice=T(notice);
            if(saved!=null || File.Exists(file)||File.Exists(file+".bak"))return;
            // An older ledger can be continued. It is copied on the first save and never changed.
            foreach(string folder in earlier)
            {
                saved=Records.Load(book,Path.Combine(folder,"campaign-"+slot+".json"),out notice);
                if(saved!=null){notice=T("campaign.continue-to-copy")+slot+".";return;}
            }
            notice="";
            if(n!=1)return;
            // The first slot offers read-only import. Never write to the original ledger.
            saved=Records.Load(book,Path.Combine(dir,"ledger.json"),out notice);
            if(saved!=null)notice=T("campaign.continue-to-copy-your");
        }

        string PatronLine=>T("campaign.ceremony-works-ledger",state.Ceremony,state.Works,state.Ledger);
        string ReportName=>state.Outcome switch {
            Ending.Ascension=>T("campaign.the-long-appointment"),
            Ending.Consolidation=>T("campaign.three-keys-one"),
            Ending.Betrayal=>T("campaign.an-acting-appointment"),
            Ending.Collapse=>T("campaign.the-unlit-office"),
            _=>state.Street==District.Blackout?T("campaign.under-investigation"):state.Street==District.Jubilee?T("campaign.shortlisted-by-sable"):T("campaign.a-seat-on")
        };
        string CityWire(int day)
        {
            if(day==1)return book.At(day).rumour;
            string grant=(state.Variant(501+day)%3) switch {
                2=>T("campaign.unclaimed-wages-add"),
                1=>T("campaign.a-licence-refund"),
                _=>T("campaign.no-supplementary-grant")
            };
            return grant+"  "+book.At(day).rumour;
        }

        string Evening()
        {
            if(state.Day==1)return Result();
            string line=state.Street switch {
                District.Blackout=>state.Services<36?T("campaign.the-grid-order"):state.Stability<36?T("campaign.the-ministries-cannot"):T("campaign.the-square-is"),
                District.Jubilee=>T("campaign.the-cabinet-rates"),
                _=>T("campaign.works-has-enough")
            };
            string news=book.Evening(state);
            return news==""?line:line+"  "+news;
        }

        string RankName(int grade)=>grade==2?T("rank.director"):grade==1?T("rank.commissioner"):T("rank.clerk");
        string EndingName(Ending e)=>e switch
        {
            Ending.Ascension=>T("ending.ascension"),Ending.Consolidation=>T("ending.consolidation"),
            Ending.Betrayal=>T("ending.betrayal"),Ending.Collapse=>T("ending.collapse"),_=>""
        };

        string Closing()
        {
            switch(state.Outcome)
            {
                case Ending.Ascension:return T("campaign.carries-your-motion",T(state.SponsorId));
                case Ending.Consolidation:return T("campaign.no-single-office",T(state.SponsorId));
                case Ending.Betrayal:return state.Loyalty<40?
                    T("campaign.sable-reads-out"):
                    T("campaign.ceremony-paid-for");
                case Ending.Collapse:return (state.Services<29?T("campaign.the-grid-has"):state.Stability<35?T("campaign.the-cabinet-has"):T("campaign.the-square-can"))+T("campaign.the-lift-stops");
                default:return Evening();
            }
        }

        void NextMorning()
        {
            int old=state.Grade;var had=state;
            var n=Office.Advance(book,state,new StartShift(state.Day+1));
            if(!n.Accepted){notice=T(n.Message);Draw();return;}
            state=n.State;
            Weigh(had,state.Grade>old?WheelReason.Promotion:state.Grade<old?WheelReason.Demotion:WheelReason.Morning,.5f);
            Persist(n.Id);Merit(had);
            // A change of rank is announced instead of the morning, never on top of it.
            promoted=old!=state.Grade;if(promoted)audioBus.Sting(state.Grade>old?"promotion":"demotion");
            queued="morning";StartCoroutine(Travel(Today.area));
        }

        void ReturnTitle(){FinishSave();weighed=null;state=new Shift(391);StartCoroutine(Travel(1,false,true));}

        void Appraisal()
        {
            ui.across=-96;
            bool final=state.Day==book.DayCount;
            ui.Paper(T("campaign.vale-personnel-review")+state.Clock,ReportName,Closing());
            string[] offices={"patron-ceremony","patron-works","patron-ledger"};int[] worth={state.Ceremony,state.Works,state.Ledger};
            for(int i=0;i<3;i++)
            {
                float px=182+303*i;ui.Slab(px,322,296,42,Base,5,1);PinUp(offices[i],px+10,320,46);
                ui.Type(T(offices[i].Replace('-','.')),px+72,322,150,42,ScaleNumber,Cream,true);ui.Headline(worth[i].ToString(),px+226,322,56,42,20,Gold,0,true);
            }
            string news;
            if(final)news=Today.update+"     /     "+RankName(state.Grade)+"     /     "+T("campaign.leads",T(state.SponsorId));
            else
            {
                var tomorrow=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                string change=tomorrow.Grade>state.Grade?T("campaign.promotion"):tomorrow.Grade<state.Grade?T("campaign.demotion"):T("campaign.posting");
                if(tomorrow.Credits>0&&state.Commend.Length==state.Day&&state.Commend[state.Day-1]>'0')change=T("campaign.commended")+change;
                string gossip=state.Day==1?(state.Trust>=(state.Balanced?52:48)?T("campaign.malk-has-left"):T("campaign.malk-has-begun")):Today.update;
                // The biscuits never crowd out what the day's paperwork did.
                if(state.Sulk>0)gossip+="\n"+T("campaign.no-biscuits-again",state.Sulk);
                else if(state.Empty)gossip+="\n"+T("campaign.no-biscuits-tonight",Shift.Tin);
                news=gossip+"\n"+change+"    /    "+RankName(tomorrow.Grade)+"    /    "+tomorrow.Credits+T("campaign.cr")+book.At(tomorrow.Day).title;
            }
            ui.Type(news,186,368,908,98,ScaleChoice);
            if(Outside)
            {
                ui.Choice(final?T("campaign.read-the-colophon"):T("campaign.begin-day")+(state.Day+1),focus,186,477,902,52);
                ui.Choice(T("campaign.stay-in-the"),focus,186,535,902,52);
            }
            else if(state.Day>1)
                {ui.Choice(T("campaign.walk-back-through"),focus,186,477,902,52);ui.Choice(T("campaign.take-the-staff")+DistrictName,focus,186,535,902,52);}
            else ui.Choice(T("campaign.walk-back-to"),focus,186,507,902,55);
            ui.Foot(Outside?PatronLine:T("campaign.read-the-bulletin"));
        }
    }
}
