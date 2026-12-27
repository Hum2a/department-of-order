using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Veyr;

// Renders the officials of Veyr to WAV without Unity, and measures them.
// dotnet run --project tools/VoiceLab -- <Lines.json> <output folder outside the repository>
var options=new JsonSerializerOptions{IncludeFields=true};
var script=JsonSerializer.Deserialize<Script>(File.ReadAllText(args[0]),options)!;
string folder=Path.GetFullPath(args[1]);Directory.CreateDirectory(folder);
int faults=0;void Fault(string s){faults++;Console.WriteLine("FAULT "+s);}
var clock=new Stopwatch();var heard=new List<(string name,double hz,double centre,double speed,double range)>();
double low=99,high=-99,slowest=0;var guide=new StringBuilder();var parade=new List<float>();
foreach(var who in script.cast)
{
    if(!who.Valid)Fault("settings "+who.name);
    var reel=new List<float>();var pitches=new List<double>();double seconds=0,centre=0;int syllables=0,count=0;
    guide.AppendLine("\n"+who.name);
    foreach(var line in script.lines.Where(l=>l.speaker==who.name))
    {
        clock.Restart();var data=Gibberish.Speak(line.text,who);slowest=Math.Max(slowest,clock.Elapsed.TotalMilliseconds);
        if(!data.AsSpan().SequenceEqual(Gibberish.Speak(line.text,who)))Fault("changes "+line.id);
        double level=20*Math.Log10(Voice.Loudness(data));low=Math.Min(low,level);high=Math.Max(high,level);
        float peak=data.Max(Math.Abs);if(peak>.95f||float.IsNaN(peak))Fault($"peak {line.id} {peak:F2}");
        if(Voice.Envelope(data).Max()<.3f)Fault("mouth "+line.id);
        double length=(double)data.Length/Voice.Rate,read=1.1+line.text.Length*.056;
        if(length>read*1.45+1||length<read*.4)Fault($"length {line.id} {length:F1} s for {read:F1} s");
        var m=Voice.Measure(data);if(m.hz>0)pitches.Add(m.hz);centre+=m.centre;count++;
        seconds+=length;syllables+=line.text.Split(' ',StringSplitOptions.RemoveEmptyEntries).Sum(w=>Gibberish.Word(w,who).Length);
        if(count==2||(count==1&&script.lines.Count(l=>l.speaker==who.name)==1)){parade.AddRange(data);parade.AddRange(new float[Voice.Rate*7/10]);}
        if(count<=3){reel.AddRange(data);reel.AddRange(new float[Voice.Rate*6/10]);guide.AppendLine("  "+line.text).AppendLine("  "+Gibberish.Transcript(line.text,who));}
    }
    if(count==0)continue;
    pitches.Sort();heard.Add((who.name,pitches[pitches.Count/2],centre/count,syllables/seconds,pitches[^1]/pitches[0]));
    var clip=reel.ToArray();Wav(Path.Combine(folder,who.name+".wav"),clip);Picture(Path.Combine(folder,who.name+".png"),clip.Take(Voice.Rate*5).ToArray());
    var h=heard[^1];Console.WriteLine($"{who.name,-15} {h.hz,5:F0} Hz  centre {h.centre,5:F0}  {h.speed:F1} syllables/s  {count} lines, {seconds:F0} s");
}
for(int i=0;i<heard.Count;i++)for(int j=0;j<i;j++)
{
    int apart=(Math.Abs(Math.Log(heard[i].hz/heard[j].hz))>.06?1:0)+(Math.Abs(Math.Log(heard[i].centre/heard[j].centre))>.12?1:0)+(Math.Abs(Math.Log(heard[i].speed/heard[j].speed))>.1?1:0);
    if(apart<2)Fault($"{heard[i].name} is close to {heard[j].name}");
}
Wav(Path.Combine(folder,"Everyone.wav"),parade.ToArray());
File.WriteAllText(Path.Combine(folder,"What they are saying.txt"),guide.ToString().TrimStart());
Console.WriteLine($"{script.lines.Length} lines, level {low:F2} to {high:F2} dB, slowest render {slowest:F0} ms, {faults} faults");
return faults==0?0:1;

static void Wav(string path,float[] data)
{
    using var w=new BinaryWriter(File.Create(path));
    w.Write("RIFF"u8);w.Write(36+data.Length*2);w.Write("WAVEfmt "u8);w.Write(16);w.Write((short)1);w.Write((short)1);
    w.Write(Voice.Rate);w.Write(Voice.Rate*2);w.Write((short)2);w.Write((short)16);w.Write("data"u8);w.Write(data.Length*2);
    foreach(float x in data)w.Write((short)(Math.Clamp(x,-1,1)*32767));
}
// A small spectrogram, 0 to 6 kHz, for checking syllables by eye.
static void Picture(string path,float[] data)
{
    const int tall=200,window=512;int wide=900;var raw=new MemoryStream();
    var rows=new byte[tall,wide];
    for(int x=0;x<wide;x++)
    {
        int at=(int)((long)x*(data.Length-window)/wide);if(at<0)break;
        for(int y=0;y<tall;y++)
        {
            double hz=6000.0*(tall-1-y)/tall,re=0,im=0;
            for(int i=0;i<window;i+=1){double s=data[at+i]*(.5-.5*Math.Cos(2*Math.PI*i/window)),p=2*Math.PI*hz*i/Voice.Rate;re+=s*Math.Cos(p);im+=s*Math.Sin(p);}
            rows[y,x]=(byte)Math.Clamp((20*Math.Log10(Math.Sqrt(re*re+im*im)+1e-6)+30)*4.6,0,255);
        }
    }
    for(int y=0;y<tall;y++){raw.WriteByte(0);for(int x=0;x<wide;x++)raw.WriteByte(rows[y,x]);}
    var packed=new MemoryStream();using(var z=new ZLibStream(packed,CompressionLevel.Fastest,true))z.Write(raw.ToArray());
    using var f=File.Create(path);f.Write(new byte[]{137,80,78,71,13,10,26,10});
    var head=new byte[13];BitConverter.GetBytes(wide).Reverse().ToArray().CopyTo(head,0);BitConverter.GetBytes(tall).Reverse().ToArray().CopyTo(head,4);head[8]=8;
    Chunk(f,"IHDR",head);Chunk(f,"IDAT",packed.ToArray());Chunk(f,"IEND",Array.Empty<byte>());
}
static void Chunk(Stream f,string kind,byte[] data)
{
    var body=Encoding.ASCII.GetBytes(kind).Concat(data).ToArray();uint crc=0xFFFFFFFF;
    foreach(byte b in body){crc^=b;for(int i=0;i<8;i++)crc=(crc&1)!=0?(crc>>1)^0xEDB88320:crc>>1;}
    f.Write(BitConverter.GetBytes(data.Length).Reverse().ToArray());f.Write(body);f.Write(BitConverter.GetBytes(~crc).Reverse().ToArray());
}
sealed class Line{public string id="",speaker="",text="";}
sealed class Script{public Cast[] cast=Array.Empty<Cast>();public Line[] lines=Array.Empty<Line>();}
