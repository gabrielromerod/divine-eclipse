<div align="center">

# Divine Eclipse · War of the Pantheons

### Four pantheons. One shared pot. One last survivor.

**Solana Blitz v11 · MagicBlock**<br>
[December 15, 2026 kickoff · one week · online](docs/reference/blitz-v11-rules.md)

[![Hackathon](https://img.shields.io/badge/Hackathon-Solana_Blitz_v11-916310?style=flat-square)](docs/reference/blitz-v11-rules.md)
[![Chain](https://img.shields.io/badge/Chain-Solana_Devnet-423A83?style=flat-square)](docs/08-architecture.md)
[![MagicBlock](https://img.shields.io/badge/MagicBlock-Ephemeral_Rollups-982C46?style=flat-square)](docs/08-architecture.md)
[![Engine](https://img.shields.io/badge/Engine-Unity-423A83?style=flat-square)](docs/08-architecture.md)
[![Status](https://img.shields.io/badge/Status-Training_prototype-916310?style=flat-square)](#project-status)
[![License](https://img.shields.io/badge/Code_license-MIT-982C46?style=flat-square)](LICENSE)

**In this [mobile battle royale](docs/01-concept.md), entry tickets fund the rewards players can secure while the fight is still underway.**

In the [planned four-player MVP](docs/09-mvp-scope.md), Zeus, Ra, Amaterasu, and Inti share one isometric arena. A champion can lose the fight and still keep the [Gold earned from a contract or secured at a sanctuary](docs/07-economy.md).

**[The challenge](#the-challenge)** · **[How a match plays](#how-a-match-plays)** · **[The Divine Treasury](#the-divine-treasury)** · **[How we use MagicBlock](#how-we-use-magicblock)** · **[Get started](#get-started)** · **[Team](#team)** · **[Documentation](#documentation)**

</div>

---

## The challenge

[Solana Blitz v11](docs/reference/blitz-v11-rules.md) asks teams to build game mechanics on top of real ownership. Our design for **Play the Market: Entertainment Finance** gives players a choice during combat. Carry [Divine Loot](docs/07-economy.md#divine-loot) into a fight and risk dropping it, or take it to a sanctuary first.

| Theme requirement | How Divine Eclipse meets it |
| --- | --- |
| **Ownership** | Players keep [secured Gold](docs/07-economy.md#ticket-and-shared-pot) in their wallets and can choose to use it for a later entry. |
| **Game mechanics** | Players can [negotiate a cooperative split](docs/07-economy.md#divine-contracts) before taking an objective. Everyone must agree before the contract starts. |
| **MagicBlock stack** | The planned [delegated ledger](docs/08-architecture.md) records contract progress and rewards for verifiable settlement on Solana Devnet. |

**[Test Gold on Devnet](docs/07-economy.md#competitive-fairness) has no monetary value and cannot buy a competitive advantage.**

## How a match plays

The [match rules](docs/06-match-flow.md) cover five stages. The Final Eclipse takes place during combat.

1. **Entry and assignment.** Four competitive tickets form the [MVP pot](docs/07-economy.md#ticket-and-shared-pot). Each player draws a champion at random.
2. **Preparation, minutes 0–5.** Explore, equip items, and take contracts without eliminations. With [one champion per pantheon](docs/09-mvp-scope.md#full-game-and-mvp-preparation), players may take voluntary contracts across pantheons.
3. **Combat, minutes 5–15.** Mandatory alliances end. The [safe zone shrinks](docs/05-map-and-eclipse.md#safe-zone) as the free-for-all begins.
4. **The Final Eclipse, minute 12.** A [relic](docs/07-economy.md#the-final-eclipse-and-pot-closure) appears inside the safe zone. Capture it for 20 consecutive seconds. Enemy damage resets progress.
5. **Result.** The last survivor wins. If several survive to minute 15, they face up to 60 seconds of sudden death. [Tiebreakers](docs/06-match-flow.md#5-result) determine remaining places, with exact ties sharing prizes.

## The Divine Treasury

In the [Divine Treasury System](docs/07-economy.md), four tickets of 200 test Divine Gold (G) fund one 800 G pot.

| MVP destination | Share | Gold |
| --- | ---: | ---: |
| [Divine Contracts](docs/07-economy.md#divine-contracts) | 50% | 400 G |
| [Divine Loot](docs/07-economy.md#divine-loot) | 10% | 80 G |
| [Divine Ascension](docs/07-economy.md#divine-ascension) | 30% | 240 G |
| [Platform operating reserve](docs/07-economy.md#ticket-and-shared-pot) | 10% | 80 G |
| **Total** | **100%** | **800 G** |

[Final prizes](docs/07-economy.md#divine-ascension) come from the 240 G Divine Ascension fund. First place earns **168 G**, second **48 G**, and third **24 G**. The [pot must close at zero](docs/07-economy.md#the-final-eclipse-and-pot-closure) after rewards, refunds, and the applicable reserve.

## How we use MagicBlock

The [planned integration](docs/08-architecture.md) keeps the pot on Solana Devnet while MagicBlock records economic events during play. The balance display must distinguish an in-match credit from a settled payment. The [checkpoint workflow](docs/decisions/2026-12-16-delegated-ledger.md) still needs validation.

```mermaid
flowchart LR
    P["Solana Devnet<br/>Hold the pot"] --> D["Delegate match state<br/>and reward ledger"]
    D --> E["MagicBlock<br/>Record events"]
    E --> C["Commit checkpoints<br/>every 30 s"]
    C -->|During play| E
    E -->|Match ends| F["Confirm final state<br/>and undelegate"]
    F --> S["Solana Devnet<br/>Settle the pot"]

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
| [Anchor programs](docs/08-architecture.md#planned-components) | Handle the test SPL token, pot custody, rules, and final settlement on Solana Devnet in Rust. |
| [Ephemeral Rollups](docs/08-architecture.md#planned-components) | Track delegated state, contract progress, balances, and rewards. |
| [Solana Unity SDK](docs/08-architecture.md#planned-components) | Connect the game client to Solana. |

## Project status

**Training prototype · December 16, 2026**

The [first playable scene](docs/11-open-items.md#training-prototype) is a solo practice run. The competitive match and treasury described above are planned.

| Area | Current state |
| --- | --- |
| [Game design](docs/README.md) | Complete and documented |
| [Unity client](docs/11-open-items.md#training-prototype) | Sun Trial passed [Play Mode and macOS build checks](docs/art/qa-report.md#import-and-regression) |
| [Champion art](docs/art/asset-manifest.md#champions) | [16 Humanoid prefabs, 16 portraits and 160 clips](docs/art/qa-report.md#character-budgets). The 12 additions have [48 verified effect releases](docs/art/qa-report.md#extended-roster). The [competitive MVP](docs/09-mvp-scope.md) keeps its four champions. |
| [Abilities](docs/art/asset-manifest.md#ability-previews-and-icons) | 64 standalone [effect previews](docs/art/qa-report.md#effect-budgets) and 64 icons |
| [Local arena practice](docs/06-match-flow.md#local-arena-practice) | [160 m expansion and practice rules](docs/decisions/2026-12-16-arena-expansion.md) approved. Implementation and validation pending. |
| [Arena_MVP](docs/art/qa-report.md#arena) | Separate 120 × 120 m scene with [baked lighting](docs/art/qa-report.md#lighting) and [navigation](docs/art/qa-report.md#navigation-and-sightlines), placed [objectives](docs/art/asset-manifest.md#map-checklist) and [visual previews](docs/art/qa-report.md#event-previews) |
| [Game server](docs/11-open-items.md#security-and-integration) | Not implemented yet |
| [Anchor programs](docs/08-architecture.md) | Not implemented yet |
| [MagicBlock integration](docs/11-open-items.md#security-and-integration) | Not implemented yet |
| [Android/iOS builds](docs/09-mvp-scope.md) | Not implemented yet. [Mobile quality checks](docs/art/qa-report.md#editor-rendering) ran in the Mac Editor. Device FPS is unmeasured. |
| [Playtesting](docs/11-open-items.md#playtesting-and-release) | Pending |

## Get started

### 1. Read the project context

Start with the [documentation index](docs/README.md), [MVP acceptance checklist](docs/09-mvp-scope.md#mvp-acceptance-criteria), and [working instructions](AGENTS.md). Review the [open items](docs/11-open-items.md) and record a short plan before implementation.

### 2. Play Sun Trial

Open [the Unity project](client/Divine%20Eclipse) in Unity 6000.7.0f1. With Unity CLI installed, run this from the repository root.

```sh
unity open "client/Divine Eclipse"
```

Open [SunTrial](client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) in the Project window and press **Play**, then **Begin trial**. Click or tap the golden relic and then the turquoise gate. You can also move with WASD or the arrow keys. Use Escape to pause or resume.

Read the [training notes](docs/11-open-items.md#training-prototype) for the time limit, Cloud services, and test coverage. The [server and programs](docs/08-architecture.md) are still planned.

### 3. Preview the arena

Open [Arena_MVP](client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity), enter Play Mode and choose **Divine Eclipse → Art → Arena preview**. The [preview controls](docs/art/pipeline.md#preview-the-arena) show regional warnings, events, the eclipse boundary and capture progress. Sun Trial remains the [default build scene](docs/art/qa-report.md#import-and-regression).

## Repository map

```text
divine-eclipse/
├── README.md                      Project overview
├── AGENTS.md                      Working instructions
├── LICENSE                        MIT license for project code
├── client/Divine Eclipse/         Unity training project and isolated arena scene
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
| [Economy](docs/07-economy.md) and [failure handling](docs/10-reconnection-and-failures.md) | Pot distribution, precision, recovery, and refunds |
| [Architecture](docs/08-architecture.md) and [decisions](docs/README.md#decision-records) | System responsibilities and approved design choices |
| [MVP scope](docs/09-mvp-scope.md) and [open items](docs/11-open-items.md) | Acceptance criteria and pending verification |
| [Art manifest](docs/art/asset-manifest.md), [pipeline](docs/art/pipeline.md) and [QA](docs/art/qa-report.md) | Asset paths, original Blender sources, scene previews and measured budgets |

Project documentation is written in English. The translations are working copies of the [Spanish original](docs/source/Divine_Eclipse.es.md), which remains the source of truth.

## Acknowledgments and responsible use

Thanks to [MagicBlock](docs/reference/blitz-v11-rules.md) for Solana Blitz v11 and to the MagicBlock and Solana teams for the [infrastructure selected for the MVP](docs/08-architecture.md).

**AI assistance** — OpenAI Codex assisted with translation, repository organization, contributor guidance, README presentation, Unity setup, training gameplay, Cloud integration, prototype testing, procedural art, Editor tools and [art validation](docs/art/qa-report.md).

The [MVP](docs/07-economy.md#competitive-fairness) uses only Solana Devnet test tokens with no real monetary value. Project code is covered by the [MIT License](LICENSE).

---

<div align="center">

**Secure the Gold. Survive the eclipse.**

<sub>Solana Blitz v11 · MagicBlock · online</sub>

</div>
