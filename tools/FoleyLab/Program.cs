using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using UnityEngine;
using Veyr;

// Runs the Ascension foley without Unity: measures every sound beside the old ones, plays the scene
// through at default volumes, skips about in it, and writes WAVs.
// dotnet run --project tools/FoleyLab -- <output folder outside the repository>     (from the repository root)
const int Rate=22050;const float Effects=.7f,Room=.6f,Dialogue=.8f;
const string Root="Assets/DepartmentOfOrder/";
string folder=Path.GetFullPath(args[0]);Directory.CreateDirectory(folder);
int faults=0;void Fault(string s){faults++;Console.WriteLine("FAULT "+s);}
static double Db(double x)=>20*Math.Log10(Math.Max(1e-7,x));
static double Rms(float[] d,int from,int to){double s=0;for(int i=from;i<to;i++)s+=d[i]*d[i];return Math.Sqrt(s/Math.Max(1,to-from));}

var marks=Regex.Match(File.ReadAllText(Root+"World/Stage.cs"),@"Opens = \{([^}]*)\}").Groups[1].Value.Split(',').Select(s=>float.Parse(s.Trim().TrimEnd('f'))).ToArray();
var spoken=Regex.Matches(File.ReadAllText(Root+"Gameplay/Ending.cs"),@"\(([\d.]+)f, ([\d.]+)f, ""([\w.]+)""\)").Select(m=>(start:float.Parse(m.Groups[1].Value),end:float.Parse(m.Groups[2].Value),id:m.Groups[3].Value)).ToArray();
if(marks.Length!=8||spoken.Length!=7)Fault("the scene could not be read");
var script=JsonSerializer.Deserialize<Script>(File.ReadAllText(Root+"Content/Resources/Lines.json"),new JsonSerializerOptions{IncludeFields=true})!;

const BindingFlags Hidden=BindingFlags.NonPublic|BindingFlags.Instance;
var bus=new GameObject("Clerk").AddComponent<Foley>();
object? Field(string name)=>typeof(Foley).GetField(name,Hidden)!.GetValue(bus);
typeof(Foley).GetMethod("Awake",Hidden)!.Invoke(bus,null);
bus.effects=Effects;bus.ambience=Room;bus.music=0;bus.street=true;
var update=typeof(Foley).GetMethod("Update",Hidden)!;
var clock=Stopwatch.StartNew();bus.Rig();Console.WriteLine($"made in {clock.ElapsedMilliseconds} ms here");
var props=(Dictionary<string,AudioClip>)Field("props")!;

Console.WriteLine("\nsound          seconds   peak  loudness dB  first    last");
AudioClip Old(string f)=>(AudioClip)Field(f)!;
void Measure(string name,AudioClip c,bool old)
{
    var d=c.data;float peak=d.Max(Math.Abs);double loud=Db(Voice.Loudness(d));
    Console.WriteLine($"{(old?"  (old) ":"")+name,-14} {c.length,6:F2}  {peak,5:F3}  {loud,8:F1}     {Math.Abs(d[0]),6:F4}  {Math.Abs(d[^1]),6:F4}");
    if(old)return;
    if(float.IsNaN(peak)||peak>.9f||peak<.004f)Fault($"{name} peak {peak}");
    if(Math.Abs(d[0])>.002f||Math.Abs(d[^1])>.01f)Fault(name+" clicks at an end");
    Wav(Path.Combine(folder,name+".wav"),d);
}
foreach(var (name,f) in new[]{("click","click"),("stamp","thump"),("sole","step"),("bell","bell"),("paper","rustle"),("slap","slap"),("gate","door")})Measure(name,Old(f),true);
foreach(var p in props)Measure(p.Key,p.Value,false);
var lobby=(AudioSource)Field("lobby")!;
foreach(var (name,c,old) in new[]{("rain bed",((AudioSource)Field("bed")!).clip!,true),("duct bed",((AudioSource)Field("motor")!).clip!,true),("lobby",lobby.clip!,false)})
{
    var d=c.data;float step=0;for(int i=1;i<d.Length;i++)step=Math.Max(step,Math.Abs(d[i]-d[i-1]));float seam=Math.Abs(d[0]-d[^1]);
    Console.WriteLine($"{(old?"  (old) ":"")+name,-14} {c.length,6:F2}  {d.Max(Math.Abs),5:F3}  {Db(Rms(d,0,d.Length)),8:F1}     join {seam:F4}, largest step {step:F4}");
    if(!old&&seam>step)Fault("lobby clicks where it joins");
    if(!old)Wav(Path.Combine(folder,"lobby.wav"),d);
}
double mib=(props.Values.Sum(c=>c.samples)+lobby.clip!.samples)*4/1048576.0;
Console.WriteLine($"new sound held during the scene {mib:F2} MiB");if(mib>4)Fault("too much memory");

