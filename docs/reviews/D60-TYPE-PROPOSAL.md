# D60 — Reading Typeface Proposal & Design Spec (Draft, Awaiting Humza's Choice)

**Ticket:** D60 (PRJ-2623)  
**Branch:** `antigravity/D60-reading-type` (from `origin/claude/D53-menu-feel` at `db756ed`)  
**Status:** **No font downloaded.** Humza picks the typeface before we bundle it or update `docs/ART-LICENSES.md` / `docs/NOTICES.md`.

---

## 1. Three Proposed Open-Licence Reading Typefaces

All three are under the **SIL Open Font License 1.1 (OFL-1.1)**, which allows free bundling, embedding, and redistribution in a commercial or free game (with attribution in `docs/NOTICES.md`).

| Font | Character & Fit | Readability (1 hr) | Accent / Glyph Coverage | Licence |
| --- | --- | --- | --- | --- |
| **1. IBM Plex Mono** (Recommended) | Crisp technical ledger/typewriter feel with generous x-height and open counters. Feels like a freshly minted Ministry form—modern, authoritative, never quirky or tiring. | Excellent at 15–23 px and 120% scale. Distinct `0/O`, `1/l/I` for stat numbers. | Full Latin Extended (Western, Central, Eastern European accents) + punctuation + box/math symbols (`▲`/`▼` fallback drawn as cut shapes in `Letterpress` if needed). | [SIL OFL 1.1 (IBM/plex)](https://github.com/IBM/plex/blob/master/LICENSE.txt) |
| **2. Courier Prime** | Classic mechanical typewriter / carbon-copy feel, slightly heavier and cleaner than vintage Courier so it holds up on CRT/LCD screens. | Good for slips, memos, and case bodies; slightly wider line measure than Plex Mono, so needs wrap checks at 120%. | Full Latin-1 & Latin Extended-A accents (`é`, `è`, `ü`, `ñ`, `ç`, `ł`, `ž`, etc.) + typographic quotes. | [SIL OFL 1.1 (quoteunquoteapps/CourierPrime)](https://github.com/quoteunquoteapps/CourierPrime/blob/master/OFL.txt) |
| **3. Source Serif 4** (paired with **IBM Plex Mono** for numbers) | Warm, slightly severe printed-gazette/register serif. Feels like an official municipal gazette or bound ledger book next to the cut-out display titles. | Very comfortable for long reading paragraphs (case bodies, carbon sheets, endings). | Very wide Latin Extended coverage (all European accents + Cyrillic/Greek if ever needed). | [SIL OFL 1.1 (adobe-fonts/source-serif)](https://github.com/adobe-fonts/source-serif/blob/main/LICENSE.md) |

**Recommendation:** **IBM Plex Mono** (Regular + Bold) as a single clean family for body, choices, numbers, and memos—it maximizes numeric clarity, stays tight at 120% scale, and pairs effortlessly with the angular cut-paper titles in `Lettering.cs`.

---

## 2. Changes Implemented Now (No New Font Required)

Implemented in `Assets/DepartmentOfOrder/UI/Letterpress.cs` and `Assets/DepartmentOfOrder/Gameplay/Flow.cs` only (no edits to `Core/`, `Audio/`, `Lines.json`, or character code):

1. **One shared reading scale** (`Letterpress.cs`):
   - `ScaleCaption = 15`
   - `ScaleLabel = 17`
   - `ScaleNumber = 18`
   - `ScaleChoice = 21`
   - `ScaleBody = 23`
2. **Bold stat chips under each choice (`ChoiceChips` in `Letterpress.cs`, wired to `Mode.Card` in `Flow.cs`):**
   - Gains (positive, or `Heat -`) use **▲** + teal/cream chip + signed value (`▲ ORDER +3`, `▲ TRUST +2`).
   - Losses (negative, or `Heat +`) use **▼** + red/coral chip + signed value (`▼ SERVICES -7`, `▼ HEAT +5`).
   - Large swings (`|delta| >= 5`) use a heavier dark-filled/bordered chip so magnitude reads at a glance even in high contrast / monochrome.
   - Leading warnings (`RANK LOCKED`, `OVER BUDGET`, `Pay X first`, `! REBATE`) sit in gold/cream chips.
   - Exact signed numbers preserved verbatim; `Core/Shift.cs` untouched.
3. **No empty pages (`Memo` in `Letterpress.cs`, wired to `Mode.Note` in `Flow.cs`):**
   - Short notes (`≤ 160` chars, e.g. `14-visitor-4`) render as a compact **760 px slip**.
   - Medium notes (`161–320` chars) render as an **880 px memo**.
   - Long notes (`> 320` chars) render as a full **996 px dossier sheet**.
   - `Close` button snaps directly below the body text.
4. **Grouped Settings (`Mode.Options` in `Flow.cs`):**
   - Two balanced columns inside the dossier slab with generous 40 px rows and red group headers:
     - **PICTURE:** Graphics, Field of view, Text size, High contrast
     - **SOUND:** Score, Effects, Atmosphere, Dialogue
     - **CONTROLS:** Sensitivity, Invert look, Sprint, Keyboard bindings, Switch to WASD/IJKL defaults
     - **COMFORT:** Reduced motion, Walking guide
     - **GAME:** Desk rush
     - **Save and return** spanning the bottom.
   - Updated `Mode.Bindings` `Back()` target from index `8` to `11` to match the new Keyboard bindings row.

---

## 3. Next Step (Waiting for Humza)

1. Once the Unity slot (`Builds/UNITY-SLOT.txt`) is free, capture **case page (`07-terminal`)**, **short note (`14-visitor-4`)**, and **Settings (`01-settings`)** at 1280×720 and 1920×1080 and post them here.
2. **Stop and wait for Humza's approval** of the layout and typeface choice before rolling the scale and chosen font across every remaining screen (`Briefing.cs`, `Carbon.cs`, `Tube.cs`, `Air.cs`, `Grille.cs`, `Review`, `Journal`, `Credits`).
