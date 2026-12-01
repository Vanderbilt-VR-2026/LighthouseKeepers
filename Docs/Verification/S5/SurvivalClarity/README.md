# Survival briefing and guidance clarity

The Survival briefing introduces the crew's job and lists Floors 1–4 in order. The tracker directs each player to the relevant floor before showing the action, including the partner's job and the bunk. Picking up a handheld walkie explains the existing right-hip clip. Old Harbor Master recordings are silent in Survival; objective and hint text uses the existing first-time typewriter reveal and sound. Campaign audio is unchanged. The recordings remain available for later work.

The existing bake and bulb glow are supplemented by a texture-preserving lift on nearby surfaces in Survival when the lights circuit is powered. It follows each bulb’s flicker and turns off during blackout. No realtime lights were added. The House light retains its earlier behavior. An inspected, staged Editor capture shows [F2 in blackout](f2-blackout.png) and [with power](f2-powered.png); both also show the full two-line walkie direction. Headset brightness and readability, plus GPU cost, still need a device check.

## Verification

- Unity 6000.3.23f1, Editor muted: focused Edit Mode guidance, briefing, lighting and narration checks passed 82/82; after the final layout and lighting change, 55/55 focused checks passed. The final full Edit Mode run passed 723/728, with the same five existing stair-liner, story-caption, two Campaign sabotage and architecture-boundary failures as the previous baseline.
- Muted Play Mode passed 5/5, including actual-scene transitions House → Floor 2 → Floor 1 → Floor 3, bed instructions, belt hint, water warning without speech, powered/blackout F2 bulb, objective recall and Survival lobby selection. After the final layout and lighting change, 4/4 focused checks passed, including complete two-line text and surface response on all four floors. These use staged rig positions and state; they are not a complete human playthrough.
- Two muted Mac Editors joined a real Photon crew, received complementary generator and valve assignments, shared the engine-start and flood result, and restarted from a guest request. No Harbor Master clip played on either peer. [Task events](two-peer-tasks.jsonl) · [silence events](two-peer-silent.jsonl). Actions were staged; this was not a physical-controller or complete-night test. The APK build remains pending.

Both players must use network versions `LK-S5-SURVIVALGUIDE1` / `LK-Lab-Coop-v60`. Install and worn-headset acceptance are pending; do not launch on the Quest without the user's request.
