# D111 · Steam achievements upload guide

These are manual steps for Humza. D111 uploaded nothing and signed in to nothing. No Unity build is needed for this upload.

## What Valve's page says (checked 2026-12-28)

Source: Valve's Steamworks documentation, **Achievements** — <https://partner.steamgames.com/doc/features/achievements/ach_guide> (opened without a Steam sign-in on 2026-12-28).

- **Picture size and type:** “For best results, achievement icons should be 256x256 pixel PNG images. They can be as small as 64x64, but we recommend using the larger size. Icons must be square, and larger icons are scaled down to 256x256. JPG images are also accepted.”
- **Picture names:** “Name icon files with the achievement's API name followed by `_ACHIEVED` or `_UNACHIEVED`, for example `LEVEL_20_ACHIEVED.png` and `LEVEL_20_UNACHIEVED.png`. Icons are automatically assigned to the matching achievement.”
- **Hidden achievements:** “Achievements previously marked as **Hidden** are now called **Spoiler** achievements. To avoid spoiling your game, a spoiler achievement's name and description aren't shown to players until they unlock it or choose to reveal it. Spoiler and archived achievements aren't shown in the achievements panel on your store page.”
- **Name length:** the page gives no separate display-name or description character limit for the editor or localization fields. Its sample legacy C++ structure uses `char m_rgchName[128]` and `char m_rgchDescription[256]`. Our copy stays inside those byte sizes as well as the game's own title/reason/hint limits.
- **Not-yet-earned pictures:** the page says achieved icons should be colourful, says unachieved icons can be generated in grayscale, and also says “You don't need to create an unachieved icon yourself.” We supply our own unachieved icons: the same drawing as an ink outline under a blank double stamp ring on warm paper. Do not use Steam's Generate or auto-generate option for them.

## Before starting

1. Read `launch/achievements/achievements.json`. It is the single source of truth for all 36 entries, in fixed D110 order.
2. Check the files locally: run `node tools/PictureLab/check-achievements.js` from the repository root. It must end with `PASS D111: … - 36 achievements, 72 unique 256x256 PNG icons, 36 citation drawings`. It also confirms all 72 files in `launch/achievements/icons/` are 256×256 PNGs with unique names.
3. Do not rename any API name. D112 will pass these exact `steam_api_name` strings to Steam. Fix any mistake in Steamworks before publishing, not in the game later.
4. Sign in to Steamworks yourself and open your app's **App Admin → Achievements** page, in the **Base game achievements** set. Keep the order used in `achievements.json` so the list matches D110.

## Enter the 36 achievements

5. Click **Create Achievement** and fill one achievement at a time, in the order of `achievements.json` (rows 1–36). Use these fields from each object:

   | Steamworks field | Value from `achievements.json` |
   |---|---|
   | **API Name** | `steam_api_name` (for example `HONOUR_LONG_APPOINTMENT`) |
   | **Display Name** | `name` (for example `The Long Appointment`) |
   | **Description** | `description` |
   | **Visibility** | **Spoiler** when `hidden` is `true`; otherwise **Visible** |
   | **Achieved icon** | the file at `pictures.achieved` |
   | **Unachieved icon** | the file at `pictures.unachieved` |

   Leave **Set By** at Client. Leave any Progress Stat field empty; these are one-off unlocks, not progress bars.

6. The five entries where `hidden` is `true` are the four ending honours (`long-appointment`, `three-keys`, `acting-grace`, `unlit-office`) and `four-endings`. The other 31 are Visible. This hides ending names and descriptions on the store page until a player unlocks or reveals them.
7. Add each picture from `launch/achievements/icons/` as named in `achievements.json`: `HONOUR_<ID>_ACHIEVED.png` for the achieved icon and `HONOUR_<ID>_UNACHIEVED.png` for the unachieved icon. The ID uses underscores, for example `HONOUR_THREE_KEYS_ACHIEVED.png`.
8. If you upload the icon files in bulk instead, select all 72 PNGs in `launch/achievements/icons/`. Names match the API names, so Steamworks assigns both icons to the matching achievements. **Do not** include a definitions CSV with an icons-only upload, and do not tick **Automatically generate unachieved icons**. If you do upload an icons batch together with a definitions CSV, note Valve's rule: icons are only assigned to achievements included in that CSV.
9. Apply/save each achievement as you go. If Steamworks asks for localisation, English is the only language in our fields; names and descriptions are entered in the localisation CSV/editor, not in the definitions CSV. There are no additional language strings in this repository.

## Publishing and checking the result

10. Use Steamworks' normal publish/review flow for the app. D111 does not publish anything. Publishing achievements is separate from shipping a new game build.
11. On the Achievements page, confirm:
    - 36 achievements in total, in the same order as `achievements.json`;
    - 5 are marked Spoiler and 31 are Visible;
    - every achievement shows a coloured earned icon and our own outline-and-stamp unearned icon (not an automatically generated grey icon);
    - no API name has a space, hyphen or lowercase letter.
12. Export the definitions list from Steamworks and spot-check the `api_name` and `spoiler` (`true`/`false`) columns against `achievements.json`. If anything differs, correct it in Steamworks before D112 connects the game.
13. When D112 is ready, it will point the game at these same API names. Nothing in this folder needs to be uploaded as a definitions CSV by D111; `achievements.json` and `icons/` are the handoff for both you and D112.

## Local files in this folder

- `achievements.json` — 36 entries: `id`, `steam_api_name`, `name`, `description`, `hidden`, `pictures`, and `citation` (`reason`, `hint`, `kind`) for the game's own honours.
- `icons/` — 72 files, 36 each of `_ACHIEVED.png` and `_UNACHIEVED.png`, all 256×256 PNG.
- `CITATIONS-new.txt` — the 12 new `Citations.cs` lines for Claude/Dot, copied into the D111 handoff.
- `contact-sheet.html` — all 72 pictures at 256, 64 and 32 px on light and dark walls.
- `UPLOAD.md` — this guide.

D111 checked these files with `node tools/PictureLab/check-achievements.js` (PASS) and the repository verifier with `dotnet run --project Validation/Verify.csproj` (exit 0). No Steamworks account, upload, purchase, download or Unity Editor was used.
