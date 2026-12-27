# Public Hours 0.7.1 · Windows internal review

Local package only. No release or merge is authorized by this page. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md) · [window rules](COMPLAINTS-WINDOW.md)

## What is new in 0.7.0

- **Complaints window** on days three, six and nine, in place of that day's tube or broadcast. Six people ask for something small and the clerk stamps the one excuse that mentions it. The rules and copy are Dot's (#21). The three days match the independent pacing report (#24).
- **Petty post and broadcasts** from #20. That rewrite cut how much a speech varies between campaigns, so every speech now has two three-way word swaps.
- **Review fixes.** Walkers halt when somebody steps in late, the hands-on check ignores every other device, the 14 Cr cap is worded correctly and the staff board shows the first rule.

A settled paper moves on after 1.4 seconds (2.2 relaxed) instead of waiting out its turn. A second stamp in that time still spoils it.

## Evidence for 0.7.0

Player source `fb55c85`. Package `Builds/DepartmentOfOrder-0.7.0-fb55c85090-win64.zip`, 40,556,526 bytes, SHA-256 `0e685a149fe72a6dc66b9a0b7548bff13bce22c104857e861aa8851f2a72e82d`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 51 passed / 17 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Four endings and 153 screenshots each. Nothing clipped. Peak private memory 1,135.7 / 733.5 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished. All 60 complaints fit at 120% text |
| `./tools/Veyr.ps1 Voiceless` | Finished with the fallback voice |
| `./tools/Veyr.ps1 Package`, `ExtractReview -Height 720` | Extracted copy finished, nothing clipped |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

In the player a careful clerk refused six of six on every window. Always stamping the middle slip got two and earned nothing. The first two stamps are sent as real keyboard and controller events, held down, with a pause between.

## What changed in 0.7.1

- **Late bleep.** A bleep that lands after a banned word no longer silences the innocent word that follows it (#26 for the rule, the player for the sound).
- **Own save folder.** Public Hours keeps its ledgers in `PublicHours`. Ledgers from the four older folders are offered as copies and the originals are never written to.
- **Improvements stop you.** The Sunday barrier, the umbrellas and the queue ropes could be walked through. Each now has an unseen barrier.
- **Biscuit warning** has its own line under the day's update, so neither replaces the other.
- **Ward band.** Wards one, five and six each have an original part that plays in time with the score outdoors and stops at a desk.
- A missing content file is named in the error.

## Evidence for 0.7.1

Player source `bd0fcb6`. Package `Builds/DepartmentOfOrder-0.7.1-bd0fcb6774-win64.zip`, 40,559,891 bytes, SHA-256 `dfdfebd03229f850d802b2ccc3fee803619a948c029a85a9478e88644b06956b`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` at `4cff090` | 53 passed / 18 passed. The one later commit only changes the player's own measuring run |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Four endings and 153 screenshots each, nothing clipped. Peak private memory at 1080p 1,147.5 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished at 120% text, nothing clipped. Peak private memory 1,117.1 / 725.9 MiB |
| `./tools/Veyr.ps1 Voiceless` | Finished with the fallback voice |
| `./tools/Veyr.ps1 Package`, `ExtractReview -Height 720` | Extracted copy finished |

Walking for ten seconds in each of five scenes at the 120 frame cap: mean 8.34 ms and worst 12.5 ms at 1080p, mean 8.34 ms and worst 9.8 ms at 720p. No frame took longer than 16.7 ms. This is measured offscreen, so it is the game's cost and not what a monitor displays.

## Limits

- Taking the dearest, cheapest and dearest option in turn still reaches Ascension in 62 to 71% of simulated campaigns. No rule was changed for it.
- Physical devices, listening, reading comfort, a disconnected launch and a second PC were not tested.
