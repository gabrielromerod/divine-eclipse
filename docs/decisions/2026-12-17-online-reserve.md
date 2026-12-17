# Admission of funded rooms · December 17, 2026

## Context

The bot selector checked a balance before reserving seats, but a full room of human players could request a ticket without that check. Deposits held for unfinished matches can make the treasury look richer than it is.

## Decision

Require a fresh observation before opening a funded room and offering the first ticket. Subtract the known unreleased deposits in SQLite, including held rooms. Keep 8,000,000 free test USDC units for four future tickets. Budget 20,000,000 lamports for the new room, the next room and each earlier unresolved room. These are working admission limits for the Devnet trial. They do not change prices or prizes.

Observe the treasury and server test wallets every 18 seconds. Invalidate a failed read immediately and expire a successful one after 30 seconds. Keep one sender for all transactions. Receipt recovery, refunds and settlement continue while new entries are paused.

## Consequences

A missing reserve delays new funded play. A four-human room receives `TREASURY_RESERVE` before a new quote. Bot seats require eligible server wallets and can return `BOTS_UNAVAILABLE`. No fallback substitutes a simulated payment. A reserve check alone gives no proof of any deposit.

## Source section

[Funding and receipts](../18-money-flow.md) · [Mode and stake rules](2026-12-17-online-modes.md) · [Tests](../../server/tests/Divine.Tests/Chain/TreasuryTests.cs)
