# D50 · Core guards

Branch `opencode/D50-core-guards` (based on `claude/D53-cut-signs`). Only owned files changed: `Core/Rush.cs`, `Core/Wire.cs`, `Core/Carbon.cs`, `Core/Phrasebook.cs`, `Validation/GuardChecks.cs` (new) and `Validation/Program.cs` (one call), plus `tools/GuardLab/` and `tools/CoreFuzz/`. All public names and signatures in Core are unchanged; no content, Gameplay, UI or Records.cs was edited.

Commands (PowerShell, from the worktree):

| Command | Result |
|---|---|
| `dotnet run --project Validation/Verify.csproj` | **exit 0**; ends `PASS core guards: 11494 checks (invalid dt inert, Rush frame-invariant + 60 fps reference, FormatException content audits, phrase ids)` |
| `dotnet run --project tools/GuardLab/GuardLab.csproj -c Release` | ~7 s; output in `tools/GuardLab/Result.txt` (frame invariance, 60 fps old/new, guards) |
| `dotnet run --project tools/CoreFuzz/CoreFuzz.csproj -c Release` | ~6 s; output in `tools/CoreFuzz/RESULTS.txt`; only the two findings outside owned files remain (Records.cs day-1 legacy, wrong-seed checksum) |

## Before and after, each fault

The “before” column is the old Core from `claude/D53-cut-signs` (probe run separately against the unmodified branch); the “after” is this branch.

| Fault | Smallest example | Before | After | Check in Validation/ |
|---|---|---|---|---|
| Invalid time in `Rush.Tick` / `Wire.Tick` | `new Rush(tube[0],0).Tick(float.NaN)`; `Tick(-0.5f)`; `Tick(0f)`; `Tick(±Infinity)` | Rush `Elapsed=NaN, Over=false, Left=NaN`; Wire same; `-0.5` rewound to `Elapsed=-0.5, Left=40.5` / `39.76` | All six values return `false` and leave the signature unchanged; a following normal tick still advances. Matches `Grievance.Tick`. | `GuardChecks` loops every day/speed × Rush/Wire and every day Grievance × 6 invalid values |
| Rush frame-rate independence | Idle day 1 seed 0 standard 40 s: `dt=0.02` vs `0.25` vs `1` vs one 40 s step | `queue 2, jams 4` / `queue 1, jams 4` / `jams 3` / `orders 0, jams 0` | Every schedule gives `elapsed=40 over=True orders=3 queue=3 jams=4` with the same queue forms; 0/100 differences between 0.02 and `0.001, 1/60, 0.05, 0.25, 1, 10, irregular, one step` over 10 days × 5 seeds × both speeds | Idle signature equality for all 10 days × seeds 0..4 × both speeds × 9 schedules; one-step state check |
| Null/empty/doubled/empty-choice content | `days[0]=null`, `orders[0]=null`; `speeches[0]=null`, `rules[0]=null`; part `"… "` / `"…  …"` / `"{nine|ten|}"`; `new Wire(part with trailing space, 0)` | `NullReferenceException` (Tube day/order, Air speech/rule, Carbon sheet, Phrasebook phrase) or `IndexOutOfRangeException` (`Wire` empty token) | `FormatException` from `Validate` and from the `Wire` constructor; no NRE/IOOBE | `GuardChecks` covers Book/Tube/Grievance/Carbon/Phrasebook nulls; Air null speech/rule, 4 spacing/brace shapes, punctuation-only word, direct `new Wire(null/space/empty-choice/null-rule)` |
| Tube order lies | Day 1 `LOAF to Ceremony` while tray=2; `DAMP to Ledger` while tray=1; fee `over=49` with text “Over 50”; `over=89`; `SQUARE seal` with `over=1`; tray field changed; topic value changed | Accepted (Validate passed) | All rejected with `FormatException`. `Validate` tokenises the sentence and checks subject (`topic`/DAMP/URGENT/`Over N`/seal name) and tray office `Ceremony/Works/Ledger`; fee `over` bounded 0..88 | `GuardChecks` has 8 Tube text/tray/fee/seal/topic mutants |
| Air rule text lies | Day 2 rule 0 text `Cut NOTHING…` vs `word:RENT`; `Cut REN…`; `starting with Z` vs `S`; `Over 9` vs `over:8`; `beginning with T` vs `S` | Accepted | All rejected with `FormatException`. `CheckStructure` validates token/spacing/brace shape; `Validate` additionally checks rule text against predicate (whole word, `starting/beginning with <letter>`, `over <n>`) | `GuardChecks` has 5 Air rule text mutants; all 27 current rules still pass |
| Carbon sheet pose | `x=NaN`, `y=Infinity`, `tilt=NaN`, `turn=-Infinity`, `x/z=±1e6`, `x=26` | Accepted | Rejected with `FormatException`; all coords/orientations finite and `|x|,|y|,|z| ≤ 25` | `GuardChecks` 7 Carbon mutants; current Carbons passes |
| Phrasebook blank / missing required / arity | `text="   "`; delete `air.cut`, `tube.left`, `effect.credits`, `office.no-delivery`, `record.recovered`, `patron.works`; change `flow.no-improvement-has` from no gaps to `"Broken {0}"` | Accepted; `Get(id)` later throws `KeyNotFoundException` or `FormatException` | Rejected with `FormatException`. `Validate` rejects null/blank phrases and checks 459 required ids (440 static `T("…")`/`Get("…")` references in Assets plus Core receipt/forecast ids) and their expected gap counts | `GuardChecks` covers 6 deletions, blank text/id and 2 arity changes; all 571 current phrases pass |

