# D62 · Front door review — stop here for Humza

Nothing in the game has been changed for D62 yet: no `ProjectSettings`, icon, splash, credits or Phrases edits. This branch holds the four review items so Humza can decide before implementation.

## 1. Icon

![D62 icon contact sheet](D62-icon/contact-sheet.png)

- One-minute look: red stamp tile, dark ink rim, cream Ministry seal (concentric squares), drawn in code by `tools/IconLab/IconLab.ps1`; PNGs at 16, 20, 24, 32, 40, 48, 64, 128, 256 plus a nine-entry Windows `.ico`.
- Files and small-size review: [`D62-ICON.md`](D62-ICON.md) and [`D62-icon/`](D62-icon/).
- Checked on the contact sheet at actual 16/32/48 on light and dark strips and enlarged, plus the 256 master. Not yet tested in Explorer/taskbar of a built exe.
- **Decision:** approve this mark (or ask for changes) before it is set in `ProjectSettings` and captured from a real build.

## 2. Credits — funny government form, real names blank

- Draft: [`D62-CREDITS.md`](D62-CREDITS.md) — Form CR-10, Statement of Works, Assistance and Borrowed Fittings.
- Clear blanks: **Name of Responsible Officer** and **Studio or trading name** in Part I. No name or email has been guessed from Git history.
- Real information kept clear: AI tools that helped with code, writing and testing are listed in Part III with a draft plain-English disclosure; third-party components from `docs/NOTICES.md` are listed in Part IV; Unity's required credit wording is in Part V.
- **Decision:** Humza supplies the credited name and whether a studio appears; approves, shortens or rewrites the AI wording (including whether Codex, Claude, OpenCode, Antigravity/other are named).

## 3. Unity logo terms

- Note: [`D62-UNITY-SPLASH-TERMS.md`](D62-UNITY-SPLASH-TERMS.md).
- Finding: current official Unity 6 documentation says **Show Splash Screen** and **Show Unity Logo** can be disabled; current Editor Software Terms (16 Nov 2026) require the Unity credit wording in section 2.12 if credits/attributions are shown. The old "Personal cannot disable" pages are older-version manuals.
- Not confirmed: the actual installed Editor licence/activation is private and was not inspected; Humza must confirm the two toggles are editable in Project Settings > Player > Splash Image under the licence used to build. Current project settings still have splash and logo on and no custom logos.
- **Decision:** confirm licence/Editor allows removal; then use the dark background plus our own ≤4 s stamped opening (any key skips) and keep the required Unity credit. If not allowed, keep Unity's splash and fit our short opening after it.

## 4. Store readiness

- Draft: [`../STORE-READINESS.md`](../STORE-READINESS.md), checked against current official Steamworks, itch.io and Microsoft Learn pages (2026-12-27).
- Covers Steam Direct fee ($100 per app, recoupable after $1,000 Adjusted Gross Revenue), Steam content survey incl. generative-AI pre-generated/live-generated disclosure, store assets sizes and coming-soon/review timing, itch.io page/cover/AI disclosure rules, code signing options and costs, and SmartScreen/Smart App Control warnings for unsigned builds.
- **Decision:** whether to pursue Steam, itch.io or both; who owns accounts/payments; AI disclosures; and whether to buy signing later. No accounts, payments or uploads were made.

## Stop point

No Unity run, no build, no game change. After Humza answers the name/AI wording questions and approves the icon and opening approach, the next change can implement them in `ProjectSettings`, the boot/opening sequence, and the title/ending credits.
