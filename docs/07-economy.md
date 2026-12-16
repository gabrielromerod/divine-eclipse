# The Divine Treasury System

This section traces each ticket through the match budget, player rewards, and the final zero balance.

Source: design doc §7 · [Spanish original](source/Divine_Eclipse.es.md)

## Ticket and shared pot

Competitive entry costs **200 test Divine Gold (G)** per player. Tickets fund one shared pot per match. Secured Gold stays in the player’s wallet. Players may choose to spend it on future entries. It cannot buy a competitive advantage.

| Destination | Share | Full game (12 × 200 G) | MVP (4 × 200 G) |
| --- | ---: | ---: | ---: |
| Divine Contracts — contracts and missions | 50% | 1,200 G | 400 G |
| Divine Loot — map loot | 10% | 240 G | 80 G |
| Divine Ascension — final prizes | 30% | 720 G | 240 G |
| Platform operating reserve | 10% | 240 G | 80 G |
| **Total** | **100%** | **2,400 G** | **800 G** |

```mermaid
flowchart TD
    P["MVP pot · 800 G"] --> C["Divine Contracts<br/>400 G"]
    P --> L["Divine Loot<br/>80 G"]
    P --> A["Divine Ascension<br/>240 G"]
    P --> O["Operating reserve<br/>80 G"]
    C -->|Available and unclaimed| F["The Final Eclipse"]
    L -->|Available and unclaimed| F
    A --> W["Final prizes<br/>168 G · 48 G · 24 G"]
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
- An incomplete contract releases its reserve back to the available budget when it expires. Ordinary issuance stops at minute 12. Active contracts keep their reserves until completion, expiry, or match end.
- Everyone can see public contracts. Only the intended recipient can see a personal contract.
- Cooperative contracts are voluntary. Eligible participants negotiate shares in 10% increments totaling 100% of the reward. Everyone must agree before starting. The split stays locked until the contract is resolved.

For example, on an 80 G cooperative contract, an agreed 60/40 split credits the two players with 48 G and 32 G respectively. It creates no additional Gold.

| Contract | Condition | Test reward |
| --- | --- | ---: |
| Altar of Faith | Control an altar for 120 consecutive seconds. Losing control resets progress. | 40 G |
| Lost Relic | Retrieve a relic and carry it to a sanctuary. | 60 G |
| Divine Alliance | Complete a cooperative objective with a split agreed in advance. | 80 G |
| Explorer | Complete an exploration objective. | 20 G |
| Custodian | Protect a designated objective. | 30 G |
| Champion Hunt | Eliminate a designated enemy champion during combat. | 50 G |

The catalog and amounts are approved. The specific activation, duration, and verification conditions for new contracts will be finalized during implementation. Selection must respect the MVP’s 400 G budget, the three-active-contract limit, and phase restrictions.

Once the objective is complete and verified, the reward is credited to the player’s balance and secured. Each contract can pay out only once.

## Divine Loot

The shared pot funds Gold loot. The MVP distributes 8 drops of 10 G each, two in each of the four regions, for a total of 80 G. Full-game distribution must stay within its 240 G budget.

A player must pick up loot and carry it to a sanctuary to secure it. If the carrier dies first, the unsecured loot drops on the map. Death does not cost a player Gold from completed contracts or secured loot.

## Divine Ascension

The last survivor is the champion. The top three receive a share of the final prize fund in addition to rewards already earned.

| Place | Share of final fund | Full game | MVP |
| --- | ---: | ---: | ---: |
| 1st | 70% | 504 G | 168 G |
| 2nd | 20% | 144 G | 48 G |
| 3rd | 10% | 72 G | 24 G |
| **Total** | **100%** | **720 G** | **240 G** |

For a final tie, pool the prizes for the tied places and divide them among the tied players without exceeding the final fund. Contract and loot Gold play no part in breaking ties.

There are two rankings, one by survival position and one by Gold earned during the match. Wins also count toward the pantheon’s global score.

## The Final Eclipse and pot closure

At minute 12, available and unclaimed contract and loot funds finance the central relic. Never count rewards twice or draw from the finalists’ fixed prize fund. A player must capture the relic for 20 consecutive seconds to secure the reward. Enemy damage interrupts capture and resets progress.

Return any funds still unclaimed at the end proportionally to participants. Consolidate rewards, the operating reserve, and refunds. The pot must close at exactly zero without creating additional Gold.

## Gold precision and rounding

Gold has 2 decimal places. **1 G = 100 minimum units.** Perform every economic calculation in integer minimum units. Never use floating-point arithmetic.

Apply the largest-remainder method to cooperative splits, tied prizes, and refunds.

1. Assign each participant the whole minimum units in their share.
2. Distribute leftover units in descending order of fractional remainder.
3. Break equal remainders using a stable, deterministic participant order fixed for the match and verifiable by the program. The exact ordering criterion will be documented during implementation.

The allocations must sum exactly to the original amount.

## Competitive fairness

- Everyone pays the same competitive ticket and has equal opportunities to gain power.
- Persistent Gold cannot buy health, damage, speed, respawns, or any other competitive benefit.
- Power earned in one match does not carry into the next.
- Contracts and prizes have limited budgets and verifiable rules.
- Training is free.
- The MVP uses only Devnet tokens with no real monetary value.

---

[Match flow](06-match-flow.md) · [Architecture](08-architecture.md) · [Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
