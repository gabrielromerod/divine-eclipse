# MVP scope

This section separates the four-seat prototype from the evidence needed to accept the online release.

Source: design doc §9 · [Spanish original](source/Divine_Eclipse.es.md)

## Prototype coverage

The [offline Unity journey](17-client-states-and-screens.md) includes onboarding, a local match against three bots and saved receipts. **Play online** uses the [authoritative server](16-gameplay-script.md). It supports four seats, bot fill, a [16-champion draft](../art/evidence/online/menu/Draft.jpg), contracts, armor, combat and results. The default online queue simulates balances in SQLite. [Arena practice](06-match-flow.md#local-arena-practice) is free and separate.

## Planned scope

The original design specified four champions, one per pantheon. The [approved online rules](decisions/2026-12-17-online-rules.md) open the draft to all 16. A four-seat room still fields one Greek, one Egyptian, one Japanese and one Inca champion. The [full game](03-game-mode.md) has 12 seats.

- One stylized 3D arena with an isometric camera, mobile controls, preparation, combat and a progressive eclipse.
- A basic attack, two special abilities and an Ultimate per champion. [Balance testing](11-open-items.md#implementation-and-balance) remains open.
- A [2.00 test USDC ticket](07-economy.md) per seat, an 8.00 ticket pot and the same percentage split as the full game. The release tests use zero armor stake.
- Public, personal and cooperative contracts. The [current server](13-system-map-and-endpoints.md#10-implementation-status) issues three public types. The design covers six.
- A verifiable record of MagicBlock ledger changes and a single wallet settlement after undelegation.

## MVP acceptance criteria

**Two funded WebGL rooms on macOS are required. Neither has a verified ticket yet.** The [release decision](decisions/2026-12-17-online-web-release.md) supersedes the earlier 20-match allocation. The [seven simulated runs](22-diagnosis.md#four-seat-network-acceptance) remain useful regression evidence.

### Verified before funded play

- [x] [Build the local players](22-diagnosis.md#player-builds) and pass [286 server tests in each configuration, 141 Edit Mode tests and four Play Mode tests](../art/evidence/online/blitz/final.json).
- [x] [Complete a simulated match](../art/evidence/online/unity-network.txt) through Menu, reconnect over WebSocket and close every account at zero. [Restart tests](22-diagnosis.md#recovery-checks) cover the 60-second window, expiry and cancellation after unsafe recovery.
- [x] [Exercise altar control and cooperative completion](22-diagnosis.md#rule-checks) locally. Control pays 0.05 every 15 seconds, pauses during interruption and caps at eight ticks.
- [x] [Verify refund correction and replay protection offline](22-diagnosis.md#cancellation-after-a-provisional-result), including a lost response after execution.
- [x] [Confirm treasury test USDC and Phantom browser sign-in](devnet-evidence.md#verified). The signature proved control of the wallet. It did not purchase a ticket.

### Devnet checks

- [x] Fund the [shared deployment payer](devnet-evidence.md#deployment) with test SOL, deploy the reviewed binary and verify the executable and authority.
- [x] [Open, delegate and close a Devnet journal without a deposit](devnet-evidence.md#unpaid-diagnostic--m2). Verify the validator receipt and zero token movement.
- [ ] **W01 · Winner payout.** Verify a Phantom ticket and three server-funded bot tickets against the configured test mint. Finish the match, reconcile events and 30-second checkpoints, verify undelegation and confirm the winner's credit in one settlement.
- [ ] **W02 · Refund.** Confirm a paid entry, then leave while the room is still in Funding. Verify cancellation, full return of paid entries and zero reserve. [Abandonment after play begins](10-reconnection-and-failures.md#disconnections) follows the forfeit rules.
- [ ] Record [public receipts](devnet-evidence.md#match-receipts) for both rooms. Verify no duplicate payment, no distribution above the pot, no critical settlement error and a zero residual for each room.

### Wider validation

Before broader release, verify the [economic rules](07-economy.md) with networked players, including the altar cap and expiry, cooperative rounding, forfeits, intact armor, unsecured drops, combat elimination, the no-USDC rule for mobs and stable refund ordering. Local [forfeit tests](../server/tests/Divine.Tests/ForfeitTests.cs) cover the last participant leaving.

The original Android and iOS device goals, sustained 60 FPS and the 30 FPS mode remain [separate validation work](11-open-items.md#playtesting-and-release). They are outside the current WebGL checks.

## Full game and MVP preparation

In a four-seat room, players can agree on cooperative contracts across pantheons. These agreements create no permanent alliances. The [preparation phase](06-match-flow.md) lasts two minutes.

---

[Game mode](03-game-mode.md) · [Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [Architecture](08-architecture.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
