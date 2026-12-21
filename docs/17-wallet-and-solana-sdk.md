# Wallet screens and the Solana SDK

How a player signs in with a real Solana wallet on Devnet, which screen comes next, and how the SDK is kept in the Unity project. Server settings live in [server/AGENTS.md](../server/AGENTS.md) and the call formats in the [API guide](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet).

## Who holds what

- The player's wallet app holds the player's private key and asks for approval. Unity uses the public address and signed responses. Never enter a private key or recovery phrase in the game.
- The server signs the proposed deposit, verifies the returning player signature and submits the transaction. The server holds the Devnet treasury key outside Unity. The [program](../programs/README.md) controls custody for each funded match.
- Use test SOL and test USDC on Solana Devnet only. Neither token has monetary value. The [wallet app decision](decisions/2026-12-17-wallet-app-only.md) removed the earlier in-game test wallet.

## The flow

Menu starts offline. Choose **Play online**, enter the API base address and choose **Connect to server**. The client reads `modes`, `ledger`, `cluster`, `mint`, `program` and `treasury` from `GET /config`. It enables funded entry only for the trusted Devnet deployment on a supported platform.

| Step | Screen | What happens |
| --- | --- | --- |
| 1 | Sign in | In `simulated` mode, enter a development name. In `solana` mode, select **Connect wallet**. On desktop WebGL choose Phantom or MetaMask. Phone builds use Phantom. The connection waits up to 90 seconds. |
| 2 | Wallet approval | The wallet signs the challenge. The server verifies it and opens the session. |
| 3 | Profile | Choose a nickname, country and portrait. Continue to Home. Training is optional. |
| 4 | Home → Wallet | Read the balance and copy the address. In Solana mode, the [SOL](https://faucet.solana.com) and [USDC](https://faucet.circle.com) faucet buttons copy the public address and open the corresponding site. Select Solana Devnet there. |
| 5 | Payment | Review ticket and armor. The [deposit checker](../client/Divine%20Eclipse/Assets/Scripts/Chain/TicketPayment.cs) verifies the complete two-signer message before approval. Unity submits only the player's signature and reuses it for retries. |
| 6 | Results and settlement | Show the ledger status. The same atomic transfer can prove settlement and payout. Link to receipts only when available. Show the pending amount and reason for delays and holds. |

A missing entry in either [transaction map](decisions/2026-12-20-blitz-receipts.md) leaves a verified settlement intact. A held receipt may be replaced by a cancellation. Check **History** for the revised outcome. **Activity** labels the old provisional amount as voided. A confirmed refund has a separate transfer ID. The [receipt checks](decisions/2026-12-17-online-receipt-refresh.md) require a match between the expected wallet, the payout and the confirmed settlement. A delay alone does not require the player to sign another ticket.

## Wallet initialization

On phones, [SolanaWallet](../client/Divine%20Eclipse/Assets/Scripts/Chain/SolanaWallet.cs) uses [WalletHost.Create](../client/Divine%20Eclipse/Assets/Scripts/Chain/WalletHost.cs). A cold launch requires a fresh wallet connection. The game checks the Devnet genesis before reading test balances and verifies the signed challenge against the connected public key.

- Android selects the Phantom package through Mobile Wallet Adapter. The SDK host survives scene changes. The authorization cache is in memory. Either a detached signature or a response containing the exact challenge and its signature can authenticate the player.
- After a successful Android prompt, [ReturnToGame](decisions/2026-12-20-android-wallet-return.md) requests focus only for the current session. If Android keeps Phantom in front, switch back to Divine Eclipse manually. Check the payment status before retrying. Cancelling sign-in keeps Phantom selected.
- On iPhone, [PhantomSession](../client/Divine%20Eclipse/Assets/Scripts/Chain/PhantomSession.cs) uses the SDK to form and encrypt Phantom v1 requests. The app URL is `divineeclipse://app`. Each callback uses the same scheme and a unique path for one connection, message or transaction. An old response cannot complete a new request. The session stays in memory and closes on sign-out or timeout.

See the [iPhone callback decision](decisions/2026-12-17-online-ios-returns.md) and [offline tests](22-diagnosis.md#phone-wallet-protocol). A custom scheme alone does not establish app ownership. The game checks the account and signed bytes after return.

## Browser connection

Use the [player gateway](15-api-guide-for-unity.md#remote-player-gateway) in a top-level HTTPS page or on loopback. The [Web bridge](../client/Divine%20Eclipse/Assets/WebGLTemplates/Eclipse/phantom.js) checks the selected Phantom or MetaMask provider and the active account for each prompt. [Unity](../client/Divine%20Eclipse/Assets/Scripts/Chain/BrowserWallet.cs) consumes the response once. Account changes, rejected signatures or a modified serialized message invalidate the request. The wallet signs the deposit. Only the server broadcasts it.

On [the browser player](https://solareclipse.website/play/), enable the desktop extension before loading the game. Choose **Play online → Connect to server → Play on this server → Wallet · Devnet → Connect wallet**. Choose **MetaMask** and grant one Solana account. Check the Devnet network, site and ticket amount before signing. If the wallet is missing, reload after enabling it. If it offers another network, cancel. The [MetaMask adapter](decisions/2026-12-20-metamask-web.md) requests Devnet only. Simulated play needs no extension.

For acceptance use only a new, isolated test profile, a verified extension and the dedicated Devnet account. Verify Testnet Mode, the project challenge, the expected program, treasury, signer, mint and exact ticket plus stake before approval. Record public receipts in [Devnet evidence](devnet-evidence.md#match-receipts) and the [operation log](22-diagnosis.md#devnet-operations). Native desktop builds use simulated entry.

## Check a phone connection

Use a phone build with Phantom set to Devnet and a reachable [Solana-mode server](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet). Choose **Connect with Phantom**, approve the connection and sign the challenge. Confirm the public address shown in Wallet matches the selected account. Repeat after signing out. Verify ticket approval separately with test USDC.

| Connection error | What to check |
| --- | --- |
| `PHONE_REQUIRED` | Use Android, iOS or a supported browser with Phantom or MetaMask. In the Editor, choose offline simulation or a simulated server. |
| `WALLET_TIMEOUT` | The wallet did not respond within 90 seconds. Open the selected wallet on Devnet and retry. |
| `WALLET_CONNECT` | The adapter failed or returned no account. Check the selected account and approve the connection when prompted. |

**Returning to the game.** Phantom on iOS comes back through the URL scheme `divineeclipse`, registered in Player Settings and passed to the SDK in `WalletHost`. On Android, `SolanaWallet.ReturnToGame()` asks the system to bring the game forward after connect, sign and the ticket transfer, in case Phantom stays on top. The system can refuse this from the background, so confirm it on a phone ([decision](decisions/2026-12-18-wallet-return-and-payout-screen.md)). While the wallet is answering, **Cancel connection** leaves the sign-in and ignores a late approval.

## The SDK in the project

The Solana Unity SDK by MagicBlock is installed as an embedded package at `client/Divine Eclipse/Packages/com.solana.unity_sdk`, pinned to a commit. It is not added through the Package Manager because the released SDK does not compile on Unity 6000.7: it embeds UniTask with an editor-only task tracker that uses TreeView classes Unity removed. The install script deletes that folder, which only affects a debugging window.

- Install or update: close Unity and run `powershell -File client/tools/vendor-solana-sdk.ps1`. To update, change the commit in the script first.
- Do not edit files inside the package by hand. The script is the record of the one change.
- Our code that uses the SDK is in `Assets/Scripts/Chain` (wallet, balances, ticket payment) and the screens above. Nothing else talks to the SDK.

## Limits

- [Anchored payouts](10-reconnection-and-failures.md#settlement-delays) require a verified journal and a closed pot. The [original treasury proposal](decisions/2026-12-17-interim-devnet-treasury.md) predates the [deposit decision](decisions/2026-12-17-online-client.md).
- **WebGL on Mac.** [Phantom sign-in and project approvals](22-diagnosis.md#blitz-webgl-approvals) used an isolated Devnet test account. [W01](devnet-evidence.md#w01-winner-payout) verified the ticket and payout. [W02](devnet-evidence.md#w02-funding-refund) verified a pre-match refund. The [isolated profile](22-diagnosis.md#blitz-webgl-approvals) showed a simulation warning. Only the two independently checked test transactions were authorized. [A balance read failed](../art/evidence/online/blitz/browser/W01Paid.jpg) after payment confirmation. Check the existing ticket and [refresh the balance](../art/evidence/online/blitz/browser/W01Balance.jpg) before attempting any further entry. Never approve an unknown request. Native Mac uses simulated mode. Phone approvals remain unverified.
