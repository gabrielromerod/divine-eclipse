# Paid armor and live transfers

Approved December 16, 2026 · Design only

## Context

[§7](../07-economy.md#competitive-fairness) and the [wallet decision](2026-12-16-wallet-usdc.md) say USDC cannot buy a competitive benefit and defer armor bought with earnings. The team wants the opposite for the hackathon. A player puts test USDC at stake as armor. Breaking an enemy’s armor moves part of its value to the attacker immediately. The attacker can spend it on armor at once. The build uses Devnet test USDC only, with no monetary value.

Example: Pachamama stakes 15.00 USDC and Zeus stakes 3.00. Zeus is more skilled. When he breaks one of her pieces, he receives most of its value live and can buy armor with it.

## Decision

**Armor stake.** The 2.00 USDC ticket and its [50/10/30/10 split](../07-economy.md#ticket-and-shared-pot) stay unchanged. Before the match each player may also stake 0.00 to 15.00 USDC as armor, held in program custody in a separate armor account. The stake is not part of the pot split. It becomes the player’s **paid armor value** `s`, capped at 20.00 USDC.

**Diminishing returns.** Paid armor adds durability by an integer rule that the server and program can both verify:

`durability = 100 + floor(200 × s ÷ (s + 6,000,000))` with `s` in USDC base units.

| Paid armor | Durability | Gain over the previous row |
| ---: | ---: | ---: |
| 0.00 | 100 | |
| 3.00 | 166 | +66 |
| 5.00 | 190 | +24 |
| 10.00 | 225 | +35 |
| 15.00 | 242 | +17 |
| 20.00 | 253 | +11 |

Five times the stake gives about 1.46 times the durability. These constants are starting values for playtesting.

**Three pieces.** Armor has a head, torso and legs piece. Each holds a third of the paid value and durability. The torso takes any remainder unit. The server assigns each hit to a piece by a deterministic rule defined with the [hitboxes](2026-12-16-hitboxes.md).

**Crafted plating.** Materials from camps and map points craft up to 60 extra durability of plating. It costs no USDC, absorbs damage before paid armor, and pays nothing when it breaks. Mobs still never award USDC.

**Breaking a piece.** When a paid piece reaches zero durability, divide its value as follows. Use largest remainders for every split.

| Destination | Share |
| --- | ---: |
| Attackers, in proportion to damage dealt to that piece | 70% |
| Divine Ascension final prize fund | 20% |
| Platform operating reserve | 10% |

The attacker’s share is credited to the live ledger balance at once and is secured like other earnings. There is no limit on how much one attacker can collect from the same victim.

**Elimination.** All remaining paid pieces break together. The eliminating champion receives the 70% share. Earnings already credited stay with the eliminated player.

**Forge.** At a sanctuary a player may spend credited balance to raise `s` up to the cap. Purchasing takes 4 seconds and damage interrupts it. The amount moves from the player’s earnings to the armor account inside the ledger and creates no USDC.

**Preparation.** Before minute 5 hits wear only crafted plating, so no USDC moves between players. Transfers begin at the start of combat.

**Catch-up rules.**
- Prefer personal contracts for the players with the lowest paid armor. The contract catalog and the 4.00 USDC budget stay unchanged.
- Champion Hunt names the player with the highest paid armor.
- When a loot point is chosen among equals, choose the one farthest from the highest-staked player.
- Dangerous regions yield more materials.

**Settlement.** Unbroken paid armor returns to its owner in the single settlement. Every stake, purchase, break and return has a unique event ID and is idempotent. Each armor account closes at exactly zero, and so does the pot. Verified server cancellations refund the full stake. On [abandonment](../10-reconnection-and-failures.md), the player takes back the paid armor still intact, but never more than their own original stake. Armor already broken stays with the attackers. Any armor value above the original stake, bought with earnings, joins the forfeit entry with the other earnings. The ticket is not refunded.

## Consequences

Players who stake more start stronger, but the curve limits the gap and skill still decides fights. A staked player risks real value, and a skilled low-stake player can profit from it. Watch for two accounts feeding each other through armor breaks. The 30% retained on every break, the damage minimum for a share and pair monitoring address this. Without a per-victim cap, a feeder account can pass up to 70% of its stake to a partner, so pair monitoring matters most.

The competitive-fairness bullet that USDC cannot buy a competitive benefit no longer applies. Armor purchases move from future work into the MVP. Cosmetic skins stay future work. Open questions are in the [armor section of open items](../11-open-items.md#paid-armor-questions).

## Source section

Team decision, December 16, 2026. Supersedes the fairness rule that USDC cannot buy a competitive benefit and the deferral of armor purchases in the [wallet decision](2026-12-16-wallet-usdc.md). Amends [§6](../06-match-flow.md), [§7](../07-economy.md) and [§8](../08-architecture.md).
