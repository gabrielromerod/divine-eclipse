# Art asset manifest

[Champions](#champions) · [Clips](#animation-inventory) · [Ability previews](#ability-previews-and-icons) · [Arena](#arena) · [Objectives and spawns](#map-checklist) · [Lighting](#baked-lighting) · [Displays](#scene-displays) · [All positions](#all-scene-placements)

The [glossary](../glossary.md) supplies ability names. The asset IDs Poseidon and Athena correspond to Poseidón and Atenea. Links resolve to the exact source or Unity path. Each Unity asset travels with its .meta file. See [production log](PROGRESS.md), [pipeline](pipeline.md) and [measurements](qa-report.md).

## Champions

The [MVP](../09-mvp-scope.md) still has four champions. The [art extension](../decisions/2026-12-16-full-roster-art.md) adds twelve sets with [release frames](../../client/Divine%20Eclipse/Assets/Editor/Art/Roster.json) and a [receiver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ChampionReleaseVisual.cs) for the four existing effects per god. [Lineup](../../art/renders/Roster/All.png) · [Arena comparison](../../art/renders/Roster/UnityArena.png) · [Portraits](../../art/renders/Roster/Portraits.png).

Every row uses one shared Humanoid layout. The FBX contains the avatar and ten takes. The Animator uses in-place native clips. The triangle limit is 8,000–15,000 including attributes, with at most two materials and two 1,024 px atlases. Each portrait is a 512 px sprite.

| Champion | Class | Source | Model and avatar | URP Lit | Atlas | Animator | Prefab | Portrait | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | Mage | [Zeus.blend](../../art/blender/source/Zeus.blend) | [DE_Zeus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Models/DE_Zeus_Humanoid.fbx) | [DE_Zeus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Inlay.mat) · [DE_Zeus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Weave.mat) | [DE_Zeus_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Textures/DE_Zeus_Atlas.png) | [DE_Zeus_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Controller.controller) | [DE_Zeus_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Prefabs/DE_Zeus_Champion.prefab) | [DE_Zeus_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Zeus_Portrait.png) | [Verified](../../art/evidence/Zeus-Unity.json) |
| Poseidon | Tank | [Poseidon.blend](../../art/blender/source/Poseidon.blend) | [DE_Poseidon_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Models/DE_Poseidon_Humanoid.fbx) | [DE_Poseidon_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Materials/DE_Poseidon_Inlay.mat) · [DE_Poseidon_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Materials/DE_Poseidon_Weave.mat) | [DE_Poseidon_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Textures/DE_Poseidon_Atlas.png) | [DE_Poseidon_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Controller.controller) | [DE_Poseidon_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Prefabs/DE_Poseidon_Champion.prefab) | [DE_Poseidon_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Poseidon_Portrait.png) | [Verified](../../art/evidence/Poseidon-Unity.json) |
| Ares | Assassin | [Ares.blend](../../art/blender/source/Ares.blend) | [DE_Ares_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Models/DE_Ares_Humanoid.fbx) | [DE_Ares_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Materials/DE_Ares_Inlay.mat) · [DE_Ares_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Materials/DE_Ares_Weave.mat) | [DE_Ares_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Textures/DE_Ares_Atlas.png) | [DE_Ares_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Controller.controller) | [DE_Ares_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Prefabs/DE_Ares_Champion.prefab) | [DE_Ares_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Ares_Portrait.png) | [Verified](../../art/evidence/Ares-Unity.json) |
| Athena | Support | [Athena.blend](../../art/blender/source/Athena.blend) | [DE_Athena_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Models/DE_Athena_Humanoid.fbx) | [DE_Athena_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Materials/DE_Athena_Inlay.mat) · [DE_Athena_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Materials/DE_Athena_Weave.mat) | [DE_Athena_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Textures/DE_Athena_Atlas.png) | [DE_Athena_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Controller.controller) | [DE_Athena_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Prefabs/DE_Athena_Champion.prefab) | [DE_Athena_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Athena_Portrait.png) | [Verified](../../art/evidence/Athena-Unity.json) |
| Ra | Mage | [Ra.blend](../../art/blender/source/Ra.blend) | [DE_Ra_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Models/DE_Ra_Humanoid.fbx) | [DE_Ra_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Inlay.mat) · [DE_Ra_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Weave.mat) | [DE_Ra_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Textures/DE_Ra_Atlas.png) | [DE_Ra_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Controller.controller) | [DE_Ra_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Prefabs/DE_Ra_Champion.prefab) | [DE_Ra_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Ra_Portrait.png) | [Verified](../../art/evidence/Ra-Unity.json) |
| Horus | Tank | [Horus.blend](../../art/blender/source/Horus.blend) | [DE_Horus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Models/DE_Horus_Humanoid.fbx) | [DE_Horus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Materials/DE_Horus_Inlay.mat) · [DE_Horus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Materials/DE_Horus_Weave.mat) | [DE_Horus_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Textures/DE_Horus_Atlas.png) | [DE_Horus_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Controller.controller) | [DE_Horus_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Prefabs/DE_Horus_Champion.prefab) | [DE_Horus_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Horus_Portrait.png) | [Verified](../../art/evidence/Horus-Unity.json) |
| Neith | Assassin | [Neith.blend](../../art/blender/source/Neith.blend) | [DE_Neith_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Models/DE_Neith_Humanoid.fbx) | [DE_Neith_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Materials/DE_Neith_Inlay.mat) · [DE_Neith_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Materials/DE_Neith_Weave.mat) | [DE_Neith_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Textures/DE_Neith_Atlas.png) | [DE_Neith_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Controller.controller) | [DE_Neith_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Prefabs/DE_Neith_Champion.prefab) | [DE_Neith_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Neith_Portrait.png) | [Verified](../../art/evidence/Neith-Unity.json) |
| Anubis | Support | [Anubis.blend](../../art/blender/source/Anubis.blend) | [DE_Anubis_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Models/DE_Anubis_Humanoid.fbx) | [DE_Anubis_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Materials/DE_Anubis_Inlay.mat) · [DE_Anubis_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Materials/DE_Anubis_Weave.mat) | [DE_Anubis_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Textures/DE_Anubis_Atlas.png) | [DE_Anubis_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Controller.controller) | [DE_Anubis_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Prefabs/DE_Anubis_Champion.prefab) | [DE_Anubis_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Anubis_Portrait.png) | [Verified](../../art/evidence/Anubis-Unity.json) |
| Tsukuyomi | Mage | [Tsukuyomi.blend](../../art/blender/source/Tsukuyomi.blend) | [DE_Tsukuyomi_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Models/DE_Tsukuyomi_Humanoid.fbx) | [DE_Tsukuyomi_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Materials/DE_Tsukuyomi_Inlay.mat) · [DE_Tsukuyomi_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Materials/DE_Tsukuyomi_Weave.mat) | [DE_Tsukuyomi_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Textures/DE_Tsukuyomi_Atlas.png) | [DE_Tsukuyomi_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Controller.controller) | [DE_Tsukuyomi_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Prefabs/DE_Tsukuyomi_Champion.prefab) | [DE_Tsukuyomi_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Tsukuyomi_Portrait.png) | [Verified](../../art/evidence/Tsukuyomi-Unity.json) |
| Raijin | Tank | [Raijin.blend](../../art/blender/source/Raijin.blend) | [DE_Raijin_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Models/DE_Raijin_Humanoid.fbx) | [DE_Raijin_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Materials/DE_Raijin_Inlay.mat) · [DE_Raijin_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Materials/DE_Raijin_Weave.mat) | [DE_Raijin_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Textures/DE_Raijin_Atlas.png) | [DE_Raijin_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Controller.controller) | [DE_Raijin_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Prefabs/DE_Raijin_Champion.prefab) | [DE_Raijin_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Raijin_Portrait.png) | [Verified](../../art/evidence/Raijin-Unity.json) |
| Susanoo | Assassin | [Susanoo.blend](../../art/blender/source/Susanoo.blend) | [DE_Susanoo_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Models/DE_Susanoo_Humanoid.fbx) | [DE_Susanoo_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Materials/DE_Susanoo_Inlay.mat) · [DE_Susanoo_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Materials/DE_Susanoo_Weave.mat) | [DE_Susanoo_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Textures/DE_Susanoo_Atlas.png) | [DE_Susanoo_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Controller.controller) | [DE_Susanoo_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Prefabs/DE_Susanoo_Champion.prefab) | [DE_Susanoo_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Susanoo_Portrait.png) | [Verified](../../art/evidence/Susanoo-Unity.json) |
| Amaterasu | Support | [Amaterasu.blend](../../art/blender/source/Amaterasu.blend) | [DE_Amaterasu_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Models/DE_Amaterasu_Humanoid.fbx) | [DE_Amaterasu_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Inlay.mat) · [DE_Amaterasu_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Weave.mat) | [DE_Amaterasu_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Textures/DE_Amaterasu_Atlas.png) | [DE_Amaterasu_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Controller.controller) | [DE_Amaterasu_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Prefabs/DE_Amaterasu_Champion.prefab) | [DE_Amaterasu_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Amaterasu_Portrait.png) | [Verified](../../art/evidence/Amaterasu-Unity.json) |
| Inti | Mage | [Inti.blend](../../art/blender/source/Inti.blend) | [DE_Inti_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Models/DE_Inti_Humanoid.fbx) | [DE_Inti_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Inlay.mat) · [DE_Inti_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Weave.mat) | [DE_Inti_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Textures/DE_Inti_Atlas.png) | [DE_Inti_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Controller.controller) | [DE_Inti_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Prefabs/DE_Inti_Champion.prefab) | [DE_Inti_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Inti_Portrait.png) | [Verified](../../art/evidence/Inti-Unity.json) |
| Viracocha | Tank | [Viracocha.blend](../../art/blender/source/Viracocha.blend) | [DE_Viracocha_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Models/DE_Viracocha_Humanoid.fbx) | [DE_Viracocha_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Materials/DE_Viracocha_Inlay.mat) · [DE_Viracocha_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Materials/DE_Viracocha_Weave.mat) | [DE_Viracocha_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Textures/DE_Viracocha_Atlas.png) | [DE_Viracocha_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Controller.controller) | [DE_Viracocha_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Prefabs/DE_Viracocha_Champion.prefab) | [DE_Viracocha_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Viracocha_Portrait.png) | [Verified](../../art/evidence/Viracocha-Unity.json) |
| Supay | Assassin | [Supay.blend](../../art/blender/source/Supay.blend) | [DE_Supay_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Models/DE_Supay_Humanoid.fbx) | [DE_Supay_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Materials/DE_Supay_Inlay.mat) · [DE_Supay_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Materials/DE_Supay_Weave.mat) | [DE_Supay_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Textures/DE_Supay_Atlas.png) | [DE_Supay_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Controller.controller) | [DE_Supay_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Prefabs/DE_Supay_Champion.prefab) | [DE_Supay_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Supay_Portrait.png) | [Verified](../../art/evidence/Supay-Unity.json) |
| Pachamama | Support | [Pachamama.blend](../../art/blender/source/Pachamama.blend) | [DE_Pachamama_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Models/DE_Pachamama_Humanoid.fbx) | [DE_Pachamama_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Materials/DE_Pachamama_Inlay.mat) · [DE_Pachamama_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Materials/DE_Pachamama_Weave.mat) | [DE_Pachamama_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Textures/DE_Pachamama_Atlas.png) | [DE_Pachamama_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Controller.controller) | [DE_Pachamama_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Prefabs/DE_Pachamama_Champion.prefab) | [DE_Pachamama_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Pachamama_Portrait.png) | [Verified](../../art/evidence/Pachamama-Unity.json) |

### Animation inventory

| Champion | Clip | Seconds | Mode | Blender | Unity |
| --- | --- | --- | --- | --- | --- |
| Zeus | [DE_Zeus_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Zeus/Motion/Idle) | [Played](../../art/renders/Zeus/Unity/Idle.png) |
| Zeus | [DE_Zeus_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Zeus/Motion/Run) | [Played](../../art/renders/Zeus/Unity/Run.png) |
| Zeus | [DE_Zeus_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Zeus/Motion/BasicAttack) | [Played](../../art/renders/Zeus/Unity/BasicAttack.png) |
| Zeus | [DE_Zeus_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Zeus/Motion/H1) | [Played](../../art/renders/Zeus/Unity/H1.png) |
| Zeus | [DE_Zeus_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Zeus/Motion/H2) | [Played](../../art/renders/Zeus/Unity/H2.png) |
| Zeus | [DE_Zeus_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Zeus/Motion/Ultimate) | [Played](../../art/renders/Zeus/Unity/Ultimate.png) |
| Zeus | [DE_Zeus_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Zeus/Motion/HitReact) | [Played](../../art/renders/Zeus/Unity/HitReact.png) |
| Zeus | [DE_Zeus_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Zeus/Motion/Death) | [Played](../../art/renders/Zeus/Unity/Death.png) |
| Zeus | [DE_Zeus_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Zeus/Motion/Victory) | [Played](../../art/renders/Zeus/Unity/Victory.png) |
| Zeus | [DE_Zeus_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Animations/DE_Zeus_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Zeus/Motion/Channel) | [Played](../../art/renders/Zeus/Unity/Channel.png) |
| Poseidon | [DE_Poseidon_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Poseidon/Motion/Idle) | [Played](../../art/renders/Poseidon/Unity/Idle.png) |
| Poseidon | [DE_Poseidon_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Poseidon/Motion/Run) | [Played](../../art/renders/Poseidon/Unity/Run.png) |
| Poseidon | [DE_Poseidon_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_BasicAttack.anim) | 1.067 | Once | [Frames](../../art/renders/Poseidon/Motion/BasicAttack) | [Played](../../art/renders/Poseidon/Unity/BasicAttack.png) |
| Poseidon | [DE_Poseidon_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Poseidon/Motion/H1) | [Played](../../art/renders/Poseidon/Unity/H1.png) |
| Poseidon | [DE_Poseidon_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Poseidon/Motion/H2) | [Played](../../art/renders/Poseidon/Unity/H2.png) |
| Poseidon | [DE_Poseidon_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Poseidon/Motion/Ultimate) | [Played](../../art/renders/Poseidon/Unity/Ultimate.png) |
| Poseidon | [DE_Poseidon_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Poseidon/Motion/HitReact) | [Played](../../art/renders/Poseidon/Unity/HitReact.png) |
| Poseidon | [DE_Poseidon_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Poseidon/Motion/Death) | [Played](../../art/renders/Poseidon/Unity/Death.png) |
| Poseidon | [DE_Poseidon_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Poseidon/Motion/Victory) | [Played](../../art/renders/Poseidon/Unity/Victory.png) |
| Poseidon | [DE_Poseidon_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Animations/DE_Poseidon_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Poseidon/Motion/Channel) | [Played](../../art/renders/Poseidon/Unity/Channel.png) |
| Ares | [DE_Ares_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Ares/Motion/Idle) | [Played](../../art/renders/Ares/Unity/Idle.png) |
| Ares | [DE_Ares_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Ares/Motion/Run) | [Played](../../art/renders/Ares/Unity/Run.png) |
| Ares | [DE_Ares_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_BasicAttack.anim) | 0.800 | Once | [Frames](../../art/renders/Ares/Motion/BasicAttack) | [Played](../../art/renders/Ares/Unity/BasicAttack.png) |
| Ares | [DE_Ares_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Ares/Motion/H1) | [Played](../../art/renders/Ares/Unity/H1.png) |
| Ares | [DE_Ares_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Ares/Motion/H2) | [Played](../../art/renders/Ares/Unity/H2.png) |
| Ares | [DE_Ares_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Ares/Motion/Ultimate) | [Played](../../art/renders/Ares/Unity/Ultimate.png) |
| Ares | [DE_Ares_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Ares/Motion/HitReact) | [Played](../../art/renders/Ares/Unity/HitReact.png) |
| Ares | [DE_Ares_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Ares/Motion/Death) | [Played](../../art/renders/Ares/Unity/Death.png) |
| Ares | [DE_Ares_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Ares/Motion/Victory) | [Played](../../art/renders/Ares/Unity/Victory.png) |
| Ares | [DE_Ares_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Animations/DE_Ares_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Ares/Motion/Channel) | [Played](../../art/renders/Ares/Unity/Channel.png) |
| Athena | [DE_Athena_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Athena/Motion/Idle) | [Played](../../art/renders/Athena/Unity/Idle.png) |
| Athena | [DE_Athena_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Athena/Motion/Run) | [Played](../../art/renders/Athena/Unity/Run.png) |
| Athena | [DE_Athena_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Athena/Motion/BasicAttack) | [Played](../../art/renders/Athena/Unity/BasicAttack.png) |
| Athena | [DE_Athena_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Athena/Motion/H1) | [Played](../../art/renders/Athena/Unity/H1.png) |
| Athena | [DE_Athena_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Athena/Motion/H2) | [Played](../../art/renders/Athena/Unity/H2.png) |
| Athena | [DE_Athena_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Athena/Motion/Ultimate) | [Played](../../art/renders/Athena/Unity/Ultimate.png) |
| Athena | [DE_Athena_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Athena/Motion/HitReact) | [Played](../../art/renders/Athena/Unity/HitReact.png) |
| Athena | [DE_Athena_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Athena/Motion/Death) | [Played](../../art/renders/Athena/Unity/Death.png) |
| Athena | [DE_Athena_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Athena/Motion/Victory) | [Played](../../art/renders/Athena/Unity/Victory.png) |
| Athena | [DE_Athena_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Animations/DE_Athena_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Athena/Motion/Channel) | [Played](../../art/renders/Athena/Unity/Channel.png) |
| Ra | [DE_Ra_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Ra/Motion/Idle) | [Played](../../art/renders/Ra/Unity/Idle.png) |
| Ra | [DE_Ra_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Ra/Motion/Run) | [Played](../../art/renders/Ra/Unity/Run.png) |
| Ra | [DE_Ra_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Ra/Motion/BasicAttack) | [Played](../../art/renders/Ra/Unity/BasicAttack.png) |
| Ra | [DE_Ra_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Ra/Motion/H1) | [Played](../../art/renders/Ra/Unity/H1.png) |
| Ra | [DE_Ra_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Ra/Motion/H2) | [Played](../../art/renders/Ra/Unity/H2.png) |
| Ra | [DE_Ra_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Ra/Motion/Ultimate) | [Played](../../art/renders/Ra/Unity/Ultimate.png) |
| Ra | [DE_Ra_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Ra/Motion/HitReact) | [Played](../../art/renders/Ra/Unity/HitReact.png) |
| Ra | [DE_Ra_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Ra/Motion/Death) | [Played](../../art/renders/Ra/Unity/Death.png) |
| Ra | [DE_Ra_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Ra/Motion/Victory) | [Played](../../art/renders/Ra/Unity/Victory.png) |
| Ra | [DE_Ra_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Animations/DE_Ra_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Ra/Motion/Channel) | [Played](../../art/renders/Ra/Unity/Channel.png) |
| Horus | [DE_Horus_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Horus/Motion/Idle) | [Played](../../art/renders/Horus/Unity/Idle.png) |
| Horus | [DE_Horus_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Horus/Motion/Run) | [Played](../../art/renders/Horus/Unity/Run.png) |
| Horus | [DE_Horus_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_BasicAttack.anim) | 1.067 | Once | [Frames](../../art/renders/Horus/Motion/BasicAttack) | [Played](../../art/renders/Horus/Unity/BasicAttack.png) |
| Horus | [DE_Horus_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Horus/Motion/H1) | [Played](../../art/renders/Horus/Unity/H1.png) |
| Horus | [DE_Horus_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Horus/Motion/H2) | [Played](../../art/renders/Horus/Unity/H2.png) |
| Horus | [DE_Horus_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Horus/Motion/Ultimate) | [Played](../../art/renders/Horus/Unity/Ultimate.png) |
| Horus | [DE_Horus_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Horus/Motion/HitReact) | [Played](../../art/renders/Horus/Unity/HitReact.png) |
| Horus | [DE_Horus_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Horus/Motion/Death) | [Played](../../art/renders/Horus/Unity/Death.png) |
| Horus | [DE_Horus_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Horus/Motion/Victory) | [Played](../../art/renders/Horus/Unity/Victory.png) |
| Horus | [DE_Horus_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Animations/DE_Horus_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Horus/Motion/Channel) | [Played](../../art/renders/Horus/Unity/Channel.png) |
| Neith | [DE_Neith_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Neith/Motion/Idle) | [Played](../../art/renders/Neith/Unity/Idle.png) |
| Neith | [DE_Neith_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Neith/Motion/Run) | [Played](../../art/renders/Neith/Unity/Run.png) |
| Neith | [DE_Neith_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_BasicAttack.anim) | 0.800 | Once | [Frames](../../art/renders/Neith/Motion/BasicAttack) | [Played](../../art/renders/Neith/Unity/BasicAttack.png) |
| Neith | [DE_Neith_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Neith/Motion/H1) | [Played](../../art/renders/Neith/Unity/H1.png) |
| Neith | [DE_Neith_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Neith/Motion/H2) | [Played](../../art/renders/Neith/Unity/H2.png) |
| Neith | [DE_Neith_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Neith/Motion/Ultimate) | [Played](../../art/renders/Neith/Unity/Ultimate.png) |
| Neith | [DE_Neith_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Neith/Motion/HitReact) | [Played](../../art/renders/Neith/Unity/HitReact.png) |
| Neith | [DE_Neith_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Neith/Motion/Death) | [Played](../../art/renders/Neith/Unity/Death.png) |
| Neith | [DE_Neith_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Neith/Motion/Victory) | [Played](../../art/renders/Neith/Unity/Victory.png) |
| Neith | [DE_Neith_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Animations/DE_Neith_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Neith/Motion/Channel) | [Played](../../art/renders/Neith/Unity/Channel.png) |
| Anubis | [DE_Anubis_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Anubis/Motion/Idle) | [Played](../../art/renders/Anubis/Unity/Idle.png) |
| Anubis | [DE_Anubis_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Anubis/Motion/Run) | [Played](../../art/renders/Anubis/Unity/Run.png) |
| Anubis | [DE_Anubis_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Anubis/Motion/BasicAttack) | [Played](../../art/renders/Anubis/Unity/BasicAttack.png) |
| Anubis | [DE_Anubis_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Anubis/Motion/H1) | [Played](../../art/renders/Anubis/Unity/H1.png) |
| Anubis | [DE_Anubis_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Anubis/Motion/H2) | [Played](../../art/renders/Anubis/Unity/H2.png) |
| Anubis | [DE_Anubis_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Anubis/Motion/Ultimate) | [Played](../../art/renders/Anubis/Unity/Ultimate.png) |
| Anubis | [DE_Anubis_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Anubis/Motion/HitReact) | [Played](../../art/renders/Anubis/Unity/HitReact.png) |
| Anubis | [DE_Anubis_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Anubis/Motion/Death) | [Played](../../art/renders/Anubis/Unity/Death.png) |
| Anubis | [DE_Anubis_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Anubis/Motion/Victory) | [Played](../../art/renders/Anubis/Unity/Victory.png) |
| Anubis | [DE_Anubis_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Animations/DE_Anubis_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Anubis/Motion/Channel) | [Played](../../art/renders/Anubis/Unity/Channel.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Tsukuyomi/Motion/Idle) | [Played](../../art/renders/Tsukuyomi/Unity/Idle.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Tsukuyomi/Motion/Run) | [Played](../../art/renders/Tsukuyomi/Unity/Run.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/BasicAttack) | [Played](../../art/renders/Tsukuyomi/Unity/BasicAttack.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/H1) | [Played](../../art/renders/Tsukuyomi/Unity/H1.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/H2) | [Played](../../art/renders/Tsukuyomi/Unity/H2.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/Ultimate) | [Played](../../art/renders/Tsukuyomi/Unity/Ultimate.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/HitReact) | [Played](../../art/renders/Tsukuyomi/Unity/HitReact.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/Death) | [Played](../../art/renders/Tsukuyomi/Unity/Death.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Tsukuyomi/Motion/Victory) | [Played](../../art/renders/Tsukuyomi/Unity/Victory.png) |
| Tsukuyomi | [DE_Tsukuyomi_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Animations/DE_Tsukuyomi_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Tsukuyomi/Motion/Channel) | [Played](../../art/renders/Tsukuyomi/Unity/Channel.png) |
| Raijin | [DE_Raijin_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Raijin/Motion/Idle) | [Played](../../art/renders/Raijin/Unity/Idle.png) |
| Raijin | [DE_Raijin_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Raijin/Motion/Run) | [Played](../../art/renders/Raijin/Unity/Run.png) |
| Raijin | [DE_Raijin_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_BasicAttack.anim) | 1.067 | Once | [Frames](../../art/renders/Raijin/Motion/BasicAttack) | [Played](../../art/renders/Raijin/Unity/BasicAttack.png) |
| Raijin | [DE_Raijin_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Raijin/Motion/H1) | [Played](../../art/renders/Raijin/Unity/H1.png) |
| Raijin | [DE_Raijin_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Raijin/Motion/H2) | [Played](../../art/renders/Raijin/Unity/H2.png) |
| Raijin | [DE_Raijin_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Raijin/Motion/Ultimate) | [Played](../../art/renders/Raijin/Unity/Ultimate.png) |
| Raijin | [DE_Raijin_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Raijin/Motion/HitReact) | [Played](../../art/renders/Raijin/Unity/HitReact.png) |
| Raijin | [DE_Raijin_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Raijin/Motion/Death) | [Played](../../art/renders/Raijin/Unity/Death.png) |
| Raijin | [DE_Raijin_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Raijin/Motion/Victory) | [Played](../../art/renders/Raijin/Unity/Victory.png) |
| Raijin | [DE_Raijin_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Animations/DE_Raijin_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Raijin/Motion/Channel) | [Played](../../art/renders/Raijin/Unity/Channel.png) |
| Susanoo | [DE_Susanoo_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Susanoo/Motion/Idle) | [Played](../../art/renders/Susanoo/Unity/Idle.png) |
| Susanoo | [DE_Susanoo_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Susanoo/Motion/Run) | [Played](../../art/renders/Susanoo/Unity/Run.png) |
| Susanoo | [DE_Susanoo_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_BasicAttack.anim) | 0.800 | Once | [Frames](../../art/renders/Susanoo/Motion/BasicAttack) | [Played](../../art/renders/Susanoo/Unity/BasicAttack.png) |
| Susanoo | [DE_Susanoo_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Susanoo/Motion/H1) | [Played](../../art/renders/Susanoo/Unity/H1.png) |
| Susanoo | [DE_Susanoo_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Susanoo/Motion/H2) | [Played](../../art/renders/Susanoo/Unity/H2.png) |
| Susanoo | [DE_Susanoo_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Susanoo/Motion/Ultimate) | [Played](../../art/renders/Susanoo/Unity/Ultimate.png) |
| Susanoo | [DE_Susanoo_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Susanoo/Motion/HitReact) | [Played](../../art/renders/Susanoo/Unity/HitReact.png) |
| Susanoo | [DE_Susanoo_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Susanoo/Motion/Death) | [Played](../../art/renders/Susanoo/Unity/Death.png) |
| Susanoo | [DE_Susanoo_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Susanoo/Motion/Victory) | [Played](../../art/renders/Susanoo/Unity/Victory.png) |
| Susanoo | [DE_Susanoo_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Animations/DE_Susanoo_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Susanoo/Motion/Channel) | [Played](../../art/renders/Susanoo/Unity/Channel.png) |
| Amaterasu | [DE_Amaterasu_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Amaterasu/Motion/Idle) | [Played](../../art/renders/Amaterasu/Unity/Idle.png) |
| Amaterasu | [DE_Amaterasu_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Amaterasu/Motion/Run) | [Played](../../art/renders/Amaterasu/Unity/Run.png) |
| Amaterasu | [DE_Amaterasu_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Amaterasu/Motion/BasicAttack) | [Played](../../art/renders/Amaterasu/Unity/BasicAttack.png) |
| Amaterasu | [DE_Amaterasu_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Amaterasu/Motion/H1) | [Played](../../art/renders/Amaterasu/Unity/H1.png) |
| Amaterasu | [DE_Amaterasu_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Amaterasu/Motion/H2) | [Played](../../art/renders/Amaterasu/Unity/H2.png) |
| Amaterasu | [DE_Amaterasu_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Amaterasu/Motion/Ultimate) | [Played](../../art/renders/Amaterasu/Unity/Ultimate.png) |
| Amaterasu | [DE_Amaterasu_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Amaterasu/Motion/HitReact) | [Played](../../art/renders/Amaterasu/Unity/HitReact.png) |
| Amaterasu | [DE_Amaterasu_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Amaterasu/Motion/Death) | [Played](../../art/renders/Amaterasu/Unity/Death.png) |
| Amaterasu | [DE_Amaterasu_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Amaterasu/Motion/Victory) | [Played](../../art/renders/Amaterasu/Unity/Victory.png) |
| Amaterasu | [DE_Amaterasu_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Animations/DE_Amaterasu_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Amaterasu/Motion/Channel) | [Played](../../art/renders/Amaterasu/Unity/Channel.png) |
| Inti | [DE_Inti_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Inti/Motion/Idle) | [Played](../../art/renders/Inti/Unity/Idle.png) |
| Inti | [DE_Inti_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Inti/Motion/Run) | [Played](../../art/renders/Inti/Unity/Run.png) |
| Inti | [DE_Inti_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Inti/Motion/BasicAttack) | [Played](../../art/renders/Inti/Unity/BasicAttack.png) |
| Inti | [DE_Inti_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Inti/Motion/H1) | [Played](../../art/renders/Inti/Unity/H1.png) |
| Inti | [DE_Inti_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Inti/Motion/H2) | [Played](../../art/renders/Inti/Unity/H2.png) |
| Inti | [DE_Inti_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Inti/Motion/Ultimate) | [Played](../../art/renders/Inti/Unity/Ultimate.png) |
| Inti | [DE_Inti_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Inti/Motion/HitReact) | [Played](../../art/renders/Inti/Unity/HitReact.png) |
| Inti | [DE_Inti_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Inti/Motion/Death) | [Played](../../art/renders/Inti/Unity/Death.png) |
| Inti | [DE_Inti_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Inti/Motion/Victory) | [Played](../../art/renders/Inti/Unity/Victory.png) |
| Inti | [DE_Inti_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Animations/DE_Inti_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Inti/Motion/Channel) | [Played](../../art/renders/Inti/Unity/Channel.png) |
| Viracocha | [DE_Viracocha_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Viracocha/Motion/Idle) | [Played](../../art/renders/Viracocha/Unity/Idle.png) |
| Viracocha | [DE_Viracocha_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Viracocha/Motion/Run) | [Played](../../art/renders/Viracocha/Unity/Run.png) |
| Viracocha | [DE_Viracocha_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_BasicAttack.anim) | 1.067 | Once | [Frames](../../art/renders/Viracocha/Motion/BasicAttack) | [Played](../../art/renders/Viracocha/Unity/BasicAttack.png) |
| Viracocha | [DE_Viracocha_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Viracocha/Motion/H1) | [Played](../../art/renders/Viracocha/Unity/H1.png) |
| Viracocha | [DE_Viracocha_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Viracocha/Motion/H2) | [Played](../../art/renders/Viracocha/Unity/H2.png) |
| Viracocha | [DE_Viracocha_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Viracocha/Motion/Ultimate) | [Played](../../art/renders/Viracocha/Unity/Ultimate.png) |
| Viracocha | [DE_Viracocha_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Viracocha/Motion/HitReact) | [Played](../../art/renders/Viracocha/Unity/HitReact.png) |
| Viracocha | [DE_Viracocha_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Viracocha/Motion/Death) | [Played](../../art/renders/Viracocha/Unity/Death.png) |
| Viracocha | [DE_Viracocha_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Viracocha/Motion/Victory) | [Played](../../art/renders/Viracocha/Unity/Victory.png) |
| Viracocha | [DE_Viracocha_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Animations/DE_Viracocha_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Viracocha/Motion/Channel) | [Played](../../art/renders/Viracocha/Unity/Channel.png) |
| Supay | [DE_Supay_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Supay/Motion/Idle) | [Played](../../art/renders/Supay/Unity/Idle.png) |
| Supay | [DE_Supay_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Supay/Motion/Run) | [Played](../../art/renders/Supay/Unity/Run.png) |
| Supay | [DE_Supay_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_BasicAttack.anim) | 0.800 | Once | [Frames](../../art/renders/Supay/Motion/BasicAttack) | [Played](../../art/renders/Supay/Unity/BasicAttack.png) |
| Supay | [DE_Supay_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Supay/Motion/H1) | [Played](../../art/renders/Supay/Unity/H1.png) |
| Supay | [DE_Supay_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Supay/Motion/H2) | [Played](../../art/renders/Supay/Unity/H2.png) |
| Supay | [DE_Supay_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Supay/Motion/Ultimate) | [Played](../../art/renders/Supay/Unity/Ultimate.png) |
| Supay | [DE_Supay_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Supay/Motion/HitReact) | [Played](../../art/renders/Supay/Unity/HitReact.png) |
| Supay | [DE_Supay_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Supay/Motion/Death) | [Played](../../art/renders/Supay/Unity/Death.png) |
| Supay | [DE_Supay_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Supay/Motion/Victory) | [Played](../../art/renders/Supay/Unity/Victory.png) |
| Supay | [DE_Supay_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Animations/DE_Supay_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Supay/Motion/Channel) | [Played](../../art/renders/Supay/Unity/Channel.png) |
| Pachamama | [DE_Pachamama_Anim_Idle.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Idle.anim) | 2.400 | Loop | [Frames](../../art/renders/Pachamama/Motion/Idle) | [Played](../../art/renders/Pachamama/Unity/Idle.png) |
| Pachamama | [DE_Pachamama_Anim_Run.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Run.anim) | 0.600 | Loop | [Frames](../../art/renders/Pachamama/Motion/Run) | [Played](../../art/renders/Pachamama/Unity/Run.png) |
| Pachamama | [DE_Pachamama_Anim_BasicAttack.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_BasicAttack.anim) | 0.900 | Once | [Frames](../../art/renders/Pachamama/Motion/BasicAttack) | [Played](../../art/renders/Pachamama/Unity/BasicAttack.png) |
| Pachamama | [DE_Pachamama_Anim_H1.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_H1.anim) | 1.100 | Once | [Frames](../../art/renders/Pachamama/Motion/H1) | [Played](../../art/renders/Pachamama/Unity/H1.png) |
| Pachamama | [DE_Pachamama_Anim_H2.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_H2.anim) | 1.333 | Once | [Frames](../../art/renders/Pachamama/Motion/H2) | [Played](../../art/renders/Pachamama/Unity/H2.png) |
| Pachamama | [DE_Pachamama_Anim_Ultimate.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Ultimate.anim) | 1.867 | Once | [Frames](../../art/renders/Pachamama/Motion/Ultimate) | [Played](../../art/renders/Pachamama/Unity/Ultimate.png) |
| Pachamama | [DE_Pachamama_Anim_HitReact.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_HitReact.anim) | 0.567 | Once | [Frames](../../art/renders/Pachamama/Motion/HitReact) | [Played](../../art/renders/Pachamama/Unity/HitReact.png) |
| Pachamama | [DE_Pachamama_Anim_Death.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Death.anim) | 1.667 | Once | [Frames](../../art/renders/Pachamama/Motion/Death) | [Played](../../art/renders/Pachamama/Unity/Death.png) |
| Pachamama | [DE_Pachamama_Anim_Victory.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Victory.anim) | 2.600 | Once | [Frames](../../art/renders/Pachamama/Motion/Victory) | [Played](../../art/renders/Pachamama/Unity/Victory.png) |
| Pachamama | [DE_Pachamama_Anim_Channel.anim](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Animations/DE_Pachamama_Anim_Channel.anim) | 1.600 | Loop | [Frames](../../art/renders/Pachamama/Motion/Channel) | [Played](../../art/renders/Pachamama/Unity/Channel.png) |

## Ability previews and icons

All 64 shapes and warning times in [AbilityPreviews.json](../../client/Divine%20Eclipse/Assets/Editor/Art/AbilityPreviews.json) are configurable art previews. Line and Sweep show range. Area and Ultimate show radius. Guard uses a decorative 1.05 m halo. No effect requires a character. Each icon is a 256 px sprite, also checked at [64 px](../../art/renders/UI/Readability64.png). Cap is the sum of per-emitter particle limits. Each seal is a 128 px mask.

| Champion | Slot | Ability | Preview | Meters | Warning (s) | Cap | Standalone prefab | Sprite | Seal | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | Basic | Divine Spark | Line | 8 | 0.19 | 12 | [DE_VFX_Zeus_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_VFX_Zeus_Basic.prefab) | [DE_Icon_Zeus_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Basic.png) | [DE_Zeus_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.png) · [DE_Zeus_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Zeus_Basic.json) |
| Zeus | H1 | Chain Lightning | Line | 12 | 0.38 | 15 | [DE_VFX_Zeus_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_VFX_Zeus_H1.prefab) | [DE_Icon_Zeus_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H1.png) | [DE_Zeus_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.png) · [DE_Zeus_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Zeus_H1.json) |
| Zeus | H2 | Electric Field | Area | 3 | 0.45 | 17 | [DE_VFX_Zeus_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_VFX_Zeus_H2.prefab) | [DE_Icon_Zeus_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H2.png) | [DE_Zeus_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.png) · [DE_Zeus_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Zeus_H2.json) |
| Zeus | Ultimate | Fury of Olympus | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Zeus_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_VFX_Zeus_Ultimate.prefab) | [DE_Icon_Zeus_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Ultimate.png) | [DE_Zeus_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.png) · [DE_Zeus_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Zeus_Ultimate.json) |
| Poseidon | Basic | Trident Strike | Sweep | 2.5 | 0.19 | 11 | [DE_VFX_Poseidon_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_VFX_Poseidon_Basic.prefab) | [DE_Icon_Poseidon_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_Basic.png) | [DE_Poseidon_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Basic_Seal.png) · [DE_Poseidon_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Poseidon_Basic.json) |
| Poseidon | H1 | Sea Barrier | Guard | 1.05 | 0.38 | 15 | [DE_VFX_Poseidon_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_VFX_Poseidon_H1.prefab) | [DE_Icon_Poseidon_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_H1.png) | [DE_Poseidon_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H1_Seal.png) · [DE_Poseidon_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Poseidon_H1.json) |
| Poseidon | H2 | Impact Wave | Area | 3 | 0.45 | 17 | [DE_VFX_Poseidon_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_VFX_Poseidon_H2.prefab) | [DE_Icon_Poseidon_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_H2.png) | [DE_Poseidon_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H2_Seal.png) · [DE_Poseidon_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Poseidon_H2.json) |
| Poseidon | Ultimate | Wrath of the Ocean | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Poseidon_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_VFX_Poseidon_Ultimate.prefab) | [DE_Icon_Poseidon_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_Ultimate.png) | [DE_Poseidon_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Ultimate_Seal.png) · [DE_Poseidon_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Poseidon_Ultimate.json) |
| Ares | Basic | War Slash | Sweep | 2.5 | 0.19 | 11 | [DE_VFX_Ares_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_VFX_Ares_Basic.prefab) | [DE_Icon_Ares_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_Basic.png) | [DE_Ares_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Basic_Seal.png) · [DE_Ares_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ares_Basic.json) |
| Ares | H1 | Martial Charge | Line | 12 | 0.38 | 15 | [DE_VFX_Ares_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_VFX_Ares_H1.prefab) | [DE_Icon_Ares_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_H1.png) | [DE_Ares_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H1_Seal.png) · [DE_Ares_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ares_H1.json) |
| Ares | H2 | Devastating Strike | Area | 3 | 0.45 | 17 | [DE_VFX_Ares_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_VFX_Ares_H2.prefab) | [DE_Icon_Ares_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_H2.png) | [DE_Ares_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H2_Seal.png) · [DE_Ares_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ares_H2.json) |
| Ares | Ultimate | Spartan Fury | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Ares_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_VFX_Ares_Ultimate.prefab) | [DE_Icon_Ares_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_Ultimate.png) | [DE_Ares_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Ultimate_Seal.png) · [DE_Ares_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ares_Ultimate.json) |
| Athena | Basic | Spear of Wisdom | Line | 7 | 0.19 | 11 | [DE_VFX_Athena_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_VFX_Athena_Basic.prefab) | [DE_Icon_Athena_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_Basic.png) | [DE_Athena_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Basic_Seal.png) · [DE_Athena_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Athena_Basic.json) |
| Athena | H1 | Aegis Shield | Guard | 1.05 | 0.38 | 14 | [DE_VFX_Athena_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_VFX_Athena_H1.prefab) | [DE_Icon_Athena_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_H1.png) | [DE_Athena_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H1_Seal.png) · [DE_Athena_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Athena_H1.json) |
| Athena | H2 | Tactical Inspiration | Area | 3 | 0.45 | 16 | [DE_VFX_Athena_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_VFX_Athena_H2.prefab) | [DE_Icon_Athena_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_H2.png) | [DE_Athena_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H2_Seal.png) · [DE_Athena_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Athena_H2.json) |
| Athena | Ultimate | Protection of Olympus | Ultimate | 5 | 0.64 | 20 | [DE_VFX_Athena_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_VFX_Athena_Ultimate.prefab) | [DE_Icon_Athena_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_Ultimate.png) | [DE_Athena_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Ultimate_Seal.png) · [DE_Athena_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Athena_Ultimate.json) |
| Ra | Basic | Solar Ray | Line | 8 | 0.19 | 13 | [DE_VFX_Ra_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_VFX_Ra_Basic.prefab) | [DE_Icon_Ra_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Basic.png) | [DE_Ra_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.png) · [DE_Ra_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ra_Basic.json) |
| Ra | H1 | Solar Sphere | Line | 12 | 0.38 | 16 | [DE_VFX_Ra_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_VFX_Ra_H1.prefab) | [DE_Icon_Ra_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H1.png) | [DE_Ra_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.png) · [DE_Ra_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ra_H1.json) |
| Ra | H2 | Blinding Flash | Area | 3 | 0.45 | 18 | [DE_VFX_Ra_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_VFX_Ra_H2.prefab) | [DE_Icon_Ra_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H2.png) | [DE_Ra_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.png) · [DE_Ra_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ra_H2.json) |
| Ra | Ultimate | Crown of the Sun | Ultimate | 5 | 0.64 | 22 | [DE_VFX_Ra_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_VFX_Ra_Ultimate.prefab) | [DE_Icon_Ra_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Ultimate.png) | [DE_Ra_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.png) · [DE_Ra_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Ra_Ultimate.json) |
| Horus | Basic | Celestial Strike | Sweep | 2.5 | 0.19 | 12 | [DE_VFX_Horus_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_VFX_Horus_Basic.prefab) | [DE_Icon_Horus_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_Basic.png) | [DE_Horus_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Basic_Seal.png) · [DE_Horus_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Horus_Basic.json) |
| Horus | H1 | Protective Wings | Guard | 1.05 | 0.38 | 16 | [DE_VFX_Horus_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_VFX_Horus_H1.prefab) | [DE_Icon_Horus_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_H1.png) | [DE_Horus_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H1_Seal.png) · [DE_Horus_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Horus_H1.json) |
| Horus | H2 | Falcon’s Descent | Area | 3 | 0.45 | 18 | [DE_VFX_Horus_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_VFX_Horus_H2.prefab) | [DE_Icon_Horus_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_H2.png) | [DE_Horus_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H2_Seal.png) · [DE_Horus_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Horus_H2.json) |
| Horus | Ultimate | Guardian of the Sky | Ultimate | 5 | 0.64 | 22 | [DE_VFX_Horus_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_VFX_Horus_Ultimate.prefab) | [DE_Icon_Horus_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_Ultimate.png) | [DE_Horus_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Ultimate_Seal.png) · [DE_Horus_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Horus_Ultimate.json) |
| Neith | Basic | Divine Arrow | Line | 2.5 | 0.19 | 12 | [DE_VFX_Neith_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_VFX_Neith_Basic.prefab) | [DE_Icon_Neith_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_Basic.png) | [DE_Neith_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Basic_Seal.png) · [DE_Neith_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Neith_Basic.json) |
| Neith | H1 | Trap of Destiny | Area | 3 | 0.38 | 14 | [DE_VFX_Neith_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_VFX_Neith_H1.prefab) | [DE_Icon_Neith_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_H1.png) | [DE_Neith_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H1_Seal.png) · [DE_Neith_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Neith_H1.json) |
| Neith | H2 | Precision Shot | Line | 12 | 0.45 | 18 | [DE_VFX_Neith_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_VFX_Neith_H2.prefab) | [DE_Icon_Neith_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_H2.png) | [DE_Neith_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H2_Seal.png) · [DE_Neith_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Neith_H2.json) |
| Neith | Ultimate | Threads of Fate | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Neith_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_VFX_Neith_Ultimate.prefab) | [DE_Icon_Neith_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_Ultimate.png) | [DE_Neith_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Ultimate_Seal.png) · [DE_Neith_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Neith_Ultimate.json) |
| Anubis | Basic | Funerary Projectile | Line | 7 | 0.19 | 13 | [DE_VFX_Anubis_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_VFX_Anubis_Basic.prefab) | [DE_Icon_Anubis_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_Basic.png) | [DE_Anubis_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Basic_Seal.png) · [DE_Anubis_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Anubis_Basic.json) |
| Anubis | H1 | Seal of the Underworld | Area | 3 | 0.38 | 15 | [DE_VFX_Anubis_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_VFX_Anubis_H1.prefab) | [DE_Icon_Anubis_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_H1.png) | [DE_Anubis_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H1_Seal.png) · [DE_Anubis_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Anubis_H1.json) |
| Anubis | H2 | Spirit Drain | Line | 12 | 0.45 | 19 | [DE_VFX_Anubis_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_VFX_Anubis_H2.prefab) | [DE_Icon_Anubis_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_H2.png) | [DE_Anubis_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H2_Seal.png) · [DE_Anubis_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Anubis_H2.json) |
| Anubis | Ultimate | Judgment of Souls | Ultimate | 5 | 0.64 | 22 | [DE_VFX_Anubis_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_VFX_Anubis_Ultimate.prefab) | [DE_Icon_Anubis_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_Ultimate.png) | [DE_Anubis_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Ultimate_Seal.png) · [DE_Anubis_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Anubis_Ultimate.json) |
| Tsukuyomi | Basic | Lunar Fragment | Line | 8 | 0.19 | 12 | [DE_VFX_Tsukuyomi_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_VFX_Tsukuyomi_Basic.prefab) | [DE_Icon_Tsukuyomi_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_Basic.png) | [DE_Tsukuyomi_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Basic_Seal.png) · [DE_Tsukuyomi_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Tsukuyomi_Basic.json) |
| Tsukuyomi | H1 | Night Mirage | Area | 3 | 0.38 | 14 | [DE_VFX_Tsukuyomi_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_VFX_Tsukuyomi_H1.prefab) | [DE_Icon_Tsukuyomi_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_H1.png) | [DE_Tsukuyomi_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H1_Seal.png) · [DE_Tsukuyomi_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Tsukuyomi_H1.json) |
| Tsukuyomi | H2 | Lunar Eclipse | Area | 3 | 0.45 | 17 | [DE_VFX_Tsukuyomi_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_VFX_Tsukuyomi_H2.prefab) | [DE_Icon_Tsukuyomi_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_H2.png) | [DE_Tsukuyomi_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H2_Seal.png) · [DE_Tsukuyomi_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Tsukuyomi_H2.json) |
| Tsukuyomi | Ultimate | Eternal Night | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Tsukuyomi_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_VFX_Tsukuyomi_Ultimate.prefab) | [DE_Icon_Tsukuyomi_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_Ultimate.png) | [DE_Tsukuyomi_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Ultimate_Seal.png) · [DE_Tsukuyomi_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Tsukuyomi_Ultimate.json) |
| Raijin | Basic | Thunderous Strike | Sweep | 2.5 | 0.19 | 11 | [DE_VFX_Raijin_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_VFX_Raijin_Basic.prefab) | [DE_Icon_Raijin_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_Basic.png) | [DE_Raijin_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Basic_Seal.png) · [DE_Raijin_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Raijin_Basic.json) |
| Raijin | H1 | Resonant Drum | Area | 3 | 0.38 | 14 | [DE_VFX_Raijin_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_VFX_Raijin_H1.prefab) | [DE_Icon_Raijin_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_H1.png) | [DE_Raijin_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H1_Seal.png) · [DE_Raijin_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Raijin_H1.json) |
| Raijin | H2 | Electric Armor | Guard | 1.05 | 0.45 | 18 | [DE_VFX_Raijin_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_VFX_Raijin_H2.prefab) | [DE_Icon_Raijin_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_H2.png) | [DE_Raijin_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H2_Seal.png) · [DE_Raijin_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Raijin_H2.json) |
| Raijin | Ultimate | Storm of the Heavens | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Raijin_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_VFX_Raijin_Ultimate.prefab) | [DE_Icon_Raijin_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_Ultimate.png) | [DE_Raijin_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Ultimate_Seal.png) · [DE_Raijin_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Raijin_Ultimate.json) |
| Susanoo | Basic | Wind Slash | Sweep | 2.5 | 0.19 | 10 | [DE_VFX_Susanoo_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_VFX_Susanoo_Basic.prefab) | [DE_Icon_Susanoo_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_Basic.png) | [DE_Susanoo_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Basic_Seal.png) · [DE_Susanoo_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Susanoo_Basic.json) |
| Susanoo | H1 | Storm Step | Line | 12 | 0.38 | 14 | [DE_VFX_Susanoo_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_VFX_Susanoo_H1.prefab) | [DE_Icon_Susanoo_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_H1.png) | [DE_Susanoo_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H1_Seal.png) · [DE_Susanoo_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Susanoo_H1.json) |
| Susanoo | H2 | Cyclonic Slash | Area | 3 | 0.45 | 16 | [DE_VFX_Susanoo_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_VFX_Susanoo_H2.prefab) | [DE_Icon_Susanoo_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_H2.png) | [DE_Susanoo_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H2_Seal.png) · [DE_Susanoo_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Susanoo_H2.json) |
| Susanoo | Ultimate | Divine Tempest | Ultimate | 5 | 0.64 | 20 | [DE_VFX_Susanoo_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_VFX_Susanoo_Ultimate.prefab) | [DE_Icon_Susanoo_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_Ultimate.png) | [DE_Susanoo_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Ultimate_Seal.png) · [DE_Susanoo_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Susanoo_Ultimate.json) |
| Amaterasu | Basic | Radiant Light | Line | 7 | 0.19 | 12 | [DE_VFX_Amaterasu_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_VFX_Amaterasu_Basic.prefab) | [DE_Icon_Amaterasu_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Basic.png) | [DE_Amaterasu_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.png) · [DE_Amaterasu_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Amaterasu_Basic.json) |
| Amaterasu | H1 | Solar Blessing | Guard | 1.05 | 0.38 | 15 | [DE_VFX_Amaterasu_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_VFX_Amaterasu_H1.prefab) | [DE_Icon_Amaterasu_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H1.png) | [DE_Amaterasu_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.png) · [DE_Amaterasu_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Amaterasu_H1.json) |
| Amaterasu | H2 | Sacred Mirror | Guard | 1.05 | 0.45 | 18 | [DE_VFX_Amaterasu_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_VFX_Amaterasu_H2.prefab) | [DE_Icon_Amaterasu_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H2.png) | [DE_Amaterasu_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.png) · [DE_Amaterasu_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Amaterasu_H2.json) |
| Amaterasu | Ultimate | Celestial Dawn | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Amaterasu_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_VFX_Amaterasu_Ultimate.prefab) | [DE_Icon_Amaterasu_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Ultimate.png) | [DE_Amaterasu_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.png) · [DE_Amaterasu_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Amaterasu_Ultimate.json) |
| Inti | Basic | Flame of the Intihuatana | Line | 8 | 0.19 | 11 | [DE_VFX_Inti_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_VFX_Inti_Basic.prefab) | [DE_Icon_Inti_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Basic.png) | [DE_Inti_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.png) · [DE_Inti_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Inti_Basic.json) |
| Inti | H1 | Solar Explosion | Area | 3 | 0.38 | 13 | [DE_VFX_Inti_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_VFX_Inti_H1.prefab) | [DE_Icon_Inti_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H1.png) | [DE_Inti_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.png) · [DE_Inti_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Inti_H1.json) |
| Inti | H2 | Circle of Light | Area | 3 | 0.45 | 16 | [DE_VFX_Inti_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_VFX_Inti_H2.prefab) | [DE_Icon_Inti_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H2.png) | [DE_Inti_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.png) · [DE_Inti_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Inti_H2.json) |
| Inti | Ultimate | Fury of the Sun | Ultimate | 5 | 0.64 | 20 | [DE_VFX_Inti_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_VFX_Inti_Ultimate.prefab) | [DE_Icon_Inti_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Ultimate.png) | [DE_Inti_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.png) · [DE_Inti_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Inti_Ultimate.json) |
| Viracocha | Basic | Scepter of Creation | Sweep | 2.5 | 0.19 | 10 | [DE_VFX_Viracocha_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_VFX_Viracocha_Basic.prefab) | [DE_Icon_Viracocha_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_Basic.png) | [DE_Viracocha_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Basic_Seal.png) · [DE_Viracocha_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Viracocha_Basic.json) |
| Viracocha | H1 | Ancestral Wall | Guard | 1.05 | 0.38 | 14 | [DE_VFX_Viracocha_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_VFX_Viracocha_H1.prefab) | [DE_Icon_Viracocha_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_H1.png) | [DE_Viracocha_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H1_Seal.png) · [DE_Viracocha_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Viracocha_H1.json) |
| Viracocha | H2 | Primordial Impact | Area | 3 | 0.45 | 16 | [DE_VFX_Viracocha_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_VFX_Viracocha_H2.prefab) | [DE_Icon_Viracocha_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_H2.png) | [DE_Viracocha_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H2_Seal.png) · [DE_Viracocha_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Viracocha_H2.json) |
| Viracocha | Ultimate | Genesis of the World | Ultimate | 5 | 0.64 | 20 | [DE_VFX_Viracocha_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_VFX_Viracocha_Ultimate.prefab) | [DE_Icon_Viracocha_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_Ultimate.png) | [DE_Viracocha_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Ultimate_Seal.png) · [DE_Viracocha_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Viracocha_Ultimate.json) |
| Supay | Basic | Claw of Ukhu Pacha | Sweep | 2.5 | 0.19 | 10 | [DE_VFX_Supay_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_VFX_Supay_Basic.prefab) | [DE_Icon_Supay_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_Basic.png) | [DE_Supay_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Basic_Seal.png) · [DE_Supay_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Supay_Basic.json) |
| Supay | H1 | Shadow Step | Line | 12 | 0.38 | 14 | [DE_VFX_Supay_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_VFX_Supay_H1.prefab) | [DE_Icon_Supay_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_H1.png) | [DE_Supay_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H1_Seal.png) · [DE_Supay_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Supay_H1.json) |
| Supay | H2 | Mark of the Underworld | Area | 3 | 0.45 | 16 | [DE_VFX_Supay_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_VFX_Supay_H2.prefab) | [DE_Icon_Supay_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_H2.png) | [DE_Supay_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H2_Seal.png) · [DE_Supay_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Supay_H2.json) |
| Supay | Ultimate | Descent into Ukhu Pacha | Ultimate | 5 | 0.64 | 20 | [DE_VFX_Supay_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_VFX_Supay_Ultimate.prefab) | [DE_Icon_Supay_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_Ultimate.png) | [DE_Supay_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Ultimate_Seal.png) · [DE_Supay_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Supay_Ultimate.json) |
| Pachamama | Basic | Earth Fragment | Line | 7 | 0.19 | 12 | [DE_VFX_Pachamama_Basic.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_VFX_Pachamama_Basic.prefab) | [DE_Icon_Pachamama_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_Basic.png) | [DE_Pachamama_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Basic_Seal.png) · [DE_Pachamama_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Basic_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Pachamama_Basic.json) |
| Pachamama | H1 | Ancestral Roots | Area | 3 | 0.38 | 14 | [DE_VFX_Pachamama_H1.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_VFX_Pachamama_H1.prefab) | [DE_Icon_Pachamama_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_H1.png) | [DE_Pachamama_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H1_Seal.png) · [DE_Pachamama_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H1_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Pachamama_H1.json) |
| Pachamama | H2 | Blessing of the Earth | Area | 3 | 0.45 | 17 | [DE_VFX_Pachamama_H2.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_VFX_Pachamama_H2.prefab) | [DE_Icon_Pachamama_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_H2.png) | [DE_Pachamama_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H2_Seal.png) · [DE_Pachamama_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H2_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Pachamama_H2.json) |
| Pachamama | Ultimate | Rebirth of Nature | Ultimate | 5 | 0.64 | 21 | [DE_VFX_Pachamama_Ultimate.prefab](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_VFX_Pachamama_Ultimate.prefab) | [DE_Icon_Pachamama_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_Ultimate.png) | [DE_Pachamama_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Ultimate_Seal.png) · [DE_Pachamama_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Ultimate_Seal.mat) | [Checked](../../art/evidence/VFX/DE_VFX_Pachamama_Ultimate.json) |

