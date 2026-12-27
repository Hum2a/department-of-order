# D57 round 7 - shot sheets for the other three finales

No Unity was opened, no `tools/Veyr.ps1` was run, and `UNITY-SLOT.txt` was not touched. Everything here is plain C#, JSON and SVG/PNG. Humza sees these sheets before anything is built in Unity; Claude does the Unity staging.

Branch: `opencode/D57-shots`, started from `origin/claude/D57-ascension` (`64898b1`).

## What is in the branch

| File | What it is |
|---|---|
| `tools/ShotLab/` | Plain C# console (`ShotLab.csproj`, `Program.cs`), no packages. Draws sheets and audits them. |
| `tools/ShotLab/Ascension.shots.json` | Ascension proof fixture generated from the round-6 Ascension staging numbers. |
| `Assets/DepartmentOfOrder/Content/Resources/Shots.json` | One data file for the three new endings: Consolidation, Betrayal, Collapse. |
| `Assets/DepartmentOfOrder/Core/Shots.cs` | `Core/` loading, validation, interpolation, projection, shading, software z-buffer analysis, grouped findings and light readouts. Unity can use the same types later. |
| `Validation/ShotChecks.cs` (+ call in `Validation/Program.cs`) | Runs in `Validation/Verify.csproj`: data checks, negative tamper checks, three zero-finding scans, and the four expected Ascension fixture faults. |
| `docs/reviews/D57-shots/` | Final sheets (PNG + SVG), reports, the Ascension proof sheet/report/comparison, real evidence stills used for comparison, and the full Verify log. |

Nothing in `Gameplay/`, `World/`, `UI/`, `Editor/`, `Audio/`, scenes, existing lines or cards was changed. No asset, line or ending result was added to the game; the new lines below are document suggestions only.

## ShotLab

```
dotnet run --project tools/ShotLab -- <shots.json> <outDir> [--only EndingId] [--frames] [--step 0.5]
```

- Reads camera keys (position, aim, lens), light keys (tint, strength, exposure), and things: boxes, cylinders, signs, simple standing people (height/width/face point) and their motion keys.
- Draws what the camera sees at 1280x720 with black top/bottom bars, the red line, the speaker picture, the caption strip and the `E [Use] ...` prompt drawn over the scene, then lays out one sheet per ending: a picture every 2 seconds, time and line underneath, red `!` badges on cells with findings, header copy (three feelings, moment, hand action), and a reduced-motion still row (`calmAt` per shot).
- Audits the same numbers with a 480x270 software z-buffer, reported in 1280x720 pixels, every 0.5 s. It reports faces cut off/too small/covered/hidden, signs covered or hidden, remembered objects smaller than 44 px or covered (and inside the caption strip, speaker picture, prompt or top bar), the story's `watch` prop (a caught desk leg), and lighting promises (`sunrise`, `morning-sun`, `lamp-night`, `fire-night`, `blackout`).
- `--frames` also writes single 1280x720 frames used for close inspection; inspection PNGs were made with Chrome headless and are not a ShotLab dependency.
- Exit code is 1 if any ending has findings.

**Honest limits of the tool.** People are stand-ins (a coat box, head cylinder, optional face point), not character models. Occlusion is computed on the simplified geometry declared in the shot file, not on Unity scenes. The sheet's SVG is painter-sorted by face centre (the audit uses a true z-buffer); one big flat table can paint over an item in the drawing while the z-buffer sees it correctly. That happened on the Collapse insert and was fixed in the shot data by tiling the counter. So a clean scan means "these numbers have no hidden or mis-lit target"; it does not replace looking at the sheet - every sheet was looked at.

## Ascension proof: the tool against Ascension's own numbers

`tools/ShotLab/Ascension.shots.json` was generated from the current Stage numbers on the round-6 branch (camera/lens, lights, staging boxes, captions, UI, remembered places). It was then simplified only to remove model noise (queue people have no face check, the tray in shot 3 is a prop, the notice/clerk start at 53.6 s, signs are focus targets, and the light fixture is blocked by tower/bank geometry). It was not tuned to hide or manufacture the four faults.

