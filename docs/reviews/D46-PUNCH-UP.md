# Comedy Punch-Up — Department of Order (0.8.0 Script)

**Tickets:** D46 (PRJ-2609), D48 (PRJ-2611)  
**Branch:** `antigravity/D46-punch-up` (from `origin/claude/D53-dossier-interface`)  
**Companion file:** [`D46-PUNCH-UP.json`](D46-PUNCH-UP.json) (60 exact-match rewrites)  
**Reviewer note:** I am an AI agent, not a human player or comedy audience. Ratings reflect strict structural adherence to Humza's tone brief: comically evil, never cruel; small concrete comfort lost; vain petty reason; straight-faced excuse; specific detail. No game files were edited.

---

## Verification

A Node.js verification script checked all 60 entries in `D46-PUNCH-UP.json` against the 7 resource JSON files (`Docket.json`, `Lines.json`, `Phrases.json`, `Speeches.json`, `Tubes.json`, `Grievances.json`, `Carbons.json`):

- **60 / 60** `old` strings match verbatim at their exact file and JSON path.
- **60 / 60** `new` strings are **≤ 110%** of `old.length`.
- All headline edits respect the `Shift.Validate()` cap (at most 2 lines, ≤ 15 characters per line).
- All `Lines.json` edits stay well under the 180-character limit.
- Zero changes to option order, costs, patrons, ranks, or stat deltas.

---

## Part 1: Ratings (1–5)

Scale: **P** = Petty reason · **W** = Public worse off · **E** = Straight-faced excuse · **S** = Specific detail · **F** = Actually funny.

### Case Cards (All 44 in `Docket.json`)

