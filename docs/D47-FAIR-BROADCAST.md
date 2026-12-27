# D47 · A fair broadcast

Branch `opencode/D47-fair-broadcast` starts from Job 1 (`opencode/D50-core-guards`). The change is in **`Assets/DepartmentOfOrder/Core/Wire.cs` only**; `Speeches.json`, `Gameplay/`, `UI/` and `D47-PACING.md` were not edited. Validation gained `Validation/BroadcastChecks.cs` (and one call in `Validation/Program.cs`), and `tools/BroadcastLab/` reproduces every number.

## The change

**Chosen pair: lead-in 3.3 s, gap 3.3 s (standard; both ×1.5 in relaxed).** The rule is revealed during the pause after the previous part ends, 3.3 s before its own part starts. In `Wire.cs`:

```csharp
internal const float DefaultLead=3.3f, DefaultGap=3.3f; // was hard-coded 1.5f and 1.9f
readonly float slow,lead,gap;
public Wire(AirDay day,int seed,bool relaxed=false):this(day,seed,relaxed,DefaultLead,DefaultGap){}
internal Wire(AirDay day,int seed,bool relaxed,float leadIn,float partGap) { ... lead=leadIn; gap=partGap; slow=relaxed?1.5f:1; ... if(part>0)t+=gap*slow; ... }
public float RuleAge=>Elapsed-(starts[Rules-1]-lead*slow);
// Tick: while(Rules<3&&Elapsed>=starts[Rules]-lead*slow)Rules++;
```

`RuleAge` now counts from the actual reveal (`starts[Rules-1] - lead*slow`), so the 3.4 s `RuleAge < 3.4f` highlight in `Air.cs` starts when the rule appears. The public constructor signature is unchanged; the extra constructor is `internal` for the lab and checks. The Job 1 guards (invalid dt, `CheckStructure`, content audits) are kept.

**Seconds gained:** every standard broadcast grows by **2.80 s** (two inter-part pauses, 1.9 s → 3.3 s each); every relaxed broadcast grows by **4.20 s** (×1.5). This is constant over all days/seeds; the exact per-day before/after lengths (38.5–40.6 s → 41.3–43.4 s standard; 56.7–59.8 s → 60.9–64.0 s relaxed) are below. `D47-PACING.md` uses these lengths and should be updated by its owner; if a campaign has N broadcasts the cost is N × 2.8 s standard (N × 4.2 s relaxed).

## Model and how the pair was chosen

Same assumed five profiles and parameters as `tools/DutyLab`: reaction mean/sd .75/.20, .56/.15, .40/.11, .29/.075, .21/.045 s; reading 100/145/200/270/360 wpm; misread chance .20/.14/.08/.05/.02 per rule; change lag .80/.60/.40/.25/.12 s after each new rule. A misread starts-rule uses the next letter (S→T); a misread long-rule shifts the length threshold ±2.

**One refinement from D47:** reaction to a word may start when the word enters the cuttable window (`Early = 0.2 s` before it is spoken), because `Air.cs` draws upcoming words to the right of the needle; the press is still `max(window start, rule ready) + reaction` and resolved by `Wire.Cut()`. Under D47’s stricter press-at-word-start model, the one-letter word `I` on day 10 had a 0.49 s window against a 0.40 s mean reaction and kept Average below 90% on day 10 even at longer leads (87.5% at 3.8/4.8, 200 seeds). The before and after columns below both use the refined model; if the stricter D47 model is kept, timing alone does not meet the 90% target and a `Speeches.json` word move is needed. **No speech words were moved here** because the chosen timing meets the targets with every current speech unedited.

Search: lead-in = gap in 0.1 s steps from 2.4 to 4.4 s (plus the proposed 3.8/4.8 and lead+1 gap pairs), 500 seeds per day, standard speed; criteria: Average grade ≥1 on ≥90% of rounds on **every** day (2–10), Quick top-grade rate moves ≤35 points between neighbouring days, perfect play always grade 2. Lead-in ≤ gap keeps the reveal inside the pause after the previous part. Candidate table (all 500-seed rows are in `tools/BroadcastLab/RESULTS.txt`):

