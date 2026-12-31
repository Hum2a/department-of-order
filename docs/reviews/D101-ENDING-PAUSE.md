# D101: the pause when an ending is skipped

The 1080p playthrough reported single frames of 70 to 156 ms while the check pressed its way through an ending. The cause was in the
check, not in the game. A player's copy does not have this pause, and nothing in the endings was changed.

## Cause

The checks draw off-screen and never show a frame. A window hands every finished frame to the graphics driver as it is shown. Off-screen,
nothing did, so the driver saved its work up and then did it in one go while the game waited. In each slow frame the game's own thread was
nearly idle and one thread of the graphics driver was busy for as long as the pause.

## How it was shown

The same 1080p playthrough, with nothing photographed (`Review -Height 1080 -Extra '-veyTrace -veyBlind'`). A wait is a frame over 22 ms
in which the driver was the busiest thread.

| How it was drawn | Waits on the driver | Longest |
|---|---|---|
| Off-screen, as before | 27 | 149 ms |
| Off-screen, each frame handed over | 0 | - |
| Real window, no frame limit (`-Window`) | 1, not in an ending | 25 ms |
| Real window, at the screen's own rate | 1, not in an ending | 36 ms |

Two other explanations were tested and dropped. Memory collection: none happened in the slow frames. The check's own photographs: they hid
the pause, because taking one makes the driver catch up. Without them it was worse.

## Fix

`Session` hands each off-screen frame over with `GL.Flush()`. It runs only in the checks.

## After

Commit ec9b1ce. In both playthroughs no ending frame was over 16.7 ms. The longest in the skipped endings was 7.9 ms at 1080p, where it had
been 107 to 156 ms, and 5.6 ms at 720p. The full Windows check passed: Build, Review at 720 and 1080, Streets 1080, Hands 1080,
Mishaps 1080 (0 faults), EditMode 80, PlayMode 37, Package and ExtractReview 720.

## Left

- The first frame of an ending still takes about 50 to 115 ms while its scene is built. The screen is covered at that moment.
- One PC and one graphics card (NVIDIA). Other cards have not been tried.

## New ways to look

`-Extra -veyTrace` names the busiest threads in every slow frame of Review or Soak. `-Window` plays Review in a real window.
`Probe -Extra -veySkips` presses through all four endings on their own.
