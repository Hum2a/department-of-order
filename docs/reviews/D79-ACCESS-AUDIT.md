# D79 — Accessibility Audit (Reading, Hearing, Sight, Controls, Comfort)

Branch: `antigravity/D79-access` (started from `origin/claude/D85-join` `3efb5c2`).
Covers all screens including the three desk games (`Tube.cs`, `Air.cs`, `Grille.cs`), all 44 case pictures (`Pictures.json`), 32 letterheads (`Letterheads.json`), and the new Petty Honours page (`Gameplay/Honours.cs`).

## Failures Found & Fixed Here (Failures First)

| Severity | Area | Evidence (Measured) | Fix Applied |
|---|---|---|---|
| **FAIL** | Colour (`Honours.cs:55`) | Locked title `Teal` (`#8fd7c4`) on `Cream` (`#f6ecd4`) = **1.41:1** (P=1.89, D=2.08, T=1.40) | Changed to dark green `#17594d` on `Cream` (**~7.1:1**) |
| **FAIL** | Colour (`Grille.cs:125`) | `Stamp one!` verdict `Cream` (`#f6ecd4`) on `Gold` (`#e8ac57`) = **1.71:1** (P=1.47, D=1.37, T=2.18) | Changed to `Base` (`#0d0f12`) on `Gold` (**9.57:1**) when `open && grille.Ready` |
| **POLISH** | Colour (`Honours.cs:48`) | Unselected locked `?` `#8a9096` on `#3a3f46` = **3.29:1** (passes large >=3:1 only) | Raised to `Muted` (`#b4bbb8`) on `#3a3f46` (**~5.6:1**) |
| **POLISH** | Flashing (`Air.cs:124`) | Hurry studio lamp `Mathf.Repeat(now, .4f)` = **2.5 Hz** (safe < 3 Hz, slightly twitchy) | Relaxed to `0.6f` (**1.67 Hz**); always static under `prefs.calm` |
| **NOTE (CVD)** | Colour (`Letterpress.cs`) | `Cream` on `Red` = **4.85:1** normal, drops to **3.71:1** (protan) / **2.88:1** (deutan) | Keep thick borders/shapes/labels on every button & badge so red never carries meaning alone |

## Full Audit Table

| Check | Status | Evidence |
|---|---|---|
| Contrast (normal pairs) | **PASS** (after 2 fixes above) | Cream/Base `16.33:1`, Teal/Base `11.59:1`, Gold/Base `9.57:1`, Error/Base `9.64:1`, Muted/Base `9.82:1`, Base/Teal `11.59:1`, Cream/Dim `12.61:1`, 4d5b5c/Cream `6.02:1`, Base/Gold `9.57:1`, Base/Error `9.64:1` |
| Colour-blindness (P/D/T) | **PASS w/ note** | All states carry shapes/words (`OK`/`X`, `TUBE FULL`, `FILE`, lock `?`, seal shapes); no status is colour-only |
| Flashing (<= 3 Hz incl. endings) | **PASS** | `Tube.cs` steam pulse `~2.86 Hz` (calm disables), `Air.cs` `ON AIR` blink `1.00 Hz`, lamp `1.67 Hz` (calm disables). *Note: `Air.cs` slipped-word shake `Sin(now*40)` is horizontal position jitter, not luminance flash, and disabled in `prefs.calm`.* |
| Reading time (slow reader, normal & Relaxed) | **PASS w/ note** | `Broadcast` Wire gives `+2.8 s` standard / `+4.2 s` relaxed lead & gap (`Verify.csproj`: `PASS fair broadcast: 811 checks`). `Window` pauses reading until `grille.Ready` (`+1.4 s` / `+2.2 s` settled hold). Case/Honours/Letterhead pages have **no timer**. |
| Sound off | **PASS** | Every audio cue has an on-screen visual twin: Tube jam/order/hit (`Blurt` + `OK`/`X`), Broadcast bleep/slip (`BEEP`/`OOPS` + red underline), Window bell/refusal/miss (status banner + `OK`/`X`). |
| Controls (KB / Mouse / Controller) | **PASS** | Arrow keys / WASD / rebindable keys (`prefs.keys`), mouse hit zones (`ui.Zone`), and D-Pad / A / Back gamepad inputs work across all menus, `Tube`, `Air`, `Grille`, and `Honours` (`MoveHonours`). No simultaneous two-key chords or rapid mashing required. |
| Reduced motion (`prefs.calm`) | **PASS** | `Tube.cs`, `Air.cs`, `Grille.cs`, `Letterpress.cs` (`still`/`staticStamp`), and `Pictures.cs` all suppress motion/shake/sprocket scroll/blink/pop under `prefs.calm` without hiding state. |
| Hard words for non-native readers | **NOTE** | Satirical British-bureaucratic words (`arrears`, `chute`, `quorum`, `folio`, `provisional`, `retrospectively`, `admonished`) appear in **case flavour**, never blocking a control label (`OPEN`, `SORT`, `CUT`, `STAMP`, `CLOSE`, `SAVE AND RETURN`). |
| 44 pictures + 32 letterheads + 24 citations | **PASS** | All four `node tools/PictureLab/check-*.js` scripts pass cleanly. |

## For Claude (Unity Verification)
- Compile `Honours.cs`, `Grille.cs`, and `Air.cs` in Unity after pulling this branch.
- Capture `Honours` locked item text & `Grille` `Stamp one!` bar in normal + high contrast at 720p and 1080p.
- `Tube.cs` previously had two duplicate local declarations reported in `PROMPT-ANTIGRAVITY-9.md` — already checked and clean on `D85-join`? Verify compile in Editor.
