# Implementation roadmap (v2)

53 dependency-ordered implementation tasks and one tracking epic. Canonical ownership/links are in Projects and planning/projects-ticket-map.json. The Dxx keys are stable identifiers. This is the topological execution order; some later-named quality tasks must precede earlier-numbered integration tasks. Scope and acceptance tests belong to each task; no disconnected testing pile. All initially assigned Dot. A single ambitious implementation session is allowed to progress after **objective** D44 validation; it must stop if the build genuinely cannot be validated rather than fabricate a pass. Owner review is required before release/merge/publication, not after every stage.

## Milestones
- Foundation D01–D05, D34, D43, D51.
- First shift: D06–D18, D35–D42. D44 is the playable-slice gate.
- Campaign: D19–D26, D45–D46.
- Polish: D27–D31, D47–D49.
- Release: D50, D53, D32, D52, D33.
- Keep this project Windows native, offline, stylized, original and scope-limited. Every ticket has an actual dependency and acceptance check; no giant speculative engine or open world beyond the three authored districts.

### D01 · Pin Unity editor and Windows build environment
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: None.
- Scope: Confirm existing editor locations or obtain owner approval before installing Unity 6.3 LTS and Windows build support. Choose an exact available editor patch; document Hub activation, packages, disk budget and paths. Establish licensed, free-tier-compatible setup.
- Acceptance: Editor version and activation recorded; blank Windows x64 URP build opens on authorized PC; no bulk downloads or paid license without approval.

### D02 · Bootstrap Unity URP project and Git layout
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D01.
- Scope: Create a minimal URP desktop project with exact Editor version, manifest lock, text serialization, visible meta files, assembly boundaries and directories. Use the repository's root as project root; no sample assets or web build.
- Acceptance: Fresh clone imports and compiles without warnings from own code; Library/Temp/Builds absent from git; launcher scene opens.

### D03 · Create deterministic editor generation and build commands
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D02.
- Scope: Implement editor-only scene/asset generation, validate then build Windows x64 to ignored Builds/ directory. Separate generated from handcrafted content, use stable IDs and re-run safely. Publish launcher scripts and logs.
- Acceptance: Generate twice with same seed yields equivalent scene; no authored content overwritten; batchmode build exits correctly and logs location.

### D04 · Implement pure C# simulation state and deterministic event contracts
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D02.
- Scope: Define state snapshots, day clock, fictional district stats, enums, typed commands, events, seedable RNG and validation. No personal data or real-world targeting inputs; deterministic pure core.
- Acceptance: Fixed seed + command stream reproduces state exactly; clamps/invalid commands and unit conversions verified; Unity-free core separated.

### D05 · Set up agent-safe editing and validation workflow
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D02, D03.
- Scope: Pin Unity paths and repo conventions; establish separate branch/worktree or cloud checkout per task, scene ownership lock, local editor slot, test/validation commands and checkpoint notes. No paid CI or secrets.
- Acceptance: Two agents can edit disjoint modules; serialize Editor imports and scene merges; fresh clone handoff and PR checklist proven.

### D06 · Build first-person player and interaction framework
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D02.
- Scope: Input System actions, collision, movement, camera sensitivity, sprint toggle, focus prompt and generic IInteractable, pause control. A visible prototype character body optional.
- Acceptance: Keyboard/mouse navigating room and interacting reliably; no clipping through doors; rebinding-ready action map.

### D07 · Generate industrial capital district modular kit
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D03.
- Scope: Create original brutalist architectural modules, pavement, lamps, stairways, barricade-as-set-dressing, office tower, skyline and tram silhouettes. Deterministic seed and hand-placed focal points.
- Acceptance: One walkable dense block with coherent scale, silhouettes and collision; authored kit can be regenerated without changes to NPC or UI scenes.

### D08 · Create ministry lobby, elevator and records office
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D03.
- Scope: Build layered interior scenes with security foyer, elevator transition, desk, windows, dossier shelf and supervisor booth. Add signage and accessible pathways.
- Acceptance: Continuous navigation from street to desk, consistent world scale and lighting, transition preserves state.

