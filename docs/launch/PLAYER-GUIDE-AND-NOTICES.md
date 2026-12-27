# Department of Order — Player Guide, Privacy, Draft Terms & Help

> **DRAFT — Not legal advice. For Humza to review before any public release (D89).**

## 1. One-Page Player Guide
- **Goal:** Work ten shifts (08:00–16:10 each) in the fictional city of Veyr. Read each dossier, pick a decree, play or skip the mid-shift desk duty, and walk the streets to see what your choices did.
- **Controls:**
  - **Menu / Case:** `Arrow Keys` / `WASD` / Mouse / `D-Pad` to move · `Enter` / `Space` / Click / `A` to confirm · `Esc` / `B` to pause or go back.
  - **Walking:** `WASD` / Left Stick to move · Mouse / Right Stick to look · `Shift` to sprint (toggleable in Settings) · `E` to interact.
  - **Desk Games:** `Left / Down / Right` (or rebindable keys / D-Pad / click) for **Tube** and **Window**; `E` / `A` / click for **Broadcast** cut.
- **Comfort Options (Settings):** Text size (`100%`–`120%`), High Contrast, Reduced Motion, Desk Rush speed (`Standard` / `Relaxed` / `Skip`), Volume sliders (`Score`, `Effects`, `Atmosphere`, `Dialogue`), Key rebinding.

## 2. Privacy Note (Draft)
- **What is saved:** Your campaign progress, settings, earned citations (`citations.json`), and (only if you turn it on in Settings) an optional local play log.
- **Where it is saved:** Strictly on your own PC under `%USERPROFILE%\AppData\LocalLow\Veyr Works\Department of Order\PublicHours\`.
- **What leaves your PC:** **Nothing.** The game makes zero network calls, creates no accounts, uses no analytics or telemetry, and contains no ads or in-app purchases.

## 3. Simple Terms (Draft)
- This game is a work of fiction. All districts, ministries, decrees, and characters are invented.
- You receive a personal, non-transferable licence to play the copy you obtained.
- Provided "as is" without warranties, to the extent permitted by local law.
- Support contact: `[BLANK — Humza decision, D89]`.

## 4. Help for Common Problems
- **"Windows protected your PC" (SmartScreen):** Unsigned builds trigger Windows SmartScreen. Click **More info → Run anyway** only if you trust the download source and verified the SHA-256 checksum.
- **Lost or broken save:** Saves live in the folder listed under *Privacy Note* above. Back up that folder before manually editing or deleting anything.
- **Controller not responding:** Plug in or connect the controller before opening the game; verify input in Settings.
- **No sound / dialogue murmur:** Check Windows output device and the four volume sliders (*Score*, *Effects*, *Atmosphere*, *Dialogue*) in Settings.
- **Low frame rate:** Lower *Graphics* to *Low* or *Medium* in Settings, close heavy background apps, and enable *Reduced Motion* if you prefer calmer transitions.

## 5. Content Note
Satirical bureaucratic comedy with mild dark/absurdist themes (petty rules, censorship jokes, fictional economic hardship, and non-graphic cartoon inconveniences). No real-world politics, slurs, gore, jump scares, or gambling mechanics.

## 6. Third-Party Notices (Summary — full inventory in `docs/NOTICES.md`)
| Component | Licence | Where Used |
|---|---|---|
| **Unity Engine (`6000.7.1f1`) & `UnityEngine.*` modules** | Unity Software License Terms | Runtime engine (`UnityPlayer.dll`, `UnityCrashHandler64.exe`, `Managed/`) |
| **Unity Packages** (`Input System`, `URP`, `Core`, `Collections`, `Burst`, `TextMeshPro`, etc.) | Unity Companion License | Input, rendering, UI, Burst (`Managed/`) |
| **Mono Runtime & Class Libraries** (`MonoBleedingEdge/`, `mscorlib.dll`, `System*.dll`) | MIT License (verify exact notices in `docs/NOTICES.md`) | Scripting runtime |
| **Microsoft .NET BCL NuGet DLLs** (`System.Text.Json.dll`, `System.Memory.dll`, etc.) | MIT License (verify exact notices in `docs/NOTICES.md`) | JSON / memory helpers |
| **Microsoft Direct3D 12 Agility SDK & DirectStorage** | Microsoft SDK Redistributable (verify terms in `docs/NOTICES.md`) | `D3D12/D3D12Core.dll`, `dstorage*.dll` |
| **Microsoft Visual C++ 2015–2022 Runtime (App-Local)** | Microsoft Redistributable (ships beside `.exe`; no separate installer needed) | `concrt140.dll`, `msvcp140*.dll`, `vcruntime140*.dll` |
| **IBM Plex Mono** (Regular & Bold, unmodified) | SIL Open Font License 1.1 (`docs/IBM-PLEX-LICENSE.txt`) | Reading font (embedded in `UI/Resources/Type`) |
