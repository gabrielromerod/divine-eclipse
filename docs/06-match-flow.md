# Match flow

This section follows a competitive match from ticket payment through the final standings and settlement.

Source: design doc §6 · [Spanish original](source/Divine_Eclipse.es.md)

The timeline reflects the [current server](16-gameplay-script.md). The [approved rules](decisions/2026-12-17-online-rules.md) give players two minutes to prepare and fund the caches from the contract budget. The original preparation lasted five minutes.

```mermaid
flowchart TD
    A["Entry and assignment"] --> P["Preparation · minutes 0–2"]
    P --> C["Free-for-all · minutes 2–15"]
    C -->|At minute 12| F["The Final Eclipse<br/>Relic appears during combat"]
    C -->|One survivor| R["Record standings and settle"]
    F -->|One survivor| R
    F -->|Several survivors at minute 15| D["Sudden death · up to 60 s"]
    D -->|One survivor| R
    D -->|Several survivors remain| T["Apply tiebreakers"]
    T --> R

    classDef gold fill:#FAEECF,stroke:#916310,color:#392909;
    classDef indigo fill:#EAE9FB,stroke:#423A83,color:#221D49;
    classDef crimson fill:#FBE6EB,stroke:#982C46,color:#4A1424;
    class A,R gold;
    class P,C indigo;
    class F,D,T crimson;
```

## 1. Entry and assignment

The [four-player room](decisions/2026-12-16-champion-pick.md) assigns each participant a random champion. Keep it or lock an available champion before paying. A pick swaps unlocked assignments. All four tickets must clear within the [60-second funding window](15-api-guide-for-unity.md#4-from-queue-to-match).

Each participant pays a [2.00 USDC ticket](07-economy.md) plus an optional armor stake of 0.00–15.00 USDC. The default queue simulates the balance. In the [WebGL tests](devnet-evidence.md#match-receipts), Phantom signed two separate tickets on Solana Devnet. Both used zero initial stake.

## 2. Preparation · minutes 0–2

Champions explore, gather resources, equip items, take contracts, and cooperate within their pantheons. They cannot damage or steal from teammates. Rival pantheons can attack each other. No one can be eliminated during preparation. Damage from champions, mobs, bosses, regional events and terrain cannot reduce a champion below 1 HP. Champions can fight [neutral encounters](04-pantheons-and-champions.md#jungle-encounters) in either phase. The server offers [four caches and armor shops](07-economy.md#server-prototype). Paid armor absorbs damage only in combat. The [original free-plating design](decisions/2026-12-16-paid-armor.md) is separate from the current cache mechanic.

## 3. Combat · minutes 2–15

Mandatory alliances dissolve and the free-for-all begins. The [safe zone](05-map-and-eclipse.md#safe-zone) begins shrinking at minute 5. Contracts compatible with the current match state continue. Under the [paid armor decision](07-economy.md#paid-armor), a broken paid armor piece pays 70% of its value to the attackers at once. They can spend it at a sanctuary. Elimination breaks all remaining pieces together.

## 4. The Final Eclipse · minute 12

A relic appears inside the safe zone during combat. Only available, unclaimed mission and loot funds can finance it. Funds already committed to active contracts cannot be reassigned.

## 5. Result

The last survivor wins. If several champions remain at minute 15, sudden death lasts up to 60 additional seconds with increasing environmental damage. If several still survive, rank them by the following criteria, in order.

1. Highest percentage of health remaining.
2. Most effective damage dealt to enemies.
3. Most eliminations.

An exact tie after all three criteria means the tied players share the position and the prizes for the tied places. Record the standings. Combat elimination preserves earnings. [Abandonment](10-reconnection-and-failures.md) forfeits all credited earnings without a ticket refund. Split forfeits equally among other participants who did not abandon, using [largest remainders](07-economy.md#usdc-precision-and-rounding). Include the shares in the [single wallet settlement](08-architecture.md) after undelegation.

## Local arena practice

The [practice decision](decisions/2026-12-16-arena-practice.md) lets a player choose any of the 16 champions alongside 11 AI champions by default, or three. Each pantheon has three champions or one. Everyone uses the same rules for movement, vision, XP, damage and cooldowns. Local XP lasts one session and cannot grant competitive rewards.

The automatic clock switches to lethal combat at minute 2. **Skip to combat** advances the phase to 2:00. Positions, HP, XP, active effects, cooldowns and remaining camp timers carry over. Damage uses the phase when it lands. Defeat or the 15-minute limit offers a restart or a return to champion selection. Practice has no ticket, standings, settlement or sudden death. Loot, contract props, altars and relics are visual landmarks. They cannot award XP or USDC in practice.

### Playing in Unity

For a four-seat test match, start with the [Menu walkthrough](17-client-states-and-screens.md#first-match). The instructions below cover free practice, also available from Home.

Open [Arena_MVP](../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) and press **Play**. Select a [champion](04-pantheons-and-champions.md), choose **11** or **3** AI champions, then select **Enter arena**. Move out of the center to discover a region. Explore three different regions for 120 XP and a second ability, or fight [camps](04-pantheons-and-champions.md#jungle-encounters) along the way. The Ultimate unlocks at 450 XP.

| Action | Keyboard and mouse | Touch |
| --- | --- | --- |
| Move relative to the camera | WASD or arrow keys | Drag the left stick |
| Use the basic attack | Hold Space or the left mouse button over the arena | Hold the basic icon |
| Aim H1, H2 or Ultimate | Hold Q, E or R, point at the ground and release. Right-click to cancel. | Drag the icon and release, or tap for assistance |
| Inspect the map | Click the minimap | Tap the minimap |
| Pause or resume | Escape or the pause and resume controls | Tap pause or resume |

The closest visible rival or creature within range can be targeted by an assisted basic. Aim healing and defense at yourself or an ally during preparation. An assisted heal defaults to the caster. [Cover](05-map-and-eclipse.md#terrain-and-trails) breaks enemy locks. Leave a boss’s marked circle before the special attack lands. [Play Mode evidence](art/qa-report.md#local-practice).

---

[Game mode](03-game-mode.md) · [Map and eclipse](05-map-and-eclipse.md) · [The Divine Treasury System](07-economy.md) · [MVP preparation rules](09-mvp-scope.md) · [Documentation index](README.md)
