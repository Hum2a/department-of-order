# Open the game on another PC

Exact steps for the host when using a second Windows PC (for example a playtest on another machine or an offline session). The game is a private campaign build: use only the checked ZIP Humza gives you, do not share it, and do not create accounts or upload it anywhere. No installer, Unity Editor or internet connection is needed.

This branch is documents-only and did not make or verify a build. Ask Humza for the ZIP that passed the latest checks and its SHA-256 (see the current [PLAY.md](../PLAY.md) and release note for the version name).

## 1. Check the PC and the ZIP

- Windows 10 or 11, x64. Have a controller ready if that is the input for this session.
- Copy the approved ZIP from Humza by USB stick or another private transfer you both agreed. Never use a public link or public repository upload.
- Compare the ZIP's SHA-256 with the value Humza gives you with that build (Hand-off / release note). In PowerShell on the second PC, in the folder that contains the ZIP (use the actual ZIP name Humza gave you):

```powershell
$zip = 'DepartmentOfOrder-<version>-win64.zip'   # replace with the actual file name
(Get-FileHash -Algorithm SHA256 -LiteralPath $zip).Hash
```

If the hash differs, stop and tell Humza; do not run it.

## 2. Extract the whole archive

1. Use File Explorer: right-click the ZIP > **Extract All...** > choose a new writable folder, for example `C:\Playtest\DepartmentOfOrder` > **Extract**.
   Or PowerShell (after setting `$zip` from step 1): `Expand-Archive -LiteralPath $zip -DestinationPath C:\Playtest\DepartmentOfOrder`.
2. Do not run `DepartmentOfOrder.exe` from inside the ZIP. Keep `DepartmentOfOrder.exe`, `DepartmentOfOrder_Data`, `MonoBleedingEdge`, the Unity runtime DLLs and `source.txt` together in the extracted folder.
3. Confirm `source.txt` exists and `DepartmentOfOrder.exe` is in the same folder as `DepartmentOfOrder_Data`.

## 3. Offline launch (first try on the second PC)

1. Disconnect the internet before launching (turn Wi-Fi off and unplug Ethernet, or use the PC's airplane mode). Keep it disconnected for the whole first shift to test offline play.
2. Double-click `DepartmentOfOrder.exe` (or right-click > Open). No Account, login or install prompt should appear.
3. Windows may show a blue **Windows protected your PC** / SmartScreen warning because this is an unsigned local build. Check the app name and publisher; if the hash from step 1 matched Humza's value, choose **More info** > **Run anyway**. Do not turn off Windows security globally. If the hash was not checked, do not run it.
4. The window opens at the title screen. Read the version and short source revision on the title; compare with the hand-off. If the window is too large, close it and launch:
   `DepartmentOfOrder.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720`.
5. Let the host do the 10-minute set-up check: title appears, New campaign opens, sound works, mouse/keyboard or controller responds; then close cleanly to title/desktop.

## 4. Run the session

Follow the [host guide](HOST-GUIDE.md). Start the timer at 00:00, read the [consent note](CONSENT.md), and record notes under **Player A-E only**. Do not write down the Windows user name or any email shown by Windows.

If the game will not start: first confirm you extracted the **whole** ZIP and kept the EXE beside its Data folder. If it still fails, collect the on-screen message (and `Player.log` if present) for Humza and use the first PC if needed. Private logs stay off the repository. Never install extra runtimes or downloads without Humza's approval.

## 5. Saves, logs and closing

- Saves and preferences are written under `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\PublicHours` (see [PLAY.md](../PLAY.md)). Do not copy another player's save into this folder.
- `Player.log` (troubleshooting only) is under `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\`; keep it private.
- Exit with the game's pause menu/Quit or close the window; confirm it closes cleanly. The local play log described in [PLAY-LOG-DESIGN.md](PLAY-LOG-DESIGN.md) is **not implemented yet**; there is no play log file in this build.
- On a borrowed or shared PC, delete `C:\Playtest\DepartmentOfOrder` and only the test saves/preferences you created after saving any anonymised notes, so the next player starts fresh. Do not delete files that were already there.
