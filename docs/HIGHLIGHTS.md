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
