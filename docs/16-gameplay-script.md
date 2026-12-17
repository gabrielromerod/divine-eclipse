# 16 · Gameplay script and what works today

Start with the [server setup](15-api-guide-for-unity.md#1-start-the-server). The table preserves the team’s reported checks. “Verified” refers to the indicated server, API or client test. “Not seen” means the screen still needs visual review. The [two-minute preparation and cache funding](decisions/2026-12-16-armor-caches-shop-and-short-preparation.md) are implemented pending team agreement.

| # | Step | What the player does | State |
| --- | --- | --- | --- |
| 1 | Connect | Types the server address (`http://<IP>:5199`) | Verified through the Unity client code |
| 2 | Sign in | Wallet name, nickname and country; first sign-in fills the profile | Verified through the API. Screen not seen |
| 3 | Home | Sees balance and wins, asks for 20 test USDC, opens the profile, signs out | Verified through the API. Screens not seen |
| 4 | Stake and queue | Chooses 0 to 15 USDC, joins with other people or with bots | Verified, 4 humans and 1 human with bots |
| 5 | Champion pick | Picks one of four champions; locked ones are unavailable | Verified, 4 players |
| 6 | Payment | Pays 2 USDC plus the stake within 60 s; unpaid rooms cancel and refund | Verified |
| 7 | Preparation, 2:00 down to 0 | Runs to an armor cache (0.50 USDC of armor, first to arrive), picks up bounty loot, buys armor at a village or sanctuary. No eliminations. Paid armor starts absorbing hits in combat | Caches and the shop check verified with 4 players. Visuals not seen |
| 8 | Bounty waves | Two gold-colored simulated USDC pickups appear every minute from minute 1 to minute 4, announced on screen and shown in gold on the minimap | Server verified by tests and compiled in the client; screen not seen |
| 9 | Fight | The clock counts down to the end. Movement, basic attack and abilities Q, E, R. Armor absorbs damage; broken armor pays the attacker live | Verified live with 4 players: a hit from one player took the target's armor durability from 315 to 240 while its health stayed full, as the armor rule says |
| 10 | Eclipse | The safe zone shrinks from minute 5 and hurts outside it | Server verified |
| 11 | Altars, contracts, relic | Stand on an altar for ticks, reach the orange point, hold the center alone for 20 s at minute 12 | Verified by tests |
| 12 | End | Standings, payout and match history | Verified through the API |

## What each thing does, and its one color

The same color is used on the minimap and in the 3D world.

| Color | Thing | What it does |
| --- | --- | --- |
| Gold (circle) | Bounty loot | Two drops appear every minute from minute 1 to minute 4. Walk over one to carry it, then enter a sanctuary to secure 0.10 USDC. If you are eliminated while carrying, it returns to the map |
| Gold (diamond) | Armor cache | Four near the center. The first player to arrive gets 0.50 USDC of armor, even with no stake. It is armor, not earnings |
| Green | Sanctuary | Secures carried loot. Also a shop |
| Pink | Village | A shop, in each region |
| Purple | Altar | While an Altar of Faith contract is open, standing on it earns 0.05 USDC every 5 s, up to 8 times |
| Orange | Lost relic point | Reaching it completes the Lost Relic contract |
| Red (big ring) | Central relic | Appears at minute 12. Hold it alone for 20 s to win the relic fund |
| Red (dot) | Rival champion in sight | Can be attacked. Its armor breaks into your earnings |
| Cyan (dot) | Allied champion | Pantheon teammate, harmless during preparation |
| White (dot) | You | |
| Gray | Creatures | Camps, buffs and bosses, who give XP and never USDC |

Shops sell armor plates paid from earnings only: light 0.25, reinforced 0.50, heavy 1.00 and divine 2.00 USDC.

## Landing page

[Landing page v1](../landing-gods/src/App.jsx) is a separate React and Vite site. It includes a champion selector, regional gallery, match timeline, [altar demo](../landing-gods/src/components/AltarDemo.jsx), treasury and armor explanations, FAQ and team information. The [wallet modal](../landing-gods/src/components/WalletModal.jsx) simulates a wallet choice, ticket and optional stake in browser state. It cannot fund a match or transfer USDC.

From `landing-gods/`, run `npm ci` with the committed lockfile. The [package scripts](../landing-gods/package.json) provide `npm run dev` for development, `npm run build` for production output and `npm run preview` to inspect that build locally.

## What is not built or not checked

- Real Solana wallet and USDC (simulated in SQLite on purpose).
- Contract acceptance and the Divine Alliance split as player screens.
- Reconnecting after a dropped connection, and recovering a match after a server restart.
- 3D models for armor on the champion (a ring at the feet shows the intact pieces).
- Playing from two different computers.
- The look of every screen in a real window.
