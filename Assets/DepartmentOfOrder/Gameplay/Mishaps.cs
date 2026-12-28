using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Veyr
{
    // Things that go wrong around a game: a settings file cut short, a controller pulled out, a nose against a wall.
    // Part of the hands run. On its own with -veyReview -veyHands -veyMishaps.
    public sealed partial class Session
    {
        int faults;
        void Mishap(bool fine,string what)
        {
            if(!fine)faults++;
            Debug.Log("DOO MISHAP "+(fine?"ok     ":"FAULT  ")+what);
        }
        IEnumerator Mishaps()
        {
            var usual=prefs;faults=0;keyTest=false;
            yield return DamagedSettings();
            prefs=usual;notice="";Apply();
            yield return Unplugged();
            yield return Noses();
            prefs=usual;keyTest=true;mode=Mode.Title;focus=0;notice="";Apply();
            Debug.Log($"DOO MISHAPS {faults} faults");
            Require(faults==0,faults+" mishaps");
        }
        bool Sane()=>prefs.fov>=55&&prefs.fov<=90&&prefs.scale>=.9f&&prefs.scale<=1.22f&&prefs.sense>=.04f&&prefs.sense<=.32f&&
            prefs.fx>=0&&prefs.fx<=1&&prefs.room>=0&&prefs.room<=1&&prefs.score>=0&&prefs.score<=1&&prefs.dialogue>=0&&prefs.dialogue<=1&&
            prefs.keys!=null&&prefs.keys.Length==actions.Length;
        IEnumerator DamagedSettings()
        {
            string folder=Path.GetDirectoryName(settings),good=JsonUtility.ToJson(new Preferences{fov=81,score=.2f,contrast=true});
            Directory.CreateDirectory(folder);
            void Clear(){foreach(string f in Directory.GetFiles(folder,"campaign-preferences.json*"))File.Delete(f);}
            string half=good.Substring(0,good.Length/2),nothing=new string('\0',good.Length);
            foreach(var (name,main,spare,recovers) in new[]{
                ("cut in half, spare good",half,good,true),("cut in half, no spare",half,null,false),("empty, spare good","",good,true),
                ("all zeros, spare good",nothing,good,true),("both damaged",half,"{",false),("missing, spare good",null,good,true),
                ("closed but nonsense inside","{\"fov\":,,}",good,true)})
            {
                Clear();notice="";prefs=null;
                if(main!=null)File.WriteAllText(settings,main);
                if(spare!=null)File.WriteAllText(settings+".bak",spare);
                try{LoadPreferences();Tidy();}catch(Exception e){Mishap(false,"settings "+name+" threw "+e.Message);prefs=new Preferences();Tidy();continue;}
                Mishap((prefs.fov==81)==recovers&&Sane(),"settings "+name+(recovers?" recovered":" went back to defaults"));
                Mishap(notice!="","settings "+name+" told the player: "+notice);
                Mishap(main==null||File.Exists(settings+".damaged")&&File.ReadAllText(settings+".damaged")==main,"settings "+name+" kept the damaged file");
                string told=notice;prefs.fov=77;SavePrefs();prefs=null;LoadPreferences();
                Mishap(prefs.fov==77,"settings "+name+" save again afterwards");
                if(name=="cut in half, spare good"||name=="cut in half, no spare")
                {notice=told;mode=Mode.Title;focus=0;prefs.scale=1.2f;Apply();Draw();yield return Shot("40-settings-"+(recovers?"recovered":"defaults"));}
            }
            foreach(var (name,text) in new[]{
                ("too big","{\"fov\":9999,\"scale\":50,\"sense\":40,\"fx\":90,\"room\":90,\"score\":90,\"dialogue\":90,\"use\":77,\"tube\":-4,\"keys\":[1,1,1]}"),
                ("too small","{\"fov\":-9,\"scale\":-1,\"sense\":0,\"fx\":-5,\"room\":-5,\"score\":-5,\"dialogue\":-5,\"keys\":[]}"),
                ("not numbers","{\"fov\":NaN,\"scale\":NaN,\"sense\":NaN,\"fx\":NaN,\"room\":NaN,\"score\":NaN,\"dialogue\":NaN}")})
            {
                Clear();notice="";prefs=null;File.WriteAllText(settings,text);
                try{LoadPreferences();Tidy();}catch(Exception e){Mishap(false,"values "+name+" threw "+e.Message);prefs=new Preferences();Tidy();continue;}
                Mishap(Sane(),$"values {name} brought into range: view {prefs.fov} text {prefs.scale} mouse {prefs.sense} sounds {prefs.fx} {prefs.room} {prefs.score} {prefs.dialogue}");
            }
            // Another program has the file open. It is not damage, and nothing may be lost.
            Clear();File.WriteAllText(settings,good);prefs=null;notice="";
            using(new FileStream(settings,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {
                try{LoadPreferences();Tidy();SavePrefs();}catch(Exception e){Mishap(false,"settings held open threw "+e.Message);prefs=new Preferences();Tidy();}
                Mishap(Sane()&&notice!="","settings held open told the player: "+notice);
            }
            Mishap(File.Exists(settings)&&File.ReadAllText(settings)==good,"settings held open were left alone");
            Clear();
        }
        IEnumerator Unplugged()
        {
            bool still=false;
            IEnumerator Plug(){padOnly=InputSystem.AddDevice<Gamepad>();pad=false;yield return null;yield return null;yield return Tap(new Hand{right=true});}
            void Pull(){InputSystem.RemoveDevice(padOnly);padOnly=null;}
            IEnumerator Wait(int n){for(int i=0;i<n;i++)yield return null;}

            yield return SetReel(week.Length-1,2);keyTest=true;yield return Plug();
            Send(new Hand{move=Vector2.up});yield return Wait(20);
            Pull();yield return null;yield return null;
            var at=walker.transform.position;yield return Wait(60);
            still=(walker.transform.position-at).magnitude<.02f;
            Mishap(still,"pulled out while walking, and the player stops");
            Mishap(mode==Mode.Pause,"pulled out while walking, and the game pauses ("+mode+")");
            Mishap(!pad,"pulled out while walking, and prompts go back to keys");
            yield return Shot("41-unplugged-walking");
            yield return Plug();if(mode==Mode.Pause)yield return Tap(new Hand{back=true});
            at=walker.transform.position;Send(new Hand{move=Vector2.down});yield return Wait(40);Send(default);yield return Wait(3);
            Mishap(mode==Mode.Walk&&(walker.transform.position-at).magnitude>.05f,"plugged back in, and it walks again");
            Pull();keyTest=false;

            foreach(string job in new[]{"tube","air","window"})
            {
                int last=-1;
                for(int n=week.Length-1;n>0&&last<0;n--)
                {
                    state=Office.Replay(book,391,week.Substring(0,n));
                    if(!state.Signed&&RushDue&&state.Day<10&&(state.AtWindow?"window":state.OnAir?"air":"tube")==job)last=n;
                }
                yield return SetReel(last,4);NextFile();yield return Wait(10);
                if(wire!=null)while(!takes.IsCompleted)yield return null;
                focus=0;ChooseRush();keyTest=true;yield return Plug();yield return Wait(10);
                Mishap(mode==Mode.Rush&&rushPhase==1,"desk game "+job+" under way");
                float Clock()=>grille!=null?grille.Elapsed:wire!=null?wire.Elapsed:rush.Elapsed;
                Pull();yield return null;yield return null;
                float then=Clock();yield return Wait(60);
                Mishap(mode==Mode.Pause&&Mathf.Abs(Clock()-then)<.001f,$"pulled out during {job}, and the clock stops ({mode}, ran {Clock()-then:F2} s)");
                if(job=="tube")yield return Shot("42-unplugged-tube");
                yield return Plug();
                if(mode==Mode.Pause){then=Clock();yield return Tap(new Hand{back=true});yield return Wait(10);}
                Mishap(mode==Mode.Rush&&rushPhase==1&&Clock()>then,"plugged back in, and "+job+" carries on");
                Pull();keyTest=false;
            }
            // Pages have no clock. They stay where they are, and the keys take over.
            foreach(var page in new[]{Mode.Card,Mode.Journal,Mode.Options,Mode.Bindings})
            {
                yield return SetReel(week.Length-2,4);if(page==Mode.Journal){returnTo=Mode.Walk;this.page=0;}if(page==Mode.Options)optionsFrom=Mode.Pause;
                Show(page);if(page==Mode.Bindings)listening=0;
                keyTest=true;yield return Plug();Send(new Hand{down=true});yield return null;Pull();yield return Wait(30);
                Mishap(mode==page&&!pad,"pulled out on "+page+", and the page stays");
                listening=-1;keyTest=false;
            }
            // During a scene.
            yield return SetReel(week.Length-1,1);keyTest=true;yield return Plug();
            queued="intro";var trip=StartCoroutine(Travel(1));
            bool hushed=true;for(int i=0;i<120;i++){yield return null;if(playing&&staging=="intro"&&tuned!="")hushed=false;}
            Mishap(hushed&&tuned=="","no music is asked for during the intro");
            bool was=playing;Pull();yield return Wait(60);
            board=InputSystem.AddDevice<Keyboard>();yield return Settled();InputSystem.RemoveDevice(board);board=null;
            Mishap(was&&!busy&&(mode==Mode.Walk||mode==Mode.Pause),"pulled out during a scene, and the keys finish it");
            keyTest=false;
        }
        // Walks to everywhere there is to stand, and looks for anything drawn within reach of the lens.
        IEnumerator Noses()
        {
            prefs.low=false;Apply();
            foreach(int place in new[]{1,2,3,4,5,6})
            {
                yield return SetReel(week.Length-1,place);
                const float step=.3f;
                var seen=new HashSet<Vector2Int>();var next=new Queue<Vector3>();var reached=new List<Vector3>();
                void Visit(Vector3 p){if(seen.Add(new Vector2Int(Mathf.RoundToInt(p.x/step),Mathf.RoundToInt(p.z/step)))){next.Enqueue(p);reached.Add(p);}}
                Visit(walker.transform.position);
                var ways=new[]{Vector3.forward,Vector3.back,Vector3.left,Vector3.right};
                while(next.Count>0&&reached.Count<9000)
                {
                    var p=next.Dequeue();
                    foreach(var w in ways)
                    {
                        walker.enabled=false;walker.transform.position=p;walker.enabled=true;
                        walker.Move(w*step);walker.Move(Vector3.down*.15f);
                        if(walker.transform.position.y>-.5f)Visit(walker.transform.position);
                    }
                }
                // Everything drawn, as the exact box it was built from. The lens needs about a hand's width.
                const float reach=.11f;
                var head=Vector3.up*1.63f;var found=new Dictionary<string,(Vector3 at,Vector3 to,int times)>();int looked=0;
                void Look2(string name,Matrix4x4 box,Bounds local)
                {
                    looked++;var inside=box.inverse;var size=box.lossyScale;
                    var grown=local;grown.Expand(new Vector3(2*reach/Mathf.Max(.001f,Mathf.Abs(size.x)),2*reach/Mathf.Max(.001f,Mathf.Abs(size.y)),2*reach/Mathf.Max(.001f,Mathf.Abs(size.z))));
                    foreach(var p in reached)if(grown.Contains(inside.MultiplyPoint3x4(p+head)))
                    {found.TryGetValue(name,out var f);found[name]=(f.times==0?p:f.at,box.MultiplyPoint3x4(local.center),f.times+1);}
                }
                foreach(var piece in quarter.blocks)Look2($"block {piece.at} size {piece.size} turned {piece.angle} finish {piece.finish}",
                    quarter.transform.localToWorldMatrix*Matrix4x4.TRS(piece.at,Quaternion.Euler(piece.angle),piece.size),quarter.stone.bounds);
                foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                {
                    if(!r.enabled||!r.gameObject.activeInHierarchy||r.gameObject.layer==Booth.Layer||r.name.StartsWith("Block ")||r.name.StartsWith("Finish ")||r.GetComponentInParent<Citizen>())continue;
                    var made=r.GetComponent<MeshFilter>();if(!made||!made.sharedMesh)continue;
                    Look2($"{r.name} of {(r.transform.parent?r.transform.parent.name:"-")} {r.transform.position} size {r.bounds.size}",r.localToWorldMatrix,made.sharedMesh.bounds);
                }
                float left=99,right=-99,near=99,far=-99;Vector3 pl=default,pr=default,pn=default,pf=default;
                foreach(var p in reached){if(p.x<left){left=p.x;pl=p;}if(p.x>right){right=p.x;pr=p;}if(p.z<near){near=p.z;pn=p;}if(p.z>far){far=p.z;pf=p;}}
                Debug.Log($"DOO NOSE place {place} stood in {reached.Count} spots, x {left:F2} to {right:F2}, z {near:F2} to {far:F2}, {looked} things looked at");
                foreach(var one in found)Debug.Log($"DOO NOSE place {place} lens in {one.Key} from {one.Value.at} at {one.Value.times} spots");
                Mishap(found.Count==0,$"every wall in place {place} keeps its distance, {found.Count} do not");
                foreach(var (p,way,name) in new[]{(pl,270f,"left"),(pr,90f,"right"),(pn,180f,"near"),(pf,0f,"far")})
                {Position(p,way,0);Draw();yield return Shot($"43-nose-{place}-{name}");}
                int n=0;
                foreach(var f in found.Values)
                {
                    if(++n>8)break;
                    var to=f.to-(f.at+head);Position(f.at,Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg,0);Draw();yield return Shot($"44-close-{place}-{n}");
                }
                // Straight at everybody in turn, at a run. Once at full speed and once as a slow PC would play it.
                foreach(int rate in new[]{0,20})
                {
                    int sync=QualitySettings.vSyncCount,cap=Application.targetFrameRate;
                    if(rate>0){QualitySettings.vSyncCount=0;Application.targetFrameRate=rate;}
                    float nearest=99;int met=0,trapped=0;string worst="";
                    foreach(var person in FindObjectsByType<Citizen>(FindObjectsSortMode.None))
                    {
                        if(person.gameObject.layer==Booth.Layer)continue;
                        var spot=person.transform.position;Vector3 from=default;float best=99;
                        foreach(var p in reached){float d=Mathf.Abs(Vector3.ProjectOnPlane(p-spot,Vector3.up).magnitude-1.4f);if(d<best){best=d;from=p;}}
                        if(best>.3f)continue;
                        met++;Position(from,0,0);
                        for(float run=0;run<.75f;run+=Mathf.Min(.05f,Time.deltaTime))
                        {
                            var was=walker.transform.position;var stood=person.transform.position;
                            var to=stood-was;yaw=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
                            Walk(Vector2.up,Vector2.zero,true);var after=walker.transform.position;yield return null;
                            float gap=Vector3.ProjectOnPlane(person.transform.position-walker.transform.position,Vector3.up).magnitude;
                            if(gap<nearest)
                            {
                                nearest=gap;
                                worst=$"{person.name} at {person.transform.position} from {stood}, player {was} to {after}, {Time.deltaTime*1000:F0} ms, {run:F2} s in";
                            }
                        }
                        if(met==1&&rate==0)yield return Shot($"45-person-{place}");
                        // However close they stand, there is always a way out.
                        var held=walker.transform.position;float freed=0;
                        for(int turn=0;turn<360&&freed<.8f;turn+=45)
                        {
                            Position(held,turn,0);
                            for(float run=0;run<.35f;run+=Mathf.Min(.05f,Time.deltaTime)){Walk(Vector2.up,Vector2.zero,true);yield return null;}
                            freed=Mathf.Max(freed,Vector3.ProjectOnPlane(walker.transform.position-held,Vector3.up).magnitude);
                        }
                        if(freed<.8f){trapped++;Debug.Log($"DOO NOSE trapped by {person.name} at {held}, moved {freed:F2} m");}
                    }
                    QualitySettings.vSyncCount=sync;Application.targetFrameRate=cap;
                    if(met>0)Mishap(nearest>.36f,$"ran at {met} people in place {place}{(rate>0?" at "+rate+" frames a second":"")}, nearest {nearest:F2} m ({worst})");
                    if(met>0)Mishap(trapped==0,$"walked away from all of them, trapped by {trapped}");
                }
            }
        }
    }
}
