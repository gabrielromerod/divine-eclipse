# Art production pipeline

Start with the [style guide](style-guide.md), [cultural references](references.md), [checklist](PROGRESS.md), [asset manifest](asset-manifest.md) and [art instructions](../../art/AGENTS.md). Keep all outputs local. Run one generator at a time because Blender and the Editor update the same checklist.

## Preview the arena

1. Open [Arena_MVP](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) in Unity 6000.7.0f1 and enter Play Mode. Stay at champion selection. Choose **Divine Eclipse → Art → Arena preview**. The [window](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) moves the game camera to the selected subject.
2. For each region use **Warn 5 s**, **Play** and **Stop**. The supplied duration controls shader motion. The preview waits for your next button press. The Inca event enables the two rock assemblies and their carving obstacles. Allow a player update for navigation to recalculate.
3. Select a radius, change its color tier and choose **At the edge**. Use **Hide boundary** to compare the ground. For a capture select an objective and swatch, then drag **Progress**. **Reset fill** leaves the owner in place.
4. **Stop everything and restore camera** clears all the displays. **Capture and verify every state** refreshes review files using the active profile. Use the batch procedure below for the Mobile evidence. Exit Play Mode to discard scene changes.

The preview is disabled during a practice session. Return to selection to make preview controls available again. The [display components](../../client/Divine%20Eclipse/Assets/Scripts/Visuals) respond to explicit calls. The scene opens with neutral capture markers, no event and a hidden boundary.

