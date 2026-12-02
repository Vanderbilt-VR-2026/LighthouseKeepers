# Sprint 5 final release — provenance and verification

Release: [sprint5-final](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-final). Review: [PR #150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150). The handoff is the Survival game; Campaign remains WIP. Main is changed only by teammate approval and merge.

Published and verified anonymously: release page, branch README and PR return HTTP 200; the MP4 responds to range requests; the checksum file matches; a complete public APK download matches the SHA-256 below. GitHub identifies `sprint5-final` as the latest release. PR #150 is Ready for review and mergeable, with **REVIEW_REQUIRED** as the merge gate. [Publication receipt](publication.json).

## Final APK

| Field | Value |
| --- | --- |
| Download | [LighthouseKeepers-Sprint5.apk](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5.apk) |
| Built from | `851b0e232538408f51fa1ec87e9480601afc7021` (clean source when build began) |
| Build finished | 2 December 2026, 23:29 UTC |
| Unity / platform | 6000.3.23f1 / Android IL2CPP ARM64, release build |
| Package | `com.lighthousekeepers.game` |
| Player version / version code | `0.1.0` / `1` |
| Network | `LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63` |
| Size | 122,701,048 bytes (117.02 MiB) |
| SHA-256 | `77c089c9ee7fc65c95c3efc9126ee369c1a4a4e0edbffef94fe9655bf76292ba` |
| Result | Succeeded; 0 errors, 10 build warnings |
| Headset execution of this binary | Not performed during this release task |

The build includes exactly `LK_NetworkLobby` followed by `LK_Lab_Environment`; it is not a lobby-only APK. `verify_quest_apk.py` checked the binary manifest's VR launch activity and Quest devices, package ID, ARM64/IL2CPP contents, ZIP CRC and APK signature. The certificate SHA-256 matches the previously installed RoomLight APK. Full records: [build-receipt.json](build-receipt.json), [apk-verification.json](apk-verification.json), [SHA256SUMS.txt](SHA256SUMS.txt).

There are no gameplay runtime or scene changes between the previously installed `2c45dce2` source and this build source. The intervening changes add installation records and the isolated poster capture tools. The Android build's temporary shader-stripping caches and comfort-profile edits were restored after the Editor exited; no new Quest quality settings were committed. Later handoff commits update documentation and media only; they do not silently relabel the APK's source SHA.

## Checks and their limits

| Evidence | Result | What it establishes |
| --- | --- | --- |
| Fresh Android build and package verification | Passed | Installable, signed Quest VR package with both shipping scenes. Does not prove headset performance. |
| Quest quality baseline, unchanged | 3/3 passed before this release build | Required project/render settings and existing bake/import requirements. [Result](../../../Poster/evidence/QualityBaselineTests-final.json). |
| Poster capture isolation | 2/2 passed | Editor capture restores settings/materials after exceptions; capture quality is excluded from Android. [Result](../../../Poster/evidence/PosterCaptureSafetyTests-final.json). |
| Last gameplay-focused Play Mode run | 11/11 passed | Simulated room-light transitions, Day 1 route and music recovery. [RoomLight evidence](../RoomLight/README.md). Not rerun as a new full suite for these documentation changes. |
| Last full gameplay Edit Mode run | 727/732 | Same five known failures: stair clearance, an older caption check, two Campaign sabotage checks and an architecture boundary check. Not a zero-failure claim. |
| Prior two-Editor Photon checks | Recorded | Shared staged progression and cue replication through Days 1–3. [Evidence](../SurvivalTutorial/README.md). Test teleports and simulated station actions are not a natural headset playthrough. |
| User-provided gameplay video | 11:50, inspected sample frames | Actual rendered gameplay and progression in the supplied recording. Exact recording-build identity was not independently established. |
| Fresh two-Quest / worn performance check | Pending | [#142](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/issues/142) stays open; not replaced by screenshots or packaging tests. |

## Video and screenshots

Release video: [LighthouseKeepers-Sprint5-Gameplay.mp4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4), 253,343,995 bytes. Duration **710.34 seconds** (11:50), 1280 × 720, H.264 video with AAC audio. The provided filename was `Lighthouse Keepers Sprint 5 video.MP4`.

The original was preserved. MP4 headers were moved to the front for quicker playback with `ffmpeg -c copy -movflags +faststart`; no audio or video was re-encoded. Demuxed video/audio stream SHA-256 checks match the original. [Media receipt](video.json).

README frames were extracted directly at **6:32** (ship), **5:30** (radio) and **11:31** (pipe). They were inspected. No cinematic grading, generated background, compositing or image synthesis was applied. Poster captures are deliberately separate from these gameplay images.

## Verify a download

```sh
shasum -a 256 LighthouseKeepers-Sprint5.apk
# Expected: 77c089c9ee7fc65c95c3efc9126ee369c1a4a4e0edbffef94fe9655bf76292ba
adb install -r LighthouseKeepers-Sprint5.apk
```

Both players should install this same download. An old preview may still be labeled Lighthouse Keepers and have version `0.1.0`; the **lobby network version and published checksum** distinguish this handoff. No Quest was launched or an active player session closed for this publication task.
