# The score

D56 / PRJ-2619. Fifteen pieces and six short stings, all original, all written in code. Claude, an AI assistant, wrote it under Humza's direction. Nothing is sampled, downloaded or made by a music service. Humza heard the theme, title and tube sketches on 27 December 2026 and approved the direction. **Nobody has listened to the other pieces yet, and no agent can hear any of it.**

## Where it lives

| File | Holds |
| --- | --- |
| `Audio/Band.cs` | The instruments: reeds, brass, strings, bars, electric piano, whistle, and the office percussion |
| `Audio/Score.cs` | The Ministry theme, the title and the tube |
| `Audio/Repertoire.cs` | Everything else, plus the list of cues with their levels |
| `Audio/Conductor.cs` | Chooses, starts, fades and puts away |
| `Gameplay/Music.cs` | Tells the conductor what is happening |

A tune is a line of text: `"D5:.75 E5:.25 r:1"` is a note, a shorter note and a rest, in beats. `!` is an accent and `+` joins notes into a chord.

## The book

| Cue | Style | Length | Plays | What changes it |
| --- | --- | --- | --- | --- |
| title | Strutting march with typewriters | 89 s | Title and opening scene | |
| archive | Slow waltz, organ and wire | 94 s | Archive Quarter, third-copy scene | |
| lantern | Market beguine, wood and pipe | 91 s | Lantern Ward | |
| iron | Seven-eight stomp, girders and low brass | 98 s | Iron Ring | |
| office | After-hours electric piano | 101 s | Every Ministry floor | |
| lift | Lift music | 17 s | The lift | |
| tube | Runaway bass | 25 s | Sorting | Runs of 3 and 8, then a filling tube |
| air | Radio dance band, twelve-bar blues | 33 s | Broadcast | Runs of 2 and 5, then lit complaint lines |
| window | Tango for squeezebox and stamp | 31 s | Complaints | One and three refusals, then two mistakes |
| sable | Vain gavotte | 39 s | When the Director speaks, for at least 14 s | |
| Ascension | Anthem that goes up a key | 42 s | That ending | |
| Consolidation | Machine music | 36 s | That ending | |
| Betrayal | One trumpet, one bass | 38 s | That ending | |
| Collapse | Musical box running down | 37 s | That ending | |
| credits | Fast polka | 70 s | Credits | |

Stings: promotion, demotion, morning, evening, perfect duty, disaster. A change of rank replaces the morning sting.

## How it behaves

- A page of one second is written on a low-priority thread and handed to Unity. Music begins once four seconds are ready. Each part keeps only the next eight seconds, on a reel that goes round, so a tune is written as it plays. Keeping whole tunes took 69 MiB. Writing them costs 5 to 25 thousandths of a second for each second of sound on the reference PC, measured outside Unity.
- Layers join and leave on a bar line. A change of place fades over about a bar.
- Streets and the office resume at the start of the phrase where they were left. Duties and endings start from the top.
- Speech, stamps, klaxons and stings push the music down and it comes back by itself. Pausing lowers it.
- The Score setting still controls all of it.

## Hear it or change it

```
dotnet run -c Release --project tools/ScoreLab -- <folder outside the repository>
```

This writes a WAV for every cue and measures length, level, peaks, loop joins and time taken. It exits with an error if a cue is off its level or clicks. The gain it prints goes in that cue's line in `Repertoire.cs`.

## Evidence

Windows build 1584078, Unity 6000.7.1f1, 27 December 2026.

- 72 EditMode and 23 PlayMode tests passed. Four endings, the hands run, both walking tests and the extracted package finished.
- The music held at most 43 MiB.
- The walking tests had one frame over 16.7 ms in 20,988 at 720 and one in 20,985 at 1080.
- Memory was compared by running the earlier build (128eda6) and the build with this score (18b9e50) in turn, twice each, through the full review at 1080. Peak private memory was 1,093 and 1,091 MiB before, 1,119 and 1,060 MiB after. That is no real rise.
- No agent can hear the result. Whether it sounds good is for Humza to decide.
