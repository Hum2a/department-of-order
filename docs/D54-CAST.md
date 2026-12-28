# D54 · The people who sign

These are acting choices drawn from the 107 cues in Lines, the 76 cards and ten visits in Docket, and the incidental dialogue in Phrases at db756ed. The last seven are paper studies only.

| Clerk or caller | What they want and what they hide | Cut selected from [the sheet](media/d54-cuts.svg) |
| --- | --- | --- |
| Irena Vale | She wants the next Director to owe her the chair and hides how hard she bit the pencil when Venn slipped out of the book. | B. A nib balanced on its point, from the swept crest through the underlined shoulders to the ink skirt. She can cross out a career by lifting one brow. |
| Oren Malk | He wants a witness on every carbon and hides that he still gets the second cup out. | C. A doubled question mark, spectacles first and feet last. A fan of triplicates escapes every time he gathers himself. |
| Director Sable | He wants the whole city to hear his egg is ready and hides that he keeps the screws for the next nameplate. | A. A little head in a scallop of honours so large it needs another person to clap for him. |
| Sera Ilk | She wants tomorrow's lead before five and hides that she has kept nine fingers clean in case it needs changing. | C. A visor and a composition stick form the two jaws of a sideways measuring tool. |
| Lio Quen | He wants seven uninterrupted minutes and hides the part of his lunch that made it into first class. | B. A running split tail with one heel perpetually missing the platform. |
| Pell Avra | He wants an address and hides the return tag of the only garment he owns. | A. The ring bites a crescent of daylight out of his low side and pulls the seams down with it. |
| Nima Voss | She wants the cooks seated at the table and hides the cost of a pension counted in spoons. | C. A squat kiln with a wide planted base and one raised ladle that can call the whole room to order. |
| Rusk Veil | He wants to be paid for what goes unwritten and hides the first red mark on his last innocent sheet. | B. The sharp corner of an unopened envelope, even the cap folded down flat. |
| Taro Esch | He wants a note that means home time and hides how often he checks a finished bridge by ear. | A. A low listening head between two great shoulders with a narrow fork sticking out like an aerial. |

The thirteen strokes of a signature are optional. The nervous pause before it is compulsory.

## The two people behind the counter

Vale's pen goes through her hair. The three citations on her lapel are for keeping the citations aligned. She checks her cuff, barely acknowledges you, indicates where to sign with one gloved finger and wipes the proposition away with the other hand. For the first time in her career, an alarm gets both elbows off the desk.

Malk signs his own receipt in triplicate. One copy has found its way round to his back. He peers down to check the copy, flinches when you arrive, offers the slip, then remembers the countersignature. Alarm pulls him back between his sleeves.

The telephone and counter use the same sculpt. The eyelids cut off the irises, the brows move independently, and the existing speech level drives width, teeth and jaw opening. Reduced motion keeps the speaking poses and removes the overshoot, idle business and breathing. Their old route speeds and planted ankles are unchanged.

## Shape and expression studies

These are **software renders of the authored geometry** under a simple light. Each portrait is shown at 240 × 288 in the original image. The standing studies show the rest pose at eight angles. The game adds perspective, the telephone backing, the scene lights, a planted stance and performance. Judge the final lighting from Unity captures separately.

[Both expression rows](media/d54-study-expressions.png) · [Vale turnaround](media/d54-study-vale.png) · [Malk turnaround](media/d54-study-malk.png)

## How to check this pair

Start at the existing scenes and use **Veyr → People → Rebuild Vale and Malk only**. This writes the two original prefab paths, their component meshes and the shared ink material and swatches. The editor checks the object, transform and Citizen IDs against the existing assets. Leave the scene generator alone.

In PlayMode, run `Veyr.Tests.CounterProof`. The first counter visit uses the lobby. The second uses Records. The test frames through the game camera, samples both arms at three speech beats and checks settling with reduced motion. Its input is a synthetic speech level. The telephone test uses Boot's live tube at native resolution, followed by the same models in a standing turn. The PNGs go to `Builds/D54`. The standalone Review route adds `02-malk` alongside `05-portrait`. Check that the spectacle rims clear the pupils, Vale's eyes stay lit under her fringe, fingers clear the desk, and the paper stack stays put.

## D54 approval-pair evidence (27 December)

Player source `d12b1b5314d251138bd8044c8bf6885f8409e212`. Actual Windows standalone Review screenshots, 1920 x 1080:

