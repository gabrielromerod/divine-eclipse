# Art production pipeline

Start with the [style guide](style-guide.md), [checklist](PROGRESS.md), [asset manifest](asset-manifest.md) and [art instructions](../../art/AGENTS.md). Keep all outputs local. Run one generator at a time because Blender and the Editor update the same checklist.

## Preview the arena

1. Open [Arena_MVP](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) in Unity 6000.7.0f1 and enter Play Mode. Choose **Divine Eclipse → Art → Arena preview**. The [window](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) moves the game camera to the selected subject.
2. For each region use **Warn 5 s**, **Play** and **Stop**. The supplied duration controls shader motion. The preview waits for your next button press. The Inca event enables the two rock assemblies and their carving obstacles. Allow a player update for navigation to recalculate.
3. Select a radius, change its color tier and choose **At the edge**. Use **Hide boundary** to compare the ground. For a capture select an objective and swatch, then drag **Progress**. **Reset fill** leaves the owner in place.
4. **Stop everything and restore camera** clears all the displays. **Capture and verify every state** refreshes review files using the active profile. Use the batch procedure below for the Mobile evidence. Exit Play Mode to discard scene changes.

The [display components](../../client/Divine%20Eclipse/Assets/Scripts/Visuals) respond to explicit calls. The scene opens with neutral capture markers, no event and a hidden boundary.