### D09 · Implement office terminal and fictional case interactions
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D04, D06.
- Scope: Interact with stylized diegetic terminal, receive fabricated case cards, approve/return/queue abstract orders, reveal conflicting memos and consequence previews in gameplay-only terms.
- Acceptance: Three case types with keyboard navigation, meaningful variation, finite queue, no real citizen records; changes emitted through simulation commands.

### D10 · Build day loop, briefing and end-of-shift review
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D04, D09.
- Scope: Start shift, clock advances during meaningful actions, receive requests, finish via supervisor review with score, consequences, next-shift preview; no repetitive unskippable waits.
- Acceptance: A full 10–15 minute day can be completed, restarted or continued; outcome depends on at least three decisions.

### D11 · Implement world-state presentation and visible consequences
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D04, D07.
- Scope: Map abstract stability/fear/loyalty/resources to reversible aesthetic variants: lighting, NPC density bands, closed storefront props and bulletin headlines. All authored fiction, no real datasets or practical suppression advice.
- Acceptance: At least three qualitatively distinct district states appear in the world after a shift; snapshot sync and reset work.

### D12 · Build ambient NPC walkers and contextual encounters
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D06, D07, D08.
- Scope: Create stylized original low-poly characters, simple navigation, timed ambient barks and interactive named fictional characters. Use pooled NPCs and state-dependent reactions.
- Acceptance: NPCs navigate without obstructing player, react to day state, no per-frame allocations beyond budget; authored encounters trigger once.

### D13 · Implement authored supervisor and colleague dialogue
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D09, D10.
- Scope: Data-driven branching dialogue with competing bureaucratic demands, dry humour and unsettling personal consequences. Distinct character voices expressed in original text; no real groups or actors.
- Acceptance: At least three conversations with meaningful branching and persistent flags; subtitle and skip/log supported.

### D14 · Compose lighting, weather and art-directed camera presentation
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D07, D08.
- Scope: URP lighting, fog, limited palette, rain particles, window reflections, office practical lights, exposure/colour grading and strong focal composition. Use original procedural shaders/textures.
- Acceptance: Day, dusk and storm variants visually distinct; screenshot six perspectives; no neon soup, excess bloom or asset-store dependency.

### D15 · Implement menus, settings and accessible typography
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D06.
- Scope: Title screen, New/Continue, pause, graphics presets, audio sliders, text size, reduced camera motion, remapping, contrast and subtitles. Screen-space UI only inside desktop game.
- Acceptance: Complete menu flow at 720p/1080p, keyboard focus, persisted settings and escape handling.

### D16 · Implement local versioned saves and migration
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D04, D10.
- Scope: Atomic local JSON save, schema version, seed, shift, decisions and story flags; settings separate. Handle corrupted save with recoverable backup and explicit new game.
- Acceptance: Save/reload matches deterministic state; invalid or old schema cannot crash game; no cloud account/backend.

### D17 · Create original sound design and adaptive ambience
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D08, D10.
- Scope: Use original sounds or clearly licensed free assets: office hum, footsteps, elevators, wind, distant tram, abstract score. Separate mixer groups and original music only; no paid generation or copied soundtrack.
- Acceptance: Spatial cues work, volumes persist, ambient loop transitions smoothly; asset provenance recorded.

### D35 · Design and implement diegetic onboarding and objective guidance
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D06, D09, D10.
- Scope: Teach move, interact, inspect, choose, finish shift and review consequences through brief contextual prompts and an optional guide. Make departure, desk and next objective legible without waypoint clutter; never trap the player.
- Acceptance: Fresh player can reach desk and finish without external instructions; all prompts dismissible, remapping aware and not repeated unnecessarily.

