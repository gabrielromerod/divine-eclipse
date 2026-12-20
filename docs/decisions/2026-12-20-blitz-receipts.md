# Wallet receipts for the Blitz release · December 20, 2026

## Context

Felix’s winner panel and payment controls build on the four-seat USDC game. A result response without a wallet entry could erase a signature Unity had already checked. A player with a zero payout has a valid settlement but no personal transfer.

## Decision

Both player outcome endpoints return the same room’s paid signatures, keyed by wallet. The map stays empty in simulation. A missing entry leaves a verified proof intact. A late map entry alone cannot finalize a funded receipt. A signature that conflicts with the proof fails validation. The proof controls explorer links and the final state.

Run the two funded checks on WebGL with a dedicated Phantom profile on macOS. Keep the native Mac player in Simulated. Keep the release on Devnet and leave the old SOL-only branch out.

## Consequences

The player can revisit a result after a payout or cancellation. Check both endpoints before and after a delayed confirmation, including a lost broadcast response. Keep the existing hold, retry and zero-balance rules. The browser checks require separate public evidence for a winner payout and a refund during funding.

## Source section

[API guide](../15-api-guide-for-unity.md) · [Receipt refresh](2026-12-17-online-receipt-refresh.md) · [Two browser rooms](2026-12-17-online-web-release.md) · [Release log](../agent-log.md)
