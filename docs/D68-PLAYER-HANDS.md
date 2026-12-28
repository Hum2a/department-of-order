# D68 — A clerk's own hands (PRJ-2640)

**Source and software proof only.** The D68 art is original cut-paper geometry projected from the player's eye, not a downloaded model, image generation, texture, rig, camera recording or Unity screenshot. Nothing changes the campaign or its input. The engine checks belong to Claude.

![Eight actions, three cuff ranks and page margin source projection](media/d68-hands-proof.png)

![Actual 1280x720 geometry projection on historical repository backgrounds; these are not in-game D68 captures](media/d68-hands-720p.png)

## What is built

One `PlayerHands : MaskableGraphic`, plus its deterministic `PlayerHandsPlan` drawing. The geometry is made from the existing `Grips.Taking` and `Grips.Stamping` short joint pieces, with individual poses, wrist/forearm folds, pointed fingers, prop shapes and cuff cuts. The projection has opaque, depth-sorted, flat-colour faces, not articulated high-poly fingers or lighting-dependent materials. A hand reaches from the right margin, changes pose to contact, withdraws and disappears. The stamp comes down; the receiver rises; the paper turns; the drawer pulls; the biscuit has an actual baked edge and crumbs. The hand is a screen-space foreground gesture, not physically aligned to a door handle or world surface. No camera motion, collision, hand-held item state, physics, new material, texture, scene/prefab or input handler.

| Action | Duration | Physical read |
| --- | ---: | --- |
| Door | .42 s | broad open palm |
| Lift | .34 s | extended index |
| Paper | .54 s | layered report/carbon, small printed lines |
| Stamp | .38 s | existing fist and red rubber block, dipping strike |
| Telephone | .64 s | angular receiver lifted up |
| Biscuit | .72 s | golden biscuit pinched between digits |
| Bulletin | .52 s | point and read |
| Drawer | .47 s | low curled grip and pull |

Clerk: grey frayed sleeve with pale loose threads. Commissioner: pressed teal sleeve, pale cuff/seam and brass button. Director: ludicrous crimson sleeve, broad golden cuff, three gold rows and seal. Ink after a bad shift darkens fingertips. No changes to player skin, ranks or game rules.

The small page lane stands upright so the stamp and telephone remain legible at 720p. At narrow aspect ratios the page hand is intentionally smaller than a walk hand to protect the text and picture. World lane in 1280x720 reference coordinates is x=906 to right edge, y=310..642; it leaves the walking target ending at 876, guide beginning at 654, header, reticle and subtitle untouched. Page lane x=1185 to right edge, y=228..620 leaves page body, stamped picture (currently max x=1104) and captions clear. CanvasScaler Expand widens that margin at 21:9 rather than squeezing text at 16:10. Hand graphic does not intercept mouse events and has no raycaster. The original page backdrop remains below it, the independently sorted shout and veil remain above it. The explicit page-settled gate prevents rendering atop outgoing/incoming text; it times out and omits the action rather than holding up play. The choosing-card picture sidebar can extend into that margin, so only use page hands on the stamped receipt or on a genuinely picture-free telephone call or memo (otherwise quietly omit the hand). As future pictures/layouts join, keep that condition.

## Every currently usable target

`PlayerHandsPlan.TryTarget(id, area, out action)` knows every authored ID, including the runtime carbon. `ForTarget` is the convenience function. Unknown means None, never a gameplay blocker.

| Target | Gesture | Integration condition |
| --- | --- | --- |
| door | Door | before successful entry |
| back | Lift in Records (4), otherwise Door | before valid transit |
| up, ride | Lift | only after check-in / valid lift activation |
| check | Paper | first attendance registration only |
| desk | Paper | only when actually opening paperwork (page, only if picture-free; skip for desk duty) |
| ledger, carbon | Paper | after successful open/pickup; page when a memo opens |
| post, ticker, decree, stone, pot, bell | Bulletin | pointing/reading, not tearing a sign off |
| shelf | Drawer | open/read the drawer |
| source, oren, vale, window | None | speech or looking out the window is not a physical grab |
| biscuit (reserved) | Biscuit | if/when the owner adds an actual prop interaction; there is currently **no** player biscuit target. Do not fake an interaction or make a second in-game economy. |

Stamp and telephone are **accepted menu actions**, not scene Target IDs. Use the stamp after `Office.File` successfully changes state; never for blocked choices. Raise receiver when intentionally taking a call, not per caption, every redraw, or resuming pause. Biscuit gesture available but no fictional player action currently exists; Claude needs to place an optional story prop if that action is wanted in game. Don't make the clerk eat money from the Director's tin or change the biscuit rule.

## Join in Session (Claude, not edited here)

