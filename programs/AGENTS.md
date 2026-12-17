# Match ledger

Read the [release decision](../docs/decisions/2026-12-17-online-ledger.md) and [pins](../docs/references/sdk-versions.md). Keep this workspace on Devnet. Simulated rooms must never accept or send tokens. The ticket receipt and the returned ledger must belong to the same match, treasury and mode.

Use `cargo test --locked` from this directory. Build with `cargo build-sbf --manifest-path divine-ledger/Cargo.toml --sbf-out-dir ../server/secrets/sbf` only after checking that the ignored deployment directory contains the expected program key and the generated ID matches `declare_id!`. Do not deploy as part of a build.

Record intent and signature before broadcast. Reconcile on-chain state before retries. Keep private keys outside the program and out of Git. Verify every event digest, pot closure and undelegation before settlement. Record changes in [decisions](../docs/decisions/).