| | Counter | Telephone | Standing |
| --- | --- | --- | --- |
| Irena Vale | [counter](media/d54-vale-counter.png) | [call](media/d54-vale-call.png) | [standing](media/d54-vale-standing.png) |
| Oren Malk | [counter](media/d54-malk-counter.png) | [call](media/d54-malk-call.png) | [standing](media/d54-malk-standing.png) |

The standing shots are the scripted day-ten square, with the original crowd and HUD. Malk's knees are partly behind the interaction prompt. Use the isolated in-engine turnarounds for the entire silhouettes: [Vale](media/d54-unity-vale-turn.png), [Malk](media/d54-unity-malk-turn.png), and [all 14 actual 240 x 288 phone expressions](media/d54-unity-expressions.png).

Compared with the first study: Malk's spine bows back over the ankles, neck and spectacles project forward and the knees bend; Vale's narrowed belt enhances the nib outline. All seven Vale head meshes have viewport clearance (minimum 7.1% at suspicious). Both prefabs preserve their root/transform/Citizen IDs, original meta GUIDs, and all 12 scene instance overrides; no scenes or other prefabs changed. Malk 9,860 and Vale 7,996 triangles (limits 12,000). The old route gait test sampled 2,403 planted points, worst drift 0.002 mm; 5/5 pedestrians yielded.

| Guarded command | Result |
| --- | --- |
| selective RebuildPair with 2 Unity workers | exit 0; both meshes and original links |
| CounterProof via PlayMode filter | exit 0, 2/2; 40 PNGs verified; 14 native portraits |
| `dotnet run --project Validation/Verify.csproj` | exit 0 |
| `tools/Veyr.ps1 EditMode` | exit 0, 62/62 |
| `tools/Veyr.ps1 PlayMode` | exit 0, 21/21 |
| `tools/Veyr.ps1 Build` | first attempt stalled after package registration (no output for nearly 7 min); stopped only our process, exit -1. Retry same BuildRunner.BuildWindows with explicit `-job-worker-count 2`, Windows bridge, exit 0; 108,302,414 bytes, 0 errors. Existing obsolete API warnings in Session.cs. |
| `tools/Veyr.ps1 Review -Height 720` | exit 0, all four ten-day endings, DOO FINISH, nothing clipped |
| `tools/Veyr.ps1 Review -Height 1080` | exit 0, all four ten-day endings, DOO FINISH, nothing clipped |

At 720p scripted street mean 1.98 ms / p95 2.62 ms, peak private 730.3 MiB (+17.1 against MENU-FEEL baseline); at 1080p mean 2.33 ms / p95 2.97 ms, peak private 1098.5 MiB (+6.8). These are the offscreen player Review samples on the same reference PC, not a controlled soak or human playthrough. Other agents' workloads may differ. Both are within the stated sample budgets. The first whitespace check flagged Unity-serialized empty YAML values; source checks were clean. Unity also reserialized unrelated Finish materials during PlayMode, which were restored before the clean-source build and not committed.

No full Generate. No change to dialogue, audio, other characters, crowd, or version. The shared Unity slot and next-in-line handoff have been released after the last Review. Claude will combine the branch and run the full combined checking; this is a draft only, no merge or release. The remaining seven are pending Humza's art approval.

## Ensemble, group one — Sable, Voss and Avra

The approved pair is carried from D60-typeface (`32529edf`) untouched. The rest of the cast is rebuilt in two groups, without rebuilding scenes or changing the three crowd types. These first pictures are **software renders of the authored 3D source meshes and facial surfaces**, not Unity frames. They are a checkpoint before engine verification.

[Group one bodies](media/d54-ensemble-group-one-bodies.png) · [Seven expressions each](media/d54-ensemble-group-one-expressions.png) · [60-pixel front/profile silhouette studies](media/d54-ensemble-group-one-cuts.png)

- **Sable:** a small, petulant portrait afloat in medals, a disproportionately elaborate coat, and a sash that announces his own importance. A pinched neutral expression, smug glances and a heavily drooping sulk; his idle is a decoration adjustment, greeting seeks applause, and his two talking gestures display a biscuit and ceremony.
- **Voss:** the broad, grounded kiln in a working apron, proudly wielding a ladle. Wide cheeks, stronger brows and a forceful mouth; wipe the sleeve, call the room, count and challenge with her forearms. Her apron bears the stains of doing actual work.
- **Avra:** a drooping long coat and tilted head with a ring of keys visibly pulling one hand low. Uneven eyelids and a mournful resting mouth; he handles his cuff, apologises, then folds into grief.

