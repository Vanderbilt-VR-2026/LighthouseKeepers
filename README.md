# Lighthouse Keepers

> **Final Touches test build:** [Download v69 APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/final-touches-cleanup-v69-2026-12-08/LighthouseKeepers-FinalTouches-v69.apk) · [Changes and six-step headset check](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/final-touches-cleanup-v69-2026-12-08). Install this preview on **both** Quests. It starts in the House with powered Day 1 pipe repair, keeps the improved beacon and bunk details, adds lighthouse stores, fixes the Floor 4 microphone grip and widens the helmet beam. The wartime experiment is archived. The Sprint 5 download below remains the graded submission.

**Sprint 5 final submission · Meta Quest 3 · 1–2 players**

Keep the lighthouse running. Keep the water out. Bring the ships home.

You and another keeper work across a four-floor lighthouse in a storm. Hold the valve while your partner repairs the pipe, restart the generator together, relay the radio code and turn the beacon onto a passing ship. Finish the watch, rest upstairs and see how many days your crew can survive. Playing alone? Owen takes the other duty.

## Download & play

### [⬇ Download the Sprint 5 game — LighthouseKeepers-Sprint5.apk](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5.apk)

**[▶ Gameplay video · 11:50](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4)** · **[Release notes & SHA-256](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-final)** · **[Install help](Docs/INSTALL.md)**

**Use this Sprint 5 APK on both headsets.** The APK is the game; the MP4 is the walkthrough. You do not need Unity, the source ZIP or an earlier sprint build.

[![Guide a ship through the storm — actual Sprint 5 gameplay, click for the video](Docs/Media/Sprint5/ship.png)](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4)

*Actual gameplay from the submitted video. Click the image to open/download the full walkthrough.*

### Install on Quest 3

