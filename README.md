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

Choose from [16 champions](art/evidence/online/menu/Draft.jpg) in a four-seat server match. Combat elimination preserves [secured earnings](docs/07-economy.md). [Leaving during play](docs/10-reconnection-and-failures.md) forfeits them. [Play offline or join a server](#run-the-release-on-a-mac) with simulated balances. [WebGL with Phantom](docs/devnet-evidence.md#match-receipts) also supports tickets, payouts and refunds on Solana Devnet.

**[Download v1.0.0-blitz](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz)** · [Watch The Pact](presentation/site/media/the-pact.mp4) · [Pitch deck](presentation/deck/divine-eclipse.pdf) · [Showcase guide](presentation/README.md)

[Watch the opening film](art/renders/cinematic/intro.mp4) · [Play offline](docs/17-client-states-and-screens.md#first-match) · [Explore all 16 champions in practice](docs/06-match-flow.md#local-arena-practice)

**[Run the game](#run-the-release-on-a-mac)** · **[Project status](#project-status)** · **[The challenge](#the-challenge)** · **[How a match plays](#how-a-match-plays)** · **[The Divine Treasury](#the-divine-treasury)** · **[How we use MagicBlock](#how-we-use-magicblock)** · **[Get started](#get-started)** · **[Team](#team)** · **[Documentation](#documentation)**

</div>

---

## The challenge

[Solana Blitz v11](docs/reference/blitz-v11-rules.md) asks teams to build game mechanics on top of real ownership. Our design for **Play the Market: Entertainment Finance** gives players a choice during combat. Carry [Divine Loot](docs/07-economy.md#divine-loot) into a fight and risk dropping it, or take it to a sanctuary first.

| Theme requirement | How Divine Eclipse meets it |
| --- | --- |
| **Ownership** | The [WebGL player signed a ticket](docs/devnet-evidence.md#w01-winner-payout) with Phantom and [received test USDC](art/evidence/online/blitz/browser/W01Balance.jpg) in the same wallet. |
| **Game mechanics** | Players [agree on a split](docs/07-economy.md#divine-contracts) before taking a cooperative objective. In W01, Zeus and Ra [agreed to share 50/50](art/evidence/online/blitz/browser/W01Agreed.jpg). |
| **MagicBlock stack** | The [delegated journal](programs/README.md) commits the sequence of rewards and checks the final balances before settlement. [Fourteen checkpoints and a final return](docs/devnet-evidence.md#w01-winner-payout) preserved 53 events in W01. |

**The [current server](docs/08-architecture.md#current-implementation) simulates balances in SQLite by default. The optional [Devnet wallet flow](docs/17-wallet-and-solana-sdk.md) uses test USDC only. Neither carries real monetary value.**

## How a match plays

The [server](docs/16-gameplay-script.md) uses the [approved two-minute preparation and contract-funded armor caches](docs/decisions/2026-12-17-online-rules.md).

1. **Entry and selection.** Keep the draw or [lock one of the 16 champions](docs/decisions/2026-12-17-sixteen-champion-pick.md) before paying. Each player pays a 2.00 test USDC ticket plus an optional armor stake.
2. **Preparation, minutes 0–2.** Explore, race for [armor caches](docs/07-economy.md#server-prototype) and collect loot. Nobody can be eliminated.
3. **Combat, minutes 2–15.** Armor absorbs damage and breaking it pays attackers. The [safe zone](docs/05-map-and-eclipse.md#safe-zone) starts shrinking at minute 5.
4. **The Final Eclipse, minute 12.** A [relic](docs/07-economy.md#the-final-eclipse-and-pot-closure) appears inside the safe zone. Capture it for 20 consecutive seconds. Enemy damage resets progress.
5. **Result.** The last survivor wins. If several survive to minute 15, they face up to 60 seconds of sudden death. [Tiebreakers](docs/06-match-flow.md#5-result) determine remaining places, with exact ties sharing prizes.

## The Divine Treasury

Four tickets of 2.00 USDC fund the [8.00 USDC pot](docs/07-economy.md). Armor stakes are separate. The [simulated queue](docs/18-money-flow.md#two-ways-to-play) uses SQLite. In a funded room, the [Devnet program](docs/18-money-flow.md) records deposits to the treasury and distributes the final payouts.

| MVP destination | Share | Test amount |
| --- | ---: | ---: |
| [Divine Contracts](docs/07-economy.md#divine-contracts) | 50% | 4.00 USDC |
| [Divine Loot](docs/07-economy.md#divine-loot) | 10% | 0.80 USDC |
| [Divine Ascension](docs/07-economy.md#divine-ascension) | 30% | 2.40 USDC |
| [Platform operating reserve](docs/07-economy.md#ticket-and-shared-pot) | 10% | 0.80 USDC |
| **Total** | **100%** | **8.00 USDC** |

The initial [Divine Ascension](docs/07-economy.md#divine-ascension) allocation of 2.40 USDC splits into **1.68 USDC**, **0.48 USDC** and **0.24 USDC** for the top three. [Final wallet credits](docs/devnet-evidence.md#w01-winner-payout) include the other rewards earned during play. The [pot must close at zero](docs/07-economy.md#the-final-eclipse-and-pot-closure) after net rewards, refunds, and the applicable reserve.

[Altar of Faith](docs/07-economy.md#divine-contracts) credits 0.05 USDC every 15 seconds of control, up to 0.40 per contract. [Forfeited earnings](docs/07-economy.md#abandonment-and-redistribution) go equally to the other participants who did not abandon.

## How we use MagicBlock

The [Devnet program](programs/README.md) records deposits and checks the final distribution. MagicBlock’s Ephemeral Rollup keeps an ordered record of economic events, with [30-second checkpoints](docs/08-architecture.md). The server verifies the returned journal and the zero balance before one atomic settlement. See the [offline replay](docs/22-diagnosis.md#delegation-replay) and [Devnet evidence](docs/devnet-evidence.md) for what has run.

```mermaid
flowchart LR
    P["Solana Devnet<br/>Hold the pot"] --> D["Delegate the match journal"]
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
| [Ephemeral Rollups](docs/08-architecture.md#planned-components) | Record ordered economic events and commit the journal to Solana every 30 seconds. |
| [Solana Unity SDK](docs/17-wallet-and-solana-sdk.md#wallet-initialization) | Request phone wallet signatures. WebGL offers [Phantom and MetaMask](docs/17-wallet-and-solana-sdk.md#browser-connection). |

## Project status

**December 20, 2026 · [Playable builds](docs/22-diagnosis.md#blitz-builds) · [Devnet receipts](docs/devnet-evidence.md#match-receipts) · [Open checks](docs/11-open-items.md)**

[![The 160 m arena at the eclipse, from the isometric camera](art/renders/Practice/Map/Isometric.png)](docs/art/qa-report.md#arena)

| Area | Current state |
| --- | --- |
| Release | [v1.0.0-blitz](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) includes Android, macOS and WebGL downloads for repository members. The [showcase and revised animation previews](docs/decisions/2026-12-20-blitz-publication.md) are on `main`. |
| Hosting | Start with **2 vCPUs, 4 GB RAM and 30 GB persistent SSD** for a demo. [Local measurements](docs/22-diagnosis.md#server-sizing) covered ten simultaneous simulated rooms. Cloud capacity remains unverified. |
| Playtest candidate | [Local changes and measurements](docs/playtest/README.md) cover movement, controls, funding, healing and PvP. All three builds compiled. Physical Android testing is deferred. |
| Latency netcode | The client starts the windup animation within one frame of the press at 50–250 ms in the [client simulator and a local WebGL build](docs/playtest/latency/README.md) and cuts frame traffic by about two thirds. Fractional aim requires visibility at both sampled steps. Deployed to San Francisco on December 21. Real-world latency measurements are pending. See the [decision](docs/decisions/2026-12-21-latency-netcode.md). |
| Game | [16 champions](art/evidence/online/android-devnet/Draft.jpg), [four regions and a central sanctuary](docs/05-map-and-eclipse.md), [narrated training](art/evidence/ui/tutorial.mp4) and [local practice](docs/06-match-flow.md#local-arena-practice). |
| Online | The [.NET 10 server](docs/08-architecture.md#current-implementation) runs combat at 30 Hz. [WebGL, Mac and Android](docs/22-diagnosis.md#three-unity-clients-in-one-room) have shared a simulated match. [Bot difficulty](docs/22-diagnosis.md#bot-calibration), [reconnect and recovery](docs/22-diagnosis.md#recovery-checks) work in simulation. |
| Tests | [324 server tests, 151 Unity Edit Mode and 4 Play Mode tests passed](docs/playtest/checks.txt). The [Menu loopback](art/evidence/online/blitz/menu-loopback.txt) closed all 16 balances at zero. |
| [San Francisco browser demo](https://solareclipse.website/play/) | Choose **Play online → Connect to server → Play on this server**. [Both queues](https://solareclipse.website/config) are enabled. [Two-bot tests](docs/15-api-guide-for-unity.md) support simulated pairs and the configured Devnet wallet pair. [Online controls](docs/decisions/2026-12-20-responsive-combat.md) show FPS, game ping, browser socket time and jitter. See the [global latency proposal](docs/global-latency-proposal.md). Select **Simulated** or **Wallet · Devnet** with your friends. [Global profiles](docs/decisions/2026-12-20-global-demo.md) accept 249 countries and territories plus Other. |
| Mac and WebGL | [Native Apple Silicon](art/evidence/online/blitz/mac-build.json) plays with simulated funds. [WebGL](art/evidence/online/blitz/web-build.json) offers [Phantom and MetaMask](docs/17-wallet-and-solana-sdk.md#browser-connection) on a Devnet server. MetaMask has fixture coverage only. Funded receipts are from Phantom. |
| Android | [Simulated multiplayer, reconnect](docs/22-diagnosis.md#blitz-on-the-huawei), [settlement](art/evidence/online/android-devnet/Receipt.jpg) and [restart](docs/22-diagnosis.md#server-restart-on-the-huawei) tested on a Huawei. Funded play unverified. |
| iPhone | [No signed build or device available](docs/22-diagnosis.md#player-builds). |

### Devnet and known limits

The [deployment transaction](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet) installed the [match program](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet) on Solana Devnet. We verified the [deployed binary and 412 installation receipts](docs/devnet-evidence.md#deployment), [20.00 test USDC of funding](docs/devnet-evidence.md#verified) and [Phantom sign-in](docs/22-diagnosis.md#blitz-webgl-approvals).

**[Both funded checks passed](docs/devnet-evidence.md#match-receipts) on WebGL with Phantom on macOS.** Each used the same isolated Devnet account and zero armor stake.

| Check | What happened | Solana Explorer |
| --- | --- | --- |
| [W01 · Winner payout](docs/devnet-evidence.md#w01-winner-payout) | The browser player and three funded bots paid 8.00 test USDC in total. Ra, a bot, placed first and received 3.544997. Zeus, the browser player, placed second and received 1.394999. | [Browser ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) · [All four payouts](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) |
| [W02 · Funding cancellation](docs/devnet-evidence.md#w02-funding-refund) | An unpaid participant left before play. The browser player received the entire 2.00 test USDC ticket back. | [Ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) · [Refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) |

[Both rooms closed at zero](art/evidence/online/blitz/funded-rooms.json). Each settlement signature covers the whole room. [Leaving after play starts](docs/10-reconnection-and-failures.md#disconnections) forfeits earnings and does not refund the ticket.

[See the match results](art/evidence/online/blitz/browser/W01ResultsFinal.jpg) · [Compare the refund and ticket in WebGL](art/evidence/online/blitz/browser/W02Transactions.jpg)

**Known limits.** [Phantom could not preview the deposits](docs/22-diagnosis.md#blitz-webgl-approvals) in the restricted test profile. The tester independently simulated each transaction on Devnet and obtained approval for those two tickets only. A balance refresh briefly failed after the first payment. The second room [showed a pending refund](art/evidence/online/blitz/browser/W02Cancel.jpg) until the validator returned the journal. Check the [existing receipt](art/evidence/online/blitz/browser/W02Links.jpg) before retrying. Do not approve an unverified request.

Offline play, the [landing page](docs/16-gameplay-script.md#landing-page) and the **Simulated** queue move no tokens. The [operator console](docs/14-screens-operator-console-and-fakes.md) remains a proposal. Some [practice abilities](docs/04-pantheons-and-champions.md#provisional-abilities-for-local-practice) have provisional tuning. **All test balances have no monetary value.**

## Get started

### Run the release on a Mac

Download the players from [v1.0.0-blitz](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) with a GitHub account that has repository access. Use the same tag for matching server source. The release includes the players. Run the server separately for multiplayer.

1. Download `DivineEclipse-macOS.zip`, `DivineEclipse-WebGL.zip`, `DivineEclipse.apk` and `SHA256SUMS` into one folder. Run `shasum -a 256 -c SHA256SUMS` there to check all three builds.
2. Extract the ZIPs into `client/Divine Eclipse/Build/Blitz/` so that `Divine Eclipse.app` and `JourneyWeb/` sit side by side. The Mac app is ad hoc signed for Apple Silicon. The APK is an ARM64 development build.

To work from source instead, [build the players](docs/17-client-states-and-screens.md#build-the-players) or open [Menu](client/Divine%20Eclipse/Assets/Scenes/Menu.unity) in Unity 6000.7.0f1.

**1. Start the local multiplayer server.** From the repository root, run the following with [.NET 10](docs/15-api-guide-for-unity.md#1-start-the-server). This uses a [separate SQLite database](art/evidence/online/blitz/demo-server.json) for the demo.

```sh
if ! command -v dotnet >/dev/null && test -x art/.scratch/journey/live/sdk/dotnet; then
  export DOTNET_ROOT="$PWD/art/.scratch/journey/live/sdk"
  export PATH="$DOTNET_ROOT:$PATH"
fi
DIVINE_HOST=127.0.0.1 DIVINE_PORT=5199 Wallet=simulated Ledger=local Clock=system \
  Database="Data Source=$PWD/server/blitz-demo.db" \
  dotnet run --project server/src/Divine.Api --no-launch-profile
```

**2. Open one player.** Use a second terminal from the same directory. For native Mac, run this command.

```sh
open "client/Divine Eclipse/Build/Blitz/Divine Eclipse.app"
```

For WebGL, start the [player gateway](server/tools/online/gateway.mjs) with Node 24 and open [the local game](http://127.0.0.1:8174/).

```sh
node server/tools/online/gateway.mjs "client/Divine Eclipse/Build/Blitz/JourneyWeb"
```

**3. Join the simulated queue.** From **Menu → Play online**, connect to `http://127.0.0.1:5199` in the Mac app or `http://127.0.0.1:8174` in the browser. Returning players can open **Settings → Play online**. Select **Play on this server → Simulated**, enter a development name, and set up your profile. [Training](docs/17-client-states-and-screens.md#first-match) is optional on Home.

**4. Play a match.** Open **Wallet → Get 20.00 test USDC → Choose an armor stake**. Leave all three pieces at zero. Select **Play now with bots**, [lock a champion and confirm entry](docs/15-api-guide-for-unity.md#4-from-queue-to-match). For friends on the same server, use **Find a match** instead. This demo needs no wallet or Devnet faucet.

### Contributor setup

Start with the [documentation index](docs/README.md), [MVP acceptance checklist](docs/09-mvp-scope.md#mvp-acceptance-criteria), and [working instructions](AGENTS.md). Review the [open items](docs/11-open-items.md) and record a short plan before implementation.

### Play the arena in Unity

Open [the Unity project](client/Divine%20Eclipse) in Unity 6000.7.0f1. With Unity CLI installed, run this from the repository root.

```sh
unity open "client/Divine Eclipse"
```

Open [Menu](client/Divine%20Eclipse/Assets/Scenes/Menu.unity) and press **Play**. Watch or skip the intro, accept the test-funds notice and use a development name. Open **Wallet** on Home to request test funds. Choose an armor stake, select **Play now with bots**, choose a champion and review the entry before paying. Use [**Customize armor**](docs/21-screens.md) to change individual pieces.

For free practice, select **Practice** on Home or open [Arena_MVP](client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) and press **Play**. Choose a champion and select **Enter arena**. The [practice controls](docs/06-match-flow.md#playing-in-unity) support keyboard, mouse and touch.

- Move with **WASD** or the arrow keys. Hold **Space** for assisted basic attacks.
- Hold **Q**, **E** or **R** to aim. Point at the ground and release. Explore and clear camps to [unlock abilities](docs/04-pantheons-and-champions.md).
- Click the minimap to expand it. Use **Escape** to pause or **Skip to combat** to [start lethal combat](docs/06-match-flow.md#local-arena-practice).

[Champion selection](art/renders/Practice/HUD/roster.png) · [In play](art/renders/Practice/HUD/local.png) · [Landmarks](art/renders/Practice/Map/LandmarkComparison.png) · [Editor preview](docs/art/pipeline.md#preview-the-arena)

### Play Sun Trial

Open [SunTrial](client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) in the Project window and press **Play**, then **Begin trial**. Click or tap the golden relic and then the turquoise gate. You can also move with WASD or the arrow keys. Use Escape to pause or resume.

Read the [training notes](docs/11-open-items.md#training-prototype) for the time limit, Cloud services, and test coverage.

### Preview the showcase

On `main`, follow the [Git LFS and screening instructions](presentation/README.md#show-it-locally) to open the site, film and deck. The game uses a [separate server and gateway](docs/15-api-guide-for-unity.md#remote-player-gateway).

### Preview the landing page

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
├── presentation/                  The Pact, pitch deck, static showcase and motion previews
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
| [Server sizing](docs/22-diagnosis.md#server-sizing) | Suggested host, measured RAM and CPU, and testing limits |
| [Demo handoff](docs/handoff-presentation.md) | Local build locations, footage, screenshots and scope |
| [Devnet evidence](docs/devnet-evidence.md) | Public receipts, deployment status and the two funded room checks |
| [Documentation index](docs/README.md) | Design, decisions, implementation and QA |
| [Unity player journey](docs/17-client-states-and-screens.md) | First launch, training, bot matches, recovery, developer tools and screen evidence |
| [API guide](docs/15-api-guide-for-unity.md) and [walkthrough](docs/16-gameplay-script.md) | Server setup, simulated payments, wallet verification and known gaps |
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

The [Devnet build](docs/07-economy.md#competitive-fairness) uses only test USDC with no real monetary value. Project code is covered by the [MIT License](LICENSE).

---

<div align="center">

**Hold the altar. Survive the eclipse.**

<sub>Solana Blitz v11 · MagicBlock · online</sub>

</div>
