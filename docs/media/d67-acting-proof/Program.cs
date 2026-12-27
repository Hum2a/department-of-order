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
 static int width,height;
 static byte[] pix; static bool silhouette; static List<(string text,int x,int y,int size)> labels=new();
 static float[] depth;
 static byte[][] pal=new string[]{"171325","30304a","fff1ce","dfaf53","9e652a","307672","8b1823","c62630","b96643","74372e","ec674d","472035","ecaa79","bf6552","894336","9dada8","483538","9b531a","193448","31586b","548287","f1d397","d8d0b9","b6ded3","7a2633","44172b","58302c","cacac0","e8bd86","364853","4e4159","f5ab3b","747c80","b4ad9c","27323a","53636b","244151","b58342","942e26","d6cbb1","77492e","485863","ffcb73","8cd6ca","151d24","fff3cc","bb8061","6f3e2c","ce893b","355066","42675b","ef482e"}.Select(Convert.FromHexString).ToArray();
 static void Begin(int w,int h){labels.Clear();width=w;height=h;pix=new byte[w*h*3];depth=new float[w*h];for(int i=0;i<w*h;i++){pix[i*3]=silhouette?(byte)238:(byte)47;pix[i*3+1]=silhouette?(byte)231:(byte)62;pix[i*3+2]=silhouette?(byte)211:(byte)70;depth[i]=-100;}}
 static void Save(string path){var im=BitmapSource.Create(width,height,96,96,PixelFormats.Rgb24,null,pix,width*3);var enc=new PngBitmapEncoder( );var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawImage(im,new System.Windows.Rect(0,0,width,height));foreach(var l in labels){var text=new FormattedText(l.text,System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new Typeface("Consolas"),l.size,silhouette?Brushes.Black:Brushes.White,1);dc.DrawText(text,new System.Windows.Point(l.x,l.y));}}var output=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);output.Render(visual);enc.Frames.Add(BitmapFrame.Create(output) );using var f=File.Create(path);enc.Save(f);}
 static void Draw(List<Transform> bones,float yaw,float pitch,float mid,float x,float y,float scale,int xmin,int xmax,int ymin,int ymax){
  var q=Quaternion.Euler(pitch,yaw,0);var key=N.Vector3.Normalize(new N.Vector3(-.68f,.8f,.71f));
  foreach(var bone in bones)if(bone.Visible)foreach(var m in bone.surfaces){
   var points=m.vs.Select(v=>{var a=q*(bone.Place(v)-new Vector3(0,mid,0));return new Vector3(x-scale*a.x,y-scale*a.y,a.z);}).ToArray();
   var normals=m.ns.Select(n=>(q*(bone.Place(n)-bone.Place(Vector3.zero))).n).ToArray();
   for(int i=0;i<m.tri.Count;i+=3){
    int ia=m.tri[i],ib=m.tri[i+1],ic=m.tri[i+2];var a=points[ia];var b=points[ib];var c=points[ic];var ab=b-a;var ac=c-a;
    float d=ab.x*ac.y-ac.x*ab.y;if(d<.0001)continue;var rgb=pal[(int)(m.uv[ia].x*32)];
    for(int px=(int)Max(xmin,Min(a.x,Min(b.x,c.x)));px<Min(xmax,1+Max(a.x,Max(b.x,c.x)));px++)
    for(int py=(int)Max(ymin,Min(a.y,Min(b.y,c.y)));py<Min(ymax,1+Max(a.y,Max(b.y,c.y)));py++){
     float dx=px+.5f-a.x,dy=py+.5f-a.y;float u=(dx*ac.y-dy*ac.x)/d,v=(dy*ab.x-dx*ab.y)/d,w=1-u-v;if(u<0||v<0||w<0)continue;
     float z=a.z+u*ab.z+v*ac.z;int k=py*width+px;if(depth[k]>=z)continue;depth[k]=z;
     var n=normals[ia]*w+normals[ib]*u+normals[ic]*v;float f=Sqrt(.53f+.67f*Max(0,N.Vector3.Dot(n,key)));
     for(int t=0;t<3;t++)pix[3*k+t]=silhouette?(byte)15:(byte)Math.Clamp(f*rgb[t]+Max(0,n.X-.4f)*(20+15*t),0,255);
    }
   }
  }
 }
 static Quaternion Turn(CastEndingPlan.V v)=>Quaternion.Euler(v.X,v.Y,v.Z);
 static Vector3 Vec(CastEndingPlan.V v)=>new(v.X,v.Y,v.Z);
 static Vector3 Norm(Vector3 v)=>Vector3.From(N.Vector3.Normalize(v.n));
 static void Prism(Transform b,Vector3 a,Vector3 c,float w,float d,int ink){
    var axis=Norm(c-a);var lateral=Vector3.Cross(Vector3.up,axis);lateral=lateral.n.LengthSquared()<.01f?new Vector3(1,0,0):Norm(lateral);
    var upper=Norm(Vector3.Cross(axis,lateral));var vs=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();int n=8;
    for(int e=0;e<2;e++)for(int i=0;i<n;i++){float t=(i+.5f)*PI*2/n;vs.Add((e==0?a:c)+lateral*(w*.5f*Cos(t))+upper*(d*.5f*Sin(t)));uv.Add(Portrait.Ink(ink));}
    for(int i=0;i<n;i++){int j=(i+1)%n;tri.AddRange(new[]{i,j,j+n,i,j+n,i+n});}for(int i=1;i<n-1;i++)tri.AddRange(new[]{0,i+1,i,n,n+i,n+i+1});
    var mesh=new Mesh();mesh.SetVertices(vs);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();b.surfaces.Add(mesh);
 }
 static void ObjectAt(Transform visual,CastEndingPlan.Hand state,Vector3 s){
    // Illustrative exterior prop bounds; the Unity set owns the actual prop mesh.
    switch(state){
      case CastEndingPlan.Hand.Key:
        for(int j=0;j<10;j++){float a=j*PI*2/10,b=(j+1)*PI*2/10;Prism(visual,s+new Vector3(.027f*Cos(a),0,.033f+.027f*Sin(a)),s+new Vector3(.027f*Cos(b),0,.033f+.027f*Sin(b)),.009f,.007f,3);}
        Prism(visual,s+new Vector3(0,0,.057f),s+new Vector3(0,0,.19f),.015f,.007f,3);Prism(visual,s+new Vector3(0,0,.17f),s+new Vector3(.033f,0,.17f),.014f,.008f,3);break;
      case CastEndingPlan.Hand.Badge:Prism(visual,s+new Vector3(0,0,.002f),s+new Vector3(0,0,.105f),.072f,.010f,3);Prism(visual,s+new Vector3(0,.007f,.04f),s+new Vector3(0,.007f,.075f),.047f,.006f,2);break;
      case CastEndingPlan.Hand.Form:case CastEndingPlan.Hand.Strip:Prism(visual,s+new Vector3(0,0,.003f),s+new Vector3(0,0,.20f),state==CastEndingPlan.Hand.Form?.15f:.08f,.002f,2);break;
      case CastEndingPlan.Hand.Cup:
        // Socket in handle, cup body offset away from the knuckles.
        Prism(visual,s+new Vector3(.082f,-.05f,.035f),s+new Vector3(.082f,.052f,.035f),.102f,.102f,2);
        for(int j=0;j<8;j++){float a=j*PI*2/8,b=(j+1)*PI*2/8;Prism(visual,s+new Vector3(.024f+.027f*Cos(a),.027f*Sin(a),.035f),s+new Vector3(.024f+.027f*Cos(b),.027f*Sin(b),.035f),.012f,.012f,2);}break;
      case CastEndingPlan.Hand.Handle:Prism(visual,s+new Vector3(-.09f,0,0),s+new Vector3(.09f,0,0),.018f,.018f,3);break;
    }
 }
 static Transform Grip(List<Transform> bones,Transform elbow,CastEndingPlan.Hand state,bool left,float forearm,int ink,float scale,bool prop,bool detached=false){
    if(state==CastEndingPlan.Hand.Rest||state==CastEndingPlan.Hand.Fire)return null;
    foreach(var b in bones)if(b.parent==elbow&&b.name!=null&&b.name.EndsWith("Ending original hand"))b.active=false;
    var root=new Transform{parent=elbow,name="Grip",localPosition=detached?Vector3.zero:new Vector3(0,-forearm+.005f,0),localRotation=detached?Quaternion.identity:Quaternion.Euler(90,0,0),localScale=Vector3.one*scale};bones.Add(root);
    Vector3 Mirror(CastEndingPlan.V a)=>new(left?-a.X:a.X,a.Y,a.Z);var cut=CastEndingGrip.Get(state);
    foreach(var part in cut.Fingers)Prism(root,Mirror(part.From),Mirror(part.To),part.Width,part.Depth,ink);
    if(prop){var p=new Transform{parent=root,name="Illustrative contact prop"};bones.Add(p);ObjectAt(p,state,Mirror(cut.Contact));}return root;
 }
 static (Citizen c,List<Transform> bones,Transform l,Transform r) Clerk(CastEndingPlan.Pose p){
   // Same authored generic Tailor profile dimensions, without pretending this
   // extra has a D54 signature head. Actual actor choice stays with the set.
   var c=new Citizen();var bones=new List<Transform>();Transform Joint(Transform parent,string name,Vector3 local){var b=new Transform{parent=parent,name=name,localPosition=local};bones.Add(b);return b;}
   void Shell(Transform b,int ink,params Vector4[] rows){var verts=new List<Vector3>();var uv=new List<Vector2>();var faces=new List<int>();const int n=12;
     foreach(var v in rows)for(int j=0;j<n;j++){float a=2*PI*(j+.5f)/n;verts.Add(new Vector3(v.y*Sin(a),v.x,v.w+v.z*Cos(a)));uv.Add(Portrait.Ink(ink));}
     for(int k=0;k<rows.Length-1;k++)for(int j=0;j<n;j++){int a=k*n+j,v=k*n+(j+1)%n;faces.AddRange(new[]{a,v,v+n,a,v+n,a+n});}int last=n*(rows.Length-1);for(int i=1;i<n-1;i++)faces.AddRange(new[]{0,i+1,i,last,last+i,last+i+1});var m=new Mesh();m.SetVertices(verts);m.SetUVs(0,uv);m.SetTriangles(faces,0);m.RecalculateNormals();b.surfaces.Add(m);}
   c.coat=Joint(c.transform,"Breath",Vector3.zero);c.coat.localRotation=Turn(p.Body);c.coat.localPosition=(Vector3.up-c.coat.localRotation*Vector3.up)*.89f;
   Shell(c.coat,29,new(.779f,.244f,.151f,-.006f),new(1.03f,.187f,.129f,0),new(1.27f,.212f,.143f,0),new(1.407f,.253f,.13f,-.014f),new(1.455f,.187f,.116f,-.006f),new(1.481f,.096f,.097f,0));
   c.head=Joint(c.coat,"Gaze",new(0,1.468f,0));c.head.localRotation=Turn(p.Head);
   Shell(c.head,12,new(.05f,.058f,.058f,.022f),new(.089f,.094f,.088f,.016f),new(.162f,.118f,.117f,0),new(.24f,.117f,.116f,-.005f),new(.30f,.092f,.094f,-.01f),new(.323f,.04f,.049f,-.014f));
   Shell(c.head,0,new(.243f,.115f,.10f,-.015f),new(.305f,.115f,.11f,-.012f),new(.35f,.06f,.05f,-.015f));
   foreach(int s in new[]{-1,1}){
     float x=s*.047f;Prism(c.head,new(x-.024f,.208f,.115f),new(x+.024f,.208f,.115f),.021f,.012f,2);
     Prism(c.head,new(x+p.EyeX*.008f,.197f+p.EyeY*.006f,.123f),new(x+p.EyeX*.008f,.216f+p.EyeY*.006f,.123f),.012f,.008f,0);
     Prism(c.head,new(x-.023f,.237f+(p.Mood==CastEndingPlan.Face.Alarmed?.012f:0),.118f),new(x+.023f,.233f,.118f),.009f,.007f,0);
     var arm=Joint(c.coat,"Sleeve",new(s*.238f,1.392f,0));arm.localRotation=Turn(s<0?p.ArmL:p.ArmR);Prism(arm,new(0,.025f,0),new(0,-.282f,0),.151f,.196f,29);
     var elbow=Joint(arm,"Elbow",new(0,-.282f,0));elbow.localRotation=Turn(s<0?p.ElbowL:p.ElbowR);Prism(elbow,new(0,0,0),new(0,-.223f,0),.135f,.162f,29);
     var h=s<0?p.Left:p.Right;Grip(bones,elbow,h==CastEndingPlan.Hand.Rest?CastEndingPlan.Hand.Open:h,s<0,.223f,12,1,true);
     var leg=Joint(c.transform,"Leg",new(s*.105f,.84f,0));Prism(leg,Vector3.zero,new(0,-.75f,0),.151f,.16f,0);Prism(leg,new(0,-.76f,-.04f),new(0,-.76f,.16f),.145f,.08f,0);
   }
   Prism(c.head,new(-.03f,.108f,.12f),new(.03f,.108f,.12f),p.Mood==CastEndingPlan.Face.Delighted?.016f:.009f,.006f,0);
   return(c,bones,null,null);
 } static (Citizen c,List<Transform> bones,Transform l,Transform r) ActorAt(CastEndingPlan.Actor actor,CastEndingPlan.Pose p,bool prop=true){
    if(actor==CastEndingPlan.Actor.NewClerk)return Clerk(p);Citizen c;List<Transform> bones;float hip,forearm,scale;int ink;
    if(actor==CastEndingPlan.Actor.Vale||actor==CastEndingPlan.Actor.Malk){bool vale=actor==CastEndingPlan.Actor.Vale;var a=new PairCut(vale);a.Form((Expression)p.Mood,p.Talk,p.EyeX,p.EyeY);c=a.Person;bones=a.bones;hip=.89f;forearm=.223f;ink=vale?0:12;scale=vale?1:.9f;}
    else {int style=actor==CastEndingPlan.Actor.Nima?6:11;var a=new Study.Cut(style);a.Form(p.Mood==CastEndingPlan.Face.WornSmile?Expression.Neutral:(Expression)p.Mood,0,false,p.Talk,p.EyeX,p.EyeY,p.Mood==CastEndingPlan.Face.WornSmile);c=a.Person;bones=a.bones;hip=CastDesign.Of(style).Hip*.001f;forearm=CastDesign.Of(style).Forearm*.001f;ink=CastDesign.Of(style).Skin;scale=style==11?.72f:1;if(style==11)forearm*=1.22f;}
    var tilt=Turn(p.Body);float lower=actor==CastEndingPlan.Actor.Vale||actor==CastEndingPlan.Actor.Malk?0:c.left.localPosition.y-hip;
    c.coat.localPosition=Vector3.up*lower+(Vector3.up-tilt*Vector3.up)*hip;c.coat.localRotation=tilt;c.head.localRotation=Turn(p.Head);
    c.armL.localRotation=Turn(p.ArmL);c.armR.localRotation=Turn(p.ArmR);c.handL.localRotation=Turn(p.ElbowL);c.handR.localRotation=Turn(p.ElbowR);
    var l=Grip(bones,c.handL,p.Left,true,forearm,ink,scale,prop);var r=Grip(bones,c.handR,p.Right,false,forearm,ink,scale,prop);return(c,bones,l,r);
 }
 static bool badGeometry; static readonly Dictionary<Transform,List<(Vector3[] vs,N.Vector3 mn,N.Vector3 mx,List<int> tri)>> cache=new();
 static bool Inside(Vector3 point,Transform bone){
    if(!cache.TryGetValue(bone,out var meshes)){
      meshes=new();foreach(var source in bone.surfaces){var vertices=source.vs.Select(bone.Place).ToArray();if(vertices.Length==0)continue;meshes.Add((vertices,vertices.Select(x=>x.n).Aggregate(N.Vector3.Min),vertices.Select(x=>x.n).Aggregate(N.Vector3.Max),source.tri));}cache[bone]=meshes;
    }
    foreach(var mesh in meshes){var vertices=mesh.vs;var mn=mesh.mn;var mx=mesh.mx;var q=point.n;
      if(q.X<mn.X||q.X>mx.X||q.Y<mn.Y||q.Y>mx.Y||q.Z<mn.Z||q.Z>mx.Z)continue;
      // Count only oriented front entry and back exit intersections. Multiple
      // closed cut-paper components in one mesh can overlap; a signed winding
      // along a non-axis ray detects either independently without parity cancel.
      var ray=N.Vector3.Normalize(new N.Vector3(.947f,.27f,.16f));int winding=0;
      for(int k=0;k<mesh.tri.Count;k+=3){var a=vertices[mesh.tri[k]].n;var b=vertices[mesh.tri[k+1]].n;var c=vertices[mesh.tri[k+2]].n;var e=b-a;var f=c-a;var h=N.Vector3.Cross(ray,f);float det=N.Vector3.Dot(e,h);if(Abs(det)<1e-9f)continue;float inv=1/det;var s=q-a;float u=inv*N.Vector3.Dot(s,h);if(u<0||u>1)continue;var t=N.Vector3.Cross(s,e);float v=inv*N.Vector3.Dot(ray,t);if(v<0||u+v>1)continue;if(inv*N.Vector3.Dot(f,t)>1e-6f)winding+=det>0?1:-1;}
      if(winding!=0)return true;
    }return false;
 }
 static void Adjacent(){
   int sampled=0,body=0,head=0,prop=0;
   for(int shot=6;shot<=7;shot++){
    var tracks=CastEndingPlan.All.Where(t=>t.Ending=="Consolidation"&&t.Shot==shot).ToArray();
    foreach(float t in tracks.SelectMany(x=>x.Keys).Select(k=>k.Time).Concat(tracks.SelectMany(x=>x.Keys).Select(k=>k.Time-.35f)).Where(t=>t>=tracks[0].Start).Distinct()){
      cache.Clear();var cast=tracks.Select(track=>{var a=ActorAt(track.Person,track.At(t,false));a.c.transform.localPosition=track.Person==CastEndingPlan.Actor.Sable?new Vector3(.56f,.2f,.04f):track.Person==CastEndingPlan.Actor.Vale?new Vector3(-.60f,0,.06f):new Vector3(0,0,-.04f);return (track.Person,a);}).ToArray();
      foreach(var actor in cast)foreach(var hand in new[]{actor.a.l,actor.a.r}.Where(v=>v!=null)){
        sampled++;bool hb=false,hc=false,hp=false;foreach(var other in cast.Where(x=>x.Person!=actor.Person)){
          foreach(var m in hand.surfaces)foreach(var v in m.vs){var w=hand.Place(v);if(Inside(w,other.a.c.head))hb=true;if(Inside(w,other.a.c.coat))hc=true;}
          foreach(var child in actor.a.bones.Where(b=>b.parent==hand&&b.name=="Illustrative contact prop"))foreach(var m in child.surfaces)foreach(var v in m.vs){var w=child.Place(v);if(Inside(w,other.a.c.head)||Inside(w,other.a.c.coat))hp=true;}
        }
        if(hb)head++;if(hc)body++;if(hp)prop++;if(hb||hc||hp)Console.WriteLine($"Adjacent risk C{shot} {actor.Person} {t:F2}: head={hb} coat={hc} illustrative-prop={hp}");
      }
    }
   }if(head+body+prop>0)badGeometry=true;Console.WriteLine($"D67 C6/C7 adjacent marks diagnostic: {sampled} active grips, {head} neighbour head, {body} neighbour coat, {prop} illustrative prop neighbour intersections; stage y/z and true camera require Unity check.");
 } static void Clearance(){int count=0,hits=0;foreach(var track in CastEndingPlan.All.Where(t=>!t.HandsOnly&&t.Person!=CastEndingPlan.Actor.NewClerk)){
   var worst=new List<string>();foreach(float t in track.Keys.Select(k=>k.Time).Concat(track.Keys.Skip(1).Select(k=>k.Time-.35f)).Where(s=>s>=track.Start).Distinct()){
      cache.Clear();var p=track.At(t,false);var a=ActorAt(track.Person,p,false);foreach(var hand in new[]{a.l,a.r}.Where(x=>x!=null)){
       count++;int bad=0;foreach(var m in hand.surfaces)foreach(var v in m.vs){var w=hand.Place(v);if(Inside(w,a.c.head)||Inside(w,a.c.coat))bad++;}
       if(bad>0){hits++;worst.Add($"{t:F2}:{bad}");}
      }
   }if(worst.Count>0)Console.WriteLine($"Risk {track.Ending} S{track.Shot} {track.Person}: {string.Join(',',worst)}");
  }if(hits>0)badGeometry=true;Console.WriteLine($"D67 mesh vertex-in-coat/head diagnostic: {count} active grip samples, {hits} with at least one inside vertex; excludes original ladle/rest and independent stage props.");}
 static void Rect(int x,int y,int w,int h,byte r,byte g,byte b){for(int px=MaxI(x,0);px<Math.Min(width,x+w);px++)for(int py=MaxI(y,0);py<Math.Min(height,y+h);py++){int k=(py*width+px)*3;pix[k]=r;pix[k+1]=g;pix[k+2]=b;}}
 static int MaxI(int a,int b)=>Math.Max(a,b);
 static void Oval2(int x,int y,int rx,int ry,byte r,byte g,byte b){for(int px=x-rx;px<=x+rx;px++)for(int py=y-ry;py<=y+ry;py++){if(px<0||py<0||px>=width||py>=height)continue;float a=(px-x)/(float)rx,v=(py-y)/(float)ry;if(a*a+v*v>1)continue;int k=(py*width+px)*3;pix[k]=r;pix[k+1]=g;pix[k+2]=b;}}
 static void SetBackdrop(string ending,int shot,int x,int y,int w,int h){
  if(ending=="Consolidation"){
    byte tone=(byte)(shot<4?83:39);Rect(x+6,y+4,w-12,h-8,tone,(byte)(tone*.83f),(byte)(tone*.70f));
    if(shot==1||shot==3||shot>=6){Rect(x+w/2-124,y+7,248,h-14,55,45,38);Rect(x+w/2-114,y+14,228,h-24,71,61,49);Rect(x+w/2-8,y+14,16,h-24,48,43,39);Oval2(x+w/2,y+30,22,18,151,28,34);}
    if(shot==4){for(int i=0;i<5;i++){int inset=i*37;Rect(x+inset+6,y+inset+6,w-12-inset*2,h-12-inset*2,(byte)(67-i*8),(byte)(62-i*8),(byte)(56-i*8));}Oval2(x+w/2,y+72,16,13,176,32,39);}
    if(shot==2||shot==5){Rect(x+25,y+15,w-50,h-30,105,79,46);Rect(x+30,y+19,w-60,h-38,126,93,58);}
    if(shot>=6){Rect(x+5,y+6,60,h-12,28,19,22);Rect(x+w-65,y+6,60,h-12,28,19,22);}
  }else if(ending=="Betrayal"){
    Rect(x+5,y+5,w-10,h-10,190,168,129);for(int i=0;i<9;i++)Rect(x+5,y+10+i*35,w-10,2,172,151,117);
    Rect(x+60,y+6,110,h-55,121,30,44);Rect(x+w-170,y+6,110,h-55,121,30,44);Rect(x+64,y+7,7,h-58,199,102,70);Rect(x+w-166,y+7,7,h-58,199,102,70);
    if(shot==1){Rect(x+w/2-57,y+40,114,35,231,210,163);Rect(x+w/2-50,y+70,100,4,147,108,63);}
    if(shot==3){Rect(x+25,y+h-88,113,70,133,85,39);Oval2(x+81,y+h-88,59,13,184,140,74);Oval2(x+81,y+h-88,49,8,35,32,25);}
    if(shot==7){Rect(x+5,y+h-77,w-10,72,118,106,92);Oval2(x+w/2,y+h-34,145,24,67,98,111);Rect(x+w/2-45,y+h-48,103,18,200,177,125);}
  }else{
    Rect(x+5,y+5,w-10,h-10,shot==2?(byte)24:(byte)48,shot==2?(byte)37:(byte)49,shot==2?(byte)44:(byte)47);
    Rect(x+18,y+20,126,h-38,26,30,32);Rect(x+w-146,y+20,126,h-38,28,32,34);
    if(shot==1||shot==6||shot==7){Oval2(x+68,y+h-50,51,40,120,61,28);Oval2(x+68,y+h-66,29,54,185,92,35);Oval2(x+69,y+h-62,13,29,236,173,57);Rect(x+12,y+h-25,110,13,49,35,26);}
    if(shot==2||shot==3||shot==4||shot==6){int n=shot==2?5:shot==3?4:shot==4?3:1;for(int i=0;i<n;i++){int px=x+w-130+(i%2)*52,py=y+85+(i/2)*61;Oval2(px,py,17,21,82,89,86);Rect(px-23,py+15,46,82,67,73,74);}}
  }
 } static void Main(string[] args){if(args.Length>0&&args[0]=="clearance"){Clearance();Adjacent();if(badGeometry)Environment.ExitCode=1;return;}Directory.CreateDirectory("Builds/D67/Study");
  foreach(var ending in new[]{"Consolidation","Betrayal","Collapse"}){
    int w=510,h=330;Begin(w*4,h*2);for(int shot=1;shot<=7;shot++){
      int x=(shot-1)%4*w,y=(shot-1)/4*h;var tracks=CastEndingPlan.All.Where(t=>t.Ending==ending&&t.Shot==shot).ToArray();
      // Consistent color progression: ceremony, closure and night. No words in image.
      byte[] bg=ending=="Consolidation"?(shot>=5?new byte[]{76,23,26}:new byte[]{64,62,56}):ending=="Betrayal"?new byte[]{163,137,101}:(shot<2||shot==7?new byte[]{81,57,41}:new byte[]{30,45,57});
      for(int px=x;px<x+w;px++)for(int py=y;py<y+h;py++){int k=(py*width+px)*3;for(int j=0;j<3;j++)pix[k+j]=(byte)(bg[j]*(.70+.30*(1-(py-y)/(float)h)));}
      SetBackdrop(ending,shot,x,y,w,h);if(tracks.Length==0)continue;
      if(tracks.All(t=>t.HandsOnly)){
       int i=0;foreach(var track in tracks){var pose=track.At(track.Still,false);var left=pose.Left!=CastEndingPlan.Hand.Rest;var hand=left?pose.Left:pose.Right;var mount=new Transform{localPosition=new Vector3((i-(tracks.Length-1)*.5f)*.36f,0,0),localRotation=hand==CastEndingPlan.Hand.Cup?Quaternion.Euler(0,-12,0):Quaternion.Euler(-55,left?22:-14,left?15:-12)};var list=new List<Transform>{mount};Prism(mount,new Vector3(0,0,-.27f),Vector3.zero,.11f,.10f,track.Person==CastEndingPlan.Actor.Vale?6:track.Person==CastEndingPlan.Actor.Malk?19:track.Person==CastEndingPlan.Actor.Nima?6:24);int ink=track.Person==CastEndingPlan.Actor.Vale?0:track.Person==CastEndingPlan.Actor.Nima?8:12;Grip(list,mount,hand,left,0,ink,1,true,true);Draw(list,0,-10,0,x+w*.5f,y+h*.58f,440,x+5,x+w-5,y+5,y+h-5);i++;}continue;
      }
      var visible=tracks.Where(t=>!t.HandsOnly).ToArray();if(ending=="Consolidation")visible=visible.OrderBy(t=>t.Person==CastEndingPlan.Actor.Sable?0:t.Person==CastEndingPlan.Actor.Malk?1:2).ToArray();int index=0;
      foreach(var track in visible){float sample=track.Still;if(ending=="Betrayal"&&shot==2)sample=10.6f;if(ending=="Collapse"&&shot==7)sample=55.3f;if(ending=="Betrayal"&&shot==3)sample=16.9f;var pose=track.At(sample,false);var a=ActorAt(track.Person,pose);a.c.transform.localPosition=ending=="Consolidation"&&shot>=6?(track.Person==CastEndingPlan.Actor.Sable?new Vector3(.56f,.2f,.04f):track.Person==CastEndingPlan.Actor.Vale?new Vector3(-.60f,0,.06f):new Vector3(0,0,-.04f)):new Vector3(((visible.Length-1)*.5f-index)*.76f,0,0);
        if(ending=="Consolidation"&&shot==4||ending=="Betrayal"&&shot>=5&&track.Person==CastEndingPlan.Actor.NewClerk)a.c.transform.localRotation=Quaternion.Euler(0,180,0);float scale=ending=="Consolidation"&&shot>=6?190:visible.Length>1?225:280;float mid=ending=="Consolidation"&&shot>=6?1.25f:track.Person==CastEndingPlan.Actor.Sable?1.05f:1.28f;
        Draw(a.bones,-8,0,mid,x+w*.5f,y+h*.52f,scale,x+5,x+w-5,y+5,y+h-5);index++;
      }
    }SetBackdrop(ending,7,w*3,h,w,h);var final=CastEndingPlan.All.Where(t=>t.Ending==ending&&t.Shot==7&&!t.HandsOnly).LastOrDefault();if(ending=="Betrayal"){Oval2(w*3+w/2,h+h/2,210,75,55,83,100);Rect(w*3+w/2-89,h+h/2-15,178,48,213,191,141);Rect(w*3+w/2-68,h+h/2+25,150,3,146,126,92);}else if(final!=null){var a=ActorAt(final.Person,final.At(ending=="Collapse"?56.3f:final.Still,false));float mid=a.c.head.Place(Vector3.zero).y;Draw(a.bones,0,0,mid,w*3+w*.5f,h+h*.55f,450,w*3+5,w*4-5,h+5,h*2-5);}Save($"Builds/D67/Study/{ending}.png");
  }
 }
}
