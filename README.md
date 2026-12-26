# Department of Order

**Ten Shifts in Veyr** is a private Windows x64 Unity campaign prototype. Inherit a stranger's chair, play the three offices against one another, and decide who signs the last page. The campaign contains 44 cases in ten shifts, three district exteriors, three ranks and four endings.

This is a separate development branch. D44 remains open for physical input, fresh-player pacing, listening and disconnected play. No release or merge is authorized. The original Day One and [Counterfoil](docs/COUNTERFOIL.md) builds have their own checkpoints.

## Play locally

Extract the entire local ZIP and run DepartmentOfOrder.exe. Use WASD to walk, mouse or arrows to look, E to interact, Enter to confirm, J to read the ledger and Esc to pause. Finish your first eight cases, sign the appraisal and walk back to the bulletin outside. The following nine shifts have four cases each. See [controls, slots and recovery](docs/PLAY.md).

## Build and check

The Unity project is the repository root. Use the existing licensed Unity 6000.7.1f1 installation with Windows x64 Mono, PowerShell and .NET 8. The generated Boot scene is under Assets/DepartmentOfOrder/Generated. With the Editor closed, run the following from the repository root.

```powershell
./tools/Veyr.ps1 Check
./tools/Veyr.ps1 EditMode
./tools/Veyr.ps1 PlayMode
./tools/Veyr.ps1 Build
./tools/Veyr.ps1 Review -Height 1080
./tools/Veyr.ps1 Review -Height 720
./tools/Veyr.ps1 Package
```

Build produces Builds/Campaign. Reviews run the actual game in a visible window using isolated verification data, print measurements, save screenshots inside Evidence-1080 or Evidence-720 and quit. Keep private logs in Logs. Package stages the local archive only, excluding captures, backups and symbols. Use the package command once per clean build revision.

After changing the generator run `./tools/Veyr.ps1 Generate`. Unity may assign new internal object IDs. Check the six layout hashes and review the diff. Never hand-edit generated scenes. For writing changes use [the docket inspector](docs/AUTHORING.md).

- [Setup](docs/WINDOWS-SETUP.md) · [Day One evidence](docs/VERIFICATION.md) · [Asset origins](docs/ART-LICENSES.md) · [Notice checklist](docs/NOTICES.md)
- [Design](docs/GAME-DESIGN.md) · [Architecture](docs/TECHNICAL-DESIGN.md) · [Art](docs/ART-DIRECTION.md) · [Quality criteria](docs/QUALITY-BAR.md)
- [Roadmap](docs/ROADMAP.md) · [Backlog](planning/backlog.json) · [Projects mapping](planning/projects-ticket-map.json) · [Agent agreement](AGENTS.md) · [Implementation brief](docs/ASTRA-BRIEF.md)

Projects is canonical. GitHub holds source and draft review. Keep builds private, use the existing local license, and never use the workstation as a public runner.
