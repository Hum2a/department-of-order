# Implementation roadmap

Canonical task definitions below and in planning/backlog.json. Initial ownership is Dot; may be reallocated by Humza. Dependency IDs are stable planning identifiers, not GitHub issue numbers. Projects ticket mapping is recorded separately after verified creation. P0 foundation and Day One are first; campaign is gated on D18. Validation is integrated into each work item, not a detached test-ticket pile.

## Milestones
- Foundation D01–D05: pinned licensed Unity setup, deterministic generation and collaboration workflow. D01 is the initial root.
- Playable Day One D06–D18: one district, real office, working shift, visible consequences, offline build. Review before progressing.
- Campaign D19–D26: ranks, competing departments, invented factions, more districts and authored ten-shift campaign.
- Polish D27–D31: presentation, rendering, controls, accessibility, save hardening.
- Release D32–D33: verified executable and owner handoff. No public publishing by default.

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

### D18 · Integrate playable Day One and Windows demo build
- Phase: Vertical slice; priority: high; initial assignee: Dot.
- Depends on: D05, D06, D08, D10, D11, D12, D13, D14, D15, D16, D17.
- Scope: Integrate street arrival, elevator/desk, briefing, at least 8 distinct case cards, three branching conversations, consequences in district and shift summary. One coherent playable loop, not disconnected tech demos.
- Acceptance: Windows release build starts offline and completes Day One in 10–15 minutes; save/continue, screenshot reel, frame-time baseline; user review before scope expansion.

### D19 · Implement progression, ranks and office upgrades
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18.
- Scope: Three ranks, revised workspace and permissions, promotions determined by fictional performance; competing resource costs and choices, no optimal real-world methods.
- Acceptance: Promotion/demotion affects available fictional options and physical office; no mandatory redemption arc.

### D20 · Create authored rival departments and competing agendas
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18.
- Scope: Three invented departments with trust/ambition metrics, branching memo requests and black comedy. Conflicts affect promotion and narrative consequences via abstract stats.
- Acceptance: Multiple viable play styles; conflicting demands produce different endings without real-life target selection.

### D21 · Create fictional resistance/event story system
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18.
- Scope: Invent fully fictional factions and event cards; abstract influence and uncertainty, with consequences narrated through headlines and character stories. Represent civic reaction as broad story state, not surveillance or tactical guidance.
- Acceptance: Seeded authored event pool with narrative counterplay, no real groups, names, geodata, tracking, or operational instructions.

### D22 · Implement resource budgeting and policy-card tradeoffs
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D18, D19.
- Scope: Fictional credits, influence, public-service capacity, loyalty and integrity stats; choose from invented policies with costs, imperfect information and narrative tradeoffs. Avoid actionable real public suppression procedures.
- Acceptance: No single dominant policy; costs and state deltas consistent; scenario balances demonstrable.

### D23 · Build city expansion and district streaming
- Phase: Campaign; priority: medium; initial assignee: Dot.
- Depends on: D07, D18.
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
- Depends on: D09, D13, D21.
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

### D32 · Package Windows desktop release and build provenance
- Phase: Release; priority: medium; initial assignee: Dot.
- Depends on: D25, D28, D29, D30, D31.
- Scope: Versioned self-contained Windows x64 build ZIP with checksums, README, controls, third-party notices, known issues and no external services. Free distribution only until user approves a channel.
- Acceptance: Extract to clean directory and launch offline; version in menu matches git tag/commit; archive contents and checksum verified.

### D33 · Prepare launch handoff, store materials and release decision
- Phase: Release; priority: low; initial assignee: Dot.
- Depends on: D32.
- Scope: Provide screenshots, trailer shot list (in-engine capture only unless approved), copy, fictional content note, platform/license review and release checklist. No publishing, purchases or paid distribution without approval.
- Acceptance: All assets have recorded provenance; owner receives tested executable and launch package; no public release until authorized.