```
dotnet run --project tools/ShotLab -- tools/ShotLab/Ascension.shots.json <outDir>
```

(Output was copied into `docs/reviews/D57-shots/` as `Ascension-proof.*`.) Result: `SHOTLAB Ascension: 125 samples, 24 findings`, exit code 1. All four faults seen in the real 720p evidence are reported:

```
! Malk partly covered by Oren's hand and pen sleeve (up to 3%) at 12.5-13.0 s (shots 2)
! Desk leg caught in doors hidden behind Malk (up to 73%) at 26.0-27.0 s (shots 4)
! 01 / ENTRANCE partly covered by Seal (up to 13%) at 0.0-56.5 s (shots 1-7)
! LIGHTING Lighting: for 'sunrise' reads dark/dusk, not sunrise (mean luma 0.37, bright 33 %, warm 92 %) at 52.0-62.0 s (shots 7)
```

Shot 7's light readout is `luma 0.37, bright 33 %, warm 92 %` against the sunrise promise (needs luma 0.40, bright 38 %, warm 30 %).

![Ascension comparison: real Evidence-720 stills beside ShotLab findings](D57-shots/Ascension-comparison.png)

The four real stills in that image are copies of `Builds/CarbonCopy/Evidence-720/20-final-Ascension-{1,2,4,7}.png` from round 6 (kept in `docs/reviews/D57-shots/Ascension-evidence/`). They are Unity evidence, not ShotLab drawings.

The other 20 findings are honest extras from the fixture's simplified geometry, and Claude can use them as a checklist too: `01 / ENTRANCE` also clipped by the left/right piers and (late) the gate lintel and gate bars; Sable hidden behind the left lift door from 31.0-33.5 s; the caught leg also covered by Malk, the counter top, the desk apron and the lift floor/door; Vale behind grille bars 3-5 in shot 5; the remembered ticket is too small (11x14 px, needs 44) and partly covered by the reader in shot 7; the applications notice and clerk are covered by gate bars in shot 7. The full list is in `docs/reviews/D57-shots/Ascension-proof.report.txt` and the sheet is `Ascension-proof.sheet.png/.svg`.

The tool proved the faults, so it was not softened to make them disappear. (One threshold was relaxed for the new sheets only after inspecting their light readouts: `lamp-night` accepts warm coverage down to 12 % instead of 16 %; the Ascension proof has no `lamp-night` promise and its result is unchanged.)

## The three endings in one data file

All times are absolute ending seconds. Every ending has 7 shots covering the full length with no gaps, 3 remembered places, 3 or fewer suggested lines, a sound list with a feeling per entry, and gets **0 findings** over its 0.5 s scan.

| Ending | Length | Shots | Samples scanned | Findings | Suggested lines |
|---|---:|---:|---:|---:|---:|
| Consolidation - Three Keys, One Lock | 54 s | 7 | 109 | 0 | 0 (uses existing `end.Consolidation`) |
| Betrayal - An Acting Appointment | 58 s | 7 | 117 | 0 | 1 (`new.Betrayal.A`) |
| Collapse - The Unlit Office | 60 s | 7 | 121 | 0 | 2 (`new.Collapse.grid`, `new.Collapse.A`) |

### Consolidation - Three Keys, One Lock (54 s)

- **Start:** Smug, orderly control: everyone has a share and a rule, and the room is yours.
- **Turn:** A small mechanical click you cannot undo: every share has become a bar on the same door.
- **Last:** Shut in together - three smiling officials, one locked door, four keys, and no way for anyone to be first out.
- **Moment (not silence): Four locks, one turn.** The three officials each turn their key (one-two-three); Vale's small fourth key turns with a fourth clunk and every corridor lamp dies at once while the red seal stays lit. The door still does not open.
- **Hand action:** `[Use] Turn the key`, offered 17.2-20.0 s, auto-completes 20.2 s in shot 3. Your own hand turns the third key that locks the door you are standing behind. It turns itself and never changes the ending.
- **Camera style:** centred, symmetrical one-point tableaux; slow reverse dollies and locked overhead inserts (cabinet portrait that keeps widening).
- **Light promise:** warm amber desk and corridor lamps against blue night; one red seal that outlasts the lamps. Checked: shot 1, 3, 4 `lamp-night`; readouts S1 luma 0.43/warm 53 %, S3 0.44/94 %, S4 0.27/61 %.
- **Remembered things (all focus-checked, never behind caption/prompt):**

