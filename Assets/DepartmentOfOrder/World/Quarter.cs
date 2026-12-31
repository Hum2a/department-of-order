using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Veyr
{
    [System.Serializable] public struct Piece
    {
        public Vector3 at, size, angle;
        public int finish;
    }

    public sealed class Quarter : MonoBehaviour
    {
        public List<Piece> blocks = new List<Piece>();
        public Mesh stone;
        public Material[] palette;
        public GameObject[] variants;
        public GameObject[] tiers=System.Array.Empty<GameObject>(), finals=System.Array.Empty<GameObject>();
        // What each day improved in this ward. It stays for good.
        public GameObject[] works=System.Array.Empty<GameObject>();
        public GameObject carriage;
        public GameObject[] visitors=System.Array.Empty<GameObject>();
        public Material rain;
        public Light sun;
        public UnityEngine.UI.Text readout,callboard,liftFace,headline,decree;
        public GameObject pageant;
        public Transform[] pennants=System.Array.Empty<Transform>();
        bool flagsStill;
        public Transform hour,minute;
        public GameObject[] folders=System.Array.Empty<GameObject>();
        public bool street;
        public Target[] points;
        public District look;
        readonly List<Mesh> meshes = new List<Mesh>();
        ParticleSystem weather;
        readonly List<MeshRenderer> grid=new List<MeshRenderer>();

        readonly Queue<System.Collections.IEnumerator> jobs=new Queue<System.Collections.IEnumerator>();
        public bool Settled=>jobs.Count==0;
        public bool Staging {get;private set;}
        public void Stage()=>Staging=true;
        public void Schedule(System.Collections.IEnumerator job)
        {
            if(Staging)jobs.Enqueue(job);
            else while(job.MoveNext()){}
        }
        public System.Collections.IEnumerator Settle()
        {
            Staging=false;
            while(!Settled){Pump();if(!Settled)yield return null;}
        }
        int pumped=-1;
        void Pump()
        {
            if(Settled||pumped==Time.frameCount)return;
            pumped=Time.frameCount;
            long start=System.Diagnostics.Stopwatch.GetTimestamp();
            int done=0;
            using var cost=Frames.Mark("city.settle");
            while(!Settled && SetupPlan.Continue(done,(System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000.0/System.Diagnostics.Stopwatch.Frequency))
            {
                if(!jobs.Peek().MoveNext())jobs.Dequeue();
                done++;
            }
        }

        // Retain only unreferenced geometry between visits. Active meshes are owned by their scene.
        static readonly Dictionary<string,Mesh> spare=new Dictionary<string,Mesh>();
        static long retained;
        readonly Dictionary<Mesh,string> active=new Dictionary<Mesh,string>();
        static long Bytes(Mesh m)=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(m);
        public static void Release()
        {
            foreach(var m in spare.Values)if(m)Destroy(m);
            spare.Clear();retained=0;
        }
        internal Mesh Take(string id,out bool hit)
        {
            string key=gameObject.scene.path+"|"+id;
            hit=spare.TryGetValue(key,out var m)&&m;
            spare.Remove(key);
            if(hit)retained=System.Math.Max(0,retained-Bytes(m));
            else m=new Mesh();
            active.Add(m,key);
            return m;
        }
        internal void Return(Mesh m)
        {
            if(!m||!active.TryGetValue(m,out string key))return;
            active.Remove(m);
            long size=Bytes(m);
            if(size<=0||spare.ContainsKey(key)||size+retained>40L*1024*1024){Destroy(m);return;}
            spare.Add(key,m);retained+=size;
        }
        Placard[] signs;
        Shift last;
        Phrasebook language;
        Book volume;
        bool lastCalm,lastBare;
        public IEnumerable<Citizen> Residents=>citizens;
        Citizen[] citizens;
        // The player's own camera, even while it is switched off. Any camera would sometimes be the photo booth's.
        public static Camera Lens()
        {
            if(Camera.main)return Camera.main;
            var tagged=GameObject.FindGameObjectWithTag("MainCamera");var lens=tagged?tagged.GetComponent<Camera>():null;
            return lens?lens:FindAnyObjectByType<Camera>();
        }
        void Awake()
        {
            using var cost=Frames.Mark("city.awake");
            citizens=GetComponentsInChildren<Citizen>(true);
            signs=GetComponentsInChildren<Placard>(true);
            jobs.Enqueue(Cells());
            Atmosphere();
        }
        System.Collections.IEnumerator Cells()
        {
            int batch=0;
            // Batch by building cell and finish. Only share input geometry and explicit colliders.
            var sets = new Dictionary<Vector3Int,List<CombineInstance>>();
            foreach (var p in blocks)
            {
                if(++batch%128==0)yield return null;
                var key=new Vector3Int(Mathf.FloorToInt(p.at.x/18),p.finish,Mathf.FloorToInt(p.at.z/18));
                if (!sets.TryGetValue(key,out var bag)) sets.Add(key,bag=new List<CombineInstance>());
                bag.Add(new CombineInstance {mesh=stone,transform=Matrix4x4.TRS(p.at,Quaternion.Euler(p.angle),p.size)});
            }
            foreach(var kv in sets)
            {
                var mesh=Take("cell/"+kv.Key,out bool hit);
                if(!hit)
                {
                    mesh.name="City cell";mesh.indexFormat=IndexFormat.UInt32;
                    mesh.CombineMeshes(kv.Value.ToArray());
                    mesh.UploadMeshData(true);
                }
                meshes.Add(mesh);
                var g=new GameObject("Block "+kv.Key,typeof(MeshFilter),typeof(MeshRenderer));
                g.transform.SetParent(transform,false);
                g.GetComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=g.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=palette[kv.Key.y];
                if(street && (kv.Key.y==10||kv.Key.y==11))grid.Add(renderer);
                if(grid.Count>0 && grid[grid.Count-1]==renderer)renderer.SetPropertyBlock(outage);
                yield return null;
            }
        }
        void Atmosphere()
        {
            if (!street) return;
            // A practical over the interview mark. It keeps the eye line readable
            // during an outage without raising ambient light across the whole ward.
            var booth=new GameObject("Press light");
            booth.transform.SetParent(transform,false);
            void Rail(string label,Vector3 pos,Vector3 size,int finish)
            {
                var part=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(booth.transform,false);
                part.transform.localPosition=pos;part.transform.localScale=size;
                part.GetComponent<MeshFilter>().sharedMesh=stone;
                part.GetComponent<MeshRenderer>().sharedMaterial=palette[finish];
            }
            Rail("Conduit",new Vector3(-5.2f,3.05f,-4.2f),new Vector3(.065f,.075f,2.46f),2);
            Rail("Arm",new Vector3(-3.96f,3.05f,-5.42f),new Vector3(2.55f,.075f,.075f),5);
            Rail("Drop",new Vector3(-2.73f,2.78f,-5.42f),new Vector3(.05f,.57f,.05f),5);
            Rail("Shade",new Vector3(-2.73f,2.55f,-5.42f),new Vector3(.4f,.19f,.36f),18);
            Rail("Diffuser",new Vector3(-2.73f,2.43f,-5.42f),new Vector3(.3f,.075f,.26f),13);
            var lamp=new GameObject("Press bulb");
            lamp.transform.SetParent(booth.transform,false);
            var keyLight=lamp.AddComponent<Light>();
            keyLight.type=LightType.Point;keyLight.range=3.48f;keyLight.intensity=5.1f;
            keyLight.color=new Color(1,.81f,.61f);
            lamp.transform.localPosition=new Vector3(-2.73f,2.3f,-5.42f);
            var go=new GameObject("Rain");
            go.transform.SetParent(transform,false);
            go.transform.localPosition=new Vector3(0,12,-3);
            weather=go.AddComponent<ParticleSystem>();
            weather.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=weather.main;
            main.startSpeed=0; main.startLifetime=1.1f; main.maxParticles=3900;
            main.startSize=.012f; main.startColor=new Color(.75f,.85f,1,.27f);
            var shape=weather.shape; shape.shapeType=ParticleSystemShapeType.Box; shape.scale=new Vector3(22,1,23);
            var velocity=weather.velocityOverLifetime; velocity.enabled=true; velocity.y=-12; velocity.x=-1.5f;
            var r=go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial=rain;
            r.renderMode=ParticleSystemRenderMode.Stretch; r.velocityScale=.014f; r.lengthScale=1;
            weather.Play();
        }

        // Whether anything solid to look at stands between two points. Most trim has no
        // collider, so a physics ray alone would see through a bench back or a drape.
        public bool Hidden(Vector3 from,Vector3 to,Transform except=null)
        {
            bool Cuts(Matrix4x4 box)
            {
                var into=box.inverse;Vector3 a=into.MultiplyPoint3x4(from),d=into.MultiplyPoint3x4(to)-a;
                float near=0,far=1;
                for(int k=0;k<3;k++)
                {
                    if(Mathf.Abs(d[k])<1e-7f){if(Mathf.Abs(a[k])>.5f)return false;continue;}
                    float u=(-.5f-a[k])/d[k],v=(.5f-a[k])/d[k];
                    near=Mathf.Max(near,Mathf.Min(u,v));far=Mathf.Min(far,Mathf.Max(u,v));
                    if(near>far)return false;
                }
                return true;
            }
            foreach(var p in blocks)
                if(Cuts(transform.localToWorldMatrix*Matrix4x4.TRS(p.at,Quaternion.Euler(p.angle),p.size)))return true;
            foreach(var part in GetComponentsInChildren<MeshFilter>())
                if(part.sharedMesh==stone&&(!except||!part.transform.IsChildOf(except))&&Cuts(part.transform.localToWorldMatrix))return true;
            return false;
        }

        public void Apply(Shift s, bool calm, Book book, Phrasebook words)
        {
            using var cost=Frames.Mark("city.apply");
            string T(string id,params object[] values)=>values.Length==0?words.Get(id):words.Get(id,values);
            bool reset=last==null || language!=words || volume!=book;
            var parts=reset?SetupPart.All:SetupPlan.Changes(book,last,s,lastCalm,calm,lastBare,bare);
            bool Needs(SetupPart part)=>(parts&part)!=0;
            if(parts==0)return;
            look=s.Street;
            void Cut(UnityEngine.UI.Text label,bool pasted=false)
            {
                if(!reset && label && label.TryGetComponent<Placard>(out var placard))placard.Cut(pasted);
            }
            if(reset)
            {
                foreach(var sign in signs)sign.Print(words);
                foreach(var spot in points)
                    if(spot&&!string.IsNullOrEmpty(spot.labelId))
                    {spot.label=T(spot.labelId);spot.note=string.IsNullOrEmpty(spot.noteId)?"":T(spot.noteId);}
            }
            if(Needs(SetupPart.Signs))
            {
                if(headline)headline.text=s.Flag(book,book.At(s.Day).topic)<0?T("sign.morning-edition"):book.Headline(s,s.Day);
                if(decree)decree.text=book.At(s.Day).decree;
                Cut(headline,true);Cut(decree,true);
            }
            if(Needs(SetupPart.Flags))
            {
                if(pageant)pageant.SetActive(s.Signed);
                flagsStill=calm;
                if(calm)foreach(var hook in pennants)hook.localRotation=Quaternion.identity;
                if(carriage)carriage.SetActive(s.Signed);
            }
            if(Needs(SetupPart.Desk))
            {
                if(readout)
                {
                    readout.text=s.Signed?T("board.desk-filed",s.Clock):
                        s.Cases==s.Quota?T("board.desk-sign",s.Clock):
                        T("board.desk-open",s.Quota-s.Cases,s.Credits);
                    hour.localRotation=Quaternion.Euler(0,0,-s.Minutes*.5f);
                    minute.localRotation=Quaternion.Euler(0,0,-s.Minutes*6);
                    for(int i=0;i<folders.Length;i++)folders[i].SetActive(i<s.Quota-s.Cases);
                }
                Cut(readout);
            }
            if(Needs(SetupPart.Board))
            {
                if(callboard)
                    callboard.text=s.Signed?s.Tension>=65?T("board.appeals-closed",s.Clock):s.Services<36?T("board.power-rationed",s.Clock):T("board.staff-released",s.Clock):
                        s.Local==0?T("board.next",s.Day,s.Clock,(s.Grade==2?T("rank.director"):s.Grade==1?T("rank.commissioner"):T("rank.clerk")).ToUpperInvariant()):T("board.in-attendance",s.Clock);
                if(liftFace)liftFace.text=s.Signed?T("board.discharge"):T("board.records");
                Cut(callboard);Cut(liftFace);
            }
            if(reset)
            {
                foreach(var sign in signs)
                {
                    var type=sign.GetComponent<UnityEngine.UI.Text>();sign.Cut(type==decree||type==headline);
                }
            }
            if(Needs(SetupPart.Visitors))
            {
                for(int i=0;i<visitors.Length;i++)
                {
                    var visitor=visitors[i];
                    if(!visitor)continue;
                    visitor.SetActive(i==s.Day-1);
                    if(visitor.activeSelf)
                        foreach(var spot in points)
                            if(spot.id=="source")spot.label=T("board.speak-to",visitor.name);
                }
            }
            if(Needs(SetupPart.Rank))
            {
                for(int i=0;i<tiers.Length;i++)tiers[i].SetActive(i==s.Grade);
                Final((int)s.Outcome);
            }
            if(Needs(SetupPart.People))
            {
                foreach(var person in citizens){person.calm=calm;person.haste=s.Day>=Unhurried?.55f:1;}
            }
            if(Needs(SetupPart.City))
            {
                Improve(s.Day);
            }
            bool dark=look==District.Blackout;
            if(street && Needs(SetupPart.Windows))
            {
                outage=null;
                if(dark)
                {
                    outage=new MaterialPropertyBlock();
                    outage.SetColor("_BaseColor",s.Outcome==Ending.Betrayal?new Color(.42f,.15f,.075f):new Color(.08f,.12f,.17f));
                }
                foreach(var window in grid)window.SetPropertyBlock(outage);
            }
            if(Needs(SetupPart.Sky))
            {
                for(int i=0;i<variants.Length;i++) variants[i].SetActive(i==(int)look);
                var sky = dark ? new Color(.21f,.27f,.34f) : look == District.Jubilee ? new Color(.81f,.53f,.4f) :
                    look==District.NightLine ? new Color(.32f,.44f,.54f) : new Color(.58f,.68f,.74f);
                var camera=Lens();
                if (camera) camera.backgroundColor=sky;
                RenderSettings.skybox=null;
                RenderSettings.ambientMode=AmbientMode.Trilight;
                RenderSettings.ambientSkyColor=street ? sky*.94f : new Color(.47f,.46f,.45f);
                RenderSettings.ambientEquatorColor=street ? sky*.69f : new Color(.42f,.39f,.35f);
                RenderSettings.ambientGroundColor=street ? sky*.46f : new Color(.30f,.28f,.26f);
                RenderSettings.fog=street; RenderSettings.fogMode=FogMode.ExponentialSquared;
                RenderSettings.fogColor=sky; RenderSettings.fogDensity=dark ? .034f : .022f;
                if(sun) {sun.intensity=dark ? .55f : look==District.Morning ? 1.65f : 1.02f; RenderSettings.sun=sun;}
            }
            last=s;lastCalm=calm;lastBare=bare;language=words;volume=book;
            if(weather && Needs(SetupPart.Weather)) {var e=weather.emission;e.rateOverTime=calm?0:dark?3400:1900;}
        }

        MaterialPropertyBlock outage;
        public void Floor(string text)
        {
            if(!liftFace)return;
            liftFace.text=text;liftFace.GetComponent<Placard>().Cut();
        }

        // From the third day nobody may walk faster than the Deputy Minister.
        public const int Unhurried=3;
        // The title shows the square before anybody improved it.
        [System.NonSerialized] public bool bare;
        public void Improve(int day)
        {
            if(bare)day=0;
            for(int i=0;i<works.Length;i++)if(works[i])works[i].SetActive(i<day);
        }

        // Where a morning begins, far enough back that every board facing the clerk is whole on the screen.
        public static float Arrival(int ward)=>ward==1?-15:-13.25f;
        // An ending brings its own people. Whoever would have walked through them has gone home.
        public void Final(int ending)
        {
            for(int i=0;i<finals.Length;i++)finals[i].SetActive(i==ending);
            foreach(var gone in sentHome)if(gone)gone.gameObject.SetActive(true);
            sentHome.Clear();
            if(ending<=0||ending>=finals.Length)return;
            var guests=finals[ending].GetComponentsInChildren<Citizen>();
            foreach(var person in citizens)
                if(person&&person.distance>0&&person.isActiveAndEnabled&&System.Array.Exists(guests,g=>g!=person&&Citizen.Apart(person,g)<Citizen.Shoulders))
                {person.gameObject.SetActive(false);sentHome.Add(person);}
        }
        readonly List<Citizen> sentHome=new List<Citizen>();

        // Anyone in this scene with the speaker's family name moves their mouth with the line.
        public void Speak(string speaker,float level)
        {
            foreach(var person in citizens)
                person.talk=speaker!=null&&Booth.Same(person.name,speaker)?level:0;
        }

        // Authored moods change once per cue, not every mouth sample.
        // Reset other actors so old expressions never leak across lines.
        public void SetMood(string speaker,Expression expression,string gesture)
        {
            foreach(var person in citizens)
            {
                bool match=speaker!=null&&Booth.Same(person.name,speaker);
                person.SetMood(match?expression:Expression.Neutral,match?gesture:"");
            }
        }

        // Wakes up already in place. A person who starts elsewhere would keep walking there.
        public static GameObject Stand(GameObject prefab,Transform parent,Vector3 at,float yaw,float scale,float walk,float phase)
        {
            var asleep=new GameObject("Wings");asleep.SetActive(false);
            var g=Instantiate(prefab,asleep.transform);
            var c=g.GetComponent<Citizen>();c.distance=walk;c.phase=phase;
            g.transform.localPosition=at;g.transform.localRotation=Quaternion.Euler(0,yaw,0);g.transform.localScale=Vector3.one*scale;
            g.transform.SetParent(parent,false);
            Destroy(asleep);return g;
        }
        // Malk and Vale have desks. Anybody in the street with their face is given an ordinary one.
        public void Unname(GameObject[] cast){foreach(var step in Recast(cast)){} }
        public System.Collections.IEnumerable Recast(GameObject[] cast)
        {
            for(int i=0;i<citizens.Length;i++)
            {
                var old=citizens[i];
                if(!old||!old.TryGetComponent<CounterAct>(out var act))continue;
                var t=old.transform;
                // They may have set off already. Whoever takes over starts the same walk, not one from here.
                var home=t.parent.InverseTransformPoint(old.Begins);
                float yaw=(Quaternion.Inverse(t.parent.rotation)*old.Heading).eulerAngles.y;
                var g=Stand(cast[act.supervisor?4:2],t.parent,home,yaw,t.localScale.x,old.distance,old.phase);
                g.transform.SetSiblingIndex(t.GetSiblingIndex());
                old.gameObject.SetActive(false);Destroy(old.gameObject);
                citizens[i]=g.GetComponent<Citizen>();
                yield return null;
            }
        }

        void Update()
        {
            Pump();
            if(flagsStill||!pageant||!pageant.activeInHierarchy)return;
            for(int i=0;i<pennants.Length;i++)
            {
                float pulse=Time.time*1.6f+i*.92f;
                pennants[i].localRotation=Quaternion.Euler(4+Mathf.Sin(pulse)*3,0,1.7f*Mathf.Sin(pulse*.7f));
            }
        }

        void OnDestroy() { foreach(var m in meshes) Return(m); }
    }
}
