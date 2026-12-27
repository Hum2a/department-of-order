# D47 · Are the desk games fair? Simulated-human duty lab

Every human number in this report is an **assumption**, not a measurement of people. Reproduce with `dotnet run --project tools/DutyLab/DutyLab.csproj -c Release` (about 9 s). 500 rounds per day × game × speed × player, seeds 0–499; full per-cell output is in `tools/DutyLab/RESULTS.txt`. Two runs produced identical stdout (`932A600C…21FB05`). No game files were changed.

## Three changes most worth making (exact values)

1. **Grievance standard clock: 40 s → 72 s.** In `Assets/DepartmentOfOrder/Core/Grievance.cs` change `Length = relaxed ? 60 : 40;` to `Length = relaxed ? 132 : 72;` (this line also covers change 2). The current standard turn is 6.67 s, but one turn prints ~34 words (complaint + all three refusals): at 200 wpm that is 10.1 s before reacting. With 72 s (12 s/turn), Average grade ≥1 rises **0.0% → 96.3%** (grade 2 89.1%) in the timing probe; at 96 s Slow reaches 85.8% grade ≥1 if you want slower readers served in standard too.
2. **Grievance relaxed clock: 60 s → 132 s.** Same line: `relaxed ? 132 : 72`. Today relaxed barely moves Average (grade ≥1 0.0% → 2.5% at 10 s/turn) and does nothing for VerySlow (0.0% at 60 s, 0.0% at 120 s, 1.8% grade ≥1 at 20 s/turn). At 132 s (22 s/turn) VerySlow reaches **59.2% grade ≥1 / 34.4% grade 2**, Slow 92.9% / 80.3%, Average 97.8% / 92.2%. Cost: +32 s per standard window and +72 s per relaxed window over today (windows are on days 3, 6, 9), so `D47-PACING.md` must be re-budgeted; a Slow reader still gets 0% in standard, so 72 s standard is a floor, not full accessibility.
3. **Wire rule lead-in and gap: 1.5 s → 3.8 s (×slow), 1.9 s → 4.8 s (×slow).** Rule text is 6–10 words. Average reading (200 wpm = 3.33 words/s) plus 0.4 s change lag needs **2.2–3.4 s**, but a new rule is shown only 1.5 s before its part starts, so Average is 0.7–1.9 s late into every new part. In `Wire.cs` store the speed factor (`readonly float slow;`, set `slow=relaxed?1.5f:1;` in the constructor instead of the local `slow`), change `if(part>0)t+=1.9f*slow;` to `t+=4.8f*slow;`, and change the rule tick `Elapsed>=starts[Rules]-1.5f` to `Elapsed>=starts[Rules]-3.8f*slow;`. This gives 3.8 s standard / 5.7 s relaxed before each new part while keeping the reveal after the previous part ends. It lengthens speech by ~5.8 s standard and ~8.7 s relaxed (again update `D47-PACING.md`). **I did not re-simulate after this change**; the diagnosis below is measured, the fix is arithmetic from the measured reading times. The Grievance probe above is measured.

## Assumed players and model

| Player | Reaction mean / sd (s) | Reading (wpm) | Misread chance | Change lag (s) |
|---|---|---|---|---|
| VerySlow | 0.75 / 0.20 | 100 | 0.20 | 0.80 |
| Slow | 0.56 / 0.15 | 145 | 0.14 | 0.60 |
| Average | 0.40 / 0.11 | 200 | 0.08 | 0.40 |
| Quick | 0.29 / 0.075 | 270 | 0.05 | 0.25 |
| Expert | 0.21 / 0.045 | 360 | 0.02 | 0.12 |