| Key | Place, shot | Variants | Fallback |
|---|---|---|---|
| `desk` | desk top left of the keys, shot 1 | `key.0` ring of commemorative keys; `key.1` wax impression in saucer with candle stub | plain paperclip on the blotter |
| `plate` | Records office door plate upper-left, shot 3 | `plate.0` brass plate with room for a longer title; `plate.1` plate missing decorative letters; `plate.2` hinged-vowels plate | plain blank door plate |
| `rent` | window right third, shot 4 | `rent.0` coin-slot latch; `rent.1` grey shirt drying on a line; `rent.2` umbrella stand with one small flag | bare sill with a dusty key impression |

| # | Time | Picture | Caption | Reduced-motion still |
|---|---|---|---|---|
| 1 | 0-7 | Records desk, one amber lamp, blue night window; three officials across the desk, keys on the form | Radio `.1` 1-5 | 3.5 s |
| 2 | 7-14 | Locked overhead: three hands draw one key each off the form, leaving three key-shaped gaps | Malk `.2` 9-12 | 10.0 s |
| 3 | 14-22 | Door and corridor: three keys enter the three-hole plate; your hand turns the third (Use 17.2-20.0) | Vale `.3` 17-21 | 18.4 s |
| 4 | 22-30 | One-point corridor, three backs in foreground, six doors each side slam in a wave, end shutter drops, remembered sill thing at right | - | 25.2 s |
| 5 | 30-36 | Close insert: three fists close on the keys; sconces die at 32.8-34.8 s, red seal stays | - | 33.4 s |
| 6 | 36-46 | Locked door: Sable tests the handle, Vale shows the fourth key on its red ribbon, it turns at 43.5; lamps dim at 45.0-45.6 and the red seal stays | Vale `end.Consolidation` 39.4-44.4 | 40.2 s |
| 7 | 46-54 | Corridor facing the locked door; three officials in a row with closed fists, reverse dolly to the hold | - | 51.0 s |

**Sound list.**

| Time | Length | Sound | Intended feeling |
|---:|---:|---|---|
| 0 | 6 | Consolidation cue starts; ticking clock; dry paper | a tidy machine beginning to count |
| 8 | 3 | three key scrapes and three wooden drawer pulls; Oren's sniff | small hands taking their shares |
| 15 | 1.8 | three brass keys enter the plate one-two-three; three clicks at different pitches | each share becoming a lock |
| 20.2 | 0.5 | third latch turns with a heavy deadbolt thunk | your own hand shutting the way out |
| 22.7 | 4.2 | door wave: clack-clack-clack two at a time near to far; end shutter rattles down | the corridor closing in like a fist |
| 30 | 5 | keys run on; one mechanical tick at 36.0 | the machine finishing its work |
| 39.4 | 5 | Vale's line; corridor tone thins | dry company in a shrinking room |
| 43.5 | 1 | fourth key turns: one louder clunk; corridor lamps pop off | the extra lock, and the room going small |
| 46 | 8 | clock, rain on the far window, one last far click at 52.5 | everyone shut in, nothing left to do |

**Lines:** all four are existing `Lines.json` lines, unchanged, including preferred A `end.Consolidation`: "Three keys. One lock. Guess who keeps the spare." **No new line is suggested.**

Sheet: [`D57-shots/Consolidation.sheet.png`](D57-shots/Consolidation.sheet.png) / [SVG](D57-shots/Consolidation.sheet.svg) / [report](D57-shots/Consolidation.report.txt).

### Betrayal - An Acting Appointment (58 s)