### D36 · Author and balance Day One case deck with meaningful consequences
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D09, D10, D13.
- Scope: Author eight distinct playable case cards with invented law/department lore, constrained game resources, plausible conflicting requirements and at least two viable approaches. Give each initial choice, delayed consequence, authored alternative and end-of-shift feedback.
- Acceptance: All eight cases valid, no impossible quota, at least three repeatable materially different runs; no generic filler or real-person targeting.

### D37 · Build hero landmarks, material variation and environmental storytelling
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D07, D08, D14.
- Scope: Art-direct ministry facade, plaza monument, lobby ceiling, office window vista, bulletin walls and small believable props. Use modular meshes with trim atlas, decals, distinct scale breaks and intentional negative space; avoid a repetitive cube city.
- Acceptance: Six actual camera views reveal a coherent, authored aesthetic; no z-fighting, overlapping geometry or placeholder text in primary spaces.

### D38 · Create character silhouettes, locomotion and readable reactions
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D12.
- Scope: Original modular adult NPC meshes and outfit variants, rig or efficient stylized animation, walk/idle/turn/gesture reactions, named NPC distinctions; additive facial or head gestures where viable. No purchased character model.
- Acceptance: At least four recognizable characters and believable gait, no sliding, no unintentional intersections; pooled ambient NPCs remain readable.

### D39 · Make decisions feel consequential through interface motion and feedback
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D09, D10, D14, D17.
- Scope: Implement tactile terminal interactions, tactile stamp and submit cues, responsive status transitions, brief consequence summary, distinctive rank/report typography, original UI audio and accessibility-safe animation.
- Acceptance: Choice is acknowledged immediately; status and consequence accessible without color, reduced-motion works; avoid lengthy forced animations.

### D40 · Write complete Day One dialogue with emotional and narrative continuity
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D13, D36.
- Scope: Build start, interruption, pivotal conflict and end-of-shift script; give Irena, Oren and Sable distinct voices. Visual/story consequences of fictional institutional decisions; no redemption requirement.
- Acceptance: All dialogue branches lead somewhere coherent, speaker and flags correct, readable timing; opening and ending establish an actual story.

### D41 · Add environmental interactables and player affordances
- Phase: Vertical slice; priority: medium; initial assignee: Dot.
- Depends on: D06, D08.
- Scope: Implement readable signs, doors, elevator buttons, inspectable memos, desk objects, window observation and accessible transitions; support contextual prompts, close/read controls and collision checks.
- Acceptance: No fake interactable affordances; objects provide at least six authored lore discoveries; no softlock if player leaves desk.

### D42 · Implement first-session usability and accessibility polish
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D15, D35.
- Scope: Add controller fallback prompts, sensible defaults, text speed, safe-area layout, scalable terminal text, motion toggles, clear errors and confirmation for destructive save reset. Establish color-independent navigation.
- Acceptance: First-session flow usable at 720p and 1080p in keyboard-only mode; text and focus don't clip; no required audio-only cue.

### D34 · Add free public CI and safe automated validation
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D02.
- Scope: Use standard public GitHub runners for pure .NET tests, content schema and repository checks. Run Unity import/build only through an authorized licensed editor; never expose license, tokens or private self-hosted runner to public PRs. Pin action versions and least-privilege permissions; avoid large artifacts/caches.
- Acceptance: Pull request checks run free and cannot execute untrusted code on the owner's workstation; missing Unity build is explicitly reported, not passed.

### D43 · Build reliable local developer launcher and diagnostics
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D03, D05, D34.
- Scope: Provide PowerShell setup/preflight and build entrypoints, discover explicit Unity path, version/license status, writable build folder, disk threshold and package check. Handle missing editor with actionable instructions; logs redacted.
- Acceptance: Fresh checkout passes documented setup after license, mismatched version fails safely, scripts do not install modules or query secrets without authorization.

