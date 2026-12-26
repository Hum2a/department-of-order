# Overtime 0.4.0 · Windows internal review

Local package only. No release or merge is authorized by this page. The candidate builds into its own `Builds/Overtime` folder and saves to its own `Overtime` directory. The 0.2.0, 0.3.0 and 0.3.1 builds and saves are not touched. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md) · [provenance](ART-LICENSES.md).

## What changed

| Area | Change | Tickets |
| --- | --- | --- |
| Faces and calls | Jaw, lips, lids, brows and pupils on every character. Lips follow the sound. A picture telephone shows whoever is speaking. | D12, D38 |
| Voices | Ten speakers with their own pitch, pace and tone, levelled to within 0.1 dB. A wordless murmur replaces missing Windows voices. | D13, D17, D49 |
| Staging | Opening, nine mornings, evening bulletins, four endings, a recap on Continue and a lift ride with a floor counter. All skippable. | D27, D48 |
| Tube rush | A 40-second sorting game once per shift. Worth up to 2 Cr the next morning. Can be slowed, handed to Malk or switched off. | D28, D39, D47 |
| Filing | Heavier seal, screen and camera kick, rolling balances and new impact sounds. Reduced motion removes the movement. | D27, D39 |
| Saves | A 0.3.1 campaign can be copied into an empty slot. The original is only read. | D31 |

## Candidate

| Local artifact | Value |
| --- | --- |
| Player source | `f6f88f4a58a2effc72100aeb075bb261a30a5ff7` |
| Package | `Builds/DepartmentOfOrder-0.4.0-f6f88f4a58-win64.zip`, 40,460,516 bytes |
| ZIP SHA-256 | `4F35EA4D1661E8C1CD4C49C5E54900FDA8ECC48259E4199FB740115EB957EDC3` |
| VeyrSpeech.dll SHA-256 | `FBA94F486C07BBCD8821ADCC37209042FB4B9A47A36BAF66A50587BDC5AF3A7D` |

Later commits on the branch change documentation only. The copy of PLAY and ART-LICENSES inside the ZIP is the one from the player source commit.

## Checks run

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 Check` | 52,608 opening paths, 4,096 campaigns, all 175 options, 3,600 tube deliveries. A perfect hand always earned 2 and an idle hand always earned 0. A random hand earned 1 in 5 of 1,200. The bonus changed no ending on the four seeds compared. |
| `./tools/Veyr.ps1 EditMode` | 21 passed on the final player source. |
| `./tools/Veyr.ps1 PlayMode` | 3 passed. 5 walkers, 2,402 planted-foot samples over 57.7 m, worst drift 0.002 mm. |
| `./tools/Veyr.ps1 Generate` | Six layouts, all with the same hashes as the previous generation. Run on the character branch, the only one that changes the generator. |
| `./tools/Veyr.ps1 Build` | 0 errors, Unity 6000.7.1f1, Windows x64 Mono |
| `./tools/Veyr.ps1 Review -Height 1080` and `-Height 720` | Each: three first-day paths, four ten-day campaigns with four endings, 43 tube runs, 84 of 84 voice lines, backup recovery at decision 12, 0.3 save import, 105 screenshots. |
| `./tools/Veyr.ps1 Package`, then `ExtractReview -Height 720` | 213 files matched by SHA-256. The extracted copy repeated the whole 720p run. |
| Sockets owned by the game during both reviews | 0 in 197 samples, 1.5 s apart |
| Normal windowed launch, 1280 × 720 | Open and responding after 25 s, no sockets, closed cleanly. The title screen was the only thing exercised. |

The first 1080p review failed at backup recovery. The review script had filmed the opening in slot 1 and so replaced the campaign it then checked. It now uses slot 2. The game's recovery code did not change.

Review runs are hidden, muted and driven by a script. They use virtual keys for a few checks and call the menus directly for most others.

## Measured rendering

Ryzen 7 5800H, RTX 3070 Laptop GPU. Offscreen, uncapped, short stationary samples. These are not display frame rates.

| Scene | 1080 medium mean / p95 ms | 720 low mean / p95 ms |
| --- | ---: | ---: |
| Archive street | 2.29 / 3.07 | 2.62 / 3.29 |
| Records | 2.08 / 2.54 | 2.13 / 2.90 |
| Tube rush | 1.78 / 2.55 | 1.83 / 2.68 |
| Jubilee square | 3.12 / 3.88 | 2.29 / 3.03 |
| Lantern | 1.94 / 2.62 | 2.28 / 2.95 |
| Iron | 1.76 / 2.70 | 1.69 / 2.45 |

Memory did not grow in this version. The 480 MiB recorded for 0.3.0 was an unusually low reading. Repeating the 1080p review on the same PC gave:

| Version | Runs | Peak working set, MiB | Peak private memory, MiB |
| --- | ---: | ---: | ---: |
| 0.3.0 | 2 | 617, 618 | 1,066, 1,077 |
| 0.3.1 | 1 | 619 | 1,062 |
| 0.4.0 | 2 | 593, 639 | 1,048, 1,092 |

Working set is only the part Windows keeps in RAM, and Windows can trim it when memory is short. That is the likely reason for the 480 reading, but private memory was not recorded then, so it cannot be confirmed. The review script now reports both. In the sampled 0.4.0 run, private memory levelled off at about 1,035 MiB for the last three campaigns, and the working set stayed near 340 MiB while voice lines rendered. The 720p working set peak was 386 MiB.

## Length

This is an estimate, not a playtest. One route shows about 4,600 words. Adding assumed thinking time per decision, walking, scenes and tube runs gives roughly 43 minutes for a brisk reader, 59 for a typical one and 79 for a slow one. The thinking and walking times are guesses.

## Needs a person

- Is it fun, and does it last about an hour for someone new?
- Do the voices sound distinct and pleasant? Only pitch, level and lip movement were measured.
- Is the tube rush too easy or too hard? A scripted hand that never hesitates clears it every time.
- Physical keyboard, mouse and controller, and motion comfort.
- A launch with the network disconnected. No sockets were seen, but the machine was online.
- A second computer, sustained frame rate in a normal window, and distribution rights.

## Known defects

- The large POWER CUT sign across the square in blackout evenings loses the edges of its first and last letters. It predates this version. Fixing it means regenerating the scenes.
- Passers-by can cross in front of a staged shot.
