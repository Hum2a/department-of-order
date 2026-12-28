# Third-party notices | Internal inventory

Every file in the Windows player belongs to one row below. The counts come from the package built at `b464067` and add up to all 215 player files. `node tools/check-notices.js <folder>` fails if a new file appears without a row.

The exact licence texts ship in the package's `Third-Party-Notices` folder. [`tools/collect-notices.js`](../tools/collect-notices.js) gathers all 21 from the pinned Unity install or the publisher, checks each against the hash in [`tools/notices.json`](../tools/notices.json), and writes a plain index. The texts are not committed here. This page is an inventory, not legal advice.

| Shipped files | Count | Owner and terms | Text in the package |
|---|---|---|---|
| `UnityPlayer.dll`, `UnityCrashHandler64.exe`, `lib_burst_generated.dll`, `UnityEngine.dll`, `UnityEngine.*.dll`, `unity default resources`, `unity_builtin_extra` | 96 | Unity runtime, [Editor Software Terms](https://unity.com/legal/editor-terms-of-service/software) | `Unity-Player-Windows-Mono-6000.7.1f1.pdf`, Unity's own list for this exact player |
| `Unity.InputSystem.dll`, `Unity.InputSystem.ForUI.dll`, `Unity.Burst.dll`, `Unity.Collections*.dll`, `Unity.TextMeshPro.dll`, `Unity.RenderPipelines.*.dll` and the other `Unity.*.dll` packages | 24 | Unity Companion License 1.4. Burst's compiled parts use Unity's Terms of Service. | `Unity-Companion-License-1.4.txt` and one `com.unity.*` folder per package |
| `MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll`, `MonoPosixHelper.dll`, `MonoBleedingEdge/etc/mono/**` | 20 | Mono, MIT and similar. Boehm GC, its own permissive terms. | `Mono-LICENSE.txt`, `Boehm-GC-README.md` |
| `mscorlib.dll`, `netstandard.dll`, `Mono.Security.dll`, most `System*.dll` | 25 | Mono class libraries, MIT. This includes `System.Buffers.dll`, `System.Memory.dll`, `System.Numerics.Vectors.dll` and `System.Threading.Tasks.Extensions.dll`, which name Mono's authors, not Microsoft. | `Mono-LICENSE.txt` |
| `Microsoft.Bcl.AsyncInterfaces.dll`, `System.Collections.Immutable.dll`, `System.IO.Pipelines.dll`, `System.Reflection.Metadata.dll`, `System.Text.Encodings.Web.dll`, `System.Text.Json.dll` (all 10.0.8), `System.Runtime.CompilerServices.Unsafe.dll` (6.1.2) | 7 | Microsoft .NET, MIT | `DotNet-LICENSE.txt`, `DotNet-THIRD-PARTY-NOTICES.txt` |
| `D3D12/D3D12Core.dll` (1.619.5) | 1 | Microsoft. Sources disagree, see decision 1. | `Microsoft-Direct3D-D3D12-1.619.5.txt` |
| `dstorage.dll`, `dstoragecore.dll` (1.3.0) | 2 | Microsoft. Sources disagree, see decision 1. | `Microsoft-DirectStorage-1.3.0.txt` |
| `concrt140.dll`, `msvcp140.dll`, `msvcp140_*.dll`, `vcruntime140.dll`, `vcruntime140_*.dll` (14.51) | 9 | Microsoft Visual C++ runtime, see decision 2 | None. Listed here on purpose. |
| `DepartmentOfOrder.exe`, `Veyr.*.dll`, game data, `source.txt` | 31 | This project | `ART-LICENSES.md` |
| IBM Plex Mono Regular and Bold | embedded | SIL Open Font License 1.1, unmodified | `IBM-Plex-LICENSE.txt` |

## Decisions Left for Humza

These need the owner or a qualified adviser. [The D51 review](reviews/D51-RIGHTS.md) has the evidence for each.

1. **Player terms.** Unity lists Direct3D 12 and DirectStorage as MIT. Microsoft's own pages for the same versions ask for player terms that protect Microsoft at least as much as theirs. Meeting the stricter reading means shipping short player terms.
2. **Visual C++ files.** Microsoft allows licensed Visual Studio users to ship them. Confirm that covers you.
3. **Licence for this repository.** None is granted today, which keeps all rights with the owner.
