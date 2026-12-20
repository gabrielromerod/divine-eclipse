# Solution architecture: the game as a black box

The money system and the game meet at one small boundary. The money side hands the game a **funded match** and gets back a **result**. It does not know how combat, contracts or loot work. The diagram is [money-flow.excalidraw](diagrams/money-flow.excalidraw). Open it at excalidraw.com with Open, or drop the file on the page.

## The black box

[`IGameEngine`](../server/src/Divine.Core/Ports/IGameEngine.cs) accepts a funded [MatchStart](../server/src/Divine.Core/Match/MatchStart.cs) and advances one step at a time. The [engine adapter](../server/src/Divine.Combat/Match/GameEngine.cs) wraps the existing 30 Hz `MatchCombat`. [MatchResult](../server/src/Divine.Core/Match/MatchResult.cs) exposes the final order, ledger events and abandoned seats. No client can award money. Every event is idempotent and the pot must close at zero.

[RoomRuntime](../server/src/Divine.Api/Recovery/RoomRuntime.cs) saves the room and all economic writes in the same SQLite transaction. [RoomRestore](../server/src/Divine.Api/Recovery/RoomRestore.cs) replays fixed simulation steps with side effects disabled, verifies the ledger and reconstructs each connection window. See the [restart tests](../server/tests/Divine.Tests/RoomRestoreTests.cs).

## Classes by responsibility

| Layer | Class | One job | State |
| --- | --- | --- | --- |
| Client | [`WalletHost`](17-wallet-and-solana-sdk.md#wallet-initialization) | Reuse the SDK instance or create a persistent Devnet host with wallet options | Implemented in Unity |
| Client | `SolanaWallet` and `BrowserWallet` | Request signatures from the player's wallet | [Phantom authentication verified in WebGL](22-diagnosis.md#phantom-browser-sign-in). Phone approvals deferred. |
| Client | [`TicketPayment`](../client/Divine%20Eclipse/Assets/Scripts/Chain/TicketPayment.cs) | Validate the server's deposit message before approval | [Offline checks](22-diagnosis.md#unity-online-client) passed. The [WebGL tickets](devnet-evidence.md#match-receipts) also finalized on Devnet. |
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
| Core | [`MatchCloser`](../server/src/Divine.Core/Match/MatchCloser.cs) | Cancel the match and return paid tickets and stakes | [Verified offline](22-diagnosis.md#cancellation-after-a-provisional-result) and [during W02 funding](devnet-evidence.md#w02-funding-refund) |
| Adapter | `SolanaChainPayments` | Confirm a ticket on chain | Built |
| Adapter | `ChainCustody` | Collect and queue payouts | Built |
| Adapter | `ChainTransferLog` | Durable payout queue | Built |
| Adapter | [`PayoutWorker`](../server/src/Divine.Api/Composition/PayoutWorker.cs) and [`RollupRunner`](../server/src/Divine.Api/Chain/RollupRunner.cs) | Verify the returned ledger and submit one atomic settlement through the serialized sender | [Offline tests](22-diagnosis.md#verified-worker) and [two verified Devnet settlements](devnet-evidence.md#match-receipts). Disabled with the local ledger. |
| Adapter | `PayoutKey` and `TokenAddress` | Custody key and token accounts | Built |
| Adapter | `MatchStore` | Persist roster, clock, actions and results | Implemented for the online server |
| Program | [`divine-ledger` (Anchor)](../programs/README.md) | Record deposits, delegate the journal and enforce a single distribution from the treasury | Compiled and [tested locally](22-diagnosis.md#program-verification). [Deployed on Devnet](devnet-evidence.md#deployment). |

## Dependency rule

`Client → API → Core ← Adapters`. Core knows only ports. The black box and the payment adapters plug into Core and never into each other. A new game mode or a new chain changes one adapter.

## Remaining verification

[W01 and W02](devnet-evidence.md#match-receipts) verified a winner payout and a refund before play. Both used zero initial stake. Funded Android play and recovery during a funded match remain unverified. [§22](22-diagnosis.md) separates local proofs from chain and device evidence.
