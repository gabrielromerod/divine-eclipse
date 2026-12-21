# Divine Eclipse documentation

The [Spanish design](source/Divine_Eclipse.es.md) is the historical baseline. Sections 1–11 incorporate later [approved decisions](#decision-records). Sections 12–14 distinguish the target integrations from the running server.

[Global latency proposal and player retest](global-latency-proposal.md)

## Release status

Download [v1.0.0-blitz](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) with repository access. The [publication record](decisions/2026-12-20-blitz-publication.md) lists the tagged builds. Find the [film, slides and updated motion previews](../presentation/README.md) on `main`.

December 20, 2026 · **The four-seat game supports simulated play. Both [funded WebGL checks](devnet-evidence.md#match-receipts) passed on Solana Devnet.** [Run the game](../README.md#run-the-release-on-a-mac) or review the [acceptance checklist](09-mvp-scope.md#mvp-acceptance-criteria).

| Area | Verified | Still missing |
| --- | --- | --- |
| Hosting | [Ten simultaneous simulated rooms](22-diagnosis.md#server-sizing) with 25 network clients and 15 bots on a Mac | Sustained cloud load, concurrent downloads and funded settlement under load |
| Unity and server | [Offline training and bot play](17-client-states-and-screens.md), [online draft, combat, reconnect and simulated settlement](../art/evidence/online/unity-network.txt), [server restart](22-diagnosis.md#recovery-checks) | Broader [human playtests and performance checks](11-open-items.md#playtesting-and-release) |
| Builds and tests | [Mac, WebGL and APK builds](22-diagnosis.md#blitz-builds) and a [Huawei reconnect](22-diagnosis.md#blitz-on-the-huawei). [286 server tests per configuration, 141 Edit Mode and 4 Play Mode tests passed](../art/evidence/online/blitz/final.json) | Funded Android play is unverified. No signed iPhone build or device. |
| Wallet | [Phantom sign-in and signed deposits](22-diagnosis.md#blitz-webgl-approvals) on WebGL with zero initial stake | Check [phone wallet approval](17-wallet-and-solana-sdk.md#limits) on a dedicated installation and test a funded armor stake |
| Ledger and settlement | [Deployment](devnet-evidence.md#deployment), [W01 winner payout](devnet-evidence.md#w01-winner-payout), [W02 refund](devnet-evidence.md#w02-funding-refund) and [zero residual in both rooms](../art/evidence/online/blitz/funded-rooms.json) | Test recovery from an [interrupted funded match](10-reconnection-and-failures.md#server-downtime) on Devnet |

## Documentation map

| Read this | To understand |
| --- | --- |
| [Solana Blitz v11 rules](reference/blitz-v11-rules.md) | The event, theme, stack requirement, prizes, and submission link |
| [§1 · Concept](01-concept.md) | How survival and entry tickets shape the game |
| [§2 · Story](02-story.md) | Why the four realms meet and how wins count |
| [§3 · Game mode](03-game-mode.md) | Full-game format, assignment, controls, and timing |
| [§4 · Pantheons and champions](04-pantheons-and-champions.md) | The roster, class stats, progression, XP, abilities, and hitboxes |
| [§5 · Map and eclipse](05-map-and-eclipse.md) | Regions, hazards, and the safe-zone schedule |
| [§6 · Match flow](06-match-flow.md) | Preparation, combat, The Final Eclipse, and ties |
| [§7 · The Divine Treasury System](07-economy.md) | Wallet-funded USDC, altar ticks, loot, prizes, forfeits and rounding |
| [§8 · Architecture](08-architecture.md) | Server authority, live rollup credits and single wallet settlement |
| [§9 · MVP scope](09-mvp-scope.md) | The four-player build and its acceptance checklist |
| [§10 · Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) | Abandonment, cancellation, and refund calculations |
| [§11 · Open items](11-open-items.md) | Pending implementation, playtesting, and unresolved questions |
| [§12 · Interface contracts](12-interface-contracts.md) | Proposed hexagonal design, services, messages and program instructions |
| [§13 · System map and endpoints](13-system-map-and-endpoints.md) | Every system, endpoint, message, instruction, error and known gap |
| [§14 · Screens, operator console and fakes](14-screens-operator-console-and-fakes.md) | Player screens, test console, replaceable services and the swap plan |
| [§15 · API guide for the Unity team](15-api-guide-for-unity.md) | How to start the server, sign in, queue, pick a champion, pay, play over the socket and read results, with examples |
| [§16 · Gameplay script and status](16-gameplay-script.md) | One match step by step with what works today and what is missing |
| [§17 · Unity player journey](17-client-states-and-screens.md) | First launch, all 37 screens, offline recovery, demos and the Live adapter checklist |
| [Screen gallery](../art/evidence/ui/index.html) · [Training](../art/evidence/ui/tutorial.mp4) · [Opening film](../art/renders/cinematic/intro.mp4) | Compare the three layouts, watch the narrated course and review the in-engine film |
| [Client licenses](art/licenses.md) | Font licenses, offline narrator and production tools |
| [§17 · Wallet screens and the Solana SDK](17-wallet-and-solana-sdk.md) | Devnet sign-in, key ownership, [adapter initialization](17-wallet-and-solana-sdk.md#wallet-initialization) and [phone troubleshooting](17-wallet-and-solana-sdk.md#check-a-phone-connection) |
| [Phantom connection test](testing/phantom-connection.md) · [Agent prompt](testing/phantom-connection-agent-prompt.md) | Layered Android test of the Phantom wallet connection, isolated from the game, with log clues and a report template |
| [Ability and economy glossary](glossary.md) | USDC terms and original Spanish ability names |
| [Arena controls](06-match-flow.md#playing-in-unity) · [Movement audit](art/movement-audit.md) · [Practice tests](art/qa-report.md#local-practice) | How to explore the 160 m arena, fight camps and rivals, and reproduce traversal checks |
| [Art direction](art/style-guide.md) · [Manifest](art/asset-manifest.md) | Pantheon palettes, original sources, Unity paths and per-asset budgets |
| [Art pipeline](art/pipeline.md) · [QA](art/qa-report.md) · [Progress](art/PROGRESS.md) | How to generate and verify models, animation, arena, particles and sprites |
| [Presentation handoff](handoff-presentation.md) | Local players, captures, narration guidance and Explorer links |
| [Devnet evidence](devnet-evidence.md) · [Two-room release](decisions/2026-12-17-online-web-release.md) | Confirmed test funding, Phantom sign-in, program status and match receipts |
| [§22 · Release diagnosis](22-diagnosis.md) · [SDK pins](references/sdk-versions.md) | Baseline, known failures, Devnet operations and independent verification |
| [Decision records](#decision-records) | Which rules are settled and which parameters still need testing |
| [Working instructions](../AGENTS.md) | Planned workspaces, contribution rules, and documentation updates |
| [Project overview](../README.md) | Match summary, team, and implementation status |

## Decision records

December 20, 2026 · [Blitz release and showcase distribution](decisions/2026-12-20-blitz-publication.md)

December 20, 2026 · [Validator receipt versions](decisions/2026-12-20-validator-receipts.md) · [Wallet receipt consistency and release targets](decisions/2026-12-20-blitz-receipts.md) · [Devnet identities](decisions/2026-12-20-blitz-identity.md) · [Deployment delivery](decisions/2026-12-20-deployment-delivery.md) · [Android foreground return](decisions/2026-12-20-android-wallet-return.md) · [Execution log](agent-log.md)

The December 17 online release decisions cover [game rules](decisions/2026-12-17-online-rules.md), [admission and treasury](decisions/2026-12-17-online-modes.md), [queue slot prices](decisions/2026-12-17-online-queue-pricing.md), [funding reserves](decisions/2026-12-17-online-reserve.md), [initial deployment and test funding](decisions/2026-12-17-online-deployment.md), [SBPFv3 and proof validation](decisions/2026-12-17-online-sbpf-v3.md), [client payment checks](decisions/2026-12-17-online-client.md), [payment retries](decisions/2026-12-17-online-payment-retries.md), [initial quote readiness](decisions/2026-12-17-online-quote-readiness.md), [simulated receipts](decisions/2026-12-17-online-attestation.md), [transport](decisions/2026-12-17-online-transport.md), [device checks](decisions/2026-12-17-online-device-qa.md), [phone admission](decisions/2026-12-17-online-phone-preflight.md), [secure phone rehearsal](decisions/2026-12-17-online-remote-rehearsal.md), [host recording](decisions/2026-12-17-android-recording.md), [public player access and browser signing](decisions/2026-12-17-online-gateway.md), [restart behavior](decisions/2026-12-17-online-recovery.md), [checkpoint timing](decisions/2026-12-17-online-clock-checkpoints.md), [lab clocks and evidence](decisions/2026-12-17-online-lab-clock.md), [restarting with settlement pending](decisions/2026-12-17-online-vm-restart.md), [late payment receipts](decisions/2026-12-17-online-late-refund.md), [automated player routes](decisions/2026-12-17-online-test-routes.md), [entry stake recovery](decisions/2026-12-17-entry-armor.md), [rollup holds](decisions/2026-12-17-online-ledger.md), [receipt reconciliation](decisions/2026-12-17-online-reconciliation.md), [worker conflicts](decisions/2026-12-17-online-worker-conflicts.md), [validator outages](decisions/2026-12-17-online-validator-outage.md), [independent evidence](decisions/2026-12-17-online-evidence.md), [reliable match history](decisions/2026-12-17-online-history.md), [in-match earnings](decisions/2026-12-17-mobile-earnings.md), [unranked seats](decisions/2026-12-17-online-abandoned-seats.md), [exit estimates](decisions/2026-12-17-online-exit-warning.md), [server review before leaving](decisions/2026-12-17-online-exit-review.md), [receipts after cancellation](decisions/2026-12-17-online-receipt-refresh.md), [Phantom callbacks](decisions/2026-12-17-online-ios-returns.md), [ranged combat at camps](decisions/2026-12-17-online-camp-tactics.md) and [the original 20-match allocation](decisions/2026-12-17-online-acceptance.md). The [two-room WebGL release decision](decisions/2026-12-17-online-web-release.md) supersedes that allocation.

[Unity player journey](decisions/2026-12-16-unity-player-journey.md) defines the offline match, automatic local completion, saved progress, live adapter and separate demonstrations.

[Champion selection](decisions/2026-12-16-champion-pick.md) covers locking a pick before payment, and the [16-champion pick](decisions/2026-12-17-sixteen-champion-pick.md) widens it to all 16 under the [approved rules](decisions/2026-12-17-online-rules.md). [Short preparation and armor caches](decisions/2026-12-16-armor-caches-shop-and-short-preparation.md) records the origin of the approved timing and budget changes. The [server proposal](decisions/2026-12-16-fake-first-server.md) explains the simulated adapters.

December 16, 2026 · [Wallet USDC and settlement](decisions/2026-12-16-wallet-usdc.md) updates the competitive economy. The hackathon build uses Devnet test USDC only. Practice and Sun Trial have no payment step. The Menu scene starts offline. The server uses a simulated bank by default.

December 18, 2026 · [Wallet return, cancelable sign-in and winner payouts](decisions/2026-12-18-wallet-return-and-payout-screen.md) added cancellation and the winner panel. The [December 20 Android change](decisions/2026-12-20-android-wallet-return.md) restored the foreground fallback for the current wallet session. [Phone approval](22-diagnosis.md#blitz-on-the-huawei) still requires a dedicated test installation.

December 17, 2026 · [Wallet apps only hold the keys](decisions/2026-12-17-wallet-app-only.md) removes the in-game wallet. Phantom signs the challenge and the Devnet entry. See the [current flow](17-wallet-and-solana-sdk.md).

December 16, 2026 · [Arena expansion](decisions/2026-12-16-arena-expansion.md) · [Terrain and visibility](decisions/2026-12-16-regional-terrain.md) · [Jungle encounters](decisions/2026-12-16-jungle-encounters.md) · [Local practice](decisions/2026-12-16-arena-practice.md). These decisions update the English rules. The source preserves the original design.

[Presentation polish](decisions/2026-12-16-presentation-polish.md) sets the [reference and identity rules](art/references.md) for the ridge rebuild and all sixteen champions.

[Full roster art and detailed arena](decisions/2026-12-16-full-roster-art.md) extends visual production to the remaining 12 champions.

[Fake-first server](decisions/2026-12-16-fake-first-server.md) remains a proposal. The [implementation](08-architecture.md#current-implementation) uses a real combat server with simulated signatures and balances.

[Paid armor and live transfers](decisions/2026-12-16-paid-armor.md) lets players stake armor and win USDC by breaking rivals’ armor. It supersedes the earlier fairness rule on buying power.

[MVP art and validation](decisions/2026-12-16-mvp-art.md) describes the asset pipeline and Mac test scope.

[Unity project setup](decisions/2026-12-16-unity-training.md) records the first implementation separately from the original design.

The dates record when the decisions were documented. The source incorporates rounds 1 through 8 without assigning individual decisions to dates or rounds.

| Source | Recorded December 16, 2026 |
| --- | --- |
| [§3 · Game mode](03-game-mode.md) | [Match format and controls](decisions/2026-12-16-game-mode.md) |
| [§4 · Pantheons and champions](04-pantheons-and-champions.md) | [Champion roles and abilities](decisions/2026-12-16-champion-roster.md) · [Base stats by class](decisions/2026-12-16-class-stats.md) · [Progression and XP](decisions/2026-12-16-progression.md) · [Initial MVP ability parameters](decisions/2026-12-16-mvp-abilities.md) · [Initial hitboxes and range](decisions/2026-12-16-hitboxes.md) |
| [§5 · Map and eclipse](05-map-and-eclipse.md) | [Arena layout](decisions/2026-12-16-arena-layout.md) · [Regional events](decisions/2026-12-16-regional-events.md) · [Initial safe-zone schedule](decisions/2026-12-16-safe-zone.md) |
| [§6 · Match flow](06-match-flow.md) | [Match phases](decisions/2026-12-16-match-phases.md) · [Sudden death and standings](decisions/2026-12-16-tiebreakers.md) |
| [§7 · The Divine Treasury System](07-economy.md) | [Tickets and pot distribution](decisions/2026-12-16-pot-distribution.md) · [Divine Contracts](decisions/2026-12-16-divine-contracts.md) · [Contract visibility and cooperative splits](decisions/2026-12-16-cooperative-splits.md) · [Divine Loot](decisions/2026-12-16-divine-loot.md) · [Divine Ascension](decisions/2026-12-16-divine-ascension.md) · [The Final Eclipse and pot closure](decisions/2026-12-16-final-eclipse.md) · [Historical precision rule, superseded](decisions/2026-12-16-gold-precision.md) · [Competitive fairness](decisions/2026-12-16-competitive-fairness.md) |
| [§8 · Architecture](08-architecture.md) | [Component responsibilities](decisions/2026-12-16-architecture.md) · [Multiplayer synchronization](decisions/2026-12-16-multiplayer-sync.md) · [Delegated match ledger](decisions/2026-12-16-delegated-ledger.md) · [Manipulation and collusion](decisions/2026-12-16-integrity.md) |
| [§9 · MVP scope](09-mvp-scope.md) | [Hackathon MVP](decisions/2026-12-16-mvp-scope.md) · [MVP acceptance criteria](decisions/2026-12-16-acceptance.md) |
| [§10 · Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) | [Reconnection and abandonment](decisions/2026-12-16-reconnection.md) · [Server failure and refunds](decisions/2026-12-16-cancellation-refunds.md) |

## Latency netcode

The `net/latency` branch makes a 150–200 ms connection respond on the press while the server keeps authority. See the [decision](decisions/2026-12-21-latency-netcode.md) and the [measurements](playtest/latency/README.md). It includes the [laptop ability targeting](decisions/2026-12-21-keyboard-aim.md) change.

## Playtest candidate

See the local playtest candidate for timing, movement, controls, boss scaling and the balance sample. See the [decision](decisions/2026-12-21-playtest.md) and [release notes](playtest/README.md).
