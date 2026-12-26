# Department of Order

**The Vacant Chair** is a playable Windows x64 first shift set in the Archive Quarter of Veyr. Walk from the tram stop to the Ministry of Civic Continuity, take Venn's vacant desk, rule on eight files and see what your signature bought the city.

This branch is the internal [Counterfoil 0.1.1 checkpoint](docs/COUNTERFOIL.md). The player builds to Builds/Counterfoil. The campaign, promotion ladder, two additional districts and release work remain gated by [D44](docs/VERIFICATION.md). No public build is provided.

## Play locally

Open the versioned folder under `Builds` and run `DepartmentOfOrder.exe`, or extract its sibling ZIP first. A standalone copy runs without the Editor. Use WASD to walk, mouse or arrow keys to look, E to use, Enter to confirm, J to read the ledger and Esc to pause. See [controls, saves and recovery](docs/PLAY.md).

## Build locally

Use the existing licensed Unity 6000.7.1f1 installation, Windows x64 Mono and PowerShell. The repository root is the Unity project. Open `Assets/DepartmentOfOrder/Generated/Boot.unity` in the Editor or run the following commands from the repository root with the Editor closed.

```powershell
./tools/Veyr.ps1 Check
./tools/Veyr.ps1 Preflight
./tools/Veyr.ps1 EditMode
./tools/Veyr.ps1 PlayMode
./tools/Veyr.ps1 Build
./tools/Veyr.ps1 Review -Height 1080
./tools/Veyr.ps1 Review -Height 720
./tools/Veyr.ps1 Package
```

The committed scenes are ready to build. Run `./tools/Veyr.ps1 Generate` after changing the generator. It recreates only the named generated assets. Unity may reserialize scene file IDs. Check the geometry hashes and review the diff before committing. The package command expects a clean source revision and the play and rights notes. A review opens an actual game window, captures the screen from within the player, uses its own verification data and quits.

- [Windows setup](docs/WINDOWS-SETUP.md) · [Verified results and open work](docs/VERIFICATION.md) · [Asset origins](docs/ART-LICENSES.md)
- [Game design](docs/GAME-DESIGN.md) · [Architecture](docs/TECHNICAL-DESIGN.md) · [Art direction](docs/ART-DIRECTION.md) · [Quality criteria](docs/QUALITY-BAR.md)
- [Roadmap](docs/ROADMAP.md) · [Backlog](planning/backlog.json) · [Projects mapping](planning/projects-ticket-map.json) · [Agent agreement](AGENTS.md) · [Original implementation brief](docs/ASTRA-BRIEF.md)

Projects is canonical. GitHub holds source and review. The owner has not granted distribution rights. No merges, public releases, purchased services or personal CI runners.