| Lead-in (s) | Gap (s) | Average min day grade >=1 % | Average grade >=1 % by day 2..10 | Quick grade 2 % by day 2..10 | Quick max neighbour move (pts) | Qualifies | Added std / rel seconds | Note |
|---|---|---|---|---|---|---|---|---|
| 1.5 | 1.9 | 72.8 | 95 86 84 82 90 73 84 96 78 | 89 86 86 0 87 15 85 0 0 | 86.6 | no | 0.0 / 0.0 | old baseline |
| 2.4 | 2.4 | 79.2 | 95 91 91 83 90 81 90 90 79 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 1.0 / 1.5 | L=G |
| 2.5 | 2.5 | 79.2 | 95 91 91 87 90 82 90 90 79 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 1.2 / 1.8 | L=G |
| 2.6 | 2.6 | 79.2 | 95 91 91 88 90 86 90 90 79 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 1.4 / 2.1 | L=G |
| 2.7 | 2.7 | 79.2 | 95 91 91 90 90 90 90 90 79 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 1.6 / 2.4 | L=G |
| 2.8 | 2.8 | 79.4 | 95 91 91 90 90 93 90 90 79 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 1.8 / 2.7 | L=G |
| 2.9 | 2.9 | 81.2 | 95 91 91 90 90 95 90 90 81 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 2.0 / 3.0 | L=G |
| 3.0 | 3.0 | 82.6 | 95 91 91 90 90 96 90 91 83 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 2.2 / 3.3 | L=G |
| 3.1 | 3.1 | 86.8 | 95 91 91 91 90 96 90 92 87 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 2.4 / 3.6 | L=G |
| 3.2 | 3.2 | 89.4 | 95 91 91 91 90 96 90 95 89 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 2.6 / 3.9 | L=G |
| 3.3 | 3.3 | 90.2 | 95 91 91 91 90 96 90 97 92 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 2.8 / 4.2 | L=G |
| 3.4 | 3.4 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 3.0 / 4.5 | L=G |
| 3.5 | 3.5 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 3.2 / 4.8 | L=G |
| 3.6 | 3.6 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 3.4 / 5.1 | L=G |
| 3.7 | 3.7 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 3.6 / 5.4 | L=G |
| 3.8 | 3.8 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 3.8 / 5.7 | L=G |
| 3.9 | 3.9 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 4.0 / 6.0 | L=G |
| 4.0 | 4.0 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 4.2 / 6.3 | L=G |
| 4.1 | 4.1 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 4.4 / 6.6 | L=G |
| 4.2 | 4.2 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 4.6 / 6.9 | L=G |
| 4.3 | 4.3 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 4.8 / 7.2 | L=G |
| 4.4 | 4.4 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 5.0 / 7.5 | L=G |
| 3.8 | 4.8 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 5.8 / 8.7 | proposed 3.8 lead / 4.8 gap |
| 3.2 | 4.2 | 89.4 | 95 91 91 91 90 96 90 95 89 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 4.6 / 6.9 | L+1 gap |
| 3.4 | 4.4 | 90.2 | 95 91 91 91 90 96 90 98 93 | 89 86 86 91 87 85 85 85 85 | 4.4 | YES | 5.0 / 7.5 | L+1 gap |
| 3.0 | 4.0 | 82.6 | 95 91 91 90 90 96 90 91 83 | 89 86 86 91 87 85 85 85 85 | 4.4 | no | 4.2 / 6.3 | L+1 gap |

Shortest qualifying pair: **3.3 / 3.3 s**. 3.2 / 3.2 s fails (Average minimum 89.4% on a day; Quick still passes). 3.8 / 4.8 s also qualifies but adds 5.8 s standard / 8.7 s relaxed instead of 2.8 / 4.2 s, so it is not the shortest.

## Before and after, all nine days and five players

Each cell is 500 rounds; “before” is the old Wire (lead 1.5 s, gap 1.9 s), “after” is lead 3.3 s, gap 3.3 s, same `Speeches.json`. All grade 0/1/2 splits are in `tools/BroadcastLab/RESULTS.txt`; the table gives grade ≥1 and grade 2 shares.

