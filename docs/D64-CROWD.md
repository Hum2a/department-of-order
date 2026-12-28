# D64 - twelve people, not twelve hats

[PRJ-2636](https://projects.humza.website/issues/PRJ-2636). The approved D54 crowd design is merged. These twelve new cuts are original low-poly paper meshes driven by the same shared ink atlas as the cast.

![Twelve new cuts in colour and at sixty pixels in black, beside the nine](media/d64-crowd-twelve.png)

The sheet is a **software render of the current C# source geometry**, not a Unity screenshot. The top row reuses the earlier nine-person silhouette study for comparison. The source pass corrected the thin umbrella poles crossing the eyes, the edge-on permit/form and the insufficient variety in coat height, outline, head/hair and build. At least eight outlines are readily separable at 60 pixels (the narrow and broad rain cuts, square rolled-sleeve worker, umbrella skirt, narrow retiree coat, broad permit coat, short permit skirt, long wrapped coat, bun dress, vest, elder dress, and braid/short coat). The ordinary people do not compete with the exaggerated named cast.

## Pattern cards
| Family | Four cuts | Habit |
|---|---|---|
| Porter | 64-year-old scarf/dress, 37-year-old tall long coat, 42-year-old square rolled sleeves, 29-year-old bun and skirt | Checks that the canopy fits underneath the compulsory sign. The handle remains in the same raised cuff. |
| Conductor | 69-year-old bare head/long coat, 46-year-old broad bob/rolled sleeves, 24-year-old cap and skirt, 52-year-old broad headscarf/long wrap | Looks down to recheck an already valid permit because the Ministry demands another entry. |
| Reader | 31-year-old bun and long dress, 53-year-old broad bare-head vest, 72-year-old grey long hair and dress, 34-year-old braid and short rolled coat | Cannot yawn without the form: keeps the half-open form ready and makes the small interrupted yawn gesture. |

The ages are design intent, not labels shown to a player. All adult, varied bodies. The joke is the petty rule and its cost to ordinary people, never the person.

## Runtime and cheap geometry

`CastCrowdPlan` is a pure seeded four-cut permutation. `Choose(seed,family,ordinal)` produces four distinct cuts before repeating; consecutive same-family authored ordinals never match even across repeat boundaries. A stable ward/scene author order and seed give the same person on revisit. Different families have disjoint cut IDs. It does not promise that two independently moving people crossing paths can never happen to match.

`CastCrowdRig` owns the visual joints. `CastCrowdAct` is a single root component, uses the existing Citizen route/yield clocks and original family route speeds, and swaps only the visual child when a new campaign seed selects another cut. Citizen's existing references are rebound, root name, transform, phase and route untouched. The previous rig is disabled before destruction; a scene-authored hand attachment is moved to the matching hand without changing its relative offset. No renderer or material is instantiated per frame, no dynamic face mesh. The eyes are one small two-eye plate compressed around its horizontal line, and the tired posture / habitual gesture are simple transform rotations. Reduced motion drops the breath, gesture and blink, but retains the required prop pose. The four cuts per family reference shared rig assets; one active rig per root, one shared CounterInk atlas and one identical shoe mesh referenced across all 24 ankles. All twelve are under the 3,800 target, not just the 4,000 hard limit.

| ID | Cut | Triangles (source study) |
|---:|---|---:|
| 0 | Rain scarf | 1,934 |
| 1 | Rain long coat | 1,828 |
| 2 | Rain rolled sleeves | 1,738 |
| 3 | Rain bun | 1,986 |
| 4 | Permit retiree | 1,718 |
| 5 | Permit bob | 1,778 |
| 6 | Permit short coat | 1,826 |
| 7 | Permit wrap | 1,738 |
| 8 | Form bun | 1,882 |
| 9 | Form vest | 1,722 |
| 10 | Form elder | 1,832 |
| 11 | Form braid | 1,864 |

Every cut uses 13 mesh renderers. Including repeated shared shoe geometry, the twelve source cuts total 21,846 triangles / 15,537 vertices, an upper estimate of 0.724 MiB for one set of raw position/normal/UV/index buffers (32 bytes per vertex, 4 per index). CPU/GPU copies, asset and GameObject overhead and actual frame time are not measured. Twelve extra figures at worst are under 23,832 triangles and 156 mesh renderers before culling/batching.

## Source evidence

- `./docs/media/d64-crowd-proof.ps1`: extracts the generator primitives, geometry, exact pose and pure gait into an ignored software-only WPF project and restores offline from a local directory. Exit 0. The same source asserts each figure is at most 3,800 triangles; the Unity generator independently rejects any over-budget mesh.
- `dotnet run --project Validation/Verify.csproj`: first exit 1 because the diversity guard found the ShortCoat category unused, corrected the authored twelfth cut and reran. Exit 0. D64 147,888 seeded adjacent/revisit selections and 18,132 ankle poses; worst planted ankle drift and reach error 0.0001 mm. Includes all twelve profiles, 400 full-weight stance samples each plus partial-weight and return-arc targets. Existing full Verify checks also passed (52,608 legal paths, 4,096 campaigns, 14,820 replays, 25,600 complaints windows, 512 aftermath campaigns and 512 finale campaigns).
- Offline Roslyn source compilation (installed .NET 8 compiler, existing Unity reference assemblies) Core, Content, Audio, UI, World, Gameplay, Editor each exit 0; pre-existing Session obsolescence and Stage unused-field/variable warnings. No Unity editor, build, game, generated asset or scene run. The actual campaign assignment calls and actual renderer/prefab checks below remain Claude's integration work.

## Claude integration handoff (not edits to these files)

The old default cut runs without the campaign hook: Citizen binds its visual rig in Awake; a single deterministic location/phase fallback at Start keeps existing scenes useful, but **does not guarantee no matching neighbours or actual campaign-seeded identities**. Assign before Start to avoid a temporary swap.

1. **Quarter.Apply** (`World/Quarter.cs`, method starting about line 126, cached `citizens` from Awake line 42): call the following before activation of the day's variants. Stable authored hierarchy order (including inactive people) must not depend on current day:

   `if(street) CastCrowdAct.AssignOrdered(s.Seed, citizens);`

   This is idempotent on each refresh. It only acts on a Citizen with CastCrowdAct. If the authored ward hierarchy order is not frontage order, sort by an author-assigned stable route index once. Keep static per-family ordinal counts for the extra queue figures.

2. **Consequences.Show / Build / Place** (`World/Consequences.cs`, Show line 23, Build line 53, Place line 125): pass actual `s.Seed` from the caller(s), include seed in its cache key, and initialise three family counters at each stable Build, starting after the static street family counts. In Place, after setting Citizen distance/phase/position and before attaching any scene-authored load, call:

   `if(g.TryGetComponent<CastCrowdAct>(out var cut)) cut.Assign(campaignSeed, familyOrdinals[cut.family]++);`

   Preserve a stable authored place/figure order (same saved plan on revisits). The unchanged legacy loop replaces *every renderer sharing the first material* with a street material. That would obliterate the new atlas (faces as well as coats). Skip the legacy recolor for CastCrowdAct, retain it for old prefabs:

   `if(!g.GetComponent<CastCrowdAct>() && part.sharedMaterial==cloth) part.sharedMaterial=street.palette[f.cloth];`

   A scripted extra `Load` should use the free hand (Reader right; Porter/Conductor left) or omit a generic replacement load if the approved habit already provides it. Preserve special authored load meaning where necessary. Assign before adding it. Do not overwrite the atlas on crowd renderers.

3. **Stage.Build / Cast** (`World/Stage.cs`, Build line 250, Cast line 291; Gameplay/Ending.cs:166): pass the campaign seed to Stage.Build and reset three stage-local family ordinals per construction. After root position/rotation/calm setup in Stage.Cast, before it may be disabled, assign the same way with stage-local ordinal. Named characters are unaffected.

4. Run **only** `DepartmentOfOrder.Editor.WorldBuilder.RebuildCrowd` (menu Veyr > People > Rebuild crowd only). It writes 12 `D64...CutN.prefab` rig assets and rebuilds the legacy `Porter.prefab`, `Conductor.prefab`, `Reader.prefab` roots in place; the generator fails if root/Transform/Citizen GlobalObjectIDs change, if the shared ink plate is missing, or any cut exceeds 3,800. Commit generated files under Claude's normal build procedure; never run full Generate for this ticket.

5. Run the existing EditMode, PlayMode (especially Crowd allocation/give-way and Opening gait), Build and Review at 720/1080. Validate the exact locked baseline and the day-7 Lantern Ward with all 12 additions, compare renderer/memory/frame measurements, verify no street frame over 16.7 ms. Inspect Archive/Ministry queues, Lantern Ward, Iron Ring, walking, emergency stop and turn, dark light, reduced motion, every prop / eye blink, no coat/limb clipping, close distance view, saved campaign revisit, no duplicate neighbours, same identity after loading and moving, stage queue and city consequence loads. Rebuild command and root preservation need real Unity verification; source proof is not enough.

The ticket remains In Review until Claude joins and verifies the actual game.
