# Wallet screens and the Solana SDK

How a player signs in with a real Solana wallet on Devnet, which screen comes next, and how the SDK is kept in the Unity project. Server settings live in [server/AGENTS.md](../server/AGENTS.md) and the call formats in the [API guide](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet).

## Who holds what

- The server holds only public addresses and verifies signatures. It never sees a private key.
- The player's wallet signs. The in-game wallet used for tests keeps its key on the player's computer, encrypted with a local password and stored in Unity's player preferences. It is not as safe as Phantom or Solflare, so it is for Devnet test coins only. Phone wallet apps connect through the "Conectar con Phantom" button, which is the intended way for real players (see Limits).
- Losing the password and the 12-word recovery phrase loses the wallet.

## The flow

The server decides the mode. `GET /config` returns `walletMode`: `simulated` (test bank, current default) or `solana` (real Devnet wallets, set with `Wallet=solana` and `Treasury` on the server).

| Step | Screen | What happens |
| --- | --- | --- |
| 1 | `ServerScreen` | The player types the server address. The game reads `/config`. |
| 2a | `LoginScreen` | `walletMode` is `simulated`: type a wallet name, no password. |
| 2b | `WalletScreen` | `walletMode` is `solana`. With a saved wallet: password, "Desbloquear y entrar". On a new computer: create a wallet (password twice) or restore one from its 12 words. "Usar otra billetera" asks twice before it removes the saved one. |
| 3 | `RecoveryScreen` | Right after creating: shows the 12 words once, with copy. Continue only after "Ya la guardé". |
| 4 | `SolanaEntry` | The wallet signs the server's challenge and the server opens the session. |
| 5 | `NicknameScreen` | First time with this wallet only: nickname and country. |
| 6 | `HomeScreen` | Shows the wallet panel: address, SOL and USDC on Devnet, copy address, buttons that copy the address and open the test SOL and USDC faucets in the browser, show recovery phrase. |
| 7 | `PaymentScreen` | "Pagar" sends the USDC transfer to the treasury, waits for Devnet and confirms it with the server. |

To test you need Devnet SOL (faucet.solana.com) and Devnet USDC (faucet.circle.com, Solana, Devnet). Devnet closed its in-game airdrop (the node answers "The RPC faucet is closed"), so the home screen opens the websites instead.

## The SDK in the project

The Solana Unity SDK by MagicBlock is installed as an embedded package at `client/Divine Eclipse/Packages/com.solana.unity_sdk`, pinned to a commit. It is not added through the Package Manager because the released SDK does not compile on Unity 6000.7: it embeds UniTask with an editor-only task tracker that uses TreeView classes Unity removed. The install script deletes that folder, which only affects a debugging window.

- Install or update: close Unity and run `powershell -File client/tools/vendor-solana-sdk.ps1`. To update, change the commit in the script first.
- Do not edit files inside the package by hand. The script is the record of the one change.
- Our code that uses the SDK is in `Assets/Scripts/Chain` (wallet, balances, ticket payment) and the screens above. Nothing else talks to the SDK.

## Limits

- Winnings are not sent to wallets yet. The server records what each wallet is owed.
- The treasury that receives tickets is an interim stand-in for program custody ([decision](decisions/2026-12-17-interim-devnet-treasury.md)).
- "Conectar con Phantom" calls the SDK's wallet adapter (Android Mobile Wallet Adapter, iOS deep links). It only works in a phone build and has **not been tested yet**: it needs an Android or iOS build with Phantom installed and set to Devnet. In the Unity editor on a computer it explains that and points to the test wallet. Web3Auth sign-in is not connected.
