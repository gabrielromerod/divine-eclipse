# Independent match receipts · December 17, 2026

> The [approved allocation](2026-12-17-online-acceptance.md) extends the lab through A15. The current phone command also takes the phone's public player ID after the room ID. Append the browser player's public ID for D02 and D03. Never pass a secret or session token.

## Context

The original network lab assumed four tickets with zero armor and checked transfer status. A paid phone match can include armor. A simulated judge room must prove a journal with no token movement. A link or a successful transaction alone cannot prove who received each amount.

## Decision

Replay every entry and compare its ID, sequence, digest, account deltas, ticket, stake and final sweep to the stored witnesses and four-seat result. Require all balances to equal zero. Match each queued payout to the exact transfer ID, recipient, amount and settlement signature. Reconstruct each scheduled checkpoint from the saved clock and events. Verify both the returned journal and its base commitments, including signature resolution for opaque updates.

The verifier opens the private database read-only. It checks the expected program, validator, mode-specific accounts and canonical signed messages against confirmed Devnet receipts. A simulated result has separate ledger credits, zero deposits and zero token payouts. The automated lab also compares server and network observations to the database.

## Consequences

Use [the lab](../../server/tools/chain/devnet-lab.mjs) for A09–A14. For physical slots run `node audit-phone.mjs D03 lab/physical/room.db m3` in `server/tools/chain/` with the actual slot, path relative to the private secrets folder and room ID. A successful read writes an immutable comparison file under that private folder. Recheck there before publishing reviewed receipts. Never publish a session database, raw logs, a wallet key or a signing wire.

A missing or unconfirmed receipt leaves the result unverified. Repeating verification never broadcasts. Keep the phone recording, build fingerprint, telemetry and scenario evidence separate. [Local regressions](../../art/evidence/online/receipt-audit.txt) only cover the evidence tooling.

## Source section

[Wallet flow](../18-money-flow.md) · [Database](../20-database.md) · [Online diagnosis](../22-diagnosis.md)
