# Hands in motion

Open the [frame viewer](index.html) from this checkout. Pick a champion, choose Run or Walk and press play. Step between the end pose and the first pose to inspect the seam. Both angles show the **same** instant. The [review reel](motion-review.mp4) includes close-ups that follow both hands and a chapter for each champion.

[Watch the change in 18 seconds](before-after.mp4) · [English captions](before-after.vtt)

Compare Zeus at 0:00, Neith at 0:06 and Anubis at 0:12. The two cameras match. Each chapter plays the original and revised runs together at full and half speed, then holds frame 07. Items and armor can cross the far hand in projection during the swing. Check the second angle in the viewer to distinguish an overlap on screen from a contact.

[Original, branch start and revised](running-pose-history.png) · [Side-by-side comparison](before-after.png) · [Zeus](zeus-comparison.png) · [Neith](neith-comparison.png) · [Anubis](anubis-comparison.png)

The original pose comes from `5aa754b4`. This branch started at `5b1a50da`, which already had a partial hand correction. The comparison stills and inspection holds use frame 7 of the run, with the same camera, lighting and phase. The moving comparisons show all 18 distinct poses. The original did not have a separate Walk take.

## What changed

- The [locomotion solver](../../art/blender/scripts/gait.py) swings an arm against the same-side leg, bends the elbow and rolls the grip inward. The thumb stays on the upper side of the hand. The [hand geometry](../../art/blender/scripts/form.py) and the [grip fitting](../../art/blender/scripts/fittings.py) distinguish a loose hand from a hand holding an object. The fingers are modeled in their pose. There is no runtime finger tracking.
- At 30 frames per second the run lasts 18 intervals, and the walk lasts 32. Their closing poses repeat the first frame. Playback omits that duplicate. Both clips stay in place. The running pace follows the class. The walk is authored for 1.425 m/s. This is a reference speed for animation.
- Poseidon, Anubis, Viracocha and Pachamama also have a corrected resting grip to avoid an upward palm during blends. A wider path keeps Ares's free hand clear of his thigh armor. The [Blender scenes](../../art/blender/source) and [exporter](../../art/blender/scripts/locomotion.py) are the source.

## Choose one Unity package

Use Unity **6000.7.0f1** and a clean copy of the game. Choose **Assets → Import Package → Custom Package** and review the replacement list. Both files carry the same poses. Import only one. Neither one edits game logic.

- **[Release package](divine-eclipse-release.unitypackage)** for the current game. Its 56 assets include 16 humanoid models, 16 runs, four corrected idles, four matching prefabs and 16 new standalone Walk clips. Existing controller files stay unchanged. [A batch import](checks/release-import.json) on a disposable copy of `e9b781b4` matched every included file and GUID. [The arena contact sheet](checks/release-arena.jpg) shows all 16 characters at rest. The game's existing validator exercised 160 states, including each Run, and confirmed 48 ability releases. Select the Walk clip in the Project window to preview it.
- **[Animation review package](divine-eclipse-motion.unitypackage)** for playing all 32 cycles in the Animator. This version also replaces 16 controllers to add explicit `DE_<God>_Anim_Walk` states. See the [72 paths and GUIDs](checks/package.json) and [screening build](checks/web-build.json). The WebGL build had one Dashboard warning on the unlinked screening copy. [ImportReview](../../client/Divine%20Eclipse/Assets/Editor/Art/ImportReview.cs) expects exactly ten states per controller, so use the release package for that check.

[PracticeActor](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeActor.cs) and [PrologueCast](../../client/Divine%20Eclipse/Assets/Scripts/Menu/Prologue/PrologueCast.cs) select Run while moving. In the game, slower travel uses the same run at a different playback rate. Using a separate Walk at runtime would also require a corresponding ground-contact track in [SupportImport](../../client/Divine%20Eclipse/Assets/Editor/Art/SupportImport.cs) and [PoseFooting](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PoseFooting.cs). The product checkout and its distributed builds are unchanged.

## Checks

The [summary](checks/totals.json) combines measurements on the source rigs and on Humanoid imports in a disposable Unity project. A positive vertical component of a palm normal would point up. A positive inward component points toward the body. A negative hand-to-ankle correlation indicates opposite swing.

| Read this | What was measured |
| --- | --- |
| [Unity cycles](checks/unity.csv) | 12,864 hand samples. Highest upward component −0.09288, minimum inward component 0.96622 and minimum thumb height component 0.17407. No measured jump at either loop seam. |
| [Unity transitions](checks/blends.csv) | 101,504 hand samples between Idle, Walk and Run, both directions. The highest upward component was −0.01448. |
| [Blender](checks/blender.json) | Running elbow bend 81.7–88.6°. Walking elbows relax, with more bend where a weapon needs support. Maximum wrist bend measured 5.28° in Blender and 5.29° in Unity. The weakest opposing swing in Unity was −0.961. |
| [Fingers](checks/fingers.csv) | Distances to the holding surface were at most 3.01 mm for fingers and 5.15 mm for thumbs. The grip pivot stayed with the item. |
| [Baked skin](checks/skin.json) | Zero intersections in 378,348 selected pairs over 5,556 sampled poses. The separate Blender check also covered 144 other actions. |
| [Ground contact](checks/arena.csv) and [staff tips](checks/ferrules.csv) | Unity sampled Idle and Run on the arena route, including Inca stairs. The largest measured foot gap was below 0.007 mm. Staff ends were within 0.008 mm of the surface. This checks height at those poses. Walk received the source contact and Unity motion checks. |
| [Frame bounds](checks/frames.json) and [visual review](eye-review.md) | 16 champions × 2 angles × (19 run poses + 33 walk poses). Compare the opposite camera when weapons overlap the silhouette. |

