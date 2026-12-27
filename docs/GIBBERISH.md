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

@@EVIDENCE@@

## Needs a person

No agent has heard these voices. They were tuned by measurement and by looking at spectrograms. Whether they are funny, clear, distinct and pleasant for an hour needs Humza's ears.