| Day | Player | Std >=1 % before -> after | Std grade2 % before -> after | Relaxed >=1 % before -> after | Relaxed grade2 % before -> after |
|---|---|---|---|---|---|
| 2 | VerySlow | 2.6 -> 31.4 | 0.0 -> 0.8 | 87.0 -> 88.2 | 33.4 -> 52.0 |
| 2 | Slow | 91.0 -> 94.2 | 24.6 -> 68.8 | 89.4 -> 89.6 | 69.0 -> 69.0 |
| 2 | Average | 94.6 -> 95.2 | 80.2 -> 80.2 | 93.0 -> 93.0 | 78.0 -> 78.0 |
| 2 | Quick | 96.2 -> 96.2 | 89.0 -> 89.0 | 94.6 -> 94.6 | 86.8 -> 86.8 |
| 2 | Expert | 98.8 -> 98.8 | 96.8 -> 96.8 | 98.2 -> 98.2 | 95.8 -> 95.8 |
| 3 | VerySlow | 0.8 -> 7.2 | 0.0 -> 0.0 | 36.2 -> 76.0 | 0.0 -> 30.0 |
| 3 | Slow | 51.0 -> 83.2 | 0.0 -> 29.2 | 83.4 -> 83.6 | 0.0 -> 60.8 |
| 3 | Average | 86.2 -> 91.4 | 0.2 -> 76.6 | 91.6 -> 91.6 | 77.8 -> 77.8 |
| 3 | Quick | 96.0 -> 96.0 | 85.8 -> 85.8 | 93.6 -> 93.6 | 85.2 -> 85.2 |
| 3 | Expert | 98.8 -> 98.8 | 94.6 -> 94.6 | 97.6 -> 97.6 | 93.6 -> 93.6 |
| 4 | VerySlow | 0.0 -> 2.8 | 0.0 -> 0.0 | 40.8 -> 64.4 | 0.0 -> 21.8 |
| 4 | Slow | 50.0 -> 73.8 | 0.0 -> 33.6 | 78.6 -> 85.8 | 10.0 -> 66.2 |
| 4 | Average | 84.4 -> 91.0 | 1.0 -> 77.2 | 92.4 -> 92.4 | 78.4 -> 78.4 |
| 4 | Quick | 95.8 -> 95.8 | 86.4 -> 86.4 | 96.0 -> 96.0 | 83.6 -> 83.6 |
| 4 | Expert | 98.8 -> 98.8 | 95.4 -> 95.4 | 97.6 -> 97.6 | 94.2 -> 94.2 |
| 5 | VerySlow | 0.0 -> 0.0 | 0.0 -> 0.0 | 0.0 -> 30.0 | 0.0 -> 0.0 |
| 5 | Slow | 0.0 -> 57.0 | 0.0 -> 0.0 | 72.2 -> 87.4 | 0.0 -> 69.0 |
| 5 | Average | 82.0 -> 90.8 | 0.0 -> 81.2 | 92.0 -> 92.8 | 0.0 -> 85.2 |
| 5 | Quick | 91.6 -> 95.4 | 0.0 -> 90.8 | 95.4 -> 95.4 | 92.4 -> 92.4 |
| 5 | Expert | 97.6 -> 97.6 | 96.4 -> 96.4 | 97.8 -> 97.8 | 96.4 -> 96.4 |
| 6 | VerySlow | 0.8 -> 8.0 | 0.0 -> 0.0 | 57.8 -> 71.6 | 3.2 -> 22.6 |
| 6 | Slow | 57.8 -> 79.6 | 0.4 -> 43.2 | 82.0 -> 82.2 | 35.0 -> 59.2 |
| 6 | Average | 90.2 -> 90.2 | 51.6 -> 77.2 | 91.2 -> 91.2 | 79.8 -> 79.8 |
| 6 | Quick | 95.8 -> 95.8 | 86.6 -> 86.6 | 93.6 -> 93.6 | 84.2 -> 84.2 |
| 6 | Expert | 98.6 -> 98.6 | 95.8 -> 95.8 | 98.6 -> 98.6 | 95.0 -> 95.0 |
| 7 | VerySlow | 0.0 -> 0.0 | 0.0 -> 0.0 | 0.0 -> 39.6 | 0.0 -> 0.0 |
| 7 | Slow | 2.2 -> 51.2 | 0.0 -> 0.0 | 65.8 -> 86.6 | 0.0 -> 66.2 |
| 7 | Average | 72.8 -> 96.2 | 0.0 -> 79.2 | 85.8 -> 94.8 | 50.2 -> 77.6 |
| 7 | Quick | 87.2 -> 98.6 | 15.0 -> 85.0 | 98.8 -> 98.8 | 82.4 -> 82.4 |
| 7 | Expert | 100.0 -> 100.0 | 96.2 -> 96.2 | 99.8 -> 99.8 | 93.0 -> 93.0 |
| 8 | VerySlow | 0.8 -> 12.0 | 0.0 -> 0.0 | 44.2 -> 70.2 | 0.0 -> 32.0 |
| 8 | Slow | 58.0 -> 79.0 | 0.0 -> 41.6 | 72.6 -> 83.6 | 0.0 -> 62.8 |
| 8 | Average | 83.6 -> 90.2 | 0.0 -> 77.0 | 91.2 -> 91.2 | 79.6 -> 79.6 |
| 8 | Quick | 95.4 -> 95.4 | 85.4 -> 85.4 | 94.8 -> 94.8 | 84.2 -> 84.2 |
| 8 | Expert | 98.4 -> 98.4 | 93.6 -> 93.6 | 96.0 -> 96.0 | 91.0 -> 91.0 |
| 9 | VerySlow | 0.0 -> 20.4 | 0.0 -> 0.0 | 47.6 -> 63.0 | 0.0 -> 0.0 |
| 9 | Slow | 64.4 -> 76.4 | 0.0 -> 5.6 | 81.2 -> 95.4 | 1.8 -> 63.2 |
| 9 | Average | 95.8 -> 97.2 | 68.8 -> 69.0 | 87.8 -> 97.2 | 0.0 -> 79.4 |
| 9 | Quick | 92.0 -> 98.8 | 0.0 -> 85.4 | 99.6 -> 99.6 | 86.2 -> 86.2 |
| 9 | Expert | 99.8 -> 99.8 | 93.6 -> 93.6 | 100.0 -> 100.0 | 93.6 -> 93.6 |
| 10 | VerySlow | 0.0 -> 0.0 | 0.0 -> 0.0 | 12.0 -> 19.8 | 0.0 -> 0.0 |
| 10 | Slow | 14.4 -> 25.0 | 0.0 -> 0.0 | 54.0 -> 84.2 | 0.0 -> 51.0 |
| 10 | Average | 77.8 -> 92.4 | 0.0 -> 69.0 | 76.6 -> 93.0 | 0.0 -> 76.6 |
| 10 | Quick | 85.8 -> 99.0 | 0.0 -> 85.0 | 99.2 -> 99.2 | 83.6 -> 83.8 |
| 10 | Expert | 100.0 -> 100.0 | 93.6 -> 93.8 | 99.8 -> 99.8 | 93.0 -> 93.0 |

