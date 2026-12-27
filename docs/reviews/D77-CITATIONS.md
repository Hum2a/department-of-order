# D77 - Petty citations

Twenty-four small awards from a government that praises the wrong things. `Core/Citations.cs` holds the list and the rules; the rules read only what a final signed `Shift` already carries (`Tape` flags via `Shift.Flag`, `Outcome`, `Grade`, `Credits`, `Day`, `Signed`, legacy saves). No new saved field is needed.

## The list (8 first-campaign, 8 different-approach, 8 curiosity)

| Id | Kind | Title | Reason | Hint |
|---|---|---|---|---|
| long-appointment | natural | The Long Appointment | For arriving at dawn and finding the chair already warm. | Let the room rise for you. |
| three-keys | natural | Three Keys, One Lock | For sharing a door so fairly that it never opens again. | Give everyone a key and nobody an exit. |
| acting-grace | natural | An Acting Appointment | For being applauded on a square that has mislaid your name. | Let the banners go up for someone. |
| unlit-office | natural | The Unlit Office | For keeping the counter open after the last lamp has gone out. | Serve by firelight. |
| queue-theory | natural | Certificate of Queue Integrity | For keeping a soup queue the same length by screening it off and calling it a bath. | Reclassify the room; leave the queue exactly as long. |
| blue-binding | natural | Provisional Excellence | For approving everything in blue so that nothing could be said to have happened. | Rule that blue is binding. |
| crimson-order | natural | The Crimson Seal of Approval | For insisting on the expensive ink and meaning every drop of it. | Approve the crimson. |
| something-in-tin | natural | The Solvent Clerk's Certificate | For reaching the last day with at least ten credits still rattling in the tin. | Keep something back from the stationers. |
| travelling-desk | approach | For a Desk That Gets About | For installing your travelling desk in a depot that had asked for a bunk. | Never work from home; move the office to the night crew. |
| long-spoons | approach | Services to Soup | For hiring out the long spoons and keeping the distance respectable. | Lend the spoons; keep the reach. |
| second-entrance | approach | For Distinguished Redundancy | For commissioning a second entrance when the first one had never been used. | Build another way in and call it ambition. |
| travelling-office | approach | The Endowed Wanderer's Badge | For endowing a travelling office instead of taking the chair yourself. | Give the chair a suitcase. |
| painted-sunrise | approach | The Painted Sunrise Medal | For ordering a sunrise and getting exactly the one you paid for. | When the windows disappoint, buy a better morning. |
| clapper-keeper | approach | Keeper of the Clapper | For keeping the bell's clapper at your own desk so that nobody else could adjourn. | Hold the small loud part. |
| market-stop | approach | The Pocket Edition Medal | For inserting one market stop into a timetable built for eternity. | Print a small change to a fixed route. |
| middle-ambition | approach | Commissioner's Certificate of Moderate Progress | For reaching the last morning as Commissioner: promoted enough to sign, not enough to stop. | Survive without rising all the way. |
| personal-furniture | curious | For Personalising the Furniture | For commissioning a personal hallmark and then bolting the state seal to your own armrest. | Put your name on two things in the same morning. |
| modesty-triplicate | curious | Modesty in Triplicate | For buying a permanent signature and setting your title in capitals above it. | Sign forever; then print it larger. |
| edible-ministry | curious | Confectionery Administration | For dissolving the west wing and buying an edible replica to remember it by. | If the building is too large, eat it. |
| walking-authority | curious | For Walking With Authority | For fitting the lost seal to a cane so that every step left a small red sun. | Never lift a seal when you can lean on it. |
| same-window-twice | curious | The Twice-Sold View | For purchasing the canal frontage and then selling Ledger the view out of it. | Own the window; sell the view. |
| second-oath | curious | For Taking the Oath Twice | For paying for a second oath before anyone had checked the first one. | Swear again; it is only money. |
| removable-name | curious | For Keeping Your Options Open | For insisting on a removable surname and then signing under your own hand anyway. | Make the name easy to correct; then do not correct it. |
| belt-and-stamp | curious | For a Belt and a Spare Stamp | For filing the shape of your keys with Malk while pawning the seal with Ledger. | Trust Malk with the shape and Ledger with the substance. |

## Rules
`Citations.Earned(book, shift)` checks the final signed `Shift`: outcome (Ascension/Consolidation/Betrayal/Collapse), one or two `Flag(book, cardId)` checks, `Grade`, `Credits`. No rule depends on a real-world date, luck or perfect play. Old/legacy saves evaluate the same way (ignore-at-zero flags).

## Earned file
`CitationStore` keeps one small JSON file (`citations.json`, `{"version":1,"earned":[...]}`) separately from saves and ledgers. `Award(path, book, shift)` adds new ids once, ignores duplicates/unknowns, and returns the ids earned by this campaign. `Load` returns an empty list for a missing or damaged file; `Save` catches all IO errors and writes through a temp file then moves, so a damaged or unwritable file never harms a save. Nothing leaves the PC; caller passes the path.

## Where the game must call it (Claude / D76)
- After a signed campaign reaches its ending and `Finale.Build` is done (when the ending is about to play, or on the personnel file), call `CitationStore.Award(Path.Combine(Application.persistentDataPath, CitationStore.FileName), book, shift)` and keep the returned ids for any short "new citation" line. Do not call in the middle of a shift or during replay/desk-game previews. Calling again for the same campaign is harmless (duplicates ignored).
- D76 page: Antigravity draws `Citations.All` as the cabinet (title, reason, hint, kind label optional), marking ids in `CitationStore.Load(...)`. Earned count out of 24; unearned show hint only. The page needs no personal data.
- No new `Moods.json` entries: citations are paper awards, not spoken lines. No new downloaded art; Antigravity draws the page from the D58/D76 paper style.

## Evidence
`Validation/CitationChecks.cs` (run from `Validation/Verify.csproj`) simulates 4000 seeded random campaigns playing legal choices:
- first-campaign: long-appointment 8.3%, three-keys 39.9%, acting-grace 11.2%, unlit-office 40.6%, queue-theory 49.6%, blue-binding 53.4%, crimson-order 46.6%, something-in-tin 14.1%
- different-approach: travelling-desk 45.6%, long-spoons 56.9%, second-entrance 28.6%, travelling-office 28.5%, painted-sunrise 38.8%, clapper-keeper 31.8%, market-stop 27.9%, middle-ambition 11.4%
- curiosity: personal-furniture 6.1%, modesty-triplicate 12.8%, edible-ministry 28.4%, walking-authority 41.8%, same-window-twice 10.5%, second-oath 32.9%, removable-name 5.6%, belt-and-stamp 24.5%

All 24 earned at least once (5.6%-56.9%), none by everyone. 64 legacy/old-rule campaigns evaluated without error; replay gives identical citations; store handles missing, damaged, duplicate, unknown and unwritable cases; no 6-word shingle repeats anything in `Lines.json` or `Phrases.json`. Command: `dotnet run --project Validation/Verify.csproj` -> exit 0, `PASS citations`, `PASS citation checks: 445 assertions`.

## Not seen in the game
No Unity run; the ending hook and the D76 page are not connected yet. Frequencies come from random legal campaigns, not from people; real players may lean on favourites (`ink`, `glass`) and meet those more often.
