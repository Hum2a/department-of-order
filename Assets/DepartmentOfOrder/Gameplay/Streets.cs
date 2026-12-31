using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering.Universal;

namespace Veyr
{
    // Opt-in with -veyReview -veyStreets. What still pictures cannot show: whether anything flickers as the
    // clerk moves, which signs an arrival cuts off, whether two people can ever meet, and what people and pictures cost.
    public sealed partial class Session
    {
        IEnumerator StreetsRun()
        {
            Album("Evidence-Streets-"+Screen.height);
            state=Office.Replay(book,391,week);
            yield return Stillness();
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-veyStill")>=0){Debug.Log("DOO FINISH");Application.Quit(failed?9:0);yield break;}
            yield return Meetings();
            yield return Arrivals();
            yield return Shimmer();
            yield return Costs();
            Debug.Log("DOO FINISH");Application.Quit(failed?9:0);
        }

        IEnumerator Meetings()
        {
            var alone=new List<AftermathPlace>(CityPlan.Samples(book,aftermath));alone.AddRange(CityPlan.Samples(book,aftermath,true));
            int scenes=0,pairs=0,walkers=0;var close=new SortedDictionary<string,(float gap,string when)>();var walls=new SortedDictionary<string,string>();float nearest=99;
            void Look(string when)
            {
                Physics.SyncTransforms();scenes++;
                var people=FindObjectsByType<Citizen>().Where(c=>c.gameObject.layer!=Booth.Layer&&!c.onAir).ToArray();
                for(int i=0;i<people.Length;i++)
                {
                    var p=people[i];if(p.distance>0)walkers++;
                    for(int j=i+1;j<people.Length;j++)
                    {
                        var q=people[j];pairs++;
                        float gap=Citizen.Apart(p,q);nearest=Mathf.Min(nearest,gap);
                        if(gap>=Citizen.Shoulders)continue;
                        string names=$"place {area}: {p.name} {p.Begins:F1} walks {p.distance:F1} and {q.name} {q.Begins:F1} walks {q.distance:F1}";
                        if(!close.ContainsKey(names))close[names]=(gap,when);
                    }
                }
                foreach(var p in people)p.gameObject.SetActive(false);
                foreach(var p in people)
                {
                    if(p.distance<=0)continue;
                    var side=Vector3.Cross(Vector3.up,(p.Ends-p.Begins).normalized)*.2f;
                    bool shut=Physics.CheckCapsule(p.Begins+Vector3.up*.5f,p.Begins+Vector3.up*1.5f,.2f,~(1<<2),QueryTriggerInteraction.Ignore)||
                        Physics.CapsuleCast(p.Begins+Vector3.up*.5f,p.Begins+Vector3.up*1.5f,.2f,(p.Ends-p.Begins).normalized,p.distance,~(1<<2),QueryTriggerInteraction.Ignore);
                    foreach(float y in new[]{.4f,.9f,1.4f})foreach(int s in new[]{-1,0,1})
                        shut|=quarter.Hidden(p.Begins+side*s+Vector3.up*y,p.Ends+side*s+Vector3.up*y);
                    string line=$"place {area}: {p.name} {p.Begins:F1} walks {p.distance:F1}";if(shut&&!walls.ContainsKey(line))walls[line]=when;
                }
                foreach(var p in people)p.gameObject.SetActive(true);
            }
            foreach(int day in Enumerable.Range(1,book.DayCount))
            {
                state=At(day);yield return Travel(Today.area);
                yield return null;Look("day "+day+" morning");
                for(int look=0;look<quarter.variants.Length;look++)
                {
                    for(int i=0;i<quarter.variants.Length;i++)quarter.variants[i].SetActive(i==look);
                    if(quarter.pageant)quarter.pageant.SetActive(true);if(quarter.carriage)quarter.carriage.SetActive(true);
                    foreach(var p in alone)if(p.ward==area&&p.day<=day){Stand(p);yield return null;Look($"day {day} {(District)look} {p.id} {p.option} {p.stage}");}
                    if(day>=8)foreach(int answer in new[]{0,1}){Stand(CityPlan.Fullest(alone,area,answer));yield return null;Look($"day {day} {(District)look} everything {answer}");}
                    Stand();yield return null;
                    if(day==book.DayCount)for(int end=1;end<quarter.finals.Length;end++)
                    {quarter.Final(end);yield return null;Look($"ending {(Ending)end} {(District)look}");quarter.Final(0);}
                }
            }
            foreach(int inside in new[]{2,4}){state=At(5);yield return Travel(inside);Look("day 5 inside");}
            Debug.Log($"DOO MEET {scenes} street scenes, {pairs} pairs, {walkers} walks, nearest two can ever come {nearest:F2} m");
            foreach(var c in close)Debug.Log($"DOO MEET close {c.Value.gap:F2} m, {c.Key}, first {c.Value.when}");
            foreach(var w in walls)Debug.Log("DOO MEET through something, "+w.Key+", first "+w.Value);
            Finding(close.Count==0,close.Count+" pairs of people can pass through each other");
            Finding(walls.Count==0,walls.Count+" walkers go through something");
        }
        // The rest of the run is worth having even when one part fails.
        void Finding(bool fine,string fault){if(fine)return;failed=true;Debug.LogError("DOO FAIL "+fault);}

