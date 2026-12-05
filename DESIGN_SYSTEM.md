# Design System: Back to Atoms

Gameplay reference for the 3D version of **Back to Atoms**. The player interface uses **Shipment**. The code uses `Package` internally. The team’s model list is in [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx), and verification notes are in [PROGRESS.md](PROGRESS.md).

| Status | Meaning |
|---|---|
| **Decided** | The design is settled. |
| **Implemented** | The design is active in the 3D version. |
| **Proposed** | The design is still open. |
| **Optional** | Build it if time allows. |

**Contents**

1. [Game direction](#1-game-direction)
2. [Shipments](#2-shipments)
3. [Interaction rules](#3-interaction-rules)
4. [Shipment walkthroughs](#4-shipment-walkthroughs)
5. [Main item interactions](#5-main-item-interactions)
6. [Tools](#6-tools)
7. [Technical implementation](#7-technical-implementation)
8. [Asset guidelines](#8-asset-guidelines)
9. [Asset list](#9-asset-list)
10. [Science fact-check](#10-science-fact-check)
11. [Content safety](#11-content-safety)
12. [Implementation references](#12-implementation-references)
13. [Decisions and follow-up verification](#13-decisions-and-follow-up-verification)
14. [Design history](#14-design-history)

---

## 1. Game direction

Players receive shipments of everyday objects and experiment with them to discover the elements they contain. The game should feel **cozy, relaxed, and satisfying**.

The game is designed for a **one-week game jam** and is aimed at high-school students and older players.

| Principle | Application |
|---|---|
| No pressure | There are no timers, scores, lives, or failure screens. Hints stay hidden until requested. |
| Tool-based interactions | Players use the Hand, Knife, Blender, Blowtorch, and Battery. Items cannot be mixed. |
| Feedback for every action | An item transforms or gives visual feedback. Element discoveries are one possible outcome. |
| Recoverable experiments | The source item is delivered again if its element becomes unreachable. |
| Consistent difficulty | Each Shipment contains six elements, and its main paths take one to four actions. |
| Satisfying feedback | Simplify real processes where needed. Short notes on the element cards can explain the science. |

The game jam allows AI-generated code and requires team-made assets. Use scripts and shaders for visual changes where possible. The generated prototype prefabs use basic Unity shapes and should be replaced with the team's models.

---

## 2. Shipments

### 2.1 Shipment contents

Shipments are numbered. Each listed item arrives once.

| Shipment | Items delivered | Elements | Status |
|---|---|---|---|
| **Shipment 1** | Banana, glass of ice, salt cube | C, H, O, Si, Na, Cl | Decided |
| **Shipment 2** | Egg, matchbox, sparkler, toothpaste, soda can, laundry soap | S, P, Mg, F, Al, B | Implemented |
| **Shipment 3** | Disposable camera, light bulb, balloon, fertilizer, emerald | Li, Ne, Ar, He, N, Be | Implemented |

The three Shipments each contain six elements. Al and B are in Shipment 2. Shipment 3 includes Be and the items from the former Shipment 4.

| Item that yields multiple elements | Elements |
|---|---|
| Glass of ice | H and O from the water, then Si from the empty glass |
| Salt cube | Na and Cl |
| Disposable camera | Li from the battery and Ne from the indicator light |

The glass of water comes from melted ice. The light bulb arrives separately as the source of Ar.

### 2.2 Shipment flow

1. The cardboard box arrives on the table and the player opens it.
2. Items move into free spaces on the table.
3. Each newly discovered element displays a card.
4. Once the player finds all six elements, the button to continue appears. The player chooses when to advance.
5. Earlier Shipments can be replayed.

**First-time players in Shipment 1** see an introduction and UI tour, then receive a box containing a banana. Carbon from the demonstration sets the HUD to **1/6 elements**. When the player closes the Carbon card, a glass of ice and the salt cube arrive on the same table. When replaying the tutorial with Carbon already in the collection, the session still counts the discovery and continues after the result appears. Players can request further hints with the **?** button. [Tutorial guide](../GAMEVIDIA/tutorial.md)

All elements go into **one collection**. Repeat discoveries show a small sparkle, as with the hydrogen produced on the N path.

### 2.3 Redelivery

If an undiscovered element becomes unreachable, its source item is automatically delivered again. **Send a single item when it supplies multiple missing elements.**

| Undiscovered elements | Item delivered |
|---|---|
| H, O, Si | Glass of ice |
| Na, Cl | Salt cube |
| Li | Camera battery |
| Ne | Indicator light |
| Ar | Light bulb |
| Other elements | Their original source item |

---

## 3. Interaction rules

### 3.1 Rule order

1. Apply a **special recipe** from Section 4 or 5.
2. Otherwise, apply the **rule for the item type** from Section 3.2.
3. If the item does not transform, it remains on the table and gives **visual feedback**.

**→** indicates a transformation. **~** indicates visual feedback only.

### 3.2 Rules by item type

| Type | Hand (click) | Knife | Blender | Blowtorch | Battery |
|---|---|---|---|---|---|
| `makanan` (food, such as banana peel or cooked egg) | ~ wobbles | → fragments | → mash | → ash | ~ zap |
| `kering` (dry materials such as paper, wood, rubber, and plastic) | ~ wobbles | → fragments | → fragments | → ash | ~ zap |
| `keras` (hard materials such as glass, stone, and eggshell) | ~ clinks | ~ blade deflects | → powder | ~ heats, then cools | ~ zap |
| `logam` (metal) | ~ clinks | ~ blade deflects | → fragments | ~ glows, then cools | ~ small sparks |
| `komponen` (items that can be opened) | → parts | → parts | → fragments | ~ exterior darkens | ~ zap |
| `serbuk` (powders and crust in beakers) | ~ shifts | ~ temporary line | ~ spins | ~ heats, then cools | ~ grains vibrate |
| `cairan` (water, melts, and mash) | ~ ripples | ~ parts, then rejoins | ~ returns to table | Water → evaporates. Mash → ash. Melt ~ bubbles | ~ small bubbles |
| `gas` (gas) | ~ spreads slightly | ~ parts, then rejoins | ~ rejected | ~ moves in the heat | ~ small sparkle |
| `sisa` (residue such as ash and fragments) | ~ shifts | ~ shifts | ~ spins | ~ smolders, then goes out | ~ small sparks |

- The disposable camera, camera body, balloon, whole soda can, and fertilizer bag are too large for the Blender.
- The Blender also rejects a glass containing ice or water so the player can still find H and O.
- The Hand and Knife open items with components. Blending those items breaks them into fragments. If the contents are lost, the item is delivered again.
- See the [design history](#14-design-history) for the prototype comparison behind these fallback rules.
- Ash and fragments are usually terminal states. Painted can fragments have a special recipe.
- A beaker disappears when emptied. The glass from the glass of ice stays on the table as a source of Si.

### 3.3 Item-to-item interactions | Decided

Items can stop or shift when they touch. All 18 elements are obtainable with tools alone. The earlier mixing recipes are listed in the [design history](#14-design-history).

### 3.4 Element cards | Decided

- **A card appears when a result marked as an element is produced.** A result can be a solid, gas, or glow.
- All 18 elements use the same card type, including discoveries represented by compounds or mixtures.
- Multiple new cards appear in sequence. The player closes each one.
- **Optional:** add a short card note such as “Simplified for gameplay” or “Occurs as part of a compound.”

---

## 4. Shipment walkthroughs

Clicking uses the Hand. The Knife can also perform each opening action listed as a click.

### 4.1 Shipment 1 | Decided

| Element | Steps | Card trigger |
|---|---|---|
| **C** | Banana + click → banana flesh + peel. Flesh or peel + Blowtorch → charcoal in the same shape. Charcoal + Blender → charcoal powder | Charcoal powder leaves the Blender |
| **H and O** | Glass of ice + Blowtorch → glass of water. Glass of water + Battery → hydrogen gas + oxygen gas + empty glass | Both gases appear |
| **Si** | Empty glass + Blender → glass powder. Glass powder + Blowtorch → molten glass. Molten glass + Battery → silicon granules + oxygen bubbles | Silicon granules appear |
| **Cl** | Salt cube + Blowtorch → molten salt. Molten salt + Battery → sodium granules + chlorine gas | Chlorine gas appears |
| **Na** | Continue from Cl. Sodium granules + Knife → shiny sodium | Shiny sodium appears |

- Chlorine appears when the Battery is applied to molten salt. Melting the salt alone leaves Na and Cl together.
- The Cl card appears first. The Na card appears after cutting the granules. Moving the Na trigger to the granules would make both cards appear from the same reaction.
- The salt is a **solid cube marked SALT**. The cube shrinks as it heats, and the melt appears directly on the table.
- H appears at the black clip (−) and O at the red clip (+). The game depicts ordinary water and omits the electrolyte requirement.
- The bubbles from molten glass are oxygen. They also trigger the O card if that element is new.

### 4.2 Shipment 2

| Element | Status | Steps | Card trigger |
|---|---|---|---|
| **S** | Decided | Egg + Blowtorch → cooked egg. Cooked egg + click → peeled egg + shell. Peeled egg + Knife → egg white + yolk. Egg white + Blowtorch → burnt egg white + rotten-egg gas | The gas appears |
| **P** | Decided | Matchbox + click → wrapper + matchsticks. Wrapper + Knife → striker strip + wrapping paper. Striker strip + Blender → red powder | Red powder leaves the Blender |
| **Mg** | Implemented | Sparkler + Blowtorch → white sparks + leftover wire | The white sparks appear |
| **F** | Implemented | Toothpaste tube + click → paste + empty tube. Paste + Blowtorch → dried toothpaste. Dried toothpaste + Blowtorch → molten toothpaste. Molten toothpaste + Battery → pale yellow gas | The gas appears |
| **Al** | Implemented | Soda can + Knife → two can sections. Sections + Blowtorch → unpainted sections. Unpainted sections + Blender → aluminum fragments | Aluminum fragments leave the Blender |
| **B** | Implemented | Laundry soap + Blender → soap powder. Soap powder + Blowtorch → white crust. White crust + Blowtorch → green flame | The green flame appears |

- Rotten-egg gas is hydrogen sulfide (H₂S) and triggers the S card.
- **Optional:** raw egg paths such as a fried egg or omelet, white smoke from red powder when heated, and white sparks from aluminum.
- The soda can arrives empty.

### 4.3 Shipment 3 | Implemented

Click the disposable camera once to open it into the camera body, indicator light, and camera battery. The light bulb arrives separately for the Ar path.

| Element | Steps | Card trigger |
|---|---|---|
| **Li** | Camera battery + click → battery casing + lithium sheet | The lithium sheet appears |
| **Ne** | Indicator light + Battery → orange glow | The indicator lights up |
| **Ar** | Light bulb + click → glass + base and filament + bulb gas. Bulb gas + Battery → purple glow | The gas glows |
| **He** | Balloon + Knife → balloon rubber + balloon gas. Balloon gas + Battery → pink-orange glow | The gas glows |
| **N** | Fertilizer bag + click → fertilizer granules + empty bag. Granules + Blowtorch → pungent gas (ammonia). Pungent gas + Battery → nitrogen gas + hydrogen gas | Nitrogen gas appears |
| **Be** | Emerald + Blender → emerald powder. Emerald powder + Blowtorch → green melt. Green melt + Battery → gray beryllium granules | Beryllium granules appear |

- **Optional:** Lithium sheet + Blowtorch produces a deep red flame.
- Applying the Battery to the pungent gas also produces hydrogen. Since H is found in Shipment 1, the repeat discovery shows a small sparkle.

---

## 5. Main item interactions

**Bold** marks outcomes that can lead to the target element. Items outside this table follow Section 3.2. The Unity catalog defines each action’s exact outcomes.

| Item | Hand | Knife | Blender | Blowtorch | Battery |
|---|---|---|---|---|---|
| Banana | **Flesh + peel** | **Flesh + peel** | Banana mash | **Whole banana charcoal** | ~ zap |
| Banana flesh or peel | ~ wobbles | Fragments | Banana mash | **Charcoal** | ~ zap |
| Banana charcoal | ~ puff of dust | ~ blade deflects | **Charcoal powder** | ~ smolders, then goes out | ~ small sparks |
| Glass of ice | ~ ice clinks | ~ wobbles | ~ rejected | **Glass of water** | ~ ice sparkles |
| Glass of water | ~ ripples | ~ ripples | ~ rejected | **Empty glass** for Si | **Hydrogen + oxygen + empty glass** |
| Empty glass | ~ clinks | ~ blade deflects | **Glass powder** | ~ glows, then cools | ~ zap |
| Glass powder | ~ shifts | ~ line appears | ~ spins | **Molten glass** | ~ grains vibrate |
| Molten glass | ~ wobbles | ~ parts, then rejoins | ~ returns to table | ~ brightens | **Silicon granules + oxygen** |
| Salt cube | ~ wobbles | ~ blade deflects | **Salt powder** | **Molten salt** | ~ zap |
| Salt powder | ~ shifts | ~ line appears | ~ spins | **Molten salt in a beaker** | ~ grains vibrate |
| Molten salt | ~ wobbles | ~ parts, then rejoins | ~ returns to table | ~ bubbles | **Sodium granules + chlorine gas** |
| Sodium granules | ~ shift | **Shiny sodium** | ~ spin | ~ brief yellow flame | ~ small sparks |
| Egg | ~ wobbles | ~ wobbles | Egg mash | **Cooked egg** | ~ zap |
| Cooked egg | **Peeled egg + shell** | **Peeled egg + shell** | Egg mash | ~ shell darkens | ~ zap |
| Peeled egg | ~ bounces | **Egg white + yolk** | Egg mash | **Burnt egg + rotten-egg gas** | ~ zap |
| Egg white | ~ bounces | Fragments | Egg mash | **Burnt egg white + rotten-egg gas** | ~ zap |
| Matchbox | **Wrapper + matchsticks** | **Wrapper + matchsticks** | Fragments | ~ edges darken | ~ zap |
| Matchbox wrapper | ~ wobbles | **Striker strip + wrapping paper** | Fragments | Ash | ~ zap |
| Striker strip | ~ wobbles | Fragments | **Red powder** | Ash | ~ zap |
| Matchsticks | ~ shift | Fragments | Fragments | Ignite, then turn to ash | ~ zap |
| Sparkler | ~ wobbles | ~ wobbles | ~ returned intact | **White sparks + leftover wire** | ~ zap |
| Toothpaste tube | **Paste + empty tube** | **Paste + empty tube** | Fragments | ~ tube darkens | ~ zap |
| Paste | ~ wobbles | ~ parts, then rejoins | ~ spins | **Dried toothpaste** | ~ zap |
| Dried toothpaste | ~ wobbles | ~ blade deflects | **Toothpaste powder** | **Molten toothpaste** | ~ zap |
| Toothpaste powder | ~ shifts | ~ line appears | ~ spins | **Molten toothpaste in a beaker** | ~ grains vibrate |
| Molten toothpaste | ~ wobbles | ~ parts, then rejoins | ~ returns to table | ~ bubbles | **Pale yellow gas** |
| Soda can | ~ clinks | **Can sections** | ~ rejected | **Unpainted can** | ~ small sparks |
| Unpainted can | ~ clinks | **Unpainted can sections** | ~ rejected | ~ heats, then cools | ~ small sparks |
| Can sections | ~ clink | ~ blade deflects | **Painted can fragments** | **Unpainted can sections** | ~ small sparks |
| Unpainted can sections | ~ clink | ~ blade deflects | **Aluminum fragments** | ~ heat, then cool | ~ small sparks |
| Painted can fragments | ~ shift | ~ shift | ~ spin | **Aluminum fragments** | ~ small sparks |
| Laundry soap | ~ small bubbles | **Soap fragments** | **Soap powder** | ~ briefly shines | ~ zap |
| Soap fragments | ~ shift | ~ shift | **Soap powder** | ~ briefly shine | ~ zap |
| Soap powder | ~ shifts | ~ line appears | ~ spins | **White crust** | ~ grains vibrate |
| White crust | ~ shifts | ~ line appears | ~ spins | **Green flame** | ~ zap |
| Disposable camera | **Body + indicator light + battery** | **Body + indicator light + battery** | ~ rejected | ~ exterior darkens | ~ brief camera flash |
| Camera body | ~ clinks | ~ blade deflects | ~ rejected | ~ heats, then cools | ~ zap |
| Camera battery | **Casing + lithium sheet** | **Casing + lithium sheet** | Fragments | ~ exterior darkens | ~ small sparks |
| Indicator light | ~ clinks | ~ blade deflects | Fragments | ~ glass heats, then cools | **Orange glow** |
| Light bulb | **Glass + base and filament + bulb gas** | **Glass + base and filament + bulb gas** | Fragments | ~ glass heats, then cools | ~ briefly lights up |
| Bulb gas | ~ spreads slightly | ~ parts, then rejoins | ~ rejected | ~ moves | **Purple glow** |
| Balloon | ~ bounces | **Balloon rubber + balloon gas** | ~ rejected | **Balloon rubber + balloon gas** | ~ attracts dust |
| Balloon gas | ~ spreads slightly | ~ parts, then rejoins | ~ rejected | ~ stays unlit | **Pink-orange glow** |
| Fertilizer bag | **Fertilizer granules + empty bag** | **Fertilizer granules + empty bag** | ~ rejected | ~ bag darkens | ~ zap |
| Fertilizer granules | ~ shift | ~ line appears | **Fertilizer powder** | **Pungent gas** | ~ granules vibrate |
| Fertilizer powder | ~ shifts | ~ line appears | ~ spins | **Pungent gas** | ~ grains vibrate |
| Pungent gas | ~ spreads slightly | ~ parts, then rejoins | ~ rejected | **Nitrogen gas + water vapor** | **Nitrogen gas + hydrogen gas** |
| Emerald | ~ sparkles | ~ blade deflects | **Emerald powder** | ~ glows, then cools | ~ green glint |
| Emerald powder | ~ shifts | ~ line appears | ~ spins | **Green melt** | ~ grains vibrate |
| Green melt | ~ wobbles | ~ parts, then rejoins | ~ returns to table | ~ bubbles | **Beryllium granules** |

Solid results such as charcoal powder and shiny sodium remain on the table with visual feedback only after triggering their element cards. Finished gases dissipate on their own. See [Section 7.7](#77-gas).

---

## 6. Tools

### 6.1 Controls | Decided

The on-screen tool buttons bring 3D tools onto the table. The Hand is active whenever no tool is selected.

| Action | Result |
|---|---|
| Click a tool button | The tool appears on the table |
| Click a tool on the table | The tool is highlighted and ready to use |
| Double-click a tool on the table | The tool leaves the table and returns to its button |
| Leave all tools unselected | The Hand is active |
| Click an item with the Hand | An item that can be opened opens immediately |
| Hold and drag | Move the item |
| Click an item with the Knife or Battery | Apply that tool to the item |
| Hold the mouse button with the Blowtorch | Heat the item |
| Drag an item to the Blender and press its button | Blend the item |

**Proposed details**

- Click an empty part of the table to deselect the tool and return to the Hand. A tool otherwise stays active after use.
- Use mouse travel to distinguish clicks from drags. Treat travel under roughly 8 pixels as a click.
- Double-click applies only to tools on the table so a newly spawned tool stays visible when its button is double-clicked.

### 6.2 Hand | Decided

- The Hand is the starting mode and takes over whenever no tool is selected.
- One click opens an item. The Knife can also open it.
- An item that can be opened moves slightly on hover.
- Use a 2D cursor icon for the Hand.

### 6.3 Knife | Decided

1. The Knife follows the cursor from its handle and tilts slightly during movement.
2. On click, it swings roughly 12° over about 0.2 seconds.
3. A white slash appears. Swap the model at peak brightness.
4. The cut sections shift slightly and stop.

When the Knife opens an item, place the white slash along the seam.

### 6.4 Blender | Decided

| Stage | Visual feedback |
|---|---|
| 1. The item approaches | The lid opens. Oversized items are rejected and return to the table. |
| 2. The item is released | The item enters and the lid closes. |
| 3. The button is pressed | The blade spins and the Blender shakes for about 1.6 seconds. |
| 4. Midway through blending | The item changes into mash, powder, or fragments. |
| 5. Completion | The result leaves the Blender. A card appears if the result is marked as an element. |

| Output | Source | Presentation |
|---|---|---|
| Mash | Food | Small beaker |
| Powder | Charcoal, glass, salt, emerald, soap, fertilizer, dried toothpaste, and striker strip | Small beaker |
| Fragments | Metal, paper, rubber, plastic, and items with components | One group of 10 pieces |

- The Blender processes one item at a time.
- See [Section 3.2](#32-rules-by-item-type) for items it rejects.

### 6.5 Blowtorch | Decided

Build Blowtorch effects with scripts, shaders, and particles. Swap the model while the effect covers it whenever the item changes shape completely.

| Reaction | Items | Implementation |
|---|---|---|
| Charring | Banana, egg | Darken the existing mesh outward from the flame’s contact point |
| Glowing | Glass, stone, metal | Increase emission, then reduce it |
| Paint removal | Soda can | Change the painted color to a metallic finish |
| Melting on the table | Salt cube, dried toothpaste | Shrink the item as the puddle grows |
| Melting in a beaker | Glass, emerald, salt, and toothpaste powders | Swap the powder mesh for the liquid mesh |
| Thawing or evaporation | Ice, water | Adjust the size of the ice and the level of the water |
| Burning | Matches, sparklers, paper | Use flame or spark particles and shrink or swap the item |
| Popping | Balloon | Enlarge the balloon slightly, hide it, then reveal the rubber |

- The player holds the mouse button for 1–2 seconds. Heating progress is retained on release.
- Heating stops when one stage finishes. Release the button before starting the next stage.

### 6.6 Battery | Implemented

The tool is a large toy-like battery with a **red clip (+)** and a **black clip (−)**. Clicking an item attaches both clips automatically. Use a Line Renderer for the cables and electric arcs.

| Item | Red clip (+) | Black clip (−) |
|---|---|---|
| Water | Oxygen | Hydrogen |
| Molten salt | Chlorine | Sodium |
| Molten glass | Oxygen | Silicon |
| Molten toothpaste | Pale yellow gas | Small amount of foam |
| Green melt | Small bubbles | Beryllium |

- Molten toothpaste and green melt follow the same visual pattern as the other reactions.
- When the Battery is applied to the pungent gas, an arc appears between the clips. Nitrogen and hydrogen emerge from the same cloud.
- Salt, glass, toothpaste, and emerald must be molten for the Battery to separate them in the game. Their solid forms give zap feedback.
- Keep large-area flashes at or below three per second.

---

## 7. Technical implementation

These are initial targets for testing in a WebGL build.

### 7.1 Dragging items | Decided

- The player can move items freely within the tabletop. Items stay on the surface throughout the drag.
- On release, velocity becomes zero and the item stays where it was placed. Clamp its position to the tabletop edges.
- A regular item uses one `ItemView` and one simple collider, with no dynamic Rigidbody.

### 7.2 Fragment groups

Each selectable fragment group is **one item with 10 small meshes**.

| Approach | Behavior | Use |
|---|---|---|
| **A. Scripted springs (recommended)** | Give each piece a target position. When dragged, the pieces follow with slightly different delays. | All fragment groups |
| **B. Temporary Rigidbodies** | Turn on physics for less than one second as the fragments leave the Blender, then switch to A. | Optional if A looks unnatural |

If using B, keep an active Rigidbody outside the hierarchy of objects being dragged so their positions stay in sync.

### 7.3 Powders, mash, and liquids | Decided

Powders and mash use small beakers. Use meshes in place of liquid simulation.

| Form | Implementation |
|---|---|
| Powder | One mound mesh. Set the color with its material. |
| Mash | One thick surface in the beaker. |
| Liquid in a beaker | One liquid mesh. Add emission to molten glass and green melt. |
| Water in a glass | Fit the mesh to the interior of the glass and scale it to change the water level. |
| Melt on the table | Scale the puddle mesh up from zero. |

Solid items melt on the table. Powders melt in their beakers. Melts remain usable without a timer.

### 7.4 Melting ice

Use `gelas`, `es_1`, `es_2`, `es_3`, and `air` in the Blender file.

- Keep the sides of the glass nearly straight. Place the `air` pivot at the bottom. Size it slightly smaller than the interior of the glass.
- Store `cair` progress from 0 to 1. Increase it during heating and retain the value on release.
- Stagger the shrinking ice cubes. Animate `es_1` over 0–0.7, `es_2` over 0.15–0.85, and `es_3` over 0.3–1.
- Raise the water as the ice shrinks. Keep the remaining cubes at the surface.
- At the end, switch to `segelas_air` with the same glass position and water level.
- When the Battery is applied, lower the water until empty and switch to `gelas_kosong`.

### 7.5 Heat effects

The implementation uses the URP shader [ItemToon.shader](Assets/Art/Shaders/ItemToon.shader). The [shader guide](Assets/Art/Shaders/PANDUAN_SHADER.md) covers global settings, materials, and the test scene.

| Property | Function |
|---|---|
| `_Char` (0–1) | Darkens the color and adds a scorch pattern |
| `_Heat` (0–1) | Adds red-to-orange emission |
| `_BurnCenter`, `_BurnRadius` | Spread the effect from the flame’s contact point in object space |
| `_PaintOff` (0–1) | Changes the can from its painted color to bare metal |

- Charcoal and scorched parts reuse their source meshes. For example, charred banana flesh uses the flesh mesh with `_Char = 1`.
- Give aluminum a shiny finish with metallic highlights instead of red emission.
- Use a material instance during heating and destroy it with the item. `MaterialPropertyBlock` makes the item incompatible with the SRP Batcher.

### 7.6 Bananas and openable items

- Place the pivots for `kulit_1` through `kulit_4` at the base. When the banana opens, stagger each peel section’s rotation by roughly 0.08 seconds.
- Before opening, all parts belong to one item. After opening, each output becomes a separate item.
- Spawn each output at the position of its original part, then move it out slightly.
- Pre-cut meshes in Blender.

### 7.7 Gas

Use a Particle System with an opaque toon shader. Gases need neither containers nor Blender models.

| Type | Examples | Behavior |
|---|---|---|
| **Final result** | H, O, Cl, rotten-egg gas, F, N | Gas appears, the card opens, and the gas disappears after about 3 seconds |
| **Can be processed further** | Balloon gas, bulb gas, pungent gas (ammonia) | Remains an item with a collider and can be moved |

- Set **Render Mode** to **Mesh** and use Unity’s built-in Sphere for the puffs. Start with 10–15 particles per gas and test performance.
- Use **Size over Lifetime** to shrink opaque puffs until they disappear.
- Team-made 2D sprites are another option.
- Cl is yellow-green and F is pale yellow. H, O, N, He, Ar, rotten-egg gas, and ammonia are colorless in reality. Their game colors help identify them.
- When the Battery is applied to He or Ar, the gas glows, its card appears, and the gas disappears.

### 7.8 Item transition sequence

1. Temporarily lock input on the item.
2. Play the tool animation and effects.
3. Swap the model while the effect covers it.
4. Spawn the resulting items, move them slightly, then stop.
5. Queue a card if the result is marked as an element.

The player can still move other items while the transition plays.

### 7.9 Initial performance targets

| Area | Target |
|---|---|
| Items on the table | About 30 |
| Small items | 300–1,500 triangles |
| Large items and tools | 2,000–6,000 triangles |
| One fragment group | Up to 1,500 triangles |
| Textures | 512 px for small items and 1,024 px for large items and tools |
| Gas particles | About 60 mesh particles on screen |

---

## 8. Asset guidelines

### 8.1 Visual style

Use simple, rounded, semi-realistic shapes with recognizable silhouettes.

| Use | Color | Status |
|---|---|---|
| Text | `#2F3A40` | In the game |
| Panels | `#F4F6F5`, `#FFFFFF` | In the game |
| Borders | `#C7D8D3` | In the game |
| Mint accents and cutting mat | `#CFE8DF` | In the game |
| Table | `#E8DCC8` | In the game |
| Cardboard box | `#C8A27A` | In the game |
| Butter yellow | `#F3D58A` | Proposed warm accent |
| Terracotta | `#D98B6A` | Proposed warm accent |

### 8.2 Blender and FBX files

- Use one `.blend` file per item family. See [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx).
- Assemble intact items from their parts. For example, assemble the whole can from the top and bottom sections.
- Export one FBX per form that needs a model. Use a new prefab with the same mesh for color-only changes.
- Use lowercase names with underscores, such as `daging_pisang`.
- Prefix helper points with `titik_`, such as `titik_capit_plus` and `titik_hasil_1`.

### 8.3 Size, pivot, and front direction

- Small items span 0.6–0.9 units, medium items span 1–1.3 units, and large items span 1.6–2.2 units.
- A regular item’s footprint is at most 1.5 × 1.4 units. The current grid spacing is 1.8 × 1.65 units.
- Put each item’s pivot at its bottom center. Place moving-part pivots at their hinge, base, or axis. Put Knife and Blowtorch pivots at their handles.
- The camera looks down from the front at 38°. In Unity, the front of an item faces **−Z**.
- Apply rotation and scale before exporting, then **test one FBX in Unity first**.

### 8.4 Interior geometry

Give items that can be opened or cut interior surfaces and visible thickness. Examples include banana peel, eggshell, the soda can, the matchbox, and the camera battery.

### 8.5 Unity folders

```text
Assets/
├─ Art/
│  ├─ Models/     FBX
│  ├─ Textures/
│  ├─ Materials/
│  └─ VFX/
└─ Prefabs/
   └─ Final/      Final prefabs
```

Save final prefabs in `Assets/Prefabs/Final/` and register their IDs in `Assets/Data/ItemLibrary.asset`. The **Tools → Back to Atoms → Build Game** menu rebuilds generated prefabs in `Assets/Prefabs/`.

### 8.6 Asset acceptance checklist

- [ ] Made by the team without AI.
- [ ] Correct names, pivots, scale, and front direction.
- [ ] No gaps between parts when assembled.
- [ ] Smooth transition from the original model to the result with no positional jump.
- [ ] Recognizable from the game camera.

---

## 9. Asset list

### 9.1 Blender models

The full model inventory is in [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx).

| Group | Number of `.blend` files |
|---|---:|
| Element source items | 13 |
| Shared outputs | 2 |
| Tools | 4 |
| Table and cardboard box | 2 |
| **Total** | **21** |

The **Tanpa Blender** (Without Blender) tab lists visuals made with scripts, shaders, or particles. The count covers the main paths.

### 9.2 Effects, UI, and audio

The team must also make images, icons, and audio without AI.

**Unity effects**

- [ ] Cut lines, electric arcs, and clip cables
- [ ] Flames, sparks, steam, and bubbles
- [ ] Gases in several colors
- [ ] Green (B), orange (Ne), purple (Ar), and pink-orange (He) glow effects
- [ ] Sparkles for first and repeat element discoveries

**UI**

- [ ] Element cards and a collection of 18 elements
- [ ] Three Shipment choices and a button to continue
- [ ] Four tool buttons, tool highlights, and a Hand cursor icon

**Audio**

- [ ] Knife, Blender, Blowtorch, and Battery
- [ ] Cardboard box, opening items, placing items, and element cards
- [ ] One relaxed music track

### 9.3 Production order

1. Prototype Shipment 1 with a glass of ice, banana, beaker, and all four tools for the C, H, and O paths.
2. Test the prototype in a WebGL build.
3. Add the salt cube and the Na, Cl, and Si paths to complete Shipment 1.
4. Build Shipment 2, then Shipment 3.
5. Build optional items if time allows.

---

## 10. Science fact-check

**Accurate** means the main concept is sound. **Simplified** means the game omits real-world conditions or processes. Use the explanations when drafting short science notes for the cards.

| Element | Assessment | Explanation | Sources |
|---|---|---|---|
| C | Accurate | Charcoal is rich in carbon and contains other substances. | [1] |
| H, O | Simplified | Water electrolysis produces H₂ at the cathode (−) and O₂ at the anode (+). It typically requires an electrolyte. | [2] |
| Na, Cl | Simplified | Passing an electric current through **molten NaCl** separates Na and Cl₂. The sodium is liquid at that temperature. | [3], [4] |
| Si | Simplified | Research on molten lunar rock reports oxygen and metals, principally iron and silicon, as products. Another experiment found that silicon was difficult to reduce. Both studies examined materials other than ordinary drinking glass. | [5], [6] |
| S | Simplified | The rotten-egg gas is H₂S, a compound that contains sulfur. | [7], [8] |
| P | Simplified | The striker surface contains red phosphorus mixed with other materials. | [9] |
| Mg | Simplified | The sparkler coating contains a metal fuel, an oxidizer, and a binder. The metal varies by formulation. | [10], [11] |
| F | Simplified | Fluorine is a pale yellow gas. Moissan produced it by electrolyzing KHF₂ in anhydrous HF. The toothpaste path is fictional. | [12] |
| Al | Simplified | Soda cans use an aluminum alloy. The fragments contain other metals. | [13] |
| B | Simplified | Boron can produce a green flame. Sodium’s yellow flame can mask it. Boron content varies among laundry products. | [14], [15] |
| Be | Simplified | Emerald contains beryllium. Industrial production uses other compounds, such as BeCl₂ in electrolysis. The game’s molten-emerald path is unverified. | [16], [17] |
| Li | Simplified | Lithium-ion batteries generally contain lithium compounds. Primary lithium cells such as Li/MnO₂ use lithium metal at the anode. Disposable cameras typically use alkaline cells, so giving this camera a primary lithium cell is a gameplay assumption. | [18], [19] |
| He, Ar | Simplified | The colors are visible in gas discharges at low pressure and high voltage. Ordinary incandescent bulbs may contain an Ar and N₂ mixture. | [20], [21] |
| Ne | Simplified | A neon indicator emits an orange glow and needs a higher voltage than an ordinary battery can supply directly. | [22] |
| N | Simplified | Heating urea produces ammonia and isocyanic acid. An electric spark can break down ammonia into N₂ and H₂. The design omits the other products of heating urea. | [23], [24] |

**Source review**

- The original review inspected [4], [5], [6], [10], [12], [17], and [18] directly. It covered the abstracts for [5] and [6].
- The review used search result summaries for the other sources.
- Sources [23] and [24] failed to open during the original review. The N path and the alternate ammonia combustion path were checked against search summaries.

**Claims requiring supporting sources**

- F₂ from molten toothpaste, B from a laundry soap bar, and Be from applying the Battery to molten emerald.
- Silicon from applying the Battery to molten ordinary drinking glass.
- A disposable camera equipped with a lithium battery.

Ask a chemistry teacher or lecturer to review the **F, B, Be, and Si** paths before using the game as a teaching aid.

### Sources

1. [Britannica: Charcoal](https://www.britannica.com/science/charcoal)
2. [Wikipedia: Electrolysis of water](https://en.wikipedia.org/wiki/Electrolysis_of_water)
3. [Wikipedia: Downs cell](https://en.wikipedia.org/wiki/Downs_cell)
4. [Chemguide: Electrolysis of melts](https://chemguide.co.uk/14to16/electrolysis/melts.html)
5. [MIT and NASA: Electrolysis of molten lunar rock](https://ntrs.nasa.gov/api/citations/20110008535/downloads/20110008535.pdf)
6. [NASA: Electrolysis of silicate melts (Keller)](https://ntrs.nasa.gov/citations/19930017490)
7. [University of Nebraska–Lincoln: Green rings around egg yolks](https://food.unl.edu/how-avoid-green-ring-hard-boiled-egg-yolks/)
8. [NIOSH: Hydrogen sulfide](https://www.cdc.gov/niosh/npg/npgd0337.html)
9. [Britannica: Match](https://www.britannica.com/science/match-tinder)
10. [Wikipedia: Sparkler](https://en.wikipedia.org/wiki/Sparkler)
11. [Compound Interest: The Chemistry of Sparklers](https://www.compoundchem.com/2014/11/04/sparklers/)
12. [RSC Education: Fluorine](https://edu.rsc.org/elements/fluorine/2020008.article)
13. [Taylor & Francis: Aluminium-magnesium alloys](https://taylorandfrancis.com/knowledge/Engineering_and_technology/Chemical_engineering/Aluminium-magnesium_alloys)
14. [Wikipedia: Flame test](https://en.wikipedia.org/wiki/Flame_test)
15. [European Union Regulation No. 109/2012](https://www.legislation.gov.uk/eur/2012/109/introduction/data.html)
16. [US EPA: Beryllium](https://archive.epa.gov/epawaste/nonhaz/industrial/special/web/pdf/id4-ber.pdf)
17. [US Patent US2041131A: Beryllium electrolysis](https://patents.google.com/patent/US2041131)
18. [Wikipedia: Lithium metal battery](https://en.wikipedia.org/wiki/Lithium_metal_battery)
19. [Energizer: Lithium Coin Application Manual](https://data.energizer.com/pdfs/lithiumcoin_appman.pdf)
20. [LibreTexts: Gas Discharge Tubes](https://chem.libretexts.org/Ancillary_Materials/Demos_Techniques_and_Experiments/Lecture_Demonstrations/Additional_Demos/Gas_Discharge_Tubes)
21. [Lamptech: Gases in incandescent lamps](https://lamptech.co.uk/Documents/IN%20Gases.htm)
22. [Wikipedia: Neon lamp](https://en.wikipedia.org/wiki/Neon_lamp)
23. [RSC: Thermal decomposition of urea](https://pubs.rsc.org/en/content/articlehtml/2019/cp/c9cp01529a)
24. [Caltech thesis (Welge, 1936): Decomposition of ammonia by electric sparks](https://thesis.library.caltech.edu/16845/1/Welge_HJ_1936.pdf)

**Technical and safety sources**

- [Unity: Items incompatible with the SRP Batcher](https://docs.unity3d.com/Manual/SRPBatcher-Incompatible.html)
- [Unity Discussions: Rigidbody children and parents](https://discussions.unity.com/t/how-to-move-a-rigidbody-child-along-with-a-rigidbody-parent/357740)
- [W3C: Three flashes or below threshold](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)
- [Honor: Swollen phone batteries](https://www.honor.com/uk/blog/phone-battery-swelling-up/)

---

## 11. Content safety

**Explosions and accidents are optional.** A cartoon consequence can show why an action is dangerous when the result is clear.

| Allowed | Avoid |
|---|---|
| Dangerous action → cartoon explosion → brief “Do not try this” message | Rewarding dangerous actions with element cards |
| Replacing damaged items without a penalty | Showing quantities, voltages, or real-world procedures |

Element cards reward successful actions. Prototype paths involving damaged phone batteries or ground sparklers were dropped so those actions would not earn cards.

- Show the warning “The experiments in this game are fictional and simplified. Do not try cutting, burning, or applying electricity to objects at home.” when the game first opens.
- Keep people from inhaling gases or eating the results of experiments on screen.
- Use fictional brands.

---

## 12. Implementation references

| Area | Reference |
|---|---|
| Shipment contents and item-type fallback rules | [Catalog.cs](Assets/Scripts/Game/Catalog.cs) |
| Special recipes and tool outcomes | [CatalogItems.cs](Assets/Scripts/Game/CatalogItems.cs) |
| Elements, cards, and science notes | [Elements.cs](Assets/Scripts/Game/Elements.cs) |
| Delivery, discovery tracking, hints, and redelivery | [GameSession.cs](Assets/Scripts/Game/GameSession.cs) |
| Shipment 1 banana tutorial | [TutorialDirector.cs](Assets/Scripts/Game/TutorialDirector.cs) |
| Tool use, dragging, and reactions | [ToolController.cs](Assets/Scripts/Mechanics/ToolController.cs), [Interactions.cs](Assets/Scripts/Game/Interactions.cs) |
| Models, prefabs, and asset constraints | [GameBuilderItems.cs](Assets/Editor/GameBuilderItems.cs), [shader guide](Assets/Art/Shaders/PANDUAN_SHADER.md), [credits](CREDITS.md) |

## 13. Decisions and follow-up verification

- **Implemented:** Back to Atoms title, three Shipments, combined item-type fallback rules, a disposable camera as the source of the lithium battery, the Na card after cutting the granules, the Clear table button, and the box battery with two clips.
- **Playtest:** Tutorial length, readability of typed narration, mouse controls, and the transition from the demo to processing other items.
- **Verify before release:** All three Shipments, WebGL performance and save persistence, browser audio, and asset and font credits.
- **Optional:** Hand cursor icon and the alternate reactions marked in the Shipment walkthroughs.

## 14. Design history

<details>
<summary>Fallback rules, retired mixing recipes, and earlier discovery paths</summary>

### Fallback rule comparison

The combined design formed the basis for the item-type fallback rules in `Catalog.Rule`.

| Area | Teammate prototype | Earlier design document | Combined design |
|---|---|---|---|
| Item types | 5 types plus waste and effects | 12 types | 8 types plus residue |
| Items without special recipes | Became terminal waste | Many outputs could be processed again | Become mash, powder, fragments, or ash. Most outputs are terminal. |
| When the source item disappears | 11 of 18 tool rules | On transformation | On transformation |
| Missing feedback | 7 of 18 tool rules had no effect | Every action had visual feedback | Every action has visual feedback |
| Disappearance without an output | Gas in the Blender and heated liquids | None | The Blender rejects gas. Evaporating a glass of water leaves the glass. |
| Blowtorch or Battery on gas | Unspecified | Covered | Covered |
| Heating hard items or metals | The item burned away | Some melted or transformed, while others returned to their original state | The item glows and retains its glass or components |
| Openable items | No separate type | Blending separated the components | Open with the Hand or Knife. Blending breaks the item into fragments. |
| Mixing without a recipe | Both items disappeared into a dirty mixture | Items shifted | Items stay separate |
| Hand | Absent | Hold to open | Click to open |

The recommendation was to extend the prototype’s existing rule structure with dry materials (`kering`), components (`komponen`), and powders (`serbuk`), while giving every transformation an observable result.

### Retired item-mixing recipes

| Earlier reaction | Element | Replacement |
|---|---|---|
| Salt + water | Cl | Molten salt + Battery |
| Glass powder + charcoal | Si | Melt the glass powder, then use the Battery |
| Eggshell + toothpaste | F | Melt the toothpaste, then use the Battery |
| Sparkler + match | Mg | Sparkler + Blowtorch |
| Soap powder + water | B | Heat the soap powder directly |
| Molten emerald + water | Be | Green melt + Battery |
| Fertilizer + water | N | Heat the fertilizer, then use the Battery on the gas |
| Gas + bubble toy | He, Ar | Use the Battery to make the gas glow |
| Lithium + water | Li | The lithium sheet triggers the Li card |
| Sodium + water | Na | Cutting the sodium granules triggers the Na card |
| Strike a match against the striker strip | P | Apply the Blowtorch to the matchstick. The striker wear effect was dropped. |

### Comparison of ten discovery paths

**C** = click, **K** = Knife, **B** = Blender, **T** = Blowtorch, **E** = Battery.

| Element | Teammate prototype | Earlier design document | Combined design | Rationale |
|---|---|---|---|---|
| **Mg** | K → wire and gray coating, B → powder, then a match → white sparks | C → sparkler, T → white sparks | T → white sparks | Quick to build and needs no mixing. Scraping and grinding the coating would be dangerous to imitate. |
| **F** | T → dried toothpaste, B → white powder, E → pale yellow gas | Heated eggshell + toothpaste | C → paste, T → dry, T → melt, E → gas | Keeps the prototype’s final result and uses the same melt-first rule as salt. |
| **Al** | K → can and soda, T → remove paint, B → powder, T → white sparks | K → sections, B → fragments, T → aluminum | K → sections, T → remove paint, B → fragments | Uses the prototype’s process. Aluminum fragments trigger the card, and white sparks are optional. |
| **B** | B → powder, water → soapy water, T → crust, T → green flame | Powder + water, T → crystals, T → green flame | B → powder, T → crust, T → green flame | Keeps the prototype’s main stages and skips water. |
| **Li** | Phone battery. E → swelling, K → metal sheet, water → hiss, T → deep red flame | Coin cell. C → lithium, K → shiny lithium | Disposable camera battery. C → lithium sheet | Phone batteries generally lack lithium metal, and the scene is dangerous to imitate. The deep red flame remains optional. |
| **Be** | B → powder, T → melt, E → granules and glass crust | B → powder, T → melt, water → shards | B → powder, T → melt, E → granules | Omitting the glass crust clarifies the result and allows reuse of Si assets. |
| **He** | K → gas, T → no combustion, soap bubbles → floats | C → gas, E → glow | K → gas, E → glow | Uses the prototype’s opening action and the earlier design’s glow. |
| **Ne** | E → glow, K → gas, E → orange-red glow | C → indicator light, E → glow | C → indicator light, E → glow | The lit indicator is enough to represent neon. |
| **Ar** | E → bulb lights up, K → gas, soap bubbles → sinks | C → bulb, C → gas, E → purple glow | C → bulb, C → gas, E → purple glow | An intact bulb can still light up as visual feedback. The bulb arrives separately in the active Shipment. |
| **N** | B → powder, T → ammonia gas, T → odorless gas and vapor, T → flame goes out | Fertilizer + water, E → nitrogen and hydrogen | C → granules, T → ammonia gas, E → nitrogen and hydrogen | Combines the prototype’s ammonia gas with the Battery. Heating ammonia was retained as an alternate route. |

Li and Ne share the camera-opening action, so players only need to open the camera once. Most models could be built before the final paths were selected because the variants shared assets. The disposable camera battery was selected as the Li source.

</details>
