# Solution architecture: the game as a black box

The money system and the game meet at one small boundary. The money side hands the game a **funded match** and gets back a **result**. It does not know how combat, contracts or loot work. The diagram is [money-flow.excalidraw](diagrams/money-flow.excalidraw). Open it at excalidraw.com with Open, or drop the file on the page.

## The black box

[`IGameEngine`](../server/src/Divine.Core/Ports/IGameEngine.cs) accepts a funded [MatchStart](../server/src/Divine.Core/Match/MatchStart.cs) and advances one step at a time. The [engine adapter](../server/src/Divine.Combat/Match/GameEngine.cs) wraps the existing 30 Hz `MatchCombat`. [MatchResult](../server/src/Divine.Core/Match/MatchResult.cs) exposes the final order, ledger events and abandoned seats. No client can award money. Every event is idempotent and the pot must close at zero.

[RoomRuntime](../server/src/Divine.Api/Recovery/RoomRuntime.cs) saves the room and all economic writes in the same SQLite transaction. [RoomRestore](../server/src/Divine.Api/Recovery/RoomRestore.cs) replays fixed simulation steps with side effects disabled, verifies the ledger and reconstructs each connection window. See the [restart tests](../server/tests/Divine.Tests/RoomRestoreTests.cs).

## Classes by responsibility

| Layer | Class | One job | State |
| --- | --- | --- | --- |
| Client | [`WalletHost`](17-wallet-and-solana-sdk.md#wallet-initialization) | Reuse the SDK instance or create a persistent Devnet host with wallet options | Implemented in Unity |
| Client | `SolanaWallet` | Connect the wallet app and ask it to sign | Built. Phantom untested |
| Client | `TicketPayment` | Build the USDC transfer the wallet signs | Built, never run for real |
| Client | `Session` | Sign in and keep the token | Built |
| API | `AuthEndpoints` | Challenge and verify | Built |
| API | `PaymentEndpoints` | Payment intent and confirmation | Built |
| API | `MatchEndpoints` | Result and settlement views | Built |
| Core | `AuthService` | Verify the signed challenge, open the session | Built |
| Core | `MatchDirector` | Queue players, fund and start matches | Built |
| Core | `ICustodyPort` | Collect a ticket, pay a player | Built (port) |
| Core | `EconomyState` | Pot, accounts and ledger entries | Built |
| Core | `SettlementService` | Turn final standings into payouts and the reserve | Built |
| Core | `IGameEngine` | Funded match boundary | Implemented |
| Core | `RefundPolicy` | Cancelled match: refund tickets and stakes | Partly built, inside the match |
| Adapter | `SolanaChainPayments` | Confirm a ticket on chain | Built |
| Adapter | `ChainCustody` | Collect and queue payouts | Built |
| Adapter | `ChainTransferLog` | Durable payout queue | Built |
| Adapter | `PayoutRunner` and `PayoutWorker` | Sign and send queued payouts | Built, off by default |
| Adapter | `PayoutKey` and `TokenAddress` | Custody key and token accounts | Built |
| Adapter | `MatchStore` | Persist roster, clock, actions and results | Implemented for the online server |
| Later | `VaultProgram` (Anchor) | Hold the pot in a program instead of the treasury | Planned |

## Dependency rule

`Client → API → Core ← Adapters`. Core knows only ports. The black box and the payment adapters plug into Core and never into each other. A new game mode or a new chain changes one adapter.

## Remaining verification

Confirm the four Devnet tickets, committed ledger and received payouts against token balances. [§22](22-diagnosis.md) separates local proofs from chain and device evidence.