### Shared and signature marks

One 256 px texture per material. All use [DE_Additive.shader](../../client/Divine%20Eclipse/Assets/Art/VFX/DE_Additive.shader).

| Mask | Material | Status |
| --- | --- | --- |
| [DE_Anubis_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Field.png) | [DE_Anubis_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Field.mat) | Rendered |
| [DE_Horus_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Field.png) | [DE_Horus_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Field.mat) | Rendered |
| [DE_Egyptian_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.png) | [DE_Egyptian_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.mat) | Rendered |
| [DE_Egyptian_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.png) | [DE_Egyptian_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.mat) | Rendered |
| [DE_Egyptian_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.png) | [DE_Egyptian_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.mat) | Rendered |
| [DE_Egyptian_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.png) | [DE_Egyptian_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.mat) | Rendered |
| [DE_Egyptian_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.png) | [DE_Egyptian_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.mat) | Rendered |
| [DE_Egyptian_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Sweep.png) | [DE_Egyptian_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Sweep.mat) | Rendered |
| [DE_Neith_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Field.png) | [DE_Neith_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Field.mat) | Rendered |
| [DE_Ares_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Field.png) | [DE_Ares_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Field.mat) | Rendered |
| [DE_Athena_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Field.png) | [DE_Athena_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Field.mat) | Rendered |
| [DE_Greek_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.png) | [DE_Greek_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.mat) | Rendered |
| [DE_Greek_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.png) | [DE_Greek_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.mat) | Rendered |
| [DE_Greek_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.png) | [DE_Greek_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.mat) | Rendered |
| [DE_Greek_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.png) | [DE_Greek_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.mat) | Rendered |
| [DE_Greek_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.png) | [DE_Greek_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.mat) | Rendered |
| [DE_Greek_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Sweep.png) | [DE_Greek_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Sweep.mat) | Rendered |
| [DE_Poseidon_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Field.png) | [DE_Poseidon_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Field.mat) | Rendered |
| [DE_Inca_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.png) | [DE_Inca_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.mat) | Rendered |
| [DE_Inca_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.png) | [DE_Inca_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.mat) | Rendered |
| [DE_Inca_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.png) | [DE_Inca_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.mat) | Rendered |
| [DE_Inca_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.png) | [DE_Inca_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.mat) | Rendered |
| [DE_Inca_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.png) | [DE_Inca_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.mat) | Rendered |
| [DE_Inca_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Sweep.png) | [DE_Inca_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Sweep.mat) | Rendered |
| [DE_Pachamama_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Field.png) | [DE_Pachamama_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Field.mat) | Rendered |
| [DE_Supay_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Field.png) | [DE_Supay_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Field.mat) | Rendered |
| [DE_Viracocha_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Field.png) | [DE_Viracocha_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Field.mat) | Rendered |
| [DE_Japanese_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.png) | [DE_Japanese_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.mat) | Rendered |
| [DE_Japanese_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.png) | [DE_Japanese_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.mat) | Rendered |
| [DE_Japanese_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.png) | [DE_Japanese_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.mat) | Rendered |
| [DE_Japanese_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.png) | [DE_Japanese_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.mat) | Rendered |
| [DE_Japanese_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.png) | [DE_Japanese_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.mat) | Rendered |
| [DE_Japanese_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Sweep.png) | [DE_Japanese_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Sweep.mat) | Rendered |
| [DE_Raijin_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Field.png) | [DE_Raijin_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Field.mat) | Rendered |
| [DE_Susanoo_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Field.png) | [DE_Susanoo_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Field.mat) | Rendered |
| [DE_Tsukuyomi_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Field.png) | [DE_Tsukuyomi_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Field.mat) | Rendered |

