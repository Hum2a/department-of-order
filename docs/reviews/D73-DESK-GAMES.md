# D73 — Look & Feel Pass for the Three Desk Games

Branch: `antigravity/D73-desk-games` (no timing, scoring, rules, or localized wording changed).

## Visual Changes Made
1. **Pneumatic Tube (`Gameplay/Tube.cs`)**
   - Added a vertical **pressure gauge** alongside the tube shaft (fills with `rush.Queue.Count / Rush.Capacity`, shifting teal → gold → coral) plus horizontal **brass flange bands**.
   - Third-visit evolution (`state.Day >= 5`): brass frame border and gold flange bands.
   - Instant hit stamp badge (`OK` / `X`) on the landed tray for `0.3s` — shape + text, never colour alone.
   - Result accent bar under the grade seal (`Teal` commended / `Gold` accepted / `Red` noted).
2. **Live Broadcast (`Gameplay/Air.cs`)**
   - Added **sprocket notches** scrolling along the top and bottom edges of the cream paper tape (static in reduced motion).
   - Added a **10-bar VU meter** above the left rail (static mid-bars in reduced motion, red/coral when hurrying).
   - Third-visit evolution (`state.Day >= 6`): gold brass rail frame around the scrolling tape window.
   - Result accent bar under the final grade seal.
3. **Complaints Window (`Gameplay/Grille.cs`)**
   - Framed the complaint slip behind **subtle iron grille bars** and added a **shrinking patience bar** along the bottom edge of the window sill.
   - Third-visit evolution (`state.Day >= 7`): brass frame border and aged-gold grille bars.
   - Clear `OK` / `X` result corner badge on the settled refusal lane (never colour alone).
   - Result accent bar under the final grade seal.

## Sound Cues Requested for Claude
| Game | Exact Moment | Desired Sound |
|---|---|---|
| Tube | Canister drops into queue | Short brass pneumatic *thoomp* + faint air hiss |
| Tube | Correct sort (streak 1–4 / 5+) | Crisp mechanical clack; brighter harmonic chime on streak milestones |
| Tube | Misfile | Hollow tin rattle + short dry buzzer |
| Tube | Pressure gauge enters `crowded` | Soft metallic steam hiss loop |
| Tube | Tube jam | Heavy brass clank + two-tone klaxon |
| Broadcast | Word rolls under needle | Subtle tape-sprocket tick (very quiet) |
| Broadcast | Clean censor cut | Punchy tape-splice *snick* + clean broadcast bleep |
| Broadcast | Innocent word cut | Dull muffled thud + tiny paper tear |
| Broadcast | Last 8 seconds | Quiet studio tally-light relay tick once per second |
| Window | Shutter rises / request slides in | Wooden counter slide + brass bell ding |
| Window | Correct refusal | Heavy rubber stamp *thwack* with short ink squelch |
| Window | Wrong / too soon / smudged | Double-tap dry stamp + muffled sigh/cough |
| Window | Missed citizen | Impatient knuckle-knock on glass |
| All three | Grade 2 / 1 / 0 stamp | Heavy desk seal slam + crisp applause / polite single clap / awkward chair creak |

## Accessibility & Rule Clarity Check
- Nothing is told by colour alone: `OK`/`X` tray/lane badges, `TUBE FULL` label, shrinking patience bars, and text verdicts carry every state.
- Reduced motion (`prefs.calm`) freezes scrolling sprockets, keeps VU bars static, and removes pop/shake motion without losing any information.
- All text uses the existing `Scale*` constants (`ScaleCaption`, `ScaleLabel`, `ScaleChoice`, `ScaleBody`, `ScaleDisplay`) and fits at 120%.
- **Visual strip preview:** `tools/PictureLab/desk-games-strip.html` (start, good move, mistake, last seconds, Grade 2/1/0).
