# Server

C# on .NET 10, built hexagonally and fake-first. Read the [fake-first decision](../docs/decisions/2026-12-16-fake-first-server.md), [interface contracts](../docs/12-interface-contracts.md) and [system map](../docs/13-system-map-and-endpoints.md) before editing. Preserve the [root rules](../AGENTS.md).

| Project | Responsibility |
| --- | --- |
| `src/Divine.Core` | Pure rules and ports. Targets `netstandard2.1` so Unity can reuse it. No network, files, clock or Solana types. |
| `src/Divine.Fakes` | In-memory adapters that imitate the real services. Real adapters join later as separate projects. |
| `tests/Divine.Tests` | xUnit tests for the rules and the contract suites. |

## Commands

Run from `server/`.

- `dotnet test` builds everything and runs all tests.
- `dotnet build` builds without running tests.

## Rules

- Money is `long` base units only (1 USDC = 1,000,000). Never use `float`, `double` or `decimal` for money.
- Split every amount with `LargestRemainder` in stable match order.
- Every economic event has a deterministic ID built from the match and its source. A repeated ID must have no effect.
- Core code talks to the outside only through the ports in `Ledger.cs` and later files. Never reference a fake or a real adapter from `Divine.Core`.
- A fake must imitate real failures: delays, rejections and duplicates. A real adapter is accepted only when it passes the same contract tests as its fake.
- Keep `Divine.Core` free of C# records, `init` setters and `Span`-only APIs that `netstandard2.1` or Unity cannot compile.
