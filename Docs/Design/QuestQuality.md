# Quest 3 quality baseline — Sprint 5

Authority: Sprint5-Master.md §14, Unity 6000.3.23f1. Step 1.0 is tracked by #90; the final-content re-audit is #127. Network remains LK-M3-CAMPAIGN2 / snapshot 22: these are local rendering/import settings, with no new replicated fields.

The menu is **Lighthouse Keepers → Apply Quest Quality Baseline**. It audits the active Android pipeline, applies the baseline including Lab static/light/probe settings, and writes before/after inventories to `artifacts/s5/quality/`. The separate **Quality → Rebake Quest Lighting** menu rebuilds powered/emergency variants using the existing lighting controller. A build guard rejects settings drift rather than silently changing a release during packaging.

## Required settings and measured cost

**No new Quest measurements yet.** ADB returned no devices on November 12. “Pending” means unmeasured, not zero cost. Editor frame rates, APK success and imported settings are not Quest GPU evidence. The prior 2× MSAA fallback is superseded by this required 4× baseline; only a new matching-view GPU measurement can authorize returning to 2×.

| § | Setting | Before | Required/applied target | Location | Measured cost |
|---|---|---|---|---|---|
| 14.0 | Refresh / budgets | Quest runtime default; telemetry available | 72 Hz; 13.9 ms frame, GPU ≤11 ms, CPU main ≤9 ms | runtime display bootstrap + OVR Metrics | Pending; targetFrameRate alone does not prove XR refresh |
| 14.1 | Android quality | Quest Development, index 0 | Same; other Android-selectable levels must use same pipeline | ProjectSettings/QualitySettings.asset | Pending |
| 14.1 | Actual pipeline | QuestPipeline | Same, GUID 8211712c856274fca823aa424774416a | Assets/_LighthouseKeepers/Settings/RenderPipeline/QuestPipeline.asset | Pending |
| 14.2 | Depth / opaque copies | Off / off | Off / off | QuestPipeline | Pending |
| 14.2 | HDR | Off | Off | QuestPipeline, cameras | Pending |
| 14.2 | MSAA | 2× measured earlier fallback | 4× required new baseline | QuestPipeline | Pending matching-view A/B |
| 14.2 | Render scale | 1.0 | 1.0, authored once; never below 1.0 | QuestPipeline | Pending; raise only with ≥2 ms peak-storm GPU headroom |
| 14.2 | Main light | Per pixel, shadows supported, 20 m | Per pixel; shadows OFF, 15 m ceiling, one cascade, 1024 | QuestPipeline | Pending |
| 14.2 | Soft realtime shadows | Off | Off | QuestPipeline | Pending |
| 14.2 | Additional lights | Per vertex, limit 2, no shadows | Per pixel, limit2, two shadowless oil lanterns now implemented | QuestPipeline | Pending; vertex fallback first if lantern cost exceeds budget |
| 14.3 | Renderer path | Forward | Forward | QuestRenderer.asset | Pending |
| 14.3 | Depth priming | Disabled | Disabled | QuestRenderer.asset | Pending |
| 14.3 | Integrated post | PostProcessData assigned | Null / OFF | QuestRenderer.asset | Pending |
| 14.3 | Renderer features | None | One On Tile Post Processing feature | QuestRenderer.asset | Pending Android Render Graph check |
| 14.3 | Grade | No dedicated on-tile profile | Neutral tonemap, neutral colour adjustment; no vignette/grain/bloom/DOF/SSAO/SSR | Assets/Settings/QuestOnTileVolume.asset | Pending |
| 14.3 | Render Graph | Enabled (modern settings); obsolete field says 0 | Enabled; compatibility mode off | URP global RenderGraphSettings | Pending |
| 14.4 | Stereo | Multi-view | Multi-view | Android OpenXR settings, m_renderMode=1 | Pending |
| 14.4 | Latency | Prioritize Input Polling | Same | Android OpenXR settings | Pending |
| 14.4 | Depth submission | None | None | Android OpenXR settings | Pending |
| 14.4 | Offscreen-only Vulkan | On | On | OpenXR Editor Settings | Pending |
| 14.4 | Meta support / symmetric projection | Support on / symmetric off | Retain; enable symmetry or region culling only after measured A/B benefit | Android Meta Quest Support | Pending, no unmeasured “optimization” claimed |
| 14.4 | Foveated feature / API | On / SRP | On / SRP; eye tracking off for fixed foveation | Android OpenXR feature/settings | Pending |
| 14.5 | Runtime FFR | 0.5, applied in Lab Start | 0.5; startup retry also covers lobby and delayed XR initialization | VisualPassSettings + QuestDisplayBootstrap | Pending lens-edge/text check |
| 14.6 | Dynamic viewport scaling | Feature off; no runtime viewport setter found | Off; URP renderScale is sole resolution setting | OpenXR + source scan test | Pending |
| 14.7 | Scenery GI | Existing authored static flags | Fixed scenery contributes GI; movable props excluded | Lab scene + quality bake menu | Pending |
| 14.7 | Light modes | Baked practicals plus realtime beacon | Fixed lights baked; powered/emergency variants | Lab scene + LightingPreset assets | Pending |
| 14.7 | Probes | Room grids / five reflection probes | Retain room/reflection probes; supplement stairs and outside approach | Lab scene | Pending moving-hand/ship coverage |
| 14.7 | Lightmapper | Progressive CPU, 10 texels/m, 1024 atlas | Request Progressive GPU; document any platform fallback | VisualPass.lighting | Bake evidence below |
| 14.8 | World texture mipmaps | Mixed; raw inventory retained | On for world texture imports; UI/font exceptions | Assets/Art, Assets/WatchDemo, future Assets/Sprint5 | Pending shimmer sweep |
| 14.8 | Android texture format | Mixed | ASTC 6×6 colour, 4×4 normals | TextureImporter Android overrides | Pending memory/GPU measurement |
| 14.8 | Anisotropic filtering | Mixed | Per Texture; ≥4 on grazing floor/wall/wood/stone, 2 elsewhere | Quest quality + TextureImporters | Pending |
| 14.9 | Graphics API | Vulkan + OpenGLES3 | Vulkan only | Android Player settings | Pending device launch |
| 14.9 | Backend / ABI | IL2CPP ARM64 | Unchanged | Android Player settings | APK verification |
| 14.10 | Usually-off checklist | Classic renderer post data assigned; rest off | HDR, classic post, depth/opaque copies, SSAO, depth priming, Deferred all off | QualityBaselineTests | 396/396 EditMode pass |
| 14.11–12 | Measurement/diagnosis | Earlier integrated-build samples, not this source | Same-view per-change OVR Metrics/Profiler/Frame Debugger/Render Graph | Device checklist | Pending |
| 14.13 | Automation | Legacy 2× asset test only | Apply menu, QualityBaselineTests, Android build guard | Assets/WatchDemo/Editor + Environment/Tests | 396/396 EditMode pass |

