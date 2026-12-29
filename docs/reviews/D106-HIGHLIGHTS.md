# D106 — Highlighted words: choose the words worth shouting

Branch `opencode/D106-highlight-words`, fresh from `origin/main` at `676c509`. Ticket [PRJ-6245](https://projects.humza.website/issues/PRJ-6245). Follows `docs/HIGHLIGHTS.md` on `dot/D105-highlight-ink` (contract commit `2f31278`, renderer commit `236fb92`); that doc is not merged into main yet and is not copied here. No Unity. No script, JSON source or C# was edited.

## What is in the branch

| File | What it is |
| --- | --- |
| `Assets/DepartmentOfOrder/Content/Resources/Highlights.json` (+ `.meta`) | `{ "marks": [ { "at": "...", "words": [ { "text": "...", "kind": "...", "nth": 1 } ] } ] }`. One record per source address; **empty `words` means reviewed and deliberately unmarked**. Every record uses `nth: 1` and exact source text (case, punctuation and spaces included). |
| `tools/HighlightLab/check.js` | Zero-dependency checker: complete address dictionary, literal text + `nth`, overlap, 1–5 words, five known kinds, no whole sentence, no placeholder braces, at most one fifth of the letters, per-text density limits, Docket body+reply ≤ 3, 1,580/1,580 required source texts decided, `.meta` present. Prints counts by file and kind. |
| `tools/HighlightLab/preview.js` + `preview.html` | Local self-contained preview page in play order: Docket → Lines → Speeches → Aftermath → Carbons → Grievances → Finales → Overheard → Phrases. Filter by file, day (1–10) and search; toggle marked only. Renders all five kinds with distinct non-colour-only shapes (bold underline, ochre swipe, red double underline, red block, teal dashed clue). `docs/reviews/D106-preview.png` is a headless-Chrome capture of the top of the page. |
| `docs/reviews/D106-HIGHLIGHTS.md` | This record. |

## What was decided

**1,580 source texts decided · 625 marked rows · 689 marks.** Every case body and reply in Docket, every Line, Speech field, Aftermath line, Carbon hint/text, Grievance title/complaint/refusal, Finale line, Overheard remark line, and every phrase in Phrases has a record. All 600 Phrases are decided; the tutorial/rule and rule-bearing labels got marks when the one-fifth letter limit allowed, while buttons, dynamic strings and placeholders are empty decisions. Grievance refusals, speech rule cards and brace-variant speech parts are deliberately unmarked (reasons below).

| File | Texts | Decided | Marked rows | Marks | Kinds (name / thing / rule / cost / clue) |
| --- | ---: | ---: | ---: | ---: | --- |
| Docket.json | 251 | 251 | 197 | 253 | 19 / 161 / 24 / 29 / 20 |
| Lines.json | 112 | 112 | 63 | 71 | 6 / 50 / 3 / 3 / 9 |
| Speeches.json | 72 | 72 | 10 | 10 | 0 / 7 / 1 / 1 / 1 |
| Aftermath.json | 68 | 68 | 36 | 36 | 1 / 29 / 4 / 2 / 0 |
| Carbons.json | 20 | 20 | 13 | 13 | 0 / 8 / 2 / 0 / 3 |
| Grievances.json | 130 | 130 | 35 | 35 | 0 / 35 / 0 / 0 / 0 |
| Finales.json | 161 | 161 | 105 | 105 | 6 / 69 / 2 / 21 / 7 |
| Overheard.json | 166 | 166 | 96 | 96 | 2 / 89 / 0 / 4 / 1 |
| Phrases.json | 600 | 600 | 70 | 70 | 5 / 48 / 3 / 9 / 5 |
| **All** | **1580** | **1580** | **625** | **689** | **39 / 496 / 39 / 69 / 46** |

How the choices were kept disciplined:

- **Docket: at most three marks for a case.** Bodies carry at most two marks; a reply carries at most one, and the checker enforces `body + any option reply ≤ 3` for all 175 replies. Majorities of cases get only the one or two things that tell a tired reader what is being asked or who pays; 54 of 251 Docket texts are deliberate `[]`.
- **Lines:** at most two marks, one or two words mostly; short punchlines get none rather than a token mark. 49 of 112 lines are empty.
- **One in a caption or note:** Aftermath, Carbons, Grievances, Finales and Overheard rows have at most one mark (Grievances complaints get the petty object; refusals are empty so the shared-word answer in the window desk game is never given away; Overheard street remarks get one object or cost).
- **Speeches:** title/by/parts/rules decided. Parts containing `{a|b|c}` variants are left empty per the contract's no-placeholder/no-variant rule; rule cards are left empty so the banned word (the answer of the broadcast desk game) is not telegraphed. Unchanged part fragments carry one mark where it helps.
- **Phrases:** all 600 decided. Rule/tutorial passages and short labels that fit the 20% cap are marked; buttons, dynamic placeholders (`{0}`, `{1}`), and short headings are deliberate none.
- **Never mark an answer:** no Grievance refusal is marked; no broadcast rule card is marked; no Docket reply marks which option leads where.

## Twenty examples I like

| Address | Mark | Why it works |
| --- | --- | --- |
| `docket/arrival/body` | `brass badge` (thing) · `six minutes from now` (clue) | The object and the first eeriest petty time detail. |
| `docket/brief/body` | `Clear eight files` (rule) · `one good lie` (thing) | The order and the permission, in four words. |
| `docket/loaf/body` | `is an offence` (rule) · `no other bread` (rule) | The rule and the consequence are both tiny and funny. |
| `docket/seats/body` | `every bench` (thing) · `standing ovation` (rule) | Matter and the reclassification joke without marking the punchline. |
| `docket/power/body` | `illuminated seal` (thing) · `night tram` (thing) | The two things fighting for one supply. |
| `docket/ribbon/body` | `seven years` (clue) · `can't open` (rule) | The absurd premise and the blockade in two marks. |
| `docket/rent/options.0.reply` | `costs two credits` (cost) | What looking out now costs. |
| `docket/seats/options.1.reply` | `lose their seat` (cost) | The exact petty loss. |
| `docket/call.2/options.0.reply` | `eat for nothing` (cost) | The Ministry's privilege in one phrase. |
| `docket/chair/options.2.reply` | `Advance fares only` (rule) | The catch in the travelling office. |
| `docket/loaf/options.1.reply` | `One slice each` (rule) | The permit rule, not the punchline (salt). |
| `lines/scene.intro.1/text` | `may no longer be raised` (rule) | The umbrella rule lands before the Ministry's vanity. |
| `lines/scene.intro.2/text` | `six minutes` (clue) | The opening clock starts ticking. |
| `lines/call.9/text` | `empty` (thing) | Rusk's whole preference in one word. |
| `grievances/2/slips.2.complaint` | `top step` (thing) | The missing thing is the whole complaint. |
| `overheard/draft.grumble.breeze/lines.0.text` | `owe rent` (cost) | The street joke is the bill. |
| `finales/rent.0/text` | `two credits` (cost) | The final memory names the price. |
| `finales/loaf.1/text` | `One slice each` (rule) | The edible-portrait policy survives the ending. |
| `carbons/1/text` | `three copies` (clue) | The hidden sheet's secret in two words. |
| `phrases/window.six-people-want/text` | `a separate excuse` (rule) | The complaints-window rule reads as a rule. |

## Ten I was unsure about

| Address | Current mark | Doubt / alternative |
| --- | --- | --- |
| `docket/open.2/body` | `twelve keys` (clue) · `ring` (thing) | `ring` alone is thin; `ring that ruins pockets` is 19 letters and breaks the one-fifth cap. |
| `docket/glass/body` | `reservoir` (thing) · `fined for contradicting` (cost) | The cost stops before `a nephew` because of the letter limit; the joke needs the nephew. |
| `docket/call.2/body` | `fined for leaving customers` (cost) | `hungry` is cut by the cap; maybe `fined` is cleaner than an exact-but-truncated clause. |
| `docket/seats/options.2.reply` | `more specific` (rule) | A fragment; the full instruction is longer than the letter budget. |
| `docket/report/options.0.reply` | `the Director` (name) | The useful clue may be `this pen`; a name is safe but less pointed. |
| `docket/hammer/body` | `official mark` (thing) · `hammers` (thing) | `three patrons` is the clue; two thing marks may be the wrong pair. |
| `lines/call.2/text` | `owes me` (cost) | The better clue `thirteen lunches` is 15/30 letters, far over one fifth. |
| `lines/open.2/text` | `Thirteen` (clue) | The obvious phrase `Twelve keys` is 10/40 letters (25%), so only `Thirteen` fits. |
| `overheard/key.grumble.coin/lines.0.text` | `lock` (thing) | `commemorative key` is 17 letters and may not fit; `lock` is the second half of the joke. |
| `speeches/2/parts.0` | `rent includes` (cost) | `fourth verse` is the funnier clue; `rent includes` marginally wins the letter budget. |

## Lines that need rewriting (or a rule decision)

- **`lines/open.2/text` — "Twelve keys. Thirteen doors. Count them again."** The useful pair `Twelve keys` is 10 of 40 letters (25%); the contract's one-fifth cap leaves only `Thirteen`. Either split/shorten the line (e.g. "Twelve keys. Thirteen doors." still does not fit `Twelve keys` at 10/27 letters) or exempt very short spoken lines from the 20% cap. The same problem hits `lines/sable/text` ("How delightful. Someone willing to sign." — only `sign` fits), `lines/call.2/text` ("Somebody owes me thirteen lunches." — only `owes me` fits), and `lines/visit.3/text` ("Right on time. Give or take an hour."). Many terse lines are simply too short for a meaningful one-fifth mark.
- **`speeches/2..10 /rules.i.text`** — the 27 rule cards are 25–44 letters. Marking a clean phrase such as `Cut RENT` or the banned word exceeds one fifth, and would point straight at the desk-game answer; all are deliberately empty. If rules should carry ink, either exempt them from the 20% cap or let the banned word be `rule` once.
- **`speeches/*/parts.i` with braces** — 17 parts use `{nine|ten|forty}`-style variants, which the contract says not to mark; they are empty. No rewrite needed unless D105 wants a renderer rule for resolved variants.
- **Dynamic Phrases** — `phrases/window.complaints-window-day/text` (`{0:00}`, `{1}`), `phrases/tube.a-clean-run/text` (number words), and similar runtime-number/template labels are intentionally empty; they are not broken, just not highlightable under the literal-address contract.
- **No Docket body is unreadable with highlights.** All 76 Docket bodies have at least one mark; the quieter ones (`whistle`, `close.3`, `open.4`, `close.4`, `carbon`, `hammer`, `close.6`, `open.7`, `awning`, `close.8`, `open.9`, `call.9`) were given explicit nouns/clues or extra dictionary phrases. The one-line `docket/glass/options.1.reply` ("The pump is approved…") stays unmarked because its only short noun is `pump`, which tells the reader nothing.

## Preview and checks

The local preview (`node tools/HighlightLab/preview.js`, then open `tools/HighlightLab/preview.html`) was generated and checked in headless Chrome: **1,580 rows** in play order, 625 marked, 689 marks; the file/day/marked-only filters and mark rendering are in the page, and `docs/reviews/D106-preview.png` is the top capture. The checker validates every one of the 1,580 records and prints the counts above from the same data; the preview renders every row in play order for reading start to finish.

```
node tools/HighlightLab/check.js
# PASS D106: 1580 records cover 1580/1580 required source texts (625 marked rows, 689 marks);
# every mark exists, has a known kind, 1–5 words, no overlap, ≤ one fifth of the letters and
# respects its per-text limit.
# (table printed: Docket 251/251 etc; By kind: name 39, thing 496, rule 39, cost 69, clue 46)

node tools/HighlightLab/preview.js
# Wrote 1580 rows (625 marked) -> tools/HighlightLab/preview.html

dotnet run --project Validation/Verify.csproj
# exit 0; PASS D106: 26 portrait motion checks (and the existing suite) — no existing C# changed
```

## Handoff notes for Claude (D105 renderer)

- `Highlights.json` is in the exact D105 shape: one row per address, `words` can be empty, `nth` always written as `1`. All source strings are untouched.
- `docket/.../options.i.reply` rows are the reply texts; `docket/.../body` bodies. `at` addresses match `docs/HIGHLIGHTS.md` on `dot/D105-highlight-ink` (three segments; zero-based option/slip/part indices; day.D is 1-based; `finales/{id}/text` keeps full ids such as `worst.power.0` and `loss.fb.services`).
- Grievance refusals and broadcast rule cards are empty by design, so the window/wire desk games never reveal their answer through ink.
- No existing scripts, JSON resources or C# were edited on this branch; joining D105/Claude remains separate.
