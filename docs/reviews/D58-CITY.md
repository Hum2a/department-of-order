# D58 Part 2 - The city answers back (round 6 rework)

**Ticket:** D58 / PRJ-2621 (script and logic half only; Antigravity owns Part 1, the case pictures)
**Branch:** `opencode/D58-city`, started from `origin/claude/D60-typeface`; same draft PR https://github.com/Hum2a/department-of-order/pull/58 (base `main`).
**Scope:** inventory, the reworked fifteen city consequences, pure C# `Core/Aftermath.cs`, data in `Content/Resources/Aftermath.json`, and `Validation/AftermathChecks.cs`. No Unity run. No changes to `Gameplay/`, `UI/`, `World/`, `Editor/`, `Audio/`, scenes, existing content files, `Pictures.json`, card wording, numbers or rules. No claim is made that anything is funny; that is a human judgement.

---

## 1. What exists today

Read from `Docket.json`, `World/Quarter.cs`, `Editor/Works.cs`, `Editor/Street.cs`, `Editor/Wards.cs`, `Editor/WorldBuilder.cs` and `Core/Shift.cs`.

### 1a. Choices that directly change something visible: the bulletin headline

Each day has one lead case named by `calendar[d].topic`. Once that case is filed, `Book.Headline(s, day)` picks `headlines[chosen option]`; `Quarter.Apply` prints it on the bulletin board (`q.headline`). The same text is read by the evening broadcast and recap. The other cases and check-ins do not directly change a piece of the world. All thirty lead options are listed here; `first day seen` is that same day's street visit after filing (the street ward is the day's calendar ward).

| Day | Card | Option | Headline on the bulletin | Ward | First day seen |
| --- | --- | --- | --- | --- | --- |
| 1 | `loaf` | 0: Award the sculpture contract | LOAF JOINS / MUSEUM | Archive | Day 1 |
| 1 | `loaf` | 1: Buy a licence for edible portraits | FOUNDER / SERVED HOT | Archive | Day 1 |
| 1 | `loaf` | 2: Return it to Finance as collateral | BREAD BACKS / CITY DEBT | Archive | Day 1 |
| 2 | `rent` | 0: Sell Ledger the view | THE VIEW / PAYS RENT | Lantern | Day 2 |
| 2 | `rent` | 1: Build a communal drying loft | ROOF OPENS / SHIRTS FLY | Lantern | Day 2 |
| 2 | `rent` | 2: Declare the floor a state residence | PALACE ADDS / A FLOOR | Lantern | Day 2 |
| 3 | `dial` | 0: Approve the finger | CLOCKS BLAME / PIGEON | Iron Ring | Day 3 |
| 3 | `dial` | 1: Install a departure pointer | TRAMS GIVEN / THE TIME | Iron Ring | Day 3 |
| 3 | `dial` | 2: Seal a private interval | ONE MINUTE / GOES PRIVATE | Iron Ring | Day 3 |
| 4 | `salt` | 0: Dissolve the west wing | WEST WING / NOW SOUP | Lantern | Day 4 |
| 4 | `salt` | 1: Charge admission to the pantry | SPOONS DRAW / RECORD GATE | Lantern | Day 4 |
| 4 | `salt` | 2: Purchase an edible replica | SECOND TOWER / TASTES RIGHT | Lantern | Day 4 |
| 5 | `plate` | 0: Buy a permanent signature | INK GETS / TENURE | Archive | Day 5 |
| 5 | `plate` | 1: Send the letters to Works | DEPOT GETS / ITS E BACK | Archive | Day 5 |
| 5 | `plate` | 2: Insist on a removable surname | SURNAME / ON HINGES | Archive | Day 5 |
| 6 | `bell` | 0: Let the foreman ring it | EARLY BELL / EMPTIES RING | Iron Ring | Day 6 |
| 6 | `bell` | 1: Time the royal egg | EGG BOILS / FOR SABLE | Iron Ring | Day 6 |
| 6 | `bell` | 2: Keep the clapper at my desk | CLAPPER / PROMOTED | Iron Ring | Day 6 |
| 7 | `lease` | 0: Auction the naming rights | TREE NAMED / FOR LEDGER | Lantern | Day 7 |
| 7 | `lease` | 1: Join the kitchens by a gallery | ONION BRIDGE / OPENS | Lantern | Day 7 |
| 7 | `lease` | 2: Create a hereditary office | NEW POST / FOR COUSIN | Lantern | Day 7 |
| 8 | `route` | 0: Print a pocket edition | RAILWAY FITS / IN POCKET | Iron Ring | Day 8 |
| 8 | `route` | 1: Insert a market stop | SOUP TAKES / THE EXPRESS | Iron Ring | Day 8 |
| 8 | `route` | 2: Obtain a fixed price for eternity | ETERNITY / CAPPED | Iron Ring | Day 8 |
| 9 | `folio` | 0: Pay by the odd page | EVEN PAGES / GO UNPAID | Archive | Day 9 |
| 9 | `folio` | 1: Fund a two-sided edition | PRESS PRINTS / BOTH SIDES | Archive | Day 9 |
| 9 | `folio` | 2: Bind an appendix under my seal | APPENDIX / GETS A BOOK | Archive | Day 9 |
| 10 | `name10` | 0: In the name of the Director | THREE STAND / FOR SABLE | Archive | Day 10 |
| 10 | `name10` | 1: By authority of the three wards | WARDS SIGN / AS ONE | Archive | Day 10 |
| 10 | `name10` | 2: Under my own hand | ONE HAND / SIGNS ALL | Archive | Day 10 |

### 1b. Existing state-driven visible changes (not one choice alone)

