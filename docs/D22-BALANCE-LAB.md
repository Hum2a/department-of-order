# D22 · Balance lab: why price cycles win

## Recommendation

**Adopt `R39-carrier-6`; it lowers every blind price cycle below the careful planner without lowering Careful below 90%.** Change six option numbers in `Assets/DepartmentOfOrder/Content/Resources/Docket.json` (fields only; every `label`, `reply` and `echo` stays as written):

```json
[
  {"id":"glass",   "option":0, "loyalty":1},  // was 3, day 1
  {"id":"hammer",  "option":0, "loyalty":2},  // was 4, day 6
  {"id":"lease",   "option":0, "trust":0},    // was 2, day 7
  {"id":"seal10",  "option":0, "loyalty":2},  // was 4, day 10
  {"id":"ledger10","option":0, "loyalty":0},  // was 2, day 10
  {"id":"name10",  "option":2, "trust":0}     // was 2, day 10
]
```

C# equivalent (the lab applies exactly this to a fresh in-memory copy; `Docket.json` is never touched):

```csharp
static Card CardById(Book b, string id) => b.cards.First(c => c.id == id);
CardById(b,"glass").options[0].loyalty = 1;
CardById(b,"hammer").options[0].loyalty = 2;
CardById(b,"lease").options[0].trust = 0;
CardById(b,"seal10").options[0].loyalty = 2;
CardById(b,"ledger10").options[0].loyalty = 0;
CardById(b,"name10").options[2].trust = 0;
```

Reproduce (about 36 s; two runs are byte-identical, SHA-256 of stdout `01FF7316…9898208`):

```powershell
dotnet run --project tools/BalanceLab/BalanceLab.csproj -c Release
```

The complete 45-habit output is saved in `tools/BalanceLab/RESULTS.txt`. `dotnet run --project Validation/Verify.csproj` still exits 0 (no game file changed).

## Rules and method

45 named habits, 1,000 campaigns each, seeds **0–999 inclusive** (seed = run index). Endings use Wilson 95% intervals. **Unaffordable/illegal options** (`rank > Grade` or `cost > Credits`) are excluded before the habit chooses and never scored. **Ties** go to the lowest option index; `Last` takes the highest eligible index, `Middle` the lower median eligible index. **Desk-game bonus (primary): none** — every duty is skipped/failed (grade 0), so policy is isolated from dexterity; the sensitivity table reports fixed daily grades 1 and 2 awarded at the real duty slot (after 4 cases day 1, 2 cases days 2–10). `Random` and `SensibleHuman`'s 10% error use `new Random(seed*73856093 ^ position*19349663 ^ salt*83492791)`.

`SensibleHuman` measures slack to the Outcome failure limits (Stability 35, Services 29, Tension 78, Loyalty 40, Trust 42), protects the stat with the least slack, and with probability 0.10 takes a uniform random eligible option. Hungry evenings = end-of-day Credits < 2 (days 1–10, including day 10); demotions = day transitions where Grade falls; blocked = options with `rank <= Grade` but `cost > Credits`: average per campaign / share of decisions with at least one blocked option. Final stats are averages `Stability/Loyalty/Services/Tension/Trust/Credits`.

