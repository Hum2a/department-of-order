# D99 · Curtain integration

Unity has not compiled this branch. Integration changes reserved for Claude in Gameplay/Session.cs and Flow.cs.

* Travel inside the area unload branch before UnloadSceneAsync call ParkExtras(). Once quarter exists use the following in place of the single setup line, before positioning, keeping the Grounded and Physics.SyncTransforms loop and busy lock intact.
```cs
quarter.Stage();
quarter.bare=menuScene;
quarter.Apply(state,prefs.calm,book,words);
Remember();
Populate(true);
yield return quarter.Settle();
LeaveSheet();
if(menuScene)ReleaseSetup();
```
* Session.Apply keeps quarter.Apply(state,prefs.calm,book,words); Remember(); Populate(false); outside travel. Do not reenter during staging. Choose keeps quarter.Apply(state,prefs.calm,book,words); Populate(false); before stampTime. For settings that only change display or audio, skip this group. Direct city album calls stay synchronous outside Stage. Do not request two streets during one stage.
* Cells start in Awake and advance once per frame. Staged work follows in order. Settled means the queue is empty. SetupPlan checks 3 ms between batches, not inside an individual native call. CombineMeshes stays on the main thread because the current source uses Unity meshes and transforms and worker safety has not been tested. Active geometry stays with the scene. Returned cells and consequence finishes share a 40 MiB inactive cap by reported native size, keyed by scene and cell or saved place data. ReleaseSetup clears parked actors and spare geometry.

## Operation counts from source, not profiler samples

Same office, same day, one stationary counter habit, no spawned extra. Count Quarter-wide placard / citizen searches, new cell GameObjects and CombineMeshes calls only. N is number of cell/finish pairs, H the pairs retained and still alive. Existing prop pieces still cost one object each when attaching a new habit. For an extra, first spawn costs one prefab plus wings, a pooled hit costs neither. Street arrivals add one ordered crowd search on both paths plus consequence objects and one combine per missing finish. Settings reuse that crowd until its root changes.

| Event | Searches old → new | Cell objects old → new | Combines old → new |
|---|---|---|---|
| First arrival | 4 → 2 | N → N | N → N |
| Second arrival after unload | 4 → 2 | N → N | N → N−H |
| Ordinary stamp | 2 → 0 | 0 → 0 | 0 → 0 |
| Last stamp before signing | 2 → 0 | 0 → 0 | 0 → 0 |
| Calm setting | 2 → 0 | 0 → 0 | 0 → 0 |

Compare cold/warm lobby and lift, clock/visitor boards, bare title returning from blackout, calm rain and flags, active visitor order, extra positions and idle phase after reuse, all city solids and Hidden sightlines, delayed floors and final tableaus. Check native retained memory after unload and title, shader and first activation spikes, one unusually heavy finish and crowd wake-up under D98. The pure projection comparison cannot certify these.
