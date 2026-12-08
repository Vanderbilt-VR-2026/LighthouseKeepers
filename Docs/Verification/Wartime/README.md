# Wartime preview verification

## Cold open

2026-12-08: three Edit Mode state tests and one actual Lab Play Mode test passed. The latter loaded the Survival scene, verified gallery arrival, confirmed the briefing was initially closed, waited through the strike, observed power off, and verified no camera rotation or fall below the gallery. The captured view revealed overly bright city beams and an unrelated companion pipe caption; beam opacity was reduced and the companion now waits during the opening. Target headset readability, audio balance and 72 Hz are pending.

## Mounted defense

Seven state tests pass, including harmless introductory mines, invalid/one-hand inputs, exclusive ownership, disconnect expiry, finite replica validation, bounded escalating mine counts and persistent searchlight reveal. Two Lab Play Mode tests pass; the mine completion test was rerun after correcting the FBX root scale and now asserts actual visible mesh bounds. Both cold-open and mine completion ran in the real gallery, with Owen spawned and active. Original Blender models total 740 pedestal / 2,836 gun / 1,644 mine triangles. Gun control captions were turned to face the operator after visual inspection. These checks do not establish worn controller reach or transport synchronization.

## Outer-channel attack

Eight state tests pass. A dedicated Lab Play Mode test verifies that the tanker flames render while the playable convoy remains unlost and its mine-impact counter remains zero. Attack start is host-owned, waits for a keeper to look toward the outer channel, and fires once on eligible watches. The visual inspection led to adding localized fire illumination to the existing sea and hull shaders; its global defaults to zero and clears on teardown. The supplied battle track is prepared with two-pass loudness normalization and a restrained gain, with four-second transitions to the existing calm music.

## Parachute signal

Nine state tests pass. The actual Lab test confirms an unheld pistol cannot fire, a released pistol returns to its gallery cradle, a valid upward shot raises the signal, and the sea-light global and deployed canopy are present. One-shot-per-watch, invalid/downward/indoor muzzles, descent, expiration and next-watch rearming are tested. Visual inspection caught an edge-on glow card in an alternate camera; the signal now uses a stereo-aware camera-facing shader. The existing authenticated pistol lease path is reused. A guest's local preview preference no longer overrides the host's initial placement or briefing policy.

## Score and beginner guidance

Fourteen Edit Mode checks passed (eleven wartime behaviors and the three unchanged Quest quality checks). The score deduplicates repeated ship outcomes and dawn callbacks, carries across watches, resets the run on retry, preserves best, and rejects invalid replicas. A Lab Play Mode check validates the two-line opening prompts for overflow, the dawn totals and full-preview-off restoration to the House briefing. Wordy opening prompts were shortened after inspection; unrelated station highlights and companion captions are suppressed during the gallery lesson. These are automated layout/state checks, not a first-time human playtest.

The battle music file measures −22.05 LUFS integrated / −6.06 dBTP before runtime gain. Headset mix remains to be heard.
