# Back to Atoms progress

## Status

The 3D mechanics from `MechanicTest` became the main gameplay, following [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md). All three shipments, with 18 elements in total, can be played from the main menu through the shipment completion panel.

| Area | Status |
|---|---|
| Shipment 1 (C, H, O, Si, Na, Cl) | Playable and passes automated tests |
| Shipment 2 (S, P, Mg, F, Al, B) | Playable using the combined routes in section 4.4 and passes automated tests |
| Shipment 3 (Li, Ne, Ar, He, N, Be) | Playable using the combined routes and passes automated tests |
| Item type rules (3.2) | All nine categories are used when a specific recipe is absent |
| Tools (6.1–6.6) | Hand, knife, blowtorch with hold input and retained progress, blender, and battery with red and black clips, cables, and zap effects |
| Techniques (7.1–7.8) | Physics-free dragging, spring-driven fragments, watch glasses for powders, pulp, and melts, gradual ice melting, shader-based charring and glow, drifting gas that fades, and sequenced transitions |
| Element cards and collection | Cards queue up, one collection spans all shipments, and repeats produce a brief sparkle |
| Redelivery (2.3) | Automatic. The game sends one item when several missing elements share that source. |
| Open decision #6 | The cleanup button removes ashes, fragments, and other scraps with no further recipes |
| Content safety (11) | The first launch displays a warning that the game is fictional and should never be imitated |
| Menu | Start Game or Continue, shipment selection, collection, settings for music, sound effects and progress reset, and exit |

## Competition asset rules

Earlier project notes recorded image generation for item illustrations, tool icons, and menu backgrounds. Those assets are now archived in `Legacy/`, outside Unity's `Assets` folder and excluded from the build. The build uses the following assets.

- Team models from `GAMEVIDIA/ASSETS` include the banana, knife, blowtorch, glass and ice, emerald, matches, fertilizer, balloon, watch glasses for powder, pulp, and melts, ashes, melts, granules, fragments, blender, delivery box, salt, egg, sparkler, toothpaste, can, soap, disposable camera, light bulb, and battery.
- Code assembles Unity primitives for items awaiting team models, including can pieces, leftover wire, dried paste, balloon rubber, and wrapper paper.
- `GameBuilderSprites.cs` draws panels, circles, line icons, and the atom logo. Toolbar icons are rendered from the team's 3D models.
- `Tools/generate_audio.py` and `Tools/generate_sfx.py` synthesize music and sound effects.
- Grandstander is used for titles and menu elements. Gameplay uses the TextMeshPro LiberationSans SDF. See [CREDITS.md](CREDITS.md).

## Run the project

1. Open the project in Unity **6000.3.23f1**.
2. Choose **Tools → Back to Atoms → Build Game** to regenerate item prefabs in `Assets/Prefabs/Items`, tool prefabs in `Assets/Prefabs/Tools`, UI sprites, and the `MainMenu`, `Gameplay`, and `Tutorial` scenes. You can run this again as needed. Before it rebuilds Gameplay and Tutorial, it saves their **Latar** object to its prefab, so scenery placed there is kept.
3. Open `Assets/Scenes/MainMenu.unity` and press Play. You can start here directly when testing without asset changes.
4. Put the table, background, and other scenery inside **Latar** in the Gameplay scene. See "Scenery, camera, and light in Gameplay" below.
5. To build for itch.io, choose **Tools → Back to Atoms → Build WebGL** or **Build Windows**. Output goes to `C:\COMPE\ARKAVIDIA\Builds`.

Click to open and drag to move. Press 1–4 to select the knife, blowtorch, blender, or battery respectively. Right-click or press Esc to return to the hand. Press **?** for a hint.

## Replace a model with a final version

