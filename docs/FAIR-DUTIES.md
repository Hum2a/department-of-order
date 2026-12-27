# Fair duties

D47 / PRJ-2610, D22 / PRJ-2584 and D46 / PRJ-2609. This takes in three results from the reviewers: the [duty lab](https://github.com/Hum2a/department-of-order/pull/37), the [balance lab](https://github.com/Hum2a/department-of-order/pull/36) and the [punch-up](https://github.com/Hum2a/department-of-order/pull/34).

## Time to read at the window

Each complaint had 6.7 seconds, and 10 on Relaxed. That was too short to read the request and three printed excuses. It is now 12 seconds, and 22 on Relaxed.

The queue still moves on just after a stamp, so a quick player finishes as fast as before. The wait before stamping stays at 1 second (1.5 on Relaxed). It used to be a share of the turn and would have grown with it.

## Blind patterns pay less

Pressing the same keys in a fixed cycle won the best ending more often than it should. Six favours now give 2 less Loyalty or Trust.

| Decision | Choice | Was | Now |
| --- | --- | --- | --- |
| glass | Reclassify the room as a bath | Loyalty +3 | +1 |
| hammer | Pick the long ceremonial hammer | Loyalty +4 | +2 |
| lease | Auction the naming rights | Trust +2 | 0 |
| seal10 | Fit it to the cane | Loyalty +4 | +2 |
| ledger10 | Pay for the privilege | Loyalty +2 | 0 |
| name10 | Under my own hand | Trust +2 | 0 |

Best endings in the balance lab, before and after:

| Way of playing | Before | After |
| --- | --- | --- |
| Best fixed cycle | 66.6% | 36.9% |
| Dearest choice on odd days | 56.7% | 19.6% |
| Careful play | 98.8% | 98.8% |

A fixed cycle still wins about a third of the time. These are simulated players, not people.

## Saved campaigns keep their prices

A save stores the choices, and the game works the numbers out again when it opens. A price change would therefore have altered old campaigns, and could have made one unreadable by changing a rank. Each repriced choice now records what it used to add. Campaigns begun earlier keep the old prices, on the row and in the sum. New ones are saved as version 7. An older build cannot open a version 7 save.

`Validation/BiscuitChecks.cs` replays three finished campaigns against results taken from the build before this change (`d74b227`), as well as the six older saves.

## Fifteen replies

Fifteen of the sixty suggested rewrites were worth using. Most keep the original line and add a petty consequence, such as the drawer that costs extra to open. The rest lost a joke or the thread of the story.

The run call in the tube game no longer covers the standing orders.

## Left alone

- **The caller over the title menu.** Only the test tour rings the telephone there. A player never sees it.
- **Broadcast timing** and the core guards are with OpenCode.
- **Rusk's hat, the cake beside the bulletin and street signs at the edge of the view** need a person's opinion first.

## Evidence

Player source `734ef38`, which holds fair duties, the new replies, the gibberish voices and the core guards together. They were tested as one build, not one at a time. Local package only, 40,533,765 bytes, SHA-256 `0722d8e1ffdfca4e911c1720cf82878208380bf9915afbc158b52d8630ca0234`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 65 passed / 19 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Finished, nothing clipped. 107 of 107 lines voiced at one level. Peak private memory 1,081.6 / 705.2 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished, nothing clipped at 120% text, no frame over 16.7 ms |
| `./tools/Veyr.ps1 Soak -Height 1080` / `720` | 3.9 minutes each. Memory -1.0 / +0.4 MiB from lap 2 to lap 7, no new shapes. At 1080p 3 of 20,900 frames were over 16.7 ms, worst 23.4 ms, while other work may have been running on the PC. None at 720p |
| `./tools/Veyr.ps1 Package` | Built |
| `./tools/Veyr.ps1 ExtractReview -Height 720` | 212 files matched and the first replay finished |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

All input was virtual.

## Needs a person

Whether twelve seconds feels right, whether the choices still feel worth making, and whether the new lines are funny.
