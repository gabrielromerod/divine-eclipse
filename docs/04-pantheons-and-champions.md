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

Progression lasts for one match and has five levels. The [three-slot inventory is outside this MVP](decisions/2026-12-17-online-rules.md). Competitive power and equipment reset at the end of the match.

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

The same action or objective cannot award XP repeatedly. The [local practice settings](../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Practice.asset) expose progression and combat parameters for playtesting. The [practice controls](06-match-flow.md#playing-in-unity) cover all 16 champions. The online server credits each successful participant once per completed contract, including the final holder at the eighth altar tick. It also credits each secured drop once. See the [match checks](22-diagnosis.md#bot-calibration).

## Jungle encounters

The [approved encounter rules](decisions/2026-12-16-jungle-encounters.md) use these initial playtest values. The champion who deals the last hit earns the reward. A rival can steal the last hit. Mobs never award USDC. Neutral encounters grant neither additional secondary objective XP nor champion elimination XP.

| Encounter per region | XP | Effect | Return |
| --- | ---: | --- | --- |
| 2–3 minor camps | 20 once per camp | None | Never |
| 1 buff camp | 30 on first clear only | 15% shorter cooldowns for 60 seconds after each clear | 90 seconds after defeat |
| 1 boss beside the landmark | 120 once | Regional blessing for 90 seconds | Never |

Only the killer earns XP. In the 12-champion format, the killer’s allied pantheon champions also receive the blessing. Olympus grants strength (+10% damage), Egypt resistance (−10% damage taken), Japan healing (+10% healing power) and the Inca region vitality (+10% maximum HP). Values are configurable. Creatures guard their camps, engage on approach or attack, return home and reset health beyond their leash. Bosses warn before a special attack.

The [local arena](art/asset-manifest.md#jungle-encounters) has two minor camps, one buff camp and one boss in each region. The same regional creatures guard the minor and buff camps. All 16 encounters are available in both phases. In a 12-champion practice session the killer shares a new boss blessing with living allies during preparation. Only the killer receives a new blessing once alliances end.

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

## Provisional abilities for local practice

These 36 specials are adjustable playtest proposals for the [local arena](decisions/2026-12-16-arena-practice.md). The [online draft](decisions/2026-12-17-online-rules.md) offers all 16 champions across four seats. The additional kits still need competitive balance testing. The [Inspector settings](../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Practice.asset) also control the durations, target shapes and creature balance. Class stats above determine each basic attack. Neith fires an arrow at the Assassin range.

Ground targeting reaches 12 m. Circles use a 3 m radius, or 5 m for an Ultimate. A dash advances up to 6 m through open terrain. A trap waits up to 6 seconds. Group effects help nearby allies during preparation and always allow the caster to benefit in range. After minute 5 they can help only the caster.

For the four MVP kits, try a single extra jump within 3 m on Chain Lightning, 1.5 seconds of blindness on Blinding Flash and a 5-second Sacred Mirror. Circle of Light deals four equal ticks 0.5 seconds apart and slows by 25% for 2 seconds. These delivery details are provisional. The values in the MVP table remain unchanged.

| Champion | Special | Target | Effect | Cooldown |
| --- | --- | --- | --- | ---: |
| Poseidon | Sea Barrier | Self | 155 shield HP for 4 s | 10 s |
| Poseidon | Impact Wave | Area | 104 damage, 28% slower movement for 2 s | 9 s |
| Poseidon | Wrath of the Ocean | Area | 214 damage, root for 1.15 s | 39 s |
| Ares | Martial Charge | Dash | 112 damage | 8 s |
| Ares | Devastating Strike | Around caster | 158 damage | 11 s |
| Ares | Spartan Fury | Around caster | 247 damage, 24% faster movement for 4 s | 39 s |
| Athena | Aegis Shield | Ally or self | 150 shield HP for 5 s | 10 s |
| Athena | Tactical Inspiration | Group area | 95 healing, 19% faster movement for 4 s | 12 s |
| Athena | Protection of Olympus | Group area | 132 healing, 142 shield HP for 5 s | 43 s |
| Horus | Protective Wings | Self | 132 shield HP for 4 s, 15% less damage taken for 4 s | 10 s |
| Horus | Falcon’s Descent | Area | 116 damage, root for 0.68 s | 10 s |
| Horus | Guardian of the Sky | Group area | 198 damage, 146 shield HP for 4 s | 42 s |
| Neith | Trap of Destiny | Trap | 112 damage, root for 1.35 s | 9 s |
| Neith | Precision Shot | Projectile | 165 damage | 10 s |
| Neith | Threads of Fate | Area | 224 damage, root for 1.55 s | 41 s |
| Anubis | Seal of the Underworld | Area | 95 damage, root for 0.88 s | 8 s |
| Anubis | Spirit Drain | Projectile | 126 damage, heal for 85% of HP removed | 10 s |
| Anubis | Judgment of Souls | Group area | 186 damage, 155 healing | 42 s |
| Tsukuyomi | Night Mirage | Area | 111 damage, blind for 1.2 s | 7 s |
| Tsukuyomi | Lunar Eclipse | Area | 132 damage, 24% slower movement for 2.2 s | 11 s |
| Tsukuyomi | Eternal Night | Area | 247 damage, blind for 2 s | 44 s |
| Raijin | Resonant Drum | Around caster | 98 damage, 27% slower movement for 2 s | 7 s |
| Raijin | Electric Armor | Self | 177 shield HP for 5 s | 12 s |
| Raijin | Storm of the Heavens | Area | 222 damage in 3 ticks every 0.5 s | 42 s |
| Susanoo | Storm Step | Dash | 93 damage, 21% faster movement for 2.5 s | 7 s |
| Susanoo | Cyclonic Slash | Around caster | 144 damage | 9 s |
| Susanoo | Divine Tempest | Area | 251 damage, 24% slower movement for 2.7 s | 41 s |
| Viracocha | Ancestral Wall | Self | 188 shield HP for 5 s | 12 s |
| Viracocha | Primordial Impact | Area | 101 damage, root for 1 s | 9 s |
| Viracocha | Genesis of the World | Area | 208 damage, 112 self-healing | 44 s |
| Supay | Shadow Step | Dash | 104 damage | 7 s |
| Supay | Mark of the Underworld | Area | 95 damage, 15% more damage taken for 4 s | 10 s |
| Supay | Descent into Ukhu Pacha | Area | 257 damage, heal for 36% of HP removed | 43 s |
| Pachamama | Ancestral Roots | Area | 83 damage, root for 1.22 s | 8 s |
| Pachamama | Blessing of the Earth | Group area | 126 healing, 12% less damage taken for 4 s | 11 s |
| Pachamama | Rebirth of Nature | Group area | 242 healing, 85 shield HP for 4 s | 46 s |

## Hitboxes and range

| Ability type | Initial parameter |
| --- | --- |
| Aimed projectile | Maximum range of 12 m |
| Standard area ability | Radius of 3 m |
| Area Ultimate | Radius of 5 m |

Basic attack ranges by class stay unchanged. Individual abilities may have configurable exceptions. Validate hitboxes, animations, and specific effect durations during implementation and playtesting.

---

[Ability glossary](glossary.md) · [Game mode](03-game-mode.md) · [MVP scope](09-mvp-scope.md) · [Open items](11-open-items.md) · [Documentation index](README.md)

## Playtest candidate

The local playtest candidate adds PvP multipliers, out-of-combat healing, first altar tick healing and nearby-player boss scaling. See the [decision](decisions/2026-12-21-playtest.md) and [release notes](playtest/README.md).
