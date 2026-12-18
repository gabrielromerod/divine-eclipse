# Screens

The [screen map](diagrams/screens.excalidraw) uses the original Spanish labels below. Green and blue mark the two deliveries in the diagram. The [current English journey](17-client-states-and-screens.md) combines these screens in Menu. The table describes the Live adapter. The [Huawei test](22-diagnosis.md#physical-four-seat-recovery) used simulated balances. Phone wallet approval remains pending.

| Screen | State | Purpose | Server data |
| --- | --- | --- | --- |
| Portada | New | Logo, animated eclipse, version | none |
| Servidor | Built | Type the server address | `GET /config` |
| Billetera / Login | Built | Phantom signs the challenge; simulated mode takes a name | `/auth/challenge`, `/auth/verify` |
| Apodo y país | Built | First time only | `PUT /me/profile`, `GET /countries` |
| Inicio | Built | Balance, wins, play, wallet, history and [status after leaving](15-api-guide-for-unity.md#6-results) | `GET /me` |
| Perfil y estadísticas | New | Matches, wins, podiums, USDC won, last ten matches | `GET /me/stats` |
| Rankings | New | Pantheons, best players and countries | `GET /rankings/pantheons`, `/rankings/players`, `/rankings/countries` |
| Mis fondos | New | Balances, how to add USDC, Devnet faucets | RPC balances |
| Cómo se juega | New | Illustrated codex and interactive training | none |
| Ajustes | New | Audio, subtitles, quality, replays and sign out | none |
| Buscar partida | Built | Choose a stake before queueing. Optional per-slot changes follow champion selection | `POST /queue` |
| Cola | Built | Wait for four players or bots | `POST /queue` |
| Campeón | Built | Pick one of 16 champions on the practice layout | `/matches/{id}/champions`, `/pick` |
| Elige tu equipo | New | **Customize armor** sets head, torso and legs. Preview breaks, then **Review total** | `GET /matches/{id}/armor`, `POST /matches/{id}/loadout` |
| Pago | Built | Sign ticket plus stake in the wallet | `/payment-intent`, `/payment-confirm` |
| Preparación | Built | Countdown while everyone pays | `GET /matches/{id}` |
| Arena | Built | Combat HUD, map, actions, relic | WebSocket |
| Tienda y contratos | New | Themed plates and contracts on screen | `/shop`, `/contracts` |
| Resultado | New | Place, prize, everyone's payout | `GET /matches/{id}/settlement` |
| Partida cancelada | New | Refund and its state | `/operator/transfers` for support |

## Look

New screens use the navy and gold palette of the practice screens, defined in `client/Divine Eclipse/Assets/Scripts/Menu/Armor/ArmorTheme.cs`: ink `#11172A`, edge `#596788`, ivory `#F8F5ED`, muted `#D2DCF2`, gold `#FFD684`. Each pantheon has a stripe color: blue for Greek, gold for Egyptian, red for Japanese, green for Inca.

The [armor cards](../client/Divine%20Eclipse/Assets/Scripts/Menu/Armor/ItemIcons.cs) draw slot icons and a broken preview in code. The [approved per-slot prices](decisions/2026-12-17-online-rules.md) are 0, 1, 3 and 5 test USDC. The client also retains the original even-split quote unless the player customizes it.

## Limits

- Shop and contracts is a reference screen from the menu. Buying a plate during a match is still done in the arena HUD (`ForgeStart`).
- The player interface uses the [English string table](../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt). Music, effects and voice have separate volume controls.
- Cancelled matches show the refund from the result payload; the transfer status is only visible to the operator.
