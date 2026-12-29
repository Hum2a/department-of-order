# D111 · Achievements 2: names, words and Steam pictures

D111 / PRJ-6250. Branch `opencode/D111-achievement-art`, fresh worktree from `origin/main` `676c509`. **Draft only.** No Unity Editor, no Steam sign-in, no upload, no download, no merge or deploy. The only ticket left in this batch; stop after reporting it.

## Valve rules checked (2026-12-28)

Official page: <https://partner.steamgames.com/doc/features/achievements/ach_guide>. It opened without a Steam account on **2026-12-28**; nothing was signed in to. Quotes from that page:

- **Pictures:** "For best results, achievement icons should be 256x256 pixel PNG images. They can be as small as 64x64, but we recommend using the larger size. Icons must be square, and larger icons are scaled down to 256x256. JPG images are also accepted."
- **Hidden achievements:** "Achievements previously marked as Hidden are now called Spoiler achievements. To avoid spoiling your game, a spoiler achievement's name and description aren't shown to players until they unlock it or choose to reveal it. Spoiler and archived achievements aren't shown in the achievements panel on your store page."
- **Picture names:** "Name icon files with the achievement's API name followed by `_ACHIEVED` or `_UNACHIEVED`, for example `LEVEL_20_ACHIEVED.png` and `LEVEL_20_UNACHIEVED.png`. Icons are automatically assigned to the matching achievement."
- **Name length:** the page states **no separate display-name or description character limit** for the editor or localisation fields. The only sizes it shows are in the sample legacy C++ struct: `char m_rgchName[128]` and `char m_rgchDescription[256]`. All our names and descriptions fit inside 127 and 255 UTF-8 bytes as well as the game's own 48/130/80 limits.
- **Not-yet-earned pictures:** the page says "We recommend making achieved icons colorful and unachieved icons grayscale" and "You don't need to create an unachieved icon yourself". It allows uploading our own unachieved icons, so we did (outline under a blank stamp, below).

## What was made