| ID | Day | Title | P | W | E | S | F | Note |
| --- | --- | --- | - | - | - | - | - | --- |
| `loaf` | 1 | The ceremonial loaf | 5 | 5 | 5 | 5 | 5 | Flagship joke. "Slicing it is an offence." |
| `minutes` | 1 | A missing minute | 4 | 4 | 5 | 4 | 4 | Sharp civic math; replies hit hard. |
| `glass` | 1 | Rain from below | 5 | 5 | 5 | 5 | 5 | "Contradicting a nephew" is gold. |
| `seats` | 1 | Seats of honour | 5 | 5 | 5 | 4 | 4 | Strong standing-ovation bit. |
| `ink` | 1 | The colour of approval | 4 | 4 | 4 | 4 | 4 | Good provisional-marriage escalation. |
| `power` | 1 | A second sun | 5 | 5 | 5 | 5 | 5 | "People looked at the moon" is perfect. |
| `ribbon` | 1 | A matter of ribbon | 5 | 4 | 4 | 4 | 4 | Scissors locked inside the depot works cleanly. |
| `chair` | 1 | A vacancy upstairs | 3 | 3 | 3 | 3 | 3 | More plot/noir than petty-power comedy. |
| `open.2` | 2 | Room thirteen | 3 | 2 | 3 | 3 | 3 | Thin premise; replies needed bite. |
| `rent` | 2 | A pleasing surplus | 5 | 5 | 5 | 4 | 4 | Paying for the empty floor is strong. |
| `stair` | 2 | One flight short | 4 | 4 | 4 | 4 | 4 | Lowering the top floor lands well. |
| `call.2` | 2 | The soup upstairs | 4 | 3 | 4 | 4 | 3 | Good hook, slightly loose reply. |
| `draft` | 2 | An expensive breeze | 5 | 4 | 4 | 5 | 4 | The wig letter sells it. |
| `key` | 2 | Key money | 4 | 3 | 3 | 3 | 3 | "Feels left out" was soft. |
| `close.2` | 2 | A floor of your own | 2 | 2 | 2 | 2 | 2 | Too cryptic/moody; punched up. |
| `open.3` | 3 | All change | 3 | 2 | 3 | 3 | 3 | Mild opening; replies punched up. |
| `dial` | 3 | The extra hand | 5 | 4 | 5 | 4 | 4 | Finger pointing at a pigeon is great. |
| `fare` | 3 | Round trip to yesterday | 4 | 4 | 4 | 4 | 4 | Holding a cake as collateral works. |
| `call.3` | 3 | An absence of ink | 3 | 2 | 3 | 3 | 3 | Good blank-ticket premise, weak reply. |
| `sleep` | 3 | The sleeper account | 4 | 4 | 4 | 4 | 4 | "Something to overrule" is great. |
| `whistle` | 3 | A note in arrears | 4 | 4 | 4 | 4 | 4 | 4 a.m. whistle check is nicely petty. |
| `close.3` | 3 | The minute book | 2 | 2 | 2 | 2 | 2 | Abstract gap metaphor; punched up. |
| `open.4` | 4 | Thirteen settings | 3 | 3 | 3 | 3 | 3 | "Fiscal banquet" felt stiff. |
| `salt` | 4 | The white mountain | 5 | 5 | 5 | 5 | 5 | Classic Veyr absurdity. |
| `spoon` | 4 | A matter of precedence | 5 | 5 | 5 | 5 | 5 | Deputy with small hands is pure gold. |
| `call.4` | 4 | The seat at the head | 3 | 2 | 3 | 3 | 3 | Decent setup, soft option 0 reply. |
| `course` | 4 | Soup in perpetuity | 4 | 5 | 4 | 4 | 4 | Queueing up to smell soup is sharp. |
| `bill` | 4 | For services rendered | 4 | 4 | 3 | 4 | 3 | Cooks' wages missing is good; replies vary. |
| `close.4` | 4 | After dinner | 3 | 2 | 3 | 3 | 2 | Needed concrete sting; punched up. |
| `open.5` | 5 | A lively signature | 3 | 2 | 3 | 3 | 3 | Funny setup, flat replies. |
| `plate` | 5 | The brass alphabet | 5 | 4 | 5 | 4 | 4 | Stealing street letters for a nameplate. |
| `proof` | 5 | Proof of office | 4 | 4 | 4 | 4 | 4 | Great permit-in-the-vault loop. |
| `call.5` | 5 | The white edition | 3 | 2 | 3 | 3 | 3 | Clever concept, light punchlines. |
| `seals` | 5 | Seal with a view | 4 | 4 | 3 | 3 | 3 | Replies were flatter than the setup. |
| `carbon` | 5 | The duplicate wage | 4 | 4 | 3 | 4 | 4 | Cleaners' soap fund is great. |
| `close.5` | 5 | Vacancy pending | 2 | 2 | 2 | 2 | 2 | Too noir; replies punched up. |
| `open.6` | 6 | An alloy of hours | 3 | 3 | 3 | 3 | 3 | Fun bridge-bell gag, dry reply. |
| `bell` | 6 | The low bell | 5 | 5 | 5 | 5 | 5 | Timing Sable's breakfast egg is peak petty. |
| `span` | 6 | The unfunded bank | 5 | 5 | 4 | 4 | 4 | Missing thank-you card lands cleanly. |
| `call.6` | 6 | The last conductor | 3 | 2 | 3 | 3 | 3 | Replies needed sharper civic irony. |
| `casting` | 6 | The negative statue | 5 | 4 | 4 | 5 | 4 | Melting taps so Sable drips is wonderful. |
| `hammer` | 6 | A tune for the books | 4 | 4 | 4 | 4 | 4 | Leaky sun-stamped buckets work well. |
| `close.6` | 6 | Cooling time | 3 | 2 | 3 | 3 | 3 | "Legacy" sounded abstract; punched up. |
| `open.7` | 7 | The estate of air | 3 | 2 | 3 | 3 | 3 | Good premise, soft replies. |
| `lease` | 7 | A tenancy in the sky | 4 | 4 | 4 | 4 | 4 | Heir on Fridays is nice. |
| `jar` | 7 | Bottled elevation | 4 | 3 | 4 | 4 | 4 | "Meant to sell them nothing first" works. |
| `call.7` | 7 | Nima's kitchen | 3 | 2 | 3 | 3 | 3 | Replies felt mild; punched up. |
| `lift` | 7 | A pneumatic heir | 5 | 4 | 4 | 4 | 4 | Removing the lift because Sable waited. |
| `awning` | 7 | An awning in the will | 4 | 4 | 4 | 4 | 4 | Ministers who stay indoors get the awning. |
| `close.7` | 7 | The inheritance | 2 | 2 | 2 | 2 | 2 | Dry/serious; needed office pettiness. |
| `open.8` | 8 | A private compartment | 3 | 3 | 3 | 3 | 3 | Doorless carriage is funny, replies short. |
| `glass8` | 8 | A private horizon | 5 | 5 | 4 | 4 | 4 | Turning benches to face a wall is sharp. |
| `platform` | 8 | Platform zero | 3 | 3 | 3 | 3 | 3 | Mildly surreal, less petty. |
| `call.8` | 8 | A weight in the seat | 3 | 2 | 3 | 3 | 3 | Good premise, thin option 0 reply. |
| `route` | 8 | A straight circle | 4 | 4 | 5 | 4 | 4 | "What is wrong with the Ministry" hits. |
| `coat` | 8 | Unclaimed property | 3 | 3 | 3 | 3 | 3 | Dripping fine is funny; replies too noir. |
| `close.8` | 8 | An empty seat | 2 | 1 | 2 | 2 | 2 | Purely moody; punched up. |
| `open.9` | 9 | A loose leaf | 2 | 2 | 2 | 2 | 2 | Abstract; punched up. |
| `folio` | 9 | Numbering the void | 4 | 4 | 4 | 4 | 4 | Odd-page marriages are fun. |
| `margin` | 9 | A narrow majority | 5 | 5 | 5 | 5 | 5 | Glasses-selling brother-in-law is perfect. |
| `call.9` | 9 | An offer of paper | 3 | 2 | 3 | 3 | 3 | Needed greedy/deadpan replies. |
| `quorum` | 9 | A quorum of one | 4 | 4 | 4 | 4 | 4 | Gallery closed after a yawn lands well. |
| `press` | 9 | Last impressions | 4 | 4 | 4 | 4 | 4 | "'Bread' recorded as no preference" is great. |
| `close.9` | 9 | Between the lines | 2 | 2 | 2 | 2 | 2 | Solemn closing; punched up option 0. |
| `open.10` | 10 | The permanent deputy | 2 | 2 | 2 | 2 | 2 | Callback-heavy, low comedy. |
| `seal10` | 10 | Acting for the city | 4 | 4 | 4 | 4 | 4 | Cane stamping passers-by is great. |
| `minute10` | 10 | The last minute | 3 | 3 | 3 | 3 | 3 | Good tram fine, mild setup. |
| `call.10` | 10 | The private line | 3 | 2 | 3 | 3 | 3 | Strong setup, flat option 0 reply. |
| `ledger10` | 10 | The expense of continuity | 4 | 4 | 4 | 4 | 4 | School milk in a thimble is cruel-funny. |
| `name10` | 10 | A name for the record | 3 | 2 | 3 | 3 | 3 | Replies felt flat; punched up. |
| `close.10` | 10 | The vacant chair | 2 | 1 | 2 | 2 | 2 | Serious finale; lightened option 0. |

