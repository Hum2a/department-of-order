# D18 and D44 verification record

## Source and evidence

Internal version 0.1.0, Windows x64 Mono. Tested game commit `7a6ab8da590b902b5617e9ce820eee778a9b01f8` on `dot/D01-first-shift`. The subsequent notes update does not change the game. Review lives in [draft PR 1](https://github.com/Hum2a/department-of-order/pull/1). Native Projects was inaccessible from the implementation session. No ticket status is asserted. Use [the existing map](../planning/projects-ticket-map.json) under PRJ-2562.

- `Builds/DepartmentOfOrder-0.1.0-7a6ab8da59-win64/DepartmentOfOrder.exe` SHA-256 `01575A907FE777A17AB07BB4403CD90720405B7CB839AD0B1FBD5854E83D88B5`.
- `Builds/DepartmentOfOrder-0.1.0-7a6ab8da59-win64.zip` 41,218,786 bytes, SHA-256 `EC66DD745EE7E9FECE907395F5E1B5C3D07799616E2571919CCFAFCD0E23952F`.
- Raw Editor, player and diagnostic logs are private, under `Logs`. See `import.log`, `blank.log`, `blank-player.log`, `Generate.log.summary`, `Build.log`, `Review-player-1080.log`, `clean720.log`, adjacent .mem samples, `desktop.log`, `EditMode.xml` and `PlayMode.xml`.
- Actual player PNGs are under `Builds/Windows/Evidence-1080` and `Builds/Clean-7a6ab8/Evidence-720`. Each contains 15 views covering the opening, settings, four locations, close-ups, desk, terminal, reviews and changed squares. These are local captures only.

## Checks performed

| Check | Outcome |
| --- | --- |
| D01 / PRJ-2563 | Installed 6000.7.1f1, existing Personal entitlement. URP blank build succeeded with zero errors. Export launched with PC_RPAsset and reached frame 60. No activation changes. |
| D02, D03, D05, D43 | Fresh local clone under Builds/Proof-7a6ab8 ran Check, Generate, EditMode and PlayMode. Geometry hashes matched the main checkout. Internal object IDs and serialized YAML can change. Generation is scoped to owned outputs. |
| D04, D09, D10, D36 | `dotnet run --project Validation/Verify.csproj` passed all 52,608 legal paths. Every branch could reach a report. The reducer rejected invalid and unaffordable commands. |
| D34, D51 | Public read-only hosted job passed. History and staged-file pattern scans found no matching credential material. Two old planning revisions had a workstation path in README. Current tracked source omits it. No history rewrite. The asset register is in ART-LICENSES.md. A full independent legal and security audit is outstanding. |
| EditMode / PlayMode | Five EditMode tests passed, including the three district results, malformed input and invalid-version backup. One PlayMode integration test loaded Boot and the street and switched its presentation. |
| D06–D18 and D35–D42 integration | The release player ran three complete routes at each resolution. The test injected local Input System events for keyboard navigation, gamepad focus, starting and walking. Scripted steering then used the same controller, focus detection and choice handlers as normal play. The test returned to the menu, read the saved ledger, continued after five decisions and recovered the preceding 12-decision backup after corruption. |
| Package | `./tools/Veyr.ps1 Package` followed by .NET ZipFile.ExtractToDirectory into a new folder. All 207 extracted files matched their staged SHA-256. The extracted player ran with `-veyReview -screen-width 1280 -screen-height 720 -screen-fullscreen 0` and also launched normally. No network disconnection or firewall changes were made. |

The initial hidden Direct3D 12 player failed to capture a frame. A hidden Direct3D 11 run produced black frames. Both were excluded. Visible Direct3D 12 captures exposed an orphaned tram label and obscured signage. The corrected build ties the label to the night carriage, adds a supported jubilee header, moves walkers clear of the board and varies the skyline. The opening, office, lobby, lift, settings, terminal and aftermath were inspected. Current visual assessment on a five-point scale is 4 for palette, 4 for legibility, 4 for spatial composition, 3 for lighting, 3 for motion and 2 for character detail. Walkers are visibly stylized, the plaza is compact and lighting is real time.

## Repeatable routes and geometry

Choice indices start at zero and include conversations. Replay with the fixed seed 391. `0000000000000` ends in Blackout, `0000000000020` ends in Jubilee and `0000000110221` ends in NightLine. Each signs at 16:10 with eight cases filed. Gameplay also supports mixed selections.

| Space | Static pieces | Layout hash |
| --- | ---: | --- |
| District_Archive | 1121 | 8feb45fd4f29618e1b49fccfa45151e4 |
| Ministry_Lobby | 240 | 2ac5086e2f1925cbe5b723035447b765 |
| Lift | 27 | 9ba56328db088ee6a6dbd61a84bf924f |
| RecordsOffice | 1013 | db547bf7d1a7a9dbf527253869e644dd |

## Short performance samples

Ryzen 7 5800H, RTX 3070 Laptop, 8018 MB VRAM, Unity reported 14188 MB RAM. Visible Windows standalone, D3D12. The review mode removes the normal 120 FPS cap. Each sample begins after 16 warm-up frames and excludes image encoding. These are short static-view measurements, not full-session 1% lows. The clean-clone import overlapped part of the 720p run. Peak working sets sampled at 320 ms intervals were 684.1 MiB at 1080p and 683.5 MiB at 720p.

| View | Frames | Medium 1080p mean / p95 ms | FPS | Low 720p mean / p95 ms | FPS |
| --- | ---: | ---: | ---: | ---: | ---: |
| Plaza | 180 | 3.32 / 6.28 | 301.6 | 3.66 / 5.65 | 272.9 |
| Lobby | 120 | 3.80 / 6.99 | 263.4 | 5.44 / 11.42 | 183.7 |
| Records | 120 | 3.12 / 6.44 | 320.4 | 3.19 / 6.13 | 313.3 |
| Terminal | 90 | 2.98 / 6.46 | 335.3 | 2.44 / 4.84 | 410.2 |
| Blackout | 90 | 3.16 / 6.60 | 316.2 | 5.27 / 7.82 | 189.9 |
| Jubilee | 90 | 3.23 / 6.28 | 309.4 | 6.15 / 12.25 | 162.6 |
| NightLine | 90 | 3.70 / 6.73 | 270.5 | 5.02 / 7.02 | 199.0 |

## Gate and handoff

D44 / PRJ-2607 remains open. The normal game window was confirmed, but permission to control that window timed out. The accelerated runs cannot establish a first-time 10–15 minute pace, uninterrupted physical mouse and controller comfort or subjective audio balance. Test the normal extracted copy without -veyReview. Walk the optional detours, leave the desk, read the journal, return through the lift, inspect the bulletin and time the fresh shift. Repeat with networking unavailable in a suitable test environment. No disconnection, global security setting or firewall change is part of the launcher.

D17 still needs a separate score and fuller audio mix. NPC pathing, environmental detail, story depth and input remapping are partial. No ticket is automatically complete on the strength of an automated run. D19–D33 and D45–D50, D52 and D53 have not been accepted or expanded into a campaign. The local ZIP tests are Day One evidence only. Continue under the existing tickets after the quality gate. No public release, merge or tag.
