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
 static (Citizen c,List<Transform> bones,Transform l,Transform r) ActorAt(CastEndingPlan.Actor actor,CastEndingPlan.Pose p,bool prop=true){
    Citizen c;List<Transform> bones;float hip,forearm,scale;int ink;
    if(actor==CastEndingPlan.Actor.Vale||actor==CastEndingPlan.Actor.Malk){bool vale=actor==CastEndingPlan.Actor.Vale;var a=new PairCut(vale);a.Form((Expression)p.Mood,p.Talk,p.EyeX,p.EyeY);c=a.Person;bones=a.bones;hip=.89f;forearm=.223f;ink=vale?0:12;scale=vale?1:.9f;}
    else {int style=actor==CastEndingPlan.Actor.NewClerk?12:actor==CastEndingPlan.Actor.Nima?6:11;var a=new Study.Cut(style);a.Form((Expression)p.Mood,0,false,p.Talk,p.EyeX,p.EyeY);c=a.Person;bones=a.bones;hip=CastDesign.Of(style).Hip*.001f;forearm=CastDesign.Of(style).Forearm*.001f;ink=CastDesign.Of(style).Skin;scale=style==11?.72f:1;if(style==11)forearm*=1.22f;}
    var tilt=Turn(p.Body);float lower=actor==CastEndingPlan.Actor.Vale||actor==CastEndingPlan.Actor.Malk?0:c.left.localPosition.y-hip;
    c.coat.localPosition=Vector3.up*lower+(Vector3.up-tilt*Vector3.up)*hip;c.coat.localRotation=tilt;c.head.localRotation=Turn(p.Head);
    c.armL.localRotation=Turn(p.ArmL);c.armR.localRotation=Turn(p.ArmR);c.handL.localRotation=Turn(p.ElbowL);c.handR.localRotation=Turn(p.ElbowR);
    var l=Grip(bones,c.handL,p.Left,true,forearm,ink,scale,prop);var r=Grip(bones,c.handR,p.Right,false,forearm,ink,scale,prop);return(c,bones,l,r);
 }
 static readonly Dictionary<Transform,List<(Vector3[] vs,N.Vector3 mn,N.Vector3 mx,List<int> tri)>> cache=new();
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
 } static (Citizen c,List<Transform> bones,int total) Extra(int style,Expression mood){var a=new Study.Cut(style);a.Form(mood);return(a.Person,a.bones,a.total);}
 static (Citizen c,List<Transform> bones,int count) Model(int style,Expression mood){if(style==0){var a=new PairCut(false);a.Form(mood);return(a.Person,a.bones,a.total);}return Extra(style,mood);}
 static (float lo,float hi) Height(List<Transform> bones){var ys=bones.Where(b=>b.Visible).SelectMany(b=>b.surfaces.SelectMany(m=>m.vs.Select(v=>b.Place(v).y))).ToArray();return(ys.Min(),ys.Max());}
 static void ProofModels(){
    int[] styles={0,11,12,13,14,15,16};const int w=310,h=320;Begin(w*3,h*styles.Length);
    for(int y=0;y<styles.Length;y++){int s=styles[y];var mood=s==13||s==14?Expression.Exhausted:Expression.Neutral;var a=Model(s,mood);
      string name=s==0?"Malk":CastDesign.Of(s).Name;labels.Add((name,10,y*h+8,16));
      for(int i=0;i<3;i++){int x=i*w;Draw(a.bones,i*90,0,1.0f,x+w/2,y*h+164,143,x+3,x+w-3,y*h+24,y*h+h-3);}
      int max=Enum.GetValues<Expression>().Select(m=>Model(s,m).count).Max();if(s>=12){int verts=a.bones.Sum(b=>b.surfaces.Sum(m=>m.vs.Count));Console.WriteLine($"D90 {name}: maximum {max} triangles; 7 expressions; {verts} neutral vertices, raw vertex/index upper estimate {(verts*32+max*12)/1048576f:F3} MiB");if(max+128>(s==12?12000:3800))Environment.ExitCode=1;}
    }
    Save("Builds/D90/Study/d90-turnarounds.png");
    silhouette=true;Begin(145*styles.Length,3*104);for(int i=0;i<styles.Length;i++){var a=Model(styles[i],styles[i]==13||styles[i]==14?Expression.Exhausted:Expression.Neutral);var hh=Height(a.bones);for(int row=0;row<3;row++)Draw(a.bones,row*90,0,hh.lo,i*145+72,row*104+88,60/(hh.hi-hh.lo),i*145+3,(i+1)*145-3,row*104+3,(row+1)*104-3);}
    int minDifference=int.MaxValue;for(int a=0;a<styles.Length;a++)for(int b=a+1;b<styles.Length;b++){int diff=0;for(int yy=0;yy<height;yy++)for(int xx=0;xx<145;xx++){bool A=pix[3*(yy*width+a*145+xx)]<32,B=pix[3*(yy*width+b*145+xx)]<32;if(A!=B)diff++;}minDifference=Math.Min(minDifference,diff);}Console.WriteLine($"D90 black 60px masks: {styles.Length*(styles.Length-1)/2} pairs, minimum {minDifference} differing pixels across all three views");if(minDifference<15)Environment.ExitCode=1;Save("Builds/D90/Study/d90-blind-60px.png");silhouette=false;
    Begin(5*240,2*285);for(int i=0;i<5;i++){int style=12+i;var a=Model(style,style==13||style==14?Expression.Exhausted:Expression.Neutral);var c=a.c.head.Place(Vector3.zero);Draw(a.bones,0,0,c.y,i*240+120+c.x*500,142,500,i*240,(i+1)*240,0,285);var b=Model(style,style==12?Expression.Delighted:style==13||style==14?Expression.Sulking:Expression.Suspicious);var d=b.c.head.Place(Vector3.zero);Draw(b.bones,0,0,d.y,i*240+120+d.x*500,427,500,i*240,(i+1)*240,285,570);}
    Save("Builds/D90/Study/d90-faces.png");
 }
 static System.Text.Json.JsonElement E(System.Text.Json.JsonElement e,string key)=>e.TryGetProperty(key,out var result)?result:default;
 static float F(System.Text.Json.JsonElement e,string key,float fallback=0)=>E(e,key).ValueKind==System.Text.Json.JsonValueKind.Number?E(e,key).GetSingle():fallback;
 static string S(System.Text.Json.JsonElement e,string key,string fallback="")=>E(e,key).ValueKind==System.Text.Json.JsonValueKind.String?E(e,key).GetString()??fallback:fallback;
 static float[] LineAt(System.Text.Json.JsonElement rows,float time){var a=rows.EnumerateArray().Select(x=>x.EnumerateArray().Select(v=>v.GetSingle()).ToArray()).ToArray();if(a.Length==0)return Array.Empty<float>();if(time<=a[0][0])return a[0];for(int i=1;i<a.Length;i++){if(time>a[i][0])continue;float u=(time-a[i-1][0])/(a[i][0]-a[i-1][0]);u=Math.Clamp(u,0,1);u=u*u*(3-2*u);var r=a[i-1].ToArray();for(int k=1;k<r.Length;k++)r[k]+=u*(a[i][k]-r[k]);return r;}return a[^1];}
 static Expression MoodAt(System.Text.Json.JsonElement e,float t){var a=E(e,"mood");Expression mood=Expression.Neutral;if(a.ValueKind==System.Text.Json.JsonValueKind.Array)foreach(var row in a.EnumerateArray()){if(row[0].GetSingle()>t)break;Enum.TryParse(row[1].GetString(),out mood);}return mood;}
 static Vector3 At(System.Text.Json.JsonElement e,float t){var a=E(e,"keys");if(a.ValueKind==System.Text.Json.JsonValueKind.Array){var r=LineAt(a,t);if(r.Length>=4)return new(r[1],r[2],r[3]);}return new(F(e,"x"),F(e,"y"),F(e,"z"));}
 static void Project(List<Transform> bones,float[] cam,int x,int y,int w,int h){
    var eye=new N.Vector3(cam[1],cam[2],cam[3]);var target=new N.Vector3(cam[4],cam[5],cam[6]);var forward=N.Vector3.Normalize(target-eye);var right=N.Vector3.Normalize(N.Vector3.Cross(N.Vector3.UnitY,forward));var up=N.Vector3.Cross(forward,right);float f=h*.5f/Tan(cam[7]*PI/360);var key=N.Vector3.Normalize(new N.Vector3(-.68f,.8f,-.71f));
    foreach(var bone in bones)if(bone.Visible)foreach(var m in bone.surfaces){var points=m.vs.Select(v=>{var a=bone.Place(v).n-eye;float z=N.Vector3.Dot(a,forward);return new Vector3(x+w*.5f+f*N.Vector3.Dot(a,right)/Max(z,.01f),y+h*.5f-f*N.Vector3.Dot(a,up)/Max(z,.01f),-z);}).ToArray();var normals=m.ns.Select(n=>(bone.Place(n)-bone.Place(Vector3.zero)).n).ToArray();
      for(int i=0;i<m.tri.Count;i+=3){int ia=m.tri[i],ib=m.tri[i+1],ic=m.tri[i+2];var a=points[ia];var b=points[ib];var c=points[ic];if(a.z>-.01f||b.z>-.01f||c.z>-.01f)continue;var ab=b-a;var ac=c-a;float d=ab.x*ac.y-ac.x*ab.y;if(d<.0001f)continue;var rgb=pal[(int)(m.uv[ia].x*32)];
        for(int px=(int)Max(x,Min(a.x,Min(b.x,c.x)));px<Min(x+w,1+Max(a.x,Max(b.x,c.x)));px++)for(int py=(int)Max(y,Min(a.y,Min(b.y,c.y)));py<Min(y+h,1+Max(a.y,Max(b.y,c.y)));py++){float dx=px+.5f-a.x,dy=py+.5f-a.y;float u=(dx*ac.y-dy*ac.x)/d,v=(dy*ab.x-dx*ab.y)/d,q=1-u-v;if(u<0||v<0||q<0)continue;float z=a.z+u*ab.z+v*ac.z;int k=py*width+px;if(depth[k]>=z)continue;depth[k]=z;var n=normals[ia]*q+normals[ib]*u+normals[ic]*v;float shade=Sqrt(.52f+.68f*Max(0,N.Vector3.Dot(n,key)));for(int ch=0;ch<3;ch++)pix[k*3+ch]=(byte)Math.Clamp(shade*rgb[ch],0,255);}
      }
    }
 }
 static List<Transform> StageMarker(string who,int shot,Vector3 at){var list=new List<Transform>();var root=new Transform{localPosition=at};list.Add(root);if(who.StartsWith("Worker")){
      // Ladder behind the performer, schematic geometry aligned to their exact source mark.
      for(int s=-1;s<=1;s+=2)Prism(root,new(s*.18f,-at.y,.15f),new(s*.18f,1.0f,.15f),.065f,.065f,4);for(float y=-at.y;y<1;y+=.28f)Prism(root,new(-.18f,y,.15f),new(.18f,y,.15f),.045f,.055f,4);
    }return list;}
 static void ShotProof(){
    using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Shots.json"));var endings=json.RootElement.GetProperty("endings").EnumerateArray().ToArray();
    var panels=new[]{("Betrayal",1,4f),("Betrayal",4,26f),("Betrayal",7,50.6f),("Betrayal",7,54.7f),("Collapse",1,4.2f),("Collapse",2,12.6f),("Collapse",6,42.4f),("Collapse",7,56.3f)};
    int w=640,h=360;Begin(w*2,h*4);for(int i=0;i<panels.Length;i++){var (ending,number,t)=panels[i];int x=(i%2)*w,y=i/2*h;var e=endings.First(a=>S(a,"id")==ending);var shot=E(e,"shots")[number-1];var cam=LineAt(E(shot,"cam"),t);
      SetBackdrop(ending,number,x,y,w,h); // schematic context only; camera marks and geometry below are exact.
      foreach(var actor in E(shot,"actors").EnumerateArray()){
         string who=S(actor,"who"),name=S(actor,"name",who);int style=who switch{"NewClerk"=>12,"QueueA"=>13,"QueueB"=>14,"WorkerL"=>15,"WorkerR"=>16,"Sable"=>11,"Malk"=>0,"Vale"=>1,"Nima"=>6,"QueueC"=>5,"QueueD"=>7,"QueueE"=>8,"Passer"=>7,"Minister"=>10,_=>-1};if(style<0)continue;
         // New front cuts only. Distant duplicate queue roles use other existing shapes in the proof.
         if(style==13&&name!="Queue 1")style=8;if(style==14&&name!="Queue 2")style=5;
         Citizen c;List<Transform> bones;
         if(Enum.TryParse<CastEndingPlan.Actor>(who,out var role)&&CastEndingPlan.TryPose(ending,number,role,t,false,out var pose)){var a=ActorAt(role,pose);c=a.c;bones=a.bones;}
         else{var a=style==1?new PairCut(true):null;if(a!=null){a.Form(MoodAt(actor,t));c=a.Person;bones=a.bones;}else{var b=Model(style,style==13||style==14?Expression.Exhausted:MoodAt(actor,t));c=b.c;bones=b.bones;}}
         var spot=At(actor,t);c.transform.localPosition=spot;c.transform.localRotation=Quaternion.Euler(0,F(actor,"back")>0?0:180,0);
         // Worker sleeves reach for the already-planned banner. No grip is welded onto the old crowd prop.
         if(style==15||style==16){Project(StageMarker(who,number,spot),cam,x,y,w,h);}
         Project(bones,cam,x,y,w,h);
      }
      labels.Add(($"{ending} S{number} / {t:F1}s / source camera/marks; schematic set",x+8,y+8,13));
    }
    Save("Builds/D90/Study/d90-shot-marks.png");
 }
 static void BadgeCheck(){int samples=0,hits=0;var track=CastEndingPlan.Find("Betrayal",4,CastEndingPlan.Actor.NewClerk);foreach(float t in track.Keys.Select(k=>k.Time).Concat(track.Keys.Skip(1).Select(k=>k.Time-.34f)).Where(t=>t>=track.Start).Distinct()){
    cache.Clear();var a=ActorAt(track.Person,track.At(t,false),false);foreach(var hand in new[]{a.l,a.r}.Where(x=>x!=null)){samples++;bool risk=false;foreach(var m in hand.surfaces)foreach(var v in m.vs){var w=hand.Place(v);if(Inside(w,a.c.head)||Inside(w,a.c.coat))risk=true;}if(risk){hits++;Console.WriteLine($"Clerk grip collision {t:F2}");}}
  }Console.WriteLine($"D90 clerk original-source grip diagnostic: {samples} samples, {hits} coat/head penetrations");if(hits>0||samples==0)Environment.ExitCode=1;
  if(track.At(25.79f,false).Right!=CastEndingPlan.Hand.Open||track.At(25.8f,false).Right!=CastEndingPlan.Hand.Badge||track.At(27f,false).Right!=CastEndingPlan.Hand.Open)Environment.ExitCode=1;
 }
 static void Main(){Directory.CreateDirectory("Builds/D90/Study");ProofModels();ShotProof();BadgeCheck();}
}
