# Active checkpoint — Wartime opening v68 delivered

[PR #153](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/153), branch `wartime-opening`, is stacked on Final Touches #152. All five features are implemented: gallery strike, shared gun/searchlight/mines, outer-channel tanker attack, shared parachute flare and crew score. The safe first mine, one-action typed prompts, ten-second idle recall and quiet unrelated tools protect initial learning. [Design](../Wartime/Design.md) · [Eight-step headset test](../Wartime/HeadsetTest.md) · [Evidence](../Verification/Wartime/README.md).

[Download v68 APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/wartime-opening-v68-2026-12-08/LighthouseKeepers-Wartime-v68.apk) · [Preview release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/wartime-opening-v68-2026-12-08). Both peers require **LK-WARTIME1 / LK-Lab-Coop-v68**. Installed on the connected Quest 3 **without launching**; installed and anonymous-download hashes match.

105 Edit Mode checks pass, including unchanged Quest baseline 3/3. Five actual-Lab Play Mode scenarios pass; the final solo spotter pose was rechecked and inspected. Actual two-Editor Photon checks cover join, host policy, guest hits, leases, release/timeout/disconnect, shared flare and score. Staged poses and explicit dawn callbacks are not a natural headset watch. First-time comprehension, hand reach, audible balance and sustained 72 Hz remain pending.

Unity Android IL2CPP ARM64 build: 0 errors / 10 warnings. Source `8332dc27308d5fcd5471aad074a3ed0f9d32668d`; SHA-256 `0b7054ff5dbc503e933c8462786eab01d76ea2f37b7bcdaca4650767d1e7dcb6`. Actual APK VR manifest, signing, ZIP and runtime protocol checks pass. Subsequent handoff commits only document these files.

Next: run the headset checklist with a novice and a second Quest. Disable individual features in WartimeTuning or the entire opening in lobby Station Settings if acceptance fails. No main merge, self-approval or automatic launch. Protected `stable-before-wow` v66 and delivered Final Touches v67 remain available. The root Storm Watch experiment and graded Sprint 5 release are unchanged.

---

# Previous checkpoint — Final Touches v67 delivered

[PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152) is updated, built and installed on the connected Quest without launch. [Download](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-finishing-pass-2026-12-08/LighthouseKeepers-Finishing-Pass.apk) · [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-finishing-pass-2026-12-08). Both peers need **LK-FINAL-TOUCHES4 / LK-Lab-Coop-v67**.

Finishing pass: directional beacon/ship illumination, measured pump/wheel grips, Y headlamp toggle and synchronized lenses, small left-stick hop/open interior stair gaps, fitted bunk belongings, fuel droplets, readable controls, lobby/role cards and AETHER calm score. [Design and headset check](../FinalTouches/FinishingPass.md) · [Evidence](../Verification/FinalTouches/GripLobby/README.md).

72 focused Edit Mode + 17 Play Mode checks pass across runs/reruns; unchanged Quest baseline 3/3. Real two-Editor Photon join, role swap, launch, valid snapshots and wheel/lamp packet replication pass. Unity Android build: 0 errors, 10 warnings; IL2CPP ARM64 and APK checks pass. Source `efe4fad5315cc452ae2075893f2cb31b1358cad7`; SHA-256 `d800157dec69d4c7d46d27f91234c2f1df84cfe2a086158446c2677cc0465eeb`. Installed hash matches; app not launched. Worn usability, audible balance and sustained performance remain unverified.

Next authorized work: a separate wartime-opening PR, five individually flagged features in the user's order. The known delivered v66 checkpoint is tagged `stable-before-wow`; its APK is preserved in `~/Downloads/LighthouseKeepers-Stable-before-wow/`. Do not alter the root Storm Watch checkout, merge main or self-approve.

---

# Previous checkpoint — Final Touches v66 delivered (PR #152)

The crew, bunk, sea and physical-door follow-up is built, installed without launch and published. Worktree `~/LighthouseKeepers-FinalTouches`, branch `final-touches`; root checkout and Sprint 5 worktree untouched. [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-crew-doors-2026-12-08/LighthouseKeepers-Crew-Doors.apk) · [Preview release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-crew-doors-2026-12-08) · [PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152).

**Both Quests need LK-FINAL-TOUCHES3 / LK-Lab-Coop-v66.** Included: any-hand private telegram, fitted walkie fingers, navy-uniform older Keeper/Machinist with working hardhat lamps, shared two-berth bunks, coastal surge/intake pipe, floor/stature-aware remote bodies and tread clearance, hand/body swing doors, clear Floor 4 glass and opening-dependent wind/rain/ship/proximity sound. [Design](../FinalTouches/CrewDoors.md).

Verified: **55 Edit Mode + 28 Play Mode passes**, plus a final uniform inspection capture. Unchanged Quest baseline **3/3**. Actual two-Editor Photon join/roles, floor/stature, guest-open/host-close and lamp replication pass. Proximity voice filtering was tested with a synthetic playback source while muted. The live run caught and resolved the command filter's missing new door action. [Evidence](../Verification/FinalTouches/DoorsAndCrew/README.md).

Built from `790d5841f411f1cc387f6874301f3c3b873d2beb` with Unity 6000.3.23f1, IL2CPP ARM64: 0 errors / 10 warnings. Actual APK VR manifest, ZIP, signing and packaged protocol checks passed. Installed on Quest 3 without launching; installed and anonymous-download SHA-256 match `c5a3352144cd59ecf7e4967f6c1cb95eedcb63239143128dad7c79bb77bd2647`.

Next: the [eight-step headset check](../FinalTouches/HeadsetTest.md), especially door feel/audio, partner stair/crouch motion, tool grips, private telegram and distinct bunk votes. Natural two-Quest acceptance, audible balance and sustained performance remain unverified. Do not launch the game automatically, merge into main or approve #152. Stable Sprint 5 remains Latest; this is a separate preview. Later documentation commits do not change the packaged gameplay.

---

# Previous checkpoint — final touches playtest polish (#152)

The latest headset feedback is implemented on `final-touches` in `~/LighthouseKeepers-FinalTouches`, based on merged Sprint 5. Root `coop/two-headsets` and the Sprint 5 worktree remain untouched. Network **LK-FINAL-TOUCHES2 / LK-Lab-Coop-v65**; both testers must update together.

One quiet yellow landmark replaces the breadcrumb trail. The Floor 2 manual pump has ochre enamel, brass, a red rubber handle and a printed water gauge; held movement follows tracking every frame, remote samples interpolate, and complete-stroke host rules are unchanged. The new 1940s Saltwater Harbor telegram replaces the old bench logbook. Press its ENTER key with a pointing finger (or nearby controller trigger): only the Machinist sees the complete code. Owen reaches the same bench and relays it in solo. Grip alone points; grip + trigger closes the fist; fitted tool grips are preserved.

Powered and emergency lighting have been rebaked around the five physical bulbs. The House stays at its accepted settings; tower bakes cover their rooms at the same fixture intensity. Dynamic fill comes from the bulb rather than the floor center. Quest pipeline settings and the existing light budget are unchanged. The older fixture test now checks readable Survival lighting rather than the superseded near-black lantern design.

Verified so far: **51 Edit Mode and 24 Play Mode checks passed**, followed by **2 telegram checks** after final printing/bench-placement corrections. Inspected scene captures and corrected oversized text, mirrored paper UVs, ENTER label clipping and wrench overlap. The fresh v65 APK is built, installed without launch, and published as a separate preview. Actual APK packaging and installed/public-download SHA-256 checks pass. See [current design](../FinalTouches/PlaytestPolish.md) and [evidence](../Verification/FinalTouches/Polish/README.md).

APK source: `e0d4f581fc550c242afb3f48a72177a29faecdf4`. Unity 6000.3.23f1, IL2CPP ARM64, 0 errors / 10 warnings. SHA-256 `056af1c029fccd5b831d6d138a94be65e01b7faf5a383581b4861398b68d1d07`. [Download](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-polish-2026-12-07/LighthouseKeepers-FinalTouches-Polish.apk) · [Preview release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-polish-2026-12-07) · [PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152). Stable Sprint 5 remains Latest. Local APK: `~/Downloads/LighthouseKeepers-FinalTouches-Polish/LighthouseKeepers-FinalTouches-Polish.apk`.

Next: perform the [eight-step headset checklist](../FinalTouches/HeadsetTest.md) with both players. Hand feel, stereo readability and sustained Quest performance remain pending. Do not merge or approve #152. Both headsets must use v65; the historical v64 handoff below is superseded.

---

# Previous checkpoint — final touches (separate from Sprint 5)

User requested an emergency manual pump, normal walkie grip, yellow floor routes, 50% slower starter timing and role-only human multiplayer labels. Implemented on **final-touches**, from merged Sprint 5 `fd1dd849`, in `~/LighthouseKeepers-FinalTouches`. Network **LK-FINAL-TOUCHES1 / LK-Lab-Coop-v64**; both players need the new build.

The compact Floor 2 hand pump drains without power on complete down/up strokes. A red/green sump gauge explains recovery; one keeper pumps while the other prepares repairs, then they regroup. Owen uses the actual route/handle and stops pumping at safe water. The 0.55 m sump danger line stays; continuous-high-water loss now allows 12 seconds for recovery. Day 1 remains protected practice.

Verified: **37 Edit Mode tests (including unchanged QualityBaselineTests 3/3), 19 Play Mode tests, 1 final capture check; zero failures in those runs**. Inspected the captured game images. See [evidence](../Verification/FinalTouches/README.md), [design](../FinalTouches/Plan.md) and [headset checklist](../FinalTouches/HeadsetTest.md).

APK built from clean `dab9ed7b664ca353f328c07a7b39962ac0b57fcf`: Unity 6000.3.23f1, IL2CPP ARM64, 0 errors / 10 warnings. Packaged VR manifest, ZIP and signature checks passed. Installed on the connected Quest 3; the installed APK hash matches `262b73b68a3122e98338104b0c4bf0954d1e5d1a6b8645939a30923b44f4da17`. Not launched. The source scenes and Quest quality settings remain unchanged.

Next: both testers install the same v64 APK and run the eight-step headset check, especially pump reach/recovery, both hand grips, route signs and human/solo handoff. Real two-Quest acceptance and performance remain pending. Do not merge into main or approve the PR yourself.

Handoff: [PR #152 — final touches](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152), ready for teammate review; [downloadable APK preview](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-preview-2026-12-07), tagged at the built implementation commit. Stable Sprint 5 remains Latest. Local APK: `~/Downloads/LighthouseKeepers-FinalTouches/LighthouseKeepers-FinalTouches.apk`. Later commits only record this handoff; they do not change the packaged gameplay.

---

# Previous checkpoint — Sprint 5 final release and grading handoff

The latest user request is to finalize PR #150 as Sprint 5, make the correct APK obvious, and publish the supplied gameplay video. Final release is `sprint5-final`, titled **Sprint 5 — Lighthouse Keepers: Survival**. Primary links are at the top of README.md; older submissions are collapsed into history. `Docs/Sprint5.md`, the install guide, Survival guide and two-Quest instructions match the current build. Screenshots come directly from the user's video, not the enhanced poster renders.

Fresh release APK built from clean `851b0e232538408f51fa1ec87e9480601afc7021`: `Builds/Sprint5Final/LighthouseKeepers-Sprint5.apk`. IL2CPP ARM64, both shipping scenes, 0 errors / 10 warnings, VR manifest / ZIP / signature checks passed. SHA-256 `77c089c9ee7fc65c95c3efc9126ee369c1a4a4e0edbffef94fe9655bf76292ba`. Signing certificate matches the earlier installed RoomLight APK. No gameplay changes for this publication; protocol remains **LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63**. Both players should install the final release download. This new binary was not installed or launched during this task.

The supplied video is **11:50** (710.34 seconds), not exactly 11:30. Published as `LighthouseKeepers-Sprint5-Gameplay.mp4`; only remuxed for fast opening. Original file unchanged, video/audio stream hashes match. See [final release evidence](../Verification/S5/FinalRelease/README.md) and [media receipt](../Verification/S5/FinalRelease/video.json).

PR #150 is the Sprint 5 handoff into main and must be approved/merged by a teammate. Do not merge or approve it yourself. The source checkout remains sprint-5; main and the main-folder coop/two-headsets checkout are untouched. The release APK is accessible independently of PR merge; the new default-branch README appears after the teammate merges it.

Publication is complete: GitHub marks `sprint5-final` as Latest, with APK + MP4 + SHA256SUMS. Anonymous HTTP checks passed and a full public APK download matched the local hash. PR #150 is Ready for review, mergeable, and blocked only by `REVIEW_REQUIRED`; there are no status-check contexts reported for its head. The optional repository About-link update was rejected by GitHub with HTTP 404, so those settings remain unchanged. The README's release links work now on sprint-5 and become the default after teammate merge.

Next user action: share the final APK with both testers and have a teammate review/merge #150. Pending engineering acceptance remains #142 (a full natural two-Quest run and sustained performance). New dialogue is optional future work; typed instructions and selected existing human recordings serve the Survival submission. Do not mark unperformed headset checks done. Poster Part A remains separately checkpointed below; no final PowerPoint/PDF has been produced yet.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
# Confirm the downloaded final APK before installing:
shasum -a 256 Builds/Sprint5Final/LighthouseKeepers-Sprint5.apk
# Install only for a requested headset update; do not launch automatically:
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/Sprint5Final/LighthouseKeepers-Sprint5.apk
```

---

# Previous checkpoint — poster Part A review (#151)

The user requested a new showcase poster with a **hard stop between Part A captures and Part B layout**. Part A is implemented: an Editor-only capture assembly, dedicated URP/renderer/profile, non-Android `PosterCapture` quality level, fourteen full-resolution PNGs in `Docs/Poster/img/`, serialized cameras and avatar poses, a menu and tested batch entry point. Source captured: `9db0a8b6` on this `sprint-5` worktree. No main merge or root-worktree branch change. No APK build/install/launch for this poster task.

Open [the contact sheet](../Poster/contact-sheet.png), [all fourteen variants](../Poster/contact-sheet-all.png) and [the candid review](../Poster/review.md). Preferred: hero C, beacon, generator A, radio. Pipe needs a closer re-shoot; crew A needs more light on the helper's hand; stairs shows only one enclosed flight; House is a backup. Do not claim every image is finished. No AI imagery. Full-resolution images have been inspected.

Muted verification: **unchanged QualityBaselineTests 3/3**, capture isolation tests **2/2**, fourteen successful game-state restores, filtered native batch capture exit **0**. Seven protected source files match their original hashes, including the Lab scene, Quest pipeline/renderer, graphics/player settings, QuestQuality.md and checked avatar material. Android default quality remains 0. No runtime/network changes: **LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63**. Capture indicator changes stay Editor-only; shipping follow-up [#151](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/issues/151) is open.

**Next:** wait for the user's reply as required by Part A8. Then address image selections/re-shoots before Part B. Main final deliverable is one editable **48 × 36 inch PowerPoint poster**, plus requested HTML/PDF/PNG/light-body PDF. Read `Docs/Poster/README.md` first. Audit actual main/build facts before writing poster copy: WWII vs older 1923 lore, WIP campaign vs Survival, and Floor 3 bedroom / Floor 4 radio+beacon. Team roles must use the user's exact roster with repository-supported contributions. The supplied poster references and Spellbound PDF still need the Part B extraction. Ask for the QR destination before final exports. Keep body text spacious and above the specified minimum sizes.

**Print gate:** the 5120-pixel hero cannot meet 300 DPI at 48 inches. After selecting the composition, render native 14400-pixel-wide hero/appropriately sized tiles (tile-render if needed), and make the poster build reject insufficient DPI. Current PNGs are Part A compositions, not full-width print masters. M2 Pro supports 4× HDR MSAA despite the dedicated asset requesting 8×; interiors use 2× supersampling. Encoder output is 8-bit PNG. Do not silently upscale or claim the fallback is 8×/16-bit.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
# Close only this worktree's Editor before a batch capture. The runner mutes audio.
/Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app/Contents/MacOS/Unity \
  -batchmode --burst-disable-compilation -projectPath "$PWD" -buildTarget StandaloneOSX \
  -executeMethod PosterCapture.Batch.RunAll -posterFilter 01-hero-c \
  -logFile /tmp/lighthouse-poster-capture.log
# Omit -posterFilter for all shots; add -posterPreview for small reviews.
# Do not add -quit or -nographics.
/tmp/lk-poster-venv/bin/python Docs/Poster/contact_sheet.py
```

The gameplay/headset checkpoint below remains pending and unchanged. The capture tool has exited Play and the batch Editor has closed.

---

# Previous checkpoint — powered rooms and Day 1 route (#141)

The player got stuck at the Day 1 generator-visit objective. The running generator now starts ready and the repaired pipe advances to the Floor 4 radio, with the other keeper retaining the code-reader role. The bench wrench, selected recorded lines, typed HUD, and Day 2 and Day 3 fault sets are retained. Muted verification: 92/92 focused Edit Mode and 8/8 Play Mode. The new network versions are `LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63`; both players need the same build.

Powered rooms now have a brighter textured fill and a single pooled, shadowless room light. Both keepers' headlamps automatically turn on when the shared lights circuit is dark. Inspected Editor images are in [RoomLight](../Verification/S5/RoomLight/README.md); headset brightness and performance still need a worn test. Survival music no longer deliberately fades to silence during its recurring storm-rest window, and the music source has higher priority than incidental effects. Muted final verification: 11/11 focused Play Mode and 727/732 full Edit Mode, with the same five failures as before this change.

Built clean source `2c45dce2` and installed `Builds/LighthouseKeepers-RoomLight-2c45dce2.apk` on the Quest after the user approved closing their session. Its installed SHA-256 matches `50ba6cc447e85a4890275bf4af08a3c80efc3bbb8928bc8602dbc8e4fb6d5a81`; it was not launched. Draft PR [#150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150) holds the unmerged changes. Next: a headset playtest of the Day 1 bench, pipe, Floor 4 handoff, powered rooms, blackout headlamp and continuous music; then a two-player run with both players on v63. Do not launch the headset without the user's request.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
# Mute the Editor before every Play/test run.
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
# Reinstall only when the current Quest session is finished:
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-RoomLight-2c45dce2.apk
```

DEVICE CHECKS PENDING: room brightness and contrast on all floors; headlamp during generator failure and after restart; music through several minutes and voice/chat; Day 1 wrench and Floor 4 route; Day 2–3 progression; real two-player role handoff and network join; sustained Quest GPU/frame time with the pooled light.

---

# Previous checkpoint — Survival staged introduction (#141)

The user wants the briefing easy to re-read and an introductory Day 1 with the generator running and only the pipe broken, Day 2 with pipe and generator faults, Day 3 with all stations, then endless play with a gentler flood increase. Day 1 should still teach the working radio, beacon, ship and sleep. Use only older human-recorded lines that accurately match the current actions; keep spoken guidance sparse.

Done: the watch menu's existing **READ THE DUTY BRIEFING** action now appears prominently on the main page, with the controls page explaining how to reopen it. Reopening is local and does not pause the watch. Muted tests: 26/26 focused Edit Mode and 2/2 Play Mode, including reopening and continuing the clock.

Day 1 now starts with the generator running and the pipe leaking. After the pipe, the crew visits the working generator for an explanation, then learns the radio, beacon, ship and bunk. Day 2 starts with the generator and pipe broken; Day 3 adds radio and beacon faults. From Day 4, the base flood rate rises by four percentage points per day; Day 1 remains protected practice. The host owns progression and the existing task snapshot carries it. Source protocol: **LK-S5-SURVIVALTUTORIAL1 / LK-Lab-Coop-v62**; both keepers must update together. Muted checks: 98/98 focused Edit Mode, 6/6 staged Play Mode. A generator visit is an explanation, not a hands-on restart: the actual restart is introduced on Day 2.

Selected existing human recordings now cover the first wrench stroke, pipe repair, a slipped valve, an incorrect code, ship sighting, water danger, early bed, end-of-work and flood loss. The host sends the existing cue/age snapshot; obsolete primer/choke, countdown, routine status, ship-pass and the uncertain P7 valve recording stay off. Lines wait for voice chat and stale instructions are discarded; typed instructions remain. Muted tests: 72/72 voice/controls Edit Mode, 6/6 Play Mode, and 21/21 staged Survival/voice tests including solo and two-keeper state progression through Day 4. These are staged, not full human playthroughs.

Two muted Editors joined a real Photon crew and received the same pipe-repair voice cue. With staged station actions and test-teleported rigs they completed the shared generator visit, radio, ship and bunk votes into Days 2 and 3. A follow-up makes the generator visit explicitly say to walk up and stay together. The floor guide names the two-person restart, the wrench recording waits until the tool is held at the pipe, and Owen's pipe message clears when the repair is complete. Final focused checks: 55/55 Edit Mode and 8/8 Play Mode. Full Edit Mode: 727/732, the same five known failures. [Evidence](../Verification/S5/SurvivalTutorial/README.md). This is not a physical or full human playthrough.

Inspected the reopened briefing and generator-instruction captures; the staged camera is obstructed, so headset room visibility is still pending. The verified Quest release APK was built from clean source `76576df9` at `Builds/LighthouseKeepers-SurvivalTutorial-76576df9.apk`, SHA-256 `e04152878fcc12c9b33523aef38cc5a813704cce71cfce0693274d622e70e25f`. PR #89 is updated. At the user's request, the APK was installed on the Quest 3 and its installed hash matched. The game was not launched. Next: headset playtest the first three days and briefing recall.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
# Mute each Editor before Play/test: UnityEditor.EditorUtility.audioMasterMute=true
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
# To reinstall the verified APK:
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-SurvivalTutorial-76576df9.apk
```

DEVICE CHECKS PENDING: re-open the briefing from LEFT MENU; first-timer walkie and pipe roles; both keepers finding and staying by the powered generator; radio/code, ship aiming and bunk; actual Day 2 restart and Day 3 full station loop; Owen following; recorded-voice clarity over music and chat; generator-room visibility; sustained Quest performance.

---

# Active checkpoint — first-time Survival opening (#141)

A hallway tester needed personal help to walk to and grip the first walkie, did not know who Owen was, and encountered Owen’s later generator instructions before taking the radio. The tester successfully used the existing hip clip, but stopped before the generator. [Playtest notes](../Playtests/2026-11-30-hallway-first-time.md).

The Survival briefing now explains Owen and the controller's left stick and side grip. The first objective changes from “walk to the walkie” to “hold side grip” as the player approaches, with up to two reminders. Owen waits for the radio pickup before beginning his job; his messages identify him as the partner. The job board says “Floor 3.” Muted Editor verification: 47/47 focused Edit Mode, 3/3 staged Play Mode; a first-time headset test is still needed.

Walkie pickup now uses a larger solid collider that the Quest near-hand caster can detect. Releasing it returns it to the right-hip clip and retains its existing carried lease; re-grip works in a staged local scene. Owen waits for the pickup before reporting his next job. Muted Edit Mode: 83/83 focused; muted Play Mode: 5/5 focused. Network version is now **LK-S5-SURVIVALSTART1 / LK-Lab-Coop-v61**; update both players.

Two muted Editors joined over Photon and each grabbed, auto-clipped, re-gripped and re-clipped a separate walkie; both peers retained the correct ownership. Staged generator/valve, flood and guest restart also passed. A final Play Mode run passed 5/5, and full Edit Mode passed 724/729 with the same five prior failures. Inspected opening screenshots confirm the walk/grip instructions, and the partner-job line is hidden until pickup. [Evidence](../Verification/S5/HallwayStart/README.md).

The verified Quest APK `Builds/LighthouseKeepers-SurvivalStart-d0df8a7b.apk` was built from clean source `d0df8a7b`. SHA-256: `25bff8208ac01cbe19b79e48c076f7e8d676d3ae628e4502b28e743ae4462d63`. The prior game was closed at the user’s request; the APK was installed on the Quest, its installed SHA-256 matched, and it was not launched. [Evidence](../Verification/S5/HallwayStart/README.md).

Next: have a first-time player launch the updated Survival build and try the opening without coaching; check the source of the reported loud audio and the perceived hand size. Both players need the v61 build for co-op. Do not launch on the Quest without the user’s request.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
# Before every Editor Play/test: UnityEditor.EditorUtility.audioMasterMute=true
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-SurvivalStart-d0df8a7b.apk
```

DEVICE CHECKS PENDING: first-time left-stick and side-grip learning, physical walkie reach/holster/regrab, Owen introduction and role handoff, hand size, full solo/two-human run, powered-room brightness and sustained Quest performance.

---

# Active checkpoint — Survival playtest clarity (#141)

The Survival briefing welcomes the crew and lists Floors 1–4 in order. The objective directs each player to the right floor before showing the control action; it identifies the pipe valve, generator, partner work and gripping the bunk. Grabbing a walkie displays the existing right-hip clip instruction. Survival now uses the existing first-time typed instructions and typewriter sound without the mismatched Harbor Master recordings; Campaign is unchanged. Powered bulbs and nearby textured surfaces are brighter without adding realtime lights; the tracker now fits the longer directions on two lines.

Network versions: **LK-S5-SURVIVALGUIDE1 / LK-Lab-Coop-v60**; both players need the same build. Muted Edit Mode: 82/82 focused and 723/728 full, with the same five failures as the prior baseline. Muted Play Mode: 5/5 focused (navigation, bunk, belt hint, bulb, warning, recall and lobby), plus 4/4 after the layout and lighting refinement. A staged two-Editor Photon crew passed paired generator/valve, flood and guest retry with old narration silent on both. [Verification](../Verification/S5/SurvivalClarity/README.md).

The release APK was built from clean source `2fe13211` and installed on Quest 3; the installed SHA-256 matches `d15867477e619e151eecf2e89f445d5b5e254087be475a5267bff227310a1bec`. The game was not launched. [Build and install evidence](../Verification/S5/SurvivalClarity/README.md).

Next: let the player launch and assess the updated Survival build; adjust directions and powered-light brightness based on the headset playtest. The APK is `Builds/LighthouseKeepers-SurvivalGuide-2fe13211.apk`. Update both players before co-op. Do not launch on the Quest without the user's request.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
# Before every Editor Play/test: UnityEditor.EditorUtility.audioMasterMute=true
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-SurvivalGuide-2fe13211.apk
```

DEVICE CHECKS PENDING: briefing and objective readability, floor directions and role handoff, right-hip walkie clip, powered-room brightness and headlamp visibility, typing sound, bed grip, full solo/two-human Survival and sustained Quest performance.

---

# Previous checkpoint — Survival instructions and narration (#141)

Survival objectives and unvoiced hints now type in with a soft synthesized mechanical key sound only the first time each local player sees that instruction. B recall, partner codes and danger indicators remain immediately readable; the reveal waits while the briefing or menu hides it. Selected existing human-recorded, voice-converted Harbor Master clips are restored for events that match Survival. Old controls, timed-dawn and horror lines remain off; Campaign stays caption-only and no story TTS is used. [Voice verification](../Verification/S5/SurvivalVoice/README.md).

Muted EditMode: 55/55 focused, 719/724 full with the same five prior baseline failures; muted PlayMode 1/1 confirmed the water warning through actual PA sources. A live two-Editor Photon session confirmed matching engine-start, critical-flood and loss voice cues on both keepers, paired tasks and guest-requested restart; actions were staged. The new release APK was built from clean source `9e0545a0` and installed on Quest 3; the device hash matches. It was not launched, so headset listening remains to be done. Network versions: **LK-S5-SURVIVALVOICE1 / LK-Lab-Coop-v59**; update both keepers together.

Next: headset-listen to `Builds/LighthouseKeepers-SurvivalVoice-9e0545a0.apk` when the user is ready. Do not launch it without the user's request. Check the flagged P7 “bolt/boat” transcription by ear; record new tutorial lines later for instructions the old clips cannot describe. APK SHA-256: `daa26b93a8f6fe39ca7c9c31bc59e5acd09bb9f7a69cdb9096fbad0b3d863ad6`.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
# Only if authorized and no headset session is in progress:
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-SurvivalVoice-9e0545a0.apk
# Mute the Editor with UnityEditor.EditorUtility.audioMasterMute=true before Play or tests.
```

DEVICE CHECKS PENDING: audible typewriter level and objective readability, immediate B recall, Survival Harbor Master timing and clarity over music, two-player voice and full run, and sustained GPU/CPU and comfort.

---

# Previous checkpoint — Survival demo focus (#141)

The requested demo is endless Survival: cooperate on the generator and pipe, relay the radio code, guide the ship, rest and repeat as flooding gets harder. Day 1 is protected practice. Campaign is retained as work in progress but moved to Settings; Play goes directly to Survival and host/join. The older Storm Watch entry is a separate three-watch prototype, not evidence of a Survival run.

Unity sign-in was restored. The direct Survival lobby and a fresh-run flood result are implemented: a flood shows completed days, and retry starts a new Survival run at Day 1. Campaign still retries its current night. The watch clock shows elapsed Survival time instead of a misleading countdown. Network version **LK-S5-SURVIVAL1 / LK-Lab-Coop-v58**; update both players together.

Muted Edit Mode: Survival 14/14, including both role orders for the fuel handoff. The final full suite passed 715/720 with the same five baseline failures. A real two-Editor Photon session verified Survival host/join, complementary starter/assist and wrench/valve assignments, staged flood loss on both peers and guest-requested restart on both. [Evidence](../Verification/S5/SurvivalDemo/README.md). This was not a full night or physical-controller test. The interactive Play Mode runner stalled, but muted batch runs passed the lobby checks 3/3 and Survival flood-result/warning checks 2/2. The old Campaign retry test failed as in the historical M3 comparison. Release APK `Builds/LighthouseKeepers-SurvivalDemo-20299930.apk` was built and verified from clean source `20299930`, then installed on the connected Quest 3 on November 30. The installed APK hash matches; it was not launched. SHA-256 `432db12aaea20407bf05feb76068216e86f746e2bc36b2491eea04d0cfea407e`.

The initial fuel job now assigns the machinist the can and the other player the starter assist. Both Editors received the complementary instructions in a live Photon crew, including after a flood restart.

A staged offline Editor run spawned Owen, completed the station/ship rules with scripted actions, slept at the bunk into Day 2, and verified the visible flood result and retry. Owen was disabled after spawn; autonomous work still needs a full check. Inspected lobby, crew choice and flood-result captures. The result page hides development rescue and partner-order controls.

The two-Editor crew received distinct code-reader/operator objectives, completed staged radio/beam actions, and both sent bunk votes and woke on the following day. [Evidence](../Verification/S5/SurvivalDemo/two-peer-relay-result.json).

In a muted offline Survival rehearsal Owen navigated and operated the generator, pipe, radio and beacon with scripted human assist/valve holds and a duty change; a joining keeper retired him. This is not an unattended first-timer run. [Result](../Verification/S5/SurvivalDemo/bot-result.json).

Water warning now stays visible independently after the objective fades, including while a completed Survival watch still has high water. In a staged live scene the powered repaired pump lowered water from 0.180 m to 0.156 m in two seconds; the warning appeared above 50% and cleared after water fell. [Evidence](../Verification/S5/SurvivalDemo/README.md).

Next: arrange a full two-human and solo Survival headset playtest using the installed release APK. Check flood pacing, readability, physical grips, radio/voice, Owen and performance; retune only from those observations. Keep Campaign shelved. The simulated rig passed the House-to-gallery centre-line route on the final source, but the historical full-width stair audit remains unresolved. Do not launch the Quest game unless the user asks.

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
python3 artifacts/s5/modes/check.py SurvivalModeTests M3RuntimeTests PressureValveTests TimedStarterTests RadioRelayTests CampaignOrderTests
# In Unity / Pipeline, set UnityEditor.EditorUtility.audioMasterMute=true before Play or tests.
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
# If the Quest is connected and no playtest is running:
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-SurvivalDemo-20299930.apk
LK_TEST_OUT="$PWD/artifacts/s5/survival-demo/two-peer-next" python3 Docs/Verification/S5/SurvivalDemo/fixtures/two-peer.py
```

DEVICE CHECKS PENDING: lobby readability; full solo and two-human Survival runs, hand grips, role instructions, radio relay, shared sleep, flood warning/loss/retry; sustained GPU/CPU and comfort.

---

# Previous checkpoint — headlamp and playtest feedback (#147, #123)

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3`, branch `sprint-5`, PR #89. Current source protocol **LK-S5-BODYBELT1 / LK-Lab-Coop-v57**; both players need this version. APK `c47cd351` was installed on the connected Quest, checksum verified, and not launched. Never launch it automatically.

The installed build includes the belt-lookup cleanup and Owen-guidance changes. The Owen objective now shows his actual floor, and the portable walkie instruction doesn't invent a floor. A staged scene check passed all 11 location/target checks. The latest full EditMode run passed **711/716** with five baseline failures remaining; two outdated objective assertions were reconciled with the clearer wording and non-button actions, and missing companion/walkie locations were added. [Evidence](../Verification/S5/CompanionGuidance/README.md). A final small pole-hint guard changed after that full run; 41 focused objective/voice checks passed afterward.

The user confirmed the briefing works and reported floating tool holders, flashlight clipping failure, unclear wrench/partner roles, a dim generator-room lamp, and missing B reminders. They now want the handheld flashlight replaced with an automatically available, 35% brighter headlamp on hard hats for both keepers. [Playtest notes](../Playtests/2026-11-19-headlamp-feedback.md).

Done: objective wording explains the wrench/pipe and paired valve roles; the transient objective header identifies B and spaced reminders recur after inactivity. **18 focused Editor checks passed** (5 recall, 5 campaign order, 8 valve). The F2 bulb now has the same minimum filament level as F1 once powered, and stays off without mains. Both keepers wear hard hats with automatic, head-tracked beams at 135% of the old intensity. The old handheld flashlight and pickup steps are absent; the host still checks the Drowned's line of sight. **70 focused EditMode checks**, **2 headlamp PlayMode checks**, **16 avatar EditMode and 3 local-body PlayMode checks** passed. Both beams appeared in a muted two-Editor Photon session, with staged paired engine and pipe instructions. [Evidence](../Verification/S5/Headlamp/README.md).

The radio and wrench holders now follow the animated hip with separate slots; the host checks a bounded waist region while allowing the body's turn lag. **41 focused EditMode checks, 4 local-body PlayMode checks, 20 simulated XR hand/attachment checks and a two-Editor guest carry/regrip/release check** passed. [Evidence](../Verification/S5/BodyBelt/README.md). Neither session was a full night or a worn headset check.

## Next

1. Continue the stair audit before changing the scene: a disposable sweep found a narrow possible F2 liner adjustment, but also one F3 route-edge intersection and five F3 work-position intersections. The latter positions describe an older radio/forecast layout, while the current F3 is the bedroom. Map them against the real bunk, inspect F2 rail/liner contact and baked-light implications, then test the actual route in both directions before choosing any geometry or metadata fix. [Sweep](../Verification/S5/StairClearance/README.md). No scene was saved by the audit.
2. Continue campaign work in the preceding checkpoint below. The nightmare ceiling-crawl visual fixture now uses the headlamp and its **11 staged checks passed**; [captures](../Verification/S5/NightmareFoundation/CeilingCrawl/Headlamp/README.md) show the child still looks like a stylized prototype. The bedtime nightmare remains disabled pending an unstaged full night, visual improvement and headset acceptance.
3. Keep worn lighting, holder placement, comfort and GPU on the device checklist. For future builds, install without launching if the Quest is connected and the game isn't currently running; don't interrupt a headset playtest.

## Exact commands

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
python3 artifacts/s5/modes/check.py ToolBeltTests RadioBeltTests ObjectiveRecallTests CampaignOrderTests LanternLightingTests M3RuntimeTests SurvivalModeTests
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices
/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-CompanionGuide-c47cd351.apk
```

Use Unity 6000.3.23f1, muting every Editor before Play/tests. For peer sessions, back up the peer worktree to a fresh path before syncing; `artifacts/s5/final-scaring/peer-backup-17` is the last backup. Use fresh build/delivery paths based on `artifacts/s5/tool-belt/build.py` and `deliver.py`.

The installed APK is `Builds/LighthouseKeepers-Sprint5-CompanionGuide-c47cd351.apk`, SHA-256 `b19f61f2327c3d343a3207f71ac0dfb8353f617368ab4589ce232baa6468a24a`. The APK has the normal package ID, ARM64, the Quest VR category and a verified signature; device and local hashes match. Later documentation-only commits do not change the APK contents.

## DEVICE CHECKS PENDING

Headlamp brightness/direction, glare and 72 Hz GPU cost; hard-hat appearance for self/partner/Owen; radio and wrench holders while looking, turning and crouching; two-player tool ownership and voice; F2 light on/off/flicker; B reminder and objective clarity. Earlier campaign/nightmare acceptance remains below.

---

# Previous checkpoint — paired pipe work and campaign (#110, #112, #144)

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3`, branch `sprint-5`, PR #89. Source protocol **LK-S5-COOPPIPE1 / LK-Lab-Coop-v55**; both players must update together. No new APK has been built or installed; the Quest still has source `bf86ddd0`, not launched.

Fixed a walkie audio-filter initialization error caused by two AudioSources on one object. With the Editor muted, 16 focused tests passed and the existing simulated XR traversal passed from House to F4 after skipping its briefing. The geometric audit still reports **61 authored one-metre route-edge intersections** with the stair liners, though no blocked player capsule was reported. A centre-line Editor pass does not establish full width or worn comfort. [Evidence](../Verification/S5/RadioAudio/README.md).

The shell builder now retains the solid floors and colliders after pole removal instead of restoring pole holes on rebuild. 27 focused tests pass. A full muted EditMode audit went from 703/711 to **705/712**; the shell-rebuild failure was fixed and there are no new failures. Seven existing failures still need investigation, including a stair-route clearance report and two sabotage-timing assertions. They were reproduced at prior source `22af3830`; see [ShellRebuild](../Verification/S5/ShellRebuild/README.md) for the complete list and limits. No shell scenes or lighting were regenerated by this fix.

Fixed a second conflicting instruction: after the generator starts, two human keepers are assigned the wrench and valve together even when the beacon is dark, unless a ship actually requires guidance first. **71 focused EditMode tests passed**, including both role orders. A live two-Editor Photon run verified matching starter/assist and wrench/valve instructions, with engine actions staged on the host. The current rules model completes Nights 1–5 for its assumed solo and duo workers, plus the duo demo; the solo demo times out. It models no Owen, physical controls, shared sleep or nightmare. [Evidence](../Verification/S5/CoopPipe/README.md). The modeled six-minute `DemoNight` asset is an older, currently unreachable standalone scenario: the lobby offers Campaign and the newer endless, no-horror Survival tech demo, and `WatchDemoController.Start` loads the campaign nights or Survival rules rather than this asset. Do not present the dormant scenario's result as a failure of the current Survival mode.

## Next, in order

1. Investigate the actual F2/F3 stair and liner against `ShellGeometryTests.GeometryClearanceAgainstImportedColliders`: reconcile the historical 1 m authored route with the 61 current route-edge intersections and solid liner before changing either. The simulated centre-line House-to-F4 traversal passes; full width remains unverified. Resolve the sabotage-warning/retry failures and the remaining suite failures against the current design, without changing captions to obsolete recorded dialogue. Rerun the full suite.
2. Finish Day 2 nightmare **#144**: an unstaged full night for both roles, including the existing F2 lesson, bedtime and restoration; inspect child, prints and audio; test shared escape/rescue/retry. `HorrorTuning.nightmareEnabled` remains **OFF** until ready. Build and install without launching once ready; worn acceptance remains pending.
3. Implement **#145** Day 3 cursed ship, **#148** Day 4 flood/crew chase and **#149** Day 5 finale from the copied briefs, in order, preserving both modes and co-op. Complete full-campaign regression and headset acceptance; final voice recordings come last.
4. Validate the current Survival tech demo with the actual Owen companion and physical station interactions. The dormant six-minute `DemoNight` is retained as historical work; its one-worker simulation is not a proxy for that mode. Revisit only if a separate six-minute option is wanted.

## Exact commands

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
python3 artifacts/s5/modes/check.py CoplanarNudgeTests ShellGeometryTests SabotageTests MasterDirectorTests StoryScopeTests NoNetworkingLeakageTest
LK_TEST_OUT="$PWD/artifacts/s5/campaign-audit/traversal-repro" python3 Docs/Verification/S5/RadioAudio/fixtures/traversal.py
LK_M3_TIMING_OUTPUT="$PWD/artifacts/s5/campaign-audit/next.json" LK_SHIP_TIMING=1 /Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app/Contents/MacOS/Unity -batchmode --burst-disable-compilation -quit -projectPath "$PWD" -executeMethod LighthouseKeepers.Editor.M3CampaignBot.RunBatch -logFile "$PWD/artifacts/s5/campaign-audit/next.log"
```

The first command needs the muted Unity 6000.3.23f1 Editor and its local Pipeline bridge open; it will stop at the first still-failing class. Close it before the batch command. The model exits nonzero while the old, unreachable solo demo fails and still writes its report. Mute every Editor before each Play/test; for two Editors use a fresh peer backup and `Docs/Verification/S5/CoopPipe/fixtures/two-peer.py`. Latest peer backup: `artifacts/s5/final-scaring/peer-backup-15`. Do not launch the Quest game.

## DEVICE CHECKS PENDING

Full-night two-human starter/valve/ship progression; grip reach and timing, co-op voice/rejoin/sleep; Day 2 nightmare comfort and presentation when enabled; Quest GPU/CPU at peak storm; previously reported flashlight eye strain and pink-material correction. Day 3–5 set pieces still require implementation, not just device checks.

---

# Previous checkpoint — campaign and Day 2 (#137, #144)

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3`, branch `sprint-5`, PR #89. Source protocol **LK-S5-COOPSTART1 / LK-Lab-Coop-v54**; both peers need the same build. No new APK is built or installed; the Quest still has source `bf86ddd0`, not launched.

The director now gives two humans complementary START ASSIST / starter instructions even when a pipe or ship job led to the generator. The watch menu also guards a not-yet-created nightmare-skip button. **116 focused EditMode checks passed**; a live two-Editor Photon test verified the paired instructions and replicated running engine with staged actions. See [CoopStart](../Verification/S5/CoopStart/README.md). The updated rules bot completes the Night 4 duo and demo duo model, but **Night 5 duo still floods and demo solo times out** under its assumed travel/action speeds. Investigate the modeled timing and actual mechanics before tuning; neither failure is a human playtest. The model does not simulate Owen, XRI controls, shared sleep, the nightmare or a complete headset run.

## Next, in order

1. Resolve the remaining Night 5 duo and demo solo model failures without weakening the intended danger from guesses. Check the simulation against the current physical pipe/start flow and fault/ship schedules, then reproduce any real defect with a focused test and appropriate live Editor input. Re-run earlier nights and the two-Editor path after changes.
2. Finish Day 2 nightmare **#144**: an unstaged full night for both roles, including the earlier F2 lesson, bedtime and restoration; inspect child, prints and audio; test shared escape/rescue/retry. `HorrorTuning.nightmareEnabled` remains **OFF** until ready. Then build and install without launching; worn safety/performance remains pending.
3. Implement **#145** Day 3 cursed ship, **#148** Day 4 flood/crew chase and **#149** Day 5 finale from the copied briefs, in that order, preserving both game modes and co-op. Finish full-campaign regression and headset acceptance; final voice recordings come last.

## Exact commands

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
git status --short --branch
LK_M3_TIMING_OUTPUT="$PWD/artifacts/s5/campaign-audit/next.json" LK_SHIP_TIMING=1 /Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app/Contents/MacOS/Unity -batchmode --burst-disable-compilation -quit -projectPath "$PWD" -executeMethod LighthouseKeepers.Editor.M3CampaignBot.RunBatch -logFile "$PWD/artifacts/s5/campaign-audit/next.log"
```

The bot exits nonzero while either simulation fails and still writes its report. Run the focused test filters in `Docs/Verification/S5/CoopStart/tests.json`; mute each Editor (`UnityEditor.EditorUtility.audioMasterMute=true`) before Play/tests. For two Editors use a fresh peer backup and `Docs/Verification/S5/CoopStart/fixtures/two-peer.py`. Latest peer backup: `artifacts/s5/final-scaring/peer-backup-12`. Do not launch the Quest game.

## DEVICE CHECKS PENDING

Full-night two-human starter/valve/ship progression; headset grip reach and timing, co-op voice/rejoin/sleep; Day 2 nightmare comfort and presentation when enabled; Quest GPU/CPU at peak storm; previously reported flashlight eye strain and pink-material correction. Day 3–5 set pieces still require implementation, not just device checks.

---

# Previous checkpoint — Day 2 nightmare #144 (continued)

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3`, branch `sprint-5`, PR #89. Source protocol **LK-S5-NIGHTMARE1 / LK-Lab-Coop-v53**. The bedtime nightmare is **OFF** in the asset pending the checks below; the earlier generator-room possession and revive lesson remains enabled, and cannot overlap it. No new APK has been delivered; installed source **bf86ddd0** is still the tool-belt build.

This pass: the child now reaches the wall, rotates and crawls along a collision-checked ceiling path; 10 controlled scene checks, a matching two-Editor pose and 59 focused tests passed ([evidence](../Verification/S5/NightmareFoundation/CeilingCrawl/README.md)). Baked the six stair marks so playback no longer cooks tower mesh colliders; the first presentation measured 23.1 ms before and 5.3 ms after in the Mac Editor, with 46 focused tests and a two-Editor mesh/catch/revival check passing ([evidence](../Verification/S5/NightmareFoundation/HandprintBake/README.md)). Fixed stair handprints that were stretching onto other floors; six rail-mesh checks and 40 focused EditMode checks pass ([evidence](../Verification/S5/NightmareFoundation/Handprints/README.md)). A single 16-spark generator-room bulb pop uses the existing URP material with no added realtime light; 8 controlled Play Mode checks and 63 focused EditMode checks passed ([evidence](../Verification/S5/NightmareFoundation/BulbBurst/README.md)). A measured inner-ring drop search now places the child behind the crew while clearing both escape routes; a five-second chase lead (the earlier 2.5-second lead caught a simulated guest at the first door); a brief shared-catch lunge with wall and 0.5 m viewer-clearance checks; a wall/ceiling movement pass and flashlight lighting for the child; keep the blackout through failure; preserve the existing Floor 2 lesson and its rescue. **94 focused EditMode checks passed.** Controlled play checks covered the existing lesson, actual bedtime/gaze, water restoration and transition into Day 3. Two muted Editors passed shared catch, grip/release/regrip rescue, physical-input escape doors, rejoin and retry. Separate natural two-Editor wake-to-return runs passed with virtual input and a retry checkpoint. After the drop change both roles also escaped in staged solo Editor runs; 50 focused checks passed. See [drop evidence](../Verification/S5/NightmareFoundation/Drop/README.md) and [earlier evidence](../Verification/S5/NightmareFoundation/Continuation/README.md).

## Next, in order

1. Finish #144. Complete an unstaged Night 2 for both roles (including the existing lesson and bedtime), review the stylized child model, worn movement and audio; inspect the corrected wet prints and new bulb pop in the headset. The inner-ring drop clears both calculated routes in the tested poses; it deliberately stays at the corner if no safe candidate exists. Check lunge/door reach/audio in both eyes, and a full two-human escape, caught-player rescue and retry. Keep the flag off while behavior/presentation is not ready. When ready enable `Assets/WatchDemo/Resources/HorrorTuning.asset` `nightmareEnabled`, rerun relevant regressions, build IL2CPP ARM64 and install without launching. Keep #144 open for worn device acceptance.
2. Implement #145 Day 3 cursed ship, then #148 Day 4 flood/crew chase, then #149 Day 5 finale from the two copied scare briefs, preserving Survival and the existing radio/authentication/ship flows. Each is more than a device check. Commit and push each step, update this checkpoint, and bump the network version for any synced data.
3. Final full-campaign solo/co-op, failure/retry/rejoin, screenshots, headset comfort/performance and PR update. Do not claim headset results from Editor checks.

## Exact restart commands

Use Unity 6000.3.23f1 on the worktree; set `UnityEditor.EditorUtility.audioMasterMute=true` before **each** Play Mode or test run. Focused EditMode: `python3 artifacts/s5/modes/check.py NightmareIntegrationTests ScareSequenceTests CampaignOrderTests CrewRecoveryTests SurvivalModeTests VoicePassTests StoryImportTests CoopCommandWindowTests StationGuidanceTests HouseFloodTests`. For two muted Editors, freshly back up `/Users/aneeshvasamreddy/LighthouseKeepers-S5-Peer` before syncing; see `Docs/Verification/S5/NightmareFoundation/Coop/README.md` and `Continuation/README.md`. The latest peer overlay backup is `artifacts/s5/final-scaring/peer-backup-11`. Use fresh output and backup paths. Build/delivery templates are `artifacts/s5/tool-belt/build.py` and `deliver.py`; change paths and version, close Editors first, **install but do not launch**.

## DEVICE CHECKS PENDING

Full Day 2 comfort, gaze, doors, catch clearance, rescue, audio, child motion and rail-print visibility in both eyes; profile first-scene presentation CPU cost on Quest; both flashlights/shader on Android; two-headset join/escape/rejoin; sustained Quest 72 Hz and GPU ≤11 ms in the worst scene. Prior tool-belt, pink-material and eye-comfort checks remain pending below. Do not describe the unbuilt Day 3–5 scenes as device-only gaps.

---

# Current checkpoint — Day 2 nightmare #144 in progress

Branch **sprint-5**, PR **#89**. Read/copied the Day 4–5 brief and created **#148** and **#149**. Continue **#144 → #145 → #148 → #149**. Day 3–5 set pieces are not implemented. The older Day 2 possession lesson is separate from the new nightmare.

Source network: **LK-S5-NIGHTMARE1 / LK-Lab-Coop-v53**. `HorrorTuning.nightmareEnabled` remains **OFF**. The child starts on the F3 stair landing, waits for gaze before the first line, and follows the authored route. Retry points are separate and clear of the F3 stair liner; late-joining replicas no longer reposition on an old retry. The flashlight now illuminates the Drowned shader. During return/relief, flood visuals are hidden without losing the actual water state. The chase uses a safe-side drop away from each known exit route, a 2.5 s reaction window and 2.15/2.30 m/s pursuit; tune further from real players.

**92 focused EditMode checks passed.** Both solo roles and a live two-Editor crew escaped in automation using XRI movement, stamina and grip/pull doors; button and hand poses were injected. Bed/gaze/dry-return/restoration checks passed; screenshots were inspected with the Quest URP asset in the Editor. [Evidence and exact limitations](../Verification/S5/NightmareFoundation/RouteAndWake/README.md). The two-Editor gaze/wait, pursuit catch, release/regrip revive, shared escape, leave/rejoin and explicit retry checks are [here](../Verification/S5/NightmareFoundation/Coop/README.md). Scene beats and poses were staged. None is a complete human/two-headset run. No new APK built or installed; **bf86ddd0** remains on Quest, not launched.

## Next — finish #144 before proceeding

1. Run a natural full Day 2 through bedtime, follow, pursuit, both exits and a caught-player rescue without staging scene beats or positions. The two-Editor fixtures now exercise gaze/wait, AI catch, both physical movement routes, release/regrip, leave/rejoin and explicit retry with controlled setup. Keep the feature OFF until the complete flow and presentation are safe.
2. Finish and inspect wall→ceiling→safe drop and shared catch-lunge, with flashlight and wet handprints; check audio audibility and light bursts. Run the complete Day 2 and verify the ordinary Day 3 transition. No camera movement or face intersection.
3. After those checks, enable the asset, rerun impacted checks, build IL2CPP ARM64 and install on the Quest **without launch**. Keep #144 open for worn acceptance. Then implement #145 cursed ship, #148 flood/crew chase, and #149 finale, reusing the kit. Flashlights/unlimited power supersede old lantern/oil language. Deliver the eight-step Day 4–5 headset test with the final build.

## Exact commands / state

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3` on sprint-5; do not change the main folder's coop/two-headsets branch. Open Unity 6000.3.23f1 on that worktree. Before **every** test/Play Mode instance: `UnityEditor.EditorUtility.audioMasterMute=true`.

Focused EditMode: `python3 artifacts/s5/modes/check.py NightmareIntegrationTests ScareSequenceTests CampaignOrderTests CrewRecoveryTests SurvivalModeTests VoicePassTests StoryImportTests CoopCommandWindowTests StationGuidanceTests HouseFloodTests`.

Play: `python3 artifacts/s5/scare-scenes/start.py`, wait for Campaign Day 2. Pipeline `run_script` accepts `Docs/Verification/S5/NightmareFoundation/RouteAndWake/fixtures/GeneratorProbe.cs` / `GeneratorStartProbe.Begin`, `WakeDryProbe.cs` / `WakeDryProbe.Begin`, `SpawnProbe.cs` / `SpawnProbe.Run`, or `FlashlightChildProbe.cs` / `FlashlightChildProbe.Begin`; pass one fresh absolute output path. Stop Play between fixtures. The button and head/hand poses are simulated as noted in the evidence. For the earlier child-route fixture use `Docs/Verification/S5/NightmareFoundation/fixtures/NightmareProbe.cs` / `NightmareProbe.Begin`.

Peer worktree: `/Users/aneeshvasamreddy/LighthouseKeepers-S5-Peer`. Sync template `artifacts/s5/final-scaring/sync-peer.py`; use a **new backup path**, since `peer-backup`, `peer-backup-2`, `peer-backup-3` already contain prior work. Current co-op fixtures and ordered commands are in `Docs/Verification/S5/NightmareFoundation/Coop/README.md`; use fresh output paths and mute both Editors.

After the feature is ready and committed, copy `artifacts/s5/tool-belt/build.py` and `deliver.py` into a fresh folder and update all output/backup paths, APK name and v53 receipt. Close both Editors. Delivery installs with adb and verifies hash; **do not launch**.

## DEVICE CHECKS PENDING

Quest was connected. New nightmare worn comfort/readability, door reach, audio, full two-headset escape/revival, Android shader correctness and sustained 72 Hz / GPU ≤11 ms are **NOT VERIFIED**. Day 3–5 still have implementation work, not merely device checks. Keep prior tool-belt and pink-rendering acceptance below.

---

# Current delivery — tool belt and Day 1 guidance (#147)

Branch sprint-5, PR #89. Implemented dedicated waist clips (walkie right, flashlight left front, wrench left side), host carry validation and Day 1 local-objective-only writing/control glow in both modes. Lighting and hand poses unchanged. Network **LK-S5-TOOLBELT1 / LK-Lab-Coop-v52**.

12 final focused tests + 28 earlier voice/version checks passed; two unchanged legacy director wording assertions remain (10/12 director checks pass). 19 actual XRI belt checks, 34 rendered guidance checks, and live two-Editor grab/clip/regrip/drop for all three tools passed. Screenshots inspected. [Evidence and five-step headset test](../Verification/S5/ToolBelt/README.md).

APK **bf86ddd0** built (IL2CPP ARM64, normal package), installed on Quest 3 with matching device SHA-256, **not launched**. SHA-256 `9d60ac9a9a53e59adc8a607a95f0806e0529d7c0c68a8c729bed52a114daeeb9`. [Receipt](../Verification/S5/ToolBelt/delivery.json).

APK: `Builds/LighthouseKeepers-Sprint5-ToolBelt-bf86ddd0.apk`. Reinstall only: `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-ToolBelt-bf86ddd0.apk`. Editors closed; build settings and importer churn restored. Next: headset acceptance for #147; then resume #144 Day 2 nightmare and #145 Day 3 cursed ship. Neither new scripted scene is implemented. Build scripts in `artifacts/s5/tool-belt/`; use fresh backup directories for another build.

## DEVICE CHECKS PENDING

#147: worn clip reach and body clearance while moving/crouching; all three tools together; both-eye local Day 1 text; partner carry appearance; disconnect/rejoin; full-night and sustained device performance checks. Keep #147 open. Prior pink-material correction and reported eye discomfort still need headset acceptance; no lighting change in this task.

---

# Current correction — pink Quest environment (#146)

**Do not use APK 335a1ff0:** the user reported an all-pink environment. Removed the runtime room-material replacement and its custom shader. Original URP materials restored; bulb Morse remains, baked pools stay steady. Flashlights/grips/gameplay unchanged. Seven focused tests and 21 rendered checks passed; House/F2 captures inspected. [Correction evidence](../Verification/S5/Flashlights/PinkFix/README.md).

APK **592673ef** built, installed on Quest 3; installed SHA-256 matched, **not launched**. SHA-256 `97b7ea2d2a5c11fc897e75cc648d8024279e58a3bfeae3d5205d928a49a1224e`. [Receipt](../Verification/S5/Flashlights/PinkFix/delivery.json).

APK: `Builds/LighthouseKeepers-Sprint5-FlashlightFix-592673ef.apk`. Reinstall only: `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-FlashlightFix-592673ef.apk`. Build asset report excludes the removed shader. Completed scripts: `artifacts/s5/pink-fix/{build.py,deliver.py}`; choose fresh backup directories for future builds. Network remains **LK-S5-FLASHLIGHT1 / LK-Lab-Coop-v51**. Editors closed and build settings restored.

## DEVICE CHECKS PENDING

Reopen manually and verify House walls/floor, F2 generator and flashlight illumination render normally in both eyes. Quest rendering/performance is not established by Editor captures. Keep #146 open. Resume #144 then #145 only after this corrective delivery is complete.

---

# Current checkpoint — focused flashlights and Morse bulbs (#146)

Branch `sprint-5`, PR #89. Network **LK-S5-FLASHLIGHT1 / LK-Lab-Coop-v51**; both players must update. The user's flashlight request supersedes LOW/HIGH lantern operation: two metal flashlights, GRIP carry, TRIGGER ON/OFF, unlimited power every night in both modes. No new payload fields. Hand contacts are measured for both hands; no global avatar or wrench changes.

Implemented and checked: focused 28°/9 m beam; no oil can/gauge or fuel prompts; one supported bulb in House and each floor, different softened Morse patterns; House/F1 backup on, upper bulbs require LIGHTS; powered/emergency lightmaps rebaked. **78 focused tests, 12 actual XRI grip checks and 11 rendered checks passed.** Screenshots inspected. Full nights, worn comfort/performance and a new live co-op check are NOT VERIFIED. [Evidence and six-step test](../Verification/S5/Flashlights/README.md).

APK source **335a1ff0**, IL2CPP ARM64 / normal package, installed on Quest 3 with matching device SHA-256; **not launched**. SHA-256 `f5a72ba43be465fd3eff8a20d1fd458ee37510f90607da06588e499ce69ff532`. [Delivery receipt](../Verification/S5/Flashlights/delivery.json).

APK: `Builds/LighthouseKeepers-Sprint5-Flashlights-335a1ff0.apk`. Reinstall only: `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-Flashlights-335a1ff0.apk`.

Completed build/delivery scripts: `artifacts/s5/lantern-beams/{build.py,deliver.py}`; use a fresh backup/output directory for a future build. Editor closed; build settings restored; no Quest launch.

## Next

1. #146 implementation, build and delivery are complete. Headset acceptance remains open with needs-headset-check; run the six-step checklist and fix concrete failures.
2. Resume **#144 Day 2 nightmare**, then **#145 Day 3 cursed ship**, exactly as the detailed Part 0 checkpoint below. Re-read the complete `Docs/Design/S5-Day2-Day3-Scares.md`; replace lantern terminology with the new flashlight where needed. Neither new scripted scene has been implemented yet.

## DEVICE CHECKS PENDING

#146: both-hand grip during motion/crouching, close glare/far reach and both-eye readability, regrip/hooks, five Morse bulbs and comfort, two-player tool ownership/light appearance, sustained peak-storm 72 Hz / GPU ≤11 ms with both beams. No device profiling claimed. Existing #142/#143 acceptance and #144/#145 implementation remain outstanding below.

---

# Current checkpoint — Part 0 controls and lantern (#143)

Branch `sprint-5`, PR #89. Network **LK-S5-SCARES1 / LK-Lab-Coop-v51**. Both players must update. Part 0 implementation and focused Editor checks are complete. APK source **83883309** built and installed on Quest 3; installed hash verified; **not launched**. Stopped cleanly before #144; both scripted scenes remain unimplemented.

Done: A run (4.5 s / 3 s released refill), X breath, removed arm-swing; forward lantern and oil teaching (Day 1 unlimited); visible swept flare, moving-target hits, independent replicated flare clock during grace, shared impact and burning miss. 76 focused EditMode tests; 18 Play Mode collision cases; guest firing and breath lease in two muted Photon Editors; inspected screenshots. [Evidence and six-step test](../Verification/S5/ScareControls/README.md).


APK: `Builds/LighthouseKeepers-Sprint5-ScareControls-83883309.apk` (IL2CPP ARM64, normal package). SHA-256 `66e679f6706c88c6074892bd87bb268da90df9bfcbf4bf74185a3269c9bc4454`. Receipt: `Docs/Verification/S5/ScareControls/delivery.json`.

Reinstall only: `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-ScareControls-83883309.apk`.

Completed build scripts: `python3 artifacts/s5/scare-scenes/build.py` then `python3 artifacts/s5/scare-scenes/deliver.py`; **choose fresh backup/output directories before another build**, since build-final is a completed receipt. Both test Editors and their crash reporters are closed. Build audio was not changed and the Quest app was not launched.

## Next, in order — not yet implemented

1. **#144 Part 1, Day 2 nightmare.** Read `Docs/Design/S5-Day2-Day3-Scares.md` fully again. Replace the old mid-Day-2 possession lesson with the end-Day-2 sleep interception, 3 AM wake-up, child follow/wait/gaze, wall/ceiling turn, warned escape, caught-in-place possession, outside-then-return revival and wake-up retry. Reuse CrewRecoveryState/CrewRecovery presentation and HunterNavigation. Preserve Survival. Add host-owned scene clock/state, position/phase in WatchSnapshot with strict validation; bump both versions. Do not reuse the paused watch clock for scene animation. Solo escape/fail as brief; two-human victim remains at catch point. No camera movement. Reusable scare kit and dev buttons. New scene TTS only as specifically requested in this brief, catalogue exact text; routine narration remains disabled.
2. **#145 Part 2, Day 3 cursed ship.** After #144 is verified and pushed: challenge-word/password + real/fake audio tell and real cost; six non-repeating visible deck points; gaze blood rain; scripted wreck excluded from failure accounting; warned safe near-beacon reveal; relentless navigable chase; flare hit/one-shot miss outcomes, caught/revive; after-scene normal watch progression. Add dev buttons, branch/path/network tests and inspected captures. Preserve the existing radio code relay and unaffected ship outcomes.
3. Build/install each completed slice, never launch. Verify headset comfort/performance separately; keep issues open with needs-headset-check until accepted.

## Exact restart commands and tooling

Worktree `/Users/aneeshvasamreddy/LighthouseKeepers-M3`. `git switch sprint-5`; `git status --short`; read this file and `Docs/Design/S5-Day2-Day3-Scares.md`. Use the existing Unity 6000.3.23f1 project and Pipeline bridge. Always set `UnityEditor.EditorUtility.audioMasterMute=true` before tests/Play Mode. Peer worktree: `/Users/aneeshvasamreddy/LighthouseKeepers-S5-Peer`; previous peer changes preserved in `artifacts/s5/scare-scenes/peer-backup`.

Focused checks: `python3 artifacts/s5/modes/check.py DreadPlaytestTests FlareTests LanternTests SurvivalModeTests VoicePassTests StoryImportTests CoopCommandWindowTests CrewRecoveryTests QualityBaselineTests`. Play fixture: `python3 artifacts/s5/scare-scenes/start.py`, then Pipeline `run_script` entries `RunFlareTests.Begin` and `VisualProbe.Begin` from the files in `artifacts/s5/scare-scenes`; output paths must be fresh. Two-Editor fixture: `python3 artifacts/s5/scare-scenes/crew.py` with both Editors open and peer synced. Physical test platform is test-only, never serialized. Do not run a second fixture concurrently. A CoreAudio crash happened once on peer restart; preserve recovery backups and close only that test Editor's reporter.

Build scripts use fresh backup directories; never reuse a previous build-backup over newer source. Part 0 scripts/receipts: `artifacts/s5/scare-scenes/{build.py,deliver.py,build-final/}`. Completed build source must be clean before starting. Do not launch the Quest.

## DEVICE CHECKS PENDING

Part 0: six steps in ScareControls report; sustained GPU/CPU at peak storm with two HIGH lanterns and flare; both-eye beam/flare readability, grasp direction, run/breath comfort, co-op worn acceptance. Parts 1/2 all scene acceptance is pending implementation, not a device-only gap. Keep previous equipment/radio/lighting acceptance below pending too.

# Current checkpoint — House light and Survival practice day (#142)

Branch `sprint-5`, PR #89. APK source **cec81c8e** built and installed on Quest 3, **not launched**. Network **LK-S5-PRACTICE1 / LK-Lab-Coop-v50**; both players must update. No new snapshot fields.

## Current follow-up

Held walkies rotated 180° with preserved hand wrap. House instruction lamp always on, larger baked pool in both powered/blackout states; slow per-room flicker. Survival Day 1 is a practice watch: slow water capped at 0.22 m, no flood loss or oil drain; still requires all jobs and ship guidance. Day 2 restores pressure. 58 focused tests and 32 actual XRI checks pass; blackout and controller water-cap checks pass. Inspected images and limits: [HousePractice](../Verification/S5/HousePractice/README.md).

Build/install complete; device APK hash matched. PR #89 and issue #142 updated. Next action is headset acceptance of the five checks in HousePractice; keep #142 open until verified.

## Grip/darkness follow-up delivered (#142)

Implemented: wrap-around walkie contacts; quarter-turn lantern bail grip; beacon wheel contacts at any rim point; true blackout lightmaps and weak baked room bulbs; LOW/HIGH lantern range 0.8/1.5 m; Owen repair/tool gestures and narrower collar-covered neck; cooperative opening wording; early-night grace/flood cushion. 73 focused tests, 30 XRI grip checks, map switching and six live helper work checks pass. Images inspected. No new snapshot fields; network now **LK-S5-GRIPDARK1 / LK-Lab-Coop-v50** because grace validation uses matching tuning.

Build/install complete. Installed APK hash matches source build `823c5781`; app **not launched**. PR #89 and issue #142 updated; headset acceptance remains pending. [Evidence and checklist](../Verification/S5/GripDarkness/README.md).

## Previous paired-station pass

- Full ordered radio code, role-specific House clue, daily frequency stable on retry/rejoin, explicit F4 lever/mic instructions, transmit progress and limited B reminders.
- Fixed compact pipe bypass; top-bail lantern grip; persistent dropped lanterns/walkies; host-owned underwater extinguishing; visible right-hip walkie clip.
- Paired generator START ASSIST hold, preserving three timed pulls and Owen's complementary duty. Live transport exposed and fixed a missing command whitelist entry.
- Removed cloth/lens-wipe progression in both modes. 76 solid stair backing panels; 20/20 navigation/collision routes. Darker powered/emergency bakes. Owen's duplicate beard shell removed; fine facial shading remains a polish check.
- 40 combined focused EditMode checks, then 9 related checks after the transport fix (overlapping groups); 16 actual XR input-path Play Mode checks. Owen physically navigated to assist and fetched the whole code. Two live muted Editors passed host/join, physical guest assist/valve inputs, role clue, lantern/radio sync, rejoin, ship passage, shared sleep into Day 2 and retry. Full suites and worn acceptance were not performed.

[Evidence, inspected images and headset checklist](../Verification/S5/EquipmentRelay/README.md). [Playtest report](../Playtests/2026-11-18-equipment-and-radio.md).

## Next, in order

1. Headset acceptance of #142 and existing modes #141. Keep both open with needs-headset-check until verified. Apply concrete failures from the checklist before expanding scope.
2. Remaining Campaign gaps: older six-minute Demo timing, Northern Star watcher and the warned Night 3 bunk/hiding lesson. Preserve the no-horror Survival mode.
3. Final voice recording is #122, last. No new AI narration.

## DEVICE CHECKS PENDING

New: flipped walkie orientation, always-on House light and slow flicker, Survival practice Day 1 → real flood pressure on Day 2. Both-hand walkie/lantern grip, rim grabbing, much darker room navigation and LOW/HIGH usefulness, Owen work gestures/collar, Days 1–2 balance; full-code readability/entry, role-specific clues and Owen walkie reply, mic grip/hold trigger; valve reach and fixed position; lantern bail pose/set-down/submersion; belt carry; generator paired hold; F3 wall/Owen route; face seam; lantern darkness/comfort and sustained Quest CPU/GPU. Audible two-headset voice, full solo nights and human co-op runs remain unverified.

## Build and exact commands

Worktree: `/Users/aneeshvasamreddy/LighthouseKeepers-M3`. Keep `EditorUtility.audioMasterMute=true`. Do not launch the Quest app without a request.

APK: `Builds/LighthouseKeepers-Sprint5-Practice-cec81c8e.apk` (IL2CPP ARM64, `com.lighthousekeepers.game`). SHA-256: `2c2f4e236326c657caab13feeb3591f479ac40acd6cc8382691c8a43f30490c9`. Installed copy hash verified; game not launched.

Focused bridge checks: `python3 artifacts/s5/modes/check.py SurvivalModeTests RadioRelayTests TimedStarterTests QualityBaselineTests LanternTests VoicePassTests StoryImportTests`. Play Mode and XRI checks: `python3 artifacts/s5/interaction-fixes/start.py` then `python3 artifacts/s5/house-practice/play.py` with the muted Editor open. Completed build/delivery scripts and receipts: `artifacts/s5/house-practice/{build.py,deliver.py,build/delivery.json}`. Use fresh backup/output paths for any subsequent build; do not reuse the completed backup over new source changes.

Reinstall only: `/Applications/Unity/Hub/Editor/6000.3.23f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb install -r Builds/LighthouseKeepers-Sprint5-Practice-cec81c8e.apk`.

Workstation: no interactive Editor or crash reporter left running; batch build finished. Other user applications were left alone.