## Implementation details that matter

Unity 6.3's installed OnTilePostProcessFeature checks the **camera** post-processing flag. That flag must be ON while **QuestRenderer.postProcessData is null** so classic post stays absent. The feature uses a memoryless intermediate attachment on Android XR; it falls back to off-tile texture reads on desktop. Therefore desktop screenshots cannot establish its Quest cost or Render Graph pass behavior.

The vapour shader had an unconditional camera-depth lookup even though the pipeline depth copy was off. The baseline removes that hidden dependency in favor of radial/near-camera fading. Smoke remains a small translucent effect; it does not justify a full-screen depth copy.

The two oil lanterns now exist (November16 story slice). They use the documented no-shadow per-pixel exception. The runtime guard admits those two lights and disables the beacon's supplementary point light when both burn, retaining its emissive glass/visible beam; total enabled realtime lights stays ≤2. A PlayMode regression covers this. This is not permission for new realtime wall lights. Existing baked-room probes and emissive fixtures remain the lighting foundation. Skybox and avatar-body assets are not edited.

## Bake and validation evidence

Actual **Progressive GPU** bake on Apple M2 Pro (OpenCL device named in log). Powered: **2 maps, 4.93 MiB, 17.4 s**. Emergency: **2 maps, 4.93 MiB, 10.7 s**. **444 probes**, **2,227 static renderers**; existing reflection probes retained. Maps are asset-file sizes, not GPU resident memory. Evidence: `Docs/Verification/S5/Quality/bake.txt`. No CPU fallback used.

Full EditMode after application: **396/396 pass**, including QualityBaselineTests. Before graphics Nights 1–3 pass through bed into Night 4, zero logged errors. After graphics Nights 1–3 also pass through bed into Night 4 with zero logged errors. Inspected matching F2 emergency views and the turned pipe bolt: layout/interaction preserved; new bake has slightly different bounce. These desktop views do not exercise Android-only on-tile/FFR. The clean-source development APK built successfully from 6c13885 (IL2CPP ARM64), and APK manifest/CRC/signature checks pass. See `Docs/Verification/S5/Quality/`. Nine texture imports were updated; four are avatar texture compression/aniso metadata only—the source pixels, body mesh, rig and materials remain unchanged. All 20 audited world texture imports have mipmaps and Android ASTC.

Pre-change full EditMode: 393/394. The valve retry test manually set pressure to crew mode without setting the watch's keeper count; retry correctly returned to one-player rules. Full PlayMode stalled in obsolete Bootstrap integration (log retained, run stopped). The current graphics replay is separately recorded; its old Day3Stage assertion and asynchronous lobby-start race are test setup issues, not reasons to rewrite gameplay.

## DEVICE CHECKS PENDING