- Save the final prefab in `Assets/Prefabs/Final/` and assign it to the same ID in `Assets/Data/ItemLibrary.asset`. Build Game preserves entries pointing into `Prefabs/Final`.
- Put new team models in `Assets/Art/Models/Team/` and register their names in `TeamModels` and `Model()` in `Assets/Editor/GameBuilderItems.cs`.
- `Assets/Scripts/Game/CatalogItems.cs` defines items and recipes, one line per item with a rule for each applicable tool.

## Code map

| File | Responsibility |
|---|---|
| `Scripts/Game/Catalog*.cs` | Items, recipes, item type rules, and reachable elements |
| `Scripts/Game/Elements.cs` | All 18 elements for discovery cards and the collection |
| `Scripts/Game/Interactions.cs` | Results for the hand, knife, blowtorch, and battery |
| `Scripts/Game/GameSession.cs` | Deliveries, discoveries, redeliveries, hints, and cleanup |
| `Scripts/Mechanics/*` | Tools, blender, tabletop items, charring, gas, ice, and battery clips |
| `Scripts/UI/*` | HUD, cards, collection, pause, settings, and main menu |
| `Editor/GameBuilder*.cs` | Prefab, sprite, scene, and build generators |
| `Tests/EditMode/CatalogTests.cs` | Recipe outputs exist, six elements per shipment are reachable, and each item has a prefab |
| `Tests/PlayMode/PackagePlaythroughTests.cs` | Automated playthroughs of all three shipments with screenshots in `Logs/shots` |

## Verification on 2 December 2026

- EditMode passed **5/5**. PlayMode passed **4/4**, covering the menu and completion of all three shipments.
- The team reviewed automated screenshots. Drag feel, blowtorch speed, and item sizes still needed a manual mouse playtest.

## Shipment 1 tutorial on 4 December 2026

- The main menu loads `Gameplay.unity`. The first Shipment 1 session starts with typewriter narration, a 13-stop spotlight tour, and the banana demo. `Tutorial.unity` is available as a preview.
- The first box contains a banana. The charcoal and blender get separate spotlights, and dragged items can cross the dimmed area.
- Demo Carbon counts as **1/6 elements** in Shipment 1. After the card closes, the ice and salt arrive on the same workbench. The player continues with the usual controls.
- **Skip tutorial** opens free play in the same session. **Settings → Replay tutorial** restarts Shipment 1 and preserves the collection and shipment completion status.
- The main implementation lives in `GameSession.cs`, `TutorialDirector.cs`, `SpotlightOverlay.cs`, `SpotlightMask.cs`, and `GameBuilderTutorial.cs`. See the [tutorial guide](../GAMEVIDIA/tutorial.md).

### Verification on 4 December 2026

- PlayMode passed **4/4**. The local report is in `Logs/tutorial-docs-tests.xml`.
- The first-time player route ran from **Start Game** to the HUD reaching **1/6**, the ice and salt box opening, and the guidance ending.
- Using **Skip tutorial** before the demo delivered the banana, ice, and salt in a single box in the same session.
- **Replay tutorial** from Settings was tested with Carbon and Hydrogen already in the collection. Carbon counted for the new session, the collection and prior shipment status stayed intact, and the Carbon card appeared only on the first discovery.
- The unguided Shipment 1 test reached all six elements and opened the shipment completion panel.

### English verification on 5 December 2026

- The English menu, tutorial, HUD, item names, element cards, and tool feedback are in place. The crate label and its generated icon read **SHIPMENT**.
- EditMode passed **5/5**. PlayMode passed **4/4**, covering entry from **Start Game**, skipping, replay with Carbon already collected, and completion of Shipment 1. The reports are in `Logs/english-edit-tests.xml` and `Logs/english-play-tests.xml`.
- Unity built the English WebGL player with **0 errors**. The local build is in `Logs/EnglishReviewWebGL`. Its English loading page, loader references, and compressed assets passed file checks. Interactive browser testing is still open.

## Team models on 4 December 2026