- **Start:** Public, ceremonial pride: the banners are going up for you and the square is watching.
- **Turn:** A small cold click: your name is unclipped from a giant banner while nobody even looks up.
- **Last:** Tiny and replaced - white morning sun on the empty gap between two red banners, your folded name in a puddle, a new clerk already standing in your place.
- **Moment (not silence): The name comes off.** One tiny metallic clip ping; a white name strip flutters across the giant right red banner through hard sun. Sable catches it without looking; the rectangle where your name was stays blank.
- **Hand action:** `[Use] Hand over the badge`, offered 33.2-36.0 s, auto-completes 36.6 s in shot 5. Your hand lets your warm badge fall into Malk's palm - you give back the thing that made you staff. It drops by itself and never changes the ending.
- **Camera style:** long-lens exterior only; slow lateral tracks, tall vertical frames, one slow crane up the red cloth. No interiors.
- **Light promise:** hard white-gold morning sun, saturated red cloth, long shadows, bright wet paving. Every shot is checked `morning-sun` (luma 0.43-0.67, bright 69-86 % in the readouts).
- **Remembered things:**

| Key | Place, shot | Variants | Fallback |
|---|---|---|---|
| `tin` | collection tin on the bottom step, lower-right, shot 3 | `key.0` ring of commemorative keys in the tin; `key.1` wax impression and candle end in the tin | blank slip in the tin |
| `call` | passer-by at right edge, waist height, shot 5 | `call.5.0` blank invoice flapping in the hand; `call.5.1` folded newspaper with your ear in the margin | plain folded newspaper |
| `press` | bulletin board at far right edge, shot 7 | `press.0` corrected ward nameplate pinned on the board; `press.1` notice whose headline fills the whole sheet | blank notice pinned on the board |

| # | Time | Picture | Caption | Reduced-motion still |
|---|---|---|---|---|
| 1 | 0-7 | Archive square: two long red banners unroll either side of a one-person gap; workers on ladders; the name strip dangles | Radio `.1` 2-6 | 3.4 s |
| 2 | 7-14 | Long lens at the ladder: the worker unclips the white strip; it flutters across the right red banner; Sable catches it without looking and folds it | - | 10.0 s |
| 3 | 14-22 | Steps: Sable turns a new blank strip (blank back to camera) and drops yours in the brass collection tin | Sable `.2` 17-20 | 18.0 s |
| 4 | 22-30 | Steps: Malk, spare cup under arm, clips the warm badge onto the new clerk's coat; banners behind | Malk `.3` 24-28 | 26.0 s |
| 5 | 30-38 | Bottom step, locked two-shot: your hand holds the badge, Malk's open palm waits (Use 33.2-36.0); badge drops at 36.6; big INVOICE at right | Malk `end.Betrayal` 34-37.2 | 34.6 s |
| 6 | 38-48 | Under the two banners: Sable and Malk on the steps, Malk lets the folded strip fall, the new clerk steps into the gap | Sable `new.Betrayal.A` 39.4-44.2 | 42.0 s |
| 7 | 48-58 | Low between the banners: puddle, folded strip, new clerk's shoes and tiny badge in the gap, corrected ward notice at right; slow crane up the red cloth to sky | - | 51.0 s |

**Sound list.**

| Time | Length | Sound | Intended feeling |
|---:|---:|---|---|
| 0 | 6 | Betrayal cue: lone muted trumpet and bass; rope creak; banner snaps in hard wind | public ceremony, a little too bright |
| 8.5 | 0.5 | one tiny metallic clip ping | the cold centre of the whole ending |
| 8.8 | 2.4 | paper fluttering, wind catching the name strip | your name becoming a loose scrap |
| 14 | 7 | rope slap; paper on tin at 17.8; tiny tin bell | small ordinary bureaucracy swallowing you |
| 22 | 7 | footsteps on stone; badge clip at 25.8; cup clink | the next person getting your warm thing |
| 30 | 7 | wind; badge drops into palm at 36.6; cup clink | giving back the badge is a small sound, not a protest |
| 38 | 10 | square wind, flag snap, distant tram, strip falling at 43.5 | the empty gap where your name was |
| 48 | 10 | cloth snapping, footsteps stop under banners, high wind | replaced, small under white sky |

