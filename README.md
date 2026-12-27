<p align="center">
  <img src="docs/media/department-of-order.svg" width="100%" alt="Department of Order — Ten Shifts in Veyr. An illustrated Ministry of Civic Continuity poster in gold, slate and mint." />
</p>

<h1 align="center">Department of Order</h1>

<p align="center"><strong>Clock in. File the impossible. Decide who gets to sign the last page.</strong></p>

<p align="center">
  <a href="docs/PLAY.md"><img alt="Development status: Campaign prototype" src="https://img.shields.io/badge/STATUS-CAMPAIGN%20PROTOTYPE-d8ae70?style=flat-square&labelColor=162a35"></a>
  <a href="docs/WINDOWS-SETUP.md"><img alt="Unity 6000.7.1f1" src="https://img.shields.io/badge/UNITY-6000.7.1f1-8fcdb5?style=flat-square&labelColor=162a35"></a>
  <a href="docs/PLAY.md"><img alt="Windows x64" src="https://img.shields.io/badge/PLATFORM-WINDOWS%20x64-98aeb6?style=flat-square&labelColor=162a35"></a>
  <a href="https://github.com/Hum2a/department-of-order/actions/workflows/validate.yml"><img alt="Docket validation workflow" src="https://github.com/Hum2a/department-of-order/actions/workflows/validate.yml/badge.svg?branch=main"></a>
</p>

<p align="center">
  <a href="#the-city-awaits">The game</a> ·
  <a href="#inside-the-ministry">Screenshots</a> ·
  <a href="#play-locally">Play</a> ·
  <a href="#build-and-check">Build</a> ·
  <a href="#development-record">Development</a>
</p>

---

## The city awaits

**Ten Shifts in Veyr** is a first-person bureaucratic black comedy and institutional horror game in development. You have inherited a warm chair and a stranger's unfinished career. Director Sable wants a jubilee. Transit wants power for the night line. Supervisor Irena Vale has room for one name on her succession list.

Three offices want three incompatible things. Walk the Ministry, read the fine print, bargain with rivals, stamp a decision, and see what happens outside when the paperwork catches up with the city. Advancement is the goal. Maintaining the fiction of order is the problem.

<p align="center">
  <img src="docs/media/ministry-exterior.jpg" alt="Actual campaign screenshot: the Ministry tower, its red banner and a bulletin board in the Archive Quarter." width="100%">
  <br><i>Archive Quarter · actual 0.2.0 campaign capture</i>
</p>

### A campaign in ten shifts

| **44** authored cases | **10** shifts | **3** districts |
| :---: | :---: | :---: |
| **3** government ranks | **9** recurring written characters | **4** endings |

- **Walk to work.** Cross tram tracks, enter the monumental Ministry and make your way to your desk in a stylized 3D city.
- **File the dilemma.** Allocate scarce fictional credits, juggle rival offices and weigh the cost of approval, revision or delay. Each shift has a finite docket.
- **Climb the ranks.** Start as a Clerk, earn a Commissioner seal, and compete for the Director's chair. Choices can raise or erode your standing.
- **See the consequences.** Return to changing district presentations and read the journal, bulletin and appraisals. Each morning’s lead case can make the evening paper. Your record determines which of four endings you see.

All people, places and institutions are fictional. The satire plays out through imaginary cases, bounded statistics and authored stories.

## Inside the Ministry

These non-spoiler screenshots come from the earlier 0.2.0 Windows build. Switchboard added a working clock, an in-tray that empties as you file, and a changing newspaper.

| | |
| :---: | :---: |
| <a href="docs/media/ministry-lobby.jpg"><img src="docs/media/ministry-lobby.jpg" width="100%" alt="Ministry lobby with a check-in counter, brass lamps and a red runner."></a><br>**01 — Check in** | <a href="docs/media/records-office.jpg"><img src="docs/media/records-office.jpg" width="100%" alt="Records office with mint terminal, desks, booths and view of the city."></a><br>**02 — Enter the records office** |
| <a href="docs/media/supervisor-vale.jpg"><img src="docs/media/supervisor-vale.jpg" width="100%" alt="Supervisor Irena Vale behind the Ministry counter, with an interaction prompt."></a><br>**03 — Meet your supervisor** | <a href="docs/media/desk-decision.jpg"><img src="docs/media/desk-decision.jpg" width="100%" alt="The Ceremonial Loaf case on the desk terminal with three choices and outlined consequences."></a><br>**04 — File a decision** |
| <a href="docs/media/lantern-ward.jpg"><img src="docs/media/lantern-ward.jpg" width="100%" alt="Lantern Ward, a densely built district with glowing apartment windows, pedestrians and shopfronts."></a><br>**05 — Lantern Ward** | <a href="docs/media/iron-ring.jpg"><img src="docs/media/iron-ring.jpg" width="100%" alt="Iron Ring, an industrial transit district with elevated beams and a large illuminated clock."></a><br>**06 — Iron Ring** |

<sub>Full-resolution captures: 1920 × 1080. See <a href="docs/media/README.md">image provenance</a>.</sub>

## Play locally

> [!NOTE]
> **Private development preview.** The 0.8.1 Public Hours campaign can be played from an existing private Windows build or built locally with the pinned Unity Editor. No public binary is offered here.

If you have an authorized local ZIP, extract the whole archive to a writable folder and run `DepartmentOfOrder.exe`. Keep the executable and its adjacent data, Mono and runtime libraries together. Choose **New campaign** to begin. If you are working in the source repository, use the build commands below.

| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Walk | WASD | Left stick |
| Look | Mouse / arrows | Right stick |
| Sprint | Left Shift | Left stick click |
| Interact / confirm | E / Enter | A |
| Journal / brief | J | Y |
| Skip an intercom line | Tab | X |
| Pause / back | Esc | B / Start |

