# D46 · The window seat that wasn't there

[PRJ-2609](https://projects.humza.website/issues/PRJ-2609) · Independent second read of [#16](https://github.com/Hum2a/department-of-order/pull/16) at `5d953a9`. Spoilers through all four endings. This is a proposed copy pass for Claude. No authored game files changed.

**Start with the chair, the view and the soup.** Sable gets offered a seat after you ordered every seat removed. Rusk recalls a charge for the view even when you chose the drying loft. Nima says she fed the Ministry from the pot you made too sacred to eat from. These are most conspicuous because the player personally signed the contrary order.

I read all 76 cards, their 175 options, all ten calendar entries and the 103 spoken lines. Indices after card IDs are zero-based. In each replacement column the whole string has the same character count as its target, including spaces and punctuation. Where a reply is repeated verbatim in the echo, update both. Check line wrapping and voice length in the player separately.

## Branches to repair first

| File and field | Trigger and conflict | Replacement | Chars |
|---|---|---|---:|
| [`close.8.0 label`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L723) | call.8.1 → close.8.0. Standing for the passenger sent every seat to surplus. Sable can still have the steamed window in the reply. | Give him the whole window | 25 |
| [`jar body`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L587) | rent.1 or .2, either draft. Only rent.0 sells the view. The linked breeze decision can't guarantee that sale. | Rusk has been selling the view in jars ever since the Ministry put a price on a ghost floor. The Ministry is furious. It had been planning to sell people nothing first. | 168 |
| [`call.7 body`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L599) | course.0. The consecrated pot is for smelling only. The old guard-of-honour echo runs straight into Nima claiming it fed half the Ministry. | 'I have a hungry building and a small pot,' says Nima. 'Half the cabinet comes just to smell it cooking. Give me a place at the table.' | 135 |
| [`day 2 after`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L932) | rent.1 or .2. A drying loft or a state residence never made the view a customer. Nima has grounds to invoice the empty floor in every route. | Nima hands you a bill for an extra bowl. "I suppose floors have to eat." | 72 |
| [`open.2.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L147) | open.2.1. Pell has twelve keys on his ring. Handing it over produces thirteen. The missing key is a plot point. | The Director takes twelve keys into lunch. Twelve families wait outside until he has had pudding. | 97 |
| [`open.2.1 echo`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L147) | open.2.1. The dispatch retains the extra key even if the reply changes. | The Director takes twelve keys into lunch. | 42 |

## Gaps a player can reasonably fill in

These allow a charitable reading, such as an advance booking or an unseen trip upstairs. A few words can remove the need to invent that event.

| File and field | Trigger and gap | Replacement | Chars |
|---|---|---|---:|
| [`chair.2 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L125) | power.0 → chair.2, Blackout. The last tram is cancelled. The franchise earns a fare even on a night without the borrowed-current rescue. | A clerk with a brass badge will hear complaints between stops whenever the night tram runs. Bookings begin. You own the franchise. | 130 |
| [`chair.2 echo`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L125) | power.0 → chair.2. A sale can happen before a cancelled trip. Say so explicitly. | Advance fares paid for your next blotter. | 41 |
| [`seals body`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L442) | key.1, also weak on .0. Malk filed a wax impression. No thirteenth key was made. The souvenir keys on .0 opened the biscuit tin. | Pell's wax pattern fits a little drawer in Venn's desk. Inside sits an old seal with the words ACTING FOR. Four thousand requests were refused because nobody could find it. Nobody had asked Venn. | 195 |
| [`day 10 after`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L1132) | open.10.1, especially Ascension. Only ribbon came back when the badge went upstairs. After Ascension, Sable is also no longer Director. | Sable offers you two little brass screws. "For the next name. They go missing weekly." | 86 |
| [`day 4 after`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L982) | salt.1. Roped-off salt makes a stained cuff less convincing. Every route has soup and ranked spoons. | Pell rubs soup from his sleeve. "The shop won't take it back like this. Oh, dear. I own a jacket." | 98 |
| [`call.6 body`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L514) | bell.2. The silent swing leaves Quen waiting on a ringing note. The stop can be marked by the bell itself. | 'My last tram stops in sight of the bell,' says Quen. 'Put the stop somewhere we can get out.' | 94 |

## Reactions to the clerk's work

These may be intentional exaggerations. A player who just saw their totals is especially likely to notice. At seed 391 in the base revision the day-one post scored 2 with 267 correct and one wrong in a fast synthetic run. Cutting only the first listed word on the second morning scored 0 with one catch and 21 slips. Missing only that word scored 2 with 21 catches and a slip.

| File and field | Trigger and risk | Replacement | Chars |
|---|---|---|---:|
| [`rush.2`](../Assets/DepartmentOfOrder/Content/Resources/Lines.json#L593) | one misfile, grade 2. Grade 2 allows errors. Vale can take credit without certifying perfection. | Splendid. I've told them it was me. | 35 |
| [`air.0`](../Assets/DepartmentOfOrder/Content/Resources/Lines.json#L613) | one good cut, grade 0. One cut already means the public did not hear everything. Keep Vale's complaint. | The public heard a lot. Several of them are now well informed. | 62 |
| [`air.2`](../Assets/DepartmentOfOrder/Content/Resources/Lines.json#L623) | one slip, grade 2. The public hears unlisted words even on perfect runs. Sable's boast works better if he praises the holes. | Oh, those lovely big pauses. My finest speech. | 46 |

## Ten jokes I would trade first

These are editorial choices. Keep the resident's need ordinary. Give the official something very small to win.

| File and field | Current line and reason | Replacement | Chars |
|---|---|---|---:|
| [`minutes.0 echo`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L40) | “Conductors thanked the clockmakers in writing.” A thank-you note wastes the overtime gag. | Writing the thank-you cost each crew a minute. | 46 |
| [`stair.1 echo`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L171) | “He certifies the distance as negligible.” A shorter version of the surveyor's line. | He uses the long ruler to reach his tea. | 40 |
| [`key.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L206) + echo | “Oren keeps a candle under his desk for emergencies.” The candle has no cost for anyone else. | Oren takes the cake's only candle. All wishes wait. | 51 |
| [`close.3.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L302) + echo | “Ledger sends a letter of cautious affection.” A generic thank-you from Ledger. | Ledger bills you for the thank-you telegram. | 44 |
| [`bill.2 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L374) + echo | “Your portrait enters the dining room before you do.” The portrait enters, then nothing happens. | Your portrait gets the last bun. It goes untouched. | 51 |
| [`close.4.0 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L385) + echo | “Sable pockets a detailed receipt.” A receipt already belongs in a book of bills. | Sable tips himself for attending. | 33 |
| [`seals.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L446) + echo | “Ledger advances you the use of a deep drawer.” The deep drawer has no physical payoff. | Ledger lends you a drawer. The knob is extra. | 45 |
| [`close.5.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L470) + echo | “Vale chooses the side nearest the door.” The door is a familiar escape joke. | Vale gets the chair. You get the easel. | 39 |
| [`quorum.2 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L785) + echo | “You discover that the cushion is reversible.” A reversible cushion is just a feature. | Both sides of your cushion now say RESERVED. | 44 |
| [`call.10.1 reply`](../Assets/DepartmentOfOrder/Content/Resources/Docket.json#L858) + echo | “Sable begins a very long sentence.” Long speeches are expected. | Sable thanks his chair. At length. | 34 |

## What was compared

[Book.Context, Headline and Encounter](../Assets/DepartmentOfOrder/Core/Shift.cs#L14) select the earlier option's echo, the headline at its index and the visitor's opening or echo plus shared after-line. [Flow](../Assets/DepartmentOfOrder/Gameplay/Flow.cs#L13) plays a visitor greeting before the topic, and a keyed response on a stamp. The journal can also show the after-line alone beside a filed reply. A link supplies context but never makes the receiving body conditional. That distinction explains why the rent choice matters to `jar` even though `jar` links to `draft`.

### All linked bodies

Each entry gives the destination, the source and all tested option indices in brackets. Each source echo was compared with the receiving text. No other direct contradiction found in these pairings. Several of the issues above come from earlier decisions outside these links.

| Day | Linked cards checked |
|---|---|
| 2 | `open.2 ← chair [012]`, `stair ← rent [012]`, `call.2 ← loaf [012]`, `key ← stair [01]`, `close.2 ← key [01]` |
| 3 | `open.3 ← minutes [01]`, `fare ← dial [012]`, `call.3 ← fare [01]`, `whistle ← power [012]`, `close.3 ← sleep [01]` |
| 4 | `open.4 ← rent [012]`, `call.4 ← draft [01]`, `course ← salt [012]`, `bill ← spoon [01]`, `close.4 ← bill [012]` |
| 5 | `open.5 ← copy [01]`, `proof ← plate [012]`, `call.5 ← proof [01]`, `seals ← key [01]`, `close.5 ← carbon [012]` |
| 6 | `open.6 ← whistle [012]`, `span ← bell [012]`, `call.6 ← sleep [01]`, `hammer ← span [01]`, `close.6 ← hammer [012]` |
| 7 | `open.7 ← seals [01]`, `lease ← rent [012]`, `jar ← draft [01]`, `call.7 ← course [01]`, `awning ← lease [012]`, `close.7 ← awning [01]` |
| 8 | `open.8 ← fare [01]`, `glass8 ← glass [01]`, `call.8 ← casting [01]`, `route ← platform [01]`, `coat ← chair [012]`, `close.8 ← coat [01]` |
| 9 | `open.9 ← proof [01]`, `folio ← carbon [012]`, `call.9 ← jar [01]`, `quorum ← folio [012]`, `press ← plate [012]`, `close.9 ← press [01]` |
| 10 | `open.10 ← coat [01]`, `seal10 ← seals [01]`, `minute10 ← dial [012]`, `call.10 ← close.9 [01]`, `ledger10 ← quorum [012]`, `name10 ← press [01]`, `close.10 ← name10 [012]` |

Day one's bespoke [briefing](../Assets/DepartmentOfOrder/Gameplay/Flow.cs#L230) uses arrival → copy, brief → loaf, minutes → glass, copy → ink, power → sable, sable → chair and the trust threshold → report. Both readings of each two-way decision and all three power choices were checked. The first night's borrowed-current line explicitly handles `power.0` and `.2` on NightLine. It doesn't account for a fare already collected on the Blackout route.

### Headline, visitor and street

The three beats in each row follow options 0, 1 and 2, in order. All 30 headlines map to the correct option. No switched index found.

| Day and topic | What makes the paper | Morning and return visit |
|---|---|---|
| 1 · loaf | museum / edible Founder / collateral | Ilk's front page can carry any of the three. |
| 2 · rent | sold view / laundry roof / palace floor | Nima's spoon count works. The after-line assumes the view sale. |
| 3 · dial | pigeon / departures / private minute | Quen's punched hour follows the extra hour in the news, independent of the pointer. |
| 4 · salt | soup / pantry tickets / second tower | Pell's rented cuff is established. The stain is less certain behind velvet ropes. |
| 5 · plate | tenure / depot letter / hinged surname | Ilk is a compositor. The letters in her palm can be type even after Works takes the brass. |
| 6 · bell | early finish / egg / promoted clapper | Taro's spoon against the fence works even when the bell cannot ring. |
| 7 · lease | Ledger elm / onion gallery / cousin | Rusk offers and reclaims a sample on every route. His price can change without a prior sale. |
| 8 · route | pocket map / meal train / capped circuit | Quen's timetable works for all three. The seat problem is in the closing card. |
| 9 · folio | odd pages / both sides / appendix | Rusk can keep a mark under his thumb in each version. His blank original is a reveal. |
| 10 · name10 | three stand / wards / single hand | Sable's morning greeting precedes the badge decision. The return visit can follow any ending. |

### Voices and endings

- Matched all 15 stamp reactions to `loaf`, `power`, `chair`, `salt` and `bell` options 0–2. The licence, current, franchise, replica and clapper cues follow their own choices. No swapped lines.
- Read the 21 incoming card cues and all ten visitor cues against the opening or case that plays with them. Malk's cup can come back after either sign-in. Rusk refusing to give up the page still allows a loan or facsimile. The other intercom replies are deliberately in text.
- Checked the four intro beats, nine morning and nine decree pairs, four dusk variants, four ending stingers, twelve ending beats and three carbon beats against [the scene selector](../Assets/DepartmentOfOrder/Gameplay/Curtain.cs#L58). The three keys, warm badge, new clerk and stranded lift correspond to their own endings. A character's earlier rank alone does not decide the final appointment. The damp coat in the extra scene need not be the same carriage.
- Read each duty's start, jam, streak and three grade lines. The grade thresholds in [Rush](../Assets/DepartmentOfOrder/Core/Rush.cs#L84) and [Wire](../Assets/DepartmentOfOrder/Core/Wire.cs#L96) leave room for errors. The three proposed reactions above avoid promising exact totals.

## Reproduce

From the repository root on .NET SDK 8.0.401, `dotnet run --project Validation/Verify.csproj` exited 0 with a temporary diagnostic appended to the stock checker. The second run included grade probes and also exited 0. The temporary diagnostic was removed and `git diff --exit-code -- Validation` returned 0. The stock checker exercises 52,608 opening paths and 4,096 campaigns. It does not judge the jokes.

In the diagnostic I followed the stock random selection sequence (Random 721, seed 391 for the first 2,048 runs and run index for the rest). I compared actual Context with the selected echo plus two spaces, Encounter with opening before the topic and selected echo plus two spaces plus after following the topic, and Headline with the selected headline. All **122 distinct destination/source-option pairs** and **30 topic/option pairs** were observed. Longer combinations of unrelated historical decisions remain sampled.

Use `Office.Replay(book, 391, tape)` at a completed shift with no duty award. Read individual choices with `state.Flag(book, id)`. To see an earlier decision, replay the prefix up to its card index. At a day boundary advance to the next shift before reading its context. These end-of-day tapes replayed with the same street and ending.

| Example | Tape |
|---|---|
| Ring and drying loft | `00201120001101101000` |
| Drying loft and civic flame | `0020112000110110100010010010210000000111001001011100101` |
| Sent badge, Ascension | `0020112000110110100010010010210000000111001001011100101110010001100001000211` |
| Impression filed, letters returned | `01211020112211100010100110110100011110120` |
| Silent bell | `012110201122111000101001101101000111101200200020` |
| State residence and civic flame | `1021011021010120111002011000200021010001111000210000111` |
| Seats removed, window seat offered | `11211011002211210100021110111000210201111101100011101011101100` |
| Cancelled tram and travelling office | `0001000001120` |
| Sent badge, Betrayal | `0121001111200121000111011201201100020001000001010100110110010100102001201210` |

Human pacing, delivery, audio timing, screen fit and approval are still open. No Unity session or player was started for this pass.

<details>
<summary>Exact diagnostic used with the second run</summary>

This was appended locally to `Validation/Program.cs` on `5d953a9` for the command above. It uses the existing book, tubes, air and Require. The first run ended after the proof printout. The unchanged stock checker does not print these extra lines.

```csharp
var links46 = new HashSet<string>();
var encounters46 = new HashSet<string>();
var hits46 = new Dictionary<string, string>();
var r46 = new Random(721);
for (int run46=0;run46<4096;run46++)
{
    var z=new Shift(run46<2048?391:run46);
    for (int d=1;d<=10;d++)
    {
        if(z.Signed) z=Office.Advance(book,z,new StartShift(d)).State;
        var e=book.At(d);
        Require(book.Encounter(z,d)==e.opening);
        while(!z.Signed)
        {
            var c=book.cards[z.Position];
            if(!string.IsNullOrEmpty(c.link))
            {
                int p=z.Flag(book,c.link);
                string echo=book.cards.Single(k=>k.id==c.link).options[p].echo;
                Require(book.Context(z)==echo+"  ");
                links46.Add(c.id+"/"+p);
            }
            var allowed=Enumerable.Range(0,c.options.Length).Select(i=>Office.File(book,z,new FileDecision(c.id,i))).Where(a=>a.Accepted).ToArray();
            z=allowed[r46.Next(allowed.Length)].State;
            if(c.id==e.topic)
            {
                int n=z.Flag(book,e.topic);
                Require(book.Encounter(z,d)==c.options[n].echo+"  "+e.after && book.Headline(z,d)==e.headlines[n]);
                encounters46.Add(d+"/"+n);
            }
        }
        void Proof(string key, bool ok)
        {
            if(z.Seed!=391 || !ok || hits46.ContainsKey(key))return;
            var v=Office.Replay(book,391,z.Tape);
            Require(v.Tape==z.Tape && v.Street==z.Street && v.Outcome==z.Outcome);
            hits46[key]=z.Tape+" "+z.Street+" "+z.Outcome;
        }
        int F(string id)=>z.Flag(book,id);
        if(d==1) Proof("cancel",F("power")==0&&F("chair")==2&&z.Street!=District.NightLine);
        if(d==2) Proof("ring",F("open.2")==1&&F("rent")==1);
        if(d==5) Proof("wax",F("key")==1&&F("plate")==1);
        if(d==6) Proof("clapper",F("bell")==2);
        if(d==7) Proof("pot",F("rent")==2&&F("course")==0&&F("jar")==0);
        if(d==7) Proof("roof",F("rent")==1&&F("course")==0);
        if(d==8) Proof("seat",F("call.8")==1&&F("close.8")==0&&F("open.8")==1);
        if(d==8) Proof("fare",F("call.3")==1&&F("close.8")==1);
        if(d==9) Proof("type",F("press")==1&&F("close.9")==1&&F("call.9")==0);
        if(d==10) Proof("badge",F("open.10")==1&&z.Outcome==Ending.Ascension);
        if(d==10) Proof("malk",F("open.10")==1&&z.Outcome==Ending.Betrayal);
        if(d==10) Proof("soup",F("course")==0&&z.Outcome==Ending.Collapse);
    }
}
Console.WriteLine("D46 paired "+links46.Count+" / "+encounters46.Count);
foreach(var h in hits46) Console.WriteLine("D46 "+h.Key+" "+h.Value);

{
    var mail46=new Rush(tubes.days[0],391);
    while(!mail46.Over)
    {
        mail46.Tick(.05f);
        if(!mail46.Over && mail46.Queue.Count>0)
            mail46.Sort((mail46.Tray(mail46.Queue[0])+(mail46.Wrong==0?1:0))%3);
    }
    Console.WriteLine($"D46 post {mail46.Right} right {mail46.Wrong} wrong grade {mail46.Grade}");
    foreach(int skip46 in new[]{0,1})
    {
        var w46=new Wire(air.For(2),391);
        int n46=0;
        while(!w46.Over)
        {
            w46.Tick(.02f);
            var token46=w46.Current;
            if (token46!=null && token46.Banned && !token46.Cut && !token46.Heard)
            {
                token46.Heard=true;
                if ((n46++==0)==(skip46==0))w46.Cut();
            }
        }
        Console.WriteLine($"D46 air {w46.Right} right {w46.Slips} slips grade {w46.Grade}");
    }
}
```

</details>
