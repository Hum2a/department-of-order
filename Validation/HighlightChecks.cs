using System.Text.Json;
using Veyr;
static class HighlightChecks
{
    public static void Run()
    {
        const string folder="Assets/DepartmentOfOrder/Content/Resources/";
        var settings=new JsonSerializerOptions{IncludeFields=true};
        Highlights Parse(string s)=>JsonSerializer.Deserialize<Highlights>(s,settings);
        void Check(bool ok,string what){if(!ok)throw new Exception("D105 ink: "+what);}
        string json=File.ReadAllText(folder+"Highlights.json");
        var set=Highlights.Load(json,Parse);
        Check(set.passages?.Length>250,"the real file did not load");
        // Every passage still stands word for word in the script, and every mark in it is found again.
        var script=new System.Text.StringBuilder();
        void Walk(JsonElement e)
        {
            if(e.ValueKind==JsonValueKind.String)script.Append(string.Join(' ',e.GetString().Split((char[])null,StringSplitOptions.RemoveEmptyEntries))).Append('\n');
            else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Walk(x);
            else if(e.ValueKind==JsonValueKind.Object)foreach(var x in e.EnumerateObject())Walk(x.Value);
        }
        foreach(string name in new[]{"Docket","Lines","Speeches","Aftermath","Carbons","Finales","Overheard","Phrases"})
            Walk(JsonDocument.Parse(File.ReadAllText(folder+name+".json")).RootElement);
        string all=script.ToString();int marks=0;
        foreach(var p in set.passages)
        {
            Check(all.Contains(p.text,StringComparison.Ordinal),"no longer in the script: "+p.text);
            foreach(string printed in new[]{p.text,"\""+p.text+"\"","Added in front.  "+p.text+"\nAdded after."})
            {
                var found=set.Find(printed);
                foreach(var ink in p.ink)Check(found.Any(r=>printed[r.Start..r.End]==p.text.Substring(ink.at,ink.size)&&r.Kind==ink.kind),p.text);
            }
            marks+=p.ink.Length;
        }
        // The matching game must not be given away.
        foreach(var day in JsonDocument.Parse(File.ReadAllText(folder+"Grievances.json")).RootElement.GetProperty("days").EnumerateArray())
            foreach(var slip in day.GetProperty("slips").EnumerateArray())
                Check(set.Find("\""+slip.GetProperty("complaint").GetString()+"\"").Length==0&&set.Find(slip.GetProperty("refusal").GetString()).Length==0,"the complaints window is marked");
        // Squeezed gaps, a passage inside a longer word, and nothing at all.
        var small=Highlights.Load("{\"passages\":[{\"text\":\"Pay < 3 > now\",\"ink\":[{\"at\":4,\"size\":5,\"kind\":\"cost\"}]}]}",Parse);
        var one=small.Find("x  /   Pay <  3\n> now").Single();
        Check(one.Start==11&&one.End==17,"squeezed gaps");
        Check(small.Find("Pay < 3 > nowhere").Length==0&&small.Find("RePay < 3 > now").Length==0&&small.Find("").Length==0&&small.Find(null).Length==0,"whole passages only");
        foreach(string bad in new[]{null,"","{","{}",json.Replace("\"thing\"","\"unknown\""),"{\"passages\":[{\"text\":\"Short one\",\"ink\":[{\"at\":7,\"size\":9,\"kind\":\"rule\"}]}]}",
            "{\"passages\":[{\"text\":\"Over lapping\",\"ink\":[{\"at\":0,\"size\":4,\"kind\":\"rule\"},{\"at\":2,\"size\":4,\"kind\":\"rule\"}]}]}"})
            Check(Highlights.Load(bad,Parse).Find(set.passages[0].text).Length==0,"a damaged file must mean plain words");
        double Light(int rgb){
            double Part(int c){double x=(c&255)/255d;return x<.04045?x/12.92:Math.Pow((x+.055)/1.055,2.4);}
            return .05+.2126*Part(rgb>>16)+.7152*Part(rgb>>8)+.0722*Part(rgb);
        }
        foreach(var kind in Highlights.Kinds)
        foreach(bool high in new[]{true,false})
        foreach(int paper in new[]{0xf6ecd4,0x0d0f12,0xc4291c}){
            var pair=Highlights.Pair(kind,paper,high);
            double ratio=Light(pair.fg)/Light(pair.bg);
            Check(Math.Max(ratio,1/ratio)>=4.5,kind+" is too faint");
        }
        Console.WriteLine($"D105 {marks} marks in {set.passages.Length} passages found in the script, the window game unmarked, damaged files and 30 contrast pairs passed");
    }
}
