# MVP scope

This section defines the planned hackathon build and the evidence required to accept it.

Source: design doc §9 · [Spanish original](source/Divine_Eclipse.es.md)

## Planned scope

- 4 simultaneous players and 4 characters, one per pantheon — Zeus, Ra, Amaterasu, and Inti.
- One stylized 3D arena with an isometric camera and mobile controls.
- A match with preparation, combat, and a progressive eclipse.
- A basic attack, two special abilities, and an Ultimate for each MVP character.
- A competitive ticket of 200 test G, an 800 G pot, and the same percentage split as the full game.
- Public, personal, and cooperative contracts. Prioritize functional altar capture, loot collection and securing, and settlement.
- Show MagicBlock ledger changes and their verifiable consolidation on Solana Devnet.
- Android and iOS builds.

## MVP acceptance criteria

- [ ] Complete at least 20 end-to-end test matches with four simultaneous players and zero critical settlement errors.
- [ ] Validate the 60 FPS target on supported devices and verify the 30 FPS mode.
- [ ] Demonstrate the game on Android and iOS with builds and tests on both systems.
- [ ] Verify reconnection within 60 seconds and abandonment when the window expires.
- [ ] Verify MagicBlock event recording and checkpoints, and pot settlement on Solana Devnet.
- [ ] Test event and settlement retries, including cancellations and refunds. Require zero duplicate payments and no distribution exceeding the pot.
- [ ] Confirm the pot closes at zero after rewards, refunds, and the operating reserve where applicable.

## Full game and MVP preparation

The full design retains 16 characters and 12 participants. The four-player MVP does not require a choice among multiple gods per pantheon. With one champion per pantheon, players may voluntarily take cooperative contracts across pantheons during preparation. These contracts create no permanent alliances.

---

[Game mode](03-game-mode.md) · [Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [Architecture](08-architecture.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
