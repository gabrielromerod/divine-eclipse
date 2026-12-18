# Two funded WebGL rooms · December 17, 2026

## Context

The [earlier 20-room allocation](2026-12-17-online-acceptance.md) coupled browser funding to a phone wallet. The release now targets two funded browser rooms on a Mac.

## Decision

Use the existing isolated Phantom identity on Solana Devnet and zero armor stake. Fund server test wallets first. The [funding planner](../../server/tools/chain/supply-plan.mjs) can then top up that browser identity through the first bot for W01 and W02. Keep at least 8.00 test USDC free for another match. The browser never funds other wallets.

## Consequences

W01 must show the winner's payout. W02 tests abandonment before play, while the room is still funding and the paid ticket is refundable. The rule for leaving an active game is unchanged. Record public receipts in the [Devnet evidence](../devnet-evidence.md). Local results do not count toward either room.

## Source section

[Wallet payments](../17-wallet-and-solana-sdk.md) · [Cancellation](../10-reconnection-and-failures.md) · [Release checks](../22-diagnosis.md)