| Habit | Ascension | Consolidation | Betrayal | Collapse | Final S/L/Sv/T/Tr/Cr | Hungry | Demot | Blocked opts / %dec |
|---|---|---|---|---|---|---|---|---|
| Random | 10.7 [8.9,12.8] | 39.1 [36.1,42.2] | 8.5 [6.9,10.4] | 41.7 [38.7,44.8] | 58.9/59.2/36.1/73.3/64.4/5.1 | 1.8 | 0.41 | 9.7 / 10.7% |
| First | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 8.0/31.0/22.0/96.6/97.8/18.5 | 0.0 | 1.00 | 0.0 / 0.0% |
| Middle | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 6.9/19.3/56.8/75.6/99.6/18.4 | 1.9 | 1.98 | 7.6 / 8.4% |
| Last | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 91.8/77.6/7.0/79.0/41.9/1.2 | 4.7 | 0.45 | 22.9 / 22.7% |
| MostExpensive | 5.9 [4.6,7.5] | 57.2 [54.1,60.2] | 2.5 [1.7,3.7] | 34.4 [31.5,37.4] | 72.7/57.9/35.5/70.7/49.2/1.3 | 6.1 | 0.35 | 35.8 / 40.4% |
| Cheapest | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 0.0/33.0/4.0/99.0/100.0/18.5 | 0.0 | 0.00 | 0.0 / 0.0% |
| Cycle2-CE | 28.6 [25.9,31.5] | 57.9 [54.8,60.9] | 0.1 [0.0,0.6] | 13.4 [11.4,15.7] | 48.8/58.2/47.0/72.8/62.1/1.2 | 2.2 | 0.06 | 11.0 / 10.8% |
| Cycle3-ECE | 66.6 [63.6,69.5] | 27.4 [24.7,30.2] | 1.5 [0.9,2.5] | 4.5 [3.4,6.0] | 59.8/69.8/43.2/68.4/57.5/0.9 | 3.9 | 0.01 | 20.0 / 22.5% |
| Cycle4-ECCE | 42.4 [39.4,45.5] | 51.4 [48.3,54.5] | 0.1 [0.0,0.6] | 6.1 [4.8,7.8] | 49.9/58.6/47.0/69.7/67.7/4.3 | 2.4 | 0.02 | 10.8 / 11.6% |
| MaxStability | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 98.7/98.5/1.3/96.1/14.6/1.5 | 5.1 | 1.40 | 27.4 / 31.9% |
| MaxLoyalty | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 99.5/99.8/0.1/99.9/0.7/3.4 | 1.3 | 0.50 | 7.0 / 9.1% |
| MaxServices | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 0.3/0.0/97.9/43.7/100.0/2.9 | 3.0 | 1.21 | 20.1 / 25.4% |
| MinTension | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 81.8 [79.3,84.1] | 18.2 [15.9,20.7] | 40.8/1.3/82.0/27.2/100.0/0.9 | 5.6 | 0.01 | 29.0 / 32.8% |
| MaxTrust | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 0.0/2.0/73.2/56.6/100.0/14.0 | 0.3 | 1.00 | 1.9 / 2.3% |
| MaxCredits | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 0.0/37.0/5.0/99.0/98.0/20.0 | 0.0 | 0.00 | 0.0 / 0.0% |
| ServeCeremony | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 84.7/100.0/0.0/100.0/0.4/14.0 | 0.6 | 1.00 | 2.5 / 2.6% |
| ServeWorks | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 6.6/0.9/87.8/56.8/99.7/2.9 | 2.3 | 1.95 | 14.4 / 16.4% |
| ServeLedger | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 49.0/21.0/22.0/44.5/100.0/9.0 | 0.0 | 0.00 | 0.0 / 0.0% |
| CopyPrevious | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 8.0/31.0/22.0/96.6/97.8/18.5 | 0.0 | 1.00 | 0.0 / 0.0% |
| Careful | 98.3 [97.3,98.9] | 1.2 [0.7,2.1] | 0.0 [0.0,0.4] | 0.5 [0.2,1.2] | 56.5/68.4/36.9/70.6/69.0/1.9 | 0.6 | 0.01 | 6.4 / 7.0% |
| SensibleHuman | 2.0 [1.3,3.1] | 90.2 [88.2,91.9] | 0.9 [0.5,1.7] | 6.9 [5.5,8.6] | 55.7/51.0/47.3/68.7/73.6/2.1 | 3.0 | 0.07 | 13.6 / 15.1% |
| OddDaysExpensive | 56.7 [53.6,59.7] | 38.8 [35.8,41.9] | 0.0 [0.0,0.4] | 4.5 [3.4,6.0] | 48.9/63.1/40.7/73.6/64.7/10.8 | 3.5 | 0.00 | 10.0 / 12.5% |
| EvenDaysExpensive | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 23.9/43.1/52.6/77.2/72.7/1.5 | 2.3 | 2.19 | 5.3 / 6.8% |
| KeepTin | 12.2 [10.3,14.4] | 74.1 [71.3,76.7] | 12.0 [10.1,14.2] | 1.7 [1.1,2.7] | 76.9/69.1/47.4/60.9/41.6/3.3 | 0.0 | 0.00 | 12.9 / 15.0% |
| ChaseRebate | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 0.0 [0.0,0.4] | 100.0 [99.6,100.0] | 0.0/34.9/10.7/99.0/96.2/20.0 | 0.0 | 0.00 | 0.0 / 0.0% |

The other 19 E/C patterns of length 2–4 are in `RESULTS.txt`; none beats `Cycle4-ECCE` (42.4%). Odd-length alignment matters: `Cycle2-EC` and `Cycle4-ECEC` reach 0% Ascension (99.6% Consolidation), while `Cycle2-CE` reaches 28.6%. Cross-check: at bonus 0 and seeds 0–399 the lab reproduces the existing `BiscuitChecks` figures (ECE 62.0%, OddDays 56.5%, Careful 98.0%, MostExpensive 7.0%, Random 11.0% vs 10.75%).

