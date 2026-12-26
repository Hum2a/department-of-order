using System.Collections;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // Venn's third copy. One loose sheet a day, never required and never worth a credit.
    public sealed partial class Session
    {
        const int PaperFinish=7,BlueFinish=17;
        const string Carbon="24466f";
        CarbonBook carbons;
        GameObject loose;
        int sheet;
        bool fromFloor;
        static int Bits(int v){int n=0;for(;v!=0;v&=v-1)n++;return n;}

        void LeaveSheet()
        {
            if(loose){quarter.points=System.Array.FindAll(quarter.points,p=>p&&p.id!="carbon");DestroyImmediate(loose);}
            var s=carbons.sheets[state.Day-1];
            if(s.area!=area||state.Has(s.day))return;
            loose=new GameObject("Carbon sheet",typeof(Target));
            loose.transform.SetParent(quarter.transform,false);
            loose.transform.localPosition=new Vector3(s.x,s.y,s.z);
            loose.transform.localRotation=Quaternion.Euler(s.tilt,s.turn,0);
            void Part(Vector3 at,Vector3 size,float lean,int finish)
            {
                var part=new GameObject("Leaf",typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(loose.transform,false);
                part.transform.localPosition=at;part.transform.localScale=size;part.transform.localRotation=Quaternion.Euler(0,0,lean);
                part.GetComponent<MeshFilter>().sharedMesh=quarter.stone;
                part.GetComponent<MeshRenderer>().sharedMaterial=quarter.palette[finish];
            }
            // Blue carbon behind, a typed sheet in front.
            Part(new Vector3(.012f,-.008f,0),new Vector3(.23f,.31f,.004f),5,BlueFinish);
            Part(new Vector3(0,0,-.004f),new Vector3(.215f,.295f,.004f),0,PaperFinish);
            for(int i=0;i<6;i++)Part(new Vector3(i==5?-.035f:0,.09f-i*.034f,-.0065f),new Vector3(i==5?.09f:.16f,.009f,.002f),0,BlueFinish);
            var t=loose.GetComponent<Target>();t.id="carbon";t.label="Pick up the carbon sheet";
            quarter.points=System.Array.FindAll(quarter.points,p=>p);
            System.Array.Resize(ref quarter.points,quarter.points.Length+1);
            quarter.points[quarter.points.Length-1]=t;
        }
        void PickSheet()
        {
            var r=Office.PickUp(state);
            if(!r.Accepted)return;
            state=r.State;Persist(Checkpoint);
            prefs.carbons|=1<<(state.Day-1);SavePrefs();
            LeaveSheet();target=null;
            fromFloor=true;sheet=state.Day-1;Show(Mode.Carbon,2);
        }
        void TurnSheet(int d){sheet=Mathf.Clamp(sheet+d,0,book.DayCount-1);audioBus.Paper();Draw();}
        void DrawSheet()
        {
            var s=carbons.sheets[sheet];
            bool have=state.Has(s.day);
            ui.Paper($"THIRD COPY     /     {state.Sheets} OF {book.DayCount}",$"Sheet {s.day}","",0);
            ui.Box(192,196,898,246,Carbon);ui.Box(186,190,898,246,have?"efe6cf":Dim);
            string text=have?s.text:s.day>state.Day?"This one hasn't been dropped yet.":s.day<state.Day?"Swept up. The sweepers don't read, or say they don't.":s.hint;
            ui.Type(text,210,198,850,230,25,have?Carbon:Cream,true);
            ui.Choice("Previous sheet",focus,186,454,902,44);
            ui.Choice("Next sheet",focus,186,504,902,44);
            ui.Choice(fromFloor?"Put it in your pocket":"Back to the ledger",focus,186,554,902,44);
            ui.Foot(have?"Typed on a Ministry machine. No signature.":"One sheet is left out each day, somewhere on your way to work.");
        }
        string Afterword()
        {
            int n=state.Sheets;
            return n==0?"Ten loose sheets are still lying about the city. Somebody tidier will find them.":
                n<5?$"Carbon sheets in your pocket: {n}. It isn't enough to prove anything, which is how proof is usually kept here.":
                n<book.DayCount?$"Carbon sheets in your pocket: {n}. It is nearly a record. The gaps are in your own handwriting.":
                "Ten carbon sheets. The third copy is complete, and nobody has signed for it.";
        }
        // Somebody who kept every sheet hears what was on them.
        void Colophon()
        {
            if(state.Sheets<book.DayCount)Show(Mode.Credits);
            else StartCoroutine(ReadThirdCopy());
        }
        IEnumerator ReadThirdCopy()
        {
            busy=true;target=null;
            yield return Fade(1,.3f);
            yield return Play("carbons");
            busy=false;Show(Mode.Credits);
            StartCoroutine(Fade(0,.32f));
        }

        // Harness. Stand wherever a clerk could stand, look at the sheet and pick it up.
        IEnumerator SheetCheck()
        {
            var s=carbons.sheets[state.Day-1];
            if(s.area!=area||state.Has(s.day))yield break;
            var home=walker.transform.position;float heading=yaw,tilt=pitch;
            Require(loose,"Sheet left out");
            bool stood=false;
            // Every corner of the page has to be in plain view, not only its middle.
            bool Unseen(Vector3 from)
            {
                foreach(var c in new[]{Vector2.zero,new Vector2(-.09f,-.12f),new Vector2(.09f,-.12f),new Vector2(-.09f,.12f),new Vector2(.09f,.12f)})
                    if(quarter.Hidden(from,loose.transform.TransformPoint(c.x,c.y,-.02f),loose.transform))return true;
                return false;
            }
            for(int i=0;i<96&&!stood;i++)
            {
                float d=1.1f+.3f*(i/24),a=i*15*Mathf.Deg2Rad;
                var foot=new Vector3(s.x+d*Mathf.Sin(a),.07f,s.z+d*Mathf.Cos(a));
                walker.enabled=false;
                bool clear=!Physics.CheckCapsule(foot+Vector3.up*.4f,foot+Vector3.up*1.5f,.31f)&&Physics.Raycast(foot+Vector3.up,Vector3.down,1.3f);
                var from=foot+Vector3.up*1.63f;var gap=loose.transform.TransformPoint(0,0,-.03f)-from;
                bool facing=Vector3.Dot(loose.transform.forward,gap)>.2f*gap.magnitude;
                if(!clear||!facing||Physics.Raycast(from,gap.normalized,gap.magnitude)||Unseen(from)){walker.enabled=true;continue;}
                var look=Quaternion.LookRotation(gap).eulerAngles;
                Position(foot,look.y,Mathf.DeltaAngle(0,look.x));FindTarget();
                stood=target!=null&&target.id=="carbon";
            }
            Require(stood,"Sheet in reach on day "+s.day);
            yield return Shot("25-carbon-"+s.day);
            Use();Require(mode==Mode.Carbon&&state.Has(s.day)&&!loose,"Sheet collected");
            if(s.day==1||s.day==6)yield return Shot("26-sheet-"+s.day);
            var read=Records.Load(book,file,out string issue);
            Require(read!=null&&issue==""&&read.Found==state.Found&&read.Tape==state.Tape,"Sheet saved");
            Back();Require(mode==Mode.Walk,"Back to walking");
            Position(home,heading,tilt);FindTarget();
            Debug.Log($"DOO CARBON {s.day} area {s.area} found {state.Sheets}");
        }
    }
}
