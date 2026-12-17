# 16 · Gameplay script and what works today

How one match is meant to play from opening the game to the result, with the real state of each step. "Verified" means it ran against the live server; "not seen" means the code exists and compiles but nobody has looked at it in a window.

| # | Step | What the player does | State |
| --- | --- | --- | --- |
| 1 | Connect | Types the server address (`http://<IP>:5199`) | Verified through the Unity client code |
| 2 | Sign in | Wallet name, nickname and country; first sign-in fills the profile | Verified through the API. Screen not seen |
| 3 | Home | Sees balance and wins, asks for 20 test USDC, opens the profile, signs out | Verified through the API. Screens not seen |
| 4 | Stake and queue | Chooses 0 to 15 USDC, joins with other people or with bots | Verified, 4 humans and 1 human with bots |
| 5 | Champion pick | Picks one of four champions; locked ones are unavailable | Verified, 4 players |
| 6 | Payment | Pays 2 USDC plus the stake within 60 s; unpaid rooms cancel and refund | Verified |
| 7 | Preparation, 2:00 down to 0 | Runs to an armor cache (0.50 USDC of armor, first to arrive), picks up bounty loot, buys armor at a village or sanctuary. Alliances: no damage between players | Caches and the shop check verified with 4 players. Visuals not seen |
| 8 | Bounty waves | Two gold drops appear every minute from minute 1 to minute 4, announced on screen and shown in gold on the minimap | Server verified by tests and compiled in the client; screen not seen |
| 9 | Fight | The clock counts down to the end. Movement, basic attack and abilities Q, E, R. Armor absorbs damage; broken armor pays the attacker live | Verified live with 4 players: a hit from one player took the target's armor durability from 315 to 240 while its health stayed full, as the armor rule says |
| 10 | Eclipse | The safe zone shrinks from minute 5 and hurts outside it | Server verified |
| 11 | Altars, contracts, relic | Stand on an altar for ticks, reach the orange point, hold the center alone for 20 s at minute 12 | Verified by tests |
| 12 | End | Standings, payout and match history | Verified through the API |

## Map colors

- **Gold:** money or armor for the taking (loot drops and armor caches).
- **Green circle:** sanctuary, where carried loot is secured and armor can be bought.
- **Pink:** village shop.
- **Purple:** altar. **Orange:** lost relic. **Red ring:** relic in the center.
- **Red dot:** a rival champion in sight. **Cyan dot:** an ally.

## What is not built or not checked

- Real Solana wallet and USDC (simulated in SQLite on purpose).
- Contract acceptance and the Divine Alliance split as player screens.
- Reconnecting after a dropped connection, and recovering a match after a server restart.
- 3D models for armor on the champion (a ring at the feet shows the intact pieces).
- Playing from two different computers.
- The look of every screen in a real window.
