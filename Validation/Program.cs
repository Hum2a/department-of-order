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
Require(!Office.Advance(book,fresh,new StartShift(2)).Accepted);
var ends=new Dictionary<Ending,string>();
var counts=new int[5];
var grades=new HashSet<int>();
int demotions=0, kept=0, passed=0, atZero=0, budgetGates=0;
var rng=new Random(721);
for(int j=0;j<4096;j++)
{
    var s=new Shift(j<2048?391:j);
    for(int day=1;day<=book.DayCount;day++)
    {
        if(s.Signed)
        {
            int old=s.Grade;
            var next=Office.Advance(book,s,new StartShift(day));
            Require(next.Accepted && next.State.Yesterday==s.Street);
            s=next.State;
            if(s.Grade<old)demotions++;
        }
        grades.Add(s.Grade);
        Require(s.Local==0 && s.Day==day && s.Cases==0);
        while(!s.Signed)
        {
            var c=book.cards[s.Position];
            var legal=new List<Shift>();
            for(int k=0;k<c.options.Length;k++)
            {
                var r=Office.File(book,s,new FileDecision(c.id,k));
                var opt=c.options[k];
                if(s.OfferAt(c) && r.Accepted)
                {
                    int bonus=k==s.Bid?3:0;
                    Require(r.State.Credits==s.Credits-opt.cost+bonus);
                    Require(s.Preview(c,k).Contains("REBATE")== (bonus>0));
                }
                if(opt.cost>s.Credits && s.Grade>=opt.rank)budgetGates++;
                Require(r.Accepted==(opt.cost<=s.Credits && opt.rank<=s.Grade));
                if(r.Accepted) legal.Add(r.State);
            }
            if(!string.IsNullOrEmpty(c.link))Require(book.Context(s).Length>0);
            Require(legal.Count>0);
            var pick=legal[rng.Next(legal.Count)];
            if(s.OfferAt(c)){if(pick.Flag(book,c.id)==s.Bid)kept++;else passed++;}
            s=pick;
            if(s.Credits==0)atZero++;
        }
        Require(s.Cases==s.Quota && s.Signed);
    }
    Require(s.Outcome!=Ending.Pending && !Office.Advance(book,s,new StartShift(11)).Accepted);
    var restored=Office.Replay(book,s.Seed,s.Tape);
    Require(restored.Grade==s.Grade && restored.Outcome==s.Outcome && restored.Trust==s.Trust && restored.Credits==s.Credits);
    counts[(int)s.Outcome]++;
    if(!ends.ContainsKey(s.Outcome)&&s.Seed==391){
        ends.Add(s.Outcome,s.Tape);
        Console.WriteLine($"PATH {s.Outcome} {s.Tape}");
    }
}
Console.WriteLine($"Ending counts {string.Join(",",counts)}. Demotions {demotions}.");
Require(ends.Count==4 && grades.Count==3 && demotions>0);
Require(kept+passed==9*4096 && kept>0 && passed>0 && atZero>0 && budgetGates>0);
Console.WriteLine($"Matched {kept}, declined {passed}, zero-credit states {atZero}, blocked costs {budgetGates}");
Console.WriteLine("PASS 4096 campaigns");