| Visible change | Where | Trigger in `Shift` / `Quarter` | First day seen |
| --- | --- | --- | --- |
| Jubilee square: amber sky, red pennants, truss, pageant | All three street variants; pennants only in that variant | Signed and not Blackout, `Loyalty > Services` (day 10 Ascension forces Jubilee) | Same day's square after appraisal; pageant only once `Signed` |
| Blackout square: dark sky, closed shutters, emergency plate, red closed sign, dim windows | All three street variants | Signed and (`Services < 36` or `Stability < 36` or `Tension >= 65`); day 10 Collapse or Betrayal | Same day's square after appraisal; windows also dim from state before signing |
| Night Line square: blue-grey sky, lit departure carriage | All three street variants | Signed and none of the above; day 10 Consolidation continues this test | Same day's square after appraisal; carriage only once `Signed` |
| Rank tier 1: blue Commissioner standards and signs in Records | `RecordsOffice` | Morning advance when new `Day >= 3`, Grade >= 1 and previous `Loyalty + Trust + Stability >= 112` | Earliest morning of Day 3 |
| Rank tier 2: red Director standards, Secretary sign and red runner | `RecordsOffice` | Morning advance when new `Day >= 7`, Grade >= 1, previous `Standing >= 48` and `Loyalty + Trust >= 91` | Earliest morning of Day 7 |
| Demotion loses a rank tier | `RecordsOffice` | Morning advance when previous `Stability < 32` or `Tension > 77` | Morning after the bad day |
| Ending afterword: proclamation and figures, vacancy drape, or scattered unpaid orders | Archive square only | Signed on day 10, `Outcome` Ascension / Consolidation / Betrayal / Collapse | Day 10 square and ending |
| Lobby callboard line, desk readout and folder stack | Lobby and your desk | Quota progress, credits, signed, tension >= 65, services < 36 | Immediate UI/readout, not a street object |

