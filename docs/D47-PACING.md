# D47 · Where the hour goes

> Update, 27 December 2026: each broadcast now lasts 2.8 seconds longer, or 4.2 in relaxed mode. The tables below predate that. See [Fair broadcast](D47-FAIR-BROADCAST.md).

[PRJ-2610](https://projects.humza.website/issues/PRJ-2610) · Estimates from `8acb3c7`. No timed playtest.

**Put the complaints window in the existing duty slot on shifts 3, 6 and 9.** Keep one result and one possible commendation per day. Keep the first tube and first broadcast. The resulting sequences for the four menu seeds are `P B W P B W B P W P` and `P B W B P W P B W B` (post, broadcast, window). That gives three chances to learn the activity, two shifts apart between appearances, and leaves day ten for the last familiar duty and the vote.

- **3 · Iron Ring.** Lio asks for time. The player has to deny someone the use of a clock. This also breaks up the two consecutive broadcasts on seeds 391 and 1607.
- **6 · Foundry.** The hat and the breakfast bell are fresh in mind. Go straight from assigning the bell to discovering who has to wake up with it, at the usual break after case two.
- **9 · Archive.** Put Sunday's lost lie-in in front of the clerk just before the missing page returns. This breaks up the final two Archive shifts without teaching a fourth mechanic on the last day.

On the reference route these substitutions cost about **one extra second** (38 + 40 + 41 becomes 120). Stacking three windows would add two minutes plus instructions and results and would repeat the break in the middle of three short shifts. Budget 10–15 seconds once for the first demonstration. Keep the existing duty when resuming an old campaign if the saved schedule matters.

## Shift budget

The six component columns are **middle seconds**. The three totals at right are minutes and seconds and include a separate 9 seconds per shift for duty instructions and the result. Columns round independently.

| Shift | Words | Picks | Read | Decide | Speech & scenes | Post | Broadcast | Walk | Slow | Middle | Fast |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 1015 | 13 | 305 | 78 | 46 | 40 | 0 | 75 | 12:44 | 9:13 | 6:06 |
| 2 | 618 | 7 | 185 | 42 | 24 | 0 | 46 | 37 | 7:56 | 5:43 | 3:58 |
| 3 | 597 | 7 | 179 | 42 | 24 | 0 | 38 | 37 | 7:40 | 5:29 | 3:46 |
| 4 | 577 | 7 | 173 | 42 | 23 | 40 | 0 | 37 | 7:33 | 5:25 | 3:43 |
| 5 | 565 | 7 | 170 | 42 | 24 | 0 | 37 | 37 | 7:25 | 5:18 | 3:38 |
| 6 | 570 | 7 | 171 | 42 | 24 | 40 | 0 | 37 | 7:31 | 5:23 | 3:42 |
| 7 | 577 | 7 | 173 | 42 | 24 | 0 | 39 | 37 | 7:34 | 5:25 | 3:42 |
| 8 | 552 | 7 | 166 | 42 | 22 | 40 | 0 | 37 | 7:20 | 5:16 | 3:38 |
| 9 | 563 | 7 | 169 | 42 | 24 | 0 | 41 | 37 | 7:29 | 5:22 | 3:41 |
| 10 | 570 | 7 | 171 | 42 | 37 | 40 | 0 | 37 | 7:49 | 5:36 | 3:45 |
| Total | 6204 | 76 | 1861 | 456 | 273 | 200 | 201 | 408 | 81:01 | 58:09 | 39:38 |

**The first shift is slowest.** Its last run from the shared circuit to the chair stacks the Director's call, depot, appointment and report after the player has already learned movement, filing and the tube. Let the first tube result dismiss promptly. Avoid a second tutorial there.

**Shifts 4–8 are the most repetitive.** Seven decisions every time, the duty after two cases, another call and the fourth-case rebate. In particular **5 and 6** both ask who owns a piece of office hardware, then return to an imprint and a signature. Their reading loads differ by just five words. Put a person with a very small problem between the foundry orders. Let that refusal land before the next phone call.

## Assumptions and sensitivity

- Use the stock checker's first seed-391 Ascension tape, with no award. Count whitespace-separated tokens containing letters or digits. For each Docket card count title, body, every option label, the chosen reply and the earlier echo on a link. Count the day's news, public rule, reason, pencil, opening, after and update once. Allow 65 more words per day for forecasts, bids, prompts and appraisal. A route with both visitor encounters and a notice is assumed. Exclude carbon hunts, repeated journal pages, menus, loading and restarts.
- **Slow / middle / fast** use 145 / 200 / 270 words per minute plus 10 / 6 / 3 seconds to compare effects and stamp each choice, and 15 / 9 / 5 seconds per duty for instructions and the result. Same standard timers in all columns. This isolates reading pace from accessibility settings.
- [Curtain](../Assets/DepartmentOfOrder/Gameplay/Curtain.cs) budgets about 33 seconds for intro and first dusk, 20 for each ordinary morning and dusk and 29 for the final morning and ending. Slow and middle see all of those, fast skips down to 35%. At 150 spoken words per minute, visitor greetings, card and reaction lines and the ending cue add 100% / 50% / 0% of their duration beyond reading. Their word counts are 65, 18, 21, 17, 18, 20, 22, 12, 21, 42. Scene dialogue, duty barks and the live script run inside their clocks. Allow extra time if a voice overruns a camera beat.
- Walking includes orienting, doors and lift. Allow 100 / 75 / 45 seconds on the first round trip and 62 / 37 / 22 thereafter, from a full walk to frequent staff shortcuts. These are allowances, not measured movement times.
- [Rush](../Assets/DepartmentOfOrder/Core/Rush.cs) takes 40 seconds. For [Wire](../Assets/DepartmentOfOrder/Core/Wire.cs) use the rounded longest clean time over seeds 0–39 per day from `dotnet run --project Validation/Verify.csproj` (exit 0, 2,880 broadcasts). Seeds 4871 and 9031 swap post and broadcast after day two. [#20](https://github.com/Hum2a/department-of-order/pull/20) shortens the first broadcast and keeps subsequent ones close to 40 seconds. [#21](https://github.com/Hum2a/department-of-order/pull/21) sets the window at 40 seconds. Relaxed duties across ten days add roughly three minutes. Jams add more.

**The middle route is close to an hour.** A single extra second per choice adds 76 seconds. Before adding more work to any shift, time a first-time reader separately from a returning player using the staff pass. Record entry, duty start, report and return to the square. Check whether the denial on day six earns a laugh and whether the last two shifts still blur together.
