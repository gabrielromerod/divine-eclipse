# Allow time for signed Devnet receipts

Room m6 cancelled at second 60 after the worker had recorded three payments. The fourth landed on Devnet and was reconciled after cancellation. All four refunds finalized in [one transaction](https://explorer.solana.com/tx/5FhCKv7ErvZL4cc38JN9MVcx6TuuTnYsJaEUhv2gqzDhFwsA2MskS96WPRaYn6DFW8hhvmTsXbUWqPY3oyhgTseP?cluster=devnet).

Keep the 60-second player signing window. When every human has paid or has a signed, submitted, confirming or complete deposit in the durable job queue, the Devnet room may spend another 60 seconds reconciling receipts and funding bots. Count both windows from the original funding start. A retry cannot renew either window. Simulated rooms retain their existing timeout.

The single sender gates bot preparation on all human credits. A bot ticket expires at the earlier of 60 seconds from preparation and the room cutoff. Transient failures during funding back off for 1, 2, then at most 3 seconds. Existing evidence checks, signature deduplication, cancellation, holds and late refunds remain in force.

The pair reservation optionally checks a second wallet. The m7 test requires both human wallets from m6. See server/tests/Divine.Tests/Chain/FundingGraceTests.cs.

## Checkpoint delay observed in m7

After funding succeeded, earlier RPC errors caused the worker to wait up to a minute between checks of submitted checkpoints. Verified pauses between the first three completion records were 62 and 63 seconds. Limit polling backoff to three seconds for pending replication, commit, validator, undelegation and transaction verification. Keep exponential outage backoff outside funding, the same signed jobs, the first failure timestamp and the 900-second escalation limit. No manual replay or transfer is required.
