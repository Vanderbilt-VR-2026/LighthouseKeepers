# Sprint 5 — Lighthouse Keepers: Survival

**Final course submission for Meta Quest 3.** Two keepers keep the machinery running, communicate between floors and guide ships through the storm. When a watch is complete, they rest and begin a harder day. A solo player works with Owen.

**[Download the game](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5.apk)** · **[Gameplay video · 11:50](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/sprint5-final/LighthouseKeepers-Sprint5-Gameplay.mp4)** · [Release and checksums](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-final) · [PR #150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150)

## What to play

Open **PLAY** from the lobby. Host alone with Owen or have a friend join using the crew code. Pick complementary Lightkeeper and Machinist duties. Both players install the same Sprint 5 APK: lobby **LK-S5-ROOMLIGHT1**, gameplay protocol **LK-Lab-Coop-v63**.

The submission is Survival. Campaign remains an experimental WIP under Settings and is outside this handoff. You do not need to enter it to see the finished Survival loop.

## What we built

- **Physical teamwork:** hold a pressure valve while another keeper works the wrench; assist a timed generator pull; read the code while another keeper operates the radio.
- **A visible payoff:** transmit the clearance, go outside on Floor 4 and turn the beacon onto the ship as it passes the rocks.
- **A recoverable learning path:** Day 1 starts with working power and a leaking pipe. Players then learn the working radio, beacon and bunk. Day 2 adds a generator repair; Day 3 brings the full set of stations into play.
- **An ongoing challenge:** later days increase the flood and tighten beacon aiming. Shared sleep advances the crew; flooding ends the run with a log and a retry.
- **Embodiment and tools:** tracked multi-joint hands, full keeper bodies, physical grabs, a carried walkie with a hip clip, and hardhat backup lamps.
- **Guidance and atmosphere:** an in-world briefing that can be reopened, instant B-button objective recall, typed instructions, selected existing recorded cues, music, storm and water.

## Changes driven by playtesting

New players struggled to move, distinguish grip from trigger, find their current job and understand Owen. The opening now teaches the controller inputs and identifies the partner. Station instructions name the floor, object and action; B recalls the current instruction immediately. The briefing remains available from the Watch Menu.

Day 1 previously sent players to a generator that was already working. That detour is removed: repair the pipe, then follow the Floor 4 radio instructions. Powered rooms are brighter; helmet lamps automatically provide backup during an outage. Survival music continues through the storm-rest interval that previously made it disappear.

## What the video shows

The submitted **11:50** recording shows the actual game, including the briefing, keeper/tool interactions, radio tuning, ship guidance, blackouts, stairs and a later-night logbook. The README screenshots are direct frames from that recording, not enhanced poster renders. The MP4 was remuxed for faster opening without re-encoding; its video and audio stream hashes match the original.

## Verification and remaining checks

The final APK was rebuilt from clean source `851b0e23` with IL2CPP ARM64 and both shipping scenes. Package identity, VR launch manifest, archive integrity, signature and SHA-256 checks passed. The signer matches the prior RoomLight build, so ordinary `adb install -r` updates should work. [Full build record](Verification/S5/FinalRelease/README.md).

Existing evidence includes focused Play Mode tests, full Edit Mode results with five documented pre-existing failures, and staged two-Editor network runs. The new APK has not been worn or launched during this release task. A complete two-person headset acceptance run and sustained performance measurement remain tracked in [#142](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/issues/142); visual screenshots and the supplied recording do not substitute for those checks.

New voice recording is not required to follow the current Survival game: typed objectives, the briefing and selected matching existing recordings provide guidance. Additional dialogue and Campaign work are future scope. The Editor-only poster capture rig is a separate presentation tool and does not raise Quest quality settings.

## Quick demonstration route

1. Install the release APK; for a pair, confirm both lobby versions match.
2. Host/join, choose different duties and start together.
3. Read the briefing; move with the left stick and pick up the walkie with side grip.
4. Repair the Floor 1 pipe as a pair. Press B to compare each keeper's instruction.
5. Relay the code and use the Floor 4 radio. Grip the microphone and hold trigger to transmit.
6. Go outside on Floor 4 and guide the ship with the beacon wheel.
7. Grip the Floor 3 bunk to rest together.
8. On Day 2, demonstrate the generator's partner assist and timed pulls; continue into the full later-day loop.
