# Remote play and browser signing · December 17, 2026

## Context

The same game service accepts player traffic and privileged operator calls. Browser builds also need a secure origin and a wallet provider.

## Decision

Serve Unity WebGL, HTTPS game requests and WSS upgrades through a single restricted player gateway. Bind both local listeners to loopback. Only the assigned Cloudflare hostname can reach the public gateway. Forward known player routes, never the operator API, test harness, files outside the Web build or arbitrary request headers.

Use the injected Phantom provider in a top-level browser. Ask for a detached sign-in signature or a signature on the verified Devnet deposit. Submit through the server's recorded transfer attempt. Keep desktop native builds in simulated mode.

## Consequences

The URL changes when a Quick Tunnel restarts. Reconnect only to the assigned address. Use an isolated browser test profile and a dedicated test wallet. The public test endpoint is temporary. Protect it with a stable deployment and abuse controls before wider use.

## Source section

[API setup](../15-api-guide-for-unity.md#remote-player-gateway) · [Wallet validation](../17-wallet-and-solana-sdk.md#browser-connection) · [Versions and sources](../references/sdk-versions.md)
