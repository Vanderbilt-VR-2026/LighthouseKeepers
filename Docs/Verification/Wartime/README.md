# Wartime preview verification

## Cold open

2026-12-08: three Edit Mode state tests and one actual Lab Play Mode test passed. The latter loaded the Survival scene, verified gallery arrival, confirmed the briefing was initially closed, waited through the strike, observed power off, and verified no camera rotation or fall below the gallery. The captured view revealed overly bright city beams and an unrelated companion pipe caption; beam opacity was reduced and the companion now waits during the opening. Target headset readability, audio balance and 72 Hz are pending.

## Mounted defense

Seven state tests pass, including harmless introductory mines, invalid/one-hand inputs, exclusive ownership, disconnect expiry, finite replica validation, bounded escalating mine counts and persistent searchlight reveal. Two Lab Play Mode tests pass; the mine completion test was rerun after correcting the FBX root scale and now asserts actual visible mesh bounds. Both cold-open and mine completion ran in the real gallery, with Owen spawned and active. Original Blender models total 740 pedestal / 2,956 gun / 1,644 mine triangles. Gun control captions were turned to face the operator after visual inspection. These checks do not establish worn controller reach or transport synchronization.

## Outer-channel attack

Eight state tests pass. A dedicated Lab Play Mode test verifies that the tanker flames render while the playable convoy remains unlost and its mine-impact counter remains zero. Attack start is host-owned, waits for a keeper to look toward the outer channel, and fires once on eligible watches. The visual inspection led to adding localized fire illumination to the existing sea and hull shaders; its global defaults to zero and clears on teardown. The supplied battle track is prepared with two-pass loudness normalization and a restrained gain, with four-second transitions to the existing calm music.

## Parachute signal

Nine state tests pass. The actual Lab test confirms an unheld pistol cannot fire, a released pistol returns to its gallery cradle, a valid upward shot raises the signal, and the sea-light global and deployed canopy are present. One-shot-per-watch, invalid/downward/indoor muzzles, descent, expiration and next-watch rearming are tested. Visual inspection caught an edge-on glow card in an alternate camera; the signal now uses a stereo-aware camera-facing shader. The existing authenticated pistol lease path is reused. A guest's local preview preference no longer overrides the host's initial placement or briefing policy.

## Score and beginner guidance

Fourteen Edit Mode checks passed (eleven wartime behaviors and the three unchanged Quest quality checks). The score deduplicates repeated ship outcomes and dawn callbacks, carries across watches, resets the run on retry, preserves best, and rejects invalid replicas. A Lab Play Mode check validates the two-line opening prompts for overflow, the dawn totals and full-preview-off restoration to the House briefing. Wordy opening prompts were shortened after inspection; unrelated station highlights and companion captions are suppressed during the gallery lesson. These are automated layout/state checks, not a first-time human playtest.

The battle music file measures −22.05 LUFS integrated / −6.06 dBTP before runtime gain. Headset mix remains to be heard.

## Final regression and live transport

- **105 / 105 Edit Mode tests pass**, including all three unchanged `QualityBaselineTests`, ship clearance/aiming/passage, the Survival repair sequence, flood recovery, crew launch, command validation, bunk voting and grip behavior. [Raw report](editmode.xml). Three old Survival tests assumed a ten-second flood window while the unchanged shipping tuning specifies twelve seconds; those tests now read the tuning. A new behavior check follows the cold-start blackout through actual cooperative engine repair to completion.
- Five actual-Lab Play Mode scenarios cover gallery arrival/strike, mine controls, tanker isolation, flare/cradle, score/guidance and feature-off restoration. Rechecks cover clear arrival capsules on the physical deck, floor labels, role exchanges and preserving an unfinished mine lesson after the tanker event. [Final report](playmode.xml).
- **Actual two-Editor Photon transport passed.** Host preview ON and guest preference OFF still produce matching host policy and gallery arrival. One-hand fire is rejected. A guest's two-handed hit replicates mine state and score; a second actor cannot steal the occupied gun. Release, role exchange, missing-command expiry and disconnect work. A guest selects the real XRI pistol, obtains its network lease, fires the one shared flare and releases it. Score and the independent tanker event replicate. [Result](transport-result.json) · [Event snapshots](transport-events.json) · [Runner](../../../Tools/Wartime/verify_transport.py).

The transport fixture stages tracked poses; it does not represent natural controller movement, adverse network conditions or a complete physical watch. Its dawn callback is explicitly invoked. The final polish changes after that run concern arrival spacing, material visibility and instruction routing, not the packet contract.

Scene images were inspected. Corrections included offset sight rings, an existing pooled light prioritized over helmet spots at the gun, separated starting bodies/handles, a visible lit parachute canopy, and compact two-line prompts/score. Captures use a desktop auxiliary camera; they are neither Quest performance measurements nor proof of stereo legibility. The scene and Quest renderer/player baseline remain unchanged.

**Still requires headset acceptance:** first-time comprehension, both-hand gun reach/aiming feel, natural role swapping, readable text in both eyes, audible mix, a full cooperative watch, and sustained 72 Hz during overlapping effects. The target budget is 13.89 ms; it has not been measured for this preview. See the [eight-step check](../../Wartime/HeadsetTest.md).

Final solo presentation recheck: Owen faces the searchlight while spotting, closes his fingers on the handle and braces its housing. The actual-gallery mine lesson passes again in the isolated peer fixture; [report](solo-spotter-play.xml) and [inspected image](solo-spotter.png). This is an animated IK pose, not recorded human motion.

## Delivered Android artifact

Unity 6000.3.23f1 built IL2CPP ARM64 from `8332dc27308d5fcd5471aad074a3ed0f9d32668d`: **0 errors / 10 warnings**. Actual APK ZIP integrity, VR manifest, native libraries, signing and embedded v68 runtime/protocol strings passed. The build record includes automatic importer serialization differences; those and generated render-prefilter changes were reviewed and excluded from the source handoff.

Installed using `adb install -r`, without launching. The installed base APK and anonymous GitHub download both match SHA-256 `0b7054ff5dbc503e933c8462786eab01d76ea2f37b7bcdaca4650767d1e7dcb6`.

[APK](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/download/wartime-opening-v68-2026-12-08/LighthouseKeepers-Wartime-v68.apk) · [Release](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/wartime-opening-v68-2026-12-08) · [Build](build.json) · [APK verification](apk-verification.json) · [Install receipt](install-receipt.json) · [Public download](public-download.json)

This proves packaging and installation, not headset execution. The game was deliberately left closed.
