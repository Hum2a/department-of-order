# D90 — the successor and the people in the endings (PRJ-4166)

Original hand-cut character source only. No Unity, downloaded/AI art, new materials, tracked generated assets, set/camera edits or release. Five new prefab *designs* share the existing CounterInk atlas and ordinary Citizen limb rig. Keep the original nine and the D64 street families unchanged.

## Five cuts

- **NewClerk** (style 12): sharp swept paper-corner hair and bright expectant eyes; a pressed blue jacket, unused brass badge receiver, red tie and a packet of carefully sorted fresh papers. Back has a seam and crease instead of a slogan. The posture is keen rather than triumphant or cruel. In Betrayal S4 at 24.3 they proffer an open right hand; the actual articulated pinch grip closes on the badge at 25.8, opens at 27.0 for the coat clip, gaze then moves up and aside. The still at 26 seconds has the grip. Later faces are Neutral and pleased, not a villain sneer; the back remains the main readable shape at S7.
- **QueueA** (style 13): shorter old woman in the D64 scarf-family proportions, warm ochre shell with broad chest scarf, low tired eyes and curled arms close to herself. No unrelated umbrella. The short shell leaves knees visible.
- **QueueB** (style 14): tall, thin hunched commuter built from the D64 long-coat proportions, asymmetrical peaked cap and side/rear scarf, close-set elbows and tired eyes. The pose is canted, distinguished in silhouette from the upright clerk.
- **WorkerL** (style 15): stocky rolled-sleeve worker, low tied bandanna, tool belt and broad raised elbows. Leveling the cloth is routine, not heroic.
- **WorkerR** (style 16): tall narrow worker, low side bun and two pins, split vest, large side pouch and rear strap. One arm presses the upper edge while the other hangs lower. The two worker posed arms remain elevated during reduced motion; normal movement is a slow small shoulder/elbow rhythm, not greeting the player.

All five have separate original-hand children at their cuffs; the clerk uses the existing D67 `CastEndingAct` wrist swap, actual CastFace, and `TrySocket` badge edge. No body prop is permanently baked onto a palm. `CastAct` has passive extras scores; it allocates no new face light for these ending-only styles. Actual banner/ladder and badge contact and prop attachment still belong to ShotStage/ShotHands. The outside borrowed prop is not checked by the local hand diagnostic.

## Claude's handover (do not run from this branch yourself)

1. After joining, run `DepartmentOfOrder.Editor.WorldBuilder.RebuildEndingExtras` (menu **Veyr > People > Rebuild ending extras only**). Generates `NewClerk.prefab`, `QueueA.prefab`, `QueueB.prefab`, `WorkerL.prefab`, `WorkerR.prefab` and shared-atlas mesh assets under the existing Generated root. `RebuildPeople` includes this action; no whole scene generator needed to author them.
2. `World/ShotStage.cs` `Players` map NewClerk, WorkerL, WorkerR to their same-name prefabs. **QueueA/QueueB occur repeatedly** in shot JSON; use new QueueA only for `th.name == "Queue 1"`, QueueB only for `"Queue 2"`. Retain the existing far actor variants (or seeded D64 choices) for the repeated cast role. Do not clone the front pair throughout the whole queue. Storyboard already discovers all Citizen prefabs in Generated and requires no filter update.
3. The generated `Session.cast` array is currently populated by `Editor/WorldBuilder.cs` `CutPair().Concat(Enumerable.Range(2,10).Select(MakePerson))`. Extend the finale asset list by these five prefabs (keep original 12 indices; style IDs 12–16), or append only in the endings loader. Ensure real packaged cast array includes these assets, not just Editor discovery. D90 does not modify `WorldBuilder`, `ShotStage`, `ShotHands`, `Session`, `Endings` or generated scenes.
4. `World/ShotHands.cs` currently holds Warm badge with Malk from 22.3–25.6 only. Do not naively add a second Grasp for the same Prop (Lend overwrites its one holder). Use time-dependent handoff: Clerk socket 25.8–27.0 then attach or position the badge on clerk breast mount. Preserve existing exact prop trajectory before contact; real clasp stays visible. Photograph actual Betrayal frames 4.0, 25.79, 25.8, 26.0, 27.0, 50.6 and 54.7; Collapse 4.2, 12.6, 42.4 and 56.3 at 720 and 1080 / calm stills. Inspect two ladder reaches against the cloth and rungs, badge contact at the new clerk's real wrist socket, badge mount at release, no duplicate hand or badge, and the low-to-crane change: the S7 50.6s camera intentionally points at the puddle/strip (clerk shoes only at top), 54.7s reveals their back. Workers' initial marks are far enough that ShotStage may choose a still body; check whether the desired small work rhythm is visible. The two front people should feel cold and patient, not like ministers. Test full campaigns, packaging, frame budget and actual lighting before approval.

## Reproducible checks

`./docs/media/d90-proof.ps1` (offline installed .NET 8/WPF, no package downloads): exit 0, after creating ignored Builds for the log and fixing one unused invalid `Profile.Shoulder` reference. The script extracts current source meshes/poses via the D67 adapters and uses the same original atlas. It fails on budget overflow, non-distinct masks or a new-clerk own-grip penetration/timing regression.

| Cut | max triangles across seven expressions | neutral vertices | rough vertex+index buffer size |
|---|---:|---:|---:|
| NewClerk | 3934 | 2901 | .134 MiB |
| QueueA | 2032 | 1502 | .069 MiB |
| QueueB | 2016 | 1484 | .068 MiB |
| WorkerL | 2040 | 1522 | .070 MiB |
| WorkerR | 2158 | 1595 | .073 MiB |

Total raw buffer estimate .414 MiB before engine overhead and actual asset compression. With 128-triangle reserve all are under their limits (12k named / 3800 target extras). Source diagnostic found 6 active new-clerk grip samples at keys and .34s before transitions, 0 inside its own coat or head by oriented ray winding. This is not a swept/inter-person/actual prop certification. Pure regression also asserts exact 25.8/27.0 grip transition and reduced-motion badge/back hold. Real Unity mesh material, actual pose-to-prop matching, facial tuning and player reaction remain unverified.

[Same-scale front/profile/back](media/d90-turnarounds.png) compares all five to Malk and Sable, 143 px/m. [Unlabelled black masks](media/d90-blind-60px.png), three views at 60px; 21 pair comparisons, min 749 differing pixels across three views. Visual check: clerk's angular upright quiff/pressed jacket, cold scarf shoulder/lean, worker raised elbows/stature/pouch distinguish them without colour. This is numeric mask separation and artist inspection, not a blind user test. [Faces](media/d90-faces.png) show their neutral/fatigued and alternate expressions. [Shot marks](media/d90-shot-marks.png) use the eased source camera and actor marks from current Shots.json plus actual source cut geometry, authored score and schematic context (not the Unity sets/lighting). Far queue roles are illustrative existing silhouettes; source projection at S7 50.6 and 54.7 purposely shows lower shoes then rear identity. See original approved shot sheets for full prop/set design.

Installed offline Roslyn references (Unity-managed assemblies, **not** Unity launch): Core, Content, Audio, UI, World, Gameplay, Editor all compile. `git diff --check` exit 0. Pure campaign `dotnet run --project Validation/Verify.csproj` independently passed exit 0: 18,578 acting samples, 173 keys, 78 eye leads, full Verify suite green. No actual frame-time, render or subjective fun claim.
