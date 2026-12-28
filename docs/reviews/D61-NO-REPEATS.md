# D61 - No repeated reaction sentences

Branch `opencode/D61-no-repeats` starts from `origin/claude/D53-menu-feel`, merges the round 2 echo work (`opencode/D46-echoes`), and then merges the pushed punch-up branch `origin/claude/D46-punch-up-picks` (`c524b92`). The only conflict was `Docket.json`; the punch-up replies and numeric changes (`loyaltyBefore` / `trustBefore`) are kept, and the echo edits below are applied on top. Three echoes (`close.3.0`, `open.7.0`, `open.9.1`) were revised again because the new punch-up replies already contained the same joke.

## What changed in `Docket.json`

Only `echo` text changed. No labels, replies, costs, effects, ids, order or numbers were edited by this branch.

| Category | Options | What was wrong |
|---|---:|---|
| Exact duplicate | 53 | `echo` was the same full string as `reply` (the D46 list, applied here). |
| Partial duplicate | 77 | `echo` repeated one or more whole sentences from its own `reply` (for example `rent.1`: reply had the roof/shirts sentences and the echo was those same sentences). |
| **Total rewritten echoes** | **130** | Every option whose echo shared a sentence with its reply. |

After the changes there are **175 unique echoes / 181 unique echo sentences**. No echo sentence appears in its own reply or any other reply, and no two echoes share a sentence. New echo lengths are **29-58 characters** (mean 44.0), against the longest existing echo of 61. The 130 changes and the reason for each are in `docs/reviews/D61-ECHOES.json` and the table at the bottom of this file.

### Worn-out objects and shapes

Counted across all 175 `reply` + `echo` pairs, before -> after:

| Object or shape | Before | After |
|---|---:|---:|
| chair | 16 | 9 |
| tram | 17 | 14 |
| bell | 3 | 2 |
| soup | 6 | 4 |
| spoon | 4 | 3 |
| biscuit | 3 | 3 |
| badge | 2 | 1 |
| echoes starting `The ` | 62 | 53 |
| echoes containing `now` | 9 | 19 |
| echoes containing billed/charged/taxed | 0 | 3 |
| echoes containing fee/bill | 2 | 6 |

The new echoes avoid chair, tram, bell, soup and spoon entirely and were varied away from an all-`The ...` or all-fee shape. Biscuits and the warm badge remain as deliberate running jokes. Some shapes (`now`, fee/bill) still rise across the whole script because 15 fixed D46 echoes and existing unchanged lines use them; this is recorded rather than hidden.

## Campaign repeat simulation

`tools/RepeatLab` plays 600 complete campaigns (including the four menu seeds and four choice policies) through the real `Office.File` / `Office.Advance` state machine and records non-journal display events from the real display rules: Stamp reply, `Flow.cs:373` dispatch echo, `Flow.cs:235` Briefing `Book.Context`, the optional `Flow.cs:67` source `Book.Encounter` note, and `Campaign.cs:62` Evening echo (days 2-9). Journal text is excluded because it is a record and may repeat. `BEFORE` restores the old echoes from `D61-ECHOES.json`; `AFTER` is the current Docket.

| Measure (600 campaigns, journal excluded) | Before | After |
|---|---:|---:|
| Campaigns with any repeated reaction sentence | 600 | 600 |
| Repeated sentence extra occurrences | 52,436 | 26,656 |
| Distinct sentences repeated | 150 | 94 |
| Reply/echo overlap (sentence-campaign cases) | 25,064 | **0** |
| Same echo shown at two or more non-journal slots | 6,415 | 18,319 |
| Edited options chosen at least once | 130 of 130 | 130 of 130 |

