# Final touches — playtest polish evidence

PR #152, branch `final-touches`, protocol **LK-FINAL-TOUCHES2 / LK-Lab-Coop-v65**. This follow-up addresses the first pump playtest; the previous v64 delivery receipts remain in the parent directory.

## Executed checks

- **51 Edit Mode checks passed**, zero failures (`edit-final.xml`): pump rules and ownership, starter timing, command validation, compressed snapshot transport, radio-code agreement/retry/replica, avatar gestures and all three Quest quality checks.
- **24 Play Mode checks passed**, zero failures (`play-final.xml`): actual water drainage, high-water recovery/loss/retry, local hand motion between network samples, Owen's real pump and telegram routes, role-private physical ENTER input, complete code/reset, one stair landmark, pointing/fist gesture, fitted walkie grips and belt return, briefing, lighting and watch replication.
- **2 final telegram checks passed** after correcting the printed UV orientation, lettering size, key-label clearance and bench placement (`telegram-final.xml`).
- **3 final capture/interaction checks passed** after the final telegram asset import (`capture-final.xml`).
- Screenshots use the shipping render path in the actual Lab scene. Inspected the pump, both telegram permissions, stair markers, all five rooms, blackout, pointing hand and walkie grips. These are controlled Editor views, not headset captures; the separate capture camera can show the local avatar/HUD from the side. `contact-sheet.png` is an overview. The close telegram and pump images are the useful detail checks.

The first visual pass exposed oversized TMP lettering, a mirrored paper UV, a partially buried ENTER legend and a tray/wrench overlap. Corrected and re-captured them. The printed night changes with the watch; the whole code comes from the same `RadioState.CodeSymbol` values as the radio buttons. The Keeper sees a relay instruction; Owen's read animation does not reveal the Keeper's paper.

Local held-pump visuals follow the tracked contact every frame. Shared samples remain host-validated complete strokes, sent every 0.05 seconds; remote visual interpolation has a 0.06-second response. No additional drainage is predicted or awarded on the client.

## Lighting and assets

Progressive GPU baked the two existing variants: powered 2 maps / 4.88 MiB / 10.1 seconds; emergency 2 maps / 4.83 MiB / 9.2 seconds. Both retain 444 probes and 2,227 static renderers (`bake.txt`). Only four authored tower-light intensity/range pairs change in the scene. The existing House fixture stays at 1.5 / 3.1 m; tower fixtures now use 1.5 / 6 m. There are still exactly five fixed baked lamps. Dynamic fill is pooled at the actual bulb, not the room center; no additional realtime light or render feature is added.

The older fixture assertion enforced near-black lantern gameplay. It now checks the user's current readable powered-room requirement. The Android/URP/texture, fixed-light count/bake type, and runtime FFR/no-viewport-scaling assertions remain intact. This is a deliberate design update, not an unchanged-test claim.

The telegram is an original 866-triangle Blender model with original period-style artwork. The existing pump remains 6,336 triangles. Painted enamel, brass and rubber textures use Android ASTC with mipmaps; typography uses a higher-resolution printed texture. Reproducible authoring scripts and Blender files are in `Tools/FinalTouches/`.

## Limits

No live two-Quest run, headset readability/comfort or sustained device frame-time measurement is claimed. The Editor's replicated state checks do not establish live transport or human voice quality. Installation and gameplay acceptance are separate. Use `Docs/FinalTouches/HeadsetTest.md` for the remaining checks.

## Build handoff

APK build and installation pending at this implementation checkpoint. The final receipt will identify the exact source SHA, APK hash, packaged validation and installation result.
