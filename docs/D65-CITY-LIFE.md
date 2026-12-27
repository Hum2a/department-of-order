# D65 / PRJ-2637 — the nine, off duty

Eighteen original wordless moments, each on exactly two different days per named person. The prop, pose and timing data are in `World/CastLifePlan.cs`; the single placement table is `World/CastLifePlaces.cs`. These act as citizens, not as mini-games: no new state, rewards, dialogue, save fields or story claims.

## Where to catch them

Local ward coordinates in metres (x, z; yaw degrees). All feet stay at ground level. A daily visitor is reused, not cloned. Extras stand still and are optional, not additional quest targets. The story reference is a subject the day's improvement or card introduces, not a claim about which option the player filed.

| Person | Day | Place (area; x,z; yaw) | Moment | What it reveals / story |
| --- | ---: | --- | --- | --- |
| Malk | 1 | Lobby (2; -2.63,.93; 180) | count slips | Frightened of an unsigned slip; loaf |
| Vale | 1 | Records (4; -2.63,.93; 180) | align pen | Authority measured in millimetres; loaf |
| Ilk | 1 | Archive (1; -3.54,-4.68; 130) | measures headline | Column space matters more than news; loaf |
| Voss | 2 | Lantern (5; -3.54,-4.68; 130) | waits for anthem | Ladle in the air while useful work waits; rent / four verses |
| Quen | 3 | Iron (6; -3.54,-4.68; 130) | slows watch | Hates losing time; dial / pace notice |
| Avra | 4 | Lantern (5; -3.54,-4.68; 130) | counts keys | Considerate, overwhelmed; salt |
| Voss | 4 | Lantern (5; 6.55,-3.2; -90) | cools cup | A drink is only sanctioned after it goes cold; salt / soup thermometer |
| Malk | 5 | Lobby (2; -2.63,.93; 180) | squares receipt | Perfect receipts before people; plate |
| Vale | 5 | Records (4; -2.63,.93; 180) | measures queue | The line is the performance; plate |
| Ilk | 5 | Archive (1; -3.54,-4.68; 130) | folds second queue | Files a wait for the wait; plate |
| Esch | 6 | Iron (6; -3.54,-4.68; 130) | listens to fork | Patient with machines and people; bell |
| Sable | 6 | Iron (6; 4.8,-13.3; -65) | rehearses applause | Expects approval before doing anything; bell / laughter permits |
| Veil | 7 | Lantern (5; -3.54,-4.68; 130) | folds permit | Neat refusal is an achievement; lease |
| Avra | 7 | Lantern (5; 6.55,-3.2; -90) | tests bricked door | Tries his key anyway, looks toward the blocked view; lease |
| Quen | 8 | Iron (6; -3.54,-4.68; 130) | misses stop | The car park cost him his journey; route |
| Esch | 8 | Iron (6; -3.3,-13.8; 35) | stifles laugh | Kind man afraid to laugh out of turn; route / laughter rule |
| Veil | 9 | Archive (1; -3.54,-4.68; 130) | folds Sunday | A missing afternoon can be filed too; folio |
| Sable | 10 | Archive (1; -3.44,-4.68; 130) | inspects birthday | His cake has an official purpose; name10 |

Sable's broad costume needs a 0.10 m nudge toward the lane at the existing day-10 visitor mark; move the source interaction mark accordingly, not a second Sable. Current guest centre is -3.54 m. The nudge was required by the conservative .45 m crowd reservation (1.44 m separation was smaller than 1.48 m required). The corrected clearance is 1.54 m. At the existing counters the mesh pose must be checked against the actual desktop/ledge; a circle only tests a street envelope.

## Integration contract (Claude)

