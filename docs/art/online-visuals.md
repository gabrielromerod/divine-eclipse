# Online visual verification

## Scope and workflow

Work from the clean local branch `art/online-visuals` at `42474a78`. Verify a scene-derived map with north at the top, a full champion draft and real-stage loading artwork, then calibrate the resting and running grips on Horus and Raijin. Check all sixteen, regenerate the affected films and record the results. The release owner integrates changes and verifies Android.

Use only this worktree’s Unity Editor, the installed Blender executable, FFmpeg and local scripts. Keep imported caches, temporary frames and Unity logs under ignored paths. No phone, browser, network accounts or wallet operations are involved.

## Field map

The reduced tutorial strips out all roads and most landmarks. The atlas now photographs the full Arena_MVP scene in Edit Mode, looking north-up over the exact 160 m extent. The full scene layout supplies 153 trail segments, the five sanctuary pins and four altar pins. The white marker comes from the current training actor. Tapping the field uses the arena’s own region classifier. The same four realm buttons remain available for keyboard and controller input.

Use **Divine Eclipse → Journey → Photograph training atlas** from Menu whenever terrain or landmark geometry changes. The checked-in 1,024 px texture sits under Assets/Resources/Journey. The Egyptian river is west of the sanctuary, the pond lies to the east and the stream runs between the southern terraces. Reviewed captions against those positions. The map is visible from step six onward through all four region exercises.

Unity 6000.7.0f1 Play Mode completed all 37 lessons using JourneyRecorder’s training-phone, training-tablet and training-desktop tasks. Its text layout audit reported zero rows at all three sizes. The [map evidence](../../art/evidence/online/visuals/map/) contains each view and the course logs. These are Play Mode render targets. Physical device captures are pending.

## Lobby and wallet

The online draft uses the existing combat catalog, unlock checks and four KitRows actions for each preview. The full safe area holds Back, the roster, invocation art, the champion’s pantheon, the funding clock, actions, lock and skip. Noticed pre-existing cropped invocation artwork on Raijin and other tall champions. Reframe with the hand batch before the final review.

The connecting, signing and confirming stages come from the optional JourneySurface.WalletStage delegate. Without an explicit operation the overlay uses the current flow message and never advances by elapsed time. The rotating halo and particles are decorative. The release owner wires the delegate to the transport.

[Play Mode evidence](../../art/evidence/online/visuals/screens/) uses JourneyRecorder.Start with visuals-phone, visuals-tablet and visuals-desktop. The disposable local fixture inspected all sixteen champions, checked four localized abilities per champion, opened and declined the Back prompt, kept the assignment, injected all three operation names, removed them to verify fallback text, then checked that the declined-payment state removes the overlay. All three runs passed the text layout audit. These captures exercise presentation only. They establish no wallet, network or phone result.

## Hand calibration

Check Horus and Raijin in the installed Blender in background mode, using the shared skeleton. Sample both palms on all idle and run keys and inspect the skinned geometry before writing a source or an FBX. Then re-import the affected clips through Unity, review the motion and regenerate the key art and both films.

Measured both hands at every authored key on the shipping Humanoid. Horus’s old run reached 0.9999 in the upward direction. Its revised run stayed at or above 0.8026 inward, with no more than 3.26° of wrist bend. Raijin’s run stayed at or above 0.9703 inward, with no more than 3.21° of bend. The four clips passed the existing Blender triangle-intersection check. Both avatars had 22 mapped bones.

While calibrating, the constant axes of the new idle poses vanished in FBX. A Blender readback reproduced the straightened elbow. Requiring all bones on the champion rig to retain their constant channels restored the original angle. Readback and the Unity checks agreed. See [all original clips](../../art/evidence/online/visuals/hands/before/measured.csv) and [calibration](../../art/evidence/online/visuals/hands/calibration/measured.csv). A dot product of one means the palm points directly inward or directly up, respectively. A small vertical component reflects movement of the arm.
