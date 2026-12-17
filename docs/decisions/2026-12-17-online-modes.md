# One authority and separate funding modes

Approved on December 17, 2026 for the online release. See [verification status](../22-diagnosis.md).

## Context

The old deployment-wide switch did not isolate simulated identities and balances from token payments.

## Decision

Use the existing .NET 10 authority with HTTP, WebSocket and 30 Hz combat. Bind each match to simulated or Solana at admission. Native desktop uses simulated mode. Android, web and iOS may enter Solana mode after Phantom authentication. The custody key’s public address is the Devnet treasury. Read it, the cluster and mint from /config. Every Solana seat pays test USDC, including bots. No Ephemeral SPL Token custody.

## Consequences

Use server test wallets only for funded bots. Choose from configurable stakes of 0, 1 and 3 test USDC by difficulty, capped by the largest human stake. Keep the next match funded or fall back to zero stake. Log the reason per seat. Automated tests default to zero. Reserve all-bot runs for a separate test harness. One isolated browser profile, fresh test accounts and a single sender keep consent and recovery auditable.

## Source section

[§8](../08-architecture.md) · [§18](../18-money-flow.md) · [Treasury proposal](2026-12-17-interim-devnet-treasury.md) · [Wallet scope](2026-12-17-wallet-app-only.md)
