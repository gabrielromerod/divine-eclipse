# Screens

The [screen map](diagrams/screens.excalidraw) uses the original Spanish labels below. Green and blue mark the two deliveries in the diagram. The [current English journey](17-client-states-and-screens.md) combines these screens in Menu. The table maps each diagram label to its player-facing behavior. See [the current controls](17-client-states-and-screens.md#screen-to-backend-map) and [the two outstanding funded checks](devnet-evidence.md#match-receipts). The [Huawei test](22-diagnosis.md#physical-four-seat-recovery) used simulated balances. Phone wallet approval remains pending.

| Diagram label | Implementation | Purpose | Server data |
| --- | --- | --- | --- |
| Portada | Built | Logo, animated eclipse, version | none |
| Servidor | Built | Type the server address | `GET /config` |
| Billetera / Login | [WebGL sign-in verified](22-diagnosis.md#phantom-browser-sign-in) | Sign a Phantom challenge or use a simulated name | `/auth/challenge`, `/auth/verify` |
| Apodo y país | Built | First time only | `PUT /me/profile`, `GET /countries` |
| Inicio | Built | Balance, wins, play, wallet, history and [status after leaving](15-api-guide-for-unity.md#6-results) | `GET /me` |
| Perfil y estadísticas | Built | Matches, wins, podiums, USDC won, last ten matches | `GET /me/stats` |
| Rankings | Built | Pantheons, best players and countries | `GET /rankings/pantheons`, `/rankings/players`, `/rankings/countries` |
| Mis fondos | Built | Balances, how to add USDC, Devnet faucets | RPC balances |
| Cómo se juega | Built | Illustrated codex and interactive training | none |
| Ajustes | Built | Audio, subtitles, quality, replays and sign out | none |
| Buscar partida | Built | Choose a stake before queueing. Optional per-slot changes follow champion selection | `POST /queue` |
| Cola | Built | Wait for four players or bots | `POST /queue` |
| Campeón | Built | Pick one of 16 champions on the practice layout | `/matches/{id}/champions`, `/pick` |
| Elige tu equipo | Built | **Customize armor** sets head, torso and legs. Preview breaks, then **Review total** | `GET /matches/{id}/armor`, `POST /matches/{id}/loadout` |
| Pago | [WebGL ticket verified](devnet-evidence.md#w01-winner-payout) and [simulated entry tested](../art/evidence/online/android-devnet/SimTicket.jpg) | Review ticket plus stake. The funded path requires a separate wallet signature | `/payment-intent`, `/payment-confirm` |
| Preparación | Built | Wait through **Funding** for all entries. Preparation starts after payment and lasts two minutes. | `GET /matches/{id}`, WebSocket phases |
| Arena | Built | Combat HUD, map, actions, relic | WebSocket |
| Tienda y contratos | Built | Themed plates and contracts on screen | `/shop`, `/contracts` |
| Resultado | [Simulated result](../art/evidence/online/menu/Results.jpg) and [WebGL settlement](../art/evidence/online/blitz/browser/W01Settlement.jpg) | Placement, prize, net change and settlement status | `/result`, `/settlement`, `/proof` |
| Partida cancelada | [Pending](../art/evidence/online/blitz/browser/W02Cancel.jpg) and [confirmed Devnet refund](../art/evidence/online/blitz/browser/W02Refund.jpg) | Refund amount and status after cancellation | `/result`, `/settlement`, `/proof` |

## Look

New screens use the navy and gold palette of the practice screens, defined in `client/Divine Eclipse/Assets/Scripts/Menu/Armor/ArmorTheme.cs`: ink `#11172A`, edge `#596788`, ivory `#F8F5ED`, muted `#D2DCF2`, gold `#FFD684`. Each pantheon has a stripe color: blue for Greek, gold for Egyptian, red for Japanese, green for Inca.

The [armor cards](../client/Divine%20Eclipse/Assets/Scripts/Menu/Armor/ItemIcons.cs) draw slot icons and a broken preview in code. The [approved per-slot prices](decisions/2026-12-17-online-rules.md) are 0, 1, 3 and 5 test USDC. The client also retains the original even-split quote unless the player customizes it.

## Limits

- Shop and contracts is a reference screen from the menu. Buying a plate during a match is still done in the arena HUD (`ForgeStart`).
- The player interface uses the [English string table](../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt). Music, effects and voice have separate volume controls.
- Players can check their own [settlement status](15-api-guide-for-unity.md#6-results). A revised refund replaces the provisional payout. Only operators can release or cancel a held settlement.
- Cancelled matches show the refund from the result payload; the transfer status is only visible to the operator.

## Check against the money-flow diagram

Reviewed December 18, 2026 against [money-flow](diagrams/money-flow.excalidraw). The match itself is a black box.

| Diagram step | Screen in Unity | State |
| --- | --- | --- |
| 1–2 Server address and `GET /config` | Boot, plus the server chooser in Developer tools | Built. The chooser is hidden; **Connect with Phantom** on sign-in opens it |
| 3–6 Connect, challenge, signature, session | SignIn (`WalletSignIn`) | Built. Connect and sign passed on one Android phone; the full game sign-in is untested |
| 6 Nickname and country | Setup | Built |
| 7–8 Funds and Home | Wallet, Home | Built |
| 9–10 Queue, champion, armor | Stake, Queue, Draft, loadout | Built |
| 11–16 Amount, approval, confirmation, pot | Payment | Built. Cancellation moves to Cancelled |
| R1–R4 Refund and abandonment | Cancelled, Abandoned | Built |
| D Black box | Loading, Match, Reconnecting, Eliminated, SuddenDeath | Built, untouched |
| 17–18 Distribute and publish | Results, Settlement | Built. Results now names the winner and each seat's payout |
| 19–22 Payout queue and wallet credit | Settlement, Activity, Wallet | The server queues and sends. The client only reads the result. The transaction link is disabled |

Missing or weak, in order of impact: a verified Phantom return on a real phone, a visible server address field before sign-in, and a platform reserve line on Results (the settlement reply carries it, the receipt does not). Payment now has **Stop waiting**, and Settlement links to the payout transaction once the chain paid it.

## Cleanup candidates

Listed for confirmation. Nothing is deleted.

- `Scripts/Menu/Armor/RankingScreen.cs`: `JourneySurface.ServerRankings()` has no callers. Rankings use `RankingsPage` in `RecordsPage.cs`.
- `Scripts/Match/MatchStarter.cs` and `Editor/NetMatchSmokeTest.cs`: the former direct match path, reachable only from the editor smoke test.
- `Assets/Scenes/SampleScene.unity`: not in the build settings (Menu, SunTrial and Arena_MVP are).
- `Assets/TutorialInfo` and `Assets/Readme.asset`: leftovers of the Unity project template.
- About 100 keys in `English.txt` that nothing references, mostly `voice.intro.*`, `train.*`, `log.tab*` and `home.*`. Voice keys may feed exported captions; check before removing.
- `Scripts/Menu/Armor/Ui.cs` and `Match/MatchHud.cs` use their own colors instead of the Journey style sheet. This is a style gap, not dead code.
