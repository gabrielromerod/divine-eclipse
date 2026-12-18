# Remote Android rehearsal · December 17, 2026

## Context

Local USB forwarding proves the Android player can join a match. It does not exercise TLS, secure WebSocket upgrade or the public game gateway. An anchored D04 also needs an actual radio interruption.

## Decision

Run an additional simulated `handset` rehearsal with `--secure-origin` and a temporary player-only [Cloudflare Tunnel](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/). Check the gateway configuration before using the URL. With the game’s address field focused, `endpoint` replaces the local address. Refuse a USB mapping and keep server operator routes private. Never use a wallet or change radio settings for this rehearsal.

## Consequences

Only D04 can trigger airplane mode. The remote rehearsal cannot count for D04 or other anchored scenarios. Close the public route after testing. Keep credentials, unrelated device data and private captures out of the evidence.

## Source section

[Device testing](2026-12-17-online-device-qa.md) · [Acceptance allocation](2026-12-17-online-acceptance.md) · [Remote player checks](../22-diagnosis.md#remote-player-checks)