Sign in with Malk in the lobby, take the lift, get your briefing from Vale and follow the carpet to the desk. Complete the day's cases, sign the appraisal and return to the bulletin outside. From day two, take a staff shortcut or walk the usual route. Open the journal and read Vale’s confidential brief for the cabinet’s rules. The last case carries an offer from a rival office. Check what you owe before counting on the rebate. [Controls, options, first shift, save slots and recovery →](docs/PLAY.md)

## Build and check

**Windows x64 · Unity 6000.7.1f1 · URP · Mono · PowerShell · .NET 8**

The Unity project lives at the repository root. Use an existing licensed Editor installation and close the Editor before batch commands. Follow the [Windows setup guide](docs/WINDOWS-SETUP.md) for environment and license requirements.

```powershell
./tools/Veyr.ps1 Check
./tools/Veyr.ps1 EditMode
./tools/Veyr.ps1 PlayMode
./tools/Veyr.ps1 Build
./tools/Veyr.ps1 Review -Height 1080
./tools/Veyr.ps1 Review -Height 720
./tools/Veyr.ps1 Hands -Height 720
./tools/Veyr.ps1 Soak -Height 720
./tools/Veyr.ps1 Package
./tools/Veyr.ps1 ExtractReview -Height 720
```

Build produces `Builds/CarbonCopy`. With the existing Visual C++ x64 toolchain and Windows SDK, it also compiles the optional local speech bridge. Without them the build still works: dialogue becomes a wordless murmur and the captions carry the words. Review runs the real player privately in batch mode with D3D11, muted audio and a separate verification ledger. The game renders its camera and UI into an offscreen texture, reports timings and saves PNGs and replay ledgers inside Evidence-1080 or Evidence-720. This checks scene rendering and game logic. Window presentation, human pacing, physical devices and listening need a separate review. Keep private logs in Logs. Hands plays the first day with a virtual mouse and walking keys, then only a virtual keyboard, then only a virtual controller, at the largest text size. Soak goes round the finished city for a few minutes and fails if memory piles up. Package stages the local archive only, excluding captures, backups and symbols. Use the package command once per clean build revision. ExtractReview unpacks that archive into an unused local folder, compares every file to the stage and runs the same synthetic route checks from the extracted copy. Keep the staging folder unchanged.

After changing the generator, run `./tools/Veyr.ps1 Generate`, check the six layout hashes and review the diff. Unity may change internal object IDs. Never hand-edit generated scenes. For content changes, use the [docket inspector](docs/AUTHORING.md).

## Development record

**Switchboard** adds daily street encounters, rival offers, ledger receipts, thirty possible headlines and fifty short intercom cues. The optional bridge uses three English Windows voices when available. Each line has a matching caption and can be muted or skipped. No speech model or recording ships with the game.

**Confidential Brief** adds nine keyboard bindings, individual warnings about your standing, a journal page with Vale's terms for promotion and a lamp for street interviews. It keeps separate local files so Switchboard stays playable.

**Overtime** gives every speaker a moving face, a picture call and a separate voice, stages the opening, mornings, evenings and endings, and adds a skippable post-sorting rush to each shift. [What was checked and what still needs a person →](docs/OVERTIME.md)

**Petty Power** makes the Ministry comically spiteful: ten public improvements that make life worse, and a docket full of small, vain reasons. [What was checked and what still needs a person](docs/PETTY-POWER.md).

**Petty Streets** builds each of those improvements where people have to live with it, from a kiosk for laughter permits to a roped-off Sunday. [What was checked and what still needs a person](docs/PETTY-STREETS.md).

**Carbon Copy** adds a live broadcast to censor, which takes turns with the tube, a hidden story in ten carbon sheets, and pedestrians who give way. [What was checked and what still needs a person →](docs/CARBON-COPY.md)

**Switchboard checks** reached all four endings from shift one at 1080p and 720p. A clean extraction matched all 213 packaged files and repeated the four runs at 720p. [Windows measurements and limits](docs/SWITCHBOARD.md) · [Review kit](docs/REVIEW-KIT.md). The public workflow checks deterministic source validation and asset metadata. Unity imports, graphics and Windows builds require separate local checks.

**Human review remains open** for physical controls, first impressions, character motion, listening, natural play duration and disconnected play.

The original Day One and [Counterfoil](docs/COUNTERFOIL.md) builds are preserved as independent checkpoints. [Current acceptance evidence →](docs/ACCEPTANCE.md)

### The Ministry archive

| Design and experience | Development and verification |
| --- | --- |
| [Game design](docs/GAME-DESIGN.md) · [Art direction](docs/ART-DIRECTION.md) | [Technical design](docs/TECHNICAL-DESIGN.md) · [Setup](docs/WINDOWS-SETUP.md) |
| [Play guide](docs/PLAY.md) · [Content authoring](docs/AUTHORING.md) | [Quality criteria](docs/QUALITY-BAR.md) · [Day One evidence](docs/VERIFICATION.md) |
| [Roadmap](docs/ROADMAP.md) · [Backlog](planning/backlog.json) | [Acceptance](docs/ACCEPTANCE.md) · [Projects mapping](planning/projects-ticket-map.json) |
| [Asset origins](docs/ART-LICENSES.md) · [Notice checklist](docs/NOTICES.md) | [Agent agreement](AGENTS.md) · [Implementation brief](docs/ASTRA-BRIEF.md) |

Projects is the canonical ticket board. GitHub holds source and draft review. Keep local builds private, use the existing local license, and never use the workstation as a public runner. The owner has not selected a public source license or authorized game redistribution.

---

<p align="center"><strong>MINISTRY OF CIVIC CONTINUITY</strong><br><sub>All orders must be filed. All consequences will be recorded.</sub></p>
