# The streets while you walk (D37, D38, D54, D58)

Checked on 31 December 2026 in the Windows build, at 1280 x 720, with `tools/Veyr.ps1 Streets -Height 720`.
The command is new. It walks the real streets and exits with an error when anything below fails.

## What was wrong, and is fixed

| Fault | Fix |
| --- | --- |
| The arrival spot was so close that signs were cut off by the screen edge on every one of the ten mornings (78 cuts over the run). | The clerk arrives 3 m further back in the Archive Quarter and 1.25 m back in the other two wards. No sign moved. |
| Two people in the Archive Quarter who stand in for Malk and Vale woke at the middle of the square. The walking one marched into the Ministry door. | They wake in place and take over the walk they were given. |
| The pavement walkers passed through the feet of the lamp posts. | Their line runs between the lamp posts and the bulletin board. The left one starts beyond the day's visitor. |
| In two endings a walker passed through somebody standing in the ending's own group. | That walker has gone home by then. |
| Three pairs of shapes shared a face and flickered: the glazed autograph hoarding, Nima's soup urn and the foundry wheel. | One of each pair is slightly deeper or shallower. |

The scene files were edited only at those values. A complete rebuild from code gives the same scenes apart from
Unity's own object numbers.

## Results after the fixes

**Signs on arrival.** 57 morning views (ten days, with the day's own objects and with every consequence that can stand
there, at 16:9, 16:10 and 21:9) and 9 evening views. No sign that faces the clerk is cut off. Signs on the side walls run past the edge
of the screen, as walls do, and are not counted. Measured at the normal field of view (68). A narrower setting shows less.

**People.** 401 street scenes: every day, every look, every stage and answer of every consequence, the fullest streets
and all four endings. 16,417 pairs of people. Nobody ever leaves their line, so the distance between two lines is the nearest two people
can come whatever the timing. The smallest is 0.56 m between middles, against a limit of 0.55 m. No walk goes through a wall, post or board.
This measures the middle of each body. It does not measure a swinging arm or a carried umbrella.

**Flicker.** 882 views in the six places. Each is drawn again with only the depth scale changed, which moves nothing except surfaces that
share a face. None fight. The check first proves itself on two boards placed to share a face, and finds them. Nineteen views
have one 8 x 8 square that differs, all of them where two shapes cross along an edge.

A second test takes three steps of 12 mm and looks for spots that jump and jump back. At worst 1.0% of the picture does,
on railings, blinds, cables and small distant print. That is ordinary stair-stepping on thin lines. It is not removed.

## What people and pictures cost

| | Result | Limit |
| --- | --- | --- |
| Shapes of the 14 named people | 2.00 MiB | +40 MiB for all of D54 |
| Shapes of the three street families | 0.18 MiB | as above |
| Most triangles, named person | 11,624 (Malk) | 12,000 |
| Most triangles, street person | 2,438 (Porter) | 4,000 |
| Fullest street, 12 to 17 people | 1.8 to 2.3 ms a frame, longest 8.3 ms | 16.7 ms |
| Same street, nobody in it | 1.3 to 1.5 ms a frame, longest 3.0 ms | |
| All case pictures, opened | 0.31 MiB | +40 MiB for all of D58 |
| Opening a case, with its picture | 1.8 ms, most 3.7 ms, longest frame 5.4 ms | 16.7 ms |
| Opening a case, picture left out | 1.5 ms, most 2.9 ms, longest frame 2.5 ms | |

With and without were measured in turn in the same run, so the state of the PC affects both alike. All 44 cases have a picture.
The memory rows count what the people and pictures themselves hold. They leave out the picture telephone's screen. The whole-game figures
measured earlier in [D54-CAST.md](D54-CAST.md) (23.2 MiB for seven people and 6.8 MiB for the first pair) include it, and add up to 30.0 MiB.

## Not covered

- One PC. A weaker PC has not been measured.
- Whether the streets look right is for Humza to say.
