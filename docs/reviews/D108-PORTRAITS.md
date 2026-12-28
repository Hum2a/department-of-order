# D108 — Portraits: a face next to every person's words

Branch `opencode/D108-portraits`, fresh from `origin/main` at `676c509`. Ticket [PRJ-6247](https://projects.humza.website/issues/PRJ-6247). Draft only. No Unity Editor was opened; all artwork is original cut-paper DrawOps in the project's own shape vocabulary, drawn in code and checked outside the engine.

## What is in the branch

| File | What it holds |
| --- | --- |
| `Assets/DepartmentOfOrder/Content/Resources/Portraits.json` (+ `.meta`) | 26 portraits, 102 drawn moods, 13 office frames. 160 × 190 grid, every mood ≤ 45 shapes, named parts `back, body, head, eyes, brows, mouth, prop`, all colours 6-digit hex. |
| `Assets/DepartmentOfOrder/Core/PortraitMotion.cs` (+ `.meta`) | Pure C# acting: deterministic blink, breathing head, talking mouth, one personal habit per portrait, jump on mood change; reduced motion is completely still while `SetMood` still changes the mood. |
| `Assets/DepartmentOfOrder/UI/Portraits.cs` | Thin drawer: `Portraits.Load()`, `Find`, `ForSpeaker`, `IdForSpeaker`, `MoodFor`, `PublicFor(day,row)`, `PublicForText(text)`, `Bust` 150×180, `Card` 64×76, `Chip` 34×34 (head only, cropped square). Draws only through `Letterpress` public calls (`Box`, `Slab`, `Poly`, `Shape`, `Type`). Returns a `PortraitView` with `Pose(PortraitPose)` / `Rest()` so motion moves the drawn shapes without redrawing the page. |
| `Assets/DepartmentOfOrder/UI/Veyr.UI.asmdef` | Adds `Veyr.Core` so `PortraitView.Pose` can take `PortraitPose`. |
| `Validation/PortraitChecks.cs` + one call line in `Validation/Program.cs` | 26 pure motion checks. |
| `tools/PictureLab/build-portraits.js` | Deterministic source builder for `Portraits.json` and `preview-portraits.html`. |
| `tools/PictureLab/check-portraits.js` | 25,989 zero-dependency checks: required cast/special/public, moods, limits, seven parts, geometry inside 160×190, all script speakers have a face, 34 px chip readability (colour-aware) and silhouette distinctness. |
| `tools/PictureLab/preview-portraits.html` | Self-contained local preview: every portrait and every drawn mood; a living row with blink, breathe, talking mouths, habits and mood jump; silhouettes; all three sizes; high contrast; reduced motion; frames. URL flags: `?contrast=1`, `?silhouette=1`, `?reduced=1`, `?talk=0`, `?mood=Smug`, `?focus=live|sheet|silhouettes|sizes|frames`, `?bare=1`. |
| `docs/reviews/D108-portraits/` | `full-sheet.png`, `silhouettes.png`, `beside-3d.png`, `sizes.png`, `sizes-high-contrast.png`, `motion-live.png`, `motion-reduced.png`, `frames.png`. |

### How the moods resolve

`Core/MoodBook.cs` / `Moods.json` names are unchanged: `Neutral, Smug, Delighted, Alarmed, Sulking, Suspicious, Exhausted`.

- Nine named cast **and Veyr Radio**: all seven drawn.
- **Venn**: `Neutral` and `Suspicious`; the other five map to the nearest.
- **The player** (`player-clerk`, `player-commissioner`, `player-director`): `Neutral` and `Delighted`; other expressions map to nearest. All three are faceless by design: seen from behind, coat and badge first.
- **Twelve public**: two each (listed below); every portrait's `moodMap` maps all seven names onto a drawn mood so `portraits.MoodFor(speaker, expression)` is always total.

## The people, matched to the finished 3D characters

Approved D54 references: Malk/Vale turnarounds, the seven `d54-<name>-actual.png` street/phone/standing proofs and the D54 group expression sheets. See `docs/reviews/D108-portraits/beside-3d.png`.

| Portrait | What matches the 3D character | Big feature / silhouette | Habit | Frame and joke |
| --- | --- | --- | --- | --- |
| **Oren Malk** | Pale pink face, white/silver tufted hair, round rose nose, blue coat, cream shirt, red bow tie, gold buttons, brown shoes hinted at bottom | Huge round spectacles (two big lenses, bridge and arm) | cup (rises and wobbles) | `counter`; label sticker reads **I. VALE** (swapped) |
| **Irena Vale** | Warm tan skin, black swept bun with gold hairpin, gold diamond earrings, red tailored coat with sharp shoulder fins, white collar, dark tie/skirt, gold necklace, three lapel citations, belt diamond | Cat-eye winged eyes and shoulder-spike hourglass | pen (taps and turns in gloved hand) | `counter`; label reads **O. MALK** |
| **Director Sable** | Tiny pale head in a huge maroon coat, white pompadour curls, pink cheeks, small pout, gold epaulettes and fringed shoulders, red sash, three lobed medal cluster, gold hem | Coat mountain with tiny head and massive epaulettes | biscuit (lifted, bitten in Smug/Delighted) | `director` gold scallops; plate **THE CHAIR** |
| **Sera Ilk** | Pale angular face, dark side hair, teal compositor cap with long sideways visor and gold button, teal high-collar coat, cream blouse, gold buttons | Sideways teal visor and long golden measuring rule | rule (measuring tilt) | `archive`; tag **S. ILK / PROOF** |
| **Nima Voss** | Broad warm-brown face, freckled cheeks, orange-red hair with top bun and side spikes, white hairpins, red coat, cream apron with straps and stitched pocket, blue trousers hidden | Square shoulders, hair bun and high ladle | ladle (stirs) | `lantern` striped awning; tag **N. VOSS / SOUP** |
| **Lio Quen** | Narrow tan face, dark hair under blue conductor cap with gold band/badge and flat brim, narrow blue coat with gold buttons/cord, long split tails, cream collar, gold pocket watch and red hand | Tall narrow split-tail silhouette, cap, round watch on chain | watch (swings on its chain) | `tram` ticket perforations; tag **L. QUEN / LAST TRAM** |
| **Pell Avra** | Long sad pale face with drooping lids, brown floppy wide-brim hat with band, ochre long coat with dark maroon collar, cream cuffs, gold buttons, dark trousers | Very wide droopy hat and huge ring of three gold keys | keys (jingle and swing) | `archive`; tag **P. AVRA / 13 DOORS** |
| **Rusk Veil** | Tan face, dark sideburns, flat folded white paper cap, cream envelope coat with dog-ear shoulder, lower folded corner, diagonal fold seam and red wax seal, hands holding an envelope | Folded envelope coat and paper cap | paper/envelope (folds and lifts) | `archive`; tag **R. VEIL / BLANK** |
| **Taro Esch** | Broad brown face, big ears, dark crop, two brass/teal goggles on forehead, red-brown cheek smudge, burnt-orange huge coat, dark riveted apron and straps, big hand, grey steel tuning fork | Biggest rounded shoulders and tall tuning fork | fork (hums and vibrates) | `iron` girders/rivets; tag **T. ESCH / 4 TONNES** |
| **Veyr Radio** | A machine, not a person: wooden radio cabinet, brass trim, cream faceplate, knobs, two round tuning-dial eyes, brass brow bars, speaker-grille mouth, antenna and side sound marks | Whole radio box with grille mouth | antenna (tilts) | `broadcast` wood/dial frame; **VEYR RADIO / 7.98** |
| **Venn** | Cut-out sepia photo with a torn hole where the face should be, dark wet hair, damp blue-grey coat, white collar, return ticket with red punch in pocket | Blank torn face hole + large brass paper clip across it (joke) | paper/ticket flutter | `archive`; **VENN — FACE NOT FILED**; paper clip over the missing face |
| **The Clerk (you)** | Back view, angular dark quiff, blue pressed jacket, white collar, red lanyard, gold-framed staff badge with silhouette icon, cream cuffs | Back of head only; red lanyard badge | paper | `badge-clerk`; **YOU — CLERK (UNPAID)** |
| **The Commissioner (you)** | Back view, wider dark-teal coat, grey temples, gold epaulettes, gold chain of office with red-and-gold seal medallion, red hem band | Back + chain medallion | ticket | `badge-commissioner`; **YOU — COMMISSIONER (?)** |
| **The Director (you)** | Back view, largest maroon ceremonial coat, gold high shoulder trim, hem and collar, red sash across the back, heavy gold chain with large seal, grey temples | Back + heavy chain and seal | watch | `badge-director`; **YOU — DIRECTOR (ACTING)** |

### Twelve people at the window

These follow the D64 street families and faces. Each has two drawn moods and an office frame (`complaint-porter`, `complaint-conductor`, `complaint-reader`); the `publicMap` in `Portraits.json` maps every speaker in `Overheard.json` (21 trade labels) to one of the twelve.

| Portrait | 3D reference | Drawn moods | Big thing / prop |
| --- | --- | --- | --- |
| Porter 1 / Rain scarf (`porter-scarf`) | Older woman, white hair/scarf, ochre coat, tan canopy | Neutral, Suspicious | Flat tan canopy, tagged satchel |
| Porter 2 / Rain long coat (`porter-longcoat`) | Tall pale woman, long dark hair, slate long coat, teal bag/canopy | Neutral, Exhausted | Dome teal canopy, long hair, teal satchel |
| Porter 3 / Rain rolled sleeves (`porter-crops`) | Stocky man, short dark crop, burnt-orange coat, bare rolled forearms | Neutral, Smug | Tilted cream canopy, satchel |
| Porter 4 / Rain bun (`porter-bun`) | Black woman, high bun, red coat, tan bag | Neutral, Delighted | Ruffled round canopy with hanging beads, tan tote |
| Conductor 1 / Permit retiree (`conductor-retiree`) | Older bald man with white side hair, long navy coat, cream collar, permit paper, satchel | Neutral, Sulking | Bald crown with white puffs and raised coat collar, permit paper |
| Conductor 2 / Permit bob (`conductor-bob`) | Black woman, bob, teal short coat, gold strap, satchel + permit | Neutral, Alarmed | Broad bob, flared teal coat, satchel with permit |
| Conductor 3 / Permit short coat (`conductor-cap`) | Pale woman, cream cap, blue flared short coat with gold trim, permit | Neutral, Delighted | Wide pale cap with brim, triangle metal trim, flared coat |
| Conductor 4 / Permit wrap (`conductor-wrap`) | Older woman, grey hair, pale blue wrap, ochre long coat, teal satchel, permit | Neutral, Exhausted | Blue head-wrap with cape and hanging scarf tail, satchel + permit |
| Reader 1 / Form bun (`reader-bun`) | Woman, dark bun, teal long dress, dark shoulder bag, form | Neutral, Suspicious | High bun with crossed gold hair sticks, form |
| Reader 2 / Form vest (`reader-vest`) | Older balding man, brown side hair, ochre vest over cream shirt, blue trousers, satchel, form | Neutral, Smug | Balding sides, big left satchel, cream form in right hand |
| Reader 3 / Form elder (`reader-elder`) | Elder woman, long white hair, red long dress, cream shawl, form | Neutral, Sulking | Long white hair, pointed cream shawl wings, form |
| Reader 4 / Form braid (`reader-braid`) | Woman, long brown braid, teal short coat, pale shoulder bag, form | Neutral, Alarmed | Long braid looping out to the right with gold tie, form |

## Frames and small jokes

Thirteen shared frame styles, each a `FrameDef` with `bg`, `back` and `over` ops: `counter` (Malk, Vale), `archive` (Ilk, Avra, Veil, Venn), `lantern` (Voss), `iron` (Esch), `director` (Sable), `tram` (Quen), `broadcast` (Radio), `badge-clerk`, `badge-commissioner`, `badge-director`, `complaint-porter`, `complaint-conductor`, `complaint-reader`. Per-portrait `joke` ops draw the wrong/odd name label plates and, on Venn, a five-bar brass paper clip over the missing face. Malk and Vale's name labels are swapped; Sable's plate says `THE CHAIR`; the player's say `CLERK (UNPAID)`, `COMMISSIONER (?)`, `DIRECTOR (ACTING)`.

## Checks run here

```
node tools/PictureLab/build-portraits.js
# Wrote 26 portraits, 13 frames; deterministic JSON + preview page

node tools/PictureLab/check-portraits.js
# PASS: 26 portraits, 13 frames, 102 drawn moods, 25989 checks.
# cast 9 x 7 moods, radio, Venn (face missing, paper clip), 3 faceless player roles, 12 public x 2;
# every script speaker has a face; max 45 shapes (limit 45).
# 34px cast chip colours weakest pair avra vs veil 38.5%;
# 34px public chip colours weakest pair porter-crops vs reader-bun 27.4%;
# cast silhouettes weakest pair quen vs veil 6.3%;
# public silhouettes weakest pair conductor-bob vs conductor-wrap 2.5%

dotnet run --project Validation/Verify.csproj
# exit 0; PASS D108: 26 portrait motion checks
```

Also done offline, without opening Unity: `Core/PortraitMotion.cs` + `UI/Portraits.cs` compiled cleanly (`0 warnings, 0 errors`) in a temporary `netstandard2.1` project against the installed Unity 6000.7.1 `UnityEngine.CoreModule.dll`, `UnityEngine.UI.dll` and `UnityEngine.JSONSerializeModule.dll` with a stub `Letterpress`. The full UI assembly was not built because Unity was not opened. Evidence images generated from `Portraits.json` with headless Chrome are in `docs/reviews/D108-portraits/` (`full-sheet.png` 1617×2792, `silhouettes.png` 1617×740, `beside-3d.png` 1697×1473, `sizes.png` / `sizes-high-contrast.png` 1500×838, `motion-live.png` / `motion-reduced.png` 1500×615, `frames.png` 1500×448).

## The three weakest portraits, honestly

1. **Lio Quen vs Rusk Veil in silhouette.** Their black masks are the closest pair of the nine (6.3% of an 80×95 mask differs) because both are slim upright coats under a brimmed hat. Colour and props separate them easily (blue cap + gold watch vs white paper cap + envelope), but in pure silhouette Quen's split tails and Veil's dog-ear shoulder should be exaggerated further if Humza wants an instant read at tiny size.
2. **Conductor 2 (bob) vs Conductor 4 (wrap).** The weakest public silhouette pair (2.5% difference in the 80×80 mask): both end up as a rounded head + coat + bag mass. Their faces, hair colours and head-wraps differ in colour, but the cut-paper outline could use more asymmetry (e.g. a much larger coat flare or higher shoulder for one).
3. **Conductor 1 (retiree) vs Reader 2 (vest).** Both are balding men with a similar head oval; before colour their 34 px masks were only 2.9% apart. The coloured chips are clearly different (white side puffs and navy coat vs brown side hair, ochre vest and left satchel), but the bare face shapes are the least distinct pair in the set. Glasses or a stronger ear/jaw cut on Reader 2 would be the next redraw.

Runner-up notes: Malk's cup is small at Card size; Sable's medals are a single scalloped plate at 34 px; Esch's goggles are partly hidden by the cap-like hair from far away. None affects Chip legibility in the colour check (weakest cast pair 38.5% different).

## Handoff to Claude — exact places on each page

Load once after `pictures=Pictures.Load()` (e.g. a `Portraits portraits;` field in `Session`): `portraits ??= Portraits.Load();`. Use `var id = portraits.IdForSpeaker(speaker);` / `portraits.Find(name)`. Resolve a mood with `portraits.MoodFor(id, expression)`; for a live line use `Performance(speech.Caption).expression.ToString()`, otherwise `"Neutral"`. Every `Draw` call returns a `PortraitView`; keep it with the page, call `view.Pose(motion.Tick(Time.unscaledDeltaTime, talking))` each frame (never redraw for motion), and call `motion.SetMood(portraits.MoodFor(id, expression))` when the line/caption changes; if it returns true and the page is not already redrawn, call `Draw()` so the new mood shapes appear. With `prefs.calm` pass `ReducedMotion = true` and `calm: true` (rest pose; changing mood still swaps on redraw). Views become invalid after the next `ui.ResetPage()`/`Draw()`; recreate them there.

| Page | File / lines | Exact placement |
| --- | --- | --- |
| **Case page — speaker** (`Mode.Card`) | `Gameplay/Flow.cs` 406–450 (`Current.speaker`, `hasPic`) | When `hasPic` is **true**, do not cover the right-hand picture: draw `Chip(ui, id, expr, 148, 52, mood, prefs.calm)` in the sheet's top-left corner (34×34 at the left end of the kicker bar, before the 176px red bar). When `hasPic` is **false**, also draw `Bust(ui, id, expr, 1104, 292, mood, prefs.calm)` (150×180 on the right dark margin; choices end at x=1091 so it is clear). If `Current.speaker` resolves to no portrait, draw nothing. |
| **Stamped reply — speaker** (`Mode.Stamp`) | `Gameplay/Flow.cs` 451–473 (`stampedCard.speaker`, `hasStampedPic`) | Always draw the same `Chip(ui, id, expr, 148, 52, …)`. If `!hasStampedPic` and a larger face is wanted, also draw `Card(ui, id, expr, 1104, 280, …)` on the free right margin; never when `hasStampedPic` is true. |
| **Journal** | `Gameplay/Flow.cs` 484–504 | For the viewed day's visitor `entry.visitor` (always one of the nine), draw `Card(ui, id, "Neutral", 1152, 286, null, prefs.calm)` (64×76 on the dark right margin; the sheet ends at x=1138, choices end at x=1088). One per page. |
| **Note / memo** | `Gameplay/Flow.cs` 505–509 + `Letterpress.Memo` 732–751 | `Memo` computes `slip/mid` widths `w=760/880/996`, `h=194+bh+78`, `x=(1280-w)/2`, `y=(720-h)/2`. If `portraits.IdForSpeaker(title)` resolves, draw `Card(ui, id, "Neutral", x + w - 78, y + 8, null, prefs.calm)` — top-right corner of the memo sheet; title words end at `x+w-80`, so it only overlaps the slab background. |
| **Carbons** (`Mode.Carbon`) | `Gameplay/Carbon.cs` `DrawSheet` 54–70 | Draw `Card(ui, "venn", "Neutral", 1150, 292, null, prefs.calm)` on the right dark margin (sheet ends 1138) — Venn's missing-face photo beside the third copy. |
| **Complaints window slips** | `Gameplay/Grille.cs` `DrawGrille` 113–155 (`rushPhase==1`) | Replace the hand-built citizen boxes on lines 120–125 with `Card(ui, portraits.PublicForText(grille.Complaint), bad0 ? "Suspicious" : "Neutral", px - 32, 130, …)` (64×76 at the glass; `px = 1016 - slipSlide`; the iron bars at 846/1066 stay drawn in front on lines 127). Keep the existing queue silhouettes or use `Chip` 34×34 at each queue box `(qx, 156+q*4+20)` with `PublicFor(state.Day, grille.Index + q + 1)`. On the briefing (`rushPhase==0`) put one `Chip` of `PublicFor(state.Day, 0)` at `(1068, 56)` in the kicker bar if a face is wanted. |
| **Confidential file** | `Gameplay/Briefing.cs` `Dossier` 21–38 | `Card(ui, "vale", "Smug", 1150, 270, null, prefs.calm)` on the dark right margin (sheet ends 1138; text ends 1090). If a single small face is preferred inside the sheet, `Chip(ui, "vale", "Neutral", 1080, 54, …)` fits the top-right corner of the kicker bar without touching its 644px red slab. |
| **Credits** | `Gameplay/Forms.cs` `DrawForm` 19–37 and `Gameplay/Flow.cs` `Mode.Credits` 475–480 | `DrawForm`: on every page put `Chip` of the page's subject in the kicker right end at `(1074, 56)` — page 0 the current rank player id, page 1 the player id, page 2 the first staff face (`vale`), page 3 `esch`; and on `sheet==2` ("Staff and nuisances") narrow the entry text from width 688 to 520 (`x=404..924`) and place the nine cast as a 3×3 block of `Chip`s at `x = 942 + (i%3)*38`, `y = 198 + (i/3)*38` (34×34, 4px gaps; last ends 1052×310, inside the sheet and clear of the narrowed text). `Mode.Credits`: narrow the three text lines to `bodyWidth=760` (so text ends x=946) and draw the player's rank `Bust` at `(1084, 180)` right side: `state.Grade==2 ? "player-director" : state.Grade==1 ? "player-commissioner" : "player-clerk"`. |
| **Captions — live telephone** | `Gameplay/Flow.cs` 511–527 | Keep `bool face=booth.Connect(line?.speaker)` and line 519 `if(face) ui.Picture(booth.Tube,12,538,120,144);` exactly as is. **Never draw a portrait when `face` is true** — live 3D telephone wins for that line. |
| **Captions — nobody on the telephone** | `Gameplay/Flow.cs` 519–520 | In the `else` branch (outside `if(face)`), if `line != null` and `portraits.IdForSpeaker(line.speaker)` is non-null (e.g. Veyr Radio), draw `Bust(ui, id, expr, -2, 508, mood, prefs.calm)` (150×180, just above the `TANNOY` / `LINE OPEN` label at y690) in place of `ui.Logo(40,568,64,Red,Base)`. Leave the existing red frame slab/box around it. |
| **Street mutters** | `Gameplay/Overhear.cs` `DrawMutter` 38–42 | `var mid = portraits.IdForSpeaker(line.speaker) ?? portraits.PublicForText(line.text);` then `Chip(ui, mid, "Neutral", 190, 668, null, prefs.calm)` (34×34, 6px left of the slip's x=230 edge, vertically centred in its 42px height). Only for the mutter slip, never over the live 3D picture. |
| **Optional: Appraisal / player** | `Gameplay/Campaign.cs` `Appraisal` 102–130 | Draw `Card(ui, rankId, "Neutral", 1150, 200, null, prefs.calm)` on the dark right margin (text width 908 ends x=1094; choices end x=1088). |

`Portraits.Chip` crops the head, eyes, brows and mouth to a centred square automatically (`ChipBox`), so no head-only flag is needed in the handoff. `PublicFor`/`PublicForText` are deterministic: the same complaint text always gets the same public face.

## Limitations

- No Unity Editor, no full Unity assembly compile, no PlayMode run and no human playtest. Visual approval is from the SVG preview/contact sheets (`docs/reviews/D108-portraits/`); the `PortraitView` transform signs (grid +y down, `-PropRot` for clockwise) match the preview by construction but are not engine-verified.
- `UI/Portraits.cs` is a drawer only; wiring it into `Session`/`Flow` and deciding the final overlap on real pages is Claude's join (coordinates above are the safe handoff).
- The SVG preview shows 160×190 shapes at browser scale; Unity's `Letterpress` text snapping (`Nearest`) and `Cutout` soft edges will make frame text slightly different from the browser font.
- `Portraits.json` is generated by `tools/PictureLab/build-portraits.js`; edit the builder and rerun it rather than hand-editing JSON.

## Checkpoint

- Branch pushed: `opencode/D108-portraits`, draft PR only, not merged or deployed.
- Next: Claude joins placement and motion in `Flow.cs`, `Carbon.cs`, `Grille.cs`, `Briefing.cs`, `Forms.cs`, `Overhear.cs` using the table above; run Unity compile/PlayMode and look at the real 720/1080 pages.
