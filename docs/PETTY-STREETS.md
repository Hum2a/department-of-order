# Petty Streets 0.6.0 · Windows internal review

Local package only. No release or merge is authorized by this page. It uses the same `Builds/CarbonCopy` build folder and `CarbonCopy` save folder as 0.5.1. The 0.5.1 package is kept. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md)

## What changed

| Area | Change | Tickets |
| --- | --- | --- |
| Public improvements | Each of the ten rules is built in the ward it was announced in, and stays there on later days: an umbrella height bar, an anthem doorbell, a walking limit, a lukewarm soup counter, a queue for the queue, a shut kiosk for laughter permits, bricked-up balconies, a minister's car at the old tram stop, a roped-off Sunday and one birthday cake for everybody. | D37, D41, D46, D48 |
| Pedestrians | From day three nobody walks faster than the Deputy Minister. | D12, D48 |
| Interface text | 381 menu, note and report phrases moved from code to `Phrases.json`, each with a fixed id. | D26, D30 |
| Tests | Every rule has to be built in the right ward and stay. Every phrase has to exist, be used and receive the values it expects. The movement sweep repeats with all ten rules in place. | D06, D26, D30, D37 |

## Candidate

| Local artifact | Value |
| --- | --- |
| Player source | `1de2d9d7234d4b33c2b8bf39c073b4477ec59475` |
| Package | `Builds/DepartmentOfOrder-0.6.0-1de2d9d723-win64.zip`, 40536299 bytes |
| ZIP SHA-256 | `576686AF2E8784405E3FB62324C3804106B48FF1061BFCF61656C63E74F1FA37` |
| VeyrSpeech.dll SHA-256 | `C6676D3478B671D527358128891A2ABFA3379304DBFEA27FA1E820B60B0A2A78` |

Later commits on the branch change documentation only.

## Checks

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` | 45 passed |
| `./tools/Veyr.ps1 PlayMode` | 15 passed. Every prompt in reach and no way out of any scene, with one rule built and with all ten. |
| `./tools/Veyr.ps1 Build` | 0 errors, no compiler warnings |
| `./tools/Veyr.ps1 Review -Height 1080` and `720` | Four ten-day campaigns and four endings at each size, 145 screenshots each, nothing clipped |
| `./tools/Veyr.ps1 Hands -Height 1080` and `720` | First day on virtual keyboard alone, then virtual controller alone. Every case, reply and notice fits at the largest text size. |
| `./tools/Veyr.ps1 Voiceless` | Damaged and missing speech library: all 103 lines play as the murmur |
| `./tools/Veyr.ps1 Package`, then `ExtractReview -Height 720` | 213 files matched, full run repeated from the extracted copy |

Peak private memory was 1,141 MiB at 1080p and 738 MiB at 720p, the same as 0.5.1.

An earlier play test run failed. A pedestrian who stopped just short of the end of its route set off, reached the end and turned round, and the test read that as not moving on. The test now accepts a turn. The checks above are from one later run in which every step passed.

## Limits

- All of this is scripted. Nobody has played it yet, so humour, length, comfort and sound are not judged.
- Text on street signs is still set in `Editor/`. Rank names and the forecast under each choice are still in `Core/`. There is no translation.
- A disconnected launch, a second computer, physical devices and distribution rights are still open.
