# D98 · Reading the frame ledger

On the main thread keep one FrameLedger per run. At the beginning of Update close the **previous** interval with Frame(elapsedStopwatchMs, GC.CollectionCount(0) - previousCount, previousPlace). Use stable place and cause constants. Skip the first partial frame. Disable via Enable(false) and guard instrumentation and clock reads at the call site when disabled. Use using (ledger.Mark("name")) around synchronous work only. Never carry a span across a yield. Track asynchronous waiting via place, without attributing the native wait to the submission call.

| File and site | Span |
|---|---|
| Gameplay/Session.cs LoadSceneAsync call before yielding the operation | area.load |
| Session activation request and subsequent SetActiveScene separately | area.activate and area.active |
| World/Quarter.cs Awake and Apply bodies | Quarter.Awake and Quarter.Apply |
| Gameplay/Living.cs Populate body | Populate |
| Gameplay/Flow.cs Draw body | Draw |
| Audio/Conductor.cs SetData | music.upload |
| Audio/Foley.cs both SetData calls | foley.upload and ambience.upload |
| Audio/Switchboard.cs AudioClip.Create then SetData | voice.create and voice.upload |
| Gameplay/Air.cs AudioClip.Create then SetData | word.create and word.upload |
| Gameplay/Flow.cs Records.Save and Records.Write | save and settings.write |

Call Report(screenHz) outside measurement. Most recent 8192 frames by default, arithmetic tail means rounded up to whole samples, strict thresholds. Twenty longest rows give sequence and ms. Above 20 ms read place, GC delta, unmarked ms and three causes ranked by exclusive time, each own/total ms including nested work in the latter. Calls with identical names aggregate. Limit 32 deep and 64 distinct names per frame. Excess depth stays in parent, excess distinct names leave residual time. Unmarked can include presentation, scheduling and uninstrumented work. A collection is correlation only.

## Display

Add integer mode, limit, savedWidth and savedHeight (all default zero) to preferences. Construct DisplayPlan with desktop pixels, refreshRateRatio.value and those four fields. Map ScreenKind by name to FullScreenWindow, ExclusiveFullScreen or Windowed. Pass size and mode to SetResolution on change, assign QualitySettings.vSyncCount = plan.VSync and Application.targetFrameRate = plan.Cap. Re-evaluate after monitor or exclusive mode changes. Unlimited alone disables sync. Unknown Hz assumes 60 for planning. Sixty chooses the first whole interval at or below 60 within Unity's four-interval limit. Above 240 Hz, four is the closest supported interval.

Synthetic steady cadence. Judder is RMS ms to nearest positive whole refresh interval, so a steady 120 fps on 100 Hz scores 1.667 ms. Exact missed refreshes show in tails, not this alignment metric.

| Hz | Default fps | Sixty fps | Half fps | Synced judder ms |
|---|---|---|---|---|
|60|60|60|30|0|
|75|75|37.5|37.5|0|
|100|100|50|50|0|
|120|120|60|60|0|
|144|144|48|72|0|
|165|165|55|82.5|0|

Measure real presentation on screen separately.