        // Signs an arrival can read, sorted into whole and cut by the edge of the screen.
        (int whole,List<string> cut) Signs()
        {
            int whole=0;var cut=new List<string>();var corners=new Vector3[4];
            foreach(var sign in FindObjectsByType<Lettering>())
            {
                var page=sign.canvas;if(!page||page.renderMode!=RenderMode.WorldSpace||!sign.isActiveAndEnabled)continue;
                var t=sign.rectTransform;t.GetWorldCorners(corners);
                var middle=(corners[0]+corners[2])/2;var across=(corners[3]-corners[0]).normalized*Mathf.Min((corners[3]-corners[0]).magnitude,sign.Widest*t.lossyScale.x)/2;
                var line=middle-eye.transform.position;
                // Side-on signs along the kerb run past everybody. Only what faces the clerk was meant to be read from here.
                if(Vector3.Dot(eye.transform.forward,t.forward)<.7f)continue;
                Vector3 l=eye.WorldToViewportPoint(middle-across),r=eye.WorldToViewportPoint(middle+across);
                if(l.z<=0||r.z<=0)continue;
                float tall=sign.Cap*t.lossyScale.y/(2*Vector3.Dot(line,eye.transform.forward)*Mathf.Tan(eye.fieldOfView*Mathf.Deg2Rad/2));
                if(tall<.02f||l.y<0||l.y>1||r.x<0||l.x>1||quarter.Hidden(eye.transform.position,middle-line.normalized*.12f))continue;
                if(l.x>.005f&&r.x<.995f)whole++;else cut.Add(sign.Words.Replace('\n',' ')+$" ({l.x:F2} to {r.x:F2})");
            }
            return (whole,cut);
        }
        IEnumerator Arrivals()
        {
            var alone=new List<AftermathPlace>(CityPlan.Samples(book,aftermath));alone.AddRange(CityPlan.Samples(book,aftermath,true));
            int bad=0;
            foreach(int day in Enumerable.Range(1,book.DayCount))
                foreach(bool full in new[]{false,true})
                {
                    state=At(day);yield return Travel(Today.area);var home=entry;
                    if(full){var due=alone.Where(p=>p.day<=day).ToArray();var all=CityPlan.Fullest(due,area,0);if(all.Length==0)continue;Stand(all);yield return null;}
                    foreach(float shape in new[]{16f/9,16f/10,21f/9})
                    {
                        Position(home,0,-9);eye.fieldOfView=prefs.fov;eye.aspect=shape;yield return null;
                        var (whole,cut)=Signs();eye.ResetAspect();bad+=cut.Count;
                        Debug.Log($"DOO ARRIVE day {day} place {area}{(full?" with everything":"")} from {home.z:F1} shape {shape:F2}: {whole} signs whole, {cut.Count} cut: {string.Join("; ",cut)}");
                    }
                    Position(home,0,-9);yield return Shot($"60-arrive-{day:00}{(full?"-full":"")}");
                    if(!full)continue;
                    yield return Travel(area,true);Stand(CityPlan.Fullest(alone.Where(p=>p.day<=day).ToArray(),area,0));yield return null;
                    var (fine,lost)=Signs();Debug.Log($"DOO ARRIVE evening {day} place {area} from {entry.z:F1}: {fine} signs whole, {lost.Count} cut: {string.Join("; ",lost)}");
                }
            Finding(bad==0,bad+" signs cut off on arrival");
        }

