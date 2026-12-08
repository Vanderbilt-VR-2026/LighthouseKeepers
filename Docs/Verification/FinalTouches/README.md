# Final touches verification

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

APK build/install evidence is added after packaging.
