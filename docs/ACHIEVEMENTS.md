# D110 · Achievement register

Stable IDs, wording and pictures (D111) for all 36. In the game since D113: `Gameplay/Awards.cs` gives them, announces them once nobody is busy and keeps them in `citations.json` beside the preferences; `Gameplay/Honours.cs` is the display case. `tools/PictureLab/build-achievements.js` draws one set of pictures for both the case and Steam. Nothing is sent anywhere. Connecting Steam is D112 and needs the owner's Steamworks account. Options are zero-based. Grades come from saved Commend, so a commendation need not mean a flawless run. The window takes priority every third day, otherwise AirOn(day) selects broadcast or post. The tin uses the actual shortfall threshold.

Random frequency uses 500 isolated profiles, seeds 1000–1499, System.Random(110), uniformly selected affordable and rank-eligible choices, independent 75% daily pickup chance and uniform desk grades 0–2 where available. Each group of twenty includes one legacy and one pre-biscuit run. These are synthetic frequencies. Four-endings is zero by construction for single runs and passed on a shared profile with one example of each outcome. The original 24 final sets matched Citations.Earned for every campaign. The verifier encoded and decoded the achievement record after every transition (50,992 times), with separate on-disk migration and damage checks.

| ID | Rule | First possible check | Earned / 500 |
|---|---|---|---:|
| long-appointment | Outcome == Ending.Ascension | Final signature | 45 |
| three-keys | Outcome == Ending.Consolidation | Final signature | 237 |
| acting-grace | Outcome == Ending.Betrayal | Final signature | 63 |
| unlit-office | Outcome == Ending.Collapse | Final signature | 155 |
| queue-theory | glass = 0 | Last required stamp | 235 |
| blue-binding | ink = 1 | Last required stamp | 266 |
| crimson-order | ink = 0 | Last required stamp | 234 |
| something-in-tin | Day == 10 and Signed and Credits >= 10 | Final signature | 125 |
| travelling-desk | sleep = 1 | Last required stamp | 230 |
| long-spoons | spoon = 0 | Last required stamp | 273 |
| second-entrance | ribbon = 0 | Last required stamp | 132 |
| travelling-office | chair = 2 | Last required stamp | 138 |
| painted-sunrise | glass8 = 1 | Last required stamp | 182 |
| clapper-keeper | bell = 2 | Last required stamp | 152 |
| market-stop | route = 1 | Last required stamp | 145 |
| middle-ambition | Signed and Grade == 1 | Final signature | 50 |
| personal-furniture | hammer = 2 and seal10 = 2 | Last required stamp | 27 |
| modesty-triplicate | plate = 0 and press = 1 | Last required stamp | 64 |
| edible-ministry | salt = 2 | Last required stamp | 149 |
| walking-authority | seal10 = 0 | Last required stamp | 194 |
| same-window-twice | rent = 0 and glass8 = 2 | Last required stamp | 63 |
| second-oath | carbon = 2 | Last required stamp | 168 |
| removable-name | plate = 2 and name10 = 2 | Last required stamp | 37 |
| belt-and-stamp | key = 1 and seals = 1 | Last required stamp | 109 |
| first-file | Cases > 0 or later day | First case stamp | 500 |
| first-envelope | Last case in a day picks the offered Bid | Matching stamp from day 2 | 472 |
| commissioner | Grade >= 1 | Morning from day 3 | 498 |
| director | Grade = 2 | Morning from day 7 | 474 |
| post-commended | Tube grade 2 | Result from day 1 | 366 |
| air-commended | Broadcast grade 2 | Result from day 2 | 356 |
| window-commended | Complaints grade 2 | Result from day 3 | 350 |
| steady-desk | All ten Commend entries 1 or 2 | Tenth result | 8 |
| first-carbon | At least one saved carbon | Pickup from day 1 | 500 |
| all-carbons | Ten distinct carbons in one run | Tenth pickup | 35 |
| empty-tin | Biscuit rules and signed with fewer than 2 credits | Any evening signature | 331 |
| four-endings | All four ending bits across slots | Fourth distinct ending | 0 |

## Integration for Claude

Keep one AchievementRecord for the profile across both slots. Load from HonoursFile, OR prefs.endings into Endings and call Achievements.Check(before, state, book, record) after each successful transition. Save the record before delivering, retry false saves without discarding memory, enqueue the returned array once with AchievementNotices.Add. Skip synthetic reviews or isolate them in the review directory. Never run these callbacks during projections or journal replays.

| Site on 676c509 | Call |
|---|---|
| Flow.cs 115 | Resume with null before, reconcile silently. Current rank, tape, sheets and saved grades are recoverable. Earlier demotions or short tins are not inferred from an old save. |
| Flow.cs 215–221 | Capture state before Office.File and check after Persist and updating the endings mask. |
| Campaign.cs 91–94 | Capture before Office.Advance, check after assigning the new morning. Do not use the appraisal forecast at 111. |
| Tube.cs 44–45 | Capture before Office.Award and check after Persist, also covering skip and automatic grade zero. |
| Air.cs 82 and Grille.cs 52 | Both already use EndRush. Use its one shared callback in Tube, never a second notice here. |
| Carbon.cs 48 | Capture before applying the successful pickup and check after Persist. |
| Endings.cs 31 | Replace old Award with a final idempotent Check(null,state,book,record) and save. Keep Honours.cs on CitationStore.Load for the 24 original pieces. |

Call Tick(unscaledDeltaTime, scene, deskJob, speaking, steamRunning, hideLocalWhenSteam) once each frame. Draw the returned group or nothing for null. Blockers pause the current notice. Supply the setting and D111 copy in integration.

No platform library is linked. Pump() is local only by default. For D112 call Pump(adapter,true) on connection to reconcile known IDs, then Pump(adapter) periodically from the same owner thread. Save again when it returns true. Poll while Sending even after disconnect. Worker calls may block without holding play. The adapter must marshal any platform thread requirements, only acknowledge accepted writes, throw on failure and tolerate repeats. An unresponsive worker keeps all pending IDs durable for a later session. Unknown IDs stay local. If reading or quarantining fails, writes are blocked for that instance to protect the original. Reload after resolving the storage fault. The synchronous small local save still needs on-device timing.

The current scheduler interprets saved grades. Prior saves without a job-type field cannot distinguish an obsolete rotation. No claims about platform delivery, notices on screen, Unity compilation or player pacing.
