# D94 — Old Ticket Evidence Audit (`D01`–`D63`, `PRJ-2563`–`PRJ-2626`)

**Report only** — no game code edited, no tickets closed, no statuses changed. Checked against `origin/claude/D85-join` (`375bcab`).
**Scope:** 63 tickets in `PRJ-2563`–`PRJ-2626`; **21 are already Done** and **42 are open** (`In Review` / `In Progress` / `Todo`), listed below.

## Top Ten Most Important Gaps
1. **D63 / `PRJ-2626` (Needs Humza):** Zero real first-time human playtests completed yet (play log & kit ready).
2. **D49 / `PRJ-2612` & D56 / `PRJ-2619` (Needs Humza / Needs a real run):** Adaptive audio, score themes, and D73 desk-game sound cues need final listening pass & Windows build capture.
3. **D57 / `PRJ-2620` (Needs a real run / Needs Humza):** Ending shot sheets pass `Verify` (`315 assertions`), but Consolidation / Betrayal / Collapse acting & framing still need Humza's approval + Unity capture (`D82`–`D84`).
4. **D29 / `PRJ-2591` (Needs a real run):** Final 1080p frame-time (`<=16.7 ms`) and memory budget profiling wait on `D86` after all new art/crowd joins.
5. **D32 / `PRJ-2594` & D52 / `PRJ-2615` (Needs a real run):** Offline standalone launch on a **second clean Windows PC** + SHA-256 check pending `D88`.
6. **D33 / `PRJ-2595` (Needs Humza):** Legal/licence review, verbatim third-party notice bundle (`D93`), price, store choice, support contact, and AI survey answer (`D89`).
7. **D62 / `PRJ-2625` (Needs Humza):** App icon, Unity splash/logo decision, and final public company/credit name pending owner approval.
8. **D30 / `PRJ-2592` (Needs a real run):** `D79` fixed `Honours.cs` & `Grille.cs` contrast failures; `Cream`/`Red` CVD options wait on `D95` + Humza's pick.
9. **D54 / `PRJ-2617` & D38 / `PRJ-2599` (Needs a real run):** Dot's redesigned cast, crowd (`D64`/`D66`), and `D90`/`D91` edits need full Unity rebuild & visual check in `D85`.
10. **D50 / `PRJ-2613` & D53 / `PRJ-2614` (Needs a real run):** Full joined `claude/D85-join` Windows EditMode + PlayMode + Build + Review/Hands (720p & 1080p) pass pending Claude's run.

## All 42 Open Tickets (`D01`–`D63`)

