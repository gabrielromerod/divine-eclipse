# Art production log

Local branch `art/mvp-assets` · started 2026-12-16 · [approved brief](https://chatgpt.com/space/page_516aed26b2888191a51ed0875012ce6d)

## Plan

1. Record palettes, traditional attributes and silhouette rules before modeling. Set up reproducible Blender and Editor tools.
2. Verify Zeus, including all ten motions and all UI and effects, before extending the pipeline.
3. Complete Ra, Amaterasu and Inti. Inspect renders and verify imports for each.
4. Assemble the five-region kit in Arena_MVP. Test dimensions, routes, camera and champion placement.
5. Complete the remaining effects, then icons. Check every effect against the grid.
6. Batch-import, test the unchanged training scene and build for Mac. Link measured results and any gaps.

The baseline includes unrelated Unity preloaded asset changes and an untracked dedicated-server settings folder. Exclude both from commits. Keep SunTrial, build scenes and all gameplay unchanged.

## Operations outside the checkout

- 2026-12-16 · Close the approved plan on its existing private Page and remove the planning prefix from the task title.
- 2026-12-16 · Headless Blender runs may write temporary files and shader caches. Use factory startup, leave preferences unchanged and keep sources, exports and QA inside the checkout.
- 2026-12-16 · Check Unity CLI status, then use the installed Editor for import, tests, renders and a local Mac build. Editor sessions may refresh local licensing, caches, logs and Hub history. The existing training scene can contact its configured Unity services during regression tests. Do not change service settings, install modules or publish.
- 2026-12-16 · If Unity has the project open, use an isolated project copy under ignored build storage for batch work to avoid closing anyone’s working scene.

## Checklist

Each entry links to its artifact or validation evidence. Recheck existing files before retrying a failed operation.

| Asset | Status | Evidence |
| --- | --- | --- |
| Zeus · Source | Saved | [Zeus.blend](../../art/blender/source/Zeus.blend) |
| Zeus · Model | Exported | [DE_Zeus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Models/DE_Zeus_Humanoid.fbx) |
| Zeus · Atlas | Generated | [DE_Zeus_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Textures/DE_Zeus_Atlas.png) |
| Zeus · Avatar | Valid Humanoid | [DE_Zeus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Models/DE_Zeus_Humanoid.fbx) |
| Zeus · Controller | Played 10 clips | [Zeus-Unity.json](../../art/evidence/Zeus-Unity.json) |
| Zeus · Prefab | Instantiated | [Zeus-Unity.json](../../art/evidence/Zeus-Unity.json) |
| Zeus · Idle | Played in Unity | [Idle.png](../../art/renders/Zeus/Motion/Idle.png) |
| Zeus · Run | Played in Unity | [Run.png](../../art/renders/Zeus/Motion/Run.png) |
| Zeus · BasicAttack | Played in Unity | [BasicAttack.png](../../art/renders/Zeus/Motion/BasicAttack.png) |
| Zeus · H1 | Played in Unity | [H1.png](../../art/renders/Zeus/Motion/H1.png) |
| Zeus · H2 | Played in Unity | [H2.png](../../art/renders/Zeus/Motion/H2.png) |
| Zeus · Ultimate | Played in Unity | [Ultimate.png](../../art/renders/Zeus/Motion/Ultimate.png) |
| Zeus · HitReact | Played in Unity | [HitReact.png](../../art/renders/Zeus/Motion/HitReact.png) |
| Zeus · Death | Played in Unity | [Death.png](../../art/renders/Zeus/Motion/Death.png) |
| Zeus · Victory | Played in Unity | [Victory.png](../../art/renders/Zeus/Motion/Victory.png) |
| Zeus · Channel | Played in Unity | [Channel.png](../../art/renders/Zeus/Motion/Channel.png) |
| Zeus · Portrait | Rendered | [DE_Zeus_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Zeus_Portrait.png) |
| Zeus · Turntable | Rendered | [Turntable.png](../../art/renders/Zeus/Turntable.png) |
| Ra · Source | Saved | [Ra.blend](../../art/blender/source/Ra.blend) |
| Ra · Model | Exported | [DE_Ra_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Models/DE_Ra_Humanoid.fbx) |
| Ra · Atlas | Generated | [DE_Ra_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Textures/DE_Ra_Atlas.png) |
| Ra · Avatar | Valid Humanoid | [DE_Ra_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Models/DE_Ra_Humanoid.fbx) |
| Ra · Controller | Played 10 clips | [Ra-Unity.json](../../art/evidence/Ra-Unity.json) |
| Ra · Prefab | Instantiated | [Ra-Unity.json](../../art/evidence/Ra-Unity.json) |
| Ra · Idle | Played in Unity | [Idle.png](../../art/renders/Ra/Motion/Idle.png) |
| Ra · Run | Played in Unity | [Run.png](../../art/renders/Ra/Motion/Run.png) |
| Ra · BasicAttack | Played in Unity | [BasicAttack.png](../../art/renders/Ra/Motion/BasicAttack.png) |
| Ra · H1 | Played in Unity | [H1.png](../../art/renders/Ra/Motion/H1.png) |
| Ra · H2 | Played in Unity | [H2.png](../../art/renders/Ra/Motion/H2.png) |
| Ra · Ultimate | Played in Unity | [Ultimate.png](../../art/renders/Ra/Motion/Ultimate.png) |
| Ra · HitReact | Played in Unity | [HitReact.png](../../art/renders/Ra/Motion/HitReact.png) |
| Ra · Death | Played in Unity | [Death.png](../../art/renders/Ra/Motion/Death.png) |
| Ra · Victory | Played in Unity | [Victory.png](../../art/renders/Ra/Motion/Victory.png) |
| Ra · Channel | Played in Unity | [Channel.png](../../art/renders/Ra/Motion/Channel.png) |
| Ra · Portrait | Rendered | [DE_Ra_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Ra_Portrait.png) |
| Ra · Turntable | Rendered | [Turntable.png](../../art/renders/Ra/Turntable.png) |
| Amaterasu · Source | Saved | [Amaterasu.blend](../../art/blender/source/Amaterasu.blend) |
| Amaterasu · Model | Exported | [DE_Amaterasu_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Models/DE_Amaterasu_Humanoid.fbx) |
| Amaterasu · Atlas | Generated | [DE_Amaterasu_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Textures/DE_Amaterasu_Atlas.png) |
| Amaterasu · Avatar | Valid Humanoid | [DE_Amaterasu_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Models/DE_Amaterasu_Humanoid.fbx) |
| Amaterasu · Controller | Played 10 clips | [Amaterasu-Unity.json](../../art/evidence/Amaterasu-Unity.json) |
| Amaterasu · Prefab | Instantiated | [Amaterasu-Unity.json](../../art/evidence/Amaterasu-Unity.json) |
| Amaterasu · Idle | Played in Unity | [Idle.png](../../art/renders/Amaterasu/Motion/Idle.png) |
| Amaterasu · Run | Played in Unity | [Run.png](../../art/renders/Amaterasu/Motion/Run.png) |
| Amaterasu · BasicAttack | Played in Unity | [BasicAttack.png](../../art/renders/Amaterasu/Motion/BasicAttack.png) |
| Amaterasu · H1 | Played in Unity | [H1.png](../../art/renders/Amaterasu/Motion/H1.png) |
| Amaterasu · H2 | Played in Unity | [H2.png](../../art/renders/Amaterasu/Motion/H2.png) |
| Amaterasu · Ultimate | Played in Unity | [Ultimate.png](../../art/renders/Amaterasu/Motion/Ultimate.png) |
| Amaterasu · HitReact | Played in Unity | [HitReact.png](../../art/renders/Amaterasu/Motion/HitReact.png) |
| Amaterasu · Death | Played in Unity | [Death.png](../../art/renders/Amaterasu/Motion/Death.png) |
| Amaterasu · Victory | Played in Unity | [Victory.png](../../art/renders/Amaterasu/Motion/Victory.png) |
| Amaterasu · Channel | Played in Unity | [Channel.png](../../art/renders/Amaterasu/Motion/Channel.png) |
| Amaterasu · Portrait | Rendered | [DE_Amaterasu_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Amaterasu_Portrait.png) |
| Amaterasu · Turntable | Rendered | [Turntable.png](../../art/renders/Amaterasu/Turntable.png) |
| Inti · Source | Saved | [Inti.blend](../../art/blender/source/Inti.blend) |
| Inti · Model | Exported | [DE_Inti_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Models/DE_Inti_Humanoid.fbx) |
| Inti · Atlas | Generated | [DE_Inti_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Textures/DE_Inti_Atlas.png) |
| Inti · Avatar | Valid Humanoid | [DE_Inti_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Models/DE_Inti_Humanoid.fbx) |
| Inti · Controller | Played 10 clips | [Inti-Unity.json](../../art/evidence/Inti-Unity.json) |
| Inti · Prefab | Instantiated | [Inti-Unity.json](../../art/evidence/Inti-Unity.json) |
| Inti · Idle | Played in Unity | [Idle.png](../../art/renders/Inti/Motion/Idle.png) |
| Inti · Run | Played in Unity | [Run.png](../../art/renders/Inti/Motion/Run.png) |
| Inti · BasicAttack | Played in Unity | [BasicAttack.png](../../art/renders/Inti/Motion/BasicAttack.png) |
| Inti · H1 | Played in Unity | [H1.png](../../art/renders/Inti/Motion/H1.png) |
| Inti · H2 | Played in Unity | [H2.png](../../art/renders/Inti/Motion/H2.png) |
| Inti · Ultimate | Played in Unity | [Ultimate.png](../../art/renders/Inti/Motion/Ultimate.png) |
| Inti · HitReact | Played in Unity | [HitReact.png](../../art/renders/Inti/Motion/HitReact.png) |
| Inti · Death | Played in Unity | [Death.png](../../art/renders/Inti/Motion/Death.png) |
| Inti · Victory | Played in Unity | [Victory.png](../../art/renders/Inti/Motion/Victory.png) |
| Inti · Channel | Played in Unity | [Channel.png](../../art/renders/Inti/Motion/Channel.png) |
| Inti · Portrait | Rendered | [DE_Inti_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Inti_Portrait.png) |
| Inti · Turntable | Rendered | [Turntable.png](../../art/renders/Inti/Turntable.png) |
| Arena · Scene | Queued | Pending |
| Zeus · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Greek/Zeus/Basic_Warning.png) |
| Zeus · Basic · Icon | Sprite 256 px | [DE_Icon_Zeus_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Basic.png) |
| Zeus · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Greek/Zeus/H1_Warning.png) |
| Zeus · H1 · Icon | Sprite 256 px | [DE_Icon_Zeus_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H1.png) |
| Zeus · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Greek/Zeus/H2_Warning.png) |
| Zeus · H2 · Icon | Sprite 256 px | [DE_Icon_Zeus_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H2.png) |
| Zeus · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Greek/Zeus/Ultimate_Warning.png) |
| Zeus · Ultimate · Icon | Sprite 256 px | [DE_Icon_Zeus_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Ultimate.png) |
| Poseidón · Basic · VFX | Queued | Pending |
| Poseidón · Basic · Icon | Queued | Pending |
| Poseidón · H1 · VFX | Queued | Pending |
| Poseidón · H1 · Icon | Queued | Pending |
| Poseidón · H2 · VFX | Queued | Pending |
| Poseidón · H2 · Icon | Queued | Pending |
| Poseidón · Ultimate · VFX | Queued | Pending |
| Poseidón · Ultimate · Icon | Queued | Pending |
| Ares · Basic · VFX | Queued | Pending |
| Ares · Basic · Icon | Queued | Pending |
| Ares · H1 · VFX | Queued | Pending |
| Ares · H1 · Icon | Queued | Pending |
| Ares · H2 · VFX | Queued | Pending |
| Ares · H2 · Icon | Queued | Pending |
| Ares · Ultimate · VFX | Queued | Pending |
| Ares · Ultimate · Icon | Queued | Pending |
| Atenea · Basic · VFX | Queued | Pending |
| Atenea · Basic · Icon | Queued | Pending |
| Atenea · H1 · VFX | Queued | Pending |
| Atenea · H1 · Icon | Queued | Pending |
| Atenea · H2 · VFX | Queued | Pending |
| Atenea · H2 · Icon | Queued | Pending |
| Atenea · Ultimate · VFX | Queued | Pending |
| Atenea · Ultimate · Icon | Queued | Pending |
| Ra · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Egyptian/Ra/Basic_Warning.png) |
| Ra · Basic · Icon | Sprite 256 px | [DE_Icon_Ra_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Basic.png) |
| Ra · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Egyptian/Ra/H1_Warning.png) |
| Ra · H1 · Icon | Sprite 256 px | [DE_Icon_Ra_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H1.png) |
| Ra · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Egyptian/Ra/H2_Warning.png) |
| Ra · H2 · Icon | Sprite 256 px | [DE_Icon_Ra_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H2.png) |
| Ra · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Egyptian/Ra/Ultimate_Warning.png) |
| Ra · Ultimate · Icon | Sprite 256 px | [DE_Icon_Ra_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Ultimate.png) |
| Horus · Basic · VFX | Queued | Pending |
| Horus · Basic · Icon | Queued | Pending |
| Horus · H1 · VFX | Queued | Pending |
| Horus · H1 · Icon | Queued | Pending |
| Horus · H2 · VFX | Queued | Pending |
| Horus · H2 · Icon | Queued | Pending |
| Horus · Ultimate · VFX | Queued | Pending |
| Horus · Ultimate · Icon | Queued | Pending |
| Neith · Basic · VFX | Queued | Pending |
| Neith · Basic · Icon | Queued | Pending |
| Neith · H1 · VFX | Queued | Pending |
| Neith · H1 · Icon | Queued | Pending |
| Neith · H2 · VFX | Queued | Pending |
| Neith · H2 · Icon | Queued | Pending |
| Neith · Ultimate · VFX | Queued | Pending |
| Neith · Ultimate · Icon | Queued | Pending |
| Anubis · Basic · VFX | Queued | Pending |
| Anubis · Basic · Icon | Queued | Pending |
| Anubis · H1 · VFX | Queued | Pending |
| Anubis · H1 · Icon | Queued | Pending |
| Anubis · H2 · VFX | Queued | Pending |
| Anubis · H2 · Icon | Queued | Pending |
| Anubis · Ultimate · VFX | Queued | Pending |
| Anubis · Ultimate · Icon | Queued | Pending |
| Tsukuyomi · Basic · VFX | Queued | Pending |
| Tsukuyomi · Basic · Icon | Queued | Pending |
| Tsukuyomi · H1 · VFX | Queued | Pending |
| Tsukuyomi · H1 · Icon | Queued | Pending |
| Tsukuyomi · H2 · VFX | Queued | Pending |
| Tsukuyomi · H2 · Icon | Queued | Pending |
| Tsukuyomi · Ultimate · VFX | Queued | Pending |
| Tsukuyomi · Ultimate · Icon | Queued | Pending |
| Raijin · Basic · VFX | Queued | Pending |
| Raijin · Basic · Icon | Queued | Pending |
| Raijin · H1 · VFX | Queued | Pending |
| Raijin · H1 · Icon | Queued | Pending |
| Raijin · H2 · VFX | Queued | Pending |
| Raijin · H2 · Icon | Queued | Pending |
| Raijin · Ultimate · VFX | Queued | Pending |
| Raijin · Ultimate · Icon | Queued | Pending |
| Susanoo · Basic · VFX | Queued | Pending |
| Susanoo · Basic · Icon | Queued | Pending |
| Susanoo · H1 · VFX | Queued | Pending |
| Susanoo · H1 · Icon | Queued | Pending |
| Susanoo · H2 · VFX | Queued | Pending |
| Susanoo · H2 · Icon | Queued | Pending |
| Susanoo · Ultimate · VFX | Queued | Pending |
| Susanoo · Ultimate · Icon | Queued | Pending |
| Amaterasu · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/Basic_Warning.png) |
| Amaterasu · Basic · Icon | Sprite 256 px | [DE_Icon_Amaterasu_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Basic.png) |
| Amaterasu · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/H1_Warning.png) |
| Amaterasu · H1 · Icon | Sprite 256 px | [DE_Icon_Amaterasu_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H1.png) |
| Amaterasu · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/H2_Warning.png) |
| Amaterasu · H2 · Icon | Sprite 256 px | [DE_Icon_Amaterasu_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H2.png) |
| Amaterasu · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Warning.png) |
| Amaterasu · Ultimate · Icon | Sprite 256 px | [DE_Icon_Amaterasu_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Ultimate.png) |
| Inti · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Inca/Inti/Basic_Warning.png) |
| Inti · Basic · Icon | Sprite 256 px | [DE_Icon_Inti_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Basic.png) |
| Inti · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Inca/Inti/H1_Warning.png) |
| Inti · H1 · Icon | Sprite 256 px | [DE_Icon_Inti_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H1.png) |
| Inti · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Inca/Inti/H2_Warning.png) |
| Inti · H2 · Icon | Sprite 256 px | [DE_Icon_Inti_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H2.png) |
| Inti · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Inca/Inti/Ultimate_Warning.png) |
| Inti · Ultimate · Icon | Sprite 256 px | [DE_Icon_Inti_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Ultimate.png) |
| Viracocha · Basic · VFX | Queued | Pending |
| Viracocha · Basic · Icon | Queued | Pending |
| Viracocha · H1 · VFX | Queued | Pending |
| Viracocha · H1 · Icon | Queued | Pending |
| Viracocha · H2 · VFX | Queued | Pending |
| Viracocha · H2 · Icon | Queued | Pending |
| Viracocha · Ultimate · VFX | Queued | Pending |
| Viracocha · Ultimate · Icon | Queued | Pending |
| Supay · Basic · VFX | Queued | Pending |
| Supay · Basic · Icon | Queued | Pending |
| Supay · H1 · VFX | Queued | Pending |
| Supay · H1 · Icon | Queued | Pending |
| Supay · H2 · VFX | Queued | Pending |
| Supay · H2 · Icon | Queued | Pending |
| Supay · Ultimate · VFX | Queued | Pending |
| Supay · Ultimate · Icon | Queued | Pending |
| Pachamama · Basic · VFX | Queued | Pending |
| Pachamama · Basic · Icon | Queued | Pending |
| Pachamama · H1 · VFX | Queued | Pending |
| Pachamama · H1 · Icon | Queued | Pending |
| Pachamama · H2 · VFX | Queued | Pending |
| Pachamama · H2 · Icon | Queued | Pending |
| Pachamama · Ultimate · VFX | Queued | Pending |
| Pachamama · Ultimate · Icon | Queued | Pending |
| DE_Zeus_Weave | Generated | [DE_Zeus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Weave.mat) |
| DE_Zeus_Inlay | Generated | [DE_Zeus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Inlay.mat) |
| DE_Greek_Ring | Generated | [DE_Greek_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.png) |
| DE_Greek_Burst | Generated | [DE_Greek_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.png) |
| DE_Greek_Spark | Generated | [DE_Greek_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.png) |
| DE_Greek_Path | Generated | [DE_Greek_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.png) |
| DE_Greek_Halo | Generated | [DE_Greek_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.png) |
| DE_Zeus_Basic_Seal | Generated | [DE_Zeus_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.png) |
| DE_Zeus_H1_Seal | Generated | [DE_Zeus_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.png) |
| DE_Zeus_H2_Seal | Generated | [DE_Zeus_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.png) |
| DE_Zeus_Ultimate_Seal | Generated | [DE_Zeus_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.png) |
| DE_Zeus_Basic_Seal · Material | Generated | [DE_Zeus_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.mat) |
| DE_Greek_Ring · Material | Generated | [DE_Greek_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.mat) |
| DE_Greek_Path · Material | Generated | [DE_Greek_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.mat) |
| DE_Greek_Spark · Material | Generated | [DE_Greek_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.mat) |
| DE_Greek_Burst · Material | Generated | [DE_Greek_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.mat) |
| DE_Greek_Halo · Material | Generated | [DE_Greek_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.mat) |
| DE_Zeus_H1_Seal · Material | Generated | [DE_Zeus_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.mat) |
| DE_Zeus_H2_Seal · Material | Generated | [DE_Zeus_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.mat) |
| DE_Zeus_Ultimate_Seal · Material | Generated | [DE_Zeus_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.mat) |
| DE_Egyptian_Ring | Generated | [DE_Egyptian_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.png) |
| DE_Egyptian_Burst | Generated | [DE_Egyptian_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.png) |
| DE_Egyptian_Spark | Generated | [DE_Egyptian_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.png) |
| DE_Egyptian_Path | Generated | [DE_Egyptian_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.png) |
| DE_Egyptian_Halo | Generated | [DE_Egyptian_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.png) |
| DE_Ra_Basic_Seal | Generated | [DE_Ra_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.png) |
| DE_Ra_H1_Seal | Generated | [DE_Ra_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.png) |
| DE_Ra_H2_Seal | Generated | [DE_Ra_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.png) |
| DE_Ra_Ultimate_Seal | Generated | [DE_Ra_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.png) |
| DE_Ra_Weave | Generated | [DE_Ra_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Weave.mat) |
| DE_Ra_Inlay | Generated | [DE_Ra_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Inlay.mat) |
| DE_Ra_Basic_Seal · Material | Generated | [DE_Ra_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.mat) |
| DE_Egyptian_Ring · Material | Generated | [DE_Egyptian_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.mat) |
| DE_Egyptian_Path · Material | Generated | [DE_Egyptian_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.mat) |
| DE_Egyptian_Spark · Material | Generated | [DE_Egyptian_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.mat) |
| DE_Egyptian_Burst · Material | Generated | [DE_Egyptian_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.mat) |
| DE_Egyptian_Halo · Material | Generated | [DE_Egyptian_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.mat) |
| DE_Ra_H1_Seal · Material | Generated | [DE_Ra_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.mat) |
| DE_Ra_H2_Seal · Material | Generated | [DE_Ra_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.mat) |
| DE_Ra_Ultimate_Seal · Material | Generated | [DE_Ra_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.mat) |
| DE_Japanese_Ring | Generated | [DE_Japanese_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.png) |
| DE_Japanese_Burst | Generated | [DE_Japanese_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.png) |
| DE_Japanese_Spark | Generated | [DE_Japanese_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.png) |
| DE_Japanese_Path | Generated | [DE_Japanese_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.png) |
| DE_Japanese_Halo | Generated | [DE_Japanese_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.png) |
| DE_Amaterasu_Basic_Seal | Generated | [DE_Amaterasu_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.png) |
| DE_Amaterasu_H1_Seal | Generated | [DE_Amaterasu_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.png) |
| DE_Amaterasu_H2_Seal | Generated | [DE_Amaterasu_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.png) |
| DE_Amaterasu_Ultimate_Seal | Generated | [DE_Amaterasu_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.png) |
| DE_Amaterasu_Basic_Seal · Material | Generated | [DE_Amaterasu_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.mat) |
| DE_Japanese_Ring · Material | Generated | [DE_Japanese_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.mat) |
| DE_Japanese_Path · Material | Generated | [DE_Japanese_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.mat) |
| DE_Japanese_Spark · Material | Generated | [DE_Japanese_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.mat) |
| DE_Japanese_Burst · Material | Generated | [DE_Japanese_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.mat) |
| DE_Japanese_Halo · Material | Generated | [DE_Japanese_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.mat) |
| DE_Amaterasu_H1_Seal · Material | Generated | [DE_Amaterasu_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.mat) |
| DE_Amaterasu_H2_Seal · Material | Generated | [DE_Amaterasu_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.mat) |
| DE_Amaterasu_Ultimate_Seal · Material | Generated | [DE_Amaterasu_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.mat) |
| DE_Amaterasu_Weave | Generated | [DE_Amaterasu_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Weave.mat) |
| DE_Amaterasu_Inlay | Generated | [DE_Amaterasu_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Inlay.mat) |
| DE_Inca_Ring | Generated | [DE_Inca_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.png) |
| DE_Inca_Burst | Generated | [DE_Inca_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.png) |
| DE_Inca_Spark | Generated | [DE_Inca_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.png) |
| DE_Inca_Path | Generated | [DE_Inca_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.png) |
| DE_Inca_Halo | Generated | [DE_Inca_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.png) |
| DE_Inti_Basic_Seal | Generated | [DE_Inti_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.png) |
| DE_Inti_H1_Seal | Generated | [DE_Inti_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.png) |
| DE_Inti_H2_Seal | Generated | [DE_Inti_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.png) |
| DE_Inti_Ultimate_Seal | Generated | [DE_Inti_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.png) |
| DE_Inti_Basic_Seal · Material | Generated | [DE_Inti_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.mat) |
| DE_Inca_Ring · Material | Generated | [DE_Inca_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.mat) |
| DE_Inca_Path · Material | Generated | [DE_Inca_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.mat) |
| DE_Inca_Spark · Material | Generated | [DE_Inca_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.mat) |
| DE_Inca_Burst · Material | Generated | [DE_Inca_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.mat) |
| DE_Inca_Halo · Material | Generated | [DE_Inca_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.mat) |
| DE_Inti_H1_Seal · Material | Generated | [DE_Inti_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.mat) |
| DE_Inti_H2_Seal · Material | Generated | [DE_Inti_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.mat) |
| DE_Inti_Ultimate_Seal · Material | Generated | [DE_Inti_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.mat) |
| DE_Inti_Weave | Generated | [DE_Inti_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Weave.mat) |
| DE_Inti_Inlay | Generated | [DE_Inti_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Inlay.mat) |
