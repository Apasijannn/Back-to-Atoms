# Back to Atoms

A cozy game for Gamevidia Arkavidia 11.0. Take everyday objects apart with the hand, knife, blowtorch, blender, and battery to discover 18 elements across three shipments. See [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md) for the rules and shipment contents, and [PROGRESS.md](PROGRESS.md) for the latest status.

## Run the project

1. Install **Unity 6000.3.23f1** through Unity Hub, then open this folder.
2. Open [MainMenu.unity](Assets/Scenes/MainMenu.unity) and press **Play**. New players start with a banana demo in [Gameplay.unity](Assets/Scenes/Gameplay.unity) when they open Shipment 1. Carbon from the demo counts toward Shipment 1. The ice and salt then arrive on the same workbench.
3. Choose **Settings → Replay tutorial** to start the demo again with your existing collection. To test individual mechanics, open [MechanicTest.unity](Assets/Scenes/MechanicTest.unity) and press F1, F2, or F3.

Run **Tools → Back to Atoms → Build Game** after changing layout generators, models, or prefabs. This regenerates the scenes, UI sprites, and generated prefabs. Make layout changes in the generator code so they survive regeneration.

See the [tutorial guide](../GAMEVIDIA/tutorial.md) in the workspace's GAMEVIDIA folder.

## Change the game content

| To change | Edit |
| --- | --- |
| Items, recipes, and tool results | [CatalogItems.cs](Assets/Scripts/Game/CatalogItems.cs) |
| Default rules for item types such as food, hard objects, and metal | The `Rule` method in [Catalog.cs](Assets/Scripts/Game/Catalog.cs) |
| Element cards and their notes | [Elements.cs](Assets/Scripts/Game/Elements.cs) |
| Item models or prefabs | [GameBuilderItems.cs](Assets/Editor/GameBuilderItems.cs). Save final prefabs in `Assets/Prefabs/Final/` and assign them in `Assets/Data/ItemLibrary.asset`. |
| Tool behavior | [Interactions.cs](Assets/Scripts/Game/Interactions.cs) and [ToolController.cs](Assets/Scripts/Mechanics/ToolController.cs) |
| Tutorial copy, order, and step requirements | [TutorialDirector.cs](Assets/Scripts/Game/TutorialDirector.cs). Edit [GameBuilderTutorial.cs](Assets/Editor/GameBuilderTutorial.cs) for the tutorial layout. |
| UI and scene layout | [GameBuilderScenes.cs](Assets/Editor/GameBuilderScenes.cs). Run Build Game afterward. |
| Sound and music | [generate_audio.py](Tools/generate_audio.py) and [generate_sfx.py](Tools/generate_sfx.py) |

After changing a recipe, run the tests to verify that all three shipments remain solvable.

## Run tests

Open **Window → General → Test Runner**.

- **EditMode** verifies that every recipe output exists, all six elements in each shipment are reachable, and every item has a prefab.
- **PlayMode** covers the menu, all three shipments, and the tutorial. `TutorialTests` covers first-time play, skipping, and replaying with Carbon already in the collection. Screenshots are saved in `Logs/shots`.

## Build for itch.io

Choose **Tools → Back to Atoms → Build WebGL** or **Build Windows**. The output is in `../Builds/`. For WebGL, zip the contents of `Builds/WebGL`, upload the zip to itch.io, and select **This file will be played in the browser**.

## Asset rules

The competition prohibits generative AI assets. Earlier AI-generated assets are archived in `Legacy/`, outside Unity's `Assets` folder. Keep them there so Unity excludes them from builds.

See [CREDITS.md](CREDITS.md) for asset and font sources.
