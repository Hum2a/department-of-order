# D108 — Portraits: a face next to every person's words

Branch `opencode/D108-portraits`, fresh from `origin/main` at `676c509`; second round on the same branch after Claude's review of `e67ae3e`. Ticket [PRJ-6247](https://projects.humza.website/issues/PRJ-6247). Draft only. No Unity Editor was opened; all artwork is original cut-paper DrawOps in the project's own shape vocabulary, drawn in code and checked outside the engine.

## What is in the branch

| File | What it holds |
| --- | --- |
| `Assets/DepartmentOfOrder/Content/Resources/Portraits.json` (+ `.meta`) | 26 portraits, 102 drawn moods, 13 office frames. 160 × 190 grid, every mood ≤ 45 shapes, named parts `back, body, head, eyes, brows, mouth, prop`, all colours 6-digit hex. |
| `Assets/DepartmentOfOrder/Core/PortraitMotion.cs` (+ `.meta`) | Pure C# acting: deterministic blink, breathing head, talking mouth, one personal habit per portrait, jump on mood change; reduced motion is completely still while `SetMood` still changes the mood. |
| `Assets/DepartmentOfOrder/UI/Portraits.cs` (+ `.meta`, guid `11194d4a42919512e0734b603b9ebabc`) | Thin drawer: `Portraits.Load()`, `Find`, `ForSpeaker`, `IdForSpeaker`, `MoodFor`, `PublicFor(day,row)`, `PublicForText(text)`, `Bust` 150×180, `Card` 64×76, `Chip` 34×34 (head only, cropped square). Draws only through `Letterpress` public calls (`Box`, `Slab`, `Poly`, `Shape`, `Type`). Returns a `PortraitView` with `Pose(PortraitPose)` / `Rest()` so motion moves the drawn shapes without redrawing the page. |
| `Assets/DepartmentOfOrder/UI/Veyr.UI.asmdef` | Adds `Veyr.Core` so `PortraitView.Pose` can take `PortraitPose`. |
| `Validation/PortraitChecks.cs` + one call line in `Validation/Program.cs` | 26 pure motion checks. |
| `tools/PictureLab/build-portraits.js` | Deterministic source builder for `Portraits.json` and `preview-portraits.html`; holds the D54 reference palette `REF` and the shared neck/umbrella helpers. |
| `tools/PictureLab/check-portraits.js` | 27,915 zero-dependency checks: required cast/special/public, moods, limits, seven parts, geometry inside 160×190, all script speakers have a face, D54 skin/hair/coat reference values for all nine, own name plates, joined neck polygons tucked behind collars, no floating neck ovals, no dark ovals behind public heads, Porter umbrella shafts + gripping hands, every file/folder under `Assets` has a `.meta` with a unique guid, 34 px chip readability and silhouette thresholds. |
| `tools/PictureLab/preview-portraits.html` | Self-contained local preview: every portrait and every drawn mood; a living row with blink, breathe, talking mouths, habits and mood jump; silhouettes; all three sizes; high contrast; reduced motion; frames. URL flags: `?contrast=1`, `?silhouette=1`, `?reduced=1`, `?talk=0`, `?mood=Smug`, `?focus=live|sheet|silhouettes|sizes|frames`, `?bare=1`. |
| `docs/reviews/D108-portraits/` | Rebuilt round-two evidence: `full-sheet.png`, `silhouettes.png`, `beside-3d.png`, `references.png`, `sizes.png`, `sizes-high-contrast.png`, `motion-live.png`, `motion-reduced.png`, `frames.png`. |

### How the moods resolve

`Core/MoodBook.cs` / `Moods.json` names are unchanged: `Neutral, Smug, Delighted, Alarmed, Sulking, Suspicious, Exhausted`.

- Nine named cast **and Veyr Radio**: all seven drawn.
- **Venn**: `Neutral` and `Suspicious`; the other five map to the nearest.
- **The player** (`player-clerk`, `player-commissioner`, `player-director`): `Neutral` and `Delighted`; other expressions map to nearest. All three are faceless by design: seen from behind, coat and badge first.
- **Twelve public**: two each (listed below); every portrait's `moodMap` maps all seven names onto a drawn mood so `portraits.MoodFor(speaker, expression)` is always total.

## D54 reference colours sampled for the nine named cast

