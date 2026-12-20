# Read version 1 validator commits

## Context

On December 20 a cancelled room had no paid seats. Solana Devnet returned RPC error -32015 when the worker requested the validator’s transaction with a maximum version of 0. The [receipt at slot 535070270](../../art/evidence/online/blitz/m1-return.json) was version 1.

## Decision

Use the [Solana getTransaction version 1 option](https://solana.com/developers/docs/rpc/http/gettransaction) for MagicBlock commit lookup and independent verification. Keep the validator, journal address, sequence, digest and return checks. Keep the existing ticket and settlement formats. While every outstanding quote is waiting on a human, poll the matching program receipts once per second. The wallet can still submit a signature immediately.

## Consequences

The worker can reconcile an existing commit after restart. An unrelated validator still fails verification. Waiting on a wallet no longer schedules an idle Devnet read on every 200 ms worker tick. No game timer, token amount, settlement threshold or hold policy changes.

## Receipt audit

The funded W01 check needed 22 base receipts. The Devnet RPC reported a ten-request budget for `getTransaction`. The first bulk read stopped without a detailed error. [The verifier](../../server/tools/chain/verify-run.mjs) now waits 1.25 seconds between transaction reads, independent of the game worker. All 22 receipts then passed [the full check](../../art/evidence/online/blitz/W01-proof.json). The change affects only post-match auditing.

## Source section

[Delegation and verification](../08-architecture.md), [receipt reader](../../server/tools/chain/commit-proof.mjs), [funding poll](../../server/src/Divine.Api/Chain/SeatFunding.cs) and [regression checks](../../art/evidence/online/blitz/final.json).
