# D28 · Complaints window

[PRJ-2590](https://projects.humza.website/issues/PRJ-2590) · Rules and original copy for Claude's player integration. Based on #16 at `5d953a9`. D47 is independent.

> “May I lift my umbrella high enough to see the kerb?”
> “An umbrella must clear the portrait, hat included.”

## On the glass

**Read the request. Find its object in one of the three excuses. Stamp once.** A match refuses the request. The public asks for ordinary comforts. The Ministry is vain enough to have printed a different excuse for each one.

Each shift has six slips. Show one request and three short refusals together, in fixed left, middle, right slots. No navigation or confirmation step. Suggested bindings are 1 / 2 / 3 or D-pad left / down / right. Let the player read during the first second while the stamp rises (1.5 seconds in relaxed). Make **WAIT** and **STAMP** distinct in text and shape. Keep the refusal and relevant object visible until the paper moves. Avoid relying on sound or colour.

Six equal intervals took 40 seconds, or 60 relaxed. They now take 72 and 132, see [Fair duties](FAIR-DUTIES.md). No extra points for speed. Too early, wrong or missed costs the slip. A second stamp on the same paper spoils it, even if the first matched. No penalty carries over. Four correct covering all three keys earns grade 1. Five or six earns grade 2. Otherwise grade 0. Each lane is correct twice. Opposite slips (1 and 4, 2 and 5, 3 and 6) never share a lane, so repeating any sequence of three choices gets at most three right.

## Calling the pure rules

Load `Resources/Grievances` as JSON, deserialize the public fields once, then call `GrievanceBook.Validate(book.DayCount)`. The one-based day is the same as the shift. Use the same seed on a restart. No global RNG, Unity references, storage, input polling or audio in Core.

```csharp
var window = new Grievance(content.For(shift.Day), campaignSeed, relaxed);
// While this activity is active and unpaused
bool changed = window.Tick(dt);
if (!window.Over && pressedLane >= 0)
    window.Stamp(pressedLane); // 0, 1, 2 on fresh down edges only
```

- Read `Title`, `Length`, `Elapsed`, `Left`, `Index` (0–5), `TurnLength`, `TurnLeft`, `Age`, `ReadTime`, `Ready`, `Complaint` and `Refusal(lane)`. Use the clock here for the countdown. `Tick` returns true if one or more turns ended. A large delta may skip several papers. Pause by withholding ticks and presses.
- Bind physical down edges once. Ignore held-key repeats, discard the opener and invalidate simultaneous inputs by forwarding every distinct press. Forward early and extra presses as well. Filtering them to just the first ready frame would defeat the anti-mashing rule.
- `Stamp` returns the current `StampResult`. `Waiting` means open, `Refused` means correct. Other states are `TooSoon`, `Mismatch`, `Smudged` and `Missed`. Draw `Selected` (first lane) and `Reveal` (correct lane after resolution). Both start at -1. Use `ResultAt(index)` for past slips. `Right` includes the current provisional stamp.
- On `Over`, `Index` is 6. The text clears. Read `Grade` once, close the activity and route that one result through the host's existing duty flow. A closed window ignores further input. No campaign state or save changes here.

## Authoring

`Content/Resources/Grievances.json` has ten ordered days, each with a title and six distinct topics. Each topic must be a single word in its own complaint (≤90 characters) and refusal (≤64), absent as a whole word from the other pairs that day. Matching ignores case. “Air” is not a match inside “chair”. Distractors come from that same day. The current longest complaint is 51 characters and the longest refusal is 50.

## Reproduction

From the repository root on .NET SDK 8.0.401 run `dotnet run --project Validation/Verify.csproj`. The first run failed when a substring search in the independent test reader confused “air” with “chair”. It now splits the visible replies into whole words separately from the content validator.

The final run exited 0. The checker tried 128 seeds × ten days × two speeds × ten input patterns, totalling 25,600 windows and 48 answer layouts. Counts below come from the pure simulation.

| Reader or input | Grade 0 | Grade 1 | Grade 2 |
|---|---:|---:|---:|
| Careful, 4.5 seconds per slip | 0 | 0 | 2,560 |
| Slow, standard | 428 | 212 | 640 |
| Slow, relaxed | 0 | 0 | 1,280 |
| Mash every 120 ms | 2,560 | 0 | 0 |
| One fixed lane, each of three tested separately | 7,680 | 0 | 0 |
| Idle | 2,560 | 0 | 0 |
| Repeat 1, 2, 3 once per turn | 2,560 | 0 | 0 |
| Double-stamp every correct answer | 2,560 | 0 | 0 |
| Four right across all lanes | 0 | 2,560 | 0 |

The slow reader allows 3.3 seconds plus 80 ms per complaint character, restarting on the next slip if time runs out. Checks also cover deterministic replays, missed turns, invalid input, post-close calls, extreme seeds, ambiguous text and length limits.

**Still open** · Claude owns the screen, input, scheduling, sound, player tests and campaign integration. Verify the delay feels fair, especially on a D-pad, and review the UI at both resolutions. No Unity run, player screenshot, human reading speed or D28 acceptance is inferred from this suite.