for(int i=0;i<Foley.Ascension.Length;i++)
{
    var c=Foley.Ascension[i];
    if(i>0&&c.at<Foley.Ascension[i-1].at)Fault(c.sound+" is out of order");
    if(c.at<marks[c.shot-1]||c.at>=marks[c.shot])Fault($"{c.sound} at {c.at} is not in shot {c.shot}");
    float length=props.TryGetValue(c.sound,out var clip)?clip.length:0;
    if(c.at+length>marks[c.shot])Fault($"{c.sound} at {c.at} runs {c.at+length-marks[c.shot]:F2} s past its shot");
    if(c.shot==5&&c.at+length>42)Fault(c.sound+" breaks the silence");
}

// The scene as it plays, at sixty frames a second.
var played=new List<(float at,AudioClip clip,float level,float end)>();float now=0;var stage=(AudioSource)Field("hands")!;
AudioSource.Shot=(s,c,v)=>played.Add((now,c,v,99));
AudioSource.Halt=s=>{if(s!=stage)return;for(int i=0;i<played.Count;i++)if(played[i].end>now)played[i]=played[i] with{end=now};};
var mix=new float[(int)(62*Rate)];float prev=0;
void Lay(AudioClip c,float level,float at,float[] into){int k=(int)(at*Rate);for(int i=0;i<c.samples&&k+i<into.Length;i++)into[k+i]+=c.data[i]*level;}
void Loops(AudioSource s,float from,float to){int a=(int)(from*Rate),b=Math.Min(mix.Length,(int)(to*Rate));for(int i=a;i<b;i++)mix[i]+=s.clip!.data[i%s.clip.samples]*s.volume;}
var bed=(AudioSource)Field("bed")!;var motor=(AudioSource)Field("motor")!;bed.volume=Room;motor.volume=Room*.23f;
long before=0,used=0;
while(prev<62)
{
    now=Math.Min(62,prev+1/60f);UnityEngine.Time.unscaledDeltaTime=now-prev;bus.street=now<8||now>=52;
    int count=played.Count;before=GC.GetAllocatedBytesForCurrentThread();
    bus.Follow(prev,now);
    if(played.Count==count)used+=GC.GetAllocatedBytesForCurrentThread()-before;
    if(prev<19.4f&&now>=19.4f)bus.Sign();
    update.Invoke(bus,null);Loops(bed,prev,now);Loops(motor,prev,now);Loops(lobby,prev,now);prev=now;
}
if(used>0)Fault($"{used} bytes allocated by quiet frames");
if(played.Count!=Foley.Ascension.Length+1)Fault($"{played.Count} sounds were played");
foreach(var p in played)Lay(p.clip,p.level,p.at,mix);
// The three old sounds in the table are where they always were, so only the new ones are held to the voices.
var fresh=(float[])mix.Clone();foreach(var p in played)if(!props.ContainsValue(p.clip))Lay(p.clip,-p.level,p.at,fresh);
var speech=new float[mix.Length];var ends=new List<(float from,float to,string id)>();
foreach(var l in spoken)
{
    var line=script.lines.First(x=>x.id==l.id);var d=Gibberish.Speak(line.text,script.cast.First(x=>x.name==line.speaker));
    int n=Math.Min(d.Length,(int)((l.end-l.start)*Voice.Rate));if(n<d.Length)Console.WriteLine($"{l.id} is {(float)d.Length/Voice.Rate:F2} s long and is stopped after {l.end-l.start:F2}");ends.Add((l.start,l.start+(float)n/Voice.Rate,l.id));
    for(int i=0;i<(int)((float)n/Voice.Rate*Rate);i++){int k=(int)(l.start*Rate)+i;if(k<speech.Length)speech[k]+=d[Math.Min(n-1,(int)((long)i*Voice.Rate/Rate))]*Dialogue;}
}
Console.WriteLine("\nspeech at default volumes          speaks until   new foley under the words, loudest fifth of a second");
foreach(var e in ends)
{
    double voice=Db(Voice.Loudness(speech[(int)(e.from*Rate)..(int)(e.to*Rate)])),worst=-99;
    for(int k=(int)(e.from*Rate);k+Rate/5<(int)(e.to*Rate);k+=Rate/20)if(Db(Rms(speech,k,k+Rate/5))>-35)worst=Math.Max(worst,Db(Rms(fresh,k,k+Rate/5)));
    Console.WriteLine($"  {e.id,-20} {e.from,5:F1} to {e.to,5:F2}   voice {voice:F1} dB, foley {worst:F1} dB, {voice-worst:F1} under");
    if(voice-worst<9)Fault(e.id+" is masked");
}
Console.WriteLine("\nlevel each second, dBFS");
for(int s=0;s<62;s++)Console.Write($"{Db(Rms(mix,s*Rate,(s+1)*Rate)),6:F0}{(s%10==9?"\n":"")}");
var both=mix.Zip(speech,(a,b)=>a+b).ToArray();float top=both.Max(Math.Abs);
Console.WriteLine($"\nsilence 42.4 to 44.6: {Db(Rms(mix,(int)(42.4*Rate),(int)(44.6*Rate))):F1} dBFS, whole scene peak {mix.Max(Math.Abs):F2}, with voices {top:F2}");
if(top>.98f)Fault("the scene clips");
Wav(Path.Combine(folder,"scene-foley.wav"),mix);Wav(Path.Combine(folder,"scene-foley-and-voices.wav"),both);