- Reaction time is drawn from a Normal(mean, sd) per action, clamped to 0.08–2.5 s. A word is a run of letters/digits; reading time = words × 60 / wpm.
- Misread is rolled per standing order (Rush), per rule (Wire) or per slip (Grievance). Misread order = ignored; misread Wire rule = ignored (`word`) or replaced by a wrong prefix (next letter) / wrong length (±2 letters); misread Grievance slip = stamps a uniformly wrong lane. Flawed rules can therefore cause wrong cuts too.
- **Rush** (frame 0.05 s): form words = topic + fee + DAMP/URGENT tag; on each new order the player reads the order text and pays change lag before handling another form; the tray is chosen from rules understood at the start of handling and pressed after reading + reaction. No rule changes in Grievance, so change lag applies only where a standing rule changes (Rush orders, Wire rules 1–2; Wire rule 0 is on the untimed briefing screen).
- **Wire** (frame 0.02 s): rule *k* is shown 1.5 s before part *k* (rule 0 on the briefing, ready at 0); a rule is usable at shown + reading + change lag; presses are scheduled at max(word start, rule ready) + reaction and resolved by `Wire.Cut()`.
- **Grievance**: each turn re-reads complaint + all three refusals and stamps at max(reading, game ReadTime) + reaction; misread stamps a wrong lane. A press after the turn expires is not made.
- “Time left” = seconds remaining on the round clock at the player’s **last action** (sort / cut / stamp); 0 if none. Round-end `Left` is always 0 by construction. For Grievance a late-round miss can leave a large “last action” value because the player stopped acting before the end (not spare capacity). Jams/floods column for Grievance is missed turns; Aux is wrong sorts (Rush), slips (Wire), spoiled stamps (Grievance).

## Overall by game, player and speed (all days with content)

| Game | Speed | Player | Grade 0/1/2 % | Jams/floods per round | Aux per round | Time left (s) |
|---|---|---|---|---|---|---|
| Rush | Standard | VerySlow | 7.8/92.2/0.0 | 2.05 | 0.66 | 1.17 |
| Rush | Standard | Slow | 0.0/99.8/0.2 | 1.00 | 0.77 | 0.81 |
| Rush | Standard | Average | 0.0/5.3/94.7 | 0.00 | 0.67 | 0.56 |
| Rush | Standard | Quick | 0.0/2.6/97.4 | 0.00 | 0.53 | 0.49 |
| Rush | Standard | Expert | 0.0/1.1/98.9 | 0.00 | 0.29 | 0.38 |
| Rush | Relaxed | VerySlow | 0.1/15.9/83.9 | 0.00 | 1.23 | 1.12 |
| Rush | Relaxed | Slow | 0.1/8.3/91.6 | 0.00 | 1.27 | 0.87 |
| Rush | Relaxed | Average | 0.0/4.2/95.8 | 0.00 | 0.94 | 0.65 |
| Rush | Relaxed | Quick | 0.0/2.2/97.8 | 0.00 | 0.81 | 0.50 |
| Rush | Relaxed | Expert | 0.0/0.9/99.1 | 0.00 | 0.42 | 0.38 |
| Wire | Standard | VerySlow | 100.0/0.0/0.0 | 1.77 | 8.58 | 3.51 |
| Wire | Standard | Slow | 86.5/13.0/0.5 | 0.99 | 5.49 | 3.62 |
| Wire | Standard | Average | 23.3/59.6/17.1 | 0.27 | 2.64 | 3.36 |
| Wire | Standard | Quick | 7.1/43.3/49.6 | 0.07 | 1.19 | 3.22 |
| Wire | Standard | Expert | 1.4/4.5/94.1 | 0.02 | 0.23 | 3.18 |
| Wire | Relaxed | VerySlow | 93.2/6.8/0.0 | 1.18 | 6.24 | 5.64 |
| Wire | Relaxed | Slow | 42.6/42.5/14.9 | 0.50 | 3.52 | 5.26 |
| Wire | Relaxed | Average | 13.2/52.3/34.5 | 0.15 | 1.85 | 4.81 |
| Wire | Relaxed | Quick | 6.8/41.3/52.0 | 0.07 | 1.01 | 4.70 |
| Wire | Relaxed | Expert | 1.5/4.4/94.1 | 0.02 | 0.21 | 4.64 |
| Grievance | Standard | VerySlow | 100.0/0.0/0.0 | 6.00 | 0.00 | 0.00 |
| Grievance | Standard | Slow | 100.0/0.0/0.0 | 6.00 | 0.00 | 0.00 |
| Grievance | Standard | Average | 100.0/0.0/0.0 | 6.00 | 0.00 | 0.00 |
| Grievance | Standard | Quick | 100.0/0.0/0.0 | 5.99 | 0.00 | 0.18 |
| Grievance | Standard | Expert | 0.7/1.9/97.4 | 0.09 | 0.12 | 0.90 |
| Grievance | Relaxed | VerySlow | 100.0/0.0/0.0 | 6.00 | 0.00 | 0.00 |
| Grievance | Relaxed | Slow | 100.0/0.0/0.0 | 6.00 | 0.00 | 0.00 |
| Grievance | Relaxed | Average | 97.7/2.0/0.3 | 5.14 | 0.07 | 8.34 |
| Grievance | Relaxed | Quick | 1.1/2.2/96.7 | 0.00 | 0.31 | 2.14 |
| Grievance | Relaxed | Expert | 0.1/0.5/99.3 | 0.00 | 0.12 | 4.11 |