- After the real `Quarter.Apply` visitor/ward and consequence layout is chosen, enumerate `CastLifePlaces.For(s.Day, area, signedFinale)` (pass actual finale staging state, not merely a signed ordinary afternoon). Detach previous day/scene habits before changing the active residents; no habits in the staged finales, phone actor, title or menus. Resolve the active existing Malk/Vale counter or the active visitor for ten rows, use the four `NeedsSpawn` extras only when the named person has no other active location, with placement relative to the Quarter. Spawn at the final transform before Awake if possible; stationary `distance=0`, `Watch` on camera, correct calm flag. Use the usual prefab and Quarter stone/palette. A new extra is optional if collision or memory tests fail, never an excuse to move a story visitor or lose its prompt.
- Call `CastLifeAct.Attach(citizen, p.Moment, quarter.stone, quarter.palette)` and `CastLifeAct.Detach(citizen)` when that placement stops being active. Keep one instance on each actor. Actor owns its own interruptions; not during spoken conversation. Approach from front, verify prop returns to a coherent pose and greeting resumes, step away to repeat. Reduced motion holds a readable pose. Preserve root transform, prefab IDs, camera/interaction and existing gait.
- Remove existing accidental named extras: `Editor/Street.cs` Archive walker uses model 0 (Malk) anonymously; Jubilee variant uses model 1 (Vale) as anonymous usher; `Editor/Works.cs` Queues uses model 1 for first person. Use anonymous D64 crowd models instead. Existing optional Malk in Records (`Editor/Ministry.cs`, 5.1,5.52; target oren) and lobby Malk cannot coexist on days 1 and 5. Lobby is canonical; suppress the Records duplicate on those days and keep any optional Malk dialogue available on the canonical actor/target (do not delete text or disable check-in). At other scripted story moments stage only the active named occurrence rather than two simultaneous physical actors. This is the required integration work, not a claim that the base already enforces it.
- Reuse live daily visitor, including the Sable offset; avoid standing the new habits in the same place as their phone stand-ins. Keep the named character alive if prop, light or camera proof fails. Use actual front-facing camera at street scale, and existing press light where available. The extra placements need a readability check after sundown.
- Check no arms/props enter faces, coats, counter, other citizens or scroll/caption; Avra tests an imaginary handle beneath the bricked balcony, not a fabricated collider/contact with the upper storey. Examine all 18 start/hold/end, approach and withdraw, repeat, reduced motion, dialogue interruption and scene revisit. Check all 15 changes, street variants, day-5 queue, live 720 and 1080 route traversal, and the day-7/high-crowd performance case. No scene rebuild or Unity action was run here.

## Source proof

`dotnet run --project Validation/Verify.csproj` checks 18 unique keys, two days per actor, one site per person/day, matching day/topic/ward and ten actual visitor identities, four extras, 4–10 s duration, 4,338 finite pose and reduced-motion samples, loop closure, lane, lamp, walking route, static fixtures, improvement and same-day pair reservations. First run found Sable's conservative route overlap; corrected above. This is not a Unity intersection test. The separate offline numeric adapter compiles the actual `CityPlan.cs`: run `dotnet run --project docs/media/d65-geometry/Clearance.csproj` from repo root. It checks all 15 consequence IDs / 48 authored stage, answer, rank and pair variants; 138 applicable day/area comparisons with no overlap between actor circles and rotated part/solid bounds or .9 m crowd boxes. First run errored because phrase lookup was not initialized; the geometry-only text callback uses identity strings, then ran successfully. Current guard covers geometry, not text readability or precise dynamic skeletal bounds. No engine frame timings or runtime memory measured; those are Unity's jobs.

All additions are original authored geometry and poses, using the existing meshes/materials. No downloaded or generated art. No new textures or audio.

## Acting strips

[First ten moments](media/d65-life-strip-1.png) · [other eight](media/d65-life-strip-2.png). Source-only software projections of the original model geometry, pose scores and prop outer bounds (actual engine bevels differ); not screenshots from the game. Both inspected. The contact key holds .35 s; reduced motion selects that same key. The eight-piece maximum is 352 additional triangles using the 44-triangle shared bevel block, no new mesh/material or texture assets. At most four extras over the whole schedule, and only one extra in any ward/day. Runtime allocation and frame time remain unmeasured. All seven installed reference-assembly compilation modules passed; final World Roslyn check passed with existing Stage unused warnings. Initial software study compilation required an extraction-brace and Transform-alias correction, then source projection succeeded. Exact local proof commands: dotnet run --project Builds/D65/Study/LifeStudy.csproj --no-restore; dotnet Roslyn/bincore/csc.dll @Builds/D65/Syntax/World.rsp (installed SDK compiler). Build study/response files are local scratch, not distributed.
