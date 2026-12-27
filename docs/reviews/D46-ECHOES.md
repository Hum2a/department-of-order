# D46 · Script echoes

Branch `opencode/D46-echoes` starts from `claude/D53-cut-signs`. **`Docket.json` is not edited.** The proposed copy is the 53-record list in [`D46-ECHOES.json`](D46-ECHOES.json), each `{card, option, old, new, why}` with a zero-based option index. `tools/EchoLab/` checks it against the real Docket and maps where each echo is read.

## What was wrong

Fifty-three options used the same sentence for `reply` and `echo`. The reply is shown on the Stamp page; the echo is the delayed trace read later. The real display paths are:

| Code | Where the echo is read |
|---|---|
| `Core/Shift.cs:20` `Book.Context` (via `Flow.cs:232`) | Before the briefing of a later card linked back to the choice. |
| `Core/Shift.cs:34` `Book.Encounter` (via `Flow.cs:67`, `Flow.cs:392`, `Review.cs`) | After a chapter's topic choice, before its `after` line (journal, visitor note). |
| `Gameplay/Flow.cs:362` | Stamp page, gold line after `DISPATCH /`: `Decision(Position - 4)` three cards later. |
| `Gameplay/Campaign.cs:62` | End of day: `line + "  " + Decision(Position - 2).echo`, the card before the report. |

EchoLab maps **48** lines to dispatch, **17** to `Context`, **7** to Evening and **3** to `Encounter` (75 references). The two `close.10` echoes (last card) are not reached by these four paths today but are included so all 53 pairs are fixed.

## The new lines

The old `reply` stays. Each new `echo` is a delayed consequence of the choice, not a second retelling of the reply: petty institutional malice, never cruelty to a person; plain words; one concrete detail. Examples:

- `open.2.0`: reply *Pell writes your name in chalk across the coir.* → echo **The spare mat is billed to you as a second home.**
- `seals.0`: reply *Portrait painters form a deputation about the word ACTING.* → echo **Four thousand refused requests are approved at once.**
- `coat.1`: reply *Ilk measures the distance from cuff to signature.* → echo **The coat is altered. The return ticket is cancelled.**
- `name10.1`: reply *The market bell answers the press.* → echo **Each ward receives a copy and a bill for the ink.** It reads before the chapter's `after` line about Sable's brass screws.

The longest existing echo is 61 characters, so 61 is the ceiling. New lines are **37–58** characters (mean 46.8). None uses `chair`, `tram`, `bell`, `soup` or `spoon` (case-insensitive), and no new line repeats another new line or any of the 350 existing reply/echo strings. Funniness remains an editorial call; the tool cannot judge it.

## Verification

From the repository root:

```
dotnet run --project tools/EchoLab/EchoLab.csproj
```

Exit **0**. Key lines (full output, with every site, in [`tools/EchoLab/RESULTS.txt`](../../tools/EchoLab/RESULTS.txt)):

```
Old exact matches: 53/53
Coverage: 53/53 duplicates, each exactly once
New lines: unique 53/53; repeat existing Docket text 0; overused words 0
Lengths: max existing echo 61; new min 37, mean 46.8, max 58
In memory: edited Book.Validate() PASS; remaining duplicate reply/echo pairs 0
Display map: dispatch 48, context 17, evening 7, encounter 3
Legal route checks through Office.File/Office.Advance: routes 53/53; dispatch 48/48, Book.Context 17/17, Evening formula 7/7, Book.Encounter 3/3
PASS D46 echoes: 1429 checks (...)
```

For each option EchoLab finds a legal standard route through `Office.File`/`Office.Advance` (seed 391), applies the new echoes to a `Veyr.Book` **in memory only**, and checks the real `Book.Context`/`Book.Encounter` helpers plus the exact `Decision(Position - 4)` and `Decision(Position - 2)` lookups used by dispatch and Evening. `Docket.json` is read-only and its SHA-256 is unchanged. `-- --sites` prints every option's site line.

## Limits

- No Unity editor, build, player or screenshot run; in-engine wrapping and tone are unmeasured. The 61-character ceiling is anchored to the longest existing echo, not a new layout test.
- One legal route per option is checked; other state histories can still replace dispatch with the existing offer or alarm notice. Alarm handling was not re-simulated here.
- This is a proposal for Dot to apply to `Docket.json`; until then the game still plays the old duplicate echoes.
