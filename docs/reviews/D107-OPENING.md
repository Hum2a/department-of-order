# D107 — Quiet opening: no intro music, softer music after

Branch `opencode/D107-quiet-opening`, from `origin/main` at `676c509`. Ticket [PRJ-6246](https://projects.humza.website/issues/PRJ-6246). Draft only. No Unity compile, PlayMode run or listening test was possible here; all numbers below are from the pure-C# ScoreLab and the pure checks.

## What changed and why

| File | Change |
| --- | --- |
| `Assets/DepartmentOfOrder/Core/MusicPlan.cs` (+ `.meta`) | New pure C# state machine for every fade and timing decision: 1.2 s fade to real silence and release; 2.5 s rise for the first tune after start-up; 3 s quiet then 4 s rise for the first tune after the intro/silence; 0.25 s debounce between tunes; immediate silence; phrase-aligned resume helper; speech duck 0.35 (−9.1 dB) for main speech only; pause gain 0.16; master ramp 2/s. |
| `Assets/DepartmentOfOrder/Audio/Conductor.cs` | Thin adapter over `MusicPlan`: prepares the wanted stand, starts only when the plan allows, releases the current stand when the plan says so, sets stand level from the plan, saves the top of the phrase on release, and applies `MusicPlan.Mix` to the master level. Stings and layer mixing are unchanged. |
| `Assets/DepartmentOfOrder/Audio/Veyr.Audio.asmdef` | References `Veyr.Core` so `Conductor` can use `MusicPlan`. |
| `Assets/DepartmentOfOrder/Gameplay/Music.cs` | `intro` now asks for `""` (silence) instead of `title`. `Perform` receives `MusicPlan.MainSpeech(speech.Active, speech.Passing)`, so main speech lowers the music and street mutters do not. |
| `Assets/DepartmentOfOrder/Audio/Repertoire.cs` | Cue levels only: `title` −17.7 → −21.7 dB (gain 1.360 → 0.858, a 4.0 dB cut as asked); `tube`, `air`, `window`, `credits` −17.7 → −19.5 dB (gains 0.998, 0.973, 0.920, 0.926; each 1.8 dB lower). Endings and stings keep their levels on purpose. |
| `tools/ScoreLab/Program.cs` (+ `.csproj`) | Measures and prints loudness and peak at the default player setting 0.45 (keeps the existing cue-level checks). Adds `--opening <folder>` to write the before/after 20 s clips. |
| `Validation/MusicChecks.cs` + one call line in `Validation/Program.cs` | 63 checks over silence, silence then tune, tune then silence twice quickly, skipping the intro early, intro then title again, music volume 0, mutters, speech margin, and the cue levels. |

Why these level targets: the office tune is the anchor at −21.5 dB (before and after). Before, `title`, `tube`, `air`, `window` and `credits` were at −17.7 dB, about 3.9 dB louder than office at the default setting — outside the 3 dB band. `title` was also the cue Humza heard as too loud, so it got the requested 4 dB cut; the other four were brought to −19.5 dB (2.1 dB above office, inside the band with margin). `archive`, `lantern`, `sable` (−19.5) and `iron` (−19.0) were already inside 3 dB and are untouched. The four endings and six stings are allowed to be loud on purpose and are untouched.

Palette/audibility note: these are whole-cue RMS measures; a cue has rests and texture, so momentary peaks vary. At 0.45 every measured peak is 0.41 or lower.

## Loudness and peak at the default setting (0.45)

Measured with `dotnet run -c Release --project tools/ScoreLab`. "Before" is `origin/main` at `676c509`; "after" is this branch. Level is the whole-cue stereo RMS in dBFS at Score 0.45; peak is the linear sample peak at Score 0.45.

| Cue | Kind | Before cue dB | Before level @0.45 / peak | After cue dB | After level @0.45 / peak | Change |
| --- | --- | ---: | --- | ---: | --- | ---: |
| title | normal | −17.7 | −24.6 / 0.40 | −21.7 | −28.6 / 0.31 | −4.0 |
| archive | normal | −19.5 | −26.4 / 0.39 | −19.5 | −26.4 / 0.39 | 0 |
| lantern | normal | −19.5 | −26.4 / 0.35 | −19.5 | −26.4 / 0.35 | 0 |
| iron | normal | −19.0 | −25.9 / 0.38 | −19.0 | −25.9 / 0.38 | 0 |
| office | anchor | −21.5 | −28.5 / 0.35 | −21.5 | −28.5 / 0.35 | 0 |
| lift | normal | −21.5 | −28.4 / 0.25 | −21.5 | −28.4 / 0.25 | 0 |
| tube | normal | −17.7 | −24.6 / 0.38 | −19.5 | −26.4 / 0.34 | −1.8 |
| air | normal | −17.7 | −24.6 / 0.38 | −19.5 | −26.4 / 0.31 | −1.8 |
| window | normal | −17.7 | −24.6 / 0.41 | −19.5 | −26.4 / 0.33 | −1.8 |
| sable | normal | −19.5 | −26.4 / 0.41 | −19.5 | −26.4 / 0.41 | 0 |
| Ascension | ending | −17.0 | −23.9 / 0.39 | −17.0 | −23.9 / 0.39 | 0 |
| Consolidation | ending | −19.0 | −25.9 / 0.35 | −19.0 | −25.9 / 0.35 | 0 |
| Betrayal | ending | −20.5 | −27.4 / 0.35 | −20.5 | −27.4 / 0.35 | 0 |
| Collapse | ending | −20.5 | −27.4 / 0.34 | −20.5 | −27.4 / 0.34 | 0 |
| credits | normal | −17.7 | −24.6 / 0.37 | −19.5 | −26.4 / 0.33 | −1.8 |
| promotion | sting | −17.0 | −23.9 / 0.40 | −17.0 | −23.9 / 0.40 | 0 |
| demotion | sting | −18.0 | −24.9 / 0.34 | −18.0 | −24.9 / 0.34 | 0 |
| morning | sting | −20.0 | −26.9 / 0.28 | −20.0 | −26.9 / 0.28 | 0 |
| evening | sting | −20.0 | −26.9 / 0.26 | −20.0 | −26.9 / 0.26 | 0 |
| perfect | sting | −17.0 | −23.9 / 0.40 | −17.0 | −23.9 / 0.40 | 0 |
| disaster | sting | −17.0 | −23.9 / 0.37 | −17.0 | −23.9 / 0.37 | 0 |

Result: every non-ending, non-sting cue is now within 3 dB of office (the widest is `iron`, 2.6 dB above office at the dBFS reading; the rounded cue levels are 2.5 dB apart). Before, five cues were outside. ScoreLab's own gates report `21 cues, 0 faults` after the change (`FAULT` on the five level changes before their gains were updated; all 21 `ok` after).

### Speech margin

Voice output is normalised to `Voice.Target = 0.115` and the default dialogue setting is 0.8, so main speech is `20·log10(0.115 × 0.8) = −20.7 dBFS`. At the default Score 0.45 and the new `SpeechDuck = 0.35` (−9.1 dB), even the loudest normal cue allowed by the 3 dB rule (−18.5 cue dB) sits at `−18.5 − 6.9 − 9.1 = −34.5 dBFS`, i.e. main speech is at least 13.8 dB above it (comfortably over the 10 dB asked). With the measured loudest normal cue after this change (`iron`, cue −19.0) the gap is 14.3 dB; against office it is 16.8 dB. `MusicPlan.Mix(score,…)` returns exactly 0 for a player Score of 0, and the saved player setting is not touched. Street mutters (`speech.Passing`) do not pass the main-speech flag, so they leave the music at its normal level.

## First 60 seconds: what is heard and how loud

Times are approximate and assume the title tune has loaded when the title page appears and the player starts a new campaign at 5.0 s with a 0.4 s scene load. The 29.4 s intro length is the sum from the ticket/log (four beats written for 22.5 s extend to about 29.4 s with the spoken lines). Levels are the ScoreLab values at Score 0.45; during a linear fade the level is a linear-amplitude ramp, not a straight dB line.

| Time (s) | What happens | Music heard | Music level @0.45 |
| --- | --- | --- | --- |
| 0.0–2.5 | Title page appears; `title` is the first tune after start-up. | `title` rises from silence over 2.5 s (0.0 → 1.0 linear). | 0 → −28.6 dBFS |
| 2.5–5.0 | Still on the title page. | `title` at full. | −28.6 dBFS |
| 5.0–5.4 | Player chooses New Campaign; travel/load (`busy`) lets the title tune carry on. | `title` at full. | −28.6 dBFS |
| 5.4–6.6 | `intro` begins (`scene.intro.1`, first line). Title is asked to go; `Wanted = ""` immediately. | `title` fades linearly to zero over 1.2 s under the first line, then is released. | −28.6 → silence |
| 6.6–34.8 | Rest of the four-beat intro (voices, rain/room noise, footsteps only). | No music. Main speech is about −20.7 dBFS; room/rain/footsteps follow the player's Effects and Room settings. | silence (no music) |
| 34.8–37.8 | Intro ends; street starts in Archive Quarter; `archive` is the first street tune. | Quiet wait of 3.0 s; no music. | silence |
| 37.8–41.8 | `archive` enters. | `archive` rises linearly from 0 to full over 4.0 s. | 0 → −26.4 dBFS |
| 41.8–60.0 | Walking the Archive street. | `archive` at full (−26.4 dBFS). Under main speech (Vale, Malk, a scene line) it ducks ×0.35 to about −35.5 dBFS and recovers; street mutters (`Passing`) do not duck it. If the player opens a menu, pause gain 0.16 lowers it by about 15.9 dB. | −26.4 dBFS (ducked −35.5) |

Before this branch, for comparison: `title` began at its old −17.7 dB cue level and played through the whole intro at about −24.6 dBFS (ducked ×0.57 to about −29.5 dBFS during speech), and after the intro `archive` started at once at about −24.6 dBFS with no 3 s wait and no 4 s rise. So the intro was about 3–11 dB louder in music and never silent; afterwards the street started about 1.8 dB hotter and immediately.

## WAV clips of the first 20 s after the intro (local, not committed)

`tools/ScoreLab` now has an opening mode that writes both 20 s stereo 32 kHz WAVs at the default Score 0.45, so they can be played side by side:

```
dotnet run -c Release --project tools/ScoreLab -- --opening C:\Users\Humza\AppData\Local\Temp\opencode\d107-opening
```

- `opening-before.wav` — `archive` from the top at full level for 20 s (the old behaviour; same as the first 20 s of the full `02 archive.wav`).
- `opening-after.wav` — 3 s silence, then `archive` rising linearly over 4 s, then full to 20 s (`MusicPlan.AfterIntroWait` / `MusicPlan.AfterIntroRise`).

Both were generated locally in the temp folder above (2.56 MB each) and are deliberately not in the repository. Full cue WAVs are still written with `dotnet run -c Release --project tools/ScoreLab -- <folder outside the repository>`.

## Handoff: exact change Claude should make in `Session.cs`

`Music.cs` now passes the main-speech flag to `Conductor`, and `MusicPlan` applies the 0.35 duck there for main speech only. The old `Session.cs` `.57f` speech factors would double-duck and, on the `playing` line, do not exclude `speech.Passing` mutters. Please make these two single-line changes in `Assets/DepartmentOfOrder/Gameplay/Session.cs`:

- Line 379, from
  `if(playing)audioBus.music=prefs.score*hush*(speech.Active?.57f:1);`
  to
  `if(playing)audioBus.music=prefs.score*hush;`
- Line 381, from
  `audioBus.music=prefs.score*hush*(speech.Active&&!speech.Passing?.57f:1);`
  to
  `audioBus.music=prefs.score*hush;`

Nothing else in `Session.cs`, `Flow.cs`, `Phrases.json` or `Phrasebook.cs` is needed. Also keep `Veyr.Audio.asmdef`'s new `Veyr.Core` reference when joining. Before this change the music still ducks for speech (just twice as far, and mutters during a scene could lower it); after it, mutters never lower the music. `Music.cs` itself is changed in this branch (intro asks `""`, and `Perform` gets the fourth argument).

## Checks run here

```
dotnet run -c Release --project tools/ScoreLab
# 21 cues, 0 faults (10 s)
dotnet run -c Release --project tools/ScoreLab -- --opening C:\Users\Humza\AppData\Local\Temp\opencode\d107-opening
# Wrote opening-before.wav and opening-after.wav (20 s, 32000 Hz stereo, at Score 0.45)
dotnet run --project Validation/Verify.csproj
# PASS D107: 63 music checks; full Verify exited 0 (run log recorded in the PR)
```

Still needed in Unity by Claude: compile, PlayMode smoke of the intro/start/title path, and a human listen (no agent can hear the result).
