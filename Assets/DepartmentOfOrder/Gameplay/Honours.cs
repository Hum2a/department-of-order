using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // The display case. Twenty-four honours nobody else wanted, kept across every ledger.
    public sealed partial class Session
    {
        const int HonoursRow=5,HonoursWide=8;
        [Serializable] sealed class HonourDeck{public HonourArt[] citations;}
        [Serializable] sealed class HonourArt{public string id;public Pictures.DrawOp[] shapes;}
        Dictionary<string,Pictures.DrawOp[]> honourArt;
        HashSet<string> honours=new HashSet<string>();
        string HonoursFile=>Path.Combine(Path.GetDirectoryName(settings),Citations.FileName);

        void OpenHonours()
        {
            honours=new HashSet<string>(CitationStore.Load(HonoursFile));
            Show(Mode.Honours);
        }
        // Across moves one case, up and down moves a shelf. The way out is under the last shelf.
        void MoveHonours(int across,int down)
        {
            int n=Citations.All.Length;
            if(across!=0)Select(focus+across);
            else if(down>0)Select(focus==n?0:Mathf.Min(n,focus+HonoursWide));
            else Select(focus==n?n-HonoursWide:focus<HonoursWide?n:focus-HonoursWide);
        }
        void LoadHonourArt()
        {
            if(honourArt!=null)return;
            honourArt=new Dictionary<string,Pictures.DrawOp[]>();
            foreach(var one in JsonUtility.FromJson<HonourDeck>(Resources.Load<TextAsset>("CitationArt").text).citations)honourArt[one.id]=one.shapes;
        }
        void DrawHonours()
        {
            LoadHonourArt();
            var all=Citations.All;
            ui.Paper(T("honours.on-display",honours.Count,all.Length),T("honours.petty-honours"),"",0);
            for(int i=0;i<all.Length;i++)
            {
                float x=186+i%HonoursWide*113.5f,y=202+i/HonoursWide*101;
                bool won=honours.Contains(all[i].id),here=i==focus;
                ui.Zone(x,y,107,95);
                if(here)ui.Slab(x-5,y-5,117,105,Red,5,2);
                ui.Box(x,y,107,95,Base);ui.Box(x+4,y+4,99,87,won?Cream:"3a3f46");
                Pictures.DrawOps(ui,honourArt[all[i].id],x+13.5f,y+8,1,won?null:"4d535b");
                if(!won)ui.Headline("?",x+4,y+28,99,42,38,here?Cream:Muted,0,true);
            }
            bool leaving=focus>=all.Length;
            if(!leaving)
            {
                var c=all[focus];bool won=honours.Contains(c.id);
                ui.Type(won?c.title:T("honours.not-yet-awarded"),186,510,902,30,ScaleChoice,won?Red:"17594d",true);
                ui.Type(won?c.reason:T("honours.advice",c.hint),186,541,902,52,ScaleNumber,Base);
            }
            else ui.Type(T("honours.kept-in-case"),186,510,902,60,ScaleNumber,Base);
            ui.Choice(T("honours.close"),focus,186,600,846,44);
        }
    }
}
