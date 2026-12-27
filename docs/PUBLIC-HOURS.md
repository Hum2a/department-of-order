# Public Hours 0.7.0 · Windows internal review

Local package only. No release or merge is authorized by this page. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md) · [window rules](COMPLAINTS-WINDOW.md)

## What is new

- **Complaints window** on days three, six and nine, in place of that day's tube or broadcast. Six people ask for something small and the clerk stamps the one excuse that mentions it. The rules and copy are Dot's (#21). The three days match the independent pacing report (#24).
- **Petty post and broadcasts** from #20. That rewrite cut how much a speech varies between campaigns, so every speech now has two three-way word swaps.
- **Review fixes.** Walkers halt when somebody steps in late, the hands-on check ignores every other device, the 14 Cr cap is worded correctly and the staff board shows the first rule.

A settled paper moves on after 1.4 seconds (2.2 relaxed) instead of waiting out its turn. A second stamp in that time still spoils it.

## Evidence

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

## Limits

- A slightly late bleep can still silence the next innocent word. The rule half of the fix is in #26.
- 0.6.0 and later share one save folder. Do not run an older copy on the same ledger. It cannot read a new save and may offer the old backup.
- Physical devices, listening, reading comfort, a disconnected launch and a second PC were not tested.
