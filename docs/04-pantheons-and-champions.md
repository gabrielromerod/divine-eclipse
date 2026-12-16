# Pantheons and champions

This section lists the full roster and defines class stats, in-match progression, and initial combat parameters.

Source: design doc §4 · [Spanish original](source/Divine_Eclipse.es.md)

## Full roster

Each pantheon has one Mage, one Tank, one Assassin, and one Support. Each god has a basic attack, two special abilities (H1 and H2), and an Ultimate. Abilities recharge on cooldown without mana. Champions unlock their Ultimate through in-match progression. Supports can use defensive and healing abilities on themselves.

| Pantheon | Character | Class | Basic attack | H1 | H2 | Ultimate |
| --- | --- | --- | --- | --- | --- | --- |
| Greek | Zeus | Mage | Divine Spark | Chain Lightning | Electric Field | Fury of Olympus |
| Greek | Poseidón | Tank | Trident Strike | Sea Barrier | Impact Wave | Wrath of the Ocean |
| Greek | Ares | Assassin | War Slash | Martial Charge | Devastating Strike | Spartan Fury |
| Greek | Atenea | Support | Spear of Wisdom | Aegis Shield | Tactical Inspiration | Protection of Olympus |
| Egyptian | Ra | Mage | Solar Ray | Solar Sphere | Blinding Flash | Crown of the Sun |
| Egyptian | Horus | Tank | Celestial Strike | Protective Wings | Falcon’s Descent | Guardian of the Sky |
| Egyptian | Neith | Assassin | Divine Arrow | Trap of Destiny | Precision Shot | Threads of Fate |
| Egyptian | Anubis | Support | Funerary Projectile | Seal of the Underworld | Spirit Drain | Judgment of Souls |
| Japanese | Tsukuyomi | Mage | Lunar Fragment | Night Mirage | Lunar Eclipse | Eternal Night |
| Japanese | Raijin | Tank | Thunderous Strike | Resonant Drum | Electric Armor | Storm of the Heavens |
| Japanese | Susanoo | Assassin | Wind Slash | Storm Step | Cyclonic Slash | Divine Tempest |
| Japanese | Amaterasu | Support | Radiant Light | Solar Blessing | Sacred Mirror | Celestial Dawn |
| Inca | Inti | Mage | Flame of the Intihuatana | Solar Explosion | Circle of Light | Fury of the Sun |
| Inca | Viracocha | Tank | Scepter of Creation | Ancestral Wall | Primordial Impact | Genesis of the World |
| Inca | Supay | Assassin | Claw of Ukhu Pacha | Shadow Step | Mark of the Underworld | Descent into Ukhu Pacha |
| Inca | Pachamama | Support | Earth Fragment | Ancestral Roots | Blessing of the Earth | Rebirth of Nature |

Progression lasts for one match and has five levels. Inventory has three slots for attack, defense, and utility. Competitive power and equipment reset at the end of the match.

## Base stats by class

| Attribute | Tank | Assassin | Mage | Support |
| --- | ---: | ---: | ---: | ---: |
| Maximum health (HP) | 1,250 | 850 | 950 | 1,050 |
| Basic damage | 60 | 85 | 75 | 55 |
| Attacks per second | 0.9 | 1.2 | 1.0 | 1.0 |
| Speed (m/s) | 5.0 | 6.0 | 5.5 | 5.5 |
| Basic attack range (m) | 2.5 | 2.5 | 8 | 7 |

## Progression

Champions gain experience (XP) through a mix of exploration, contracts, objectives, and eliminations. Only actions verified by the server count.

| Level | Cumulative XP | Unlock |
| --- | ---: | --- |
| 1 | 0 | Basic attack and first special ability |
| 2 | 100 | Second special ability |
| 3 | 250 | Stat increase of 10% of base values |
| 4 | 450 | Ultimate |
| 5 | 700 | Additional stat increase of 10% of base values |

Increases add up against the base value. The bonus is +10% at level 3 and +20% in total at level 5. It applies to maximum health, damage, and healing power. Level gains leave movement speed, range, attack speed and cooldowns unchanged. [Terrain](05-map-and-eclipse.md#terrain-and-trails) and timed effects apply separately.

| Verified action | XP |
| --- | ---: |
| Discover a region | 40 |
| Complete a secondary objective | 60 |
| Complete a contract | 120 |
| Secure loot | 30 |
| Eliminate an enemy | 100 |

The same action or objective cannot award XP repeatedly. Progression and combat parameters will be configurable for playtesting.

## Jungle encounters

The [approved encounter rules](decisions/2026-12-16-jungle-encounters.md) use these initial playtest values. The champion who deals the last hit earns the reward. A rival can steal the last hit. These encounters award no Gold, no additional secondary objective XP and no champion elimination XP.

| Encounter per region | XP | Effect | Return |
| --- | ---: | --- | --- |
| 2–3 minor camps | 20 once per camp | None | Never |
| 1 buff camp | 30 on first clear only | 15% shorter cooldowns for 60 seconds after each clear | 90 seconds after defeat |
| 1 boss beside the landmark | 120 once | Regional blessing for 90 seconds | Never |

Only the killer earns XP. In the 12-champion format, the killer’s allied pantheon champions also receive the blessing. Olympus grants strength (+10% damage), Egypt resistance (−10% damage taken), Japan healing (+10% healing power) and the Inca region vitality (+10% maximum HP). Values are configurable. Creatures guard their camps, engage on approach or attack, return home and reset health beyond their leash. Bosses warn before a special attack.

## MVP ability parameters

These initial values are approved for implementation and playtesting. Final balance is pending.

| Character | Ability | Effect | Cooldown / interval |
| --- | --- | --- | --- |
| Zeus | Divine Spark | 75 damage | 1 s |
| Zeus | Chain Lightning | 120 damage | 7 s |
| Zeus | Electric Field | 90 damage | 10 s |
| Zeus | Fury of Olympus | 260 damage | 40 s |
| Ra | Solar Ray | 75 damage | 1 s |
| Ra | Solar Sphere | 150 damage | 8 s |
| Ra | Blinding Flash | 60 damage and brief blindness | 12 s |
| Ra | Crown of the Sun | 280 damage | 45 s |
| Amaterasu | Radiant Light | 55 damage | 1 s |
| Amaterasu | Solar Blessing | 140 healing | 10 s |
| Amaterasu | Sacred Mirror | Shield with 160 HP | 12 s |
| Amaterasu | Celestial Dawn | 180 damage and 180 self-healing | 45 s |
| Inti | Flame of the Intihuatana | 75 damage | 1 s |
| Inti | Solar Explosion | 130 damage | 7 s |
| Inti | Circle of Light | 100 cumulative damage and a slow | 11 s |
| Inti | Fury of the Sun | 270 damage | 42 s |

## Hitboxes and range

| Ability type | Initial parameter |
| --- | --- |
| Aimed projectile | Maximum range of 12 m |
| Standard area ability | Radius of 3 m |
| Area Ultimate | Radius of 5 m |

Basic attack ranges by class stay unchanged. Individual abilities may have configurable exceptions. Validate hitboxes, animations, and specific effect durations during implementation and playtesting.

---

[Ability glossary](glossary.md) · [Game mode](03-game-mode.md) · [MVP scope](09-mvp-scope.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
