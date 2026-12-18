# Require zero token amounts in simulated receipts · December 17, 2026

## Context

The [Anchor instruction](../../programs/divine-ledger/src/lib.rs) for a simulated room attests the journal root with four zero payout amounts and a zero token reserve. The local bank handles practice credits. The server already checked deposits. Its test adapter echoed local payout amounts into the token fields and the worker ignored those fields for simulated rooms.

## Decision

Read four deposit and four payout slots before progressing the receipt worker. In simulated rooms require zero token deposits, payouts and reserve at every stage. A funded room may only report payouts and reserve after closure. Keep the existing checks against final seat amounts. Hold conflicting receipts for operator review. Show no confirmed ledger link until re-verification succeeds.

## Consequences

The local result survives an inconsistent proof. It never authorizes a wallet transfer. A simulated payout, reserve, or incomplete seat vector now triggers a hold even if the event root agrees. The [worker tests](../../server/tests/Divine.Tests/Chain/AttestationTests.cs) restore a valid receipt, release the hold and confirm that no token transfer was queued.

## Source section

[Architecture](../08-architecture.md) · [Approved proof recovery](2026-12-17-online-ledger.md) · [Receipt checks](../../art/evidence/online/maintenance/attest.txt)
