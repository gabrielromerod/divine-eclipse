# Wallet apps only hold the keys

Date: 2026-12-17 · Status: proposed (needs team consensus)

## Context
The first Devnet wallet flow let the game create, import and unlock its own wallet, with the key encrypted on the device. The team does not want the game to hold keys or to be the place where players load money.

## Decision
The only way into a server running on real wallets is a wallet app (Phantom or any Solana wallet) connected through the Solana Unity SDK. The game receives the public address, asks the app to sign the login challenge and to approve each ticket payment, and never stores a key. Players buy or load USDC inside their own wallet app. The in-game create, import, unlock and recovery-phrase screens were removed.

## Consequences
- The editor on a computer cannot sign in to a real-wallet server. It uses a server in simulated mode instead.
- Real-wallet testing needs a phone with the wallet app and a reachable server.
- Phantom through Android's Mobile Wallet Adapter is untested on a device and may need adjustment.

## Source
[Wallet and Solana SDK](../17-wallet-and-solana-sdk.md), [architecture](../08-architecture.md).
