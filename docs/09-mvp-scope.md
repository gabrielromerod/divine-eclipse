# MVP scope

This section defines the planned hackathon build and the evidence required to accept it.

Source: design doc §9 · [Spanish original](source/Divine_Eclipse.es.md)

## Prototype coverage

The [offline Unity journey](17-client-states-and-screens.md) includes onboarding, local bot matches and saved receipts. The [connected prototype](16-gameplay-script.md) supports four seats, bot fill, champion picks, server-authoritative combat and simulated accounting. The [sixteen-character practice roster](06-match-flow.md#local-arena-practice) is separate. Prototype tests do not establish Devnet custody, rollup settlement or mobile acceptance. The [Huawei rehearsal](22-diagnosis.md#physical-android-rehearsal) reached the online simulated queue after all 37 lessons. The six phone scenarios require MagicBlock, including the simulated rooms.

## Planned scope

- 4 simultaneous players and 4 characters, one per pantheon — Zeus, Ra, Amaterasu, and Inti.
- One stylized 3D arena with an isometric camera and mobile controls.
- A match with preparation, combat, and a progressive eclipse.
- A basic attack, two special abilities, and an Ultimate for each MVP character.
- A [wallet ticket](07-economy.md) of 2.00 test USDC, an 8.00 USDC pot in program custody, and the same percentage split as the full game.
- Public, personal, and cooperative contracts. Prioritize functional altar capture, loot collection and securing, and settlement.
- Show MagicBlock ledger changes and their verifiable consolidation on Solana Devnet.
- Android and iOS builds.

## MVP acceptance criteria

- [ ] Complete the [20 distinct four-seat matches](decisions/2026-12-17-online-acceptance.md) with zero critical settlement errors, no duplicate payments and zero remaining in every pot. [Seven local slots passed](22-diagnosis.md#four-seat-network-acceptance). Thirteen anchored slots remain.
- [ ] Validate the 60 FPS target on supported devices and verify the 30 FPS mode.
- [ ] Demonstrate the game on Android and iOS with builds and tests on both systems.
- [ ] Verify reconnection within 60 seconds and abandonment when the window expires.
- [ ] Check the [Devnet mint](decisions/2026-12-16-wallet-usdc.md), SDK wallet linkage, four player-funded tickets and program custody. Use no real funds.
- [ ] Verify 0.05 USDC per 15 seconds of altar control, immediate credit, stop and resume, eight-tick cap, and release of unpaid reserves at expiry.
- [ ] Verify live MagicBlock balances, 30-second checkpoints and a single settlement to wallet USDC token accounts after undelegation.
- [ ] Test voluntary exit and timeout forfeits, unique event IDs, replay protection, unsecured drops, no ticket refund and equal redistribution in integer base units. Verify combat elimination preserves credits and server cancellations follow [§10](10-reconnection-and-failures.md).
- [ ] Check largest remainders and stable ordering for splits, ties, forfeits and refunds. Confirm mobs never award USDC.
- [ ] Test event and settlement retries, including cancellations and refunds. Require zero duplicate payments and no distribution exceeding the pot.
- [ ] Confirm the pot closes at zero after net rewards including redistributed forfeits, refunds, and the operating reserve where applicable.

## Full game and MVP preparation

The full design retains 16 characters and 12 participants. The four-player MVP does not require a choice among multiple gods per pantheon. With one champion per pantheon, players may voluntarily take cooperative contracts across pantheons during preparation. These contracts create no permanent alliances.

---

[Game mode](03-game-mode.md) · [Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [Architecture](08-architecture.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