| Caller | Display contract |
| --- | --- |
| Regional event | Call `ShowWarning(seconds)`, `Play(duration)` and `Stop()` on the region’s `EnvironmentalEventVisual`. The [map](../05-map-and-eclipse.md) supplies warning and event timings. The lightning sample in the preview lasts one visual cycle. |
| Safe zone | Pass the interpolated world radius to `EclipseRingVisual.SetRadius(meters)`. Supply the zero-based palette step to `SetDamageTier(tier)`. The six colors correspond to the six [map milestones](../05-map-and-eclipse.md#safe-zone). `Hide()` hides the overlay. |
| Altar or relic | Call `CaptureAreaVisual.SetProgress(value)` with normalized progress from 0 to 1. `SetOwner(index)` chooses Greek 0, Japanese 1, Inca 2, Egyptian 3 or neutral −1. `ResetProgress()` clears fill only. The caller supplies all [capture rules](../07-economy.md). |
| New champion | AnimationEvents call `ChampionReleaseVisual.Release(slot)` at the authored frame. Slots 0–3 are Basic, H1, H2 and Ultimate. The effect starts at the actor’s world pose. Targeting remains external. |

## Author and export

Run from the repository root. The following commands reproduce a character from source. Use them only when changing the relevant asset. They overwrite its authored exports and proofs.

```sh
BLENDER=/Applications/Blender.app/Contents/MacOS/Blender
generate_art() {
    "$BLENDER" --background --factory-startup --python-exit-code 1 \
        --python art/blender/scripts/generate.py -- "$@"
}
python3 art/blender/scripts/catalog.py
generate_art fit Poseidon
generate_art release Poseidon
```

[generate.py](../../art/blender/scripts/generate.py) dispatches each target. The Blender installation supplies NumPy and OpenImageIO. No external art, typefaces or generator services are used. The [catalog](../../art/blender/scripts/catalog.py) reads the design tables, maps the two English asset aliases and writes PNGs without external fonts.

| Target | Output |
| --- | --- |
| `fit God [God ...]` | Run a collision check and a low-cost camera pass for each named model |
| `refit God Clip [Clip ...]` | Refresh FBX, source, stills and audit after a motion change. Render only the named sequences. Regenerate all sequences if geometry changed. |
| `lineup Calibration`, `lineup All` | Side-by-side final rig renders under the same lens and lights |
| `skin God` | Validate Unity-skinned surfaces after the Editor test |
| `preview God` | Quick camera review, atlas, portrait and measurements |
| `check God` | Mesh contact sampling before committing a final source |
| `release God` | Build, save .blend, export FBX, inspect geometry and render the entire motion sequence |
| `audit God`, `motion God Run`, `show God`, `export God` | Repeat a specific step against the saved source |
| `details God` | Author masks and icons for a single god |
| `signals All`, `ui All` | Generate the extended roster after the four original sets exist |
| `proofs fx` | Make the contact sheets after Unity has captured effects |
| `arena kit` | Regenerate the full module library, source gallery, atlases and Editor catalog |
| `arena update DE_Eclipse_Relic` | Re-export a changed module and regenerate the shared catalog and source |
| `arena patina` | Re-export the single-material static parts with their common metallic and smoothness mask |
| `sky arena`, `weather arena` | Author the panoramic eclipse, atmospheric meshes, regional warning marks and wind data |
| `proofs motion` | Check every frame against its sheet, inspect loop endpoints and generate the portrait and release comparisons |
| `proofs seats`, `proofs arena` | Assemble the Unity lineup and preview sheets from captured frames |
| `proofs materials` | Compare the current scenes with the saved pre-optimization views described below |

Use [form.py](../../art/blender/scripts/form.py) for geometry, texture islands, UV details and exports. The shared [rig and motion](../../art/blender/scripts/motion.py) use meters and 30 samples per second. The forward axis is −Z and up is Y in the export. The static export bakes the axis conversion into the meshes. The skin retains its inverse bind transforms. [Cycles cameras](../../art/blender/scripts/studio.py) render the same light rig for all portraits and review images. Keep every .blend in [source](../../art/blender/source).

## Import into Unity

From [the project](../../client/Divine%20Eclipse) run `unity status`. Reuse a clean Editor when available. Otherwise run `unity open "$PWD" --wait --batchmode` in a separate session, then `unity status --until-ready --timeout 300` and `unity command editor set_auto_tick --enabled true`. Keep graphics enabled for the capture tests. Check the console before and after each change. For edited scripts request `unity command script recompile` and check `unity command script recompile_status` until complete.

Use the [Editor tools](../../client/Divine%20Eclipse/Assets/Editor/Art) on a saved scene outside Play Mode. `BuildArena` replaces Arena_MVP. Keep SunTrial and build settings untouched. The following example targets one character.

```sh
unity command console status
unity command script eval 'return DivineEclipse.Art.ArtPipeline.BuildChampion("Poseidon");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.TestChampion("Poseidon");'
unity command console status
```

Run the example after the source, all frames and four effect prefabs exist. For changed effects use `BuildEffects("Poseidon")`, `TestEffects("Poseidon")` and `ImportIcons("Poseidon")` as appropriate. Recheck the 1 m grid after changing any emitter.

The importer reconstructs the reference T pose from the inverse bind matrices, maps 22 Humanoid bones, extracts native clips, sets three loops and disables root motion. Select animation states by their full clip names. The server retains movement authority. For the extended roster the import mask also retains the animated Sign transform. [Roster.json](../../client/Divine%20Eclipse/Assets/Editor/Art/Roster.json) defines the release frame for each slot. The [display receiver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ChampionReleaseVisual.cs) reuses one instance per slot and responds only to release calls. TestReleases crosses each key in the controller graph and checks the actual Particle Systems.

After TestChampion, run `generate_art skin Poseidon` from the root to check the temporary posed mesh samples in art/.scratch. Inspect rendered contact sheets before marking the character reviewed. Preserve the four original characters and use the extended roster as the regeneration target.

[Ability previews](../../client/Divine%20Eclipse/Assets/Editor/Art/AbilityPreviews.json) store per-slot presentation choices. Edit [signals.py](../../art/blender/scripts/signals.py) to persist a change through regeneration. A preview has no authority over collision or rewards.

## Rebuild the arena

The [kit](../../art/blender/scripts/arena.py) owns shared pivots, materials and collider dimensions. [Dressing](../../art/blender/scripts/dressing.py), [sky](../../art/blender/scripts/sky.py) and [event art](../../art/blender/scripts/weather.py) are separate generators. For a complete regeneration run `generate_art arena kit`, `generate_art sky arena` and `generate_art weather arena` from the root. Use these steps only when the affected assets need regeneration.

Next, in the Unity project and outside Play Mode, save any work and close Arena_MVP. Start with SunTrial open and clean. Each command below uses the [Editor assembly tools](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaAssembly.cs). Stop and inspect the console if any step fails.

```sh
unity command script eval --timeout 300 'DivineEclipse.Art.ArtPipeline.BuildKit();'
unity command script eval --timeout 300 'DivineEclipse.Art.ArtPipeline.BuildArena();'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.OpenForReview();'
unity command script eval --timeout 300 'return DivineEclipse.Art.ArtPipeline.PrepareLighting();'
unity command script eval --timeout 600 'return DivineEclipse.Art.ArtPipeline.BakeLighting();'
unity command script eval --timeout 300 'return DivineEclipse.Art.ArtPipeline.InstallVisuals();'
```

- **Kit and navigation.** The import enables baked triangle collision for floors and low structures. `PrebakeFloors()` updates an existing kit without replacing prefabs. Assembly writes the [NavMeshSurface](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaNavigation.cs) from child colliders using Unity AI Navigation 2.0.17. Pickup triggers are excluded. Keep the two collapsible paths open for the bake.
- **Lighting.** [Preparation](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaLighting.cs) creates secondary UVs, the sky, a three-color ambient fill, baked light pools, probes, a global grade and four local volumes. The volume trigger follows the camera’s ground focus. Bake on the graphics-enabled Editor before installing displays. Commit the [baked scene dependencies](asset-manifest.md#baked-lighting) with the scene and metadata.
- **Displays.** [Installation](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaDisplays.cs) replaces only the display root and enables camera depth for the boundary. The warning patterns mark the original event landmarks. The [starting resources](../11-open-items.md#art-integration-questions) use a repeated placeholder. Rebuild geometry before rebaking if walks or occlusion change.

## Repeat the checks

On a clean, saved Arena_MVP run the following checks outside Play Mode with graphics enabled. In a fresh session call `OpenForReview()` first. For the recorded lighting test select the Mobile tier in the batch Editor. The preview and frame samplers select Mobile internally, restore the previous tier and reopen the saved scene. Mac Play Mode can filter the Mobile tier out.

```sh
unity command script eval 'return DivineEclipse.Art.ArtPipeline.MeasureScene();'
unity command script eval --timeout 300 'return DivineEclipse.Art.ArtPipeline.TestLighting();'
unity command script eval --timeout 300 'return DivineEclipse.Art.ArtPipeline.TestArena();'
unity command script eval --timeout 300 'return DivineEclipse.Art.ArenaPreview.CaptureMobile();'
unity command script eval 'return DivineEclipse.Art.FrameReview.Start();'
unity command script eval 'return DivineEclipse.Art.FrameReview.Status();'
```

Poll `FrameReview.Status()` until it reports the recorded file. Allow automatic Editor updates to continue. The [sampler](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) needs a single camera and no open Prefab Stage. Its [raw frames](../../art/evidence/EditorFrames.json) cover the game camera and one additional map view.

For live transitions use `unity command editor.playmode start`, wait for readiness and run each of these expressions with `unity command script eval`. Allow a player loop update after each closure change.

```sh
unity command script eval 'return DivineEclipse.Art.ArtPipeline.MeasureRoutes();'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.PreviewClosures(true);'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.MeasureRoutes(true);'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.PreviewClosures(false);'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.MeasureRoutes();'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.TestReleases("Poseidon");'
```

Keep the initial open report for comparison. The last route call writes NavMeshOpen.json again. Save that second result as NavMeshReopened.json and compare it with the first. Repeat the release check for the twelve additions. Once all have passed, run `generate_art proofs motion` from the repository root. Check that each report says `playMode` is true. Stop with `unity command editor.playmode stop`. In the batch Editor run `unity command script eval --timeout 300 'return DivineEclipse.Art.ArtPipeline.ReviewImport();'` to verify all dependencies and record a fresh open report. From the repository root, run `generate_art proofs seats` and `generate_art proofs arena`.

For the material comparison, extract the arena PNGs from commit `0882540` into an empty `art/.scratch/TwoSlot/` folder with the same paths relative to `art/renders/Arena/`. Run `generate_art proofs materials` only after capturing matching views.

## Regression checks

The [training regression](../../client/Divine%20Eclipse/Assets/Editor/Art/TrialReview.cs) is Editor-only. Load SunTrial separately, enter Play Mode, wait for its title screen, call `DivineEclipse.Art.TrialReview.Begin()` and poll `DivineEclipse.Art.TrialReview.Status()`. It uses existing controls and attempts a slow finish. Use a practice profile with an established fast best time. A normal completion can set a first record and contact configured Cloud services. Check the [saved result](../../art/evidence/TrainingRegression.json) for unchanged best time. Exit Play Mode before building.

### Clean import

Move any previous `art/.scratch/clean` evidence aside before starting a new import. The following example imports the committed Unity files from the repository root. Keep the package versions in the lockfile. The Unity installation must have a valid local license. An isolated import writes its reports under the snapshot, away from the working evidence.

```sh
(
    set -eo pipefail
    target="$PWD/art/.scratch/clean"
    test ! -e "$target"
    mkdir -p "$target"
    git rev-parse HEAD > "$target/commit"
    git archive HEAD -- 'client/Divine Eclipse/Assets' 'client/Divine Eclipse/Packages' \
        'client/Divine Eclipse/ProjectSettings' | tar -x -C "$target"
    /Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity \
        -batchmode -projectPath "$target/client/Divine Eclipse" -quit \
        -logFile "$target/import.log" -executeMethod DivineEclipse.Art.ArtPipeline.ValidateImport
    python3 art/blender/scripts/verify.py import
)
```

Inspect the exit code, the DIVINE_ECLIPSE_IMPORT_OK line, importer diagnostics and warnings. The [verification script](../../art/blender/scripts/verify.py) checks a new Library, compares the fresh roster and route reports with their working copies and records the log digest. The [batch entry point](../../client/Divine%20Eclipse/Assets/Editor/Art/ImportReview.cs) loads every character in the arena, plays the states, checks effects, then opens SunTrial. No scene is saved.

### Mac builds

Run only when affected code or imports have changed. Set each build ID variable to the handle returned by the preceding command. In the Unity project, change the example output directories to unused names to preserve any existing apps. The default scene list contains SunTrial. The second check passes a temporary scene list so the build also validates arena-only assets.

```sh
unity command build run --target StandaloneOSX --output-path "Build/ArtRegression/Divine Eclipse.app" --confirm true
unity command build status --id "$TRAINING_BUILD_ID"
```

After the status is completed and successful, copy the detailed report from the reported path to `art/.scratch/TrainingBuildDetail.json` under the repository root. Do this before starting the arena build because Unity reuses the temporary report path.

```sh
unity command build run --target StandaloneOSX --output-path "Build/ArenaBaked/Divine Eclipse.app" \
    --scenes '["Assets/Scenes/Arena_MVP.unity"]' --confirm true
unity command build status --id "$ARENA_BUILD_ID"
```

Save the second completed detailed report as `art/.scratch/BakedBuildDetail.json`. From the root run `python3 art/blender/scripts/verify.py builds scope`. The committed results omit local paths and service identifiers. Scope checks use the original training and MVP art snapshots and include staged and unstaged asset differences.

## Publish the evidence locally

Use `python3 art/blender/scripts/report.py --in-progress` to omit unreviewed champion rows while the supporting evidence remains available. Run `python3 art/blender/scripts/report.py` from the root after validating all outputs. Once the reviewed files are tracked, run `python3 art/blender/scripts/verify.py docs` to check asset coverage, the ledger, local links and anchors. Review regenerated links, the video-frame contact sheets and each grid. Record the result in [PROGRESS](PROGRESS.md) before moving on. Use a clean import and macOS build for integration changes. Keep the build, logs and disposable imports out of Git. Never commit user settings or unrelated edits.

## Unity references

The lighting and preview work used the following Unity 6000.7 manual pages, URP 17.7 API references and installed AI Navigation 2.0.17 documentation. Runtime settings and measured results are in the [QA report](qa-report.md).

| Topic | Documentation consulted |
| --- | --- |
| Project and pipeline | [Change or detect the active render pipeline](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/choose-a-render-pipeline/srp-setting-render-pipeline-asset) · [Lighting in URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting) · [Upgrade to Unity 6.0 LTS](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity6) · [Quality project settings reference](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/editor-settings-reference/comp-manager-group/class-quality-settings) |
| Lighting setup | [Lighting configuration workflow](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-configuration-workflow) · [Lighting window reference](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-reference/lighting-window) · [Add ambient light from the environment](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-light-sources/lighting-ambient-light) · [Types of Light component](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-light-sources/components/lighting) · [Light component Inspector window reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-component) · [Direct and indirect lighting](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting) |
| Shadows and modes | [Enable shadows](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-configuration) · [Optimize shadow rendering in URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization) · [Choose a Light Mode](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-light-sources/components/configuring/light-modes/choose) |
| Baking | [Set up your scene and lights for baking](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/lightmapping) · [Bake lighting](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/bake) · [Choose a light baking backend](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/configure/progressive-lightmapper) · [Lightmap Parameters Asset Inspector window reference](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-reference/class-lightmap-parameters) · [Lighting Data Assets](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmap-data/lightmap-snapshot) |
| Probes and reflections | [Light Probes](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/light-probes/light-probes) · [Introduction to Reflection Probes](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/reflection-probes) · [Reflections in URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/reflection-probes) · [Reflection Probe Inspector window reference](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/class-reflection-probe) · [Place Light Probes with the Editor](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/light-probes/class-light-probe-group) |
| Sky and shaders | [Create a skybox](https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/sky/skyboxes-using) · [Configure a skybox with a Skybox Shader](https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/sky/skybox-shaders) · [Skybox Shader Material Inspector window reference](https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/sky/skybox-material-reference) · [Prebuilt shaders in URP](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp) · [ShaderLab Pass tags in URP reference](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/use-built-in-shader-methods/urp-shaderlab-pass-tags) |
| Camera and post-processing | [Introduction to post-processing in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing) · [Camera Inspector window reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/camera-components-reference/camera-component-reference) · [Add post-processing in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/add-post-processing) |
| Volumes | [Understand volumes in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes) · [Set up a volume in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/set-up-a-volume) · [Create a Volume Profile in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volume-profile) · [Configure Volume Overrides in URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volume-overrides) · [Volume component reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volume-component-reference) |
| Color and bloom | [Tonemapping Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping) · [Color Adjustments Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/color-adjustments) · [Bloom Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom) |
| Camera and volume APIs | [UniversalAdditionalCameraData](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.7/api/UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.html) · [VolumeProfile](https://docs.unity3d.com/Packages/com.unity.render-pipelines.core@17.7/api/UnityEngine.Rendering.VolumeProfile.html) |
| Depth and profiling | [World position from scene depth](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/writing-shaders-urp/reconstruct-world-position) · [Profiler counters](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/profiler/counters-reference) · [Rendering statistics](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profiling/rendering-statistics) · [Rendering Profiler](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-rendering) |
| Navigation | [NavMesh Surface](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshSurface.html) · [NavMesh Obstacle](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshObstacle.html) · [NavMesh Modifier](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshModifier.html) |
