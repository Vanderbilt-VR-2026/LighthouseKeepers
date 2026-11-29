# Survival demo verification

Source: `sprint-5`, November 29, 2026. Matchmaking version `LK-S5-SURVIVAL1`; snapshot protocol `LK-Lab-Coop-v58`. Every participant needs the same build. The older Storm Watch three-watch prototype is a separate experience and is not the subject of these checks.

## Executed

- Muted Unity 6000.3.23f1 Edit Mode: Survival rules 14/14 after the fuel-handoff change, including flood sustain, reset on falling water, host authority, a Day 4 flood result, and a host-to-guest snapshot after restarting at Day 1. M3Runtime 22/22; valve 8/8; timed starter 10/10; radio relay 5/5; Campaign order 5/5; voice-pass regressions 23/23.
- Full Edit Mode: 713/718 passed. The five failures match the prior recorded baseline: stair-liner clearance, the recorded-caption/story assertion, two sabotage-warning checks and the existing gameplay/network dependency boundary. The new menu null-reference was reproduced in the first run and fixed before the final run.
- Two independent muted Mac Editors joined a real Photon crew using the new direct Survival entry. On staged Day 4, each saw matching complementary starter/assist and wrench/valve instructions; the host advanced fuel/start actions. Setting water to 0.56 m in the host scene produced a flood loss on both after the normal sustain. The guest requested retry and both returned to Day 1 with the flood reset. [Events](two-peer-events.jsonl) and [result](two-peer-result.json). This is a transport and state check using staged actions, not a whole-night, physical-grip, voice or headset test.
- A second live two-Editor session additionally confirmed that the initial fuel and assist instructions differ for the two roles and replicate after a flood restart. [Fuel handoff events](two-peer-fuel-events.jsonl).
- A muted offline Editor rehearsal spawned Owen, used staged station and ship actions to complete Day 1, moved the test rig to the bunk, slept into Day 2, then staged high water and used the actual loss and retry menu. Owen was disabled after spawn to stage the jobs; this does not verify his autonomous work. Inspected [lobby](lobby.png), [crew choice](crew-choice.png), and [flood result](flood-result.png) captures. The loss page now hides partner commands and development rescue controls.
- Unity's Play Mode test runner stalled in the lobby when asked to run `CrewLobbyBoardTests`; it was stopped. Neither the new lobby Play Mode test nor the result-menu Play Mode test has been counted as passing.

## Reproduce / still needed

Open the project in Unity 6000.3.23f1, set `UnityEditor.EditorUtility.audioMasterMute = true` before each test/play run, and run `python3 artifacts/s5/modes/check.py SurvivalModeTests M3RuntimeTests PressureValveTests TimedStarterTests RadioRelayTests CampaignOrderTests`. For the offline staged scene, run `LK_TEST_OUT="$PWD/artifacts/s5/survival-demo/solo-next" python3 Docs/Verification/S5/SurvivalDemo/fixtures/solo-staged.py`. For two Editors, first back up the peer worktree, sync the source and run `LK_TEST_OUT="$PWD/artifacts/s5/survival-demo/two-peer-new" python3 Docs/Verification/S5/SurvivalDemo/fixtures/two-peer.py`. The fixture stages several actions and the water threshold.

A full two-human watch, offline Owen completing his actual duty, split-code handoff, sleep across consecutive watches, headset readability/controls and target-device performance still require verification. The Quest was unavailable; no new APK has been installed or launched.
