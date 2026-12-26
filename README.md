<p align="center">
  <img src="docs/media/department-of-order.svg" width="100%" alt="Department of Order — Ten Shifts in Veyr. An illustrated Ministry of Civic Continuity poster in gold, slate and mint." />
</p>

<h1 align="center">Department of Order</h1>

<p align="center"><strong>Clock in. File the impossible. Decide who gets to sign the last page.</strong></p>

<p align="center">
  <a href="docs/PLAY.md"><img alt="Development status: Campaign prototype" src="https://img.shields.io/badge/STATUS-CAMPAIGN%20PROTOTYPE-d8ae70?style=flat-square&labelColor=162a35"></a>
  <a href="docs/WINDOWS-SETUP.md"><img alt="Unity 6000.7.1f1" src="https://img.shields.io/badge/UNITY-6000.7.1f1-8fcdb5?style=flat-square&labelColor=162a35"></a>
  <a href="docs/PLAY.md"><img alt="Windows x64" src="https://img.shields.io/badge/PLATFORM-WINDOWS%20x64-98aeb6?style=flat-square&labelColor=162a35"></a>
  <a href="https://github.com/Hum2a/department-of-order/actions/workflows/validate.yml"><img alt="Docket validation workflow" src="https://github.com/Hum2a/department-of-order/actions/workflows/validate.yml/badge.svg?branch=dot%2FD19-ten-shifts"></a>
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
  <img src="docs/media/ministry-exterior.jpg" alt="Actual campaign screenshot: a concrete Ministry tower, a red marquee and tram tracks in the Archive Quarter." width="100%">
  <br><i>Archive Quarter · actual 0.2.0 campaign capture</i>
</p>

### A campaign in ten shifts

| **44** authored cases | **10** shifts | **3** districts |
| :---: | :---: | :---: |
| **3** government ranks | **9** recurring written characters | **4** endings |

- **Walk to work.** Cross tram tracks, enter the monumental Ministry and make your way to your desk in a stylized 3D city.
- **File the dilemma.** Allocate scarce fictional credits, juggle rival offices and weigh the cost of approval, revision or delay. Each shift has a finite docket.
- **Climb the ranks.** Start as a Clerk, earn a Commissioner seal, and compete for the Director's chair. Choices can raise or erode your standing.
- **See the consequences.** Return to changing district presentations and read the journal, bulletin and appraisals. The campaign can end in four distinct outcomes; the details are yours to discover.

All people, places and institutions are fictional. This is narrative satire expressed through imaginary cases, bounded game variables and authored story events, not a real-world management or surveillance system.

## Inside the Ministry

These are actual non-spoiler screenshots of the local Windows campaign build, not concept mockups.

| | |
| :---: | :---: |
| <a href="docs/media/ministry-lobby.jpg"><img src="docs/media/ministry-lobby.jpg" width="100%" alt="Ministry lobby with a check-in counter, brass lamps and a red runner."></a><br>**01 — Check in** | <a href="docs/media/records-office.jpg"><img src="docs/media/records-office.jpg" width="100%" alt="Records office with mint terminal, desks, booths and view of the city."></a><br>**02 — Enter the records office** |
| <a href="docs/media/supervisor-vale.jpg"><img src="docs/media/supervisor-vale.jpg" width="100%" alt="Supervisor Irena Vale behind the Ministry counter, with an interaction prompt."></a><br>**03 — Meet your supervisor** | <a href="docs/media/desk-decision.jpg"><img src="docs/media/desk-decision.jpg" width="100%" alt="The Ceremonial Loaf case on the desk terminal with three choices and outlined consequences."></a><br>**04 — File a decision** |
| <a href="docs/media/lantern-ward.jpg"><img src="docs/media/lantern-ward.jpg" width="100%" alt="Lantern Ward, a densely built district with glowing apartment windows, pedestrians and shopfronts."></a><br>**05 — Lantern Ward** | <a href="docs/media/iron-ring.jpg"><img src="docs/media/iron-ring.jpg" width="100%" alt="Iron Ring, an industrial transit district with elevated beams and a large illuminated clock."></a><br>**06 — Iron Ring** |

<sub>Full-resolution captures: 1920 × 1080. See <a href="docs/media/README.md">image provenance</a>.</sub>

## Play locally

> [!NOTE]
> **Development preview, not a public game release.** The 0.2.0 campaign prototype can be played from an existing private Windows build or built locally with the pinned Unity Editor. No public binary is offered here.

If you have an authorized local ZIP, extract the whole archive to a writable folder and run `DepartmentOfOrder.exe`. Keep the executable and its adjacent data, Mono and runtime libraries together. Choose **New campaign** to begin. If you are working in the source repository, use the build commands below.

| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Walk | WASD | Left stick |
| Look | Mouse / arrows | Right stick |
| Sprint | Left Shift | Left stick click |
| Interact / confirm | E / Enter | A |
| Journal | J | Y |
| Pause / back | Esc | B / Start |

The lobby is your first objective: sign in with Malk, take the lift, get your briefing from Vale and follow the carpet to the desk. Complete the day's cases, sign the appraisal and return to the bulletin outside. [Controls, options, first shift, save slots and recovery →](docs/PLAY.md)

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
./tools/Veyr.ps1 Package
```

Build produces `Builds/Campaign`. The review commands run the actual game in a visible window using isolated verification data, save screenshots to `Evidence-1080` or `Evidence-720`, print measurements and quit. Keep private logs in `Logs`. Package stages a **local-only** archive, excluding captures, backups and symbols; run it once per clean build revision.

After changing the generator, run `./tools/Veyr.ps1 Generate`, check the six layout hashes and review the diff. Unity may change internal object IDs. Never hand-edit generated scenes. For content changes, use the [docket inspector](docs/AUTHORING.md).

## Development record

**Implemented in the reference campaign:** authored ten-shift story, walking and interactions, three districts, rank progression, branching docket and four endings, changing city presentations, NPC dialogue and motion, local save slots, settings and original audio synthesis.

**Verified at tested source revision `dbb0c5d`:** automated player recordings completed all four ending routes at 1080p and 720p; a fresh local clone matched all six layout hashes, with 12 EditMode tests and one PlayMode test passing. The public D34 workflow checks deterministic source validation and asset metadata; Unity imports, graphics and Windows builds require separate local evidence.

**Still in development:** character detail, environment and narrative polish, physical inputs, fresh-player pacing, listening and disconnected play. There is not yet a verified natural play duration or voiced performance in this reference build. No completed release is claimed.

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
