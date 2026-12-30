# D88 | Old tickets, second pass

30 December 2026 · [D88](https://projects.humza.website/issues/PRJ-2634) · follows [D97](D97-TICKET-EVIDENCE.md).

## What was run

`tools/Veyr.ps1` on one Windows laptop, one job at a time.

| Revision | Passed |
|---|---|
| `587e340` | EditMode (80), Build, Hands 720 and 1080, Mishaps 1080, Soak 1080 and 720, Package |
| `b3655f9` | Build, Review 720 and 1080, PlayMode (34), Package, Review 720 from the unpacked ZIP |

The two revisions differ only in `Gameplay/Review.cs`, which runs only during checks. The first group was not repeated on `b3655f9`.

Failures on the way: PlayMode on `587e340` and one scene build crashed because Windows ran out of memory. Both passed when run again. Review failed on three earlier revisions because the new old-save check was wrong. No game code was changed to make it pass.

Package `DepartmentOfOrder-0.8.2-b3655f9fb1-win64.zip`, SHA-256 `9225F220C4BDFCE7B99AAF56433DA52DF752D7C9667C26E6F54DB530E08A3921`.
Program SHA-256 `20A4C90FFC52B5768F1D4FA556BECDA40AED7F593B5D15BCDBC70002F95A2362`. This is Unity's launcher with our icon, so it is the same for every build. The ZIP hash identifies the build.

## What it settled

- **D31, old saves.** Four genuine saves from older builds, cut at day 9, were played to an ending: Consolidation, Betrayal, Collapse, Consolidation. Each kept its old rules, read back from the disk and left the original file unchanged. This passed three times. Days 1 to 8 were not replayed by hand.
- **D07, scene rebuild.** Two builds from code matched each other and the committed files: 394 files identical, and 7 scenes identical apart from Unity's object numbers.
- **D12, walkers.** `Tests/PlayMode/Crowd.cs` already proves they allocate nothing in all five areas. D97 missed it.
- **D26, authoring.** The writer trial and the guard for impossible ranks came in PR 102.

## What it added, without closing a ticket

- **Smoothness.** The two soaks recorded no frame over 16.7 ms in 41,910 patrol frames, worst 13.1 ms. The 334 ms pause of the run before did not return. Its cause is not proven.
- **Launch.** 30 starts in a row worked, slowest 3.0 s. The rare "Fatal error" box did not appear. Capping the game's memory made it close or stall, but never showed that box, so its cause is still unknown.
- **Network.** 359 samples while the game was open found no connection. This is not a test with the internet off.
- **D37, city views.** Six stills showed no placeholder text or objects running into each other. Some signs are cut off at the screen edge on arrival in Iron Ring and Lantern Ward. Stills cannot show flicker, so D37 stays open.
