# Counterfoil • private Windows review 0.1.1

D44 / PRJ-2607 remains in progress. Based on the first shift in #1. The 0.1.0 package remains separate. This checkpoint adds articulated coats, faces and headgear, a walking cycle, conversation gestures, selectable movement and use keys, inverted look, walking hints, a separately mixed procedural score and additional foley.

## Repeatable evidence

Source 6bffb0d6f814aa36dbecb4c4e979d045d8d8bbfa. Licensed Unity 6000.7.1f1, x64 Mono, URP. From PowerShell run the README sequence. EditMode passed 5 tests and PlayMode passed 1. Build reported 0 errors. Review at 1080 and 720 checked 369 materials, synthetic keyboard/gamepad controls, Continue, three signed routes and backup recovery at decision 12. The player uses its own isolated review saves. Local evidence in Builds/Counterfoil/Evidence-1080 and Evidence-720, logs under Logs/Counterfoil-*. Hardware and measurement caveats as in VERIFICATION.md.

| Player scene | 1080 medium mean / p95 ms | 720 low mean / p95 ms |
|---|---|---|
| Street, 180 frames | 4.58 / 8.97 | 3.36 / 5.81 |
| Office, 120 | 3.51 / 7.28 | 2.69 / 5.77 |
| Terminal, 90 | 3.25 / 6.80 | 1.79 / 3.98 |

Local Builds/DepartmentOfOrder-0.1.1-6bffb0d6f8-win64.zip SHA-256
`6A9E607BC7E2E6FC7D028988BEBAAAFAC36F5AE9D12FE299F7A31BEF5348D6C3`
and DepartmentOfOrder.exe SHA-256
`01575A907FE777A17AB07BB4403CD90720405B7CB839AD0B1FBD5854E83D88B5`.

## Frame assessment

Applied the Unity craft-game-floors visual scorecard to actual player captures. These are developer estimates on a five-point scale.

| Axis | Score | Observation |
|---|---|---|
| Palette discipline | 4 | Warm windows and gold navigation stand out from slate on 01-street. |
| Style uniformity | 4 | Faceted lapels and faces now fit the hard-edged street art. |
| Lighting depth | 3 | The practical behind Vale picks out her outline. The face could use softer fill. |
| Silhouette | 3 | Vale's bun, collar and shoulders read in 05-portrait. Street coats still repeat at distance and side views need more review. |
| UI intentionality | 4 | 01-settings and 07-stamped use ruled paper, consistent type and explicit focus. |
| Feedback visibility | 4 | The FILED imprint, resource change line and next action remain visible together. |

The change lifts character detail from the initial 2 to an estimated 3. Physical input, human pacing, sustained motion, subjective listening, unplugged play and final art approval remain open. No public package or gate approval.

A fresh extraction to Builds/Clean-Counterfoil matched all 207 staged files and repeated the three routes and backup recovery at 720 with the same -veyReview argument. Peak working set reached 679 MiB. Local log in Logs/clean011.log. The machine stayed connected.