**Remaining literal issue:** the text-level reply/echo repeats are gone, but a single chosen `echo` can still be displayed more than once in one campaign because the shipped display rules read the same `echo` at several places (for example `key.1` is read at the two linked briefings, the dispatch line and Evening). Changing echo text cannot remove that; it needs a display-code change (show an echo once per campaign, or give each slot its own line), which is outside this text-only job. The literal D61 line "no campaign shows the same reaction sentence twice, apart from the journal" is therefore **not met for repeated display slots yet**; the 18,319 cases are listed in `tools/RepeatLab/RESULTS.txt`. Only 0 reply/echo text overlaps remain.

## Follow-up: the display change

Dispatch and evening lines now carry only a reaction that no linked briefing or visitor will bring up, and each is told once a campaign (`Book.Dispatch`, `Book.Evening`). On RepeatLab the same 600 campaigns fall from 26,656 to 14,122 repeated occurrences. `Validation/EchoChecks.cs` fails if a dispatch or evening line repeats.

What remains is deliberate: a visitor reacts on the day, and a linked briefing days later opens by recalling the decision it follows from. Without that line the player has to remember a file from days ago. Humza can still ask for each to be told once only.

## Checks and commands

Added `Validation/EchoChecks.cs`, called from `Validation/Program.cs`. It fails if two echoes match, if two echoes share a sentence, if an echo repeats its own reply, or if any echo sentence repeats any reply; its self-test checks that tampered copies are rejected. `EchoLab` was updated to recognise the applied Docket state.

```
dotnet run --project Validation/Verify.csproj
```
Exit **0**. First line: `PASS echo uniqueness: 175 echoes, 181 echo sentences, no echo repeats another echo or any reply (2 tamper checks)`. All existing Verify checks pass unchanged.

```
dotnet run --project tools/RepeatLab/RepeatLab.csproj -c Release
dotnet run --project tools/EchoLab/EchoLab.csproj -c Release
```
Exit **0**; outputs are saved in `tools/RepeatLab/RESULTS.txt` and `tools/EchoLab/RESULTS.txt`.

## Limits

- No Unity editor/build/player or `Hands` run: the prompt said no Unity was needed. The 120% text check is therefore unverified here; lengths are anchored to the longest existing echo (61).
- No person has read the new lines aloud yet; an agent cannot certify that a line is funny.
- RepeatLab samples 600 campaigns and one legal route per choice; it does not enumerate every possible campaign. Multi-slot echo reuse and alarm/offer overrides are as described above.
- The punch-up branch also brings its own unrelated Core/Validation/docs changes into this branch; they are not authored here.

## Before and after: all 130 changed echoes

