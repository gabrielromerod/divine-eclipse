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

Choose from [16 champions](art/evidence/online/menu/Draft.jpg) in a four-seat server match. Combat elimination preserves [secured earnings](docs/07-economy.md). [Leaving during play](docs/10-reconnection-and-failures.md) forfeits them. The default game uses simulated balances.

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
| **MagicBlock stack** | The [delegated journal](programs/README.md) commits the sequence of rewards and checks the final balances before settlement. [Live verification status](docs/devnet-evidence.md). |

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

The [Devnet program](programs/README.md) records deposits and checks the final distribution. MagicBlock’s Ephemeral Rollup keeps an ordered record of economic events, with [30-second checkpoints](docs/08-architecture.md). The server verifies the returned journal and the zero balance before one atomic settlement. See the [offline replay](docs/22-diagnosis.md#delegation-replay) and [Devnet evidence](docs/devnet-evidence.md) for what has run.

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

**Playable offline and on a simulated multiplayer server** · [Verified and missing](docs/README.md#release-status) · [Devnet evidence](docs/devnet-evidence.md)

Open [Menu](docs/17-client-states-and-screens.md#first-match) to play a four-seat match against three bots without a server. [The walkthrough](docs/16-gameplay-script.md) covers controls, objectives and payouts. **The offline game simulates test USDC with no real value.** The [results screen](docs/decisions/2026-12-20-blitz-receipts.md) shows the winner and each payout. A confirmed settlement stays visible even when a player has no separate payout.

[Opening film](art/renders/cinematic/intro.mp4) · [Narrated training run](art/evidence/ui/tutorial.mp4) · [Compare screen layouts](art/evidence/ui/index.html) · [Evidence guide](docs/17-client-states-and-screens.md#verification-results)

[![The 160 m arena at the eclipse, from the isometric camera](art/renders/Practice/Map/Isometric.png)](docs/art/qa-report.md#arena)

| Area | Current state |
| --- | --- |
| [Game design](docs/README.md) | Complete and documented |
| [Unity client](docs/06-match-flow.md#playing-in-unity) | [Apple Silicon](art/evidence/online/mac/check.json) and [WebGL](art/evidence/online/web/check.json) players built with zero errors. Both include Menu, SunTrial and Arena_MVP. |
| [Champion art](docs/art/asset-manifest.md#champions) | [16 Humanoid prefabs, 16 portraits and 160 clips](docs/art/qa-report.md#character-budgets). All 16 have [individual faces and revised attacks](docs/art/qa-report.md#champion-identities), [animated shadows](docs/art/qa-report.md#contacts-and-shadows) and [secondary motion](docs/art/qa-report.md#secondary-motion-and-magic). The [online draft](art/evidence/online/menu/Draft.jpg) offers all 16 for four seats. |
| [Abilities](docs/art/asset-manifest.md#ability-previews-and-icons) | 64 standalone [effect previews](docs/art/qa-report.md#effect-budgets) and 64 icons |
| [Local arena practice](docs/06-match-flow.md#local-arena-practice) | Play any champion with 11 or 3 AI. [All 64 actions](docs/art/qa-report.md#local-practice) tested with both groups. [36 special abilities](docs/04-pantheons-and-champions.md#provisional-abilities-for-local-practice) have provisional tuning. |
| [Arena_MVP](docs/art/qa-report.md#arena) | 160 × 160 m with [Andean terraces](docs/art/qa-report.md#andean-ridge), [targeted lightning](docs/art/qa-report.md#olympus-storm), [regional terrain](docs/05-map-and-eclipse.md#terrain-and-trails), [12 camps and four bosses](docs/art/asset-manifest.md#jungle-encounters), [baked routes](docs/art/qa-report.md#navigation-and-sightlines) and a [shrinking eclipse](docs/05-map-and-eclipse.md#safe-zone) |
| [Online release](docs/22-diagnosis.md) | [285 server tests in each of Debug and Release, 137 Unity Edit Mode tests and 4 Play Mode tests](art/evidence/online/blitz/integration.json) passed. [Settlement review](docs/22-diagnosis.md#cancellation-after-a-provisional-result) passed offline. |
| [Server and multiplayer](docs/08-architecture.md#current-implementation) | .NET 10 runs a 30 Hz simulation with [three bot difficulties](docs/22-diagnosis.md#bot-calibration) and separate queues. [WebGL and Mac clients shared a simulated room](docs/22-diagnosis.md#three-unity-clients-in-one-room). |
| [Unity player journey](docs/17-client-states-and-screens.md) | [37 screens in four states at three aspect ratios](art/evidence/ui/gallery.json). [A first-time player](art/evidence/ui/proof/player-desktop.txt) completed training, played a match, reviewed a receipt and reopened the account. [Guided demos](docs/17-client-states-and-screens.md#guided-demos) isolate planned rules. |
| [Training and story](docs/17-client-states-and-screens.md#first-match) | [37 narrated steps](art/evidence/ui/tutorial-capture.json), an [80-second Timeline film](art/renders/cinematic/intro-capture.json) and [licensed fonts and AI narration](docs/art/licenses.md). |
| [Connection and recovery](docs/17-client-states-and-screens.md#match-recovery) | [Two clients recovered after a process restart](docs/22-diagnosis.md#recovery-checks). [The latest Menu run](art/evidence/online/unity-network.txt) rejoined, settled once and closed all 16 ledger balances at zero in simulation. |
| [Wallet](docs/17-wallet-and-solana-sdk.md) | [Phantom signed a Devnet challenge](art/evidence/online/web/web-auth-001.json) using the desktop extension in WebGL on a Mac. The native Mac player uses simulated funds. |
| [Treasury and armor](docs/07-economy.md#server-prototype) | [Simulated tickets, armor, rewards and settlement](docs/18-money-flow.md) are recorded in [SQLite](docs/20-database.md). [Test USDC funding](docs/devnet-evidence.md#verified) is confirmed on Devnet. |
| [Landing page](docs/16-gameplay-script.md#landing-page) | React and Vite site with champion selection, an altar demo and simulated entry. |
| [Interfaces and gaps](docs/13-system-map-and-endpoints.md#10-implementation-status) | HTTP and WebSocket routes exist. The [operator console](docs/14-screens-operator-console-and-fakes.md) remains a proposal. |
| [Anchor program](programs/README.md) | [Local tests](docs/22-diagnosis.md#program-verification) cover deposits, atomic settlement and refunds. [Deployment finalized](docs/devnet-evidence.md#deployment). The program, authority and all 412 receipts verified. |
| [MagicBlock integration](docs/22-diagnosis.md#program-verification) | [Delegation replay](docs/22-diagnosis.md#delegation-replay) and [outage recovery](docs/22-diagnosis.md#outages-in-the-release-process) passed in local test environments. Live commits and undelegation remain unverified. |
| [Android](art/evidence/online/android/build.json) | [Simulated multiplayer, reconnect and restart tested on a Huawei](docs/22-diagnosis.md#server-restart-on-the-huawei). The [wallet return checks](art/evidence/online/blitz/final.json) passed in the Editor. Funded phone play is unverified. The local APK is `DivineEclipse.apk`. |
| [iPhone](docs/22-diagnosis.md#player-builds) | No signed build or device available. |
| [Playtesting](docs/11-open-items.md#playtesting-and-release) | [Local simulation checks](docs/art/qa-report.md#local-practice) completed. Balance and competitive acceptance tests pending. |

### Devnet and known limits

The [Circle faucet transfer](https://explorer.solana.com/tx/2skx12hEvyT1waNr3HWYHHfqni4vCdSSwEdtUpgqqTZMM7mR2HAJfcCYgX3tmvH8xFdyP51HnDzzNKVSeqjNYnkK?cluster=devnet) delivered **20.00 test USDC**. [Phantom authentication](docs/22-diagnosis.md#phantom-browser-sign-in) signed a message. No ticket was paid during sign-in.

**0 of 2 [funded WebGL rooms](docs/devnet-evidence.md#match-receipts) verified.** The [shared deployment wallet](docs/devnet-evidence.md#deployment) received [2.5 Devnet SOL](art/evidence/online/blitz/inbound-sol.json). W01 must prove a paid match and winner payout. W02 must prove the return of a paid ticket when a room is cancelled during funding. Leaving an active match follows the [forfeit rules](docs/10-reconnection-and-failures.md#disconnections). All test tokens have no monetary value.

## Get started

### Run the release on a Mac

The [verified local builds](docs/22-diagnosis.md#release-handoff) are under `client/Divine Eclipse/Build/OnlineRelease/`. Build outputs are excluded from Git. For a fresh checkout, [build the players](docs/17-client-states-and-screens.md#build-the-players) and use their output paths.

From the repository root, open the app for offline play.

```sh
open "client/Divine Eclipse/Build/OnlineRelease/Divine Eclipse.app"
```

For online simulation, start the [local API](docs/15-api-guide-for-unity.md#1-start-the-server) with .NET 10 if it is not already running.

```sh
if ! command -v dotnet >/dev/null && test -x art/.scratch/journey/live/sdk/dotnet; then
  export DOTNET_ROOT="$PWD/art/.scratch/journey/live/sdk"
  export PATH="$DOTNET_ROOT:$PATH"
fi
test -f server/.env || cp server/.env.example server/.env
DIVINE_HOST=127.0.0.1 DIVINE_PORT=5199 Wallet=simulated Ledger=local \
  dotnet run --project server/src/Divine.Api --no-launch-profile
```

For WebGL, use a second terminal with Node 24 and open [the local player](http://127.0.0.1:8174/) in a browser. The [gateway](server/tools/online/gateway.mjs) serves the compressed build and forwards game requests to the API.

```sh
node server/tools/online/gateway.mjs "client/Divine Eclipse/Build/OnlineRelease/JourneyWeb"
```

Choose **Play online**. Connect to `http://127.0.0.1:8174` in the browser or `http://127.0.0.1:5199` in the Mac app. Choose **Simulated**, enter a development name and finish training. In **Wallet**, request test funds. Select a zero stake and **Play now with bots**. [Choose a champion and confirm entry](docs/15-api-guide-for-unity.md#4-from-queue-to-match).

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

### 4. Preview the landing page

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
| [Devnet evidence](docs/devnet-evidence.md) | Public receipts, deployment status and the two funded room checks |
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
