# Local play log - design only

**Status: design for a future build. It is not in the game yet, adds no setting in this branch, and must be approved separately before code is written.** Until then the host uses the [observation sheet](OBSERVATION-SHEET.md) and timer. Never invent or back-fill a player's answers.

## Purpose

Give the host exact times for screens, skipped lines, desk-game results and day reached without watching the clock or typing during the session. It records **what the game did**; it never records the player's answers, opinions, name or contact details.

## Rules

- **Off by default.** A fresh install and every new campaign writes no play log. The player or host turns it on with an explicit setting: `Settings > Playtest log > Off / On for this session`. It returns to Off on the next launch unless turned on again.
- **Plain local file.** UTF-8 text, line endings `LF`, one file per session, written only inside the game's existing per-user folder: `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\PublicHours\playtest-log-YYYYMMDD-HHMMSS.txt`.
- **No personal data.** The log stores no name, email, contact, Windows user name, machine name, hardware ID, IP address, location, account or free text. The header has a session label `A` to `E` chosen by the host, build version and source revision string only.
- **Nothing sent anywhere.** No network code, upload, telemetry or sharing. The file stays on that PC until the host deletes it.
- **Player control.** A visible notice when logging starts says "Local play log on. It stays on this PC. Ask the host to turn it off or delete it at any time." Turning it off stops writing immediately; the host can delete the file after the session.
- **No effect on the game.** Logging failures never block play, never change saves, scores, timers or choices. If the folder is not writable, play continues and the setting shows "could not write log".
- **No journal/reading capture.** It records event names and times, not story text or player speech.

## Where the host finds it

Design setting screen: `Settings > Playtest log` shows the exact path above, an **Open play log folder** button, the current On/Off state, and **Delete log**. The observation sheet header carries a blank to write the file name. The game never copies the log into the repository. Hosts copy only times and counts into notes; delete the raw log when finished unless the player agreed to keep it.

## File format and events

First three lines are a fixed header, then tab-separated rows. Example (times are illustrative format only):

```
DEPARTMENT OF ORDER PLAY LOG 1
session=A  build=0.8.2  revision=<source.txt value>  started=2026-12-27T14:00:00  logging=on
elapsed_ms  event  fields
0  session_start  input=keyboard_mouse  text_scale=100  resolution=1920x1080  offline=1
...
4210  scene_enter  scene=title
...
```

| `event` | `fields` (fixed keys only) | When |
|---|---|---|
| `session_start` | `input`, `text_scale`, `resolution`, `offline` | Log enabled at launch |
| `settings_change` | `key`, `value` | Input, text scale, reduced motion, contrast, subtitle or audio level changed |
| `scene_enter` / `scene_exit` | `scene` (`title`, `intro`, `street`, `lobby`, `lift`, `office`, `terminal`, `scene`, `review`, `credits`) | Screen change |
| `day_start` / `day_end` | `day`, `clock_minutes`, `grade`, `credits` | Closed report signed |
| `card_open` | `day`, `card_id`, `elapsed_ms_on_card` | A case or report opens |
| `choice_filed` | `day`, `card_id`, `option_index`, `ms_since_open` | A choice is accepted |
| `card_left` | `day`, `card_id`, `ms_on_card` | Player backs out without filing |
| `duty_result` | `day`, `kind` (`tube`, `broadcast`, `window`), `grade`, `duration_ms` | Desk activity ends |
| `text_skip` | `line_id` (opaque cue id or `scene`) | Player uses Skip on a spoken line or cutscene; no text stored |
| `journal_open` | `day`, `page` | Journal opened |
| `ending` | `outcome`, `day`, `grade` | Final review reached |
| `session_stop` | `reason` (`quit`, `stopped`, `crash` if recovered next launch) | Session ends or logging disabled |
| `logging_off` / `logging_on` | none | Host or player toggles during session |

Skipped-line counts can be totalled from `text_skip`; screen times from `scene_enter`/`scene_exit`; first-shift time from `session_start` to first `scene_enter scene=street_after_first_report` (or the matching day-1 report/return pair). No text is generated from player speech and no answer is ever written.

## Future acceptance checks (when approved)

1. Fresh install and new campaign create no log file; default setting is Off.
2. Turning On writes a file only in the path above with the fixed header and events; no field contains free text or identifiers.
3. All rows have monotonic `elapsed_ms`; switching Off stops writing immediately; existing save files remain byte-identical.
4. With networking disabled the log is identical; the process makes no connection for logging.
5. The Settings page displays the exact path and Open folder works on Windows 10/11; Delete log removes the file.
6. If writing fails, the game continues and shows the failure note.
