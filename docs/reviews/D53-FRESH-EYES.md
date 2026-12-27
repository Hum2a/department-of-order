# Fresh-Eyes Visual Audit — Department of Order 0.8.0

**Tickets:** D35 (PRJ-2596), D53 (PRJ-2614), D38 (PRJ-2599), D28 (PRJ-2590)  
**Branch:** `antigravity/D53-fresh-eyes` (from `origin/claude/D53-dossier-interface` at `1a64bf0`)  
**Source images:** `Builds/Review-0.8.0` (`Evidence-720`, `Evidence-1080`, `Evidence-Hands-720`, `Evidence-Hands-1080`)  
**Reviewer note:** I am an AI agent, not a first-time human player. I cannot judge whether the game is fun, whether the pacing feels right, or whether the motion is comfortable in live play, and I am not claiming the game is finished. The 1080p capture is known to look greyer because of the offscreen colour-grade path; that is excluded from all findings below.

---

## Part 1: Raw First Impressions (D35, PRJ-2596)

Recorded in filename order from `Evidence-720/00-title.png` to `09-square-NightLine.png` **before opening any documentation, code, or script**.

- **`00-title.png`**: Clear title screen for a bureaucratic satire ("Make the city slightly worse. Get promoted."). I would press `NEW CAMPAIGN < 391 >` (red highlighted arrow). Confused by `< 391 >` (probably a seed or file number) and by `SWITCH LEDGER / 1 OF 3` (sounds like save slots, though "ledger" is unexplained). The slanted divider cuts off `MIN` from `MINISTRY OF CIVIC CONTINUITY`, and a commuter stands in front of the bulletin board blocking `SERVICE UNDER REVIEW`. Striking aesthetic.
- **`01-briefing.png`**: Internal memo / win-condition sheet (`HOW TO INHERIT THE CHAIR`). I would press `RETURN THE BRIEF TO THE LEDGER`. Confused by the pile of numbers before I have played a single turn (Order 55 needs 35, Services 50 needs 29, Heat 34 below 78, Loyalty, Trust, Ceremony, Works, Ledger, 2 Cr in the tin). "Leave 2 Cr in the tin every evening for Sable's biscuits" made me smile.
- **`01-settings.png`**: Preferences menu. I would use Left/Right to change values or move to `17 Save and return`. Confused why `07 Reduced motion` is highlighted on open instead of row 1, and why `14 Switch to IJKL defaults` is separated from `09 Keyboard bindings`.
- **`01-street.png`**: First-person view of the rain-slicked Ministry square. Objective: "Enter the Ministry across the square." I would walk forward. Confused that the bottom bar shows gamepad prompts (`Left stick`, `A Use`, `Y Journal`, `B Pause`) by default. The statue plaque `IN PERPETUITY` is funny/grandiose; the NPC is still blocking the bulletin board.
- **`02-badge.png`**: Event card `THE VACANT CHAIR` from Oren Malk. I would pick `01 Sign in as acting clerk` or `02 Make Oren witness the transfer`. Confused for a second by "He turned it in six minutes from now" (petty backdating—funny once it clicks). `03 RETURN TO THE FLOOR` sits right under the real choices with no visual separator. Liked "Careful. That badge is still warm." and Oren's portrait.
- **`02-lobby.png`**: Ministry lobby. Objective: "Check in at counter 01 on the left." I would walk to counter 01 (`MALK`). Very clear. A second NPC stands almost behind Malk and looks like a slightly overlapping clone; the tall banners read `M C / C` awkwardly.
- **`03-lift.png`**: Lift door `07 / RECORDS`. Objective: `07 / Open onto Records`. I would press `A Use` (or wait). Made me laugh: `CAPACITY 6 / OR ONE CABINET`.
- **`04-office.png`**: Records floor. Objective: "Report to Irena Vale on the left." I would walk left to `I. VALE / SUPERVISOR`. Clear sightlines, glowing CRT straight ahead (`DESK 04`), moody city skyline behind.
- **`05-portrait.png`**: Close-up of Irena Vale with `A Speak with Irena Vale`. I would press `A`. Confused by the tiny white dot near her nose/lip (stray specular pixel or piercing?), and the pillar behind her head lines up with her hair like an odd hat/antler.
- **`05-vale.png`**: Side angle of Vale's counter with `A Speak with Irena Vale`. I would press `A`. Framing puts the empty desk corner center-frame while Vale sits further back in the shadow.
- **`06-crt.png`**: Close-up of `DESK 04` CRT (`08 OPEN / 12 Cr`). Objective: "Clear the docket at desk 04." I would press `A Use terminal 04`. Very clear and cozy.
- **`07-terminal.png`**: First case card, `01 THE CEREMONIAL LOAF`. I would pick one of the three options. Made me laugh out loud: "The Founder looked thin in the new portrait. To make amends, Grain Office has baked the face, well fed, into all of tomorrow's bread. Slicing it is an offence." Slight confusion: the stat bar already matches the post-choice values shown on `07-stamped.png` (`Order 56 Loyalty 54`).
- **`07-stamped.png`**: Result card after choosing `Award the sculpture contract`, with a `FILED 003` stamp. I would press `OPEN NEXT CASE`. Made me laugh: "The bakery is now a museum. Breakfast may be viewed from ten. Do not breathe on the crust." and Sera Ilk's "Hold the front page. And the butter." Slight confusion: why `FILED 003` when the top bar says `1 OF 8 FILED`?
- **`08-review-Blackout.png`**: End-of-day personnel review (`UNDER INVESTIGATION`). I would press `WALK BACK TO THE SQUARE`. Made me laugh: "The Director's office has sent down a candle and an invoice." Confused why it says `Commended.` right below `UNDER INVESTIGATION`.
- **`08-review-Jubilee.png`**: End-of-day review (`SHORTLISTED BY SABLE`). I would press `WALK BACK TO THE SQUARE`. "Passengers who came for the night tram are staying for the speeches. The gates open afterwards." is dry and subtly sinister.
- **`08-review-NightLine.png`**: End-of-day review (`A SEAT ON TRANSIT`). I would press `WALK BACK TO THE SQUARE`. Clear, though less funny than the other two.
- **`09-square-Blackout.png`**: Evening square after blackout (`POWER CUT / NO SERVICE`, `CLOSED`). Objective: "Read the bulletin or open the journal." I would walk to `BULLETIN` (`LOAF JOINS MUSEUM` made me laugh). Bottom bar switched to keyboard prompts (`WASD`, `E Use`, `J Journal`).
- **`09-square-Jubilee.png`**: Evening square after jubilee (`FOUNDER'S JUBILEE`, red `V E Y R` banners). Same objective and clear payoff.
- **`09-square-NightLine.png`**: Evening square with the glowing red `NIGHT LINE / 04` tram parked in front of the Ministry. Great visual payoff for the day's choices.