## Arena

Editable [Arena.blend](../../art/blender/source/Arena.blend) · [Arena_MVP.unity](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) · [Import map](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaKit.json) · [Scene measurements](../../art/evidence/Arena.json). Triangles describe one module. Repeat placements share the same source. Paving and color atlases are 1,024 px. The linear finish mask is 128 px. Its red and alpha channels set metallic response and smoothness. Wind and warning masks are 512 px. The sky is 2,048 × 1,024 px.

| Realm | Texture | Material | Status |
| --- | --- | --- | --- |
| Greek | [DE_Greek_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Atlas.png) · [DE_Greek_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Caution.png) · [DE_Greek_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Paving.png) | [DE_Greek_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Caution.mat) · [DE_Greek_Discharge.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Discharge.mat) · [DE_Greek_Fork.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Fork.mat) · [DE_Greek_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Inlay.mat) · [DE_Greek_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Patina.mat) · [DE_Greek_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Paving.mat) · [DE_Greek_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Weave.mat) | Imported |
| Egyptian | [DE_Egyptian_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Atlas.png) · [DE_Egyptian_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Caution.png) · [DE_Egyptian_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Paving.png) | [DE_Egyptian_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Caution.mat) · [DE_Egyptian_Drift.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Drift.mat) · [DE_Egyptian_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Inlay.mat) · [DE_Egyptian_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Patina.mat) · [DE_Egyptian_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Paving.mat) · [DE_Egyptian_Sirocco.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Sirocco.mat) · [DE_Egyptian_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Weave.mat) | Imported |
| Japanese | [DE_Japanese_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Atlas.png) · [DE_Japanese_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Caution.png) · [DE_Japanese_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Paving.png) | [DE_Japanese_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Caution.mat) · [DE_Japanese_Drift.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Drift.mat) · [DE_Japanese_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Inlay.mat) · [DE_Japanese_Mist.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Mist.mat) · [DE_Japanese_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Patina.mat) · [DE_Japanese_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Paving.mat) · [DE_Japanese_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Weave.mat) | Imported |
| Inca | [DE_Inca_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Atlas.png) · [DE_Inca_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Caution.png) · [DE_Inca_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Paving.png) | [DE_Inca_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Caution.mat) · [DE_Inca_Debris.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Debris.mat) · [DE_Inca_Dust.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Dust.mat) · [DE_Inca_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Inlay.mat) · [DE_Inca_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Patina.mat) · [DE_Inca_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Paving.mat) · [DE_Inca_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Weave.mat) | Imported |
| Eclipse | [DE_Eclipse_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Atlas.png) · [DE_Eclipse_Corona.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Corona.png) · [DE_Eclipse_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Paving.png) · [DE_Eclipse_Surface.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Surface.png) · [DE_Eclipse_Wind.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Wind.png) | [DE_Eclipse_Boundary.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Boundary.mat) · [DE_Eclipse_Claim.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Claim.mat) · [DE_Eclipse_Corona.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Corona.mat) · [DE_Eclipse_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Inlay.mat) · [DE_Eclipse_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Patina.mat) · [DE_Eclipse_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Paving.mat) · [DE_Eclipse_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Weave.mat) | Imported |