*(Note: `arrival`, `brief`, `copy`, `sable`, and `report` are Day 1 onboarding/story scenes rather than docket cases; they set the tone cleanly and were left intact.)*

### Public Improvements (All 10 in `Docket.json`)

| Day | Decree | P | W | E | S | F | Note |
| --- | --- | - | - | - | - | - | --- |
| 1 | `UMBRELLAS LOWERED` | 5 | 5 | 5 | 5 | 5 | Couldn't see his hat in Monday's photo. |
| 2 | `DOORBELLS PLAY ANTHEM` | 5 | 5 | 5 | 5 | 5 | Mistaken for a salesman; iconic. |
| 3 | `WALKERS SLOWED` | 5 | 5 | 5 | 5 | 5 | Overtaken by a boy eating a bun. |
| 4 | `SOUP SERVED LUKEWARM` | 5 | 5 | 5 | 5 | 5 | The gold standard for the game's tone. |
| 5 | `QUEUES GET A QUEUE` | 4 | 5 | 5 | 4 | 4 | Saving a desk in the Office of Queues. |
| 6 | `LAUGHTER BY PERMIT` | 5 | 4 | 5 | 5 | 5 | "Thought it was about his hat. It was." |
| 7 | `BALCONIES BRICKED UP` | 5 | 5 | 5 | 5 | 5 | Number nine's geraniums. |
| 8 | `TRAMS STOP NEARBY` | 5 | 5 | 5 | 5 | 5 | Flat spot for a minister's car. |
| 9 | `SUNDAYS MOVED` | 5 | 5 | 5 | 5 | 5 | Nobody at the office to telephone. |
| 10 | `BIRTHDAYS MERGED` | 5 | 5 | 5 | 5 | 5 | Fewer cards than a baker. |