// Skipping from the middle of every shot: what was playing stops, and nothing that was jumped over is heard.
for(int shot=1;shot<=6;shot++)foreach(float into in new[]{.4f,4.2f,7.5f})
{
    played.Clear();bus.Clear();bus.Rig();stage=(AudioSource)Field("hands")!;
    float t=marks[shot-1];float leave=Math.Min(t+into,marks[shot]-.05f);
    for(;t<leave;t+=1/60f){now=t;bus.Follow(t,t+1/60f);}
    now=t;bus.Cut();if(played.Any(p=>p.end>t))Fault($"a sound survives leaving shot {shot}");
    played.Clear();now=marks[shot];bus.Follow(marks[shot],marks[shot]+.1f);
    int due=Foley.Ascension.Count(c=>c.at>=marks[shot]&&c.at<marks[shot]+.1f);
    if(played.Count!=due||due>1)Fault($"{played.Count} sounds at once on skipping into shot {shot+1}");
}
var held=((Dictionary<string,AudioClip>)Field("props")!).Values.Append(((AudioSource)Field("lobby")!).clip!).ToList();
bus.Clear();if(held.Any(c=>!c.gone)||Field("hands")!=null)Fault("sound is left behind");
if(Old("thump").gone||Old("bell").gone||Old("rustle").gone)Fault("an old sound was thrown out");
Console.WriteLine($"\n{faults} faults");
Environment.Exit(faults==0?0:1);

static void Wav(string path,float[] data)
{
    using var w=new BinaryWriter(File.Create(path));
    w.Write("RIFF"u8);w.Write(36+data.Length*2);w.Write("WAVEfmt "u8);w.Write(16);w.Write((short)1);w.Write((short)1);
    w.Write(Rate);w.Write(Rate*2);w.Write((short)2);w.Write((short)16);w.Write("data"u8);w.Write(data.Length*2);
    foreach(float x in data)w.Write((short)(Math.Clamp(x,-1,1)*32767));
}
public sealed class Line {public string id="",speaker="",text="";}
public sealed class Script {public Cast[] cast=[];public Line[] lines=[];}