The [intro](films/intro.mp4) and [tutorial](films/tutorial.mp4) were captured again in the test project. The [shot list](films/shot-index.json), [contact sheet](films/contact-sheet.jpg), [intro inputs](films/intro-actions.txt) and [tutorial inputs](films/tutorial-actions.txt) document the recordings. See [the release notes for this presentation](../README.md) for how to replay the gameplay excerpts.

## Repeat on a clean checkout

Use Blender 5.2, Python with the dependencies in the [showcase instructions](../README.md), FFmpeg and the project's pinned Unity Editor. Keep the disposable directory names below. The Unity scripts check their working directory.

1. From the repo root, run `blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python presentation/tools/gait_review.py -- --output .work/gait/test` to solve and verify the sources without saving scenes. To export, use `--save --output .work/gait/release` instead. Also run the same command with `-- --baseline` in place of the output arguments to measure `5b1a50da` independently of the working files. The save step **replaces the 16 source .blend files** and stages FBX files under the presentation workspace.
2. Create `presentation/.work/studio` and expand `git archive 5b1a50da "client/Divine Eclipse/Assets" "client/Divine Eclipse/Packages" "client/Divine Eclipse/ProjectSettings" "client/Tools/export_journey.py"` there. Open only the archived project in Unity. In Edit Mode, open `Assets/Scenes/Menu.unity`. Set `cast` to all 16 names separated by single spaces. Take the original measurement with `DivineEclipse.Art.ArtPipeline.ReviewTravel(cast, false, "source")`.
3. Run the [projection](../tools/TravelProjection.cs), [transition](../tools/TravelBlends.cs) and [skin](../tools/TravelSurfaces.cs) scripts through Unity CLI in this order. Use `TravelProjection.Import(cast,"full")`, `TravelProjection.Measure(cast,"unity")`, `TravelBlends.Test(cast,"blends")`, `TravelSurfaces.Bake(cast)` and `TravelSurfaces.Package(cast)`. The CLI accepts a file, an entry point and JSON arguments. For example, from the disposable project with `P` set to the absolute presentation directory, use `unity command script run -- --file "$P/tools/TravelSurfaces.cs" --entry TravelSurfaces.Bake --args "[\"$cast\"]" --timeout 600`. The package step replaces the existing export. A fresh import can assign new GUIDs to Walk. Regenerate the manifest in step 6 when you export again.
4. In `presentation/`, run `python tools/letters.py` to prepare the fonts. Run Blender with `--background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/verify_surfaces.py`. Run it again with `--python tools/travel_camera.py --` for both views of every pose. Run `python tools/motion_checks.py` for the elbow labels, then `python tools/queue_motion.py`. Repeat the measurement command to include the frame checks. The frame viewer uses the resulting [contact sheets](frames/).
5. For the three comparisons, run the camera with `-- --quality close --heroes Zeus Neith Anubis --clips Run --frames 6`. Repeat once with `--baseline` and once with `--archive`. Run `python tools/review_motion.py comparisons history`. For the 18-second movie, also render both versions using `--quality close --yaw -52 --heroes Zeus Neith Anubis --clips Run` without the frame filter, once with `--archive` and once with the revised source. Then run `python tools/stride_pair.py`.
6. For a separate WebGL screening, `python tools/projection_room.py --stage` expands a fresh project, verifies the package against the destination and installs its contents there. After building, repeat without `--stage` to verify every asset against the package.

### Verify the release variant

From `presentation/`, run the steps below. The [release checker](../tools/release_motion.py) creates a disposable copy of the tracked project at `e9b781b4`. Set `UNITY_EDITOR` if the Mac editor is installed at a different location. The script checks the complete imported files, preserves the controller bytes, runs the game's validator and assembles the idle screenshots. Resume an interrupted check only with the same archive. If the package changes, move the old `.work/release-audit/` aside and stage a clean copy. The importer saves the archive digest. Both validation and `--check` reject a different archive. After a successful validation, `--check` refreshes [the JSON report](checks/release-import.json) and [the contact sheet](checks/release-arena.jpg) from the saved result without reopening Unity.

```sh
python tools/release_motion.py --build
python tools/release_motion.py --stage
python tools/release_motion.py --import-assets
python tools/release_motion.py --validate
```
