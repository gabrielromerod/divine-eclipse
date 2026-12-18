# Online entry, approvals and receipts · December 17, 2026

## Context

The phone prototype assumed one wallet type per server. An ordinary transfer could arrive without an association to a specific seat. An armor total alone could also lose the player's slot choices.

## Decision

Read the server's modes, limits and Devnet deployment from `GET /config`. Offer simulated entry separately from Phantom entry. Carry the three slot prices with the queue request and validate the total. In funded rooms the client checks the proposed deposit and the treasury's signature before requesting the player's signature. The server completes, submits and reconciles that same transaction. Never send a parallel wallet transfer. Use a separate proof response for the match ledger and payout.

## Consequences

Reject an untrusted deployment, mismatched deposit or changed account. Reuse the player's signature on confirmation retries. Show the pending amount during outages and identify simulated receipts. Keep the operator credential and signing keys outside Unity. Phone and browser wallet approval still need Devnet acceptance.

## Source section

[Online modes](2026-12-17-online-modes.md) · [Rollup settlement](2026-12-17-online-ledger.md) · [Unity API guide](../15-api-guide-for-unity.md) · [Wallet screens](../17-wallet-and-solana-sdk.md)
