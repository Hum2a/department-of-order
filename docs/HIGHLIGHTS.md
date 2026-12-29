# D105 / D106 · Highlight addresses

OpenCode owns `Content/Resources/Highlights.json` under `Assets/DepartmentOfOrder`. Dot owns the reader and a separate test fixture. The contract below applies before either PR is joined. Leave all source strings unchanged.

```json
{"marks":[{"at":"docket/brief/body","words":[{"text":"one good lie","kind":"thing","nth":1}]}]}
```

Use one record per address. An empty `words` array means reviewed and deliberately unmarked. Absent records also render normally. Match the original JSON string exactly, case-sensitive, including punctuation and spaces. `nth` counts non-overlapping occurrences from **1**, defaults to 1. No intersecting marks. Kinds are `name`, `thing`, `rule`, `cost`, `clue`. Use D106’s density limits. Avoid placeholders, variant braces and any phrase that depends on expanding them. Never mark the answer in a desk game.

## Address dictionary

Use exactly three slash-separated segments. Keep original id case and dots. Substitute D with the unpadded day **1–10** (calendar index + 1). Substitute i or j with the **zero-based** index in the source array, before any shuffling. A dotted field below is a path, not a new JSON property. Only use fields actually present. Empty strings, non-printing metadata, technical direction and speaker identifiers require no ink.

| Source object | First two segments | Third segment, one per address |
|---|---|---|
| Docket.cards | `docket/{id}` | `body`, `title`, `options.i.label`, `options.i.reply`, `options.i.echo` |
| Docket.calendar | `docket/day.D` | `title`, `source`, `news`, `rumour`, `update`, `opening`, `after`, `headlines.i`, `decree`, `rule`, `reason`, `pencil`, `offers.i` |
| Lines.lines | `lines/{id}` | `text` |
| Speeches.speeches | `speeches/D` | `title`, `by`, `parts.i`, `rules.i.text` |
| Aftermath.consequences | `aftermath/{id}` | `spot`, `label`, `suffers`, `loss`, `stages.i.look` |
| Aftermath.pairs | `aftermath/pair.{id}` | `look` |
| Carbons.sheets | `carbons/D` | `hint`, `text` |
| Grievances.days | `grievances/D` | `title`, `slips.i.complaint`, `slips.i.refusal` |
| Finales.labels | `finales/labels` | exact property name, e.g. `figuresNote` |
| Finales.endings | `finales/{id}` | `kicker`, `title`, `epitaph`, `remaining` |
| Finales.departments | `finales/{id}` | `name`, `text` |
| Finales.memories, worst, losses, lossFallbacks | `finales/{id}` | `text` (retain the whole id including any prefix) |
| Finales.stages | `finales/stage.i` | `fallback`, `things.j.thing` (direction only, leave empty) |
| Overheard.remarks | `overheard/{id}` | `lines.i.text` |
| Phrases.phrases | `phrases/{id}` | `text` |

Examples include `docket/spoon/options.1.reply`, `lines/open.4/text`, `speeches/2/parts.0`, `grievances/3/slips.0.complaint`, `finales/Ascension/epitaph` and `overheard/bath.grumble.cook/lines.0.text`. Record decisions for D106’s required sources including each body and reply. The table also supports optional calendar, title and label marks. Technical stage descriptions need no coverage. The renderer uses the source address, never a global word search.

## Integration for Claude

Apply D100 (#114) first for partial Letterpress and the UI assembly reference. This branch preserves the early contract commit. Decode once with Highlights.Load(asset ? asset.text : null, JsonUtility.FromJson<Highlights>, Resolve). Resolve maps each original address above to its literal source before formatting and returns null for unknown entries. Validate D106 separately with the complete source map. Supply nth explicitly for serializers that zero missing integers. Keep arrays immutable. Assign ui.Ink from preferences (0 full, 1 plain, 2 off). Append bold, center and highlights.For(at) to Type, preserving existing booleans. Motion is static in all modes.

| Gameplay site on 676c509 | Address passed through to Type |
|---|---|
| Flow 412 Paper body and 419, 464 bid | docket/{card.id}/body and docket/day.D/offers.i |
| Flow 446 ChoiceChips label, 460 Paper reply and 466 dispatch | docket/{id}/options.i.label, .reply and originating .echo |
| Flow 488–501 journal Paper and witness | docket/day.D/news or filed option label and reply, then day.D/after or actual encounter field |
| Flow 505 Memo and Campaign 120 | carry origin through Note, e.g. aftermath/{id}/stages.i.look or docket/day.D/news, rumour, update or headlines.i |
| Flow 525 caption and Overhear 42 | lines/{line.id}/text and overheard/{remark.id}/lines.i.text |
| Air 98,185 and 112 | speeches/D/rules.i.text using source index, parts.i only for unchanged quote fragments. Leave moving answer words alone |
| Carbon 61 | carbons/D/text or hint |
| Grille 135,151 | grievances/D/slips.i.complaint or refusal by original slip index, only after reveal for answer-bearing marks |
| Ending 83,90,96,100,102,104 | finales/{ending}/kicker, epitaph, finales/{memory,worst,loss id}/text and finales/{ending}/remaining |
| Ending headings, footer, 114,120 | finales/labels/{field}, including figuresNote. Leave numerical values alone |
| Other Type(T(id,...)) calls | phrases/{id}/text only if addressed. Do not infer marks from stats |

Thread each source list through Paper, Memo and ChoiceChips. For composed strings carry both lists at composition time. Preserve source indices across shuffles. Test atlas rebuild, punctuation, multi-line costs, small captions, both densities and maximum text scale in Unity. Positions stay in retained Graphic meshes between dirties. Move both companion layers with the text as a group.

## Software studies with project IBM Plex Mono and invented copy

![Colour](reviews/D105-0.png)
![Greyscale](reviews/D105-1.png)
