using System.IO;
using DepartmentOfOrder.Editor;
using Veyr;
using UnityEngine;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.MathF;
using N=System.Numerics;

class Preview {
 static int width,height;
 static byte[] pix; static bool silhouette; static List<(string text,int x,int y,int size)> labels=new();
 static float[] depth;
 static byte[][] pal=new string[]{"171325","30304a","fff1ce","dfaf53","9e652a","307672","8b1823","c62630","b96643","74372e","ec674d","472035","ecaa79","bf6552","894336","9dada8","483538","9b531a","193448","31586b","548287","f1d397","d8d0b9","b6ded3","7a2633","44172b","58302c","cacac0","e8bd86","364853","4e4159","f5ab3b"}.Select(Convert.FromHexString).ToArray();
 static void Begin(int w,int h){labels.Clear();width=w;height=h;pix=new byte[w*h*3];depth=new float[w*h];for(int i=0;i<w*h;i++){pix[i*3]=silhouette?(byte)238:(byte)47;pix[i*3+1]=silhouette?(byte)231:(byte)62;pix[i*3+2]=silhouette?(byte)211:(byte)70;depth[i]=-100;}}
 static void Save(string path){var im=BitmapSource.Create(width,height,96,96,PixelFormats.Rgb24,null,pix,width*3);var enc=new PngBitmapEncoder( );var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawImage(im,new System.Windows.Rect(0,0,width,height));using(var file=File.OpenRead("docs/media/d54-ensemble-nine-cuts.png")){var pair=BitmapFrame.Create(file,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);dc.DrawImage(pair,new System.Windows.Rect(8,28,pair.PixelWidth,pair.PixelHeight));}foreach(var l in labels){var text=new FormattedText(l.text,System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new Typeface("Consolas"),l.size,silhouette?Brushes.Black:Brushes.White,1);dc.DrawText(text,new System.Windows.Point(l.x,l.y));}}var output=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);output.Render(visual);enc.Frames.Add(BitmapFrame.Create(output) );using var f=File.Create(path);enc.Save(f);}
 static void Draw(Study.Cut cut,float yaw,float pitch,float mid,float x,float y,float scale,int xmin,int xmax,int ymin,int ymax){
  var q=Quaternion.Euler(pitch,yaw,0);var key=N.Vector3.Normalize(new N.Vector3(-.68f,.8f,.71f));
  foreach(var bone in cut.bones)if(bone.Visible)foreach(var m in bone.surfaces){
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
 static void Main(){
  // One sheet: earlier named cast silhouettes, then twelve actual new source
  // cuts in muted colour, their black 60px outlines and their small habits.
  Begin(1320,1540);labels.Add(("NINE SIGNATORIES — previous silhouette study (comparison only)",18,4,17));
  long bytes=0;int vertices=0,triangles=0;
  for(int id=0;id<12;id++){
   var p=CastCrowdPlan.Of(id);var cut=new Study.Cut(id);cut.Form(.9f);
   int col=id%4,row=id/4,x=col*330,y=194+row*448;
   labels.Add(($"{CastCrowdPlan.FamilyName(p.Family)} {id%4+1} / {p.Name}",x+10,y+14,16));
   labels.Add(($"age {p.Age} · {p.HairStyle} · {p.Clothes}",x+10,y+37,13));
   Draw(cut,-12,0,1f,x+115,y+243,161,x,x+225,y+63,y+438);
   // Use 60 exact pixels of world geometry per outline.
   for(int px=x+225;px<x+325;px++)for(int py=y+130;py<y+216;py++){int k=(py*width+px)*3;pix[k]=238;pix[k+1]=231;pix[k+2]=211;}
   var pts=cut.bones.SelectMany(z=>z.surfaces.SelectMany(m=>m.vs.Select(v=>z.Place(v)))).ToArray();
   float scale=60/(pts.Max(z=>z.y)-pts.Min(z=>z.y));
   silhouette=true;Draw(cut,0,0,pts.Min(z=>z.y),x+275,y+202,scale,x+225,x+325,y+134,y+214);silhouette=false;
   labels.Add(($"{cut.total} triangles",x+228,y+222,12));
      int verts=cut.bones.Sum(z=>z.surfaces.Sum(m=>m.vs.Count));
   int renderers=cut.bones.Sum(z=>z.surfaces.Count);
   vertices+=verts;triangles+=cut.total;bytes+=verts*32L+cut.total*12L;
   Console.WriteLine($"{id} {p.Name}: {cut.total} triangles, {verts} vertices, {renderers} renderers");
  }
  Console.WriteLine($"Raw geometry upper estimate across twelve cuts (including repeated shared shoe): {vertices} vertices, {triangles} triangles, {bytes/1048576.0:F3} MiB for one set of vertex/index buffers before engine overhead.");
  Save("Builds/D64/SoftwareCrowd/d64-crowd-twelve.png");
 }
}
