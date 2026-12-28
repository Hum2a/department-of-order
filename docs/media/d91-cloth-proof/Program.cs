using System.IO;
using DepartmentOfOrder.Editor;
using Veyr;
using UnityEngine;
using Transform=UnityEngine.Transform;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.MathF;
using N=System.Numerics;

class Preview {
 static int width,height;static byte[] pix;static float[] depth;static List<(string,int,int,int)> labels=new();
 static byte[][] pal=new string[]{"171325","30304a","fff1ce","dfaf53","9e652a","307672","8b1823","c62630","b96643","74372e","ec674d","472035","ecaa79","bf6552","894336","9dada8","483538","9b531a","193448","31586b","548287","f1d397","d8d0b9","b6ded3","7a2633","44172b","58302c","cacac0","e8bd86","364853","4e4159","f5ab3b"}.Select(Convert.FromHexString).ToArray();
 static void Begin(int w,int h){width=w;height=h;pix=new byte[w*h*3];depth=Enumerable.Repeat(-100f,w*h).ToArray();labels.Clear();for(int k=0;k<w*h;k++){pix[k*3]=47;pix[k*3+1]=62;pix[k*3+2]=70;}}
 static void Save(string path){var im=BitmapSource.Create(width,height,96,96,PixelFormats.Rgb24,null,pix,width*3);var enc=new PngBitmapEncoder();var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawImage(im,new System.Windows.Rect(0,0,width,height));foreach(var l in labels){var ft=new FormattedText(l.Item1,System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new Typeface("Consolas"),l.Item4,Brushes.White,1);dc.DrawText(ft,new System.Windows.Point(l.Item2,l.Item3));}}var output=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);output.Render(visual);enc.Frames.Add(BitmapFrame.Create(output));using var f=File.Create(path);enc.Save(f);}
 static void Draw(List<Transform> bones,float yaw,float center,float x,float y,float scale,int xmin,int xmax,int ymin,int ymax){
  var q=Quaternion.Euler(0,yaw,0);var key=N.Vector3.Normalize(new N.Vector3(-.68f,.8f,.71f));
  foreach(var bone in bones)if(bone.Visible)foreach(var m in bone.surfaces){var points=m.vs.Select(v=>{var a=q*(bone.Place(v)-new Vector3(0,center,0));return new Vector3(x-scale*a.x,y-scale*a.y,a.z);}).ToArray();var normals=m.ns.Select(n=>(q*(bone.Place(n)-bone.Place(Vector3.zero))).n).ToArray();
   for(int i=0;i<m.tri.Count;i+=3){int ia=m.tri[i],ib=m.tri[i+1],ic=m.tri[i+2];var a=points[ia];var b=points[ib];var c=points[ic];var ab=b-a;var ac=c-a;float d=ab.x*ac.y-ac.x*ab.y;if(d<.0001)continue;var rgb=pal[(int)(m.uv[ia].x*32)];for(int px=(int)Max(xmin,Min(a.x,Min(b.x,c.x)));px<Min(xmax,1+Max(a.x,Max(b.x,c.x)));px++)for(int py=(int)Max(ymin,Min(a.y,Min(b.y,c.y)));py<Min(ymax,1+Max(a.y,Max(b.y,c.y)));py++){float dx=px+.5f-a.x,dy=py+.5f-a.y;float u=(dx*ac.y-dy*ac.x)/d,v=(dy*ab.x-dx*ab.y)/d;float f=1-u-v;if(u<0||v<0||f<0)continue;float z=a.z+u*ab.z+v*ac.z;int k=py*width+px;if(depth[k]>=z)continue;depth[k]=z;var n=normals[ia]*f+normals[ib]*u+normals[ic]*v;float shade=Sqrt(.53f+.67f*Max(0,N.Vector3.Dot(n,key)));for(int ch=0;ch<3;ch++)pix[k*3+ch]=(byte)Math.Clamp(shade*rgb[ch],0,255);}}
  }
 }
 sealed class Person{
   public string name;public Citizen c;public List<Transform> bones;public int tri;public float hip,stride,pace;public Action<float,float,float,float> pose;
 }
 static Person Model(int id){
   if(id<2){bool vale=id==1;var a=new PairCut(vale);a.Form(Expression.Neutral);var c=a.Person;var act=new PairPose{supervisor=vale,expression=Expression.Neutral,atDesk=false};float hip=c.left.localPosition.y;
      return new Person{name=vale?"Vale":"Malk",c=c,bones=a.bones,tri=a.total,hip=hip,stride=.535f,pace=1.08f+(vale?-1:3)*.014f,pose=(cycle,weight,bank,time)=>{if(vale){float height=.897f+(.841f-.897f)*weight;c.left.localPosition=new Vector3(c.left.localPosition.x,height,0);c.right.localPosition=new Vector3(c.right.localPosition.x,height,0);}PairCut.Plant(c.left,c.shinL,c.footL,cycle,.535f,weight,true);PairCut.Plant(c.right,c.shinR,c.footR,cycle+.5f,.535f,weight,true);act.breath=Sin(time*(vale?1.7f:2.7f));act.Pose(c,weight,Cos(cycle*2*PI)*weight,bank,0,0,0,0,0,0);}};
   }
   if(id<9){int style=id+3;var a=new Study.Cut(style);a.Form(Expression.Neutral);var c=a.Person;var p=CastDesign.Of(style);var actor=a.Actor;
     return new Person{name=p.Name,c=c,bones=a.bones,tri=a.total,hip=p.Hip*.001f,stride=p.Stride,pace=1.08f+p.Posture*.014f,pose=(cycle,weight,bank,time)=>{actor.Plant(cycle,weight,c);actor.breath=Sin(time*(style==7?2.6f:style==11?1.1f:1.9f));actor.Pose(c,weight,Cos(cycle*2*PI)*weight,bank,0,0,0,0,0,0);}};
   }
   var crowd=new CrowdStudy.Cut(id-9);crowd.Form();var b=crowd.Person;var cp=CastCrowdPlan.Of(id-9);
   return new Person{name=cp.Name,c=b,bones=crowd.bones,tri=crowd.total,hip=cp.Hip*.001f,stride=cp.Stride,pace=1.08f+(cp.Family==0?1:cp.Family==1?0:5)*.014f,pose=(cycle,weight,bank,time)=>{crowd.Actor.Plant(cycle,weight,b);crowd.Actor.Pose(b,0,weight,Cos(cycle*2*PI)*weight,bank,0,Sin(time*1.4f+cp.Id));}};
 }
 static Vector3 Unplace(Transform t,Vector3 v){if(t.parent!=null)v=Unplace(t.parent,v);var q=N.Quaternion.Inverse(t.localRotation.n);var p=N.Vector3.Transform((v-t.localPosition).n,q);return new Vector3(p.X/t.localScale.x,p.Y/t.localScale.y,p.Z/t.localScale.z);}
 static bool Descendant(Transform t,Transform parent){for(;t!=null;t=t.parent)if(t==parent)return true;return false;}
 static float Cross(N.Vector2 o,N.Vector2 a,N.Vector2 b)=>(a.X-o.X)*(b.Y-o.Y)-(a.Y-o.Y)*(b.X-o.X);
 static N.Vector2[] Hull(List<N.Vector2> pts){var p=pts.Distinct().OrderBy(v=>v.X).ThenBy(v=>v.Y).ToArray();if(p.Length<3)return p;var a=new List<N.Vector2>();foreach(var x in p){while(a.Count>=2&&Cross(a[^2],a[^1],x)<=1e-9f)a.RemoveAt(a.Count-1);a.Add(x);}int k=a.Count;for(int i=p.Length-2;i>=0;i--){while(a.Count>k&&Cross(a[^2],a[^1],p[i])<=1e-9f)a.RemoveAt(a.Count-1);a.Add(p[i]);}a.RemoveAt(a.Count-1);return a.ToArray();}
 sealed class Skin
 {
   readonly Person p;readonly CastHemPlan.Profile profile;
   public float motion;
   public Skin(Person p,int id){this.p=p;profile=CastHemPlan.Of(id);}
   public Vector3[] Now(Mesh m){var result=new Vector3[m.vs.Count];for(int i=0;i<result.Length;i++){var v=m.vs[i];var w=CastHemPlan.At(profile,v.z,v.y,p.hip);result[i]=new Vector3(v.x*(1+profile.Width*motion*(w.Front+w.Back)),v.y,v.z+motion*(w.Front*profile.Front-w.Back*profile.Back));}return result;}
   public void Bake(){foreach(var m in p.c.coat.surfaces){m.SetVertices(Now(m).ToList());m.RecalculateNormals();}}
 }
 sealed class Shell{
    public readonly Dictionary<int,N.Vector2[]> slices=new();
    readonly List<(Mesh mesh,int a,int b,int c)> source=new();
    readonly Person p;
    public float lo,hi;float lastMotion=float.NaN;
    public Shell(Person p){this.p=p;
       foreach(var m in p.c.coat.surfaces){
           int n=m.vs.Count;var parent=Enumerable.Range(0,n).ToArray();int Find(int i){while(parent[i]!=i){parent[i]=parent[parent[i]];i=parent[i];}return i;}void Union(int a,int b){a=Find(a);b=Find(b);if(a!=b)parent[b]=a;}
           for(int j=0;j<m.tri.Count;j+=3){Union(m.tri[j],m.tri[j+1]);Union(m.tri[j],m.tri[j+2]);}
           var components=Enumerable.Range(0,n).GroupBy(Find).ToDictionary(g=>g.Key,g=>g.Select(i=>m.vs[i]).ToArray());var bulk=new HashSet<int>();
           foreach(var kv in components){var v=kv.Value;if(v.Length<12)continue;float low=v.Min(q=>q.y),high=v.Max(q=>q.y),dx=v.Max(q=>q.x)-v.Min(q=>q.x),dz=v.Max(q=>q.z)-v.Min(q=>q.z);if(low<p.hip-.025f&&high>p.hip-.13f&&high-low>.12f&&dx>.20f&&dz>.15f)bulk.Add(kv.Key);}
           for(int j=0;j<m.tri.Count;j+=3)if(bulk.Contains(Find(m.tri[j])))source.Add((m,m.tri[j],m.tri[j+1],m.tri[j+2]));
       }
       Rebuild(null);
    }
    public void Rebuild(Skin skin){
       float motion=skin?.motion??0;if(motion==lastMotion)return;lastMotion=motion;slices.Clear();var verts=new Dictionary<Mesh,Vector3[]>();foreach(var m in p.c.coat.surfaces)verts[m]=skin==null?m.vs.ToArray():skin.Now(m);
       var triangles=source.Select(t=>(a:verts[t.mesh][t.a],b:verts[t.mesh][t.b],c:verts[t.mesh][t.c])).ToArray();
       lo=triangles.Length==0?100:triangles.Min(t=>Min(t.a.y,Min(t.b.y,t.c.y)));
       hi=triangles.Length==0?-100:Min(p.hip+.05f,triangles.Max(t=>Max(t.a.y,Max(t.b.y,t.c.y))));
       for(int i=(int)Ceiling(lo/.004f)+1;i<=(int)Floor(hi/.004f);i++){float y=i*.004f;var pts=new List<N.Vector2>();void Edge(Vector3 a,Vector3 b){if((a.y<y)==(b.y<y)||Abs(b.y-a.y)<1e-6f)return;float t=(y-a.y)/(b.y-a.y);pts.Add(new N.Vector2(a.x+(b.x-a.x)*t,a.z+(b.z-a.z)*t));}
          foreach(var t in triangles){Edge(t.a,t.b);Edge(t.b,t.c);Edge(t.c,t.a);}var hull=Hull(pts);if(hull.Length>=3)slices[i]=hull;
       }
    }
    public float Depth(Vector3 v){if(v.y<lo+.008f||v.y>hi)return 0;int k=(int)Round(v.y/.004f);if(!slices.TryGetValue(k,out var poly))return 0;var a=new N.Vector2(v.x,v.z);float dist=100;bool inside=true;
       for(int i=0;i<poly.Length;i++){var x=poly[i];var y=poly[(i+1)%poly.Length];var edge=y-x;float l=edge.LengthSquared();if(l<1e-9f)continue;if(Cross(x,y,a)<-1e-8f)inside=false;float t=Math.Clamp(N.Vector2.Dot(a-x,edge)/l,0,1);dist=Min(dist,(a-x-edge*t).Length());}
       return inside?0:dist;
    }
 }
 record Result(float max,float sec,int hits,int n,float cycle,float weight,float bank,float time,Vector3 point);
 static Result Test(Person p,Shell shell,string mode,Skin skin){
    int n=mode=="stand"?23:mode=="turn"?48:64;float factor=mode=="slow"?.55f:mode=="hurried"?1.45f:1;float duration=mode=="stand"?3:mode=="turn"?.85f:2*p.stride/(p.pace*factor);
    var legVerts=p.bones.Where(b=>Descendant(b,p.c.left)||Descendant(b,p.c.right)).SelectMany(b=>b.surfaces.SelectMany(m=>m.vs.Select(v=>(b,v)))).ToArray();
    float max=0,cycleAt=0,weightAt=0,bankAt=0,timeAt=0;Vector3 worst=Vector3.zero;int hits=0;
    for(int i=0;i<n;i++){float u=i/(float)n,t=duration*u;float cycle=mode=="stand"?0:u;float weight=mode=="stand"?0:mode=="turn"?1-Abs(2*u-1):1;float bank=mode=="turn"?Sin(u*PI):0;p.pose(cycle,weight,bank,t);if(skin!=null){skin.motion=CastHemPlan.Motion(weight);shell.Rebuild(skin);}
       float d=0;foreach(var (b,v) in legVerts){var local=Unplace(p.c.coat,b.Place(v));float q=shell.Depth(local);if(q>d)d=q;if(q>max){max=q;cycleAt=cycle;weightAt=weight;bankAt=bank;timeAt=t;worst=local;}}if(d>.004f)hits++;
    }
    return new Result(max,hits*duration/n,hits,n,cycleAt,weightAt,bankAt,timeAt,worst);
 }
 static void Main(string[] args){bool before=args.Contains("before");string dir=before?"Builds/D91/Before":"Builds/D91/After";Directory.CreateDirectory(dir);const int w=255,h=290;Begin(w*7,h*3);var csv=new List<string>{"person,mode,depth_mm,seconds_over_4mm,hit_frames,samples,x_mm,y_mm,z_mm,triangles,cycle,weight,bank,time"};int problem=0;
    for(int id=0;id<21;id++){var p=Model(id);var skin=before?null:new Skin(p,id);var shell=new Shell(p);var results=new List<Result>();foreach(var mode in new[]{"slow","normal","hurried","turn","stand"}){var r=Test(p,shell,mode,skin);results.Add(r);csv.Add($"{p.name},{mode},{r.max*1000:F2},{r.sec:F3},{r.hits},{r.n},{r.point.x*1000:F1},{r.point.y*1000:F1},{r.point.z*1000:F1},{p.tri},{r.cycle:F6},{r.weight:F6},{r.bank:F6},{r.time:F6}");}
      var a=results.OrderByDescending(r=>r.max).First();if(a.max>.004f)problem++;Console.WriteLine($"{p.name,-20} {a.max*1000,7:F1} mm worst at ({a.point.x*1000:F0},{a.point.y*1000:F0},{a.point.z*1000:F0}), slow/norm/hurry {results[0].sec:F3}/{results[1].sec:F3}/{results[2].sec:F3}s; turn {results[3].sec:F3}; stand {results[4].sec:F3}");
      var show=a;if(!before&&File.Exists("Builds/D91/Before/overlap.csv")){var row=File.ReadAllLines("Builds/D91/Before/overlap.csv").Skip(1).Select(l=>l.Split(',')).Where(r=>r[0]==p.name&&r.Length>=14).OrderByDescending(r=>float.Parse(r[2],System.Globalization.CultureInfo.InvariantCulture)).FirstOrDefault();if(row!=null)show=show with{cycle=float.Parse(row[10],System.Globalization.CultureInfo.InvariantCulture),weight=float.Parse(row[11],System.Globalization.CultureInfo.InvariantCulture),bank=float.Parse(row[12],System.Globalization.CultureInfo.InvariantCulture),time=float.Parse(row[13],System.Globalization.CultureInfo.InvariantCulture)};}p.pose(show.cycle,show.weight,show.bank,show.time);if(skin!=null){skin.motion=CastHemPlan.Motion(show.weight);skin.Bake();}int x=id%7*w,y=id/7*h;Draw(p.bones,90,.92f,x+w*.5f,y+151,122,x,x+w,y+12,y+h);labels.Add(($"{p.name} / {a.max*1000:F0} mm",x+7,y+4,12));
    }File.WriteAllLines($"{dir}/overlap.csv",csv);Save($"{dir}/worst.png");Console.WriteLine($"D91 {problem}/21 had >4mm side overrun; measured 64 each full gait, 48 turn, 23 standing");if(!before&&problem>0)Environment.ExitCode=1;
 }
}
