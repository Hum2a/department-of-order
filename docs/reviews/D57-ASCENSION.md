# D57 Ascension - staging notes

**Ticket:** D57 / PRJ-2620, Part B first ending (approved storyboard: `docs/reviews/D57-FINALES.md`)
**Branch:** `opencode/D57-ascension` from `origin/claude/D60-typeface` (main lacks `Audio/Conductor.cs`), with `opencode/D57-finales` merged in.
**Draft PR base:** `main`.

## One sentence before the code

At the start the player should feel **triumphant and relieved** - the chair is theirs and the room is obeying them. At the turn, as the anthem runs out at 0:42, the room should become **far too quiet** and the frame should close in on the desk and the grille. On the last image the player should feel **small behind the bars**: the new morning queue is outside, the seal is lit and they are the one the next badge will be handed to.

Every choice below serves that line: the camera starts outside and pushes inward; inside, the grille bars sit between the player and Sable; shot 2 pushes toward him, shot 6 locks still; the frame opens out only after the last joke, and only to leave the player behind the bars.

## What was built

- **`Assets/DepartmentOfOrder/Gameplay/Ending.cs`**: the Ascension scene coroutine (`PlayAscension`), the shared personnel-file page and second exact-figures page, input/prompt handling, timing, captions and evidence capture. It calls `Finale.Build` and `Finale.Stage` from the merged D57 logic. It uses only existing `Session`/`Curtain`/`Flow` plumbing.
- **`Assets/DepartmentOfOrder/World/Stage.cs`**: builds the exterior props and a compact lobby stage from primitives, the existing palette materials, existing `Lettering` cut letters and the approved cast prefabs. No generated scene is rewritten and `Generate` is not run. The real Archive street scene is used for shots 1 and 7; the lobby set for shots 2-6 is built far below the street and removed at the end.
- **`Gameplay/Curtain.cs`**: only the `Play("final")` branch for Ascension and the `DrawScene` branch to `DrawAscensionScene`.
- **`Gameplay/Flow.cs`**: final `Mode.Review` calls `DrawFinalePage` / `FinaleChoose` / `FinaleBack` and `Show` resets the page. When any ending scene finishes, `openFinaleAfterScene` makes the next `Show(Mode.Walk)` open the personnel file instead, so the page appears immediately after every ending and replaces the old final appraisal; the other three ending scenes are untouched.
- **`Content/Resources/Lines.json`**: three new Ascension lines added, no existing wording changed:
  - `scene.Ascension.4` Director Sable: "And the biscuits?"
  - `scene.Ascension.5` Oren Malk: "The tin's for the Director. You'll be buying them now."
  - `scene.Ascension.6` Veyr Radio: "Applications are open early. The chair is occupied. Bring a pen."
  Existing `scene.Ascension.1`, `.2`, `.3` and `end.Ascension` are used unchanged.
- **`Content/Resources/Phrases.json`**: three new UI labels only (exact-figures button, back button, sign prompt). Existing wording untouched.
- **`Editor/FramingCheck.cs`**: covers all seven Ascension shots at 16:9, 16:10 and 21:9 for faces, signs and remembered objects.
- **`Gameplay/Review.cs`**: final review screenshots now include the personnel file page one, page two and a 120% Ascension page one check; the existing campaign routes still verify Credits/title.

## Seven shots, what moved and why

The approved storyboard timings are kept: 62 s total. Adjustments:

- **Line timing:** Vale's line `scene.Ascension.3` starts at **36.2 s** instead of 37 s and is cleared at 41.8 s, so there is a true **3 s with no voice, no music and no camera cut** from 42 to 45 and the last joke starts at 45.0.
- **Final hold:** the shot-7 reverse pull-back finishes at **57.5 s** and the picture is held still through 62 s (**4.5 s**), while the new Radio line plays 56-60.8.
- **Silence lead-in:** the `Ascension` score fades to zero no later than 42.0 s (at the default 45% score setting the mute starts at 41.3 s), giving a full 3.0 s of no voice and no music before the first biscuit line at 45.0 s.
- **Lens choices:** shot 2/6 use FOV 50 rather than 46 to keep both Sable and Malk inside the bars; shot 5 uses FOV 54 to hold the lift, Vale and the frosted doors through the rack-focus move. These are small framing changes, not timing changes.
- **Interior geometry:** the lobby is a compact built stage with the frozen entrance doors on the left and the lift on the right; the wall beside the lift is the right third of shot 4.

