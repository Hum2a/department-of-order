# Asset and dependency register

The owner has not granted distribution or selected a public source license. No game release, upload, store submission or redistribution of Editor components is authorized by this build.

| Material | Origin and scope |
| --- | --- |
| Case text, bureau names, scenes, seal and signage | Original project work. Fictional characters and institutions. Authored in Content/Resources/Docket.json and the in-project generator. |
| Buildings, desk objects, commuters and weather | Original parameterized meshes, material colours, noise texture, animation and particle setup. No third-party pack or external model. |
| Sound | Original runtime synthesis in Audio/Foley.cs. Filtered rain, air handling, boots, stamp, key and lift bell. No sampled recordings, cloned voices, licensed songs or generative audio services. The Fourteenth Bell in Audio/Resonance.cs is an original 36-second procedural instrumental loop with separate wire and porcelain layers. Additional effects cover paper, the switchboard, gates, tram resonance, firepot air and a foundry press. Original chapter and outcome variations use the same authored layers. |
| Dialogue | Original captions and performance settings in Content/Resources/Lines.json. The optional VeyrSpeech.dll is built locally from tools/VeyrSpeech.cpp with installed Visual C++ and Windows SDK. It invokes the local SAPI voices David, Hazel and Zira where present. It uses an in-memory stream through [ISpVoice](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/ms719788%28v%3Dvs.85%29). Unity trims and filters the PCM in the running process. The package contains no Microsoft voices, speech model, extracted recordings or SAPI binaries. No network speech service or performer imitation. Missing voices leave the corresponding lines as text. |
| Editor / runtime | Unity 6000.7.1f1, installed URP Blank project template settings, Unity runtime, built-in LegacyRuntime.ttf, shaders, Mono and Windows runtime libraries delivered by the Windows standalone build process. These remain subject to their respective vendor terms. |
| Packages | Unity URP 17.7.0, Input System 6.7.0, Unity UI 2.7.0, Test Framework 1.9.0 and transitive dependencies. See Packages/manifest.json and packages-lock.json. No package source or package cache is vendored. |
| Verification | .NET 8 BCL and Unity Test Framework. Hosted checks use actions/checkout pinned by commit. No build artifacts, license material or runner credentials in source. |

## Before any redistribution

Review eligibility, seat terms and the specific Unity Editor and runtime licenses with the owner. Verify the speech bridge toolchain and static runtime terms, Windows voice usage and any distribution requirements. Audit the final binaries, font, Mono, runtime dependencies and redistributed package notices against the installed distribution and package LICENSE.md and Third Party Notices.md. Record each component, version, source, right granted, required notice, modifications and reviewer. Bundle required notices before any public release. This register is an internal provenance record, not a completed legal review.
