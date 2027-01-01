# Steam store page: what to type and where

Draft for Humza. Nothing here has been entered in Steamworks. Check the facts again on the final build.

## Basic info

| Field | Enter |
|---|---|
| Name | Department of Order |
| Developer | Hum2a |
| Publisher | Hum2a |
| Type | Game |
| Genres | Indie, Simulation, Casual |
| Supported systems | Windows only |
| Languages | English: interface and subtitles. No full audio, because the officials speak an invented language |
| Players | Single-player |
| Support contact | **Humza to choose.** Use an address you read and don't mind being public |
| Website | Optional |
| Legal line | © 2026 Hum2a. Made with Unity®. Unity is a trademark or registered trademark of Unity Technologies. |

## Short description

<!-- short:start -->
Spend ten shifts in Veyr signing petty decrees. Buy a longer ruler to fix a short staircase, sort the Ministry’s post and decide who gets to sleep in on Sunday. Then walk home past your handiwork.
<!-- short:end -->

## About this game

<!-- long:start -->
The reading room leaks. You could fix the roof. Or you could declare it a public bath.

You’re a clerk in Veyr, and there’s a vacancy upstairs. Spend ten shifts trading favours between three rival offices. Leave enough in the tin for the Director’s biscuits. Take the lift back down and see what your signature did to the street.

[h2]At the desk[/h2]
[list]
[*]Your files are drawn from 76 cases with 175 possible decisions. Every one moves the city’s numbers, and rarely the way you’d hope.
[*]Sort flying post by seal, cut forbidden words from a live broadcast and refuse the public with a perfectly reasonable excuse.
[/list]

[h2]On the way home[/h2]
[list]
[*]Walk three districts as each morning’s “public improvement” is built in the street. It stays there.
[*]Collect 36 petty honours and find four ways for your career to end.
[/list]

[h2]At your pace[/h2]
[list]
[*]Larger text, high contrast, reduced motion, muted voices with captions, and desk games you can slow down or switch off.
[*]No account or internet connection needed to play.
[/list]
<!-- long:end -->

## Features to tick

| Feature | Answer |
|---|---|
| Single-player | Yes |
| Steam Cloud | Only after the settings in [CLOUD.md](CLOUD.md) are entered and tested on two PCs |
| Steam Achievements | **Not yet.** The game keeps its own honours. Tick this after D112 links them to Steam. The [definitions and pictures](../achievements/UPLOAD.md) are ready |
| Controller support | Leave it off until someone has finished a shift with a real pad. Automated checks cover the pad controls, but no physical pad has been tested |
| Captions | No. All speech has subtitles, but sound effects have no captions |
| Trading cards, workshop, leaderboards, multiplayer | No |
| Third-party account, DRM, anti-cheat | None |

## Tags

Pick these in the tag wizard, most important first: Comedy, Satire, Choices Matter, Dystopian, Dark Humor, Political, Multiple Endings, Narrative, First-Person, Walking Simulator, Minigames, Stylized, Singleplayer, Story Rich, Funny, Casual, Indie, 3D.

## System requirements

**The minimum is a suggestion. No weaker PC has been tested.** Try one before publishing these.

| | Minimum | Recommended |
|---|---|---|
| Windows | 10 or 11, 64-bit | 10 or 11, 64-bit |
| Processor | Four cores, similar to a Ryzen 5 5500U | Ryzen 7 5800H or similar |
| Memory | 8 GB | 16 GB |
| Graphics | Radeon graphics built into a Ryzen 5000 laptop, on Low | GeForce RTX 3070 Laptop or similar |
| DirectX | 11 | 12 |
| Storage | 200 MB | 200 MB |

The recommended column is the one laptop we measured. A lesser graphics card will very likely do.

## Pictures

| Steam asks for | File |
|---|---|
| Header capsule 920×430 | `art/store-header-capsule.png` |
| Small capsule 462×174 | `art/store-small-capsule.png` |
| Main capsule 1232×706 | `art/store-main-capsule.png` |
| Vertical capsule 748×896 | `art/store-vertical-capsule.png` |
| Page background 1438×810 | `art/page-background.png` |
| Library capsule 600×900 | `art/library-capsule.png` |
| Library header 920×430 | `art/library-header.png` |
| Library hero 3840×1240 | `art/library-hero.png` |
| Library logo, 1280 wide | `art/library-logo.png`, placed bottom left |
| Shortcut icon 512×512 | `art/shortcut-icon.png` |
| App icon 184×184 JPG | `art/app-icon.jpg` |
| Screenshots 1920×1080 | all ten in `screenshots/`, in number order. All are suitable for all ages |

The art is drawn from the game's own characters and lettering by `node tools/StoreLab/make-store-art.js`. The screenshots come from the checked build of commit 431e07b and from the last test run just before it. Check everything with `node tools/StoreLab/check-steam.js`.

## Trailer

Steam needs at least one trailer showing gameplay. Humza approved the 49-second third cut on 30 December 2026. It shows the current game. Its [edit record](../../docs/launch/TRAILER-SCRIPT.md) lists every scene. The film is not in this repository.
