# Online visual verification

## Scope and workflow

Work from the clean local branch `art/online-visuals` at `42474a78`. Verify a scene-derived map with north at the top, a full champion draft and real-stage loading artwork, then calibrate the resting and running grips on Horus and Raijin. Check all sixteen, regenerate the affected films and record the results. The release owner integrates changes and verifies Android.

Use only this worktree’s Unity Editor, the installed Blender executable, FFmpeg and local scripts. Keep imported caches, temporary frames and Unity logs under ignored paths. No phone, browser, network accounts or wallet operations are involved.

## Field map

The reduced tutorial strips out all roads and most landmarks. The atlas now photographs the full Arena_MVP scene in Edit Mode, looking north-up over the exact 160 m extent. The full scene layout supplies 153 trail segments, the five sanctuary pins and four altar pins. The white marker comes from the current training actor. Tapping the field uses the arena’s own region classifier. The same four realm buttons remain available for keyboard and controller input.

Use **Divine Eclipse → Journey → Photograph training atlas** from Menu whenever terrain or landmark geometry changes. The checked-in 1,024 px texture sits under Assets/Resources/Journey. The Egyptian river is west of the sanctuary, the pond lies to the east and the stream runs between the southern terraces. Reviewed captions against those positions. The map is visible from step six onward through all four region exercises.

Unity 6000.7.0f1 Play Mode completed all 37 lessons using JourneyRecorder’s training-phone, training-tablet and training-desktop tasks. Its text layout audit reported zero rows at all three sizes. The [map evidence](../../art/evidence/online/visuals/map/) contains each view and the course logs. These are Play Mode render targets. Physical device captures are pending.

## Lobby and wallet

The online draft uses the existing combat catalog, unlock checks and four KitRows actions for each preview. The full safe area holds Back, the roster, invocation art, the champion’s pantheon, the funding clock, actions, lock and skip. The [reframed portrait set](../../art/evidence/online/visuals/hands/invocations.png) keeps crowns, boots and weapons inside each image.

The connecting, signing and confirming stages come from the optional JourneySurface.WalletStage delegate. Without an explicit operation the overlay uses the current flow message and never advances by elapsed time. The rotating halo and particles are decorative. The release owner wires the delegate to the transport.

[Play Mode evidence](../../art/evidence/online/visuals/screens/) uses JourneyRecorder.Start with visuals-phone, visuals-tablet and visuals-desktop. The disposable local fixture inspected all sixteen champions, checked four localized abilities per champion, opened and declined the Back prompt, kept the assignment, injected all three operation names, removed them to verify fallback text, then checked that the declined-payment state removes the overlay. All three runs passed the text layout audit. These captures exercise presentation only. They establish no wallet, network or phone result.

## Hand calibration

Calibrated the shared skeleton with Horus and Raijin in Blender and checked the exported poses in Unity before updating the other fourteen sets.

Measured both hands at every authored key on the shipping Humanoid. Horus’s old run reached 0.9999 in the upward direction. Its revised run stayed at or above 0.8026 inward, with no more than 3.26° of wrist bend. Raijin’s run stayed at or above 0.9703 inward, with no more than 3.21° of bend. The four clips passed the existing Blender triangle-intersection check. Both avatars had 22 mapped bones.

While calibrating, the constant axes of the new idle poses vanished in FBX. A Blender readback reproduced the straightened elbow. Requiring all bones on the champion rig to retain their constant channels restored the original angle. Readback and the Unity checks agreed. See [all original clips](../../art/evidence/online/visuals/hands/before/measured.csv) and [calibration](../../art/evidence/online/visuals/hands/calibration/measured.csv). A dot product of one means the palm points directly inward or directly up, respectively. A small vertical component reflects movement of the arm.


## All sixteen champions

[Unity measurements](../../art/evidence/online/visuals/hands/after/measured.csv) cover both palms on all 73 idle and 19 run samples for every champion, including both endpoints. All 2,944 samples face inward. Each avatar has 22 mapped bones. The corresponding [Blender JSON reports](../../art/evidence/online/visuals/hands/) record the initial and corrected values and the geometry checks, which found no intersecting groups on these samples.

