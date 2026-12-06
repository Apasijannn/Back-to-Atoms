# Back to Atoms progress

## Continuous discovery mode

Gameplay opens with three supplies and continues on the same workbench until the collection reaches 18 elements. Shipment selection has been removed from the main menu. Continue selects a fresh crate using the missing symbols in the saved collection, without storing a shipment number. The clipboard shows collection progress. Confirming Reset progress clears the collection and restores the Start Game label.

After at least one table action, the game counts 20 seconds while the game window is focused, even if the pointer stays still, without another discovery or emptied crate. Paused UI, dragging, and processing do not count. If a recipe is still reachable, an automatic hint suggests it. When no recipe can reveal a missing element, the next crate drops as soon as the discovery cards are closed and the table is ready, without waiting for the hint timer. Existing objects stay on the table. A crate fills the three-item allocation based on actionable paths to undiscovered elements. Spent objects and paths that only repeat discoveries do not use supply slots. With the current single-item recipes, a workbench with no remaining path receives three new supplies even if spent objects are still visible. The tutorial uses one banana from the starting shipment and the remaining supplies follow afterward.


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

### Held blowtorch and knife follow the cursor again

- **Cause.** A held tool is moved 4 units toward the camera so it is always drawn in front of the items. That worked with the old orthographic camera. With the perspective camera, the tool was moved along the camera's forward axis instead of the line through the cursor, so it looked about 1.6 times bigger and drifted away from the cursor. The blowtorch tip was 157 to 492 pixels from the cursor in a 1600 × 900 view, and at the right side of the screen the blowtorch left the screen. The knife tip was 47 pixels off.
- **Fix in `TableTool.Follow`.** With a perspective camera, the tool is moved toward the camera along the line through the cursor and scaled down by the same ratio. On screen it now has the size and place it would have at the cursor point, and it is still drawn in front of the items. The flame uses hierarchy scaling so it shrinks with the blowtorch. A dropped tool grows back to its normal size while it falls, and `DropTool` measures it at normal size.
- After the fix, the knife tip is exactly on the cursor. The blowtorch tip stays 56 to 96 pixels up and to the right of the cursor, which is the intended `tipOffset`, and the flame reaches the cursor. An orthographic camera still uses the old behavior.
- The battery clamp (`BatteryRig.Hover`) and the knife trail (`SlashLine`) still move toward the camera along the forward axis, so they may also be slightly off the cursor.
- EditMode passed **5/5** and PlayMode passed **7/7**.

### Team model for the periodic table board, and more scenery

- Pulled `831faf5` (audio volume in decibels) and `b232a97` (periodic table clipboard and HUD update). The held tool fix above was kept on top of the new `ToolController`. `Follow` gets the camera, and `DropTool` measures the tool at its normal size.
- **More scenery.** `pot`, `bulletin`, and `eraser` (`Assets/Art/Scenery/`) were added to Latar in Gameplay and applied to the prefab before the pull, so both scenes have them. They have no colliders.
- **Periodic table board model.** The board on the table now uses the team model `Assets/Art/Models/Team/Periodic/tabel periodik.fbx` (exported from `C:\Blender	abel periodik.blend`). The drag and panel system from `b232a97` is kept, but the panel now opens on a single click (see below).
  - Its slots are colored by code: `Board` is wood (`periodic_wood`), `paper` is plain paper (`periodic_paper`), and `clip` is metal (`periodic_clip`). The slot names of `PeriodicClipboard.fbx` still work.
  - The model has no picture of the table. A plane named **Gambar tabel periodik** sits just above the paper inside the board. It has no collider, so clicks still reach the board collider. It covers 94% of the paper so the rounded paper corners stay visible.
  - **To use another picture,** drag a PNG into the Texture of `Assets/Art/Materials/Generated/periodic_print.mat`. Build Game puts `periodic_print.png` there only when the Texture is empty, so your picture is kept. The plane is about 1.65 times as wide as it is tall, so a PNG with that shape (for example 1650 × 1000) is not stretched. Build Game sets the picture's wrap mode to Clamp.
  - The model is scaled to the old board width (1.95), turned so the clip is on the left like the panel picture, and moved so the board is centered. Its origin in Blender was not at the board center.
  - `PlacePeriodicBoard` now calls `DressPeriodicBoard`, which can also replace the contents of a board already in a scene. Gameplay and Tutorial were changed that way, not rebuilt.
