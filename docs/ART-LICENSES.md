# Asset and dependency register

The owner has not granted distribution or selected a public source license. No game release, upload, store submission or redistribution of Editor components is authorized by this build.

| Material | Origin and scope |
| --- | --- |
| Case text, bureau names, scenes, seal and signage | Original project work. Fictional characters and institutions. Authored in Content/Resources/Docket.json and the in-project generator. |
| Buildings, desk objects, commuters and weather | Original parameterized meshes, material colours, noise texture, animation and particle setup. No third-party pack or external model. |
| Interface | Original panels, seal, stamp and display alphabet, drawn as shapes in UI/Letterpress.cs, UI/Cutout.cs and UI/Lettering.cs. No font, image or shape from another work. Plain text still uses the built-in LegacyRuntime.ttf. |
| Sound | Original runtime synthesis in Audio/Foley.cs. Filtered rain, air handling, boots, stamp, key and lift bell. No sampled recordings, cloned voices, licensed songs or generative audio services. The Fourteenth Bell in Audio/Resonance.cs is an original 36-second procedural instrumental loop with separate wire and porcelain layers. Additional effects cover paper, the switchboard, gates, tram resonance, firepot air and a foundry press. Original chapter and outcome variations use the same authored layers. The tube rush percussion, chimes, klaxon and seal impact, and the broadcast bleep and telephone bell, are original synthesis in the same file set. Speakers in a broadcast use the same invented language as the dialogue. |
| Score | Original music, written as notes in Audio/Score.cs and Audio/Repertoire.cs and played by instruments worked out in Audio/Band.cs. No samples, loops, sound libraries, quoted tunes or AI-generated music. See [the score](SCORE.md). |
| Dialogue | Original captions and performance settings in Content/Resources/Lines.json. Every voice is original synthesis in Audio/Gibberish.cs and Audio/Voice.cs: an invented language built from pulses, resonances and noise, with its own sounds, pitch and habits for each character. No recordings, system voices, speech models, AI voices, network services or performer imitation. |
| Editor / runtime | Unity 6000.7.1f1, installed URP Blank project template settings, Unity runtime, built-in LegacyRuntime.ttf, shaders, Mono and Windows runtime libraries delivered by the Windows standalone build process. These remain subject to their respective vendor terms. |
| Packages | Unity URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0, Test Framework 1.9.0 and transitive dependencies. See Packages/manifest.json and packages-lock.json. No package source or package cache is vendored. |
| Verification | .NET 8 BCL and Unity Test Framework. Hosted checks use actions/checkout pinned by commit. No build artifacts, license material or runner credentials in source. |

## Before any redistribution

Review eligibility, seat terms and the specific Unity Editor and runtime licenses with the owner. Audit the final binaries, font, Mono, runtime dependencies and redistributed package notices against the installed distribution and package LICENSE.md and Third Party Notices.md. Record each component, version, source, right granted, required notice, modifications and reviewer. Bundle required notices before any public release. This register is an internal provenance record, not a completed legal review.