| Option | Before echo | After echo | Why |
|---|---|---|---|
| `open.2.0` | Pell writes your name in chalk across the coir. | The spare mat is billed to you as a second home. | The reply leaves Pell chalking your name on the mat; this shows the delayed cost of custody as a second-home bill on the mat. Fits the dispatch line after call.2. |
| `rent.1` | Pell opens the roof. Shirts billow over the avenue. | A laundry tax is pinned to every clothesline. | The reply sends the grey shirts back down; the echo shows the delayed petty charge on every clothesline. |
| `rent.2` | The palace sends an umbrella stand. | A household allowance goes to the empty floor. | The reply sends an umbrella stand to the empty state residence; the echo has the empty floor drawing a public allowance. |
| `call.2.0` | She hangs it just above the pot to catch the steam. | Nima keeps a tab for the Ministry's steam. | The reply lets the Ministry eat for nothing and hangs the warrant over the pot; the echo charges the Ministry for the steam it catches. |
| `call.2.1` | Nima adds a chair to the counter in your name. | Your good place at the counter is let by the hour. | The reply reserves the good place in your name; the echo rents it out by the hour while nobody else may sit there. |
| `draft.0` | The laundry dries in half a minute. Its roof lands on a tram. | Works sells the laundry the same wind twice. | The reply has the laundry roof landing on a passenger carriage; the echo has Works charging the laundry twice for the same wind. |
| `draft.1` | Ledger sells the first gust twice. | A meter is fitted to every window latch. | The reply sells the first gust twice; the echo puts a meter on every latch in the ward. |
| `key.1` | Oren seals the file with the cake's only candle. | Oren cuts himself a key to the thirteenth lock. | The reply has Oren sealing the impression; this shows what he does with it next, and sets up the lock seen again on day five. |
| `close.2.0` | Vale pins your dedication over Venn's. | Tenants now pay their stair rent to Vale. | The reply pins your dedication; this shows the stair account following Vale, with the rent paid to her. |
| `close.2.1` | Pell folds it into a small and accurate house. | Pell lets the paper house room by room. | The reply folds the carbon copy into a house; this turns the small paper house into rented rooms, one detail at a time. |
| `open.3.0` | The clock leaves on a child's fare. | The Ministry now opens whenever Quen arrives. | The reply sends the clock off on a child's fare; this shows the delayed effect on the Ministry's opening hour. |
| `open.3.1` | The palace books a minute of thunder. | Every clock stops for a minute at midnight. | The reply books a minute of thunder; the echo makes the city's clocks stop for that minute. |
| `dial.0` | Every clock in the Ring now points at the same pigeon. | A pigeon joins the clock office payroll. | The reply points every clock at the pigeon; the echo puts the pigeon on the public payroll. |
| `fare.1` | Quen punches the cake for a return journey. | Quen keeps the cake overnight as collateral. | The reply punches the cake and keeps the icing as a charge; the echo holds the cake itself as security. |
| `call.3.0` | The auditors take turns reading it aloud. | The auditors bill you for the reading time. | The reply has the auditors reading the blank ticket aloud; this sends the bill for their time to you. |
| `call.3.1` | Rusk thanks you for providing an edition date. | March gains an extra holiday nobody gets to take. | The reply makes tickets valid for a day in March; the echo turns the extra day into a taxed holiday. |
| `sleep.0` | The morning foreman has to issue orders in a whisper. | Each dream is filed before breakfast. | The reply gives the crew a form for every dream; the echo requires the forms filed before breakfast. |
| `sleep.1` | You acquire a secretary who knows all the stops. | Warm hands come out of the crew's wages. | The reply lets the crew warm its hands by appointment; the echo deducts the warmth from its wages. |
| `whistle.0` | The station loses a window to applause. | Glaziers send the ward an invoice for the window. | The reply has the station lose a window to applause; the echo sends the ward the bill for the glass. |
| `whistle.1` | Quen saves one for the first snow. | First snow is due at four in the morning. | The reply saves one blast for the first snow; the echo schedules the snow at the hour the tower wanted. |
| `whistle.2` | The whistle receives a desk and a salary. | The new silence is rented out by the minute. | The reply gives the whistle a salary and leaves nobody hearing departures; the echo sells the silence by the minute. |
| `close.3.0` | Oren draws a small door around the gap. | The tenant's doormat is entered as furniture. | The new reply already charges rent for the gap; the echo adds a separate furniture filing for the tenant's doormat. |
| `close.3.1` | Ledger bills you for the thank-you telegram. | Ledger adds a handling fee to the telegram. | The reply has Ledger billing you for the thank-you telegram; this adds a second, smaller charge for handling it. |
| `open.4.0` | The uniforms begin to soften at the seams. | Guests pay extra to sit in the draught. | The reply seats ward guests in the draught for contrast; the echo bills them a surcharge for the draught. |
| `open.4.1` | The cooks sit down. Dinner has to wait. | Caterers put the dinner inquiry on the public account. | The reply lets the cooks sit and prompts an inquiry; the echo puts the inquiry's dinner on the public account. |
| `salt.0` | For two hours the Ministry improves the soup. | Flavour carries a new tariff from tomorrow. | The reply improves the soup for two hours and bills enjoyers for demolition; the echo adds a tariff on flavour. |
| `salt.1` | Nima puts velvet ropes around the spoons. | Viewing time is limited to one minute per credit. | The reply admits the public to look at the salt for one credit; the echo limits each credit to one minute. |
| `salt.2` | Two identical towers glisten under the lamps. | Cheaper tower bookings run out next month. | The reply lets the public lick the cheaper tower on alternate Thursdays; the echo books it out until next month. |
| `spoon.0` | The forks receive their own bill. | Each extra inch of reach costs one credit more. | The reply rents out long spoons by the reach; the echo adds a separate charge for every extra inch. |
| `call.4.0` | Pell eats quietly and pockets the name card. | Pell's name is engraved at the head of the table. | The reply has Pell pocketing the name card; this makes his place at the head of the table permanent. |
| `call.4.1` | The portrait declines a second helping. | A place is set for the portrait at every meal. | The reply lets the portrait decline a second helping; the echo lays a place for it at every meal. |
| `course.0` | A guard of honour takes turns stirring. | A ticket is required to join the smell queue. | The reply lets the lane queue up to smell the pot; the echo requires a ticket for the queue. |
| `course.1` | Nima renames the evening meal after you. | Washing up falls to the lane. | The reply gives the Ministry the bowls and the lid; the echo sends the washing up to the lane. |
| `bill.0` | Ledger wins by bidding the amount outstanding. | Autographs are redeemed at a quarter of face value. | The reply pays the cooks in autographs; the echo redeems them at a quarter of their face value. |
| `bill.1` | Every kitchen in Lantern sends a clean apron. | Cooks pay the delivery charge on their aprons. | The reply covers the cooks with clean aprons and taxes them as gifts; the echo adds a delivery bill for the cooks. |
| `bill.2` | Your portrait gets the last bun. It goes untouched. | The cooks send your office a bill for their wages. | The reply gives your portrait the last bun; this shows the unpaid cooks sending the missing wages to your office instead. |
| `close.4.0` | Sable tips himself for attending. | Sable's tip is paid from the cabinet's tea fund. | The reply has Sable tipping himself; this names the petty source of his tip, the cabinet tea fund. |
| `close.4.1` | The stain looks a little like a seal. | The stain is registered as the department's seal. | The reply says the stain looks like a seal; this has the department adopt it as an official seal. |
| `open.5.0` | Ilk dates both sheets next Wednesday. | All Ministry ink is now dated next Wednesday. | The reply dates both sheets next Wednesday; this makes every later Ministry document share the same date. |
| `open.5.1` | Oren holds them up to the light and laughs once. | Oren files one sheet and sells the other. | The reply has Oren laughing once at the two sheets; this shows him keeping one copy and selling the spare. |
| `plate.0` | Ilk leaves a little room for a longer title. | Nine streets buy stamps to reach you. | The reply has the post for nine streets delivered to you; the echo makes the streets pay the postage. |
| `plate.1` | The night depot can spell EVEN again. | Other streets must buy their letters back. | The reply calls their letters decorative; the echo makes the other streets buy the letters back. |
| `plate.2` | Ilk fits a tiny hinge above the vowels. | Your surname is rented out by the letter. | The reply lets streets hire your name; the echo rents the surname by the letter. |
| `proof.0` | A small queue forms outside the vault. | A place in the queue costs a credit an hour. | The reply sends people to a queue for a permit kept in the vault; the echo bills them for the wait. |
| `proof.1` | An original now arrives with the milk. | Milk is held as security for the paper. | The reply delivers the permit with the milk and expires it first; the echo holds the milk until the paper expires. |
| `call.5.0` | Your desk owes the Unwritten half a sheet a week. | The Unwritten bills you for every blank line. | The reply puts your desk half a sheet in debt each week; this turns the rent into a meter running on every blank line. |
| `call.5.1` | Rusk crops you neatly at the ear. | Your ear appears in every edition after this one. | The reply has Rusk cropping you at the ear; this puts that ear in every later edition of the paper. |
| `seals.0` | Portrait painters form a deputation about the word ACTING. | Four thousand refused requests are approved at once. | The new reply has portrait painters striking over the word ACTING; this releases the four thousand requests that were refused while the seal was lost. |
| `seals.1` | Ledger lends you a drawer. The knob is extra. | Ledger now rents out the seal by the hour. | The new reply rents you a drawer with an opening charge; this puts the seal itself to work as Ledger's hourly rental. |
| `carbon.0` | Your second payslip arrives in the first envelope. | Soap money is halved again next month. | The reply pays your second salary out of the cleaners' soap allowance; the echo cuts that allowance again next month. |
| `carbon.1` | Vale tests the chair with both feet off the floor. | Cleaners pay for the soap they returned. | The reply gives the cleaners some used soap back; the echo bills them for the return. |
| `carbon.2` | The oath taker asks who will swear for you. | Cleaners must swear again on their own time. | The reply has the cleaners volunteer to swear for you; the echo makes them repeat the oath on their own time. |
| `close.5.0` | Vale returns the pencil with her teeth marks on it. | Vale stays on the roll and draws full pay. | The reply returns the pencil marked by Vale's teeth; this keeps her name on the roll at full pay. |
| `close.5.1` | Vale gets the chair. You get the easel. | The painter bills you for Vale's extra face. | The reply gives Vale the better place and you the easel; this bills you for the extra face in the portrait. |
| `open.6.0` | The second bridge sounds a third lower. | The city now sets its clocks by the lower note. | The reply hears the second bridge a third lower; this makes that lower note the city's new time signal. |
| `open.6.1` | The first row receives padded helmets. | Second-row passengers pay extra for late helmets. | The reply passes the first row's helmets to the second row eventually; the echo bills the second row for the delay. |
| `bell.0` | The foundry starts early for the pleasure of ending early. | Bedrooms in the Ring pay for the early alarm. | The reply starts the foundry early; the echo sends the lost sleep to every bedroom as a bill. |
| `bell.1` | Sable eats slowly to prolong the note. | Ring residents pay for the egg's cooking time. | The reply has Sable eat slowly to prolong the note; the echo charges the Ring for the egg's cooking time. |
| `span.0` | Children sail paper certificates through the gap. | A fence goes up across the gap for investors. | The reply has children sail certificates through the gap; the echo fences the gap for investors. |
| `span.1` | Taro walks across to borrow a cup of sugar. | Taro pays a bridge toll for the sugar. | The reply lets Taro walk across for sugar; the echo turns the cup into a taxed bridge toll. |
| `call.6.0` | The sign reads HERE, AT LAST. | Passengers must ask to get off at HERE, AT LAST. | The reply shows the sign HERE, AT LAST; this makes passengers ask for the new name to leave the vehicle. |
| `call.6.1` | The sign reads DELAYED BY RECORDS. | Tickets to the stop are printed DELAYED BY RECORDS. | The reply names the stop DELAYED BY RECORDS; this prints the joke on every ticket to it. |
| `casting.0` | A pigeon demonstrates that the plinth is accessible. | Visitors pay to admire the empty plinth. | The reply invites the public to admire where Sable isn't; the echo sells tickets to the empty plinth. |
| `casting.1` | The taps run again all over the Ring. Each one drips. | Every dripping tap sends a small invoice. | The reply turns the taps into dripping noses; the echo adds a drip surcharge to every water bill. |
| `hammer.0` | Every girder carries a miniature sun. | Bucket makers pay for the sunshine. | The reply stamps a miniature sun on every girder and bucket; the echo bills the buckets for the sunshine. |
| `hammer.1` | Taro stamps the last one twice, for luck. | A new textbook is printed with the same mistake. | The reply makes the spelling mistake compulsory in schools; the echo prints it into the textbook. |
| `hammer.2` | Ledger keeps the die for your estate. | Your name earns a penny on every bucket. | The reply puts your name on every bucket in the Ring; the echo charges the makers for the name. |
| `close.6.0` | Travellers thaw their gloves on your legacy. | The station now sells tickets to stand near it. | The new reply warms travellers' pies and makes them need a permit; this sells tickets to stand near the station's warmth. |
| `close.6.1` | The books are pleasantly warm for a week. | Station hall pays for the borrowed warmth. | The reply warms the books in the strongroom and tells the station hall; the echo bills the station for the warmth. |
| `open.7.0` | Pell starts forwarding you the weather. | A weather bill arrives at your desk each morning. | The new reply has Pell forwarding rain with postage due; the echo turns the weather into a daily bill rather than repeating the joke. |
| `open.7.1` | Sable issues a warrant for a smaller throne. | The palace is taxed on the walls it does not have. | The reply issues a warrant for a smaller throne; this assesses the minor palace for walls it has never had. |
| `lease.0` | The tree becomes the National Elm of Ledger. | Every leaf gets a tiny tax stamp. | The reply makes the tree a national elm; the echo puts a tax stamp on every leaf. |
| `lease.1` | The smell of onions acquires a right of way. | Every window takes a toll on the smell. | The reply gives the onion smell a right of way; the echo charges a toll at every window it passes. |
| `jar.0` | Rusk returns the ribbon and keeps the pin. | Visitors pay to admire the jars. | The reply makes everyone hand in their jars to be admired; the echo charges visitors a fee to look. |
| `jar.1` | The first returned jar contains a cloud. | One cloud is held until the fine is paid. | The reply fines the cloud in the returned jar for travelling without a lid; the echo detains the cloud until the fine is paid. |
| `call.7.0` | Pell has to move the chimney to hold a vote. | The roof council now meets at Nima's serving hatch. | The reply moves the chimney so the roof council can vote; this moves the council itself to Nima's serving hatch. |
| `call.7.1` | Nima underlines the word OPTIONAL in butter. | The Director now eats everything Nima sends up. | The reply marks the word OPTIONAL in butter; this removes the choice and makes every dish compulsory for the Director. |
| `lift.0` | Pell can order soup without troubling gravity. | Speaking tube costs a credit per floor. | The reply sends Pell's order down the tube without gravity; the echo adds a per-floor charge to the tube. |
| `lift.2` | Nima rides up with the first pot. | Every apology is deducted from Nima's pay. | The reply stops the lift at every floor to apologise to the Director; the echo sends the bill to Nima. |
| `awning.0` | The lane spends its first dry morning outdoors. | Shade under the awning costs a credit an hour. | The reply dries the lane and adds a sunshine surcharge; the echo sells the shade back by the hour. |
| `close.7.0` | She takes the heavier ledger and the better pencil. | The ledger now lists Vale first and you second. | The reply lets Vale take the heavier ledger and the better pencil; this puts her name ahead of yours in the ledger. |
| `close.7.1` | Your chair is worth more empty. | The valuation arrives with an invoice for the visit. | The reply values your place at more when empty; this adds Ledger's charge for coming to value it. |
| `open.8.0` | The passenger list gains a carpenter. | A fare box is bolted to the new door. | The reply adds a carpenter to the passenger list; this charges a fare to use the door the carpenter makes. |
| `open.8.1` | The carriage is excused from moving. | Visitors now pay to look at the carriage. | The reply excuses the carriage from moving; this sells admission to see the carriage that stands still. |
| `glass8.0` | Passengers discover the canal. | The view is sold as a day excursion. | The reply lets passengers discover the canal and face a small charge; the echo sells the view as an excursion. |
| `glass8.1` | The painter works through the night. | Every ticket includes one compliment for the painter. | The reply makes passengers praise the painted sunrise before moving; the echo bills one compliment to every fare. |
| `glass8.2` | Ledger puts a frame around the real thing. | Canal water is sold by the bucket. | The reply frames the real thing and leaves the edges free; the echo sells the water itself by the bucket. |
| `platform.0` | Pell sends an enquiry by return. | Pell lets the platform as a room. The clock is extra. | The reply has Pell send an enquiry about the warm old platform; the echo lets it as lodgings and charges extra for the clock. |
| `call.8.0` | Oren supplies the coat with a badge. | The coat now draws a salary and a pension. | The reply supplies the coat with a badge; this puts the coat on the payroll with a salary and a pension. |
| `call.8.1` | At your example the entire carriage stands up. | Standing passengers pay the same fare. | The reply takes the seats away as surplus; the echo still charges standing passengers the full fare. |
| `route.0` | Your commute now fits under a thumbnail. | Every other route is sold as a blank page. | The reply leaves every other commute off the map; the echo sells them a blank page. |
| `route.1` | Nima sends the evening meal by rail. | Ministry adds a toll at each crossing. | The reply sends Nima's meal past the Ministry twice; the echo takes a toll at each crossing. |
| `route.2` | Ledger caps the line at one revolution. | Repeat passengers must pay again at the door. | The reply makes sleeping passengers begin the loop again at full fare; the echo collects at the door. |
| `coat.0` | Oren hangs it on the peg marked EXPECTED. | The coat is added to the payroll under EXPECTED. | The reply hangs the coat on the peg marked EXPECTED; this enters the coat on the payroll under that name. |
| `coat.1` | Ilk measures the distance from cuff to signature. | The coat is altered. The return ticket is cancelled. | The reply measures the distance from cuff to signature; this makes the alteration void Venn's return ticket. |
| `close.8.0` | The Director wipes a circle in the steam. | The whole window is roped off for the Director. | The reply has the Director wiping a circle in the steam; this reserves the entire window for him with a rope. |
| `close.8.1` | Ledger quietly opens a new book. | The estate is billed for the fare and the view. | The reply has Ledger quietly opening a new book; this bills Sable's estate for both the fare and the view. |
| `open.9.0` | The gears begin turning in the cellar. | Blank pages now outsell the book by lunchtime. | The reply starts the cellar gears turning; this shows the night press turning out blank pages that outsell the book. |
| `open.9.1` | Sable frames the hole between two panes of glass. | The empty frame gets its own ticket office. | The new reply already sells viewings for two credits; the echo adds a ticket office for the empty frame rather than repeating the viewings. |
| `folio.0` | The account shrinks. So does the cabinet. | Even-page weddings are filed as two singles. | The reply leaves even-page couples as friends; the echo bills them as two singles. |
| `folio.1` | The typesetters meet their opposite numbers. | Collecting each other costs one credit. | The reply lets couples collect each other from the front desk; the echo adds a collection fee. |
| `folio.2` | The appendix has its own table of contents. | Footnotes cost one credit a line. | The reply tells anyone missing from the appendix to apply as a footnote; the echo charges by the line. |
| `margin.0` | Ilk has to stand sideways to read the result. | Glasses seller pays for the tiny notice. | The reply shrinks all print and puts the optician's notice smallest; the echo has the seller pay for it. |
| `margin.1` | Ledger keeps the seat warm with a cashbox. | Glasses seller pays for every reprint. | The reply keeps the tiny print and raises the glasses anyway; the echo sends the reprint bill to the seller. |
| `call.9.0` | Rusk takes a receipt for one unspoiled future. | The page comes back late. The fine is a second blank page. | The reply takes a receipt for one unspoiled future; this returns the page late with a fine paid in another blank page. |
| `call.9.1` | Ilk prints an expensive and very good blank. | The blank copy is accepted as the official page. | The reply has Ilk printing an expensive, very good blank; this files the facsimile as the official missing page. |
| `quorum.0` | The chair carries the first motion with a creak. | A new tax applies to every empty place. | The reply carries the first motion and finds it is a tax; the echo extends the tax to every empty place. |
| `quorum.1` | Quen brings two extra trams. | Tea drinkers pay the extra fare at the counter. | The reply brings members in for tea and makes them raise its price; the echo sends the bill to the tea drinkers. |
| `quorum.2` | Both sides of your cushion now say RESERVED. | Both chambers now send their expenses to your office. | The reply leaves your cushion marked RESERVED on both sides; this makes both chambers bill their expenses to your office. |
| `press.0` | Lantern fits by the width of a hair. | Lantern pays again for its own name. | The reply charges the wards by the letter; the echo bills Lantern once more for its name. |
| `press.1` | The title takes up all the lead in the room. | A surcharge is printed where the prices were. | The reply prints tomorrow's price list as a shrug; the echo replaces the prices with a surcharge. |
| `close.9.0` | She writes the first letter and covers the rest. | The roll stays private. Its index is published. | The reply has Vale writing one letter and covering the rest; this keeps the roll private but publishes its index. |
| `close.9.1` | Ilk has to order another alphabet. | The largest line is printed on a fold-out page. | The reply has Ilk ordering another alphabet; this shows the largest line spilling onto a fold-out page. |
| `open.10.0` | Oren places the spare cup between you. | Oren signs as witness on every file you open. | The reply has Oren placing the spare cup between you; this makes him a permanent witness on all your files. |
| `open.10.1` | The Director's office sends back a length of ribbon. | The ribbon is filed as your letter of resignation. | The new reply returns a ribbon and no biscuit; this files the ribbon as your resignation. |
| `seal10.0` | Each step leaves a small red sun. | Every doorstep you pass pays for its stamp. | The reply leaves a red sun at every step and approves everyone; the echo bills every doorstep for a stamp. |
| `seal10.1` | Nima brings the first paper for stamping. | Waiting for the stamp costs a credit a minute. | The reply opens the public desk for five minutes a day; the echo charges waiting by the minute. |
| `seal10.2` | Ledger enters your chair as a permanent expense. | Every applicant pays extra for crouching. | The reply makes applicants crouch for the angle of the armrest; the echo charges each one a crouching fee. |
| `minute10.0` | The clock office puts it in a drawer marked RAIN. | Spare minute is rented out by the hour. | The reply puts the spare minute in a drawer marked RAIN; the echo rents it out by the hour. |
| `minute10.1` | A last tram rattles across the square. | Last passengers are each fined for the ride. | The reply has an unlisted last vehicle rattling across the square and fined; the echo fines every passenger too. |
| `call.10.0` | The Director asks for a glass of water. | Malk's minutes list everyone except you. | The reply has the Director asking for water; this shows Malk's minutes omitting you while everyone else is listed. |
| `call.10.1` | Sable thanks his chair. At length. | The meeting runs three hours. Nothing is decided. | The reply has Sable thanking his place at length; this lets his first word stretch the meeting to three hours with no decision. |
| `ledger10.0` | Ceremony removes the rope. | The school milk pays for the ceremony. | The reply removes the rope and thanks the milk; the echo bills the school milk for the ceremony. |
| `ledger10.1` | Works tightens the last screw. | The thimble comes out of the children's milk fund. | The reply gives the children their milk in a commemorative thimble; the echo charges the thimble to their milk fund. |
| `ledger10.2` | Ledger locks away the original invoice. | Milk is registered as household furniture. | The reply reclassifies the milk as furniture; the echo applies the furniture tax to it. |
| `name10.0` | Sable stands. So do two other people. | Every order now carries Sable's name in red ink. | The reply has Sable and two others stand; this puts his name on every order in red ink, and leads into his brass screws. |
| `name10.1` | The market bell answers the press. | Each ward receives a copy and a bill for the ink. | The reply has the market answer the press; this sends each of the three wards a copy and a bill for the ink. |
| `name10.2` | Your signature dries before anyone can add a word. | Ilk keeps the type set for your signature. | The new reply dries your signature and makes it larger than Sable's; this keeps the type ready to print it again. |
| `close.10.0` | Vale initials the margin. Your names touch. | Vale's name is painted on the door beside yours. | The reply has Vale initialling the margin so your names touch; this puts both names on the door of the office. |
| `close.10.1` | The book closes on the tail of your signature. | The door says OCCUPIED. It does not say by whom. | The reply closes the book on your signature; this leaves the door marked OCCUPIED with no name on it. |
