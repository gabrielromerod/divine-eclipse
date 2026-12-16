# Match flow

This section follows a competitive match from ticket payment through the final standings and settlement.

Source: design doc §6 · [Spanish original](source/Divine_Eclipse.es.md)

```mermaid
flowchart TD
    A["Entry and assignment"] --> P["Preparation · minutes 0–5"]
    P --> C["Free-for-all · minutes 5–15"]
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

Each participant pays the competitive ticket. The tickets form the shared pot, and champions are assigned at random.

## 2. Preparation · minutes 0–5

Champions explore, gather resources, equip items, take contracts, and cooperate within their pantheons. They cannot damage or steal from teammates. Rival pantheons can attack each other. No one can be eliminated during preparation. Damage from champions, mobs, bosses, regional events and terrain cannot reduce a champion below 1 HP. Champions can fight [neutral encounters](04-pantheons-and-champions.md#jungle-encounters) in either phase.

## 3. Combat · minutes 5–15

Mandatory alliances dissolve and the free-for-all begins. The safe zone shrinks. Contracts compatible with the current match state continue.

## 4. The Final Eclipse · minute 12

A relic appears inside the safe zone during combat. Only available, unclaimed mission and loot funds can finance it. Funds already committed to active contracts cannot be reassigned.

## 5. Result

The last survivor wins. If several champions remain at minute 15, sudden death lasts up to 60 additional seconds with increasing environmental damage. If several still survive, rank them by the following criteria, in order.

1. Highest percentage of health remaining.
2. Most effective damage dealt to enemies.
3. Most eliminations.

An exact tie after all three criteria means the tied players share the position and the prizes for the tied places. Record the standings and settle the pot.

## Local arena practice

The [practice decision](decisions/2026-12-16-arena-practice.md) lets a player choose any of the 16 champions alongside 11 AI champions by default, or three. Each pantheon has three champions or one. Everyone uses the same rules for movement, vision, XP, damage and cooldowns. Local XP lasts one session and cannot grant competitive rewards.

The automatic clock switches to lethal combat at minute 5. **Skip to combat** advances the phase and Eclipse to 5:00. Positions, HP, XP, active effects, cooldowns and remaining camp timers carry over. Damage uses the phase when it lands. Defeat or the 15-minute limit offers a restart or a return to champion selection. Practice has no ticket, standings, settlement or sudden death.

---

[Game mode](03-game-mode.md) · [Map and eclipse](05-map-and-eclipse.md) · [The Divine Treasury System](07-economy.md) · [MVP preparation rules](09-mvp-scope.md) · [Documentation index](README.md)