## Rush: frame invariance and 60 fps difficulty comparison

GuardLab compares the new `Rush.Tick` against an exact copy of the old clock at 60 fps (`tools/GuardLab/Result.txt`).

- **Frame invariance (new):** `0/100` idle rounds differ from `dt=0.02` for each of `dt=0.001, 1/60, 0.05, 0.25, 1, 10, irregular, one step` (all 10 days × seeds 0..4 × standard/relaxed; signature includes elapsed, orders, queue forms, jams, streak, right, wrong, grade). `Validation/GuardChecks` repeats this for every schedule.
- **60 fps idle, old vs new (10 days × 500 seeds × 2 speeds = 10,000 rounds):** total jams **35,000 vs 35,000** (3.5000/round), same jams in **10,000/10,000** rounds, same orders in **10,000/10,000**, same spawned forms in 5,000/10,000 (standard: 23.0 vs 23.0 forms, 4.0 vs 4.0 jams; relaxed: 17.0 vs 18.0 forms, 3.0 vs 3.0 jams — the exact schedule gains one extra relaxed form per 60 s). A final-queue form-for-form match is 3,785/10,000 because the old frame-quantised clock drifts slightly from the exact event times.
- **60 fps simulated-human profiles (DutyLab assumptions; old → new grade 0/1/2 %):**

| Profile | Old | New | Old/New avg jams |
|---|---|---|---|
| VerySlow | 3.1/54.1/42.8 | 2.9/54.4/42.8 | 1.04 / 1.04 |
| Slow | 0.0/54.4/45.6 | 0.0/54.3/45.7 | 0.50 / 0.50 |
| Average | 0.1/4.3/95.7 | 0.1/4.2/95.7 | 0.00 / 0.00 |
| Quick | 0.0/2.0/98.0 | 0.0/1.9/98.0 | 0.00 / 0.00 |
| Expert | 0.0/0.9/99.0 | 0.0/0.9/99.0 | 0.00 / 0.00 |

Every cell is 2,000 rounds (10 days × 100 seeds × both speeds). A fixed-cadence hand sorting every 1.7/2.2/2.8/3.4/4.2/5.5 s gives **identical** old/new grade splits and jams at 60 fps. The Validation check also asserts the old 60 fps idle reference total (35,000 jams over the 10,000-round grid).

## Fuzzer result and the two remaining findings (outside owned files)

`tools/CoreFuzz` (updated to expect inert invalid time, complete schedules and the new guards) now reports zero faults in the owned files: Book 62/68 rejected (6 harmless), Tube 31/31 rejected, Air 36/39 rejected (3 harmless), Grievance 21/25 rejected (4 harmless), Carbon 18/23 rejected (5 harmless), Phrasebook 21/22 rejected (1 harmless), 0 crashes, 0 frame-time mismatches for Rush, and 0 non-FormatException Replay results. Its summary now contains only:

1. **Records.cs (not executable here; mirror only) — Medium:** `Records.Read` uses `r.version<3 && r.day>1` for legacy; a version-2 save at day 1 reopens with `Legacy=false`, losing legacy terms after reload (196/26,555 mirror steps). Exact change for Claude, in `Assets/DepartmentOfOrder/Content/Records.cs`: `Office.Replay(b,r.seed,r.tape,r.version<3,...)` (drop `&& r.day>1`); add a day-1 version-2 fixture. Not edited here because `Content/` is outside this job's allowed files.
2. **Wrong seed accepted (no integrity check) — Low:** Core accepts 195/999 other seeds on the same 76-char tape as a different valid campaign; Records' rank/last guards do not catch those 195. Fix requires saving a checksum over seed/tape/commend/found/rank in `Records.cs` and a save-version bump; outside owned files and version numbers must not change here, so reported only.

## Limits

- No Unity editor/build/player was run (Claude owns the editor slot); `dotnet build`/`dotnet run` only. Unity compilation of the Core files is therefore not claimed.
- `Records.cs` uses UnityEngine.JsonUtility and was still not executed; only mirrored for the fuzzer.
- GuardLab's 60 fps human table uses the DutyLab assumptions, not measured people; it shows difficulty stability, not enjoyment.
- The phrasebook required-id/gap manifest is a snapshot of current callers (459 ids); adding a new `T("new.id")` later needs the id added to `Phrasebook.Required` or `Validate` will keep passing only after the phrase is present in content and the list is refreshed. Current content passes unedited.