Source mesh checker at 885f8ea: Sable max 6,542 triangles, Voss 5,454, Avra 5,186 (all below 12,000). Offline Roslyn compilation of Core, Content, Audio, UI, World, Gameplay and Editor passed against locally available Unity references; the first source-list attempt omitted a previous worktree's unrelated mood file and was corrected. These are not any kind of Unity playtest or memory/performance measurement. Group two will follow without changing the approved pair. Antigravity is next after Claude for the single editor slot; the ensemble will only take its turn after them.

The local engine proof will selectively call RebuildGroupOne (Sable/Voss/Avra) and RebuildGroupTwo (Esch/Ilk/Quen/Veil), then EnsembleProof, EditMode, PlayMode, Build, Review and Hands at both resolutions. Compare the clean exact D60 baseline with the final candidate: 1080p street frame budget 16.7ms, seven together +25 MiB peak private memory. All final in-game pictures, identities, input/feet and real memory figures remain pending.

## Ensemble, group two — Esch, Ilk, Quen and Veil

[Front/profile bodies](media/d54-ensemble-group-two-bodies.png) · [Seven expressions each](media/d54-ensemble-group-two-expressions.png) · [60px source silhouettes](media/d54-ensemble-group-two-cuts.png) · [All nine at 60px](media/d54-ensemble-nine-cuts.png).

- **Esch:** enormous gentle shoulders, goggles, a heat-marked apron and an unmistakably forked tuning fork; he listens and then presents the note with open hands. Soft heavy lids and a wide, warm smile.
- **Ilk:** slanted compositor silhouette with visor and a measuring stick. Sideways, keen eyes; she measures the proof, chops a column and swivels the brow.
- **Quen:** the narrow split-tailed coat, spare limbs, misplaced watch and ticket punch. His eyes and hands are perpetually ahead of the departing tram; a swift salute and impatient ticket punch distinguish him.
- **Veil:** the unopened envelope. The rigid angled shoulder dog-ear and opposite lower folded corner interrupt his silhouette; a flattened paper cap, paper tucked at the hands, uncomfortably polite small smile even in alarm. He folds invisible paper rather than flails.

A source review found the old Veil outline too similar to a commuter. The reworked asymmetric fold and widened Esch fork in 8e69113 make the 60px line-up more distinct. The nine-person sheet uses the approved pair's actual in-engine standing frames converted to solid masks and the seven original software mesh silhouettes, all scaled to 60 pixels; this is not a new Unity lineup. The engine test will render true black geometry directly.

Final source-mesh estimates: Esch 5,556; Ilk 4,152; Quen 4,292; Veil 3,992 triangles (all below 12,000). All seven use their own profiles, heads, body shapes, hands and scored poses. Source compile against the installed Unity reference assemblies passed all nine C# assemblies including the new EditMode/PlayMode tests (`Builds/EnsembleSyntax.ps1`; only existing Session CS0618 warnings). `dotnet run --project Validation/Verify.csproj` exit 0. Actual engine render, prefab identity/scene override and memory measurements remain pending the agreed queue. The three crowd prefabs, mood/caption files, audio, UI, Pictures, Finale, Aftermath and Curtain are unchanged from 32529edf.

The selective engine commands are `DepartmentOfOrder.Editor.WorldBuilder.RebuildGroupOne` and `RebuildGroupTwo`. Run the corresponding EnsembleProof filters first; then generate the actual nine-person black line-up, complete the full test/build/reviews, and post actual frames. No generated assets or fresh Unity Library were copied into this worktree. No third-party assets.

## Revision after Claude directed the faces to stay unchanged (16:21)

The seven faces are unchanged (CastFace.cs byte-for-byte) at the direction of Claude; Humza has not yet approved the seven. The bodies were reshaped in 4c4c91f and the newest eligible base was merged without rebasing, 0d835192a05c9123ceb416c5546d2a0d9b6abf51 (D60-typeface, which includes the reduced-memory score and tightened text). The artwork stays original and the previous study links now show the revised body cuts; the earlier expression studies remain available.

- Sable: tiny head dwarfed by flared, near-floor coat and oversized sleeves. Minimal ankle reveal. He looks as if the uniform is doing his job.
- Voss: square, short and braced, connected shoulder sleeves, ladle high; removed the accidental face on the apron. Turned stitched apron edge.
- Esch: biggest of the city officials, small listening head between wide shoulders, broad hands and fork beside the ear. Softer weight forward.
- Avra: the ring is twice the size; the loaded shoulder and drooping coat make its weight visible.
- Ilk: forward lean and the raised rule are part of both standing and acting rather than a prop in reserve.
- Quen: torso and coat tails turn towards the door while his eyes stay; one heel held up and the other sole planted.
- Veil: overlapping flaps and the sealed edge define a creased, flat envelope-shaped coat; hands remain conspicuously still.
- Rounded, integrated shoulders follow the upper-arm joints. Hems use clean stitched edges. Each new character gets a different resting leg stance and the same route/foot solver interface. Pair and crowd keep their old code path.

