# Wallet screens and the Solana SDK

How a player signs in with a real Solana wallet on Devnet, which screen comes next, and how the SDK is kept in the Unity project. Server settings live in [server/AGENTS.md](../server/AGENTS.md) and the call formats in the [API guide](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet).

## Who holds what

- The player's wallet app holds the player's private key and asks for approval. Unity uses the public address and signed responses. Never enter a private key or recovery phrase in the game.
- The server verifies the player's signature. Only the optional server payout service needs its own custody key. See [server ownership](../server/AGENTS.md).
- Use test SOL and test USDC on Solana Devnet only. Neither token has monetary value. The [wallet app decision](decisions/2026-12-17-wallet-app-only.md) removed the earlier in-game test wallet.

## The flow

Menu defaults to offline simulation. To use [Live](17-client-states-and-screens.md#switch-to-livebackend), press F8 or tap the mode label five times, enter the server address and select **Live adapter**. The server advertises `walletMode` in `GET /config`.

| Step | Screen | What happens |
| --- | --- | --- |
| 1 | Sign in | In `simulated` mode, enter a development name. In `solana` mode, select **Connect with Phantom** on a phone. The connection waits up to 90 seconds. |
| 2 | Wallet approval | The wallet signs the challenge. The server verifies it and opens the session. |
| 3 | Profile | Choose a nickname, country and portrait. Complete the tutorial before queueing. |
| 4 | Home → Wallet | Read the balance and copy the address. In Solana mode, the [SOL](https://faucet.solana.com) and [USDC](https://faucet.circle.com) faucet buttons copy the public address and open the corresponding site. Select Solana Devnet there. |
| 5 | Payment | Review ticket and armor. In Solana mode the wallet approves a test USDC transfer to the configured Devnet treasury. The client reuses the signature for confirmation retries. |

## Wallet initialization

On Android and iOS, [`SolanaWallet.ConnectPhoneApp()`](../client/Divine%20Eclipse/Assets/Scripts/Chain/SolanaWallet.cs) calls [`WalletHost.Ensure()`](../client/Divine%20Eclipse/Assets/Scripts/Chain/WalletHost.cs) before `LoginWalletAdapter()`. It reuses an existing `Web3.Instance`. When none exists, it creates a `Solana Web3` object that survives scene changes and selects `RpcCluster.DevNet`.

The new host sets `solanaWalletAdapterOptions` in code. It supplies the mobile app name `Divine Eclipse` and initializes the WebGL and Phantom options. This prevents a missing Inspector configuration from leaving the options null during login. The phone check still applies to WebGL and desktop builds.

## Check a phone connection

Use a phone build with Phantom set to Devnet and a reachable [Solana-mode server](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet). Choose **Connect with Phantom**, approve the connection and sign the challenge. Confirm the public address shown in Wallet matches the selected account. Repeat after signing out. Verify ticket approval separately with test USDC.

| Connection error | What to check |
| --- | --- |
| `PHONE_REQUIRED` | Use Android or iOS for Phantom. In the Editor, choose offline simulation or a simulated server. |
| `WALLET_TIMEOUT` | The wallet did not respond within 90 seconds. Open Phantom on Devnet and retry. |
| `WALLET_CONNECT` | The adapter failed or returned no account. Check the selected account and approve the connection when prompted. |

## The SDK in the project

The Solana Unity SDK by MagicBlock is installed as an embedded package at `client/Divine Eclipse/Packages/com.solana.unity_sdk`, pinned to a commit. It is not added through the Package Manager because the released SDK does not compile on Unity 6000.7: it embeds UniTask with an editor-only task tracker that uses TreeView classes Unity removed. The install script deletes that folder, which only affects a debugging window.

- Install or update: close Unity and run `powershell -File client/tools/vendor-solana-sdk.ps1`. To update, change the commit in the script first.
- Do not edit files inside the package by hand. The script is the record of the one change.
- Our code that uses the SDK is in `Assets/Scripts/Chain` (wallet, balances, ticket payment) and the screens above. Nothing else talks to the SDK.

## Limits

- With `PayoutKeyFile` configured, the server can send queued Devnet payouts. Operators track transfers separately. A match result alone does not confirm a wallet transfer.
- The [interim treasury](decisions/2026-12-17-interim-devnet-treasury.md) stands in for planned program custody.
- **Phone verification is pending.** Phantom uses Android Mobile Wallet Adapter or iOS deep links. The Editor explains the phone requirement. The [local integration test](../art/evidence/ui/live-api.txt) uses simulated signatures and balances. Web3Auth sign-in is not connected.
