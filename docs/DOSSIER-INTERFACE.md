# Dossier interface 0.8.0 · Windows internal review

Local package only. No release or merge is authorized by this page. [Play guide](PLAY.md) · [art direction](ART-DIRECTION.md) · [per-ticket evidence](ACCEPTANCE.md)

## What is new

Every screen is redrawn as a government file with a temper: title, settings, bindings, walking display, calls, cards, replies, journal, carbons, personnel reviews, all three desk games, scenes, travel cards, captions and credits.

- An original cut-paper alphabet of 49 characters for titles, menus and names.
- Torn documents, leaning slabs, a jagged stamp, and the Ministry's concentric squares as the one emblem.
- Pages slide in, the chosen line jumps out, and filing a case throws a band across the screen with the Ministry's verdict on its own work, such as WORSE, BUT TIDY.
- Type picks dark or light ink from what it stands on.

No rule, script line, save or control changed. The look follows comic-panel interfaces. No shape, letter or image comes from another game.

## Evidence

Player source `caf23a5`. Package `Builds/DepartmentOfOrder-0.8.0-caf23a5053-win64.zip`, 40,571,092 bytes, SHA-256 `80f4034075d1e47f25c51047ca11c6ecbcc64803776e69d78baae85f2278a88f`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 56 passed / 18 passed. Three new tests cover the alphabet, the titles and fitting |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Four endings each, nothing clipped. Peak private memory 1,194.9 / 751.2 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished with real key and controller events at 120% text in high contrast, nothing clipped. 1,117.5 / 729.3 MiB |
| `./tools/Veyr.ps1 Voiceless` | Finished with the fallback voice |
| `./tools/Veyr.ps1 Package`, `ExtractReview -Height 720` | Extracted copy finished, nothing clipped |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

The hands-on run checks that a page and a choice move, settle and leave the same rows to pick from, that the verdict band is gone within 0.8 seconds, and that reduced motion skips all of it. Walking at the 120 frame cap had no frame over 16.7 ms at either size, worst 9.8 ms.

## Limits

- Peak memory in the 1080p review was about 47 MiB above 0.7.1, from one run of each. The 720p and hands-on runs did not rise by more than 4 MiB.
- The 1080p screenshots look greyer than play. The offscreen capture sends the interface through the colour grade and vignette. In play it is drawn over them.
- Whether it feels good, and whether the motion is comfortable, needs a person at the screen.
- Street signs and the 3D world keep their earlier lettering.
- Large text and high contrast were checked together. Large text in the normal colours was not checked separately.
- Physical devices, listening, a disconnected launch and a second PC were not tested.
