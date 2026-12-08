# Doors and crew — executed verification

Final Touches / PR #152. Source network **LK-FINAL-TOUCHES3 / LK-Lab-Coop-v66**. Built APK/install receipts are included below; installation does not establish headset acceptance.

## Results

| Check | Result and scope |
| --- | --- |
| Final Edit Mode audit | **55 passed, 0 failed** in `editmode.xml`. Includes door authority/expiry, pose encoding/interpolation, observer wall/ceiling clearance, avatar rig/roles, crew fittings, distinct bunk votes, command replay validation, proximity-voice gain and unchanged **QualityBaselineTests 3/3**. |
| Scene Play Mode/regressions | **28 passed, 0 failed** in `playmode.xml`. Three doors grip/open/regrip/close/push, solid closed leaf, clear glass, aperture sound exposure, replicated angles, invalid snapshots, two uniforms, real NavMesh stairs, existing pump/tool/light/replica/body regressions. |
| Stair traversal | `traversal.json`: **6,180 samples**, 1.4 m and 1.9 m eye heights, House through Floors 1–4 and back. Foot support checked against physical geometry. The maximum ankle offset includes a lifted/swinging stair step, not just standing clearance. |
| Uniform inspection | `uniform-capture.xml`: **1 passed** after the main run. `keeper-and-machinist.png` uses an explicitly added neutral inspection key to show the clothing. It is not evidence of shipped room brightness. |
| Actual Photon connection | `transport-result.json` and `transport-events.jsonl`: two independent Editors joined a real room, assigned Keeper/Machinist, entered the watch, carried floor/stature to both clients, rejected a distant grip, accepted guest grip/open and host regrip/close, and agreed on outage/restored helmet-lamp state. Staged tracked transforms; no worn headsets. |
| Door voice filtering | `door-audio-routing.json`: the actual proximity-voice component, using a synthetic playback source and live remote poses. Closed leaf: occluded, gain 0.55, low-pass about 1.8 kHz. Open leaf: clear, gain 1, about 19.9 kHz. Editors remained muted; no audible balance claim. |
| Previous crew checkpoint | [CrewPolish](../CrewPolish/README.md): 20 Edit Mode and 25 Play Mode passes for touch telegram, both walkie grips, bunks/Owen, helmet lights, coastal surge and existing systems. |

The first live transport attempt exposed `CoopCommandWindow` still rejecting the newly declared door action. Body contact worked, but remote grip did not. The action bound was corrected; existing all-action/replay tests pass in the final audit. The transport fixture also now holds the final hand pose long enough for its sampled pose to arrive before releasing. The final recorded run completed without manual intervention.

Images in this folder were opened and inspected. Gallery images use the game view; the uniform image is the inspection-light exception above. No capture cameras or lighting changes were saved to scenes. Quest settings and the substance of QuestQuality.md are unchanged. No extra realtime helmet lights were added.

## Reproduce

From this worktree, with Unity 6000.3.23f1 and the Editor muted:

```sh
Unity -batchmode -nographics --burst-disable-compilation -projectPath "$PWD" -runTests -testPlatform EditMode -testFilter 'CrewDoorAndPoseTests;CrewHumanoidAvatarTests;CrewAvatarRoleTests;CrewPolicyTests;CrewPolishTests;CoopBedVotesTests;QualityBaselineTests;CoopCommandWindowTests;CrewSpatialVoiceTests' -testResults /tmp/crew-edit.xml -logFile /tmp/crew-edit.log
Unity -batchmode -projectPath "$PWD" -runTests -testPlatform PlayMode -testFilter 'CrewTraversalDoorTests;FinalTouchesPlayTests;HeadlampPlayModeTests;WatchReplicaTests;NetworkPracticeFreezeTests;LocalKeeperBodyTests' -testResults /tmp/crew-play.xml -logFile /tmp/crew-play.log
```

Use a separate project copy for the second Editor. Open each with `-executeMethod LighthouseKeepers.Editor.CrewTransportEditor.OpenLobby`; it mutes the Editor. With both Pipeline endpoints running, use `python3 Tools/FinalTouches/verify_crew_transport.py --peer /path/to/isolated/peer`. This test opens its own lobby room, stages controllers and power state, and exits Play Mode afterward. It does not launch Android or exercise a full natural watch.

## Still unverified

Two-Quest controller feel, stereo glass visibility, real voice-chat sound balance, natural stair/crouch motion, full shared-rest play and sustained Quest CPU/GPU performance. Observer clearance cannot promise zero skin intersections in every possible physical pose. [Eight-step headset check](../../../FinalTouches/HeadsetTest.md).

The build record lists eight changed `.meta` files at capture time. They were Unity-generated trailing whitespace only. Existing build preprocessors also touched capture-profile stripping, URP prefilter/cache records and preload bookkeeping; reviewed changes were restored after packaging. `source-normalization.json` records each file and both hashes. The APK gameplay source is the committed implementation, not an unrecorded patch.

## Delivered APK

Built from `790d5841f411f1cc387f6874301f3c3b873d2beb` with Unity 6000.3.23f1, IL2CPP ARM64: 0 errors / 10 warnings. Actual APK VR manifest, ZIP, signing and packaged protocol checks passed. Installed on Quest 3 without launching; installed and anonymous-download SHA-256 match `c5a3352144cd59ecf7e4967f6c1cb95eedcb63239143128dad7c79bb77bd2647`.

[Download](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-crew-doors-2026-12-08/LighthouseKeepers-Crew-Doors.apk) · [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-crew-doors-2026-12-08). Local file: `~/Downloads/LighthouseKeepers-Crew-Doors/LighthouseKeepers-Crew-Doors.apk`. `build.json`, `apk-verification.json`, `install-receipt.json`, `public-download.json` and `SHA256SUMS.txt` record the handoff. No player launch or new on-headset gameplay test occurred.
