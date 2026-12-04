# Skills researched for the Back to Atoms prototype

> Prototype archive. Triangle counts, the lemon model, asset instructions, and test results describe the earlier version. See [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md) and [PROGRESS.md](PROGRESS.md) for the active project.

## Skills applied to the prototype

| Priority | Skill | Why it was relevant | Application |
|---|---|---|---|
| 1 | `impeccable` | The menu, level selection, and HUD needed clear hierarchy and consistent behavior at different screen sizes. | Play was the primary action. Secondary actions were grouped, and the Morning Kitchen card was emphasized. The layout used Unity anchors and the Canvas Scaler. |
| 2 | `blender-core` | Core items needed readable silhouettes and editable sources. | The banana and lemon Blender sources were saved in `Tools/Blender/back_to_atoms_props.blend`. |
| 3 | `blender-game-optimization` | The WebGL target and 50-triangle limit required measured geometry and material budgets. | The banana and lemon each used 46 triangles and two materials. Low-poly meshes replaced the Unity placeholder meshes. Each item prefab was limited to 50 visible triangles. |
| 4 | `blender-asset-qa` | Even simple models can have flipped normals, overlapping UVs, or incorrect ground contact. | Both models passed geometry, UV, scale, and base-position checks without errors or warnings. The wireframe and material contact sheet was saved in `Tools/Blender`. |
| 5 | `blender-export-pipelines` | FBX offered a stable Unity import workflow without extra packages. | Two FBX files were exported with a Unity preset. `UraiSceneFactory` assigned the URP prefab materials. |

Prototype notes include experiments with generated menu illustrations. For the active build's asset sources and status, see [CREDITS.md](CREDITS.md) and [PROGRESS.md](PROGRESS.md).

## Skills considered for follow-up

- `blender-hardsurface-modeling` for giving the knife, blender, blowtorch, battery, and box distinct forms within the triangle budget.
- `blender-lighting-lookdev` for bringing scene lighting and material colors together once the Game View is available for direct review.
- `impeccable` for reviewing the Game View at narrow, 16:9, and ultrawide resolutions.
- `improve-animations` for motion ideas. Its guidance focuses on web/CSS and is read-only, so the Unity implementation needs its own review.

## Technical references

- Anchors and the Canvas Scaler work together to support different aspect ratios. [Unity: Designing UI for Multiple Resolutions](https://docs.unity3d.com/cn/2018.3/Manual/HOWTO-UIMultiResolution.html)
- Imported models become prefabs. Editor scripts assign the project's URP materials. [Unity: Importing Models](https://docs.unity3d.com/es/2021.1/Manual/ImportingModelFiles.html)
- Lightweight models and textures reduce WebGL download size and startup time. [Unity: Building and running a WebGL project](https://docs.unity3d.com/ru/current/Manual/webgl-building.html)
- Profile performance on the target build as well as in Editor Play Mode. [Unity: Profiler](https://docs.unity3d.com/es/2021.1/Manual/ProfilerWindow.html)

## Verification records

- Blender `blender-asset-qa` reported 46 triangles each for the banana and lemon. Both passed without warnings.
- `blender-game-optimization` confirmed both used two materials and fit the web prop budget.
- Unity `UraiSetup.BuildProject` ran successfully multiple times. The latest log, `Logs/skills_final_setup.log`, contains no `error CS` entries.
- The last Unity EditMode run recorded 12 passes, 0 failures, and 0 skips in `Logs/skills_final_tests.xml`. It covered the **50 visible triangle maximum per item prefab** and the material colors for banana stages.
- Game View rendering and WebGL still needed verification for final visuals and browser frame rate.

