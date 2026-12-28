# Store readiness — Department of Order

**Information only. Checked 2026-12-27 against the public official pages linked below. No accounts, payments, uploads, store pages or releases were created; no legal advice is given and rules change, so re-read each page before submission.** This is the D62 Part 1 store list from `docs/PLAY.md` version 0.8.2 and the current repository contents.

## The game as it stands today

- Windows x64 first-person comedy/horror game, single-player, offline, English only; Unity 6000.7.1f1; ten shifts, 76 cards, 175 choices, three desk activities, three districts, four endings.
- Version `0.8.2`; window title `Department of Order`; company in project settings `Veyr Works` (the public credit name is still undecided — see `docs/reviews/D62-CREDITS.md`).
- Saves are local under `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\PublicHours`; no account, telemetry, network calls or in-game purchases. Optional speech uses installed Windows English voices or a wordless murmur; no voices are bundled.
- No store integration (no Steamworks SDK, achievements, cloud, overlay, trading cards or leaderboards). No public build, installer, store art, trailer, EULA, privacy page, support address or price has been prepared. The current private ZIP is not a store package.
- AI assistance: AI coding/writing/testing tools helped make the game (candidate wording in `docs/reviews/D62-CREDITS.md`); all shipped art, models, text, music, sound and code are in the repository; no AI-generated images, music or voices and no live AI service at runtime.

## 1. Steam (Valve / Steamworks)

