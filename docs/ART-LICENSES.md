# Asset and dependency register

The owner has not granted distribution or selected a public source license. No game release, upload, store submission or redistribution of Editor components is authorized by this build.

| Material | Origin and scope |
| --- | --- |
| Case text, bureau names, scenes, seal and signage | Original project work. Fictional characters and institutions. Authored in Content/Resources/Docket.json and the in-project generator. |
| Buildings, desk objects, commuters and weather | Original parameterized meshes, material colours, noise texture, animation and particle setup. No third-party pack or external model. |
| Interface | Original panels, seal, stamp and display alphabet, drawn as shapes in UI/Letterpress.cs, UI/Cutout.cs and UI/Lettering.cs. No font, image or shape from another work. Reading text is IBM Plex Mono. |
| Reading typeface | IBM Plex Mono Regular and Bold, unmodified. Copyright 2017 IBM Corp., Reserved Font Name "Plex". SIL Open Font License 1.1, which allows bundling and redistribution with the licence included. From github.com/IBM/plex at commit 8b06138d4db20ddf4436d25717e9e6fe0be7ed7f, downloaded 27 December 2026 with Humza's approval. [Licence](IBM-PLEX-LICENSE.txt). SHA-256: Regular 7c6fbddca4b700be918f5f6183d9bd4464fa427fe435f0b480d77fe2bb8c5a43, Bold 74e5eedcfa4596497d34e19023cabdabd3a8c852b903007a5654a59591a72ffb. |
| Sound | Original runtime synthesis in Audio/Foley.cs. Filtered rain, air handling, boots, stamp, key and lift bell. No sampled recordings, cloned voices, licensed songs or generative audio services. |
| Score | Original music, written as notes in Audio/Score.cs and Audio/Repertoire.cs and played by instruments worked out in Audio/Band.cs. The notes and instruments were written as code by Claude, an AI assistant, under Humza's direction. No samples, loops, sound libraries, quoted tunes or music-generation service. Stores that ask about AI-assisted content need this answer. See [the score](SCORE.md). |
| Dialogue | Original captions and performance settings in Content/Resources/Lines.json. Every voice is original synthesis in Audio/Gibberish.cs and Audio/Voice.cs: an invented language built from pulses, resonances and noise, with its own sounds, pitch and habits for each character. No recordings, system voices, speech models, AI voices, network services or performer imitation. |
| D54 character studies and first pair | Original vector paths in docs/media/d54-cuts.svg. Vale and Malk are hand-specified cross-sections, folded polygons, shaped enamel colours and movable ink surfaces in Editor/CutPaper.cs, CharacterHeads.cs, CounterUniforms.cs and World/Expression.cs. Poses in World/CounterAct.cs drive the existing Citizen gait. Unity URP Lit with a shared in-project palette. No imported models, image synthesis, motion libraries or textures from other works. |
| Editor / runtime | Unity 6000.7.1f1, installed URP Blank project template settings, Unity runtime, built-in LegacyRuntime.ttf, shaders, Mono and Windows runtime libraries delivered by the Windows standalone build process. These remain subject to their respective vendor terms. |
| Packages | Unity URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0, Test Framework 1.9.0 and transitive dependencies. See Packages/manifest.json and packages-lock.json. No package source or package cache is vendored. |
| Verification | .NET 8 BCL and Unity Test Framework. Hosted checks use actions/checkout pinned by commit. No build artifacts, license material or runner credentials in source. |

## Before any redistribution

Review eligibility, seat terms and the specific Unity Editor and runtime licenses with the owner. Audit the final binaries, font, Mono, runtime dependencies and redistributed package notices against the installed distribution and package LICENSE.md and Third Party Notices.md. Record each component, version, source, right granted, required notice, modifications and reviewer. Bundle required notices before any public release. This register is an internal provenance record, not a completed legal review.
