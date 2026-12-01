# Survival briefing and guidance clarity

The Survival briefing introduces the crew's job and lists Floors 1–4 in order. The tracker directs each player to the relevant floor before showing the action, including the partner's job and the bunk. Picking up a handheld walkie explains the existing right-hip clip. Old Harbor Master recordings are silent in Survival; objective and hint text uses the existing first-time typewriter reveal and sound. Campaign audio is unchanged. The recordings remain available for later work.

The existing baked room-light presentation and bulb glow are brighter in Survival when the lights circuit is powered. No realtime lights were added. Blackouts and the House light retain their earlier behavior. The brightness and readability still need a headset check.

## Verification

- Unity 6000.3.23f1, Editor muted: focused Edit Mode guidance, briefing, lighting and narration checks passed 82/82; the final full Edit Mode run passed 723/728. Its five failures are the same existing stair-liner, story-caption, two Campaign sabotage and architecture-boundary failures as the previous baseline.
- Muted Play Mode passed 5/5, including actual-scene transitions House → Floor 2 → Floor 1 → Floor 3, bed instructions, belt hint, water warning without speech, powered/blackout F2 bulb, objective recall and Survival lobby selection. These use staged rig positions and state; they are not a complete human playthrough.
- The two-Editor transport check and Quest build are pending.

Both players must use network versions `LK-S5-SURVIVALGUIDE1` / `LK-Lab-Coop-v60`. Install and worn-headset acceptance are pending; do not launch on the Quest without the user's request.
