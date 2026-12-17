# Solution architecture: the game as a black box

The money system and the game meet at one small boundary. The money side hands the game a **funded match** and gets back a **result**. It does not know how combat, contracts or loot work. The diagram is [money-flow.excalidraw](diagrams/money-flow.excalidraw). Open it at excalidraw.com with Open, or drop the file on the page.

## The black box

```csharp
// Divine.Core/Ports/IGameEngine.cs  (to create)
public interface IGameEngine
{
    void Start(MatchStart match);                 // pot is already funded
    MatchResult? Result { get; }                  // null until the match ends
}

public sealed record MatchStart(string MatchId, long Pot, IReadOnlyList<Seat> Seats);
public sealed record Seat(string Wallet, long Ticket, long ArmorStake);
public sealed record MatchResult(
    IReadOnlyList<string> Standings,              // best first
    IReadOnlyList<EconomicEvent> Events,          // unique id, from, to, amount
    IReadOnlyList<string> Abandoned);
```

Rules for every implementation: the client never awards money, each event has a unique ID and is idempotent, and the pot closes at exactly zero. Today `Divine.Combat` (`MatchCombat`) plays this role through `Match` and `EconomyState`. Putting `IGameEngine` in front of them lets the game change without touching payments.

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
| Core | `IGameEngine` | The black box boundary | **To create** |
| Core | `RefundPolicy` | Cancelled match: refund tickets and stakes | Partly built, inside the match |
| Adapter | `SolanaChainPayments` | Confirm a ticket on chain | Built |
| Adapter | `ChainCustody` | Collect and queue payouts | Built |
| Adapter | `ChainTransferLog` | Durable payout queue | Built |
| Adapter | `PayoutRunner` and `PayoutWorker` | Sign and send queued payouts | Built, off by default |
| Adapter | `PayoutKey` and `TokenAddress` | Custody key and token accounts | Built |
| Adapter | `MatchStore` | Save matches to the database so a restart loses nothing | **To create** |
| Later | `VaultProgram` (Anchor) | Hold the pot in a program instead of the treasury | Planned |

## Dependency rule

`Client → API → Core ← Adapters`. Core knows only ports. The black box and the payment adapters plug into Core and never into each other. A new game mode or a new chain changes one adapter.

## Next classes to write

1. `IGameEngine` and an adapter over `MatchCombat`. Moves no money, only wraps what exists.
2. `MatchStore`, so matches survive a restart.
3. A real-money acceptance test: four tickets in, payouts out, balances compared.
