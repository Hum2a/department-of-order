# Steam Cloud settings

Steam can copy the save files itself (Auto-Cloud). The game needs no change. Enter these under **App Admin → Cloud**, then publish the Steamworks changes.

| Setting | Value |
|---|---|
| Byte quota per user | 10485760 (10 MB; saves are a few kilobytes) |
| Number of files per user | 20 |

Add one root path for each file:

| Root | Subdirectory | Pattern | OS | Recursive |
|---|---|---|---|---|
| WinAppDataLocalLow | `Veyr Works/Department of Order/PublicHours` | `campaign-1.json` | All | No |
| WinAppDataLocalLow | `Veyr Works/Department of Order/PublicHours` | `campaign-2.json` | All | No |
| WinAppDataLocalLow | `Veyr Works/Department of Order/PublicHours` | `campaign-3.json` | All | No |
| WinAppDataLocalLow | `Veyr Works/Department of Order/PublicHours` | `citations.json` | All | No |

These are the three campaigns and the honours. Leave out `campaign-preferences.json` (settings that suit one PC), the `.bak` copies and `play-log-*.txt` (private, off by default). Don't use `campaign-*.json`, which would include the preferences.

**Never change the company or product name in the Unity project after release.** Both are part of this path.

Two people using different Steam accounts under one Windows login would share saves. The game can't tell them apart until it is linked to Steam (D112).

**Test before ticking Steam Cloud on the store page.** Play a shift on one PC and quit. Install on a second PC and Continue. Then play on, quit, and check the first PC. An honour earned on either should show on both.
