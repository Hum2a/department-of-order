# D58 — First Five Case Pictures (Part 1, Step 1 — Round 4 Polish)

**Ticket:** D58 (PRJ-2621)  
**Branch:** `antigravity/D58-case-files` (base `origin/claude/D60-typeface`)  
**Files:**
- `Assets/DepartmentOfOrder/Content/Resources/Pictures.json` (+ `.meta`)
- `Assets/DepartmentOfOrder/UI/Pictures.cs` (+ `.meta`)
- `Assets/DepartmentOfOrder/Gameplay/Flow.cs` (`Mode.Card` and `Mode.Stamp` only)
- `tools/PictureLab/render.js` → `tools/PictureLab/out/contact-sheet.html` & 20 SVGs

---

## Selection (5 different days, all 3 wards, 5 distinct layouts)

| # | Card ID | Day | Ward | Layout | Evidence |
| - | --- | - | --- | --- | --- |
| 1 | `loaf` | Day 01 | Archive Quarter | `right-plate` | Bite mark + butter smear |
| 2 | `salt` | Day 04 | Lantern Ward | `pinned-corner` | Empty salt cellar + spilled grains |
| 3 | `bell` | Day 06 | Iron Ring | `left-margin` | Brass rivet pin + soot ring |
| 4 | `lift` | Day 07 | Lantern Ward | `bottom-right-tab` | Snapped cables + stranded residents |
| 5 | `seal10` | Day 10 | Archive Quarter | `top-right-stamp` | Snapped handle + pretending hand + `TUE.` slip |

---

## Thumbnail Concepts & Dropped First Ideas (Updated for `lift`, `seal10`, `salt`)

1. **`loaf` (The ceremonial loaf)** — *Standard bearer.*
   - Chubby golden loaf with the Founder's deadpan face, rosy cheeks, and a bite taken out of the corner.
   - Filed states (`Docket.json` replies): `[0] MUSEUM` (velvet rope) · `[1] 1 SLICE` (cut ear + permit) · `[2] COLLATERAL` (red strap + padlock).

2. **`salt` (The white mountain)** — *Upgraded to match `loaf` & `bell`.*
   - *A (dropped):* Generic salt shaker.
   - *B (dropped):* Salt pyramid without building silhouette.
   - *C (chosen):* Brutalist white Ministry tower sitting on a green dinner table right beside an **empty wooden salt cellar** and spilled grains!
   - Filed states: `[0] IN SOUP` (left wing crumbles straight into a steaming bowl + spoon) · `[1] 1 Cr` (velvet rope + stanchions guarding the salt) · `[2] THU. LICK` (smaller twin tower with a pink tongue/lick mark on its side).

3. **`bell` (The low bell)** — *Standard bearer.*
   - Vertical `FOUNDRY 7` poster plate, brass bell balanced right over a fried egg.
   - Filed states: `[0] ON TIME` (red shockwaves) · `[1] 4:00 AM` (plated royal egg) · `[2] MUTED` (bold red X).

4. **`lift` (A pneumatic heir)** — *Redrawn from scratch.*
   - *A (dropped — old version):* Two yellow doors and a pipe (tidy icon, missed the joke).
   - *B (dropped):* Zig-zag staircase with a tired figure (missed the empty shaft & tube).
   - *C (chosen):* Tall **cutaway apartment tower** with floors `1–4`, a pitch-black **`EMPTY` shaft** with two **snapped cables** dangling from the roof, **two stranded residents waving shopping bags on Floor 4**, and a green **speaking tube** curving straight to the street (`WAIT`).
   - Filed states: `[0] SOUP UP!` (steaming red soup bowl blasting upward inside the tube) · `[1] NO LIFT` (tiny ceremonial gold doors flung open on the ground floor with a red ribbon blocking nothing) · `[2] SORRY!` (lit lift car halfway up with Nima's pot apologising).

5. **`seal10` (Acting for the city)** — *Redrawn from scratch.*
   - *A (dropped — old version):* Round red emblem with a brass stub (tidy icon, missed the joke).
   - *B (dropped):* Snapped wooden handle on a blotter (missed "pretending otherwise").
   - *C (chosen):* **Heavy brass city seal sitting immovable on stacked red/black decrees**, its **snapped handle lying beside it in a red wax puddle**, while a **small clerk arm awkwardly presses a flat palm on top pretending to stamp** (`TUE.` date slip + nervous sweat drop).
   - Filed states: `[0] ON CANE` (walking cane tipped with the seal leaving three red suns in a row) · `[1] 4:00-4:05` (bolted flat to the public desk) · `[2] CROUCH` (executive chair armrest with a tiny green figure crouching beneath it).

---

## Status & Limits

- **Part A (redraws & PictureLab contact sheet):** Complete and verified in browser.
- **Part B (merge latest base + Unity verification):** `UNITY-SLOT.txt` is currently held by Claude (`claude/D60-typeface`, started 16:01, ~45 min). `origin/main` does **not** yet contain `Audio/Conductor.cs`, so PR #55 remains based on `claude/D60-typeface`. Once Claude frees `UNITY-SLOT.txt`, run EditMode, PlayMode, Build, Review (720/1080), Hands (720/1080), inspect all 5 real in-game shots, and release the slot immediately.
- **Part C (`antigravity/D60-every-screen`):** Waits until `origin/main` contains `Audio/Conductor.cs` and Part B is handed over.