| Ticket | Status | Finish Line (short) | Evidence in Repo (`D85-join`) | Verdict |
|---|---|---|---|---|
| `PRJ-2567` (D05) | In Review | Agent-safe editing & validation | `AGENTS.md`, `docs/LAUNCH-PLAN.md`, `Validation/Verify.csproj` | **Met** |
| `PRJ-2568` (D06) | In Review | First-person player & interaction | `Assets/DepartmentOfOrder/Gameplay/Session.cs`, `Hands.cs` | **Needs a real run** (`Review`/`Hands` 720 & 1080) |
| `PRJ-2569` (D07) | In Review | Industrial capital modular kit | `Assets/DepartmentOfOrder/World/Quarter.cs`, `Stage.cs` | **Needs a real run** (`Review` 1080) |
| `PRJ-2572` (D10) | In Progress | Day loop, briefing & review | `Assets/DepartmentOfOrder/Gameplay/Flow.cs`, `Review.cs` | **Needs a real run** (full campaign PlayMode) |
| `PRJ-2574` (D12) | In Review | Ambient NPC walkers & encounters | `World/Citizen.cs`, `Consequences.cs`, `Validation/` D64/D65 checks | **Needs a real run** (Unity patrol perf) |
| `PRJ-2579` (D17) | In Progress | Original sound & ambience | `Assets/DepartmentOfOrder/Audio/Conductor.cs` | **Replaced** by D49 (`PRJ-2612`) |
| `PRJ-2580` (D18) | In Progress | Playable Day 1 & Windows demo | `Builds/CarbonCopy` exists (read-only); `D85-join` unbuilt | **Needs a real run** (`D85` full build) |
| `PRJ-2584` (D22) | In Progress | Resource budgeting & tradeoffs | `Core/Shift.cs`, `Validation/BalanceChecks.cs` (D47) | **Met** |
| `PRJ-2586` (D24) | In Review | Expanded NPC cast & schedules | `World/CastDesign.cs`, `CastAct.cs`, `Overheard.json` (D78) | **Needs a real run** (Unity city walk) |
| `PRJ-2588` (D26) | In Review | Content authoring & validators | `Validation/Program.cs`, `tools/PictureLab/check-*.js` | **Met** |
| `PRJ-2589` (D27) | In Review | Environmental motion & transitions | `UI/Letterpress.cs`, `World/` stage logic | **Needs a real run** (1080 frame capture) |
| `PRJ-2590` (D28) | In Progress | Controls, animation & readability | `docs/reviews/D53-FRESH-EYES.md`, `D79-ACCESS-AUDIT.md` | **Needs a real run** (Unity Review/Hands) |
| `PRJ-2591` (D29) | In Progress | Rendering & memory budgets | `docs/LAUNCH-PLAN.md` limits (`16.7 ms`); no D85 profile yet | **Needs a real run** (`D86` profiling) |
| `PRJ-2592` (D30) | In Review | Accessibility, l10n & input | `docs/reviews/D79-ACCESS-AUDIT.md`, `tools/PictureLab/check-access.js` | **Needs a real run** (plus D95 CVD choice) |
| `PRJ-2593` (D31) | In Review | Save integrity & recovery | `Assets/DepartmentOfOrder/Content/Records.cs`, `D92` fix `e38c736` | **Met** (pure C#); confirm recovery toast in Unity |
| `PRJ-2594` (D32) | In Progress | Standalone package & provenance | `Builds/CarbonCopy/source.txt`; clean second PC untested | **Needs a real run** (clean-PC launch in D88) |
| `PRJ-2595` (D33) | In Review | Launch handoff, store & release | `docs/launch/*.md`, `docs/NOTICES.md` (D93), `D75` art | **Needs Humza** (price, store, AI answer, legal) |
| `PRJ-2596` (D35) | In Progress | Diegetic onboarding & guidance | `docs/reviews/D53-FRESH-EYES.md`, `Flow.cs` memos | **Needs Humza** (first-time player test in D63) |
| `PRJ-2598` (D37) | In Review | Landmarks & environmental story | `World/Quarter.cs`, `tools/PictureLab/out/d74/prints.json` | **Needs a real run** (after D74 wall placement) |
| `PRJ-2599` (D38) | In Progress | Character silhouettes & reactions | `World/CastFace.cs`, `CastAct.cs`, `D54` prefabs | **Needs a real run** (Unity visual check) |
| `PRJ-2601` (D40) | In Review | Day 1 dialogue & continuity | `Content/Resources/Docket.json`, `D80-SCRIPT-PASS.md` | **Needs Humza** (final script taste check) |
| `PRJ-2603` (D42) | In Review | First-session usability & access | `Gameplay/Honours.cs`, `Grille.cs`, `Air.cs` (D79 fixes) | **Needs a real run** (Hands 720/1080) |
| `PRJ-2606` (D51) | In Review | Public-repo security & rights | `AGENTS.md`, `docs/NOTICES.md` (D93), `tools/check-notices.js` | **Needs Humza** (final licence review) |
| `PRJ-2607` (D44) | In Progress | Day 1 playability/pacing/visuals | `Validation/BalanceChecks.cs`, `D70` pictures | **Needs a real run** (full Day 1 playthrough) |
| `PRJ-2608` (D45) | In Review | Recurring case deck & branching | `Docket.json` (76 cards, 175 choices), `Verify` 52,608 paths | **Met** |
| `PRJ-2609` (D46) | In Review | Narrative calendar & continuity | `EchoChecks.Run`, `PASS 175 echoes` unique | **Met** |
| `PRJ-2610` (D47) | In Review | Ten-shift economy & endings | `Validation/BalanceChecks.cs`, `docs/D47-FINAL-BALANCE.md` | **Met** |
| `PRJ-2611` (D48) | In Review | Story arc, dialogue & endings | `docs/reviews/D80-SCRIPT-PASS.md` (6 kept by Claude) | **Needs Humza** (read kept edits & endings) |
| `PRJ-2612` (D49) | In Progress | Adaptive audio, score & mixing | `Audio/Conductor.cs`, `docs/reviews/D73-DESK-GAMES.md` sound list | **Not met** (D73 desk-game cues pending) |
| `PRJ-2613` (D50) | In Progress | Integration defects & full run | `4658fb9` mouse fix, `Verify` green on `D85-join` | **Needs a real run** (`D85` full Windows suite) |
| `PRJ-2614` (D53) | In Progress | First-impression polish pass | `docs/reviews/D53-FRESH-EYES.md`, `D58`/`D70`/`D71`/`D73` | **Needs a real run** (`D85` Review screenshots) |
| `PRJ-2615` (D52) | In Review | Reproducible package & recovery | `source.txt`, `docs/launch/PLAYER-GUIDE-AND-NOTICES.md` | **Needs a real run** (second-PC offline check) |
| `PRJ-2617` (D54) | In Progress | Cast redesign & performances | `docs/D54-MOODS.md`, `MoodChecks.Run`, `Generated/*.prefab` | **Needs a real run** (verify `D90`/`D91` in Unity) |
| `PRJ-2618` (D55) | In Progress | Deterministic gibberish voices | `Core/Gibberish.cs`, `Air.cs` | **Needs Humza** (listening check) |
| `PRJ-2619` (D56) | In Progress | Full original score themes | `Audio/Conductor.cs` | **Needs Humza** (listening check) |
| `PRJ-2620` (D57) | In Review | Four endings as proper finales | `Shots.json`, `PASS shot checks: 315 assertions` | **Needs a real run** + **Needs Humza** (shot sheets) |
| `PRJ-2621` (D58) | In Progress | Case objects & city changes | `Pictures.json` (44/44), `Consequences.cs`, `D71` joined | **Needs a real run** (view all 44 in Unity) |
| `PRJ-2622` (D59) | Todo | Film-like camera framing | Merged earlier via PR #45; ending shots in D57/D82–D84 | **Replaced** for endings by D82–D84 |
| `PRJ-2623` (D60) | Todo | Reading type & filled pages | `Letterpress.cs` shared scale + IBM Plex Mono joined | **Met** (verify `Honours` & `Letterheads` in Unity) |
| `PRJ-2624` (D61) | In Progress | Stop script repeating itself | `PASS echo uniqueness: 175`, `PASS reactions told once: 37`, `PASS overheard` | **Met** |
| `PRJ-2625` (D62) | In Progress | Icon, opening & credits | `docs/STORE-READINESS.md`, `D62-ICON.md`, `D62-CREDITS.md` | **Needs Humza** (icon, splash, credit name) |
| `PRJ-2626` (D63) | In Progress | Five real first-time players | Optional local play log merged (PR #64); kit ready | **Needs Humza** (5 real players) |
