using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // Honours are given the moment they are earned and announced once nobody is busy. They are kept on this
    // computer, for every ledger together, and nothing is sent anywhere.
    public sealed partial class Session
    {
        AchievementRecord merits;
        AchievementRecord Merits=>merits??=AchievementRecord.Load(HonoursFile);
        readonly AchievementNotices awards=new AchievementNotices();
        const float SlipTime=3.5f;
        string[] slip;
        float slipAt,slipLast;
        int slipRegion=-1;
        bool unfiled;

        // The first check of a run costs a tenth of a second. It is spent here, behind the curtain, on a blank record.
        void RehearseAwards()
        {
            var blank=AchievementRecord.Decode(Merits.Encode());
            Achievements.Check(null,new Shift(391),book,blank);blank.Encode();LoadHonourArt();
        }

        // Before is how things stood a moment ago. A ledger just reopened has no before, and says nothing.
        void Merit(Shift before,bool quiet=false)
        {
            if(string.IsNullOrEmpty(settings)||state==null)return;
            using var cost=Frames.Mark("awards");
            Merits.Endings|=prefs.endings;
            var fresh=Achievements.Check(before,state,book,Merits);
            if(fresh.Length==0&&!unfiled)return;
            unfiled=!Merits.Save(HonoursFile);
            if(!quiet)awards.Add(fresh);
        }
        // The last signature gives away the ending, so its honours wait until the ending has been seen.
        bool Hushed=>busy||mode==Mode.Scene||mode==Mode.Honours||state!=null&&state.Outcome!=Ending.Pending&&
            mode!=Mode.Review&&mode!=Mode.Credits&&mode!=Mode.Form&&mode!=Mode.Title;
        void AwardClock()
        {
            float now=Lettering.Now,dt=Mathf.Clamp(now-slipLast,0,.1f);slipLast=now;
            if(testing&&!lively)return;
            // One already on its way is allowed to finish.
            bool occupied=slip==null&&(speech.Caption!=null||weighed!=null||DialOf.Busy||ui.Shouting||ui.Moving);
            var shown=awards.Tick(dt,Hushed,mode==Mode.Rush&&rushPhase==1,occupied);
            if(shown!=slip)
            {
                slip=shown;
                if(slip!=null){slipAt=now;audioBus.Ding();}
                Draw();
            }
            PoseSlip();
        }
        void DrawSlip(){slipRegion=slip==null?-1:ui.Live(PaintSlip);PoseSlip();}
        void PoseSlip()
        {
            var sheet=ui.Region(slipRegion);if(!sheet)return;
            float t=Lettering.Now-slipAt,away=ui.still?0:1-Mathf.Clamp01(t/.2f)+Mathf.Clamp01((t-SlipTime+.22f)/.2f);
            float over=ui.still?0:Mathf.Sin(Mathf.Clamp01((t-.12f)/.2f)*Mathf.PI)*8;
            sheet.anchoredPosition=new Vector2(0,130*away*away-over);
        }
        void PaintSlip(Letterpress l)
        {
            LoadHonourArt();
            int many=slip.Length,shown=Mathf.Min(3,many);
            float w=470+44*(shown-1),x=860-w/2;
            l.bake=true;
            l.Slab(x+6,-14,w,122,Red,9,-1);l.Slab(x,-20,w,122,Base,9,-1);
            for(int i=shown-1;i>=0;i--)
            {
                float left=x+20+44*i;
                l.Box(left-4,8,84,84,i%2==0?Cream:Gold);HangHonour(l,slip[i],left,12,76);
            }
            l.bake=false;
            float at=x+116+44*(shown-1);
            l.Type(many==1?T("honours.awarded"):T("honours.awarded-many",many),at,12,w-(at-x)-14,24,ScaleLabel,Gold,true);
            l.Type(Citations.Find(slip[0]).title,at,36,w-(at-x)-14,56,ScaleNumber,Cream,true);
        }
    }
}
