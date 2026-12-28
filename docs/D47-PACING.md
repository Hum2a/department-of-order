# D47 - Where the hour goes

> Refreshed 27 December 2026 for the final balance, the longer broadcasts and the D57 endings. Estimates only; no timed playtest.

[PRJ-2610](https://projects.humza.website/issues/PRJ-2610)

**Put the complaints window in the existing duty slot on shifts 3, 6 and 9.** Keep one result and one possible commendation per day. Keep the first tube and first broadcast. The resulting sequences for the four menu seeds are `P B W P B W B P W P` and `P B W B P W P B W B` (post, broadcast, window). That gives three chances to learn the activity, two shifts apart between appearances, and leaves day ten for the last familiar duty and the vote.

- **3 - Iron Ring.** Lio asks for time. The player has to deny someone the use of a clock. This also breaks up the two consecutive broadcasts on the reference route and leaves the first broadcast alone on day two.
- **6 - Foundry.** The hat and the breakfast bell are fresh in mind. Go straight from assigning the bell to discovering who has to wake up with it, at the usual break after case two.
- **9 - Archive.** Put Sunday's lost lie-in in front of the clerk just before the missing page returns. This breaks up the final two Archive shifts without teaching a fourth mechanic on the last day.

Each window now runs **72 seconds (132 relaxed)**, six slips at 12 seconds (22 relaxed) each; it used to run 40 (60 relaxed). The window's own reading happens inside that clock. The 15 / 9 / 5 seconds below for instructions and the result are still separate.

## Shift budget

The component columns are **middle seconds**: they show the middle player's reading and choice time, the scene allowance, and the duty clock. The three totals at right are minutes and seconds and include a separate 9 seconds per shift for duty instructions and the result. Columns round independently; the totals come from unrounded values.

| Shift | Duty | Words | Picks | Read | Decide | Speech & scenes | Duty clock | Walk | Slow | Middle | Fast |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | Post | 1015 | 13 | 305 | 78 | 44 | 40 | 75 | 12:42 | 9:10 | 6:05 |
| 2 | Broadcast | 603 | 7 | 181 | 42 | 24 | 42 | 37 | 7:46 | 5:35 | 3:51 |
| 3 | Window | 580 | 7 | 174 | 42 | 24 | 72 | 37 | 8:08 | 5:58 | 4:16 |
| 4 | Post | 566 | 7 | 170 | 42 | 24 | 40 | 37 | 7:28 | 5:21 | 3:41 |
| 5 | Broadcast | 561 | 7 | 168 | 42 | 24 | 42 | 37 | 7:29 | 5:22 | 3:42 |
| 6 | Window | 564 | 7 | 169 | 42 | 24 | 72 | 37 | 8:01 | 5:53 | 4:12 |
| 7 | Broadcast | 563 | 7 | 169 | 42 | 25 | 42 | 37 | 7:31 | 5:24 | 3:42 |
| 8 | Post | 554 | 7 | 166 | 42 | 23 | 40 | 37 | 7:21 | 5:17 | 3:38 |
| 9 | Window | 565 | 7 | 170 | 42 | 24 | 72 | 37 | 8:01 | 5:54 | 4:13 |
| 10 | Post | 575 | 7 | 173 | 42 | 83 | 40 | 37 | 8:36 | 6:23 | 4:02 |
| **Total** | | **6146** | **76** | **1844** | **456** | **317** | **502** | **408** | **83:02** | **60:17** | **41:22** |

**The middle route is 60:17, about an hour.** Slow is 83:02 and fast 41:22. Before this refresh the same model said 81:01 / 58:09 / 39:38. The middle rise of 2:08 comes from the duty clocks (+101 s: three 72-second windows and three 42-second broadcasts in the current schedule) and speech and scenes (+44 s, mostly the 62-second Ascension ending), offset by 17 seconds from 58 fewer words on the new reference route. Turning on Relaxed timers adds about **5:23** to the ten duties: Rush 40 to 60 on four posts (+80 s), the window 72 to 132 on three days (+180 s) and the three broadcasts 1.5x (+63 s), for a middle Relaxed total of about **65:41**. The other two menu seeds have four broadcasts and three posts; their duty clocks differ by only a few seconds from the reference route.

**The first shift is slowest.** Its last run from the shared circuit to the chair stacks the Director's call, depot, appointment and report after the player has already learned movement, filing and the tube. Let the first tube result dismiss promptly. Avoid a second tutorial there.

**Shifts 4-8 are the most repetitive.** Seven decisions every time, the duty after two cases, another call and the fourth-case rebate. In particular **5 and 6** both ask who owns a piece of office hardware, then return to an imprint and a signature. Their reading loads differ by just three words. Put a person with a very small problem between the foundry orders. Let that refusal land before the next phone call.

## Assumptions and sensitivity

- **Reference route:** the first seed-391 Ascension tape under the final balance (`1010102120101000010002111001201020110100000000200001110101021111100111200020`), with no award. Count whitespace-separated tokens containing letters or digits. For each Docket card count title, body, every option label, the chosen reply and the earlier echo on a link. Count the day's news, public rule, reason, pencil, opening, after and update once. Allow 65 more words per day for forecasts, bids, prompts and appraisal. A route with both visitor encounters and a notice is assumed. Exclude carbon hunts, repeated journal pages, menus, loading and restarts. The resulting day loads are 1015, 603, 580, 566, 561, 564, 563, 554, 565 and 575 words.
- **Slow / middle / fast** use 145 / 200 / 270 words per minute plus 10 / 6 / 3 seconds to compare effects and stamp each choice, and 15 / 9 / 5 seconds per duty for instructions and the result. Same standard duty clocks in all three columns.
- **[Curtain](../Assets/DepartmentOfOrder/Gameplay/Curtain.cs) budgets** are taken from the beat timers: 30.6 seconds for the intro and first dusk, 20.2 for each ordinary morning and dusk, and 12.1 for the final morning. The Ascension ending after it is **62 seconds** (`Stage.Total`). The three D57 ending sheets run 54 seconds (Consolidation), 58 (Betrayal) and 60 (Collapse), so choosing another ending moves the total by at most 8 seconds. The old generic final scene budget was about 17 seconds. Slow and middle see all staged beats; fast skips down to 35%. At 150 spoken words per minute, visitor greetings, card and reaction lines and the ending cue add 100% / 50% / 0% of their duration beyond reading. Their word counts are 65, 18, 21, 17, 18, 20, 22, 12, 21, 42. Scene dialogue, duty barks and the live script run inside their clocks. Allow extra time if a voice overruns a camera beat. The personnel-file and figures pages and the colophon are not in the table; allow another one to two minutes if read in full.
- **Walking** includes orienting, doors and lift. Allow 100 / 75 / 45 seconds on the first round trip and 62 / 37 / 22 thereafter, from a full walk to frequent staff shortcuts. These are allowances, not measured movement times.
- **Duty clocks:** [Rush](../Assets/DepartmentOfOrder/Core/Rush.cs) takes 40 seconds standard (60 relaxed). For [Wire](../Assets/DepartmentOfOrder/Core/Wire.cs) use the longest clean standard time for that day from the fair-broadcast table (41.96, 42.19 and 42.01 seconds on days 2, 5 and 7); relaxed is 1.5x. [Grievance](../Assets/DepartmentOfOrder/Core/Grievance.cs) takes 72 seconds standard (132 relaxed). A jam or a retry adds more.
- **No timed playtest.** A single extra second per choice adds 76 seconds. Before adding more work to any shift, time a first-time reader separately from a returning player using the staff pass. Record entry, duty start, report and return to the square. Check whether the denial on day six earns a laugh and whether the last two shifts still blur together.