Overall pooled by player and speed (9 days, 4,500 rounds per cell):

| Player | Speed | Before 0/1/2 % | After 0/1/2 % | Before >=1 / grade2 % | After >=1 / grade2 % |
|---|---|---|---|---|---|
| VerySlow | Standard | 99.4/0.6/0.0 | 90.9/9.0/0.1 | 0.6 / 0.0 | 9.1 / 0.1 |
| Slow | Standard | 56.8/40.4/2.8 | 31.2/44.2/24.7 | 43.2 / 2.8 | 68.8 / 24.7 |
| Average | Standard | 14.7/62.8/22.4 | 7.3/16.4/76.3 | 85.3 / 22.4 | 92.7 / 76.3 |
| Quick | Standard | 7.1/43.1/49.8 | 3.2/10.2/86.6 | 92.9 / 49.8 | 96.8 / 86.6 |
| Expert | Standard | 1.0/3.9/95.1 | 1.0/3.8/95.1 | 99.0 / 95.1 | 99.0 / 95.1 |
| VerySlow | Relaxed | 63.8/32.1/4.1 | 41.9/40.5/17.6 | 36.2 / 4.1 | 58.1 / 17.6 |
| Slow | Relaxed | 24.5/62.6/12.9 | 13.5/23.4/63.0 | 75.5 / 12.9 | 86.5 / 63.0 |
| Average | Relaxed | 10.9/39.8/49.3 | 7.0/13.9/79.2 | 89.1 / 49.3 | 93.0 / 79.2 |
| Quick | Relaxed | 3.8/10.8/85.4 | 3.8/10.8/85.4 | 96.2 / 85.4 | 96.2 / 85.4 |
| Expert | Relaxed | 1.6/4.4/94.0 | 1.6/4.4/94.0 | 98.4 / 94.0 | 98.4 / 94.0 |

Criterion detail after (standard, 500 seeds/day) — the weakest Average day is 90.2% and the largest Quick neighbour move is 4.4 points:

| Day | Average grade 0/1/2 % | Average grade >=1 % | Quick grade 0/1/2 % | Quick grade2 % | Quick move from previous day (pts) |
|---|---|---|---|---|---|
| 2 | 4.8/15.0/80.2 | 95.2 | 3.8/7.2/89.0 | 89.0 | - |
| 3 | 8.6/14.8/76.6 | 91.4 | 4.0/10.2/85.8 | 85.8 | 3.2 |
| 4 | 9.0/13.8/77.2 | 91.0 | 4.2/9.4/86.4 | 86.4 | 0.6 |
| 5 | 9.2/9.6/81.2 | 90.8 | 4.6/4.6/90.8 | 90.8 | 4.4 |
| 6 | 9.8/13.0/77.2 | 90.2 | 4.2/9.2/86.6 | 86.6 | 4.2 |
| 7 | 3.8/17.0/79.2 | 96.2 | 1.4/13.6/85.0 | 85.0 | 1.6 |
| 8 | 9.8/13.2/77.0 | 90.2 | 4.6/10.0/85.4 | 85.4 | 0.4 |
| 9 | 2.8/28.2/69.0 | 97.2 | 1.2/13.4/85.4 | 85.4 | 0.0 |
| 10 | 7.6/23.4/69.0 | 92.4 | 1.0/14.0/85.0 | 85.0 | 0.4 |

