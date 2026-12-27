# Biscuit Fund 0.6.1 · Windows internal review

Local package only. No release or merge is authorized by this page. It uses the same `Builds/CarbonCopy` build folder and `CarbonCopy` save folder as 0.6.0. The 0.6.0 package is kept. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md)

## The problem

Simulated players with one habit each played 400 campaigns on 0.6.0. No option in the docket was worse than another on every count, and chasing a single number always lost. One habit was too safe: paying for the most expensive option every time, without reading it, reached the best ending in 34% of campaigns and collapsed in 1%.

## The rule

Director Sable buys his biscuits with whatever is left in the tin each evening, and he needs 2 Cr.

| Evenings in a row under 2 Cr | Next morning |
| --- | --- |
| First | A warning |
| Second | Loyalty -3, Services -3, Heat +3 |
| Third and later | Loyalty -6, Services -6, Heat +6 |

One evening with 2 Cr or more resets the count. Vale's terms state the rule, the desk shows a warning while the tin is short, and the evening appraisal gives the exact cost. Costs and effects in the docket are unchanged.

## Before and after

400 campaigns each. The first two columns are the best ending, the last two are collapse.

| Habit | Chair before | Chair after | Collapse before | Collapse after |
| --- | --- | --- | --- | --- |
| Pay the most every time | 34% | 1% | 1% | 45% |
| Choose at random | 15% | 10% | 36% | 43% |
| Always fix the weakest number | 0% | 0% | 0% | 13% |
| Weigh every margin, ignore the tin | 90% | 73% | 5% | 23% |

A player who weighs every margin and also minds the tin reached the best ending in 89% of 200 campaigns, so the rule can be learned and does not lower the ceiling. These are simulations. They show which habits pay, not how hard the game feels.

## Independent check

Dot repeated this in #27 with separate code and 400 campaigns per habit. The direction holds and the exact figures depend on seeds, tie-breaking and duty bonuses, which this page did not state. Dot measured always paying the highest price at 34% best endings before and 7% after, or 2.5% when the rebate counts. Dot's careful player reached 98%.

Dot also found price patterns that still win without reading: expensive, cheap, expensive on repeat reached the best ending in 62% of campaigns, and expensive on odd days with cheap on even days in 56%. So "one mindless habit" above was too strong. The deck is mostly fixed, so some fixed patterns will always fit it. Nobody is told which, and no rule was changed for them.

## Saves

New campaigns are saved as version 6. Campaigns begun before 0.6.1 keep their old terms and their old version, and a test opens both. An older build cannot open a version 6 save.

## Evidence

Player source `8acb3c7`. Package `Builds/DepartmentOfOrder-0.6.1-8acb3c7deb-win64.zip`, 40,546,437 bytes, SHA-256 `4b4d65aea163eb0799a6f8013c5708e46751335640a87a6f5d33473f5f16b75e`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 49 passed / 16 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Four endings and 146 screenshots each. Nothing clipped. Peak private memory 1,140.1 / 735.2 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished. Nothing clipped at 120% text |
| `./tools/Veyr.ps1 Voiceless` | Finished with the fallback voice |
| `./tools/Veyr.ps1 Package`, `ExtractReview -Height 720` | Extracted copy finished, nothing clipped |
| `dotnet run --project Validation/Verify.csproj` | Exit 0, checker unedited |

## Limits

- At 120% text the penalty notice breaks before its last number. Nothing is hidden.
- No person has judged whether the rule feels fair or funny.
- Physical devices, listening, a disconnected launch and a second PC were not tested.