| Unity contact sheet | Least inward | Most upward | Peak wrist bend |
| --- | ---: | ---: | ---: |
| [Zeus](../../art/evidence/online/visuals/hands/after/Zeus.jpg) | 0.8878 | 0.0568 | 3.24° |
| [Poseidon](../../art/evidence/online/visuals/hands/after/Poseidon.jpg) | 0.8026 | 0.0732 | 5.23° |
| [Ares](../../art/evidence/online/visuals/hands/after/Ares.jpg) | 0.8887 | 0.0651 | 3.26° |
| [Athena](../../art/evidence/online/visuals/hands/after/Athena.jpg) | 0.9702 | -0.0294 | 3.21° |
| [Ra](../../art/evidence/online/visuals/hands/after/Ra.jpg) | 0.8878 | 0.0568 | 3.24° |
| [Horus](../../art/evidence/online/visuals/hands/after/Horus.jpg) | 0.8026 | 0.0732 | 3.26° |
| [Neith](../../art/evidence/online/visuals/hands/after/Neith.jpg) | 0.8887 | 0.0651 | 3.24° |
| [Anubis](../../art/evidence/online/visuals/hands/after/Anubis.jpg) | 0.8878 | 0.0568 | 8.77° |
| [Tsukuyomi](../../art/evidence/online/visuals/hands/after/Tsukuyomi.jpg) | 0.8878 | 0.0568 | 3.26° |
| [Raijin](../../art/evidence/online/visuals/hands/after/Raijin.jpg) | 0.9702 | -0.0294 | 3.21° |
| [Susanoo](../../art/evidence/online/visuals/hands/after/Susanoo.jpg) | 0.8887 | 0.0651 | 3.26° |
| [Amaterasu](../../art/evidence/online/visuals/hands/after/Amaterasu.jpg) | 0.8878 | 0.0568 | 3.25° |
| [Inti](../../art/evidence/online/visuals/hands/after/Inti.jpg) | 0.8878 | 0.0568 | 3.25° |
| [Viracocha](../../art/evidence/online/visuals/hands/after/Viracocha.jpg) | 0.9833 | 0.0418 | 5.23° |
| [Supay](../../art/evidence/online/visuals/hands/after/Supay.jpg) | 0.9876 | -0.0190 | 3.28° |
| [Pachamama](../../art/evidence/online/visuals/hands/after/Pachamama.jpg) | 0.7949 | 0.1034 | 8.73° |

The moving staff correction on Andean steps used to bend the wrist to reach the ground. The revised correction moves the shoulder first. Including the lower shaft in the contact sample also resolves clipping on Anubis. The largest recorded absolute foot gap was 0.00596 mm and the [largest staff gap](../../art/evidence/online/visuals/hands/after/staffs.csv) was 0.00477 mm. These figures describe the sampled poses and surfaces in the Editor. Other slopes, animation transitions and physical devices still need separate checks.

## Films

The two video files tracked at the start of this review were the opening film and the tutorial. Both were recorded again in the Menu scene with the updated characters. There was no additional trailer video in the repository.

| Film | Captured in Unity 6000.7.0f1 | Evidence |
| --- | --- | --- |
| [Opening](../../art/renders/cinematic/intro.mp4) | 80 seconds, 1,920 frames at 1920 × 1080, 26 shots, 16 spoken lines | [Contact sheet](../../art/renders/cinematic/contact-sheet.jpg) · [Probe](../../art/renders/cinematic/intro-capture.json) |
| [Training](../../art/evidence/ui/tutorial.mp4) | 399.750 seconds, 9,594 frames at 1280 × 720, 37 lessons completed with scripted input | [Contact sheet](../../art/evidence/online/visuals/tutorial-contact.jpg) · [Actions](../../art/evidence/ui/tutorial-actions.txt) · [Probe](../../art/evidence/ui/tutorial-capture.json) |

For a repeat capture, use the current training narration, [script](../../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt) and [synchronized simulation](../../client/Divine%20Eclipse/Assets/Resources/Journey/Simulation.json). In the Editor, call `DivineEclipse.Tools.JourneyRecorder.Start("intro")` and wait for PASS before starting `"tutorial"` in the same way. Run `python client/Tools/export_journey.py intro` and `python client/Tools/export_journey.py tutorial` from the repository root with the existing narration environment. The recorder allows two configured altar intervals in addition to approach time. The altar exercise took 34.17 seconds with 15-second intervals.

Both H.264 recordings played through an FFmpeg decode check at 24 fps with stereo AAC at 48 kHz. The [UI audit](../../client/Tools/audit_ui.py) verified all 53 voice recordings against the release text, digests and subtitles. The tutorial capture had no layout violations. The Editor reported no current compilation or console errors before it closed. The recordings use scripted Editor input and local simulation. They provide no evidence of network, transaction or Android behavior.
