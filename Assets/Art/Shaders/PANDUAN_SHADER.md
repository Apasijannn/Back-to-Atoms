# Toon shader and visual test scene guide

All game items use **`Urai/Item Toon`**, defined in [ItemToon.shader](ItemToon.shader). This guide covers previewing, editing, and assigning its materials.

The tutorial uses a separate UI shader, [TutorialSpotlight.shader](TutorialSpotlight.shader). `SpotlightOverlay` projects items or HUD elements onto the screen. `SpotlightMask` draws up to two soft-edged openings and helps determine which areas accept clicks. Item materials still use `Item Toon` and `ToonSettings`.

Run the demo in `Gameplay.unity` to inspect the models under a spotlight. Check the banana, charred peel, and blender button at 16:9 and in a narrower window. During the drag step, verify the charcoal and blender have separate openings and that the charcoal can cross the dimmed area.

## 1. Visual test scene

Open `Assets/Scenes/VisualTest.unity`.

- The rows of spheres and cones at the front demonstrate individual shader settings. Their materials in `Assets/Art/Materials/Tes/` are separate from game materials.
- The tools, items, and results sections show every FBX in `Assets/Art/Models/Team/`, one row per file. The first model shows the default state and each copy shows a different state.
- You can edit this scene independently. Build Game skips it, and the WebGL build excludes it.
- To recreate it, choose **Tools → Back to Atoms → Buat Scene Tes Visual**. This replaces the scene while preserving its materials.

Lighting, background color, and camera angle match Gameplay. Enable **Scene Lighting** in the Scene view toolbar to see that lighting.

### Change the model state

1. Select the model's parent in the Hierarchy or Scene view, for example `camera - Semua`.
2. Find **State Preview** in the Inspector.
3. Choose a state in **Tampilkan**. The other FBX parts are hidden.
4. Edit **States** by entering Blender object names in **Parts**. A group name displays all its members. Click **Terapkan lagi** if the preview has not updated.

New FBX files under `Team` appear after regenerating the scene, with states automatically generated for their parts.

## 2. Global item settings

Select **`Assets/Art/Shaders/ToonSettings.asset`** and adjust values in the Inspector. The settings apply immediately to items in every scene, including outside Play Mode. Build Game preserves them.

| Setting | Effect |
|---|---|
| Shade Color | Multiplies every material's shadow color. White is neutral. Use it to tint or darken the scene's shadows together. |
| Light Color | Controls the effect of light color and intensity. 0 ignores the light color and 1 applies it fully. |
| Cast Shadow | Controls cast shadow darkness. At 1 it matches the darkest side of the item. The light's Shadow Strength setting is ignored. |
| Band Dark | Boundary between the dark and middle tones. |
| Band Light | Boundary between the middle and light tones. Lower values expand the light region. |
| Softness | Width of the transition between tones. Lower values give a sharper edge. |
| Middle | Brightness of the middle tone. 0 produces only two tones. |
| Char Color, Char Spot Color | Main charcoal color and its spots. |
| Ember Color | Orange-red ember trail behind the flame line and small embers in charcoal. |
| Ember Core Color | The brightest part of the flame line, typically yellow. |
| Pattern Size | Pattern scale. Lower values produce larger spots. Higher values make them smaller and denser. |
| Ember Width | Width of the ember trail behind the flame line. |
| Char Spots, Ember Spots | Density of charcoal spots and ember flecks. |

Shader noise generates the char pattern. The `Sharp` function gives the pattern hard toon edges. Preview it on the **Gosong** and **Panas** spheres in the test scene or heat an item in Gameplay.

`ToonSettings` calls `Shader.SetGlobalVector` to set global values. `_ToonShadeColor`, `_ToonBands`, and `_ToonLight` stay outside `Properties` and the material CBUFFER so material-level values cannot override them.

Use global settings to adjust the whole scene and material settings for individual objects. The material's shadow color sets the tint and darkness, with shadow strength normally left at 0.

`Shadow brightness = (1 − material shadow strength) × material shadow color × global Shade Color`

At shadow strength 0, an item's dark side and the shadow cast onto it have the same darkness. The shader works in linear color space, so a color picker value of 0.66 behaves like about 0.40.

### Atmosphere

Look in the scene's **Suasana** group in the Hierarchy.

| Object | Edit location | Notes |
|---|---|---|
| Post-processing | `Assets/Art/PostProcess/Suasana.asset` | Bloom, Vignette, Color Adjustments for contrast and saturation, and Tonemapping set to None. Build Game preserves these settings. |
| Light beam | `Assets/Art/Materials/berkas_cahaya.mat` | Controls color, strength, edge softness, and shimmer. Move **Berkas** to reposition the lower end. The beam always follows the light direction. |
| Dust | The Particle System on **Debu** and material `debu.mat` | Controls particle count, size, and speed. |

Bloom uses Quarter downscaling with High Quality Filtering off. Keep Depth of Field, Motion Blur, Film Grain, and SSAO off for WebGL. For a scene that Build Game does not generate, choose **Tools → Back to Atoms → Pasang suasana ke scene ini**. To inspect an item from the test scene's game camera, select it and press **Ctrl+Alt+F**.

## 3. Material properties

The Inspector labels below are paired with the shader's property names.