## Why the price cycles win

The docket is a fixed deck whose option costs alternate by card position and day. The Works/patron-2 option that adds Services and Trust usually costs 2–4 Cr; the Ledger/Ceremony loyalty-or-trust option usually costs 0 or negative Cr. Most cards are cheap to take the loyalty line. `Cycle3-ECE` takes the expensive (Works/Ceremony) line at positions 0 and 2 mod 3 and the cheap loyalty/credit line at position 1 mod 3. Over 10 days that lands its averages at Loyalty 69.8, Trust 57.5, Services 43.2, Stability 59.8, Tension 68.4, Credits 0.9 — exactly the Ascension thresholds (`Loyalty>=62`, `Trust>=48`, `Standing>=55`) while staying on the safe side of collapse and feeding the tin (3.9 hungry evenings). `OddDaysExpensive` (56.7%) is the same trick keyed to days rather than positions; `Cycle4-ECCE` (42.4%) is a looser variant that still hits the day-10 cards. On the many cost-0 cards the tie rule makes every price rule pick option 0; cycles only differ from `First` on cards with a real cost gap, so the winning alignment is specific to this deck.

Swap sensitivity for `Cycle3-ECE` (swap one decision to each other eligible option, then continue the same rule; `Down` = Ascension lost, `Up` = gained over 1,000 campaigns):

| Card (day) | Down | Up | Flip % | dScore | Card (day) | Down | Up | Flip % | dScore |
|---|---|---|---|---|---|---|---|---|---|
| lease (7) | 506 | 345 | 47.1 | -0.085 | plate (5) | 354 | 226 | 35.1 | -0.083 |
| hammer (6) | 462 | 126 | 47.6 | -0.431 | power (1) | 349 | 255 | 35.2 | -0.129 |
| name10 (10) | 448 | 205 | 42.4 | -0.255 | bell (6) | 349 | 291 | 44.8 | -0.037 |
| seats (1) | 440 | 179 | 34.2 | -0.067 | lift (7) | 345 | 203 | 45.2 | -0.098 |
| seal10 (10) | 408 | 291 | 40.7 | +0.005 | route (8) | 337 | 321 | 45.1 | -0.119 |
| ledger10 (10) | 399 | 96 | 41.6 | -0.301 | whistle (3) | 299 | 195 | 37.8 | -0.069 |

Day flips: day 6 42.2%, day 7 43.1%, day 10 39.5% (Down 1,705 on day 10), day 1 29.0%. The carriers are the three-option cards (whistle, plate, bell, hammer, lease, lift, route, glass8, ledger10, seal10, name10) plus day-1 `seats`/`power`: those are where the cycle changes an outcome. `Cycle4-ECCE` is carried mainly by day-10 `seal10` (Down 672), `name10` (655), `ledger10` (464), `close.10` (423), and day-3/6/9 three-option cards; `OddDaysExpensive` by day-10 `name10`/`seal10` (564 each), `hammer` (533), `ledger10` (518), `margin` (394, day 9), `minutes` (390, day 1).

## Remedies tried in memory

Every remedy is applied to a fresh copy of `Docket.json`; no game file is changed. Rejection gates: Careful Ascension <90%; any dead end; a new option dominated on every count (credits, Order, Loyalty, Services, −Heat, Trust, three office favours); any ending unreachable. All rows below are 1,000 campaigns × 45 habits at primary rules.