- Things to check:
  - The panel still shows `PeriodicClipboardFront.png`, a render of the old `PeriodicClipboard.fbx`. Its clip, colors, and corners differ from the new model. The element hit areas in `BuildPeriodicPanel` are placed for that picture.
  - The battery body appears at (3.8, 0, −3) (`FreeBatterySpot`), which is on the board (x 2.2 to 4.1, z −3.6 to −2.5).
  - `AudioSettingsTests.cs.meta` was missing from `831faf5`. Unity made it, and it is added here.
- EditMode passed **5/5** and PlayMode passed **12/12**.

### Box tape is peeled before the box opens

- `box.fbx` has the tape as its own object (`Plane.002`, material `Selotip`). `BoxOpener` looked for tape by object name only, so the tape was treated as a third flap. The 3D "SHIPMENT" text was also treated as a flap and ended up upside down on the open box.
- `BoxOpener` now finds the tape by object or material name, and skips TextMeshPro meshes. `BoxTape` (`Assets/Scripts/BoxTape.cs`) peels the tape before the flaps open:
  - The tape is peeled from the bottom of one side, over the top, to the bottom of the other side (0.6 s). The peeled part rolls up at the peel point.
  - The roll is then thrown up while it shrinks away (0.25 s), with the whoosh sound. The flaps open after that.
  - The tape mesh in the model has only a few faces, so it is hidden, and a strip with many segments is drawn by code in its place. The strip follows the size, place, and material of the model's tape. `box.fbx` was not changed.
- One full PlayMode run failed once in `TutorialTests` ("pisang is missing from the table"). The next three runs passed, so it looks like a timing issue, but keep an eye on it.
- EditMode passed **5/5** and PlayMode passed **12/12**.

## Remaining work

- Replace the system cursor with the 2D hand cursor described in section 6.2.
- Make final models for Shipment 2 and 3 items that still need team models.
- Test the tutorial with new players using a mouse. Check how easily they follow the steps, how long the tour feels, and how they transition to the five remaining elements.
- Test browser input, save data, and audio in the WebGL build.

