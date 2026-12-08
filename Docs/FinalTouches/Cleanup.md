# Final Touches cleanup — v69

The December 8 wartime experiment is archived. [PR #153](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/153) is closed without merging, and [tag archive/wartime-opening-2026-12-08](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/tree/archive/wartime-opening-2026-12-08) preserves its full source history. The two working branches have been removed from the branch list. Its v68 APK remains available as an explicitly archived prerelease. The working product continues in [PR #152](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/152), based on Final Touches v67.

## Player experience

Start in the existing lobby, then enter the House. Day 1 starts with power, the bench wrench and the leaking pipe. Follow the existing radio/beacon introduction and rest in the bunks. Day 2 introduces the failed generator; later watches use the full shared maintenance loop. Flood recovery, the manual pump, doors, private telegram, role selection, tool belt, Owen and the improved wheel/beam remain.

No gallery cold open, gun, drifting mines, tanker attack, parachute flare, siren, flak, wartime score or scripted wartime event enters this build. The leftover campaign flare pistol is also absent from Survival. Campaign remains shelved. This is a Survival preview, not a change to the separate Storm Watch experiment or the graded Sprint 5 release.

## Changes

- The Floor 4 corded microphone fits its round handle into either hand's measured grip. The capsule stays beyond the thumb. Grabbing does not move the tracked wrist; releasing cancels transmission and returns the microphone to its dock. This does not change the code or transmission rules.
- The helmet beam widens from 28°/16° to 33.6°/19.2° (outer/inner), with range increasing from 9 m to 9.9 m. Peak intensity stays unchanged. Y/manual mode, outage activation and partner-visible lamps remain. There are still two pooled shadowless spotlights.
- Four small original Blender wall racks add practical stores. Floor 1: spare flanges, couplings, gaskets and secured hose. Floor 2: sealed oil tins, fuses, a drive belt and an inspection thermometer. Floor 3: books, tea caddy, folded linen and a clock. House: kettle, two cups and secured rolled charts. Existing bunk belongings are preserved. Nothing is added to the gallery.
- Props use existing wood/metal textures, 16 combined mesh renderers and 12,676 triangles in total. There are no extra lights, particle systems or per-frame decoration scripts. Each rack has one solid collider and a carving obstacle; placements use the actual wall, with no floating fallback if the wall is missing.
- AETHER stays under calm work and in the lobby. The supplied Patrick Patrikios track enters at its 30-second cue for ordinary ship/flood pressure, at 0.18 source gain. It does not trigger events. Returning to calm resumes AETHER's position after a safe interval. Pressure-to-crisis does not restart or briefly mute the same track.
- Instructions remain typed, with the existing typewriter feedback and B recall. Old harbor-master recordings stay off in Survival; proximity voice between humans is unaffected.

## Audio provenance

`Assets/Audio/Resources/WatchMusic/pressure.ogg` is the same prepared audio as the user-supplied `Patrick Patrikios - The Battle of 1066.mp3` used in the archived experiment. Only this music asset is carried forward; none of its event code or sound-effect assets are included. AETHER processing is documented in [FinishingPass.md](FinishingPass.md).

## Tuning and verification

`FinalTouchesTuning` exposes helmet cone/range multipliers. `AudioPassSettings` exposes typed-only Survival, pressure gain and cue offset. Existing ship aiming, flood rates, generator timing and working day progression are unchanged. New preview compatibility: **LK-FINAL-TOUCHES5 / LK-Lab-Coop-v69**; both Quests must install the same APK. No new network fields are added; the version bump separates this non-wartime build from incompatible v68 peers.

Executed evidence and limitations are recorded in [Cleanup verification](../Verification/FinalTouches/Cleanup/README.md). Editor checks cannot establish headset comfort, natural grip fit, 72 Hz performance or two-headset acceptance.

## Six-step headset check

1. Start from the lobby. Enter Day 1: the generator should already run; pick up the bench wrench and work on the pipe. No siren, gallery teleport or weapons should appear.
2. Use Y in a powered room, then check a generator outage. The helmet beam should cover slightly more of the room and the partner's lamp should match its state. B must still show the next job.
3. Inspect the new shelves on Floors 1–3 and in the House. Walk past them and up/down the stairs. Reach the pipe valve, starter, hand pump and both bunk rails; report any overlap or blocked reach.
4. On Floor 4, grab the corded microphone with each hand. Look at the handle and capsule, rotate the hand, hold trigger to transmit, release and regrip. The microphone should remain visible, the wrist should not snap, and release should return it to the dock.
5. Guide a ship with the improved wheel. The single lamp and visible beam should follow the wheel and illuminate the ship. The gallery should have no extra clutter.
6. Listen through routine work, ship/flood pressure, recovery and the next day. AETHER should return smoothly, instructions remain typed and no wartime events or PA voice lines should interrupt.
