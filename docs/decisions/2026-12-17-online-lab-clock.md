# Network rehearsal timing and match evidence · December 17, 2026

## Context

The [original four-bot run](../../art/evidence/online/maintenance/lab-before.json) produced ten logical 30-second checkpoints in the test ledger. The first and tenth jobs completed 135 wall seconds apart. The standalone runner had switched to twice normal speed after funding. A valid sequence of event hashes alone could miss that timing error.

## Decision

Keep the server's normal system clock, tick service and combat loop in both network paths of [MatchLab](../../server/tools/MatchLab/Program.cs). Only an unanchored local simulation may accelerate. Check the clock at startup and in the recorded result. [Record](../../server/tools/chain/lab-build.mjs) SHA-256 for the six Divine assemblies and the pinned program hash before each automated Devnet launch.

Use the [isolated test](../../server/tools/chain/lab-rehearsal.mjs) for the two executable paths before spending test tokens. Use an alternate in-memory signer and a zero blockhash. Test the program and delegation against local VMs. Keep the compiled player, server, actual ledger worker and Devnet trust checks separate from these fixtures.

For the [20 allocated runs](2026-12-17-online-acceptance.md), replay A01–A07 from the saved events. Keep A08 and every rehearsal outside the count. For the remaining 13, compare signed receipts to the expected mode, lab cohort or phone seats, build and match record. A new database may have its own match called `m1`. Reject reuse of a program room or transaction signature across matches. A single settlement signature can cover several wallet credits in its own match.

## Consequences

Allow real time for the network suites. Job completion times include verification and waiting for transaction receipts. Keep them separate from the logical checkpoint deadlines. The [evidence report](../../server/tools/chain/acceptance-report.mjs) checks saved local proofs offline. The optional `--devnet` check also reads the network for previously audited receipts. It has no broadcast step. A verified phone ledger still needs independent review of the recording, scenario, build, frame rate, memory and battery temperature.

## Source section

[Release diagnosis and slot counts](../22-diagnosis.md#four-seat-network-acceptance) · [Clock behavior](2026-12-17-online-clock-checkpoints.md) · [Device evidence](2026-12-17-online-phone-preflight.md)
