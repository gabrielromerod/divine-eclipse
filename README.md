<div align="center">

# Divine Eclipse · War of the Pantheons

### Four pantheons. One shared pot. One last survivor.

**Solana Blitz v11 · MagicBlock**<br>
[December 15, 2026 kickoff · one week · online](docs/reference/blitz-v11-rules.md)

[![Hackathon](https://img.shields.io/badge/Hackathon-Solana_Blitz_v11-916310?style=flat-square)](docs/reference/blitz-v11-rules.md)
[![Chain](https://img.shields.io/badge/Chain-Solana_Devnet-423A83?style=flat-square)](docs/08-architecture.md)
[![MagicBlock](https://img.shields.io/badge/MagicBlock-Ephemeral_Rollups-982C46?style=flat-square)](docs/08-architecture.md)
[![Engine](https://img.shields.io/badge/Engine-Unity-423A83?style=flat-square)](docs/08-architecture.md)
[![Status](https://img.shields.io/badge/Status-Playable_prototype-916310?style=flat-square)](#project-status)
[![License](https://img.shields.io/badge/Code_license-MIT-982C46?style=flat-square)](LICENSE)

**In this [mobile battle royale](docs/01-concept.md), entry tickets fund the rewards players can secure while the fight is still underway.**

In the [four-player prototype](docs/16-gameplay-script.md) and [planned MVP](docs/09-mvp-scope.md), Zeus, Ra, Amaterasu, and Inti share one isometric arena. Combat elimination preserves [secured USDC earnings](docs/07-economy.md). [Abandonment](docs/10-reconnection-and-failures.md) forfeits them.

[Watch the opening film](art/renders/cinematic/intro.mp4) · [Play offline](docs/17-client-states-and-screens.md#first-match) · [Explore all 16 champions in practice](docs/06-match-flow.md#local-arena-practice)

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

**The [current server](docs/08-architecture.md#current-implementation) simulates balances in SQLite by default. The optional [Devnet wallet flow](docs/17-wallet-and-solana-sdk.md) uses test USDC only. Neither carries real monetary value.**

## How a match plays

The [server](docs/16-gameplay-script.md) uses the [approved two-minute preparation and contract-funded armor caches](docs/decisions/2026-12-17-online-rules.md).

1. **Entry and selection.** Keep the draw or [lock one of the 16 champions](docs/decisions/2026-12-17-sixteen-champion-pick.md) before paying. Each player pays a 2.00 test USDC ticket plus an optional armor stake.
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
| [Solana Unity SDK](docs/17-wallet-and-solana-sdk.md#wallet-initialization) | Connect a phone wallet and request Devnet test USDC payments. |

## Project status

**Playable offline journey · Four-player server prototype · Local practice**

Open [Menu](docs/17-client-states-and-screens.md#first-match) to play a four-seat match against three bots without a server. [The walkthrough](docs/16-gameplay-script.md) covers controls, objectives and payouts. **The offline game simulates test USDC with no real value.**

[Opening film](art/renders/cinematic/intro.mp4) · [Narrated training run](art/evidence/ui/tutorial.mp4) · [Compare screen layouts](art/evidence/ui/index.html) · [Evidence guide](docs/17-client-states-and-screens.md#verification-results)

[![The 160 m arena at the eclipse, from the isometric camera](art/renders/Practice/Map/Isometric.png)](docs/art/qa-report.md#arena)

| Area | Current state |
| --- | --- |
| [Game design](docs/README.md) | Complete and documented |
| [Unity client](docs/06-match-flow.md#playing-in-unity) | [Apple Silicon](art/evidence/ui/mac-check.json) and [Web](art/evidence/ui/web-check.json) players built with zero errors. [Menu, Sun Trial and Arena_MVP](client/Divine%20Eclipse/ProjectSettings/EditorBuildSettings.asset) opened during validation. [Browser controls](art/evidence/ui/browser/README.md) and [Mobile preset timings on Mac](art/evidence/ui/performance/README.md) checked. [Huawei frame times](docs/22-diagnosis.md#reviewed-exit-on-android) cover a simulated room. Performance on iPhone remains unmeasured. [Build and run locally](docs/17-client-states-and-screens.md#build-the-players). |
| [Champion art](docs/art/asset-manifest.md#champions) | [16 Humanoid prefabs, 16 portraits and 160 clips](docs/art/qa-report.md#character-budgets). All 16 have [individual faces and revised attacks](docs/art/qa-report.md#champion-identities), [animated shadows](docs/art/qa-report.md#contacts-and-shadows) and [secondary motion](docs/art/qa-report.md#secondary-motion-and-magic). The [online draft](art/evidence/online/menu/Draft.jpg) offers all 16 for four seats. |
| [Abilities](docs/art/asset-manifest.md#ability-previews-and-icons) | 64 standalone [effect previews](docs/art/qa-report.md#effect-budgets) and 64 icons |
| [Local arena practice](docs/06-match-flow.md#local-arena-practice) | Play any champion with 11 or 3 AI. [All 64 actions](docs/art/qa-report.md#local-practice) tested with both groups. [36 special abilities](docs/04-pantheons-and-champions.md#provisional-abilities-for-local-practice) have provisional tuning. |
| [Arena_MVP](docs/art/qa-report.md#arena) | 160 × 160 m with [Andean terraces](docs/art/qa-report.md#andean-ridge), [targeted lightning](docs/art/qa-report.md#olympus-storm), [regional terrain](docs/05-map-and-eclipse.md#terrain-and-trails), [12 camps and four bosses](docs/art/asset-manifest.md#jungle-encounters), [baked routes](docs/art/qa-report.md#navigation-and-sightlines) and a [shrinking eclipse](docs/05-map-and-eclipse.md#safe-zone) |
| [Online release](docs/22-diagnosis.md) | [282 server tests in Debug and Release](art/evidence/online/maintenance/worker-conflicts.txt) and [130 Unity Edit Mode and four Play Mode tests](docs/22-diagnosis.md#player-builds) passed. [Refunds after operator review](docs/22-diagnosis.md#cancellation-after-a-provisional-result), [updated exit amounts on Android](docs/22-diagnosis.md#reviewed-exit-on-android), [restart and reconnect](docs/22-diagnosis.md#recovery-checks), [shared contracts and placements](docs/22-diagnosis.md#rule-checks) and [SQLite migration 6](art/evidence/online/history/migration.json) passed locally. [The phone wallet protocol](docs/22-diagnosis.md#phone-wallet-protocol) passed offline checks. [Physical wallet and Devnet acceptance](docs/22-diagnosis.md#physical-android-preparation) remain pending. |
| [Server and multiplayer](docs/08-architecture.md#current-implementation) | .NET 10 runs 30 Hz combat with [arena navigation and visibility checks](docs/22-diagnosis.md#navigation-and-visibility), [three bot difficulties and 24 camp regression checks](docs/22-diagnosis.md#bot-calibration), objectives and [separate payment modes](docs/22-diagnosis.md#mode-checks). [Two clients recovered after process termination](docs/22-diagnosis.md#recovery-checks). [Four clients recovered across two crashes](docs/22-diagnosis.md#two-crashes-with-outstanding-credits) with offline test VMs. [Seven of 20 acceptance matches](docs/22-diagnosis.md#four-seat-network-acceptance) and one supplemental room closed locally at zero. The [13 remaining slots](art/evidence/online/acceptance.json) require MagicBlock receipts. The [Android emulator, WebGL and native Mac](docs/22-diagnosis.md#three-unity-clients-in-one-room) also finished a single simulated room on one Mac. A [Huawei, WebGL and Mac QA player](docs/22-diagnosis.md#physical-three-client-rehearsal) finished a second simulated cross-play room. Funded bots and on-chain settlement remain unverified. |
| [Unity player journey](docs/17-client-states-and-screens.md) | [37 screens in four states at three aspect ratios](art/evidence/ui/gallery.json). [A first-time player](art/evidence/ui/proof/player-desktop.txt) completed training, played a match, reviewed a receipt and reopened the account. [Guided demos](docs/17-client-states-and-screens.md#guided-demos) isolate planned rules. |
| [Training and story](docs/17-client-states-and-screens.md#first-match) | [37 narrated steps](art/evidence/ui/tutorial-capture.json), an [80-second Timeline film](art/renders/cinematic/intro-capture.json) and [licensed fonts and AI narration](docs/art/licenses.md). |
| [Connection and recovery](docs/17-client-states-and-screens.md#match-recovery) | [15 mock checkpoints](art/evidence/ui/relaunch.txt) verified in a second Unity process. [Online Menu test](docs/22-diagnosis.md#unity-online-client) verified sign-in, per-slot armor, rejoin and automatic simulated settlement. [A two-client restart](docs/22-diagnosis.md#combat-recovery-through-settlement) finished with one payout and zero duplicate events. [Phone recovery](docs/22-diagnosis.md#physical-android-rehearsal) passed on the local ledger. |
| [Server menu](docs/17-wallet-and-solana-sdk.md) | The client supports simulated sign-in and [champion selection and armor loadouts](docs/21-screens.md). Unity configures the [mobile SDK](docs/17-wallet-and-solana-sdk.md#wallet-initialization) or the [browser provider](docs/17-wallet-and-solana-sdk.md#browser-connection). [WebGL and native desktop builds](docs/22-diagnosis.md#remote-player-checks) passed. [Phantom signed a Devnet challenge in WebGL](docs/22-diagnosis.md#phantom-browser-sign-in). [Phone Phantom sign-in](docs/17-wallet-and-solana-sdk.md#check-a-phone-connection), token payment and cross-computer play remain pending. |
| [Treasury and armor](docs/07-economy.md#server-prototype) | Simulated wallet, ticket collection, armor purchases, loot, contract credits and settlement. [Reserve checks](docs/22-diagnosis.md#admission-and-test-wallets) cover bot seats and full human rooms. The optional [Devnet wallet path](docs/17-wallet-and-solana-sdk.md) still needs device testing. Every movement is mapped in the [money flow](docs/18-money-flow.md). Match history, player totals and the champion, armor and plate catalogs are stored in SQLite ([schema](docs/20-database.md)); the armor screen shows each pantheon's themed set ([screens](docs/21-screens.md)). Logs go to the console, files and Loki. |
| [Landing page](docs/16-gameplay-script.md#landing-page) | React and Vite site with champion selection, an altar demo and simulated entry. |
| [Interfaces and gaps](docs/13-system-map-and-endpoints.md#10-implementation-status) | HTTP and WebSocket routes exist. The [operator console](docs/14-screens-operator-console-and-fakes.md) remains a proposal. |
| [Anchor programs](programs/README.md) | [Local SBPFv3 tests](docs/22-diagnosis.md#program-verification) cover deposits, atomic settlement, exact per-seat refunds and replay rejection. [Installation tested locally](docs/22-diagnosis.md#deployment-checks). Devnet deployment awaits test SOL. |
| [MagicBlock integration](docs/22-diagnosis.md#program-verification) | [Release API outage trials](docs/22-diagnosis.md#outages-in-the-release-process) passed with disposable wallets and local VMs. [Worker tests pass locally](docs/22-diagnosis.md#verified-worker), including [recovery when receipt status disappears](docs/22-diagnosis.md#missing-transaction-status). [Offline delegation replay](docs/22-diagnosis.md#delegation-replay) verified 19 checkpoints per mode against the public delegation program. Live commits and undelegation remain unverified. |
| [Android/iOS builds](docs/09-mvp-scope.md) | [Android ARM64 and unsigned iPhone Release builds](docs/22-diagnosis.md#player-builds) passed. [Android emulator training and combat](docs/22-diagnosis.md#android-virtual-rehearsal) passed. [Huawei training, wallet and draft](docs/22-diagnosis.md#physical-android-rehearsal) passed with simulated funds. [A physical match](docs/22-diagnosis.md#server-restart-on-the-huawei) survived 74 seconds of server downtime and closed all 15 accounts at zero with one simulated settlement. A [remote HTTPS and WSS match](docs/22-diagnosis.md#remote-android-settlement) on the same phone also closed at zero after an app restart. Apple provisioning, sustained device performance and browser FPS remain open. |
| [Playtesting](docs/11-open-items.md#playtesting-and-release) | [Local simulation checks](docs/art/qa-report.md#local-practice) completed. Balance and competitive acceptance tests pending. |

## Get started

### 1. Read the project context

Start with the [documentation index](docs/README.md), [MVP acceptance checklist](docs/09-mvp-scope.md#mvp-acceptance-criteria), and [working instructions](AGENTS.md). Review the [open items](docs/11-open-items.md) and record a short plan before implementation.

### 2. Play the arena

Open [the Unity project](client/Divine%20Eclipse) in Unity 6000.7.0f1. With Unity CLI installed, run this from the repository root.

```sh
unity open "client/Divine Eclipse"
```

Open [Menu](client/Divine%20Eclipse/Assets/Scenes/Menu.unity) and press **Play**. Watch or skip the intro, accept the test-funds notice and use a development name. Complete [training](docs/17-client-states-and-screens.md#first-match), then open **Wallet** on Home to request test funds. Choose an armor stake, select **Play now with bots**, choose a champion and review the entry before paying. Use [**Customize armor**](docs/21-screens.md) to change individual pieces.

For free practice, select **Practice** on Home or open [Arena_MVP](client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) and press **Play**. Choose a champion and select **Enter arena**. The [practice controls](docs/06-match-flow.md#playing-in-unity) support keyboard, mouse and touch.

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

In [Menu](client/Divine%20Eclipse/Assets/Scenes/Menu.unity), open [Developer tools](docs/17-client-states-and-screens.md#switch-to-livebackend) with F8, enter `http://localhost:5199` for the local API and select **Live adapter**. Sign in with a development name, request test funds and choose bots or other players. [Pick a champion and confirm payment](docs/15-api-guide-for-unity.md#4-from-queue-to-match) before the room times out.

### 5. Preview the landing page

From the repository root run `cd landing-gods`, then `npm ci` and `npm run dev`. Open the URL printed by Vite. The [entry demo](docs/16-gameplay-script.md#landing-page) runs independently of the match server.

## Repository map

```text
divine-eclipse/
├── README.md                      Project overview
├── AGENTS.md                      Working instructions
├── LICENSE                        MIT license for project code
├── client/Divine Eclipse/         Player journey, mock and live matches, practice and Sun Trial
├── art/                          Blender scripts, editable sources, renders and measurements
├── server/                        Authoritative C# server, SQLite and tests
├── landing-gods/                  React and Vite landing page
├── programs/                      Devnet Anchor program and tests
└── docs/
    ├── README.md                  Documentation index
    ├── 01-… through 11-…          Numbered design sections in English
    ├── 12-… through 17-…          Interfaces, API, gameplay and client screens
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
| [Unity player journey](docs/17-client-states-and-screens.md) | First launch, training, bot matches, recovery, developer tools and screen evidence |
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

**AI assistance** — OpenAI Codex assisted with translation, repository organization, contributor guidance, README presentation, Unity setup, training gameplay, Cloud integration, prototype testing, procedural art, Editor tools, [local gameplay and AI](docs/06-match-flow.md#local-arena-practice), [the Unity player journey](docs/17-client-states-and-screens.md), Timeline direction, local narration tooling, interface design and [validation](docs/art/qa-report.md). The [Credits and licenses](docs/art/licenses.md) identify the AI narrator and fonts.

The [MVP](docs/07-economy.md#competitive-fairness) will use only Solana Devnet test USDC with no real monetary value. Project code is covered by the [MIT License](LICENSE).

---

<div align="center">

**Hold the altar. Survive the eclipse.**

<sub>Solana Blitz v11 · MagicBlock · online</sub>

</div>
