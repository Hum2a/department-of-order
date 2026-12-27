# The play log

An optional record of what the game did and when, so the host can watch the player instead of the clock. It never records names, answers, opinions or anything a player says. Use the [observation sheet](OBSERVATION-SHEET.md) for those.

## Use it

1. Tell the player and get their agreement with the [consent note](CONSENT.md).
2. In the game, open **Settings** and turn on **Play log for a host**. A notice shows the file name.
3. Turn it off there, or just quit. It is always off when the game starts.
4. Find the file in `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\PublicHours`, named `play-log-` with the date and time.
5. Copy the times you need, then delete the file unless the player agreed to keep it.

Nothing is sent anywhere. If the file cannot be written, the game says so and carries on. The log never touches saves or scores.

## What is in it

Plain text. After the heading, each line has the time in thousandths of a second since the log was turned on, the event and its fields, separated by tabs.

| Event | Fields | When |
|---|---|---|
| `start` | game revision, text size, contrast, reduced motion | The log is turned on |
| `place` | area number | A street, lobby, lift or office opens |
| `screen` | name, day, case | Any screen opens, including pause and settings |
| `choice` | day, case, option (0 is the first), ms since it was opened | A choice is filed |
| `game` | day, kind, result (0 to 2, or skipped) | A desk game ends or is skipped |
| `scene` | name, day, length in ms, skipped | A staged scene ends |
| `voice-skipped` | day | The player skips a spoken line |
| `comfort` | text size, contrast, reduced motion | Settings is closed |
| `ending` | name | The last choice settles the ending |
| `stop` | off or quit | The log closes |

Area numbers: 1 Archive Quarter, 2 lobby, 3 lift, 4 records office, 5 Lantern Ward, 6 Iron Ring. Time in each screen is the gap to the next line. A crash leaves the log without a `stop` line.

`Core/PlayLog.cs` holds the only events and fields allowed and refuses anything else, including spaces, addresses and paths.
