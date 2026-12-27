using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // The credits, as Form CR-10. Read from the title or after an ending.
    public sealed partial class Session
    {
        CreditForm form;
        Mode formFrom;
        int formRow;
        void OpenForm(){formFrom=mode;formRow=focus;sheet=0;Show(Mode.Form);}
        void TurnForm(int d)
        {
            int next=Mathf.Clamp(sheet+d,0,form.pages.Length-1);
            if(next==sheet)return;
            sheet=next;audioBus.Paper();way=d<0?-1:1;Draw();way=1;
        }
        void DrawForm()
        {
            var p=form.pages[sheet];
            ui.Paper(T("form.cr-10-page",sheet+1,form.pages.Length),p.title,"",0);
            for(int i=0;i<p.entries.Length;i++)
            {
                float y=198+i*93;
                ui.Slab(180,y+4,204,32,Red,7,1);
                ui.Type(p.entries[i].label,194,y+4,184,32,ScaleLabel,Cream,true);
                ui.Type(p.entries[i].text,404,y-2,688,84,ScaleNumber,Base);
                ui.Box(186,y+86,902,2,"d9ccae");
            }
            ui.Choice(T("form.next-page"),focus,186,482,902,36);
            ui.Choice(T("form.previous-page"),focus,186,524,902,36);
            ui.Choice(T("form.close"),focus,186,566,902,36);
            ui.Foot(T("form.false-entries"));
        }
    }
}