---

## Part 2: Top 5 Fixes That Would Improve the Game Most

1. **Redraw the remaining pre-0.8.0 broadcast screens (`23-air-3-careless.png`, `24-air-return-3-careless.png`).** Both the live broadcast view and its return card on day 3 (both 720p and 1080p) still render the old translucent dark-blue/ochre UI with no slashed panels, no torn paper, and no cut-paper lettering, letting `COMMISSIONER` and `DESK 04` bleed right behind the text.
2. **Fix the speaker/portrait mismatch on the tube return screen (`22-tube-return-1-careless.png`).** The nameplate says `IRENA VALE`, while the portrait shows **Oren Malk**.
3. **Stop the bottom call bar from covering title menu rows (`00-call-*.png`).** Every call bar on the title screen covers `04 SWITCH LEDGER / 1 OF 3`, `05 QUIT`, and part of `ARCHIVE QUARTER / v0.8.0`.
4. **Stop the top-left HUD red tab from wrapping `FILED` onto a second line (`10-Iron Ring.png`, `10-Lantern Ward.png`, `12-3-Commissioner.png`, `13-dusk.png`, `17-improvement-05.png`).** When the rank title is `COMMISSIONER`, the word `FILED` wraps onto line 2 and collides with the black objective banner below it.
5. **Fix foreground sign clipping and sightline blocks in streets and lobby.** `Iron Ring` and `Lantern Ward` spawn directly facing cropped foreground signs; the Day 10 birthday cake blocks the `BULLETIN` board; `00-title.png` and `01-street.png` place a commuter right in front of `SERVICE UNDER REVIEW`.

