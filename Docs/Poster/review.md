# Part A — image review, 2 December 2026

Four preview/refinement rounds preceded the full-resolution run. All fourteen final PNGs were inspected, including the hero re-rendered through the batch entry point. No poster layout has been started: this is the explicit Part A8 review gate.

## One verdict per shot

| Shot | Verdict | Reason / remaining work |
|---|---|---|
| 01 hero A | Alternate | Clear tower silhouette; the ship merges more with the House than C. |
| 01 hero B | Cut | The House obscures the ship and weakens the central relationship. |
| 01 hero C | Preferred hero | Strongest ship/tower separation and leftward beam; rain and waves still show the game's stylized construction. |
| 02 beacon | Keep composition | Keeper, wheel and ship read together. Hands need a small exposure lift for print. This is the real outside gallery control, not an invented indoor wheel. |
| 03 pipe | Re-shoot recommended | The actual wrench jaw sits on the actual bolt and the water catches the light, but the bright wall and shoulder take too much of the frame. Move closer to the joint and make the wrench silhouette clearer. |
| 04 generator A | Preferred generator | Starter action, textured housing and warm practical lighting read clearly. Existing control labels remain busier than ideal. |
| 04 generator B | Alternate / re-light | Better three-quarter depth, but starter cord and hand disappear into the dark. |
| 04 generator C | Cut | Foreground torso blocks the main action. |
| 05 radio | Keep | Readable illuminated meters, real dial and posed hand. No invented telegram placed beside the radio: the real shared clue remains downstairs. |
| 06 crew A | Conditional keep | Both bodies separate well and occupy the actual two-person generator positions. The helper's assist hand needs more light to make the division of work obvious. |
| 06 crew B | Cut | Bright faces and overlapping bodies weaken the atmosphere and teamwork read. |
| 06 crew C | Cut | Clipped foreground body and hidden controls. |
| 07 verticality | Detail only | Useful portrait of the real stairs, but it shows one enclosed flight. It does not fulfill the four-floor overview; a factual floor diagram is preferable to removing walls and calling it gameplay. |
| 08 House | Backup / re-shoot if needed | Shows actual bench, tools, note, crew code and job board. It does not supply the requested kettle/oilskin vignette, and the bright board dominates. |

## Three weaknesses still worth fixing

1. **Hand actions need a stronger silhouette.** Pipe and assist-hand shots remain weaker than radio and starter. A closer camera and a restrained local light on the actual grip will help more than additional post-processing.
2. **Materials and silhouettes are still the actual low-poly game.** The ocean and rain remain stylized; some avatar joints are obvious at full size. Lighting improves separation but cannot turn those models into different assets. Avoid promising a photorealistic game from this sheet.
3. **Architecture and props differ from the brief.** The gallery wheel is outside, hardhats replaced handheld lanterns, the House has a job bench, and walls enclose the staircase. Keep the poster honest about those facts. Use a diagram for the full vertical route after the source audit.

## Changes made after inspecting previews

- Replaced the temporary low-poly capture ocean with a denser sampling of the existing game's wave shader; kept the game's tower, island and steamer geometry.
- Moved hero cameras to separate ship and tower; lifted sea highlights without turning the scene to daylight.
- Disabled opaque-looking capture window shading, reduced visible chromatic fringing, and tuned the warm key / cool rim per shot.
- Replaced the floating/disembodied hand experiment with the actual complete keeper model and pose solver; seated the wrench jaw on the nearest real bolt and placed the stair actor on the actual step surface.
- Removed the capture's blank timing panel and bright debug-looking overlays; retained real controls and their positions.
- Tested restoring materials, transforms, render settings, quality and time even after an intentional exception. Corrected the capture quality-slot restoration and offline-flag cleanup.

## What is intentionally cut or unclaimed

No AI hero, no invented Fresnel-wheel position, no fabricated hand-held lantern feature, no invented House kettle, no four-floor cutaway passed off as a screenshot. Staged two-keeper poses are not proof of networking or input behavior. No Quest performance or headset brightness claim is made. The existing Quest settings remain unchanged.

The source is `sprint-5` at `9db0a8b6`, ahead of main at the start of this task. The final poster's facts must be reconciled with main after the image review. Setting, campaign shipping status, the course metadata and team contribution claims are pending that Part B audit. QR destination is pending the user. **Do not label these Part A PNGs 300 DPI at full-poster width; native larger masters are required after selection.**
