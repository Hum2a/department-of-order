# D54 — the people who wait (design only)

[Three black options for each crowd family, alongside the nine](media/d54-crowd-cuts.png)  
[Twelve individual paper studies](media/d54-crowd-twelve.png)

These are original two-dimensional cut-paper drawings, not 3D models, Unity captures, textures, new assets for the player or generated imagery. The nine at the top are the earlier source-study silhouettes, included unchanged for scale and contrast. No crowd geometry, scenes, prefab IDs, motion or code was touched.

## Choose

| Family | Choose | Why | What the rule costs |
|---|---|---|---|
| Porter | A: Low canopy | Short, horizontal shelter and a small bag distinguish a commuter from Sable's coat, Avra's ring and Esch's huge shoulders. Avoid a parcel wall or wheeled comical hero prop. | The public cannot shelter properly because rain covers must fit under the approved sign; leave enough headroom to see where they are walking. |
| Conductor | B: Permit check | Compact, ordinary coat, narrow bag at the hip, small paper checked at chest height. Neither the column nor the split tail competes with the cast. | The person must recheck an already valid permit or stamp because the Ministry wants another entry. |
| Reader | A: Half-open form | A small rectangle at the chest, raised only when the paperwork demands it. No massive newspaper, envelope coat or imitation of Malk's spine. | A yawn requires a form; someone reads the form instead of having a second of rest. |

## Variations

The twelve drawings show a possible four-person population per family, across four headwear, coat shapes/lengths, bags, heights/widths and muted palettes. Use a deterministic, independent selection of coat, headwear, prop and subdued colour. Share the limited materials; do not just duplicate the same outfit in a different colour. Pick without replacement within a ward, avoid adjacent identical silhouettes/props, and preserve the same person on revisits. No reuse of the nine named head art, signature props, or animated expressions.

- **Porter**: flat cap/small tote; round cap/crossbody; knit cap/tagged sack; soft brim/briefcase. All retain low umbrella but turn their permit tag or check height.
- **Conductor**: flat cap/satchel; round cap/short wide coat; knit cap/permit pocket; soft brim/scarf. Card check, move through queue, or turn stamp toward gate.
- **Reader**: flat cap/raised yawn form; round cap/book bag; knit cap/label pocket; soft brim/wrap. Form stays readable in the hand; small motions, never the scale of Voss.

Tired expressions, not caricatures of identity, poverty or disability. The joke is written in the regulation and its needless burden. Keep each gesture ordinary enough to leave the main cast's silhouettes and gestures in charge of the camera.

## Budget for a later build (targets, not measurements)

| Component | Max triangles (target) |
|---|---:|
| Head, simple eyes and cap | 800 |
| Coat/torso/cuffs | 950 |
| Both arms, hands and legs/feet | 1,050 |
| Umbrella, bag, permit or newspaper | 600 |
| Small trims and variants | 400 |
| Total target | 3,800 |
| Hard limit | 4,000 |

Use simple wedges and tapered sections rather than high subdivision, one palette shared across the three, no new texture at full character size, and existing gait/give-way logic. The legal runtime budget and clearance must be measured when modelling is approved. No new audio, text or public rules implemented.

## Evidence and hold

`./docs/media/d54-crowd-study.ps1` draws the two PNGs with PowerShell and the existing Windows System.Drawing API. First drawing invocation failed because R was a PowerShell alias; renamed the drawing functions. Second failed because GDI resolved a relative save path against the process directory; resolved the output directory. Subsequent render passes exited 0. Visually inspected both boards and corrected neck/waist connections, bag swaps and the raised form grip. No Unity, build, measurements or new dependencies. This branch is design-only. Do not model the crowd until Humza has seen and approved the seven named characters in the game.