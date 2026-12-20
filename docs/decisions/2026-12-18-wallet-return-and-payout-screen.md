# Wallet return, cancelable sign-in and winner payout screen

December 18, 2026 · Client only. The game stays a black box ([§19](../19-solution-architecture.md)).

> December 20 correction. The balance in the addendum belonged to a different address. Follow the [release identity](2026-12-20-blitz-identity.md) and [current receipts](../devnet-evidence.md). The [result map decision](2026-12-20-blitz-receipts.md) extends the endpoint behavior below.

## Context

The [money-flow diagram](../diagrams/money-flow.excalidraw) ends with the settlement shown to each player. Three gaps remained in the Unity client:

1. **Return from the wallet.** Phantom could stay on top after approving. On iOS the redirect scheme was the SDK default `unitydl`, which no Player Setting registered, so Phantom had nowhere to return to. On Android the Mobile Wallet Adapter normally closes the wallet, with no fallback if it did not.
2. **No way back during sign-in.** While the phone wallet answers (up to 90 seconds) the page is busy, and the Back button and Escape are locked.
3. **Results showed prizes, not payouts.** The Results page listed each seat's prize and a provisional personal total. It did not name the winner or show what the server pays each seat.

## Decision

- Register the URL scheme `divineeclipse` (Player Settings, iOS URL Schemes) and pass it to `PhantomWalletOptions.DeeplinkUrlScheme` in `WalletHost`.
- Add `SolanaWallet.ReturnToGame()`. On Android it asks the system to bring the game activity to the front after connect, sign and ticket transfer. It is best effort and never throws, because Android 10 and later can refuse to start an activity from the background.
- Add `PlayerJourney.CancelWalletConnect()` and a **Cancel connection** button while the wallet sign-in waits. It moves the backend generation on, so a late approval cannot open a session.
- On Results, show a **Winner** banner and, once settlement is known, each seat's server payout plus their sum. Before settlement the rows keep the provisional prize. The client only displays server values in whole USDC base units. It never computes or awards anything.

## Addendum: payment wait and payout link

- **Stop waiting during payment.** While Phantom or the server answers a ticket payment, the Payment page offers **Stop waiting**. It frees the page but does not cancel the attempt: an approval that arrives later still counts, and the next room refresh shows it. A new attempt stays blocked until the first ends (`PayInFlight`), so Phantom is never asked for a second transfer.
- **Payout transaction link.** `GET /matches/{id}/settlement` now returns `transactions` (wallet to Devnet signature), listing only transfers already marked paid. The Settlement page opens the signature in the Devnet explorer when the player's wallet has one. Server change in `MatchEndpoints.cs` and `MatchViews.cs`; the server tests pass (168).
- **Payouts need a funded custody key.** The local server already sets `PayoutKeyFile`. On December 18, 2026 its treasury held 5 SOL and 20 test USDC on Devnet, enough for several test matches. Check the balance again before a long test.

## Consequences

- iOS return needs a device build to confirm. The Android fallback needs a phone to confirm it is not blocked. The earlier [partial report](../testing/phantom-connection-report.md) shows connect and sign working on a Xiaomi phone; the return was not recorded.
- The Results text table changes (`ending.order`, `ending.winner`, `ending.payTotal`). A later change that adds seat-level reserve or fee lines needs the settlement reply to carry them.
- Dead code and unused screens are listed in the [screens map](../21-screens.md#cleanup-candidates) for confirmation. Nothing was deleted.

## Source

[§7 Economy](../07-economy.md), [§17 Unity player journey](../17-client-states-and-screens.md), [§17 Wallet screens](../17-wallet-and-solana-sdk.md).
