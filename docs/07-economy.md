# The Divine Treasury System

This section traces each ticket through the match budget, player rewards, and the final zero balance.

Source: design doc §7 · [Spanish original](source/Divine_Eclipse.es.md)

## Server prototype

The [current server](08-architecture.md#current-implementation) uses integer base units in both queues. Four tickets fund 8.00 USDC. Optional armor stakes are separate from the ticket split. Simulated rooms use SQLite. The [Devnet runs](devnet-evidence.md#match-receipts) exercised a complete match and a cancellation during funding, both with zero initial armor stake.

- Each of [four starting caches](../server/src/Divine.Core/Objectives/CacheBook.cs) converts 0.50 USDC of contract funds directly into armor for the first eligible arrival. Four claims consume up to 2.00 of the 4.00 USDC contract allocation. No cash reward is credited. [Approved for online play](decisions/2026-12-17-online-rules.md).
- [Bounty waves](../server/src/Divine.Combat/World/WorldRules.cs) release two 0.10 USDC pickups at each of minutes 1, 2, 3 and 4. The total remains 0.80 USDC. Reach a sanctuary to secure carried loot.
- At a village or sanctuary, [the shop](../server/src/Divine.Core/Economy/Shop.cs) sells light, reinforced, heavy and divine plates for 0.25, 0.50, 1.00 and 2.00 USDC of earnings respectively. Purchases spread across head, torso and legs. The server rejects remote purchases with `NOT_AT_SHOP`.

## Ticket and shared pot

Under the [approved wallet design](decisions/2026-12-16-wallet-usdc.md), each player pays **2.00 USDC** from their linked Solana wallet. [WebGL uses the Phantom extension](17-wallet-and-solana-sdk.md#browser-connection). Phone builds use the Solana Unity SDK. The [Devnet program](18-money-flow.md) records the deposit to the treasury and enforces the final distribution. The hackathon build uses only test USDC. Mainnet with real funds remains a future target.

The [delegated ledger](08-architecture.md) credits validated rewards immediately and shows the changing match balance live. Secured earnings survive combat elimination but are forfeited on abandonment. Only settlement moves earnings to the wallet. Players may use settled USDC for future tickets.

| Destination | Share | Full game (12 × 2.00 USDC) | MVP (4 × 2.00 USDC) |
| --- | ---: | ---: | ---: |
| Divine Contracts — contracts and missions | 50% | 12.00 USDC | 4.00 USDC |
| Divine Loot — map loot | 10% | 2.40 USDC | 0.80 USDC |
| Divine Ascension — final prizes | 30% | 7.20 USDC | 2.40 USDC |
| Platform operating reserve | 10% | 2.40 USDC | 0.80 USDC |
| **Total** | **100%** | **24.00 USDC** | **8.00 USDC** |

```mermaid
flowchart TD
    P["MVP pot · 8.00 USDC"] --> C["Divine Contracts<br/>4.00 USDC"]
    P --> L["Divine Loot<br/>0.80 USDC"]
    P --> A["Divine Ascension<br/>2.40 USDC"]
    P --> O["Operating reserve<br/>0.80 USDC"]
    C -->|Available and unclaimed| F["The Final Eclipse"]
    L -->|Available and unclaimed| F
    A --> W["Final prizes<br/>1.68 USDC · 0.48 USDC · 0.24 USDC"]
    F -->|Still unclaimed at close| R["Proportional refunds"]

    classDef gold fill:#FAEECF,stroke:#916310,color:#392909;
    classDef indigo fill:#EAE9FB,stroke:#423A83,color:#221D49;
    classDef crimson fill:#FBE6EB,stroke:#982C46,color:#4A1424;
    class P,A,W gold;
    class C,L,O indigo;
    class F,R crimson;
```

## Divine Contracts

Contracts appear dynamically every 90 seconds, subject to the remaining time and budget.

- Each contract expires 180 seconds after issue.
- The initial limit is 3 ordinary contracts active at once per match.
- Reserve the entire reward at issue. If the available budget cannot cover it, do not issue the contract.
- An incomplete contract releases its unpaid reserve back to the available budget when it expires. Ordinary issuance stops at minute 12. Active contracts keep their reserves until completion, expiry, or match end.
- Everyone can see public contracts. Only the intended recipient can see a personal contract.
- Cooperative contracts are voluntary. Eligible participants negotiate shares in 10% increments totaling 100% of the reward. Everyone must agree within 30 seconds. All participants in a locked split must meet at the same altar. The split stays locked until the contract is resolved.

For example, on a 0.80 USDC cooperative contract, an agreed 60/40 split credits the two players with 0.48 USDC and 0.32 USDC respectively. It creates no additional USDC.

| Contract | Condition | Test reward |
| --- | --- | ---: |
| Altar of Faith | Hold the altar for 0.05 USDC every 15 seconds, up to eight ticks per contract. | 0.40 USDC |
| Lost Relic | Retrieve a relic and carry it to a sanctuary. | 0.60 USDC |
| Divine Alliance | Complete a cooperative objective with a split agreed in advance. | 0.80 USDC |
| Explorer | Complete an exploration objective. | 0.20 USDC |
| Guardian | Protect a designated objective. | 0.30 USDC |
| Champion Hunt | Eliminate a designated enemy champion during combat. | 0.50 USDC |

The catalog and amounts are approved. The specific activation, duration, and verification conditions for new contracts will be finalized during implementation. Selection must respect the MVP’s 4.00 USDC budget, the three-active-contract limit, and phase restrictions.

Each verified Altar of Faith tick immediately secures 0.05 USDC (50,000 base units) from the reservation. Leaving or sharing the ring with another player pauses the unfinished interval for that holder and altar. Paid ticks stay credited. Regaining control before expiry resumes ticks up to the same contract cap of 8 × 0.05 = 0.40 USDC. At expiry return the unpaid balance to the available contract budget. Each tick has a unique event ID.

Every other contract credits and secures its reward once on verified completion.

## Divine Loot

The shared pot funds USDC loot. The MVP distributes 8 drops of 0.10 USDC each, two in each of the four regions, for a total of 0.80 USDC. Full-game distribution must stay within its 2.40 USDC budget.

A player must pick up loot and carry it to a sanctuary to secure it. If the carrier dies first, the unsecured loot drops on the map. Combat elimination preserves earned ticks, completed contract rewards and secured loot. Mobs never award USDC.

## Divine Ascension

The last survivor is the champion. The top three receive a share of the final prize fund in addition to rewards already earned.

| Place | Share of final fund | Full game | MVP |
| --- | ---: | ---: | ---: |
| 1st | 70% | 5.04 USDC | 1.68 USDC |
| 2nd | 20% | 1.44 USDC | 0.48 USDC |
| 3rd | 10% | 0.72 USDC | 0.24 USDC |
| **Total** | **100%** | **7.20 USDC** | **2.40 USDC** |

For a final tie, pool the prizes for the tied places and divide them among the tied players without exceeding the final fund. Contract and loot earnings play no part in breaking ties.

There are two rankings, one by survival position and one by USDC earned during the match. Wins also count toward the pantheon’s global score.

## The Final Eclipse and pot closure

At minute 12, available and unclaimed contract and loot funds finance the central relic. Never count rewards twice or draw from the finalists’ fixed prize fund. A player must capture the relic for 20 consecutive seconds to secure the reward. Enemy damage interrupts capture and resets progress.

Return any funds still unclaimed at the end proportionally to participants. Count redistributed credits once within their original allocations. After undelegation, settle net rewards including forfeits, refunds and the applicable reserve in one Solana settlement per match. The pot must close at exactly zero.

### Abandonment and redistribution

[Voluntary departure or a missed 60-second reconnect window](10-reconnection-and-failures.md#disconnections) forfeits all credited match earnings, including ticks, contracts and secured loot. Move the balance into a uniquely identified, idempotent forfeit entry. Split it equally among all other participants who did not abandon, including those eliminated in combat. Apply largest remainders. No ticket refund is due for abandonment. Drop unsecured loot. Verified server cancellations follow §10 instead. If [everyone abandons](decisions/2026-12-17-online-rules.md), return intact armor up to each original stake first. Distribute the entire remainder in proportion to original entries (ticket plus stake) in seat order. No reserve remains in that case.

For example, one MVP player forfeits 0.55 USDC of contract earnings. Dividing 550,000 base units among three eligible players leaves one unit after three shares of 183,333. In stable order they receive **183,334 / 183,333 / 183,333**. With all other funds allocated, the closing balance in base units is 8,000,000 − (3,450,000 other contracts + 550,000 redistributed + 800,000 loot + 2,400,000 prizes + 800,000 reserve) = **0**.

## USDC precision and rounding

**1 USDC = 1,000,000 base units.** Perform every economic calculation in integer base units. Never use floating-point arithmetic.

Apply the largest-remainder method to cooperative splits, tied prizes, forfeits, and refunds.

1. Use integer division to assign each participant the whole base units in their share. Retain the remainder for comparison.
2. Distribute leftover units in descending order of remainder for the common denominator.
3. Break equal remainders using a stable, deterministic participant order fixed for the match and verifiable by the program. The exact ordering criterion will be documented during implementation.

The allocations must sum exactly to the original amount.

## Paid armor

The [paid armor decision](decisions/2026-12-16-paid-armor.md) is approved. It does not change the 2.00 USDC ticket or the pot split above.

- A player may stake 0.00 to 15.00 USDC as armor before the match. The cap on paid armor is 20.00 USDC. The stake sits in a separate armor account.
- Durability is `100 + floor(200 × s ÷ (s + 6,000,000))`, with `s` in base units. Returns shrink as the stake grows. 3.00 USDC gives 166 and 15.00 gives 242.
- Armor has three pieces. When a paid piece breaks, 70% of its value goes to the attackers in proportion to damage, 20% to the Divine Ascension fund and 10% to the operating reserve. No limit applies to how much one attacker can collect from the same victim.
- The approved design specifies a four-second sanctuary purchase interrupted by damage. The [prototype shop](#server-prototype) accepts purchases at villages and sanctuaries. The [current socket handler](../server/src/Divine.Api/Realtime/ClientMessages.cs) handles the request immediately.
- The design calls for free crafted plating during preparation. The current server activates paid armor absorption at combat start. No armor break transfers occur during preparation.
- Unbroken armor returns to its owner at settlement. A player who abandons also takes back the intact armor, capped at the original stake. Armor already broken is gone, and armor value above the stake joins the forfeit. Each armor account closes at exactly zero.

For example, a 5.00 USDC piece splits into 3,500,000 / 1,000,000 / 500,000 base units.

## Competitive fairness

- Everyone pays the same competitive ticket.
- An optional [armor stake](decisions/2026-12-16-paid-armor.md) is the only way USDC buys power. It gives a capped advantage with diminishing returns. USDC cannot buy damage, speed, respawns, or any other benefit.
- Power earned in one match does not carry into the next.
- Contracts and prizes have limited budgets and verifiable rules.
- Training is free.
- The MVP uses only Devnet test USDC with no real monetary value.

---

[Match flow](06-match-flow.md) · [Architecture](08-architecture.md) · [Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
