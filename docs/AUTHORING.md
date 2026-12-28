# Writing the Veyr docket

For a text-only trial, start with a disposable copy of the repository. Edit the UTF-8 JSON under `Assets/DepartmentOfOrder/Content/Resources/` in a text editor and run `dotnet run --project Validation/Verify.csproj` from that copy’s root. Leave your real saves and the original files alone. You need the .NET 8 SDK for this part. For the later visual check, open **Veyr → Docket inspector** in Unity. Select JSON to locate `Assets/DepartmentOfOrder/Content/Resources/Docket.json`. Keep it in UTF-8. The inspector reloads directly from that file, previews option costs and text, and lets you jump to and from earlier references. The preview shows wording and prices. It does not show wrapping, the 1.2 text scale or the running score, so look at the real player as well. After a change click Reload and validate, then run `./tools/Veyr.ps1 Check`. A build also exports the English key list to the ignored `Logs/en.tsv`. That file is a reference for editing. There is no in-game language switch.

## A change without code

1. Find `salt` in day four. Change the resolution text in an existing option, or add a third option to a two-option card such as `spoon`. Duplicate an option object, change the label, reply and echo, then adjust its costs and patron. JSON uses commas between options and none after the last.
2. Preview the choice and click through to its follower. The calendar has room for exactly 44 cases, so a new case always replaces an existing one in place. A 45th fails the check. Keep that position's ID if it remains the same piece of continuity. Changing an ID requires updating its links and planning a ledger migration. Early cards also have named references in Flow.
3. The calendar has one ordered entry per day. Each needs a title, area, news, decree, rule, reason, pencil, update, source, rumour, visitor, topic, opening and after. The topic names a decision from that day. Its headlines array needs one distinct newspaper headline per option in the same order. Keep each to two lines of up to 15 characters, using \n for a line break. The after text follows the actual ruling, so read it after every option. Regenerate if visitor identity or area changes. Days two through ten have two offers matching options 0 and 1 of the fourth case. Area 1 is Archive, 5 is Lantern and 6 is Iron. The initial shift has eight cases. The other shifts have four per day plus check-in, an interruption and a signed appraisal. Replacing a dialogue uses the same fields and a nonempty speaker. Ending identifiers are report or close.N.
4. Each card has a unique stable id, day, title, body, speaker and two or three options. An optional link points to an earlier id. The earlier choice's echo leads into the later card. Every option needs a label, reply and echo. Cost is a debit. Negative cost adds credits. The other five deltas are signed. Patrons are 0 for none, 1 for Ceremony, 2 for Works and 3 for Ledger. Rank is the minimum grade from 0 to 2. `speaker` is `""` for a case. The delta names are `stability`, `loyalty`, `services`, `tension` and `trust`, each a whole number from -30 to 30. `cost` runs from -20 to 20. `rank` 1 may first appear on day three and `rank` 2 on day seven. Always provide a free option open to a Clerk. Day One's omitted day defaults to 1.
5. Keep a tight paragraph after combining the optional earlier echo, opening news and body. Preview both compact and enlarged terminal settings. Credit and rank restrictions must be clear even in monochrome.
6. Run the pure checks and Unity suites. Rerun the player after changing choices or costs. Preserve stable option ordering. The four scripted paths use seed 391. A saved game is a list of option numbers that is replayed from the start. Wording alone preserves the numeric replay. Check callbacks, line lengths, pictures and voice timing again. Changing a cost, a delta or the order of options changes the score, and possibly the ending, of campaigns already saved. New choices can change the outcome distribution, and changing the number of files requires updating quotas, migration and fixtures.

## A complete card

This is a valid replacement for the day four case `spoon`. Paste it over the old object and keep the comma after it.

```json
{
  "day": 4,
  "id": "spoon",
  "speaker": "",
  "title": "A matter of precedence",
  "body": "Cutlery is now ranked by length. A guest with a long spoon was served before the Deputy Minister, who has small hands.",
  "options": [
    {"label":"Hire out the long spoons","patron":3,"rank":0,"cost":-2,"stability":1,"loyalty":-1,"services":-2,"tension":1,"trust":2,"reply":"Soup may be rented by the reach.","echo":"The forks receive their own bill."},
    {"label":"Put medals on the spoons","patron":1,"rank":0,"cost":2,"stability":3,"loyalty":5,"services":0,"tension":1,"trust":-3,"reply":"Guests stand every time a medal is lifted.","echo":"The soup went cold in salute."}
  ]
}
```

## Give the new choice its own reply on the telephone

Try this on the replacement above. Keep the two old options in order. In the same folder:

