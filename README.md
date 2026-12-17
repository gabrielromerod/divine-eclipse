<div align="center">

# Divine Eclipse · War of the Pantheons

### Four pantheons. One shared pot. One last survivor.

**Solana Blitz v11 · MagicBlock**<br>
[December 15, 2026 kickoff · one week · online](docs/reference/blitz-v11-rules.md)

[![Hackathon](https://img.shields.io/badge/Hackathon-Solana_Blitz_v11-916310?style=flat-square)](docs/reference/blitz-v11-rules.md)
[![Chain](https://img.shields.io/badge/Chain-Solana_Devnet-423A83?style=flat-square)](docs/08-architecture.md)
[![MagicBlock](https://img.shields.io/badge/MagicBlock-Ephemeral_Rollups-982C46?style=flat-square)](docs/08-architecture.md)
[![Engine](https://img.shields.io/badge/Engine-Unity-423A83?style=flat-square)](docs/08-architecture.md)
[![Status](https://img.shields.io/badge/Status-Arena_practice-916310?style=flat-square)](#project-status)
[![License](https://img.shields.io/badge/Code_license-MIT-982C46?style=flat-square)](LICENSE)

**In this [mobile battle royale](docs/01-concept.md), entry tickets fund the rewards players can secure while the fight is still underway.**

In the [planned four-player MVP](docs/09-mvp-scope.md), Zeus, Ra, Amaterasu, and Inti share one isometric arena. Combat elimination preserves [secured USDC earnings](docs/07-economy.md). [Abandonment](docs/10-reconnection-and-failures.md) forfeits them.

[Play locally in Unity](#2-play-the-arena) with any of the [16 champions](docs/06-match-flow.md#local-arena-practice) and up to 11 AI opponents.

**[The challenge](#the-challenge)** · **[How a match plays](#how-a-match-plays)** · **[The Divine Treasury](#the-divine-treasury)** · **[How we use MagicBlock](#how-we-use-magicblock)** · **[Get started](#get-started)** · **[Team](#team)** · **[Documentation](#documentation)**

</div>

---

## The challenge

[Solana Blitz v11](docs/reference/blitz-v11-rules.md) asks teams to build game mechanics on top of real ownership. Our design for **Play the Market: Entertainment Finance** gives players a choice during combat. Carry [Divine Loot](docs/07-economy.md#divine-loot) into a fight and risk dropping it, or take it to a sanctuary first.

| Theme requirement | How Divine Eclipse meets it |
| --- | --- |
| **Ownership** | Players [pay from their own Solana wallets](docs/07-economy.md#ticket-and-shared-pot) and can reuse settled USDC for a later entry. |
| **Game mechanics** | Players can [negotiate a cooperative split](docs/07-economy.md#divine-contracts) before taking an objective. Everyone must agree before the contract starts. |
| **MagicBlock stack** | The planned [delegated ledger](docs/08-architecture.md) records contract progress and rewards for verifiable settlement on Solana Devnet. |

**[Devnet test USDC in the hackathon build](docs/07-economy.md#competitive-fairness) has no monetary value. Players can stake it as [armor](docs/07-economy.md#paid-armor), with diminishing returns.**

## How a match plays

The [match rules](docs/06-match-flow.md) cover five stages. The Final Eclipse takes place during combat.

1. **Entry and assignment.** Four competitive tickets form the [MVP pot](docs/07-economy.md#ticket-and-shared-pot). Each player draws a champion at random.
2. **Preparation, minutes 0–5.** Explore, equip items, and take contracts without eliminations. With [one champion per pantheon](docs/09-mvp-scope.md#full-game-and-mvp-preparation), players may take voluntary contracts across pantheons.
3. **Combat, minutes 5–15.** Mandatory alliances end. The [safe zone shrinks](docs/05-map-and-eclipse.md#safe-zone) as the free-for-all begins. Under the [paid armor decision](docs/decisions/2026-12-16-paid-armor.md), breaking an enemy’s armor pays you live.
4. **The Final Eclipse, minute 12.** A [relic](docs/07-economy.md#the-final-eclipse-and-pot-closure) appears inside the safe zone. Capture it for 20 consecutive seconds. Enemy damage resets progress.
5. **Result.** The last survivor wins. If several survive to minute 15, they face up to 60 seconds of sudden death. [Tiebreakers](docs/06-match-flow.md#5-result) determine remaining places, with exact ties sharing prizes.

## The Divine Treasury

In the [Divine Treasury System](docs/07-economy.md), four wallet payments of 2.00 test USDC fund an 8.00 USDC pot held by the program on Solana.

| MVP destination | Share | Test amount |
| --- | ---: | ---: |
| [Divine Contracts](docs/07-economy.md#divine-contracts) | 50% | 4.00 USDC |
| [Divine Loot](docs/07-economy.md#divine-loot) | 10% | 0.80 USDC |
| [Divine Ascension](docs/07-economy.md#divine-ascension) | 30% | 2.40 USDC |
| [Platform operating reserve](docs/07-economy.md#ticket-and-shared-pot) | 10% | 0.80 USDC |
| **Total** | **100%** | **8.00 USDC** |

[Final prizes](docs/07-economy.md#divine-ascension) come from the 2.40 USDC Divine Ascension fund. First place earns **1.68 USDC**, second **0.48 USDC**, and third **0.24 USDC**. The [pot must close at zero](docs/07-economy.md#the-final-eclipse-and-pot-closure) after net rewards, refunds, and the applicable reserve.

[Altar of Faith](docs/07-economy.md#divine-contracts) credits 0.05 USDC every 15 seconds of control, up to 0.40 per contract. [Forfeited earnings](docs/07-economy.md#abandonment-and-redistribution) go equally to the other participants who did not abandon.

## How we use MagicBlock

The [planned integration](docs/08-architecture.md) keeps the pot on Solana Devnet while MagicBlock records economic events during play. Players will see credits live. After undelegation, one settlement will send net USDC to their linked wallets’ token accounts. The [checkpoint workflow](docs/decisions/2026-12-16-delegated-ledger.md) still needs validation.

```mermaid
flowchart LR
    P["Solana Devnet<br/>Hold the pot"] --> D["Delegate match state<br/>and reward ledger"]
    D --> E["MagicBlock<br/>Record events"]
    E --> C["Commit checkpoints<br/>every 30 s"]
    C -->|During play| E
    E -->|Match ends| F["Confirm final state<br/>and undelegate"]
    F --> S["Solana Devnet<br/>Settle USDC once"]

    classDef gold fill:#FAEECF,stroke:#916310,color:#392909;
    classDef indigo fill:#EAE9FB,stroke:#423A83,color:#221D49;
    classDef crimson fill:#FBE6EB,stroke:#982C46,color:#4A1424;
    class P,S gold;
    class D,E,C indigo;
    class F crimson;
```

| Component | Responsibility |
| --- | --- |
| [Unity client](docs/08-architecture.md#planned-components) | Render the 3D arena and handle the camera, animation, and touch interface in C#. |
| [Game server](docs/08-architecture.md#multiplayer-synchronization) | Validate movement, combat, and objectives with an initial authoritative simulation rate of 30 Hz. |
| [Anchor programs](docs/08-architecture.md#planned-components) | Handle test USDC, pot custody, rules, and final settlement on Solana Devnet in Rust. |
| [Ephemeral Rollups](docs/08-architecture.md#planned-components) | Track delegated state, contract progress, balances, and rewards. |
| [Solana Unity SDK](docs/08-architecture.md#planned-components) | Link player wallets and request ticket payments. |

## Project status

**Local arena practice · December 16, 2026**

[Arena practice](docs/06-match-flow.md#playing-in-unity) and [Sun Trial](docs/11-open-items.md#training-prototype) run in Unity. The [competitive match](docs/09-mvp-scope.md) and [treasury](docs/08-architecture.md) are planned.

[![The 160 m arena at the eclipse, from the isometric camera](art/renders/Practice/Map/Isometric.png)](docs/art/qa-report.md#arena)

| Area | Current state |
| --- | --- |
| [Game design](docs/README.md) | Complete and documented |
| [Unity client](docs/06-match-flow.md#playing-in-unity) | Both scenes [imported and built for Apple Silicon](docs/art/qa-report.md#import-and-regression). Arena practice passed [Play Mode checks](docs/art/qa-report.md#local-practice). The [build scene list](client/Divine%20Eclipse/ProjectSettings/EditorBuildSettings.asset) opens Menu first and includes Sun Trial and Arena_MVP. |
| [Champion art](docs/art/asset-manifest.md#champions) | [16 Humanoid prefabs, 16 portraits and 160 clips](docs/art/qa-report.md#character-budgets). All 16 have [individual faces and revised attacks](docs/art/qa-report.md#champion-identities), [animated shadows](docs/art/qa-report.md#contacts-and-shadows) and [secondary motion](docs/art/qa-report.md#secondary-motion-and-magic). The [competitive MVP](docs/09-mvp-scope.md) keeps its four champions. |
| [Abilities](docs/art/asset-manifest.md#ability-previews-and-icons) | 64 standalone [effect previews](docs/art/qa-report.md#effect-budgets) and 64 icons |
| [Local arena practice](docs/06-match-flow.md#local-arena-practice) | Play any champion with 11 or 3 AI. [All 64 actions](docs/art/qa-report.md#local-practice) tested with both groups. [36 special abilities](docs/04-pantheons-and-champions.md#provisional-abilities-for-local-practice) have provisional tuning. |
| [Arena_MVP](docs/art/qa-report.md#arena) | 160 × 160 m with [Andean terraces](docs/art/qa-report.md#andean-ridge), [targeted lightning](docs/art/qa-report.md#olympus-storm), [regional terrain](docs/05-map-and-eclipse.md#terrain-and-trails), [12 camps and four bosses](docs/art/asset-manifest.md#jungle-encounters), [baked routes](docs/art/qa-report.md#navigation-and-sightlines) and a [shrinking eclipse](docs/05-map-and-eclipse.md#safe-zone) |
| [Wallet and USDC economy](docs/decisions/2026-12-16-wallet-usdc.md) | Design approved. Payments, live balances, forfeits and settlement are not implemented yet. |
| [Paid armor](docs/decisions/2026-12-16-paid-armor.md) | Design approved. Stake armor, break it for live USDC transfers, with diminishing returns. Not implemented yet. |
| [Interface contracts](docs/12-interface-contracts.md) , [system map](docs/13-system-map-and-endpoints.md) and [screens and fakes](docs/14-screens-operator-console-and-fakes.md) | Proposed hexagonal design, 26 systems, endpoints, 24 screens, an operator console and the plan to swap fakes for real services. For team review. |
| [Game server](server/AGENTS.md) | Built in C# with only the money simulated. The [money core](server/src/Divine.Core/Economy/MatchEconomy.cs), the [match lifecycle](server/src/Divine.Core/Match/Match.cs), matchmaking, wallet login, contracts, altar, cooperative splits, loot, relic, armor purchases, the HTTP API and the WebSocket channel run for real, with the ledger and the wallet bank simulated in SQLite. The server also runs the authoritative fight at 30 steps a second, using the client's own arena rules, with armor absorbing damage and paying attackers when it breaks, bots filling empty seats and a `.env` file for host and port so other computers join the same server. 100 tests pass, including 200 random matches that close at zero and full matches played over HTTP and WebSocket. The Unity client has a network layer (`Assets/Scripts/Net`) and a menu (`Assets/Scripts/Menu`, scene `Menu`) with server address, login, home, stake, queue, payment and roster screens, checked against the live server. The arena scene also plays a server match: the client mirrors the server's snapshots, sends movement, attacks and abilities, and shows earnings, armor and the result (verified by moving a champion through the real arena scene against a live server). Walking over loot picks it up, entering a sanctuary secures it, standing on an altar earns ticks and holding the center alone captures the relic, with all of them on the minimap (loot, altars, sanctuaries and relics are also drawn in the 3D world as spinning gold, rings and beams, and a ring at each champion's feet shows its intact armor pieces). The menu also has a profile screen with totals, recent matches and the pantheon ranking. The preparation is a 2:00 countdown, four armor caches near the center give 0.50 USDC of armor to the first player to arrive, armor is bought at villages and sanctuaries (`GET /shop`), bounty loot appears in gold waves every minute, and sign-up takes a nickname and a country ([decision](docs/decisions/2026-12-16-armor-caches-shop-and-short-preparation.md); [gameplay script](docs/16-gameplay-script.md)). Players pick their champion before paying (decision [champion pick](docs/decisions/2026-12-16-champion-pick.md)), and the [API guide for the Unity team](docs/15-api-guide-for-unity.md) explains every call. The Divine Alliance contract and the forge location rules are still operator-only, and match recovery after a restart and the operator console screens are not built yet. See the [implementation status](docs/13-system-map-and-endpoints.md#10-implementation-status). |
| [Anchor programs](docs/08-architecture.md) | Not implemented yet |
| [MagicBlock integration](docs/11-open-items.md#security-and-integration) | Not implemented yet |
| [Android/iOS builds](docs/09-mvp-scope.md) | Not implemented yet. [Mobile, Web and Desktop profiles](docs/art/qa-report.md#editor-rendering) measured in the Mac Editor. Device and browser FPS are unmeasured. |
| [Playtesting](docs/11-open-items.md#playtesting-and-release) | [Local simulation checks](docs/art/qa-report.md#local-practice) completed. Balance and competitive acceptance tests pending. |

## Get started

### 1. Read the project context

Start with the [documentation index](docs/README.md), [MVP acceptance checklist](docs/09-mvp-scope.md#mvp-acceptance-criteria), and [working instructions](AGENTS.md). Review the [open items](docs/11-open-items.md) and record a short plan before implementation.

### 2. Play the arena

Open [the Unity project](client/Divine%20Eclipse) in Unity 6000.7.0f1. With Unity CLI installed, run this from the repository root.

```sh
unity open "client/Divine Eclipse"
```

Open [Arena_MVP](client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) and press **Play**. Choose a champion and select **Enter arena**. The [practice controls](docs/06-match-flow.md#playing-in-unity) support keyboard, mouse and touch.

- Move with **WASD** or the arrow keys. Hold **Space** for assisted basic attacks.
- Hold **Q**, **E** or **R** to aim. Point at the ground and release. Explore and clear camps to [unlock abilities](docs/04-pantheons-and-champions.md).
- Click the minimap to expand it. Use **Escape** to pause or **Skip to combat** to [start lethal combat](docs/06-match-flow.md#local-arena-practice).

[Champion selection](art/renders/Practice/HUD/roster.png) · [In play](art/renders/Practice/HUD/local.png) · [Landmarks](art/renders/Practice/Map/LandmarkComparison.png) · [Editor preview](docs/art/pipeline.md#preview-the-arena)

### 3. Play Sun Trial

Open [SunTrial](client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) in the Project window and press **Play**, then **Begin trial**. Click or tap the golden relic and then the turquoise gate. You can also move with WASD or the arrow keys. Use Escape to pause or resume.

Read the [training notes](docs/11-open-items.md#training-prototype) for the time limit, Cloud services, and test coverage. The [server and programs](docs/08-architecture.md) are still planned.

## Repository map

```text
divine-eclipse/
├── README.md                      Project overview
├── AGENTS.md                      Working instructions
├── LICENSE                        MIT license for project code
├── client/Divine Eclipse/         Unity arena practice, Editor tools and Sun Trial
├── art/                          Blender scripts, editable sources, renders and measurements
├── server/                        Authoritative game server · planned
├── programs/                      Anchor programs and tests · planned
└── docs/
    ├── README.md                  Documentation index
    ├── 01-… through 11-…          Numbered design sections in English
    ├── glossary.md                English and Spanish ability names
    ├── art/                      Asset inventory, art direction, production log and QA
    ├── decisions/                 Dated design decisions
    ├── reference/                 Solana Blitz v11 rules
    └── source/                    Untouched Spanish design
```

## Team

| Member | Connect |
| --- | --- |
| **Renzo Josimar Felix Aponte** | [LinkedIn](https://pe.linkedin.com/in/renzo-josimar-felix-aponte-85b858352) · [GitHub](https://github.com/RenzoFelixAponte) |
| **Christian Maxim Ricardo Frisancho Mayorga** | [LinkedIn](https://pe.linkedin.com/in/christian-frisancho-41198428b) · [GitHub](https://github.com/ChristianFrisancho) |
| **Gabriel Eduardo Romero Diez** | [LinkedIn](https://www.linkedin.com/in/gabriel-eduardo-romero-diez) · [GitHub](https://github.com/gabrielromerod) |
| **Juan Aquino Espinoza** | [LinkedIn](https://pe.linkedin.com/in/juan-aquino-espinoza-300319315) · [GitHub](https://github.com/Lavacacharles) |

## Documentation

| Read this | To understand |
| --- | --- |
| [Documentation index](docs/README.md) | All 11 design sections and their sources |
| [Event rules](docs/reference/blitz-v11-rules.md) | Theme, stack requirement, awards, and submission |
| [Story](docs/02-story.md) and [game mode](docs/03-game-mode.md) | The four realms and the full match format |
| [Champions](docs/04-pantheons-and-champions.md) and [glossary](docs/glossary.md) | Class stats, ability parameters, and original names |
| [Match flow](docs/06-match-flow.md) and [arena](docs/05-map-and-eclipse.md) | Preparation, environmental hazards, and victory |
| [Practice](docs/06-match-flow.md#playing-in-unity) and [traversal audit](docs/art/movement-audit.md) | Controls, exploration, cover, movement fixes and tests |
| [Economy](docs/07-economy.md) and [failure handling](docs/10-reconnection-and-failures.md) | USDC budgets, forfeits, settlement and refunds |
| [Architecture](docs/08-architecture.md) and [decisions](docs/README.md#decision-records) | System responsibilities and approved design choices |
| [MVP scope](docs/09-mvp-scope.md) and [open items](docs/11-open-items.md) | Acceptance criteria and pending verification |
| [Art manifest](docs/art/asset-manifest.md), [pipeline](docs/art/pipeline.md) and [QA](docs/art/qa-report.md) | Asset paths, original Blender sources, scene previews and measured budgets |

Project documentation is written in English. The English working copies reflect the [Spanish original](docs/source/Divine_Eclipse.es.md) and later [approved decisions](docs/README.md#decision-records).

## Acknowledgments and responsible use

Thanks to [MagicBlock](docs/reference/blitz-v11-rules.md) for Solana Blitz v11 and to the MagicBlock and Solana teams for the [infrastructure selected for the MVP](docs/08-architecture.md).

**AI assistance** — OpenAI Codex assisted with translation, repository organization, contributor guidance, README presentation, Unity setup, training gameplay, Cloud integration, prototype testing, procedural art, Editor tools, [local gameplay and AI](docs/06-match-flow.md#local-arena-practice), interface design and [validation](docs/art/qa-report.md).

The [MVP](docs/07-economy.md#competitive-fairness) will use only Solana Devnet test USDC with no real monetary value. Project code is covered by the [MIT License](LICENSE).

---

<div align="center">

**Hold the altar. Survive the eclipse.**

<sub>Solana Blitz v11 · MagicBlock · online</sub>

</div>
