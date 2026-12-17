# Art production

Read the [root instructions](../AGENTS.md), [Unity instructions](../client/AGENTS.md), [style guide](../docs/art/style-guide.md), [pipeline](../docs/art/pipeline.md) and [progress record](../docs/art/PROGRESS.md) first.

- Run Blender headlessly from the repository root. Edit generators in `blender/scripts/`. Keep editable sources in `blender/source/` and review images in `renders/`. Keep .blend files outside Assets.
- Use one meter per Unity unit, Y up and −Z forward. Use the shared Humanoid skeleton, in-place motion, two weights per vertex and at most two materials. Verify normals, scale and foot contacts after import.
- Use the Editor tools in `client/Divine Eclipse/Assets/Editor/Art/` for prefabs, import settings, scenes and validation. Keep metadata with each Unity asset. Never hand-edit scene YAML.
- Derive slot names from the glossary. Preview geometry has no authority over combat. The [full-roster art decision](../docs/decisions/2026-12-16-full-roster-art.md) authorizes 16 art sets. The [presentation pass](../docs/decisions/2026-12-16-presentation-polish.md) updates all sixteen while preserving timing and the 22 mapped joints. Check both Blender and Unity motion and update support profiles when geometry changes. Never change the playable roster or gameplay from an art task.
- Use the [arena preview](../docs/art/pipeline.md#preview-the-arena) for visual QA. Keep display code in `Assets/Scripts/Visuals/`. Game code supplies event times, owners, progress, radius and tier. Run the presentation checks after changing shadows, support geometry or springs. After layout changes test the baked NavMesh with both closures open, blocked and restored. Verify lighting and displays on a saved scene.
- Record external operations before running them. Check existing results before resuming, update the checklist per asset and report failed checks. Commit only the intended batch. Leave builds and caches untracked.
