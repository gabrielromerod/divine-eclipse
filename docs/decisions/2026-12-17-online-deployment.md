# First Devnet installation · December 17, 2026

The [SBPFv3 decision](2026-12-17-online-sbpf-v3.md) supersedes the binary size and installation target below. The funding order, sender lock and recovery rules still apply.

## Context

The reviewed 410,880-byte SBF program has a pinned ID, deployment authority and digest. Allocating twice the needed capacity would exceed the initial 2 SOL test-funding request before any game transaction.

## Decision

Use exact capacity with the [Agave 4.1.2 loader](https://github.com/anza-xyz/agave/blob/v4.1.2/programs/bpf_loader/src/lib.rs). Write one 944-byte chunk at a time under one exclusive sender lock. Validate the authority, capacity and bytes before installation and on return. Each operation has a durable ID and purpose before signing. Save the signature and signed bytes privately before any send. Look up prior signatures and check account state before repeating a request. Stop for review if its validity expires or evidence conflicts.

Use sequential cohorts to keep test funds available. Fund server bot seats first. The [supply tool](../../server/tools/chain/supply.mjs) only rebalances dedicated server test accounts between settled trials. It routes dedicated Phantom top-ups through a funded server bot. It cannot draw funds from a phone or browser wallet. A separate sender lease, receipt checks and the [reserve](2026-12-17-online-reserve.md) apply even when all four seats use test identities.

## Consequences

The loader drains the staging buffer to the payer before allocating program data. Budget both the final program account and its program data, signature fees and a test reserve. A larger binary needs a separate capacity decision. The maintenance script cannot upgrade an existing program. A reviewed binary change requires a new digest and plan. [Readiness](../22-diagnosis.md#deployment-checks) reports the observed cost and external blockers.

## Source section

[Program](../../programs/README.md) · [Funding and custody](../18-money-flow.md) · [SDK versions](../references/sdk-versions.md)