- The latest banana FBX came from `GAMEVIDIA/ASSETS/Pisang/Pisang.fbx`. The import at `Assets/Art/Models/Team/Barang/Pisang.fbx` supplies six prefabs for the whole banana, flesh, peel, and their charcoal variants.
- The items use team models as shown in `VisualTest.unity`, including the egg (`egg.fbx`), sparkler, toothpaste (`Toothpaste.fbx`), can (`can.fbx`), soap (`soap.fbx`), light bulb, and salt (`salt.fbx`) marked **SALT**.
- `camera.fbx` replaced the desk lamp in Shipment 3. It contains the camera body, camera battery with a lithium sheet, and neon indicator bulb. The in-game names are Camera, Camera Body, and Camera Battery. Item IDs remain the same.

## Item fixes on 5 December 2026

- Powders, granules, slurries, and residue in watch glasses use their Catalog colors. The team sample materials were all the same grey, so glass powder is now white and fertilizer granules are off-white.
- Team models from Blender are rotated on the X axis, so their local Y axis points forward. `Thicken()` in `GameBuilderItems.cs` now thickens fills, puddles, and fragments along the world up axis. Slurries stay inside the watch glass, and puddles keep their shape.
- Molten glass, green melt, molten salt, and molten toothpaste are puddles on the table without a watch glass.
- Can pieces and can fragments use the team can materials `team_boba_bola___printed_aluminum` and `team_aluminum`, so they follow any color change made to the can.
- Fragments no longer collapse into one point in Play mode. `FragmentGroup` used to read piece positions in the wrong space. The pieces are also spread apart a little.
- Cutting a peeled egg gives a new item, **Halved egg** (`telur_belah`): two halves with the yolk still attached. The Knife leaves these halves intact. Clicking them with the Hand separates two egg whites and two yolk halves.
- The fertilizer sack shows only the closed sack. The empty sack uses the same scale, so it no longer grows when the sack opens.
- EditMode passed **5/5** and all three shipment playthroughs passed in a scratch copy.

### Banana model update

- The new `Pisang.fbx` has the peeled banana lying on the table. The peel flaps are plain meshes without shape keys, so they now take the char effect and the blowtorch hits them.
- The flesh and peel follow the whole banana's scale (1.3) through `BananaPart()` in `GameBuilderItems.cs`. The flesh is no longer laid down in code because the model already lies flat.
- Export settings that match the old file: **Apply Scalings: FBX All** and **Apply Transform** turned on. Other settings stay at their defaults.
- EditMode passed **5/5** and PlayMode passed **7/7** in the project.

### Glass and salt sizes

- The glass of ice, glass of water, and empty glass are now **1.725** tall instead of 1.15. The salt cube is **0.54** instead of 0.72. The glass is now about three times the height of the salt cube.
- `GlassSize` and `SaltSize` in `GameBuilderItems.cs` set both sizes. The **SALT** label scales with the cube.
- Only the item prefabs were rebuilt. The glass prop in the main menu keeps its old size until Build Game runs again.
- EditMode passed **5/5** and PlayMode passed **7/7** in the project.

### Free tools in Gameplay and Tutorial

This started in MechanicTest. That scene has since been removed, and Gameplay and Tutorial work this way now.

- There are no round trays under the blender and tools.
- `ToolController.freeTools` is on:
  - A tool button puts the knife or blowtorch straight into the hand. Right-click or Esc drops it on the table under the cursor, where it lies flat. The whole tool stays inside the table edges.
  - Click a tool on the table to pick it up again, or drag it to move it without picking it up. A tool button picks up a tool that is on the table, and puts away a tool that is in the hand.
  - The blender button carries the blender above the table under the cursor. Right-click, Esc, or a left click puts it down. The blender can also be dragged on the table. It moves only when it is off and empty, and items dropped into a moved blender work as before.
  - The battery body appears on the table and the button picks up its clips, as before. The body can be dragged. Its marker is at (3.8, 0, −3), nearer the middle of the view.
  - The toolbar is scaled to 70%.
