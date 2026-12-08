# Final Touches — finishing pass

Worktree: `~/LighthouseKeepers-FinalTouches`, branch `final-touches`, PR #152. This extends the separate Survival preview. It does not replace the root checkout's Storm Watch experiment or merge into main.

## Intent and observable behavior

Keep the existing cooperative watch readable and physical. Repairs still require the same shared actions; the flood, ship route, aiming tolerance, wheel gearing and host-owned outcomes are unchanged.

- **Beacon:** the same wheel drives the optic's heading, including before a ship arrives. A single forward lens and reflector replace the glowing central capsule. The surrounding Fresnel glass is less orange and emissive. The beam is more visible through rain, and a warm cone moves across the ship's actual hull as the player aims. Missing the ship does not extinguish the physical lamp. The existing guidance rule still determines whether a ship progresses safely. The pointer sits beyond the gripping rim, not through the fingers.
- **Pump/wheel hands:** separate measured round-handle poses fit both hands. The wheel retains the point on its rim selected by the hand; it does not pull the controller to a fixed handle. The pump stays attached throughout its stroke. Only the cosmetic glove moves; tracked controller transforms remain untouched. Wrench and walkie poses are preserved.
- **Fuel:** a short curved stream, changing thickness, droplets and a small filler splash replace the brass straight line. The effect starts only during an eligible held pour and ends on release. Fuel accounting, range and tilt rules are unchanged.
- **Headlamp:** press **Y** to toggle your own lamp even in a powered room. A room-power change restores automatic behavior: on in a blackout, off after power returns. A partner sees the correct lens and beam state. There are still only two pooled headlamp spotlights. **B** remains objective recall; Y no longer also recalls dialogue.
- **Stairs/jump:** the old invisible barriers across the interior Floor 3/4 cut-outs are removed. Step off to drop onto the solid floor below, or click the **left stick** for a small hop. Holding the button does not repeat jumps, and there are no air jumps. This uses the installed XRI Jump/Gravity/CharacterController path; exterior balcony rails remain.
- **Bedroom:** original Blender belongings fit the existing bunk alcove: one hanging jacket with a repaired shoulder, an empty hanger, two pairs of boots, two enamel mugs and a framed pair of keepers. Six combined mesh renderers, 5,824 triangles, no new lights. Both berth interactions remain accessible. Existing environmental notes remain.
- **Briefing:** the control page uses two large cards with clear button names instead of a small diagram surrounded by arrows. The first two pages and headset-relative placement stay the same. Reopen with LEFT MENU → READ THE DUTY BRIEFING.
- **Lobby:** dusk outside, warm practicals inside, a restrained chart illustration and a clearer PLAY entry. The role cards separate each role's three responsibilities from its selection/ownership state. Host, join, swap and solo behavior use the same transport.

## Music

The supplied `Density & Time - AETHER.mp3` supplies the calm lobby and routine Survival work. The arrangement remains long-form instead of being cut into repeated short phrases. At a ship approach or 58% flood danger, existing non-horror tension music crossfades in; at 80% danger/failure, the existing crisis cue responds promptly. Ten safe seconds and an eight-second transition boundary allow a return to calm. The calm track resumes its previous position rather than repeating its opening. These are paced transitions, not a claim of beat-perfect synchronization. The hidden Campaign retains its existing soundtrack.

The imported `Assets/Audio/Resources/Aether/calm-watch.ogg` streams at 44.1 kHz stereo. Source duration: 527.02 seconds. It uses -5.5 dB gain and an eight-second tail-to-head crossfade, yielding a 519-second loop. The supplied source file is unchanged. Music remains under speech through the existing mix; no AI narration was added.

Preparation with FFmpeg:

```sh
ffmpeg -i 'Density & Time - AETHER.mp3' -filter_complex \
'[0:a]volume=-5.5dB,asplit=3[body][tail][head];[body]atrim=start=8:end=519,asetpts=PTS-STARTPTS[b];[tail]atrim=start=519:end=527,asetpts=PTS-STARTPTS[t];[head]atrim=start=0:end=8,asetpts=PTS-STARTPTS[h];[t][h]acrossfade=d=8:c1=tri:c2=tri[j];[b][j]concat=n=2:v=0:a=1[out]' \
-map '[out]' -ar 44100 -ac 2 -c:a libvorbis -q:a 5 calm-watch.ogg
```

## Architecture and budget

`FinalTouchesTuning` exposes hop height, beam reach/strength/opacity and fuel width/emission rate. `KeeperPoseFrame` now carries a validated one-byte lamp mode; the wheel adds hand pose 6. Both peers must use **LK-FINAL-TOUCHES4 / LK-Lab-Coop-v67**. The existing host still owns station/ship/flood state. The beam's distant hull illumination is an analytic shader cone, not another long-range real-time light. Fuel particles are capped at 32. No Quest rendering baseline, post-processing setting, lightmap or resolution setting changes.

## Headset acceptance

1. Open the lobby, choose each role and join a friend on the same v67 APK. Check that role duties, selected status and crew code are readable and don't overlap.
2. Read page 3 of the briefing. **Y** toggles only your lamp while the generator runs. Your friend should see it. Cut room power: backup comes on; restore power: automatic backup switches off. **B** must still show your next job.
3. Use the pump with each hand through full strokes. Grab the beacon rim at the top, sides and bottom. Look for finger/handle clipping, thumb placement and a visible snap on release/regrip.
4. Pour fuel with the generator off. Check that you can see liquid from the spout into the filler, with small droplets; release the can and verify the stream stops.
5. On the Floor 4 gallery, turn the wheel and watch the directional optic and beam move with it. Aim across the ship's hull: it should brighten under the beam. Keep tracking to guide it; move off target and check the existing warning/progress response.
6. Walk or hop through an open interior stair gap and land below. Click the left stick once, then hold it: one hop only. Verify your friend's feet/body follow the landing and the outside rail still blocks the edge.
7. Inspect the bedroom's jacket/hanger, boots, mugs and photograph. Check walls, bed rails and both sleep grips for overlap or blocked reach.
8. Listen through calm work, a ship approach/high flood, recovery and sleep. AETHER should have room to play; transitions should not pop or cut to silence. Check speech/tool sounds remain clear over the music.

Editor checks establish implementation behavior. Worn grip feel, both-eye readability, locomotion comfort, audible balance, a full two-Quest watch and sustained CPU/GPU performance remain separate acceptance work.
