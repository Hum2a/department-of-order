# Quality bar: a game, not a technical demo

## Why someone would play
The first minute establishes the viewpoint: a seemingly routine government job in an uneasy fictional capital. The first five minutes deliver movement, discovery, an intelligible job and a real choice. A decision changes a story flag, resource and observable environment in the same shift. By the end, the player knows what the next shift promises and why promotions matter. Player stays the villain; no mandatory redemption subplot. Consequences are depicted in invented narratives and abstract game stats, never real-world data or operational methods.

## Art direction rubric (review actual rendered game)
- Intentional silhouettes: a dominant ministry tower, compressed streets, industrial geometry, signage, props, controlled depth.
- Meaningful contrast: cold slate rain outside, amber office lamps, controlled accents. Use varied architectural modules, bevels, trim materials, decals; avoid repeating an unsubdivided cube everywhere. Four readable NPC silhouettes with distinct posture, no jarring slide/clipping.
- UI: diegetic terminal integrated with world, readable text, coherent type, deliberate stamps/transition feedback, fast keyboard interactions, no debug controls visible. A well-lit desk, fictional documents, distinct authored districts.
- Six captured in-engine views: exterior establishing shot, street eye-level, lobby, office, terminal, altered district. A screenshot of a UI mock or generated concept does not prove the game works. Capture additional ending images.
- Lighting/animation/audio support mood without hiding readability. No copied assets or recognizable protected music. Provide provenance for any third-party content; original score preferred.

## Game/systems criteria
- Day One: 10–15 min; 8 genuine cases, at least 3 conversations with coherent branching; no filler; onboarding within 60 seconds; purposeful environmental discovery; visible outcome & report.
- Campaign: 10 authored shifts, three districts, three ranks, at least forty authored cases (12 dilemmas), meaningful progression, 8–12 recurring NPCs, three or more distinct endings. No fixed session-duration promise until actual play. Replay decisions have meaningful consequences; no mandatory perfect play, no dominant strategy or unwinnable required case.
- Clear feedback for all state changes, recoverable failure paths, input/camera comfort, title/pause/settings, save/continue, return to menu, accessible text and reduced motion. No softlocks if the player deviates from the intended route.
- Zero known critical/major defects (startup, crash, save corruption, blocked completion, missing scene, core input, illegible required UI). Minor known issues explicitly disclosed.
- Reference benchmark: Ryzen 7 5800H class 8GB RTX3070 laptop; 1080p medium target 60 FPS, 720p low fallback. Targets are not evidence; sample actual release build with frame times and memory. Report machine/resolution/settings and representative scenes; avoid invented performance. Profile performance before expanding density.
- Actual Windows executable launches offline from newly extracted ZIP; version and commit identify source. Record checksum, clean start, controls, save location, known limitations. Do not publish automatically.
- Validation passes in order: pure deterministic tests, Unity compilation, generated scene consistency, PlayMode integration, full Day One multiple choices, campaign paths including endings, offline clean extraction and release verification. Use actual licensed editor where required. No secret/license on public Actions or untrusted forks; no self-hosted public runner exposing personal PC. Stop with checkpoint if a prerequisite is unavailable, and report exact unmet criterion. No pretend pass.