Perfect play: old 1.5/1.9 **9,000 rounds, 0 failures**; new 3.3/3.3 **9,000 rounds, 0 failures** to grade 2 (all 9 days × 500 seeds × both speeds). `Validation/BroadcastChecks.cs` checks RuleAge at every reveal and the length gain: **811 checks pass**; `Wire.RuleAge` equals `Elapsed - (partStart - lead*slow)` in every tested case and the rule becomes active exactly at the reveal. BroadcastLab reports `RuleAge checks: 1080, failures: 0`.

| Day | Standard before | Standard after | Gain std | Relaxed before | Relaxed after | Gain rel |
|---|---|---|---|---|---|---|
| 2 | 39.16 | 41.96 | 2.80 | 57.68 | 61.88 | 4.20 |
| 3 | 38.51 | 41.31 | 2.80 | 56.71 | 60.91 | 4.20 |
| 4 | 39.52 | 42.32 | 2.80 | 58.23 | 62.43 | 4.20 |
| 5 | 39.39 | 42.19 | 2.80 | 58.04 | 62.24 | 4.20 |
| 6 | 39.17 | 41.97 | 2.80 | 57.70 | 61.90 | 4.20 |
| 7 | 39.21 | 42.01 | 2.80 | 57.76 | 61.96 | 4.20 |
| 8 | 39.31 | 42.11 | 2.80 | 57.91 | 62.11 | 4.20 |
| 9 | 38.54 | 41.34 | 2.80 | 56.76 | 60.96 | 4.20 |
| 10 | 40.59 | 43.39 | 2.80 | 59.83 | 64.03 | 4.20 |

## Verification

| Command | Result |
|---|---|
| `dotnet run --project Validation/Verify.csproj` | **exit 0**; existing checks plus `PASS core guards: 11494 checks` and `PASS fair broadcast: 811 checks (Wire 3.3/3.3 lead/gap, RuleAge at every reveal, +2.8 s standard / +4.2 s relaxed)` |
| `dotnet run --project tools/BroadcastLab/BroadcastLab.csproj -c Release` | ~20 s; full candidate, 90-cell, criterion, seconds and RuleAge tables in `tools/BroadcastLab/RESULTS.txt` |

## Limits

- Profiles, reaction spread, misread rates, change lag, reading speed and the Early-window refinement are assumptions, not measurements of people; simulated success is not evidence that the broadcast feels fair or fun to a person.
- The lead-in/gap search is on a 0.1 s grid with lead-in ≤ gap; the shortest qualifying pair on that grid is 3.3/3.3 s. Shorter fractional values or lead-in > gap were not tested; lead-in > gap would show the next rule while the previous part is still being spoken.
- The refined model changes the D47 before numbers slightly from the earlier report (e.g. day-10 Average grade ≥1 rises because the one-letter-word artefact is removed). Both columns in this report use the same refined model.
- No Unity editor/build/player was run; no `Speeches.json` or pacing document was edited. The `D47-PACING.md` estimates should be refreshed for +2.8 s standard / +4.2 s relaxed per broadcast.

## Windows check

Full check on commit 128eda6, Unity 6000.7.1f1, 27 December 2026. Everything passed: EditMode 65, PlayMode 19, Build, Hands, Review and Soak at 720 and 1080, Package and the extracted review.

| Run | 720 | 1080 |
|---|---|---|
| Hands, slowest frame | 11.4 ms | 9.9 ms |
| Soak, slowest frame | 14.1 ms | 16.3 ms |
| Soak, frames over 16.7 ms | 0 of 20,963 | 0 of 20,994 |
| Review peak memory, working set / private | 378 / 707 MiB | 589 / 1,041 MiB |

Package executable SHA-256: 01575A907FE777A17AB07BB4403CD90720405B7CB839AD0B1FBD5854E83D88B5. These are automatic runs. No person has judged the new timing yet.