| Kit part | Role | Count | Triangles | Materials | Model | Prefab | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DE_Eclipse_Ground | Floor | 16 | 2 | 1 | [DE_Eclipse_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Ground.fbx) | [DE_Eclipse_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Ground.prefab) | Built |
| DE_Eclipse_Way | Low | 16 | 468 | 1 | [DE_Eclipse_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Way.fbx) | [DE_Eclipse_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Way.prefab) | Built |
| DE_Eclipse_Sanctuary | Low | 1 | 2416 | 1 | [DE_Eclipse_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Sanctuary.fbx) | [DE_Eclipse_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Sanctuary.prefab) | Built |
| DE_Eclipse_Relic | Relic | 1 | 2228 | 2 | [DE_Eclipse_Relic.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Relic.fbx) | [DE_Eclipse_Relic.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Relic.prefab) | Built |
| DE_Eclipse_Seat | Low | 4 | 420 | 1 | [DE_Eclipse_Seat.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Seat.fbx) | [DE_Eclipse_Seat.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Seat.prefab) | Built |
| DE_Eclipse_Spire | Detail | 8 | 360 | 1 | [DE_Eclipse_Spire.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Spire.fbx) | [DE_Eclipse_Spire.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Spire.prefab) | Built |
| DE_Eclipse_Gold10G | Pickup | 8 | 1520 | 2 | [DE_Eclipse_Gold10G.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Gold10G.fbx) | [DE_Eclipse_Gold10G.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Gold10G.prefab) | Built |
| DE_Eclipse_DroppedGold | Pickup | 1 | 1440 | 2 | [DE_Eclipse_DroppedGold.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_DroppedGold.fbx) | [DE_Eclipse_DroppedGold.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_DroppedGold.prefab) | Built |
| DE_Eclipse_LostRelic | Pickup | 1 | 594 | 2 | [DE_Eclipse_LostRelic.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_LostRelic.fbx) | [DE_Eclipse_LostRelic.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_LostRelic.prefab) | Built |
| DE_Eclipse_Guardian | Pickup | 1 | 932 | 2 | [DE_Eclipse_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Guardian.fbx) | [DE_Eclipse_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Guardian.prefab) | Built |
| DE_Eclipse_StartingCache | Pickup | 4 | 494 | 2 | [DE_Eclipse_StartingCache.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_StartingCache.fbx) | [DE_Eclipse_StartingCache.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_StartingCache.prefab) | Built |
| DE_Greek_Ground | Floor | 28 | 2 | 1 | [DE_Greek_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Ground.fbx) | [DE_Greek_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Ground.prefab) | Built |
| DE_Greek_Way | Low | 16 | 488 | 1 | [DE_Greek_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Way.fbx) | [DE_Greek_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Way.prefab) | Built |
| DE_Greek_Explorer | Pickup | 1 | 452 | 2 | [DE_Greek_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Explorer.fbx) | [DE_Greek_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Explorer.prefab) | Built |
| DE_Greek_CornerR | Floor | 4 | 1 | 1 | [DE_Greek_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerR.fbx) | [DE_Greek_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_CornerR.prefab) | Built |
| DE_Greek_CornerL | Floor | 4 | 1 | 1 | [DE_Greek_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerL.fbx) | [DE_Greek_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_CornerL.prefab) | Built |
| DE_Greek_Wall | Detail | 19 | 336 | 1 | [DE_Greek_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Wall.fbx) | [DE_Greek_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Wall.prefab) | Built |
| DE_Greek_Gate | Detail | 2 | 832 | 1 | [DE_Greek_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Gate.fbx) | [DE_Greek_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Gate.prefab) | Built |
| DE_Greek_Altar | Low | 1 | 1146 | 1 | [DE_Greek_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Altar.fbx) | [DE_Greek_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Altar.prefab) | Built |
| DE_Greek_Sanctuary | Low | 1 | 4004 | 1 | [DE_Greek_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Sanctuary.fbx) | [DE_Greek_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Sanctuary.prefab) | Built |
| DE_Greek_Terrain | Detail | 8 | 936 | 1 | [DE_Greek_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Terrain.fbx) | [DE_Greek_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Terrain.prefab) | Built |
| DE_Greek_Lightning | Detail | 4 | 212 | 1 | [DE_Greek_Lightning.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Lightning.fbx) | [DE_Greek_Lightning.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Lightning.prefab) | Built |
| DE_Greek_Grove | Detail | 8 | 1706 | 1 | [DE_Greek_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Grove.fbx) | [DE_Greek_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Grove.prefab) | Built |
| DE_Greek_Laurel | Detail | 6 | 1386 | 1 | [DE_Greek_Laurel.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Laurel.fbx) | [DE_Greek_Laurel.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Laurel.prefab) | Built |
| DE_Greek_Ruin | Detail | 4 | 1688 | 1 | [DE_Greek_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Ruin.fbx) | [DE_Greek_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Ruin.prefab) | Built |
| DE_Greek_Verge | Detail | 18 | 370 | 1 | [DE_Greek_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Verge.fbx) | [DE_Greek_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Verge.prefab) | Built |
| DE_Japanese_Ground | Floor | 28 | 2 | 1 | [DE_Japanese_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Ground.fbx) | [DE_Japanese_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Ground.prefab) | Built |
| DE_Japanese_Way | Low | 16 | 488 | 1 | [DE_Japanese_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Way.fbx) | [DE_Japanese_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Way.prefab) | Built |
| DE_Japanese_Explorer | Pickup | 1 | 452 | 2 | [DE_Japanese_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Explorer.fbx) | [DE_Japanese_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Explorer.prefab) | Built |
| DE_Japanese_CornerR | Floor | 4 | 1 | 1 | [DE_Japanese_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerR.fbx) | [DE_Japanese_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_CornerR.prefab) | Built |
| DE_Japanese_CornerL | Floor | 4 | 1 | 1 | [DE_Japanese_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerL.fbx) | [DE_Japanese_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_CornerL.prefab) | Built |
| DE_Japanese_Wall | Detail | 19 | 336 | 1 | [DE_Japanese_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Wall.fbx) | [DE_Japanese_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Wall.prefab) | Built |
| DE_Japanese_Gate | Detail | 2 | 640 | 1 | [DE_Japanese_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Gate.fbx) | [DE_Japanese_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Gate.prefab) | Built |
| DE_Japanese_Altar | Low | 1 | 922 | 1 | [DE_Japanese_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Altar.fbx) | [DE_Japanese_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Altar.prefab) | Built |
| DE_Japanese_Sanctuary | Low | 1 | 3316 | 1 | [DE_Japanese_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sanctuary.fbx) | [DE_Japanese_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sanctuary.prefab) | Built |
| DE_Japanese_Terrain | Detail | 8 | 936 | 1 | [DE_Japanese_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Terrain.fbx) | [DE_Japanese_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Terrain.prefab) | Built |
| DE_Japanese_Fog | Detail | 4 | 560 | 1 | [DE_Japanese_Fog.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Fog.fbx) | [DE_Japanese_Fog.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Fog.prefab) | Built |
| DE_Japanese_Grove | Detail | 5 | 1412 | 1 | [DE_Japanese_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Grove.fbx) | [DE_Japanese_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Grove.prefab) | Built |
| DE_Japanese_Pine | Detail | 3 | 1418 | 1 | [DE_Japanese_Pine.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Pine.fbx) | [DE_Japanese_Pine.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Pine.prefab) | Built |
| DE_Japanese_Bamboo | Detail | 6 | 1760 | 1 | [DE_Japanese_Bamboo.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Bamboo.fbx) | [DE_Japanese_Bamboo.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Bamboo.prefab) | Built |
| DE_Japanese_Ruin | Detail | 4 | 1860 | 1 | [DE_Japanese_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Ruin.fbx) | [DE_Japanese_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Ruin.prefab) | Built |
| DE_Japanese_Verge | Detail | 18 | 370 | 1 | [DE_Japanese_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Verge.fbx) | [DE_Japanese_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Verge.prefab) | Built |
| DE_Egyptian_Ground | Floor | 28 | 2 | 1 | [DE_Egyptian_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Ground.fbx) | [DE_Egyptian_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Ground.prefab) | Built |
| DE_Egyptian_Way | Low | 16 | 468 | 1 | [DE_Egyptian_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Way.fbx) | [DE_Egyptian_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Way.prefab) | Built |
| DE_Egyptian_Explorer | Pickup | 1 | 452 | 2 | [DE_Egyptian_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Explorer.fbx) | [DE_Egyptian_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Explorer.prefab) | Built |
| DE_Egyptian_CornerR | Floor | 4 | 1 | 1 | [DE_Egyptian_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerR.fbx) | [DE_Egyptian_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_CornerR.prefab) | Built |
| DE_Egyptian_CornerL | Floor | 4 | 1 | 1 | [DE_Egyptian_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerL.fbx) | [DE_Egyptian_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_CornerL.prefab) | Built |
| DE_Egyptian_Wall | Detail | 19 | 336 | 1 | [DE_Egyptian_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Wall.fbx) | [DE_Egyptian_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Wall.prefab) | Built |
| DE_Egyptian_Gate | Detail | 2 | 1348 | 1 | [DE_Egyptian_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Gate.fbx) | [DE_Egyptian_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Gate.prefab) | Built |
| DE_Egyptian_Altar | Low | 1 | 938 | 1 | [DE_Egyptian_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Altar.fbx) | [DE_Egyptian_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Altar.prefab) | Built |
| DE_Egyptian_Sanctuary | Low | 1 | 4868 | 1 | [DE_Egyptian_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Sanctuary.fbx) | [DE_Egyptian_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Sanctuary.prefab) | Built |
| DE_Egyptian_Terrain | Detail | 8 | 384 | 1 | [DE_Egyptian_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Terrain.fbx) | [DE_Egyptian_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Terrain.prefab) | Built |
| DE_Egyptian_Sandstorm | Detail | 4 | 756 | 1 | [DE_Egyptian_Sandstorm.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Sandstorm.fbx) | [DE_Egyptian_Sandstorm.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Sandstorm.prefab) | Built |
| DE_Egyptian_Grove | Detail | 10 | 1146 | 1 | [DE_Egyptian_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Grove.fbx) | [DE_Egyptian_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Grove.prefab) | Built |
| DE_Egyptian_Obelisk | Detail | 4 | 1024 | 1 | [DE_Egyptian_Obelisk.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Obelisk.fbx) | [DE_Egyptian_Obelisk.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Obelisk.prefab) | Built |
| DE_Egyptian_Ruin | Detail | 4 | 1636 | 1 | [DE_Egyptian_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Ruin.fbx) | [DE_Egyptian_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Ruin.prefab) | Built |
| DE_Egyptian_Verge | Detail | 18 | 370 | 1 | [DE_Egyptian_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Verge.fbx) | [DE_Egyptian_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Verge.prefab) | Built |
| DE_Inca_Ground | Floor | 28 | 2 | 1 | [DE_Inca_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ground.fbx) | [DE_Inca_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ground.prefab) | Built |
| DE_Inca_Way | Low | 16 | 468 | 1 | [DE_Inca_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Way.fbx) | [DE_Inca_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Way.prefab) | Built |
| DE_Inca_Explorer | Pickup | 1 | 452 | 2 | [DE_Inca_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Explorer.fbx) | [DE_Inca_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Explorer.prefab) | Built |
| DE_Inca_CornerR | Floor | 4 | 1 | 1 | [DE_Inca_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerR.fbx) | [DE_Inca_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_CornerR.prefab) | Built |
| DE_Inca_CornerL | Floor | 4 | 1 | 1 | [DE_Inca_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerL.fbx) | [DE_Inca_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_CornerL.prefab) | Built |
| DE_Inca_Wall | Detail | 19 | 336 | 1 | [DE_Inca_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Wall.fbx) | [DE_Inca_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Wall.prefab) | Built |
| DE_Inca_Gate | Detail | 2 | 560 | 1 | [DE_Inca_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Gate.fbx) | [DE_Inca_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Gate.prefab) | Built |
| DE_Inca_Altar | Low | 1 | 930 | 1 | [DE_Inca_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Altar.fbx) | [DE_Inca_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Altar.prefab) | Built |
| DE_Inca_Sanctuary | Low | 1 | 3172 | 1 | [DE_Inca_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Sanctuary.fbx) | [DE_Inca_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Sanctuary.prefab) | Built |
| DE_Inca_Terrain | Detail | 8 | 936 | 1 | [DE_Inca_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Terrain.fbx) | [DE_Inca_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Terrain.prefab) | Built |
| DE_Inca_Landslide | Detail | 2 | 330 | 2 | [DE_Inca_Landslide.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Landslide.fbx) | [DE_Inca_Landslide.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Landslide.prefab) | Built |
| DE_Inca_Grove | Detail | 8 | 1204 | 1 | [DE_Inca_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Grove.fbx) | [DE_Inca_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Grove.prefab) | Built |
| DE_Inca_StoneWall | Detail | 6 | 964 | 1 | [DE_Inca_StoneWall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_StoneWall.fbx) | [DE_Inca_StoneWall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_StoneWall.prefab) | Built |
| DE_Inca_Ruin | Detail | 4 | 1260 | 1 | [DE_Inca_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ruin.fbx) | [DE_Inca_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ruin.prefab) | Built |
| DE_Inca_Verge | Detail | 14 | 370 | 1 | [DE_Inca_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Verge.fbx) | [DE_Inca_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Verge.prefab) | Built |
| DE_Inca_Terrace | Terrace | 2 | 608 | 1 | [DE_Inca_Terrace.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Terrace.fbx) | [DE_Inca_Terrace.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Terrace.prefab) | Built |
| DE_Inca_Ramp | Ramp | 4 | 840 | 1 | [DE_Inca_Ramp.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ramp.fbx) | [DE_Inca_Ramp.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ramp.prefab) | Built |

