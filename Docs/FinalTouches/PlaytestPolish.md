# Final touches — headset feedback, December 7

Continue PR #152 on `final-touches`; preserve the other worktrees. The first Quest playtest accepted the pump's location and recovery mechanic, but found the guidance busy, pumping stepped, materials too dark, gauge labels floating, and room lighting inconsistent.

## Intended behavior

- Replace the breadcrumb trail with one quiet yellow marker at the next relevant stair entrance/landing (or House doorway). Keep the existing current-control highlight. No arrows drawn along the whole path.
- Retain the compact Floor 2 diaphragm pump. Use weathered colored enamel, aged brass and a contrasting rubber cross-handle; put the water labels on a gauge face. Grip and push down, then return for the next stroke. Render the held handle at tracking rate; retain authoritative complete-cycle accounting and interpolate remote movement.
- Replace the old open logbook on the House bench with an original 1940s-style telegram in a small receiving tray. A physical ENTER key reveals the complete current-night code to the Machinist only. The Keeper sees the relay instruction, never the answer. Owen still fetches/relays it in solo. Retry/night/duty changes must not expose stale text.
- Empty hand: grip curls middle/ring/little fingers while leaving index and thumb extended; adding trigger closes the fist. Actual held tools retain their fitted grip poses. The same gesture is visible to a human partner.
- Rebuild powered/emergency static lighting around the existing practical bulbs on every floor. Place the pooled realtime fill at the actual bulb, and reduce material self-glow that obscures the bake. Preserve Quest rendering limits and the accepted lobby layout.

## References

Original game artwork, with period typography/layout informed by the [Library of Congress wartime telegram](https://blogs.loc.gov/manuscripts/2024/06/of-note-pondering-the-stains-on-a-telegram/) and [1942 telegram in the Portal to Texas History](https://texashistory.unt.edu/ark:/67531/metapth978109/m1/1/). No historic personal message is copied into the game.

## Verification

Check stair direction with different start floors, local/remote pump motion, complete/released/competing strokes, both hand gestures with tools preserved, role-gated ENTER interaction, complete code/radio agreement and Owen's bench approach. Inspect actual scene screenshots of the pump, telegram (both roles), stairs and all lit floors. Run the focused regression plus Quest quality checks (update only the obsolete fixture-brightness expectation for the new room-lighting requirement); build/install a fresh APK without launching. Device performance and the feel of the revised controls still require a headset playtest.

Implementation is complete. The focused 51 Edit / 24 Play checks pass; 2 follow-up telegram checks pass after visual corrections. GPU bakes and inspected captures are recorded in [verification](../Verification/FinalTouches/Polish/README.md). Headset acceptance remains separate.

The v65 APK has now been built, installed without launch, and published. See [the handoff receipts](../Verification/FinalTouches/Polish/README.md#build-handoff) and [the headset checklist](HeadsetTest.md).