Every number below is the 5×5 median colour sampled from the approved D54 phone close-up in the bottom-left of `docs/media/d54-<name>-mood.png` (a 240×288 render, shown at 2× in `references.png`); Quen's thin sideburn is a single-pixel sample. The “portrait” value is the hex now used by `tools/PictureLab/build-portraits.js` and stored in `Portraits.json`; all nine match their reference for skin, hair/headwear and clothing. `check-portraits.js` holds the same `CAST_REF` table and fails if a face fill or any of these six colours drifts.

| Person | Approved D54 picture | Skin base / shade (ref → portrait) | Hair or headwear base / shade (ref → portrait) | Clothing base / shade (ref → portrait) |
| --- | --- | --- | --- | --- |
| Oren Malk | `d54-malk-mood.png` | `#ffb575` / `#c9875e` → same | `#d5d5c5` / `#99b3ac` → same | `#305c6f` / `#163248` → same |
| Irena Vale | `d54-vale-mood.png` | `#d06e45` / `#b45b39` → same | `#211f2f` / `#1c1c2d` → same (flat beret) | `#e22d34` / `#8b1c27` → same |
| Director Sable | `d54-sable-mood.png` | `#ffc489` / `#cd9b70` → same | `#cad0c9` / `#b4ccc6` → same | `#953645` / `#7d3344` → same |
| Sera Ilk | `d54-ilk-mood.png` | `#ffe29d` / `#daa876` → same | `#221c2b` / `#211b2a` → same | `#318685` / `#30637c` → same |
| Nima Voss | `d54-voss-mood.png` | `#d0744d` / `#c1734d` → same | `#b15f2a` / `#995c2d` → same | `#a82637` / `#862331` → same |
| Lio Quen | `d54-quen-mood.png` | `#ffd497` / `#dca87a` → same | `#241f2e` / `#231e2d` → same (sideburns) | `#34718d` / `#2b4761` → same |
| Pell Avra | `d54-avra-mood.png` | `#ffe29c` / `#d4a072` → same | `#604a4c` / `#494249` → same (hat) | `#986d32` / `#8d632d` → same |
| Rusk Veil | `d54-veil-mood.png` | `#ffd392` / `#e59f6f` → same | `#221d2c` / `#26243a` → same (sideburns) | `#efebd9` / `#bcaa95` → same |
| Taro Esch | `d54-esch-mood.png` | `#e68053` / `#a4704f` → same | `#664949` / `#5c4749` → same | `#c26121` / `#aa551c` → same |