Official pages: [Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding) · [Steam Direct Fee](https://partner.steamgames.com/doc/gettingstarted/appfee) · [Content Survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey) · [Review Process](https://partner.steamgames.com/doc/store/review_process) · [Coming Soon](https://partner.steamgames.com/doc/store/coming_soon) · [Store Graphical Assets](https://partner.steamgames.com/doc/store/assets/standard) · [Graphical Asset Rules](https://partner.steamgames.com/doc/store/assets/rules)

| Requirement | Current official rule | Status / next action |
|---|---|---|
| Steamworks account and paperwork | Create a Steamworks partner account, complete onboarding, tax and bank details, identity/company documents; rules and guidelines apply to all content. | Not started. Humza must own the account and accept the Steam Distribution Agreement. |
| Steam Direct Fee | **$100 USD (or equivalent) per new app**, non-refundable, recoupable from payments after the product reaches **$1,000.00 Adjusted Gross Revenue** on Steam Store or in-app purchases. Taxes may apply. | Budget decision for Humza; no payment made. |
| Store page | Title, short/long description, developer/publisher names, support contact, system requirements, languages (at least one interface language), tags, controller support wizard if applicable, graphical assets. Only features and languages that actually work in the build. | Copy, support contact, current screenshots and store art are not ready. Existing screenshots in `docs/media/` are older captures and some descriptions are outdated. |
| Required store images | Header capsule **920×430**; Small capsule **462×174** (smaller sizes generated); Main capsule **1232×706**; Vertical capsule **748×896**; at least **5 screenshots**, minimum **1920×1080**, 16:9, real gameplay; optional Page Background **1438×810**. At least one trailer, and the first/gameplay trailer must show real gameplay. | None of the Steam capsules or trailer exist yet. Hidden/legacy images do not meet these sizes. |
| Capsule content rules | Base capsules may contain **only game artwork, the game name and an official subtitle** — no review scores, awards, discount text, calls to action or other marketing text. All capsule art/logo must be readable and PG-13 appropriate. Library capsules have separate logo/hero rules. | Apply to future capsule art; no store capsule made yet. |
| Coming Soon timing | A Coming Soon page is optional before release; new products must have one up for **at least 2 weeks** before release. Submit for review at least **7 business days** before wanting the page live. | Not scheduled. Requires completed store checklist and Valve approval. |
| Content Survey | Required before store page/building review: General Content (generates regional ratings), Mature Content, and **Generative AI Content**. | Must be completed honestly. See AI row below. |
| AI disclosure (Steam) | Third survey section covers generative AI in development/product that creates content shipped to players (**Pre-Generated**) or created while running (**Live-Generated**). Pre-generated output is reviewed like all other content; live-generated needs guardrail detail. The survey is about shipped content, not merely using AI tools in the editor. | The game has **no live AI service at runtime**; shipped writing/code were AI-assisted. Whether/how to describe pre-generated content and the exact wording is Humza's decision. Disclose truthfully in the survey; keep `docs/reviews/D62-CREDITS.md` wording consistent. |
| Review build checklist | At least one depot and build on the default branch; store page complete and priced; Steam reviews the build through the Steam client; play it via Steam for at least 5 minutes; Common Redistributables selected if needed; install directory set; store and dev-comp packages match; platform matches store page; tags/languages/achievements/cloud only if implemented; working quit; no review prompts or obtrusive ads. | No Steam depot/package exists. Need a SteamPipe build of the final version, a clean-PC test, and a decision on redistributables (especially if `VeyrSpeech.dll` needs a Visual C++ runtime; test on a clean PC). |
| Store/legal disclosures | Disclose any EULA, third-party account (none), third-party DRM/anti-cheat (none) and required notices; bundles need required vendor notices. | EULA, privacy notice and third-party notices bundle are not finalised; `docs/NOTICES.md` is an internal worksheet only. |

## 2. itch.io

Official pages: [Creator getting started](https://itch.io/docs/creators/getting-started) · [Content creator quality guidelines](https://itch.io/docs/creators/quality-guidelines)

| Requirement | Current official rule | Status / next action |
|---|---|---|
| Account and project page | Free itch.io account and project page; choose visibility private, public restricted, or public; only choose platforms actually tested/working. | Not created. Upload only the Windows x64 ZIP after a clean test. |
| Cover and screenshots | Cover image aspect ratio **315:250** (minimum **315×250**, larger **630×500** recommended); **3–5 screenshots** recommended; accurate metadata and tags; only select Windows if only Windows runs. | Need a current cover image, 3–5 real screenshots, accurate short/long description, tags and support/contact details. |
| Uploads and pricing | Typical release is **one .zip per platform**; direct upload or agreed service; a project needs at least one upload to be purchased; payments/seller settings needed for paid or pay-what-you-want pages. | No page or uploads. Decide free vs paid / pay-what-you-want, price, refund/support wording, and who owns the seller account/tax details. |
| Quality guidelines | No misleading content, impersonation, unrelated tags, excessive AI-generated content, malware/adware, obtrusive ads/third-party logins, or excessive sale manipulation; only use assets with permission/credit. | Keep store copy, screenshots and credits accurate; no ads or logins in the game. |
| AI disclosure (itch.io) | Use the **AI Disclosure** section on the project edit page if the project contains materials produced by generative AI. Genuine traditional algorithms (pathfinding, procedural levels, dynamic music) do not need disclosure. Projects indicating generative AI appear on the **AI Assisted** browse page. itch.io says disclosure is strictly enforced for asset/soundtrack/physical/comic/book pages and failure to tag may cause delisting. | AI tools assisted with code, writing and testing; the owner must decide the disclosure answer and wording. No AI-generated images/audio/voices are in the build, and no live AI runs. Do not tick AI disclosure carelessly in either direction; record the decision. |
| Code signing / SmartScreen | itch.io distributes the file you upload; it does not provide an Authenticode certificate. Windows will treat an unsigned download as unknown reputation. | See section 3. Warn testers about SmartScreen and publish a SHA-256. |

## 3. Code signing and the Windows unsigned-app warning

Official pages: [SmartScreen reputation for Windows app developers](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation) · [Code signing options for Windows app developers](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options) (both updated in 2026)

- **Unsigned or self-signed:** Microsoft says SmartScreen shows **“Windows protected your PC”** and the user must choose **Run anyway** before an unsigned file runs; enterprise policy can block continuation. On Windows 11, **Smart App Control** can block unsigned executables unless they have positive reputation, even outside browser downloads. Self-signed certificates behave like unsigned for the public.
- **Signed is not instantly trusted:** New signed files can still show an “unrecognized app” warning until reputation builds from the same publisher identity and download history. EV certificates **no longer bypass SmartScreen** (behavior removed in 2024); paying the EV premium solely for SmartScreen is not justified by Microsoft's page. Reputation has no guaranteed timeline; Microsoft says there is no consumer manual submission mechanism.
- **Signing options and 2026 costs from Microsoft's page:** Azure Artifact Signing (formerly Trusted Signing) about **$9.99/month**, recommended for non-Store distribution; available to organizations in USA/Canada/EU/UK and individual developers in USA/Canada only, with Microsoft identity validation. OV certificates typically **$150–300/year** (hardware/HSM requirement since June 2023). EV certificates **$400+/year**; keep only if already held or required for enterprise procurement. Microsoft Store MSIX is re-signed by Microsoft and avoids SmartScreen, but is a different distribution route and is not planned here.
- **Sign every release with a consistent identity**, sign the final executable/installer after packaging, and do not modify signed files. Do not let an AI agent create, export or commit release certificates/signing credentials; keep them in a secure build store.
- **Department of Order status:** unsigned private ZIP only; no certificate, signing account or paid service exists. Whether to buy code signing before a public release is Humza's decision. Until then, publish the SHA-256 with any build, use the host guide's SmartScreen wording, and expect warnings on another PC. Distributing only through Steam or itch does not by itself make an unsigned executable trusted by Windows.

## 4. Minimum release checklist (not yet met)

| Item | Status on 2026-12-27 |
|---|---|
| Icon approved and set for program/window; real Explorer/taskbar captures | **Draft only** — see `docs/reviews/D62-ICON.md`; game untouched. |
| Opening/splash decision (Unity logo removal allowed by installed Editor licence; our ≤4 s skippable stamped opening) | **Terms checked; owner/Editor licence confirmation pending** — see `docs/reviews/D62-UNITY-SPLASH-TERMS.md`; game untouched. |
| Credits: approved credited name/studio, accurate AI wording, third-party notices, reachable from title and ending, readable at 120% | **Draft form with blanks** — see `docs/reviews/D62-CREDITS.md`; game untouched. |
| Clean build/package tested on a second PC, offline launch, SHA-256, version/source id | Private local process exists; no public store build yet. |
| Five real first-time playtests (D63 Part 2/3) and follow-up fixes | **Not started**; kit only in draft PR. |
| Store copy, 5+ current 1080p screenshots, required capsules, real gameplay trailer | **Not made.** |
| System requirements | **Measured on one PC only** — see `docs/reviews/D86-SPEED.md` for tested figures and an untested suggested minimum. Try a real weaker PC first. |
| EULA/privacy/support contact and bundled third-party licence texts | **Not finalised**; reconcile `docs/NOTICES.md` and `docs/ART-LICENSES.md` with the shipped archive. |
| Price, taxes/payout, refund/support process, age/content survey, AI survey answers | **Decision needed from Humza.** |
| Code signing / SmartScreen plan | **Decision needed**; unsigned warnings expected otherwise. |
| Store account/onboarding (Steam or itch.io) | **None created** per this task. Humza owns accounts and payments. |

## Sources checked (all public official pages, 2026-12-27)

- Steamworks: [onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding), [Steam Direct Fee](https://partner.steamgames.com/doc/gettingstarted/appfee), [Content Survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey), [Review Process](https://partner.steamgames.com/doc/store/review_process), [Coming Soon](https://partner.steamgames.com/doc/store/coming_soon), [Store Graphical Assets](https://partner.steamgames.com/doc/store/assets/standard), [Graphical Asset Rules](https://partner.steamgames.com/doc/store/assets/rules).
- itch.io: [Getting started](https://itch.io/docs/creators/getting-started), [Quality guidelines](https://itch.io/docs/creators/quality-guidelines).
- Microsoft Learn: [SmartScreen reputation](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation), [Code signing options](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options).
- D62 companion notes: [icon](reviews/D62-ICON.md), [credits](reviews/D62-CREDITS.md), [Unity splash/logo terms](reviews/D62-UNITY-SPLASH-TERMS.md).