### Headlines (All 30 in `Docket.json`)

All 30 headlines fit the 15-character × 2-line limit. Highlights (5/5): `LOAF JOINS / MUSEUM`, `WEST WING / NOW SOUP`, `EGG BOILS / FOR SABLE`, `CLOCKS BLAME / PIGEON`, `ETERNITY / CAPPED`. Weakest (2–3/5, punched up in JSON): `ONION BRIDGE / OPENS` (clearer as `ONIONS GET / A LANE`) and `PRESS PRINTS / BOTH SIDES` (sharper as `TWO SIDES / TWO FEES`). The remaining 28 range 3–5/5 (`SURNAME / ON HINGES`, `CLAPPER / PROMOTED`, `BREAD BACKS / CITY DEBT`, etc.).

---

## Part 2: Patterns, Overused Words & Tone Drift

Exact case-insensitive word counts across all 7 JSON files:

| Word | Count | Note |
| --- | --- | --- |
| `chair` | **63** | Central motif, slightly over-relied on in Days 2–10 replies. |
| `tram` | **42** | Appropriate for transit arc. |
| `bell` | **38** | Strong on Day 6, echoes elsewhere. |
| `carbon` | **37** | Appropriate for the third-copy mystery. |
| `soup` | **32** | Funny, though borders on crutch prop. |
| `spoon` | **21** | Used nicely across Days 2, 4, 6. |
| `badge` | **20** | Heavily tied to the warm-badge motif. |
| `warm` | **18** | Recurring atmospheric adjective. |
| `pencil` | **17** | Strongest on decree cards; repeated in replies. |
| `cake` | **15** | Appears often as generic bribe/prop. |
| `portrait` / `hat` | **14** each | Staple vanity props. |
| `ribbon` / `blank` | **13** each | Core motifs. |
| `cup` | **12** | Mostly Malk's spare cup. |
| `margin` | **11** | Fine for bureaucracy. |
| `umbrella` | **10** | Mostly Day 1. |
| `biscuit` / `egg` | **9** each | Sharp callbacks. |
| `thanked` | **3** | Appears in `"is thanked for..."` beats—keep rare. |

**Repeated sentence shapes to watch:**
- **"`<Object>` is/was billed / fined / charged for..."** — Great when fresh, starts feeling templated across 44 cards.
- **Grievances refusals leaning on `"his"`** (`his crown`, `his hat`, `his egg`, `his teaspoon`, `his memoirs`, `his first cup of tea`, `his opening photo`). Still funny individually, slightly repetitive in sequence.
- **Noir/cryptic `close.*` and `open.*` replies** (`"Vale pins your dedication over Venn's."`, `"The gears begin turning in the cellar."`, `"She writes the first letter and covers the rest."`) — moody rather than comically petty. Those make up the bulk of the 60 rewrites.
- **Vague or gloomy lines:** `calendar[0].update` (`"A brass badge changes hands."`), `Lines.json:chair.0` (`"Well. You were listening."`), and `Lines.json:open.7` (`"I've inherited a splendid absence."`).

---

## Part 3: Summary of the 60 Rewrites

Full machine-readable list: [`docs/reviews/D46-PUNCH-UP.json`](D46-PUNCH-UP.json).

