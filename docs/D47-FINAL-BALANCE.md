# D47 - Final balance

[PRJ-2610](https://projects.humza.website/issues/PRJ-2610) - branch `opencode/D47-final-balance`, started from `origin/claude/batch-next` at `d65d871`. No Unity run, no build and no timed playtest. Estimates only; a real player's view is still needed from PRJ-2626.

## The two numbers

New campaigns now ask for **64 Loyalty** and **52 Trust** for the chair. `Standing >= 55`, `Grade == 2` and every other rule are unchanged.

- **Loyalty 62 -> 64.** One line: it moves the chair just past the 62-63 Loyalty where the odd-day dearest pattern finishes, taking that fixed pattern from 53.1% to 37.2% at full duty grades and dearest-cheap-dearest from 41.2% to 21.0% at grade 0.
- **Trust 48 -> 52.** One line: it asks for four more Trust for the chair, taking dearest-cheap-dearest from 39.1% to 13.4% at grade 1 and from 23.3% to 5.1% at grade 2.

The old 0.7.1 note of 62-71% for dearest-cheap-dearest predates the fair-duties cuts already on `batch-next`. Before this change the same balance lab found the best blind patterns still above the line on the current base: dearest-cheap-dearest reached **41.2%** Ascension at grade 0, and odd-days-dearest reached **53.1%** at grade 2. Both are now under 40% at every duty grade.

Only `Assets/DepartmentOfOrder/Core/Shift.cs` changes a rule:

```csharp
public bool Balanced { get; }
public Ending Outcome => Day != 10 || !Signed ? Ending.Pending :
    Stability < 35 || Services < 29 || Tension >= 78 ? Ending.Collapse :
    Loyalty < 40 || (Trust < 42 && Ceremony > Ledger) ? Ending.Betrayal :
    Grade == 2 && Loyalty >= (Balanced ? 64 : 62) && Standing >= 55 && Trust >= (Balanced ? 52 : 48)
        ? Ending.Ascension : Ending.Consolidation;
```

`Balanced` is true only for new campaigns (`Shift(seed)`, `Replay(..., balanced: true)`). Ledgers begun before the change, including legacy, pre-biscuit and earlier-price ledgers, replay with `Balanced = false` and keep 62 Loyalty and 48 Trust.

No card cost or effect changed, so no card wording changed. The briefing phrase did state the old numbers and is updated in `Content/Resources/Phrases.json`:

> For Sable's chair, finish as Director with **64 Loyalty, 52 Trust** and one office at 55. Low Order or high Heat can cost you a grade overnight.

## Before and after

Both sides use `tools/BalanceLab` with **4000 campaigns per habit, seeds 0..3999**, `--seedbase 0 --runs 4000 --no-remedies` and duty grades 0, 1 and 2. Grade 0, 1 or 2 is the grade awarded at the duty slot every day (`--bonus 0`, `1`, `2`). Percentages are Ascension share; `before -> after`.

### Blind fixed patterns

| Fixed pattern | Grade 0 | Grade 1 | Grade 2 |
|---|---|---|---|
| Dearest, cheapest, dearest in turn (`Cycle3-ECE`) | 41.2 -> 21.0 | 39.1 -> 13.4 | 23.3 -> 5.1 |
| Dearest on odd days (`OddDaysExpensive`) | 18.8 -> 12.3 | 34.1 -> 18.7 | 53.1 -> 37.2 |
| Dearest-cheapest-cheapest-dearest (`Cycle4-ECEE`) | 17.6 -> 6.3 | 18.3 -> 5.0 | 15.2 -> 2.3 |
| Dearest always (`MostExpensive`) | 3.2 -> 0.4 | 2.8 -> 0.2 |3.0 -> 0.3 |
| Cheapest always | 0 -> 0 | 0 -> 0 | 0 -> 0 |
| Dearest on even days | 0 -> 0 | 0 -> 0 | 0 -> 0 |
| First / Middle / Last / Copy previous | 0 -> 0 | 0-0.1 -> 0 | 0-0.8 -> 0-0.5 |
| **Highest of all 30 blind fixed patterns** | **41.2 -> 21.0** | **39.1 -> 18.7** | **53.1 -> 37.2** |

The 30 fixed patterns are First, Middle, Last, MostExpensive, Cheapest, CopyPrevious, the 22 mixed E/C cycles of length 2-4, OddDaysExpensive and EvenDaysExpensive. Every one is under 40% at every duty grade. The highest after is OddDaysExpensive at grade 2, 37.2% (95% Wilson interval about 35.7-38.7).

### Thoughtful play and ordinary uneven play

| Player | Grade 0 | Grade 1 | Grade 2 |
|---|---|---|---|
| Careful (one-step safety heuristic, tin reserve) | 98.8 -> 94.8 | 99.8 -> 99.7 | 100 -> 100 |

Careful stays above 85% at every duty grade; it is still 94.8% when every duty falls short. Ordinary random play keeps all four endings with a fair share:

| Duty grade | Ascension | Consolidation | Betrayal | Collapse |
|---|---|---|---|---|
| 0 before -> after | 7.5 -> 4.5 | 39.9 -> 42.9 | 11.3 -> 11.3 | 41.3 -> 41.3 |
| 1 before -> after | 13.2 -> 8.4 | 44.6 -> 49.4 | 12.1 -> 12.1 | 30.2 -> 30.2 |
| 2 before -> after | 16.5 -> 9.2 | 47.2 -> 54.4 | 12.8 -> 12.8 | 23.6 -> 23.6 |

Every ending has at least 4.5% and no ending has more than 54.4% in that sample.

### Before day six

`Validation/BalanceChecks.cs` walks 120 ordinary random campaigns and, at every morning start on days 2-6, runs a bounded beam search (width 24, ignoring desk awards) for any good ending (Ascension or Consolidation). In **600 snapshots, 595 still had a good path and 5 had none; all 5 showed the existing briefing warning** (`Order < 35`, `Service < 29`, `Heat >= 78`, `Loyalty < 40` or `Trust < 42` with Ceremony over Ledger). **0 were silent.** The search is conservative: it never claims no path exists, only that it did not find one, so any genuinely locked-out state is covered by the same warning check.

## Old saves keep their rules

- `Shift` gained `Balanced` (see above). `Shift(seed)` is balanced; legacy, pre-biscuit and earlier-price ledgers are not.
- `Content/Records.cs` saves a new balanced ledger as **version 8**; a version 7 ledger saved again stays version 7, version 6 stays 6 and earlier versions keep their versions. `Read` accepts 1-8 and passes `balanced: r.version >= 8`.
- Older builds cannot open a version 8 save, as before with version 7.
- `Office.Replay` and `Shift` keep optional `balanced = true` last, so existing call sites compile. A replay of the old reference Ascension tape with `balanced: false` still gives Ascension at 62 Loyalty; the same tape under new terms gives Consolidation.

## Estimated length

`docs/D47-PACING.md` is refreshed for the new reference route, the 72-second complaint windows, the 1.5x longer relaxed duties, the 41-43 second standard broadcasts and the D57 endings (Ascension 62 s; Consolidation 54 s, Betrayal 58 s, Collapse 60 s). With the middle route using the first seed-391 Ascension tape under the new terms and no awards:

| Player | Previous estimate | Refreshed estimate |
|---|---|---|
| Slow (145 wpm) | 81:01 | **83:02** |
| Middle (200 wpm) | 58:09 | **60:17** |
| Fast (270 wpm) | 39:38 | **41:22** |

The middle estimate is **60:17, about an hour**. Relaxed duty clocks add about 5:23 (middle Relaxed about 65:41). The new personnel-file/figures pages and colophon are not in the table; allow another one to two minutes if read in full. These are allowances, not a timed playtest.

## Checks

`dotnet run --project Validation/Verify.csproj` exits 0. New `Validation/BalanceChecks.cs` (called from `Validation/Program.cs`) runs 61,800 campaigns and checks:

- all 30 blind fixed patterns are under 40% Ascension at duty grades 0, 1 and 2 (600 campaigns each);
- Careful exceeds 85% at all three grades;
- ordinary random play (2000 campaigns per grade) gives every ending at least 3% and none over 60%;
- old-rule replay keeps the 62-Loyalty Ascension tape at 62/48; new rules move it to Consolidation; legacy, earlier and pre-biscuit replays are not balanced;
- `briefing.for-sables-chair` states 64/52/55 and no live phrase still promises 62/48;
- ordinary morning snapshots on days 2-6 have a good path or carry the existing warning.

Output ends with:

```
PASS final balance: 61800 campaigns, 30 fixed patterns under 40%, Careful above 85%, all four endings for ordinary play, old saves on 62/48, new saves on 64/52, brief wording matches
```

BalanceLab reproduction (the before side needs `Shift.cs` at `d65d871`): `dotnet run --project tools/BalanceLab -c Release -- --runs 4000 --no-remedies [--bonus 1|2]`.

## Unity handoff (not changed here except `Content/Records.cs`)

- **Reference tape changed.** The old seed-391 `rise` tape `0020112000110110100010010010210000000111001001011100101110010001100001000211` is now a Consolidation under the new terms. Replace it with the first new seed-391 Ascension tape from Validation (`PATH Ascension`): `1010102120101000010002111001201020110100000000200001110101021111100111200020`. Sites in Unity files: `Gameplay/Review.cs:484` (`rise`), `Gameplay/Ending.cs:309`, `Gameplay/Hands.cs:239` and `Hands.cs:268`, `Gameplay/Opening.cs:101`, `Tests/EditMode/Legality.cs:40`. The Collapse, Betrayal and Consolidation reference tapes still give the same outcomes.
- **Journal replay on old saves:** `Gameplay/Flow.cs:471` calls `Office.Replay` to redraw an earlier page's credit line; pass `state.Balanced` as the final argument so a version 7 ledger redraws under 62/48.
- **Old Trust 48 narrative switches:** `Gameplay/Flow.cs:257` (Oren has countersigned) and `Gameplay/Campaign.cs:113` (Malk's key note) still compare Trust with 48. If they are meant to mark the chair threshold, change them to 52; they are Antigravity/Claude's files.
- **Save-version tests:** update new-save expectations from 7 to 8 in `Tests/EditMode/Carbons.cs:30`, `Tubes.cs:69`, `Legality.cs:29` and `145` (`earlier ? 6 : 8`), and `Biscuits.cs:87` (`terms ? 8 : 3`). `Biscuits.cs`'s careful heuristic deliberately keeps its 62/48 weights: over its 200 seeds that same player earns the chair 81% of the time under the old rule and 76.5% under the new one (the test asks for more than 75%). Weighting it 64/52 drops it to 52%, because it then neglects Heat and collapses, not because the rule is unfair: this file's Careful player gets 97% on the same seeds with no desk awards.
- **What was not seen:** Unity compile and all Windows/EditMode/PlayMode/Review checks were not run. A real player's balance, fun and natural length are still unmeasured (PRJ-2626).
