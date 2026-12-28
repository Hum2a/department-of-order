# D62 · Unity splash/logo terms check

Checked on **2026-12-27** against current official Unity pages. Informational only, not legal advice; terms and docs can change, so recheck at build time. No Unity Editor was opened and no game file was changed.

## What the current official sources say

1. **Unity User Manual — Splash Image Player settings** (Unity 6.5 docs; official current page, last updated about 3 months ago):
   https://docs.unity.com/en-us/engine/6000.5/manual/unity-editor/editor-settings-reference/comp-manager-group/class-player-settings-splash-screen
   - “Use the **Splash Image Player** settings to customize or disable the Unity logo, add your own logos, or disable the splash screen entirely.”
   - **Show Splash Screen**: “Enable or disable the splash screen.”
   - **Show Unity Logo**: “Enabled by default. Disable this option to remove the Unity logo from the splash screen.”
   - The current Unity 6.7 Player settings reference lists **Splash Image** among the standard settings and points to the Windows Player settings:
     https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/editor-settings-reference/comp-manager-group/class-player-settings

2. **Unity Personal product page**:
   https://unity.com/products/unity-personal
   - “Customize the splash screen — You’re in control. With Unity, you can customize your splash screen to present projects the way you or your clients desire.”
   - Current Unity Personal eligibility is under $200K USD of revenue/funds raised in the last 12 months per the page and Editor Software Terms. Older Unity versions' manual pages said Personal could not disable the splash; those describe old versions, not the current Unity 6 documentation above.

3. **Unity Editor Software Terms** — Last updated **16 November 2026**:
   https://unity.com/legal/editor-terms-of-service/software
   - §2.12 **Proprietary Notices and Attribution**: retain Unity's copyright/trademark notices. If a project includes credits and attributions, it requires:
     > “[Project name] was made with Unity®. Unity is a trademark or registered trademark of Unity Technologies”  
     > “Copyright © 2005-xxxx Unity Technologies. All rights reserved.”
   - No other licence/right is granted in Unity trademarks, service marks, trade names or logos; all use of Unity trademarks must follow **Unity Trademark Guidelines**: https://unity.com/legal/branding-trademarks
   - §2.1/§2.2 grant Editor and Runtime rights by tier; the Editor Software Terms do not make the logo unremovable or condition Show Splash Screen/Show Unity Logo on a paid tier.

## Current project state (read only)

`ProjectSettings/ProjectSettings.asset` on `claude/D53-menu-feel` (`db756ed`):

- `m_ShowUnitySplashScreen: 1`
- `m_ShowUnitySplashLogo: 1`
- `m_SplashScreenBackgroundColor: {r: 0.13725491, g: 0.12156863, b: 0.1254902, a: 1}` — about `#231F20`
- `m_SplashScreenLogos: []` (no custom logos)
- `productName: Department of Order`, `companyName: Veyr Works`, `bundleVersion: 0.8.2`, default 1280×720, fullscreen mode 3, `m_BuildTargetIcons: []` (default icon).

## Verdict and what still has to be confirmed

- **Public current Unity 6 docs say the splash screen and Unity logo can be disabled, and the current Editor Software Terms do not require the logo.** The old “Personal cannot disable” restriction is not in the current official Unity 6 documentation.
- **We cannot confirm the actual installed Editor licence from this branch.** Licence tier/activation is private and not in the repository, and this agent did not open the Editor or inspect licence files. Before changing the game, Humza should open the pinned Unity 6000.7.1f1 Editor under the licence used for the build and check **Edit > Project Settings > Player > Splash Image**: if **Show Splash Screen** and **Show Unity Logo** are editable (not locked by the Editor), this licence may remove the Unity logo.
- **If allowed:** set the background to the game's ink `#0d0f12`/current `#231F20` as approved, turn off the Unity splash/logo, and replace it with a short stamped Department of Order sequence of at most four seconds; any key skips our part. Keep the required Unity acknowledgement in the credits (see `D62-CREDITS.md`).
- **If not allowed:** leave Unity's splash in place, make it fit with our dark background colour, then run our short stamped sequence (≤4 s, any key skips our part); the same credit acknowledgement stays.
- **Not done yet:** no `ProjectSettings` change, no custom splash asset, no build. Waiting for the owner's decision and approval of the credits wording. The licence-holder confirmation in the Editor is the remaining gate.
- **Limits:** this checks current public pages only; it is not a legal opinion and does not replace reading the licence/terms that apply on the build PC. The older manual pages reachable through search results are archived versions and conflict with current Unity 6 docs; use the 6000.7 Editor and the pages above.
