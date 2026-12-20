# Concept

This section explains how the battle for survival and the shared pot fit together.

Source: design doc §1 · [Spanish original](source/Divine_Eclipse.es.md)

Divine Eclipse is a 3D multiplayer battle royale for Android and iOS inspired by four mythologies. Greek, Egyptian, Japanese, and Inca champions first cooperate within their pantheons, then fight in a free-for-all until one survivor remains.

The economy is part of play. In the [funded mode](07-economy.md), each player pays 2.00 USDC from their linked wallet into a shared pot. Contracts, secured loot and prizes update a live match balance. After undelegation one settlement sends net earnings to wallets. Players may reuse settled USDC for entry. The approved [armor rule](07-economy.md#paid-armor) allows a capped defensive advantage with diminishing returns. The [default server](08-architecture.md#current-implementation) simulates balances. The [funded WebGL tests](devnet-evidence.md#match-receipts) used Devnet test USDC with no monetary value.

---

[Story](02-story.md) · [Game mode](03-game-mode.md) · [The Divine Treasury System](07-economy.md) · [Documentation index](README.md)