## Every day, game and speed (pooled across the 5 players; 2,500 rounds per cell)

| Game | Day | Std G0/G1/G2 % | Std jams/floods | Std left (s) | Rel G0/G1/G2 % | Rel jams/floods | Rel left (s) |
|---|---|---|---|---|---|---|---|
| Rush | 1 | 0.5/40.6/58.8 | 0.60 | 0.68 | 0.0/3.5/96.5 | 0.00 | 0.71 |
| Rush | 2 | 1.0/40.4/58.5 | 0.60 | 0.70 | 0.0/5.7/94.3 | 0.00 | 0.70 |
| Rush | 3 | 1.7/41.1/57.2 | 0.61 | 0.70 | 0.1/9.2/90.7 | 0.00 | 0.72 |
| Rush | 4 | 0.4/40.6/58.9 | 0.60 | 0.64 | 0.0/4.1/95.9 | 0.00 | 0.72 |
| Rush | 5 | 2.4/40.2/57.4 | 0.61 | 0.67 | 0.1/9.8/90.1 | 0.00 | 0.72 |
| Rush | 6 | 3.0/38.6/58.3 | 0.66 | 0.66 | 0.0/6.3/93.7 | 0.00 | 0.71 |
| Rush | 7 | 0.8/40.9/58.4 | 0.60 | 0.70 | 0.0/4.9/95.1 | 0.00 | 0.68 |
| Rush | 8 | 3.0/40.0/56.9 | 0.61 | 0.74 | 0.1/9.9/90.0 | 0.00 | 0.71 |
| Rush | 9 | 1.6/39.5/58.9 | 0.61 | 0.69 | 0.0/4.8/95.2 | 0.00 | 0.69 |
| Rush | 10 | 1.1/40.0/59.0 | 0.60 | 0.65 | 0.0/4.9/95.0 | 0.00 | 0.70 |
| Wire | 1 | N/A | N/A | N/A | N/A | N/A | N/A |
| Wire | 2 | 30.5/15.8/53.7 | 0.47 | 1.27 | 19.0/15.1/65.9 | 0.25 | 1.66 |
| Wire | 3 | 41.8/22.8/35.4 | 0.54 | 1.22 | 28.7/27.7/43.6 | 0.35 | 1.41 |
| Wire | 4 | 44.4/19.3/36.3 | 0.74 | 2.64 | 29.8/20.8/49.4 | 0.46 | 3.71 |
| Wire | 5 | 48.2/33.0/18.8 | 0.77 | 3.39 | 35.1/40.4/24.5 | 0.46 | 5.03 |
| Wire | 6 | 40.3/15.6/44.1 | 0.64 | 3.04 | 25.5/20.4/54.1 | 0.35 | 4.51 |
| Wire | 7 | 49.5/28.9/21.6 | 0.69 | 4.17 | 46.7/33.0/20.3 | 0.50 | 6.27 |
| Wire | 8 | 41.6/22.2/36.3 | 0.54 | 6.51 | 29.9/20.8/49.3 | 0.33 | 9.72 |
| Wire | 9 | 39.4/35.4/25.1 | 0.41 | 5.74 | 22.9/51.2/25.9 | 0.20 | 9.16 |
| Wire | 10 | 57.3/23.8/19.0 | 0.81 | 2.42 | 45.4/36.0/18.7 | 0.57 | 3.64 |
| Grievance | 1 | 80.0/0.1/19.9 | 4.79 | 0.31 | 57.6/2.6/39.8 | 3.07 | 3.43 |
| Grievance | 2 | 80.0/0.1/19.9 | 4.80 | 0.15 | 60.2/0.6/39.2 | 3.56 | 2.38 |
| Grievance | 3 | 80.0/0.1/19.9 | 4.80 | 0.16 | 60.2/0.9/39.0 | 3.52 | 2.76 |
| Grievance | 4 | 80.1/0.1/19.8 | 4.80 | 0.15 | 60.3/0.5/39.2 | 3.49 | 3.61 |
| Grievance | 5 | 80.0/0.0/19.9 | 4.80 | 0.16 | 60.4/0.4/39.2 | 3.48 | 3.71 |
| Grievance | 6 | 81.1/3.2/15.7 | 4.98 | 0.29 | 60.4/0.7/38.9 | 3.60 | 1.01 |
| Grievance | 7 | 80.0/0.0/20.0 | 4.79 | 0.40 | 58.2/2.2/39.6 | 3.12 | 3.73 |
| Grievance | 8 | 80.0/0.1/19.9 | 4.80 | 0.14 | 60.3/0.2/39.5 | 3.60 | 1.23 |
| Grievance | 9 | 80.0/0.1/19.8 | 4.80 | 0.15 | 60.2/0.7/39.1 | 3.56 | 2.21 |
| Grievance | 10 | 80.0/0.0/20.0 | 4.80 | 0.24 | 60.1/0.6/39.3 | 3.28 | 5.10 |