- **Tempat alat** holds four `ToolPlace` markers. A marker's rotation sets how its tool lies on the table. Its position sets where the battery body first appears, and where a knife or blowtorch lands if another tool is picked up before it was put down. Each marker shows an EditorOnly copy of its tool's meshes, hidden in Play mode.
- Blender results land to the right of the blender body, or to its left when the right side is past the item area.
- Tools and the blender block items (`TableItem.Obstacles`, filled by `ToolController`). Only tools resting on the table count, plus the battery body while its clips are held. A held, falling, or carried tool does not count.
  - Dragged items stop at a tool instead of sliding under it.
  - Free spots for new items and results skip tools and the blender.
  - In free mode, an item under a tool or the blender hops to the nearest free spot.
- The camera is at (0, 7.3, −10), rotated (40, 0, 0), FOV 35. `GameView()` uses these values, so Build Game keeps them.
- Build Game puts the markers back at their default spots in `GameBuilderToolPlaces.cs`.
- EditMode passed **5/5** and PlayMode passed **7/7**. A temporary PlayMode test used simulated mouse input to check picking up with the button, dropping under the cursor, the table edge, dragging, carrying and dropping the blender, dropping salt into the moved blender, and the battery body staying in place.

### Fixes after testing MechanicTest

- **Molten salt could not be zapped.** While salt melts, the growing puddle covers the shrinking cube. The torch then hit the puddle, which is busy until the melt ends, so the melt stopped partway and the busy puddle ignored the battery. Heat that hits a growing puddle now goes to the item it came from (`Interactions.Heat`).
- **Shadows are hard.** `Environment()` uses Hard shadows at strength 1, the same as the light in VisualTest. MechanicTest was edited in place. Gameplay, Tutorial, and the main menu change on the next Build Game. ToonSettings was already shared by every scene.
- **Battery clamp cables start at the clamp base.** Each clamp has a child "Pangkal kabel" at the end of its handle, and `BatteryRig` draws the cable to it. The jaw tip is still the contact and zap point. The + and − signs were removed and the 9V label stays.
- **Blowtorch pivot and height.** The blowtorch used to float 0.5 above the table, and its pivot sat under the middle of the whole model, nozzle included. The pivot is now the (0, 0, 0) point of the Blender file, which is the bottom center of the canister. Knives and blowtorches are placed so their lowest point touches the table, wherever the pivot is.
- **Tools → Back to Atoms → Build Tools Only** rebuilds the knife, blowtorch, battery, and blender prefabs without touching scenes. Use it after replacing a tool FBX. The marker copies in MechanicTest do not update.
- To move the blowtorch pivot, move the model in Blender so the new pivot point sits at the world origin (0, 0, 0). Export with the same FBX settings as before, overwrite `Assets/Art/Models/Team/Alat/Blowtorch.fbx`, then run Build Tools Only.
- EditMode passed **5/5** and PlayMode passed **7/7**. A temporary PlayMode test with screenshots checked:
  - The camera and the hard shadows.
  - The battery position, and that the cable ends at the clamp base.
  - The blowtorch resting on the table.
  - Salt hopping out from under a dropped knife, and a dragged banana stopping at the knife.
  - A glass hopping out from under the blender, and blender powder landing right of the blender.
  - Molten salt finishing its melt when the torch hits the puddle, then splitting under the battery.

### Banana peel shadow spots

