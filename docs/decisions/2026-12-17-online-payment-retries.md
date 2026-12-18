# Bind payment retries to the same signature · December 17, 2026

## Context

A second confirmation could report success for a malformed or unrelated signed transaction after the server had accepted a deposit. The original job stayed intact, so no duplicate transfer occurred. The response could mislead a reconnecting player about which transaction the server recognized.

## Decision

Require the original player signature on every confirmation. If both formats are present, they must agree. Compare a pending signed transaction with the stored offer. After collection, the server has discarded the signed bytes. Check the player signature against the recorded one and verify both signatures over the message, which includes the second signer's key. Keep all broadcasts in the existing job worker.

## Consequences

A client can retry either the same complete transaction or the detached signature. Before the offer is ready the API returns `PAYMENT_NOT_FOUND`. Empty, inconsistent, altered and cross-seat inputs return `PAYMENT_MISMATCH`. A retry never changes the job, accepts a new amount or asks for another transfer. No change to the database or ticket price.

## Source section

[Payment guide](../15-api-guide-for-unity.md) · [Signed seat regressions](../../server/tests/Divine.Tests/Api/SignedSeatTests.cs) · [Measured results](../../art/evidence/online/maintenance/payment-retries.txt)