        Texture2D plate;
        Color32[] Exposed()
        {
            eye.Render();var was=RenderTexture.active;RenderTexture.active=proofSurface;
            if(!plate)plate=new Texture2D(proofSurface.width,proofSurface.height,TextureFormat.RGBA32,false);
            plate.ReadPixels(new Rect(0,0,plate.width,plate.height),0,0,false);RenderTexture.active=was;return plate.GetPixels32();
        }
        static int Off(Color32 a,Color32 b)=>Mathf.Max(Mathf.Abs(a.r-b.r),Mathf.Max(Mathf.Abs(a.g-b.g),Mathf.Abs(a.b-b.b)));
        // Eight by eight squares in which a good part of the picture is wrong. Single dots along an edge do not count.
        List<Vector2Int> Patches(Func<int,bool> wrong,int least)
        {
            var found=new List<Vector2Int>();int w=proofSurface.width,h=proofSurface.height;
            for(int y=0;y+8<=h;y+=8)for(int x=0;x+8<=w;x+=8)
            {int n=0;for(int v=0;v<8;v++)for(int u=0;u<8;u++)if(wrong((y+v)*w+x+u))n++;if(n>=least)found.Add(new Vector2Int(x+4,y+4));}
            return found;
        }
        // The two nearest shapes behind a spot on the screen.
        string Behind(Vector2Int at)
        {
            var ray=eye.ViewportPointToRay(new Vector3((float)at.x/proofSurface.width,(float)at.y/proofSurface.height));var hits=new List<(float d,string what)>();
            void Try(Matrix4x4 box,string what)
            {
                var into=box.inverse;Vector3 a=into.MultiplyPoint3x4(ray.origin),d=into.MultiplyVector(ray.direction);float near=0,far=999;
                for(int k=0;k<3;k++){if(Mathf.Abs(d[k])<1e-9f){if(Mathf.Abs(a[k])>.5f)return;continue;}float u=(-.5f-a[k])/d[k],v=(.5f-a[k])/d[k];near=Mathf.Max(near,Mathf.Min(u,v));far=Mathf.Min(far,Mathf.Max(u,v));}
                if(near<=far)hits.Add((near,what));
            }
            foreach(var p in quarter.blocks)Try(quarter.transform.localToWorldMatrix*Matrix4x4.TRS(p.at,Quaternion.Euler(p.angle),p.size),$"block {p.finish} at {p.at:F2} size {p.size:F2}");
            foreach(var m in FindObjectsByType<MeshFilter>())if(m.sharedMesh==quarter.stone)Try(m.transform.localToWorldMatrix,$"{m.name} of {(m.transform.parent?m.transform.parent.name:"-")} at {m.transform.position:F2}");
            return string.Join(" | ",hits.OrderBy(v=>v.d).Take(3).Select(v=>$"{v.d:F3} m {v.what}"));
        }
        // The same view several times over with the clock stopped. Any difference is the picture's own doing.
        IEnumerator Stillness()
        {
            state=At(10);yield return Travel(1);ui.gameObject.SetActive(false);if(hands)hands.gameObject.SetActive(false);
            Stand(CityPlan.Fullest(new List<AftermathPlace>(CityPlan.Samples(book,aftermath)),1,0));yield return null;Time.timeScale=0;yield return null;
            foreach(var drops in FindObjectsByType<ParticleSystemRenderer>())drops.enabled=false;
            var data=eye.GetUniversalAdditionalCameraData();
            foreach(string way in new[]{"as played","no shadows","no edge smoothing","no finish","as played again"})
            {
                data.renderShadows=way!="no shadows";data.renderPostProcessing=way!="no finish";data.antialiasing=way=="no edge smoothing"||way=="no finish"?AntialiasingMode.None:AntialiasingMode.FastApproximateAntialiasing;
                var takes=new List<Color32[]>();for(int i=0;i<6;i++)takes.Add(Exposed());
                var say=new List<string>();int peak=0;
                for(int i=1;i<6;i++){int n=0,most=0;for(int k=0;k<takes[0].Length;k++){int d=Off(takes[i-1][k],takes[i][k]);if(d>0)n++;most=Mathf.Max(most,d);}say.Add($"{n} dots up to {most}");peak=Mathf.Max(peak,most);}
                Debug.Log($"DOO STILL {way}: {string.Join(", ",say)}");
                Finding(peak<=2,"The picture moves by itself, "+way);
                yield return null;
            }
            data.renderShadows=data.renderPostProcessing=true;data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            // A picture can also hold still because the corner shading is missing. Prove it is there.
            if(!prefs.low)
            {
                var pipe=(UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;var with=Exposed();Shade(pipe,false);var without=Exposed();Shade(pipe,true);
                int darker=0;for(int k=0;k<with.Length;k++)if(without[k].r+without[k].g+without[k].b-with[k].r-with[k].g-with[k].b>12)darker++;
                Debug.Log($"DOO STILL corner shading darkens {100f*darker/with.Length:0.0}% of the picture");
                Finding(darker>with.Length/100,"The corner shading is missing");
            }
            Time.timeScale=1;ui.gameObject.SetActive(true);if(hands)hands.gameObject.SetActive(true);
        }
        IEnumerator Shimmer()
        {
            var alone=new List<AftermathPlace>(CityPlan.Samples(book,aftermath));alone.AddRange(CityPlan.Samples(book,aftermath,true));
            var data=eye.GetUniversalAdditionalCameraData();float close=eye.nearClipPlane;
            int views=0,clashes=0,hairs=0;
            // Two shapes sharing one surface change places when the depth scale changes, and nothing else does. So take
            // each view twice from the same spot, with the near edge of the lens moved by a few millimetres.
            (List<Vector2Int> clash,List<Vector2Int> still) Clash()
            {
                data.renderShadows=false;eye.nearClipPlane=close;var a=Exposed();var again=Exposed();
                eye.nearClipPlane=close*1.13f;var b=Exposed();eye.nearClipPlane=close*1.31f;var c=Exposed();eye.nearClipPlane=close;data.renderShadows=true;
                return (Patches(i=>Off(a[i],b[i])>14||Off(a[i],c[i])>14,5),Patches(i=>Off(a[i],again[i])>14,1));
            }
            foreach(int place in new[]{1,5,6,2,3,4})
            {
                state=place==4?Office.Replay(book,391,week.Substring(0,week.Length-8)):At(10);yield return Travel(place);
                bool open=Outside;ui.gameObject.SetActive(false);if(hands)hands.gameObject.SetActive(false);
                if(open){quarter.Improve(10);Stand(CityPlan.Fullest(alone,place,0));}
                yield return null;Time.timeScale=0;yield return null;
                // Rain follows the lens, so every drop would count as a flicker.
                foreach(var drops in FindObjectsByType<ParticleSystemRenderer>())drops.enabled=false;
                if(place==1)
                {
                    // Would it notice? Two boards share a face on purpose.
                    var bait=new List<GameObject>();
                    foreach(int n in new[]{6,7}){var g=new GameObject("Bait",typeof(MeshFilter),typeof(MeshRenderer));g.transform.position=new Vector3(0,1.6f,-3);g.transform.rotation=Quaternion.Euler(9,31,7);g.transform.localScale=new Vector3(1+.1f*n,1,.2f);g.GetComponent<MeshFilter>().sharedMesh=quarter.stone;g.GetComponent<MeshRenderer>().sharedMaterial=quarter.palette[n];bait.Add(g);}
                    Position(new Vector3(0,.07f,-7),0,0);int seen=Clash().clash.Count;foreach(var g in bait)DestroyImmediate(g);
                    int clean=Clash().clash.Count;Debug.Log($"DOO SHIMMER two boards sharing a face show in {seen} squares, without them {clean}");
                    Finding(seen>clean+20,"The flicker check cannot see a known clash");
                }
                int looks=open?quarter.variants.Length:1;int here=0,shown=0;var told=new HashSet<string>();
                float worst=0;string worstAt="";
                for(int look=0;look<looks;look++)
                {
                    if(open){for(int i=0;i<looks;i++)quarter.variants[i].SetActive(i==look);if(quarter.pageant)quarter.pageant.SetActive(true);if(quarter.carriage)quarter.carriage.SetActive(true);}
                    var stops=open?new[]{-14.5f,-12,-9.2f,-4.6f,-1.5f,2.5f,5.4f}:place==3?new[]{-.7f,.4f}:new[]{-5.9f,-3.5f,-1.2f,1.5f,4.5f};
                    foreach(float z in stops)foreach(float x in open?new[]{0f,-1.6f,1.6f}:new[]{0f,1.1f})for(int turn=0;turn<360;turn+=60)
                    {
                        if(open&&look>0&&x!=0)continue;
                        walker.enabled=false;bool stuck=Physics.CheckCapsule(new Vector3(x,.5f,z),new Vector3(x,1.65f,z),.31f,~(1<<2),QueryTriggerInteraction.Ignore);walker.enabled=true;
                        // Nobody can stand inside a cake.
                        if(stuck)continue;
                        Position(new Vector3(x,.07f,z),turn+7,turn%120==0?-6:5);
                        var (clash,still)=Clash();views++;
                        if(still.Count>0)Debug.Log($"DOO SHIMMER place {place} is not holding still: {still.Count} squares");
                        // Two shapes that cross do so along a line, and its edge may shift by a dot. Sharing a face shows as more.
                        if(clash.Count==1)hairs++;
                        if(clash.Count>1)
                        {
                            here++;clashes++;string what=Behind(clash[clash.Count/2]);
                            if(told.Add(what)&&shown++<14)
                            {
                                Debug.Log($"DOO SHIMMER clash place {place} look {(District)look} from {x:F1} {z:F1} turned {turn+7}: {clash.Count} squares, {what}");
                                Exposed();foreach(var c in clash)for(int k=-5;k<=5;k++){plate.SetPixel(c.x+k,c.y-5,Color.magenta);plate.SetPixel(c.x+k,c.y+5,Color.magenta);plate.SetPixel(c.x-5,c.y+k,Color.magenta);plate.SetPixel(c.x+5,c.y+k,Color.magenta);}
                                File.WriteAllBytes(Path.Combine(evidence,$"61-clash-{place}-{shown:00}.png"),plate.EncodeToPNG());
                            }
                        }
                        // Three steps of a slow walk with shadows. A spot that jumps and jumps back is a flicker.
                        if(x!=0)continue;
                        var on=walker.transform.forward*.012f;var from=walker.transform.position;var r0=Exposed();
                        walker.enabled=false;walker.transform.position=from+on;var r1=Exposed();walker.transform.position=from+on*2;var r2=Exposed();walker.transform.position=from;walker.enabled=true;
                        var spots=Patches(i=>Off(r0[i],r2[i])<10&&Off(r0[i],r1[i])>26&&Off(r1[i],r2[i])>26,4);
                        float part=spots.Count*6400f/(proofSurface.width*proofSurface.height);
                        if(part>worst){worst=part;worstAt=$"{(District)look} from {z:F1} turned {turn+7}";foreach(var c in spots)for(int k=-5;k<=5;k++){plate.SetPixel(c.x+k,c.y-5,Color.magenta);plate.SetPixel(c.x+k,c.y+5,Color.magenta);}File.WriteAllBytes(Path.Combine(evidence,$"62-blink-{place}.png"),plate.EncodeToPNG());}
                    }
                    yield return null;
                }
                Debug.Log($"DOO SHIMMER place {place}: {here} views with a clash; most that blinks in a slow walk {worst:F3}% of the picture, {worstAt}");
                Time.timeScale=1;ui.gameObject.SetActive(true);if(hands)hands.gameObject.SetActive(true);
            }
            Debug.Log($"DOO SHIMMER {views} views, {clashes} with a clash, {hairs} with one square along an edge");
            Finding(clashes==0,clashes+" views have two surfaces fighting");
        }

        // The whole of it, not the growth. If all of it fits the allowance, so does whatever part was new.
        IEnumerator Costs()
        {
            const float M=1048576f;
            foreach(bool named in new[]{true,false})
            {
                var meshes=new HashSet<Mesh>();var art=new HashSet<Texture>();int people=0,most=0;string biggest="";
                foreach(var person in cast)
                {
                    bool crowd=person.GetComponent<CastCrowdAct>();if(crowd==named)continue;
                    people++;int faces=0;
                    foreach(var f in person.GetComponentsInChildren<MeshFilter>(true))if(f.sharedMesh){meshes.Add(f.sharedMesh);if(f.gameObject.activeSelf)for(int k=0;k<f.sharedMesh.subMeshCount;k++)faces+=(int)f.sharedMesh.GetIndexCount(k)/3;}
                    foreach(var f in person.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(f.sharedMesh){meshes.Add(f.sharedMesh);for(int k=0;k<f.sharedMesh.subMeshCount;k++)faces+=(int)f.sharedMesh.GetIndexCount(k)/3;}
                    foreach(var r in person.GetComponentsInChildren<Renderer>(true))foreach(var m in r.sharedMaterials)if(m)foreach(int id in m.GetTexturePropertyNameIDs()){var t=m.GetTexture(id);if(t)art.Add(t);}
                    if(faces>most){most=faces;biggest=person.name;}
                }
                Debug.Log($"DOO COST {(named?"named":"crowd")} people {people}, {meshes.Count} shapes {meshes.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m))/M:F2} MiB, {art.Count} textures {art.Sum(t=>Profiler.GetRuntimeMemorySizeLong(t))/M:F2} MiB, most triangles {most} ({biggest})");
            }
            var alone=new List<AftermathPlace>(CityPlan.Samples(book,aftermath));
            Application.targetFrameRate=-1;int sync=QualitySettings.vSyncCount;QualitySettings.vSyncCount=0;
            foreach(int place in new[]{1,5,6})
            {
                state=At(place==1?10:place==5?7:8);yield return Travel(place);Stand(CityPlan.Fullest(alone,place,0));yield return null;
                var crowd=FindObjectsByType<Citizen>().Where(c=>c.gameObject.layer!=Booth.Layer).ToArray();
                var takes=new Dictionary<bool,List<float>>{{true,new List<float>()},{false,new List<float>()}};
                for(int round=0;round<8;round++)
                {
                    bool there=round%2==0;foreach(var c in crowd)c.gameObject.SetActive(there);
                    Position(new Vector3(0,.07f,-13),0,-4);for(int i=0;i<30;i++)yield return null;
                    for(int i=0;i<240;i++){yaw=30*Mathf.Sin(i*.026f);Look();yield return null;takes[there].Add(Time.unscaledDeltaTime*1000);}
                }
                foreach(var c in crowd)c.gameObject.SetActive(true);
                string Say(List<float> v){v.Sort();return $"middle {v[v.Count/2]:F2}, slowest 1% from {v[(int)(v.Count*.99f)]:F2}, longest {v[v.Count-1]:F2} ms, over 16.7 {v.Count(t=>t>16.7f)}";}
                Debug.Log($"DOO COST street {place} with {crowd.Length} people: {Say(takes[true])}; without anybody: {Say(takes[false])}");
            }
            // The case pictures: what they hold, and what opening a page costs with and without its picture.
            for(int i=0;i<3;i++){GC.Collect();GC.WaitForPendingFinalizers();}long before=GC.GetTotalMemory(true);
            var copy=new Pictures[8];for(int i=0;i<8;i++)copy[i]=Pictures.Load();for(int i=0;i<3;i++){GC.Collect();GC.WaitForPendingFinalizers();}long held=GC.GetTotalMemory(true)-before;
            var sheet=Resources.Load<TextAsset>("Pictures");
            Debug.Log($"DOO COST case pictures hold {held/M/8:F2} MiB opened, file {(sheet?sheet.bytes.Length/M:0):F2} MiB");GC.KeepAlive(copy);
            yield return Travel(2);var real=pictures;var none=new Pictures();
            var with=new List<float>();var bare=new List<float>();var longest=new Dictionary<bool,float>{{true,0},{false,0}};int cases=0,missing=0;
            for(int round=0;round<3;round++)for(int n=0;n<week.Length;n++)
            {
                state=Office.Replay(book,391,week.Substring(0,n));
                if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
                if(!Current.IsCase)continue;
                if(round==0){cases++;if(!real.TryGet(Current.id,out _))missing++;}
                foreach(bool drawn in round%2==0?new[]{true,false}:new[]{false,true})
                {
                    pictures=drawn?real:none;mode=Mode.Walk;Draw();yield return null;yield return null;
                    var clock=System.Diagnostics.Stopwatch.StartNew();focus=0;page=0;Show(Mode.Card);Draw();float ms=(float)clock.Elapsed.TotalMilliseconds;
                    yield return null;yield return null;longest[drawn]=Mathf.Max(longest[drawn],Time.unscaledDeltaTime*1000);
                    if(round>0)(drawn?with:bare).Add(ms);
                }
            }
            pictures=real;mode=Mode.Walk;Draw();
            with.Sort();bare.Sort();
            Debug.Log($"DOO COST opening {cases} cases ({missing} without a picture): with pictures middle {with[with.Count/2]:F2} most {with[with.Count-1]:F2} ms, longest frame {longest[true]:F1}; without middle {bare[bare.Count/2]:F2} most {bare[bare.Count-1]:F2} ms, longest frame {longest[false]:F1}");
            Finding(missing==0,missing+" cases have no picture");
            QualitySettings.vSyncCount=sync;Apply();
        }
    }
}
