# Devnet deployment target and proof validation · December 17, 2026

## Context

At finalized Devnet slot 534280077, Agave reported both SBPFv3 support and the [deployment restriction](../references/sdk-versions.md) active. The earlier loader test accepted a v0 executable in its local environment. A new Devnet installation with that executable would fail. The loader version and the program instruction set are independent.

## Decision

Compile the same Anchor program with platform tools 1.54 and `--arch v3`. [Pin its size, ELF flags and digest](../../server/tools/chain/program-identity.mjs). Retain the same program address, treasury, mode flag, receipts, wire format and [sender controls](2026-12-17-online-deployment.md). Use a fresh deployment ID tied to the new hash. Recheck the balance, rent, loader and authority before making a plan. Never continue the v0 plan.

Validate the delegation path locally with the pinned public Devnet program in a separate VM. Limit the [test receiver](../../programs/fixtures/checkpoint-probe/src/lib.rs) to checking the schedule instruction. Keep that receiver out of the release and all deployment commands. Require exact full-state receipt layouts even when the SDK supplies a signature. For differential and buffer commits, require a recognized format, the SDK's transaction link and an independently matching committed account.

## Consequences

The [new estimate](../../art/evidence/online/maintenance/readiness.json) is smaller. A complete replay still requires a funded Devnet operator and live validator. The [VM evidence](../22-diagnosis.md#delegation-replay) can catch account-order and wire-format mistakes without signing a transaction. No VM replay counts as an anchored match.

## Source section

[Architecture](../08-architecture.md) · [SDK pins](../references/sdk-versions.md) · [Verification](../22-diagnosis.md#deployment-checks)