1. In `Docket.json`, copy the **first** option to the end of the `spoon` options list as a third entry. Set cost to 0, patron to 1 and leave rank at 0. Replace the label, reply and echo with three different short sentences. Keep their meaning consistent with the later `bill` card. Do not reuse a reply sentence as an echo. Check the day’s topic first. Day four uses `salt`, so this spoon edit needs no extra headline.
2. In `Lines.json`, append a line to `lines` with id `spoon.2`, speaker `Nima Voss` and a short new `text` reaction. Option numbers start at zero. A cue for an option that does not exist will never play. Check the spelling and number against the card.
3. In `Moods.json`, copy the `open.4` entry inside `cues` and change the **copy’s** id to `spoon.2`. This supplies Nima’s expression and gesture. For a different speaker use a cue by that same speaker. Veyr Radio has no face and takes no mood. Missing this step gives **Missing mood spoon.2**.
4. Run the .NET command above. Look for all choices reached, all mood checks passing and exit 0. On this example the count rises from 175 to 176 and the acting cues from 84 to 85. Changing the second spoon option’s rank to 2 should instead give **Invalid resolution spoon**. Director starts on day seven. Undo that deliberate error.
5. Before keeping a replacement, check that its drawing, later reactions and any city changes still fit every option. Use the editor and rebuilt player checks below when available. Use a fresh ledger, try each choice, listen to the reaction and read the later callback with large text. A trial in the existing slot tests a replacement and a new branch. Adding a calendar slot still needs engineering work.

## Is it petty enough?

The Ministry makes ordinary life slightly worse for reasons it would be embarrassed to say aloud. Before keeping a case, decree or headline, check that it has all three:

1. A small comfort somebody loses: breakfast, a bench, a window, lunch, an umbrella.
2. A vain or petty real cause. Someone was photographed badly, overtaken, or sent too few birthday cards.
3. An official excuse that nearly makes sense.

The kinder option still carries a mean catch. The joke is on the officials, never on the people putting up with them. No real groups, places or methods. An odd image that leaves nobody worse off is not finished.

Each calendar day also has a public improvement: `decree` (two lines of up to 15 characters for the street notice), `rule` (what it says), `reason` (the excuse) and `pencil` (the truth, added by hand). Its radio line is `scene.decree.N` in Lines.json. Day one is announced in `scene.intro.1`. The staff board in the lobby lists every improvement so far.

## Which command checks what

Paths on this page start at the repository root, except `Content/…`, which is short for `Assets/DepartmentOfOrder/Content/…`. Run everything from the root.

| Command | Covers |
| --- | --- |
| `dotnet run --project Validation/Verify.csproj` | Docket, tubes, broadcasts, complaints and carbon sheets, without Unity. Needs only the .NET 8 SDK. `./tools/Veyr.ps1 Check` runs the same thing. Both read Lines.json for glyph and mood coverage. These checks do not audition voices or prove scene playback. |
| `./tools/Veyr.ps1 EditMode` | The four scripted endings, old saves, Lines.json, Phrases.json and the voices. |
| `./tools/Veyr.ps1 PlayMode` | The scenes, including whether every carbon sheet can be reached. |
| `./tools/Veyr.ps1 Build` | A new player. It records the current commit, so commit first. |
| `./tools/Veyr.ps1 Review -Height 720` and `-Height 1080` | The built player, four full campaigns and clipped text. It plays the last build, so build again after an edit. |

English keys follow `day.N.news`, `card.ID.body` and `card.ID.INDEX.reply`. The same pattern covers speakers, title, options and follow-up lines. Street copy is keyed under day.N.headline.INDEX and speech under line.ID.caption and line.ID.speaker. Keys are exported in ordinal order. Everything else on screen or painted on a wall has its own id in `Phrases.json`, including signs, prompts, ranks, forecasts and refusals. A sign picks up new wording when its scene opens, so scenes do not have to be rebuilt. Key names such as "Left Shift" come from the input system.

## Cast and continuity

| Character | Recurring stake |
| --- | --- |
| Irena Vale | Keeps the succession roll, inherits the liability and closes the book. |
| Oren Malk | Records the transfer and may witness its reversal. |
| Director Sable | Wants the chair, even after offering it to someone else. |
| Pell Avra | Makes a nonexistent apartment into a tangible estate. |
| Nima Voss | Turns titles, kitchens and windfalls into meals. |
| Lio Quen | Bargains for a workable journey on a line outside the clock. |
| Taro Esch | Has to cast the city's promises in actual metal. |
| Sera Ilk | Prints a succession that may be missing its last page. |
| Rusk Veil | Sells the Unwritten's empty spaces back to the administration. |