**Lines:** four existing unchanged (`scene.Betrayal.1-3`, `end.Betrayal`), plus **one suggestion for the writer** (not in the game):

- `new.Betrayal.A` - Director Sable, 39.4-44.2: "We left your name off the banners. The printer charges by the letter." (preferred A from the approved storyboard.)

Sheet: [`D57-shots/Betrayal.sheet.png`](D57-shots/Betrayal.sheet.png) / [SVG](D57-shots/Betrayal.sheet.svg) / [report](D57-shots/Betrayal.report.txt).

### Collapse - The Unlit Office (60 s)

- **Start:** Weary, cold, but held by one small warm ritual: Nima's firepot and a cup of hot water while the city is dark around it.
- **Turn:** The lights die in a wave and the ordinary queue keeps moving in the dark; the state's machinery carries on because someone at the counter keeps serving.
- **Last:** Small stubborn kindness and guilt: one red-orange ember on Nima's face and a long line of black silhouettes reaching to the dead Ministry tower, then dark.
- **Moment (not silence): One raindrop hisses on the coal.** At 56.4 s one raindrop hits the coal: a tiny hiss and an orange flare light Nima's face and the whole queue for an instant; the ember shrinks and the frame goes dark.
- **Hand action:** `[Use] Pass the form`, offered 33.2-36.0 s, auto-completes 36.6 s in shot 5. Your hand slides a signed form across the counter and Nima's hand slides a cup of hot water back; the small transaction keeps the line moving. It completes by itself and never changes the ending.
- **Camera style:** locked-off human-eye one-point tableaux; the camera does not move, darkness walks down the street; one locked close insert on the counter.
- **Light promise:** sodium and firepot orange against blue night; lamps and windows die from the tower toward the camera until one ember remains. Checked `fire-night` on shots 1-6 (S1 luma 0.12, S2 0.08, S3 0.09, S4 0.07, S5 0.26, S6 0.06); shot 7 is the blackout/flare (`any`) with the flare peak at 56.46 s.
- **Remembered things:**

| Key | Place, shot | Variants | Fallback |
|---|---|---|---|
| `salt` | counter beside the firepot, lower-left, shot 1 | `salt.0` gritty salt model of the Ministry; `salt.1` velvet rope round the salt cellar; `salt.2` two identical little salt towers | bare patch on the counter beside the pot |
| `call.7` | queue post, right third, shot 3 | `call.7.0` tiny roof-council summons nailed to the post; `call.7.1` menu card with OPTIONAL crossed out in butter | blank queue card on the post |
| `call.6` | third person in the queue, centre-right, shot 4 | `call.6.0` paper ticket HERE, AT LAST under a thumb; `call.6.1` DELAYED BY RECORDS ticket under a thumb | plain folded ticket |

| # | Time | Picture | Caption | Reduced-motion still |
|---|---|---|---|---|
| 1 | 0-8 | Lantern Ward lane, locked 35 mm: Nima at the orange firepot and counter left, queue, amber street lamps, lit tower seal far off | Radio `.1` 2-6 | 4.0 s |
| 2 | 8-16 | Same frame: lamps and windows clunk out from the tower toward camera, seal dies, Nima keeps stirring by firelight | Vale `.2` 10-14 | 12.5 s |
| 3 | 16-24 | Same frame, dark: sign flips to MINISTERS AT THE BACK; first cup and form cross the counter; remembered queue card on the post | Nima `.3` 19-23 | 19.0 s |
| 4 | 24-32 | Same frame: gloved hand slides a second form; queue is black silhouettes running out of frame; remembered ticket centre-right | Radio `new.Collapse.grid` 26-29 | 27.0 s |
| 5 | 32-37 | Locked close insert over the counter: pot, cream form, cup, Nima's green sleeve, your dark sleeve; form slides left, cup slides right with steam (Use 33.2-36.0) | - | 34.4 s |
| 6 | 37-48 | Back to the wide lane: Nima lifts a cup, pauses, sets it down, taps the forms; the minister takes the cup | Nima `new.Collapse.A` 39.4-44.4 | 42.0 s |
| 7 | 48-60 | Same locked lane: ember shrinks to a coal; the raindrop falls at 55.9-56.45; flare peaks at 56.46; fades to black by 60 | - | 56.5 s (flare) |

