# Devnet deployment delivery

## Context

The first loader buffer transaction expired before confirmation. [Finalized state](../../art/evidence/online/blitz/expired-buffer.json) showed no transaction, no allocated accounts and no fee. The deployment and funding tool sent once with RPC retries disabled.

## Decision

Use [Solana’s default RPC retries](https://solana.com/docs/rpc/http/sendtransaction) for the same signed bytes in the private maintenance sender. Keep preflight, the single-sender lease, the intent journal, duplicate checks and the stop on expiry. A new signature requires manual review of the expired blockhash, signature history and account state. The match worker keeps its existing delivery loop.

## Consequences

A dropped packet can be retried within the original validity window. Acceptance by the RPC still requires independent confirmation. The deployment needs a final check of every receipt and the installed bytes.

## Source section

[Devnet release checks](../devnet-evidence.md) and [Solana transaction retries](https://solana.com/developers/guides/advanced/retry).

## Read recovery

After the buffer and three writes confirmed, the next unsigned operation stopped. The [loader transport](../../server/tools/chain/loader-rpc.mjs) retries a named read once on transient transport failure, honors short Retry-After intervals and stops on a longer quota hold. It never repeats a send. The existing journal reconciles signatures and verifies the buffer before resuming.
