# Acceptance evidence for PRJ-2562

Projects is the authoritative board. This is a source checkpoint for reconciliation by Dot. Each row records evidence and open work, without changing ticket state. D44 is open. No merge or distribution.

[Overtime evidence](OVERTIME.md) records the current Windows candidate, source f6f88f4. Rows with an older revision were not rechecked individually for it.

[Switchboard evidence](SWITCHBOARD.md) records the merged 0.3.0 candidate, source 2faf043. See [the review kit](REVIEW-KIT.md) for controls and art checks. The branch incorporates main at 534b1a8 through merge 5d7067b. Validation and archive tooling are at f88e0d7. The player source did not change in those commits. No state in this file implies that a native ticket has been closed.

The previous reference build is `Builds/Campaign/DepartmentOfOrder.exe`, source dbb0c5d1cc86d8f88f18dddf910164aa6e773989. Run the commands in the matching README. Logs/Campaign-Review-player-1080.log and -720.log contain complete player recordings of decisions in text. Images are in Builds/Campaign/Evidence-1080 and Evidence-720. Both runs logged all four outcomes, backup recovery and DOO FINISH. The local clone Builds/Proof-dbb0c5d matched all six layout hashes, with 12 EditMode and 1 PlayMode passes. Earlier evidence is in VERIFICATION.md and COUNTERFOIL.md.

