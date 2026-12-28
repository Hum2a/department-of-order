# D51 · History, privacy and rights review

28 December 2026, against `main` at `3584e35` and the package built at `b464067`. Ticket [PRJ-2606](https://projects.humza.website/issues/PRJ-2606). Not legal advice.

## Public history

A fresh mirror held 216 refs, including every pull request, and 423 commits. Every stored version of every file was read: 3,547 versions, 163 MB. Only locations were recorded.

| Looked for | Found |
|---|---|
| Private keys, GitHub, AWS, Google, OpenAI and Slack keys, signed tokens, passwords in links or code, Unity serials and licence files | None |
| Email addresses in files | One made-up `example.com` address in `Validation/PlayLogChecks.cs` |
| Windows user folders | One old version of `README.md`. Not in current files. |
| Fonts, audio, video and programs ever added | IBM Plex Mono Regular and Bold only |

A planted fake token and a fake password were both caught by the same scan. Pattern scans can miss a secret with no recognisable shape. History was not rewritten.

## Built game

- **Fixed.** Each of the six `Veyr.*.dll` files held the full build path, including the Windows user name. [`tools/private-paths.js`](../../tools/private-paths.js) now shortens it after every build, and packaging stops if any private folder path remains.
- **Fixed.** The package carried the internal inventory with its open decisions. It now carries `Third-Party-Notices` instead.
- **Checked.** The build at `85712a7` packaged with all texts. Its extracted copy matched by hash and passed the 720p review.
- Copies already handed to anybody still hold the old paths.

## What only Humza can settle

| Question | Evidence | Simplest answer |
|---|---|---|
| Player terms for Direct3D 12 and DirectStorage | [Unity's notice](https://unity.com/releases/editor/whats-new/6000.7.1f1) says MIT. Microsoft's [Direct3D](https://www.nuget.org/packages/Microsoft.Direct3D.D3D12/1.619.5/License) and [DirectStorage](https://www.nuget.org/packages/Microsoft.Direct3D.DirectStorage/1.3.0/License) terms are stricter. | Ship short player terms before a public release |
| Visual C++ files | [Microsoft's list](https://learn.microsoft.com/en-us/visualstudio/releases/2026/redistribution) limits them to licensed Visual Studio users. Unity adds them to the build. | Confirm you hold and qualify for a Visual Studio licence |
| Repository licence | No licence file. Others may read the code but have no permission to reuse it. | Leave as it is |

The credits already carry the wording [Unity asks for](D62-UNITY-SPLASH-TERMS.md), so nothing is needed there.
