# Lighthouse Keepers — Final Touches

**Cooperative survival · Meta Quest 3 · 1–2 players · v69**

Keep the lighthouse running. Keep the water out. Bring the ships home.

Work together across a four-floor lighthouse in a storm: brace a leaking pipe while your partner uses the wrench, restart the generator, relay a private radio code and steer the beacon onto passing ships. Rest in the bunks and take the next watch. In solo play, Owen handles the other duty.

## Download & play

### [⬇ Download Final Touches v69 — Quest APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-cleanup-v69-2026-12-08/LighthouseKeepers-FinalTouches-v69.apk)

[Release notes](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-cleanup-v69-2026-12-08) · [SHA-256 checksum](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-cleanup-v69-2026-12-08/SHA256SUMS.txt) · [Six-step headset check](Docs/FinalTouches/Cleanup.md#six-step-headset-check) · [PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152)

**Install this same v69 APK on both Quests.** The lobby should show **LK-FINAL-TOUCHES5**; the shared protocol is **LK-Lab-Coop-v69**. Earlier builds cannot join this one. Download the `.apk`, not GitHub's source ZIP. Unity and a PC connection are not needed while playing.

1. Enable Quest Developer Mode, connect by USB and accept USB debugging in the headset. [First-time setup](Docs/INSTALL.md#one-time-headset-setup).
2. Install the downloaded file using your APK installer or ADB:

   ```sh
   adb install -r LighthouseKeepers-FinalTouches-v69.apk
   ```

3. Open **Library → Unknown Sources → Lighthouse Keepers** on the Quest.

This updates the existing Lighthouse Keepers app. Final Touches is the current preview on this branch; the original Sprint 5 course submission remains available below.

## Start a crew

| Host | Friend |
| --- | --- |
| Choose **PLAY → HOST / PLAY ALONE**. | Choose **PLAY → JOIN CREW**. |
| Share the crew code shown on the board. | Enter the code and join. |
| Choose **Lightkeeper** or **Machinist**. | Choose the other duty. |
| Once both players appear, press **START**. | Enter the lighthouse with the host. |

Online co-op needs an internet connection. For solo, choose **HOST / PLAY ALONE → START**; Owen takes the other role. If a connection cannot be made, press **START** on the **No connection — Play offline** screen.

Both keepers help with repairs. The **Machinist** reads the private telegram on the House bench and relays its code over the walkie-talkie. The **Lightkeeper** enters that code at the Floor 4 radio, grips the microphone and holds trigger to transmit, then guides the arriving ship with the beacon outside on the gallery.

## Your first watches

| Day | What happens |
| --- | --- |
| **1 · Learn the stations** | Power is already on. Pick up the bench wrench and repair the pipe together, then follow the introduction to the radio, gallery beacon and Floor 3 bunks. This first watch gives you room to learn without a flood loss. |
| **2 · Restore power** | Restart the generator and repair the pipe. One keeper holds **START ASSIST** while the other makes the timed starter pulls. Clear the ship and guide it through. |
| **3 onward · Keep the watch** | Manage the stations together, relay the code and guide the ships. Further days increase flood pressure and aiming difficulty. Use the Floor 2 manual pump to buy recovery time when powered drainage is unavailable. |

**Press B for your next objective.** Guidance tells you the floor and action, with a typing effect for new instructions. Reopen the full briefing with **LEFT MENU → READ THE DUTY BRIEFING**. Once the work is complete, grip your bunk on Floor 3; both human keepers must rest to advance.

## Controls

| Input | Action |
| --- | --- |
| **Left stick / right stick** | Walk / snap-turn. Click the left stick for a small hop. |
| **Side grip** | Pick up tools, hold the valve or pump, turn the wheel and grip the bunk. Bring your hand close first. |
| **Trigger** | Select menus. While gripping the radio microphone, hold trigger to transmit; no spoken command is required. |
| **B** | Recall the current objective immediately. |
| **Y** | Toggle the hardhat lamp. Power changes restore automatic backup behavior. |
| **Left menu** | Reopen the briefing, adjust settings or return to the lobby. |

Release the walkie-talkie to return it to your right-hip clip. Powered room lights illuminate workspaces; the headlamp comes on automatically during an outage.

## What Final Touches adds

- **Shared recovery:** a manual pump on Floor 2, slower timed generator pulls, a private touch-to-read telegram, clearer role cards and subtle markers at stair landings.
- **Physical tools and space:** fitted pump, wheel and microphone grips; belt-mounted walkies; hand/body-operated doors; clearer gallery glass; separate bunk berths and practical wall stores.
- **A readable watch:** a directional beacon and beam that illuminate the ship, visible fuel droplets, a wider helmet beam, typed instructions and AETHER during calm work with music responding to pressure.

[Full v69 changes](Docs/FinalTouches/Cleanup.md) · [Earlier finishing work](Docs/FinalTouches/FinishingPass.md)

## Team

| Team member | Role |
| --- | --- |
| Aneesh Vasamreddy | Environment & Level Design |
| Eli Gripenstraw | Gameplay |
| William Qian | Avatars, Networking & Poster |
| Nirvaan Nagaldinne | Sound Design & Repository |
| Tapan Sidhwani | Pipe & Generator Mechanics |

## AI disclosure

AI was used extensively as a development assistant. Codex and Claude helped with gameplay implementation, XR and networking debugging, automated tests, documentation, story and UI drafts, presentation materials, and Blender scripts for models. Some earlier prototype music was AI-generated; the current AETHER and Patrick Patrikios tracks were supplied separately. [Prototype music provenance](Docs/Design/Music.md) · [Current music sources](Docs/FinalTouches/Cleanup.md#audio-provenance).

The team set the creative direction, supplied references, and used Quest playtests to accept, revise or discard generated work. AI output needed correction, particularly around hand fit, clipping, lighting and instructions. Automated checks supported that process; they do not replace human playtesting or prove headset comfort, multiplayer usability or sustained performance.

## Build & verification

Built with Unity 6, URP, OpenXR, XR Interaction Toolkit and Photon Fusion. The host owns shared game state.

The v69 APK was built from `29d18293ab18842f35cb15c0393c6961788c886a`: **48/48 focused Edit Mode checks**, **20/20 Play Mode checks**, and the unchanged Quest quality baseline **3/3** passed. Two real Unity Editor clients verified joining, role swaps, watch launch and hand-pose/headlamp state exchange. The Android build had **0 errors / 10 warnings**; built, installed and publicly downloaded APK hashes matched.

These checks do not establish a complete two-headset acceptance run or sustained Quest frame times. [Evidence and remaining headset checks](Docs/Verification/FinalTouches/Cleanup/README.md). This README update changes documentation only; the downloadable game remains v69.

<details>
<summary>Course submissions, earlier footage and developer links</summary>

The graded **Sprint 5 submission** is preserved separately. Use the v69 download above for Final Touches testing; use Sprint 5 on both headsets when reproducing the course hand-in.

- [Sprint 5 APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5.apk) · [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-final)
- [Sprint 5 gameplay video · 11:50](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4) — recorded before Final Touches.
- [Sprint 5 handoff](Docs/Sprint5.md) · [Submission verification](Docs/Verification/S5/FinalRelease/README.md)

| Sprint | Branch | Release / APK | PR | Milestone | Video |
| --- | --- | --- | --- | --- | --- |
| 1 · Environment | [sprint-1](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-1) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint1-quest3-20261001) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint1-quest3-20261001/LighthouseKeepers-Sprint1-Environment.apk) | [#23](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/23) | [Sprint 1](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/4) | Original branch history |
| 2 · Resubmission | [sprint-2](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-2) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint2-final-v2) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint2-final-v2/LighthouseKeepers-Sprint2.apk) | [#70](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/70) | [Sprint 2](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/5) | [MP4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint2-final-v2/LighthouseKeepers-Sprint2-Video.mp4) |
| 3 · Three-night game | [sprint-3](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-3) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint3-final) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint3-final/LighthouseKeepers-Sprint3.apk) | [#65](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/65) | [Sprint 3](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/1) | [MP4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint3-final/LighthouseKeepers-Sprint3-Video.mp4) |
| 4 · Co-op & physical stations | [sprint-4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-4) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint4-final) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint4-final/LighthouseKeepers-Sprint4.apk) | [#88](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/88) | [Sprint 4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/2) | Not submitted here |

[Developer setup](Docs/DEVELOPMENT.md) · [Saved experiment and recovery instructions](Docs/Archives/Branches-2026-12-08.md) · [All releases](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases)

</details>