1. Download **LighthouseKeepers-Sprint5.apk** above.
2. Enable **Developer Mode** for your headset. Connect it to a computer with a USB **data** cable and accept **Allow USB debugging** inside the Quest. [First-time setup](Docs/INSTALL.md#one-time-headset-setup).
3. Use [SideQuest](https://sidequestvr.com/setup-howto) to install the downloaded APK, or run:

   ```sh
   adb install -r LighthouseKeepers-Sprint5.apk
   ```

4. On the headset, open **Library → Unknown Sources → Lighthouse Keepers**. Play standalone; no PC VR or Unity setup is needed.

This replaces an older Lighthouse Keepers installation. The lobby's network version must read **LK-S5-ROOMLIGHT1**.

### Play together — two people

| Host | Friend |
| --- | --- |
| Choose **PLAY → HOST / PLAY ALONE**. | Choose **PLAY → JOIN CREW**. |
| Share the crew code shown on the board. | Enter that code and join. |
| Choose a duty: **Lightkeeper** or **Machinist**. | Choose the other duty. |
| Once both names appear, press **START**. | Enter the lighthouse with the host. |

Both Quests need the **same APK** and an internet connection. There is no READY step. Talk to your partner, use the handheld radios between floors, and follow your own current objective—each keeper has a part of the job. [Connection help](Docs/TwoQuestSetup.md).

### Play alone

Choose **PLAY → HOST / PLAY ALONE → START**. Owen is your partner and handles the other duty. Without internet, use **START** on **No connection — Play offline**.

## Your first three watches

| Day | What you learn |
| --- | --- |
| **1 · First watch** | The generator is already running. Pick up the bench wrench and repair the leaking pipe together, then follow the guide to the working radio, the beacon outside on Floor 4, and the Floor 3 bunk. Practice without a flood loss. |
| **2 · Power failure** | Restore the generator and repair the pipe. One keeper holds START ASSIST while the other makes the timed starter pulls. Then clear the ship and guide it through. |
| **3 onward · Full watch** | Keep all stations working, pass the code, guide the ship and rest together. Survival continues without a final day; flooding gradually increases and aiming becomes more demanding. |

**Press B whenever you need your next instruction.** It tells you where to go and what to do. Reopen the full briefing with **LEFT MENU → READ THE DUTY BRIEFING**. When both keepers finish their work, **grip the bed on Floor 3** to rest. If the lighthouse floods on a later day, the log records your run and offers a restart.

## Controls you need

| Input | Action |
| --- | --- |
| **Left thumbstick** | Walk through the lighthouse. |
| **Right thumbstick** | Snap-turn. |
| **Side grip** | Pick up the wrench/walkie, hold the valve, use physical controls and grip the bed. Bring your hand close first. |
| **Trigger** | Select menu buttons. While gripping the radio microphone, **hold trigger** to transmit. You do not need to speak a command. |
| **B** | Instantly recall your objective. New instructions appear with a typing effect. |
| **Left menu button** | Open the Watch Menu, re-read the briefing or return to the lobby. |
| **Release the walkie** | It returns to your right-hip clip so your hands can work. Grip it again when needed. |

Powered rooms light up when the generator and lights circuit are on. Your hardhat's backup lamp turns on automatically in an outage.

## Built around working together

| Repair under pressure | Relay the code |
| --- | --- |
| ![Hands at the pipe pressure valve](Docs/Media/Sprint5/pipe.png) | ![Tuning the coastal radio by hand](Docs/Media/Sprint5/radio.png) |
| One keeper holds the pressure valve; the other uses the wrench on three bolts. The leak stops and the powered pump drains the water. | One keeper reads the information; the other tunes the radio, enters the code and transmits. The beacon operator then guides the ship. |

Tracked hands, physical tools, a storm outside the windows and rising water connect the jobs. Shared sleep moves both keepers into the next watch. Objective recall and a repeatable briefing help the crew recover when they lose their place.

## Team

| Team member | Role |
| --- | --- |
| Aneesh Vasamreddy | Environment & Level Design |
| Eli Gripenstraw | Gameplay |
| William Qian | Avatars, Networking & Poster |
| Nirvaan Nagaldinne | Sound Design & Repository |
| Tapan Sidhwani | Pipe & Generator Mechanics |

## Sprint 5 submission

| Item | Link |
| --- | --- |
| **Playable game** | [Sprint 5 APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5.apk) |
| **Gameplay walkthrough** | [11:50 MP4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4) |
| Release & checksum | [sprint5-final](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-final) |
| Source & review | [sprint-5](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-5) · [PR #150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150) |
| Issues | [Sprint 5 milestone](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/3) |
| Features & verification | [Sprint 5 handoff](Docs/Sprint5.md) · [Build record](Docs/Verification/S5/FinalRelease/README.md) |

<details>
<summary>Earlier sprint submissions</summary>

These preserve the earlier hand-ins. Use the Sprint 5 download above for the current game.

| Sprint | Branch | Release / APK | PR | Milestone | Video |
| --- | --- | --- | --- | --- | --- |
| 1 · Environment | [sprint-1](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-1) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint1-quest3-20261001) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint1-quest3-20261001/LighthouseKeepers-Sprint1-Environment.apk) | [#23](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/23) | [Sprint 1](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/4) | Original branch history |
| 2 · Resubmission | [sprint-2](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-2) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint2-final-v2) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint2-final-v2/LighthouseKeepers-Sprint2.apk) | [#70](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/70) | [Sprint 2](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/5) | [MP4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint2-final-v2/LighthouseKeepers-Sprint2-Video.mp4) |
| 3 · Three-night game | [sprint-3](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-3) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint3-final) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint3-final/LighthouseKeepers-Sprint3.apk) | [#65](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/65) | [Sprint 3](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/1) | [MP4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint3-final/LighthouseKeepers-Sprint3-Video.mp4) |
| 4 · Co-op & physical stations | [sprint-4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/sprint-4) | [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint4-final) · [APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint4-final/LighthouseKeepers-Sprint4.apk) | [#88](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/88) | [Sprint 4](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/milestone/2) | Not submitted here |

[Earlier Sprint 5 preview](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-preview-20261112) · [All releases](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases). Sprint 2 installs separately as **Lighthouse Keepers S2**; the other listed builds share **Lighthouse Keepers**.

</details>

<details>
<summary>Engineering, verification and remaining work</summary>

Built with Unity 6, URP, OpenXR, XR Interaction Toolkit and Photon Fusion. The host owns shared gameplay state. The published APK identifies its source commit and checksum in the release build record; both players use **LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63**.

The course submission is **Survival**. The experimental Campaign stays marked WIP under Settings. The poster's cinematic capture tools are Editor-only and do not change Quest visuals. The screenshots above come directly from the submitted gameplay video.

The existing gameplay checks include staged two-Editor transport, 11/11 final focused Play Mode tests and 727/732 full Edit Mode tests, with the same five pre-existing failures. The unchanged Quest quality tests pass 3/3. A fresh two-person headset acceptance run and sustained performance measurements remain tracked; the video is not evidence that those checks all passed. [Verification and known limits](Docs/Verification/S5/FinalRelease/README.md).

[Developer setup](Docs/DEVELOPMENT.md) · [Survival guide](Docs/SurvivalDemo.md) · [Issue #142: headset checks](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/issues/142). Main changes through teammate review and merge of [PR #150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150).

</details>
