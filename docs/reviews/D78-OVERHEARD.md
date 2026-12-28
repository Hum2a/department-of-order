# D78 - Overheard in the wards

[PRJ-2650](https://projects.humza.website/issues/PRJ-2650) - branch `opencode/D78-overheard`, started from `origin/claude/batch-next` at `3fdc802`. No Unity run. The remarks are written, checked and ready for Claude to connect; nothing is in the player yet.

## What is here

- `Assets/DepartmentOfOrder/Content/Resources/Overheard.json` (+ `.meta`): **136 remarks** = **106 single remarks + 30 two-person exchanges** (166 spoken lines). Every line is **20-61 characters** (limit 70).
- `Assets/DepartmentOfOrder/Core/Overheard.cs` (+ `.meta`): serializable data, `OverheardBook.Validate`, `OverheardBook.Fits` and the pure `Overheard` picker. Explicit `using`s only; no Unity, no storage.
- `Content/Records.cs`: added `Records.OpenOverheard(book, city)` for loading and validating the new resource.
- `Validation/OverheardChecks.cs` + one call in `Validation/Program.cs`.
- This page, with the twenty for Humza to judge.

## The writing

People sound tired, sharp and kind by turns; nobody is made stupid and the exchanges are not cruel to each other for a laugh. The remarks are in three ten-day arcs:

| Phase | Days | Remarks | Tone |
|---|---|---:|---|
| `grumble` | 1-3 | 42 | The change is an outrage; rain, queues, stamps, forms. |
| `adapt` | 4-6 | 40 | Coping, bargaining, finding the shortcut; the queue becomes normal. |
| `habit` | 7-10 | 54 | A habit that should worry the player: queueing before knowing why, thanking the stamp, clapping at noon, checking the board for your own name. |

Conditions in the file:

- **36** answer a saved card choice (`card` + `option`); **28** distinct cards are referenced.
- **51** answer one of the fifteen city changes in `Aftermath.json` (`aftermath`, with `variant` where a consequence has two answers such as SEAL OF OFFICE / SEAL IN CUSTODY, and `minStage` for the second giant ruler).
- **5** answer the player's rank; **60** are anchored to a ward (including those that mention a city change in that ward).
- **35** are ordinary life under the silly rules (phase/day only, no choice or rank condition).

Phase/day ranges are part of the condition too, so the same streets change over the ten days. A remark never matches an unvisited card (`Shift.Flag`) or a city change not visible on this day in this ward (`Aftermath.InWard`).

The nine existing gibberish timbres are reused as the public's voices (each speaks 8-23 turns); the caption shows a short role such as `Cook`, `Porter`, `Clerk` or `Ticket girl`, not a named cast member. No new recordings or `Moods.json` entries are needed.

## The picker

`Overheard` is driven only by walking time:

- `Begin(seed)` starts a campaign: empty used list, no active line.
- `Tick(state, dt, allowed, area)` is called while walking. `allowed = false` means a scene, call, card, notice or prompt is in front; it returns false, clears any active line and keeps the campaign silent. `area` is 1 (Archive), 5 (Lantern) or 6 (Iron Ring); other rooms never speak.
- Returns true when `Current` is a new line (`speaker`, `voice`, `text`). Caller shows the text as the small caption and speaks it with the `voice` timbre, then calls `LineFinished()` when the line/caption has had its reading time. For a two-person exchange `LineFinished()` returns true and a second line arrives after 0.8 s.
- **Quiet gaps:** first remark 6-12 s of allowed walking after entering a ward or starting a campaign; then **20-36 s** from the end of one remark to the start of the next. If a scene/call/prompt interrupts an active line, that line clears and the next remark waits a fresh 20-36 s.
- **Fitting:** only remarks matching the current `Shift` (day, ward, rank, visited card choices, visible city changes) are eligible.
- **No repeats:** used ids stay used for the campaign. A remark that fits here is never picked again while another remark that also fits here is still unused. Only when every fitting remark has been used may one fit again.
- `Captions = false` returns the same schedule and lines but `Caption` is empty; the setting never changes what is heard. Invalid `dt` is inert.

## Top twenty for Humza

| # | Id | Who | Line | When |
|---:|---|---|---|---|
| 1 | `ex.hb.toast` | Porter / Cook | "My toast has a Ministry seal on it." / "Eat it before it gets audited." | Days 7-10, any ward |
| 2 | `ex.gr.forms` | Signwriter / Clerk | "I signed for my own release form." / "Initial here, and here, and here." | Days 1-3, any ward |
| 3 | `bath.grumble.diner` | Diner | "I still pack my own spoon. And my own soup." | Days 2-3, Lantern, after the public bath replaces the soup queue |
| 4 | `ex.gr.queue` | Usher / Bookbinder | "Is this the queue for the queue?" / "No, that one closed at nine." | Days 1-3, any ward |
| 5 | `hb.ordinary.noon` | Signwriter | "I clap at noon now. Nobody remembers why." | Days 7-10, any ward |
| 6 | `hb.ordinary.forms` | Caretaker | "I have started apologising to the forms." | Days 7-10, any ward |
| 7 | `ex.hb.stamp` | Caretaker / Usher | "The stamp is warm. I thank it." / "It likes you too. Next window." | Days 7-10, any ward |
| 8 | `hb.director.biscuits` | Old clerk | "Director at last. They count the biscuits to two." | Days 7-10, rank Director |
| 9 | `ex.hb.sunrise` | Signwriter / Baker | "Painted sunrise. It never reaches noon." / "Still warms the steps a little." | Days 9-10, Archive, after the painted sunrise |
| 10 | `ex.hb.facsimile` | Ticket girl / Bookbinder | "That monument is a copy. Even the pigeon." / "Shh. The pigeon is original." | Day 10, Archive, after the facsimile |
| 11 | `ex.gr.rain` | Ticket girl / Porter | "They moved the rain to Thursday." / "I have Thursday off." | Days 1-3, any ward |
| 12 | `ex.ad.rent` | Porter / Mother | "They cut my hours. My rent stayed full." / "Buy one loaf. Slice it thin." | Days 4-6, any ward |
| 13 | `ex.hb.title` | Clerk / Old clerk | "They spelled the rank right on the banner." / "In capitals. On top of a pier." | Day 10, Archive, after the rank banner |
| 14 | `draft.grumble.breeze` | Signwriter | "They rented out the breeze. I opened a window and owe rent." | Day 3, if you rented the breeze by the hour |
| 15 | `key.grumble.coin` | Usher | "A commemorative key for a lock nobody kept." | Days 2-3, if you minted commemorative keys |
| 16 | `ad.ordinary.notice` | Bookbinder | "The new notice explains the old one. Nearly." | Days 4-6, any ward |
| 17 | `hb.ordinary.flask` | Nurse | "I bring a flask to the queue. It is home now." | Days 7-10, any ward |
| 18 | `ex.ad.portrait` | Old clerk / Usher | "That bench was mine for twenty years." / "The portrait needs the room more." | Days 5-6, Archive, after the reserved portrait |
| 19 | `ex.ad.edition` | Porter / Bookbinder | "No bench left. Stand to read the giant paper." / "Read faster. It is due back never." | Day 6, Iron Ring, after the only copy/morning edition |
| 20 | `ex.hb.queue` | Clerk / Mother | "I queue before work now." / "I queue before I wake. Saves time." | Days 7-10, any ward |

The full 136 are in `Overheard.json`; the top ten are picked for timing and voice, the rest for the slow turn from grumbling to habit.

## Checks

Command: `dotnet run --project Validation/Verify.csproj` -> **exit 0** (33 s):

```
PASS typeface: every character in 70 files is in both weights (1349029 read)
Overheard: 136 remarks (106 single, 30 exchanges; 166 lines), 20-61 chars, phases 42/40/54, 9 voices, 15 city changes, 28 saved cards, conditions: 36 card, 51 city, 5 rank, 60 ward, 35 ordinary
Simulated 10-day walks: 90 campaigns, 6408 lines heard, 136/136 remarks heard, all four endings; 60 lines on old saves
PASS overheard: 136 remarks (30 exchanges), no line over 70 chars, no repeats with the whole script, 136/136 heard in ten-day walks, no repeats until the fitting pool is used, quiet gaps, scenes/calls/prompts silent, captions on/off identical, old saves fit; 40718 checks
```

`Validation/OverheardChecks.cs` covers:

- **Length and shape:** at least 120 remarks and lines, limit 70, no blank/newline/tab, one or two lines, exchanges with distinct speaker and voice, all nine voices used >=4 times, every one of the fifteen city changes referenced, all three phases covered, a pool of >=10 base remarks for every day x ward x rank.
- **No repeats against the whole script:** normals every string in `Lines.json`, `Phrases.json`, `Docket.json`, `Finales.json`, `Grievances.json`, `Tubes.json`, `Speeches.json`, `Aftermath.json`, `Carbons.json` and `Credits.json`; no five-word shingle of any overheard line appears in that script and no whole line matches one; no two overheard lines are duplicates.
- **No false remarks:** simulated walks across all ten days check every picked line directly against day, ward, rank, saved card option and visible city change/variant/stage. Every selected remark fits; every pick repeat occurs only after every remark fitting that moment has been used.
- **Variety and coverage:** 90 seeded ten-day campaigns with 95 s of walking morning and evening, with periodic 1-1.25 s call/prompt silences: 6408 lines heard, all 136 remarks heard, all four endings met, no repeat before its fitting pool was used.
- **Quiet gaps and silence:** first remark >=6 s, gaps >=20 s, exchange turn 0.8 s; `allowed=false` is silent and clears an active line, after which a fresh >=20 s gap is required; invalid `dt` is inert.
- **Captions on and off:** two identical walks with `Captions = true` and `false` select exactly the same remark ids, text and turns at the same times; caption on equals text, off is empty.
- **Old saves:** legacy `Shift`, pre-biscuit `Shift`, empty legacy ledger, old-priced ledger, and every EditMode save fixture under `Assets/DepartmentOfOrder/Tests/EditMode/Fixtures` run through the picker; every line fits and 60 lines were heard in 100 s each.
- **Tamper checks:** a 71-character line, duplicate id, unknown voice, empty line, unknown city change and a malformed exchange are each rejected with `FormatException`.

## Where Claude connects it

1. **Load:** in `Session.Start()` (`Gameplay/Session.cs` line ~77) after `aftermath=Records.OpenAftermath(book);`, add `heard=Records.OpenOverheard(book,aftermath);` using a new `OverheardBook heard;` field; create one `Overheard crowd;` per running campaign (e.g. in `Begin` / when loading a saved campaign: `crowd=new Overheard(book,aftermath,heard,state.Seed);`). `Begin(seed)` resets for a new campaign. The used list lives in memory for the running session; if no-repeat must survive quit/resume too, save the used ids or accept a fresh pool on resume (not persisted in `Records.cs` here).
2. **Tick only while walking:** in `Session.Update()` in the `if(mode==Mode.Walk)` block after `Walk(...)`, call `crowd.Tick(state, Time.deltaTime, free, area)` where `free = !busy && !playing && !riding && target==null && notice=="" && (speech.Caption==null || overheardOn) && !readingSuppressed`. When it returns true, speak the line with `Current.voice` and show `Current.speaker` as the caption label; set `overheardOn=true` and remember the end time (or use `speech.Finished`). When the line is finished/skipped, clear the caption with `speech.Skip()`, set `overheardOn=false` and call `crowd.LineFinished()` (true means its second exchange line is waiting through the 0.8 s gap). Call `crowd.Interrupt(); if(overheardOn) speech.Skip(); overheardOn=false;` in `Show()` whenever leaving `Mode.Walk` and in `Travel`, so scenes, cards, calls and notices are silent.
3. **Voice vs caption label:** `Switchboard.Say(speaker,text)` currently uses `speaker` both to look up the cast and as the caption label. `OverheardTurn` splits these: `voice` is one of the nine cast names in `Lines.json`; `speaker` is the short role label for the small caption. Add an overload such as `SayAs(string voice, string speaker, string text)` in `Audio/Switchboard.cs` that builds `new Line { id="live", speaker=speaker, text=text }` and renders with `cast[voice]`; keep the existing `Say` unchanged. No `Lines.json`, `Moods.json` or `Audio` voice data needs editing.
4. **Small caption:** draw it in the walk screen (separate from the big call strip) for the active overheard line only; `crowd.Caption` already respects `crowd.Captions` (set it from the captions option when D79 adds one). Limit 70 characters fits one short line; the role label is at most 16.
5. **Not seen:** Unity compilation, audio, the small caption layout at 720/1080/120% and real listening/reading. The 136 lines and timings are checked only in pure C#.

## Limits

- No voiced audio could be heard here; the text is the meaning and the existing gibberish voices (same nine timbres) carry it.
- The simulated walks are synthetic, with fixed 95-second morning and evening windows; a real player may walk more or less, so actual frequency is a feel judgement for Humza/Claude.
- Used ids do not persist through save/quit unless the hook stores them; within a continuous campaign no fitting remark repeats until its pool is used.