| Caller | Display contract |
| --- | --- |
| Regional event | Call `ShowWarning(seconds)`, `Play(duration)` and `Stop()` on the region’s `EnvironmentalEventVisual`. The [map](../05-map-and-eclipse.md) supplies warning and event timings. The lightning sample in the preview lasts one visual cycle. |
| Safe zone | Pass the interpolated world radius to `EclipseRingVisual.SetRadius(meters)`. Supply the zero-based palette step to `SetDamageTier(tier)`. The six colors correspond to the six [map milestones](../05-map-and-eclipse.md#safe-zone). `Hide()` hides the overlay. |
| Altar or relic | Call `CaptureAreaVisual.SetProgress(value)` with normalized progress from 0 to 1. `SetOwner(index)` chooses Greek 0, Japanese 1, Inca 2, Egyptian 3 or neutral −1. `ResetProgress()` clears fill only. The caller supplies all [capture rules](../07-economy.md). |
| New champion | AnimationEvents call `ChampionReleaseVisual.Release(slot)` at the authored frame. Slots 0–3 are Basic, H1, H2 and Ultimate. In local practice the simulation supplies the release signal, and the display suppresses duplicate Animator callbacks. Targeting remains external. |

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
| `proofs seats`, `proofs arena` | Assemble earlier art-pass sheets for the 120 m scene |
| `proofs materials` | Compare the earlier art-pass scenes with the previous material baseline |

Use [form.py](../../art/blender/scripts/form.py) for geometry, texture islands, UV details and exports. The shared [rig and motion](../../art/blender/scripts/motion.py) use meters and 30 samples per second. The forward axis is −Z and up is Y in the export. The static export bakes the axis conversion into the meshes. The skin retains its inverse bind transforms. [Cycles cameras](../../art/blender/scripts/studio.py) render the same light rig for all portraits and review images. Keep every .blend in [source](../../art/blender/source).

## Import into Unity

From [the project](../../client/Divine%20Eclipse) run `unity status`. Reuse a clean Editor when available. Otherwise run `unity open "$PWD" --wait --batchmode` in a separate session, then `unity status --until-ready --timeout 300` and `unity command editor set_auto_tick -- --enabled true`. Keep graphics enabled for the capture tests. Check the console before and after each change. For edited scripts request `unity command script recompile` and check `unity command script recompile_status` until complete.

Use the [Editor tools](../../client/Divine%20Eclipse/Assets/Editor/Art) on a saved scene outside Play Mode. `BuildArena` replaces Arena_MVP. Keep SunTrial and build settings untouched. The following example targets one character.

```sh
unity command console status
unity command script eval 'return DivineEclipse.Art.ArtPipeline.BuildChampion("Poseidon");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.TestChampion("Poseidon");'
unity command console status
```

Run the example after the source, all frames and four effect prefabs exist. For changed effects use `BuildEffects("Poseidon")`, `TestEffects("Poseidon")` and `ImportIcons("Poseidon")` as appropriate. Recheck the 1 m grid after changing any emitter.

The [faces](../../art/blender/scripts/faces.py), [fittings](../../art/blender/scripts/fittings.py) and [gestures](../../art/blender/scripts/gestures.py) extend the shared generator. Rebuild Horus and Raijin first after changes to the common skeleton. Compare the Blender and Unity poses, especially finger closure and clearance at release.

The importer reconstructs the reference T pose from the inverse bind matrices, maps 22 Humanoid bones, extracts native clips, sets three loops and disables root motion. Select animation states by their full clip names. The practice motor moves the actor. The planned competitive server will retain movement authority. The import mask preserves animated helper transforms as well as the shared Humanoid mapping. [Roster.json](../../client/Divine%20Eclipse/Assets/Editor/Art/Roster.json) defines the release frame for each slot. The [display receiver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ChampionReleaseVisual.cs) reuses one instance per slot and responds only to release calls. Use `TestReleases("Poseidon")` to check events and Particle Systems for each of the twelve added champions. In practice, [PracticeActor](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeActor.cs) disables Animator callbacks for all 16. Only a confirmed simulation release calls [DivineMotion](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/DivineMotion.cs). Check failures, projectile origins and impacts separately.

After TestChampion, run `generate_art skin Poseidon` from the root to check the temporary posed mesh samples in art/.scratch. Inspect rendered contact sheets before marking the character reviewed. All 16 champions follow the [presentation decision](../decisions/2026-12-16-presentation-polish.md). Refresh the color and grayscale lineups with `practice_art presentation` and the sampled run and attack sheets with `practice_art presentation motion`. The shell helper is below.

[Ability previews](../../client/Divine%20Eclipse/Assets/Editor/Art/AbilityPreviews.json) store per-slot presentation choices. Edit [signals.py](../../art/blender/scripts/signals.py) to persist a change through regeneration. A preview has no authority over collision or rewards.

## Rebuild the arena

[Play the saved scene](../06-match-flow.md#playing-in-unity) directly for an ordinary session. Reassembly replaces Arena_MVP and its navigation. Save unrelated work first. Use [the audit](movement-audit.md) to check a suspected obstruction before moving props.

### Source and terrain

[Routes](../../art/blender/scripts/routes.py) owns the trail centerlines, widths and ground heights. [Landscape](../../art/blender/scripts/landscape.py) samples the same network for five surfaces, road masks and the [runtime layout](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Eclipse_Layout.json). [Scenery](../../art/blender/scripts/scenery.py), [villages](../../art/blender/scripts/villages.py) and [horizons](../../art/blender/scripts/horizons.py) generate regional meshes, colliders, animated materials and placement catalogs. [Andes](../../art/blender/scripts/andes.py) builds the southern masonry, thatch, roads and planting. Keep horizon geometry outside the walkable square. When moving an Inca site, review the cross-border roads, both rockfall detours and the [visibility test](../../client/Divine%20Eclipse/ArenaTools/RidgeReview.cs).

Run from the repository root. The example shows a full environment pass. To change a single region, pass only its name to the appropriate Blender script. Regenerate the affected landscapes and placements together when a road or grade changes.

```sh
BLENDER=/Applications/Blender.app/Contents/MacOS/Blender
practice_art() {
    script_name=$1
    shift
    "$BLENDER" --background --factory-startup --python-exit-code 1 \
        --python "art/blender/scripts/$script_name.py" -- "$@"
}
python3 art/blender/scripts/routes.py
practice_art landscape
practice_art scenery Inca Greek Japanese Egyptian Eclipse
```

- [Creatures](../../art/blender/scripts/creatures.py) accepts a space-separated list such as `practice_art creatures Condor Puma Amaru`. An empty list generates all nine. It builds original rigs with native FBX takes and writes [the import catalog](../../client/Divine%20Eclipse/Assets/Editor/Art/Guardians.json). Preserve the existing champion skeletons and clips.
- `practice_art chart` regenerates the [selection background](../../art/blender/scripts/chart.py). Keep the [UI source](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI) separate from the scene.
- For changes to the [shared modules](../../art/blender/scripts/arena.py), [sky](../../art/blender/scripts/sky.py) or [weather](../../art/blender/scripts/weather.py), use the corresponding `generate_art` targets above. The shared library still contains parts from the previous arena. [Use counts](asset-manifest.md#all-scene-placements) identify the models in the saved scene.

### Assembly order

Run in the Unity project directory. Check the console after recompilation. Keep the Editor out of Play Mode with one clean scene. The CLI helper calls the methods in [ArtPipeline](../../client/Divine%20Eclipse/Assets/Editor/Art).

```sh
practice_editor() {
    unity command script eval --timeout 300 --format json "return DivineEclipse.Art.ArtPipeline.$1;"
}
unity recompile
unity command script recompile_status --format json
unity command console status --format json
```

1. After creature edits, call `practice_editor 'Guardians()'` followed by `practice_editor 'VerifyGuardians()'`. This [importer](../../client/Divine%20Eclipse/Assets/Editor/Art/GuardianPipeline.cs) maps clips, writes controllers and prefabs, plays every state and samples motion. If bindings change, use `unity command script eval 'return DivineEclipse.Art.ArtPipeline.PrepareCatalog().name;'` to refresh the catalog. The [settings initializer](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeLoadouts.cs) preserves existing Inspector tuning. Run `practice_editor 'SupportProfiles()'` after character or creature mesh and motion changes. This samples each prefab and saves the contact geometry. Keep root motion off. The local motor supplies the position. There is no NavMeshAgent on these actors.
2. Call `practice_editor 'AssemblePractice("LayoutCheck")'` after a layout change. **Divine Eclipse → Art → Assemble Arena MVP** calls the same [assembler](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeAssembly.cs). It reads the catalogs, places the props and sites, bakes the NavMesh, saves the scene and checks routes. Inspect the first failed pair before moving on. Use `PrebakePractice()` only to repair missing collision import flags. `BuildKit()` updates shared module prefabs separately.
3. Call `PrepareLighting()` then `BakeLighting()` via the same helper. [Lighting](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaLighting.cs) recreates the sky, volumes, probes, baked lights and directional light. Check receivers and the saved maps.
4. Call `InstallVisuals()`, then `TestLighting()` and `TestArena()`. [Display installation](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaDisplays.cs) also binds the practice camera, view, regional events, ring and dials. Use `InstallPractice()` alone for a binding repair in a scene that already has its displays.
5. Run `unity command script eval --timeout 300 'return DivineEclipse.Art.ArenaPreview.CaptureMobile();'` to refresh the [47 display checks](qa-report.md#event-previews). Verify the current scene, console and quality tier on return.

## Quality and lighting

- For the [opening film](../../art/renders/cinematic/intro.mp4), use **Divine Eclipse → Journey → Assemble prologue** to rebuild its Timeline and [lens profile](../../client/Divine%20Eclipse/Assets/Resources/Journey/PrologueLens.asset). The camera animates a private copy. Desktop uses Gaussian depth of field for close shots. Keep graphics enabled in the [batch build](../17-client-states-and-screens.md#build-the-players) and check [shader counts](../../art/evidence/ui/browser/shader-check.json) after changing the profile.

- Review the [quality table](qa-report.md#quality-presets) and run `practice_editor 'InspectPresets()'`. Use [ConfigurePresets](../../client/Divine%20Eclipse/Assets/Editor/Art/PresentationQuality.cs) only to rebuild the project settings when Play Mode and lightmapping are stopped. All scenes use these defaults. Mobile and Web have separate pipelines and share renderer data. Desktop retains the PC pipeline GUID. All three levels must remain available on Standalone, WebGL, Android and iPhone so a Settings change can load the selected renderer. Unity [includes URP assets by target quality level](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/shader-stripping.html). Keep the per-platform defaults. The [player build check](../../client/Divine%20Eclipse/Assets/Editor/Journey/JourneyBuild.cs) rejects an excluded preset. To roll back, restore the settings, corresponding URP assets and metadata together from the prior revision `e3036ee2` in a clean checkout.
- Bake the static architecture and terrain. Check the saved probes, mixed directional light, shadow masks and lightmaps before installing the runtime displays. Keep moving actors and vegetation out of the static bake. [PoseFooting](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PoseFooting.cs) samples ground support. Compare the deformed mesh with its cast shadow in the [shadow checks](qa-report.md#contacts-and-shadows).
- `InstallVisuals()` calls [FitScenery](../../client/Divine%20Eclipse/Assets/Editor/Art/SceneryBudget.cs) on the baked arena. Repeat the fit after changing the baked renderer set. Review the gameplay comparisons before accepting a change to culling or overview detail.
- For collision-only updates to the existing bake, `practice_editor 'RefitSupports("ColumnsAndTrees")'` refits posts and trunks, rebuilds navigation and saves the scene. Confirm the renderer and lightmap comparison in [SurfaceFit](../../art/evidence/Presentation/SurfaceFit.json). Moving geometry requires the full assembly and bake sequence.

### Runtime boundary

[PracticeSettings](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeSettings.cs) stores [Inspector tuning](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Practice.asset). [PracticeSession](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeSession.cs), [actions](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeActions.cs), [rules](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeRules.cs) and [AI](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeBrains.cs) share one simulation. [UnitySurface](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UnitySurface.cs) supplies collision and navigation. [PracticeView](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeView.cs) binds controls and displays. Local XP and temporary effects disappear with the session. Keep competitive authority, USDC and settlement outside this code.

Preserve legacy asset identifiers and the Guardian name. The [treasury rules](../07-economy.md) apply to the design. Practice offers no payouts.

After a tuning change, export the actual asset from the project directory. Review [§4](../04-pantheons-and-champions.md) against the decision before committing its generated subsection.

```sh
unity command script eval 'var p = DivineEclipse.Art.ArtPipeline.Output("art/evidence/Practice/Tuning.json"); System.IO.File.WriteAllText(p, UnityEngine.JsonUtility.ToJson(DivineEclipse.Art.ArtPipeline.PracticeAsset(), true) + "\n"); return p;'
```

## Repeat the checks

CLI files under [ArenaTools](../../client/Divine%20Eclipse/ArenaTools) run against the loaded arena. They stay outside the player. From the Unity project folder, define this helper alongside `practice_editor`.

```sh
practice_probe() {
    unity command script run --file "ArenaTools/$1.cs" --entry "$1.${2:-Run}" --timeout 300 --format json
}
```

- **Edit Mode** — Run `practice_probe RuleChecks`, `practice_probe CombatCases`, `practice_probe EncounterRules`, `practice_probe Rivals`, `practice_probe Rivals Four`, `practice_probe Journeys`, `practice_probe RingRetreat`, `practice_probe SolidAlignment` and `practice_probe AmbientReview`. These exercise the saved map, both populations, contested encounters, the clock, late [Eclipse retreats](../../art/evidence/Practice/RingRetreat.csv), cover and motion.
- **Pose and scene checks** — On a clean, saved arena use `practice_editor` for each of `SupportReview()`, `ShadowReview()`, `DrapeReview()`, `PennantReview()`, `MotionReview()`, `StormReview()`, `VisibilityReview()`, `MeasureScene()` and `RouteReport("ImportOpen")`. Run `practice_probe RidgeReview`, `practice_probe RidgeReview Keys`, `practice_probe SolidAlignment Contact` and `practice_probe Passages ProbeBake`. Inspect discrepancies before reporting. The two surface tests distinguish a projected perimeter from standing capsule contact. Run `practice_probe TravelReview` and `practice_probe TravelReview Interpolate` for whole and half frames of each creature’s stride. Check the lowest rendered vertex and closest supporting limb on ascending and descending terrain before accepting changes.
- **Interface** — On a saved scene run `unity command test run -- --mode playmode --filter ArenaHudStates --async-tests true`. Poll `unity command test status --format json` to completion. Inspect the current twelve light and dark images in `Temp/UIStates` before keeping them and the result under [HUD](../../art/renders/Practice/HUD) and [UIStates.json](../../art/evidence/Practice/UIStates.json). Capture the actual Game view at selection, entry and during the Eclipse too.
- **Play Mode** — Start Arena_MVP and leave the selection screen open. Run `practice_probe PracticeFlow`. It returns before its coroutine completes. Wait for the current [Session.txt](../../art/evidence/Practice/Session.txt) to end with the check count and zero failures. Run `practice_probe FieldReview` separately from selection and wait for [Field.txt](../../art/evidence/Practice/Field.txt) to report completion. Do not drive the HUD or run overlapping probes. Confirm that selection has returned before the next group. Run `practice_probe PracticeShadows` and `practice_probe StormPlayback` separately at selection. Wait for each to complete before continuing. From the repository root use `practice_art presentation distance` to build the contact comparison from the camera pairs.

```sh
practice_probe LiveCasts
practice_probe Seams
practice_probe Passages
practice_probe Exits
practice_editor 'RouteReport("PracticeOpen")'
practice_probe WalkRoutes
practice_probe WalkRoutes Corners
practice_editor 'PreviewClosures(true)'
```

Allow the carving update to apply. Both pass centers must be closed for the middle pair of checks.

```sh
practice_editor 'RouteReport("PracticeClosed")'
practice_probe WalkRoutes Closed
practice_editor 'PreviewClosures(false)'
```

Wait for both centers to reopen, then run the final pair. Stop Play Mode and restore any changed Editor tick settings.

```sh
practice_editor 'RouteReport("PracticeRestored")'
practice_probe WalkRoutes Restored
unity command console status --format json
```

## Regression checks

The [training regression](../../client/Divine%20Eclipse/Assets/Editor/Art/TrialReview.cs) opens SunTrial separately. Enter Play Mode and wait for the title. Call `DivineEclipse.Art.TrialReview.Begin()` and poll `DivineEclipse.Art.TrialReview.Status()`. The test uses the existing controls and attempts a slow finish. A normal completion can set a first record and contact configured Cloud services. Use a practice profile with an established faster best. Check [the result](../../art/evidence/Practice/TrainingRegression.json) and stop Play Mode. Reopen Arena_MVP.

### Clean import

For new imports and Mac builds, run only the checks affected by changes. A clean snapshot needs the committed project under the same two directory names and its own empty Library location. Run from the repository root in a single shell. Use an unused directory under ignored storage. The example preserves the scene list, originals and prior apps.

```sh
mkdir -p art/.scratch
export DE_SNAPSHOT="$(mktemp -d "$PWD/art/.scratch/Review.XXXXXX")"
project="client/Divine Eclipse"
editor=/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity
git rev-parse HEAD > "$DE_SNAPSHOT/commit"
git archive HEAD -- "$project/Assets" "$project/Packages" "$project/ProjectSettings" | tar -x -C "$DE_SNAPSHOT"
practice_batch() {
    label=$1
    method=$2
    shift 2
    "$editor" -batchmode -projectPath "$DE_SNAPSHOT/$project" \
        -executeMethod "DivineEclipse.Art.$method" -logFile "$DE_SNAPSHOT/$label.log" "$@"
}
practice_batch Clean ArtPipeline.ValidateImport -quit
python3 art/blender/scripts/practice_verify.py import
```

[Import validation](../../client/Divine%20Eclipse/Assets/Editor/Art/ImportReview.cs) needs graphics. It opens both scenes, plays the controllers, checks the baked map and writes scene captures. The [evidence checker](../../art/blender/scripts/practice_verify.py) compares the route, site and collider files with the current Editor outputs before copying the import results. Resolve discrepancies before publishing a report.

### Mac builds

Each [build](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeRegression.cs) requires an unused app directory. Training tests the default scene. Arena passes just Arena_MVP as the per-build scene list. Check the packed assets and executable hashes. Keep generated players under ignored storage.

```sh
practice_batch Training PracticeRegression.Training -quit
practice_batch Arena PracticeRegression.Arena -quit
python3 art/blender/scripts/practice_verify.py builds
```

### Windowed player

The windowed check uses the arena app from this build. The QA generator verifies that the observed player matches the build hash. After rebuilding the app, repeat the check or remove the windowed claim before publishing. Open it in a window and follow [the recorded steps](../../art/evidence/Practice/MacPlayer.json) with both populations. The existing project-wide anonymous sign-in can run at startup. Keep logs, player identifiers and builds outside Git. Record the tested binary digest, observations and exit status separately. `python3 art/blender/scripts/practice_verify.py player` compares that record with the build and the local log if present. When copying the app to the working project, compare the bundle entries and run `codesign --verify --deep --strict` on the copy. Include a `localCopy` record only for a verified copy. Never carry a previous result to a different executable.

### Renderer comparison

Compare the previous 160 m scene at `e3036ee2` to the current one. The [previous measurements](../../art/evidence/Presentation/Before/) used the same Metal machine, engine, resolution and capture windows. Repeat the baseline when any of those or the comparator changes. Use a separate disposable archive of that revision with the current [FrameReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) in its Editor directory. Measure Mobile and PC there. Web used Mobile in that revision.

For a current comparison, keep the clean snapshot and shell from [Mac builds](#mac-builds). Finish the builds first. Run each recorder in its own process. The recorders exit automatically. Leave graphics and multithreaded rendering on.

```sh
measure_profiles() {
    sample="$DE_SNAPSHOT/art/evidence/Practice"
    captures="$DE_SNAPSHOT/art/renders/Practice/Populated"
    results="$DE_SNAPSHOT/results"
    mkdir -p "$sample" "$captures" "$results" || return 1
    for tier in "$@"
    do
        DE_PROFILE="$tier" practice_batch "$tier" FrameReview.MeasureBatch -force-gfx-mt || return 1
        cp "$sample/EditorFrames.json" "$results/$tier.json" || return 1
    done
    cp "$project/ArenaTools/PopulationReview.cs" "$DE_SNAPSHOT/$project/Assets/Editor/Art/" || return 1
    for tier in "$@"
    do
        DE_PROFILE="$tier" practice_batch "${tier}Crowd" PopulationReview.Measure -force-gfx-mt || return 1
        cp "$sample/Populated.csv" "$results/${tier}Crowd.csv" || return 1
        mkdir -p "$results/$tier" || return 1
        cp "$captures/"*.png "$results/$tier/" || return 1
        for frame in 30 78
        do
            DE_BATCH_PROBE="$frame" DE_PROFILE="$tier" practice_batch "${tier}Events$frame" PopulationReview.Measure -force-gfx-mt || return 1
        done
        head -n 1 "$sample/CameraBatches30.csv" > "$results/${tier}Events.csv"
        for frame in 30 78
        do
            tail -n +2 "$sample/CameraBatches$frame.csv" >> "$results/${tier}Events.csv"
        done
    done
}
measure_profiles Mobile Web Desktop
```

Check each recorder log and the pipeline name in every result. The [populated probe](../../client/Divine%20Eclipse/ArenaTools/PopulationReview.cs) samples 120 frames in each of five locations. The two Frame Debugger passes independently replay the same formation. Compare the events against the matching frame of the uninterrupted run. The batch method and limits are in [Editor rendering](qa-report.md#editor-rendering). Keep only reviewed measurements in [After](../../art/evidence/Presentation/After/) and the tier folders in [Populated](../../art/renders/Presentation/Populated/). Keep the probe out of the real Assets directory.

## Publish the evidence locally

From the repository root, review the new results and commit the Unity changes with their metadata before checking scope. The [presentation checks](../../art/blender/scripts/presentation_verify.py) compare against the committed pre-polish revision. Keep the previous fitting trials and the renderer comparison against `cde116b0` with this pass. If another pass changes the scenery, collect a new reference for it. The final documentation check resolves links against tracked files, so stage the new evidence first.

```sh
python3 art/blender/scripts/practice_verify.py gameplay
python3 art/blender/scripts/presentation_verify.py
python3 art/blender/scripts/report.py
python3 art/blender/scripts/practice_verify.py docs
```

Keep the generated [manifest](asset-manifest.md), [QA report](qa-report.md), [progress](PROGRESS.md) and [project status](../../README.md#project-status) together. The [UI review](qa-report.md#unity-ui-review) lists the UI Toolkit references, fixture and screenshots.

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
| Quality and geometry | [Quality settings](https://docs.unity3d.com/6000.7/Documentation/Manual/class-QualitySettings.html) · [LOD groups](https://docs.unity3d.com/6000.7/Documentation/Manual/class-LODGroup.html) |
| Solid surfaces | [Mesh collider](https://docs.unity3d.com/6000.7/Documentation/Manual/class-MeshCollider.html) · [Layer collision rules](https://docs.unity3d.com/6000.7/Documentation/Manual/LayerBasedCollision.html) · [CapsuleCast](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Physics.CapsuleCast.html) |
