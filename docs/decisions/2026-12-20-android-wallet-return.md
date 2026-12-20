# Return to the game after Android wallet approval

## Context

Android may leave the wallet in front after a successful connection, signature or payment prompt. The older wallet branch uses a different login and currency flow.

## Decision

Adapt the return action from commit `98b25446` to the current [Mobile Wallet Adapter prompt](../../client/Divine%20Eclipse/Assets/Scripts/Chain/SolanaWallet.cs). Post the request to the [Android UI thread](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Android.AndroidApplication.InvokeOnUIThread.html). Check the prompt generation and window focus there. Only the current package’s launch intent can bring its existing activity forward. Cancel invalidates the session and preserves the chosen mode.

## Consequences

A [background launch restriction](https://developer.android.com/guide/components/activities/background-starts) can keep Phantom visible. The player can return manually. A rejected foreground request cannot repeat a signature or payment. Android keeps the existing in-memory session. The iPhone callback and browser extension use separate flows.

[Four Editor checks](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/AndroidWalletReturnTests.cs) exercise the dispatch policy. A real wallet round trip still requires an isolated phone installation.

## Source section

[Wallet initialization](../17-wallet-and-solana-sdk.md#wallet-initialization) and [device QA](2026-12-17-online-device-qa.md).
