# Petty Power 0.5.1 · Windows internal review

Local package only. No release or merge is authorized by this page. Uses the same `Builds/CarbonCopy` build folder and `CarbonCopy` save folder as 0.5.0. The 0.5.0 package is kept. [Play guide](PLAY.md) · [tone and authoring](AUTHORING.md#is-it-petty-enough) · [per-ticket evidence](ACCEPTANCE.md) · [0.5.0 evidence](CARBON-COPY.md).

## Direction from the owner

The government should be comically evil: it makes ordinary life worse for very petty reasons that still sound somewhat realistic. That is now pillar 5 of the [game design](GAME-DESIGN.md).

## What changed

| Area | Change | Tickets |
| --- | --- | --- |
| Script | All 44 cases, most replies and nine of the ten daily news items now take something small from the public, for a vain reason, with an excuse. Option order, prices and effects are the same, so saved games replay to the same score. | D36, D40, D45, D48 |
| Public improvements | One new rule a day on a street notice, with the official reason and the real one in pencil. The radio announces it. The lobby board lists every rule still in force. | D37, D41, D46 |
| Second reader's findings | Final-second tube jam, repeated evening scene, device prompts and numpad Enter in scenes, pause wording, reward cap wording, and dialogue that ignored earlier choices. | D24, D28, D30, D40, D46, D47, D48 |
| Voice failure | A voice that fails mid-line is replaced by the murmur. A damaged or missing speech library falls back to the murmur for the whole script. | D49 |
| Saves | Copies from 0.3.0 are automatic, like 0.3.1 and 0.4.0. Tests open genuine ledgers written by those versions. | D16, D31 |
| Crowds | A test shows that pedestrians and flags allocate no managed memory per frame. | D12, D29 |
| Authoring guide | Fills the six gaps found in the writer trial. | D26 |

## Candidate

| Local artifact | Value |
| --- | --- |
| Player source | `4d2419fe72e97b0633a9724d0a478cff6e8ce637` |
| Package | `Builds/DepartmentOfOrder-0.5.1-4d2419fe72-win64.zip`, 40493776 bytes |
| ZIP SHA-256 | `E0AF424C2E12BB36E7DB6978FFABE9E740F3AA3F6F4D0FFE5C4BDE74D73F1D01` |
| VeyrSpeech.dll SHA-256 | `171B2F1D5B099742D0B1281847B069E526C033FA5E96BD4FD0507735AEB100C4` |

Later commits on the branch change documentation only.

## Checks run

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 Check` | Passed on the same rules and content. 52,608 opening paths, 4,096 campaigns, all 175 options, 3,600 tube deliveries, 2,880 broadcasts, ten sheets. |
| `./tools/Veyr.ps1 EditMode` | 40 passed at 7edb477. The only later code change is in the hands-on check. No compiler warnings. |
| `./tools/Veyr.ps1 PlayMode` | 15 passed at 7edb477. |
| `./tools/Veyr.ps1 Review -Height 1080` and `-Height 720` | Each: four ten-day campaigns, four endings, all 103 voice lines, save recovery and imports, 135 screenshots, no clipped line. |
| `./tools/Veyr.ps1 Hands -Height 1080` and `-Height 720` | Each: a full first day on virtual keyboard alone, then virtual controller alone. Then every case, reply and notice in the game measured at the largest text size. Nothing clipped. |
| `./tools/Veyr.ps1 Voiceless` | Damaged library, then missing library. All 103 lines murmured with captions. |
| `./tools/Veyr.ps1 Package`, then `ExtractReview -Height 720` | Every packaged file matched and the extracted copy repeated the whole 720p review. |

Peak private memory was 1,143 MiB at 1080p and 736 MiB at 720p.

## Needs a person

- Is it funny, and is the pettiness clear without explanation?
- Everything in [the 0.5.0 list](CARBON-COPY.md#needs-a-person): fun, length, difficulty, listening, physical devices, motion comfort, a disconnected launch, a second PC and distribution rights.

## Left as they were

The tube orders, live broadcasts and carbon sheets keep their 0.5.0 text. Their word rules are balanced, so any rewrite needs its own check.
