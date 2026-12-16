# Art production pipeline

Start with the [style guide](style-guide.md), [checklist](PROGRESS.md), [asset manifest](asset-manifest.md) and [art instructions](../../art/AGENTS.md). Keep all outputs local. Run one generator at a time because Blender and the Editor update the same checklist.

## Author and export

Run from the repository root. The following commands reproduce a character from source. Use them only when changing the relevant asset. They overwrite its authored exports and proofs.

```sh
BLENDER=/Applications/Blender.app/Contents/MacOS/Blender
generate_art() {
    "$BLENDER" --background --factory-startup --python-exit-code 1 \
        --python art/blender/scripts/generate.py -- "$@"
}
generate_art release Zeus
generate_art details Zeus
```

[generate.py](../../art/blender/scripts/generate.py) dispatches each target. The Blender installation supplies NumPy and OpenImageIO. No external art, typefaces or generator services are used. The [catalog](../../art/blender/scripts/catalog.py) reads the design tables, maps the two English asset aliases and writes PNGs without external fonts.

| Target | Output |
| --- | --- |
| `preview God` | Quick camera review, atlas, portrait and measurements |
| `check God` | Mesh contact sampling before committing a final source |
| `release God` | Build, save .blend, export FBX, inspect geometry and render the entire motion sequence |
| `audit God`, `motion God Run`, `show God`, `export God` | Repeat a specific step against the saved source |
| `details God` | Author masks and icons for a single god |
| `signals All`, `ui All` | Generate the extended roster after the four original sets exist |
| `proofs fx` | Make the contact sheets after Unity has captured effects |
| `arena kit` | Regenerate the full module library, source gallery, atlases and Editor catalog |

Use [form.py](../../art/blender/scripts/form.py) for geometry, texture islands, UV details and exports. The shared [rig and motion](../../art/blender/scripts/motion.py) use meters and 30 samples per second. The forward axis is −Z and up is Y in the export. The static export bakes the axis conversion into the meshes. The skin retains its inverse bind transforms. [Cycles cameras](../../art/blender/scripts/studio.py) render the same light rig for all portraits and review images. Keep every .blend in [source](../../art/blender/source).

## Import into Unity

From [the project](../../client/Divine%20Eclipse) run `unity status`. Reuse a clean Editor when available. Otherwise run `unity open "$PWD" --wait --batchmode` in a separate session, then `unity status --until-ready --timeout 300` and `unity command editor set_auto_tick --enabled true`. Keep graphics enabled for the capture tests. Check the console before and after each change. For edited scripts request `unity command script recompile` and check `unity command script recompile_status` until complete.

Use the [Editor tools](../../client/Divine%20Eclipse/Assets/Editor/Art) on a saved scene outside Play Mode. `BuildArena` replaces Arena_MVP. Keep SunTrial and build settings untouched. The following example targets one character.

```sh
unity command console status
unity command script eval 'return DivineEclipse.Art.ArtPipeline.BuildChampion("Zeus");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.TestChampion("Zeus");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.BuildEffects("Zeus");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.TestEffects("Zeus");'
unity command script eval 'return DivineEclipse.Art.ArtPipeline.ImportIcons("Zeus");'
unity command console status
```

The importer reconstructs the reference T pose from the inverse bind matrices, maps 22 Humanoid bones, extracts native clips, sets three loops and disables root motion. Select animation states by their full clip names. The server retains movement authority. [Ability previews](../../client/Divine%20Eclipse/Assets/Editor/Art/AbilityPreviews.json) store per-slot presentation choices. Edit [signals.py](../../art/blender/scripts/signals.py) to persist a change through regeneration. A preview has no authority over collision or rewards.

For a full arena assembly, call `BuildKit()`, `BuildArena()` and `TestArena()` in order. The Editor restores the previous clean scene after assembly and review. Save metadata with assets. The [QA report](qa-report.md) describes what each measurement covers.

## Publish the evidence locally

Run `python3 art/blender/scripts/report.py` from the root after validating all outputs. Review regenerated links, the video-frame contact sheets and each grid. Record the result in [PROGRESS](PROGRESS.md) before moving on. Use a clean import and macOS build for integration changes. Keep the build, logs and disposable imports out of Git. Never commit user settings or unrelated edits.
