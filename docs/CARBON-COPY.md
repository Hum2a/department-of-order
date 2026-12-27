# Carbon Copy 0.5.0 · Windows internal review

Local package only. No release or merge is authorized by this page. The candidate builds into `Builds/CarbonCopy` and saves to its own `CarbonCopy` directory. Earlier builds and saves are not touched. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md) · [provenance](ART-LICENSES.md) · [previous candidate](OVERTIME.md).

## What changed

| Area | Change | Tickets |
| --- | --- | --- |
| Live broadcast | A second mid-shift job. Bleep the listed words as a live speech crosses the needle. The list grows twice. It alternates with the tube rush and has the same slow, delegate and off settings. | D28, D47 |
| Venn's carbons | One hidden sheet a day, with a hint in the journal. All ten unlock a short scene after the ending. They never affect credits or endings. | D41 |
| Title record | The title screen counts endings seen and sheets found. | D41 |
| Pedestrians | They stop with both feet down when the clerk is in their way, then walk on. | D12 |
| Surfaces | Removed coplanar faces on the Lantern street posts and Archive shop windows, where two finishes could flicker. | D37 |
| Saves | A 0.4.0 or 0.3.1 campaign can be copied into an empty slot. The original is only read. Version 5 is written once a sheet is found, and 0.4.0 cannot open a version 5 save. | D16, D31 |

## Candidate

| Local artifact | Value |
| --- | --- |
| Player source | `b3644f150acc585ef36ddf72004a67f9c9e54f6e` |
| Package | `Builds/DepartmentOfOrder-0.5.0-b3644f150a-win64.zip`, 40,484,821 bytes |
| ZIP SHA-256 | `D77D688353D23D71299C6EC4A756AD0BA0AED8D4FD30EA24FB0130F82A4E618B` |
| VeyrSpeech.dll SHA-256 | `38F218360EBC8EFC8C0367BA09CDAA33CEC871397C42E1469C92D426DC42DA4C` |

Later commits on the branch change documentation only.

## Checks run

On the player source above unless a row says otherwise.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 Check` | Passed at 258e189. The rules and content are identical in b3644f1. 4,096 campaigns, all 175 options, 3,600 tube deliveries, 2,880 broadcasts. A prompt hand and one 0.25 s late always earned 2. Mashing and idling always earned 0. |
| `./tools/Veyr.ps1 EditMode` | 34 passed. Includes a check of all six scenes for two finishes sharing a visible plane. It covers upright scenery blocks, not rotated pieces, props or characters. |
| `./tools/Veyr.ps1 PlayMode` | 10 passed. Sweeps every reachable quarter metre of six scenes, morning and evening: no holes, no escapes, every prompt in reach and every sheet in plain sight. 5 of 5 walkers gave way with no foot movement. |
| `./tools/Veyr.ps1 Review -Height 1080` and `-Height 720` | Each: four ten-day campaigns with four endings, 23 tube runs, 20 broadcasts, ten sheets, 93 of 93 voice lines, backup recovery, 0.4.0 and 0.3.1 save import, 125 screenshots. |
| `./tools/Veyr.ps1 Hands -Height 1080` and `-Height 720` | Each: a full first day using only a virtual keyboard, then only a virtual controller, about 60 s and 350 to 370 presses each. Includes leaving the desk with a file open and returning to it. Largest text, high contrast. |
| Text clipping, in every screenshot | No line lost characters. The smallest type was 14 page pixels on a 720-line page. |
| `./tools/Veyr.ps1 Package`, then `ExtractReview -Height 720` | 213 files matched by SHA-256. The extracted copy repeated the whole 720p review. |
| Fresh clone from GitHub at 258e189 | Imported, passed 34 EditMode tests and built with 0 errors in 281 s. The clone stayed clean. It used this PC's Unity licence and package cache. |
| Normal windowed launch, 1280 × 720 | Responding after 21 s, no sockets in 14 samples, closed cleanly. Only the title screen was exercised. |

Two problems were found by looking at screenshots rather than logs. The review camera photographed two sheets through furniture, so sight checks now use the visible scenery and not only colliders. A banner blocked the last shot of the new scene, so the camera moved.

Review and Hands runs are hidden, muted and scripted. The virtual devices feed the game's real input path, but no physical device was used. The Hands runs hurry through staged scenes.

## Measured rendering

Ryzen 7 5800H, RTX 3070 Laptop GPU. Offscreen, uncapped, short stationary samples. These are not display frame rates.

| Scene | 1080 medium mean / p95 ms | 720 low mean / p95 ms |
| --- | ---: | ---: |
| Archive street | 1.74 / 2.12 | 1.45 / 1.82 |
| Records | 1.27 / 1.57 | 0.96 / 1.19 |
| Tube rush | 1.11 / 1.36 | 1.06 / 1.24 |
| Broadcast | 1.03 / 1.26 | 0.93 / 1.08 |
| Jubilee square | 2.07 / 2.72 | 1.71 / 1.96 |
| Lantern | 1.68 / 2.18 | 1.37 / 1.56 |
| Iron | 1.43 / 1.82 | 1.13 / 1.47 |

Peak private memory was 1,145 MiB at 1080p and 736 MiB at 720p. The highest 1080p reading for 0.4.0 was 1,092 MiB. The 1080p peak for this version was between 1,137 and 1,145 MiB in three runs of near-identical builds.

## Needs a person

- Is it fun, and does it last about an hour for someone new?
- Are the broadcast and the tube too easy or too hard? Are the sheet hints fair?
- Do the voices, bleeps and music sound good?
- Physical keyboard, mouse and controller, and motion comfort.
- A launch with the network disconnected. No sockets were seen, but the machine was online.
- A second computer, sustained frame rate in a normal window, and distribution rights.

## Known limits

- Passers-by can cross in front of a staged shot.
- People are not solid. A player can walk into someone who is standing still.
- Interface text is not all in content files, so translation is not possible yet (D30).