| Shot | Time | Place and light | What the player sees / does | Remembered object |
| --- | --- | --- | --- | --- |
| 1 | 0-8 | Real Archive facade, cold blue predawn; red-stage seal flickers on; rain stops; Sable climbs with the brass badge | Low wide slow push; Radio `.1` at 2 s; Sable reaches the steps | - |
| 2 | 8-16 | Built lobby, amber counter lamp, blue frosted doors behind Sable | Behind-grille POV slow push; Sable puts the warm badge on the grille tray; Malk turns the ledger and offers the pen; `end.Ascension` at 11 s; Malk glances at the tray in a held look | Tray: promotion file/carbon sheet, two-signature carbon copy or blank form |
| 3 | 16-25 | Top-down counter insert, tilting up toward Sable | Player's hand signs the ledger; prompt **Use** (or A/Enter/click) or automatic after a few seconds; Oren stamps `ACTING CLERK`; warm badge slides to Sable and his thumb closes over it | - |
| 4 | 25-34 | Lobby lift, warm amber cabin and red `07` indicator; lift framed between grille bars | Sable (wearing badge) backs the old desk into the lift; one leg catches the closing doors; `scene.Ascension.2` at 28 s; Sable pauses and turns toward the wall object | Wall beside lift: `DIRECTOR` plate, fern, `ADVANCE FARES ONLY` sign or coat hook |
| 5 | 34-42 | Frosted entrance doors warm from blue to dawn, red `MCC` seal; lift pips climb | Camera racks from the lift indicator to the doors; Vale crosses with the clipboard and speaks `.3`; the outside applicant lifts a brass badge to the frosted glass; the seal and doors brighten; `.3` is cleared by 41.8 | - |
| 6 | 42-52 | Locked grille close, amber lamp, blue dawn behind Sable | **3 s silence**; Sable leans in and taps the warm badge; `scene.Ascension.4` at 45.0 and `.5` at 47.1; he holds out a hand; the spare cup slides through the grille; the picture stays locked | - |
| 7 | 52-62 | Real Archive exterior, full amber sunrise, red seal lit, long queue on wet steps | Camera pulls back through the outer gate bars to the wide square; a clerk pastes a fresh morning notice; the queue shuffles; Sable is small behind the entrance grille; Radio `.6` at 56 s; pull-back ends 57.5 and the image holds still to 62 | Third queue person holds the long audit ticket, the March birthday ticket or a folded ticket |

## Remembered objects

`Finale.Stage(book, state, finales)` supplies all three places; the stage builds each variant from simple shapes and attaches it to the place the storyboard names:

1. **Grille tray, lower-left, shot 2:** `copy.0` thick promotion file with pink carbon sheet; `copy.1` carbon copy with two signatures; otherwise blank form on the brass tray. Malk's held glance toward the tray notices it without a new line.
2. **Wall beside lift, right third, shot 4:** `chair.0` polished brass `DIRECTOR` plate; `chair.1` fern in a brass pot; `chair.2` `ADVANCE FARES ONLY` sign; otherwise plain coat hook. Sable's root turns toward the wall item as he backs the desk in, a held look and a pause without a new line.
3. **Third person in the wet-steps queue, lower-left, shot 7:** `call.3.0` long blank audit ticket; `call.3.1` March ticket with birthday overprint; otherwise plain folded ticket. The second person turns toward it and the third adjusts their hold as the queue shuffles; no new line.

## Hand action and controls

- At 17.0 s in shot 3 the HUD shows the normal **Use** prompt (`E`/remapped key, `A` on controller, left mouse) with the phrase **Sign the ledger**. Pressing it signs the ledger immediately. If the player does nothing, the hand signs anyway at **19.4 s**. The stamp and badge beat stay on their fixed 62-second timeline, so the interaction never holds up music and never changes the ending or any saved value.
- **Use / Enter / A / left click** advances shots in every scene as before (in the sign window the first press is consumed as the signature, not a skip). **Skip / X** works like the other scenes; **Esc / B / Start** leaves the ending scene. Captions and the speech skip path are the existing `Switchboard`/`Draw` ones.
- **Reduced motion:** `Stage.CameraWorld(..., calm)` holds a composed still frame for shots 1, 2, 3, 5 and 7 while the light, badge, stamp, actors, text and sound carry the beats. Shot 4 is already static. No camera move is simply deleted without its light/sound replacement.

## Sound and music

