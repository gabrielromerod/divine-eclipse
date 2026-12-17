<div align="center">

# Divine Eclipse · War of the Pantheons

### Four pantheons. One shared pot. One last survivor.

**Solana Blitz v11 · MagicBlock**<br>
[December 15, 2026 kickoff · one week · online](docs/reference/blitz-v11-rules.md)

[![Hackathon](https://img.shields.io/badge/Hackathon-Solana_Blitz_v11-916310?style=flat-square)](docs/reference/blitz-v11-rules.md)
[![Chain](https://img.shields.io/badge/Chain-Solana_Devnet-423A83?style=flat-square)](docs/08-architecture.md)
[![MagicBlock](https://img.shields.io/badge/MagicBlock-Ephemeral_Rollups-982C46?style=flat-square)](docs/08-architecture.md)
[![Engine](https://img.shields.io/badge/Engine-Unity-423A83?style=flat-square)](docs/08-architecture.md)
[![Status](https://img.shields.io/badge/Status-Server_prototype-916310?style=flat-square)](#project-status)
[![License](https://img.shields.io/badge/Code_license-MIT-982C46?style=flat-square)](LICENSE)

**In this [mobile battle royale](docs/01-concept.md), entry tickets fund the rewards players can secure while the fight is still underway.**

In the [four-player prototype](docs/16-gameplay-script.md) and [planned MVP](docs/09-mvp-scope.md), Zeus, Ra, Amaterasu, and Inti share one isometric arena. Combat elimination preserves [secured USDC earnings](docs/07-economy.md). [Abandonment](docs/10-reconnection-and-failures.md) forfeits them.

[Play locally in Unity](#2-play-the-arena) with any of the [16 champions](docs/06-match-flow.md#local-arena-practice) and up to 11 AI opponents.

**[The challenge](#the-challenge)** · **[How a match plays](#how-a-match-plays)** · **[The Divine Treasury](#the-divine-treasury)** · **[How we use MagicBlock](#how-we-use-magicblock)** · **[Get started](#get-started)** · **[Team](#team)** · **[Documentation](#documentation)**

</div>

---

## The challenge

[Solana Blitz v11](docs/reference/blitz-v11-rules.md) asks teams to build game mechanics on top of real ownership. Our design for **Play the Market: Entertainment Finance** gives players a choice during combat. Carry [Divine Loot](docs/07-economy.md#divine-loot) into a fight and risk dropping it, or take it to a sanctuary first.

| Theme requirement | How Divine Eclipse meets it |
| --- | --- |
| **Ownership** | The design lets players [pay from their own Solana wallets](docs/07-economy.md#ticket-and-shared-pot) and can reuse settled USDC for a later entry. |
| **Game mechanics** | The design lets players [negotiate a cooperative split](docs/07-economy.md#divine-contracts) before taking an objective. Everyone must agree before the contract starts. |
| **MagicBlock stack** | The planned [delegated ledger](docs/08-architecture.md) records contract progress and rewards for verifiable settlement on Solana Devnet. |

**The [current server](docs/08-architecture.md#current-implementation) simulates balances in SQLite. The planned [Devnet build](docs/07-economy.md#competitive-fairness) uses test USDC only. Neither carries real monetary value.**

## How a match plays

The [server prototype](docs/16-gameplay-script.md) uses the following timeline. The team still needs to approve the [shorter preparation and cache funding](docs/decisions/2026-12-16-armor-caches-shop-and-short-preparation.md).

1. **Entry and selection.** Keep the draw or [lock one of the 16 champions](docs/decisions/2026-12-17-sixteen-champion-pick.md) before paying. Each player pays a simulated 2.00 USDC ticket plus an optional armor stake.
2. **Preparation, minutes 0–2.** Explore, race for [armor caches](docs/07-economy.md#server-prototype) and collect loot. Nobody can be eliminated.
3. **Combat, minutes 2–15.** Armor absorbs damage and breaking it pays attackers. The [safe zone](docs/05-map-and-eclipse.md#safe-zone) starts shrinking at minute 5.
4. **The Final Eclipse, minute 12.** A [relic](docs/07-economy.md#the-final-eclipse-and-pot-closure) appears inside the safe zone. Capture it for 20 consecutive seconds. Enemy damage resets progress.
5. **Result.** The last survivor wins. If several survive to minute 15, they face up to 60 seconds of sudden death. [Tiebreakers](docs/06-match-flow.md#5-result) determine remaining places, with exact ties sharing prizes.

## The Divine Treasury

Four tickets of 2.00 USDC fund the [8.00 USDC pot](docs/07-economy.md). Armor stakes are separate. The server simulates custody in SQLite. Solana program custody is planned.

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

**Four-player server prototype · Local practice · Landing page v1**

Start in [Menu](docs/15-api-guide-for-unity.md) for a server match or open [Arena_MVP](#2-play-the-arena) directly for offline practice. The [gameplay walkthrough](docs/16-gameplay-script.md) distinguishes tested behavior from screens awaiting review.

[![The 160 m arena at the eclipse, from the isometric camera](art/renders/Practice/Map/Isometric.png)](docs/art/qa-report.md#arena)

| Area | Current state |
| --- | --- |
| [Game design](docs/README.md) | Complete and documented |
| [Unity client](docs/06-match-flow.md#playing-in-unity) | Arena practice and Sun Trial [imported and built for Apple Silicon](docs/art/qa-report.md#import-and-regression). Arena practice passed [Play Mode checks](docs/art/qa-report.md#local-practice). The [build scene list](client/Divine%20Eclipse/ProjectSettings/EditorBuildSettings.asset) opens Menu first and includes Sun Trial and Arena_MVP. |
| [Champion art](docs/art/asset-manifest.md#champions) | [16 Humanoid prefabs, 16 portraits and 160 clips](docs/art/qa-report.md#character-budgets). All 16 have [individual faces and revised attacks](docs/art/qa-report.md#champion-identities), [animated shadows](docs/art/qa-report.md#contacts-and-shadows) and [secondary motion](docs/art/qa-report.md#secondary-motion-and-magic). The [competitive MVP](docs/09-mvp-scope.md) keeps its four champions. |
| [Abilities](docs/art/asset-manifest.md#ability-previews-and-icons) | 64 standalone [effect previews](docs/art/qa-report.md#effect-budgets) and 64 icons |
| [Local arena practice](docs/06-match-flow.md#local-arena-practice) | Play any champion with 11 or 3 AI. [All 64 actions](docs/art/qa-report.md#local-practice) tested with both groups. [36 special abilities](docs/04-pantheons-and-champions.md#provisional-abilities-for-local-practice) have provisional tuning. |
| [Arena_MVP](docs/art/qa-report.md#arena) | 160 × 160 m with [Andean terraces](docs/art/qa-report.md#andean-ridge), [targeted lightning](docs/art/qa-report.md#olympus-storm), [regional terrain](docs/05-map-and-eclipse.md#terrain-and-trails), [12 camps and four bosses](docs/art/asset-manifest.md#jungle-encounters), [baked routes](docs/art/qa-report.md#navigation-and-sightlines) and a [shrinking eclipse](docs/05-map-and-eclipse.md#safe-zone) |
| [Server and multiplayer](docs/08-architecture.md#current-implementation) | .NET 10 handles matchmaking, bots, 30 Hz combat and objectives. Unity sends commands and displays server snapshots over WebSocket. |
| [Unity menu](docs/16-gameplay-script.md) | Server selection, sign-in (simulated or Devnet wallet), profile, queue, champion pick with portraits and actions, payment and results. Cross-computer play and a full screen review remain pending. |
| [Treasury and armor](docs/07-economy.md#server-prototype) | Simulated wallet, ticket collection, armor purchases, loot, contract credits and settlement. Solana wallet signatures and transfers remain pending. Every movement is mapped in the [money flow](docs/18-money-flow.md). Match history, player totals and the champion, armor and plate catalogs are stored in SQLite ([schema](docs/20-database.md)); the armor screen shows each pantheon's themed set ([screens](docs/21-screens.md)). Logs go to the console, files and Loki. |
| [Landing page](docs/16-gameplay-script.md#landing-page) | React and Vite site with champion selection, an altar demo and simulated entry. |
| [Interfaces and gaps](docs/13-system-map-and-endpoints.md#10-implementation-status) | HTTP and WebSocket routes exist. The [operator console](docs/14-screens-operator-console-and-fakes.md) remains a proposal. |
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

Read the [training notes](docs/11-open-items.md#training-prototype) for the time limit, Cloud services, and test coverage.

### 4. Play a server match

Follow the [API guide](docs/15-api-guide-for-unity.md#1-start-the-server) to configure the .NET 10 server. From the repository root run

```sh
cd server
dotnet run --project src/Divine.Api --no-launch-profile
```

Open [Menu](client/Divine%20Eclipse/Assets/Scenes/Menu.unity), press **Play** and connect to `http://localhost:5199` for a same-machine session. Sign in with a development name, request test funds and choose bots or other players. [Pick a champion and confirm payment](docs/15-api-guide-for-unity.md#4-from-queue-to-match) before the room times out.

### 5. Preview the landing page

From the repository root run `cd landing-gods`, then `npm ci` and `npm run dev`. Open the URL printed by Vite. The [entry demo](docs/16-gameplay-script.md#landing-page) runs independently of the match server.

## Repository map

```text
divine-eclipse/
├── README.md                      Project overview
├── AGENTS.md                      Working instructions
├── LICENSE                        MIT license for project code
├── client/Divine Eclipse/         Menu, connected matches, practice and Sun Trial
├── art/                          Blender scripts, editable sources, renders and measurements
├── server/                        Authoritative C# server, SQLite and tests
├── landing-gods/                  React and Vite landing page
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
| [Documentation index](docs/README.md) | Design, decisions, implementation and QA |
| [API guide](docs/15-api-guide-for-unity.md) and [walkthrough](docs/16-gameplay-script.md) | Server setup, simulated payments and known gaps |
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
