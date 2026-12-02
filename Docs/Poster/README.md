# Lighthouse Keepers poster — Part A review checkpoint

**Stop here for the user's image review.** Part A8 explicitly requires a reply before Part B. No replacement poster layout has been started. The principal final deliverable, after that review, is one editable **48 × 36 inch PowerPoint poster**, with the requested HTML, PDF, PNG and light-body PDF companions.

Open [contact-sheet.png](contact-sheet.png) for the eight shot categories, [contact-sheet-all.png](contact-sheet-all.png) for all fourteen angles, and [review.md](review.md) for the selection and remaining weaknesses. Every full-resolution PNG was opened and inspected. The contact sheets preserve aspect ratios; their bars are not part of the captures.

## Capture source and scope

- Source checkpoint: `9db0a8b6`, `sprint-5`, in `~/LighthouseKeepers-M3`. This is the latest RoomLight/Survival source in this worktree. The last installed APK was built from `2c45dce2`.
- At capture start, `team/main` was `cdb5e574`. PR [#150](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/pull/150) contains the unmerged RoomLight work. Nothing was merged into main.
- The root folder stays on `coop/two-headsets`; its work and branch were not changed. Its older `Docs/StormWatch.md` describes a different three-watch implementation. Do not combine those claims with this Survival build.
- These are **staged desktop Unity renders with enhanced capture lighting**, not Quest screenshots, measured device performance, or evidence of a live two-headset session. Both keepers use the game's actual avatar and pose driver. No generated image or third-party concept art was used.

## Re-shoot

Unity: `6000.3.23f1`. Open this worktree and save any personal scene edits first. The tool refuses to replace a dirty scene or run inside an unrelated live Play session. It opens its own offline lobby, enters Survival, applies each shot's state, settles for at least 0.65 seconds and another frame, freezes, renders, then restores state. It exits Play and restores the previous scene setup afterward.

Menus:

1. **Lighthouse Keepers → Poster Capture → Create or Update Capture Assets** (only needed when regenerating the dedicated assets).
2. **Lighthouse Keepers → Poster Capture → Run Shot List** (native resolution).
3. **Adopt Recorded Avatar Poses** copies resolved actor poses into the shot assets after a staging change.

The menu mutes the Editor before starting; it does not change project or build audio. All code and shaders are in `Assets/Editor/PosterCapture/`, with an Editor-only assembly and separate Editor test assembly. No capture code executes in a player. Nothing needs to be installed on the Quest.

With this worktree's Editor closed:

```sh
cd /Users/aneeshvasamreddy/LighthouseKeepers-M3
/Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app/Contents/MacOS/Unity \
  -batchmode --burst-disable-compilation \
  -projectPath "$PWD" -buildTarget StandaloneOSX \
  -executeMethod PosterCapture.Batch.RunAll \
  -logFile /tmp/lighthouse-poster-capture.log
```

Do not add `-quit` (the asynchronous runner exits after restoration) or `-nographics` (it needs the GPU). Optional: `-posterFilter 01-hero-c` captures one shot; `-posterPreview` captures a 1280-pixel review. The filtered native-resolution batch command was actually run and exited with code 0: [proof](evidence/batch-proof.txt).

The `PosterShot` assets in `Assets/Editor/PosterCapture/Shots/` store camera, lens, focus, exposure, power, storm, flood and avatar poses. [shot-list.md](shot-list.md) records those exact values. `PosterStaging.cs` supplies the named recipes, including prop placement, lights, ocean sampling and particle warm-up. Reproduction fixes compositions and states; individual rain particles and wave phase can vary between runs.

## Rendering and isolation

`PosterCaptureURP.asset`, `PosterCaptureRendererData.asset` and the `PosterCapture.asset` Volume Profile are separate assets. The new `PosterCapture` quality level excludes Android, iPhone and Lumin. Android's default remains **0**, and the existing quality levels are unchanged. The capture session restores the active quality, its pipeline, time scale, environment, lights, volumes, materials, renderer state, moved transforms and the offline test flag. An exception test checks restoration. Every final shot also logged the original gameplay state restored.

The dedicated path enables HDR, depth/opaque textures, four shadow cascades, 4096 main shadows, additional per-pixel lights with shadows, SSAO, ACES, bloom, grain, subtle grading and per-shot DOF. Capture-only key/rim/fill lighting replaces flat ambient; window cookies, beams, rain, wet material clones and a denser version of the existing ocean mesh are temporary. No capture camera, light, volume or material swap is saved into a gameplay scene.

The configured asset requests **8× MSAA**. On this Mac's M2 Pro, HDR half-float render targets support **4×**, so only a disposable runtime clone uses 4×. Interior and portrait shots render at **2× target dimensions**, then box-downsample. Heroes render at native **5120 × 2160** to keep shared-memory use bounded. Interior targets are **2560 × 1440**; stairs **1440 × 2560**. PNGs are RGB8: Unity's tested 16-bit input encoder still emitted an 8-bit PNG header. No JPEGs are used.

Flat status lamps were replaced or hidden **only during capture** because shipping indicator presentation is coupled to interaction feedback. Follow-up [#151](https://github.com/Vanderbilt-VR-2026/LighthouseKeepers/issues/151) keeps the real-build upgrade separate and requires gameplay/headset checks.

## Verification executed

```text
QualityBaselineTests (unchanged):  Total 3, Passed 3, Failed 0, Skipped 0  [1.07 s]
PosterCaptureSafetyTests:         Total 2, Passed 2, Failed 0, Skipped 0  [0.03 s]
Full capture:                     14 PNGs, 14 original-state restoration confirmations
Filtered batch capture:          1 native hero, exit code 0, state restored
Editor mute / restored quality:  true / 0
```

Evidence: [quality tests](evidence/QualityBaselineTests-final.json), [isolation tests](evidence/PosterCaptureSafetyTests-final.json), [capture log](evidence/full-capture.txt), [before hashes](evidence/protected-assets-before.json), [after hashes](evidence/protected-assets-after.json). The seven protected files match byte for byte: QuestQuality documentation, graphics settings, player settings, Quest pipeline, Quest renderer, Lab scene and the checked avatar material. The Editor's unrelated TimeManager serialization-format migration was discarded. Network remains **LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63**; no synced state changed.

## Print-resolution gate for Part B

These are the requested Part A target sizes, not yet print masters for arbitrary placements. At 300 DPI, a 5120-pixel hero can span **17.07 inches**, a 2560-pixel tile **8.53 inches**, and the 1440-pixel portrait **4.80 inches**. A 48-inch-wide hero needs **14400 native pixels**. Do not upscale these files and claim 300 DPI. Once compositions are selected and actual placements known, capture larger native masters (tile-render if necessary); Part B's build must reject insufficient pixel density. No print-ready PDF/PPTX is claimed at this checkpoint.

The later fact audit must resolve the setting and shipped scope from the actual main build: older 1923 story material conflicts with WWII briefing material, and this worktree's campaign is marked WIP. The requested diagram also calls Floor 3 the radio floor; in this captured build Floor 3 is the bedroom and both radio and beacon are on Floor 4. The user's QR destination is still needed before final exports; do not print a placeholder QR.