- **36 Steam entries kept in fixed D110 order.** The original 24 ids, display names, reasons, hints and kinds are byte-for-byte the D77 values in `Core/Citations.cs`. All 36 Steam descriptions now carry an explicit do-this instruction after the original reason; the 5 ending-spoiler entries are `hidden: true`: `long-appointment`, `three-keys`, `acting-grace`, `unlit-office`, `four-endings`.
- **12 new honours in the D77 voice**, 4 natural / 4 approach / 4 curious (the 36 total are 12/12/12). They are appended to `CitationArt.json` as 12 new 80×80 drawings and listed in `launch/achievements/achievements.json`; `launch/achievements/CITATIONS-new.txt` is the same C# block as below. No joke repeats another achievement or a line in the script (six-word shingle check).
- **72 Steam pictures at 256×256 PNG.** Every achievement has a newly composed square icon on a 100×100 grid, filled edge to edge with one bold idea and no words. These are not enlarged 80×80 game drawings (for example the game's `long-spoons` is a side-on spoon and the Steam icon is a spoon bowl on a red field; `commissioner` is a ribboned button in both, redrawn separately). The not-yet-earned icon is our own design: the same shape as a thick ink outline on warm paper under a double rose stamp ring, so it has no fill and cannot be mistaken for a greyscale copy of the earned icon.
- **Tooling.** `tools/PictureLab/build-achievements.js` writes all 72 PNGs with Windows' installed PowerShell/System.Drawing (no packages, no downloads) and writes `launch/achievements/contact-sheet.html`. `tools/PictureLab/check-achievements.js` is the zero-dependency checker.

### 12 new honours

| ID | Title | Kind | Hidden | Steam description |
|---|---|---|---|---|
| first-file | The Opening Endorsement | natural | no | For stamping the first file and discovering that the paperwork is now your responsibility. Stamp your first case in a campaign. |
| first-envelope | The Accepted Envelope | approach | no | For taking the offered envelope on the last file of the day, as if favours were postage. On the last case of a day from day 2, take the Bid by choosing the option marked REBATE. |
| commissioner | The Commissioner's Button | natural | no | For being made Commissioner, which is promotion enough to carry the diary and not enough to own the chair. Reach the rank of Commissioner from day 3. |
| director | The Director's Spare Pen | natural | no | For reaching the top floor and being issued the Director's spare pen, which only fills in forms. Reach the rank of Director from day 7. |
| post-commended | The Pneumatic Commendation | approach | no | For sending the post through the tube with no jams and hardly a lunch order lost to the bends. In Pneumatic Post, earn COMMENDED: no jams, at least 85% accuracy and 14 right sorts (9 on a relaxed day). |
| air-commended | The Clean-Cut Commendation | approach | no | For taking the whole broadcast to task and letting hardly a scheduled word slip out. In Live Broadcast, earn COMMENDED with at least 85% accuracy and no switchboard floods. |
| window-commended | The Neatly Stamped No | approach | no | For finding a use for every excuse in the rack and sending almost everybody home disappointed. In Complaints Window, earn COMMENDED: refuse at least five people correctly and use each of the three excuses at least once. |
| steady-desk | The Unbroken Desk | curious | no | For ten days at the desk without a single duty noted as anything less than accepted. Earn ACCEPTED or COMMENDED for every one of the ten days' duties. |
| first-carbon | The First Loose Sheet | natural | no | For pocketing a loose carbon and pretending it was the wind. Pick up any one loose carbon sheet in the Ministry. |
| all-carbons | The Complete Third Copy | curious | no | For collecting all ten carbons and learning what the Ministry kept in triplicate. Find all ten loose carbon sheets in a single campaign. |
| empty-tin | The Empty Tin Medal | curious | no | For signing the day's ledger with a biscuit tin so bare it echoed. With Sable's biscuit terms in force, sign off any day with fewer than 2 credits left in the tin. |
| four-endings | Four Ways Out of the Building | curious | **yes** | For finding every door out of the Ministry, including the ones that lead back in. Reach all four endings (Ascension, Consolidation, Betrayal and Collapse) across your campaigns. |

The reward thresholds above are the D110 `docs/ACHIEVEMENTS.md` rules: Common `COMMENDED` grades are the core rules in `Rush.cs` (85% accuracy, no jams, 14 right sorts or 9 relaxed), `Wire.cs` (85% accuracy, no jams) and `Grievance.cs` (right >= 5 and all three lanes), the rank mornings, the ten daily `Commend` entries, carbons, tin shortfall under the biscuit terms, and ending bits. Card and option names in the longer descriptions are the exact `Docket.json` labels.

### Ready lines for `Core/Citations.cs`

For Claude/Dot. Do not change the 24 existing lines. Add `ExpectedCount = 36` and reduce each kind's required count in the `Validate()` loop from 8 to 12 when these go in.

```csharp
            C("first-file", "The Opening Endorsement", "For stamping the first file and discovering that the paperwork is now your responsibility.", "Stamp the first case of a campaign.", "natural"),
            C("first-envelope", "The Accepted Envelope", "For taking the offered envelope on the last file of the day, as if favours were postage.", "Take the Bid on a day's last case from day 2.", "approach"),
            C("commissioner", "The Commissioner's Button", "For being made Commissioner, which is promotion enough to carry the diary and not enough to own the chair.", "Reach the rank of Commissioner.", "natural"),
            C("director", "The Director's Spare Pen", "For reaching the top floor and being issued the Director's spare pen, which only fills in forms.", "Reach the rank of Director.", "natural"),
            C("post-commended", "The Pneumatic Commendation", "For sending the post through the tube with no jams and hardly a lunch order lost to the bends.", "Earn COMMENDED in Pneumatic Post.", "approach"),
            C("air-commended", "The Clean-Cut Commendation", "For taking the whole broadcast to task and letting hardly a scheduled word slip out.", "Earn COMMENDED in Live Broadcast.", "approach"),
            C("window-commended", "The Neatly Stamped No", "For finding a use for every excuse in the rack and sending almost everybody home disappointed.", "Earn COMMENDED in Complaints Window.", "approach"),
            C("steady-desk", "The Unbroken Desk", "For ten days at the desk without a single duty noted as anything less than accepted.", "Earn ACCEPTED or COMMENDED on all ten daily duties.", "curious"),
            C("first-carbon", "The First Loose Sheet", "For pocketing a loose carbon and pretending it was the wind.", "Pick up any one loose carbon sheet.", "natural"),
            C("all-carbons", "The Complete Third Copy", "For collecting all ten carbons and learning what the Ministry kept in triplicate.", "Find all ten loose carbon sheets in one campaign.", "curious"),
            C("empty-tin", "The Empty Tin Medal", "For signing the day's ledger with a biscuit tin so bare it echoed.", "Sign off a day with fewer than 2 credits left in the tin.", "curious"),
            C("four-endings", "Four Ways Out of the Building", "For finding every door out of the Ministry, including the ones that lead back in.", "Reach all four endings across your campaigns.", "curious"),
```

`Core/Citations.cs` was **not** edited by D111. The 12 new 80×80 drawings are already in `Content/Resources/CitationArt.json` with `hasArt: true`, `shape`, and flattened `shapes`; the original 24 entries and their copy are untouched. `tools/PictureLab/honours-shapes.js` rebuilt all 36 (180 shapes) and `tools/PictureLab/check-citations.js` still passes for the 24 entries in the C# file. `docs/reviews/D111-achievements/citations.png` previews all 36 game drawings.

## Files

| File | What |
|---|---|
| `launch/achievements/achievements.json` | 36 entries in D110 order: `id`, `steam_api_name`, `name`, `description`, `hidden`, `pictures`, `citation`. |
| `launch/achievements/icons/` | 72 PNGs (36 `_ACHIEVED`, 36 `_UNACHIEVED`), all 256×256, 8-bit RGBA PNG. |
| `launch/achievements/contact-sheet.html` | All 72 icons at 256, 64 and 32 px on light and dark walls (pairs: earned left, not-yet-earned right). Open in a browser. |
| `launch/achievements/UPLOAD.md` | Numbered manual Steamworks steps for Humza, Valve quotes and the automatic icon-naming and Spoiler rules. |
| `launch/achievements/CITATIONS-new.txt` | The 12 C# lines above as a plain text file. |
| `tools/PictureLab/build-achievements.js` | Zero-download icon builder: 100×100 shape definitions → 72 PNGs through installed PowerShell/System.Drawing, then the contact-sheet HTML. |
| `tools/PictureLab/check-achievements.js` | Zero-dependency checker: JSON order/ids/copy, lengths, C# sync, CitationArt sync, PNG signature/chunks/CRC/IHDR/raster, file uniqueness, structural earned-vs-unearned difference, script-overlap shingles. |
| `Assets/DepartmentOfOrder/Content/Resources/CitationArt.json` | +12 new drawings appended after the original 24 (984 added lines, no existing lines changed). |
| `docs/reviews/D111-achievements/` | `light-full.png`, `dark-full.png`, `light-small.png`, `dark-small.png` contact-sheet captures and `citations.png` preview. |

No `.asmdef`, `.meta`, C# file, save version or game asset outside `CitationArt.json` changed. `launch/` and `tools/` are outside Unity's `Assets/`, so no new `.meta` files are needed.

## Commands and actual results

```
node tools/PictureLab/build-achievements.js
Rendered 72 achievement pictures
Wrote launch/achievements/icons (72 PNGs) and launch/achievements/contact-sheet.html

node tools/PictureLab/check-achievements.js
PASS D111: 44864 checks - 36 achievements, 72 unique 256x256 PNG icons, 36 citation drawings
  D110 ids: built-in D110 register (dot/D110-achievements d1dfb3b); 12 natural / 12 approach / 12 curious; 5 spoilers
  longest copy: name 47/48 chars (47/127 bytes), reason 106/130, hint 57/80, description 219/255 chars (219/255 bytes)
  achieved vs not-yet-earned luma: weakest walking-authority (33.1% of pixels differ, MAE 45.2)
  six-word shingle copy check: no repeats among the 36 or against the script; citation art: 36 distinct 80x80 drawings

node tools/PictureLab/honours-shapes.js
PASS: 36 honours, 180 shapes

node tools/PictureLab/check-citations.js
PASS: all 24 citations in Core/Citations.cs have distinct drawings.

dotnet run --project Validation/Verify.csproj
exit 0; PASS citations: 24 petty citations ...; PASS citation checks: 445 assertions; (all existing suites passed)
```

`docs/ACHIEVEMENTS.md` is not on `origin/main`; this branch is based on `origin/main`, so `check-achievements.js` compares against the fixed D110 id list built in from Dot's `dot/D110-achievements` register at `d1dfb3b` and will cross-check `docs/ACHIEVEMENTS.md` automatically once that file lands. The existing `Verify` suite is C# only and does not run `check-achievements.js`; it was run to make sure the 12 added `CitationArt.json` entries did not disturb any existing check. Contact-sheet PNGs were captured with installed headless Chrome at 1750 px wide from `contact-sheet.html?only=light-full|dark-full|light-small|dark-small` (full 4000 px tall, small 880 px tall).

## Pictures and the five weakest

The contact sheet has 36 pairs on light and on dark at 256 px, then all 36 pairs at 64 px and again at 32 px. 64 px is the smallest size Steam accepts; 32 px is an extra stress test. Every earned icon is unique, opaque, square, and draws its motif large enough to read at 64 px; nothing uses words. The unearned icon is not a colour filter: the checker requires at least 20% of pixels to change by more than 24 luma and compares mean absolute luma difference (weakest pair is still 33.1% / 45.2, `walking-authority`).

**The five weakest earned pictures**, honestly:

1. **belt-and-stamp** — belt, buckle and rubber stamp compete in a tight lower-right corner; at 64 px the stamp reads as a small pawn or tag, and its unearned outline is the busiest of the outline set.
2. **travelling-office** — reads first as a plain suitcase and echoes the nearby `travelling-desk` icon; the "office/chair endowed to wander" idea only lands after reading the caption.
3. **second-oath** — the two rolled oath certificates read like capsules or batteries; there is no glanceable second hand or repeated act.
4. **walking-authority** — the wax seal on a dark cane can look like a magnifying glass or lollipop, and the red footprint at the tip nearly disappears at 32 px.
5. **post-commended** — the diagonal pneumatic canister and its gold medal share one small diagonal; at 64 px it can read as a red-banded ticket or rocket rather than sorted post.

Runners-up: `queue-theory` (the four queue figures can read as coloured pegs in a rack at 32 px) and `market-stop` (diamond, two circles and a route bar make an eye-like shape before it reads as a stop). The unearned outlines for `all-carbons`, `four-endings` and `belt-and-stamp` are the densest at 64 px.

## Limitations and handoff

- No Unity Editor was opened and no compile/PlayMode/real-game check was claimed. `CitationArt.json` JSON shape was validated by script only; Unity will import the already-present `.meta`.
- D111 does not change C#; Claude/Dot still need to add the 12 lines above, raise `Citations.ExpectedCount` and `Validate()` per-kind counts, and wire the D110 integration as planned. `Core/Citations.cs` on this branch still has the original 24.
- D111 uploaded and signed in to nothing. Humza enters achievements in Steamworks by hand using `launch/achievements/UPLOAD.md`; D112 owns any later platform adapter work.
- Valve's page has no stated editor/localisation character limit; our copy is kept under the legacy 128-byte name / 256-byte description sizes and under 48/130/80 characters for the game. If Valve's live editor later rejects a length, shorten the affected `achievements.json` entry and re-run the checker.
- The visible Steam names/reasons for the original 24 are unchanged. One existing name is longer than 40 characters: `Commissioner's Certificate of Moderate Progress` (id `middle-ambition`) is 47, inside our 48-letter limit and far inside 127 bytes.
- Checker does not verify exact Steamworks API name uniqueness at Steam (no account used); API names are unique locally and match `HONOUR_<ID>`.

## Next actions

1. Claude/Dot: add the 12 lines above to `Core/Citations.cs`, update `ExpectedCount = 36` and the per-kind count from 8 to 12 in `Citations.Validate()`; add the 12 `AchievementRecord` rules from D110 and merge `CitationArt.json` changes cleanly (the JSON is append-only after the original 24).
2. Humza: follow `launch/achievements/UPLOAD.md` when the Steamworks app is ready; nothing has been published.
3. D112: reuse the exact 36 API names in `achievements.json` for the Steamworks adapter.
