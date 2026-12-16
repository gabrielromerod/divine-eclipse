# Fake-first server

Proposed December 16, 2026 · Pending team approval · Design only

## Context

The team has no wallet, rollup or program deployed yet, and each real service takes setup time. The [hexagonal design](../12-interface-contracts.md) lets every external service sit behind a port, so the server can run fully on fakes first.

## Decision

- Build the server core and every port with fake adapters first. Add the real Solana wallet, custody, ledger and faucet one at a time afterward, as the [swap plan](../14-screens-operator-console-and-fakes.md#build-and-swap-plan) sets out.
- Devnet test tokens carry no charge, so cost is not the reason to wait. The reason is that nothing exists yet to connect, and fakes let the rules and economy be proven first.
- Each port gets one contract test suite that the fake passes now and the real adapter must pass later.
- The first slice is the money core. It covers integer base units, largest remainders, the armor curve and break split, the idempotent ledger, forfeits, refunds and the zero-pot check.
- The second slice is the match lifecycle from `Open` to `Settled` with bot players. The third is the Match API and operator console.
- The server uses C# on .NET 10. It shares rules with Unity, and the core library targets `netstandard2.1` so the client can reuse it. Rust stays for the Solana programs.

## Consequences

The economy can be tested end to end before any wallet exists. A fake that is too forgiving would hide real failures, so each fake must imitate delays, rejections and duplicates. Real adapters are accepted only when they pass the same contract suite.

## Source section

Proposed by the working session. Needs team consensus under the [working instructions](../../AGENTS.md). Builds on [§12](../12-interface-contracts.md), [§13](../13-system-map-and-endpoints.md) and [§14](../14-screens-operator-console-and-fakes.md).