| Ticket | Revision | Implementation and observed checks | Remaining check or limit |
| --- | --- | --- | --- |
| D01 · PRJ-2563 | 7a6ab8d | Preflight and blank frame 60 recorded in VERIFICATION. Pinned Unity 6000.7.1f1. | Owner maintains Hub entitlement. |
| D02 · PRJ-2564 | 2faf043 | Unity imported the pinned project and produced a seven-scene Mono build with the package lock. | Fresh-checkout test on this exact revision. |
| D03 · PRJ-2565 | 2faf043 | WorldBuilder generated six locations. Layout fingerprints in SWITCHBOARD. Previous dbb0c5d clone matched six hashes. | Unity can reassign file IDs. Repeat clean generation for the revised set. |
| D04 · PRJ-2566 | b3185d9 | Core/Shift and Validation/Program test invalid commands, paths, bounds and deterministic replay. | More adversarial content tests welcome. |
| D05 · PRJ-2567 | dbb0c5d | Launcher mutex, AGENTS and clean clone exercise handoff. | Simultaneous agent edits deliberately untested. |
| D06 · PRJ-2568 | ed99f7d | Session, InputChecks and Route use the Unity Input System, CharacterController and live targets. | Physical mouse comfort and side-street collisions. |
| D07 · PRJ-2569 | 33c5501 | Editor/Street generates the Archive, plaza, skyline and shops. | Human scale and collision sweep. |
| D08 · PRJ-2570 | 10913dc | Player reached attendance, lift, Vale and desk. Clock, switchboard, queue and declining file stack respond to state. | Physical detour and scale review. |
| D09 · PRJ-2571 | 199a6d9 | Terminal previews price, rebate and office effects. Typed FileDecision drives stamped receipts and visible balance changes. | Readability under pressure. |
| D10 · PRJ-2572 | dbb0c5d | Signed Day One after eight rulings on three paths. Resumed after five entries. | Natural first-run timing. |
| D11 · PRJ-2573 | 2faf043 | Three Day One street variants and 30 ruling-dependent headlines. Reviewed morning flag occlusion and changed pageant visibility. | Inspect edge cases from optional paths. |
| D12 · PRJ-2574 | df7f411 | Animated faces, blinking, glances and gestures. Planted feet drift 0.002 mm at worst over 57.7 m in PlayMode. | Clipping between people and human judgement of the motion. |
| D13 · PRJ-2575 | df7f411 | 84 lines, all rendered in both reviews. Ten measured voices, matching captions, picture calls and a murmur when Windows has no voice. | Listening. |
| D14 · PRJ-2576 | 2faf043 | Rain, skyline light changes and dusk variants. Captures in both Evidence directories. | Human art review. |
| D15 · PRJ-2577 | ed99f7d | Pause, options and persisted settings exercised during Review. Alternate keyboard presets and pads supported. | Physical layouts and maximum size in every menu. |
| D16 · PRJ-2578 | 199a6d9 | Records version 3 and Legality cover rollback, version 1 import, legacy campaign economy and tampering. | Real interruption and disk failure. |
| D17 · PRJ-2579 | 1343462 | Rush percussion, chimes, klaxon and seal impact added. Speech lines sit within 0.1 dB of each other. | Audible mix, seams and levels. |
| D35 · PRJ-2596 | 2faf043 | The title gives a goal. Session updates key prompts and the optional guide. Walk HUD directs each transition. | First-time human onboarding. |
| D36 · PRJ-2597 | b3185d9 | 52,608 legal first-shift paths, three reproducible street results. | Subjective choice balance. |
| D37 · PRJ-2598 | 10913dc | Counter press, queue board, tube array, clock, physical inbox, casing and brasswork. Inspect 02-lobby and 06-crt. | More varied surface wear and ambient motion. |
| D38 · PRJ-2599 | df7f411 | Face rig on every generated model, lip sync, and calls that show the speaker. | Human art review. |
| D39 · PRJ-2600 | 1343462 | Heavier seal, kick, rolling balances and streak feedback. Reduced motion disables the movement. | Human timing and controller feedback. |
| D40 · PRJ-2601 | 2faf043 | Authored opening and final choices, character responses, matching intercom subtitles and decision-driven callbacks. | Independent read-through. |
| D41 · PRJ-2602 | 2faf043 | Ministry and Street spots, newspaper and visitors before and after the lead ruling. | Manual sweep of optional targets. |
| D42 · PRJ-2603 | ed99f7d | Synthetic gamepad focus, journal and dismiss. Virtual keyboard use, walking, scaling and high contrast captured. | Entire physical keyboard and controller runs. |
| D34 · PRJ-2604 | dbb0c5d | Hosted pure job passed. Read-only checkout, no self-hosted runner. | Owner review of branch protection. |
| D43 · PRJ-2605 | 2faf043 | Version mismatch rejected before launch. Lock check verified after failed compile. Local batch build succeeded with existing entitlement. | More failure-path testing across installations. |
| D51 · PRJ-2606 | 2faf043 | Provenance, speech implementation, internal notices and metadata checks. No distributed voice assets. | Owner and redistribution rights review. |
| D18 · PRJ-2580 | f6f88f4 | Windows player repeated three first-day paths, save, Continue, recovery and 0.3 import at both heights. | Disconnected launch and natural pacing. |
| D44 · PRJ-2607 | 2faf043 | Opening and ending images, two earlier Day One archives and current Windows diagnostics available. Campaign remains separate. | Open. Human controls, first impressions, duration, offline and listening. |
| D19 · PRJ-2581 | ed99f7d | Rank, option locks, promotion signs and regressions exercised by campaign scripts and pure tests. | Progression feel. |
| D20 · PRJ-2582 | 199a6d9 | Ceremony, Works and Ledger affect endings. Eighteen authored rival offers compete for the last case of later shifts. | Check repeated play with people. |
| D21 · PRJ-2583 | 199a6d9 | The Unwritten, a scheduled chapter per day, grants and two possible bid letters driven by seed and opening response. | Event variation remains compact. |
| D22 · PRJ-2584 | 199a6d9 | Carry capped at 14, upfront costs enforced. 15,374 zero-credit states and 40,623 budget blocks observed in deterministic sampling. | Scarcity tuning with players. |
| D23 · PRJ-2585 | 2faf043 | Boot and six additive locations. All exteriors appear in complete routes. Previous evening flags no longer obscure the morning. | Sustained natural-session memory. |
| D24 · PRJ-2586 | 1f50d2d | Nine recurring roles, ten morning and evening encounters, responses based on actual decisions. | Independent narrative continuity review. |
| D25 · PRJ-2587 | 2faf043 | Four ten-shift scripts at each size with 44 cases and 32 conversations or signatures. Credits return to title. | Unassisted hour target and subjective quality. |
| D26 · PRJ-2588 | 2faf043 | DocketInspector validates links, prices, headline coverage and speech keys. English export and AUTHORING guide. | Writer trial and moving interface strings to content. |
| D27 · PRJ-2589 | 76cc494 | Staged opening (24.8 s), mornings, evenings, endings, recap and lift ride. Reduced motion keeps framing only. | Motion comfort. |
| D28 · PRJ-2590 | 1343462 | Tube rush on keys, D-pad or mouse. Keys tested with a virtual keyboard. | Physical 15-minute session. D-pad and mouse trays not driven automatically. |
| D29 · PRJ-2591 | f6f88f4 | Frame samples and working sets in OVERTIME. | Visible presentation and sustained profile. Repeated 1080p runs show no memory increase over 0.3.0. |
| D30 · PRJ-2592 | 2faf043 | Interaction key presets, IJKL, scaling, captions, speech mute, journal and virtual controller actions. | Per-key mapping, full localization and device testing. |
| D31 · PRJ-2593 | f6f88f4 | New Overtime directory. A 0.3 save is copied on request and its original compared byte for byte. Save version 4 only when a tube result exists. | Disk-full and physical power interruption. |
| D45 · PRJ-2608 | f88e0d7 | 44 decisions on case cards plus calls. Later days include offers, locked choices and follow-up consequences. | Player assessment of difficult tradeoffs. |
| D46 · PRJ-2609 | 2faf043 | Lead rulings drive thirty headlines, journal balances, envelope history and visitor comments. | Check all optional branches for continuity. |
| D47 · PRJ-2610 | 1343462 | 3,600 simulated deliveries. The bonus is capped at 2 Cr a day and changed no ending on the four seeds compared. | Player balance, pacing and exploit review. |
| D48 · PRJ-2611 | 76cc494 | Three staged shots per ending, photographed at both sizes. | Emotional payoff review. |
| D49 · PRJ-2612 | 1343462 | The score ducks under a rush loop that speeds up in the last seconds. | Listening and loudness pass. |
| D50 · PRJ-2613 | f6f88f4 | Full campaign and four endings at 720 and 1080. The normal window opened, responded and closed. | Disconnected and full physical sessions. |
| D53 · PRJ-2614 | f6f88f4 | Reviewed 105 captures per size by sheet. Fixed hidden orders, blocked cameras and an empty Betrayal shot. | First-time player and human visual rubric. |
| D32 · PRJ-2594 | f6f88f4 | 0.4.0 package, source and digests in OVERTIME. | Disconnected verification. Keep private. |
| D52 · PRJ-2615 | f6f88f4 | 213 files matched after extraction and the extracted copy repeated the full 720p run. No sockets in 197 samples. | Disconnected startup and a second machine. |
| D33 · PRJ-2595 | f6f88f4 | PLAY, AUTHORING, ART-LICENSES, README and OVERTIME updated. | Distribution rights and owner approval. |