[Revised group one](media/d54-ensemble-group-one-bodies.png) / [revised group two](media/d54-ensemble-group-two-bodies.png) / [blind 60px lineup](media/d54-ensemble-nine-blind.png) / [answer key](media/d54-ensemble-nine-cuts.png). The two independent readers identified all nine without the labels, including the now-distinct Voss and Esch. These are source-study renders, not newly captured in-game images. The earlier approved pair images are reused in the study only; the final ensemble test renders all nine as black geometry.

Source-extracted maximum triangle estimates: Sable 6,898; Voss 5,494; Avra 5,558; Esch 5,616; Ilk 4,652; Quen 4,664; Veil 4,284. Extracted leg solver simulation: 400 planted samples per person, 2,800 total; worst ankle drift 0.0002 mm and height error 0.0002 mm; Quen rear heel 44.8 mm at rest. These are analytical/software checks, not actual Unity route or collision proof. Real mesh, frame and memory values will come from the guarded Unity run. No new scene generator, no audio, crowd, version, or approved pair geometry changes by Dot. Per-line acting is independent draft #59; it is not part of this branch.

[18 source-study shoulder poses](media/d54-ensemble-shoulder-poses.png): the three originally detached-looking shoulders shown across rest, idle, greeting, both talking poses and reaction. Actual Unity poses and prop clearance still require visual inspection.
## Gesture revision (16:45 direction)

[All seven, five poses each in colour and black at 60 pixels](media/d54-ensemble-five-poses.png). [Telephone-aperture source study](media/d54-ensemble-five-phone.png). These are software studies of the original mesh source, **not in-game captures**. The phone study approximates the camera aperture and shows intentional edge cropping on the widest poses; the real 240 x 288 phone, all transition frames and prop/clothing clearance remain to be checked in Unity.

- Sable: sweeping ceremonial greeting, displays his biscuit, presents medals and holds both oversized sleeves wide.
- Voss: ladle above her head, thrusts toward the visitor below the face, sweeps down and throws both arms open. The free arm and torso join the stroke with wind-up and follow-through.
- Avra: hesitant wave, extends her free hand while the huge ring pulls the other shoulder, apologetic bow, startled recoil. The ring remains attached to the same hand.
- Esch: prolonged deep listening lean, opens his large hands and arm-span, closes his eyes to hear his fork, and tries to shrink behind his shoulders. His free hand is an open palm rather than a closed ball.
- Ilk: upright ruler at rest, shows it, chops a proof, spreads arms across a column and recoils.
- Quen: sharply salutes, punches the next ticket, checks his watch below his face and flings both arms open.
- Veil: almost unchanged silhouette by intent, small deliberate wrist gestures and a separately pivoted index finger.

The deliberate gesture now keeps its pose through the spoken line rather than resetting with every syllable. Esch holds with a slower entry; reduced motion reaches the same specified pose without bounce, overshoot or procedural blinking. Face geometry and expressions remain unchanged. Legs and route clock are unchanged. A source-level hem-clearance pass adjusted only the deeper lower coat cuts that were intersecting thighs during extreme poses.

Source smoke: `dotnet run --project Builds/D54/EnsembleStudy/RestStudy.csproj --no-restore -- poses` generated the 35 colour/black views and 35 approximate telephone views; `-- feet` again passed 2,800 samples, max ankle drift and height error 0.0002 mm. Maximum source-estimated triangle counts: Sable 6,898; Voss 5,494; Avra 5,558; Esch 5,664; Ilk 4,652; Quen 4,664; Veil 4,316. Offline Roslyn World, Gameplay and Editor response builds from the installed references each returned 0, with the existing Session obsolete API warnings. `dotnet run --project Validation/Verify.csproj` exited 0 (52,608 legal paths, 4,096 campaigns, 14,820 campaign replays, 25,600 complaints windows, and all core checks). No Unity/editor/player process started, no scene rebuild, crowd, line mood table, or accepted pair changed. Final approval remains pending.

## Live ensemble verification (27 December)

All seven selective prefab rebuilds completed. Actual engine evidence: [Sable](media/d54-sable-actual.png), [Voss](media/d54-voss-actual.png), [Avra](media/d54-avra-actual.png), [Esch](media/d54-esch-actual.png), [Ilk](media/d54-ilk-actual.png), [Quen](media/d54-quen-actual.png), [Veil](media/d54-veil-actual.png), and [nine mesh silhouettes at 60 px](media/d54-lineup-actual.png). These combine the actual game encounter and telephone plus native 240x288 Unity renders. Wide shoulders and extended arm gestures are intentionally cropped by the shoulder-level phone camera. The standing proof lens now fits the entire model. Humza has not approved the seven.