| Inspector label | Property | Effect |
|---|---|---|
| `Warna` | `_BaseColor` | Base color. Alpha applies in transparent mode. |
| Texture | `_BaseMap` | Texture such as a label or logo, multiplied by the base color. |
| `Kekuatan bayangan` | `_Shade` | Extra darkening on unlit sides and in cast shadows. Default 0 uses the shadow color alone. 1 makes the shadow black. |
| `Warna bayangan` | `_ShadeColor` | Shadow tint and darkness. Default `#A9A6D6` is a purplish blue. A darker value creates darker shadows. White removes this shadow tint. |
| `Kegelapan sisi dalam` | `_Inside` | Interior darkness for open items such as boxes, shades, and cut cans. |
| Highlight | `_Highlight` | Brightens an item, for example under the cursor. |
| `Gosong` | `_Char` | Amount of charring, from 0 to 1. |
| `Panas` | `_Heat` | Ember brightness, from 0 to 1. |
| `Titik api` | `_BurnCenter` | Burn origin in object space. |
| `Radius bakar` | `_BurnRadius` | Extent of the burned area around the burn origin. |
| `Warna nyala` | `_GlowColor` | Internal glow color, for example for zapped gas or an indicator bulb. |
| `Nyala` | `_Glow` | Internal glow strength, from 0 to 4. |
| Source/Destination Blend, ZWrite | `_SrcBlend`, `_DstBlend`, `_ZWrite` | Surface mode. See section 5. |
| `Sisi yang disembunyikan` | `_Cull` | Off renders both sides and is the default. Back renders only outer faces and is used for glass. |

Gameplay code normally sets `_Char`, `_Heat`, and `_Glow`. Adjust them directly in the material to preview.

## 4. Assign and edit materials

Visual test models share the game materials.

- Changing a material's colors or sliders takes effect in the game immediately. For example, edit `team_m_pisang_kulit` in `Assets/Art/Materials/Generated/`. Build Game preserves existing material colors.
- To assign a material to a part, drag it from the Project window onto the part in the Scene view. Then choose **Tools → Back to Atoms → Simpan material scene ke FBX**, check the changed slots in the results window, and run **Tools → Back to Atoms → Build Game**.
- A Blender material slot is shared by all objects that use it. For example, replacing `M_Korek_Batang` on one of 20 matchsticks affects all 20.
- The battery and box are exceptions because `Assets/Editor/GameBuilderTools.cs` sets their colors. Edit `setrum_*.mat`, `kardus.mat`, or `selotip.mat`.
- Name Blender slots explicitly to prevent accidental sharing across files that use generic names such as `Material` or `Material.001`.

### Create a material

1. Right-click `Assets/Art/Materials/Tes/` in the Project window and choose **Create → Material**.
2. Select **Urai → Item Toon** as the shader.
3. Set the colors and drag the material onto a test model.
4. When it looks right, save it with **Simpan material scene ke FBX**.

## 5. Transparent materials

The material `tes_transparan` demonstrates these settings for glass and water.

| Setting | Value |
|---|---|
| Base color | Reduce alpha to around 0.3–0.5 |
| Source Blend | SrcAlpha |
| Destination Blend | OneMinusSrcAlpha |
| ZWrite | Off |
| Cull | Back |
| Render Queue at the bottom of the Inspector | 3000 (Transparent) |

## 6. Edit the shader

Open `ItemToon.shader` in your editor. Unity recompiles it when the file is saved.

### Adjust light and dark boundaries

Adjust these in **ToonSettings**. In `Frag`, the band calculation is:

```hlsl
half band = bands.w * smoothstep(bands.x, bands.x + bands.z, facing) +
    (1.0 - bands.w) * smoothstep(bands.y, bands.y + bands.z, facing);
```

- `facing` is 1 toward the light, 0 at the edge, and negative on the back.
- The band values are Band Dark (`x`), Band Light (`y`), Softness (`z`), and Middle (`w`).
- Two boundaries create three tones. `smoothstep(a, b, facing)` transitions from 0 to 1 between `a` and `b`.

### Add a setting

For a per-material setting like `_ShadeColor`, add a rim color as follows.

1. Add to `Properties`:
   ```hlsl
   _RimColor("Rim color", Color) = (0,0,0,1)
   ```
2. Add `half4 _RimColor;` inside `CBUFFER_START(UnityPerMaterial)`. Declare all per-material settings there to preserve SRP Batcher compatibility.
3. Use it in `Frag` after the `half3 color = ...` line:
   ```hlsl
   color += _RimColor.rgb * pow(1.0 - saturate(dot(normal, GetWorldSpaceNormalizeViewDir(input.positionWS))), 3.0);
   ```
4. Save to expose the setting in the Inspector.

To apply a setting globally, declare its variable below `_ToonLight`, outside `Properties` and the CBUFFER. Add its field to `Assets/Scripts/Game/ToonSettings.cs` and call `Shader.SetGlobalFloat` in `Apply`.

### Outline exercise

An inverted-hull outline uses an extra pass that expands the model and culls its front faces.

1. Add `_OutlineWidth` and `_OutlineColor` as material settings.
2. Copy the Forward pass. Name the copy `"Outline"` and set `Tags { "LightMode"="SRPDefaultUnlit" }`.
3. Use `Cull Front`. Offset the vertex along its normal with `positionOS.xyz += normalOS * _OutlineWidth;`.
4. Return `_OutlineColor` in the fragment shader.

Split normals at sharp corners can break the outline.

## 7. Troubleshooting

| Symptom | Fix |
|---|---|
| An item's shadow is too light or dark | Adjust that material's shadow color. |
| All shadows are too light or dark | Adjust Shade Color and Cast Shadow in `ToonSettings.asset`, or edit the shadow color of several selected materials. |
| An item is pink | Open **Window → General → Console** and check the shader error and line number. |
| A material assignment is missing in the game | Save dragged material assignments with **Simpan material scene ke FBX**, then run Build Game. |
| A test model looks unlit | Enable **Scene Lighting** in the Scene view toolbar. |
| The can label is missing | Put `boba-bola-label.png` in `Assets/Art/Models/Team/Barang/` and assign it to Texture on `team_boba_bola___printed_aluminum`. |
| A model's state does not change | Select its parent object and click **Terapkan lagi**. |