### D51 · Establish public-repository security and asset-rights safeguards
- Phase: Foundation; priority: high; initial assignee: Dot.
- Depends on: D02, D34.
- Scope: Audit tracked history for secrets, exclude license files, paths with personal data and unlicensed assets; public visibility does not grant a software license. Document dependency sources and licenses; public Actions use read-only defaults, no personal machine runner or secret exposed to forks.
- Acceptance: Clean preflight, third-party notices template, explicit rights check, no secrets in tracked source or output; license/release terms await owner choice.

### D18 · Integrate playable Day One and Windows demo build
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D11, D16, D37, D38, D39, D40, D41, D42, D43, D51.
- Scope: Integrate street arrival, elevator/desk, briefing, at least 8 distinct case cards, three branching conversations, consequences in district and shift summary. One coherent playable loop, not disconnected tech demos.
- Acceptance: Windows release build starts offline and completes Day One in 10–15 minutes; save/continue, screenshot reel and frame-time baseline. D44 is the internal review gate before expansion; report to owner after run.

### D44 · Resolve integrated Day One playability, pacing and visual quality defects
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D18.
- Scope: Play fresh exported build through three distinct decision paths, record actual screenshots, flow and frame-time. Repair any softlocks, missing assets, camera/interaction defects, unreadable terminal or narrative confusion. Gate campaign on verified coherent slice.
- Acceptance: No critical/major defects in full loop; observable world variation, replay interest and save/continue proven; measured quality criteria in docs/QUALITY-BAR.md satisfied or recorded blocker.

### D19 · Implement progression, ranks and office upgrades
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18, D44.
- Scope: Three ranks, revised workspace and permissions, promotions determined by fictional performance; competing resource costs and choices, no optimal real-world methods.
- Acceptance: Promotion/demotion affects available fictional options and physical office; no mandatory redemption arc.

### D20 · Create authored rival departments and competing agendas
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18, D44.
- Scope: Three invented departments with trust/ambition metrics, branching memo requests and black comedy. Conflicts affect promotion and narrative consequences via abstract stats.
- Acceptance: Multiple viable play styles; conflicting demands produce different endings without real-life target selection.

### D21 · Create fictional resistance/event story system
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18, D44.
- Scope: Invent fully fictional factions and event cards; abstract influence and uncertainty, with consequences narrated through headlines and character stories. Represent civic reaction as broad story state, not surveillance or tactical guidance.
- Acceptance: Seeded authored event pool with narrative counterplay, no real groups, names, geodata, tracking, or operational instructions.

### D22 · Implement resource budgeting and policy-card tradeoffs
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18, D19, D44.
- Scope: Fictional credits, influence, public-service capacity, loyalty and integrity stats; choose from invented policies with costs, imperfect information and narrative tradeoffs. Avoid actionable real public suppression procedures.
- Acceptance: No single dominant policy; costs and state deltas consistent; scenario balances demonstrable.

### D23 · Build city expansion and district streaming
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D07, D18, D44.
- Scope: Add two contrasting modular districts: apartment market and industrial transit ring. Lightweight additive scenes and seeded variations; keep handmade landmarks and routes.
- Acceptance: Three districts have unique visuals, loading transitions and bounded active objects; benchmark on reference PC.

### D24 · Expand NPC cast, schedules and authored side stories
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D12, D20, D21.
- Scope: Create 8–12 recurring fictional residents/coworkers with readable story arcs, schedules and personal motives. Consequences delivered through dialogue and environmental storytelling rather than targeting systems.
- Acceptance: Characters remain consistent across days; state-driven lines never contradict established flags.

### D25 · Author ten-shift narrative campaign and branching endings
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D19, D20, D21, D22, D24.
- Scope: Structure 10 shifts with escalating directives, internal political conflict and tangible changes to city. Player remains government villain; endings include promotion, consolidation, internal betrayal or institutional collapse based on play.
- Acceptance: Playable start-to-finish, at least 3 distinct endings, no compulsory hero switch; narrative continuity verified.

