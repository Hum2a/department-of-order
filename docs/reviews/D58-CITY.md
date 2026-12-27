# D58 Part 2 - The city answers back

**Ticket:** D58 / PRJ-2621 (script and logic half only; Antigravity owns Part 1, the case pictures)
**Branch:** `opencode/D58-city`, started from `origin/claude/D60-typeface`
**Draft PR base:** `main`
**Scope:** inventory, twenty consequence designs with fifteen recommended, pure C# `Core/Aftermath.cs`, data in `Content/Resources/Aftermath.json`, and `Validation/AftermathChecks.cs`. No Unity run. No changes to `Gameplay/`, `UI/`, `World/`, `Editor/`, `Audio/`, scenes, existing content files, `Pictures.json`, card wording, numbers or rules. Nothing here claims a joke is funny; that judgement belongs to Humza.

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

These react to accumulated state from many choices, not to one option; "first seen" is the first visit after the threshold is met. They are the only other existing ways a choice can show outside the terminal.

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

Fixed by the calendar, not by any choice: the ten public-improvement objects (`Editor/Works.cs` for days 1-10, each in that day's ward and staying on later visits), the ten decrees on the public-improvement board, the day's visitor, and the day's ward. A choice changes them only indirectly if accumulated state crosses one of the thresholds above. This is the gap Part 2 fills.

---

## 2. Twenty consequences: fifteen recommended, five held back

All twenty use only fictional Veyr places, existing characters' choices, simple boxes/planes/cylinders and existing palette parts. "Day first appears" is the morning after the choice, in the ward visited that morning. Text labels are eight words or fewer. Coordinates are `(x, y, z)` metres in the generated street and `yaw` degrees for the prop; eye height is about 1.6 m.

### Recommended fifteen

#### R1 `bath` - recommended
- **Choice:** `glass`, option 0, "Reclassify the room as a bath"; card on day 1. First appears morning of **Day 2 (Lantern)**.
- **Exact spot:** left front post of Nima's firepot, Lantern Ward `(-4.47, 1.25, -0.10)`, yaw 0.
- **What the player sees:** a zinc tub with a brass tap and an enamel sign on the left post of Nima's firepot.
- **Why it is funny:** the Ministry's leak is reclassified as a public amenity, so the same counter now offers soup and a civic bath.
- **What to build:** one zinc/grey half-cylinder or box tub, short brass pipe and tap, enamel sign board, optional towel hook; existing firepot posts.
- **Words:** `CIVIC BATH` (2 words).
- **Clear of paths, signs, prompts and people:** clamped to the outside of the far-left firepot post, 1.2 m left of the pot prompt and above the counter edge; the centre aisle and the day-5 queue rail stay clear, and no walker loop uses the post.
- **Stages:** Day 2 (1 day after) one tub and sign; Day 4 (3 days) second tub, towel hook and coin slot; Day 7 (6 days) rope, queue mat and `BATH FULL` card.

#### R2 `carbon` - recommended
- **Choice:** `copy`, option 0, "Put it in my promotion file"; card on day 1. First appears morning of **Day 2 (Lantern)**.
- **Exact spot:** left post of the Lantern public-improvement board `(2.42, 1.25, -8.72)`, yaw 0.
- **What the player sees:** a small pink carbon copy of the improvement notice clipped below the board on its left post.
- **Why it is funny:** if the promotion file needs a paper trail, every street notice keeps a pink duplicate in case one of them is promoted.
- **What to build:** one thin pink paper panel, brass bulldog clip, small backing card; existing board post.
- **Words:** `CARBON COPY` (2 words).
- **Clear of paths, signs, prompts and people:** on the board's left post, 0.93 m left of the notice and its prompt, facing the approach; it does not cover the decree text; opposite the day-2 doorbell object so the lane between is clear.
- **Stages:** one stage from Day 2.

#### R3 `ruler` - recommended
- **Choice:** `stair`, option 1, "Buy the surveyor a longer ruler"; card on day 2. First appears morning of **Day 3 (Iron Ring)**.
- **Exact spot:** left-hand shutter-2 in Iron Ring `(-7.40, 1.12, -9.73)`, yaw 90.
- **What the player sees:** an over-long cream survey ruler leaning upright in the left shutter-2 bay, its marked length taller than the shutter.
- **Why it is funny:** a longer ruler makes the missing floor official; the ruler is longer than the doorway it is meant to measure.
- **What to build:** one 2.2 m cream thin box with black tick boxes along one edge and a brass hinge square; lean on the existing shutter sill.
- **Words:** `LONGER RULER` (2 words).
- **Clear of paths, signs, prompts and people:** inside the left foundry shutter bay at x=-7.4, outside the central aisle; 4 m from the day-3 Pace work at the left kerb and 4 m from the visitor point; stops below the shutter sign at y=3.48.
- **Stages:** one stage from Day 3. Reacts with `seal`.

#### R4 `desk` - recommended
- **Choice:** `sleep`, option 1, "Install my travelling desk"; card on day 3. First appears morning of **Day 4 (Lantern)**.
- **Exact spot:** left-hand lamp post at the Lantern market end `(-5.08, 1.18, -11.0)`, yaw 90.
- **What the player sees:** a small wooden travelling desk shelf with an inkwell and a `TRAVELLING DESK 07` tag hangs on the left lamp post.
- **Why it is funny:** if the desk can travel, the clerk never has to leave it; the office solves absence by padlocking the desk to a lamp post.
- **What to build:** wood shelf box 0.8 x 0.06 x 0.45, two brass hook brackets, one grey inkwell cylinder, small paper tag; existing lamp post.
- **Words:** `TRAVELLING DESK 07` (3 words).
- **Clear of paths, signs, prompts and people:** bolted to the centre-facing side of the lamp post at 1.18 m, below the station sign at 2.62 m and outside the tiled lane; no prompt, bench or carbon sheet shares the post.
- **Stages:** Day 4 shelf and inkwell; Day 6 (3 days) padlocked stool and second chained inkwell; Day 7 (4 days) permanent `OUT TO LUNCH` card and a one-person waiting mat. Reacts with `shares`.

#### R5 `portrait` - recommended
- **Choice:** `call.4`, option 1, "Reserve it for a portrait"; card on day 4. First appears morning of **Day 5 (Archive)**.
- **Exact spot:** seat of the right-hand Archive bench `(7.15, 0.78, 1.78)`, yaw 0.
- **What the player sees:** a small empty gold portrait frame stands upright on the right bench facing the aisle with a `RESERVED FOR PORTRAIT` card.
- **Why it is funny:** a reserved seat is cheaper than a portrait; the frame waits on the bench for somebody important to sit in it.
- **What to build:** four thin brass/wood frame bars and a dark backing board, small foot block, cream card with label; existing bench seat and backrest.
- **Words:** `RESERVED FOR PORTRAIT` (3 words).
- **Clear of paths, signs, prompts and people:** on the right end of the bench seat against the backrest, at x=7.15 outside the kerb and centre aisle; no prompt or visitor uses the bench; leaves the left bench free.
- **Stages:** one stage from Day 5. Reacts with `facsimile`.

#### R6 `autograph` - recommended
- **Choice:** `bill`, option 0, "Auction the autograph space"; card on day 4. First appears morning of **Day 5 (Archive)**.
- **Exact spot:** right post of the Archive public-improvement board `(4.28, 1.28, -8.72)`, yaw 0.
- **What the player sees:** a small brass frame on the board's right post holds a blank card priced per inch.
- **Why it is funny:** there is always money in a blank page; the Ministry sells the empty space beside its own notice by the inch.
- **What to build:** brass frame bars, one blank cream card, small price card, later measuring rail, ticket roll, glass pane and `SOLD` card; existing board post.
- **Words:** `AUTOGRAPH SPACE / PER INCH` (5 tokens including the slash).
- **Clear of paths, signs, prompts and people:** on the right post, 0.93 m right of the notice centre and prompt, facing the approach; does not cover the notice; opposite the day-4 left-kerb work; no person or walker stands at the post.
- **Stages:** Day 5 blank card in frame; Day 9 (4 days) measuring rail and ticket roll; Day 10 (6 days) `SOLD` placard and glass. Reacts with `sunrise`.

#### R7 `seal` - recommended
- **Choice:** `seals`, option 0, "Put it on display"; card on day 5. First appears morning of **Day 6 (Iron Ring)**.
- **Exact spot:** right shoulder of the Foundry 7 bell plinth `(-2.45, 1.35, -0.25)`, yaw 0.
- **What the player sees:** a glass case holding a brass seal on the right shoulder of Foundry 7's plinth, with a `SEAL OF OFFICE` plate.
- **Why it is funny:** displaying the seal protects it from use; visitors may look at the city's authority as long as they do not touch it.
- **What to build:** glass/pane thin boxes, brass base, seal block and square, small plate; later two short brass rope posts, red rope, coin slot, times card and a second tiny case; existing Foundry 7 plinth.
- **Words:** `SEAL OF OFFICE` (3 words); stage 3 adds `SEAL'S DAY OFF` (3 words).
- **Clear of paths, signs, prompts and people:** on the right shoulder of the bell plinth, 0.8 m right of the maker's-mark prompt and above the counter; it leaves the front approach and centre aisle untouched; no walker uses this corner.
- **Stages:** Day 6 case; Day 7 (2 days) rope, coin slot and viewing card; Day 8 (3 days) second case and `SEAL'S DAY OFF` card. Reacts with `ruler`.

#### R8 `edition` - recommended
- **Choice:** `proof`, option 1, "Buy the morning edition"; card on day 5. First appears morning of **Day 6 (Iron Ring)**.
- **Exact spot:** seat of the left-hand Iron Ring bench `(-7.0, 0.68, 1.78)`, yaw 0.
- **What the player sees:** a tied bundle of unsold morning editions sits on the left Iron bench, string still tight.
- **Why it is funny:** buying the morning edition makes the Ministry its own best customer; unsold copies gather on the bench like a civic success.
- **What to build:** stack of cream paper slabs with a black masthead strip, thin string box, later two more bundles and a `STILL WARM` card; existing bench.
- **Words:** `MORNING EDITION` (2 words); stage 2 adds `STILL WARM` (2 words).
- **Clear of paths, signs, prompts and people:** on the left bench seat against the backrest, x=-7.0 outside the centre aisle; the bench has no prompt or visitor; clear of the day-3 Pace work and the day-6 Permits kiosk on the other side.
- **Stages:** Day 6 one bundle; Day 8 (3 days) three bundles and `STILL WARM` card.

#### R9 `shares` - recommended
- **Choice:** `span`, option 0, "Issue shares in the gap"; card on day 6. First appears morning of **Day 7 (Lantern)**.
- **Exact spot:** front post of the right-hand lantern-tea stall at the end nearest the terminus `(5.72, 1.38, 0.26)`, yaw 0.
- **What the player sees:** a small wooden certificate box with blank share slips hangs on the right tea stall's front post under a `SHARES IN THE GAP` label.
- **Why it is funny:** if the bridge has a gap, the gap can pay a dividend; a tiny stock exchange opens on the side of a tea stall.
- **What to build:** wood box 0.35 x 0.25 x 0.15, paper slips, brass coin slot, cream label; existing stall post.
- **Words:** `SHARES IN THE GAP` (4 words).
- **Clear of paths, signs, prompts and people:** on the existing front post at x=5.72, z=0.26, above the stall sign at y=0.61 but below the canopy; off the centre aisle and stall counter queue; away from the day-8 Reserved car at x=3.4, z=4.1 and the pedestrian line at x=4.98.
- **Stages:** one stage from Day 7. Reacts with `desk`.

#### R10 `hollow` - recommended
- **Choice:** `casting`, option 0, "Dedicate the hollow"; card on day 6. First appears morning of **Day 7 (Lantern)**.
- **Exact spot:** seat of the left-hand Lantern bench `(-7.15, 0.82, 1.80)`, yaw 0.
- **What the player sees:** a small empty bronze frame on a plinth stands on the left bench under a `DEDICATED HOLLOW` plaque.
- **Why it is funny:** the budget paid for a statue but not for bronze; the empty frame is dedicated so the absence counts as the monument.
- **What to build:** small dark base, four thin bronze/wood uprights forming an empty frame, brass plaque; no centre figure or fill; existing bench.
- **Words:** `DEDICATED HOLLOW` (2 words).
- **Clear of paths, signs, prompts and people:** on the left bench seat at x=-7.15, against the backrest; outside the lane, no prompt or visitor, opposite the day-7 bricked balconies and clear of the day-4 soup counter.
- **Stages:** one stage from Day 7.

#### R11 `jar` - recommended
- **Choice:** `jar`, option 1, "Charge a deposit on the glass"; card on day 7. First appears morning of **Day 8 (Iron Ring)**.
- **Exact spot:** sill of the right-hand shutter-4 `(7.35, 0.50, -1.19)`, yaw 270.
- **What the player sees:** a zinc crate holding three empty glass jars sits at shutter-4 with an `EMPTY VIEWS DEPOSIT` label.
- **Why it is funny:** a deposit on bottled view makes empty jars worth returning; the city's clear air is now a refundable container.
- **What to build:** thin zinc crate boxes, three clear glass/Pane cylinders, paper label, tiny coin tin; existing shutter bay.
- **Words:** `EMPTY VIEWS DEPOSIT` (3 words).
- **Clear of paths, signs, prompts and people:** against the shutter face at x=7.35, outside the centre aisle and the shutter sign above; no prompt or person here; 1.8 m from the day-8 carbon sheet at (6.2, -2.6) and clear of the day-3/day-6 works on the opposite side.
- **Stages:** one stage from Day 8.

#### R12 `sunrise` - recommended
- **Choice:** `glass8`, option 1, "Order a painted sunrise"; card on day 8. First appears morning of **Day 9 (Archive)**.
- **Exact spot:** outer face of the left-hand Ministry pier `(-6.11, 1.85, 5.99)`, yaw 0.
- **What the player sees:** a framed ochre and red painted sunrise is bolted at eye height to the left Ministry pier.
- **Why it is funny:** a painted sunrise delivers the promised dawn on time and never needs dry weather; it is bolted to the stonework.
- **What to build:** one framed board with a flat ochre half-disc, red/cream horizontal strips, two brass bolt heads, later a second frame above and a small price tag; existing entrance pier.
- **Words:** `PAINTED SUNRISE` (2 words).
- **Clear of paths, signs, prompts and people:** on the front face of the left pier at x=-6.11, 6 m left of the central door prompt and outside the step path; no sign or prompt is on this pier and no visitor stands there.
- **Stages:** Day 9 one frame; Day 10 (2 days) second frame above and turning price tag. Reacts with `autograph`.

#### R13 `title` - recommended
- **Choice:** `press`, option 1, "Set my title in capitals"; card on day 9. First appears morning of **Day 10 (Archive)**.
- **Exact spot:** outer face of the right-hand Ministry pier `(6.11, 1.90, 5.99)`, yaw 0.
- **What the player sees:** giant black cut-out capitals spelling `CLERK` are pasted across the right Ministry pier.
- **Why it is funny:** given the chance to set a title in capitals, the office spends the wall on `CLERK` rather than a name; size itself is the promotion.
- **What to build:** five oversized black cut-paper letters from rectangles, cream/red paste patches, one board backing; existing right pier.
- **Words:** `CLERK` (1 word).
- **Clear of paths, signs, prompts and people:** on the front face of the right pier at x=6.11, 6 m right of the door prompt, outside the central steps; no prompt, sign or person occupies it; opposite the sunrise frame.
- **Stages:** one stage from Day 10.

#### R14 `facsimile` - recommended
- **Choice:** `call.9`, option 1, "Commission a facsimile"; card on day 9. First appears morning of **Day 10 (Archive)**.
- **Exact spot:** own plinth left of the Incomplete Monument `(-4.35, 0.38, 0.15)`, yaw 0.
- **What the player sees:** a knee-high copy of the Incomplete Monument stands on its own little plinth left of the original.
- **Why it is funny:** the original monument is incomplete; the facsimile is complete enough to stand in for it at half the height.
- **What to build:** reuse the monument recipe at about one-third scale: stone box base, coal block, tilted brass diamond, brass seal disc, small brass label plate; new small plinth box.
- **Words:** `FACSIMILE / ORIGINAL PENDING` (4 tokens including the slash).
- **Clear of paths, signs, prompts and people:** on the ground at x=-4.35, z=0.15, 1.3 m left of the monument dedication prompt and clear of the base; outside the centre lane; above the day-5 queue start at z=2.26 so they do not touch; the day-10 carbon sheet is far behind at z=-13.6.
- **Stages:** one stage from Day 10. Reacts with `portrait`.

#### R15 `sealed` - recommended
- **Choice:** `seal10`, option 1, "Bolt it to the public desk"; card on day 10. First appears morning of **Day 11 (Archive final dawn / ending)**.
- **Exact spot:** top-right corner of the Archive bulletin board `(4.30, 2.26, -1.30)`, yaw 180.
- **What the player sees:** a large brass seal bolt clamps the top corner of the Archive bulletin board with a `SEALED / NO APPEAL` plate.
- **Why it is funny:** the seal used to approve paper; bolting it to the board means the paper can never be taken down or changed.
- **What to build:** large brass cylinder/bolt, square washer, small plate with label, optional short chain; existing board frame above the headline panel.
- **Words:** `SEALED / NO APPEAL` (4 tokens including the slash).
- **Clear of paths, signs, prompts and people:** on the board's top corner above the headline panel (headline top is about 1.7 m; this is 2.26 m), 0.5 m above and left of the ticker prompt at x=2.96, outside the walking aisle, with no people placed at the board.
- **Stages:** one stage from Day 11.

### Held back five (designed, not in `Aftermath.json`)

#### H1 `early` - held back
- **Choice:** `minutes`, option 1, "Certify a shorter working day"; card on day 1. First appears morning of **Day 2 (Lantern)**.
- **Exact spot:** canopy front of the left-hand Lantern stall with The View sign `(-6.33, 1.90, -8.60)`, yaw 0.
- **What the player sees:** a tiny clock with one red minute segment and a small bell hangs under the left stall canopy with a `CLOSES 1 MIN EARLY` card.
- **Why it is funny:** the whole city saves one minute's work; the market must close on the new dot even with customers at the counter.
- **What to build:** small box clock face, red wedge, tiny brass bell, cream card; existing stall canopy.
- **Words:** `CLOSES 1 MIN EARLY` (4 words).
- **Clear of paths, signs, prompts and people:** hung under the existing canopy at y=1.9, above the counter and heads, outside the aisle; no prompt or walker uses the canopy edge.
- **Why held back:** repeats the clock/time motif of existing day-3 works and needs a timer flip later; less of a single physical object than R1/R4.

#### H2 `wind` - held back
- **Choice:** `draft`, option 1, "Rent the breeze by the hour"; card on day 2. First appears morning of **Day 3 (Iron Ring)**.
- **Exact spot:** right-hand lamp post at the Iron Ring gantry `(5.08, 1.42, -11.0)`, yaw 270.
- **What the player sees:** a small coin meter with a paper streamer and `WIND METER / 1 CREDIT` tag is strapped to the right lamp post.
- **Why it is funny:** the breeze is no longer free; the meter charges by the hour and the streamer proves the wind has paid.
- **What to build:** meter box, coin slot, paper streamer or vane, tag; existing lamp post.
- **Words:** `WIND METER / 1 CREDIT` (5 tokens including the slash).
- **Clear of paths, signs, prompts and people:** strapped to the right lamp post outside the kerb and below the station sign at y=2.62; no prompt or pedestrian there; off the centre aisle.
- **Why held back:** the streamer needs continuous motion or particles, and it competes with the gantry silhouette and the day-3 Pace work opposite.

#### H3 `spoon` - held back
- **Choice:** `spoon`, option 1, "Put medals on the spoons"; card on day 4. First appears morning of **Day 5 (Archive)**.
- **Exact spot:** seat of the left-hand Archive bench `(-7.0, 0.74, 1.78)`, yaw 0.
- **What the player sees:** a long spoon wearing a tiny red-ribboned medal stands in a small wooden case on the left bench under `MEDAL OF PRECEDENCE`.
- **Why it is funny:** cutlery is promoted before the people who use it; the highest-ranked spoon gets its own medal and no soup.
- **What to build:** small wood case, spoon from box handle and flattened bowl, red ribbon strip, brass medal disc, plaque; existing bench.
- **Words:** `MEDAL OF PRECEDENCE` (3 words).
- **Clear of paths, signs, prompts and people:** on the left bench seat at x=-7.0 against the backrest, outside the lane; no prompt, visitor or walker; leaves the right bench clear for portraits.
- **Why held back:** a second lounge/display case repeats the seal and hollow ideas, and it pairs awkwardly with R5 if both benches fill with frames.

#### H4 `lodgings` - held back
- **Choice:** `platform`, option 0, "Let it as furnished lodgings"; card on day 8. First appears morning of **Day 9 (Archive)**.
- **Exact spot:** foot of the Archive terminus wall, left of the terminus sign `(-4.20, 0.05, -16.55)`, yaw 0.
- **What the player sees:** a doormat, a small chair and a wall hook sit against the left end of the terminus wall under a `FLAT 0 / PLATFORM 0` sign.
- **Why it is funny:** a platform nobody uses can be let as housing; the tenant gets a furnished view of the tracks and no room.
- **What to build:** flat mat box, small wood chair from existing bench parts, one brass wall hook, sign; existing terminus wall.
- **Words:** `FLAT 0 / PLATFORM 0` (5 tokens including the slash).
- **Clear of paths, signs, prompts and people:** against the wall at z=-16.55, left of the terminus sign and outside the central track approach; no prompt or people there; far from the day-10 carbon sheet at z=-13.6.
- **Why held back:** the terminus is part of the walking approach and needs a collision/PlayMode sweep; it adds a chair cluster where the other props are single objects.

#### H5 `cane` - held back
- **Choice:** `seal10`, option 0, "Fit it to the cane"; card on day 10. First appears morning of **Day 11 (Archive final dawn / ending)**.
- **Exact spot:** right-hand door jamb of the Ministry entrance `(2.30, 1.10, 8.15)`, yaw 0.
- **What the player sees:** a slim black cane with a brass seal cap leans in a short wall clip beside the right Ministry door.
- **Why it is funny:** the seal becomes portable; fitting it to a cane lets the clerk carry the authority of office while walking, and lets it leave the building.
- **What to build:** black thin rod, brass cylinder cap, small wall clip bracket, optional red ribbon; existing door jamb.
- **Words:** `THE SEAL ON A CANE` (5 words).
- **Clear of paths, signs, prompts and people:** clipped to the right jamb at x=2.30, 2.3 m from the central door prompt and outside the approach path; no person stands on the jamb.
- **Why held back:** repeats the recommended seal object (R7/R15) and sits beside the one interior/steps prompt; only worth adding if Humza wants a second seal beat and a PlayMode door-clearance pass.

---

## 3. Reactions and stages

### Reacting pairs (all in `Aftermath.json`, recommended set)

| Pair id | Consequences | When both are visible | Combined look shown by `Aftermath.View` |
| --- | --- | --- | --- |
| `bath-carbon` | `bath` + `carbon` | Both chosen on day 1; first on Day 2 (Lantern) | The pink carbon copy of the bath notice is pasted behind the first; both say NO REFUNDS. |
| `desk-shares` | `desk` + `shares` | `desk` day 3 and `shares` day 6; first on Day 7 (Lantern) | The travelling desk becomes the share registrar; blank gap certificates fill its drawer. |
| `ruler-seal` | `ruler` + `seal` | `ruler` day 2 and `seal` day 5; first on Day 6 (Iron) | The over-long survey ruler is now the seal's barrier, marked KEEP OFF: 1.2 M. |
| `portrait-facsimile` | `portrait` + `facsimile` | `portrait` day 4 and `facsimile` day 9; first on Day 10 (Archive) | The reserved bench frame now holds a small portrait of the facsimile monument. |
| `autograph-sunrise` | `autograph` + `sunrise` | `autograph` day 4 and `sunrise` day 8; first on Day 9 (Archive) | The painted sunrise hangs in the autograph frame; its blank signature line is priced by the inch. |

### Worse over several days

Six of the fifteen have more than one stage: `bath` (3), `desk` (3), `autograph` (3), `seal` (3), `edition` (2), `sunrise` (2). Stages are driven by days elapsed since the choice, not by visiting the ward, so the city keeps worsening while the player is elsewhere; the result is returned as `stage` and the current `look` from `Aftermath.View`.

### Coverage of the fifteen

| Source day | Consequence(s) | Ward of the next morning | Morning first visible |
| --- | --- | --- | --- |
| 1 (Archive) | `bath`, `carbon` | Lantern (day 2's ward) | Day 2 |
| 2 (Lantern) | `ruler` | Iron Ring (day 3's ward) | Day 3 |
| 3 (Iron Ring) | `desk` | Lantern (day 4's ward) | Day 4 |
| 4 (Lantern) | `portrait`, `autograph` | Archive (day 5's ward) | Day 5 |
| 5 (Archive) | `seal`, `edition` | Iron Ring (day 6's ward) | Day 6 |
| 6 (Iron Ring) | `shares`, `hollow` | Lantern (day 7's ward) | Day 7 |
| 7 (Lantern) | `jar` | Iron Ring (day 8's ward) | Day 8 |
| 8 (Iron Ring) | `sunrise` | Archive (day 9's ward) | Day 9 |
| 9 (Archive) | `title`, `facsimile` | Archive (day 10's ward) | Day 10 |
| 10 (Archive) | `sealed` | Archive (day 11 / final dawn) | Day 11 |

Ward count of spots: Archive 6, Lantern 5, Iron Ring 4. Every source day 1-10 has at least one consequence; every ward has at least one; every morning 2-11 receives at least one new consequence in the ward visited that morning. Day 1 itself has no earlier choice, so it has none by construction.

---

## 4. Logic and data

- `Assets/DepartmentOfOrder/Core/Aftermath.cs` (`+ .meta`): pure C#, no Unity. DTOs `AftermathBook`, `AftermathRule`, `AftermathStage`, `AftermathPair`, `AftermathPlace`, `AftermathLimits`; `AftermathBook.Validate(book, hasGlyph?)`; `Aftermath.View(book, shift, copy, day)` and `Aftermath.InWard(...)`. Given the book, saved `Shift` and a day (1 through `DayCount + 1`), a rule is visible when its option is in `Tape` and the requested day is at least the morning after that card's day. Stage rises by days since the choice (`stages[0].after == 1`, strictly rising). `AftermathPlace` carries `id`, `card`, `option`, `wardName`, `spot`, `label`, `look`, `reaction`, `reactionLook`, `stage`, `cardDay`, `firstDay`, `day`, `daysSinceChoice`, `x`, `y`, `z`, `yaw`, `reacting`.
- `Assets/DepartmentOfOrder/Content/Resources/Aftermath.json` (`+ .meta`): all wording and limits for the fifteen, plus five pairs. Limits: text/stage look 120 chars, spot 64, label 40 chars and 8 words. No existing content file or `Pictures.json` was edited.
- `Validation/AftermathChecks.cs`, called once from `Validation/Program.cs`: copy validation with both reading-font cmap tables, coverage, structure (15, 6 worsening, 5 pairs), thirteen tampered copies that must be rejected (unknown card, unknown option, overlong label, too many label words, overlong look, missing font glyph in label, missing font glyph in spot, duplicate spot, late first stage, non-rising stages, missing day, missing ward, unknown pair end), then campaigns and old-save views.

---

## 5. How to prove it

From the repository root:

```
dotnet run --project Validation/Verify.csproj
```

Result from the final run is pasted in the draft PR. `AftermathChecks` alone runs in about a second; the full Verify command includes the pre-existing checks.

What `AftermathChecks` proves:

- **Not without its choice, not late, not vanished:** 512 complete random campaigns; on every day 1-11 and for every one of the fifteen consequences, presence is exactly "chosen and day >= firstDay"; stage and look match the data thresholds. Unchosen consequences never appear.
- **No shared spot:** every visible placement on every day has a unique `(ward, spot)`; duplicate spot in data is also rejected by `Validate`.
- **Coverage:** source days 1-10, wards 1/5/6 and mornings 2-11 each have at least one consequence in data. A day or ward with none fails `Validate`/`AftermathChecks`.
- **Old saves:** 48 legacy / earlier-rule campaigns (same `Shift` flags existing saves use) and 528 views of shorter tape prefixes reconstructed with `Office.Replay`; a prefix only shows what was already chosen, and no public shift field changes during `View`.
- **Text and glyphs:** every string is within limits, labels have at most eight words, and every character is in both IBM Plex Mono Regular and Bold; tampered copies with `U+25B2` and overlong text fail.
- **Reactions:** all five pairs were seen in the campaigns; reaction flags and text are only present when both members are visible.
- **Typical campaign:** the 512 complete campaigns show **7.1 of 15** consequences on average by the final dawn (range 2-13; **6.8 of 15** on day 10). The count varies with which options the campaign files.

Limits:

- No Unity compile, EditMode, PlayMode, scene regeneration or screenshot was run. Coordinates are authored from the existing Editor geometry and have not been checked for pixel-perfect overlap or collider clearance in a rendered scene; staging needs a PlayMode/camera check and Humza's approval of the chosen fifteen.
- `Aftermath` is a read-only pure view. Nothing currently calls it from `World/` or `Gameplay/`; wiring the returned `AftermathPlace` list into scene props is the later staging task and is deliberately outside this PR's leave-alone list. Old saves need no migration and no new saved fields are introduced.
- "Typical campaign shows" is a random sample of 512 complete campaigns with a fixed seed, not a player population estimate. Humour, emotional payoff and the final look remain human judgements.