Fixed by the calendar, not by any choice: the ten public-improvement objects (`Editor/Works.cs` for days 1-10, each in that day's ward and staying on later visits), the ten decrees, the day's visitor and the day's ward. Choice-driven city additions therefore cannot lean on those; they have to be new large pictures tied to saved choices.

---

## 2. Round 6 rework: the final fifteen

### Test applied to every line

1. **Ten-metre test:** at ten metres, without reading, the silhouette is already different: at least 2.3 m tall or a crowd/queue/structure that changes the pavement.
2. **Somebody's day is worse:** every line names who suffers and how.
3. **Grown, not annotated:** no free-standing small card on a post remains. The smallest new silhouette is a 2.3 m pink paper hoarding; most are 2.4-3.5 m structures, with extra citizens where people act.
4. **Visible stages only:** stage thresholds are chosen against the ward visits in `Docket.json`. Non-visible intermediate stages were removed: `desk` is now two stages (day 4, day 7), and `seal` is a single-stage card-wide pavilion (day 6), not a middle stage on a day in another ward.
5. **Day 10 is same evening:** `sealed` is selected on day 10 and is returned by `Aftermath.View(..., day 10)`, not day 11. The view range is days 1-10 only.
6. **Title prints the saved rank:** `title` has the template label `{rank}`; `AftermathBook.Format` replaces it with `CLERK`, `COMMISSIONER` or `DIRECTOR` from the saved `Shift`. The rank plate is checked for the longest, `COMMISSIONER` (12 characters, `limits.rankLabel = 12`).
7. **Count raised:** five replacements cover both answers of their cards with large variants (so either answer produces a big visible answer); the typical campaign now shows **9.7 of 15** by day 10 (512 campaigns, range 5-14), and no campaign shows fewer than four.

### Kept and enlarged (8)

| Id | Choice | Ward / first seen | Height | Who suffers |
| --- | --- | --- | --- | --- |
| `bath` | `glass` 0 Reclassify the room as a bath | Lantern, Day 2 | 2.6 m | Soup customers lose their queue place; soup goes cold behind the screen |
| `ruler` | `stair` 1 Buy the surveyor a longer ruler | Iron Ring, Day 3 | 3.2 m | Foundry workers loading shutter-2 must detour and start late |
| `desk` | `sleep` 1 Install my travelling desk | Lantern, Day 4 | 2.4 m | People queue at a lamp-post office with no room; pavement is now an office |
| `portrait` | `call.4` 1 Reserve it for a portrait | Archive, Day 5 | 2.8 m | A regular bench-sitter stands; the seat is roped off under an empty frame |
| `autograph` | `bill` 0 Auction the autograph space | Archive, Day 5 | 2.5 m | Citizens queue in the rain for blank paper; right pavement is blocked |
| `shares` | `span` 0 Issue shares in the gap | Lantern, Day 7 | 2.8 m | Tea drinkers find the tea stall shut and converted into a share exchange |
| `sunrise` | `glass8` 1 Order a painted sunrise | Archive, Day 9 | 3.2 m | The left Ministry steps are closed by scaffolding; people squeeze right |
| `title` | `press` 1 Set my title in capitals | Archive, Day 10 | 3.4 m | The right pier is hidden and one passer-by steps around its weighted base |

### Replaced or rebuilt (7)

`carbon` (`copy` both options), `seal` (`seals` both options), `edition` (`proof` both options), `hollow` (`casting` both options), `jar` (`jar` both options), `facsimile` (`call.9` option 1, enlarged to a full-size copy) and `sealed` (`seal10` option 1, now day-10 same evening). The held-back five from round 5 (`early`, `wind`, `spoon`, `lodgings`, `cane`) are not in the data; none passed the enlarged silhouette test better than these seven.

### The fifteen in detail

Each label is at most eight words. Coordinates are `(x, y, z)` metres in the generated street and `yaw` degrees; eye height is about 1.6 m. Crowd columns are extra existing citizen figures; every position is off the main aisle, prompts and signs. Ward totals are capped at 12 extra people.

#### 1. `bath` - kept and enlarged
- **Chosen:** `glass`, option 0, "Reclassify the room as a bath" (day 1). First visible **Day 2, Lantern**.
- **Exact spot:** the soup queue space left of Nima's firepot `(-4.70, 1.35, 0.75)`, yaw 0.
- **What the player sees:** a 2.6 m striped bath-house screen, copper boiler and two zinc tubs take the soup queue's place beside Nima's firepot, with three bathers queuing with towels.
- **Why it is funny:** a leaking room reclassified as a bath becomes a public bath-house at the soup counter's expense, and nobody gets soup.
- **What to build:** four dark frame posts, striped red/cream canvas panels, copper boiler cylinder with pipe, zinc tub cylinders, towel rail boxes, large board sign; reuse existing firepot and three existing citizen figures holding towel blocks.
- **Words:** `PUBLIC BATH` (2 words).
- **Clear and crowd:** the screen stands on the firepot's left kerb (x=-4.70), not across the centre aisle; the pot prompt at (-3.28, -0.48) and sign at (-3.28, 2.61, -1.27) stay open. Three bathers queue at x=-4.9, z=2.3, 2.8, 3.3 facing the pot, clear of the left bench at x=-7 and the lamp post at x=-5.2, z=4. **Crowd: 3 (Lantern total 3).**
- **Stages:** `[1, 3, 6]` showing days: Day 2 (showing 1) screen/boiler/two tubs + 3 bathers; Day 4 (showing 3) taller boiler, third tub and queue reaching the bench; Day 7 (showing 6) canvas roof, extra steam pipe, bathers past the lamp post, soup pot cold. **Behaviour: queue.** **Height: 2.6 m.**

#### 2. `carbon` - rebuilt, card-wide variants
- **Chosen:** `copy` day 1, either answer: option 0 "Put it in my promotion file" -> **PROMOTION COPY**; option 1 "Give Oren a share of the credit" -> **CARBON COPY / O. MALK**. First visible **Day 2, Lantern**.
- **Exact spot:** front of the Lantern public-improvement board `(3.35, 1.35, -8.52)`, yaw 0.
- **What the player sees:** option 0: a 2.3 m pink carbon-folder hoarding covers the improvement board, duplicate pages fanning across the kerb, with two readers detouring; option 1: two matching 2.2 m pink notice sheets hide the board side by side, fanning down the right kerb, with two readers detouring.
- **Why it is funny:** the promotion-file paper trail becomes a public wall of pink duplicates, so the original notice is the least visible copy.
- **What to build:** existing improvement-board posts carry a large pink paper panel/folder (two slightly offset planes, black/brass clip boxes, fan of pink sheet planes reaching the kerb); option 1 swaps one folder for two side-by-side sheets with an O. Malk strip. Two existing citizen readers with paper blocks.
- **Words:** option 0 `PROMOTION COPY` (2 words); option 1 `CARBON COPY / O. MALK` (4 tokens including slash).
- **Clear and crowd:** the panel covers the board face but leaves the board prompt in front; two readers stand at the right kerb edge x=4.7, z=-7.9 and x=5.3, z=-8.2, clear of the prompt at (3.35, -8.76), the lamp post at (5.2, -11) and the centre aisle. **Crowd: 2 (Lantern total 5).**
- **Stages:** one stage; variants selected by the saved option. **Behaviour: detour.**

#### 3. `ruler` - kept and enlarged
- **Chosen:** `stair`, option 1, "Buy the surveyor a longer ruler" (day 2). First visible **Day 3, Iron Ring**.
- **Exact spot:** left-hand shutter-2 bay `(-7.45, 1.60, -9.73)`, yaw 90.
- **What the player sees:** a 3.2 m cream survey ruler with huge black ticks leans across shutter-2, with a worker detouring along the kerb.
- **Why it is funny:** the longer ruler meant to fix the survey now measures the shutter it has blocked, one metre twenty at a time.
- **What to build:** a 3.2 m cream slab/box with black tick blocks and brass hinge cubes; at stage 2 add a second crossing ruler as a barricade; reuse three foundry workers as figures.
- **Words:** `LONGER RULER` (2 words).
- **Clear and crowd:** inside the left foundry shutter bay at x=-7.45; the shutter sign is at y=3.48 above the 3.2 m ruler top; the centre aisle and visitor point are clear. Two workers stand at x=-6.2, z=-10.7 and x=-6.2, z=-8.8, outside the shutter approach and away from the maker's-mark prompt. **Crowd: 2 (Iron total 2).**
- **Stages:** `[1, 4]` showing days: Day 3 (showing 1) one 3.2 m ruler, one worker detouring; Day 6 (showing 4) second ruler crossing as barricade, two workers detouring, shutter blocked; also visible Day 8 (showing 6). **Behaviour: detour.** **Height: 3.2 m.**

#### 4. `desk` - kept and enlarged
- **Chosen:** `sleep`, option 1, "Install my travelling desk" (day 3). First visible **Day 4, Lantern**.
- **Exact spot:** left-hand lamp post at the Lantern market end `(-5.80, 1.25, -11.0)`, yaw 90.
- **What the player sees:** a 2.4 m wheeled office booth with desk, giant inkpot and canopy stands at the left lamp post, with three people queuing behind it.
- **Why it is funny:** if the desk can travel it can serve the public anywhere, so the public queues at a lamp post for an office with no room.
- **What to build:** wheeled wood/brass booth frame 2.4 m tall, canopy roof, fold-down desk shelf, large inkpot cylinder, paper stacks; at stage 2 add lit roof box, second filing shelf and red rope queue; three existing citizen figures with paper slips.
- **Words:** `TRAVELLING DESK 07` (3 words).
- **Clear and crowd:** the booth sits 1.2 m left of the lamp post in the gap between the left stalls, below the sign panel; the three queueing figures stand at x=-6.5, z=-11.0, -11.4, -11.8, clear of the stall counter (ends at z=-10.56), the lamp post, the sign and the centre aisle. **Crowd: 3 (Lantern total 8).**
- **Stages:** `[1, 4]` showing days: Day 4 (showing 1) 2.4 m booth/canopy/three waiting; Day 7 (showing 4) lit roof, second shelf, roped queue spilling past the post. **Behaviour: queue.** **Height: 2.4 m.**

#### 5. `portrait` - kept and enlarged
- **Chosen:** `call.4`, option 1, "Reserve it for a portrait" (day 4). First visible **Day 5, Archive**.
- **Exact spot:** seat of the right-hand Archive bench `(7.0, 1.45, 1.78)`, yaw 0.
- **What the player sees:** a 2.8 m gilded empty portrait frame stands on the roped-off right bench, while one regular sitter waits beside it, standing.
- **Why it is funny:** a reserved seat is cheaper than a portrait; the sitter loses the bench and the frame keeps waiting for somebody more important.
- **What to build:** four brass/gold bars around a blank cream canvas board, weighted foot on the bench seat, red rope on four brass posts, small reserved card, one existing citizen figure standing with a bag block.
- **Words:** `RESERVED FOR PORTRAIT` (3 words).
- **Clear and crowd:** the frame is on the bench seat at x=7.0, z=1.78 against the backrest; rope posts surround the bench only; the standing sitter is at x=8.4, z=1.2, outside the aisle and clear of the kerb lamp, prompt and shop front. **Crowd: 1 (Archive total 1).**
- **Stages:** one stage from Day 5; visible again on Day 9 and 10. **Behaviour: standing.** **Height: 2.8 m.**

#### 6. `autograph` - kept and enlarged
- **Chosen:** `bill`, option 0, "Auction the autograph space" (day 4). First visible **Day 5, Archive**.
- **Exact spot:** right of the Archive public-improvement board `(4.90, 1.30, -8.0)`, yaw 0.
- **What the player sees:** a 2.5 m gilded auction rostrum with a 2 m blank autograph card and giant quill stands beside the improvement board, with two citizens queuing.
- **Why it is funny:** the Ministry found a market in blank paper, so it sells the margin of its own notice by the inch while the queue pays in the rain.
- **What to build:** rostrum box steps, 2 m cream card plane in a gilded frame, giant quill cylinder and feather planes, measuring-tape strip blocks; stage 2 adds wide price banner and rails; stage 3 adds glass pane and `SOLD` banner; two existing queued figures with paper/coin blocks.
- **Words:** `AUTOGRAPH SPACE / PER INCH` (5 tokens including slash).
- **Clear and crowd:** rostrum right of the board at x=4.9, z=-8.0, leaving the board prompt at (3.35, -8.76) clear and the centre aisle open; two queued figures at x=5.6, z=-6.5 and z=-7.1, away from the lamp post at (5.2, -11), board sign and shop fronts. **Crowd: 2 (Archive total 3).**
- **Stages:** `[1, 5, 6]` showing days: Day 5 (showing 1) rostrum/card/quill/two queued; Day 9 (showing 5) rails/banner/queue reaches lamp; Day 10 (showing 6) `SOLD` banner, glass case, queue still waiting. **Behaviour: queue.** **Height: 2.5 m.**

#### 7. `seal` - rebuilt, card-wide variants (single visible stage)
- **Chosen:** `seals` day 5, either answer: option 0 "Put it on display" -> **SEAL OF OFFICE**; option 1 "Enter the seal as collateral" -> **SEAL IN CUSTODY**. First visible **Day 6, Iron Ring**.
- **Exact spot:** Foundry 7 bell plinth `(-3.28, 1.50, 0.0)`, yaw 0.
- **What the player sees:** option 0: a 3 m glass pavilion with a giant brass seal encloses Foundry 7's bell, with two workers queuing outside unable to reach it; option 1: a 3 m chained brass pavilion clamps the bell shut under a giant pawn tag, with two workers queuing at the padlock.
- **Why it is funny:** putting the seal on display was meant to protect it from use; now the shift bell is protected from being rung too.
- **What to build:** glass/pane wall boxes and brass corner columns 3 m tall around the old bell; option 0 adds giant brass seal disc/cylinder and label board; option 1 replaces the glass front with brass bars, chain boxes and a huge paper pawn tag; two existing workers with lunch/tool blocks.
- **Words:** option 0 `SEAL OF OFFICE` (3 words); option 1 `SEAL IN CUSTODY` (3 words).
- **Clear and crowd:** pavilion wraps the plinth behind and to the sides while the front maker's-mark plate/prompt stays exposed; the two workers stand at x=-5.0, z=-0.3 and x=-5.1, z=0.4, clear of the prompt at (-3.28, -0.78), the visitor point and the centre lane. **Crowd: 2 (Iron total 4).**
- **Stages:** one stage (removed the old invisible middle stage); visible Day 6 and 8 at the same stage. **Behaviour: queue.** **Loss: moved (bell).** **Height: 3.0 m.**

#### 8. `edition` - rebuilt, card-wide variants
- **Chosen:** `proof` day 5, either answer: option 0 "Rent Ledger the only copy" -> **THE ONLY COPY**; option 1 "Buy the morning edition" -> **MORNING EDITION**. First visible **Day 6, Iron Ring**.
- **Exact spot:** left-hand Iron Ring bench `(-7.0, 1.20, 1.78)`, yaw 0.
- **What the player sees:** option 0: a 2.4 m chained newspaper hoarding stands on the left bench with one giant front page behind brass bars, while two readers stand because the seat is gone; option 1: a 2.4 m mountain of tied morning editions buries the left bench, with two readers standing in the spill because the seat is gone.
- **Why it is funny:** buying the morning edition made the Ministry its best customer; now the bench is buried under its own good news.
- **What to build:** option 0 huge cream page plane in brass bars/chains with black masthead strip; option 1 stacked cream paper boxes and string bands 2.4 m tall covering the bench; two existing readers with paper bundles.
- **Words:** option 0 `THE ONLY COPY` (3 words); option 1 `MORNING EDITION` (2 words).
- **Clear and crowd:** the bench is at x=-7.0, z=1.78, outside the centre aisle; two readers at x=-5.6, z=1.1 and x=-5.7, z=2.7, clear of the bench, the visitor point at (-3.54, -4.68) and the kerb. **Crowd: 2 (Iron total 6).**
- **Stages:** one stage; visible Day 6 and 8. **Behaviour: standing.** **Loss: missing (bench).** **Height: 2.4 m.**

#### 9. `shares` - kept and enlarged
- **Chosen:** `span`, option 0, "Issue shares in the gap" (day 6). First visible **Day 7, Lantern**.
- **Exact spot:** right-hand lantern-tea stall front `(6.33, 1.40, 2.2)`, yaw 0.
- **What the player sees:** a 2.8 m brass share-ticker tower covers the shuttered tea stall, with three citizens queuing with certificates beneath a long paper tape.
- **Why it is funny:** a gap in the bridge became an asset; the tea stall is shut and the queue now buys certificates instead of tea.
- **What to build:** closed shutter panel over the stall counter, brass ticker mast and paper-tape strips 2.8 m tall, certificate boxes, large label board, three existing citizen figures with certificate paper blocks.
- **Words:** `SHARES IN THE GAP` (4 words).
- **Clear and crowd:** tower occupies the tea-stall front at x=6.33, z=2.2, off the centre aisle; the stall sign is replaced by the ticker label, no prompt is on it; three queued figures stand at x=6.8, z=-0.3, -0.9, -1.5 on the terminus side of the stall, clear of the counter, the day-8 Reserved car at (3.4, 4.1) and shop fronts. **Crowd: 3 (Lantern total 11).**
- **Stages:** one stage (Lantern is visited on Day 7 only after this choice). **Behaviour: queue.** **Loss: shut (tea stall).** **Height: 2.8 m.**

#### 10. `hollow` - rebuilt, card-wide variants
- **Chosen:** `casting` day 6, either answer: option 0 "Dedicate the hollow" -> **DEDICATED HOLLOW**; option 1 "Recast the bronze as fittings" -> **BRONZE FITTINGS**. First visible **Day 7, Lantern**.
- **Exact spot:** left-hand Lantern bench `(-7.15, 1.50, 1.8)`, yaw 0.
- **What the player sees:** option 0: a 3 m empty bronze arch stands on a plinth over the left bench, hollow as a doorway, with one citizen stepping into the kerb to pass; option 1: a 3 m heap of bronze pipes and fittings buries the left bench, spilling over the kerb, with one citizen stepping around it.
- **Why it is funny:** a dedication without a statue saves bronze and still honours the absence; the bench is gone and the bronze is proudly hollow, or proudly a heap of fittings.
- **What to build:** plinth box and four upright bronze/wood bars forming an empty arch for option 0; option 1 replaces the arch with stacked bronze pipe cylinders and elbow boxes; one existing citizen stepping around the kerb side.
- **Words:** option 0 `DEDICATED HOLLOW` (2 words); option 1 `BRONZE FITTINGS` (2 words).
- **Clear and crowd:** bench at x=-7.15, z=1.8, clear of the centre aisle; one passer-by at x=-5.6, z=1.4 stepping into the kerb, clear of the bench, bath queue, lamp post at (-5.2, 4) and day-4 soup counter at (3.3, -5.2). **Crowd: 1 (Lantern total 12).**
- **Stages:** one stage; visible Day 7. **Behaviour: detour.** **Loss: missing (bench).** **Height: 3.0 m.**

#### 11. `jar` - rebuilt, card-wide variants
- **Chosen:** `jar` day 7, either answer: option 0 "Award a medal for clarity" -> **MEDAL FOR CLARITY**; option 1 "Charge a deposit on the glass" -> **EMPTY VIEWS DEPOSIT**. First visible **Day 8, Iron Ring**.
- **Exact spot:** right-hand shutter-4 `(7.35, 1.35, -1.19)`, yaw 270.
- **What the player sees:** option 0: a 2.7 m glass obelisk holding a giant gold clarity medal fills right shutter-4 and seals it, with three people queuing to look; option 1: a 2.7 m fence of giant empty glass jars blocks right shutter-4 and closes it, with three citizens queuing with empties.
- **Why it is funny:** a deposit on bottled view makes clarity refundable; the loading shutter is now a bottle bank, and the empties are worth more than the view.
- **What to build:** glass/pane tower boxes 2.7 m in the shutter bay; option 0 adds giant gold medal disc, red ribbon strips and viewing rail; option 1 adds rows of big glass jar cylinders and zinc frame bars; three existing citizen figures with jar/coin blocks.
- **Words:** option 0 `MEDAL FOR CLARITY` (3 words); option 1 `EMPTY VIEWS DEPOSIT` (3 words).
- **Clear and crowd:** install fills shutter-4 at x=7.35, z=-1.19 below the shutter sign at y=3.48; three queued figures stand at x=6.5, z=0.1, 0.7, 1.3, clear of the shutter bay, the right bench at (7, 1.8), the carbon sheet at (6.2, -2.6) and the centre aisle. **Crowd: 3 (Iron total 9).**
- **Stages:** one stage; visible Day 8. **Behaviour: queue.** **Loss: shut (right shutter-4).** **Height: 2.7 m.**

#### 12. `sunrise` - kept and enlarged
- **Chosen:** `glass8`, option 1, "Order a painted sunrise" (day 8). First visible **Day 9, Archive**.
- **Exact spot:** left-hand Ministry pier and steps `(-6.11, 1.75, 5.9)`, yaw 0.
- **What the player sees:** a 3.2 m framed painted sunrise covers the left Ministry pier, with scaffold poles on the steps and two painters standing guard; on day 10 a second panel unfolds above it and the scaffold widens.
- **Why it is funny:** a painted sunrise guarantees dawn in the rain; the left steps are closed by its frame and scaffolding, so nobody can walk toward it.
- **What to build:** big 3.2 m framed flat-cut ochre/red/cream sunrise board over the pier, scaffold post/ladder boxes on the left steps, two existing figures as painters/guards; stage 2 adds second 3.2 m panel above, wider scaffold and moves the two figures.
- **Words:** `PAINTED SUNRISE` (2 words).
- **Clear and crowd:** board is on the left pier at x=-6.11, z=5.9, 6 m left of the central door prompt at (0, 8.22) and clear of the entry sign at (0, 3.8, 8.13); scaffolding stays on the left steps; two painters at x=-7.2, z=6.4 and x=-5.0, z=6.5, clear of the centre steps and promenade. **Crowd: 2 (Archive total 5).**
- **Stages:** `[1, 2]` showing days: Day 9 (showing 1) one 3.2 m framed sunrise, scaffold, two guards; Day 10 (showing 2) second panel above, wider scaffold, guards move the barrier out. **Behaviour: detour.** **Height: 3.2 m.**

#### 13. `title` - kept, enlarged, saved rank fixed
- **Chosen:** `press`, option 1, "Set my title in capitals" (day 9). First visible **Day 10, Archive**.
- **Exact spot:** right-hand Ministry pier `(6.11, 1.70, 5.9)`, yaw 0.
- **What the player sees:** a 3.4 m banner prints the saved rank in giant cut capitals across the right Ministry pier, its spotlight and weighted base narrowing the pavement.
- **Why it is funny:** the title is set in the largest capitals the pier can hold; the rank is yours, but the pavement is now narrower.
- **What to build:** 3.4 m red/black vertical banner board with cut capital letters from `Shift.Rank` (`CLERK`, `COMMISSIONER`, `DIRECTOR` - longest 12), brass spotlight, weighted box base at the foot, one existing passer-by stepping around it. The banner plate is sized and checked for 12 characters; no `CLERK` constant remains.
- **Words:** dynamic `{rank}` printed as `CLERK` (5), `COMMISSIONER` (12) or `DIRECTOR` (8); longest fits `limits.rankLabel = 12`.
- **Clear and crowd:** on the right pier face at x=6.11, z=5.9, 6 m right of the door prompt and clear of the entry sign; one passer-by at x=7.0, z=5.2, clear of the steps and shop front. **Crowd: 1 (Archive total 6).**
- **Stages:** one stage; first and only walk day is Day 10. **Behaviour: detour.** **Height: 3.4 m.**

#### 14. `facsimile` - rebuilt and enlarged
- **Chosen:** `call.9`, option 1, "Commission a facsimile" (day 9). First visible **Day 10, Archive**.
- **Exact spot:** left of the Incomplete Monument `(-5.10, 1.80, 0.2)`, yaw 0.
- **What the player sees:** a 3.5 m stone-and-brass copy of the Incomplete Monument stands on its own plinth left of the original, with two visitors stepping onto the kerb to pass.
- **Why it is funny:** if the original monument is incomplete, a complete copy can stand in for it; the square loses its left side and gains a second thing to look at.
- **What to build:** full-size reuse of the monument recipe on a new stone plinth (stone base box, coal block, tilted brass diamond, brass seal disc, label plaque), 3.5 m tall; two existing visitors with guide papers.
- **Words:** `FACSIMILE / ORIGINAL PENDING` (4 tokens including slash).
- **Clear and crowd:** plinth at x=-5.10, z=0.2 left of the original monument base; the original dedication prompt at (-3, -0.93) and day-5 queue rail (starts z=2.26) stay clear; two visitors at x=-6.0, z=0.8 and x=-4.4, z=1.0, outside the centre lane and off the memorial prompt. **Crowd: 2 (Archive total 8).**
- **Stages:** one stage; visible Day 10. **Behaviour: detour.** **Height: 3.5 m.**

#### 15. `sealed` - rebuilt, day-10 same evening
- **Chosen:** `seal10`, option 1, "Bolt it to the public desk" (day 10). First visible **Day 10 evening, Archive** (same day, not day 11).
- **Exact spot:** Archive public-improvement board `(3.35, 1.50, -8.6)`, yaw 0.
- **What the player sees:** a 3 m iron shutter with a giant brass seal bolt closes over the Archive improvement board, its frame fixed to the pavement.
- **Why it is funny:** bolting the seal to the public desk was meant to fix the notice in place; now nobody can read what was filed.
- **What to build:** iron shutter panel in a 3 m steel frame around the existing board, giant brass seal cylinder/bolt and washer, pavement anchor boxes, label plate.
- **Words:** `SEALED / NO APPEAL` (4 tokens including slash).
- **Clear and crowd:** the frame encloses the board at x=3.35, z=-8.6; the prompt sits in front, and no extra citizen is placed at the board. It is clear of the day-2/day-4 left-kerb works and the centre aisle. **Crowd: 0 (Archive total 8).**
- **Stages:** one stage; the rule's first day is Day 10 because `card.Day == DayCount`; `Aftermath.View` returns it on Day 10. **Behaviour: none.** **Loss: shut (public notice).** **Height: 3.0 m.**

### Requirement summary (checked by `AftermathChecks`)

| Requirement | Result | Examples |
| --- | --- | --- |
| Four that change what people do: queue, detour, standing | **14** rules with an effect: **6 queues, 6 detours, 2 standing** | bath queue, ruler detour, portrait standing, shares queue, edition standing |
| Three where something useful is missing, moved or shut | **6** losses: **2 missing, 1 moved, 3 shut** | edition missing bench, seal moved bell, shares shut tea stall, jar shut shutter, sealed shut notice |
| Three as tall as a person or taller (>= 1.8 m) | **15** (all of them; 2.3-3.5 m) | carbon 2.3 m, portrait 2.8 m, facsimile 3.5 m |
| Labels eight words or fewer | **all** labels/variants pass; max 5 tokens | `AUTOGRAPH SPACE / PER INCH` |
| Extra people twelve at most per ward | Lantern **12**, Iron **9**, Archive **8** | each idea's crowd is listed above |
| Only visible stages | every stage has an actual ward visit; `bath` [1,3,6], `ruler` [1,4], `desk` [1,4], `autograph` [1,5,6], `sunrise` [1,2] | removed `desk` stage on day 6 and `seal` middle stage on day 7 |
| Title prints saved rank, longest fits | template `{rank}` -> `CLERK` / `COMMISSIONER` / `DIRECTOR`; plate limit 12 characters | all three rendered in campaigns; `COMMISSIONER` length 12 fits |
| Day 10 choice visible same evening | `sealed` first day = 10, returned by `Aftermath.View(..., 10)` | view range stops at day 10 |
| Typical campaign >= 9, none < 4 | **9.7** average by day 10 over 512 campaigns, **range 5-14** | five card-wide variants always answer; eight kept choices are option-specific |

### Reacting pairs (5)

| Pair | Condition | Combined look returned in `reactionLook` |
| --- | --- | --- |
| `bath-carbon` | `bath` + `carbon` visible (both Lantern) | The bath's giant pink carbon copies become its tariff and queue tickets; bathers read NO REFUNDS under the steam. |
| `ruler-seal` | `ruler` + `seal` visible (both Iron) | The over-long survey ruler props the seal pavilion queue barrier, marked KEEP OFF: 1.2 M. |
| `desk-shares` | `desk` + `shares` visible (both Lantern) | The travelling desk becomes the share registrar; its queue merges with the tea-stall queue and the inkwell holds certificates. |
| `portrait-facsimile` | `portrait` + `facsimile` visible (both Archive) | The empty giant portrait frame now holds a huge painted likeness of the facsimile monument. |
| `autograph-sunrise` | `autograph` + `sunrise` visible (both Archive) | The painted sunrise is mounted in the giant autograph frame; the queue signs the bottom corner by the inch. |

### Coverage and stage visibility

| Source day | Rules | First visible | Ward visits after first (showing day numbers) | Visible stages |
| --- | --- | --- | --- | --- |
| 1 (Archive) | `bath`, `carbon` | Day 2 | Lantern: Day 2(1), 4(3), 7(6) | `bath` 1,2,3; `carbon` variant |
| 2 (Lantern) | `ruler` | Day 3 | Iron: Day 3(1), 6(4), 8(6) | `ruler` 1 on Day 3; 2 on Day 6/8 |
| 3 (Iron) | `desk` | Day 4 | Lantern: Day 4(1), 7(4) | `desk` 1,2 (no unseen middle stage) |
| 4 (Lantern) | `portrait`, `autograph` | Day 5 | Archive: Day 5(1), 9(5), 10(6) | `portrait` 1; `autograph` 1,2,3 |
| 5 (Archive) | `seal`, `edition` | Day 6 | Iron: Day 6(1), 8(3) | each variant single stage seen both days |
| 6 (Iron) | `shares`, `hollow` | Day 7 | Lantern: Day 7(1) | single stages |
| 7 (Lantern) | `jar` | Day 8 | Iron: Day 8(1) | single stage |
| 8 (Iron) | `sunrise` | Day 9 | Archive: Day 9(1), 10(2) | `sunrise` 1,2 |
| 9 (Archive) | `title`, `facsimile` | Day 10 | Archive: Day 10(1) | single stages |
| 10 (Archive) | `sealed` | Day 10 evening | Archive: Day 10(1) | single stage, same evening |

Rows cover all ten source days, all three wards (Archive 6 rules, Lantern 5, Iron 4), every morning 2-10 and the day-10 evening. `AftermathBook.Validate` rejects any rule whose first day is not in the ward visited that day, any non-rising stage, and any stage whose interval contains no visit to its ward. `AftermathChecks` also reports every stage and variant actually observed in campaigns.

---

## 3. Data, code and checks

- **`Assets/DepartmentOfOrder/Core/Aftermath.cs`** (`+ .meta`): pure C#. New rule fields: `effect` (`queue` / `detour` / `standing` / empty), `loss` (`missing` / `moved` / `shut` / empty), `suffers`, `height`, `crowd`; `variants` for card-wide rules (covers every option, each with its own label/look); `{rank}` template formatting in `AftermathBook.Format`; stage visibility checked against `Book.calendar`; `Aftermath.View` accepts only walkable days `1..DayCount` (1-10), returns a day-10 choice on day 10, and returns `AftermathPlace` with `ward`, `height`, `crowd`, `suffers`, `effect`, `loss`, `daysShowing`, coordinates, reaction.
- **`Assets/DepartmentOfOrder/Content/Resources/Aftermath.json`** (`+ .meta`): limits (`text` 180, `spot` 64, `label` 40 chars / 8 words, `stageLook` 160, `rankLabel` 12), the fifteen rules and five pairs. Labels and looks are ASCII and inside limits.
- **`Validation/AftermathChecks.cs`**, called once from `Validation/Program.cs`: validates every string against both IBM Plex Mono cmap tables; checks categories, crowd totals, rank plate and template, coverage, stage visibility, tampered copies, 512 complete campaigns, 48 legacy/earlier-rule campaigns and 480 shorter old-save views. Seventeen tampered copies must fail: unknown card/option, overlong label, too many words, overlong look, missing glyph in label/spot, duplicate spot, late first stage, non-rising stages, a stage nobody can see, missing day, missing ward, unknown pair end, variant missing an option, over 12 extra people in a ward, and a rank plate too long.

### What `AftermathChecks` proves and reports

- **Not without its choice, not late, not vanished:** for all 512 campaigns and every day 1-10, presence equals the saved choice/rule; day-10 rules appear on day 10; unchosen option-specific rules never appear; variant rules show the chosen option's label/look.
- **Stages:** every authored stage and both variants of every card-wide rule were actually observed in campaigns; `AftermathBook.Validate` rejects any stage interval with no ward visit.
- **Spots:** all visible placements have unique `(ward, spot)`; duplicate spot data is rejected.
- **Title:** every title placement equals the saved `Shift.Rank` uppercase; all three ranks occurred; longest is `COMMISSIONER` at 12 characters and fits `limits.rankLabel = 12`.
- **Count:** 512 complete campaigns show **9.7 of 15** on average by day 10 (range **5-14**); minimum is above the required four.
- **Old saves:** 48 legacy/earlier campaigns plus 480 prefix views reconstructed with `Office.Replay`; prefixes show only choices filed by that day; no public `Shift` field changes during `Aftermath.View`.
- **Tampered copies:** 17 rejected.

### Exact command and result

```
dotnet run --project Validation/Verify.csproj
```

Exit **0**. Aftermath lines from the final run are pasted in the PR description; they report `PASS aftermath copy: 15 consequences (14 change what people do: 6 queues, 6 detours, 2 standing; 6 losses: 2 missing, 1 moved, 3 shut; 15 are 1.8 m or taller); 5 card-wide variants, 5 reacting pairs, max 12 extra people per ward; 17 tampered copies rejected` and `PASS aftermath city: 512 complete campaigns plus 48 legacy/earlier campaigns (480 old-save views); typical campaign shows 9.7 of 15 by day 10 (range 5-14); all stages and variants seen, 5 reacting pairs seen; day-10 choices show the same evening; title ranks CLERK/COMMISSIONER/DIRECTOR fit (longest 12); no unearned, late, vanished or duplicate placement`.

### Limits

- No Unity run, compile, EditMode, PlayMode, screenshot or rendered overlap check. Coordinates and clearances are authored from Editor geometry and need a PlayMode/camera pass after approval.
- `Aftermath` is a read-only pure view. The streets now read it; see section 4.
- Old-save checks use `Office.Replay`, tape prefixes and existing legacy/earlier flags; no historical save file from disk was opened. No new saved fields exist.
- "Typical" and range are from 512 seeded campaigns, not a player population estimate. Humour and the final look are human judgements. No merge, release, version change or force-push.

---

## 4. How it is built

- **`World/CityPlan.cs`** turns one `AftermathPlace` into plain measurements: shapes, words, people and barriers. It touches no scene, so everything can be measured without running the game.
- **`World/Consequences.cs`** stands those plans in the street, under the `Quarter`. One child for each consequence, one combined mesh for each colour, box barriers, world-space signs at sorting order 0. It keeps a key of what is standing: the same street is not rebuilt, a different one is removed at once with its meshes. It has no `Update`.
- **Hook:** `Session.Remember()` in `Gameplay/City.cs` runs after each `quarter.Apply` in `Travel` and `Apply`. Indoors and on the title it asks for nothing. Everything comes from the saved choices, so a loaded game shows the same street and no save field was added.
- **Colours:** the palette has no pink and no clear glass. Carbon pink is the paper colour tinted by a property block; glass is the rain material tinted the same way. No new asset.
- **People** are the unnamed Porter, Conductor and Reader, in recoloured coats. Named residents never join a crowd. They stand still; the quiet setting also stops their breathing and nodding.
- **Words:** `SOLD` and `KEEP OFF: 1.2 M` were added to `Phrases.json`. All other signs come from `Aftermath.json` or existing phrases.

### Moved from the authored spots

The spots in section 2 met the real street geometry here for the first time.

| Consequence | Clash | Built at |
| --- | --- | --- |
| `bath` | On a walker's lane and inside the firepot canopy | (-6.58, -1.36), behind the lamp post, named on two sides; queue towards the tram |
| `carbon` | Behind the board's own face | In front of it; the notice can still be used |
| `ruler` | Inside the shutter | x -7.26, in front of it |
| `desk` | Under the lamp-post banner and against a stall | (-4.1, -11.05) |
| `autograph` | Across the night tram and a pole | (5.55, -8.9) |
| `seal` | The bell wheel is 3.47 m, taller than the case | Case 3.68 m, open below the waist so the plate shows |
| `edition` | The single page was hidden by the bell | `THE ONLY COPY` stands across the end of the bench, turned to the lane |
| `shares` | The tower met the stall canopy | Shutter under the canopy, ticker mast beside it |
| `hollow` | The Lantern bench is inside a stall | (-3.55, 3.4), on a bench of its own |
| `jar` | Too close to the loose carbon and the queue | (7.0, -1.25); queue at x 5.75 |
| `sunrise` | A second full panel would cover the Ministry's name | Second panel 1.36 m tall |
| `title` | The deckchair notice covers its lower half | Rank in the upper half, 3.5 m board |
| `facsimile` | On a walker's lane and touching the original | (-6.7, 0.1) |

### Checks to run in Unity

- EditMode `City`: every stage, answer and pair is drawn, the lane is clear, everything in one street fits together.
- PlayMode `Consequence`: each is built once, leaves no mesh or object behind, and every prompt, loose carbon and the whole lane stay reachable, alone and all together, morning and evening.
- Photographs: run the player with `-veyReview -veyCity`. It writes `Evidence-City-<height>`: each stage, answer, rank and pair near and from the lane, then each street at its fullest with frame times and memory, and ends with `DOO FINISH`.

None of these three has been run yet. Outside Unity, the same plans were measured against the saved street scenes and drawn with a rough stand-in renderer. The fullest street adds about 1.6 MiB of mesh by calculation. Lighting, real glass, real people and whether it is funny still need eyes.
