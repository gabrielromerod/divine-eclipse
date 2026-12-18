# Distinguish validator outages from identity conflicts · December 17, 2026

## Context

The worker used to compare the identity field directly with the pinned validator. A rate-limit response containing an RPC error had no identity. That produced the same hold as a successful response naming a different validator. [Solana's identity response](https://solana.com/developers/docs/rpc/http/getidentity) provides a public key on success. [HTTP 429](https://solana.com/developers/docs/references/clusters) asks the caller to slow down.

## Decision

Check the response before trusting its identity. A missing identity, failed HTTP request or RPC outage cannot authorize any operation. When the validator is unavailable, retain the pending job and use the [bounded retry policy](../10-reconnection-and-failures.md#settlement-delays). Respect a valid Retry-After header. Cache a successful identity for at most 20 seconds.

An explicit different identity, inconsistent response ID, contradictory success and error fields, or unexpected protocol version on an identity-bearing response is a verification failure. Hold the affected match immediately.

## Consequences

The local match can continue during a service interruption. A Solana payout still requires independent proof. No alternative RPC, validator or chain is selected. The [offline test](../../server/tools/chain/validator-gate.test.mjs) checks all three outcomes and expiry of cached trust.

## Source section

[RPC references](../references/sdk-versions.md) · [Settlement policy](2026-12-17-online-reconciliation.md)
