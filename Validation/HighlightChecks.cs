using Veyr;
using System.Text.Json;
static class HighlightChecks
{
    public static void Run()
    {
        var settings=new JsonSerializerOptions{IncludeFields=true};
        Highlights Parse(string s)=>JsonSerializer.Deserialize<Highlights>(s,settings);
        JsonElement Read(string name)=>JsonDocument.Parse(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/"+name+".json")).RootElement;
        var sources=new Dictionary<string,string>{
            ["docket/brief/body"]=Read("Docket").GetProperty("cards")[1].GetProperty("body").GetString(),
            ["carbons/1/text"]=Read("Carbons").GetProperty("sheets")[0].GetProperty("text").GetString(),
            ["lines/arrival/text"]=Read("Lines").GetProperty("lines")[0].GetProperty("text").GetString(),
            ["grievances/1/slips.0.complaint"]=Read("Grievances").GetProperty("days")[0].GetProperty("slips")[0].GetProperty("complaint").GetString()};
        string Resolve(string at)=>sources.GetValueOrDefault(at);
        var json=File.ReadAllText("Validation/HighlightSample.json");
        var set=Highlights.Load(json,Parse,Resolve);
        void Check(bool ok){if(!ok)throw new Exception("D105 ink");}
        Check(sources.Sum(pair=>Highlights.Find(pair.Value,set.For(pair.Key)).Length)==10);
        foreach(string bad in new[]{"","{",json.Replace("Director Sable","missing"),json.Replace("name","unknown"),
            json.Replace("one good lie","Sable"),json.Replace("docket/brief","docket/none"),json.Replace("badge\"","badge\",\"nth\":2")})
            Check(Highlights.Load(bad,Parse,Resolve).For("docket/brief/body").Count==0);
        string p="badge / "+sources["lines/arrival/text"];
        Check(Highlights.Find(p,set.For("lines/arrival/text"))[0].Start==p.LastIndexOf("badge",StringComparison.Ordinal));
        var r=Highlights.Find("< > / <  \n>",new[]{new Mark{text="<     >",kind="rule",nth=2}}).Single();
        Check(r.Start==6&&r.End==11);
        double Light(int rgb){
            double Part(int c){double x=(c&255)/255d;return x<.04045?x/12.92:Math.Pow((x+.055)/1.055,2.4);}
            return .05+.2126*Part(rgb>>16)+.7152*Part(rgb>>8)+.0722*Part(rgb);
        }
        foreach(var kind in new[]{"name","thing","rule","cost","clue"})
        foreach(bool high in new[]{true,false})
        foreach(int paper in new[]{0xf6ecd4,0x0d0f12,0xc4291c}){
            var pair=Highlights.Pair(kind,paper,high);
            double ratio=Light(pair.fg)/Light(pair.bg);
            Check(Math.Max(ratio,1/ratio)>=4.5);
        }
        Console.WriteLine("D105 10 marks / 4 sources, invalid data, offsets and 30 contrast pairs passed");
    }
}
