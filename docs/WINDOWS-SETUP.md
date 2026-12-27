# Windows workstation

## Playing a local build

Use Windows 10/11 x64 and a DirectX-capable discrete GPU. The measured configuration was a Ryzen 7 5800H with an RTX 3070 Laptop GPU, 8018 MB graphics memory and 14188 MB system memory reported by Unity. This is one tested configuration. Minimum supported hardware has not been established. Keep about 250 MB free for the ZIP, extracted runtime and saves. See [play and recovery](PLAY.md).

## Building

This repository pins **6000.7.1f1 (d6f3d73be958)**. The planning target was 6.3 LTS. The already-installed 6.7 Editor successfully imported, tested and produced a working Windows x64 Mono build. No additional Editor or platform download was needed. The standalone target uses URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0 and Unity Test Framework 1.9.0. Keep both package files and ProjectSettings under version control.

1. Have an eligible seat active in Unity Hub. Never commit activation files or include account or license output in public logs. The launcher never signs in, accepts terms or installs an Editor.
2. Use the normal Hub location under Program Files, or pass the path to Unity.exe with `-EditorPath`. Windows standalone Mono must be present. Git, PowerShell and the .NET 8 SDK are required for the documented source workflow. No backend, Blender or AI runtime is needed.
3. Leave room for the initial import and caches. The launcher enforces 5 GB free for an existing installation. Reserve more for a new installation. The original preflight had about 55 GiB free.
4. Follow the commands in [README](../README.md). Check validates the version, installed player, writable output, disk and dependency lock and exercises the pure core. Preflight builds the small verification scene and requires the player to log frame 60. Only a real import and build establish that Unity can run here.
5. Editor commands run one at a time under a local mutex and refuse an open project lock. Keep projects in disjoint worktrees for any separately authorized parallel work. Assign one owner to the generated scenes. Do not edit the generated YAML by hand. Keep integration changes in a branch. No auto-merge or public distribution.
6. The optional local speech bridge uses existing x64 Visual C++ build tools and Windows SDK. Without them the build still works: dialogue becomes a wordless murmur and the captions carry the words. No system voice, recording, SDK or compiler is copied into the archive. A system without a matching English voice gets the same murmur and captions. `./tools/Veyr.ps1 Voiceless` checks a copy of the build with a damaged bridge and then with none.
7. Inspect private Logs locally. Only the filtered summaries, results and sanitized hardware class belong in a PR. The public action uses a read-only hosted Ubuntu runner, no Unity installation, no uploaded build and no license.

## Troubleshooting

A path or version mismatch fails before launch. Use the pinned patch. If licensing fails, resolve it in Hub using the owner's eligible account. Review uses a hidden D3D11 player and explicitly renders its camera into a texture for evidence. If captures are blank, check the private player log for the GPU, render dimensions and DOO FINISH. A blank file is a failed visual check. Use a new extraction directory for each package check. Compare SHA-256 before opening.
