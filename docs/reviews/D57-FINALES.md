# D57 - Four finales: storyboards and the record

Writing and logic half only. Nobody has staged these in Unity; Humza approves the storyboards before any staging. Existing lines are named by their `Lines.json` id. **New lines, props and camera positions are listed under each board so nothing is pretended to exist.** All people, places and objects are from the game except the few clearly listed extras. Music cues and lengths are from `docs/SCORE.md`; each cue starts at 0:00 (`Music.cs` starts ending cues from the top).

---

## Ascension - The Long Appointment

**Place:** ground-floor lobby, check-in grille, then the wet Ministry steps. **Camera language:** behind-the-grille POV and brass-bar framing, two slow push-ins, the opening scene reversed. **Light:** cold blue predawn through frosted glass, warming to amber desk lamp and red seal. **Music:** `Ascension`, 42 s anthem that goes up a key (0:00-0:42); ambient lobby/rain after. **Total: 62 s.** **Object / city change:** Sable's brass badge crosses the grille to you; the warm badge and spare cup cross back to Sable; dawn opens the Ministry and a new queue forms on the steps. **Last image:** the long wet queue reflected in the steps under the red seal while Sable, small behind the grille, takes the first form.

| Time (s) | Place and who | What physically happens | Camera | Light | Sound | Words |
|---:|---|---|---|---|---|---|
| 0-8 | Archive square, Ministry steps. Sable alone. | Rain stops. The red seal above the doors flickers on and reflects in the puddles. Sable climbs the steps with a brass badge in one bare hand. | Low wide exterior, slow push toward the doors. | Blue predawn; red seal; wet gold steps. | `Ascension` starts at 0:00; last rain; footsteps. | Radio `scene.Ascension.1` (0:02-0:06): "All rise for the Director. Those already standing should rise further." |
| 8-16 | Lobby, behind the check-in grille. You (POV), Sable outside, Oren Malk beside you. | Sable sets the brass badge in the grille tray. Oren turns the ledger to you and offers a pen. | Locked grille-framed close, 46 mm, slow push through the bars. | Amber lamp on the counter; blue dawn behind Sable. | Cue; badge scrape on brass; Oren's gulp. | Sable `end.Ascension` (0:11-0:14): "Good morning, Director. Where do I sign?" |
| 16-25 | Counter insert, same lobby. Your hands, Oren Malk, Sable's hand. | You sign; Oren stamps ACTING CLERK across the old DIRECTOR line. You slide the warm badge out; Sable's thumb closes over the warm patch. | Top-down locked insert, tilting up 15 degrees. | Amber lamp; red ink. | Cue; stamp thud; pen scratch. | - |
| 25-34 | Lobby, lift doors. Sable (now wearing the badge), Oren Malk, you POV. | Sable backs his old desk into the lift. It fills the cabin; one leg catches the closing doors before they shut on it. | Static 62 mm from the counter; lift framed between the grille bars. | Amber lift interior; red floor indicator. | Cue; desk scrape; lift bell. | Sable `scene.Ascension.2` (0:28-0:32): "They've moved my desk into the lift. It's very well connected." |
| 34-42 | Grille and frosted entrance doors. Vale crosses with a clipboard; a new applicant (citizen extra) waits outside. | Oren opens a fresh ledger to page one. The outsider lifts a brass badge to the glass. The lift indicator climbs. | Locked POV; rack focus from lift to the frosted doors. | Amber lamp warms; full dawn outside; red seal. | Cue reaches the key change and ends at 0:42; door rattle. | Vale `scene.Ascension.3` (0:37-0:41): "Day eleven. There's someone at the grille who says the badge is theirs." |
| 42-52 | Grille counter. Sable, Oren Malk, you POV. | No music. Sable leans in; silence 3 s. He taps the warm badge, then holds out his hand. You slide the spare cup through the grille; Sable takes it and the first form. | Locked grille close, 46 mm; no move. | Amber lamp; blue dawn at his back. | Lobby hum, rain; silence 0:42-0:45. | **Preferred A** (0:45-0:50) - see the jokes below. |
| 52-62 | Ministry steps, outside. New queue of citizen extras; Sable small behind the grille. | A clerk pastes the new morning notice over the bulletin. The queue shuffles forward on the wet steps. Camera pulls back out through the bars, past the seal, into the square. | Slow reverse dolly through the grille and doors to a wide low exterior. | Full amber sunrise; red seal and long queue. | Ambient rain, paper, feet; no music. | Radio (new, 0:56-1:00): "Applications are open early. The chair is occupied. Bring a pen." |

