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
 static byte[][] pal=new string[]{"171325","30304a","fff1ce","dfaf53","9e652a","307672","8b1823","c62630","b96643","74372e","ec674d","472035","ecaa79","bf6552","894336","9dada8","483538","9b531a","193448","31586b","548287","f1d397","d8d0b9","b6ded3","7a2633","44172b","58302c","cacac0","e8bd86","364853","4e4159","f5ab3b"}.Select(Convert.FromHexString).ToArray();
 static void Begin(int w,int h){labels.Clear();width=w;height=h;pix=new byte[w*h*3];depth=new float[w*h];for(int i=0;i<w*h;i++){pix[i*3]=silhouette?(byte)238:(byte)47;pix[i*3+1]=silhouette?(byte)231:(byte)62;pix[i*3+2]=silhouette?(byte)211:(byte)70;depth[i]=-100;}}
 static void Save(string path){var im=BitmapSource.Create(width,height,96,96,PixelFormats.Rgb24,null,pix,width*3);var enc=new PngBitmapEncoder( );var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawImage(im,new System.Windows.Rect(0,0,width,height));foreach(var l in labels){var text=new FormattedText(l.text,System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new Typeface("Consolas"),l.size,silhouette?Brushes.Black:Brushes.White,1);dc.DrawText(text,new System.Windows.Point(l.x,l.y));}}var output=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);output.Render(visual);enc.Frames.Add(BitmapFrame.Create(output) );using var f=File.Create(path);enc.Save(f);}
 static void Draw(Study.Cut cut,float yaw,float pitch,float mid,float x,float y,float scale,int xmin,int xmax,int ymin,int ymax,float nearBias=0){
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
     float z=nearBias+a.z+u*ab.z+v*ac.z;int k=py*width+px;if(depth[k]>=z)continue;depth[k]=z;
     var n=normals[ia]*w+normals[ib]*u+normals[ic]*v;float f=Sqrt(.53f+.67f*Max(0,N.Vector3.Dot(n,key)));
     for(int t=0;t<3;t++)pix[3*k+t]=silhouette?(byte)15:(byte)Math.Clamp(f*rgb[t]+Max(0,n.X-.4f)*(20+15*t),0,255);
    }
   }
  }
 }
 static void Rect(int x,int y,int w,int h,byte r,byte g,byte b){
  for(int j=Math.Max(0,y);j<Math.Min(height,y+h);j++)for(int i=Math.Max(0,x);i<Math.Min(width,x+w);i++){int k=(j*width+i)*3;pix[k]=r;pix[k+1]=g;pix[k+2]=b;}
 }
 static void Ground(int ox,int oy,int w,int h){
  Rect(ox,oy,w,h,63,77,83);
  // Identical abstract Lantern frontage for all six source plates, not an engine capture.
  Rect(ox,oy+32,w,86,48,60,67);
  for(int i=0;i<5;i++){int q=ox+i*131;Rect(q,oy+36,4,82,26,37,43);Rect(q+16,oy+53,91,32,87,108,110);Rect(q+27,oy+59,14,20,184,177,145);}
  Rect(ox,oy+118,w,h-118,87,97,97);
  for(int j=118;j<h-3;j++){
   float t=(j-118f)/(h-118),edge=16+94*t;
   int cx=ox+w/2,a=(int)edge;
   Rect(cx-a,oy+j,2*a,1,112,115,108);
   Rect(cx-a,oy+j,2,1,176,147,93);Rect(cx+a-2,oy+j,2,1,176,147,93);
   if(j%41==0)Rect(ox,oy+j,w,1,66,78,80);
  }
  Rect(ox,oy,w,32,22,32,39);Rect(ox,oy+h-4,w,4,29,41,48);
 }
 static void Main(){
  const int w=650,h=440;
  Begin(w*3,h*2+34);
  labels.Add(("DEPARTMENT OF ORDER / D66  —  SAME STREET, SAME EIGHT PEOPLE / ORIGINAL SOFTWARE PROJECTION",14,5,19));
  var moods=new[]{CastRankPlan.Mood.Content,CastRankPlan.Mood.Afraid};
  string[] ranks={"CLERK","COMMISSIONER","DIRECTOR"};
  // Far-to-near placement order. These are eight illustrative certified-spare
  // starting lanes, not a claim any particular scene has this exact clearance.
  int seed=391,ward=5,rare=CastRankPlan.Dissenter(seed,ward,8);
  int[] types={0,6,3,11,5,9,10,7};
  float[] xs={-2.85f,2.85f,-2.63f,2.63f,-2.44f,2.44f,-2.17f,2.17f};
  float[] scales={40,40,56,56,74,74,96,96};
  int[] ground={218,218,267,267,331,331,425,425};
  // Eight source patterns, same positions/mood light and single rare refusal.
  for(int row=0;row<2;row++)for(int rank=0;rank<3;rank++){
   int ox=rank*w,oy=34+row*h;
   Ground(ox,oy,w,h);
   labels.Add(($"{ranks[rank]}   /   {(row==0?"CONTENT":"AFRAID")}",ox+12,oy+7,17));
   var mood=moods[row];
   for(int i=0;i<types.Length;i++){
    int id=types[i];bool dissent=i==rare;
    var p=CastCrowdPlan.Of(id);
    var reaction=CastRankPlan.Choose(rank,mood,p.Family,id,dissent);
    var cut=new Study.Cut(id);
    float approach=xs[i]<0?-28:28;
    float wx=xs[i]+CastRankPlan.RouteOffset(xs[i],.45f,rank,mood,dissent);
    // Narrative poses at their reaction contact, Clerk's ignored walkers mid-stride.
    float walk=rank==0&&reaction==CastRankPlan.Reaction.Ignore?1:0;
    cut.FormRank(rank,mood,reaction,approach,walk,dissent);
    float scale=scales[i],x=ox+w/2+wx*scale;
    float yaw=xs[i]<0?21:-21;
    Draw(cut,yaw,0,0,x,oy+ground[i],scale,ox,ox+w,oy+34,oy+h-4,i*4);
   }
  }
  Save("Builds/D66/SoftwareRank/d66-rank-street.png");
  Console.WriteLine($"D66 six rank/mood streets, same eight source cuts, stable refusal at ordinal {rare}; actual shared pose and RouteOffset, illustrative certified .45m spare envelope.");
  // Supplemental near-view silhouettes for the ten authored reactions, shown with
  // the same actual D64 bodies and attached props. No new framing changes between moods.
  var cards=new (int id,int grade,CastRankPlan.Mood mood,CastRankPlan.Reaction react,bool dissent)[]{
   (9,0,CastRankPlan.Mood.Content,CastRankPlan.Reaction.Ignore,false),
   (8,0,CastRankPlan.Mood.Afraid,CastRankPlan.Reaction.Impatient,false),
   (3,1,CastRankPlan.Mood.Content,CastRankPlan.Reaction.Straighten,false),
   (8,1,CastRankPlan.Mood.Content,CastRankPlan.Reaction.Hide,false),
   (5,1,CastRankPlan.Mood.Content,CastRankPlan.Reaction.PresentPermit,false),
   (3,2,CastRankPlan.Mood.Afraid,CastRankPlan.Reaction.StepAside,false),
   (5,2,CastRankPlan.Mood.Afraid,CastRankPlan.Reaction.Bow,false),
   (8,2,CastRankPlan.Mood.Content,CastRankPlan.Reaction.Applaud,false),
   (8,2,CastRankPlan.Mood.Afraid,CastRankPlan.Reaction.Withdraw,false),
   (9,2,CastRankPlan.Mood.Afraid,CastRankPlan.Reaction.Refuse,true)
  };
  Begin(5*300,2*325+28);
  Rect(0,0,width,28,22,32,39);labels.Add(("D66 / TEN REACTIONS, CLOSE SOURCE VIEWS / NOT UNITY",12,5,16));
  for(int i=0;i<cards.Length;i++){
   var entry=cards[i];var cut=new Study.Cut(entry.id);float walk=entry.react==CastRankPlan.Reaction.Ignore?1:0;
   cut.FormRank(entry.grade,entry.mood,entry.react,28,walk,entry.dissent);
   int x=(i%5)*300,y=28+(i/5)*325;
   Rect(x,y,298,323,48,64,72);labels.Add((entry.react.ToString().ToUpperInvariant(),x+12,y+7,17));
   Draw(cut,-16,0,1f,x+150,y+174,140,x,x+300,y+30,y+325);
  }
  Save("Builds/D66/SoftwareRank/d66-rank-near.png");
 }
}
