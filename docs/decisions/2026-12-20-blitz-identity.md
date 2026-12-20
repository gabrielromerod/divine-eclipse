# Devnet identities for the submission · December 20, 2026

## Context

An earlier phone checklist referred to a different treasury. The new release uses one payer for program installation and test USDC custody.

## Decision

Use the [server’s Devnet identity](../../server/src/Divine.Api/Chain/DevnetBridge.cs) for the public API. Compare it with the [bridge layout](../../server/tools/chain/layout.mjs), the Anchor declaration and the Unity deployment pin. The game reads configuration from the server. The treasury is the fee payer and deployment authority. The program is a separate executable account. Only request faucet SOL for the payer.

## Consequences

[GET /config](../../art/evidence/online/blitz/config.json) provides the public addresses. Verify the network, token, price and program before prompting. Recheck the [deployment quote](../../art/evidence/online/blitz/installation-quote.json) against finalized on-chain state before any send. A historical balance from another address cannot establish readiness.

## Source section

[Funded rooms](2026-12-17-online-web-release.md) · [Installation](2026-12-17-online-sbpf-v3.md) · [Devnet evidence](../devnet-evidence.md)