**Remembered things on screen.** Three places, each always matched from a saved choice (so every full campaign shows three remembered things in this ending); data is `Finale.Stage(...)` from `Finales.json`.

| Place and frame | Shot, position, time | Chosen by saved choice | If nothing matches |
|---|---|---|---|
| Grille tray, lower left | Shot 2; left edge of tray, lower-left foreground; 8 s | `copy.0` a thick promotion file with a carbon sheet sticking out; `copy.1` a carbon copy carrying two signatures | Plain brass tray with a blank form |
| Wall beside the lift, right third | Shot 4; right third, on the wall beside the lift; 9 s | `chair.0` a new brass door plate polished to read DIRECTOR; `chair.1` Vale's fern in a brass pot on the lift ledge; `chair.2` a small sign reading ADVANCE FARES ONLY | Plain coat hook with no coat |
| Third person in the wet-steps queue | Shot 7; lower-left third, third from the front; 6 s | `call.3.0` a long blank audit ticket held to the chest; `call.3.1` a March ticket with a birthday overprint held up to the rain | Plain folded queue ticket |

**Last joke, with silence before it.** Silence 0:42-0:45. Three new versions; none reuses the desk/lift line.

- **A (preferred):** Sable: "And the biscuits?" Oren: "The tin's for the Director. You'll be buying them now." (Pays off the daily two-credit biscuit tin.)
- **B:** Sable, holding the warm badge: "It's warm." Oren: "The chair is warmer. You've got the badge." (Pays off the warm badge and Venn's warm chair.)
- **C:** Sable: "Do they rise for me now?" Oren: "They rise for the chair. You're allowed to stand near it." (Pays off Radio's "All rise for the Director" and the chair.)

**New to build:** interior camera position behind the grille; desk-in-lift pose (existing desk and lift); badge close-up and warm patch; spare cup and grille tray; citizen extras for the steps queue; stage props: thick promotion file/carbon sheet, extra signed carbon, brass DIRECTOR plate, potted fern, ADVANCE FARES ONLY sign, blank audit ticket, overprinted March ticket; new line Radio "Applications are open early. The chair is occupied. Bring a pen."; new shots use existing Sable, Vale and Malk models.

---

## Consolidation - Three Keys, One Lock

**Place:** Records office, desk 04, and its corridor, at night. **Camera language:** centred, symmetrical tableaux; slow reverse dollies and locked overhead inserts (a cabinet portrait that keeps widening). **Light:** warm amber desk and corridor lamps, blue night at the window, hard red seal. **Music:** `Consolidation`, 36 s machine music (0:00-0:36); clock and rain after. **Total: 54 s.** **Object / city change:** three brass keys leave your desk and enter three hands, then three keyholes; every door down the Records corridor locks and the street shutters visible through the window drop in time. **Last image:** the corridor receding from the triple-locked office door, three officials framed against it, each holding a key in a closed fist.

| Time (s) | Place and who | What physically happens | Camera | Light | Sound | Words |
|---:|---|---|---|---|---|---|
| 0-7 | Records office desk. You (POV at the desk), Vale, Sable, Oren Malk. | Under one lamp, your hands lay out three brass keys on a blank form. Three hands from three sides close on them. | Centred wide, slow reverse dolly from the desk. | One amber desk lamp; dark office; blue night window. | `Consolidation` starts at 0:00; paper; clock. | Radio `scene.Consolidation.1` (0:01-0:05): "The council will sit. Nobody may be the first to leave." |
| 7-14 | Desk insert. Vale, Sable, Oren Malk hands. | Each hand draws one key away, leaving three key-shaped gaps on the form. Oren holds his key up to the lamp. | Locked overhead insert, 50 mm. | Lamp circle; hard shadows of hands. | Cue; key scrape; Oren's sniff. | Oren `scene.Consolidation.2` (0:09-0:12): "Three keys, and they all open your office. I checked." |
| 14-22 | Records office door and corridor. Sable, Vale, Oren Malk; you POV in the doorway. | Three keys go into a new three-hole brass plate. Each drops a latch in turn, one-two-three; the door locks. Nobody removes a key. | Centred side-on wide in the corridor, slow push toward the lock plate. | Amber corridor sconces; red seal plaque; blue night window. | Cue; three clicks at different pitches; latch thunk. | Vale `scene.Consolidation.3` (0:17-0:21): "Your day off has been abolished. It was our only unanimous vote." |
| 22-30 | Records corridor in one-point perspective. Three officials in the foreground; doors beyond; window at the end. | Every door along the corridor clicks shut in a receding wave, each with its own three-hole plate. Through the end window the street shutters drop in time. | Locked centred one-point corridor; the depth does the moving. | Lamps stay amber; each closing door casts a hard shadow; night outside. | Cue; cascade of clicks; distant shutter rattle; clock. | - |
| 30-36 | Close on the door plate and the three keys. | The three officials' fists each close around a key. The table lamp in the office behind clicks off by itself; the corridor lamps stay on. The machine music ends on one mechanical tick at 0:36. | Centred close insert, 70 mm. | Amber lamp dies; red seal glow remains. | Cue ends at 0:36; clock tick; breathing. | - |
| 36-46 | Office door, corridor. Sable, Vale, Oren Malk. | Silence 3 s. Sable puts a hand on the handle; the door does not move. Vale opens her other hand: a fourth, smaller key on a red ribbon. Oren looks at the camera. | Locked symmetrical medium-wide, 50 mm. | Amber sconces; red ribbon key glint. | Silence 0:36-0:39; clock, distant lift cable. | **Preferred A** (0:39-0:44) - see the joke below. |
| 46-54 | Records corridor, facing the locked office door. Vale, Sable, Oren Malk face camera; the door is behind them. | Camera reverse-dollies slowly away; the corridor doors behind camera lock one after another. The three stand in a row with closed fists; the seal plaque catches red light. | Slow reverse dolly down the corridor, centred. | Amber falling to dim; red seal; blue window. | Clock, rain, one last far click; no music. | - |

**Remembered things on screen.** Three places, each always matched from a saved choice; data is `Finale.Stage(...)` from `Finales.json`.

| Place and frame | Shot, position, time | Chosen by saved choice | If nothing matches |
|---|---|---|---|
| Desk top, left of the keys | Shot 1; lower-left foreground on the desk; 7 s | `key.0` a ring of commemorative keys beside the three brass keys; `key.1` a wax impression in a saucer with a candle stub | Plain paperclip on the blotter |
| Records office door plate, upper left | Shot 3; on the door plate, upper-left corner of frame; 8 s | `plate.0` a brass door plate with room left for a longer title; `plate.1` a door plate missing its decorative letters; `plate.2` a door plate with a tiny hinge above the vowels | Plain blank door plate |
| Window sill at the corridor end, right third | Shot 4; right third of frame, on the sill; 8 s | `rent.0` a coin slot fitted to the window latch; `rent.1` one grey shirt drying on a line beyond the glass; `rent.2` an umbrella stand on the sill with one small flag | Bare sill with a dusty key impression |

**Last joke, with silence before it.** Silence 0:36-0:39.

- **A (preferred, existing `end.Consolidation`):** Vale holds up the fourth key. "Three keys. One lock. Guess who keeps the spare."
- **B (new):** Sable: "Who opens the door?" Vale: "We agreed. All three." Sable: "After you."

Both are petty; A lets Vale win the last line and leaves the spare unexplained.

**New to build:** brass plate with three keyholes (and one spare key on a red ribbon); three brass key props if none exists; corridor doors closing/triple-lock animation; window shutter wave on the existing street model; stage props: commemorative key ring, wax impression/saucer/candle stub, paperclip, three door-plate variants, window coin slot, hanging grey shirt, umbrella stand with flag; new line for version B only; existing Vale, Sable, Malk, desk, lamp, lift/window sets.

---

## Betrayal - An Acting Appointment

**Place:** Archive Quarter square and Ministry steps, under two tall red banners. **Camera language:** long lens across the square, slow lateral tracks and tall vertical frames compressed around the banners; no interiors. **Light:** hard white-gold morning sun, saturated red cloth, long shadows, wet paving. **Music:** `Betrayal`, 38 s one trumpet and one bass (0:00-0:38); square wind after. **Total: 58 s.** **Object / city change:** your cut-paper name strip is unclipped from the banner, folded and pocketed; the warm badge goes from Malk to a new clerk; the new banners hang over the square. **Last image:** low between the two banners, the empty one-person gap framing the sealed doors while your folded name strip lies in a puddle in the foreground.

| Time (s) | Place and who | What physically happens | Camera | Light | Sound | Words |
|---:|---|---|---|---|---|---|
| 0-7 | Archive square, Ministry facade. Two citizen workers on ladders; your POV. | Two tall red banners unroll down the facade with a one-person gap between them. A curled name strip dangles in the gap. | 85 mm long lens across the square; slow lateral slide left to right. | Hard morning sun; red cloth; wet cobbles. | `Betrayal` starts at 0:00; trumpet; rope creak; flag snaps. | Radio `scene.Betrayal.1` (0:02-0:06): "The position at desk four is vacant. It has always been vacant." |
| 7-14 | Foot of the ladder, steps. Worker, Director Sable below. | The worker unclips the name strip; it drops. Sable catches it without looking and folds it into a square. | Long-lens tilt down following the strip, then locked vertical. | Sun behind Sable; red banner edge; long shadow. | Cue; paper flutter; rope slap; bass step. | - |
| 14-22 | Ministry steps. Sable; the worker above. | Sable turns a new name strip in his fingers, letting the blank back face the camera, and drops your folded strip into a brass collection tin on the step. | Static long-lens medium, 85 mm; tall framing with banner line. | Hard sun; red reflection from banner; deep shadow. | Cue; paper on tin; tiny bell. | Sable `scene.Betrayal.2` (0:17-0:20): "You acted beautifully. That was rather the trouble." |
| 22-30 | Steps and square. Oren Malk, a new clerk (citizen extra in a dark coat). | Malk comes down the steps carrying the warm badge in one hand and the spare cup under his arm. He clips the badge onto the new clerk's coat; the clerk straightens it. | Long lens at chest height, lateral track left to right following Malk; banners slide behind. | Hard sun; badge glint; long shadows. | Cue; footsteps; badge clip; cup clink. | Malk `scene.Betrayal.3` (0:24-0:28): "There's a new clerk at the grille. I told them the badge was warm." |
| 30-38 | Bottom step, square. You (POV hand holding your badge), Malk, new clerk turning away. | Malk pauses beside you and opens his empty palm. Your badge drops into it; he tucks it beside the cup. The clerk walks out of frame. | Over-shoulder close two-shot, 70 mm, locked. | Hard sun through Malk's shoulder; badge in shadow then sun. | Cue ends at 0:38 on the last bass note; cup clink; wind. | Malk `end.Betrayal` (0:34-0:37): "Leave the badge. I'll keep your cup." |
| 38-48 | Under the banners, steps. Sable, Malk, new clerk small in background. | Silence 3 s. The banners hang completed; the gap between them is empty. Sable steps back to study the gap; Malk shakes out your folded strip and lets it fall. The new clerk takes your place between the banners. | Long lens, slow push in through the gap; tall symmetrical. | Hard sun; red banners frame the dark doorway. | Silence 0:38-0:41; wind, flag snap, distant tram. | **Preferred A** (0:41-0:46) - see the joke below. |
| 48-58 | Low at the foot of the steps. Two banners, gap, puddle; new clerk's warm badge tiny in the gap. | Camera cranes slowly up the red cloth. Your name strip lies in the puddle; the new clerk's shoes stop between the banners. The top of the tower and white sky fill the frame. | Slow vertical crane up between the banners, 85 mm. | Hard white sky; saturated red; wet reflection. | Wind, cloth snap, footsteps; no music. | - |

**Remembered things on screen.** Three places, each always matched from a saved choice; data is `Finale.Stage(...)` from `Finales.json`.

| Place and frame | Shot, position, time | Chosen by saved choice | If nothing matches |
|---|---|---|---|
| Collection tin on the bottom step, lower right | Shot 3; lower-right foreground on the bottom step; 6 s | `key.0` a ring of commemorative keys dropped in the collection tin; `key.1` a wax impression and a candle end in the collection tin | Blank slip in the collection tin |
| Bulletin board at far right edge | Shot 7; far right edge of frame on the board; 10 s | `press.0` a corrected ward nameplate pinned on the board; `press.1` a notice whose headline fills the whole sheet | Blank notice pinned on the board |
| Passer-by at right edge, waist height | Shot 5; right edge of frame, waist height, in the hand; 4 s | `call.5.0` a blank invoice flapping in the passer-by's hand; `call.5.1` a folded newspaper with your ear in the margin | Plain folded newspaper |

**Last joke, with silence before it.** Silence 0:38-0:41.

- **A (preferred):** Sable, studying the empty gap: "We left your name off the banners. The printer charges by the letter."
- **B:** Malk, holding up your folded strip: "The sign painter asked how to spell you. The Director said, 'Briefly.'"

A gives the petty official excuse for the blank space; B is cleverer but needs two beats and slows the last image.

**New to build:** two long red banners, hoist ropes and blank/name-strip cloths; folding paper name strip; brass collection tin; new clerk citizen extra (existing citizen model, dark coat); long-lens exterior track/crane camera moves; stage props: commemorative keys/wax impression/candle end, ward nameplate, oversized headline notice, blank invoice, newspaper with ear; new version-B line if chosen; existing Sable, Malk, square, steps, badge, cup.

---

## Collapse - The Unlit Office

**Place:** Lantern Ward market lane at night, Nima's firepot, queue, and the black tower silhouette at the end. **Camera language:** locked-off human-eye one-point perspective tableaux; the camera does not move, darkness walks down the street. One locked close insert. **Light:** sodium and firepot orange against blue night; lamps and windows die from the tower toward camera until only embers. **Music:** `Collapse`, 37 s musical box running down (0:00-0:37); rain, fire and a silent stretch after. **Total: 60 s.** **Object / city change:** a cup of hot water and a signed form change hands; ministers join the back of the queue; the street lamps, windows, tower seal and whole ward go dark. **Last image:** one red-orange ember lighting Nima's face and a long queue of black silhouettes stretching toward the dead Ministry tower.

| Time (s) | Place and who | What physically happens | Camera | Light | Sound | Words |
|---:|---|---|---|---|---|---|
| 0-8 | Lantern Ward market lane; Nima Voss at her firepot; public queue; citizen extras. | Nima ladles hot water into a cup and sets it on the counter beside a stack of blank forms. The queue sign swings. The Ministry seal is lit at the far end of the lane; lamps hum. | Locked 35 mm one-point perspective down the lane, eye height; Nima left foreground. | Orange firepot; blue night; amber lamps; red tower seal. | `Collapse` starts at 0:00; rain; fire; ladle; distant tram. | Radio `scene.Collapse.1` (0:02-0:06): "This is Veyr Radio, by candle. There is no news, and nothing to print it with." |
| 8-16 | Same locked lane. Nima; queue. | Street lamps clunk off in a wave from the tower toward camera. Upper windows turn black one by one. The tower seal goes dark. Nima keeps stirring by firelight. | Same locked frame; no camera move. | Lamps and windows die in sequence; firepot becomes the brightest thing. | Cue; electrical clunks; rain; fire. | Vale `scene.Collapse.2` (0:10-0:14): "The lift has stopped between floors. I've filed it as a landing." |
| 16-24 | Same locked lane, rack focus to the queue and counter. Nima; public; ministers (citizen extras in dark formal coats) joining the back. | Nima flips the counter sign to read MINISTERS AT THE BACK. The first customer takes a cup and hands over a signed form. The ministers shuffle to the rear. | Same locked frame; rack focus from firepot to the end of the queue and back. | Firepot orange; dark faces; no street lamps. | Cue slowing; rain; paper; cup; shuffle. | Nima `scene.Collapse.3` (0:19-0:23): "Soup's on! Ministers queue at the back, same as everyone." |
| 24-32 | Same locked lane, focus on counter and distant silhouette. Nima; queue; ministers. | A second signed form slides across the counter under a gloved minister's hand; Nima swaps it for a cup. The far roofs and the tower disappear into black. The queue now runs out of frame. | Same locked frame; no camera move. | Only embers and one blue rim of rain light. | Cue missing notes; wind; paper; distant radio static. | Radio (new line from existing phrase wording, 0:26-0:29): "The grid has no current left." |
| 32-37 | Counter insert, same place. Nima's hands; a minister's gloved hand. | Nima pours hot water from the pot into a cup; steam rises. The minister signs a form with cold fingers; form and cup pass in opposite directions. | Locked close insert, 50 mm, shallow focus. | Orange underlight on hands and steam; black background. | Cue reaches its last slipping note and stops at 0:37; pour; paper; rain. | - |
| 37-48 | Back to locked wide lane. Nima, long queue of silhouettes. | Silence 3 s; only rain and a hiss in the firepot. Nima lifts a cup, pauses, sets it down and taps the stack of forms. The minister signs again and takes the cup. | Locked wide one-point frame, 35 mm. | One ember, orange; everything else near black. | Silence 0:37-0:40; rain, fire hiss, pen, paper. | **Preferred A** (0:40-0:46) - see the joke below. |
| 48-60 | Same locked wide lane, same place. Nima, queue, black tower. | The ember shrinks to a coal. Its light finds Nima's face and a queue of black silhouettes reaching to the tower. One raindrop hisses on the coal. Hold the frame to black. | Locked wide one-point frame; no move; slow fade last 2 s. | Single red-orange point; black everywhere else. | Rain, small fire hiss, no music, no voices. | - |

**Remembered things on screen.** Three places, each always matched from a saved choice; data is `Finale.Stage(...)` from `Finales.json`.

| Place and frame | Shot, position, time | Chosen by saved choice | If nothing matches |
|---|---|---|---|
| Counter beside the firepot, lower left | Shot 1; lower-left foreground on the counter; 8 s | `salt.0` a gritty salt model of the Ministry beside the pot; `salt.1` a small velvet rope around the salt cellar on the counter; `salt.2` two identical little salt towers on the counter | Bare patch on the counter beside the pot |
| Queue post, right third | Shot 3; right third of frame, on the queue post; 8 s | `call.7.0` a tiny roof-council summons nailed to the queue post; `call.7.1` a menu card with OPTIONAL crossed out in butter | Blank queue card on the post |
| Third person in the queue, centre-right | Shot 4; centre-right, in the third person's hand; 6 s | `call.6.0` a paper ticket printed HERE, AT LAST held under a thumb; `call.6.1` a paper ticket printed DELAYED BY RECORDS held under a thumb | Plain folded ticket |

**Last joke, with silence before it.** Silence 0:37-0:40.

- **A (preferred):** Nima, sliding a cup and a second blank form across the counter: "Hot water! One signature a cup. The cup is another signature."
- **B:** Nima, to the queue: "Soup's off. The smell is still two signatures."

A is one small concrete charge and a clean final transaction; B needs the smell-queue memory to land.

**New to build:** corner/overlay sign MINISTERS AT THE BACK; a close-up pot/cup/form counter setup at the existing firepot; minister extras in dark coats using the existing citizen model; blackout lighting rig for lane lamps, windows and tower seal; stage props: salt Ministry model, velvet rope/salt cellar, two little salt towers, roof-council summons, OPTIONAL menu card, HERE AT LAST and DELAYED BY RECORDS paper tickets; new lines for Radio "The grid has no current left." (drawn from the existing phrase wording), and last-joke A or B; existing Nima, firepot, lane, tower, queue sign, cups, pot.

---

## The hidden carbon-sheet scene (half page) - For the record

Plays after an ending when all ten sheets are found; it never changes credits or endings. **Place:** Archive Quarter night-line terminus and the stopped night-line carriage, rain. **Who:** Oren Malk, Irena Vale, the unseen passenger in the damp coat inside the carriage, Veyr Radio voice. **Camera language:** low static platform views and one slow lateral walk past the carriage window; blue rain outside, one warm carriage lamp; no bars, desks or corridor symmetry. **Music:** existing `archive` cue (94 s waltz, organ and wire), opening phrase from 0:00, faded out by 0:26 under the rain; no new cue. **Total: 30 s.** **Object / city change:** the wet coat, the ten carbon sheets and the last page pass from the window seat to Vale's hands and back into the coat; the night-line carriage lights warm up and the platform board flips from TERMINUS to ALL STOPS. **Last image:** the lit carriage window with the damp coat on the seat, a single carbon sheet folded on its lap, sliding slowly out of the wet platform frame.

| Time (s) | Place and who | What physically happens | Camera | Light | Sound | Words |
|---:|---|---|---|---|---|---|
| 0-7 | Archive Quarter night-line terminus, stopped carriage. Oren Malk; damp coat on the window seat. | Oren lifts the edge of the damp coat; a last carbon sheet lies underneath. He slides it toward the window; the glass fogs from inside. | Low wide platform view, 50 mm, slow lateral glide right. | Blue rain; one warm carriage window; wet reflections. | `archive` starts 0:00; rain on canopy; wire buzz. | Oren `scene.carbons.1` (0:01-0:06): "There's someone on the night line in a damp coat. They've taken the window seat. They say to tell you the chair will dry out." |
| 7-15 | Platform beside the carriage window. Oren Malk, Irena Vale; the coat. | Vale arrives with the third copy. Oren takes the sheets; they pass hand to hand, wet page by wet page. The carriage lamps warm row by row behind the glass. | Side medium two-shot, 58 mm, shallow; static. | Warm carriage light growing; cold blue rim on faces. | `archive` continues; rain; paper; coat drip; distant rails. | Vale `scene.carbons.2` (0:09-0:14): "I have read the third copy. All of it. It is only what people asked for. I had forgotten that they asked." |
| 15-23 | Carriage window, Oren Malk, Vale, unseen passenger's hand. | Oren folds the ten sheets and lays them on the window seat. A hand in a damp cuff draws them under the coat. The platform board flips: TERMINUS to ALL STOPS; platform lamps come on down the line. | Locked close on the fogged window, 50 mm; focus shifts from rain reflection to the sheets. | Full warm carriage lamps; blue platform lamps waking. | `archive`; electric hum; board flap; radio chime. | Radio `scene.carbons.3` (0:16-0:22): "This is Veyr Radio, reading the third copy. Bread. A bridge. A window. The bulletin will continue until everybody has been heard." |
| 23-30 | Whole platform, carriage window. Oren Malk, Vale small under canopy; the coat in the window. | The carriage begins to glide out; the lit window slides across Oren and Vale and the wet platform. The damp coat stays visible on the window seat with one page on its lap. Hold on the empty rails and falling rain. | Locked wide platform, 40 mm; the carriage does the moving. | Warm window block against blue night; wet gold reflections. | `archive` fades by 0:26; rain, receding rails, hush. | - |

**New to build:** a dressed carriage-window interior with window seat and a simple coat-on-seat pose (or composite at the existing terminus), a wet-cuff hand insert, ten-sheet carbon stack and fogged-glass/rain window effect, platform board flip and waking platform lamps; existing Oren, Vale, damp coat, night-line terminus, `archive` cue and the three existing `scene.carbons.*` lines. No new character or place.

---

## The personnel file page (after every finale, before the numbers)

The scene ends; a paper page replaces the old appraisal/page-of-numbers immediately. It uses ink, cream and stamp red only, torn lower edge, hard shadow, a red slab kicker, cut-letter headline and the Ministry seal. It must hold at 120% text by the character budgets validated in `Finales.json` (`FinaleChecks` checks every generated line).

```
+--------------------------------------------------------------+
| DEPARTMENT OF ORDER     /     PERSONNEL FILE       [seal]    |
| THE LONG APPOINTMENT                                         |
| Filed under Director     /     ASCENSION                     |
| You got the chair. At dawn, Sable brought his badge...       |
|                                                              |
| WHAT THE FILE REMEMBERS                                      |
|  / [memory 1 - strongest hurt or favour, from saved choices] |
|  / [memory 2 - next strongest, different act]               |
|  / [memory 3 - next strongest, different act]               |
|  / [the favoured department: Ceremony / Works / Ledger]      |
|                                                              |
| THE WORST THING YOU DID        | WHAT THE CITY LOST          |
| [one line, <=96 chars]          | [one line, <=96 chars]       |
|                                                              |
| WHICH ENDINGS REMAIN                                         |
| Still on file: Three Keys, One Lock, An Acting Appointment   |
|                and The Unlit Office.                         |
|                                                              |
| Records has both versions.                     [Exact figures]|
+--------------------------------------------------------------+
```

Second page (same paper, turned or stamped "EXACT FIGURES"): Ending, Title (rank), Grade, Days signed, Seed, Credits, Order, Loyalty, Services, Heat, Trust, Ceremony, Works, Ledger, Carbon sheets. All labels come from `Finales.json`; values come straight from the saved `Shift`. No word on page one claims a figure or a choice that `Finale.Build` did not read from the saved state. A full worked example is in the draft PR description and reproducible with `Validation/FinaleChecks.cs`.