1. Add a field `PlayerHands playerHands;`. After `ui.Init()` call `playerHands = PlayerHands.Create(ui.GetComponent<Canvas>());` exactly once. No rebuild or scene generator needed.
2. Add a preference bool `hideHands` (default false; old preferences deserialize as visible), add a clear labelled toggle to existing comfort options with Antigravity. Existing reduced-motion mode turns gestures off completely. Use existing SavePrefs. Reconfigure at Apply and after state changes (one call can also occur before Play): `playerHands.Configure(!prefs.hideHands,prefs.calm,state.Grade,state.Sulk>0 || (state.Day>1 && state.Yesterday==District.Blackout) || (state.Signed && state.Street==District.Blackout));`. This means visible ink after a poor shift, including a current signed blackout. It's cosmetic only.
3. After checking the ordinary conditional gates in Flow.Use, call `playerHands.Play(PlayerHandsPlan.ForTarget(target.id,area), overPage);` on an accepted physical object use. For opening a page determine `overPage=true` only if its reserved margin is empty. Do not play Paper when a large side illustration occupies it; the existing world gesture can also be used before the menu opens, canceled on the menu transition. Use the more specific `PlayerHandsPlan.Action.Stamp` in the accepted File branch **after** Show(Mode.Stamp); `Telephone` on an intentional take-call branch after Show(Mode.Card), when no sidebar is present. `Biscuit` only after a real explicit biscuit target is accepted. Proceed with the existing game action immediately.
4. Each LateUpdate supply `playerHands.SetPageSettled(!ui.Moving && marginClear);` for page actions. Determine marginClear from the current actual page layout; for current Stamp it is true, for a simulated call or notes with no side picture true; for a choosing case picture false. Avoid any new waiting coroutine. The visual itself waits at most .43 s for the moving page and cancels if it doesn't settle. The player's action, save and menu are **already finished**. On any further confirm while the hand is acting call Cancel (or invoke Play on a subsequent physical action: it cancels), then keep normal input behavior. Cancel on opening Pause/Options, title, ending/scene, ledger, other nonphysical modal screens, or when the page is dismissed/partner changes. For doors/travel the veil covers the tail; never hold Travel for the gesture. World actions are valid only in Walk; cancel them rather than drawing over a different page during a transition.
5. No hand state is serialized. Destroying the canvas destroys the one graphic; no dynamic materials, textures, native clip or independent camera. Cancel during teardown if not already destroyed.

## Checks and estimates

Run `dotnet run --project Validation/Verify.csproj`. The optional environment variable `VEYR_D68_PROOF=1` outputs JSON in ignored Builds/D68; then `./docs/media/d68-hands-proof.ps1` creates two illustrations **from those exact projected runtime faces**. No picture synthesis or manual painting. The script's original backgrounds are the already checked-in repository 0.2.0 screenshots and are marked historical.

Validation reads the current scene generator Spot calls, including ternary check/vale and runtime Carbon; rejects unexpected missing IDs, checks all 19 ids in six areas, validates 28,512 combinations of action, aspect, rank, ink, page/world and time. All face corners finite and in the protected rectangles; every animation starts and ends empty; duration in .3–.8 seconds. Peak 26 parts and 160 rendered triangles across all checked states, hard bound 192 four-vertex faces / 384 triangles, independent of campaign. The mesh buffers contain no retained per-frame data: parts and projection arrays allocated once, at most 320 vertices in the observed peak. One canvas renderer, no texture, no independent camera, no added world objects. Approximate geometry + helper buffers under 0.1 MiB (the engine may reserve more; no measured frame or memory claims).

Existing installed Unity-reference Roslyn response files compiled the project source without opening Unity, no new imports/downloads. Actual player behavior still needs verification.

## Claude's engine acceptance

- Run Check, EditMode and PlayMode; no selective rebuild required because this is a runtime canvas graphic. Build and Review at 720/1080 including 120% type and high contrast, plus 16:10 and 21:9 real windows.
- Capture every action at contact when **actually connected**. Inspect hand/cuff/prop/no clipping, stamp legibility in the small page margin, door gesture relative to the actual interaction location, text and picture safe margins, including flying page transition, title/ending, stamps with 5 current artwork layouts, and telephone caption. Test hidden and reduced-motion preference, reload preferences, repeat/rapid E or controller press skips the rest with no delayed or duplicated interaction. Test mouse clicks and normal pause.
- Verify a day-one route plus rank promotion/demotion and a bad-day ink example; confirm no input latency, state change, camera movement, voice interruption, or accumulation over a full campaign. Profile active hand versus idle at 720/1080; do not buy additional assets. Humza decides if the animation timing/visuals feel right.
