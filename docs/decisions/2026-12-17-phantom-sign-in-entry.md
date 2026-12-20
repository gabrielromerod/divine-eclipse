# Phantom sign-in reachable from the first sign-in screen

Date: 2026-12-17. Source: [§17 client states and screens](../17-client-states-and-screens.md) and [wallet and Solana SDK](../17-wallet-and-solana-sdk.md).

## Context

The Phantom login (`LiveBackend.ConnectWallet`, `SolanaWallet`) only appears when the game is in **Live** mode and the server reports `walletMode: solana`. The default mode is Mock, so the sign-in screen showed only the development identity and an info dialog. The only way to reach Phantom was to tap the mode label five times, which a player cannot discover.

## Decision

Add a **Connect with Phantom** button to the Mock sign-in screen. It opens the existing server and backend chooser. After the player enters the `https://` Devnet server address and picks **Live adapter**, the normal flow shows the Phantom button (`devnet.connect`). The existing **Connect wallet** info button and every other behavior are unchanged.

## Consequences

- Phantom login is reachable without hidden gestures. It still needs a Devnet server in Solana mode and a phone.
- Switching to Live resets consent, so the player sees the notice once more before the Phantom screen.
- A later change may skip the chooser by defaulting to Live with a known server address.
