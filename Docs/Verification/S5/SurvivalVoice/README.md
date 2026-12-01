# Survival narration and instruction presentation

**Historical:** The later [Survival clarity pass](../SurvivalClarity/README.md) silences these old Harbor Master recordings in Survival and uses typed guidance instead.

Survival uses selected existing human-recorded, voice-converted Harbor Master clips. It does not turn on the story's TTS placeholders. Spoken captions come from the recording text and its existing word timings; the PA filter remains in use and music is ducked rather than stopped. Campaign retains its previous caption-only setting.

The host chooses the cue and sends its existing cue, serial and age in the watch snapshot. Current clips cover engine start, pipe repair, beacon lit, early bed, the paired valve and a released valve, a wrong radio code, a ship sighted or passed, flood warnings, completed work and flood loss. A queued instruction is discarded if its state has changed. Team voice takes priority, ordinary lines are spaced, and critical flood danger can interrupt narration. Narration does not change the underlying work or loss rules.

The old arrival, countdown and five-night status messages, primer/choke, solo clamp, pole, lantern, shipwreck and horror lines do not accurately describe this Survival mode and remain disabled. New or corrected human recordings are still needed for full spoken tutorial coverage. The existing split report flags the valve recording P7 for a possible “bolt/boat” transcription mismatch; its intelligibility needs a listener check.

New objective text and unvoiced companion/hint instructions are revealed once per local player with a synthesized mechanical key sound. Repeated instructions appear immediately. B recall also reveals text immediately. Codes and urgent danger indicators are not delayed by the effect. This presentation history is local and does not alter game state.

## Verified

- Muted Unity 6000.3.23f1 Edit Mode: 55/55 focused tests passed, including 3 Survival narration tests and 7 objective-recall tests. The tests check available recorded clips, Campaign caption-only mode, the audio mix, stale radio-code cancellation, host-to-guest cue snapshots and clearing an old subtitle on a new watch.
- Muted Play Mode: 1/1 staged Survival scene test passed. Raising the water triggered the existing recorded warning from the actual PA sources with the matching caption. This does not establish headset loudness or human intelligibility.
- Two independent muted Editors joined a real Photon crew and received complementary generator and pipe roles. With the actions and flood staged, both played the same engine-start, critical-flood and loss recordings with matching cue serials; the guest requested a restart and both returned to Day 1. [Voice events](two-peer-voice.jsonl) · [task events](two-peer-tasks.jsonl). This is not a full watch or a test of human voice-chat intelligibility. An earlier attempt joined but disconnected during scene startup before these checks could run.
- In a separate muted offline Editor scene, the opening objective's visible character count advanced from 25 to 27 while the tracker was visible. The completed [objective preview](objective-preview.png) was inspected, and the dark backing was strengthened for contrast against a bright board. The capture is not headset readability evidence.
- Full muted Edit Mode: 719/724 passed. The five failures match the previous baseline: stair-liner clearance, the older story-caption assertion, two Campaign sabotage warnings, and the architecture dependency boundary.

Network versions: `LK-S5-SURVIVALVOICE1` / `LK-Lab-Coop-v59`. All human players must use the updated build. Headset listening and a complete solo or two-human Survival watch still need confirmation.

The release Quest APK was built from clean source `9e0545a0` and passed ARM64, Quest manifest, APK signature and archive checks. [Build receipt](release-build.json). Local file: `Builds/LighthouseKeepers-SurvivalVoice-9e0545a0.apk`, SHA-256 `daa26b93a8f6fe39ca7c9c31bc59e5acd09bb9f7a69cdb9096fbad0b3d863ad6`. Installed on Quest 3 on November 30; the installed hash matches. The game was not launched. [Install receipt](quest-install.json).