### Regional dressing

Grove is an olive in Olympus, a cherry tree in the east, a palm in the west and ichu on a rock bank in the south. Greek laurel, Japanese pines, bamboo and torii, Inca terraces and stone walls, Egyptian obelisks and dunes flank open approaches. Terrain, ruins, rocks and low edging use the regional palettes.

| Region | Overhead | Isometric | Altar | Sanctuary | Dressing |
| --- | --- | --- | --- | --- | --- |
| Greek | [TopDown](../../art/renders/Arena/GreekTopDown.png) | [Isometric](../../art/renders/Arena/GreekIsometric.png) | [Altar](../../art/renders/Arena/GreekAltar.png) | [Sanctuary](../../art/renders/Arena/GreekSanctuary.png) | [Garden](../../art/renders/Arena/GreekGarden.png) |
| Egyptian | [TopDown](../../art/renders/Arena/EgyptianTopDown.png) | [Isometric](../../art/renders/Arena/EgyptianIsometric.png) | [Altar](../../art/renders/Arena/EgyptianAltar.png) | [Sanctuary](../../art/renders/Arena/EgyptianSanctuary.png) | [Garden](../../art/renders/Arena/EgyptianGarden.png) |
| Japanese | [TopDown](../../art/renders/Arena/JapaneseTopDown.png) | [Isometric](../../art/renders/Arena/JapaneseIsometric.png) | [Altar](../../art/renders/Arena/JapaneseAltar.png) | [Sanctuary](../../art/renders/Arena/JapaneseSanctuary.png) | [Garden](../../art/renders/Arena/JapaneseGarden.png) |
| Inca | [TopDown](../../art/renders/Arena/IncaTopDown.png) | [Isometric](../../art/renders/Arena/IncaIsometric.png) | [Altar](../../art/renders/Arena/IncaAltar.png) | [Sanctuary](../../art/renders/Arena/IncaSanctuary.png) | [Garden](../../art/renders/Arena/IncaGarden.png) |

Central sanctuary · [Overhead](../../art/renders/Arena/EclipseTopDown.png) · [Isometric](../../art/renders/Arena/EclipseIsometric.png)

### Map checklist

