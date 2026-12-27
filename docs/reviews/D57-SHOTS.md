# D57 rounds 7-8 - shot sheets for the other three finales

No Unity this round or before: `tools/Veyr.ps1` was not run, Unity was not opened and `UNITY-SLOT.txt` was not touched. Everything here is plain C#, JSON and SVG/PNG. Humza sees the sheets before anything is built; Claude does the Unity staging.

Branch `opencode/D57-shots` (draft PR #68, base `main`), started from `claude/D57-ascension` and merged with `origin/claude/batch-next` (merge, not rebase). Round 8 changed how the stand-ins are dressed, animated and checked, and redrew all three endings; round 7 remains in `before/`.

## Before and after

| Ending | Before (round 7) | After (round 8) |
|---|---|---|
| Consolidation | [`before/Consolidation.sheet.png`](D57-shots/before/Consolidation.sheet.png) | [`after/Consolidation.sheet.png`](D57-shots/after/Consolidation.sheet.png) |
| Betrayal | [`before/Betrayal.sheet.png`](D57-shots/before/Betrayal.sheet.png) | [`after/Betrayal.sheet.png`](D57-shots/after/Betrayal.sheet.png) |
| Collapse | [`before/Collapse.sheet.png`](D57-shots/before/Collapse.sheet.png) | [`after/Collapse.sheet.png`](D57-shots/after/Collapse.sheet.png) |

Reports: [`after/Consolidation.report.txt`](D57-shots/after/Consolidation.report.txt), [`after/Betrayal.report.txt`](D57-shots/after/Betrayal.report.txt), [`after/Collapse.report.txt`](D57-shots/after/Collapse.report.txt).

## What ShotLab is

`tools/ShotLab` is a plain C# console (no packages, no Unity). It loads the shot file, draws a 16:9 sheet (picture every 2 s, time + line underneath, black bars, caption strip, speaker picture, Use prompt, header copy, reduced-motion still per shot) and audits the same numbers at 0.5 s with a 480x270 software z-buffer reported in 1280x720 pixels. `Assets/DepartmentOfOrder/Core/Shots.cs` holds the loading, validation, interpolation, cast, faces, hands, projection, shading, z-buffer analysis, light readouts and face checks; the console only writes SVG/report. `--frames` writes 1280x720 frames for close inspection; PNG copies were made with Chrome headless and are not a dependency.

```
dotnet run --project tools/ShotLab -- <shots.json> <outDir> [--only EndingId] [--frames] [--step 0.5]
```

## Part A - better stand-ins

**Real cast numbers taken from the game's character code.** One table in `Core/Shots.cs` (`ShotCast`), so the data file stores no person measurements; actors in JSON only say who, where, mood and task.

| Who | Source in game | Height (top of hair/hat) | Width | Main coat / skin / hair | Outline mark |
|---|---|---:|---:|---|---|
| Sable | `Editor/Tailor.cs` style 11 (Coal coat, red sash, round belly, three brass buttons, Stone hair and moustache) | 1.85 m (hair top 1.832) | 0.58 m (belly part 0.54) | coat `27323a`, skin `bb8061`, hair `747c80` | white hair + moustache, red diagonal sash, round belly |
| Malk | `Editor/CharacterHeads.cs`, `CounterUniforms.cs` Cardigan, `World/Expression.cs` Portrait.Malk (head pivot 1.513, crown +0.146 = 1.659), Tailor style 0 | 1.69 m | 0.50 m (cardigan half-width 0.207) | coat `193448` cardigan, skin `ecaa79`, hair `9dada8` | shortest, stooped grey side hair, round brass spectacles, grey moustache, cream bow tie, pinned carbon slips |
| Vale | `Editor/CharacterHeads.cs` Chignon, `CounterUniforms.cs` Jacket (head pivot 1.710, crown +0.156 = 1.866, chignon to ~1.95), Tailor style 1 | 1.96 m | 0.55 m (jacket half-width 0.256) | jacket `8b1823`, ink skirt `171325`, skin `b96643`, hair `171325` | tallest, black chignon with brass pen, red jacket over ink skirt, brass brooch |
| Nima Voss | `Editor/Tailor.cs` style 6 (green coat, paper apron, ochre tied kerchief over grey curls, red pocket, brass ladle, top 1.870) | 1.87 m | 0.52 m (apron width 0.381) | coat `42675b`, skin `bb8061`, kerchief `ce893b`, apron `d6cbb1`, hair `747c80` | ochre kerchief and knot, white apron bib and skirt, green coat |

New clerk is a citizen extra in a dark coat (`27323a`), 1.78 m; workers, the passer-by, ministers and queue extras use the same body with smaller trait overrides (coat, hat, height). No stand-in reuses another's coat and hair pair.

**Faces with moods over time.** Every actor carries eyes (sclera, iris, pupil, glint, lid line), brows, nose, mouth (closed ribbon or open with teeth), hair/hat, plus Sable/Malk moustaches and Malk's spectacles. Moods come from the game's own `Expression` list and are keyed in time: `Neutral`, `Smug`, `Delighted`, `Alarmed`, `Sulking`, `Suspicious`, `Exhausted`. `look` keys turn the pupils (and tilt the face feel) without moving the body; `talk` opens the mouth while a line plays. Examples: Sable is Smug and looking up at the cloth while he catches the strip (never at you); Malk looks down at his cup and palm; Nima is Delighted serving, Alarmed when the lamps die, Exhausted by 48 s, Alarmed then Delighted in the flare.

**Hands and necks.** `hand` things are a palm, four fingers and a thumb with poses `open`, `grip`, `pinch`, `flat`, `point`, `hold`, in a front plane or flat in an overhead plane, with a sleeve/cuff colour. They replace the old hand blocks in Consolidation shots 2, 3 and 5, Betrayal shots 2, 3, 4 and 5, and Collapse shots 1, 3, 4, 5, 6 and 7. Every standing person now has a neck box, collar, sleeves with small palms/fingers and boots; the floating invoice man in round-7 Betrayal shot 5 is now a full torso with head and two hand things holding the paper at its edges.

**Checks added (all in `Core/Shots.cs`, exercised by `Validation/ShotChecks.cs`).**
- Every shot either lists required faces or states a wide-shot reason (minimum 12 characters). The 25 required face checks sit at the moment that counts: Consolidation S1 (smiles) and S3, S6, S7 (three officials each); Betrayal S2, S3 (Sable), S4 (Malk, new clerk), S5 (Malk), S6 (Sable, Malk); Collapse S1, S2, S3, S4, S6, S7 (Nima). The 6 opt-outs are the inserts and back-turned/place shots, each with its reason printed in the report and on the sheet.
- A required face must be at least **70 px high at 1280x720** at that moment (not the 0.5 s grid), be visible (under 16% hidden/covered), not sit under the caption strip/speaker/picture/Use prompt/top/bottom bar, and be lit enough to read: mean luma of the face sample at least 0.16 and at least 50% of its pixels above 0.10. The report prints height, luma and lit % for every required face.
- Old checks stay: hidden/cut/covered signs, remembered objects, watch props, lighting promise (sunrise, morning-sun, lamp-night, fire-night, blackout). A name strip marked `role:name` must also carry lettering at least 14 px high at every sample it is on screen; this is how Betrayal's ACTING CLERK strip is held to being readable as it hangs, falls and lies in the puddle.
- Human beats: every ending carries timed small-human actions; validation refuses any gap longer than 5 s from 0 to the end (99 beats across the three endings).

## Part B - the endings after redraw

All approved order of events, line times, lengths, remembered places and the player's action are kept. The three suggested lines are unchanged and remain document suggestions only.

### Consolidation - Three Keys, One Lock (54 s)

- **Start:** Smug, orderly control: everyone has a share and a rule, and the room is yours.
- **Turn:** A small mechanical click you cannot undo: every share has become a bar on the same door.
- **Last:** Shut in together - three smiling officials, one locked door, four keys, and no way for anyone to be first out.
- **Player side (decided):** the player is in the **corridor**, on the same side as the three officials, facing the Records Office door. The lock plate is on the corridor face; shot 3 shows the three officials standing on the corridor floor beside that face, the red seal and corridor lamps around them, and your sleeve entering from the corridor foreground to turn the third key. Shots 6 and 7 stay on that side with the locked door behind the three of them.
- **Moment (not silence): Four locks, one turn.** Three keys are turned; Vale's small fourth key turns at 43.6 with a fourth clunk and every corridor lamp dies while the red seal stays lit. The door still does not open.
- **Hand action:** `[Use] Turn the key`, 17.2-20.0 s, auto 20.2 s in shot 3; your own hand turns the third key; no effect on the ending.
- **Camera / light:** centred symmetric tableaux; reverse dolly, one overhead insert, one corridor that closes in, two close three-shots. Amber lamps against blue night, then one red seal.
- **Remembered:** `desk` (shot 1, left of keys; `key.0` ring of commemorative keys / `key.1` wax impression in saucer with candle stub / paperclip); `plate` (shot 3, door plate above the lock on the corridor side; `plate.0`-`plate.2` / blank plate); `rent` (shot 4, right-hand corridor window sill that rides in with the wall; `rent.0`-`rent.2` / bare sill).
- **Lines:** existing `scene.Consolidation.1-3` and `end.Consolidation` unchanged. No new line suggested.

| # | Time | What happens now | Face check / wide |
|---|---|---|---|
| 1 | 0-7 | **Starts close on three smiles** (Vale Smug, Malk Delighted, Sable Smug) over the desk, then a slow reverse dolly to the whole desk: keys, lamp, remembered desk thing, the three faces shrinking to dots | Vale, Malk, Sable @1.0 s |
| 2 | 7-14 | Overhead insert: three open hands hover, close on three upright keys (8.5 s) and draw them back leaving three dark key-shaped gaps; Malk lifts his key at 12 s | wide reason: no face in frame |
| 3 | 14-22 | Corridor side of the door: Vale's, Malk's and Sable's sleeves feed three keys into the corridor-face plate; your cuff and hand reach in (17.15), grip the third key and turn it at 19.4-20.0; latch drops 20.2 | Vale, Sable, Malk @18.4 s |
| 4 | 22-30 | One-point corridor: six doors per side slam near to far; walls slide inward and ceiling comes down; the three backs press together; corridor lamps die, shutter covers the blue end window, red seal left | wide reason: backs and closing corridor |
| 5 | 30-36 | Close insert: three hands frame and close on the three gold key heads (31.15-32.2); lamps die 32.8-34.0, red seal stays | wide reason: no face in frame |
| 6 | 36-46 | Locked door: Sable tests the handle; Vale lifts the fourth key on its red ribbon (38.2-39.2), says the line, turns it at 43.6; lamps die 44.8-45.4 | Vale, Malk, Sable @40.4 s |
| 7 | 46-54 | **Tight last picture:** three pleased faces shoulder to shoulder fill the frame under one red seal, slow push-in, dark walls pressed to the edges | Sable, Malk, Vale @50.5 s |

**Sound list (unchanged times, 9 cues).** 0+6 cue starts, clock, dry paper (a tidy machine beginning to count); 8+3 key scrapes, drawer pulls, Oren's sniff (small hands taking their shares); 15+1.8 three keys enter, three clicks at different pitches (each share becoming a lock); 20.2+0.5 third latch, heavy deadbolt thunk (your own hand shutting the way out); 22.7+4.2 door wave near to far, shutter rattles down (the corridor closing in like a fist); 30+5 keys run on, mechanical tick at 36.0 (the machine finishing its work); 39.4+5 Vale's line, thin corridor tone (dry company in a shrinking room); 43.6+1 fourth key turns, one louder clunk, lamps pop off (the extra lock, and the room going small); 46+8 clock, rain on the far window, one last far click at 52.5 (everyone shut in, nothing left to do).

**Two-second reading (one picture per shot, felt / thought):**
- S1: warm, smug, cosy power - "they are pleased with themselves and they are in charge of me."
- S2: clean, almost a board game - "three hands take three keys and leave three holes in the form."
- S3: crowded and a little too warm; the hand on the plate is clearly mine on the same floor as them - "they have just made me lock my own door."
- S4: the walls and doors are the actor; the huddle of backs gets smaller and darker - "there is less corridor every second."
- S5: hard, bright keys and three sleeves squeezing in - "nobody is going to let go."
- S6: mock-friendly company with a key held up like a sweet - "Vale is enjoying this more than the others."
- S7: three huge smiling faces and red light, no escape route in the picture - "we are all shut in and they think it is funny."

### Betrayal - An Acting Appointment (58 s)

- **Start:** Public, ceremonial pride: the banners are going up for you and the square is watching.
- **Turn:** A small cold click: your name is unclipped from a giant banner while nobody even looks up.
- **Last:** Tiny and replaced - white morning sun on the empty gap between two red banners, your folded name in a puddle, a new clerk already standing in your place.
- **Name wording:** the strip uses the game's own wording for the player's post: **ACTING / CLERK** (`VACANCY. Acting clerk required.`; the Ascension stamp `ACTING CLERK`; `Sign in as acting clerk`). It is readable hanging in shot 1, crossing the right red banner as it falls in shot 2, folded above the tin in shot 3 and lying in the puddle in shot 7; the new blank strip stays blank.
- **Moment (not silence): The name comes off.** Clip ping at 8.2 s; the cream strip flutters across the giant right red banner through hard sun; Sable catches it without looking, eyes on the cloth. The stitched rectangle on the right banner stays blank.
- **Hand action:** `[Use] Hand over the badge`, 33.2-36.0 s, auto 36.6 s, shot 5; no effect on the ending.
- **Camera / light:** long-lens exteriors only; lateral slides/tracks, tall verticals, one hold low on the name then a slow crane. Hard white-gold sun, saturated red cloth, long blue shadows on wet paving, pale sunlit stone, white morning sky. Every shot is checked `morning-sun` (luma 0.45-0.66, bright 50-85%).
- **Not looking at you:** Sable's look keys keep his pupils up on the banners in shots 2 and 6 and on the tin/banner in shot 3; Malk's look keys keep his eyes down on the badge, his palm and the cup under his arm; the clerk and the passer-by look at the badge and the INVOICE. No named character in the ending looks into the camera.
- **Remembered:** `tin` (shot 3, brass collection tin lower right; `key.0` keys in tin / `key.1` wax impression and candle end / blank slip); `call` (shot 5, big INVOICE in the passer-by's hands at right; `call.5.0` / `call.5.1` / plain folded newspaper); `press` (shot 7, bulletin board notice at right; `press.0` / `press.1` / blank notice).
- **Lines:** existing four unchanged; one suggestion `new.Betrayal.A` (Sable, 39.4-44.2): "We left your name off the banners. The printer charges by the letter."

| # | Time | What happens now | Face check / wide |
|---|---|---|---|
| 1 | 0-7 | Celebration facade: gold rosettes, pale stone, two workers' backs on ladders unroll two tall red banners; the cream ACTING CLERK strip hangs plainly in the gap; lateral slide | wide reason: facade/banners going up, strip in the gap |
| 2 | 7-14 | Long vertical: worker unclips the strip (8.2); it flutters across the right red banner (readable) into Sable's raised hand at 10.35; he folds it, eyes up on the cloth | Sable @9.4 s (95 px) |
| 3 | 14-22 | Sable, large at left, turns a blank new strip in one hand; lifts your folded ACTING CLERK strip over the brass tin and drops it at 17.4; says the line 17-20, eyes sliding up to the banners | Sable @18.0 s (152 px) |
| 4 | 22-30 | Long lens track: Malk, cup under his arm, lifts the warm badge to the new clerk's dark coat and clips it at 25.8; the clerk straightens, chin up; Malk's eyes go back to the cup | Malk @26.0 s (133 px), New clerk @26.0 s (116 px) |
| 5 | 30-38 | Locked chest-height close: your hand holds your warm CLERK badge out at left; Malk's open palm waits in the centre, eyes down; badge drops at 36.6 and is tucked beside the cup; a passer-by reads a big INVOICE at right; the new clerk leaves left | Malk @35.0 s (146 px) |
| 6 | 38-48 | Under two red banners: blank stitched panel on the right cloth, dark doorway, white sky; Sable says the line looking up, never at you; Malk lets the folded strip fall at 43.5; the new clerk walks into the gap and turns his back | Sable @40.5 s (93 px), Malk @40.5 s (93 px) |
| 7 | 48-58 | **Hold on the name first:** 48-52 s locked low on the puddle with ACTING CLERK readable, new clerk's shoes stopping between the banners, corrected ward notice at right; from 52.0 cranes up the red cloth to tower and white sky | wide reason: puddle/name/banners, new clerk is a back |

**Sound list (8 cues).** 0+6 Betrayal cue (lone muted trumpet and bass), rope creak, banner snaps (public ceremony, a little too bright); 8.2+0.5 one tiny metallic clip ping (the cold centre of the whole ending); 8.8+2.4 paper fluttering in wind (your name becoming a loose scrap); 14+7 rope slap, paper on tin at 17.8, tiny tin bell (small ordinary bureaucracy swallowing you); 22+7 footsteps on stone, badge clip at 25.8, cup clink (the next person getting your warm thing); 30+7 wind, badge drops into palm at 36.6, cup clink (giving back the badge is a small sound, not a protest); 38+10 square wind, flag snap, distant tram, strip falling at 43.5 (the empty gap where your name was); 48+10 cloth snapping, footsteps stop, high wind (replaced, small under white sky).

**Two-second reading:**
- S1: bright red and gold, busy with ladders - "this is a celebration, and my post is hanging in the gap."
- S2: still, vertical, Sable small under the cloth with his eyes up while the white card crosses the red - "he caught it and did not even look at me."
- S3: a big portrait with a bright tin at the corner and a card going in - "he is throwing my name away like a receipt."
- S4: two men in hard sun, one adjusting the other's badge, cup under an arm - "the new man is already being dressed for my desk."
- S5: close and awkward: my hand, his palm, his eyes down, a huge INVOICE - "he wants the badge and the cup; nobody here sees me."
- S6: tall red banners either side, a blank label on the cloth, two people far away under it - "the space where my name should be is the only clean thing in the picture."
- S7: low blue puddle with the cream name card in it, then rising red cloth and white sky - "my name is in a puddle and the ceremony is still going on above it."

### Collapse - The Unlit Office (60 s)

- **Start:** Weary, cold, but held by one small warm ritual: Nima's firepot and a cup of hot water while the city is dark around it.
- **Turn:** The lights die in a wave and the ordinary queue keeps moving in the dark; the state's machinery carries on because someone at the counter keeps serving.
- **Last:** Small stubborn kindness and guilt: one red-orange ember on Nima's face and a long line of black silhouettes reaching to the dead Ministry tower, then dark.
- **Camera nearer, still locked:** one close frame for shots 1-4, 6 and 7: camera at (0.06, 1.60, -2.65), 42 mm, aiming down the lane. Nima is 93 px tall in face inside a dark lane, always lit by the fire (face luma 0.40-0.44 in the dark beats). Shots 2-4 and 6 do not move by a pixel.
- **Queue:** ten back-turned figures (caps, scarves, bowlers, different heights/coats) with a thin blue rain rim on the head, shoulders and skirt of each coat; they read as people and shrink toward the tower.
- **Human beats every 4-5 s (99 across the three endings):** Nima ladles, pours, shifts weight, wipes her hands; lights die and she looks up sharply, then bends back; she flips the counter sign, sets down a cup, calls the queue; two ministers join the rear; the gloved hand slides a form, a cup is swapped, the third person lifts a ticket; in the insert fingers push the form and hands meet at the cup; Nima lifts the cup, pauses, sets it down, taps the forms, nods; in the last shot she stirs the coal, pulls her kerchief, looks down at the drop, flares, smiles, fades.
- **Moment (not silence): One raindrop hisses on the coal.** The drop falls 55.3-55.8 and hits at 55.8; from 55.8 to 56.9 (about a second) a warm orange flare lights Nima's startled, then smiling face and the whole queue behind her; the light shrinks and the frame fades to black by 59.5. The 0:56 tile, the 56.1 s reduced-motion still and the 56.1 s face check all catch it.
- **Hand action:** `[Use] Pass the form`, 33.2-36.0 s, auto 36.6 s, shot 5.
- **Remembered:** `salt` (shot 1, cream salt Ministry beside the pot; `salt.0`-`salt.2` / bare patch); `call.7` (shot 3, ROOF COUNCIL SUMMONS card on queue post right; `call.7.0` / `call.7.1` / blank card); `call.6` (shot 4, HERE, AT LAST ticket raised and lowered at right; `call.6.0` / `call.6.1` / plain ticket).
- **Lines:** existing three unchanged; two suggestions `new.Collapse.grid` (Radio, 26-29: "The grid has no current left.") and `new.Collapse.A` (Nima, 39.4-44.4: "Hot water! One signature a cup. The cup is another signature.").

| # | Time | What happens now | Face check / wide |
|---|---|---|---|
| 1 | 0-8 | Locked close lane, lamps and windows lit, tower seal; Nima ladles and pours, cup set down; salt Ministry on counter; queue backs in blue rim | Nima @4.0 s (93 px) |
| 2 | 8-16 | Same frame: lamps and windows die from far to near (9.3-12.8), seal dies 12.6; Nima looks up alarmed, bends back to fire; queue hunches | Nima @12.6 s (93 px) |
| 3 | 16-24 | Same frame: Nima flips sign to MINISTERS AT THE BACK (17.4), first cup taken, queue card on post at right; two ministers join the rear | Nima @19.0 s (93 px) |
| 4 | 24-32 | Same frame: gloved hand slides second form, cup swapped; third person lifts HERE, AT LAST ticket (25-27.4) and lowers it; ticket clear at right; queue runs into black | Nima @27.2 s (93 px) |
| 5 | 32-37 | Locked counter insert: your flat hand pushes the cream form left, Nima's green-sleeved hand brings the cup right, steam from pot and cup, fingers meet at the cup; [Use] Pass the form | wide reason: hands/form/cup insert |
| 6 | 37-48 | Same wide: Nima lifts cup, pauses (39.2-40.3), sets it down and taps forms, says the joke with a tired smile; front customer takes the cup | Nima @42.4 s (93 px) |
| 7 | 48-60 | Same wide: Nima stirs coal; raindrop falls 55.3-55.8; orange flare 55.8-56.9 lights Nima and the whole queue; flare dies, frame goes black by ~59.5 | Nima @56.1 s (93 px, luma 0.54) |

**Sound list (7 cues).** 0+8 musical box begins; rain, fire hiss, ladle on pot, distant tram (one small warm ritual in a cold city); 9.3+4.6 electrical clunks relay to relay, far to near, rain and fire grow (the dark arriving street by street); 16+8 sign slap at 17.4, cup down, paper, shuffle, two ministers' wet shoes (soup queue becoming the only office left); 24+8 paper slide, cup swap, wind, distant radio static (the state's forms still moving in the dark); 32+5 hot water pour, steam, paper, rain, musical box missing notes and stops at 37.0 (one warm thing made by hand); 39.4+5 Nima's line over fire and rain, paper tap, cup on wood (a joke that is also the rule of the house); 45+15 rain, fire hiss, raindrop hits the coal at 55.8 with a tiny tss and a soft flare, everything fades under rain (small warmth flaring, then only dark and rain).

**Two-second reading:**
- S1: a big orange warm face in a dark street, people waiting with blue edges - "Nima is the only warm thing here and the line is already long."
- S2: the same picture losing its lamps until only her face is left - "the dark is walking toward us and she has to keep working."
- S3: sign swapped, cup taken, backs of heads with blue shoulders - "the queue is now the only office still open."
- S4: dark bodies at right, a gloved hand and a white ticket held up - "the forms still move and someone in line is holding proof."
- S5: hands and paper on a brown counter, steam, a cup arriving - "it is just one small exchange, and it is the whole system now."
- S6: Nima holding a cup, queue close, her face tired but smiling - "she is making a joke because otherwise it is unbearable."
- S7: the same dark frame, then orange light on Nima and the whole row of shoulders for a second, then black - "something tiny and warm happened, and then it was gone."

## Part C - ready to build

**`Shots.json` is now compact.** Went from 676,879 bytes / 24,582 lines (round 7) to **123,481 bytes / 1 line**, under the 200 KB limit, with nothing lost. What changed: the 12 endings' worth of repeated room geometry is stored once per named set and referenced by shots; real character numbers live once in `Core/Shots.cs` (`ShotCast`) instead of on every actor; people, hands and faces are derived from a few fields; default/zero properties are omitted by a compact schema (`t,n,c,p,s,k,...`), with camera, light, actor, line and sound records as short numeric arrays; `Shots.Load` expands the compact file into the same `ShotBook` used by validation and drawing. Round-7 files still load through the legacy path. The file is a single line, so review it through the generated reports and this document rather than by eye; the loader is in `Core/Shots.cs` and the checked-in file is generated from the same numbers the reports quote.

**What Claude must build in Unity (use existing assets first):**

| Ending | Existing to use | New to build / stage | Riskiest shot |
|---|---|---|---|
| Consolidation | Sable, Malk, Vale models (after real cast traits), Records office desk, lamp, night window, corridor set, key and lock props, brass plate, red seal, doors, lift/sconce light rig | Corridor-face lock plate with three keyholes + spare; four-key turn; hand/sleeve poses for three insert hands and your turn-the-key hand; corridor walls/ceiling able to slide/narrow 6.2 s; 12 slamming doors; shutter; corridor lamp wave; tight three-shot red lighting | **Shot 4** (closing corridor): shrinking walls plus 12 timed door slams plus lamp wave has to read as space closing in, not a glitch, and shot 3's corridor-side staging must already have established the same geography |
| Betrayal | Sable, Malk, new clerk (dark citizen coat), workers on ladders, Archive square facade, steps, brass badge, spare cup, tin/collection prop, notice board, banner cloth | Two tall red banners with unroll, gold hems/poles and blank stitched panel; big cream ACTING CLERK strips (hanging 0.86x1.55 m, falling, folded, puddle 1.45x0.46 m); red rosettes/sunlit facade dressing; long shadows; hand props (Sable catch/fold/drop, Malk clip/cup/open palm, your badge hand, passer-by invoice); look-at targets so named cast never face camera | **Shot 2** (strip unclips, crosses the banner, caught without looking): timing the readable strip through sun, eyes held up, and a hand catch that does not look like a magnet |
| Collapse | Nima Voss (kerchief/apron), citizen extras for queue/ministers/passer, Lantern Ward lane, firepot, counter, cups, pot, forms, badges, street lamps/windows, tower, Nima's existing service gestures | Counter sign flip; queue of 10 back-flagged actors with a blue rain rim shader and staged huddles; gloved hand/form/cup swap props; hand poses for the close insert; the 55.8 s raindrop hit and ~1.1 s orange flare; fade to black by 59.5; Nima's kerchief pull and coal stir | **Shot 5** close insert: making the form, cup, two hands and steam read at a glance in the dark, and **shot 7** flare (one second must register without looking like a lighting bug) |

**What Claude should fix in Unity for Ascension:** the four proof faults still stand: hand/pen sleeve over Malk's chin (shot 2), caught desk leg hidden behind Malk/counter/lift (shot 4), seal covering 01 / ENTRANCE (shots 1-7), shot 7 dusk not sunrise.

## Ascension comparison (proof kept first)

`tools/ShotLab/Ascension.shots.json` is still the round-7 fixture generated from the round-6 Stage numbers (legacy v1 shape). With the round-8 renderer and clipped-polygon rasterizer it reports **26 findings** (was 24), still including all four real faults:

```
! Malk partly covered by Oren's hand and pen sleeve (up to 3%) at 12.5-13.0 s (shots 2)
! Desk leg caught in doors hidden behind Malk (up to 74%) at 26.5 s (shot 4)
! 01 / ENTRANCE partly covered by Seal (up to 13%) at 0.0-56.5 s (shots 1-7)
! LIGHTING Lighting: for 'sunrise' reads dark/dusk, not sunrise (mean luma 0.38, bright 39 %, warm 90 %) at 52.0-62.0 s (shots 7)
```

![Ascension comparison](D57-shots/Ascension-comparison.png)

The two extra findings versus round 7 are the simplified fixture's own: the remembered tray thing now shows 5% covered by the warm badge (the rasterizer now clips polygons correctly instead of dropping faces with a vertex behind the lens), and the leg/lift cover percentages moved slightly. Real Evidence-720 stills stay in `D57-shots/Ascension-evidence/`; proof sheet and full report are `D57-shots/Ascension-proof.sheet.png` and `Ascension-proof.report.txt`.

## Validation

Command (worktree root): `dotnet run --project Validation/Verify.csproj`

Result: **exit code 0**; full 121-line log in [`D57-shots/after/Verify-output.txt`](D57-shots/after/Verify-output.txt). New lines:

```
PASS Consolidation shots: 7 shots, 54 s, 4 lines (0 suggested), 3 remembered, 9 sounds, 0 findings
PASS Betrayal shots: 7 shots, 58 s, 5 lines (1 suggested), 3 remembered, 8 sounds, 0 findings
PASS Collapse shots: 7 shots, 60 s, 5 lines (2 suggested), 3 remembered, 7 sounds, 0 findings
PASS shot sheets: 347 samples scanned at 0.5 s, 25 required faces checked at the moment that counts (70 px and lit), 6 wide opt-outs with reasons, 99 human beats (max gap 5 s); 3 new line suggestions
PASS shot data refusals: missing moment, 4 suggested lines, shot gap, unknown remembered key, no face check or wide reason, thin wide reason, 14 s without a human beat
PASS Ascension proof fixture: 26 findings, including the four expected faults:
  - Malk partly covered by Oren's hand and pen sleeve (up to 3%) at 12.5-13.0 s (shots 2)
  - Desk leg caught in doors hidden behind Malk (up to 74%) at 26.5 s (shot 4)
  - 01 / ENTRANCE partly covered by Seal (up to 13%) at 0.0-56.5 s (shots 1-7)
  - LIGHTING Lighting: for 'sunrise' reads dark/dusk, not sunrise (mean luma 0.38, bright 39%, warm 90%) at 52.0-62....
PASS shot checks: 317 assertions; Shots.json 123481 bytes (budget 204800); 4 readable ACTING CLERK strips in Betrayal
```

Earlier PASS lines are unchanged. `ShotChecks` now also enforces the 200 KB budget, the cast traits against the code table, face/wide reason exclusivity per shot, the 5 s human-beat gap, the three strip appearances, fixed cameras for Collapse's wide shots and the overhead insert, and repeats the Ascension proof.

## Limits and what has not been seen

- No Unity run, no play mode, no audio files, no cards, scenes or existing lines touched. The endings are still sheets and data only; nothing in the build uses them yet.
- Sheets are schematic (boxes, cylinders, flat billboard faces, stand-ins with true cast dimensions). Expressions are drawn signs (arcs/eyebrows/lips), not skeletal animation or blinks. Mood changes are instant at their keys; the real Unity models will animate but may not match these faces.
- The audit samples every 0.5 s and checks required faces only at their declared moment; a fault between samples or outside that moment can be missed. The sheet's SVG draw is painter-sorted by face centroid while the audit uses a true z-buffer; big flat boxes are deliberately split into bays (corridor walls, floors, counters) so drawing order follows depth. Eye inspection caught and fixed several mismatches, but the SVG is an illustration, not a render.
- Collapse's flare lasts about 1.1 s, so the 2-second sheet only catches it at 0:56 and the reduced-motion still at 56.1; the other tiles at 0:58/0:59 show its aftermath.
- The compact file is minified; diff review of numbers is done from the generator/reports, not the one-line JSON.

## Checkpoint

Draft PR #68 only. Do not merge, release, force-push, bump a version, download, buy assets or use AI art. Stop for Humza to approve the three after sheets; then Claude stages them in Unity and fixes the four Ascension faults.