- **Team models with shape keys are skipped by heat and clicks.** Unity imports them as `SkinnedMeshRenderer`, but `HeatFx`, `TableItem.AddColliders`, and `BoundsOf()` only read `MeshRenderer` and `MeshFilter`. Apply shape keys before export, or extend those three to skinned renderers.
- **Gas looks like solid balls.** `GasModel()` builds gas from glowing toon spheres. A soft transparent gas shader would fix it.
- **Replay shipment resets discovered elements.** `GameSession` starts each session with an empty found list. Decide whether replay should keep them.
- **Main menu item colors should match the game.** Props in `GameBuilderMainMenu.cs` reuse the game prefab materials, except the blender: `Recolor` swaps its body to `menu_blender_enamel` (#83B5A6) and its button to `menu_blender_button` (#DC644E). Remove that `Recolor`. The menu light also points in a different direction (39°, −32°), and the side view shows more shaded faces.

### Periodic table board opens on a single click

- Holding the left button on the board and moving the pointer still moves it, like an item. A click without moving now opens the periodic table panel right away. Before, it took a double-click.
- `ToolController.Release` opens the panel when the board was pressed and released without moving. The double-click timer for the board was removed. Double-click on the blender and on held tools is unchanged.
- The tutorial hint now says "Click it to see all elements". `PackagePlaythroughTests.WorldClipboardOpensPeriodicTable` checks that one click opens the panel and a drag does not.
- Not run yet, because Unity was open when this was changed.

### Everything stays on the cutting board

- Items, tools, the blender, and the periodic table board can only be moved within the `border` of the cutting board in Latar: x −5.35 to 5.35, z −5 to 3.5. Before, items could go about 1 unit past the back of the board, and tools, the blender, and the periodic table board could go anywhere on the whole table (17.6 × 13.2), into the walls and shelves.
- `TableItem.TableArea` is now that area, and `ToolController.TableTop` uses `TableItem.TableArea`, so both limits are the same. All tool, blender, and board starting spots are inside it.
- If the cutting board in Latar is moved or resized again, `TableItem.TableArea` has to be changed by hand to match.

### Earlier shipment experiment (superseded by the current continuous discovery rules)

- `945c4a7` packed up to three objects from the table back into the next crate. When those objects could not reveal anything new, the crate had no new supplies, and the same three objects came back in every crate. `DiscoverAllElements` got stuck at 9 of 18 elements, with crates 3 to 34 all holding the same matches, camera frame, and battery shell.
- The next crate now comes only when nothing on the table can reveal an element that has not been found yet. It always holds three new supplies, and the old objects are cleared from the table.
- "Can still reveal a new element" uses the same search as the hints (`GameSession.BestStep`), so a hint and a crate never disagree. The crate drops right after a discovery if nothing else is left, and otherwise after the 20-second idle wait.
- `Openable` no longer has carried items. `IdleHintAndCarryOver` became `IdleHintAndNextCrate`, and `CrateArrivesAfterTheLastReachableDiscovery` was added.
- `TutorialTests` allows the periodic table panel to be open in the "Your periodic table" tour step, which opens it on purpose.

### Periodic table panel uses the team's panel art

- The panel that opens from the board now uses `panel_bg.png` and `cell.png` from `Assets/Art/Models/Team/Periodic/`, replacing the orthographic clipboard render. The image is 1247 × 698 and is shown at the old panel width, 1180 × 660.5 (scale 1180/1247), so the gray grid and the cells keep their places. Both are imported as UI sprites; `cell.png` has a 10 px 9-slice border.
- In the Gameplay, Tutorial, and MainMenu scenes the panel was edited in place. `Kartu` holds `Panel` (the background), `Title` ("Periodic Table"), `Count`, and 18 cells named `Cell H`, `Cell He`, and so on. The cells start on rows 1 to 3 of the gray grid at 48.3 px in image scale (45.7 on the Canvas) and can be moved, resized, or restyled in the Canvas. The cell image (`Isi`) and the symbol stretch to the size of their cell.
- The X button is gone. A click on the dark area outside the board closes the panel; a click on the board or a cell does not. Escape still closes it. `CollectionPanel` has `emptyCell` and `emptySymbol` colors in the Inspector for elements that have not been found; found elements use their group color.
- `GameBuilder.DressPeriodicPanel` applies the same setup when scenes are built.
- The board is wider than before, so in the "Your periodic table" tutorial step the explanation box overlaps the board's right edge.
- EditMode 5/5 and PlayMode 20/20 pass. `WorldClipboardOpensPeriodicTable` now clicks the board (stays open) and the dark area (closes).

### The periodic table board is solid for tools and the blender

- Items already hopped off the board, but the knife, blowtorch, battery, and blender were never checked against it. The board could be dragged under the blender or a tool, and a tool could be put down on top of the board.
- When the board is dragged, it stops at resting tools and the blender and slides along their sides. The move is split into small steps, so a fast drag cannot jump over a thin tool. If the board already overlaps a tool, it may only move in ways that shrink that overlap, so it can be pulled out but never pushed further under.
- A tool that is dragged, put down, or brought out from its button onto the board, or a blender put down on it, moves to the nearest side of the board that is still on the cutting board.
- `PeriodicBoardIsSolidForToolsAndBlender` drags the board through the blender, drops a knife on the board, and drags the board into a knife that already lies partly on it. On the old code it failed ("The board slid under the blender at step 23"). EditMode 5/5 and PlayMode 21/21 pass. A separate check placed the knife, blowtorch, and battery on the table and dragged the board into each and each into the board; nothing overlapped.

### Merged main (trash bin, shipment flow) and ui-s (HUD and pause polish)

- `origin/main` and `origin/ui-s` are merged into prototype-gameplay. The shipment flow on main replaces the "next crate only when stuck" change above: the crate comes as soon as nothing on the table can reveal a new element, leftovers stay on the table, and the Clean button is replaced by a trash bin.
- Gameplay and Tutorial use the ui-s scenes. MainMenu uses main's scene, because the ui-s MainMenu was an older copy without the restyled Warning and Settings dialogs.
- The periodic table panel art and the edited element card layout were applied again on top of those scenes in all three scenes, and the old card notes were removed. The card's rounded images use the ui-s pixels-per-unit of 3.
- `GameBuilderScenes` takes the ui-s toolbar, hint card, and pause layout.
- EditMode 5/5 and PlayMode 21/21 pass.

### Trash bin on the desk with a hinged lid, and the box sits on the cutting board

- The trash bin is now the team model `Assets/Art/Models/Team/Alat/trash.fbx`, standing on the desk in front of the left side of the cutting board (`Sistem/Tempat sampah`, x -3.4, z -5.6, turned -18°, scale 1) in Gameplay and Tutorial, so it shows in the bottom-left corner of the screen and its body peeks from the bottom edge. It replaces the placeholder that was attached to the camera. Its position, size, and materials can be changed in the scene.
- An item is thrown away when it is dragged so the cursor is over the bin or the space just above its mouth (`TrashDropZone.dropHeight`). Tools still cannot be thrown away. `Hud.trash` points to the bin, and it starts working when the trash is enabled (right away in Gameplay, after the tutorial in Tutorial).
- The lid part (material slot `lid`) sits under `Engsel tutup`, a hinge at the lid's Blender pivot, turned so the hinge is at the back. The lid opens up to 75° (`lidAngle`) on a spring while an item is over the bin, then shuts with a small bounce and a soft sound.
- The body uses `Assets/Art/Materials/zamrud.mat` and the lid uses `team_logam.mat`. Both materials are shared with other objects (the scenery and the light bulb), so changing their color changes those too.
- The shipment box was 0.02 below the top of the cutting board. Its model and label are raised by `BoxLift` (0.03) in the builder and in `kardus.prefab`.
- `TrashDiscardsItemsAndKeepsTools` checks the desk bin: on a 16:9 screen, lid closed when dragging elsewhere, open over the bin, item removed, knife kept. EditMode 5/5 and PlayMode 21/21 pass.

### Collection complete panel uses the periodic table board

- The "Collection complete!" panel (`Kiriman selesai`) in Gameplay and Tutorial now uses the same board as the periodic table panel: `panel_bg.png` at 1180 wide, the title where "Periodic Table" sits, the subtitle where the count sits, and all 18 elements in `cell.png` cells at their periodic table spots, colored by group. The old logo, cream card, and 6×3 tile grid are gone.
- The "Stay at the table" and "Main menu" buttons sit 24 below the board. The board is raised by 60 so the board and buttons stay above the toolbar. "Stay at the table" is 300 wide so its text fits on one line. Everything can be moved in the scene.
- `GameBuilderPeriodic.PeriodicBoard` holds the shared board layout. `DressPeriodicPanel` and the new `DressCompletePanel` both use it, and `BuildComplete` builds the panel this way.
- `DiscoverAllElements` also checks that the completion panel uses `panel_bg` and `cell` sprites. EditMode 5/5 and PlayMode 21/21 pass.

### Main menu books use the team book model

- The ten shelf books (`Lab malam/Buku 1` to `Buku 10`) and the two books in `Lab malam/Buku bertumpuk` in MainMenu are now copies of `Assets/Art/Scenery/book.fbx` instead of cube parts. The parent objects keep their exact position, rotation, and scale. Each model is scaled to the same box as the old cube book, so every book's world bounds match the old ones to four decimals.
- Shelf books stand with the spine toward the camera. The stacked books lie flat with the spine at the back, as before. Each book keeps its old cover material (`Sampul 1`–`Sampul 10`, `Sampul jingga`, `Sampul hijau`) on the `cover_book` slot. The `paper` slot uses `menu_notebook_paper`, the same page material as the books in Gameplay.
- `MainMenuComposition` builds the books with `UprightBook` and `LyingBook`, so Apply Tabletop Main Menu makes the same books.
- **Toon look in the main menu.** The 27 materials in `Assets/Art/Materials/MainMenu` used URP Simple Lit. They now use `Urai/Item Toon`, the shader of Gameplay, with the same colors (and the `meja_grid` texture on `Ubin meja`). They are only used in MainMenu and `Sitti Box Packing.prefab`. The props from Gameplay (blender, soda can, battery, matchbox, banana) already used it. `MainMenuComposition` makes new menu materials with the toon shader and switches old ones with `ToMenuToon`.
- **Shadows match Gameplay.** The main menu light `Cahaya` had soft shadows at strength 0.75. It now uses hard shadows at strength 1, like the Gameplay light. The builder sets the same values.
- **Knife leaning on the blender.** The main menu box has a knife (`Kardus terbuka/Pisau`) on the left of the blender, behind the soda can. Its handle sits in the packing paper and the blade leans on the blender jar, with the flat of the blade toward the camera. `MenuKnife` in `MainMenuComposition` finds the spot: it moves the handle from `MenuKnifeFoot` toward the blender until the knife touches the blender at a lean of at most `MenuKnifeLean` (15°), checked with the mesh points of both. It is a mesh copy of `pisau.prefab` with the Gameplay knife materials (`team_m_pisau_bilah`, `_bolster`, `_gagang`, `_paku`). The grey `Pisau.fbx` copy without materials that sat at the scene root in front of the blender was removed.

### Wooden board behind the periodic table paper

- The periodic table panel (Gameplay, Tutorial, MainMenu) and the "Collection complete!" panel now show a wooden board with its clip behind the `panel_bg.png` paper, like the board on the desk. `Papan` is a 9-slice image behind `Panel`, so the wood rim keeps the model's thickness while the middle follows the paper size. `Penjepit` (the clip) sits on the left edge, above the paper and below the cells. Both can be moved in the Canvas, and clicks on them do not close the panel.
- The images `Assets/Art/UI/Periodic/papan.png` and `penjepit.png` are rendered by code from the desk board in Gameplay (`tabel periodik.fbx` with its `periodic_wood` and `periodic_clip` materials). It is an orthographic top view without the paper and without shadows, with transparent edges. **Tools > Back to Atoms > Render Periodic Board Art** renders them again from the open scene after the model or its colors change. Code in `GameBuilderPeriodicArt.cs`.
- The completion panel buttons moved down by the wood rim (about 23) so they stay 24 below the board.
- EditMode 5/5 and PlayMode 22/22 pass.
- **New paper from Figma.** The periodic table paper is now `Assets/Art/Models/Team/Periodic/Frame 3.png` (2214 × 1376, made @2x from a 1107 × 688 frame), 140 px narrower than `panel_bg.png` with larger rounded corners. `panel_bg.png` is unchanged and no longer used. `PanelArt`, `ArtSize`, `GridLeft`, `PeriodFourTop` (306.5), `GridRow` (50.33), and `CellSize` (48) in `GameBuilderPeriodic` match the new paper. The paper, board, and card are 9.46 shorter than with the 1396-tall version, and the cells, title, and counter were refitted in all five panels. The grid, title, and cells keep their size. In all five panels the paper, board, and card are 132.5 narrower and the clip moved in with the left edge, and the wood rim keeps its thickness. UI sprites now import up to 4096 px so the @2x image is not scaled down.

### Game title is Bits & Bonds

- The main menu title, the first tutorial intro page, the WebGL loading text, `productName`, and the Windows build file (`BitsAndBonds.exe`) use the name Bits & Bonds. The `Tools → Back to Atoms` editor menus keep the old name.
- The main menu title is built by hand in the scene: one large `Huruf B` shared by `its` and `onds`, plus `&`. `Huruf B` uses its own material, `Assets/Art/Fonts/Grandstander Huruf B.mat`, with the same underlay as the font, so its shadow can be tuned on its own. **Build Main Menu** would replace this with a single text, so do not run it.
- PlayerPrefs are stored per product name, so saved progress on a machine from before the rename starts over.

### All UI text uses Grandstander

- The HUD toolbar labels, the hint text, and the pause menu buttons in Gameplay and Tutorial moved from LiberationSans to Grandstander with the `Grandstander Plain` material, like the rest of the UI. `StyleWorkbenchUi` now uses `SetUiFont`, so a rebuild keeps it.
- `CardPopup.UseBodyFont` no longer switches the card group and found text to the TextMesh Pro default font. They stay Grandstander and only lose the bold style.
- LiberationSans is still the fallback font of Grandstander for glyphs Grandstander lacks, such as "−" and "₂".
- The WebGL template writes the page title as `Bits &amp; Bonds` directly, because Unity turns the `&` in the product name into `_`.