**Source:** baseline main `8438cacc4b6b65539b683890d21d42a730ce4432`; character player built from committed `b1902649f12ccf0f529899ca2fbeff220b0ea7e0`. Unity automatically reserialized Finish materials (legacy _Color/_MainTex aliases, opaque tag/motion-vector state) during the tests/build, so source.txt correctly contains `-dirty`; no cast source, mesh or profile was uncommitted. Do not claim a clean distributable or publish the generated player. Unity YAML includes serialization whitespace; no authored assets altered by hand.

| Person | Actual triangles |
| --- | ---: |
| Sable | 6,898 |
| Voss | 5,494 |
| Avra | 5,558 |
| Esch | 5,664 |
| Ilk | 4,652 |
| Quen | 4,664 |
| Veil | 4,316 |

Every mesh is within 12,000. The selective scene proof checked ten scene instance overrides and all seven prefab roots, transforms, Citizen IDs, GUIDs and unchanged pair/crowd/scene files. No full scene generator.

Commands and results (exclusive slot, Unity 6000.7.1f1, two worker threads):
- `dotnet run --project Validation/Verify.csproj`: exit 0.
- `./Builds/EnsembleSlot.ps1 Group1` and `Group2`: exit 0. `Proof1`: exit 0. First `Proof2`: exit 2, Ilk Suspicious hat projected margin -0.0055 (required >0.005). Widened Ilk phone FOV 30 to 33; no facial geometry changed. Reran Proof2, Proof1 and Lineup, each 1/1 passed. All seven distinct expressions and two mouth poses, reduced-motion held talk gestures and triangle checks passed.
- `./Builds/EnsembleSceneProof.ps1 -Group All -Base 8438cacc4b6b65539b683890d21d42a730ce4432`: exit 0; ten overrides verified, pair/crowd and scenes unchanged.
- `./Builds/EnsembleSlot.ps1 EditMode`: 72/72 passed; `PlayMode`: 26/26 passed. `Build`: exit 0, 109,482,372 bytes, zero errors (baseline 108,774,228 bytes).
- `./Builds/EnsembleSlot.ps1 Review -Height 1080` and `Review -Height 720`: both exit 0, all four endings, 107/107 synthesized voice jobs, text check passed, screenshots. 1080p peak private 1,142.3 MiB vs exact base 1,119.1 MiB (+23.2 MiB, within +25 MiB); working set 672.2 vs 665.8 MiB. 720p peak private 754.4 MiB, working set 360.2 MiB. These are offscreen scripted runs, not natural play.
- `./Builds/EnsembleSlot.ps1 Hands -Height 1080`: exit 0. Mouse 315 presses, keyboard 349, gamepad 359; 120% text nothing clipped; patrol 5,979 frames, 8.37 ms mean, 8.43 p95, 9.03 p99, 19.2 ms worst, one over 16.7 ms. Peak private 1,112.1 MiB. Automatic immediate 720p attempts returned BUSY (23) because process shutdown had not settled; reran Review 720 separately.

**Frame budget not fully met.** 1080p Review Archive street mean 3.38 ms, p95 4.63, max 22.26; Lantern mean 2.55, p95 3.36, max 5.19; Iron Ring mean 2.38, p95 2.63, max 50.41. Exact baseline Archive mean 2.38, p95 3.00 (baseline code did not record max). 720p also showed isolated spikes (NightLine square 28.29 ms max, Iron Ring 22.49 ms max). The strict every-frame 16.7 ms threshold remains unproven despite robust p95 at 1080p. A controlled, matched baseline/candidate profile is required to attribute the outliers; do not silently discard them. No claims about real controller feel, subjective motion comfort, natural play duration, sound quality or offline second machine.

720p Hands and separate D54 mood lifecycle proof pending; no crowd construction or merge.

**Final 720p Hands result:** ./Builds/EnsembleSlot.ps1 Hands -Height 720 player exit 9: during Rush, scripted mouse at (977,164) was over row -1 instead of row 2. The 1080p Hands and 720p full Review passed; this is a genuine remaining verification failure, not proof of a physical mouse issue. Same unchanged Rush/input code; notify the integration owner rather than editing another agent's files. The first failed run is retained locally. No repeat to conceal the failure. MoodProof separately passed on all nine in #59. Unity slot released.
