# D62 · Credits draft — Form CR-10

> **The working version is now in `Content/Resources/Credits.json`.** The name, studio line and AI wording there still need the owner's approval. It credits `Hum2a`, the public name the game already used. No personal name or email has been guessed from Git history.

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

The officer declares that **Department of Order** is an original work of interactive fiction, comedy and paperwork. All people, places, offices, events, laws, currency and institutions in Veyr are fictional. The game was made as an original production: writing and editing; software; interface and cut-paper display; models, environments and effects; synthesis, sound design and score. No third-party art packs, sampled recordings, copied characters, stock art or generative-art images are included. The voices are original gibberish made by the game itself. Reading text is set in IBM Plex Mono, listed below.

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

> AI assistants (Claude, Codex, OpenCode and Antigravity) helped write the code and the script. The people, places, pictures, voices and music are made by code they helped write. No image or music generator, stock art, samples or bought models are used, and no AI service runs while the game is played. The owner directed the work and approved what shipped.
>
> *Corrected by Claude on 27 December 2026. The earlier draft said no AI-generated art, music or voices are shipped. That could mislead: AI assistants wrote the code that makes all three. Store forms may count that as AI-made content, so check each store's current definition before answering.*

Check one: `[ ]` Owner approves this wording as written. `[ ]` Owner will supply revised wording before implementation.

### PART IV — SCHEDULE OF BORROWED FITTINGS (THIRD-PARTY COMPONENTS)

Per `docs/NOTICES.md` and `docs/ART-LICENSES.md`; vendor license texts and notices must be bundled or reconciled against the final archive before any public release, not merely listed here.

| Fitting | Version / source | What is used | Notice duty |
|---|---|---|---|
| **Unity Editor and Windows Player** | Unity 6000.7.1f1 | Runtime, shaders, Mono and Windows runtime libraries emitted by the Windows standalone build; installed Editor and URP Blank project template settings. | Unity terms apply; see acknowledgement below. Reconcile vendor notices in final archive. |
| **Unity packages** | URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0, Test Framework 1.9.0, plus transitives in `Packages/packages-lock.json` | Packages used by the project; no package source or cache vendored. | Check resolved package LICENSE and Third Party Notices for code included in the player. |
| **Mono runtime and managed libraries** | Emitted with the Unity Windows standalone build | Runtime and managed assemblies in the build. | Verify and carry each redistributed notice. |
| **IBM Plex Mono** | Regular and Bold, IBM, SIL Open Font License 1.1 | All reading text. | Keep the copyright and licence with every copy: `docs/IBM-PLEX-LICENSE.txt` goes into the package. |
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
4. **Implementation:** built on `claude/D62-credits`. The form opens from the title menu and after an ending. Approving the wording, or changing `Credits.json`, is all that is left.
