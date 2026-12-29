using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // The display case. Thirty-six honours nobody else wanted, kept across every ledger.
    public sealed partial class Session
    {
        const int HonoursRow=5,HonoursWide=12;
        [Serializable] sealed class HonourDeck{public HonourArt[] citations;}
        [Serializable] sealed class HonourArt{public string id,ground;public Pictures.DrawOp[] shapes;}
        Dictionary<string,HonourArt> honourArt;
        HashSet<string> honours=new HashSet<string>();
        string HonoursFile=>Path.Combine(Path.GetDirectoryName(settings),Citations.FileName);

        void OpenHonours()
        {
            honours=new HashSet<string>(Merits.Earned);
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
            honourArt=new Dictionary<string,HonourArt>();
            foreach(var one in JsonUtility.FromJson<HonourDeck>(Resources.Load<TextAsset>("CitationArt").text).citations)honourArt[one.id]=one;
        }
        // One picture, in colour if it has been won and as a dent in the velvet if it has not.
        void HangHonour(Letterpress l,string id,float x,float y,float size,bool won=true)
        {
            var art=honourArt[id];
            l.Box(x,y,size,size,won?art.ground:"3a3f46");
            Pictures.DrawOps(l,art.shapes,x,y,size/100,won?null:"4d535b");
        }
        void DrawHonours()
        {
            LoadHonourArt();
            var all=Citations.All;
            ui.Paper(T("honours.on-display",honours.Count,all.Length),T("honours.petty-honours"),"",0);
            ui.bake=true;
            for(int i=0;i<all.Length;i++)
            {
                float x=186+i%HonoursWide*75.8f,y=204+i/HonoursWide*77;
                bool won=honours.Contains(all[i].id),here=i==focus;
                ui.Zone(x,y,68,68);
                if(here)ui.Slab(x-6,y-6,80,80,Red,4,2);
                ui.Box(x,y,68,68,here?Cream:Base);
                HangHonour(ui,all[i].id,x+3,y+3,62,won);
            }
            ui.bake=false;
            bool leaving=focus>=all.Length;
            if(!leaving)
            {
                var c=all[focus];bool won=honours.Contains(c.id);
                ui.bake=true;ui.Slab(190,449,142,142,Base,0,-2);ui.Box(186,443,142,142,won?Cream:Base);
                HangHonour(ui,c.id,191,448,132,won);ui.bake=false;
                if(!won)ui.Headline("?",191,470,132,88,72,Muted,0,true);
                ui.Type(won?c.title:T("honours.not-yet-awarded"),352,446,736,32,ScaleChoice,won?Red:"17594d",true);
                ui.Type(won?c.reason:T("honours.advice",c.hint),352,482,736,100,ScaleBody,Base);
            }
            else ui.Type(T("honours.kept-in-case"),186,460,902,60,ScaleBody,Base);
            ui.Choice(T("honours.close"),focus,186,600,846,44);
        }
    }
}
