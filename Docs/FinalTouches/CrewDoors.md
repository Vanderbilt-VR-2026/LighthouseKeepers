# Crew, bunks, sea and physical doors

This is the Final Touches preview in PR #152, based on the merged Sprint 5 Survival game. It does not replace the separate Storm Watch work in the root checkout. Both players need **LK-FINAL-TOUCHES3 / LK-Lab-Coop-v66**.

## Observable behavior

- Touch the telegram paper or ENTER key with an open hand, pointed finger or fist. Only the Machinist receives the complete code. Owen reads and relays it in solo.
- Walkie fingers wrap around the case using an authored radio pose. The accepted wrist orientation is retained. The right-hip clip remains usable.
- The two older keepers wear navy jackets, blue shirts, black ties and hardhats. The Keeper has a full beard; the Machinist has a moustache. Your partner's helmet lens turns on with the existing outage light and goes dark when room power returns.
- Remote bodies receive the sender's floor and calibrated standing height. Feet sample stair treads, and observer-side clearance limits the rendered body at walls and ceilings. This never moves the local tracked camera or changes authoritative hand reach.
- Floor 3 has a fitted two-berth bunk and wardrobe alcove. Each human grips a different berth; one vote alone cannot advance the day. Walking away, stale tracking or disconnecting clears the berth. In solo, Owen walks upstairs to occupy the other berth. Nobody is teleported into the upper bed.
- Outside, the sea rises gradually with storm/flood pressure while the existing waves keep their natural timing. A visible intake pipe connects the Floor 1 pipe to the water. Interior flooding remains authoritative; a modest swell variation applies after Day 1.
- The House sea door, tower connecting door and Floor 4 gallery door swing with a gripped handle, palm contact or body contact. Push from either side, release, regrip and close. The gallery exit has a glass pane, frame, hinges and handles on both sides. Floor 4 glazing is clearer but keeps its solid collision boundary.
- Opening an exterior door increases nearby wind/rain and ship sound; closing it muffles them. Moving door leaves also muffle proximity voice. Walkie reception keeps its existing radio path. Quiet hinge and latch sounds come from the door.

## Authority and rendering

The host computes door angles from authenticated tracked hands and body contact. Clients send door/hand IDs and held state, never an angle. One hand owns a door at a time; the lease expires after 0.6 seconds without refresh. Releases and disconnects clear ownership. Snapshots carry three bounded angles and two bunk occupants. Pose packets are 118 bytes, including floor and stature. Invalid, stale, replayed and distant grip commands are rejected.

Normal swing doors step aside during the existing campaign scare gates. Owen pushes doors along his existing route. No runtime scene objects are saved into the authored scenes. Clear glass uses a small URP/XR shader without HDR, depth or opaque textures. Helmet lenses reuse the two existing headlight beams; they do not add realtime lights. Quest quality settings remain unchanged.

## Verification and limits

See [executed evidence](../Verification/FinalTouches/DoorsAndCrew/README.md) and the [headset check](HeadsetTest.md). Tests cover rules, real scene colliders, stair paths and live Photon transport between two Editors. These are not evidence of natural two-Quest play, headset comfort or sustained performance. Audio routing is inspected numerically with muted Editors; final audible balance remains a headset check.