---

## Part 3: Full Issue Table

| Image(s) | Where on screen | What is wrong | Why a player would care | Severity | Specific fix |
| --- | --- | --- | --- | --- | --- |
| `Evidence-720` & `Evidence-1080`: `23-air-3-careless.png`, `24-air-return-3-careless.png` | Entire overlay | Still uses the old pre-0.8.0 translucent dark-blue/ochre UI (flat rectangle, plain sentence-case title `Everything was said`). Background `COMMISSIONER` and `DESK 04` bleed behind text and stats. | Looks broken/unfinished right next to `23-air-5-careless.png` and `24-air-return-5-careless.png`, and hurts legibility of `Innocent 6`. | **hurts** | Route the day-3 careless broadcast and return screens through the same 0.8.0 dossier skin used on days 2 and 5. |
| `Evidence-720/22-tube-return-1-careless.png` | Bottom-left portrait box | Speaker nameplate reads `IRENA VALE`, portrait renders **Oren Malk**. | Breaks character identity and reads like a sloppy bug during a voiced reaction. | **hurts** | Bind the portrait texture/camera strictly to the active line's `speaker` ID on tube return screens. |
| `Evidence-720/00-call-*.png` (all 10) | Bottom-left of title screen | The `LINE OPEN` / `TANNOY` portrait and call bar sit directly over `04 SWITCH LEDGER / 1 OF 3`, `05 QUIT`, and `ARCHIVE QUARTER`. | Hides clickable menu options while a call is open on the title screen. | **hurts** | Shift the title menu stack upward when a call bar is active, or suppress/dock calls to the top-right/bottom-right on the title screen. |
| `10-Iron Ring.png`, `10-Lantern Ward.png`, `12-3-Commissioner.png`, `13-dusk.png`, `17-improvement-05.png` | Top-left red header tab | With rank `COMMISSIONER`, `FILED` wraps onto a second line and collides with the black objective banner below. | Makes the main HUD look cramped and misaligned for days 3–6. | **hurts** | Widen the red tab slab or shorten the counter string (e.g. `0/4` instead of `0 OF 4 FILED`) so it stays on one line at all ranks. |
| `21-tube-1-clean.png`, `21-tube-1-careless.png` (720p & 1080p) | Upper-center over header bar | Flying pneumatic form cards (`LOAF / 64 Cr`, `LOAF / 88 Cr`) pass directly over the top title bar (`RAIN ON THE PORT...`) and `STANDING ORDERS` text (`OAF to Ledger`). | Temporarily obscures the active order and score/title text during a fast reaction game. | **hurts** | Clip or clamp the flying-form trajectory below the header bar and left of the `STANDING ORDERS` panel. |
| `00-title.png`, `01-street.png` (720p & 1080p) | Right foreground (`BULLETIN 07`) | A patrolling commuter walks/stands directly in front of the bulletin board, blocking `SERVICE UNDER REVIEW` on the title shot and opening frame. | The first world joke/sign on the plaza is partially unreadable. | **polish** | Offset the commuter's loop path by ~1.2 m left or right, or pause spawns outside the bulletin sightline cone. |
| `10-Iron Ring.png`, `10-Lantern Ward.png` (720p & 1080p) | Left and right screen edges | Both foreground public-improvement signs (`WALKER... SLOWE...`, `DOORBEL... PLAY ANTH...`, `PLEASE STAND...`) are cropped by the viewport edges at spawn. | Player spawns surrounded by unreadable half-signs instead of a clean establishing shot. | **hurts** | Move the street spawn camera back slightly or angle/recess the foreground notice boards inside the framing cone. |
| `17-improvement-10.png` | Plaza center behind cake | The giant birthday cake prop (`MANY HAPPY RETURNS TO THE DIRECTOR`) blocks the `BULLETIN / 07` board (`POWER CUT / [N]O SERVIC[E]`). | Obscures a readable world sign that players are told to inspect. | **polish** | Shift the Day 10 cake ~2 m right or left of the bulletin sightline. |
| `17-improvement-05.png` | Lobby/plaza queue | The `QUEUE FOR THE QUEUE` sign post aligns tightly with the red-coated NPC's head and silhouette from this angle. | Minor visual clutter/tangency in the review shot (camera-angle dependent). | **polish** | Slightly widen the gap between the queue rails and the sign stanchion. |
| `05-portrait.png` and `00-call-Irena Vale.png` | Irena Vale's face | Small bright white dot near the right side of her nose/mouth; vertical brass pillar behind her desk aligns right behind her head like an ornament/antler. | Distracting artifact on the game's most frequent speaker. | **polish** | Check Vale's mesh/material for a stray vertex or specular dot (or enlarge/reposition if it is an intended nose stud), and offset the background bar in the close-up framing. |
| `00-call-Rusk Veil.png` | Portrait | Rusk Veil wears a tall white puffed hat that reads strongly like a chef's toque. | Confuses the silhouette of a shadowy print-shop/Unwritten contact. | **polish** | Swap or recolor the headwear (e.g. dark newsboy cap, visor, or flat brim) to read as clandestine press rather than baker. |
| `00-call-Nima Voss.png` | Portrait | Pale yellow flat-topped hair shape looks slightly slab-like/floating against the dark frame. | Reads slightly rough compared to Pell Avra or Director Sable. | **polish** | Lower the hair cap slightly onto the forehead and soften the angle/tone. |
| `02-lobby.png` | Counter 01 (`MALK`) | Second NPC stands directly behind Oren Malk at the check-in desk, looking like a slight duplicate/overlap. | Mildly distracting in the lobby establishing shot. | **polish** | Shift the background queue NPC left/right or give them a distinct position away from Malk's silhouette. |
| `05-vale.png` | Midground | Side-angle interaction shot frames the empty counter corner dead center while Irena Vale sits small and shadowed to the right. | Weakens the sense of talking to a supervisor. | **polish** | Swing the prompt camera target slightly closer to Vale's face/upper torso. |
| `23-air-2-clean.png`, `23-air-5-careless.png` | Right-middle (`COMPLAINTS`) | Caption `Four lit lines flood the switchboard.` is small dark text sitting over the raw semi-transparent 3D background instead of on a cream/ink slab. | Harder to read quickly during a live timed broadcast. | **polish** | Place the caption inside the `COMPLAINTS` panel footer on a dark or cream strip. |
| `28-window-open-3-clean.png`, `28-window-stamped-3-clean.png`, `28-window-open-3-careless.png` | Behind `STAMP ONE` / bottom edge | The CRT's `04 OPEN` text peeks directly between the excuse cards and the `STAMP ONE` bar; when the bottom call bar is open (`28-window-open-3-careless.png`), it sits tightly against the lower border of the three cards. | Minor visual noise during a quick reading game. | **polish** | Dim/blur the desk background behind active desk games or give the `STAMP ONE` band a slightly taller opaque backing. |
| `01-settings.png` | Row 7 / Row 14 | Menu opens with `07 Reduced motion` highlighted instead of row 1; `14 Switch to IJKL defaults` sits separated from `09 Keyboard bindings`. | Slightly disorienting first open of the Settings menu. | **polish** | Default highlight to row 1 on open (unless intentional for the capture script) and group `Switch to IJKL defaults` next to `Keyboard bindings`. |
| `01-street.png` vs `09-square-*.png` | Bottom control strip | Screenshots switch between gamepad prompts (`Left stick`, `A`, `Y`, `B`) and keyboard prompts (`WASD`, `E`, `J`, `Esc`). Likely intentional auto-detection from the harness, **unsure** if it flickers live on desktop. | Would confuse keyboard players if gamepad prompts appear on start with no controller. | **polish** | Verify in live play that initial prompt mode defaults to keyboard until a controller input event fires. |
| `31-air-10-0.png` (`Evidence-Hands-720`) | Top-left red header | Shows `DAY 01 / STANDARD` on the Day 10 birthday broadcast brief. (**Unsure** if caused by the harness jumping directly to the broadcast.) | Confusing if a player ever saw `DAY 01` on Day 10. | **polish** | Confirm the day-10 broadcast displays `DAY 10` in normal campaign play. |
| `32-shout-lively.png` (`Evidence-Hands-1080`) | Right red slash | Halftone dots are visible behind the verdict band. (**Unsure** whether high contrast was enabled for the `32-*` shots.) | Art direction states high contrast removes printed dots. | **polish** | Verify high-contrast mode strips halftone dots on `32-*` verdict banners as well as dossier pages. |