- **52** `Docket.json` card bodies and replies (`open.*`, `call.*`, `close.*`, `key`, `seals`, `carbon`, `coat`, `name10`).
- **4** `Docket.json` calendar entries (`calendar[0].update`, `calendar[2].update`, `calendar[6].headlines[1]`, `calendar[8].headlines[1]`).
- **4** `Lines.json` intercom lines (`chair.0`, `open.7`, `visit.4`, `open.10`).

Three favourites:
1. `call.10.options[0].reply`: *"The Director asks for a glass of water."* → **"Sable asks for water. Lukewarm, by law."**
2. `call.9.options[1].reply`: *"Ilk prints an expensive and very good blank."* → **"Ilk prints a luxury blank. Watermark: NO."**
3. `call.3.options[0].reply`: *"The auditors take turns reading it aloud."* → **"Auditors read it aloud. Two find typos."**

---

## Part 4: 15 New Petty Public Improvements (For a Later Update)

Each fits the exact `decree` (2 lines, ≤ 15 chars), `rule`, `reason`, and `pencil` structure.

1. **`POCKETS SEWN / SHUT`** — *Rule:* Trousers must be sold with pockets sewn closed. *Reason:* Loose hands encourage haste. *Pencil:* A clerk jingled coins during the Deputy's speech.
2. **`TEA STIRRED / QUIETLY`** — *Rule:* Spoons may not touch the side of a cup before noon. *Reason:* Civic calm for morning shifts. *Pencil:* Sable gets headaches on Tuesdays.
3. **`DOGS ON / EVEN DAYS`** — *Rule:* Dogs may only bark on even dates. *Reason:* Balanced acoustics. *Pencil:* One barked during the Treasurer's yawn.
4. **`STAIRS / DESCENDING`** — *Rule:* Public stairs are one-way downward after five. *Reason:* Smoother evening flow. *Pencil:* The Director hates passing people panting.
5. **`NO LEFT / TURNS`** — *Rule:* Pedestrians may only turn right at ministry corners. *Reason:* Predictable foot traffic. *Pencil:* His statue looks thinner from the right.
6. **`SHORT / SENTENCES`** — *Rule:* Notices may not use adjectives longer than six letters. *Reason:* Clearer public prose. *Pencil:* The Deputy couldn't spell "administrative."
7. **`COATS / UNBUTTONED`** — *Rule:* Top buttons must remain open in the plaza. *Reason:* Approachable posture. *Pencil:* Sable lost his top button in 2024.
8. **`CLOCKS / FLATTERING`** — *Rule:* Public clocks run four minutes slow on Mondays. *Reason:* Gentler start to the week. *Pencil:* The cabinet bus was late three Mondays running.
9. **`PIGEONS / NAMED`** — *Rule:* Any pigeon fed twice must be registered as a pet. *Reason:* Pest accountability. *Pencil:* A pigeon ignored the Under-Secretary's bread.
10. **`MIRRORS / TILTED`** — *Rule:* Public mirrors are angled ten degrees downward. *Reason:* Modest reflection. *Pencil:* The Director caught sight of his crown's bald spot.
11. **`NO NEW / COLOURS`** — *Rule:* Shopfronts may only repaint using approved beige. *Reason:* Architectural harmony. *Pencil:* The bakery's blue made Sable's tie look green.
12. **`WHISPERED / GREETINGS`** — *Rule:* "Good morning" may not exceed library volume. *Reason:* Ear conservation. *Pencil:* A cheerful porter startled the Treasurer.
13. **`TOAST / UNBUTTERED`** — *Rule:* Canteen toast is served dry until ten. *Reason:* Grease safety near ledgers. *Pencil:* The Director's dog prefers dry crusts.
14. **`SHADOWS / TRIMMED`** — *Rule:* Hedges are cut below knee height along the avenue. *Reason:* Unobstructed lines of sight. *Pencil:* A taller hedge won the garden ribbon.
15. **`APPLAUSE / COUNTED`** — *Rule:* Clapping ends exactly on the ninth clap. *Reason:* Wear reduction on palms. *Pencil:* The Deputy can't tell when to stop waving.
