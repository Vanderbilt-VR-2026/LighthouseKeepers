# Final Touches v69 cleanup — verification

Executed December 8, 2026 against source `29d18293ab18842f35cb15c0393c6961788c886a`. This is the Final Touches Survival preview. It is separate from Storm Watch and from the graded Sprint 5 release.

[APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-cleanup-v69-2026-12-08/LighthouseKeepers-FinalTouches-v69.apk) · [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-cleanup-v69-2026-12-08) · [Changes and six-step headset check](../../../FinalTouches/Cleanup.md).

## Results

| Check | Actual result | Evidence |
| --- | --- | --- |
| Focused Edit Mode | **48/48 passed**, zero failures | [NUnit XML](regression-edit.xml) |
| Quest quality baseline | **3/3 passed unchanged** within the Edit Mode run | `QualityBaselineTests` in the XML |
| Focused Play Mode | **20/20 passed**, zero failures | [NUnit XML](regression-play.xml) |
| Real Photon transport | Two local Unity Editors joined, swapped duties, started the watch and received both wheel pose 6 and manual lamp On states | [Transport record](transport-v69.json) |
| Android player | **0 errors / 10 warnings**, IL2CPP ARM64 | [Build](build.json), [APK verification](apk-verification.json) |
| Quest install | Success; installed APK SHA-256 matches the built APK; game closed, **not launched** | [Install receipt](install-receipt.json) |
| Public download | Anonymous HTTP 200; downloaded bytes match built and installed APK | [Download receipt](public-download.json), [checksum](SHA256SUMS.txt) |

Both headsets must use **LK-FINAL-TOUCHES5 / LK-Lab-Coop-v69**. Old v67/v68 clients cannot join this preview.

## What was exercised

The microphone test selects the real console interactable with each hand, checks three rotations per hand against the baked skin mesh, activates/deactivates transmission, releases, verifies its dock pose, and regrips with the other hand. Deep penetration tolerance is 2 mm; the handle-centre fit tolerance is 6 mm. A scaled parent and fixed-timestep following initially failed those checks; the loose microphone now preserves metre dimensions and follows in the interaction update without snapping the wrist.

The wall-store test checks all four racks against nearby solid colliders, keeps station interactables at least 0.25 m away, and verifies complete NavMesh paths from the House to the pipe, generator, bunk, radio and hand pump. It also verifies 16 renderers and no extra lights. New meshes total 12,676 triangles; this is a geometry count, not a measured Quest performance claim.

The restored-entry check loads Day 1 in Survival, checks the House spawn, running generator and unrepaired pipe, rejects active wartime or flare components, verifies muted PA narration and the wider two-light helmet setup. Music checks cover AETHER continuation, the pressure track's 30-second cue, pressure-to-crisis without restarting or fading to silence, and muted horror accents. Existing focused regressions cover manual pumping with Owen, grips, telegram privacy, floor routes, bunk bounds, beacon aiming and fuel presentation.

Three old flood-loss assertions assumed 10 seconds while the existing tuning already required 12 seconds. The tests now wait for `failWaterSustainSeconds + 0.01`; production loss rules were not changed. Retained-recording tests explicitly opt into the old narration mode, while the new default is tested separately as typed-only.

## Visual inspection

Actual Play Mode screenshots were opened and inspected, using the existing room lights and helmet beam:

- [Plumbing spares](cleanup-plumbing.png): secured shelf and hose, clear of the stair rail.
- [Generator stores](cleanup-engine.png): oil tins, fuses, belt and thermometer beside the window.
- [Bedroom stores](cleanup-bedroom.png): books, linen, tea and clock; existing bunk details retained.
- [House stores](cleanup-house.png): kettle, cups and rolled charts.
- [Left microphone grip](cleanup-mic-LeftHand.png) / [right grip](cleanup-mic-RightHand.png): capsule above the fingers, handle fitted into the wrap.

These are Editor geometry/placement views, not proof of comfort or stereoscopic readability. A failed auxiliary beacon screenshot was discarded; no new visual claim rests on it.

## Reproduction

Use Unity 6000.3.23f1. Edit Mode filter:

```text
QualityBaselineTests;FinalTouchesTests;CrewPolishTests;ArrivalBriefingTests;SurvivalModeTests;SurvivalNarrationTests
```

Play Mode filter (graphics enabled for captures):

```text
FinalTouchesPlayTests;SurvivalMusicPlayTests
```

Run each with Unity's `-runTests -testPlatform editmode|playmode -testFilter ... -testResults ...`. The evidence XML records individual cases. For live transport, open an isolated matching-source second Editor, host/join via crew code, swap duties, start the watch and check both pose samples as recorded in the JSON. This establishes transport for those actions only.

Build from the recorded commit with `LK_APK_OUTPUT` pointing at a fresh path, Android selected, and `-executeMethod LighthouseKeepers.Editor.OneLighthouseM4.Build`. The pipeline validates the actual APK's VR manifest, ZIP and signing. The recorded source status contains only importer whitespace changes; reviewed Android serialization churn was restored after building. The install also inspected packaged IL2CPP metadata for the v69 identity/new classes and absence of the archived wartime runtime classes.

## Boundaries

No natural two-headset watch, worn-controller acceptance, audible balance assessment or sustained 72 Hz profile was performed in this pass. The headset was installed without launching, as requested. The manual lamp's wider coverage, microphone reach and stereo hand fit still need the linked six-step headset check. Historic Final Touches evidence remains in its original directories; passing counts from different runs are not combined.

The archived experiment is preserved under tag `archive/wartime-opening-2026-12-08` (the two working branches were removed after verifying the tag) with closed, unmerged PR #153 and its marked v68 prerelease. The new preview does not change GitHub's `sprint5-final` Latest release or merge PR #152.