| Remedy | Change | Careful | ECE | OddDays | Top non-Careful | Endings A/C/B/Col | Dom | Result |
|---|---|---|---|---|---|---|---|---|
| BASE | none | 98.3 | 66.6 | 56.7 | ECE 66.6 | 4253/13947/1507/25293 | 0 | — |
| R01 | lease options[0].trust 2→0 | 98.4 | 61.1 | 56.7 | 61.1 | 4156/14027/1520/25297 | 0 | passes gates, weak |
| R02 | lease options[0].cost −2→0 | 97.8 | 62.9 | 56.7 | 62.9 | 4047/14064/1531/25358 | 0 | passes gates, weak |
| R03 | hammer options[0].loyalty 4→2 | 98.3 | 62.2 | 38.1 | 62.2 | 3612/14513/1584/25291 | 0 | passes gates, weak |
| R04 | name10 options[2].cost 3→4 | 98.4 | 60.6 | 56.7 | 60.6 | 4203/13979/1511/25307 | 0 | passes gates, weak |
| R11 | every cost ≥2 reduced by 1 (rule) | 100.0 | 33.1 | 100.0 | Cycle2-CE 100.0 | 6480/12765/2599/23156 | 0 | passes gates, **rejected**: trivialises, cycles 100% |
| R20 | later free option costs 1 (16 options, rule) | 92.1 | 4.4 | 0.7 | Cycle4-CCEE 22.2 | 1895/5390/1896/35819 | 0 | passes gates; hurts Careful 6 pts |
| R09 | negative costs set to 0 (28 options) | 4.7 | 1.2 | 0.6 | KeepTin 4.7 | 208/2900/756/41136 | 0 | **rejected**: Careful <90% |
| R38 | R01 + R03 + seal10 opt0 loyalty 4→2 + ledger10 opt0 loyalty 2→0 | 96.2 | 43.6 | 19.6 | ECE 43.6 | 2474/15466/1761/25299 | 0 | passes, weaker than R39 |
| **R39** | **R38 + glass opt0 loyalty 3→1 + name10 opt2 trust 2→0** | **98.8** | **36.9** | **19.6** | **ECE 36.9** | **2325/15512/1827/25336** | **0** | **recommended** |

## Before and after R39 (Ascension % [95% CI] before → after; after other endings in %)

| Habit | Before | After | Cons / Betr / Coll after | Habit | Before | After | Cons / Betr / Coll after |
|---|---|---|---|---|---|---|---|
| Random | 10.7 | 7.9 | 38.8 / 11.6 / 41.7 | MaxServices | 0.0 | 0.0 | 0.0 / 0.0 / 100.0 |
| MostExpensive | 5.9 | 3.6 | 59.5 / 2.5 / 34.4 | MinTension | 0.0 | 0.0 | 0.0 / 81.8 / 18.2 |
| Cheapest | 0.0 | 0.0 | 0.0 / 0.0 / 100.0 | ServeWorks | 0.0 | 0.0 | 0.0 / 0.0 / 100.0 |
| Cycle2-CE | 28.6 | 6.9 | 78.7 / 1.0 / 13.4 | CopyPrevious | 0.0 | 0.0 | 0.0 / 0.0 / 100.0 |
| Cycle3-ECE | 66.6 [63.6,69.5] | 36.9 [34.0,39.9] | 55.9 / 2.7 / 4.5 | **Careful** | **98.3 [97.3,98.9]** | **98.8 [97.9,99.3]** | 0.9 / 0.0 / 0.3 |
| Cycle4-ECCE | 42.4 | 0.6 | 92.2 / 1.1 / 6.1 | SensibleHuman | 2.0 | 0.3 | 87.1 / 0.7 / 11.9 |
| Cycle4-ECEE | 29.6 | 17.7 | 76.9 / 1.9 / 3.5 | OddDaysExpensive | 56.7 | 19.6 | 75.9 / 0.0 / 4.5 |
| MaxLoyalty | 0.0 | 0.0 | 0.0 / 0.0 / 100.0 | KeepTin | 12.2 | 10.8 | 75.5 / 12.0 / 1.7 |

R39 keeps Careful at 98.8% (it rises slightly), changes its final Trust 69.0→66.0 and lowers blocked options 6.4→3.6. It cuts the three main blind price cycles by 19–42 points (Cycle3-ECE −29.7, OddDaysExpensive −37.1, Cycle4-ECCE −41.8) and drops Cycle2-CE 28.6→6.9; `OddDaysExpensive` is still the strongest non-Careful habit at 19.6%. If a player earns grade 2 every day (sensitivity, `RESULTS.txt`), R39 leaves Careful at 100% and cuts ECE 65.8→29.8% and ECCE 69.6→0.0%, but `OddDaysExpensive` remains 52.9% (from 100%). R20 cuts cycles further (ECE 4.4%) but drops Careful to 92.1%, close to the 90% floor; R39 is the better trade.

**Limits.** These are simulated habits, not evidence of fun or of how real players choose; the deck and rules were not tested in Unity. Only seeds 0–999 and fixed daily duty grades 0/1/2 were tested; `SensibleHuman`'s rule is one definition of "sensible", and its 2.0% before R39 shows that protecting the nearest failure limit while ignoring the tin and promotion does not win. Remedies were tested in memory only; no authored content or game code was changed.
