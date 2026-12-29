# D101: smooth play

Joins D98 (what each frame costs), D99 (calm loading) and D100 (light pages) and finishes the work on the Windows build.

**The smoothness targets are not met.** The targets are: slowest 1% of frames under 16.7 ms, a stamp page within 25 ms, and no pause over 50 ms.

## Measured on the Windows build

One route of about a minute, on screen: title, six places, pages and stamps. The computer was busy with other work in every run, so single runs swing widely. Late means over 16.7 ms.

| Size | Build | Late frames | Slowest 1%, ms | Over 50 ms | Over 100 ms |
| --- | --- | --- | --- | --- | --- |
| 1280x720 | before | 12% | 40.43 | 9 | 1 |
| 1280x720 | now | 21% | 38.73 | 6 | 1 |
| 1920x1080 | before | 18% | 33.26 | 3 | 0 |
| 1920x1080 | now | 5% | 36.19 | 7 | 2 |
| 3440x1440 full screen | before | 32% | 47.42 | 10 | 2 |
| 3440x1440 full screen | now | 26% | 59.50 | 26 | 2 |

Command: `tools/Veyr.ps1 Smooth -Height 720`, `-Height 1080`, `-Full`.

- The usual frame takes 3 to 5 ms of the game's own work and 1 to 3 ms on the graphics chip. That fits easily.
- Most of a late frame is spent waiting to be shown. An empty loop that draws nothing also runs late on the same screen when the computer is busy. The game cannot fix that part.
- What remains the game's: arriving in place 5 or 6 (setting up the city takes 21 to 41 ms, behind the curtain) and opening some pages (11 to 27 ms of drawing).
- Some long pauses match nothing the game marks, including one of 220 ms on a stamp page. They move from run to run. Cause not proven.

## Changed

- Places are fetched and set up behind the curtain, a little each frame. Shapes are kept for the next visit, up to 40 MB.
- A page redraws only what changed. The stamp's figures roll without redrawing the page.
- Saves are written off the main thread.
- The game fills the screen by default and keeps time with the screen it is on. Settings has a screen page that goes back by itself after 10 seconds.
- Low quality draws fewer pixels.

## Found while checking

- **Black screen.** A page piece taken from storage could trade places with one still showing, which was then never hidden. Old full-screen backgrounds could cover the game. Fixed. `Pages.NothingOfTheLastPageIsLeftShowing` repeats the sequence and then 200 random pages. Every page check now also fails if anything is left over.
- **Street shapes test.** It counted shapes before the street had finished building and did not allow for those kept on purpose. It now waits and lets them go first.

## Checks

| Check | Result |
| --- | --- |
| `dotnet run --project Validation/Verify.csproj` | passed |
| EditMode | 80 passed, before the black screen fix |
| Build | 0 errors |
| PlayMode | 34 passed. One earlier run failed: a tune took over 12 s to start on a busy computer |
| Review 720 | finished, nothing clipped |
| Hands 1080 | finished, nothing clipped at 120% |
| Mishaps 1080 | 0 faults |
| Review 1080, Hands 720, Mishaps 720, Soak, Package | not run on this code. They belong to the full check in D113 |

## Open

- The game sometimes stops at launch on a "Fatal error" box before it writes a log. Seen four times, not in the last 14 launches. Not explained. The launcher script now records what the box says.
- Humza to play it with other work paused and say whether it feels smooth.
