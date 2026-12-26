# Writing the Veyr docket

Open **Veyr → Docket inspector** in Unity. Select JSON to locate `Assets/DepartmentOfOrder/Content/Resources/Docket.json`. Keep it in UTF-8. The inspector reloads directly from that file, previews option costs and text, and lets you jump to and from earlier references. After a change click Reload and validate, then run `./tools/Veyr.ps1 Check`. A build also exports the English key list to the ignored `Logs/en.tsv`. That file is a reference for editing. There is no in-game language switch.

## A change without code

1. Find `salt` in day four. Change the resolution text in an existing option, or add a third option to a two-option card such as `spoon`. Duplicate an option object, change the label, reply and echo, then adjust its costs and patron. JSON uses commas between options and none after the last.
2. Preview the choice and click through to its follower. For a new case in the current calendar replace an existing case in place. Keep that position's ID if it remains the same piece of continuity. Changing an ID requires updating its links and planning a ledger migration. Early cards also have named references in Flow.
3. The calendar has one ordered entry per day. Each needs a title, area, news, update, source, rumour, visitor, topic, opening and after. The topic names a decision from that day. Its headlines array needs one distinct newspaper headline per option in the same order. Keep each to two lines of up to 15 characters, using \n for a line break. The after text follows the actual ruling, so read it after every option. Regenerate if visitor identity or area changes. Days two through ten have two offers matching options 0 and 1 of the fourth case. Area 1 is Archive, 5 is Lantern and 6 is Iron. The initial shift has eight cases. The other shifts have four per day plus check-in, an interruption and a signed appraisal. Replacing a dialogue uses the same fields and a nonempty speaker. Ending identifiers are report or close.N.
4. Each card has a unique stable id, day, title, body, speaker and two or three options. An optional link points to an earlier id. The earlier choice's echo leads into the later card. Every option needs a label, reply and echo. Cost is a debit. Negative cost adds credits. The other five deltas are signed. Patrons are 0 for none, 1 for Ceremony, 2 for Works and 3 for Ledger. Rank is the minimum grade from 0 to 2. Always provide a free option open to a Clerk. Day One's omitted day defaults to 1.
5. Keep a tight paragraph after combining the optional earlier echo, opening news and body. Preview both compact and enlarged terminal settings. Credit and rank restrictions must be clear even in monochrome.
6. Run the pure checks and Unity suites. Rerun the player after changing choices or costs. Preserve stable option ordering. The four scripted paths use seed 391. New choices can change the outcome distribution, and changing the number of files requires updating quotas, migration and fixtures.

English keys follow `day.N.news`, `card.ID.body` and `card.ID.INDEX.reply`. The same pattern covers speakers, title, options and follow-up lines. Street copy is keyed under day.N.headline.INDEX and speech under line.ID.caption and line.ID.speaker. Keys are exported in ordinal order. UI and the original conditional banter still live in C#.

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

Edit `Content/Resources/Lines.json`. Each line requires a stable id, a speaker from the cast list and text of up to 180 characters. A cast entry sets the Windows profile (0 through 5), rate (-4 through 4), pitch (-10 through 10), playback shape (0.75 to 1.25), murmur pitch in hz (70 to 280) and the amounts of tremor, drive, breath and echo. An EditMode test fails if two speakers become too alike or a line is too quiet or loud. Scene lines use `scene.*` ids and tube comments use `rush.*` and broadcast comments use `air.*`. The build stops if one is missing. The id is a card id for an incoming line, card id followed by a dot and zero-based option number for a reaction, `visit.N` for a greeting or `end.Ascension`, `end.Consolidation`, `end.Betrayal` or `end.Collapse` for an outcome. Keep lines brief. The text drives both speech and subtitles. The main scene must still make sense with dialogue muted or speech unavailable. Test skip without advancing, rapid replacement, a silent PC and mute with captions.

## Tube deliveries

Edit `Content/Resources/Tubes.json`. There is one entry per shift with a title, five topics of up to nine letters and three orders. An order has a kind (`topic`, `fee`, `damp`, `urgent` or `seal`), a tray (0 Ceremony, 1 Works, 2 Ledger) and text of up to 64 characters that names the tray. A topic order puts its topic in `value`. A fee order puts its limit in `over`. A seal order puts the seal number (0 square, 1 diamond, 2 bars) in `over`. Run `./tools/Veyr.ps1 Check` afterwards. It plays 3,600 deliveries.

## Carbon sheets

Edit `Content/Resources/Carbons.json`. There is one sheet per day with a scene number in `area` (2 lobby, 3 lift on day one only, 4 Records, or that day's street), a position in metres, a `tilt` of 90 to lay it flat, a `turn` for the direction it faces, a hint of up to 90 characters and text of up to 330. The PlayMode sweep fails if a clerk cannot stand somewhere that sees and reaches the sheet.

## Live broadcasts

Edit `Content/Resources/Speeches.json`. There is one speech for each of days two to ten, with a title, a `by` phrase that completes "In a moment … goes out to the whole city", a `voice` from the cast list, three parts and three rules. Rule one starts with part one, rule two with part two and so on. A rule has a kind (`word`, `starts` or `long`), a capitalised `value` or a letter count in `over`, and text of up to 64 characters. Each rule must catch at least three words. `{trams|pigeons}` lets the campaign seed choose one, so any choice has to make sense. `./tools/Veyr.ps1 Check` plays 2,880 broadcasts with a prompt, a late, a mashing and an idle hand and prints how long each speech lasts.
