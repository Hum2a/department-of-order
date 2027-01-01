# Getting Department of Order onto Steam

Checked against Valve's public pages on 30 December 2026. No account, payment, upload or store page has been made. Rules change, so read each Steamworks page as you reach it.

## What is ready

| | |
|---|---|
| [Store page text, tags and picture list](STORE-PAGE.md) | Approved |
| [Two announcement posts](ANNOUNCEMENTS.md) | Approved. Add the release date |
| `art/` and `screenshots/` | All the sizes Steam asks for |
| [Content and AI survey answers](CONTENT-SURVEY.md) | Draft to approve |
| [Steam Cloud settings](CLOUD.md) | Ready to enter, then test on two PCs |
| [36 achievements and 72 icons](../achievements/UPLOAD.md) | Ready to enter. The game isn't linked to Steam yet |
| [Player terms and privacy](PLAYER-TERMS-DRAFT.md) | Draft to approve |
| `build/steam-build.ps1` | Checks a package and writes Steam's build file. Uploads only with `-Upload` |

## In order

**1. Sign up (Humza only).** Join Steamworks, accept the agreements, and complete the identity, tax and bank steps. Pay the $100 fee for the app. Note the app ID and depot ID. Do not send passwords, codes or bank details to an agent or put them in this repository.

**2. Finish the game build (Claude, on Humza's word).**
- Link the achievements to Steam (D112). This needs Humza's yes to adding Valve's library.
- Done: the red seal is on the program (D115). Look at it once on a real taskbar.
- Done: the trailer is refilmed, and Humza approved it on 30 December 2026.
- Run the full Windows check on the result.

**3. Fill in the store page (Humza).** Use the files above. Choose the support contact. Submit it at least 7 business days before you want it public.

**4. Put up Coming Soon.** It must be public for at least two weeks before release. Longer gives more people time to wishlist it.

**5. Test meanwhile.** Five first-time players, one weaker PC, one real controller. Correct the system requirements and controller answer from what you learn.

**6. Upload the build.** Install Valve's Steamworks SDK first; `steamcmd.exe` is in its `tools\ContentBuilder\builder` folder. Prepare, rehearse, then upload, as the notes at the top of `build/steam-build.ps1` explain.

**7. Set up the app in Steamworks.**

| Page | Value |
|---|---|
| Installation → General, install folder | `Department of Order` |
| Launch option | `DepartmentOfOrder.exe`, no arguments, Windows, 64-bit |
| Redistributables | None. The Visual C++ and DirectX files are in the game folder. The Visual Studio licence question in [D51](../../docs/reviews/D51-RIGHTS.md) must be settled first |
| Depot | One, Windows, all languages. In both the store and developer packages |
| Builds | Set the upload live on the default branch by hand |
| Price | Humza's choice. Valve reviews it |

Publish the Steamworks changes after each round, or the game won't launch from Steam.

**8. Play it through Steam.** Install it on a PC that has never had the game, press Play, and play for at least five minutes. Steam's checklist needs this within 7 days of submitting.

**9. Submit the build for review** at least 7 business days before release. Fix what comes back.

**10. Release.** Only Humza presses the button.

## Still Humza's to decide

Price and date, support contact, survey wording, player terms, the Visual Studio licence question, and whether the game feels ready.