- **Cause.** The peel was a double layer only 1.5 mm thick. At the Mobile quality level, which WebGL uses, the main light shadow map is 1024 with one cascade and normal bias 1. The bias pulls the inner layer through the outer one, so the outer peel shaded itself in dark patches. PC quality hid it.
- **Fix in `C:\Blender\Pisang.blend`.** A script moved the inner layer of `Pisang_KulitBawah` and `Pisang_Kulit_1` to `_4` to 4 mm from the outer layer, without crossing it. `Pisang_Kulit_3` is smooth shaded again. It had become flat during an earlier fix. The bend on `Pisang_Daging` saved in the file is now in the game too.
- The FBX was exported with the same settings, copied to `Assets/Art/Models/Team/Barang/Pisang.fbx`, and the banana item prefabs were rebuilt. Scenes were not rebuilt. A Mobile quality render shows a clean peel. EditMode passed **5/5** and PlayMode passed **7/7**.
- If other thin models show the same spots, set the Mobile render pipeline asset to shadow distance 25 and resolution 2048. A render with those settings also cleaned the old 1.5 mm peel.

### Scenery, camera, and light in Gameplay

- **MechanicTest was removed.** Its free tools, tool markers, smaller toolbar, and perspective camera are now in Gameplay and Tutorial. Both scenes were edited in place. Build Game no longer makes MechanicTest. `GameSession` still has the sandbox mode with F1–F3, but no scene uses it.
- **Latar** (`Assets/Prefabs/Scenery/Latar.prefab`) holds the table and the scenery around it. It is placed in Gameplay and Tutorial.
  - Build Game creates it only if it is missing, so it is yours to edit.
  - Before Build Game rebuilds Gameplay and Tutorial, it applies the changes made to Latar in each scene to the prefab. Objects placed directly at the root of either scene are moved into Latar first. Only objects Build Game makes itself stay at the root (`BuilderRoots` in `GameBuilderScenery.cs`).
  - Keep the table top at y = 0, and keep the item area (x −5.1 to 5.1, z −5 to 4.5) flat and clear. Scenery does not need colliders. A collider in front of an item blocks clicks on it.
  - To make edits show in Tutorial right away, select Latar in Gameplay and choose **Overrides → Apply All**, or edit the prefab directly.
- **Cutting board grid.** The old 64-pixel grid was stretched over the board, so its lines were blurry and the outer cells were cut off. `Assets/Art/Scenery/meja_grid.png` is a 512-pixel grid made once by code. It has 4 × 4 cells of 0.4 units per tile, trilinear filtering, and anisotropic level 8. The board shows exactly 26 × 24 cells, and its edges fall on grid lines. The board color is still set by the `alas_potong` material, and Build Game no longer overwrites it.
- **Light color from VisualTest.** Gameplay and Tutorial first used #FFB070 at intensity 1.15 with hard shadows, the same as the VisualTest light. The Gameplay light was later changed to #FFC89A at intensity 1, see "Scenery saved from Gameplay". The angle stays at 52°, −28°. VisualTest's angle is 20°, which would stretch shadows across the table. Change `GameLight` in `GameBuilderScenes.cs`, or the **Cahaya** light in the scene. The main menu keeps its own light.
- **Tutorial.** In free mode the Blender follows the cursor after its button is pressed, so a new step, "Place the Blender", asks the player to click the table first. `RefreshCamera` now also widens a perspective camera in windows narrower than 16:9.
- **Test screenshots** no longer pile up in `Logs/shots`. Card shots are numbered instead of named by frame, so each run overwrites the last.
- EditMode passed **5/5** and PlayMode passed **7/7**.

### Blender text and tool highlight removed

- The **ON/OFF** text in front of the blender is gone. The spinning blade, the sound, and the shaking body still show that it is on. `BlenderMachine.status`, its colors, and the code in `BlenderContents` that held the text still were removed too.
- Tools no longer get the white highlight when picked up. It mixed 22% white into the tool colors, which made the dark battery body look faded. The `_Highlight` slider is still in the ItemToon shader.
- Only the blender prefab was rebuilt (Build Tools Only). EditMode passed **5/5** and PlayMode passed **7/7**.

### Scenery saved from Gameplay

