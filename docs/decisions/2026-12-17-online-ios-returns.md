# Handle Phantom iPhone returns within one request · December 17, 2026

## Context

The [pinned SDK](../references/sdk-versions.md) builds a connection with the host `onPhantomConnected`. Its iOS listener looks for `onconnected`. [Inspection](../../art/evidence/online/iphone/callback-before.json) found the strings do not match, the configured HTTPS app origin differs from the return scheme, and the adapter stores a session token in preferences. A rejection can arrive without an encryption key. The old handler reads the key before checking for rejection.

## Decision

Reuse the SDK's deep link builders, serialization and authenticated encryption. In the game, handle one pending [Phantom return](https://docs.phantom.com/phantom-deeplinks/specifying-redirects) at a time. Set `app_url` to `divineeclipse://app`. Use the same scheme for each return, with a distinct request path. Only launch an HTTPS link to Phantom v1 with the explicit Devnet cluster. Resolve errors without displaying or logging the callback. A stale URL or a different action cannot complete an outstanding prompt. A missing callback follows the 90-second wallet timeout.

Keep the session and its connection key in memory. Drop the temporary key and handler at sign-out or timeout. A new launch requires a fresh connection. Keep challenge and ticket verification in [the common wallet code](../../client/Divine%20Eclipse/Assets/Scripts/Chain/SolanaWallet.cs). Keep the embedded SDK unchanged. Android continues to use Mobile Wallet Adapter and the browser continues to use the injected provider.

## Consequences

A custom scheme cannot prove ownership of an app. Verify the active request, authenticated response, public address and signatures. An Editor test with encrypted fixtures can verify the protocol. It cannot verify installed app handoff, signing, or a real Phantom approval on iPhone.

## Source section

[Wallet guide](../17-wallet-and-solana-sdk.md) · [Player journey](../17-client-states-and-screens.md) · [Session handling](https://docs.phantom.com/phantom-deeplinks/handling-sessions)