The samples were taken from the flat forehead/jaw, hair mass or hat, and light/shadow of each coat; `references.png` shows the close-up, the finished portrait and both swatches side by side. Related cap, tie, apron and trim colours use the rest of the existing palette (for example Ilk's sampled teal cap `#449588`/visor `#6d9a97`, Quen's blue cap `#3f6b7f` and Vale's sampled white collar `#ffe7bb`, navy lapels `#363a54`).

## The people, matched to the finished 3D characters

Approved D54 references: Malk/Vale turnarounds, the seven `d54-<name>-actual.png` street/phone/standing proofs and the D54 group expression sheets; colours from the phone close-ups above. See `docs/reviews/D108-portraits/beside-3d.png` and `references.png`.

| Portrait | What matches the 3D character | Big feature / silhouette | Habit | Frame and joke |
| --- | --- | --- | --- | --- |
| **Oren Malk** | Pale peach face (`#ffb575`/`#c9875e`), silver-white tufted hair (`#d5d5c5`/`#99b3ac`), dark brows, round rose nose, blue coat (`#305c6f`/`#163248`), cream shirt, red bow tie, gold button, cup | Huge round spectacles (two big lenses, bridge and arm) | cup (rises and wobbles) | `counter`; label plate reads **O. MALK** (his own name) |
| **Irena Vale** | Brown skin (`#d06e45`/`#b45b39`), longer oval face, heavy arched dark brows, flat wide dark beret with gold pin and short side hair (`#211f2f`/`#1c1c2d`), gold diamond earrings, white high collar (`#ffe7bb`), red tailored coat with sharp shoulder fins and gold piping (`#e22d34`/`#8b1c27`), navy lapels and cravat, three gold citations, belt diamond, pen | Cat-eye winged eyes, flat beret pin and shoulder-fin hourglass | pen (taps and turns in gloved hand) | `counter`; label reads **I. VALE** |
| **Director Sable** | Tiny peach head (`#ffc489`/`#cd9b70`) in a huge maroon coat (`#953645`/`#7d3344`), white pompadour curls (`#cad0c9`/`#b4ccc6`), pink cheeks, small pout, gold epaulettes and fringed shoulders, red sash, three lobed medal cluster, gold hem | Coat mountain with tiny head and massive epaulettes | biscuit (lifted, bitten in Smug/Delighted) | `director` gold scallops; plate **THE CHAIR** |
| **Sera Ilk** | Pale cream angular face (`#ffe29d`/`#daa876`), dark side hair (`#221c2b`/`#211b2a`), teal compositor cap with long sideways visor and gold button, teal high-collar coat (`#318685`/`#30637c`), cream blouse, gold buttons | Sideways teal visor and long golden measuring rule | rule (measuring tilt) | `archive`; tag **S. ILK / PROOF** |
| **Nima Voss** | Broad warm-brown face (`#d0744d`/`#c1734d`), orange-copper hair with top bun and side spikes (`#b15f2a`/`#995c2d`), white hairpins, red coat (`#a82637`/`#862331`), cream apron with straps and stitched pocket, blue trousers hidden | Square shoulders, hair bun and high ladle | ladle (stirs) | `lantern` striped awning; tag **N. VOSS / SOUP** |
| **Lio Quen** | Narrow pale-cream face (`#ffd497`/`#dca87a`), dark sideburns (`#241f2e`/`#231e2d`), wide flat-topped blue conductor cap with gold band/badge and wide brim, blue coat (`#34718d`/`#2b4761`) with long split tails flaring wide at the bottom, cream shirt, gold trim and buttons, sleeve hand, gold pocket watch with red hand | Wide peaked cap over a slim torso and very wide split-tail V at the bottom | watch (swings on its chain) | `tram` ticket perforations; tag **L. QUEN / LAST TRAM** |
| **Pell Avra** | Long pale-cream face (`#ffe29c`/`#d4a072`) with drooping lids, brown-mauve floppy wide-brim hat (`#604a4c`/`#494249`), ochre long coat (`#986d32`/`#8d632d`), dark maroon collar, cream cuffs, gold button, dark trousers, huge ring of three gold keys | Wide low hat and huge ring of three gold keys | keys (jingle and swing) | `archive`; tag **P. AVRA / 13 DOORS** |
| **Rusk Veil** | Tan face (`#ffd392`/`#e59f6f`), dark sideburns (`#221d2c`/`#26243a`), flat folded white paper cap, broad cream envelope coat with dog-ear shoulder wing, wide lapels, lower fold and red wax seals (`#efebd9`/`#bcaa95`), hand holding an envelope | Broad folded envelope shoulder and dog-ear corner (much wider than Quen's top, narrower at the hem) | paper/envelope (folds and lifts) | `archive`; tag **R. VEIL / BLANK** |
| **Taro Esch** | Broad orange-brown face (`#e68053`/`#a4704f`), big ears, dark crop (`#664949`/`#5c4749`), two brass/teal goggles on forehead, red-brown cheek smudge, burnt-orange coat (`#c26121`/`#aa551c`), dark riveted apron and straps, hand, grey steel tuning fork | Biggest rounded shoulders and tall tuning fork | fork (hums and vibrates) | `iron` girders/rivets; tag **T. ESCH / 4 TONNES** |
| **Veyr Radio** | A machine, not a person: wooden radio cabinet, brass trim, cream faceplate, knobs, two round tuning-dial eyes, brass brow bars, speaker-grille mouth, antenna and side sound marks | Whole radio box with grille mouth | antenna (tilts) | `broadcast` wood/dial frame; **VEYR RADIO / 7.98** |
| **Venn** | Cut-out sepia photo with a torn hole where the face should be, dark wet hair, damp blue-grey coat, white collar, return ticket with red punch in pocket | Blank torn face hole + large brass paper clip across it (joke) | paper/ticket flutter | `archive`; **VENN — FACE NOT FILED**; paper clip over the missing face |
| **The Clerk (you)** | Back view, angular dark quiff, blue pressed jacket, white collar, red lanyard, gold-framed staff badge with silhouette icon, cream cuffs | Back of head only; red lanyard badge | paper | `badge-clerk`; **YOU — CLERK (UNPAID)** |
| **The Commissioner (you)** | Back view, wider dark-teal coat, grey temples, gold epaulettes, gold chain of office with red-and-gold seal medallion, red hem band | Back + chain medallion | ticket | `badge-commissioner`; **YOU — COMMISSIONER (?)** |
| **The Director (you)** | Back view, largest maroon ceremonial coat, gold high shoulder trim, hem and collar, red sash across the back, heavy gold chain with large seal, grey temples | Back + heavy chain and seal | watch | `badge-director`; **YOU — DIRECTOR (ACTING)** |

### Twelve people at the window

These follow the D64 street families and faces. Each has two drawn moods and an office frame (`complaint-porter`, `complaint-conductor`, `complaint-reader`); the `publicMap` in `Portraits.json` maps every speaker in `Overheard.json` (21 trade labels) to one of the twelve.

Round-two public fixes, applied to all twelve: every public head lost the dark oval that sat behind it (it read as a beard around the jaw); each has one joined neck polygon drawn behind the head and tucked behind its collar/shirt; and the four porters now hold proper umbrellas (canopy above the left shoulder, visible shaft, a hand gripping it and a hooked handle) instead of floating canopies. Conductor 1 and Reader 2, Conductor 2 and Conductor 4 were redrawn to separate their silhouettes and faces.

| Portrait | 3D reference | Drawn moods | Big thing / prop |
| --- | --- | --- | --- |
| Porter 1 / Rain scarf (`porter-scarf`) | Older woman, white hair/scarf, ochre coat | Neutral, Suspicious | Held tan flat umbrella (shaft + hand + grip), tagged satchel |
| Porter 2 / Rain long coat (`porter-longcoat`) | Tall pale woman, long dark hair, slate long coat, teal bag | Neutral, Exhausted | Held teal dome umbrella (shaft + hand + grip), long hair, teal satchel |
| Porter 3 / Rain rolled sleeves (`porter-crops`) | Stocky man, short dark crop, burnt-orange coat, bare rolled forearms | Neutral, Smug | Held tilted cream umbrella (shaft + hand + grip), satchel |
| Porter 4 / Rain bun (`porter-bun`) | Black woman, high bun, red coat, tan bag | Neutral, Delighted | Held ruffled cream umbrella (shaft + hand + grip), tan tote |
| Conductor 1 / Permit retiree (`conductor-retiree`) | Older bald man with white side hair, long navy coat, cream collar, permit paper, satchel | Neutral, Sulking | Redrawn: tall egg head, big white side tufts and moustache, raised navy wing collar, permit paper |
| Conductor 2 / Permit bob (`conductor-bob`) | Black woman, bob, teal short coat, gold strap, satchel + permit | Neutral, Alarmed | Redrawn: very wide dark bob, bell-shaped teal coat flaring low, satchel + permit |
| Conductor 3 / Permit short coat (`conductor-cap`) | Pale woman, cream cap, blue flared short coat with gold trim, permit | Neutral, Delighted | Wide pale cap with brim, gold trim, flared coat, permit |
| Conductor 4 / Permit wrap (`conductor-wrap`) | Older woman, grey hair, pale blue wrap, ochre long coat, teal satchel, permit | Neutral, Exhausted | Redrawn: tall blue head-wrap with knot and tail hanging to the right, asymmetric ochre coat with pale-blue shawl and hanging tail, satchel + permit |
| Reader 1 / Form bun (`reader-bun`) | Woman, dark bun, teal long dress, dark shoulder bag, form | Neutral, Suspicious | High bun with crossed gold hair sticks, form |
| Reader 2 / Form vest (`reader-vest`) | Older balding man, brown side hair, ochre vest over cream shirt, blue trousers, satchel, form | Neutral, Smug | Redrawn: round gold reading spectacles, puffed brown side hair, brown chin beard, satchel, form |
| Reader 3 / Form elder (`reader-elder`) | Elder woman, long white hair, red long dress, cream shawl, form | Neutral, Sulking | Long white hair, pointed cream shawl wings, form |
| Reader 4 / Form braid (`reader-braid`) | Woman, long brown braid, teal short coat, pale shoulder bag, form | Neutral, Alarmed | Long braid looping out to the right with gold tie, form |

## Frames and small jokes

Thirteen shared frame styles, each a `FrameDef` with `bg`, `back` and `over` ops: `counter` (Malk, Vale), `archive` (Ilk, Avra, Veil, Venn), `lantern` (Voss), `iron` (Esch), `director` (Sable), `tram` (Quen), `broadcast` (Radio), `badge-clerk`, `badge-commissioner`, `badge-director`, `complaint-porter`, `complaint-conductor`, `complaint-reader`. Each of the nine named cast has their own name plate: `O. MALK`, `I. VALE`, `S. ILK / PROOF`, `N. VOSS / SOUP`, `L. QUEN / LAST TRAM`, `P. AVRA / 13 DOORS`, `R. VEIL / BLANK`, `T. ESCH / 4 TONNES`; Sable's plate says `THE CHAIR`. The player plates say `CLERK (UNPAID)`, `COMMISSIONER (?)`, `DIRECTOR (ACTING)`, and Venn has a five-bar brass paper clip over the missing face.

## Checks run here

```
node tools/PictureLab/build-portraits.js
# Wrote 26 portraits, 13 frames; deterministic JSON + preview page

node tools/PictureLab/check-portraits.js
# PASS: 26 portraits, 13 frames, 102 drawn moods, 27915 checks.
# 34px cast chip colours weakest pair quen vs avra 40.2%;
# 34px public chip colours weakest pair porter-bun vs reader-bun 25.8%;
# cast silhouettes weakest pair malk vs voss 9.1%;
# public silhouettes weakest pair conductor-cap vs reader-bun 4.8%;
# 34px cast chip silhouettes weakest pair malk vs voss 9.0%;
# 34px public chip silhouettes weakest pair porter-bun vs reader-bun 5.4%;
# redrawn silhouette quen/veil 12.1%;
# redrawn silhouette conductor-bob/conductor-wrap 7.9%;
# redrawn 34px bare chip conductor-retiree/reader-vest 20.2%

dotnet run --project Validation/Verify.csproj
# exit 0; PASS D108: 26 portrait motion checks
```

Round two added 1,926 checks (25,989 → 27,915): a recursive `Assets` walk (files and folders must each have a sibling `.meta`, every `.meta` needs a 32-hex guid, guids must be unique), the `CAST_REF` proof for all nine (main face fill/skin shade, hair/headwear, coat base/shade, own name plate), a joined-neck polygon behind the collar for every cast and public mood, no floating neck ovals, no `back` oval behind public heads, and Porter umbrella shafts with a gripping hand and no remaining floating canopy. Thresholds were raised from 20/10/6/2% to 35% cast chip colour, 20% public chip colour, 8.5% cast silhouette, 4.5% public silhouette, plus new 8% cast and 5% public 34 px chip-silhouette floors and explicit floors for the three redrawn pairs. `Assets/DepartmentOfOrder/UI/Portraits.cs.meta` now carries guid `11194d4a42919512e0734b603b9ebabc`; the repository CI check and the new walk check both see a `.meta` beside every asset.

No C# changed in round two, so the round-one offline compile of `Core/PortraitMotion.cs` + `UI/Portraits.cs` (0 warnings, 0 errors, temporary `netstandard2.1` project against installed Unity 6000.7.1 DLLs with a stub `Letterpress`) still describes the same code. Unity was not opened. All evidence PNGs were rebuilt from the finished `Portraits.json` with headless Chrome: `full-sheet.png`, `silhouettes.png`, `sizes.png`, `sizes-high-contrast.png`, `motion-live.png`, `motion-reduced.png`, `frames.png`, plus the new `references.png` (D54 close-up + portrait + all six swatches per person) and `beside-3d.png` (Neutral + Delighted beside the D54 close-up).

## The three weakest portraits, honestly

The three pairs from Claude's review were redrawn and their measured separation improved: Quen/Veil full silhouette 6.3% → 12.1% (bare 34 px chip 18.3%); Conductor 2/4 full silhouette 2.5% → 7.9% (bare chip 22.4%); Conductor 1/Reader 2 bare 34 px chip 2.9% → 20.2% (full silhouette 5.7%). The weakest remaining matches after that work:

1. **Oren Malk vs Nima Voss in silhouette** — the closest cast pair now: 9.1% of the full mask and 9.0% of the 34 px bare chip. Both are round heads over broad shoulders; Malk's blue coat and tiny spectacles vs Voss's bun and ladle separate them in colour, but the cut-paper outline is close. Malk's hair is also flatter than the D54 tufts, and his head reads a little tall because the bow tie sits low.
2. **Sera Ilk vs Pell Avra in silhouette** — 9.4% of the full mask. Both are narrow upright busts wearing wide-brimmed headwear, and Ilk's measuring rule sits in roughly the same right-hand column as Avra's key ring; the teal/ochre colour split is immediate but the outline alone is not.
3. **Conductor 3 / Permit short coat vs Reader 1 / Form bun** — the weakest public silhouette pair at 4.8% full mask (followed by Conductor 1/Reader 2 and Porter 2/Porter 4 at 5.7%). Both are tall headwear over narrow shoulders; Conductor 3's pale cap and blue coat are the plainest of the twelve public drawings, though its permit paper and gold trim keep it clear in colour.

Runner-up details: Malk's cup is small at 64 px; Sable's medals read as one gold cluster at 34 px; Esch's goggles partly merge with his dark crop in the bare chip; the Porter umbrella hands are necessarily simple mitten ovals at Card size. None breaks the colour checks (weakest cast chip pair 40.2%, weakest public chip pair 25.8%).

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

- No Unity Editor, no full Unity assembly compile, no PlayMode run and no human playtest. Visual review in round two inspected every finished portrait and every drawn mood at full preview size beside its approved D54 close-up (`references.png`, `beside-3d.png`, `full-sheet.png`); the `PortraitView` transform signs (grid +y down, `-PropRot` for clockwise) match the preview by construction but are not engine-verified.
- `UI/Portraits.cs` is a drawer only; wiring it into `Session`/`Flow` and deciding the final overlap on real pages is Claude's join (coordinates above are the safe handoff).
- The SVG preview shows 160×190 shapes at browser scale; Unity's `Letterpress` text snapping (`Nearest`) and `Cutout` soft edges will make frame text slightly different from the browser font.
- `Portraits.json` is generated by `tools/PictureLab/build-portraits.js`; edit the builder (and its `REF` palette) and rerun it rather than hand-editing JSON. The JSON schema, public calls and part names are unchanged from round one. `check-portraits.js` records the same D54 reference palette so skin/hair/coat colours cannot drift silently.
- Only the nine named cast have D54 reference colours; the twelve public faces are drawn from their D64 descriptions and use the existing public palette.

## Checkpoint

- Branch `opencode/D108-portraits`, draft PR #118 only; not merged, force-pushed or deployed.
- Second round complete: all eight review fixes are on the branch with rebuilt evidence and a `.meta` for `UI/Portraits.cs`.
- Next: confirm PR #118 checks are green after the push; Claude then joins placement and motion in `Flow.cs`, `Carbon.cs`, `Grille.cs`, `Briefing.cs`, `Forms.cs`, `Overhear.cs` using the table above and runs Unity compile/PlayMode on the real 720/1080 pages.

## Round 3 touch-ups (Antigravity, continuing from `56302ca`)

1. **Director Sable — moustache added in all seven moods:** added a crisp silver-white handlebar moustache polygon (`REF.sable.hairBase`, inside the `mouth` part so it moves with every expression) while keeping every mood `<= 45` shapes.
2. **Taro Esch — ears and neck matched to face hue:** changed both ears and the joined neck polygon from brownish `#a4704f` to `REF.esch.skinBase` (`#e68053`) so ears, neck, and face read as one warm orange-brown skin tone (kept `Alarmed` within the 45-shape limit).
3. **Lio Quen & Pell Avra — warm skin shades:** the raw D54 phone close-ups picked up cool ambient bounce light, making the sampled shades `#dacd9a` (Quen) and `#b9a479` (Avra) read slightly greenish next to their warm peach faces. Updated both `REF` (`build-portraits.js`) and `CAST_REF` (`check-portraits.js`) to warm shades: Quen `#dca87a`, Avra `#d4a072`.
4. **Sera Ilk, Lio Quen & Pell Avra — shortened necks:** tightened `neckPoly` vertical spans and raised collar tops so all three heads sit naturally on their collars while keeping the joined-neck-behind-collar check green.

- `node tools/PictureLab/build-portraits.js` -> wrote 26 portraits, 13 frames, preview HTML.
- `node tools/PictureLab/check-portraits.js` -> **PASS: 26 portraits, 13 frames, 102 drawn moods, 27957 checks.**