Full player × day × speed cells (grade split, jams/floods, aux, Right/Wrong, time left) are in `RESULTS.txt`.

## Answers to the specific questions

- **Average first-time player, first go at each game** (Average, standard, first scheduled day): **Rush day 1: yes** — 0.0/3.4/96.6% (grade ≥1 100.0%, grade 2 96.6%, jams 0.00/round, left 0.55 s). **Wire day 2: yes** — 2.2/17.4/80.4% (grade ≥1 97.8%, grade 2 80.4%, floods 0.03/round, left 1.15 s). **Grievance day 3: no** — 100.0/0.0/0.0% (grade ≥1 0.0%, missed turns 6.00/round, left 0.00 s). Across all days Average standard gets grade ≥1 on 100% Rush, 76.7% Wire and 0% Grievance; so Wire’s first-go success is day-2-specific, not a general guarantee.
- **Very slow player, does relaxed help?** **Rush: yes, dramatically** — standard 7.8/92.2/0.0% with 2.05 jams/round becomes 0.1/15.9/83.9% with 0.00 jams/round (grade ≥1 92.2% → 99.9%, grade 2 0% → 83.9%). **Wire: barely** — grade ≥1 0.0% → 6.8% (still 93.2% grade 0 and 1.18 floods/round; VerySlow is late reading rules and slow on the button). **Grievance: not at all** — 100.0/0.0/0.0% at both speeds, 6.00 missed turns/round, because relaxed doubles the turn but reading 34 words at 100 wpm takes ~20 s. The proposed Length values in changes 1–2 are what make relaxed actually reach VerySlow.
- **Perfect player cannot get top grade?** **No failures.** 29,000 perfect rounds (10 days × 2 speeds × 500 seeds for Rush and Grievance; 9 days × 2 × 500 for Wire): grade 2 every time, 0 wrong cuts/sorts, 0 slips, 0 jams for Wire/Rush. Day 10 Rush/Grievance still award grade 2 (the award coupon vanishes after day 10 but the duty grade exists).
- **Rule pair that contradicts itself?** **No contradictions found.** Every Wire rule (27 rules, 9 speeches) is a pure “cut” predicate; 1 of 27 rule pairs overlaps on some word and both say cut, so it is redundant reinforcement, never conflict. All 27 rule texts match their predicate (days 6–7 say “beginning with” instead of “starting with” — same meaning). In Rush, standing orders do overlap with different trays (e.g. 84–112 of 420 form combinations on 9 days; day 6/9 48), but “newest order wins” resolves every case; those are policy conflicts, not contradictions. No Wire/Rush rule pair asks to keep anything.
- **Difficulty spikes (Average standard, grade-2 rate vs adjacent days):**
  - **Rush:** none material. All days 91.2–97.6% grade-2; mildest dips day 3 (91.2 vs 95.3 neighbours, −4.1 pts), day 5 (91.4 vs 95.2, −3.8) and day 8 (92.2 vs 96.8, −4.6); all order texts are 8–12 words, so reading load is flat.
  - **Wire:** large spikes on most days. Average standard grade-2: day 2 **80.4%** vs 0.4% neighbours (+80.0 pts); day 3 0.4% vs 40.5% (−40.1); day 5 0.0% vs 20.5% (−20.5); day 6 **40.4%** vs 0.0% (+40.4); day 7 0.0% vs 20.2% (−20.2); day 8 0.0% vs 16.0% (−16.0); day 9 **32.0%** vs 0.0% (+32.0); day 10 **0.0%** vs 32.0% (−32.0) with 72.0% grade 0. Pooled Quick shows the same: day 3 83.8% grade 2, day 5 0.0%, day 7 14.2%, day 8 87.0%, day 10 0.0%; Relaxed Quick day 8 82.2% vs day 7 8.2%. The cause is not speech length or banned-word count (all 38.5–40.6 s, 10–13 banned words); it is where the new rule’s banned words land relative to the 1.5 s lead. Day 10’s last part opens “Some of you sent…”, all under the newly revealed “Cut words starting with S” rule; day 5’s last part opens “We went…”, under the new W rule; day 7’s “First prize…”, under the new F rule; Average is still reading those 9–10-word rules. Day 2’s S-words appear after Average finishes the rule. Misreads (8% per rule → ~22% of rounds with at least one bad rule) then turn missed words into floods every 4 slips.
  - **Grievance:** at Average standard everything is 0% (floor effect), so the spike appears in the strongest cell: Expert standard day 6 is **78.6% grade 2** vs 99.4–100% on adjacent days (grade 0 5.6% vs 0.2%; missed turns 0.89/round vs 0.00) — day 6 has **37.2 words per turn** vs 32.5 on days 1/7 and 33–35 elsewhere. Day 6 is also the hardest scheduled window (days 3/6/9). After the proposed time increase day 6 should still be the hardest Grievance day and may need its slips shortened by a few words.

## Limits

- Simulated players, not evidence of fun, learning, fatigue, or real players. The profiles, normal reaction spread, misread rates, change lag and word-count reading are assumptions; results move with them (the rank order of profiles and the direction of the timing findings do not).
- A first-time player is modelled as constant-profile with no learning; no player adapts across days or learns the rule vocabulary.
- Grievance is modelled as reading every complaint and all three refusals; a player who scans only for the topic word would do better.
- Wire misreads are one model (ignore word / next-letter prefix / ±2 letters); Rush and Grievance have no standing-rule change inside a round.
- 500 seeds (0–499) per cell; the 500-round cells have ±~1–2 point sampling noise on percentages near 50. No Unity run, no human playtest, and the proposed Wire timing change was not re-simulated.
