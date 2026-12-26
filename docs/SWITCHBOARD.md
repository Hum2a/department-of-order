# Switchboard 0.3.0 · Windows internal review

**Draft #4 review record.** Local package only. This candidate preserves the earlier `Builds/Campaign` 0.2.0 executable and puts player files in a separate Switchboard directory. [Play guide](PLAY.md) · [per-ticket evidence](ACCEPTANCE.md) · [review kit](REVIEW-KIT.md) · [provenance](ART-LICENSES.md).

## Run the candidate

From the repository, use `Builds/Switchboard/DepartmentOfOrder.exe`. The private archive is `Builds/DepartmentOfOrder-0.3.0-2faf04386c-win64.zip` (41,458,075 bytes). Extract the entire archive. The same-named staging folder is the verification reference. Player source is `2faf04386ccf9e1976f13b8ba8b83d035c229483`, with unchanged tracked player inputs after the presentation merge at `5d7067b`. Packaging and expanded diagnostics use `f88e0d7`.

| Local artifact | SHA-256 |
| --- | --- |
| ZIP | `8E325F79223873B51B7A475DA0C4CA8B694813DDDC4FEEF9F7CC924A6AD889F4` |
| DepartmentOfOrder.exe | `01575A907FE777A17AB07BB4403CD90720405B7CB839AD0B1FBD5854E83D88B5` |
| VeyrSpeech.dll | `F800F87789A34CCE05A0C4C05A8B912B5F95337A806347F76DA720D7DB0D4252` |

The EXE is the Unity launcher. Use the ZIP digest to identify the entire game. Preserve all adjacent libraries and directories. The local save root is `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\Switchboard`. Automated runs instead use a new GUID below `Verification\Switchboard` at the product root. They create synthetic ledgers and never read an active player slot.

## Reproduction

Use PowerShell from the checkout root. The existing Hub entitlement resolved during import. The Editor generated the six locations, compiled and built a non-development Windows x64 Mono player using URP, with zero build errors. Versions and output locations are checked by the launcher. No credential, activation data or raw diagnostic file belongs in a public report.

```powershell
./tools/Veyr.ps1 Check
./tools/Veyr.ps1 Generate
./tools/Veyr.ps1 EditMode
./tools/Veyr.ps1 PlayMode
./tools/Veyr.ps1 Build
./tools/Veyr.ps1 Review -Height 1080
./tools/Veyr.ps1 Review -Height 720
./tools/Veyr.ps1 Package
./tools/Veyr.ps1 ExtractReview -Height 720
```

Use Generate only when checking or changing generated content. Unity reassigns some file IDs. Checkpoint any reviewed generated files before building. The package action refuses to overwrite a previous archive. The initial generate attempt after the bulletin change found a PlayMode call still using the old argument list. Updating that call restored compilation. A deliberately mismatched Editor product version was rejected before launch.

| Private record | Observed result |
| --- | --- |
| Logs/Switchboard-Generate.log.summary | Archive 1,144 pieces, lobby 275, lift 47, Records 1,134, Lantern 2,680, Iron 959 |
| Logs/Switchboard-EditMode.xml and -PlayMode.xml | 15 and 1 passed respectively |
| Logs/Switchboard-Build.log | Unity 6000.7.1f1, 937 English keys, 106,727,527 bytes reported by BuildPipeline |
| Logs/Switchboard-Review-player-1080.log and -720.log | Each contains three Day One paths, Continue, recovery at decision 12, ten two-way visits, forty complete shift records, four endings and DOO FINISH |
| Builds/Switchboard/Evidence-1080 and Evidence-720 | 48 real PNGs and four replay ledgers at each height. These files are excluded from the package. |
| Logs/Switchboard-ExtractReview-player-720.log | 213 files matched SHA-256 in Builds/Verify-2faf04386c-83444156. All four full campaigns, backup recovery, 50 speech jobs and DOO FINISH. Observed peak working set 351 MiB. |

Each height starts four campaigns at shift one. One uses the regular walk both ways on every shift. The others use the optional staff shortcuts after day one. Regular runs end in Ascension at 1080 and Collapse at 720. Both sizes also cover Betrayal and Consolidation. The verification harness drives virtual keyboard and gamepad checks, then routes the CharacterController to targets, uses menu commands and checks state against deterministic decision tapes. Extra movement steps accelerate campaign traversal. Optional visitor shots temporarily position the review camera. This cannot measure natural duration or prove a physical device session.

## Decision checks