Unity world coordinates in meters, with +Z north and +X east. [Measured pivots and routes](../../art/evidence/NavMeshOpen.json) · [Both landslides active](../../art/evidence/NavMeshClosed.json). The [contract and loot amounts](../07-economy.md) identify the art. No component applies a reward or times a capture. Four placements share one neutral [starting cache](../11-open-items.md#art-integration-questions). Each of the eight Gold pickups represents 10 G. The inactive dropped variant is outside that count. The Guardian marks the Custodian objective.

| Element | X | Y | Z | Use | Check |
| --- | --- | --- | --- | --- | --- |
| Greek Gate | -10.000 | 0 | 20.000 | Access | Path complete |
| Greek Gate 2 | 10.000 | 0 | 20.000 | Access | Path complete |
| Greek Altar | 0 | 0.105 | 31.000 | Altar of Faith · 120 s | Path complete |
| Greek Sanctuary | 0 | 0.105 | 49.000 | Secure loot and Lost Relic | Path complete |
| Greek Explorer | 0 | 0.108 | 24.300 | Discovery and Explorer | Path complete |
| Greek Gold10G | -10.000 | 0.108 | 32.800 | Unsecured 10 G | Path complete |
| Greek Gold10G 2 | 10.850 | 0.108 | 41.000 | Unsecured 10 G | Path complete |
| Greek Lightning | -16.000 | 0 | 35.000 | Event landmark | Path complete |
| Greek Lightning 2 | -32.000 | 0 | 43.000 | Event landmark | Path complete |
| Greek Lightning 3 | 16.000 | 0 | 35.000 | Event landmark | Path complete |
| Greek Lightning 4 | 32.000 | 0 | 43.000 | Event landmark | Path complete |
| Japanese Gate | 20.000 | 0 | 10.000 | Access | Path complete |
| Japanese Gate 2 | 20.000 | 0 | -10.000 | Access | Path complete |
| Japanese Altar | 31.000 | 0.105 | 0 | Altar of Faith · 120 s | Path complete |
| Japanese Sanctuary | 49.000 | 0.105 | 0 | Secure loot and Lost Relic | Path complete |
| Japanese Explorer | 24.300 | 0.108 | 0 | Discovery and Explorer | Path complete |
| Japanese Gold10G | 32.800 | 0.108 | 10.000 | Unsecured 10 G | Path complete |
| Japanese Gold10G 2 | 41.000 | 0.108 | -10.850 | Unsecured 10 G | Path complete |
| Japanese Fog | 35.000 | 0 | 16.000 | Event landmark | Path complete |
| Japanese Fog 2 | 43.000 | 0 | 32.000 | Event landmark | Path complete |
| Japanese Fog 3 | 35.000 | 0 | -16.000 | Event landmark | Path complete |
| Japanese Fog 4 | 43.000 | 0 | -32.000 | Event landmark | Path complete |
| Inca Gate | 10.000 | 0 | -20.000 | Access | Path complete |
| Inca Gate 2 | -10.000 | 0 | -20.000 | Access | Path complete |
| Inca Altar | 0 | 0.105 | -31.000 | Altar of Faith · 120 s | Path complete |
| Inca Sanctuary | 0 | 0.105 | -49.000 | Secure loot and Lost Relic | Path complete |
| Inca Explorer | 0 | 0.108 | -24.300 | Discovery and Explorer | Path complete |
| Inca Gold10G | 10.000 | 0.108 | -32.800 | Unsecured 10 G | Path complete |
| Inca Gold10G 2 | -10.850 | 0.108 | -41.000 | Unsecured 10 G | Path complete |
| Inca Terrace | 16.000 | 0 | -36.000 | Elevated path | Placed |
| Inca Terrace end | 16.000 | 1.500 | -32.500 | Navigation sample | Path complete |
| Inca Terrace end 2 | 16.000 | 1.500 | -39.500 | Navigation sample | Path complete |
| Inca Ramp | 16.000 | 0 | -27.000 | Walkable incline | Placed |
| Inca Ramp 2 | 16.000 | 0 | -45.000 | Walkable incline | Placed |
| Inca Landslide | 16.000 | 1.520 | -36.000 | Inactive, carving box | Placed |
| Inca Terrace 2 | -16.000 | 0 | -36.000 | Elevated path | Placed |
| Inca Terrace end 3 | -16.000 | 1.500 | -32.500 | Navigation sample | Path complete |
| Inca Terrace end 4 | -16.000 | 1.500 | -39.500 | Navigation sample | Path complete |
| Inca Ramp 3 | -16.000 | 0 | -27.000 | Walkable incline | Placed |
| Inca Ramp 4 | -16.000 | 0 | -45.000 | Walkable incline | Placed |
| Inca Landslide 2 | -16.000 | 1.520 | -36.000 | Inactive, carving box | Placed |
| Egyptian Gate | -20.000 | 0 | -10.000 | Access | Path complete |
| Egyptian Gate 2 | -20.000 | 0 | 10.000 | Access | Path complete |
| Egyptian Altar | -31.000 | 0.105 | 0 | Altar of Faith · 120 s | Path complete |
| Egyptian Sanctuary | -49.000 | 0.105 | 0 | Secure loot and Lost Relic | Path complete |
| Egyptian Explorer | -24.300 | 0.108 | 0 | Discovery and Explorer | Path complete |
| Egyptian Gold10G | -32.800 | 0.108 | -10.000 | Unsecured 10 G | Path complete |
| Egyptian Gold10G 2 | -41.000 | 0.108 | 10.850 | Unsecured 10 G | Path complete |
| Egyptian Sandstorm | -35.000 | 0 | -16.000 | Event landmark | Path complete |
| Egyptian Sandstorm 2 | -43.000 | 0 | -32.000 | Event landmark | Path complete |
| Egyptian Sandstorm 3 | -35.000 | 0 | 16.000 | Event landmark | Path complete |
| Egyptian Sandstorm 4 | -43.000 | 0 | 32.000 | Event landmark | Path complete |
| Eclipse Sanctuary | 0 | 0 | 0 | Eclipse Sanctuary | Path complete |
| Eclipse Relic | 0 | 0.232 | 0 | The Final Eclipse · 20 s | Path complete |
| Eclipse Guardian | -12.300 | 0 | -4.100 | Custodian objective | Path complete |
| Eclipse LostRelic | 12.300 | 0 | 4.100 | Carry to a sanctuary | Path complete |
| Eclipse DroppedGold | 13.000 | 0 | -5.500 | Unsecured replacement, inactive | Placed |
| Eclipse StartingCache | 0 | 0.108 | 12.000 | One neutral design, contents undefined | Path complete |
| Eclipse Spawn Greek | 0 | 0.327 | 5.980 | Spawn | Path complete |
| Eclipse StartingCache 2 | 12.000 | 0.108 | 0 | One neutral design, contents undefined | Path complete |
| Eclipse Spawn Japanese | 5.980 | 0.327 | 0 | Spawn | Path complete |
| Eclipse StartingCache 3 | 0 | 0.108 | -12.000 | One neutral design, contents undefined | Path complete |
| Eclipse Spawn Inca | 0 | 0.327 | -5.980 | Spawn | Path complete |
| Eclipse StartingCache 4 | -12.000 | 0.108 | 0 | One neutral design, contents undefined | Path complete |
| Eclipse Spawn Egyptian | -5.980 | 0.327 | 0 | Spawn | Path complete |

### Contract, discovery and loot views

[DE_Eclipse_DroppedGold](../../art/renders/Arena/Objects/DE_Eclipse_DroppedGold.png) · [DE_Eclipse_Gold10G](../../art/renders/Arena/Objects/DE_Eclipse_Gold10G.png) · [DE_Eclipse_Guardian](../../art/renders/Arena/Objects/DE_Eclipse_Guardian.png) · [DE_Eclipse_LostRelic](../../art/renders/Arena/Objects/DE_Eclipse_LostRelic.png) · [DE_Eclipse_Relic](../../art/renders/Arena/Objects/DE_Eclipse_Relic.png) · [DE_Eclipse_StartingCache](../../art/renders/Arena/Objects/DE_Eclipse_StartingCache.png) · [DE_Egyptian_Explorer](../../art/renders/Arena/Objects/DE_Egyptian_Explorer.png) · [DE_Greek_Explorer](../../art/renders/Arena/Objects/DE_Greek_Explorer.png) · [DE_Inca_Explorer](../../art/renders/Arena/Objects/DE_Inca_Explorer.png) · [DE_Japanese_Explorer](../../art/renders/Arena/Objects/DE_Japanese_Explorer.png)

Humanoid [baked navigation data](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Navigation/DE_Eclipse_Walkable.asset) · [bake and path checks](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaNavigation.cs)

### Baked lighting

One real-time directional light, nine baked points and one sky. [Light samples](../../art/evidence/Lighting.json) · [Sky view](../../art/renders/Arena/EclipseSky.png).

| Asset | Use | Setting |
| --- | --- | --- |
| [DE_Eclipse_Dawn.lighting](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.lighting) | Bake settings | 5 texels/m |
| [LightingData.asset](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/LightingData.asset) | Baked scene data | 902 probes |
| [DE_Eclipse_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.asset) | Eclipse volume | Global |
| [DE_Greek_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Greek_Dawn.asset) | Greek volume | 4 m blend |
| [DE_Japanese_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Japanese_Dawn.asset) | Japanese volume | 4 m blend |
| [DE_Inca_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Inca_Dawn.asset) | Inca volume | 4 m blend |
| [DE_Egyptian_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Egyptian_Dawn.asset) | Egyptian volume | 4 m blend |
| [Lightmap-0_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-0_comp_light.exr) | BC6H lightmap | 1024 × 1024 px · 167 receivers |
| [Lightmap-1_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-1_comp_light.exr) | BC6H lightmap | 512 × 512 px · 70 receivers |
| [Lightmap-2_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-2_comp_light.exr) | BC6H lightmap | 512 × 512 px · 77 receivers |
| [Lightmap-3_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-3_comp_light.exr) | BC6H lightmap | 512 × 512 px · 37 receivers |
| [ReflectionProbe-0.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/ReflectionProbe-0.exr) | Baked reflection | 128 px per face |
| [ReflectionProbe-1.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/ReflectionProbe-1.exr) | Baked reflection | 128 px per face |

### Scene displays

Three meshes from [Weather.blend](../../art/blender/source/Weather.blend) are bound directly in Arena_MVP. [Assembly](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaDisplays.cs) · [Preview controls](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) · [Verification](../../client/Divine%20Eclipse/Assets/Editor/Art/PreviewReview.cs) · [Measurements](../../art/evidence/EventPreviews.json).

| Mesh | Purpose | Triangles | Instances |
| --- | --- | --- | --- |
| [DE_Eclipse_Footprint.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Footprint.fbx) | Ground marks, capture and boundary | 2 | 31 |
| [DE_Eclipse_Fork.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Fork.fbx) | Lightning | 228 | 4 |
| [DE_Eclipse_Veil.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Veil.fbx) | Moving atmospheric layers | 960 | 10 |

URP shaders · [DE_Eclipse_Capture.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Capture.shader) · [DE_Eclipse_Drift.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Drift.shader) · [DE_Eclipse_Ring.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Ring.shader) · [DE_Eclipse_Sky.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Sky.shader) · [DE_Eclipse_Weather.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Weather.shader)

| Component | Count | Role |
| --- | --- | --- |
| [EnvironmentalEventVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/EnvironmentalEventVisual.cs) | 4 | Warn, show and clear a regional event. The Inca assembly toggles two carving obstacles. |
| [EclipseRingVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/EclipseRingVisual.cs) | 1 | Depth-aware safe boundary and exterior shade |
| [CaptureAreaVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/CaptureAreaVisual.cs) | 5 | Four regional altars and the central relic. Fill and owner come from the caller. |

### All scene placements

[Full renderer inventory](../../art/evidence/Placements.json) includes FBX, transform, active state, colliders, lightmap, material count, static batching flag and triangle count. The tables below give every renderer pivot in meters. Indices distinguish repeated names. The [map checklist](#map-checklist) also includes empty spawn transforms and route samples. The four original champions occupy the seats for scale. The scene contains no mobs.

<details>
<summary>DE_Eclipse_Arena[0]/North · Greek[0] · 126 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `Paving[0]/DE_Greek_CornerL[0]` | -25.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_Ground[1]` | -15.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_Ground[2]` | -5.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_Ground[3]` | 5.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_Ground[4]` | 15.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_CornerR[5]` | 25.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Greek_CornerL[6]` | -35.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[7]` | -25.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[8]` | -15.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[9]` | -5.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[10]` | 5.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[11]` | 15.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_Ground[12]` | 25.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_CornerR[13]` | 35.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Greek_CornerL[14]` | -45.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[15]` | -35.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[16]` | -25.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[17]` | -15.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[18]` | -5.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[19]` | 5.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[20]` | 15.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[21]` | 25.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_Ground[22]` | 35.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_CornerR[23]` | 45.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Greek_CornerL[24]` | -55.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[25]` | -45.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[26]` | -35.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[27]` | -25.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[28]` | -15.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[29]` | -5.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[30]` | 5.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[31]` | 15.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[32]` | 25.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[33]` | 35.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_Ground[34]` | 45.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Greek_CornerR[35]` | 55.000 | 0 | 55.000 | Shown |
| `Boundary[1]/DE_Greek_Wall[0]` | -55.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[1]` | -45.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[2]` | -35.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[3]` | -25.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[4]` | -15.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[5]` | -5.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[6]` | 5.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[7]` | 15.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[8]` | 25.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[9]` | 35.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[10]` | 45.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[11]` | 55.000 | 0 | 59.500 | Shown |
| `Boundary[1]/DE_Greek_Wall[12]` | 23.920 | 0 | 23.920 | Shown |
| `Boundary[1]/DE_Greek_Wall[13]` | 35.600 | 0 | 35.600 | Shown |
| `Boundary[1]/DE_Greek_Wall[14]` | 42.670 | 0 | 42.670 | Shown |
| `Boundary[1]/DE_Greek_Wall[15]` | 54.300 | 0 | 54.300 | Shown |
| `Boundary[1]/DE_Greek_Wall[16]` | 0 | 0 | 20.000 | Shown |
| `Boundary[1]/DE_Greek_Gate[17]` | -10.000 | 0 | 20.000 | Shown |
| `Boundary[1]/DE_Greek_Wall[18]` | -17.950 | 0 | 20.000 | Shown |
| `Boundary[1]/DE_Greek_Gate[19]` | 10.000 | 0 | 20.000 | Shown |
| `Boundary[1]/DE_Greek_Wall[20]` | 17.950 | 0 | 20.000 | Shown |
| `Approaches[2]/DE_Greek_Way[0]` | 0 | 0 | 25.000 | Shown |
| `Approaches[2]/DE_Greek_Way[1]` | 0 | 0 | 35.000 | Shown |
| `Approaches[2]/DE_Greek_Way[2]` | 0 | 0 | 45.000 | Shown |
| `Approaches[2]/DE_Greek_Way[3]` | 0 | 0 | 55.000 | Shown |
| `Approaches[2]/DE_Greek_Way[4]` | -10.000 | 0 | 25.000 | Shown |
| `Approaches[2]/DE_Greek_Way[5]` | -10.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[6]` | -20.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[7]` | -30.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[8]` | -10.000 | 0 | 35.000 | Shown |
| `Approaches[2]/DE_Greek_Way[9]` | -10.000 | 0 | 45.000 | Shown |
| `Approaches[2]/DE_Greek_Way[10]` | 10.000 | 0 | 25.000 | Shown |
| `Approaches[2]/DE_Greek_Way[11]` | 10.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[12]` | 20.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[13]` | 30.000 | 0.017 | 50.000 | Shown |
| `Approaches[2]/DE_Greek_Way[14]` | 10.000 | 0 | 35.000 | Shown |
| `Approaches[2]/DE_Greek_Way[15]` | 10.000 | 0 | 45.000 | Shown |
| `DE_Greek_Altar[3]` | 0 | 0.105 | 31.000 | Shown |
| `DE_Greek_Sanctuary[4]` | 0 | 0.105 | 49.000 | Shown |
| `Contracts and Divine Loot[5]/DE_Greek_Explorer[0]` | 0 | 0.108 | 24.300 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[1]` | -10.000 | 0.108 | 32.800 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[2]` | 10.850 | 0.108 | 41.000 | Shown |
| `Event landmarks[6]/DE_Greek_Lightning[0]` | -16.000 | 0 | 35.000 | Shown |
| `Event landmarks[6]/DE_Greek_Lightning[1]` | -32.000 | 0 | 43.000 | Shown |
| `Event landmarks[6]/DE_Greek_Lightning[2]` | 16.000 | 0 | 35.000 | Shown |
| `Event landmarks[6]/DE_Greek_Lightning[3]` | 32.000 | 0 | 43.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[0]` | -23.000 | 0 | 30.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[1]` | -25.000 | 0 | 39.400 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[2]` | -41.000 | 0 | 47.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Ruin[3]` | -28.000 | 0 | 56.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Ruin[4]` | -50.000 | 0 | 56.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[5]` | -5.130 | 0 | 39.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[6]` | -18.700 | 0 | 24.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[7]` | -6.200 | 0 | 30.500 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[8]` | -23.500 | 0 | 35.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[9]` | -23.000 | 0 | 45.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[10]` | -12.000 | 0 | 55.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[11]` | -38.500 | 0 | 53.600 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[12]` | -46.000 | 0 | 55.400 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[13]` | -3.870 | 0 | 25.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[14]` | -6.160 | 0 | 34.890 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[15]` | -6.130 | 0 | 43.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[16]` | -3.960 | 0 | 39.047 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[17]` | -9.800 | 0 | 54.360 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[18]` | -17.300 | 0 | 54.520 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[19]` | -31.200 | 0 | 54.070 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[20]` | -17.900 | 0 | 27.070 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[21]` | -17.100 | 0 | 44.080 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[22]` | 23.000 | 0 | 30.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[23]` | 25.000 | 0 | 39.400 | Shown |
| `Boundary terrain[7]/DE_Greek_Ruin[24]` | 41.000 | 0 | 47.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Ruin[25]` | 28.000 | 0 | 56.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[26]` | 50.000 | 0 | 56.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Terrain[27]` | 5.130 | 0 | 39.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[28]` | 18.700 | 0 | 24.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[29]` | 6.200 | 0 | 30.500 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[30]` | 23.500 | 0 | 35.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[31]` | 23.000 | 0 | 45.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[32]` | 12.000 | 0 | 55.000 | Shown |
| `Boundary terrain[7]/DE_Greek_Laurel[33]` | 38.500 | 0 | 53.600 | Shown |
| `Boundary terrain[7]/DE_Greek_Grove[34]` | 46.000 | 0 | 55.400 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[35]` | 3.870 | 0 | 25.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[36]` | 6.160 | 0 | 34.890 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[37]` | 6.130 | 0 | 43.100 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[38]` | 3.960 | 0 | 39.047 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[39]` | 9.800 | 0 | 54.360 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[40]` | 17.300 | 0 | 54.520 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[41]` | 31.200 | 0 | 54.070 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[42]` | 17.900 | 0 | 27.070 | Shown |
| `Boundary terrain[7]/DE_Greek_Verge[43]` | 17.100 | 0 | 44.080 | Shown |

</details>

<details>
<summary>DE_Eclipse_Arena[0]/East · Japanese[1] · 126 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `Paving[0]/DE_Japanese_CornerL[0]` | 25.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[1]` | 25.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[2]` | 25.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[3]` | 25.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[4]` | 25.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Japanese_CornerR[5]` | 25.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Japanese_CornerL[6]` | 35.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[7]` | 35.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[8]` | 35.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[9]` | 35.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[10]` | 35.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[11]` | 35.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[12]` | 35.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Japanese_CornerR[13]` | 35.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Japanese_CornerL[14]` | 45.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[15]` | 45.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[16]` | 45.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[17]` | 45.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[18]` | 45.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[19]` | 45.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[20]` | 45.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[21]` | 45.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[22]` | 45.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Japanese_CornerR[23]` | 45.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Japanese_CornerL[24]` | 55.000 | 0 | 55.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[25]` | 55.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[26]` | 55.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[27]` | 55.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[28]` | 55.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[29]` | 55.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[30]` | 55.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[31]` | 55.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[32]` | 55.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[33]` | 55.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Japanese_Ground[34]` | 55.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Japanese_CornerR[35]` | 55.000 | 0 | -55.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[0]` | 59.500 | 0 | 55.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[1]` | 59.500 | 0 | 45.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[2]` | 59.500 | 0 | 35.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[3]` | 59.500 | 0 | 25.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[4]` | 59.500 | 0 | 15.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[5]` | 59.500 | 0 | 5.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[6]` | 59.500 | 0 | -5.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[7]` | 59.500 | 0 | -15.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[8]` | 59.500 | 0 | -25.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[9]` | 59.500 | 0 | -35.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[10]` | 59.500 | 0 | -45.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[11]` | 59.500 | 0 | -55.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[12]` | 23.920 | 0 | -23.920 | Shown |
| `Boundary[1]/DE_Japanese_Wall[13]` | 35.600 | 0 | -35.600 | Shown |
| `Boundary[1]/DE_Japanese_Wall[14]` | 42.670 | 0 | -42.670 | Shown |
| `Boundary[1]/DE_Japanese_Wall[15]` | 54.300 | 0 | -54.300 | Shown |
| `Boundary[1]/DE_Japanese_Wall[16]` | 20.000 | 0 | 0 | Shown |
| `Boundary[1]/DE_Japanese_Gate[17]` | 20.000 | 0 | 10.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[18]` | 20.000 | 0 | 17.950 | Shown |
| `Boundary[1]/DE_Japanese_Gate[19]` | 20.000 | 0 | -10.000 | Shown |
| `Boundary[1]/DE_Japanese_Wall[20]` | 20.000 | 0 | -17.950 | Shown |
| `Approaches[2]/DE_Japanese_Way[0]` | 25.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Japanese_Way[1]` | 35.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Japanese_Way[2]` | 45.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Japanese_Way[3]` | 55.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Japanese_Way[4]` | 25.000 | 0 | 10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[5]` | 50.000 | 0.017 | 10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[6]` | 50.000 | 0.017 | 20.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[7]` | 50.000 | 0.017 | 30.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[8]` | 35.000 | 0 | 10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[9]` | 45.000 | 0 | 10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[10]` | 25.000 | 0 | -10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[11]` | 50.000 | 0.017 | -10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[12]` | 50.000 | 0.017 | -20.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[13]` | 50.000 | 0.017 | -30.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[14]` | 35.000 | 0 | -10.000 | Shown |
| `Approaches[2]/DE_Japanese_Way[15]` | 45.000 | 0 | -10.000 | Shown |
| `DE_Japanese_Altar[3]` | 31.000 | 0.105 | 0 | Shown |
| `DE_Japanese_Sanctuary[4]` | 49.000 | 0.105 | 0 | Shown |
| `Contracts and Divine Loot[5]/DE_Japanese_Explorer[0]` | 24.300 | 0.108 | 0 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[1]` | 32.800 | 0.108 | 10.000 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[2]` | 41.000 | 0.108 | -10.850 | Shown |
| `Event landmarks[6]/DE_Japanese_Fog[0]` | 35.000 | 0 | 16.000 | Shown |
| `Event landmarks[6]/DE_Japanese_Fog[1]` | 43.000 | 0 | 32.000 | Shown |
| `Event landmarks[6]/DE_Japanese_Fog[2]` | 35.000 | 0 | -16.000 | Shown |
| `Event landmarks[6]/DE_Japanese_Fog[3]` | 43.000 | 0 | -32.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[0]` | 30.000 | 0 | 23.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[1]` | 39.400 | 0 | 25.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[2]` | 47.000 | 0 | 41.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Ruin[3]` | 56.000 | 0 | 28.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Ruin[4]` | 56.000 | 0 | 50.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[5]` | 39.000 | 0 | 5.130 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[6]` | 24.000 | 0 | 18.700 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[7]` | 30.500 | 0 | 6.200 | Shown |
| `Boundary terrain[7]/DE_Japanese_Pine[8]` | 35.100 | 0 | 23.500 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[9]` | 45.100 | 0 | 23.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Grove[10]` | 55.000 | 0 | 12.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Pine[11]` | 53.600 | 0 | 38.500 | Shown |
| `Boundary terrain[7]/DE_Japanese_Grove[12]` | 55.400 | 0 | 46.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[13]` | 25.100 | 0 | 3.870 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[14]` | 34.890 | 0 | 6.160 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[15]` | 43.100 | 0 | 6.130 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[16]` | 39.047 | 0 | 3.960 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[17]` | 54.360 | 0 | 9.800 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[18]` | 54.520 | 0 | 17.300 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[19]` | 54.070 | 0 | 31.200 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[20]` | 27.070 | 0 | 17.900 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[21]` | 44.080 | 0 | 17.100 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[22]` | 30.000 | 0 | -23.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[23]` | 39.400 | 0 | -25.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Ruin[24]` | 47.000 | 0 | -41.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Ruin[25]` | 56.000 | 0 | -28.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[26]` | 56.000 | 0 | -50.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Terrain[27]` | 39.000 | 0 | -5.130 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[28]` | 24.000 | 0 | -18.700 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[29]` | 30.500 | 0 | -6.200 | Shown |
| `Boundary terrain[7]/DE_Japanese_Pine[30]` | 35.100 | 0 | -23.500 | Shown |
| `Boundary terrain[7]/DE_Japanese_Grove[31]` | 45.100 | 0 | -23.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Grove[32]` | 55.000 | 0 | -12.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Bamboo[33]` | 53.600 | 0 | -38.500 | Shown |
| `Boundary terrain[7]/DE_Japanese_Grove[34]` | 55.400 | 0 | -46.000 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[35]` | 25.100 | 0 | -3.870 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[36]` | 34.890 | 0 | -6.160 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[37]` | 43.100 | 0 | -6.130 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[38]` | 39.047 | 0 | -3.960 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[39]` | 54.360 | 0 | -9.800 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[40]` | 54.520 | 0 | -17.300 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[41]` | 54.070 | 0 | -31.200 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[42]` | 27.070 | 0 | -17.900 | Shown |
| `Boundary terrain[7]/DE_Japanese_Verge[43]` | 44.080 | 0 | -17.100 | Shown |

</details>

<details>
<summary>DE_Eclipse_Arena[0]/South · Inca[2] · 126 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `Paving[0]/DE_Inca_CornerL[0]` | 25.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_Ground[1]` | 15.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_Ground[2]` | 5.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_Ground[3]` | -5.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_Ground[4]` | -15.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_CornerR[5]` | -25.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Inca_CornerL[6]` | 35.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[7]` | 25.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[8]` | 15.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[9]` | 5.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[10]` | -5.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[11]` | -15.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_Ground[12]` | -25.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_CornerR[13]` | -35.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Inca_CornerL[14]` | 45.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[15]` | 35.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[16]` | 25.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[17]` | 15.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[18]` | 5.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[19]` | -5.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[20]` | -15.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[21]` | -25.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_Ground[22]` | -35.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_CornerR[23]` | -45.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Inca_CornerL[24]` | 55.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[25]` | 45.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[26]` | 35.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[27]` | 25.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[28]` | 15.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[29]` | 5.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[30]` | -5.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[31]` | -15.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[32]` | -25.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[33]` | -35.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_Ground[34]` | -45.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Inca_CornerR[35]` | -55.000 | 0 | -55.000 | Shown |
| `Boundary[1]/DE_Inca_Wall[0]` | 55.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[1]` | 45.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[2]` | 35.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[3]` | 25.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[4]` | 15.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[5]` | 5.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[6]` | -5.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[7]` | -15.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[8]` | -25.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[9]` | -35.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[10]` | -45.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[11]` | -55.000 | 0 | -59.500 | Shown |
| `Boundary[1]/DE_Inca_Wall[12]` | -23.920 | 0 | -23.920 | Shown |
| `Boundary[1]/DE_Inca_Wall[13]` | -35.600 | 0 | -35.600 | Shown |
| `Boundary[1]/DE_Inca_Wall[14]` | -42.670 | 0 | -42.670 | Shown |
| `Boundary[1]/DE_Inca_Wall[15]` | -54.300 | 0 | -54.300 | Shown |
| `Boundary[1]/DE_Inca_Wall[16]` | 0 | 0 | -20.000 | Shown |
| `Boundary[1]/DE_Inca_Gate[17]` | 10.000 | 0 | -20.000 | Shown |
| `Boundary[1]/DE_Inca_Wall[18]` | 17.950 | 0 | -20.000 | Shown |
| `Boundary[1]/DE_Inca_Gate[19]` | -10.000 | 0 | -20.000 | Shown |
| `Boundary[1]/DE_Inca_Wall[20]` | -17.950 | 0 | -20.000 | Shown |
| `Approaches[2]/DE_Inca_Way[0]` | 0 | 0 | -25.000 | Shown |
| `Approaches[2]/DE_Inca_Way[1]` | 0 | 0 | -35.000 | Shown |
| `Approaches[2]/DE_Inca_Way[2]` | 0 | 0 | -45.000 | Shown |
| `Approaches[2]/DE_Inca_Way[3]` | 0 | 0 | -55.000 | Shown |
| `Approaches[2]/DE_Inca_Way[4]` | 10.000 | 0 | -25.000 | Shown |
| `Approaches[2]/DE_Inca_Way[5]` | 10.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[6]` | 20.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[7]` | 30.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[8]` | 10.000 | 0 | -35.000 | Shown |
| `Approaches[2]/DE_Inca_Way[9]` | 10.000 | 0 | -45.000 | Shown |
| `Approaches[2]/DE_Inca_Way[10]` | -10.000 | 0 | -25.000 | Shown |
| `Approaches[2]/DE_Inca_Way[11]` | -10.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[12]` | -20.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[13]` | -30.000 | 0.017 | -50.000 | Shown |
| `Approaches[2]/DE_Inca_Way[14]` | -10.000 | 0 | -35.000 | Shown |
| `Approaches[2]/DE_Inca_Way[15]` | -10.000 | 0 | -45.000 | Shown |
| `DE_Inca_Altar[3]` | 0 | 0.105 | -31.000 | Shown |
| `DE_Inca_Sanctuary[4]` | 0 | 0.105 | -49.000 | Shown |
| `Contracts and Divine Loot[5]/DE_Inca_Explorer[0]` | 0 | 0.108 | -24.300 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[1]` | 10.000 | 0.108 | -32.800 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[2]` | -10.850 | 0.108 | -41.000 | Shown |
| `Event landmarks[6]/DE_Inca_Terrace[0]` | 16.000 | 0 | -36.000 | Shown |
| `Event landmarks[6]/DE_Inca_Ramp[1]` | 16.000 | 0 | -27.000 | Shown |
| `Event landmarks[6]/DE_Inca_Ramp[2]` | 16.000 | 0 | -45.000 | Shown |
| `Event landmarks[6]/DE_Inca_Landslide[3]` | 16.000 | 1.520 | -36.000 | Off |
| `Event landmarks[6]/DE_Inca_Terrace[4]` | -16.000 | 0 | -36.000 | Shown |
| `Event landmarks[6]/DE_Inca_Ramp[5]` | -16.000 | 0 | -27.000 | Shown |
| `Event landmarks[6]/DE_Inca_Ramp[6]` | -16.000 | 0 | -45.000 | Shown |
| `Event landmarks[6]/DE_Inca_Landslide[7]` | -16.000 | 1.520 | -36.000 | Off |
| `Boundary terrain[7]/DE_Inca_Terrain[0]` | 23.000 | 0 | -30.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[1]` | 25.000 | 0 | -39.400 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[2]` | 41.000 | 0 | -47.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Ruin[3]` | 28.000 | 0 | -56.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Ruin[4]` | 50.000 | 0 | -56.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[5]` | 5.130 | 0 | -39.000 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[6]` | 18.700 | 0 | -24.000 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[7]` | 6.200 | 0 | -30.500 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[8]` | 23.500 | 0 | -35.100 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[9]` | 23.000 | 0 | -45.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[10]` | 12.000 | 0 | -55.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[11]` | 38.500 | 0 | -53.600 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[12]` | 46.000 | 0 | -55.400 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[13]` | 3.870 | 0 | -25.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[14]` | 6.160 | 0 | -34.890 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[15]` | 6.130 | 0 | -43.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[16]` | 3.960 | 0 | -39.047 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[17]` | 9.800 | 0 | -54.360 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[18]` | 17.300 | 0 | -54.520 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[19]` | 31.200 | 0 | -54.070 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[20]` | -23.000 | 0 | -30.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[21]` | -25.000 | 0 | -39.400 | Shown |
| `Boundary terrain[7]/DE_Inca_Ruin[22]` | -41.000 | 0 | -47.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Ruin[23]` | -28.000 | 0 | -56.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[24]` | -50.000 | 0 | -56.000 | Shown |
| `Boundary terrain[7]/DE_Inca_Terrain[25]` | -5.130 | 0 | -39.000 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[26]` | -18.700 | 0 | -24.000 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[27]` | -6.200 | 0 | -30.500 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[28]` | -23.500 | 0 | -35.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[29]` | -23.000 | 0 | -45.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[30]` | -12.000 | 0 | -55.000 | Shown |
| `Boundary terrain[7]/DE_Inca_StoneWall[31]` | -38.500 | 0 | -53.600 | Shown |
| `Boundary terrain[7]/DE_Inca_Grove[32]` | -46.000 | 0 | -55.400 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[33]` | -3.870 | 0 | -25.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[34]` | -6.160 | 0 | -34.890 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[35]` | -6.130 | 0 | -43.100 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[36]` | -3.960 | 0 | -39.047 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[37]` | -9.800 | 0 | -54.360 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[38]` | -17.300 | 0 | -54.520 | Shown |
| `Boundary terrain[7]/DE_Inca_Verge[39]` | -31.200 | 0 | -54.070 | Shown |

</details>

<details>
<summary>DE_Eclipse_Arena[0]/West · Egyptian[3] · 126 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `Paving[0]/DE_Egyptian_CornerL[0]` | -25.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[1]` | -25.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[2]` | -25.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[3]` | -25.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[4]` | -25.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerR[5]` | -25.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerL[6]` | -35.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[7]` | -35.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[8]` | -35.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[9]` | -35.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[10]` | -35.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[11]` | -35.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[12]` | -35.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerR[13]` | -35.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerL[14]` | -45.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[15]` | -45.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[16]` | -45.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[17]` | -45.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[18]` | -45.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[19]` | -45.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[20]` | -45.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[21]` | -45.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[22]` | -45.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerR[23]` | -45.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerL[24]` | -55.000 | 0 | -55.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[25]` | -55.000 | 0 | -45.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[26]` | -55.000 | 0 | -35.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[27]` | -55.000 | 0 | -25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[28]` | -55.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[29]` | -55.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[30]` | -55.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[31]` | -55.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[32]` | -55.000 | 0 | 25.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[33]` | -55.000 | 0 | 35.000 | Shown |
| `Paving[0]/DE_Egyptian_Ground[34]` | -55.000 | 0 | 45.000 | Shown |
| `Paving[0]/DE_Egyptian_CornerR[35]` | -55.000 | 0 | 55.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[0]` | -59.500 | 0 | -55.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[1]` | -59.500 | 0 | -45.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[2]` | -59.500 | 0 | -35.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[3]` | -59.500 | 0 | -25.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[4]` | -59.500 | 0 | -15.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[5]` | -59.500 | 0 | -5.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[6]` | -59.500 | 0 | 5.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[7]` | -59.500 | 0 | 15.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[8]` | -59.500 | 0 | 25.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[9]` | -59.500 | 0 | 35.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[10]` | -59.500 | 0 | 45.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[11]` | -59.500 | 0 | 55.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[12]` | -23.920 | 0 | 23.920 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[13]` | -35.600 | 0 | 35.600 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[14]` | -42.670 | 0 | 42.670 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[15]` | -54.300 | 0 | 54.300 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[16]` | -20.000 | 0 | 0 | Shown |
| `Boundary[1]/DE_Egyptian_Gate[17]` | -20.000 | 0 | -10.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[18]` | -20.000 | 0 | -17.950 | Shown |
| `Boundary[1]/DE_Egyptian_Gate[19]` | -20.000 | 0 | 10.000 | Shown |
| `Boundary[1]/DE_Egyptian_Wall[20]` | -20.000 | 0 | 17.950 | Shown |
| `Approaches[2]/DE_Egyptian_Way[0]` | -25.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Egyptian_Way[1]` | -35.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Egyptian_Way[2]` | -45.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Egyptian_Way[3]` | -55.000 | 0 | 0 | Shown |
| `Approaches[2]/DE_Egyptian_Way[4]` | -25.000 | 0 | -10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[5]` | -50.000 | 0.017 | -10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[6]` | -50.000 | 0.017 | -20.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[7]` | -50.000 | 0.017 | -30.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[8]` | -35.000 | 0 | -10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[9]` | -45.000 | 0 | -10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[10]` | -25.000 | 0 | 10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[11]` | -50.000 | 0.017 | 10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[12]` | -50.000 | 0.017 | 20.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[13]` | -50.000 | 0.017 | 30.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[14]` | -35.000 | 0 | 10.000 | Shown |
| `Approaches[2]/DE_Egyptian_Way[15]` | -45.000 | 0 | 10.000 | Shown |
| `DE_Egyptian_Altar[3]` | -31.000 | 0.105 | 0 | Shown |
| `DE_Egyptian_Sanctuary[4]` | -49.000 | 0.105 | 0 | Shown |
| `Contracts and Divine Loot[5]/DE_Egyptian_Explorer[0]` | -24.300 | 0.108 | 0 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[1]` | -32.800 | 0.108 | -10.000 | Shown |
| `Contracts and Divine Loot[5]/DE_Eclipse_Gold10G[2]` | -41.000 | 0.108 | 10.850 | Shown |
| `Event landmarks[6]/DE_Egyptian_Sandstorm[0]` | -35.000 | 0 | -16.000 | Shown |
| `Event landmarks[6]/DE_Egyptian_Sandstorm[1]` | -43.000 | 0 | -32.000 | Shown |
| `Event landmarks[6]/DE_Egyptian_Sandstorm[2]` | -35.000 | 0 | 16.000 | Shown |
| `Event landmarks[6]/DE_Egyptian_Sandstorm[3]` | -43.000 | 0 | 32.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[0]` | -30.000 | 0 | -23.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[1]` | -39.400 | 0 | -25.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[2]` | -47.000 | 0 | -41.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Ruin[3]` | -56.000 | 0 | -28.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Ruin[4]` | -56.000 | 0 | -50.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[5]` | -39.000 | 0 | -5.130 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Obelisk[6]` | -24.000 | 0 | -18.700 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[7]` | -30.500 | 0 | -6.200 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[8]` | -35.100 | 0 | -23.500 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Obelisk[9]` | -45.100 | 0 | -23.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[10]` | -55.000 | 0 | -12.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[11]` | -53.600 | 0 | -38.500 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[12]` | -55.400 | 0 | -46.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[13]` | -25.100 | 0 | -3.870 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[14]` | -34.890 | 0 | -6.160 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[15]` | -43.100 | 0 | -6.130 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[16]` | -39.047 | 0 | -3.960 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[17]` | -54.360 | 0 | -9.800 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[18]` | -54.520 | 0 | -17.300 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[19]` | -54.070 | 0 | -31.200 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[20]` | -27.070 | 0 | -17.900 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[21]` | -44.080 | 0 | -17.100 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[22]` | -30.000 | 0 | 23.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[23]` | -39.400 | 0 | 25.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Ruin[24]` | -47.000 | 0 | 41.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Ruin[25]` | -56.000 | 0 | 28.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[26]` | -56.000 | 0 | 50.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Terrain[27]` | -39.000 | 0 | 5.130 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Obelisk[28]` | -24.000 | 0 | 18.700 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[29]` | -30.500 | 0 | 6.200 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[30]` | -35.100 | 0 | 23.500 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[31]` | -45.100 | 0 | 23.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[32]` | -55.000 | 0 | 12.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Obelisk[33]` | -53.600 | 0 | 38.500 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Grove[34]` | -55.400 | 0 | 46.000 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[35]` | -25.100 | 0 | 3.870 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[36]` | -34.890 | 0 | 6.160 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[37]` | -43.100 | 0 | 6.130 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[38]` | -39.047 | 0 | 3.960 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[39]` | -54.360 | 0 | 9.800 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[40]` | -54.520 | 0 | 17.300 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[41]` | -54.070 | 0 | 31.200 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[42]` | -27.070 | 0 | 17.900 | Shown |
| `Boundary terrain[7]/DE_Egyptian_Verge[43]` | -44.080 | 0 | 17.100 | Shown |

</details>

<details>
<summary>DE_Eclipse_Arena[0]/Center · Eclipse[4] · 57 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `Paving[0]/DE_Eclipse_Ground[0]` | -15.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[1]` | -15.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[2]` | -15.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[3]` | -15.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[4]` | -5.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[5]` | -5.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[6]` | -5.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[7]` | -5.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[8]` | 5.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[9]` | 5.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[10]` | 5.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[11]` | 5.000 | 0 | 15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[12]` | 15.000 | 0 | -15.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[13]` | 15.000 | 0 | -5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[14]` | 15.000 | 0 | 5.000 | Shown |
| `Paving[0]/DE_Eclipse_Ground[15]` | 15.000 | 0 | 15.000 | Shown |
| `DE_Eclipse_Sanctuary[1]` | 0 | 0 | 0 | Shown |
| `DE_Eclipse_Relic[2]` | 0 | 0.232 | 0 | Shown |
| `Contract objects[3]/DE_Eclipse_Guardian[0]` | -12.300 | 0 | -4.100 | Shown |
| `Contract objects[3]/DE_Eclipse_LostRelic[1]` | 12.300 | 0 | 4.100 | Shown |
| `Dropped loot example[4]/DE_Eclipse_DroppedGold[0]` | 13.000 | 0 | -5.500 | Off |
| `Greek approach[5]/DE_Eclipse_Spire[0]` | 10.000 | 0.125 | 10.000 | Shown |
| `Greek approach[5]/DE_Eclipse_Spire[1]` | 16.900 | 0 | 16.900 | Shown |
| `Greek approach[5]/DE_Eclipse_Way[2]` | 0 | 0 | 13.650 | Shown |
| `Greek approach[5]/DE_Eclipse_StartingCache[3]` | 0 | 0.108 | 12.000 | Shown |
| `Greek approach[5]/DE_Eclipse_Way[4]` | -10.000 | 0 | 15.000 | Shown |
| `Greek approach[5]/DE_Eclipse_Way[5]` | 10.000 | 0 | 15.000 | Shown |
| `Greek approach[5]/DE_Eclipse_Way[6]` | 7.620 | 0.015 | 7.620 | Shown |
| `Greek approach[5]/DE_Eclipse_Seat[7]` | 0 | 0.161 | 5.980 | Shown |
| `Greek approach[5]/DE_Eclipse_Spawn_Greek[8]/DE_Zeus_Champion[0]` | 0 | 0.327 | 5.980 | Shown |
| `Japanese approach[6]/DE_Eclipse_Spire[0]` | 10.000 | 0.125 | -10.000 | Shown |
| `Japanese approach[6]/DE_Eclipse_Spire[1]` | 16.900 | 0 | -16.900 | Shown |
| `Japanese approach[6]/DE_Eclipse_Way[2]` | 13.650 | 0 | 0 | Shown |
| `Japanese approach[6]/DE_Eclipse_StartingCache[3]` | 12.000 | 0.108 | 0 | Shown |
| `Japanese approach[6]/DE_Eclipse_Way[4]` | 15.000 | 0 | 10.000 | Shown |
| `Japanese approach[6]/DE_Eclipse_Way[5]` | 15.000 | 0 | -10.000 | Shown |
| `Japanese approach[6]/DE_Eclipse_Way[6]` | 7.620 | 0.015 | -7.620 | Shown |
| `Japanese approach[6]/DE_Eclipse_Seat[7]` | 5.980 | 0.161 | 0 | Shown |
| `Japanese approach[6]/DE_Eclipse_Spawn_Japanese[8]/DE_Amaterasu_Champion[0]` | 5.980 | 0.327 | 0 | Shown |
| `Inca approach[7]/DE_Eclipse_Spire[0]` | -10.000 | 0.125 | -10.000 | Shown |
| `Inca approach[7]/DE_Eclipse_Spire[1]` | -16.900 | 0 | -16.900 | Shown |
| `Inca approach[7]/DE_Eclipse_Way[2]` | 0 | 0 | -13.650 | Shown |
| `Inca approach[7]/DE_Eclipse_StartingCache[3]` | 0 | 0.108 | -12.000 | Shown |
| `Inca approach[7]/DE_Eclipse_Way[4]` | 10.000 | 0 | -15.000 | Shown |
| `Inca approach[7]/DE_Eclipse_Way[5]` | -10.000 | 0 | -15.000 | Shown |
| `Inca approach[7]/DE_Eclipse_Way[6]` | -7.620 | 0.015 | -7.620 | Shown |
| `Inca approach[7]/DE_Eclipse_Seat[7]` | 0 | 0.161 | -5.980 | Shown |
| `Inca approach[7]/DE_Eclipse_Spawn_Inca[8]/DE_Inti_Champion[0]` | 0 | 0.327 | -5.980 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Spire[0]` | -10.000 | 0.125 | 10.000 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Spire[1]` | -16.900 | 0 | 16.900 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Way[2]` | -13.650 | 0 | 0 | Shown |
| `Egyptian approach[8]/DE_Eclipse_StartingCache[3]` | -12.000 | 0.108 | 0 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Way[4]` | -15.000 | 0 | -10.000 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Way[5]` | -15.000 | 0 | 10.000 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Way[6]` | -7.620 | 0.015 | 7.620 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Seat[7]` | -5.980 | 0.161 | 0 | Shown |
| `Egyptian approach[8]/DE_Eclipse_Spawn_Egyptian[8]/DE_Ra_Champion[0]` | -5.980 | 0.327 | 0 | Shown |

</details>

<details>
<summary>DE_Eclipse_Visuals[4] · 45 renderers</summary>

| Path | X | Y | Z | At rest |
| --- | --- | --- | --- | --- |
| `DE_Greek_LightningVisual[0]/Warning[0]/DE_Greek_Caution[0]` | -16.000 | 0.114 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Warning[0]/DE_Greek_Caution[1]` | -32.000 | 0.114 | 43.000 | Off |
| `DE_Greek_LightningVisual[0]/Warning[0]/DE_Greek_Caution[2]` | 16.000 | 0.114 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Warning[0]/DE_Greek_Caution[3]` | 32.000 | 0.114 | 43.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Discharge[0]` | -16.000 | 0.114 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Fork[1]` | -16.000 | 0.128 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Discharge[2]` | -32.000 | 0.114 | 43.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Fork[3]` | -32.000 | 0.128 | 43.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Discharge[4]` | 16.000 | 0.114 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Fork[5]` | 16.000 | 0.128 | 35.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Discharge[6]` | 32.000 | 0.114 | 43.000 | Off |
| `DE_Greek_LightningVisual[0]/Playing[1]/DE_Greek_Fork[7]` | 32.000 | 0.128 | 43.000 | Off |
| `DE_Japanese_FogVisual[1]/Warning[0]/DE_Japanese_Caution[0]` | 35.000 | 0.114 | 16.000 | Off |
| `DE_Japanese_FogVisual[1]/Warning[0]/DE_Japanese_Caution[1]` | 43.000 | 0.114 | 32.000 | Off |
| `DE_Japanese_FogVisual[1]/Warning[0]/DE_Japanese_Caution[2]` | 35.000 | 0.114 | -16.000 | Off |
| `DE_Japanese_FogVisual[1]/Warning[0]/DE_Japanese_Caution[3]` | 43.000 | 0.114 | -32.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Mist[0]` | 35.000 | 0 | 16.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Drift[1]` | 35.000 | 1.270 | 16.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Mist[2]` | 43.000 | 0 | 32.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Drift[3]` | 43.000 | 1.270 | 32.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Mist[4]` | 35.000 | 0 | -16.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Drift[5]` | 35.000 | 1.270 | -16.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Mist[6]` | 43.000 | 0 | -32.000 | Off |
| `DE_Japanese_FogVisual[1]/Playing[1]/DE_Japanese_Drift[7]` | 43.000 | 1.270 | -32.000 | Off |
| `DE_Inca_LandslideVisual[2]/Warning[0]/DE_Inca_Caution[0]` | 16.000 | 1.597 | -36.000 | Off |
| `DE_Inca_LandslideVisual[2]/Warning[0]/DE_Inca_Caution[1]` | -16.000 | 1.597 | -36.000 | Off |
| `DE_Inca_LandslideVisual[2]/Playing[1]/DE_Inca_Debris[0]` | 16.000 | 1.520 | -36.000 | Off |
| `DE_Inca_LandslideVisual[2]/Playing[1]/DE_Inca_Dust[1]` | 16.000 | 2.208 | -36.000 | Off |
| `DE_Inca_LandslideVisual[2]/Playing[1]/DE_Inca_Debris[2]` | -16.000 | 1.520 | -36.000 | Off |
| `DE_Inca_LandslideVisual[2]/Playing[1]/DE_Inca_Dust[3]` | -16.000 | 2.208 | -36.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Warning[0]/DE_Egyptian_Caution[0]` | -35.000 | 0.114 | -16.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Warning[0]/DE_Egyptian_Caution[1]` | -43.000 | 0.114 | -32.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Warning[0]/DE_Egyptian_Caution[2]` | -35.000 | 0.114 | 16.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Warning[0]/DE_Egyptian_Caution[3]` | -43.000 | 0.114 | 32.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Playing[1]/DE_Egyptian_Drift[0]` | -40.000 | 2.180 | 0 | Off |
| `DE_Egyptian_SandstormVisual[3]/Playing[1]/DE_Egyptian_Sirocco[1]` | -35.000 | 0 | -16.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Playing[1]/DE_Egyptian_Sirocco[2]` | -43.000 | 0 | -32.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Playing[1]/DE_Egyptian_Sirocco[3]` | -35.000 | 0 | 16.000 | Off |
| `DE_Egyptian_SandstormVisual[3]/Playing[1]/DE_Egyptian_Sirocco[4]` | -43.000 | 0 | 32.000 | Off |
| `DE_Greek_AltarCapture[4]/DE_Eclipse_Claim[0]` | 0 | 0.309 | 31.000 | Shown |
| `DE_Japanese_AltarCapture[5]/DE_Eclipse_Claim[0]` | 31.000 | 0.309 | 0 | Shown |
| `DE_Inca_AltarCapture[6]/DE_Eclipse_Claim[0]` | 0 | 0.309 | -31.000 | Shown |
| `DE_Egyptian_AltarCapture[7]/DE_Eclipse_Claim[0]` | -31.000 | 0.309 | 0 | Shown |
| `DE_Eclipse_RelicCapture[8]/DE_Eclipse_Claim[0]` | 0 | 0.278 | 0 | Shown |
| `DE_Eclipse_Ring[9]/DE_Eclipse_Boundary[0]` | 0 | 0 | 0 | Off |

</details>