The nine characters and Veyr Radio each have an entry in the cast list of `Lines.json`. A scheduled visitor appears on each morning and evening route. The district schedule is authored. Commuters use local walking loops. No background citizen model, network input or personal records are involved.

## Intercom lines

Edit `Content/Resources/Lines.json`. Each line requires a stable id, a speaker from the cast list and text of up to 180 characters. Speech is gibberish made from the text, so the caption must carry the meaning. A cast entry sets the throat (`hz` 60 to 280, `shape` 0.75 to 1.25, `tremor`, `drive`, `breath`, `nasal`, `echo`), the manner (`rate` -4 to 4, `swing`, `slope` in semitones, `drawl`, `crisp`, `stumble`, `hurry`, `fade`, `tune`, `chime`) and the accent (`sounds`, `vowels`, `endings`). `habits` lists small noises: sniff, tut, hum, tune, sigh, gulp, ahem, clack, puff and grunt. Repeat one to hear it more. `dotnet run --project tools/VoiceLab -- <Lines.json> <folder outside the repository>` writes a WAV for each person and measures them. An EditMode test fails if two speakers become too alike or a line is too quiet or loud. `scene.dusk.Borrowed` plays on day one when the night line runs without its own circuit. Scene lines use `scene.*` ids and tube comments use `rush.*` and broadcast comments use `air.*`. The build stops if one is missing. The id is a card id for an incoming line, card id followed by a dot and zero-based option number for a reaction, `visit.N` for a greeting or `end.Ascension`, `end.Consolidation`, `end.Betrayal` or `end.Collapse` for an outcome. Keep lines brief. The text drives both speech and subtitles. The main scene must still make sense with dialogue muted. Test skip without advancing, rapid replacement, a silent PC and mute with captions.

## Menus, notes and reports

Everything else the interface prints is in `Phrases.json`, one line per phrase: `{"id": "tube.post-cleared", "text": "Post cleared"}`. Edit the text and leave the id alone, because the game finds the phrase by its id.

Numbered gaps such as `{0}` are filled in by the game. `{0:00}` means two digits. A phrase can use its gaps in any order, but it has to keep all of them. `\n` starts a new line. Spaces at the start or end of a phrase are deliberate, as it is joined to another. `./tools/Veyr.ps1 EditMode` checks for missing, unused and duplicate ids and for lost gaps. `Review` finds text that no longer fits.

Edit the words for street signs, rank names and forecasts in `Phrases.json`. The editor places signs and the rules choose which phrase to display.

## Tube deliveries

Edit `Content/Resources/Tubes.json`. There is one entry per shift with a title, five topics of up to nine letters and three orders. An order has a kind (`topic`, `fee`, `damp`, `urgent` or `seal`), a tray (0 Ceremony, 1 Works, 2 Ledger) and text of up to 64 characters that names the tray. A topic order puts its topic in `value`. A fee order puts its limit in `over`. A seal order puts the seal number (0 square, 1 diamond, 2 bars) in `over`. Run `./tools/Veyr.ps1 Check` afterwards. It plays 3,600 deliveries.

## Carbon sheets

Edit `Content/Resources/Carbons.json`. There is one sheet per day with a scene number in `area` (2 lobby, 3 lift on day one only, 4 Records, or that day's street), a position in metres, a `tilt` of 90 to lay it flat, a `turn` for the direction it faces, a hint of up to 90 characters and text of up to 330. The PlayMode sweep fails if a clerk cannot stand somewhere that sees and reaches the sheet.

## Live broadcasts

Edit `Content/Resources/Speeches.json`. There is one speech for each of days two to ten, with a title, a `by` phrase that completes "In a moment … goes out to the whole city", a `voice` from the cast list, three parts and three rules. Rule one starts with part one, rule two with part two and so on. A rule has a kind (`word`, `starts` or `long`), a capitalised `value` or a letter count in `over`, and text of up to 64 characters. Each rule must catch at least three words. `{trams|pigeons}` lets the campaign seed choose one, so any choice has to make sense. `./tools/Veyr.ps1 Check` plays 2,880 broadcasts with a prompt, a late, a mashing and an idle hand and prints how long each speech lasts.

## Change the credits

Edit `Content/Resources/Credits.json`. Each page has a title of at most 30 letters and up to three entries. A label holds 18 letters and its text 190. The checks fail if a page leaves out the owner, the AI assistants, the Unity notice or the typeface licence. The list of what must stay is in `Core/CreditForm.cs`.
