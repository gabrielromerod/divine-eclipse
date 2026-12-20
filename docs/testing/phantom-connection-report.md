# Phantom connection report (partial, December 17, 2026)

Branch `test/phantom-connection`. Device: Xiaomi 25100RA69G, Android OS 17 (API 37). Unity 6000.7.0f1. Phantom version: not recorded. Diagnostic APK: version 0.1.0, built from the current branch. Written during the test: layers 3 and 4 are not finished.

| Check | Result |
|---|---|
| Phantom set to Devnet with a test wallet | Not tested by the agent (the person set it up; the app reported cluster DevNet) |
| Diagnostic APK installs and opens | Yes |
| Layer 1: Phantom opens and returns the address | Yes |
| Layer 1: reconnect after disconnect | Not tested (the second Connect reused the saved session and never opened Phantom) |
| Layer 2: signature bytes returned (state the number) | 64 (read from the phone screen by the person; not captured in the log) |
| Layer 2: signature verifies | Yes, PASSED (read from the phone screen by the person; not captured in the log) |
| Layer 3: game signs in to the Solana-mode server | Not tested yet |
| Layer 4: ticket payment confirmed (state seconds used) | Not tested yet |

## What happened before

The first attempt, on the phone, showed "No se pudo abrir la billetera: Object reference not set to an instance of an object". The stack ended in `Web3.CreateWalletAdapter()`, called from `LoginWalletAdapter()`, before Phantom opened. `WalletHost.cs` now fills the missing wallet options (commit `0a50ae0d`). That APK probably predates the fix; this is an inference, the old APK was not inspected.

## Evidence from the phone log

- `[PhantomCheck] platform Android`, `cluster DevNet`.
- `[MWA] Launched chooser intent`, then six websocket attempts. Attempts 1 to 5 closed with `WS Closed: Abnormal`; attempt 6 opened.
- `Hello sent`, `Key exchange complete`, `Pubkey received, session is encrypted`.
- `Connect OK, address BF59jyvukqdq1YCZdbMfafxrpafknvtxLccd69Dmi5gd` about 22 seconds after the tap (public address).
- Two more Connect taps returned the same address at once, from the saved session.

## Cause found

No fault was found in the connection code. The diagnostic uses the same calls as the game (`WalletHost.Ensure()` and `Web3.Instance.LoginWalletAdapter()`) and succeeded. The game waits 90 seconds for Phantom (`ConnectSeconds`); the first connection took about 22. Signing returns exactly 64 bytes, the format the server accepts.

## Changes made on this branch

- `Assets/Scripts/Chain/Diagnostics/PhantomCheck.cs` and `Assets/Editor/PhantomCheckBuilder.cs`: test tools. The menu builds the diagnostic APK and, as a test aid, a Development APK of the game.
- `FirstLaunch.cs` and `English.txt`: a **Connect with Phantom** button on the sign-in screen that opens the server chooser. Decision record: `docs/decisions/2026-12-17-phantom-sign-in-entry.md`.

## Next

Run layer 3 (game sign-in against a Solana-mode server through an HTTPS tunnel), then one ticket payment in layer 4. Update this report with the results.

## Round 2: return from the wallet and cancel (December 18, 2026)

Code changes from the [decision record](../decisions/2026-12-18-wallet-return-and-payout-screen.md): the iOS return scheme `divineeclipse`, `SolanaWallet.ReturnToGame()` on Android, **Cancel connection** on the sign-in page, and the winner and payouts on Results. Edit Mode: 80 of 80 tests passed in Unity 6000.7.0f1 batch mode. Play Mode and phone checks have not run. Fill in the Result column on the phone. Write "not tested" rather than leaving a cell empty.

Build with the same diagnostic or Development APK as round 1. Device, Android version and Phantom version: ______ (write them down this time).

| # | Check | Expected | Result | Notes (log line, seconds) |
|---|---|---|---|---|
| R1 | Android: tap Connect with Phantom, approve | The game comes to the front on its own. Log shows `[Wallet] asked Android to bring the game to the front` | | |
| R2 | Android: if Phantom stayed on top, the log shows `could not bring the game to the front` | Warning only; the sign-in still completes after you switch back by hand | | |
| R3 | Android: the game signs in after the signature (layer 3, Solana-mode server over an HTTPS tunnel) | Nickname page on first use, then Home with your address | | |
| R4 | Android: sign out, connect again | Phantom opens again and returns to the game | | |
| R5 | Android: tap Connect, do not approve, tap **Cancel connection** | Back on the sign-in page at once, button enabled again | | |
| R6 | Android: cancel, then approve in Phantom afterwards | The game stays signed out. No session opens | | |
| R7 | Android: Escape or Back while connecting | Locked while busy; **Cancel connection** is the way out | | |
| R8 | Android: ticket payment (layer 4), approve in Phantom | The game returns to the front and the server confirms. State the seconds used | | |
| R9 | iOS (if a device is available): connect and approve | Phantom returns through `divineeclipse://` and the session is active | | |
| R10 | Play a bot match to the end | Results shows the **Winner** banner and each seat's payout. The sum matches **Total paid to players** | | |
| R11 | Results before settlement, then Check settlement | Rows show the prize first, then the payout after settlement | | |
| R12 | Android: tap Pay, leave Phantom unanswered, tap **Stop waiting** | Page frees, Pay stays disabled with the note about a payment still waiting | | |
| R13 | Then approve in Phantom | The payment still confirms and the room moves to Paid on the next refresh. Only one transfer leaves the wallet | | |
| R14 | After a match settles with the custody key set: open Settlement | **View payout transaction (Devnet)** enables once the server marks the transfer paid and opens the explorer on that signature | | |
| R15 | Check the [release treasury](../devnet-evidence.md#deployment) against [GET /config](../../art/evidence/online/blitz/config.json) | Check current Devnet SOL for fees and test USDC for payouts. The older balance belonged to a different wallet. | | |

If R1 fails and R2 shows the warning, Android refused to bring the game forward from the background. Record that; the fallback is then a player tap on the app, and a foreground-service or notification approach would need a new decision.