Install only when ADB returns; do not launch without the lead's request. With permission to run: wear Quest, set 72 Hz, attach OVR Metrics + Profiler, capture 25–60 s each at House, F1, F2, F4, gallery sea and peak storm. Record GPU/CPU, sustained app FPS, draws, triangles and audio voices. Inspect both-eye text, foveation edges, baked powered/blackout states, reflection glass and smoke. Check Frame Debugger/Render Graph for unexpected depth/opaque/classic-post passes and off-tile fallbacks. Later repeat with ship + Drowned + two lanterns at peak storm before step 9.6 can close.

## Preview APK

[Download the Sprint 5 development preview](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/releases/tag/sprint5-preview-20261112), source `6c138852227c2c44204bfd0514592a2d6ec36eb4`. SHA-256: `20c12e9c6c63efe820a11ff31966a9204ec310af2246b666e2f86ca16c2e692b`. It is a task/quality preview, not the completed ship/horror campaign. No Quest is connected, so installation and on-device measurements remain pending.

One-click scene preparation was rerun successfully with no serialized scene drift; expanded QualityBaselineTests **3/3 pass**, including baked fixed fixtures and route-probe coverage. This editor-only follow-up does not change the preview APK runtime content.

Focused current PlayMode: **19/23 passed**. All four failures reproduce with identical messages on pre-quality `785f2d1` (narration hint, legacy beacon deadline, legacy Night1 high-water loss, same-day radio retry). `playmode-comparison.json` records the exact names/messages; no new failures in this set. These remain open technical debt, not passing tests.

Fresh live two-Mac regression **passed**: join/late join, visible avatars, native mono/AEC configuration, proximity and both handheld radio paths, mute, shared guest pipe, shared sleep, leave/rejoin; separate Night3 valve+guest-wrench run also passed. See `Docs/Verification/S5/Quality/crew/`. Editors stayed muted: human voice quality remains unverified.

## November 18 darkness follow-up (#142)

Unity Progressive GPU baked both direct and indirect static light into the existing lightmap UV layout. Material albedo remains separate. This is offline lightmapping, not realtime path tracing. The moving oil lantern uses a shadowless realtime light.

Removed powered maps during blackout, window spill, material self-emission on ordinary station parts/hands, and excess ambient/reflection fill. One 0.30-intensity / 0.85 m baked fixture per room; ceiling support measured against the existing scene. Lamp filaments dim smoothly without rapid flashing. LOW range 0.8 m, HIGH 1.5 m. Handheld-light budget unchanged (up to two), fixed fixtures create no realtime lights.

Rebake: powered two maps / 4.82 MiB, emergency two maps / 4.49 MiB; 444 probes, 2,227 static renderers. Map selection was exercised on power return/loss in Play Mode. 3 quality + 8 lantern + 3 equipment checks pass. Reviewed actual off/LOW/HIGH and fixture captures in `artifacts/s5/grip-darkness`; these are Editor images, not a Quest GPU measurement. Quest readability, safe navigation in darkness, and sustained GPU/CPU cost remain pending.

## Control/weapon pass — bounded flare exception (#143)

The existing moving lantern lights are now 85° forward spots (55° inner cone), with a small feathered cookie. They follow the held tool, not the head. No light is added for this conversion. Day 1 oil remains unlimited in both modes.

The flare adds **one temporary shadowless point light**, range 3 m, intensity 2.2 while flying; a dimmer remnant fades over 8 s after impact. One shared pistol has one round per night. This is an explicit exception to the regular moving-lantern budget: at most two lanterns plus one temporary flare light. Fixed House/tower bulbs remain baked. The projectile uses bounded line meshes, one impact mesh and at most 24 short-lived sparks; no bloom. Additional Lights stays Per Pixel (serialized value 1), limit 2, without shadows. Peak-storm Quest GPU/CPU with two HIGH lanterns + flare is NOT VERIFIED and stays in DEVICE CHECKS PENDING.


## December 7 final-touches playtest polish (#152)

The current Survival direction supersedes the November near-black lantern setting for **powered** rooms. Each of the four tower fixtures now bakes at intensity 1.5 and range 6 m, matching the House fixture's intensity. The House retains range 3.1 m. There are still exactly five fixed baked lights; no extra realtime fixture or render feature is introduced. The shared shadowless working light sits at the actual bulb and uses intensity 12 / range 8 m in tower rooms. The tower material emission floor is reduced from 0.55 to 0.045 so visible shading comes principally from the practical lighting. Outages still select the separate emergency lightmaps and enable the backup headlamp.

Actual Progressive GPU rebake: powered **2 maps / 4.88 MiB / 10.1 s**; emergency **2 maps / 4.83 MiB / 9.2 s**, 444 probes and 2,227 static renderers. See `Docs/Verification/FinalTouches/Polish/bake.txt`. The baked-fixture assertion now tests this requested readable-room design; the Android/URP/texture and runtime scaling/FFR checks are unchanged. QualityBaselineTests: **3/3 passed** within the 51-test focused Edit Mode run. This is not a device GPU measurement.
