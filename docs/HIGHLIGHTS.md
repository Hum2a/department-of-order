# D105 / D106 · Highlight addresses

Leave all source strings unchanged.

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

## In the game

Choices live in `tools/HighlightLab/marks.json`, one record per address above. After changing a mark or any marked sentence:

```
node tools/HighlightLab/check.js --bake
node tools/HighlightLab/preview.js
```

The first writes `Content/Resources/Highlights.json`, which holds each marked passage whole, with the places to mark in it. `Letterpress.Type` looks for those passages in what it prints, so no page needs to know an address and a word is never marked outside the sentence it was chosen in. `Validation/HighlightChecks.cs` fails if a marked sentence has changed since.

- Mark what makes the sentence matter: the petty rule, the price, the odd detail. A lone noun such as "chair" or "queue" is not worth ink.
- At most three marks on a case with its reply, two in a spoken line. The complaints window is a matching game and gets none.
- Rows to press are never marked. Their colours already say which one is chosen.
- Settings, Reading, Highlighted words: Full, Bold only or Off. With reduced motion the strokes are simply there.

## Software studies with project IBM Plex Mono and invented copy

![Colour](reviews/D105-0.png)
![Greyscale](reviews/D105-1.png)
