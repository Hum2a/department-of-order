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
| Four endings in full, 54 to 62 s each | 66 to 229 ms, once each | 1 each |
| The same endings skipped from cut to cut | 49 to 93 ms, once each | 1 each |

The one long frame in each ending is its set being built, before the scene starts to move. Every later frame was under 16.7 ms. 720p gave the same result.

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

Peak private memory is **not lower**. The packaged build from before this work (`443c3e0`) and the new one (`d9471ea`) ran the 1080p review in turn on the same night:

| Build | First run | Second run |
|---|---:|---:|
| Before | 1,221 MiB | 1,219 MiB |
| After | 1,215 MiB | 1,224 MiB |

The same old build measured 1,144 MiB on an earlier day, so this figure moves by about 75 MiB with the state of the PC. Only compare builds run one after the other. Within one earlier comparison the seven new characters added 23 MiB (1,119 to 1,142).

The review is the heaviest run: it opens everything and takes hundreds of pictures. The playing test peaked at 883 MiB with sound, and the 12-minute walk at 885 MiB. All shapes in the busiest street come to 17 MiB and full-screen picture layers to about 144 MiB. Most of the rest is reserved by Unity and the graphics driver. Nothing large was found that could go without the player seeing it.

## The full Windows check

Run on `d9471ea`: every step finished and no faults were listed. That covers the editor and play tests, review, hands-on run and long walk at 1080p and 720p, the package and the unpacked review. The later commits add only the endings timing test and this page.

| | Peak at 1080p | Peak at 720p |
|---|---:|---:|
| Review | 1,212 MiB | 798 MiB |
| Hands-on run | 1,149 MiB | 753 MiB |
| Long walk, 21,000 frames | 885 MiB, no slow frames | 715 MiB, one of 17.2 ms |

**Not explained.** In the 1080p review only, endings skipped quickly show single frames of up to about 145 ms at some cuts. The old build does the same (up to 147 ms). The endings timed on their own do not, in full or skipped, so a player is not expected to see them.

## What the store page can honestly say

- **Tested:** Windows 11, Ryzen 7 5800H, 14 GB of usable memory. RTX 3070 Laptop at Medium 1080p; built-in Radeon at Low 1080p or Medium 720p.
- **Suggested minimum, not tested:** Windows 10 or 11, 64-bit, a four-core processor, 8 GB of memory, graphics with DirectX 11 comparable to the built-in Radeon of a Ryzen 5000 laptop, 200 MB of storage.
- No older processor, 8 GB PC, Intel graphics or Windows 10 PC has been tried. The Radeon test still had a fast processor beside it. Try one real weaker PC before printing a minimum.

## How to repeat it

```powershell
./tools/Veyr.ps1 Probe -Height 1080 -Sound
./tools/Veyr.ps1 Probe -Height 1080 -Looks -Gpu 1:Radeon
./tools/Veyr.ps1 Probe -Height 1080 -Pauses
./tools/Veyr.ps1 Probe -Height 1080 -Endings -Sound
```

`Probe` walks every area, opens the pages, runs the desk jobs and plays ten days twice. `-Looks` compares picture settings. `-Pauses` repeats the desk jobs with and without the frame limit. `-Endings` plays all four endings in full, then skipped. `-Gpu` takes a chip number and part of its name, and the run fails if it lands on another chip.