The pure .NET run exhausted 52,608 legal opening paths and sampled 4,096 campaigns, with seed 391 used for the four saved ending fixtures. It reached all 175 authored options across 44 cases and 32 other decisions. Recorded endings were 579 Ascension, 1,630 Consolidation, 362 Betrayal and 1,525 Collapse. There were 1,208 demotions, 213 returns to a higher grade, 15,359 accepted offers, 21,505 refusals, 15,374 zero-credit states and 40,623 affordability locks. Every sampled turn retained a legal choice. In 866 runs the final signature could change the ending.

Single-minded strategies have a real risk. Always selecting the first or last legal row or pursuing cash, loyalty, services, trust or rebates alone collapsed on all four menu seeds. Protecting civic limits alone yielded one Consolidation and three Betrayals. A score weighing all five political and civic margins plus standing and cash ascended on all four seeds. Review how clearly the game warns about these margins and whether that combined strategy is too reliable. This diagnostic samples specific habits and cannot establish player balance.

## Measured player rendering

Ryzen 7 5800H, 14,188 MB system memory reported, RTX 3070 Laptop GPU with 8,018 MB VRAM. D3D11 batch player with audio output disabled, one explicit camera render into a RenderTexture per frame and UI composited on that camera. VSync off and test frame rate uncapped. Short stationary samples exclude loading and PNG encoding. These figures exclude display presentation and physical input. They do not establish sustained normal-window FPS.

| Scene | Frames per size | 1080 medium mean / p95 ms | 720 low mean / p95 ms |
| --- | ---: | ---: | ---: |
| Archive street | 180 | 3.35 / 4.63 | 2.69 / 3.76 |
| Lobby | 120 | 2.22 / 3.03 | 1.37 / 1.89 |
| Records | 120 | 2.90 / 3.99 | 1.69 / 2.54 |
| Desk | 90 | 2.67 / 3.64 | 1.35 / 1.79 |
| Blackout | 90 | 2.27 / 2.85 | 2.19 / 2.85 |
| Jubilee | 90 | 5.32 / 7.54 | 2.79 / 3.54 |
| Night line | 90 | 2.66 / 3.30 | 5.53 / 7.66 |
| Lantern | 150 | 3.30 / 4.30 | 2.62 / 3.91 |
| Iron | 150 | 1.75 / 2.17 | 2.90 / 4.42 |

Peak working set observed at 300 ms intervals was 480.3 MiB at 1080 and 350.4 MiB at 720. Unity samples reported 294–299 and 290–295 MiB allocated. Low uses 78% internal scale, shorter shadows and no camera postprocessing. The sample order and load vary. A single height comparison is insufficient to attribute a cause to outliers.

## Review observations

The first invisible player captures were blank. Explicit rendering corrected the evidence pipeline. Inspection then exposed an oversized morning Jubilee pennant blocking both later district entrances, a rival label covering the case count and a journal quote repeated twice. The new morning view, reserved header area and corrected testimony resolve those defects. Inspect 00-title, 01-street, 02-lobby, 04-office, 06-crt, 07-terminal, 07-stamped, 09-square variants, 10-Lantern Ward, 10-Iron Ring, 13-offer and 14-square variants.

### Developer visual estimates

The same five-point craft-game-floors rubric used for Counterfoil applies to these stills. These are visual judgments. A still does not establish gait, audio timing or physical feel.

| Axis | Score / 5 | Evidence and concern |
| --- | --- | --- |
| Palette discipline | 4 | Slate rain and brass signs frame the warm Lantern approach. The foundry clock changes the silhouette. |
| Style uniformity | 4 | The paper press, screens, trusses and coats share a consistent angular treatment. |
| Lighting depth | 3 | Window and lamp pools separate Records from the street. Night faces in 10-contact-5 and 10-contact-10 need fill. |
| Silhouette | 3 | The foundry helmet, apron and Sable's sash distinguish visitors. Distant coats remain similar. |
| Character detail | 3 | Headgear and lapels help. Mouth and eye shapes are still simple. |
| UI intentionality | 4 | Routed case cards, separated caption strip and visible keyboard focus at both sizes. |
| Feedback visibility | 4 | Stamped receipts, emptying folder stack, declined envelopes and the new headline acknowledge individual decisions. |

Both local runs produced non-silent PCM for 50 of 50 lines across three installed profiles, with subtitle text, skip and mute checks. Nine characters share those synthetic profiles. Recording, cloning and network speech services are absent. Audible expression, loudness and device playback remain unverified.

**D44 is open.** Further checks include first-time play, roughly one-hour pacing, controller and keyboard ergonomics, night visibility of visitors, foot planting and overlap, normal display performance, listening, disconnected startup and independent distribution rights review. No network changes, publication, physical desktop automation or release approval formed part of this run.
