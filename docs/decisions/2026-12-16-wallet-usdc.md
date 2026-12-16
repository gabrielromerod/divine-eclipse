# Wallet-funded USDC and match settlement

Approved December 16, 2026 · Design only

## Context

The separate Divine Gold currency is retired. Each former 1 G corresponds to 0.01 USDC. The conversion preserves ticket values, reward shares and the 10% operating reserve.

## Decision

- Use only test USDC on Solana Devnet for the hackathon. No real funds. [Circle’s USDC contract addresses](https://developers.circle.com/stablecoins/usdc-contract-addresses) list Solana Devnet mint `4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU`, verified December 16, 2026. Real-money mainnet play is a future target.
- Each player links their own wallet through the Solana Unity SDK and pays 2.00 USDC into program custody on Solana. The [budget and prize tables](../07-economy.md) allocate 8.00 USDC for four players or 24.00 for twelve. The MVP has eight 0.10 USDC pickups.
- Reserve 0.40 USDC per Altar of Faith contract. Secure 0.05 every 15 seconds of control, up to eight ticks per contract. Loss of control stops payment without reversing credits. Regaining control before expiry resumes payment up to the cap. Return unpaid reserves at expiry. Other contract rules stand. Guardian names the existing protection objective.
- Record every credit, refund and forfeit immediately on the delegated MagicBlock ledger. Show the changing balance live. Keep 30-second checkpoints, unique IDs and idempotent processing. After undelegation settle once per match to linked wallets’ USDC token accounts. Ephemeral SPL Token remains out of scope.
- Use integer base units only (1,000,000 per USDC, 50,000 per tick). Apply largest remainders with stable match order and close the pot at exactly zero.
- Voluntary departure or failure to reconnect within 60 seconds forfeits all match credits without a ticket refund. Move the balance to a uniquely identified, idempotent forfeit entry. Split it equally among all other participants who did not abandon, using largest remainders in the same settlement. Drop unsecured loot. Combat elimination preserves earnings. Verified server cancellations retain their existing refund rules.

## Consequences

The [paid armor decision](2026-12-16-paid-armor.md) supersedes the fairness rule and the armor deferral below. Monitor coordinated abandonment. Keep the ban on USDC from mobs and pre-release regulatory evaluation. Cosmetic skins and armor purchased with earnings are future work only. [Open questions](../11-open-items.md) include forfeits without eligible recipients.

## Source section

Team approval, December 16, 2026. Supersedes conflicting terms in [§7](../07-economy.md), [§8](../08-architecture.md), [§9](../09-mvp-scope.md) and [§10](../10-reconnection-and-failures.md).
