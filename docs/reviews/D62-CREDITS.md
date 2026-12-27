# D62 · Credits draft — Form CR-10

> **DRAFT ONLY — NOT IN THE GAME AND NOT FOR SHIP YET.** The current in-game credit is one short phrase (`flow.veyr-its-people`). This draft replaces it after the owner approves the name, studio line and AI wording. The owner's credited name and studio line are deliberately blank; no name or email has been guessed from Git history.

---

## GOVERNMENT OF VEYR · MINISTRY OF CIVIC CONTINUITY
### FORM CR-10 — STATEMENT OF WORKS, ASSISTANCE AND BORROWED FITTINGS

*To be completed by the responsible officer before the public is permitted to read it. False entries are punishable by a strongly worded footnote.*

### PART I — OFFICER IN CHARGE

**Name of Responsible Officer (as it should be printed in the credits):**

`__________________________________________________________________________`

**Studio or trading name (if one should be shown):**

`__________________________________________________________________________`

**Office held:** Owner and final approving officer, Department of Order.  
**Duties accepted:** direction, decisions, final selection, approval of what ships, and responsibility for the finished work.

### PART II — WORKS DECLARED

The officer declares that **Department of Order** is an original work of interactive fiction, comedy and paperwork. All people, places, offices, events, laws, currency and institutions in Veyr are fictional. The game was made as an original production: writing and editing; software; interface and cut-paper display; models, environments and effects; synthesis, sound design and score. No third-party art packs, sampled recordings, copied characters, stock art or generative-art images are included. The optional spoken intercom uses local Windows voices when available and otherwise the game's own wordless murmur.

Check one: `[X]` Original work, with the assistance and borrowed fittings declared below.

### PART III — CLERKS OF THE MACHINE (AI ASSISTANCE)

*Proposed wording for the owner to accept, shorten or rewrite. AI tools helped with code, writing and testing; they did not approve the release, and no automated check can certify that a line is funny or that a player will understand the game.*

| Tool or service | Duties admitted in the record | Limits and human check |
|---|---|---|
| **OpenAI Codex** | Helped build the original game: code, writing and automated testing (the old in-game credit says “made with Codex and Unity”). | Not the final approver; a person directed, selected and reviewed the work. Exact product wording to confirm by the owner. |
| **Anthropic Claude** | Script edits and replies, code changes, review, continuity checks and testing tools. | Same limits; outputs were selected and checked by the owner and other reviewers. |
| **OpenCode** | Code review, validation and test tooling, echo-copy rewrite, playtest-kit documents and front-door research. | Same limits; no player answers were generated or assumed. |
| **Antigravity** | Work is present in project branches and was part of the tool history; exact contribution and credit wording to be confirmed by the owner. | Do not print a stronger claim than the owner approves. |
| **Other / to be added by the owner** | `____________________________________________________________` | `________________________________________________` |

**Plain-English disclosure draft (for store pages and the credits footer, owner to approve):**

> AI coding and writing assistants (including Codex, Claude and OpenCode) helped with code, writing and testing during development. The owner directed the work and approved what shipped. All artwork, music, sound effects and written content in the game are original project work or the listed third-party components; no AI-generated art, music or voices are shipped, and the game does not call an AI service while running.

Check one: `[ ]` Owner approves this wording as written. `[ ]` Owner will supply revised wording before implementation.

### PART IV — SCHEDULE OF BORROWED FITTINGS (THIRD-PARTY COMPONENTS)

Per `docs/NOTICES.md` and `docs/ART-LICENSES.md`; vendor license texts and notices must be bundled or reconciled against the final archive before any public release, not merely listed here.

| Fitting | Version / source | What is used | Notice duty |
|---|---|---|---|
| **Unity Editor and Windows Player** | Unity 6000.7.1f1 | Runtime, shaders, built-in `LegacyRuntime.ttf` font, Mono and Windows runtime libraries emitted by the Windows standalone build; installed Editor and URP Blank project template settings. | Unity terms apply; see acknowledgement below. Reconcile vendor notices in final archive. |
| **Unity packages** | URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0, Test Framework 1.9.0, plus transitives in `Packages/packages-lock.json` | Packages used by the project; no package source or cache vendored. | Check resolved package LICENSE and Third Party Notices for code included in the player. |
| **Mono runtime and managed libraries** | Emitted with the Unity Windows standalone build | Runtime and managed assemblies in the build. | Verify and carry each redistributed notice. |
| **Optional Windows speech bridge** | `tools/VeyrSpeech.cpp` → locally built `VeyrSpeech.dll` with installed Visual C++ and Windows SDK | Asks Windows for installed English voices (David, Hazel, Zira, George, Susan, Mark where present) through `ISpVoice`; shapes pitch/timbre/breath in `Audio/Voice.cs`. No Microsoft voices, SAPI binaries, speech model or recordings shipped; falls back to the game's own wordless murmur. | Review Visual C++ static runtime and Windows voice terms; verify whether any runtime is required on a clean PC. |
| **Development and check tools (not shipped)** | .NET 8 BCL; Unity Test Framework; GitHub-hosted checks with `actions/checkout` pinned by commit | Pure validation and local checks. | No build artifacts, license material or runner credentials in source. |

**Everything else in the box** — writing, geometry, interface shapes and lettering, sound effects, music and score (including *The Fourteenth Bell*), and the Ministry seal — is original project work recorded in `docs/ART-LICENSES.md`. No other asset packs are selected.

### PART V — ACKNOWLEDGEMENT OF ENGINE

Unity Editor Software Terms §2.12 (last updated 16 November 2026, https://unity.com/legal/editor-terms-of-service/software): retain Unity's proprietary notices, and if the project includes credits and attributions display:

> **Department of Order was made with Unity®. Unity is a trademark or registered trademark of Unity Technologies**  
> **Copyright © 2005-2026 Unity Technologies. All rights reserved.**

*(Replace the project name and year only if the owner changes them. Check the current Unity Trademark Guidelines before publishing; confirm this wording against the terms in force at release.)*

### PART VI — SIGNATURE AND DATE

I have read the entries above and approve the credited name, the AI wording and the list of borrowed fittings.

**Signed (responsible officer):** `______________________________________`  **Date:** `________________`

**Witness (the office has none; it has forms):** `______________________________________`

---

## Decisions Humza must make before this goes into the game

1. **Name and studio:** fill Part I's two blanks with the exact credited name and whether a studio/trading name should appear. No guessed personal name or email will be used.
2. **AI wording:** approve, shorten or rewrite Part III — including which tools are named (Codex, Claude, OpenCode, Antigravity/other) and the plain-English sentence.
3. **Wording scope:** confirm the project title and year for the Unity acknowledgement; final credits must match `docs/NOTICES.md` and fit at 120% text and both resolutions when implemented.
4. **Implementation:** after approval, replace `flow.veyr-its-people` with the approved form and make the credits reachable from the title menu and after an ending (scrolling or paged, skippable). Not implemented in this draft.