### D26 · Build case/content authoring tools and validators
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D09, D13, D21, D44.
- Scope: ScriptableObject/JSON definitions, stable IDs, editor preview, localization keys, references graph and validation. No live LLM requirement; authored data is inspectable.
- Acceptance: Non-programmer can add a case and dialogue branch without code edits; duplicate IDs, missing links and impossible preconditions caught.

### D27 · Add environmental motion and cinematic daily transitions
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D14, D23.
- Scope: Elevator movement, swinging signage, puddles, machinery, district transitions, short in-engine intro and end-of-day cutaways. Never require a paid video service.
- Acceptance: Shots are real in-engine sequences; skips and reduced-motion settings respect player preferences.

### D28 · Refine controls, animation and visual readability
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D18, D27.
- Scope: Adjust movement feel, contextual hands/doors, animation timing, decals, material texture, signage and UI feedback. Apply coherent visual language and avoid excessive postprocessing.
- Acceptance: User-facing before/after playthrough and screenshots; comfortable 15 minute play session.

### D29 · Optimize runtime rendering and memory budgets
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D23, D27.
- Scope: Profile Windows development/release build at 1080p and 720p low; LODs, culling, pooled NPCs, baked lighting and texture budgets based on measured bottlenecks.
- Acceptance: Target 60fps at 1080p medium on RTX 3070 laptop; report measured FPS and frame time honestly; 720p low fallback; no invented hardware claims.

### D30 · Expand accessibility, localization and input support
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D15, D25.
- Scope: Add controller UI navigation, rebinds, scalable text, colour-independent cues, subtitle labels, remappable hold/toggle, pause anywhere, locale-ready strings.
- Acceptance: Keyboard-only and controller flows work; UI fits settings; all new text uses stable localization keys.

### D31 · Harden save integrity and campaign recovery paths
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D16, D25.
- Scope: Save slots, backup recovery, interrupted write behavior, migration fixtures, deterministic replay for bug reports, clear error UIs. No PII or telemetry.
- Acceptance: Fresh install and migrated save can complete campaign; deliberate corruption offers safe recovery.

### D45 · Author recurring case deck and replayable branching content
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D22, D26.
- Scope: Expand to at least 40 authored cases, 12 handcrafted dilemmas, rank-dependent mechanics and authored follow-up chains; prevent repeated cases except meaningful evolving arcs. Validate content references and constraints.
- Acceptance: Each campaign shift has varied choices with actual downstream consequences; no filler/dead-end cards or repeated introductory dialogue.

### D46 · Implement narrative calendar, recurring incidents and state continuity
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D21, D24, D26.
- Scope: Build authored calendar with recurring character threads and fictional district events. Provide journal and previous-shift recap, conditional unlocks and consistent consequences across district scenes.
- Acceptance: Cross-day narrative flags, recap and unlocks agree; missed optional scenes recover gracefully; no real-world feed or external LLM.

### D47 · Balance ten-shift economy, challenge curve and distinct endings
- Phase: Polish; priority: high; initial assignee: Dot.
- Depends on: D25, D45, D46.
- Scope: Simulate seeded choices and actual play paths; tune fictional budgets, work quotas, promotion thresholds, rank variety, comeback and failure states. Ensure tradeoffs between short-term advancement and institutional stability.
- Acceptance: At least three reachable distinct endings and recovery paths; no impossible mandatory tasks, single dominant choices or monotonous shift pacing.

### D48 · Polish campaign story arc, character dialogue and ending scenes
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D25, D46.
- Scope: Revise continuity, tone, motivations and branching reactions; make final consequences visibly distinct in original Unity scenes, with cinematic pacing and skip/recap support.
- Acceptance: All endings feel causally connected to decisions; no placeholder story beat; final credits and return to title functional.

### D49 · Complete adaptive audio, score, mixing and chapter transitions
- Phase: Polish; priority: medium; initial assignee: Dot.
- Depends on: D17, D25.
- Scope: Layer original licensed ambience, original instrumental score, room acoustics, feedback cues and distinct chapter/ending shifts. Record source rights; no copyrighted score reproduction or paid generation.
- Acceptance: Consistent loudness and loop seams, mixer groups, mute/sliders, pause handling and subtitle cues. All music original or documented licensed.

