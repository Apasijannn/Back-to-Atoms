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
2. Choose **Tools → Back to Atoms → Build Game** to regenerate item prefabs in `Assets/Prefabs/Items`, tool prefabs in `Assets/Prefabs/Tools`, UI sprites, and the `MainMenu`, `Gameplay`, and `MechanicTest` scenes. You can run this again as needed.
3. Open `Assets/Scenes/MainMenu.unity` and press Play. You can start here directly when testing without asset changes.
4. `MechanicTest` is a test workbench without a delivery box. Press **F1**, **F2**, or **F3** to spawn that shipment's items.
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
- Cutting a peeled egg gives a new item, **Halved egg** (`telur_belah`): two halves with the yolk still attached. Clicking or cutting it separates two egg whites and the yolk.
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

## Remaining work

- Replace the system cursor with the 2D hand cursor described in section 6.2.
- Make final models for Shipment 2 and 3 items that still need team models.
- Test the tutorial with new players using a mouse. Check how easily they follow the steps, how long the tour feels, and how they transition to the five remaining elements.
- Test browser input, save data, and audio in the WebGL build.

- **Team models with shape keys are skipped by heat and clicks.** Unity imports them as `SkinnedMeshRenderer`, but `HeatFx`, `TableItem.AddColliders`, and `BoundsOf()` only read `MeshRenderer` and `MeshFilter`. Apply shape keys before export, or extend those three to skinned renderers.
- **Gas looks like solid balls.** `GasModel()` builds gas from glowing toon spheres. A soft transparent gas shader would fix it.
- **Replay shipment resets discovered elements.** `GameSession` starts each session with an empty found list. Decide whether replay should keep them.
- **Battery clamp cables should start at the clamp base, not at the jaw tip.** Keep the jaw tip (the Blender origin) as the contact and zap point. In `Clamp()` in `GameBuilderTools.cs`, add a child point "Pangkal kabel" at the handle end (+Y side of the model before rotation). Add `redEnd` and `blackEnd` to `BatteryRig.cs` and use them in `Cable()`. Tested in a scratch copy. Postponed until teammates finish editing the same files.
- **Remove the + and − signs above the battery terminals.** Keep the 9V label. The labels are made in `Battery()` in `GameBuilderTools.cs`.
- **Main menu item colors should match the game.** Props in `GameBuilderMainMenu.cs` reuse the game prefab materials, except the blender: `Recolor` swaps its body to `menu_blender_enamel` (#83B5A6) and its button to `menu_blender_button` (#DC644E). Remove that `Recolor`. The menu light also points in a different direction (39°, −32°), and the side view shows more shaded faces.
