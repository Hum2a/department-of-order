# D62 · Icon draft

![Icon review contact sheet](D62-icon/contact-sheet.png)

Drawn in code by `tools/IconLab/IconLab.ps1` (Windows PowerShell + built-in `System.Drawing`; no downloaded art, fonts, packages or AI-generated imagery). Nothing in the game or `ProjectSettings` has been changed; these files are the review draft for the owner's approval.

## The mark

- The Ministry seal from the game's own visual language (`UI/Letterpress.cs`): two cream concentric squares and a solid centre block, with a small cream receipt-notch beneath.
- Stamp red field `#c4291c` inside an ink `#0d0f12` rounded tile, over cream `#f6ecd4`. The dark rim keeps the tile legible on light taskbars; the red field keeps it visible on dark ones.
- Bold, flat shapes rather than gradients or fine detail, so the seal survives at 16 pixels.
- No lettering in the icon: the name is carried by the app label and title bar; the mark is the seal.

## Files and how to regenerate

Run from the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/IconLab/IconLab.ps1
```

Writes into `docs/reviews/D62-icon/`:

- `contact-sheet.png` — actual 16, 32 and 48 px on light `#e9e7e1` and dark `#1c1c1c` taskbar strips, 4x/8x nearest-neighbour enlargements for inspection, and the 256 px master.
- `icon-16.png`, `icon-20.png`, `icon-24.png`, `icon-32.png`, `icon-40.png`, `icon-48.png`, `icon-64.png`, `icon-128.png`, `icon-256.png` — every Windows size.
- `department-of-order.ico` — multi-resolution ICO containing all nine PNG entries (16 through 256; 256 stored as PNG per Vista+ ICO convention).

## What was checked by eye

- 16 px: the tile reads as a red stamp square with a cream seal centre; the ink rim separates it from the light strip and the red from the dark strip. The seal ring is deliberately thick (about 2 px) so it does not vanish.
- 32 px: outer cream ring, red gap, centre square and notch all read; the rounded corners and dark rim stay clean on both strips.
- 48 px: the Ministry seal is unmistakable at Explorer medium-icon scale.
- 256 px: the master is crisp, bold and consistent with the game's black/red/cream paperwork interface.

## Limits and approval gate

- The contact sheet is a code-drawn simulation of light and dark taskbars, not a photograph of Windows Explorer or a taskbar from a built exe. Real Explorer/taskbar and DPI checks come after approval and build.
- Small sizes were checked on the rendered sheet, not on a physical high-DPI display; the 20/24/40/64/128 sizes are generated for the ICO but were not individually reviewed at actual size yet.
- **Waiting for Humza's approval of this mark before setting `ProjectSettings` icons for the program and window or rebuilding.** No game files were modified for this draft.
- Suggested next step after approval: point Unity's Default Icon and Windows Standalone icon at a 256 px source (or use the generated ICO), then capture Explorer and taskbar screenshots from a real build.
