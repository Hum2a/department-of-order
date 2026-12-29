using System.Diagnostics;
using Veyr;

// Plays the score without Unity, measures it, and writes WAV files when given a folder.
// dotnet run -c Release --project tools/ScoreLab [-- <output folder outside the repository>]
// dotnet run -c Release --project tools/ScoreLab -- --opening <folder outside the repository>
#nullable enable
if(args.Length>=2&&args[0]=="--opening"){Opening(Path.GetFullPath(args[1]));return 0;}
string? folder=args.Length>0?Path.GetFullPath(args[0]):null;if(folder!=null)Directory.CreateDirectory(folder);
var lines=new string[Score.Book.Length];int faults=0;var clock=Stopwatch.StartNew();
Parallel.For(0,Score.Book.Length,new ParallelOptions{MaxDegreeOfParallelism=3},n=>
{
    var cue=Score.Book[n];float[]? all=null;double took=0;double seam=0,normal=0;
    // Layers one to three are what a player hears when it goes well. The last is trouble.
    for(int layer=0;layer<cue.layers;layer++)
    {
        var watch=Stopwatch.StartNew();var band=cue.Write(layer);band.Begin();
        var data=new float[band.Length*2];var block=new float[Band.Rate*2];
        for(int at=0;at<band.Length;at+=Band.Rate){int k=Math.Min(Band.Rate,band.Length-at);band.Read(block,k);Array.Copy(block,0,data,at*2,k*2);}
        took+=watch.Elapsed.TotalSeconds;
        var steps=new List<double>();for(int i=97;i<band.Length;i+=97)steps.Add(Math.Abs(data[i*2]-data[i*2-2]));steps.Sort();
        seam=Math.Max(seam,Math.Abs(data[0]-data[(band.Length-1)*2]));normal=Math.Max(normal,steps[(int)(steps.Count*.999)]);
        if(folder!=null&&cue.layers>1)Wav(Path.Combine(folder,$"{n+1:00} {cue.id} layer {layer}.wav"),data);
        if(all==null)all=data;else if(layer<3)for(int i=0;i<data.Length;i++)all[i]+=data[i];
    }
    double sum=0,peak=0,side=0;int f=all!.Length/2;
    for(int i=0;i<f;i++){double l=all[i*2],r=all[i*2+1];sum+=l*l+r*r;side+=(l-r)*(l-r);peak=Math.Max(peak,Math.Max(Math.Abs(l),Math.Abs(r)));}
    double level=10*Math.Log10(sum/f/2),limited=100.0*all.Count(x=>Math.Abs(x)>.5f)/all.Length;
    double gain=cue.gain*Math.Pow(10,(cue.level-level)/20);
    bool bad=double.IsNaN(sum)||Math.Abs(level-cue.level)>1||(!cue.sting&&seam>normal*1.5)||peak>1.3||limited>3;if(bad)Interlocked.Increment(ref faults);
    double heard=level+20*Math.Log10(MusicPlan.DefaultScore),heardPeak=peak*MusicPlan.DefaultScore;
    lines[n]=$"{(bad?"FAULT ":"ok    ")}{cue.id,-14} {(double)f/Band.Rate,5:F1} s {heard,6:F1} dB at {MusicPlan.DefaultScore:F2} (cue {cue.level}, gain {gain:F3}) peak {heardPeak:F2} limited {limited:F1}% width {Math.Sqrt(side/sum):F2} seam {seam:F3}/{normal:F3} made in {took:F1} s";
    if(folder!=null)Wav(Path.Combine(folder,$"{n+1:00} {cue.id}.wav"),all);
});
foreach(var line in lines)Console.WriteLine(line);
Console.WriteLine($"{Score.Book.Length} cues, {faults} faults, {clock.Elapsed.TotalSeconds:F0} s");return faults>0?1:0;

// The first twenty seconds after the intro, as the player hears them at the default Score setting.
// Before D107 the street tune started at once at full level; after it waits three seconds and rises
// over four. Both clips are written together so they can be played side by side.
static void Opening(string folder)
{
    Directory.CreateDirectory(folder);
    const int seconds=20;int frames=seconds*Band.Rate;
    var raw=new float[frames*2];var cue=Score.Find("archive");var band=cue.Write(0);band.Begin();
    var block=new float[Band.Rate*2];
    for(int at=0;at<frames;at+=Band.Rate){int k=Math.Min(Band.Rate,frames-at);band.Read(block,k);Array.Copy(block,0,raw,at*2,k*2);}
    var before=new float[frames*2];var after=new float[frames*2];
    for(int i=0;i<frames;i++)
    {
        float t=(float)i/Band.Rate;
        float rise=Math.Clamp((t-MusicPlan.AfterIntroWait)/MusicPlan.AfterIntroRise,0f,1f);
        for(int c=0;c<2;c++)
        {
            float sample=raw[i*2+c]*MusicPlan.DefaultScore;
            before[i*2+c]=sample;
            after[i*2+c]=sample*rise;
        }
    }
    Wav(Path.Combine(folder,"opening-before.wav"),before);
    Wav(Path.Combine(folder,"opening-after.wav"),after);
    Console.WriteLine($"Wrote opening-before.wav and opening-after.wav (20 s, {Band.Rate} Hz stereo, at Score {MusicPlan.DefaultScore:F2}) to {folder}");
}

static void Wav(string path,float[] data)
{
    using var w=new BinaryWriter(File.Create(path));
    w.Write("RIFF"u8);w.Write(36+data.Length*2);w.Write("WAVEfmt "u8);w.Write(16);w.Write((short)1);w.Write((short)2);
    w.Write(Band.Rate);w.Write(Band.Rate*4);w.Write((short)4);w.Write((short)16);w.Write("data"u8);w.Write(data.Length*2);
    foreach(float x in data)w.Write((short)(Math.Clamp(x,-1,1)*32767));
}
