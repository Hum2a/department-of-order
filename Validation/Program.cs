using System.Text.Json;
using Veyr;
var json = File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Docket.json");
var book = JsonSerializer.Deserialize<Book>(json, new JsonSerializerOptions { IncludeFields = true });
book.Validate();
PhraseChecks.Run();
D69Checks.Run(book);
FrameChecks.Run();
CastLifePlacementChecks.Run(book);
EchoChecks.Run(book);
SetupChecks.Run(book);
GlyphChecks.Run();
PageChecks.Run();
PlayLogChecks.Run(book);
BiscuitChecks.Run(book);
MoodChecks.Run();
HighlightChecks.Run();
CrowdChecks.Run();
RankCrowdChecks.Run();
PlayerHandsChecks.Run();
D92Checks.Run();
MusicChecks.Run();
PortraitChecks.Run();
EndingActChecks.Run();
EndingGripChecks.Run();
WheelChecks.Run(book);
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
var reached=new HashSet<string>();
int recoveries=0, decidingSignatures=0;
var rng=new Random(721);
for(int j=0;j<4096;j++)
{
    var s=new Shift(j<2048?391:j);
    bool lostOffice=false;
    for(int day=1;day<=book.DayCount;day++)
    {
        if(s.Signed)
        {
            int old=s.Grade;
            var next=Office.Advance(book,s,new StartShift(day));
            Require(next.Accepted && next.State.Yesterday==s.Street);
            s=next.State;
            if(s.Grade<old){demotions++;lostOffice=true;}
            if(s.Grade>old&&lostOffice){recoveries++;lostOffice=false;}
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
                if(!r.Accepted){Require(r.State==s&&r.Id==null);continue;}
                Require(r.Id==$"{day}/{c.id}/{k}" && r.State.Minutes>s.Minutes);
                reached.Add(r.Id);
                if(c.id==book.At(day).topic)
                {
                    Require(book.Headline(r.State,day)==book.At(day).headlines[k]);
                    Require(book.Encounter(r.State,day).StartsWith(opt.echo,StringComparison.Ordinal));
                }
                foreach(int value in new[]{r.State.Credits,r.State.Loyalty,r.State.Stability,r.State.Services,
                    r.State.Trust,r.State.Tension,r.State.Ceremony,r.State.Works,r.State.Ledger})
                    Require(value>=0 && value<=100);
                legal.Add(r.State);
            }
            if(!string.IsNullOrEmpty(c.link))Require(book.Context(s).Length>0);
            Require(legal.Count>0);
            if(day==10&&c.Report&&legal.Select(x=>x.Outcome).Distinct().Count()>1)decidingSignatures++;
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
Require(recoveries>0&&decidingSignatures>0);
Console.WriteLine($"Re-promotions {recoveries}, final signatures changing outcome {decidingSignatures}");
var totalChoices=book.cards.Sum(c=>c.options.Length);
Console.WriteLine($"Reached {reached.Count} of {totalChoices} authored choices");
foreach(var c in book.cards)
    for(int i=0;i<c.options.Length;i++)
        if(!reached.Contains($"{c.Day}/{c.id}/{i}"))Console.WriteLine($"Not sampled {c.id}/{i}");
Require(reached.Count==totalChoices);
Console.WriteLine("PASS 4096 campaigns");

// D47 final balance: new terms (64 Loyalty, 52 Trust), old saves keep 62/48.
BalanceChecks.Run(book);

// The mid-shift post. A perfect hand always earns two, a wrong hand never does, and the
// bonus survives replay without touching the shift that earned it.
var tubes=JsonSerializer.Deserialize<TubeBook>(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Tubes.json"),new JsonSerializerOptions{IncludeFields=true});
tubes.Validate(book.DayCount);
int deliveries=0,ordered=0,forms=0;var tally=new int[3,3];
for(int day=0;day<10;day++)for(int seed=0;seed<60;seed++)foreach(bool relaxed in new[]{false,true})for(int hand=0;hand<3;hand++)
{
    var r=new Rush(tubes.days[day],seed*31+day,relaxed);var luck=new Random(seed);float wait=0;
    while(!r.Over)
    {
        r.Tick(.05f);wait+=.05f;
        if(r.Over||wait<(hand==1?1.5f:.95f)||r.Queue.Count==0||hand==2)continue;
        wait=0;var f=r.Queue[0];int tray=r.Tray(f);
        forms++;if(tray!=f.Seal)ordered++;
        if(hand==0)Require(r.Sort(tray));else r.Sort(luck.Next(3));
    }
    Require(r.Orders==3&&r.Queue.Count<=Rush.Capacity&&!r.Sort(0));
    tally[hand,r.Grade]++;deliveries++;
}
Require(tally[0,2]==1200&&tally[1,2]==0&&tally[2,0]==1200);
Console.WriteLine($"PASS {deliveries} tube deliveries, {ordered} of {forms} forms moved by an order. Careful {tally[0,2]} commended. Random {tally[1,0]} noted, {tally[1,1]} accepted");
int richer=0;
foreach(int seed in new[]{391,1607,4871,9031})
{
    Shift plain=new Shift(seed),cited=new Shift(seed);
    var pick=new Random(seed);
    while(plain.Outcome==Ending.Pending)
    {
        if(plain.Signed)
        {
            var day=new StartShift(plain.Day+1);
            plain=Office.Advance(book,plain,day).State;cited=Office.Advance(book,cited,day).State;
            Require(!Office.Award(cited,2).Accepted);
        }
        var c=book.cards[plain.Position];
        var legal=Enumerable.Range(0,c.options.Length).Where(i=>Office.File(book,plain,new FileDecision(c.id,i)).Accepted).ToArray();
        int n=legal[pick.Next(legal.Length)];
        plain=Office.File(book,plain,new FileDecision(c.id,n)).State;
        var richerFile=Office.File(book,cited,new FileDecision(c.id,n));
        Require(richerFile.Accepted);cited=richerFile.State;
        if(!cited.Signed&&cited.Cases==2&&cited.Commend.Length<cited.Day)
        {
            int cash=cited.Credits;
            var award=Office.Award(cited,cited.Day%3);
            Require(award.Accepted&&award.State.Credits==cash&&!Office.Award(award.State,1).Accepted);
            cited=award.State;
        }
        Require(cited.Credits>=plain.Credits&&cited.Outcome==plain.Outcome&&cited.Grade==plain.Grade);
        if(cited.Credits>plain.Credits)richer++;
        var back=Office.Replay(book,seed,cited.Tape,false,cited.Commend);
        Require(back.Credits==cited.Credits&&back.Commend==cited.Commend);
    }
}
Require(richer>0);
Console.WriteLine($"PASS tube bonus replay, {richer} richer checkpoints, no ending changed");

// Probe repeatable habits separately from the random sample. These are gameplay
// diagnostics, never a duration estimate or an expected outcome distribution.
foreach(string tactic in new[]{"First","Last","Cash","Loyalty","Services","Trust","Rebate","Civic","Chair"})
{
    var result=new List<string>();
    foreach(int seed in new[]{391,1607,4871,9031})
    {
        var s=new Shift(seed);
        while(s.Outcome==Ending.Pending)
        {
            if(s.Signed)s=Office.Advance(book,s,new StartShift(s.Day+1)).State;
            var c=book.cards[s.Position];
            var choices=Enumerable.Range(0,c.options.Length)
                .Select(i=>Office.File(book,s,new FileDecision(c.id,i)))
                .Where(x=>x.Accepted).Select(x=>x.State);
            s=choices.MaxBy(x=>tactic switch
            {
                "First"=>-x.Flag(book,c.id),
                "Last"=>x.Flag(book,c.id),
                "Cash"=>x.Credits,
                "Loyalty"=>x.Loyalty,
                "Services"=>x.Services,
                "Trust"=>x.Trust,
                "Civic"=>Math.Min(x.Stability-35,Math.Min(x.Services-29,77-x.Tension)),
                "Chair"=>new[]{x.Stability-35,x.Services-29,77-x.Tension,x.Loyalty-64,x.Trust-52}.Min()*10+
                    x.Standing/10+Math.Min(x.Credits,4),
                _=>s.OfferAt(c)&&x.Flag(book,c.id)==s.Bid?1:0
            });
        }
        result.Add(s.Outcome.ToString());
    }
    Console.WriteLine($"Tactic {tactic}: {string.Join(", ",result)}");
}

// The broadcast. A clean hand cuts every listed word and nothing else.
var air=JsonSerializer.Deserialize<AirBook>(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Speeches.json"),new JsonSerializerOptions{IncludeFields=true});
air.Validate(book.DayCount);
WireTargetChecks.Run();
int speechesRun=0;var heard=new int[4,3];
foreach(var speech in air.speeches)
{
    float shortest=float.MaxValue,longest=0;int listed=0,all=0;string quote="";
    for(int seed=0;seed<40;seed++)foreach(bool relaxed in new[]{false,true})for(int hand=0;hand<4;hand++)
    {
        var w=new Wire(speech,seed,relaxed);float since=0;
        while(!w.Over)
        {
            w.Tick(.02f);since+=.02f;
            var at=w.Current;
            // Prompt, a quarter second late, leaning on the button, asleep.
            if(hand==0&&at!=null&&at.Banned&&!at.Cut)Require(w.Cut()==Verdict.Caught);
            if(hand==1&&w.Words.Any(x=>x.Banned&&!x.Cut&&!x.Slipped&&w.Elapsed>=x.At+.25f))w.Cut();
            if(hand==2&&since>.3f){since=0;w.Cut();}
        }
        Require(w.Words.Count(x=>x.Banned)==w.Words.Count(x=>x.Banned&&x.Cut)+w.Slips);
        heard[hand,w.Grade]++;speechesRun++;
        if(hand==0)
        {
            Require(w.Wrong==0&&w.Slips==0);
            if(relaxed)continue;
            Require(w.Length>=35&&w.Length<=50);
            shortest=Math.Min(shortest,w.Length);longest=Math.Max(longest,w.Length);
            if(seed==0){listed=w.Words.Count(x=>x.Banned);all=w.Words.Count;quote=w.Quote();}
        }
    }
    Console.WriteLine($"Day {speech.day} {shortest:F2}-{longest:F2} s, seed 0: {listed} of {all} words listed. {quote}");
}
Require(heard[0,2]==720&&heard[2,0]==720&&heard[3,0]==720);
Console.WriteLine($"PASS {speechesRun} broadcasts. Late hand {heard[1,0]}/{heard[1,1]}/{heard[1,2]}, mashing {heard[2,0]}/{heard[2,1]}/{heard[2,2]}, idle {heard[3,0]}/{heard[3,1]}/{heard[3,2]}");
// The menu's four campaigns must not all alternate the same way.
var turns=new[]{391,1607,4871,9031}.Select(seed=>string.Concat(Enumerable.Range(1,10).Select(d=>Office.Replay(book,seed,"").AirOn(d)?'A':'T'))).ToArray();
Console.WriteLine("Duties by menu seed "+string.Join(" ",turns));
Require(turns.Distinct().Count()==2&&turns.All(t=>t.StartsWith("TA")));

// The hidden story never changes the week it is found in.
var carbon=JsonSerializer.Deserialize<CarbonBook>(File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Carbons.json"),new JsonSerializerOptions{IncludeFields=true});
carbon.Validate(book);
{
    var s=Office.Replay(book,391,"");var plain=s;const string week="0020112000110110100010010010210000000111001001011100101110010001100001000211";
    foreach(char pick in week)
    {
        if(s.Signed){s=Office.Advance(book,s,new StartShift(s.Day+1)).State;plain=Office.Advance(book,plain,new StartShift(plain.Day+1)).State;}
        if(!s.Has(s.Day)){var r=Office.PickUp(s);Require(r.Accepted);s=r.State;Require(!Office.PickUp(s).Accepted);}
        s=Office.File(book,s,new FileDecision(book.cards[s.Position].id,pick-'0')).State;
        plain=Office.File(book,plain,new FileDecision(book.cards[plain.Position].id,pick-'0')).State;
        Require(s.Credits==plain.Credits&&s.Trust==plain.Trust&&s.Outcome==plain.Outcome&&s.Tape==plain.Tape);
    }
    Require(s.Sheets==10&&plain.Sheets==0);
    Console.WriteLine("PASS ten carbon sheets, same week either way");
}
AftermathChecks.Run(book);

// D57. The four finales: remembered choices, personnel file and exact figures.
FinaleChecks.Run(book);
// D57 round 7. The three remaining finales as shot data, and the Ascension proof fixture.
ShotChecks.Run(book);
// D77. Petty citations earned across campaigns.
CitationChecks.Run(book);
AchievementChecks.Run(book);
// D78. Overheard public remarks, fitting, drift and silence.
OverheardChecks.Run(book);

// D28. Solve from the visible words, before the window reveals its answer.
CheckComplaints();
GuardChecks.Run();
BroadcastChecks.Run();
void CheckComplaints()
{
    var raw = File.ReadAllText("Assets/DepartmentOfOrder/Content/Resources/Grievances.json");
    var content = JsonSerializer.Deserialize<GrievanceBook>(raw, new JsonSerializerOptions { IncludeFields = true });
    content.Validate(book.DayCount);
    const int seeds = 128;
    string[] hands = { "careful", "slow", "mash", "left", "middle", "right", "idle", "cycle", "double", "four" };
    int[,] scores = new int[hands.Length, 3];
    var layouts = new HashSet<string>();
    var slow = new int[2, 3];
    var words = new System.Text.RegularExpressions.Regex(@"[^\p{L}\p{Nd}]+");
    foreach (var day in content.days)
    for (int seed = 0; seed < seeds; seed++)
    foreach (bool relaxed in new[] { false, true })
    {
        var seen = new HashSet<string>();
        var answer = new int[Grievance.Count];
        var display = new string[Grievance.Count];
        for (int hand = 0; hand < hands.Length; hand++)
        {
            var g = new Grievance(day, seed, relaxed);
            Require(g.Length == (relaxed ? 132 : 72) && g.Index == 0);
            int taps = 0;
            for (int i = 0; i < Grievance.Count; i++)
            {
                Require(g.Index == i && !g.Ready && g.Selected == -1 && g.Grade == 0 && g.Reveal == -1);
                var choices = new[] { g.Refusal(0), g.Refusal(1), g.Refusal(2) };
                string view = g.Complaint + "|" + string.Join("|", choices);
                if (hand == 0)
                {
                    Require(seen.Add(g.Complaint) && choices.Distinct().Count() == 3);
                    var slip = day.slips.Single(s => s.complaint == g.Complaint);
                    answer[i] = Enumerable.Range(0, 3).Single(k => words.Split(choices[k]).Contains(slip.topic, StringComparer.OrdinalIgnoreCase));
                    Require(choices[answer[i]] == slip.refusal);
                    display[i] = view;
                }
                Require(display[i] == view);
                int key = answer[i];
                switch (hands[hand])
                {
                    case "mash":
                        while (g.Index == i) { g.Stamp(taps++ % 3); g.Tick(.12f); }
                        Require(g.ResultAt(i) == StampResult.Smudged);
                        continue;
                    case "idle": break;
                    case "slow":
                        float read = 3.3f + .08f * g.Complaint.Length;
                        if (read >= g.TurnLength) break; // This reader starts over when the paper moves.
                        g.Tick(read);
                        Require(g.Stamp(key) == StampResult.Refused);
                        break;
                    case "careful":
                        g.Tick(4.5f);
                        Require(g.Ready && g.Stamp(key) == StampResult.Refused && g.Reveal == key);
                        break;
                    case "cycle": g.Tick(3); g.Stamp(i % 3); break;
                    case "double":
                        g.Tick(3);
                        Require(g.Stamp(key) == StampResult.Refused && g.Stamp(key) == StampResult.Smudged);
                        break;
                    case "four":
                        // Keep one of each key plus one more, deliberately mismatching the last two repeats.
                        g.Tick(3);
                        bool keep = !answer.Take(i).Contains(key) || key == answer[0];
                        g.Stamp(keep ? key : (key + 1) % 3);
                        break;
                    case "left": g.Tick(3); g.Stamp(0); break;
                    case "middle": g.Tick(3); g.Stamp(1); break;
                    case "right": g.Tick(3); g.Stamp(2); break;
                    default: throw new InvalidOperationException(hands[hand]);
                }
                Require(g.Tick(g.TurnLeft) && g.Index == i + 1);
            }
            var inTime = Enumerable.Range(0, Grievance.Count).Where(i => g.ResultAt(i) == StampResult.Refused).ToArray();
            Require(g.Right == inTime.Length);
            int expected = hands[hand] switch
            {
                "careful" => 2,
                "slow" when relaxed || g.Right >= 5 => 2,
                "slow" when g.Right == 4 && inTime.Select(i => answer[i]).Distinct().Count() == 3 => 1,
                "four" => 1,
                _ => 0
            };
            if (hands[hand] == "slow") slow[relaxed ? 1 : 0, g.Grade]++;
            Require(g.Over && g.Left == 0 && !g.Tick(100) && g.Grade == expected);
            if (hands[hand] is "left" or "middle" or "right") Require(g.Right == 2);
            if (hands[hand] == "idle") Require(Enumerable.Range(0, 6).All(i => g.ResultAt(i) == StampResult.Missed));
            int before = g.Right;
            g.Stamp(0);
            Require(g.Right == before && g.Grade == expected);
            scores[hand, g.Grade]++;
        }
        Require(Enumerable.Range(0, 3).All(i => answer[i] != answer[i + 3]));
        layouts.Add(string.Concat(answer));
    }
    Require(layouts.Count > 1 && slow[1, 2] == seeds * content.days.Length);
    Console.WriteLine($"Slow standard {slow[0,0]}/{slow[0,1]}/{slow[0,2]}, relaxed {slow[1,0]}/{slow[1,1]}/{slow[1,2]}");
    for (int i = 0; i < hands.Length; i++)
        Console.WriteLine($"Window {hands[i]} grades 0/1/2: {scores[i,0]}/{scores[i,1]}/{scores[i,2]}");

    var edge = new Grievance(content.For(1), int.MinValue);
    Require(!edge.Tick(float.NaN) && !edge.Tick(float.PositiveInfinity) && !edge.Tick(-1) && edge.Elapsed == 0);
    Require(edge.Stamp(-1) == StampResult.Waiting && edge.Stamp(3) == StampResult.Waiting);
    Require(edge.Stamp(0) == StampResult.TooSoon && edge.Tick(edge.Length * .6f) && edge.Index == 3);
    Require(edge.ResultAt(1) == StampResult.Missed && edge.Tick(100) && edge.Over);
    var ticks = new Grievance(content.For(10), int.MaxValue);
    for (int i = 0; i < 3600; i++) ticks.Tick(.02f);
    Require(ticks.Over && ticks.Grade == 0);
    // Reject ambiguous matches and length violations without changing the checked-in resource.
    var sample = content.For(1).slips[0];
    void Reject(Action change)
    {
        string oldText = sample.complaint, oldReason = sample.refusal;
        change();
        try { content.Validate(book.DayCount); throw new Exception("Invalid grievance was accepted"); }
        catch (FormatException) { }
        finally { sample.complaint = oldText; sample.refusal = oldReason; }
    }
    Reject(() => sample.complaint = sample.complaint.PadRight(91));
    Reject(() => sample.refusal = sample.refusal.PadRight(65));
    Reject(() => sample.refusal += " " + content.For(1).slips[1].topic);
    Reject(() => sample.complaint = "No matching noun here.");
    Console.WriteLine($"PASS {seeds * content.days.Length * 2 * hands.Length} complaints windows, {layouts.Count} answer layouts");
}
