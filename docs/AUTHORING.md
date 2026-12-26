# Writing the Veyr docket

Open **Veyr → Docket inspector** in Unity. Select JSON to locate `Assets/DepartmentOfOrder/Content/Resources/Docket.json`. Keep it in UTF-8. The inspector reloads directly from that file, previews option costs and text, and lets you jump to and from earlier references. After a change click Reload and validate, then run `./tools/Veyr.ps1 Check`. A build also exports the English key list to the ignored `Logs/en.tsv`. That file is a reference for editing. There is no in-game language switch.

## A change without code

1. Find `salt` in day four. Change the resolution text in an existing option, or add a third option to a two-option card such as `spoon`. Duplicate an option object, change the label, reply and echo, then adjust its costs and patron. JSON uses commas between options and none after the last.
2. Preview the choice and click through to its follower. For a new case in the current calendar replace an existing case in place. Keep that position's ID if it remains the same piece of continuity. Changing an ID requires updating its links and planning a ledger migration. Early cards also have named references in Flow.
3. The calendar has one ordered entry per day. Each needs a title, area, news, update, source and rumour. Area 1 is Archive, 5 is Lantern and 6 is Iron. The initial shift has eight cases. The other shifts have four per day plus check-in, an interruption and a signed appraisal. Replacing a dialogue uses the same fields and a nonempty speaker. Ending identifiers are report or close.N.
4. Each card has a unique stable id, day, title, body, speaker and two or three options. An optional link points to an earlier id. The earlier choice's echo leads into the later card. Every option needs a label, reply and echo. Cost is a debit. Negative cost adds credits. The other five deltas are signed. Patrons are 0 for none, 1 for Ceremony, 2 for Works and 3 for Ledger. Rank is the minimum grade from 0 to 2. Always provide a free option open to a Clerk. Day One's omitted day defaults to 1.
5. Keep a tight paragraph after combining the optional earlier echo, opening news and body. Preview both compact and enlarged terminal settings. Credit and rank restrictions must be clear even in monochrome.
6. Run the pure checks and Unity suites. Rerun the player after changing choices or costs. Preserve stable option ordering. The four scripted paths use seed 391. New choices can change the outcome distribution, and changing the number of files requires updating quotas, migration and fixtures.

English keys follow `day.N.news`, `card.ID.body` and `card.ID.INDEX.reply`. The same pattern covers speakers, title, options and follow-up lines. Keys are exported in ordinal order. UI and the original conditional banter still live in C#.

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

The nine voices use text. Some appear on the phone or in reports only. Nima and Lio also have optional conversations in their wards. The district schedule is authored. Commuters use local walking loops. No background citizen model, network input or personal records are involved.
