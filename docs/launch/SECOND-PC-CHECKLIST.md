# A ten-minute test on another Windows PC

For a private test with Humza’s permission. Use a different 64-bit Windows PC, ideally a less powerful one. Allow extra time to copy and check the game. No account or installation should be needed. Keep the copy private.

1. **Get the right copy.** Ask Humza for the ZIP, its 64-character SHA-256 check number and its source revision. Copy the ZIP by USB into a new empty folder. In File Explorer, open that folder, click the address bar, type `powershell` and press Enter. Paste this line and press Enter.

   ```powershell
   Get-FileHash -Algorithm SHA256 -Path *.zip | Select-Object -ExpandProperty Hash
   ```

   Compare all 64 letters and digits, ignoring capitals. Use the ZIP number, not the separate one for the program. **Stop if missing or different.**

2. **Unpack everything.** Right-click the ZIP, choose **Extract All** and use a new folder. Keep **DepartmentOfOrder.exe**, **DepartmentOfOrder_Data**, **MonoBleedingEdge**, the libraries and **source.txt** together. Open **source.txt** in Notepad and compare the revision. **PLAY.md** opens in Notepad too. Don’t run the game inside the ZIP.
3. **Start offline.** Connect a gamepad if available. Turn off Wi-Fi and unplug any network cable with the PC owner’s permission. Double-click **DepartmentOfOrder.exe**. An unsigned copy may say “Unknown publisher” or “Windows protected your PC”. If blocked, asked to install anything or unsure, stop and record the message. Leave security on. Note time to title, version and short revision. If still stuck after 90 seconds, record that first attempt.
4. **Play for ten minutes.** Use **Switch ledger** to find an empty slot. Choose **New campaign**. Cancel any replacement prompt. Walk with WASD, look with the mouse and press E at the Ministry door. Sign in at the left counter, take the lift, see Vale and sit at 04. File a case and remember your choice. Note where you got to even if you never reached the desk.
5. **Quit and continue offline.** Leave the desk using the bottom row. While walking, press Esc and choose **Quit to desktop**. Reopen the game, select the same ledger and choose **Continue**. Press J to check the filed decision. Resuming at an entrance is normal. Record any missing work or save warning.
6. **Try another size and the pad.** Quit again. Open PowerShell as before, this time inside the extracted folder. Run the line below for a smaller window. If already at 720p and the screen fits it, substitute 1920 and 1080.

   ```powershell
   .\DepartmentOfOrder.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720
   ```

   Try the D-pad in menus, A to choose or use, both sticks to walk and look, B to pause. Check text edges and sound. Record “not tried” if no pad. Quit and restore the original network connection.

**Tell Humza** the Windows version, PC model, graphics, size, pad, revision, first launch time, save result and any pause. For a fault, include the last action, expected result, exact message, whether it repeated and a cropped picture without personal details. Keep the save. Do not post logs publicly.

[Controls and saves](../PLAY.md) · [Package and window commands](../../tools/Veyr.ps1) · [D88](https://projects.humza.website/issues/PRJ-2634)
