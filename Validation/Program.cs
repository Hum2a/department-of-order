using System.Text.Json;
using Veyr;
var json = File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Docket.json");
var book = JsonSerializer.Deserialize<Book>(json, new JsonSerializerOptions { IncludeFields = true });
book.Validate();
void Require(bool valid) { if (!valid) throw new Exception("Invariant failed"); }
var fresh = new Shift(391);
Require(!Office.File(book, fresh, new FileDecision("report",0)).Accepted);
Require(!Office.File(book, fresh, new FileDecision("arrival",-1)).Accepted);
Require(fresh.Clock=="08:00" && fresh.Variant(10)==new Shift(391).Variant(10));
var paths = new Dictionary<District,string>();
int total = 0;
void Visit(Shift s)
{
    if (s.Signed)
    {
        ++total;
        Require(s.Cases == 8 && s.Clock == "16:10");
        if (!paths.ContainsKey(s.Street))
        {
            paths.Add(s.Street, s.Tape);
            var replay = Office.Replay(book,s.Seed,s.Tape);
            Require(replay.Clock == s.Clock && replay.Tape == s.Tape && replay.Services == s.Services &&
                    replay.Street == s.Street && replay.Trust == s.Trust && replay.Credits == s.Credits);
            Console.WriteLine($"{s.Street} {s.Tape} credits {s.Credits}, loyalty {s.Loyalty}, services {s.Services}, tension {s.Tension}");
        }
        return;
    }
    var c = book.cards[s.Position];
    int legal=0;
    for (int i=0; i<c.options.Length; ++i)
    {
        var result=Office.File(book,s,new FileDecision(c.id,i));
        Require(result.Accepted == (c.options[i].cost <= s.Credits));
        if (!result.Accepted) { Require(result.State==s); continue; }
        ++legal;
        var next=result.State;
        Require(next.Flag(book,c.id)==i && next.Minutes>s.Minutes && next.Credits>=0);
        foreach (int v in new[]{next.Stability,next.Services,next.Loyalty,next.Tension,next.Trust})
            Require(v>=0 && v<=100);
        Visit(next);
    }
    Require(legal > 0);
}
Visit(fresh);
Require(paths.Count == 3);
Console.WriteLine($"PASS {total} legal paths, no dead ends");
