# Cut signs 0.8.1 · Windows internal review

Local package only. No release or merge is authorized by this page. [Play guide](PLAY.md) · [the 0.8.0 interface](DOSSIER-INTERFACE.md) · [per-ticket evidence](ACCEPTANCE.md)

## What is new

- Every sign, screen and poster in the city and the office now stands in the Ministry's own cut letters. Notices put up in a hurry lean a little. Bulletin headlines and decrees are pasted up letter by letter.
- The records sign in the office no longer hides behind the pipes.
- The line at the top of the walking display stays on one line for a Commissioner.

No rule, script line, save or control changed.

## New checks

- **Mouse.** `Hands` now plays the first day with the mouse looking, pointing and pressing, and the keyboard only walking, running and opening or closing the file. It then plays a broadcast and a complaints window at full speed by clicking, and needs the top grade in both.
- **Large text in the normal colours.** Every page of the 120% check is now also photographed in the normal colours.
- **Contrast.** Each line is measured against the panel under it. A run fails below 4.5 to 1, or 3 to 1 for large type. Type laid straight over the 3D view is not measured.
- **Wrapping.** A run fails if a label meant for one line takes two.
- **Signs.** A test opens all six scenes at every step of a full campaign and checks that each sign keeps every letter.
- **Soak.** A new `Soak` action goes round the finished city seven times at the 120 frame cap and leafs through the paperwork. It fails if memory or shapes pile up.

## Evidence

Player source `7afef44`. Package `Builds/DepartmentOfOrder-0.8.1-7afef445a7-win64.zip`, 40,575,854 bytes, SHA-256 `a4be01aecc631c6d7f59dcbed601188feaa38d28231bb009bf410fe99de5b31d`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 62 passed / 19 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Four endings each, nothing clipped, faint or needlessly wrapped. Peak private memory 1,089.5 / 710.6 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Mouse, keyboard and controller days, two desk games by mouse at top grade. Weakest line 4.4 to 1, in large type. 1,070.9 / 688.3 MiB |
| `./tools/Veyr.ps1 Soak -Height 1080` / `720` | 3.2 minutes each. Memory +0.2 / +0.9 MiB from lap 2 to lap 7, no new shapes. At 720p 2 of 20,992 frames were over 16.7 ms, worst 17.9 ms |
| `./tools/Veyr.ps1 Voiceless` | Finished with a broken bridge and with none |
| `./tools/Veyr.ps1 Package` | Built |
| `./tools/Veyr.ps1 ExtractReview -Height 720` | All 213 files matched. **The first replay failed.** A second replay of the same package finished. |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

## Known fault

In the first replay of the extracted package, after three complete campaigns, the clerk fell through the street on starting a new one. It was seen once in this set of runs. This package should not be handed to players. The next version waits for solid ground before anyone walks and puts a fallen player back at the door.

## Limits

- The mouse is virtual. Comfort and aim with a real one need a person.
- The soak is a few minutes long and offscreen. It is not an hour of real play.
- Whether the city looks better in these letters needs a person at the screen.
- Listening, physical devices, a disconnected launch and a second PC were not tested.
