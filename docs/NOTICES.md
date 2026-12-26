# Notice checklist for an internal build

Reconcile this worksheet with the actual shipped file list before owner review. Keep vendor license text and copyright lines intact. The owner has reserved the distribution decision. The internal ZIP is for local testing.

| Component | Version source | Location to inspect | Status |
| --- | --- | --- | --- |
| Unity Windows Player, runtime shaders and built-in font | ProjectSettings/ProjectVersion.txt | Installed Editor and emitted player files | Owner review required |
| Mono runtime and managed libraries | Actual emitted assembly list | MonoBleedingEdge and Managed | Verify each redistributed notice |
| Unity packages | Packages/packages-lock.json | Resolved package LICENSE and Third Party Notices files | Filter by code included in player |
| Project writing, models and synthesis | Git source revision in source.txt | Docket, Editor, Audio and scenes | Original work recorded in ART-LICENSES |
| Optional Windows speech bridge | Source revision and build toolchain | tools/VeyrSpeech.cpp and tools/BuildSpeech.ps1 | Review Visual C++ static runtime and Windows use terms. No speech models or recordings included. |
| Other components | Exact binary manifest | Reconcile additions with the local archive | No other asset packs selected |

For each entry record exact component, version, copyright holder, original source, modifications, license file, required notice, intended distribution channel, person reviewing and review date. Do not include license activation information, machine or account identifiers or private logs. Approval of an internal build does not authorize distribution.
