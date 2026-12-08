# Wartime opening — separate Survival preview

Base: Final Touches v67, PR #152, source `23dbf14d`. The prior delivered v66 is tagged `stable-before-wow`; its APK and SHA-256 receipt are preserved in `~/Downloads/LighthouseKeepers-Stable-before-wow/`. This branch does not change the root Storm Watch experiment or graded Sprint 5 release.

## Experience and sequence

The opening teaches one physical action at a time. No automatic camera turns, camera shake, recoil camera motion or camera cutscene. Players can look away. Fixed gallery equipment keeps hands and inventory simple. Day 1 retains its protected flood practice; the introductory mine cannot silently punish someone still learning the grips.

1. Gallery arrival at night. A distant city siren, slowly sweeping searchlights and isolated distant flak establish the setting. A single tower lightning strike cuts power after ten seconds. Immediate typed guidance replaces harbor-master speech. The full briefing remains available from the menu, but does not block arrival.
2. One close, slow mine introduces the mounted searchlight and two-grip deck gun. In co-op the Keeper spots while the Machinist fires; either can exchange stations. Solo Owen operates the searchlight while the player shoots. The first mine stops short of the lane until destroyed. Afterward: go together to Floor 2 to restart, then repair the pipe. Later mine waves accompany an approaching convoy, with warning and increasing count, not constant combat during repairs.
3. A separate tanker is struck by a torpedo in the first two minutes. A wake, fireball, burning oil and delayed sound show the stakes. It is explicitly an outer-channel attack, not a failure attributed to the players.
4. A single shared flare pistol on a gallery cradle fires a white parachute flare; it returns to its cradle when released. One per night. No extra inventory requirement.
5. Ships, mines and watches contribute to a local best score shown on the job board and at dawn. Retry starts a fresh run; best persists. Both peers see host-owned totals.

## Implementation and constraints

One host-owned frame carries event time, flags, bounded mine slots, tool leases/aim, effects serials and score through the existing watch snapshot. Commands use existing authenticated Photon transport, actor identity and fresh hand poses. Guests never decide hits or ship damage. Tool release, lost packets and disconnect expire leases. Late snapshots reconstruct persistent effects without replaying old booms.

Individual flags live in `WartimeTuning`, plus a lobby switch for the entire preview. Disabling it restores the prior Survival arrival. Keep the Quest render baseline: no HDR, post-processing, camera textures or new shadow maps. Effects use shared meshes/materials, bounded pools and analytic illumination. Target 72 Hz / 13.89 ms; only device measurement can establish that budget.

New instructions type once; recalls are immediate. After ten seconds without useful progress, show the current instruction again, then space repeats to avoid nagging. Mounted controls carry nearby grip/trigger labels; other station guidance stays quiet until relevant. Existing B recall and menu briefing remain available.

The supplied Patrick Patrikios track underscores war beats at a restrained level; intense entries use its approximately 00:30 section. Calm work returns to the supplied AETHER arrangement. No synthetic narration. Existing tool, water and storm sound remain foreground.

## Visual reference

Original game meshes will use the broad silhouette of the single naval Oerlikon mounting: pedestal, long barrel, top drum, two grips and shoulder rests. Reference: [Australian War Memorial P00444.156](https://www.awm.gov.au/collection/C46270), public-domain WWII training photograph. This is a fictional lighthouse defense station, not a historical reconstruction or technical weapon simulation.

## Acceptance

Test each feature before starting the next. Check flag-off restoration, malformed/stale commands, two-player role swapping, release/regrip, solo assistance, retry/day transitions and late snapshots. Inspect actual scene captures. Build IL2CPP ARM64, validate packaged protocol/assets, install without launching and provide headset steps. Compilation, Editor tests, transport tests, installation and actual headset acceptance are separate evidence.

## Final readability pass

The deck battery practical borrows the existing one-room working light slot while the keeper is outside on Floor 4; it does not add a fourth dynamic light. Its priority prevents two bright helmet spots from excluding it from the per-object light list. The sight rings are offset above/beside the drum. Searchlight illumination uses the existing ocean shader, and the signal uses the existing sea/hull surfaces, without shadow maps or camera textures.

Opening prompts fit two lines, unrelated station highlights remain quiet during the lesson, and the ten-second recall checks actual work/floor progress rather than continually allocating a string each frame. A first mine cannot hit the ship. Later waves are bounded to six slots, one wave per watch, and stay outside the normal repair stretches.

Scoring: ship 100, mine 10, watch 50, all adjustable in WartimeTuning. Ship masks and dawn callbacks are deduplicated. Local best persists; host-owned run totals are the crew's shared record. The House board replaces its old footer with compact totals rather than growing beyond its physical surface.

The opening preserves unfinished learning: after an outer-channel explosion, a crew still learning the mine returns to its current gun/searchlight instruction. It is sent downstairs only after that lesson. Held-station guidance follows a role exchange. Both arrival capsules were checked against the actual gallery geometry and moved back from the handles. A separate canopy shader makes the flare-lit fabric visible through the night fog; it adds no dynamic light.