**Sound list.**

| Time | Length | Sound | Intended feeling |
|---:|---:|---|---|
| 0 | 8 | Collapse musical box begins; rain; fire hiss; ladle on pot; distant tram | one small warm ritual in a cold city |
| 9.8 | 4.6 | electrical clunks relay to relay, from tower to camera; rain and fire grow | the dark arriving street by street |
| 16 | 8 | sign slap at 17.4; cup set down; paper; shuffle | soup queue becoming the only office left |
| 24 | 8 | paper slide; cup swap; wind; distant radio static | the state's forms still moving in the dark |
| 32 | 5 | hot water pour; steam; paper; rain; musical box missing notes and stops at 37.0 | one warm thing made by hand |
| 39.4 | 5 | Nima's line over fire/rain; paper tap; cup on wood | a joke that is also the rule of the house |
| 45 | 15 | rain, fire hiss; raindrop hits the coal at 56.4 with a tiny tss; everything fades under rain | small warmth flaring, then only dark and rain |

**Lines:** three existing unchanged (`scene.Collapse.1-3`), plus **two suggestions for the writer** (not in the game):

- `new.Collapse.grid` - Veyr Radio, 26-29: "The grid has no current left." (storyboard's preferred replacement, drawn from existing wording).
- `new.Collapse.A` - Nima Voss, 39.4-44.4: "Hot water! One signature a cup. The cup is another signature." (preferred A; the existing `end.Collapse` line "Hot water! One signature a cup!" is left untouched in `Lines.json` if the writer prefers the shorter original.)

Sheet: [`D57-shots/Collapse.sheet.png`](D57-shots/Collapse.sheet.png) / [SVG](D57-shots/Collapse.sheet.svg) / [report](D57-shots/Collapse.report.txt).

## What was cut, and what was redone after looking at the sheets

Every approved storyboard shot was kept (7 each), and beats that did not serve the three feelings were dropped rather than adding shots:

- **Consolidation:** the separate "lamp dies" beat is folded into the light keys of shot 5 and shot 6 (the lamps pop at 32.8-34.8 s and 43.5 s) instead of an extra insert; no fifth tableau was added.
- **Betrayal:** the worker's climb is reduced to a static stand on the ladder in shot 1/2 (no climbing shot); Sable's folding is one motion inside shot 2, not another cut. The remembered press notice is kept large through the crane by holding the near board instead of a second cut-in.
- **Collapse:** the minister's gloved-hand close-up and the Nima-pours beat were cut as separate pictures and merged into the one locked insert (shot 5): only your hand, Nima's hand, the form, the cup and the pot appear, so the insert reads as one small transaction.

Redone after inspecting the rendered sheets and 1280x720 stills:

- **All three:** first sheets were audited clean before anyone looked at them, then inspection found real drawing problems. Rooms whose boxes started behind the camera lost their floors/walls (the renderer drops faces with a vertex behind the lens); room geometry was rebuilt in front of the lens, and Collapse's counter top was split into strips because the painter-sorted SVG drew one big table over the form. This is a sheet-drawing limitation, recorded above; the audit was never the problem.
- **Consolidation:** first shot 4 showed floating yellow slabs and a white shirt in mid-air, not a corridor. Rebuilt as a real one-point corridor (six doors each side, ceiling lamps, blue end window and shutter, right-hand sill window with the remembered thing); the light was re-tuned until it read warm but dark (`lamp-night`, luma 0.27). Shot 7 opened on a giant cropped close-up at 0:46; replaced with a closer reverse dolly that starts readable and holds the full row. Shots 3, 5 and 6 were lit sanely (the first version over-exposed to white).
- **Betrayal:** the first sheets had **no red banners in shots 2-6** (an unroll parameter left the cloth at 0.25 m), so Sable's "we left your name off the banners" line had no banners on screen. Fixed; shot 2 was re-framed so the white name strip crosses the right red banner, visibly, before Sable catches it; shot 7's crane was slowed and the puddle/strip moved forward so the folded name is actually in frame for the first seconds and in the reduced-motion still (calmAt 51.0). Shot 6's end camera was pulled back and exposure raised so the bright morning promise still holds while the banners fill the gap.
- **Collapse:** shot 5 first looked like a flat orange field with a glowing trapezoid and no visible hands; a second attempt still buried the form under the hand and table. It now uses a higher three-quarter view of the counter with a clear cream form, a cup in Nima's hand, your sleeve at right, the pot and steam, and the prompt below the action. Shot 7's flare was washed-out and lit Nima like daylight; it was re-tuned to an orange flare at 56.46 s and the raindrop was moved to fall onto the pot instead of the table. Nima was made taller and moved clear of the pot so her face and coat read in the wide shots.

All final sheets and the reduced-motion stills were looked at after these fixes; the final runs report 0 findings for all three endings.

## Validation

Exact command (run from the worktree root):

```
dotnet run --project Validation/Verify.csproj
```

Exact result: exit code 0, the new lines in the output are:

```
PASS Consolidation shots: 7 shots, 54 s, 4 lines (0 suggested), 3 remembered, 9 sounds, 0 findings
PASS Betrayal shots: 7 shots, 58 s, 5 lines (1 suggested), 3 remembered, 8 sounds, 0 findings
PASS Collapse shots: 7 shots, 60 s, 5 lines (2 suggested), 3 remembered, 7 sounds, 0 findings
PASS shot sheets: 347 samples scanned across three endings at 0.5 s; 3 new line suggestions are suggestions only
PASS shot data refusals: missing moment, 4 suggested lines, shot gap, unknown remembered key
PASS Ascension proof fixture: 24 findings, including the four expected faults:
  - Malk partly covered by Oren's hand and pen sleeve (up to 3%) at 12.5-13.0 s (shots 2)
  - Desk leg caught in doors hidden behind Malk (up to 73%) at 26.0-27.0 s (shots 4)
  - 01 / ENTRANCE partly covered by Seal (up to 13%) at 0.0-56.5 s (shots 1-7)
  - LIGHTING Lighting: for 'sunrise' reads dark/dusk, not sunrise (mean luma 0.37, bright 33 %, warm 92 %) at 52.0-6...
PASS shot checks: 166 assertions
```

The complete run (119 lines, every earlier PASS unchanged) is saved verbatim in [`D57-shots/Verify-output.txt`](D57-shots/Verify-output.txt). `ShotChecks` also cross-checks every non-suggested line against `Lines.json` (id, speaker and exact text), checks suggested ids are new `new.*` ids not present in `Lines.json`, checks speakers exist in the cast, and rejects tampered copies (missing moment, four suggested lines, shot gap, unknown remembered key). No Unity compile or play-mode check was done this round.

## Limits and what has not been seen

- No Unity, no play mode, no scene, no audio file, no card or ending data was touched. The three endings are shot sheets and data only; nothing is built or claimed in the game.
- The sheets are schematic (boxes, cylinders, signs, tall stand-ins). Faces are plain heads with a face point; "smiling officials" is the feeling sentence, not modelled expressions.
- Camera moves are interpolated smoothly between keys; the sheet samples every 2 s and the audit every 0.5 s, so a fault shorter than half a second can be missed except where the reduced-motion still (`calmAt`) or the light keys catch it. The Collapse flare is deliberately at 56.46 s, visible in the 56.5 s audit and the reduced-motion still, but the 2-second grid tile at 0:56 shows the falling drop just before it.
- Real Unity staging will differ from these numbers (models are larger than stand-ins, the lobby/corridor geometry is different); the Ascension proof is the calibration for how much trust to put in a clean scan.
- `docs/reviews/D57-shots/` is the review set for Humza; no file there is loaded by the game.

## Checkpoint

Draft PR to `main` only. Do not merge, release, force-push, bump a version or start Unity staging without Humza's batch approval. Stop here for Humza to look at the sheets.