### D50 · Fix release integration defects and exercise full campaign
- Phase: Release; priority: high; initial assignee: Dot.
- Depends on: D28, D29, D30, D31, D47, D48, D49.
- Scope: Run clean Windows builds on reference hardware, two complete campaigns plus alternate ending paths via validated saves, pause/reload/settings/different resolutions, corrupted save, no-network launch; fix regressions. Capture actual logs and evidence.
- Acceptance: Definition of Done met: no known critical/major bugs, no missing assets, fallbacks work; any unsupported platform or hardware claim explicitly scoped.

### D53 · Conduct final first-impression and experience polish pass
- Phase: Release; priority: high; initial assignee: Dot.
- Depends on: D50.
- Scope: Independently walk from title through a full opening shift and inspect six in-engine screenshots. Remove visible placeholders, tune 3D composition, loading, title and terminal readability; correct pacing and input surprises discovered in play.
- Acceptance: Fresh player gets clear purpose and immediate interaction within first minute; opening, world, score and ending feel like one game; evidence captured rather than promotional mockups.

### D32 · Package Windows desktop release and build provenance
- Phase: Release; priority: medium; initial assignee: Dot.
- Depends on: D25, D28, D29, D30, D31, D50, D53.
- Scope: Versioned self-contained Windows x64 build ZIP with checksums, README, controls, third-party notices, known issues, no external services and exact commit metadata. Local distribution only until owner approves publication; avoid paid storage.
- Acceptance: Extract to clean directory and launch offline; version in menu matches git tag/commit; archive contents and checksum verified.

### D52 · Verify reproducible standalone package and recovery documentation
- Phase: Release; priority: medium; initial assignee: Dot.
- Depends on: D32.
- Scope: Extract package into a clean location, validate offline launch, save paths, controls, settings, checksum and build metadata; package troubleshooting and uninstall guide. Keep release ZIP private/local until explicit publication permission; avoid paid storage.
- Acceptance: Exact executable and ZIP location, checksums, commit/build log and known limitations handed back; duplication not needed for end users.

### D33 · Prepare launch handoff, store materials and release decision
- Phase: Release; priority: low; initial assignee: Dot.
- Depends on: D32, D52.
- Scope: Provide screenshots, trailer shot list (in-engine capture only unless approved), copy, fictional content note, platform/license review and release checklist. No publishing, purchases or paid distribution without approval.
- Acceptance: All assets have recorded provenance; owner receives tested executable and launch package; no public release until authorized.

## Polish round

Added on 27 December 2026 from a review of what still feels unfinished. Projects holds the full prompt for each. All are initially assigned to Dot, except D55, which Humza gave to Claude.

| Ticket | Work | Priority | Order |
| --- | --- | --- | --- |
| D54 · PRJ-2617 | Redesign the whole cast | High | Any time. Scenes and portraits benefit from it. |
| D55 · PRJ-2618 | Gibberish voices | High | See [Gibberish voices](GIBBERISH.md) |
| D56 · PRJ-2619 | Full original score | High | After D55, so the mix has its voices |
| D57 · PRJ-2620 | Four different finales | High | Better after D54 and D56 |
| D58 · PRJ-2621 | Illustrated case files and more city changes | High | After D60 |
| D59 · PRJ-2622 | Reframe cameras and arrivals | Medium | Any time |
| D60 · PRJ-2623 | Reading typeface and empty pages | Medium | Before D58 |
| D61 · PRJ-2624 | Stop repeated lines | Medium | After the echo tool on `opencode/D46-echoes` |
| D62 · PRJ-2625 | Icon, opening and credits | Medium | Any time |
| D63 · PRJ-2626 | Five new people play it all | High | One session early, the rest after D54 to D56 |
