# Screens

The map is [screens.excalidraw](diagrams/screens.excalidraw). Open it at excalidraw.com. Green is built and blue is new in this delivery. Every screen on the map now exists; none has been seen running on a phone yet.

| Screen | State | Purpose | Server data |
| --- | --- | --- | --- |
| Portada | New | Logo, animated eclipse, version | none |
| Servidor | Built | Type the server address | `GET /config` |
| Billetera / Login | Built | Phantom signs the challenge; simulated mode takes a name | `/auth/challenge`, `/auth/verify` |
| Apodo y país | Built | First time only | `PUT /me/profile`, `GET /countries` |
| Inicio | Built | Balances, address, play, short history | `GET /me` |
| Perfil y estadísticas | New | Matches, wins, podiums, USDC won, last ten matches | `GET /me/stats` |
| Rankings | New | Pantheons, best players and countries | `GET /rankings/pantheons`, `/rankings/players`, `/rankings/countries` |
| Mis fondos | New | Balances, how to add USDC, Devnet faucets | RPC balances |
| Cómo se juega | New | Five pages: match, money, armor, contracts, eclipse | none |
| Ajustes | New | Server, sound, language, sign out | none |
| Buscar partida | Built | Start the search; the stake is chosen later with the equipment | `POST /queue` |
| Cola | Built | Wait for four players or bots | `POST /queue` |
| Campeón | Built | Pick one of 16 champions on the practice layout | `/matches/{id}/champions`, `/pick` |
| Elige tu equipo | New | Hero header, one item per slot with tier, price, icon and a preview of the broken item | `GET /matches/{id}/armor`, `POST /matches/{id}/loadout` |
| Pago | Built | Sign ticket plus stake in the wallet | `/payment-intent`, `/payment-confirm` |
| Preparación | Built | Countdown while everyone pays | `GET /matches/{id}` |
| Arena | Built | Combat HUD, map, actions, relic | WebSocket |
| Tienda y contratos | New | Themed plates and contracts on screen | `/shop`, `/contracts` |
| Resultado | New | Place, prize, everyone's payout | `GET /matches/{id}/settlement` |
| Partida cancelada | New | Refund and its state | `/operator/transfers` for support |

## Look

New screens use the navy and gold palette of the practice screens, defined in `client/Divine Eclipse/Assets/Scripts/Menu/Armor/ArmorTheme.cs`: ink `#11172A`, edge `#596788`, ivory `#F8F5ED`, muted `#D2DCF2`, gold `#FFD684`. Each pantheon has a stripe color: blue for Greek, gold for Egyptian, red for Japanese, green for Inca.

The armor pieces have names and a short story but no icons yet. Icons need art. Until then the cards use the pantheon stripe and a durability bar.

## Limits

- Shop and contracts is a reference screen from the menu. Buying a plate during a match is still done in the arena HUD (`ForgeStart`).
- Language: Spanish only. Sound is a single on/off switch.
- Cancelled matches show the refund from the result payload; the transfer status is only visible to the operator.
