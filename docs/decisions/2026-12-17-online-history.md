# Reliable online match history · December 17, 2026

## Context

On rejoining from WebGL, an older match had no champion or time. Live entries showed receipt time on the client. Fetching the same entries from the API returned no timestamp. A second-place row could also be a tie for first.

## Decision

Persist a UTC Unix second on the first successful insert of each ledger event. The HTTP ledger and WebSocket feed carry the same `recordedAt`. Keep the economic identity, order and transfer digest unchanged. Use zero for older events whose time cannot be established.

Return `endedAt`, champion, pantheon, mode and abandonment with the player's match summary. Freeze the end time when the result first becomes available. Keep the payment verification state separate. Read shared places from the server's result rows. A cancelled match has no place.

The player displays intact armor and an all-abandonment refund separately. A late verified deposit that bypassed the initial join still has a matching debit and refund. Offer Phantom only on a supported platform with a trusted configuration. Explain an unavailable provider separately from a server with only simulated play.

## Consequences

SQLite migration 6 adds a field to `ledger_events`. Older clients can ignore the extra response fields. Event times describe when the server recorded an entry and give no evidence of a token transfer. See the [migration results](../22-diagnosis.md#history-and-receipt-recovery).

## Source section

[Economy](../07-economy.md) · [Recovery](../10-reconnection-and-failures.md) · [Unity API](../15-api-guide-for-unity.md) · [Database](../20-database.md)
