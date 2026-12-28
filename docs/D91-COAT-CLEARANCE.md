# D91 — walking clothes source clearance

## What was measured

The original coat mesh and original leg/boot meshes were reconstructed by the
offline source-study tool. The pinned comparison is commit `53dbb17`, before D91.
The same production gait, bone lengths, foot rotations, coat pose, authored
geometry and route pace are used for both. No player or Unity process ran.

For every one of nine named figures and twelve D64 cuts: 64 phase samples in
each of slow (0.55x), ordinary (1x) and hurried (1.45x) full strides, 48 samples
over the 0.85s turning ramp (weight 0→1→0, bank sine), and 23 samples over
three seconds at rest. That is 5,523 poses across all 21 figures. Speeds alter
elapsed time and breathing; not the normalized foot solve.

The check intersects connected structural coat triangles with horizontal
planes at 4mm intervals, then tests every transformed leg and shoe mesh vertex
against the outer hull in coat space over the skirt/coat height band. The
reported depth is outward distance from that envelope. This is not a full
triangle-to-triangle collision certificate, and does not prove exposed lining,
split tails, hand props, overlapping people, rank/life actions or GPU skinning.
A visible >4mm outer overrun is a failure. Durations are sample-based estimates,
not a frame capture. See the 105 raw rows per run.

![Baseline side poses](media/d91-coat-before.png)
![Same baseline worst poses with D91 folds](media/d91-coat-after.png)

[Before rows](media/d91-coat-before.csv) · [After rows](media/d91-coat-after.csv)

| Figure | Before max (mm) | After max (mm) | Before seconds over 4mm: slow/normal/hurried/turn/rest |
|---|---:|---:|---|
| Avra | 252.04 | 0 | 1.343/0.739/0.510/0.655/0.000 |
| Esch | 191.31 | 0.69 | 1.828/1.005/0.693/0.567/0.000 |
| Form braid | 18.5 | 0 | 0.114/0.125/0.095/0.000/0.000 |
| Form bun | 186.83 | 1.09 | 1.549/0.852/0.588/0.673/0.000 |
| Form elder | 145.85 | 0 | 1.202/0.661/0.456/0.673/0.000 |
| Form vest | 0 | 0 | 0.000/0.000/0.000/0.000/0.000 |
| Ilk | 239.94 | 0 | 1.536/0.845/0.583/0.602/0.000 |
| Malk | 205.06 | 0 | 0.731/0.373/0.257/0.089/0.000 |
| Permit bob | 0 | 0 | 0.000/0.000/0.000/0.000/0.000 |
| Permit retiree | 166.29 | 0 | 1.481/0.815/0.562/0.655/0.000 |
| Permit short coat | 128.04 | 0 | 0.679/0.386/0.275/0.124/0.000 |
| Permit wrap | 213.83 | 0 | 1.684/0.926/0.639/0.779/0.000 |
| Quen | 85.17 | 2.31 | 0.031/0.000/0.000/0.000/0.000 |
| Rain bun | 164.6 | 0 | 1.562/0.859/0.593/0.549/0.000 |
| Rain long coat | 189.99 | 0 | 1.695/0.932/0.643/0.726/0.000 |
| Rain rolled sleeves | 0 | 0 | 0.000/0.000/0.000/0.000/0.000 |
| Rain scarf | 135.03 | 0 | 1.330/0.731/0.504/0.602/0.000 |
| Sable | 60.19 | 0 | 0.631/0.347/0.239/0.106/0.000 |
| Vale | 246.42 | 1.05 | 1.825/1.004/0.692/0.797/0.000 |
| Veil | 194.2 | 0 | 1.219/0.683/0.487/0.390/0.000 |
| Voss | 53.83 | 0 | 0.706/0.388/0.268/0.124/0.000 |

After durations are **zero in every mode, for every figure**. Eighteen of 21
exceeded 4mm before, zero after; four fractional residuals remain (Vale 1.05,
Quen 2.31, Esch 0.69, Form bun 1.09mm). Three originally short cuts require no
added bones. No geometry is deleted and triangle counts stay identical.

## Change

CastHemPlan drives two virtual paper folds on the existing coat, each weighted
against the untouched upper coat using a per-cut lower panel taper. The existing
gait weight controls displacement, so the hem spreads clear of the knee on
walking and smoothly closes during a halt, turning or at rest. No leg, stride,
ankle, root, face, route or scene changes. Lower-leg skinning was tested and
discarded: it pulled rigid lower shell pieces into the wrong side of the
opposite leg. An early abrupt fold also cleared the legs but looked like
horizontal shelves. The final gradient preserves the resting outline exactly
and gives the moving Vale skirt a tapered silhouette rather than the early
rectangular disc. Some short angular paper coats still visibly kick forward at
maximum stride. A proposed lifted front hem worsened the cross-section
clearance; it was discarded.

At rebuild, CastHems assigns sorted three-influence bone weights from the same
formula used in the software proof. Existing named mesh assets, atlas and
MeshFilter reference remain. A child skinned renderer replaces the visible
static renderer (disabled, retained for legacy mesh lookup). Two transforms per
affected body, no additional triangles/materials and no runtime mesh uploads.
CastHemRig only changes two local transforms and one conservative bounds value
when gait weight changes. At rest bounds return to the original mesh bounds.
There is no polling/managed allocation in the gait call. An estimated 32B of
weight data per unique coat vertex, plus three bind matrices per affected coat;
the actual imported Unity memory and renderer cost need measuring.

Crowd variant Bind transfers its CastHemRig as well as the already-existing
leg and coat references. Short cuts that already clear the legs retain their
old renderer. D90's separate extra people are not present in this pinned base;
they are not claimed in the 21.

## Reproduce and integrate

From the repository, PowerShell:

```powershell
.\docs\media\d91-cloth-proof.ps1 -Before
.\docs\media\d91-cloth-proof.ps1
```

Final baseline exit 0 (measure-only); final after exit 0 (fails nonzero for any
sample above 4mm). First proof compile failed resolving the software Transform
alias and a newer face template optional argument; corrected. Prototype folds,
skin weighting and raised hem were rejected after measurement, not hidden.
Offline Roslyn source syntax checked seven assemblies against the installed
Unity reference response files from prior work: Core, Content, Audio, UI, World,
Gameplay and Editor all exit 0. This is not an engine import/build or GPU test.

Claude: rebuild people only using existing WorldBuilder.RebuildPeople. Check
each active coat has a single visible renderer, inspect actual skinned mesh
in 720p/1080p from side/front/rear, all 12 cuts and nine named on slow/normal/hurried
stride and turn; compare exact original feet and route timing. Check renderer
visibility and memory budget. D54 EnsembleProof black silhouette now visits
enabled Renderers (including the new skin), while existing MeshFilter geometry
counts remain available. In Consequences.Place the old MeshRenderer-only
recolour fallback cannot recolour the skinned renderer; ensure D64 atlas
preservation branch is active, or update that legacy loop to visit enabled
Renderer types without replacing the crowd ink atlas. Confirm coats stay clear
during rank/life/ending shots, which are beyond this gait proof. No scene
generator was launched and no generated assets changed here.
