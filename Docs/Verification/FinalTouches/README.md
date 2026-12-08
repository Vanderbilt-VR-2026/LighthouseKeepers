# Final touches verification

Current v65 pump/telegram/lighting follow-up: [Polish evidence and APK receipts](Polish/README.md). The v64 results below are retained as history.

Branch `final-touches`, based on merged Sprint 5 `fd1dd849`. Network **LK-FINAL-TOUCHES1 / LK-Lab-Coop-v64**. Unity 6000.3.23f1, muted Editor. Main checkout and Sprint 5 are not edited.

## Executed

- Edit Mode: **37 passed, 0 failed**, including unchanged QualityBaselineTests **3/3**, physical-stroke rules, expiry/competing operator, input validation, hysteresis, starter timing and compressed transport checks. See `edit-final.xml`.
- Play Mode: **19 passed, 0 failed**. Actual scene pump lowers the FloodController without power; Owen navigates to the real handle, completes strokes, releases after recovery and returns to station work. Continuous high water still loses after the configured window; retry resets it. Both authored hand prefabs retain their wrist rotation with the walkie and return it to the belt. Door/stair routes reach Floors 2–4. Existing briefing, powered lighting, arrival instructions, walkie pickup and watch replica checks pass. See `play-final.xml`.
- A final capture/route pass: **1 passed, 0 failed**, after improving the screenshot camera's position relative to the existing pooled room light. See `capture-final.xml`.
- Host/guest state roundtrip includes pump holder, cycle count, handle phase and recovery state. Invalid pump snapshots are rejected; retry clears ownership. The actual compressed snapshot is **1,500 bytes**, within the unchanged 4,096-byte wire budget (4,914 bytes before compression, under the 8,192-byte sample limit).
- Viewed all five PNGs here. `pump-detail.png` shows the installed pump, separate gauge and clear instruction plate; `pump-owen.png` shows a working stroke under the headlamp; `route-house.png` shows the door route. Left/right walkie images use the shipping hand meshes with controlled Editor inputs. These are ordinary game renders, not the cinematic poster pipeline.
- Source scenes, Quest pipeline/renderer, quality defaults and QuestQuality.md are unchanged. An automatic Unity rewrite of FishermanSurface.mat was removed from this worktree's diff.

Two old verification assumptions were corrected: raw JSON was incorrectly compared with the compressed wire limit, and the radio retry test created a legacy watch whose configuration today's guest correctly rejects. The tests now exercise the actual batch and a host with the scene's current configuration. No transport limits or snapshot validation were weakened.

## Reproduce

From the worktree, use Unity's `-batchmode -runTests -testPlatform EditMode` with `-testFilter 'FinalTouchesTests;TimedStarterTests;CoopCommandWindowTests;CrewAvatarRoleTests;QualityBaselineTests;LatestSampleBatchTests'`. For Play Mode use `-testPlatform PlayMode -testFilter 'FinalTouchesPlayTests;WatchReplicaTests;SurvivalNarrationPlayTests'`. Supply `-projectPath`, `-testResults` and `-logFile`. Do not use `-nographics` for the screenshot tests.

## Not yet verified

No live two-headset session or headset playthrough is claimed. Hand comfort, perceived starter timing, arrow readability in stereo, pump reach/effort and sustained Quest CPU/GPU time need the checklist in `Docs/FinalTouches/HeadsetTest.md`. Editor state replication is not live network acceptance. This was a focused regression pass, not the entire historical suite.

## APK and installation

Built from clean commit `dab9ed7b664ca353f328c07a7b39962ac0b57fcf` with Unity 6000.3.23f1, IL2CPP ARM64, the existing lobby and Lab shipping scenes: **Succeeded, 0 errors, 10 warnings**. `apk-verification.json` records the actual packaged VR launch manifest, OpenXR/IL2CPP libraries, ZIP CRC and signing checks. The APK is 127,923,003 bytes; SHA-256 is `262b73b68a3122e98338104b0c4bf0954d1e5d1a6b8645939a30923b44f4da17`.

Installed with `adb install -r` on the connected Quest 3 on December 7, 2026 (local time), preserving the normal package and app data. The installed `base.apk` hash matches the build exactly. The game was closed before installation and was **not launched** afterward. See `install-receipt.json` and `SHA256SUMS.txt`. Installation is verified; headset gameplay is not.

The normal Unity build hooks temporarily rewrote shader-prefilter metadata, the global render settings resource list and the capture-only Volume profile. Those generated edits were restored after packaging; the PR does not change the shipping quality settings or capture profile. Later handoff commits contain documentation/evidence only, so the APK remains tied to the implementation commit above.

[PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152) reviews `final-touches` into `main`. [The preview release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-preview-2026-12-07) supplies the APK and checksum for both testers. It is a prerelease; `sprint5-final` remains GitHub's Latest stable release. This task neither merges nor approves the PR.

A complete anonymous download of the published APK returned HTTP 200 and matched the built and installed SHA-256 byte for byte; see `public-download.json`.
