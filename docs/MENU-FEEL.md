# Menu feel

D53 / PRJ-2614, with D28 / PRJ-2590 and D39 / PRJ-2600. Humza asked for menus that feel smooth and animated to click through, as well as looking right. The energy is borrowed from stylised role-playing games. Every shape, movement and sound is ours.

## What moves

- **Moving through a list.** The red bar travels from line to line. It can change direction halfway. The words on the chosen line hop, and the line it left settles back.
- **Choosing.** The line turns inside out for a twentieth of a second and lands with a slap. The old page is thrown off and the new one swings in behind it.
- **Going back.** The same movement runs the other way.
- **Holding a direction** repeats, and stops at the end of the list. The left stick works in menus too.
- **Sound.** A flick for each line, a slap for a choice and a sweep for each page, all made by the game itself.

Nothing waits for an animation. A press in the middle of one is taken at once. Reduced motion turns all of it off.

## Also fixed

- **Falling through the street.** In one 0.8.1 test the clerk fell through the ground on arriving. Arrivals now wait until there is a floor. A player who still falls is put back at the door. The Soak run now makes 120 arrivals, repeats the exact sequence that failed 60 times (finished city, title, new campaign, run to the door), and drops the clerk below the street once to prove the rescue. The original fall was seen once and has never been reproduced, so **its cause is not proven**.
- **The wrong face on the telephone.** A new caller could appear for a moment with the last caller's face. The picture is now drawn as the line connects.
- **Old pictures in the evidence folders.** Test runs now start with an empty folder. Two screens reported as old-style in the [fresh-eyes review](https://github.com/Hum2a/department-of-order/pull/33) were left over from an earlier build.

## Evidence

Player source `d74b227`. Local package only, 40,581,382 bytes, SHA-256 `f9ae7a360ca3e9c71141e459cfc1961dec43f6e5967f8a2f928691c47f014077`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 62 passed / 19 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Finished, nothing clipped. Peak private memory 1,091.7 / 713.2 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished, nothing clipped at 120% text. No frame over 16.7 ms at 1080p. 1 of 5,990 at 720p, 19.0 ms |
| `./tools/Veyr.ps1 Soak -Height 1080` / `720` | 3.9 minutes each, no frame over 16.7 ms. Memory -2.0 / +0.9 MiB from lap 2 to lap 7, no new shapes |
| `./tools/Veyr.ps1 Voiceless` | Finished with a broken bridge and with none |
| `./tools/Veyr.ps1 Package` | Built |
| `./tools/Veyr.ps1 ExtractReview -Height 720` | 213 files matched and the first replay finished |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

All input was virtual.

## Needs a person

Whether it feels good, whether the sounds suit it, and whether the movement is comfortable.
