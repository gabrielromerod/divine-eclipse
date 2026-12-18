# Match ledger

Read the [release decision](../docs/decisions/2026-12-17-online-ledger.md) and [pins](../docs/references/sdk-versions.md). Keep this workspace on Devnet. Simulated rooms must never accept or send tokens. The ticket receipt and the returned ledger must belong to the same match, treasury and mode.

Run `cargo test --workspace --locked --offline` here. Follow the [SBPFv3 build commands](README.md#local-checks) only after checking that the ignored deployment directory contains the expected program key and its ID matches `declare_id!`. Never deploy during a build. Keep the local checkpoint probe separate. It must never be deployed. Check [the current target](../docs/decisions/2026-12-17-online-sbpf-v3.md) before any installation.

Record intent and signature before broadcast. Reconcile on-chain state before retries. Keep private keys outside the program and out of Git. Verify every event digest, pot closure and undelegation before settlement. Record changes in [decisions](../docs/decisions/).