---

## Part 4: 720p vs 1080p Comparison

Excluding the known greyer capture grade on 1080p:
- Layout, cut-paper lettering, torn edges, and proportions match cleanly between `Evidence-720` and `Evidence-1080` on all sampled pairs (`00-title`, `01-street`, `07-terminal`, `10-Iron Ring`, `21-tube-1-clean`, `23-air-3-careless`, `24-air-return-3-careless`, `28-window-open-3-clean`, `30-keys-card`, `32-shout-lively`).
- Both resolutions reproduce the same bugs (`COMMISSIONER` wrapping `FILED`, cropped street signs, stale old UI on `23-air-3-careless` and `24-air-return-3-careless`, and flying tube cards passing over the header/order text).
- Text sharpness is noticeably better at 1080p on small stat deltas and `IN PERPETUITY` plaques, as expected.
- Note: I inspected all unique screen types in 720p, representative 1080p pairs, and representative `Evidence-Hands-720` / `1080` shots; I did not open every single sequential duplicate (`20-morning-*`, `20-final-*`, `10-contact-*`) individually.

---

## Part 5: Scores (out of 10, strict)

| Area | Score | Reasoning |
| --- | --- | --- |
| **Title** | **8/10** | Strong slashed red-black-cream identity, great tagline, and clear hierarchy, held back by the clipped `MINISTRY` sign, the NPC blocking the bulletin board, and call bars covering menu rows. |
| **Case files** | **8/10** | Torn paper, bold cut-paper titles, hard shadows, and crisp stat deltas read immediately even at 120% high contrast; minor polish needed on the opening briefing's number overload. |
| **Desk games** | **7/10** | Complaints Window and the 0.8.0 broadcast/tube skins are punchy and legible, but the stale old UI on `23-air-3-careless` / `24-air-return-3-careless`, flying tube cards overlapping the header, and the Vale/Malk portrait mismatch pull the score down. |
| **Scenes** | **7/10** | Strong dry visual storytelling (the `NIGHT LINE / 04` tram, `FOUNDER'S JUBILEE`, `POWER CUT` square, `CAPACITY 6 / OR ONE CABINET`), slightly hurt by overlapping NPCs and a few tight prompt angles. |
| **Streets** | **6/10** | Archive Quarter has a strong monumental silhouette, while `Iron Ring` and `Lantern Ward` suffer from cropped foreground signs at spawn and a Day 10 cake blocking the bulletin board. |
| **Offices** | **8/10** | Warm amber desk lamps against the cold blue night skyline and glowing `DESK 04` CRT give Records a great mood and instant landmark readability; the `COMMISSIONER` header wrap is the main blemish. |
| **Characters** | **6/10** | Silhouettes and hats separate most of the cast at a glance, but facial expressions stay uniformly deadpan, Vale has a distracting white dot on her face, Rusk reads like a chef, and Malk's portrait appears on Vale's tube line. |
| **Endings** | **8/10** | All four endings deliver distinct square states and sharp closing text (`THE LONG APPOINTMENT`, `AN ACTING APPOINTMENT`, `THE UNLIT OFFICE`, `THREE KEYS, ONE LOCK`) without padding; the foreground `QUEUE FOR THE QUEUE` sign and NPC frame stay frozen across all four squares. |

---

## Limits & Next Step

- **Limits:** I could not run the live player or hear audio (per instructions: do not launch Unity or the player). I could not verify animation smoothness, live device prompt switching, or frame times.
- **Next step:** Apply the top 5 fixes in a code/UI PR (especially routing the stale day-3 broadcast screens through the 0.8.0 skin, fixing the Vale/Malk portrait mismatch, and widening the `COMMISSIONER` HUD tab).
