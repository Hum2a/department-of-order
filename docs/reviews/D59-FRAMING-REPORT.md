# D59 — Camera Framing Audit & Reframing Report

**Ticket:** D59 (PRJ-2622)  
**Branch:** `antigravity/D59-framing` (from `origin/claude/D53-menu-feel` at `db756ed`)  
**Scope:** Staged `Curtain.cs` beats (`intro`, `morning`, `dusk`) + `Editor/FramingCheck.cs` safe-area/occlusion tool. `final` and `carbons` are **untouched** and handed off to **D57 (PRJ-2620)**.

---

## 1. Framing Check Tool (`Assets/DepartmentOfOrder/Editor/FramingCheck.cs`)

Menu: **Veyr → Framing check**

- Evaluates every beat at **start (`t=0.0`)**, **middle (`t=0.5`)**, and **end (`t=1.0`)**.
- Checks across **16:9**, **16:10**, and **21:9**.
- Projects all 8 world-space bounding corners of each active painted sign (`Placard`) against the exact sloped top/bottom bar coordinates from `Curtain.DrawScene()`.
- Runs `Physics.Linecast` from camera to sign center to catch blocked subjects/signs.
- Tags `final` and `carbons` faults as `[D57-REPORT]` instead of failing D59.

---

## 2. Faults Found in `Review-0.8.0` Screenshots (Before Fix)

| Shot | Fault Observed | Action |
| --- | --- | --- |
| `20-dusk-Blackout-2`, `20-dusk-Jubilee-2`, `20-dusk-NightLine-2` | Top slashed black bar slices straight through `BULLETIN`. | **Fixed in `Curtain.cs`** (`from=(2.15, 1.82, 3.05)` → `to=(2.75, 1.62, 1.65)`, `lens=54`). |
| `20-intro-4` | `01 / ENTRANCE` sits clipped under the top slashed black bar. | **Fixed in `Curtain.cs`** (pulled back to `z=-0.8..2.2`, `lens=56`). |
| `20-intro-3` | Tight low angle pushes `BULLETIN` and a commuter head into the bottom edge. | **Fixed in `Curtain.cs`** (lifted and pulled back to `lens=62`). |
| `20-morning-2-1`..`10-1` | All 9 morning establishing shots repeat the exact same camera move. | **Fixed in `Curtain.cs`** (3 distinct rotating camera tracks by `state.Day % 3`). |
| `20-morning-*-2` | Tight `lens=46` crops neighbouring background signs (`ERN / MARKET`, `THE VIE`, `OF CIVIC CONTINUITY`). | **Fixed in `Curtain.cs`** (pulled back and widened to `lens=50`). |
| `20-morning-*-3` | Visitor sits tight against the bottom name card. | **Fixed in `Curtain.cs`** (pulled slightly back to `lens=46`). |
| `10-Iron Ring`, `10-Lantern Ward`, `17-improvement-10` | Foreground signs cropped at spawn; Day 10 cake overlaps the bulletin board. | **Logged for scene-transform pass** (requires Unity slot to adjust single transforms safely without running full `Generate`). |

---

## 3. Out-of-Scope Handoff for D57 (PRJ-2620)

Left untouched in `Curtain.cs`:
- **`20-final-Betrayal-2`**: `POSITION VACANT` has its top edge sliced off by the top slashed black bar (`from=(0.3, 1.35, 1.8)`, `to=(0, 1.5, 0.5)`, `lens=52`). Pulling back to ~`z=2.2..3.6` or widening `lens` to `58` will clear both the top bar and the `04` banners.
- **`20-carbons-*`**: Included in `FramingCheck.cs` as `[D57-REPORT]` so D57 can verify all three beats during restaging.

---

## 4. Limits & Next Step

- `UNITY-SLOT.txt` was held by Claude during this turn, so Unity compilation, `Veyr → Framing check`, EditMode/PlayMode, Build, Review, and Hands (720p & 1080p) have **not** been run yet.
- Once the slot is free: run **Veyr → Framing check** to confirm 0 in-scope faults, capture before/after shots for `intro`, `morning`, `dusk`, and post D57's `[D57-REPORT]` findings on PRJ-2620.

## 5. First run in Unity, 27 December 2026

`./tools/Veyr.ps1 Framing` now runs the check. The first version could not: it named scenes that do not exist, looked for a kind of text the scenes do not use, and lost its camera when a scene opened. Claude rewrote the measuring part.

- 872 sign views measured. `PUBLIC IMPROVEMENT` in the morning and `BULLETIN` at dusk are whole and in plain view at the start, middle and end, at 16:9, 16:10 and 21:9.
- `POSITION VACANT` in `final-Betrayal-2` loses its top half to the bar at the middle and end, at all three shapes. That is for D57.
- Background signs that drift past the edge are noted, not failed.

The shot list is a copy of the numbers in `Curtain.cs`. Change both together. The bars assume the interface page stays centred.
