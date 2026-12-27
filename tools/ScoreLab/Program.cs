using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using Veyr;

// Plays the score into WAV files without Unity, and measures it.
// dotnet run -c Release --project tools/ScoreLab -- <output folder outside the repository>
string folder=Path.GetFullPath(args[0]);Directory.CreateDirectory(folder);int faults=0;
var cues=new (string name,Func<float[]> play,bool loop)[]
{
    ("1 The Ministry theme",Score.Theme,false),
    ("2 Title",Score.Title,true),
    // One loop for each stage, as a player who is doing well and then badly would hear it.
    ("3 The tube",()=>new[]{Score.Tube(1),Score.Tube(1,1),Score.Tube(1,1,1),Score.Tube(1,1,1,1)}.SelectMany(x=>x).ToArray(),true),
};
Parallel.ForEach(cues,new ParallelOptions{MaxDegreeOfParallelism=2},cue=>
{
    var clock=Stopwatch.StartNew();var data=cue.play();double took=clock.Elapsed.TotalSeconds;
    int n=data.Length/2;double sum=0,peak=0,side=0;var steps=new List<double>();
    for(int i=0;i<n;i++)
    {
        double l=data[i*2],r=data[i*2+1];sum+=l*l+r*r;side+=(l-r)*(l-r);peak=Math.Max(peak,Math.Max(Math.Abs(l),Math.Abs(r)));
        if(i>0&&i%97==0)steps.Add(Math.Abs(l-data[i*2-2]));
    }
    steps.Sort();double seam=Math.Abs(data[0]-data[(n-1)*2]),normal=steps[(int)(steps.Count*.999)];
    // Loudness second by second, to see that nothing leaps out.
    var each=Enumerable.Range(0,n/Band.Rate).Select(s=>{double e=0;for(int i=s*Band.Rate;i<(s+1)*Band.Rate;i++)e+=data[i*2]*data[i*2]+data[i*2+1]*data[i*2+1];return 10*Math.Log10(e/Band.Rate/2+1e-9);}).OrderBy(x=>x).ToArray();
    bool bad=peak>.95||double.IsNaN(sum)||(cue.loop&&seam>normal*1.5);if(bad)Interlocked.Increment(ref faults);
    Console.WriteLine($"{(bad?"FAULT ":"")}{cue.name}: {(double)n/Band.Rate:F1} s, {10*Math.Log10(sum/n/2):F1} dB, seconds from {each[0]:F1} to {each[^1]:F1}, peak {peak:F2}, width {Math.Sqrt(side/sum):F2}, seam {seam:F3} of {normal:F3}, made in {took:F1} s");
    Wav(Path.Combine(folder,cue.name+".wav"),data);
    Picture(Path.Combine(folder,cue.name+".png"),data,Math.Min(n,Band.Rate*40));
});
return faults;

static void Wav(string path,float[] data)
{
    using var w=new BinaryWriter(File.Create(path));
    w.Write("RIFF"u8);w.Write(36+data.Length*2);w.Write("WAVEfmt "u8);w.Write(16);w.Write((short)1);w.Write((short)2);
    w.Write(Band.Rate);w.Write(Band.Rate*4);w.Write((short)4);w.Write((short)16);w.Write("data"u8);w.Write(data.Length*2);
    foreach(float x in data)w.Write((short)(Math.Clamp(x,-1,1)*32767));
}
// Notes by time, a pixel for each quarter tone from C2 up, to compare against the page.
static void Picture(string path,float[] data,int frames)
{
    const int tall=144,window=4096;int wide=1200;var rows=new byte[tall,wide];
    Parallel.For(0,wide,new ParallelOptions{MaxDegreeOfParallelism=2},x=>
    {
        int at=(int)((long)x*(frames-window)/wide);
        for(int y=0;y<tall;y++)
        {
            double hz=65.41*Math.Pow(2,(tall-1-y)/24.0),c=2*Math.Cos(2*Math.PI*hz/Band.Rate),s1=0,s2=0;
            for(int i=0;i<window;i++){double s=(data[(at+i)*2]+data[(at+i)*2+1])*(.5-.5*Math.Cos(2*Math.PI*i/window))+c*s1-s2;s2=s1;s1=s;}
            rows[y,x]=(byte)Math.Clamp((10*Math.Log10(s1*s1+s2*s2-c*s1*s2+1e-6)-8)*6,0,255);
        }
    });
    var raw=new MemoryStream();
    for(int y=0;y<tall*3;y++){raw.WriteByte(0);for(int x=0;x<wide;x++)raw.WriteByte(rows[y/3,x]);}
    var packed=new MemoryStream();using(var z=new ZLibStream(packed,CompressionLevel.Fastest,true))z.Write(raw.ToArray());
    using var f=File.Create(path);f.Write(new byte[]{137,80,78,71,13,10,26,10});
    var head=new byte[13];BitConverter.GetBytes(wide).Reverse().ToArray().CopyTo(head,0);BitConverter.GetBytes(tall*3).Reverse().ToArray().CopyTo(head,4);head[8]=8;
    Chunk(f,"IHDR",head);Chunk(f,"IDAT",packed.ToArray());Chunk(f,"IEND",Array.Empty<byte>());
}
static void Chunk(Stream f,string kind,byte[] data)
{
    var body=Encoding.ASCII.GetBytes(kind).Concat(data).ToArray();uint crc=0xFFFFFFFF;
    foreach(byte b in body){crc^=b;for(int i=0;i<8;i++)crc=(crc&1)!=0?(crc>>1)^0xEDB88320:crc>>1;}
    f.Write(BitConverter.GetBytes(data.Length).Reverse().ToArray());f.Write(body);f.Write(BitConverter.GetBytes(~crc).Reverse().ToArray());
}
