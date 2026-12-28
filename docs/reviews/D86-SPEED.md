# Speed and memory (D86)

Measured 28 December 2026 on the reference laptop: Ryzen 7 5800H, about 14 GB of usable memory, GeForce RTX 3070 Laptop. The same laptop's built-in Radeon graphics stood in for a weaker PC. All runs are the real Windows build drawing offscreen, so they do not include the monitor or Windows' own display work.

A frame has to take 16.7 ms or less for a steady 60 a second. The game limits itself to 120, which is 8.3 ms.

## What was wrong and what changed

| Fault | Evidence | Change |
|---|---|---|
| Waits of 21 to 34 ms as words ended | In the broadcast job they fell at the same moments on both chips, with the frame limit on or off, and with no extra work being done | A finished sound is kept for half a second before it is unloaded. Unloading it at once made the game wait for the sound mixer. The same nine runs on the RTX went from up to 5 slow frames each to none |
| The first case page took 22 to 37 ms to open | 46 million processor cycles the first time, 4 million the next | Page drawings are unpacked at start-up. The first opening now takes 16.6 ms |
| Low quality was hardly lighter than Medium | See the Radeon table | Low now uses one shadow layer instead of four and leaves out corner shading |
| Two full-screen picture copies nobody read | No shader or material in the game uses them | Turned off. Frames on the Radeon are about 5 to 9% quicker. Peak memory did not measurably fall |

## Reference PC, Medium, 1080p, sound on

| Where | Longest frame | Frames over 16.7 ms |
|---|---:|---:|
| Five walkable areas, two rounds of 12 s each, day ten | 10.1 ms | 0 |
| Ten different pages, three of them opened twice | 16.6 ms | 0 |
| Three desk jobs, 8 s each | 11.5 ms | 0 |

- Start-up: 2.3 to 2.4 s from launch to the first frame of the run in most 1080p runs. One launch took 8.2 s and was not explained.
- Moving between areas: 0.03 to 0.10 s of loading. The longest single frame, 252 ms, came on the first arrival of a run. Later ones were 65 ms or less. The game shows its loading card then.
- Ten days played twice in one sitting: 885 MiB private after the first and 872 MiB after the second. It does not climb.

## A weaker PC: built-in Radeon, 1080p, as fast as it can go

| Busiest street | Mean | Slowest 1% start at |
|---|---:|---:|
| Medium before | 14.9 ms | 27.5 ms |
| Medium now | 13.5 ms | 24.2 ms |
| Low before | 9.0 ms | 15.5 ms |
| Low now | 4.9 ms | 10.2 ms |

At 720p, Medium averages 7.5 ms there with the slowest 1% starting at 12.9 ms.

The "Low now" row was measured with the same settings switched on by the test, before they were built into Low.

**Known limit.** On this chip there is one pause of about 0.05 to 0.25 s, roughly a second after an area first appears. The RTX does not show it and the game does no extra work at that moment. The graphics driver is the likely cause, but that is not proved.

## Memory

Peak private memory for the full 1080p review was 1,119 MiB before the seven new characters and 1,142 MiB with them. All shapes in the busiest street come to 17 MiB and full-screen picture layers to about 144 MiB. Most of the rest is reserved by Unity and the graphics driver. The final figures for this change are in the check below.

## What the store page can honestly say

- **Tested:** Windows 11, Ryzen 7 5800H, 14 GB of usable memory. RTX 3070 Laptop at Medium 1080p; built-in Radeon at Low 1080p or Medium 720p.
- **Suggested minimum, not tested:** Windows 10 or 11, 64-bit, a four-core processor, 8 GB of memory, graphics with DirectX 11 comparable to the built-in Radeon of a Ryzen 5000 laptop, 200 MB of storage.
- No older processor, 8 GB PC, Intel graphics or Windows 10 PC has been tried. The Radeon test still had a fast processor beside it. Try one real weaker PC before printing a minimum.

## How to repeat it

```powershell
./tools/Veyr.ps1 Probe -Height 1080 -Sound
./tools/Veyr.ps1 Probe -Height 1080 -Looks -Gpu 1:Radeon
./tools/Veyr.ps1 Probe -Height 1080 -Pauses
```

`Probe` walks every area, opens the pages, runs the desk jobs and plays ten days twice. `-Looks` compares picture settings. `-Pauses` repeats the desk jobs with and without the frame limit. `-Gpu` takes a chip number and part of its name, and the run fails if it lands on another chip.
