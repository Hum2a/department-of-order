# D58 — First Five Case Pictures (Part 1, Step 1)

**Ticket:** D58 (PRJ-2621)  
**Branch:** `antigravity/D58-case-files` (from `origin/claude/D60-reading` at `4cd29d7`)  
**Files:**
- `Assets/DepartmentOfOrder/Content/Resources/Pictures.json` (+ `.meta`)
- `Assets/DepartmentOfOrder/UI/Pictures.cs` (+ `.meta`)
- `Assets/DepartmentOfOrder/Gameplay/Flow.cs` (`Mode.Card` and `Mode.Stamp` only)
- `tools/PictureLab/render.js` → `tools/PictureLab/out/contact-sheet.html` & individual SVGs

---

## Selection (5 different days, all 3 wards, 5 distinct layouts)

| # | Card ID | Day | Ward | Layout | Evidence |
| - | --- | - | --- | --- | --- |
| 1 | `loaf` | Day 01 | Archive Quarter | `right-plate` | Bite mark + butter smear |
| 2 | `salt` | Day 04 | Lantern Ward | `pinned-corner` | Spilled salt grains + red pencil circle |
| 3 | `bell` | Day 06 | Iron Ring | `left-margin` | Brass rivet pin + soot ring |
| 4 | `lift` | Day 07 | Lantern Ward | `bottom-right-tab` | Brass inspection tag + torn `WAIT` slip |
| 5 | `seal10` | Day 10 | Archive Quarter | `top-right-stamp` | Red wax smudge + missing handle |

---

## Three Thumbnail Concepts per Case (Rejected First Ideas Included)

1. **`loaf` (The ceremonial loaf)**
   - *A (rejected — obvious):* Plain bread icon on a plate. Too flat, misses the Founder's face.
   - *B (rejected):* Portrait frame with tiny wheat stalks. Hard to read at poster size.
   - *C (chosen):* Chubby golden loaf with the Founder's deadpan face baked straight into the crust, rosy red cheeks, and a sneaky bite taken out of the corner.
   - *Filed states:* `0` velvet rope + `MUSEUM` plaque · `1` sliced ear + `1 SLICE` permit · `2` red strap + padlock + `COLLATERAL`.

2. **`salt` (The white mountain)**
   - *A (rejected — obvious):* Generic salt shaker. Loses the brutalist Ministry sculpture joke.
   - *B (rejected):* Pyramid of salt cubes. Doesn't read as the Ministry building.
   - *C (chosen):* Cream brutalist Ministry tower carved from salt, concentric-square red seal, tiny spilled grains, and a red dot on the roof.
   - *Filed states:* `0` melted west wing dripping into an `IN SOUP` bowl · `1` velvet rope + `1 Cr` ticket · `2` twin salt tower tagged `LICK #2`.

3. **`bell` (The low bell)**
   - *A (rejected — obvious):* Simple brass bell silhouette. Doesn't connect to the foundry or egg.
   - *B (rejected):* Two crossed factory hammers. Too generic.
   - *C (chosen):* Vertical `FOUNDRY 7` poster plate hanging beside the sheet, brass bell with a fried breakfast egg balanced directly under the clapper.
   - *Filed states:* `0` red shockwaves + `ON TIME` · `1` plated royal egg + `4:00 AM` · `2` bold red X across the bell + `MUTED`.

4. **`lift` (A pneumatic heir)**
   - *A (rejected — obvious):* Standard up/down elevator arrows.
   - *B (rejected):* Stick figure walking up stairs. Weak silhouette.
   - *C (chosen):* Gold lift doors beside a giant green speaking tube terminating in a cream chute, tagged with a torn `WAIT` slip.
   - *Filed states:* `0` soup bowl shooting out the top + `SOUP SENT` · `1` parted doors revealing black empty shaft + red ribbon (`NONE`) · `2` bold green up-arrow + `SORRY!`.

5. **`seal10` (Acting for the city)**
   - *A (rejected — obvious):* Rubber stamp outline in black.
   - *B (rejected):* Desk silhouette with tiny paperwork.
   - *C (chosen):* Octagonal red wax seal with the Ministry's concentric squares, brass handle stub snapped off, and a rogue red wax smudge.
   - *Filed states:* `0` cane silhouette stamping a red dot (`ON CANE`) · `1` desk base reading `4:00-4:05` · `2` gold crown (`ARMREST`).

---

## Layout Safety & Verification

- Every layout in `Pictures.cs` keeps the picture completely **outside** the body text column (`x=186..1088`), choices, stat chips, and footer (`left-margin` uses `x=12..123`, right-side plates use `x=1096..1268` with `scale=0.78..0.92`).
- Cards without an entry in `Pictures.json` render identically to before.
- Colours route exclusively through `Letterpress` (`Tint` automatically converts to black/white/high-contrast red in high contrast mode).
- Labels (`MUSEUM`, `1 SLICE`, `COLLATERAL`, `IN SOUP`, `1 Cr`, `LICK #2`, `ON TIME`, `4:00 AM`, `MUTED`, `SOUP SENT`, `NONE`, `SORRY!`, `ON CANE`, `4:00-4:05`, `ARMREST`) guarantee state is never conveyed by colour alone.
- Reduced motion drops the arrival slide and displays the filed state at once.
- **Unity slot:** `UNITY-NEXT.txt` lists Dot (D54) → Claude → Antigravity. We did **not** open Unity or run `tools/Veyr.ps1` yet. Once both `UNITY-SLOT.txt` and `UNITY-NEXT.txt` are clear, run EditMode, PlayMode, Build, Review, and Hands at 720p and 1080p, record memory before/after, and stop for Humza's yes before doing the remaining cards.
