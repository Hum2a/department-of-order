# Gibberish voices

D55 / PRJ-2618. Humza asked for gibberish voices, because they hit better and suit a droning government.

## What changed

- Every line and broadcast is spoken in an invented official language. The caption gives the meaning.
- The same word always becomes the same sounds for a given person, so the language feels real.
- Each of the ten speakers has their own sounds, pitch, pace, melody and small habits. Oren gulps, Sable sighs, Taro hums and Veyr Radio chimes.
- The voices no longer come from Windows. They are made by the game, offline, and sound the same on every computer.
- The Windows speech library, its source, its build script and the Voiceless check are gone. Packaging stops if the old library is found.
- `tools/VoiceLab` writes a WAV for each person without opening Unity.

A recorded line could later replace a generated one in `Switchboard.Render`. No recording feature exists.

## Evidence

Player source `734ef38`, which holds fair duties, the new replies, the gibberish voices and the core guards together. They were tested as one build, not one at a time. Local package only, 40,533,765 bytes, SHA-256 `0722d8e1ffdfca4e911c1720cf82878208380bf9915afbc158b52d8630ca0234`.

| Command | Result |
| --- | --- |
| `./tools/Veyr.ps1 EditMode` / `PlayMode` | 65 passed / 19 passed |
| `./tools/Veyr.ps1 Build` | Succeeded, 0 errors |
| `./tools/Veyr.ps1 Review -Height 1080` / `720` | Finished, nothing clipped. 107 of 107 lines voiced at one level. Peak private memory 1,081.6 / 705.2 MiB |
| `./tools/Veyr.ps1 Hands -Height 1080` / `720` | Finished, nothing clipped at 120% text, no frame over 16.7 ms |
| `./tools/Veyr.ps1 Soak -Height 1080` / `720` | 3.9 minutes each. Memory -1.0 / +0.4 MiB from lap 2 to lap 7, no new shapes. At 1080p 3 of 20,900 frames were over 16.7 ms, worst 23.4 ms, while other work may have been running on the PC. None at 720p |
| `./tools/Veyr.ps1 Package` | Built |
| `./tools/Veyr.ps1 ExtractReview -Height 720` | 212 files matched and the first replay finished |
| `dotnet run --project Validation/Verify.csproj` | Exit 0 |

All input was virtual.

## Needs a person

No agent has heard these voices. They were tuned by measurement and by looking at spectrograms. Whether they are funny, clear, distinct and pleasant for an hour needs Humza's ears.