- **Latar** now holds the scenery made in Gameplay: three walls, four shelves, and a border under the cutting board. The table top uses `menu_bench`, and the cutting board is 10.4 × 8 at z −0.75 with a 2 × 2 grid tiling. The prefab was updated from Gameplay with Apply All, so Tutorial's Latar matches already.
- Changes made in Gameplay to objects that Build Game creates are now in the builder, so Build Game keeps them:
  - Light #FFC89A at intensity 1 (`GameLight` and `GameLightIntensity` in `GameBuilderScenes.cs`).
  - Tool markers for the knife (0.46, 0.1, −2.29), blowtorch (0.72, 0, −0.2), and blender (−3.98, 0, 0). The old spots at the table sides are inside the new walls (`GameBuilderToolPlaces.cs`).
  - The light beams moved by (4.95, 0, 2.74) (`BeamShift` in `GameBuilderMood.cs`).
- Tutorial was matched to Gameplay later, see "Books in the scenery".
- Canvas in Gameplay had been saved switched off. It is on again.
- Things to check:
  - Tools and the blender can be dropped anywhere on the full table (`ToolController.TableTop`), including inside the side and back walls.
  - The walls and shelves use main menu materials (`menu_skyline`, `menu_lamp_frame`), and the table top uses `menu_bench`. Changing them also changes the main menu. The border uses `tes_bayangan_0` from the VisualTest folder. Separate materials would keep the scenery independent.
- EditMode passed **5/5** and PlayMode passed **7/7**.

### Books in the scenery

- Latar now has nine copies of the team model `Assets/Art/Scenery/book.fbx` near the back wall. They were added in Gameplay and applied to the prefab, so Tutorial has them too. They have no colliders.
- The model has two material slots, `cover_book` and `paper`. The covers reuse item and test materials (`kaleng_cat`, `pisau_gagang`, `pisang_tangkai`, `pisang_daging`, `zamrud`, `wallside`). The pages use `menu_notebook_paper`, which the main menu also uses. Changing one of these materials also changes the item or the menu that uses it.
- **Play error.** Canvas in Gameplay had been saved switched off again. `TutorialDirector.Begin` reads the `CanvasScaler` from the Canvas, so Play stopped with a NullReferenceException. Canvas is on again. Switch it back on before saving the scene if you hide it to look at the scenery.
- `kardus.mat` had been turned into a variant of `menu_notebook_paper` by dragging one material onto the other in the Project window. It lost its own settings. It was reverted.
- **Tutorial matched to Gameplay.** The light (#FFC89A at intensity 1), the light beams, and the knife, blowtorch, and blender markers in Tutorial were copied from Gameplay. A comparison of every object and setting in both scenes now differs only in `GameSession.tutorial`. The builder already uses the same values, so Build Game makes both scenes the same way.
- EditMode passed **5/5** and PlayMode passed **7/7**.

## Remaining work

- Replace the system cursor with the 2D hand cursor described in section 6.2.
- Make final models for Shipment 2 and 3 items that still need team models.
- Test the tutorial with new players using a mouse. Check how easily they follow the steps, how long the tour feels, and how they transition to the five remaining elements.
- Test browser input, save data, and audio in the WebGL build.

- **Team models with shape keys are skipped by heat and clicks.** Unity imports them as `SkinnedMeshRenderer`, but `HeatFx`, `TableItem.AddColliders`, and `BoundsOf()` only read `MeshRenderer` and `MeshFilter`. Apply shape keys before export, or extend those three to skinned renderers.
- **Gas looks like solid balls.** `GasModel()` builds gas from glowing toon spheres. A soft transparent gas shader would fix it.
- **Replay shipment resets discovered elements.** `GameSession` starts each session with an empty found list. Decide whether replay should keep them.
- **Main menu item colors should match the game.** Props in `GameBuilderMainMenu.cs` reuse the game prefab materials, except the blender: `Recolor` swaps its body to `menu_blender_enamel` (#83B5A6) and its button to `menu_blender_button` (#DC644E). Remove that `Recolor`. The menu light also points in a different direction (39°, −32°), and the side view shows more shaded faces.