The scene calls `audioBus.Perform("Ascension")` through the existing `staging="final"` path. The `Ascension` cue is 42 s. To protect the required silence without editing `Audio/` (Claude's area), the scene temporarily sets `prefs.score=0` early enough for the existing 0.8-per-second music fade to reach zero by **42.0 s** (at the default 45% score setting that is **41.3 s**; at higher settings it starts earlier), and restores the player's setting at the end, so no music runs from 42 s to 45 s. Existing Foley calls used: pen/key tick at the signature, heavy stamp thud at 21.16 s, paper at notice paste, lift bell at 31.35 s. The following sounds do not exist as dedicated samples and are listed for Claude; the scene proceeds with the existing ambience/clicks:

- **0:00-0:08** last rain stopping on stone, wet footsteps climbing, badge scrape on brass at 10.8 s.
- **0:08-0:25** lobby hum, Oren's small gulp/listening beat at 11-14 s, pen scratch on ledger at 17-20 s, desk leg/brass stamp close-up.
- **0:25-0:34** wood desk dragging, lift bell at 31.3 s, closing doors catching a leg at 31.6 s.
- **0:34-0:42** clipboard step, frosted-door rattle, lift pips/chime, badge tap on glass.
- **0:42-0:52** lobby hum under the 3 s silence, a small badge tap at 44.7 s, cup sliding on brass at 49-50 s.
- **0:52-1:02** paper paste at 54.2 s, wet feet shuffling, soft rain after sunrise.

## Checks

Final local runs on build commit `15eea79` (Reference PC: AMD Ryzen 7 5800H, 14188 MB, NVIDIA RTX 3070 Laptop GPU):

| Command | Result |
| --- | --- |
| `dotnet run --project Validation/Verify.csproj` | exit 0; all existing checks and D57 finale checks passed |
| `./tools/Veyr.ps1 EditMode` | 68 passed |
| `./tools/Veyr.ps1 PlayMode` | 23 passed |
| `./tools/Veyr.ps1 Framing` | `DOO FRAMING 1106 sign views, 0 faults, 222 passing signs noted, 44 for the endings` |
| `./tools/Veyr.ps1 Build` | exit 0, 0 errors, 108,898,451 bytes; `source.txt` is clean `15eea79877bc01461537cb3b4a6e551ff59d2753` |
| `./tools/Veyr.ps1 Review -Height 1080` | `DOO FINISH`; Ascension + Betrayal + Consolidation + Collapse personnel files verified; text nothing clipped (smallest 12.7); 7 stage pictures, 31 filmstrip frames |
| `./tools/Veyr.ps1 Review -Height 720` | `DOO FINISH`; same personnel checks; text nothing clipped (smallest 13.0); 7 stage pictures, 31 filmstrip frames |
| `./tools/Veyr.ps1 Hands -Height 1080` | `DOO FINISH`; 120% text nothing clipped (smallest 10.7); patrol 0 of 5,994 frames over 16.7 ms, worst frame under 16.7; peak private 1,079.1 MiB |
| `./tools/Veyr.ps1 Hands -Height 720` | `DOO FINISH`; 120% text nothing clipped (smallest 10.0); patrol 1 of 5,990 frames over 16.7 ms (preexisting five-scene patrol, p99 32.4 ms); peak private 706.5 MiB |

Ascension timing and memory, measured offscreen by `Stage` while the runtime set is alive:

- **Live Ascension runs** (no screenshots): 1080p 1,290 frames worst **11.99 ms**, 0 over 16.7 ms; second run 1,744 frames worst **12.59 ms**, 0 over 16.7 ms. 720p 2,143 frames worst **4.14 ms**, 0 over; second run 4,004 frames worst **2.75 ms**, 0 over. First two frames after the set is built are excluded as setup; every later frame is counted.
- **Memory:** fresh 1080p stage peak was **+5.75 MiB** over its pre-build allocation (343.3 to 349.0 MiB), within the 15 MiB budget; a fresh 720p stage was **+1.44 MiB**. Later runs reused freed memory (+0.62 / +0.37 MiB at 1080p, +0.00 at 720p). Peak private memory for the whole 1080p Review was 1,093.1 MiB (632.6 MiB working set); 720p Review was 747.2 MiB private (376.1 MiB working set).
- **Evidence captures:** the 577-frame evidence runs include PNG screenshot encoding; they show 7 (1080p) and 6 (720p) frames over 16.7 ms, and `SkipNextFrame` excludes the capture frame from the live timing series. The 38 Ascension captures are the seven `20-final-Ascension-1..7.png` stills and 31 `21-ascension-film-01..31.png` frames in `Builds/CarbonCopy/Evidence-1080` and `Evidence-720`; personnel files are `15-personnel-1-Ascension.png`, `15-personnel-1-Ascension-120.png`, `15-personnel-2-Ascension.png` (plus the other three endings' page 1/2 pairs).
- **Live path check:** `AscensionLiveCheck` in `Ending.cs` passed: keyboard Use skipped shots and was present for Radio line 1 caption; the sign prompt appeared and a keyboard press signed the ledger; every later shot advanced; the scene returned to the personnel file; reduced motion held the camera still; controller South advanced and signed automatically; controller East left the scene. Log line `DOO ASCENSION LIVE keyboard signature, captions, controller Use, auto-sign, reduced motion and leave passed`.
- **Sound-off / picture-hidden check:** I cannot listen to audio or watch the real-time picture in this environment. The scripted evidence stills and filmstrip were inspected, and the timed cut/silence/caption schedule was checked in code, but the **sound-off pass and picture-hidden pass are left to Humza** as required. No claim is made about how moving images or music feel beyond that.

## Limits

- The lobby is a runtime-built stage, not a regenerated Unity scene; no `Generate` was run. The real exterior scene is reused for shots 1 and 7.
- Sable is instantiated from the cast prefab by its prefab name and is never rescaled or reshaped; badge attachment uses measured renderer bounds. The frame is sized conservatively so a reshaped Sable stays inside it.
- No new audio files were added (audio belongs to Claude). The cue's exact audible start and the absence of a dedicated end at 0:42 are handled by muting `prefs.score` inside the ending and restoring it; this is a scene-side workaround, not a replacement for a music edit.
- The other three endings keep their existing cinematic scenes and now show the same personnel file page at the final review before the colophon, as required by the shared page rule.
