# Design System: Back to Atoms (2D Vector Edition)

> Archived 2D visual design. The sprite, layer, perspective, and performance specifications below apply to this edition. The active project uses 3D. See [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md) for current gameplay and recipes.

The proposed 2D pipeline exported vector artwork to PNG for a fixed angled top-down camera. See [Perspective](#82-perspective--decided), [Animating vector artwork](#711-animating-vector-artwork), and the [Sprite inventory](#91-sprite-inventory) for the original production plan.

**Status key**

| Status | Meaning |
|---|---|
| **Decided** | Approved for this edition. |
| **Proposed** | Awaiting a decision. |
| **Optional** | Time permitting. |

**Contents**

1. [Game direction](#1-game-direction)
2. [Shipments](#2-shipments)
3. [Interaction rules](#3-interaction-rules)
4. [Recipes by shipment](#4-recipes-by-shipment)
5. [Main item interactions](#5-main-item-interactions)
6. [Tools](#6-tools)
7. [Technical design](#7-technical-design)
8. [Asset production rules](#8-asset-production-rules)
9. [Asset inventory](#9-asset-inventory)
10. [Fact-checking](#10-fact-checking)
11. [Content safety](#11-content-safety)
12. [Planned code changes](#12-planned-code-changes)
13. [Open decisions](#13-open-decisions)

---

## 1. Game direction

Players receive shipments containing everyday objects and experiment with them to discover the elements they contain. The game should feel **cozy, relaxed, and satisfying**.

The target audience is high school students and older. The production schedule is **one week for a game jam**.

**Visual direction (Decided).** 2D vector art in a fixed **angled top-down (¾) view**, showing the top and front of upright objects.

| Principle | Application |
|---|---|
| No pressure | No timer, score, lives, or failure screen. Hints start hidden. |
| Interact through tools | Use the Hand, Knife, Blender, Blowtorch, or Battery. Items cannot be mixed. |
| Feedback for every action | Each action changes the item or produces visual feedback. Element discoveries occur on specific routes. |
| Recoverable progress | Redeliver the source item when an undiscovered element becomes unreachable. |
| Steady difficulty | Each shipment contains six elements with main routes of one to four steps. |
| Satisfying interactions | Simplify the science when appropriate. Put explanations in small notes on the cards. |

The game jam allows AI-generated code and requires team-created assets. Use scripts and shaders for as many visual changes as possible. Replace the prototype prefabs, which are generated from Unity primitives, with team-created artwork.

---

## 2. Shipments

### 2.1 Shipment contents

Shipments have numbers. Each contains one of each listed item.

| Shipment | Items delivered | Elements | Status |
|---|---|---|---|
| **Shipment 1** | Banana, glass of ice cubes, salt cube | C, H, O, Si, Na, Cl | Decided |
| **Shipment 2** | Egg, wooden matches, wire sparkler, toothpaste, soda can, laundry soap | S, P, Mg, F, Al, B | Proposed |
| **Shipment 3** | Disposable camera, light bulb, balloon, fertilizer, emerald | Li, Ne, Ar, He, N, Be | Proposed |

The plan calls for **three shipments with six elements each**. Al and B moved into Shipment 2. Be joined the contents of the former Shipment 4 in Shipment 3.

| Item | Elements it yields |
|---|---|
| Glass of ice cubes | H and O from the water, then Si from the empty glass |
| Salt cube | Na and Cl |
| Disposable camera | Li from the battery and Ne from the indicator lamp |

The glass of water comes from melting ice. The light bulb arrives separately as the source of Ar.

### 2.2 Shipment flow

1. The box arrives at the table and the player opens it.
2. The items appear in open spaces on the table.
3. Each new element displays a card.
4. Finding all six elements reveals a continue button. The player advances manually.
5. Players can replay earlier shipments.

All elements go into **one collection**. Repeat discoveries show a small sparkle, as with hydrogen on the N route.

### 2.3 Redelivery

Automatically redeliver an item when an undiscovered element can no longer be reached. **Send one item when multiple elements share that source.**

| Undiscovered elements | Item delivered |
|---|---|
| H, O, Si | Glass of ice cubes |
| Na, Cl | Salt cube |
| Li | Camera battery |
| Ne | Indicator lamp |
| Ar | Light bulb |
| Other elements | The original source item |

---

## 3. Interaction rules

### 3.1 Rule priority

1. Use the **specific recipe** in section 4 or 5.
2. Otherwise, use the **item-type rule** in section 3.2.
3. If the item remains unchanged, show **visual feedback** and keep the item.

**→** indicates a transformation. **~** indicates visual feedback only.

### 3.2 Rules by item type | Combined proposal

| Type | Hand (click) | Knife | Blender | Blowtorch | Battery |
|---|---|---|---|---|---|
| Food (`makanan`, banana peel, cooked egg) | ~ Wobbles | → Fragments | → Pulp | → Ash | ~ Zap |
| Dry material (`kering`, paper, wood, rubber, plastic) | ~ Wobbles | → Fragments | → Fragments | → Ash | ~ Zap |
| Hard material (`keras`, glass, stone, eggshell) | ~ Clinks | ~ Knife bounces off | → Powder | ~ Heats and cools | ~ Zap |
| Metal (`logam`) | ~ Clinks | ~ Knife bounces off | → Fragments | ~ Glows and cools | ~ Small sparks |
| Component item (`komponen`, can be opened) | → Parts | → Parts | → Fragments | ~ Exterior darkens | ~ Zap |
| Powder (`serbuk`) or residue in a beaker | ~ Shifts | ~ A line appears and fades | ~ Swirls | ~ Heats and cools | ~ Grains vibrate |
| Liquid (`cairan`, water, melt, pulp) | ~ Ripples | ~ Splits and rejoins | ~ Returns to table | Water → evaporates. Pulp → ash. Melt ~ bubbles | ~ Small bubbles |
| Gas (`gas`) | ~ Spreads slightly | ~ Splits and rejoins | ~ Cannot enter | ~ Shifts from heat | ~ Small sparkle |
| Leftovers (`sisa`, ash and fragments) | ~ Shifts | ~ Shifts | ~ Swirls | ~ Smolders and goes out | ~ Small sparks |

- **Oversized items rejected by the Blender** include the disposable camera, camera body, balloon, intact soda can, and fertilizer sack.
- The Blender also rejects glasses containing ice or water to preserve access to H and O.
- **Use the Hand or Knife to open component items.** Blending those items produces fragments and destroys the elements inside, triggering a redelivery.
- Ash and fragments are terminal unless a specific recipe applies, as with painted can fragments.
- A beaker disappears when empty. The drinking glass from the ice cubes stays on the table as the source of Si.

#### Comparison with the teammate’s rules

The teammate’s table matched the prototype’s [trash_rules.json](Legacy/Data/trash_rules.json), with 18 tool rules and one mixing rule.

| Aspect | Teammate’s rules | Earlier document | Combined proposal |
|---|---|---|---|
| Item types | Five types plus trash and effects | 12 types | Eight types plus leftovers |
| Items without recipes | Unusable trash | Many results can be processed further | Pulp, powder, fragments, or ash, generally terminal |
| Source item removed | 11 of 18 tool rules | On transformation | On transformation |
| No feedback | Seven of 18 tool rules | Always gives visual feedback | Always gives visual feedback |
| Disappears without a result | Gas in the Blender and heated liquid | Never | Blender rejects gas. Evaporated water leaves the glass |
| Blowtorch or Battery on gas | Unspecified | Specified | Specified |
| Heating hard objects and metal | They burn up and disappear | Some melt or transform. The rest return to their original state | They glow. Glass and components stay available |
| Items that can be opened | No separate type | Blender releases parts | Hand or Knife opens them. Blender destroys them |
| Mixing without a recipe | Two items disappear into a dirty mixture | The items shift | Mixing removed |
| Hand | Absent | Hold to open | Click to open |

The proposal retains the prototype’s rule structure, adds dry materials, component items, and powder, and requires every disappearing item to produce a result.

### 3.3 Item-to-item interactions | Decided

**Remove item mixing and dirty mixtures.** Items that touch stop or shift without damage.

All 18 elements remain obtainable. The following recipes were replaced or retired.

| Retired interaction | Elements | Replacement |
|---|---|---|
| Salt and water | Cl | Molten salt + Battery |
| Glass powder and charcoal | Si | Melt the glass powder, then apply the battery |
| Eggshell and toothpaste | F | Melt the toothpaste, then apply the battery |
| Sparkler and match | Mg | Sparkler + Blowtorch |
| Soap powder and water | B | Heat the soap powder directly |
| Molten emerald and water | Be | Molten emerald + Battery |
| Fertilizer and water | N | Heat fertilizer, then apply the battery to its gas |
| Gas and a bubble toy | He, Ar | Apply the battery until the gas glows |
| Lithium and water | Li | Award the Li card when the lithium sheet appears |
| Sodium and water | Na | Award the Na card after cutting the sodium |
| Strike matches on striker paper | P | Matchstick + Blowtorch. Drop the striker-paper wear effect |

### 3.4 Element cards | Decided

- **Show the card when a result marked as an element appears.** A result can be an object, gas, or flame.
- Use the same card type for all 18 elements, including impure results. Omit the “Separated” and “Detected” labels.
- Queue simultaneous new cards and let the player dismiss them one at a time.
- **Optional:** Add a short note such as “This process is simplified” or “The real substance is a compound.”

---

## 4. Recipes by shipment

**Click** means using the Hand. The Knife can also perform every Click step.

### 4.1 Shipment 1 | Decided

| Element | Steps | Card trigger |
|---|---|---|
| **C** | Banana + Click → flesh + peel. Flesh or peel + Blowtorch → charcoal with the same shape. Charcoal + Blender → charcoal powder | Charcoal powder exits the Blender |
| **H and O** | Glass of ice cubes + Blowtorch → glass of water. Glass of water + Battery → hydrogen gas + oxygen gas + empty glass | Both gases appear |
| **Si** | Empty glass + Blender → glass powder. Glass powder + Blowtorch → molten glass. Molten glass + Battery → silicon granules + oxygen bubbles | Silicon granules appear |
| **Cl** | Salt cube + Blowtorch → molten salt. Molten salt + Battery → sodium granules + chlorine gas | Chlorine gas appears |
| **Na** | Continue the Cl route. Sodium granules + Knife → shiny sodium | Shiny sodium appears |

- Chlorine appears when the Battery acts on molten salt. Melting only changes the salt’s state.
- The Cl card appears first. The Na card appears after cutting the granules. To award both cards together, move the Na trigger to the granules.
- The salt is a **solid cube labeled GARAM** (“salt”). Heat shrinks the cube and produces a puddle directly on the table.
- H appears at the black clamp (−) and O at the red clamp (+). The game shows plain water and omits the electrolyte requirement.
- The bubbles from the molten glass represent oxygen. Award the O card if it is still undiscovered.

### 4.2 Shipment 2

| Element | Status | Steps | Card trigger |
|---|---|---|---|
| **S** | Decided | Egg + Blowtorch → cooked egg. Cooked egg + Click → peeled egg + shell. Peeled egg + Knife → egg white + yolk. Egg white + Blowtorch → charred egg white + rotten-egg gas | Gas appears |
| **P** | Decided | Matchbox + Click → sleeve + matches. Sleeve + Knife → striker paper + wrapper. Striker paper + Blender → red powder | Red powder exits the Blender |
| **Mg** | Proposed | Sparkler + Blowtorch → white sparks + spent wire | White sparks appear |
| **F** | Proposed | Toothpaste + Click → paste + empty tube. Paste + Blowtorch → dried paste. Dried paste + Blowtorch → molten paste. Molten paste + Battery → pale yellow gas | Gas appears |
| **Al** | Proposed | Soda can + Knife → two can pieces. Pieces + Blowtorch → unpainted pieces. Unpainted pieces + Blender → aluminum fragments | Aluminum fragments exit the Blender |
| **B** | Proposed | Laundry soap + Blender → soap powder. Soap powder + Blowtorch → white residue. White residue + Blowtorch → green flame | Green flame appears |

- The rotten-egg gas represents hydrogen sulfide (H₂S) and awards the S card.
- **Optional:** A raw egg route (fried egg or omelet), white smoke from heated red powder, and white sparks from aluminum.
- The soda can arrives empty, so the route needs no soda asset.

### 4.3 Shipment 3 | Proposed

**Shared opening step.** Disposable camera + Click → camera body + indicator lamp + camera battery. One opening supplies both the Li and Ne routes. The light bulb arrives separately for Ar.

| Element | Steps | Card trigger |
|---|---|---|
| **Li** | Camera battery + Click → battery casing + lithium sheet | Lithium sheet appears |
| **Ne** | Indicator lamp + Battery → orange glow | Lamp lights up |
| **Ar** | Light bulb + Click → glass + base and filament + bulb gas. Bulb gas + Battery → purple glow | Gas lights up |
| **He** | Balloon + Knife → balloon rubber + balloon gas. Balloon gas + Battery → orange-pink glow | Gas lights up |
| **N** | Fertilizer sack + Click → fertilizer granules + empty sack. Fertilizer granules + Blowtorch → pungent gas. Pungent gas + Battery → nitrogen gas + hydrogen gas | Nitrogen gas appears |
| **Be** | Emerald + Blender → emerald powder. Emerald powder + Blowtorch → green melt. Green melt + Battery → gray beryllium granules | Beryllium granules appear |

- **Optional:** A dark red flame from using the Blowtorch on the lithium sheet.
- The pungent gas also produces hydrogen. The game shows a small sparkle because H is collected in Shipment 1.

### 4.4 Comparison of 10 routes | Pending decision

**H** = Hand (Click), **K** = Knife, **B** = Blender, **T** = Blowtorch, **S** = Battery. The older routes describe fictional game interactions that were considered during design.

| Element | Teammate’s version | Earlier document | Combined proposal | Rationale |
|---|---|---|---|---|
| **Mg** | K → wire + gray coating, B → powder, match → white sparks | H → sparkler, T → white sparks | T → white sparks | Fastest to make and requires no mixing. Scraping and grinding the coating would be dangerous to imitate |
| **F** | T → dry paste, B → white powder, S → pale yellow gas | Heated eggshell + toothpaste | H → paste, T → dry paste, T → molten paste, S → gas | Keeps the teammate’s result. Melting first matches the salt route |
| **Al** | K → can + soda, T → unpainted surface, B → powder, T → white sparks | K → pieces, B → chips, T → aluminum | K → pieces, T → unpainted pieces, B → fragments | Follows the teammate’s route with the aluminum fragments as the card trigger. Sparks remain optional |
| **B** | B → powder, water → soapy water, T → residue, T → green flame | Powder + water, T → crystals, T → green flame | B → powder, T → residue, T → green flame | Retains the teammate’s route and drops the water step |
| **Li** | Phone battery: S → swollen battery, K → metal sheet, water → hiss, T → dark red flame | Coin cell: H → lithium, K → shiny lithium | Disposable camera battery: H → lithium sheet | Phone batteries generally lack lithium metal and the scene would be dangerous to imitate. The dark red flame remains optional |
| **Be** | B → powder, T → melt, S → granules + glassy residue | B → powder, T → melt, water → shards | B → powder, T → melt, S → granules | Drops the glassy residue, makes the result clearer, and reuses Si assets |
| **He** | K → gas, T → gas does not burn, soap bubbles → float | H → gas, S → glow | K → gas, S → glow | Uses the opening action from the teammate’s version and the glow from the earlier document |
| **Ne** | S → glow, K → gas, S → red-orange glow | H → indicator lamp, S → glow | H → indicator lamp, S → glow | The lit indicator is enough to represent neon |
| **Ar** | S → lit bulb, K → gas, soap bubbles → sink | H → bulb, H → gas, S → purple glow | H → bulb, H → gas, S → purple glow | Lighting the intact bulb remains available as feedback |
| **N** | B → powder, T → pungent gas, T → odorless gas + vapor, T → flame goes out | Fertilizer + water, S → nitrogen + hydrogen | H → granules, T → pungent gas, S → nitrogen + hydrogen | Combines the teammate’s gas result with the Battery. Heating the gas is an optional route |

Open the disposable camera once for the two routes that share it. **Most artwork can begin before the route decisions**, since the alternatives share assets. The disposable camera battery was already selected for Li.

---

## 5. Main item interactions

**Bold** marks outcomes that can still lead to the target element. Unlisted items follow section 3.2. The interactions for the ten elements in [section 4.4](#44-comparison-of-10-routes--pending-decision) remain proposed.

| Item | Hand | Knife | Blender | Blowtorch | Battery |
|---|---|---|---|---|---|
| Banana | **Flesh + peel** | **Flesh + peel** | Banana pulp | **Whole banana charcoal** | ~ Zap |
| Banana flesh or peel | ~ Wobbles | Fragments | Banana pulp | **Charcoal** | ~ Zap |
| Banana charcoal | ~ Light dust | ~ Knife bounces off | **Charcoal powder** | ~ Smolders and goes out | ~ Small sparks |
| Glass of ice cubes | ~ Ice clinks | ~ Wobbles | ~ Rejected | **Glass of water** | ~ Ice sparkles |
| Glass of water | ~ Ripples | ~ Ripples | ~ Rejected | **Empty glass** for Si | **Hydrogen + oxygen + empty glass** |
| Empty glass | ~ Clinks | ~ Knife bounces off | **Glass powder** | ~ Glows and cools | ~ Zap |
| Glass powder | ~ Shifts | ~ A line appears | ~ Swirls | **Molten glass** | ~ Grains vibrate |
| Molten glass | ~ Wobbles | ~ Splits and rejoins | ~ Returns to table | ~ Grows brighter | **Silicon granules + oxygen** |
| Salt cube | ~ Wobbles | ~ Knife bounces off | **Salt powder** | **Molten salt** | ~ Zap |
| Salt powder | ~ Shifts | ~ A line appears | ~ Swirls | **Molten salt in beaker** | ~ Grains vibrate |
| Molten salt | ~ Wobbles | ~ Splits and rejoins | ~ Returns to table | ~ Bubbles | **Sodium granules + chlorine gas** |
| Sodium granules | ~ Shifts | **Shiny sodium** | ~ Swirls | ~ Brief yellow flame | ~ Small sparks |
| Egg | ~ Wobbles | ~ Wobbles | Egg pulp | **Cooked egg** | ~ Zap |
| Cooked egg | **Peeled egg + shell** | **Peeled egg + shell** | Egg pulp | ~ Shell darkens | ~ Zap |
| Peeled egg | ~ Bounces | **Egg white + yolk** | Egg pulp | **Charred egg + rotten-egg gas** | ~ Zap |
| Egg white | ~ Bounces | Fragments | Egg pulp | **Charred egg white + rotten-egg gas** | ~ Zap |
| Matchbox | **Sleeve + matches** | **Sleeve + matches** | Fragments | ~ Edges darken | ~ Zap |
| Matchbox sleeve | ~ Wobbles | **Striker paper + wrapper** | Fragments | Ash | ~ Zap |
| Striker paper | ~ Wobbles | Fragments | **Red powder** | Ash | ~ Zap |
| Matchstick | ~ Shifts | Fragments | Fragments | Lights and turns to ash | ~ Zap |
| Sparkler | ~ Wobbles | ~ Wobbles | ~ Returns intact | **White sparks + spent wire** | ~ Zap |
| Toothpaste tube | **Paste + empty tube** | **Paste + empty tube** | Fragments | ~ Tube darkens | ~ Zap |
| Paste | ~ Wobbles | ~ Splits and rejoins | ~ Swirls | **Dried paste** | ~ Zap |
| Dried paste | ~ Wobbles | ~ Knife bounces off | **Toothpaste powder** | **Molten paste** | ~ Zap |
| Toothpaste powder | ~ Shifts | ~ A line appears | ~ Swirls | **Molten paste in beaker** | ~ Grains vibrate |
| Molten paste | ~ Wobbles | ~ Splits and rejoins | ~ Returns to table | ~ Bubbles | **Pale yellow gas** |
| Soda can | ~ Clinks | **Can pieces** | ~ Rejected | **Unpainted can** | ~ Small sparks |
| Unpainted can | ~ Clinks | **Unpainted pieces** | ~ Rejected | ~ Heats and cools | ~ Small sparks |
| Can pieces | ~ Clinks | ~ Knife bounces off | **Painted can fragments** | **Unpainted pieces** | ~ Small sparks |
| Unpainted pieces | ~ Clinks | ~ Knife bounces off | **Aluminum fragments** | ~ Heats and cools | ~ Small sparks |
| Painted can fragments | ~ Shifts | ~ Shifts | ~ Swirls | **Aluminum fragments** | ~ Small sparks |
| Laundry soap | ~ Small suds | **Soap fragments** | **Soap powder** | ~ Briefly shines | ~ Zap |
| Soap fragments | ~ Shifts | ~ Shifts | **Soap powder** | ~ Briefly shines | ~ Zap |
| Soap powder | ~ Shifts | ~ A line appears | ~ Swirls | **White residue** | ~ Grains vibrate |
| White residue | ~ Shifts | ~ A line appears | ~ Swirls | **Green flame** | ~ Zap |
| Disposable camera | **Body + indicator lamp + battery** | **Body + indicator lamp + battery** | ~ Rejected | ~ Exterior darkens | ~ Flash fires briefly |
| Camera body | ~ Clinks | ~ Knife bounces off | ~ Rejected | ~ Heats and cools | ~ Zap |
| Camera battery | **Casing + lithium sheet** | **Casing + lithium sheet** | Fragments | ~ Exterior darkens | ~ Small sparks |
| Indicator lamp | ~ Clinks | ~ Knife bounces off | Fragments | ~ Glass heats and cools | **Orange glow** |
| Light bulb | **Glass + base and filament + bulb gas** | **Glass + base and filament + bulb gas** | Fragments | ~ Glass heats and cools | ~ Lights briefly |
| Bulb gas | ~ Spreads slightly | ~ Splits and rejoins | ~ Cannot enter | ~ Moves | **Purple glow** |
| Balloon | ~ Bounces | **Balloon rubber + balloon gas** | ~ Rejected | **Balloon rubber + balloon gas** | ~ Dust sticks |
| Balloon gas | ~ Spreads slightly | ~ Splits and rejoins | ~ Cannot enter | ~ Fails to ignite | **Orange-pink glow** |
| Fertilizer sack | **Fertilizer granules + empty sack** | **Fertilizer granules + empty sack** | ~ Rejected | ~ Sack darkens | ~ Zap |
| Fertilizer granules | ~ Shifts | ~ A line appears | **Fertilizer powder** | **Pungent gas** | ~ Grains vibrate |
| Fertilizer powder | ~ Shifts | ~ A line appears | ~ Swirls | **Pungent gas** | ~ Grains vibrate |
| Pungent gas | ~ Spreads slightly | ~ Splits and rejoins | ~ Cannot enter | **Nitrogen gas + water vapor** | **Nitrogen gas + hydrogen gas** |
| Emerald | ~ Sparkles | ~ Knife bounces off | **Emerald powder** | ~ Glows and cools | ~ Green sparkle |
| Emerald powder | ~ Shifts | ~ A line appears | ~ Swirls | **Green melt** | ~ Grains vibrate |
| Green melt | ~ Wobbles | ~ Splits and rejoins | ~ Returns to table | ~ Bubbles | **Beryllium granules** |

Items that have awarded their cards stay on the table and give visual feedback only. Examples include charcoal powder and shiny sodium. Terminal gases dissipate on their own (see [section 7.8](#78-gas)).

---

## 6. Tools

### 6.1 Controls | Decided

The on-screen tool buttons **place tools on the table**. The Hand has no button.

| Action | Result |
|---|---|
| Click a tool button | The tool appears on the table |
| Click a tool on the table | The tool highlights and becomes active |
| Double-click a tool on the table | The tool leaves the table and returns to its button |
| Keep all tools deselected | The Hand is active |
| Click an item with the Hand | An item that can be opened opens immediately |
| Click and drag | The item moves |
| Click an item with the Knife or Battery | The tool acts on the item |
| Hold the mouse button with the Blowtorch | The item heats up |
| Drag an item into the Blender and press its button | The Blender processes the item |

**Proposed details**

- Click an empty area of the table to deselect the tool and return to the Hand. A tool stays active after use.
- Distinguish clicks from drags by mouse movement. Treat movement under about 8 pixels as a click.
- Detect double-clicks on the **tool on the table** so clicking its button twice cannot immediately dismiss it.

### 6.2 Hand | Decided

- The Hand is the **default state** and is active whenever the player has no other tool selected.
- Open an item with **one click**. The Knife can also open items.
- Items that can be opened move slightly when hovered.
- Represent the Hand with a cursor icon.

### 6.3 Knife | Decided

1. Anchor the Knife at the handle. It follows the cursor and tilts slightly as it moves.
2. On click, rotate the sprite about 12° over roughly 0.2 seconds.
3. Draw a white line and **swap the item sprite when the line is brightest**.
4. Move the pieces apart slightly, then stop them.

When opening an item with the Knife, draw the line along the seam.

### 6.4 Blender | Decided

| Stage | Visual |
|---|---|
| 1. An item approaches | The lid opens. Oversized items return to the table. |
| 2. The player drops the item | The item shrinks slightly and slots between `wadah_belakang` and `wadah_depan`. The lid closes. |
| 3. The player presses the button | The two blade frames alternate and the Blender shakes for about 1.6 seconds. |
| 4. Midway through the blend | The item becomes pulp, powder, or fragments. |
| 5. The blend finishes | **The resulting item comes out.** Show a card if the result is marked as an element. |

| Output | Sources | Appearance |
|---|---|---|
| Pulp | Food | In a small beaker |
| Powder | Charcoal, glass, salt, emerald, soap, fertilizer, dried paste, and striker paper | In a small beaker |
| Fragments | Metal, paper, rubber, plastic, and component items | One group of 10 pieces |

- The Blender processes one item at a time.
- While inside the Blender, parent the item to its Sorting Group so that it appears between the two jar layers.
- See [section 3.2](#32-rules-by-item-type--combined-proposal) for rejected items.

### 6.5 Blowtorch | Decided

**Build Blowtorch effects with scripts, shaders, and particles.** When an item changes shape completely, swap the sprite while the effect covers it.

| Reaction | Items | Implementation |
|---|---|---|
| Charring | Banana, egg | Darken the original sprite and add a char pattern |
| Glowing | Glass, stone, metal | Tint the item, display the `cahaya` glow sprite, then fade both |
| Paint removal | Soda can | Fade the paint layers until the metal shows |
| Melting on the table | Salt cube, dried paste | Shrink the item and grow a puddle |
| Melting in a beaker | Glass, emerald, salt, and toothpaste powders | Replace the powder fill with a liquid fill |
| Melting or evaporating | Ice cubes, water | Adjust ice size and water position |
| Burning | Matches, sparkler, paper | Show fire or spark particles and shrink or replace the item |
| Popping | Balloon | Grow it slightly, hide it, then reveal the rubber |

- Flip the Blowtorch sprite horizontally as needed to aim the flame at the item.
- The player holds the mouse button for 1–2 seconds. Keep progress on release.
- Stop heating when a stage finishes. Require the player to release the button before continuing to the next stage.

### 6.6 Battery | Proposed appearance

Use a large, toy-like rectangular battery with a **red clamp (+)** and **black clamp (−)**. On click, the clamps automatically attach to the item. Draw the wires and zap with a Line Renderer.

| Item | Red clamp (+) | Black clamp (−) |
|---|---|---|
| Water | Oxygen | Hydrogen |
| Molten salt | Chlorine | Sodium |
| Molten glass | Oxygen | Silicon |
| Molten paste | Pale yellow gas | Small foam bubbles |
| Green melt | Small bubbles | Beryllium |

- The molten paste and green melt use the same simplified visual pattern.
- For pungent gas, show the zap between the clamps and release nitrogen and hydrogen from the same cloud.
- **Melt salt, glass, paste, and emerald before the Battery can separate them.** Solids show only the zap.
- Limit flashes covering a large area to three per second.

---

## 7. Technical design

The numbers in this section are **starting targets** to test in a WebGL build.

### 7.1 Scene and sprite sorting

Keep the existing scene, camera, 3D colliders, and drag system. Replace the 3D models with Sprite Renderers.

```text
pisang                ItemView, rotation (0, 0, 0)
├─ Bayangan           X rotation 38°, Sorting Layer Bayangan
├─ Gambar             X rotation 38°, Sorting Layer Barang, Sorting Group, 3D Box Collider
│  └─ all item layers
└─ Nama               X rotation 38°, Sorting Layer Label
```

- **Rotate the children.** Items spawn with zero root rotation ([TableManager.cs](Legacy/Scripts/TableManager.cs#L26)).
- Set the **Sorting Layers** from back to front to `Meja`, `Bayangan`, `Barang`, `Alat`, `Efek`, and `Label`.
- A **Sorting Group** keeps the layers of one item together. Give items the same Order in Layer so front items cover those behind them. Raise an item’s order while it is being dragged.
- Put the Blender on `Barang` because it sits on the table. Move the Knife, Blowtorch, and clamps to `Alat` while in use.
- Fit the Box Collider to the visible part of the item.
- Place the `meja` background at (0, 0, 0), rotated 38° around X, with a Center pivot. The drag system uses a plane calculated in code, so the old table and mat meshes can be removed.

### 7.2 Dragging items | Decided

- Let the player move items anywhere on the table. Keep them attached to the surface, with no throwing, bouncing, or falling.
- On drag start, preserve the cursor-to-item offset so the item does not jump to the cursor.
- Set velocity to zero on release and keep the item at its current position.
- Clamp items to the table edges. Account for sprite height at the back edge so the status panel does not cover items.
- Give each item one `ItemView` and one simple collider. Omit dynamic Rigidbodies.

### 7.3 Fragment groups

Treat fragments as **one logical item with 10 pieces**. Rotate and flip three sprites to make the pieces.

- **While dragging:** Give each piece a slightly different delay as it follows its target position. Implement the spring motion in code.
- **On exiting the Blender:** Spread the pieces out over about 0.3 seconds and leave them still. Use scripted movement.

### 7.4 Powders, pulps, and liquids | Decided

Use **small beakers** for powder and pulp. Animate liquid visuals without fluid simulation.

| Form | Implementation |
|---|---|
| Powder, pulp, or liquid in a beaker | `beker_belakang` → fill → `beker_depan`. Tint the fill in code |
| Molten glass and green melt | `isi_cairan` with the `cahaya` sprite |
| Water in a glass | `air` and `permukaan_air` within a Sprite Mask (see [section 7.5](#75-melting-ice)) |
| Melt on the table | Grow `genangan` from scale 0 |

Use **white to light gray** source sprites for anything tinted in code. `SpriteRenderer.color` multiplies the original colors, including highlights. Put highlights on a separate layer when they need to stay white.

Solids melt on the table. Powders melt within their beakers. Melts stay liquid indefinitely.

### 7.5 Melting ice

**Layer order:** `gelas_belakang` → `air` → `permukaan_air` → `es` (three instances) → `gelas_depan`.

- Make `mask_gelas` match the glass interior. Set Mask Interaction to **Visible Inside Mask** on `air`, `permukaan_air`, and `es`. Put the mask in the same Sorting Group so it affects only these layers.
- Keep the glass sides nearly straight so `permukaan_air` stays the right width as it rises.
- Store melt progress as `cair` from 0 to 1. Increase it under heat and retain it on release.
- Shrink the cubes in sequence. The first shrinks over 0–0.7, the second over 0.15–0.85, and the third over 0.3–1.
- Raise `air` and `permukaan_air` together. Keep remaining ice cubes at the surface.
- At the end, switch to `segelas_air` with the same glass position and water height.
- When using the Battery, lower the water until empty, then switch to `gelas_kosong`.
- Reserve Sprite Mask for this glass because Sprite Mask is incompatible with SRP Batcher. If it causes WebGL problems, clip the water sprite to its height with a shader.

### 7.6 Heat effects

Use one **Sprite Unlit** Shader Graph for heated items.

| Property | Purpose |
|---|---|
| `_Char` (0–1) | Darkens colors and adds a char pattern |
| `_Heat` (0–1) | Adds a red-to-orange tint. Use the `cahaya` sprite for the glow |

- Use the original sprites for charcoal and other burnt items. Banana flesh charcoal uses `daging_pisang` with `_Char = 1`.
- Generate the char pattern with a noise node. Recheck it after adding the Sprite Atlas because the sprite UVs may change.
- Fade the alpha of `cat_atas` and `cat_bawah` to remove paint from the soda can.
- Make aluminum shiny and avoid a bright red glow.
- Create a material instance only for heated items and dispose of it when removing the item. `MaterialPropertyBlock` makes objects incompatible with the SRP Batcher.
- **Optional:** Spread charring outward from the point of contact with the flame.

**Test the shader in the Gameplay scene first.** The URP source checked for this plan gave Sprite Unlit Shader Graph a `UniversalForward` pass, suggesting compatibility with the project renderer. The check used the `master` branch. Compatibility with Unity 6000.3 still needed testing.

### 7.7 The banana and other items that open

1. Enlarge the item slightly for about 0.1 seconds.
2. Swap the sprite under a small effect.
3. Spawn the resulting parts at the original position and move them slightly outward.

- **Banana:** Replace `pisang_utuh` with `kulit_terbuka` and `daging_pisang`. See [section 7.11](#711-animating-vector-artwork) for two optional in-between frames.
- **Can:** Draw `kaleng_bawah` with its complete rim and interior. The intact can’s `kaleng_atas` hides those details.
- Before opening, all layers make up one item. After opening, each result becomes its own item.
- Have the team draw every piece as a separate sprite. Avoid cutting sprites at runtime.

### 7.8 Gas

Use a **Billboard** Particle System with `gas_1` and `gas_2` sprites for free-floating gases.

| Gas type | Examples | Behavior |
|---|---|---|
| **Terminal output** | H, O, Cl, rotten-egg gas, F, N | Gas appears, the card displays, and the gas dissipates after about 3 seconds |
| **Can be processed** | Balloon gas, bulb gas, pungent gas | Persists as an item with a collider and can be dragged |

- Start with 10–15 particles per gas and check performance.
- Make the gas **fade and shrink** using Color over Lifetime and Size over Lifetime.
- Keep the stylized clouds clearly defined and use at most two colors.
- Use greenish yellow for Cl and pale yellow for F. H, O, N, He, Ar, rotten-egg gas, and pungent gas are colorless in real life. The game colors identify them visually.
- After using the Battery on He or Ar, show the gas glowing, display its card, then remove the gas.

### 7.9 Transition sequence

1. Briefly lock input for the item being processed.
2. Play the tool motion and effect.
3. Swap the sprite while the effect covers it.
4. Spawn the results, move them slightly, and let them settle.
5. If a result is marked as an element, queue its card.

Keep other items draggable during a transition.

### 7.10 Initial performance targets

At the time of this plan, the project had yet to be built for WebGL. Test with **30 items on the table** while running gas and fire effects.

| Metric | Target |
|---|---|
| Download | Under 15 MB |
| Browser-tab memory | Under 250 MB |
| Frame rate | Stable 60 FPS on a laptop with integrated graphics |
| Gas | About 60 particles across the screen |
| Large transparent sprites | Minimize overlap |

**Proposed settings**

WebGL uses **Mobile** quality. Select Mobile in the Editor when testing, as the Editor used **PC** quality at the time.

| Setting | Original value | Proposed value |
|---|---|---|
| HDR, shadows, and Additional Lights in [Mobile_RPAsset](Assets/Settings/Mobile_RPAsset.asset#L26) | Enabled | Disable after replacing the 3D placeholders |
| [Render Scale](Assets/Settings/Mobile_RPAsset.asset#L29) | 0.8 | 1 for sharper outlines |
| `devicePixelRatio` in the [web template](Assets/WebGLTemplates/UraiResponsive/index.html#L22) | Uncapped | 1 for lower cost or 1.5 for a sharper image |
| Music | Pending | Compressed In Memory |
| Short sound effects | Pending | Decompress On Load, mono |

### 7.11 Animating vector artwork

Author the artwork as vectors, then **animate the exported PNGs through code in Unity**. Prefer the first two approaches.

| Method | Examples | Vector artwork to prepare |
|---|---|---|
| **1. Move parts** | Knife, Blender lid, trigger, ice, water, puddle | Separate layer and PNG for each moving part |
| **2. Swap sprites** | Egg peeling, box opening, balloon popping | Before-and-after sprites |
| **3. Use multiple frames** | Blender blade. Optional for banana, box, fire, egg, and balloon | One PNG per frame |

Use Particle Systems for fire and gas, and a shader for charring.

**Adding in-between frames for the banana**

1. Duplicate the `pisang_utuh` frame or artboard. Keep the canvas and banana base position identical.
2. Name the copy `pisang_buka_1`. Move the shape’s points to open the peel slightly and draw the flesh that starts to show.
3. Duplicate it to make `pisang_buka_2`, opening the peel farther. You can ghost the previous frame as a reference. Hide the reference before exporting.
4. Match the position of `kulit_terbuka` and `daging_pisang` to the last frame.
5. In Unity, show each extra frame for about 0.08 seconds. The sequence goes `pisang_utuh` → `pisang_buka_1` → `pisang_buka_2` → `kulit_terbuka` + `daging_pisang`.

**Optional:** In Inkscape, use Extensions → Generate from Path → Interpolate or Interpolate Between Paths, depending on the version. Convert both objects to paths first, then clean up the interpolated result. Similar shapes generally give cleaner results.

**Animation rules**

- **Draw hidden parts** that may be exposed in motion, such as the jar rim under the Blender lid.
- Put rotating parts inside an empty GameObject at the hinge.
- Swap the Blender blade frames about every 0.05 seconds.
- For a bounce, scale the sprite by about **5–10%** briefly, because the outline scales with it. Ice and puddles can change more. Judge the puddle outline at its final size.
- Create another frame for changes to a vector path’s shape after export.
- Use Figma animation as a motion preview. PNG exports carry still images.
- Use sprite animation without rigging or bones.

---

## 8. Asset production rules

### 8.1 Visual style

Use **simple, rounded, semi-realistic** forms. Each item should be identifiable by its silhouette.

| Aspect | Rule | Status |
|---|---|---|
| Item colors | One base color, one shadow color, and one highlight | Proposed |
| Outline | `#2F3A40`, **6 px** thick in the final PNG and about 3 px at 1080p | Proposed |
| Lighting | From the **upper left**, with shadows cast toward the lower right | Proposed |
| Artwork | **Draw all sprites as vectors** and export them to PNG | Decided |
| Cozy feel | Rounded corners, slightly asymmetrical forms, and warm colors | Proposed |
| Soft light and shadow | Transparent gradients in the vector editor | Proposed |
| Fire and gas | Simple vector shapes with clearly defined edges | Proposed |

**Color palette**

| Use | Color | Status |
|---|---|---|
| Text | `#2F3A40` | Used in the prototype |
| Panels | `#F4F6F5`, `#FFFFFF` | Used in the prototype |
| Lines | `#C7D8D3` | Used in the prototype |
| Mint and cutting mat | `#CFE8DF` | Used in the prototype |
| Table | `#E8DCC8` | Used in the prototype |
| Cardboard boxes | `#C8A27A` | Used in the prototype |
| Butter yellow | `#F3D58A` | Proposed warm accent |
| Terracotta | `#D98B6A` | Proposed warm accent |

### 8.2 Perspective | Decided

Use an **angled top-down (¾) view** that shows both top and front faces. All artwork matches the fixed **38°** game camera.

Perspective reference showing size ratios, basic shapes, correct and incorrect examples, lighting direction, and layer order (archived path: `Referensi_Perspektif/panduan_perspektif.png`)

| Item dimension or feature | Projected size |
|---|---|
| Left-to-right width | 100% |
| Depth, including the top face, base, and table surface | **62%** |
| Height on the front face | **79%** |
| Circle on the table or top face, such as a glass rim | Ellipse with a height of 62% of its width |
| Circle on the front face, such as the Blender button | Ellipse with a height of 79% of its width |
| Sphere | Remains round |
| Cylinder lying left to right | Keeps 100% of its thickness and straight ends |
| 45° line on the table | Projects to 32° at 83% of its length |

A salt cube 128 px wide has a 128 × 101 px front face and a 128 × 79 px top face. Its total height is 180 px.

- **Face items toward the player.** The left and right faces of a box are hidden.
- **Keep parallel lines parallel.** Items remain the same scale at the front and back of the table.
- Use the same horizontal ellipse ratio across each object, such as the rim, water surface, and base of a glass.
- Draw objects lying flat at the same angle, including the banana and matchsticks.
- Compress front-facing text vertically to 79%, as with GARAM.
- The game can rotate or flip the Knife and Blowtorch in code while held.

**Reference files** in `Referensi_Perspektif/`

| Use | SVG template | 2× PNG fallback |
|---|---|---|
| View samples of the perspective and basic shapes | — | `Referensi_Perspektif/panduan_perspektif.png` (reference only) |
| Small items | `Referensi_Perspektif/kanvas_256.svg` | `Referensi_Perspektif/kanvas_256_2x.png` |
| Medium and large items and tools | `Referensi_Perspektif/kanvas_512.svg` | `Referensi_Perspektif/kanvas_512_2x.png` |
| Table background with UI space and proposed item placements | `Referensi_Perspektif/kanvas_meja.svg` | `Referensi_Perspektif/kanvas_meja_2x.png` |

**Using a template**

1. Open the SVG for the item size. Put it on top and lock the layer. If the editor cannot open SVGs, use the fallback PNG at 50% scale.
2. Place the **bottom of the item on the black line** near the bottom edge of the canvas.
3. For a round object, choose an ellipse of a suitable width for the base. Use the same ellipse proportions for the rim and liquid surface.
4. For boxes, follow the blue lines that show how a square on the table appears through the game camera.
5. Hide the template before export.

The reference was produced **from AI-generated code** and contains only geometric shapes and guide lines.

- **Ask the organizers whether they allow AI-generated guides before using the files.** The team can draw guides from the projection ratios above if needed.
- Keep the sample shapes out of final artwork.
- Store guide files outside `Assets/` to keep them out of the game.

### 8.3 Source files and export

- Use one source file per item family. See the list in [section 9.1](#91-sprite-inventory).
- Give all layers of one item the **same uncropped canvas dimensions** so they align in Unity.
- Export one transparent PNG per layer at **1×**. Export the **full canvas**. In Figma, export the frame. In Inkscape, use the Page area.
- Save colors and outlines as shared styles or swatches so artists use the same settings.
- Keep outlines at **6 px** when resizing an object in the vector editor.
- Keep vector sources outside `Assets/`. Import only PNGs into Unity.
- Keep SVGs out of Unity. The SVG Sprite Renderer workflow requires the separate Vector Graphics package, which was in preview and absent from the project at the time of the plan.
- Keep the base item scale in Unity to preserve the outline thickness. Scaling for animation is allowed.
- Use lowercase names with underscores (`_`), as in `daging_pisang`.
- Create artwork without AI features such as text-to-vector and generative fill.

### 8.4 Dimensions and pivots

| Type | Longest side in PNG | Canvas | Size at 1080p |
|---|---|---|---|
| Small | 120–180 px | 256 × 256 | 64–95 px |
| Medium | 200–260 px | 512 × 512 | 106–138 px |
| Large items and tools | 320–440 px | 512 × 512 | 169–233 px |
| Table background | Full canvas | 2400 × 1080 | Center 1920 × 1080 visible on a 16:9 screen |

- **Pixels Per Unit:** 200 for all items, tools, and effects. Use **105.88** for the background (1080 px divided by the 10.2-unit camera height).
- **Bottom pivot:** Items, Blender, Battery, and cardboard box. Use the same pivot for all layers of an item.
- **Center pivot:** Background, shadows, and effects.
- **Custom pivot:** Knife and Blowtorch at the handle. Clamps at the wire attachment. The Blowtorch body and trigger share the same pivot.
- Put rotating parts, such as the Blender lid, inside an empty GameObject at the hinge.
- Rows are only about **108 px** apart on screen. Place large items at the back so tall sprites do not obscure the rows behind them.

### 8.5 Layers and opened forms

- **Intact and opened forms usually need separate sprites** because opening exposes the interior. Examples include bananas, eggs, matchboxes, cameras, and cardboard boxes. The can can be assembled from two pieces.
- Layer **glass objects** in back → contents → front order.
- Use diffuse highlights for **sprites that rotate or flip**, such as eggshell, egg white, sodium, and fragments. This keeps their apparent lighting consistent.
- Draw hidden parts that can come into view during animation (see [section 7.11](#711-animating-vector-artwork)).
- Use one `bayangan` sprite for each item’s table shadow. Keep the item and its shadow on separate sprites.

### 8.6 Unity import settings

Install the **2D Sprite** package to open Sprite Editor. The package was absent when this plan was written.

| Setting | Value |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Sprite Mode | Single |
| Pixels Per Unit and pivot | See [section 8.4](#84-dimensions-and-pivots) |
| Mesh Type | Tight |
| Generate Mipmap and Read/Write | Off |
| Compression | DXT5 for desktop browsers. Disable only where compression makes outlines muddy |
| Sprite Atlas | One for tools, shared outputs, boxes, and effects. One for each shipment. Keep the background separate |

### 8.7 Folders

```text
Assets/
├─ Art/
│  ├─ Sprites/    PNGs
│  ├─ Atlas/      Sprite Atlases
│  ├─ Materials/
│  └─ VFX/
└─ Prefabs/
   └─ Final/      final prefabs
Referensi_Perspektif/    artwork guides, outside Assets
Sumber_Vektor/           original vectors outside Assets if stored locally instead of Figma
```

Save final prefabs in `Assets/Prefabs/Final/` and assign them in `ItemVisualLibrary`. Running `Tools → Urai → Build Project` overwrites same-name prefabs directly under `Assets/Prefabs/`.

### 8.8 Asset acceptance checklist

- [ ] The team created the asset without AI.
- [ ] The angle matches the template and shows the front and top.
- [ ] All horizontal ellipses have a height of 62% of their width.
- [ ] Lighting direction, 6 px outline, and dimensions follow the specification.
- [ ] Hidden parts that can become visible in motion are drawn.
- [ ] The template is hidden. The background is transparent except for `meja`.
- [ ] Name, canvas, and pivot are correct.
- [ ] Swapping the original and result sprites causes no position jump.
- [ ] The item is easy to recognize at 1080p.

---

## 9. Asset inventory

### 9.1 Sprite inventory

The plan calls for **83 sprites in 23 source files**. Each name in the Sprites column corresponds to one PNG. Optional routes are additional.

| Group | Files | Sprites |
|---|---:|---:|
| Shipment 1 | 3 | 11 |
| Shipment 2 | 6 | 21 |
| Shipment 3 | 5 | 14 |
| Shared results | 2 | 13 |
| Tools | 4 | 13 |
| Table and box | 2 | 3 |
| Effects | 1 | 8 |
| **Total** | **23** | **83** |

**Shipment 1 requires 48 sprites**, including all shared results, tools, table, box, and effects. Shipment 2 adds 21 sprites and Shipment 3 adds 14.

**Items**

| Shipment | Source file | Elements | Sprites | Canvas | Count |
|---:|---|---|---|---|---:|
| 1 | `gelas` | H, O, Si | `gelas_belakang`, `gelas_depan`, `es`, `air`, `permukaan_air`, `mask_gelas` | 512 | 6 |
| 1 | `pisang` | C | `pisang_utuh`, `daging_pisang`, `kulit_terbuka` | 512 | 3 |
| 1 | `garam` | Na, Cl | `kubus_garam`, `natrium_terpotong` | 256 | 2 |
| 2 | `telur` | S | `telur_utuh`, `telur_kupas`, `cangkang`, `putih_telur`, `kuning_telur` | 256 | 5 |
| 2 | `korek` | P | `kotak_korek`, `bungkus_korek`, `batang_korek`, `kertas_gosok`, `kertas_bungkus` | 256 | 5 |
| 2 | `kembang_api` | Mg | `kawat`, `lapisan_kembang_api` | 512 | 2 |
| 2 | `pasta_gigi` | F | `tube_isi`, `tube_kosong`, `tutup_tube`, `pasta` | 512, or 256 for `pasta` | 4 |
| 2 | `kaleng` | Al | `kaleng_atas`, `kaleng_bawah`, `cat_atas`, `cat_bawah` | 512 | 4 |
| 2 | `sabun` | B | `sabun_batang` | 256 | 1 |
| 3 | `kamera` | Li, Ne | `kamera_utuh`, `rangka_kamera`, `lampu_indikator`, `baterai_kamera`, `cangkang_baterai`, `lembaran_litium` | 512 for `kamera_utuh` and `rangka_kamera`, 256 for others | 6 |
| 3 | `bohlam` | Ar | `kaca_bohlam`, `dudukan_filamen` | 256 | 2 |
| 3 | `balon` | He | `balon`, `tali_pemberat`, `karet_balon` | 512 | 3 |
| 3 | `pupuk` | N | `karung_tertutup`, `karung_kosong` | 512 | 2 |
| 3 | `zamrud` | Be | `batu_zamrud` | 256 | 1 |

**Shared results, tools, table, and effects**

| Source file | Sprites | Canvas | Count |
|---|---|---|---:|
| `beker` | `beker_belakang`, `beker_depan`, `isi_serbuk`, `isi_bubur`, `isi_cairan`, `kerak` | 256 | 6 |
| `hasil` | `abu`, `genangan`, `butiran`, `fragmen_1`, `fragmen_2`, `fragmen_3`, `bayangan` | 256 | 7 |
| `pisau` | `pisau` | 512 | 1 |
| `blender` | `badan_blender`, `wadah_belakang`, `wadah_depan`, `tutup_blender`, `tombol_blender`, `mata_pisau_1`, `mata_pisau_2` | 512 | 7 |
| `blowtorch` | `badan_blowtorch`, `pelatuk` | 512 | 2 |
| `baterai_setrum` | `badan_baterai`, `capit_merah`, `capit_hitam` | 512 | 3 |
| `kardus` | `kardus_tertutup`, `kardus_terbuka` | 512 | 2 |
| `meja` | `meja` | 2400 × 1080 | 1 |
| `efek` | `gas_1`, `gas_2`, `gelembung`, `api`, `percikan`, `cahaya`, `garis_irisan`, `kilau` | 256 | 8 |

- **Draw in white to light gray for tinting in code:** All beaker fills, `genangan`, `butiran`, all fragments, and all effects. Draw `kerak` white.
- **Reuse sprites:** Three instances of `es`, six of `batang_korek`, five of `butiran`, and ten fragments from three sprites. Flip `cangkang`, `putih_telur`, and `natrium_terpotong` to make the other piece.
- **Reuse existing art for** cooked egg, charcoal, other charred parts, molten glass, and color variations.

**Additional frames | Optional**

| Priority | Animation | Additional sprites | Count |
|---:|---|---|---:|
| 1 | Banana opening | `pisang_buka_1`, `pisang_buka_2` | 2 |
| 2 | Box opening | `kardus_buka_1`, `kardus_buka_2` | 2 |
| 3 | Blowtorch flame | `api_2`, `api_3`, `api_4` | 3 |
| 4 | Egg cracking | `telur_pecah_1`, `telur_pecah_2` | 2 |
| 5 | Balloon popping | `balon_meletus_1`, `balon_meletus_2` | 2 |

All optional frames bring the total to **94 sprites**. Start with the first three animations, which add seven.

The [Blender asset workbook](Daftar_Aset_Blender.xlsx) is for the [3D edition](DESIGN_SYSTEM.md). Use the inventories above for this edition.

### 9.2 Effects, UI, and audio

Create artwork, icons, and audio without AI. Draw UI artwork as vectors. UI artwork is additional to the 83 sprites above.

**Unity effects**

- [ ] Slice line
- [ ] Zap and clamp wires using a Line Renderer without sprites
- [ ] Fire, sparks, steam, and bubbles
- [ ] Several gas colors
- [ ] Green (B), orange (Ne), purple (Ar), and orange-pink (He) glows
- [ ] Sparkles for new and repeat discoveries

**UI**

- [ ] Element cards and collection for 18 elements
- [ ] Three shipment choices and a continue button
- [ ] Four tool buttons, highlights, and Hand cursor icon

**Audio**

- [ ] Knife, Blender, Blowtorch, and zap sounds
- [ ] Box, item opening, item placement, and element card sounds
- [ ] One relaxed music track

### 9.3 Production order

1. **Style test:** Draw `pisang_utuh` and all glass layers with the template. Verify the angle and outline through the game camera, then use these two items as art references.
2. **Shipment 1 prototype:** Produce a glass of ice cubes, banana, beaker, and all four tools to support C, H, and O.
3. Try the prototype in a WebGL build and compare results with the [performance targets](#710-initial-performance-targets).
4. Add the salt cube and the Na, Cl, and Si routes. **This makes Shipment 1 playable.**
5. Create Shipment 2, then Shipment 3.
6. Add optional features if time permits.

---

## 10. Fact-checking

**Accurate** means the main concept is sound. **Simplified** means the game omits real requirements or steps. The explanations can inform short notes on the cards.

| Elements | Assessment | Explanation | Sources |
|---|---|---|---|
| C | Accurate | Charcoal is rich in carbon and also contains other substances. | [1] |
| H, O | Simplified | Water electrolysis yields H₂ at the cathode (−) and O₂ at the anode (+). It usually requires an electrolyte. | [2] |
| Na, Cl | Simplified | Passing an electric current through **molten NaCl** separates Na and Cl₂. Melting changes the state of the salt. The sodium is still liquid at this temperature. | [3], [4] |
| Si | Simplified | Lunar rock melt electrolysis research describes oxygen and products that are primarily iron and silicon. Another experiment found silicon **difficult to reduce**. Ordinary drinking glass was outside both studies. | [5], [6] |
| S | Simplified | Rotten-egg gas is H₂S, a sulfur-containing compound. | [7], [8] |
| P | Simplified | The striker surface contains red phosphorus along with other materials. The powder is a mixture. | [9] |
| Mg | Simplified | Wire sparklers use a coating with a metal fuel, an oxidizer, and a binder. The metal varies. | [10], [11] |
| F | Simplified | Fluorine is a pale yellow gas. Moissan’s production method used electrolysis of KHF₂ in anhydrous HF. The toothpaste route is fictional. | [12] |
| Al | Simplified | Cans use aluminum alloys, so the fragments contain other elements. | [13] |
| B | Simplified | Boron can produce a green flame, which a yellow sodium flame can mask. Laundry soap formulations vary in boron content. | [14], [15] |
| Be | Simplified | Emerald contains beryllium. Industrial methods use other compounds, including electrolysis of BeCl₂. The molten emerald route is fictional. | [16], [17] |
| Li | Simplified | Lithium-ion batteries generally lack metallic lithium. Primary lithium batteries such as Li/MnO₂ use lithium metal as the anode. Disposable cameras generally use alkaline batteries. The game treats the camera battery as a lithium battery. | [18], [19] |
| He, Ar | Simplified | The glow colors appear in low-pressure gases at high voltage. Ordinary incandescent bulbs can contain a mixture of Ar and N₂. | [20], [21] |
| Ne | Simplified | A neon indicator glows orange and needs much higher voltage than an ordinary battery supplies. | [22] |
| N | Simplified | Heating urea produces ammonia and isocyanic acid. An electrical spark can break ammonia down into N₂ and H₂. The game omits other products from heating urea. | [23], [24] |

**Original checks**

- Sources [4], [5], [6], [10], [12], [17], and [18] were opened. The review of [5] and [6] covered their abstracts.
- Other sources were checked through search summaries.
- The pages for [23] and [24] failed to open, so the N route relied on search summaries. The alternate N route, which represents ammonia combustion as yielding nitrogen and water vapor, was checked through search summaries as well.

**Claims with no supporting source in the archive**

- F₂ from molten toothpaste, B from bar soap, and Be from applying electricity to molten emerald.
- Silicon from melting and applying electricity to **ordinary drinking glass**.
- Disposable cameras using lithium batteries.

Have a chemistry teacher or lecturer review the **F, B, Be, and Si** routes before using the game for instruction.

### Sources

1. [Britannica: Charcoal](https://www.britannica.com/science/charcoal)
2. [Wikipedia: Electrolysis of water](https://en.wikipedia.org/wiki/Electrolysis_of_water)
3. [Wikipedia: Downs cell](https://en.wikipedia.org/wiki/Downs_cell)
4. [Chemguide: Electrolysis of molten compounds](https://chemguide.co.uk/14to16/electrolysis/melts.html)
5. [MIT and NASA: Electrolysis of molten lunar rock](https://ntrs.nasa.gov/api/citations/20110008535/downloads/20110008535.pdf)
6. [NASA: Molten silicate electrolysis (Keller)](https://ntrs.nasa.gov/citations/19930017490)
7. [University of Nebraska-Lincoln: Green rings around egg yolks](https://food.unl.edu/how-avoid-green-ring-hard-boiled-egg-yolks/)
8. [NIOSH: Hydrogen sulfide](https://www.cdc.gov/niosh/npg/npgd0337.html)
9. [Britannica: Match](https://www.britannica.com/science/match-tinder)
10. [Wikipedia: Sparkler](https://en.wikipedia.org/wiki/Sparkler)
11. [Compound Interest: The Chemistry of Sparklers](https://www.compoundchem.com/2014/11/04/sparklers/)
12. [RSC Education: Fluorine](https://edu.rsc.org/elements/fluorine/2020008.article)
13. [Taylor & Francis: Aluminium-magnesium alloys](https://taylorandfrancis.com/knowledge/Engineering_and_technology/Chemical_engineering/Aluminium-magnesium_alloys)
14. [Wikipedia: Flame test](https://en.wikipedia.org/wiki/Flame_test)
15. [EU Regulation No. 109/2012](https://www.legislation.gov.uk/eur/2012/109/introduction/data.html)
16. [US EPA: Beryllium](https://archive.epa.gov/epawaste/nonhaz/industrial/special/web/pdf/id4-ber.pdf)
17. [US Patent US2041131A: Beryllium electrolysis](https://patents.google.com/patent/US2041131)
18. [Wikipedia: Lithium metal battery](https://en.wikipedia.org/wiki/Lithium_metal_battery)
19. [Energizer: Lithium Coin Application Manual](https://data.energizer.com/pdfs/lithiumcoin_appman.pdf)
20. [LibreTexts: Gas Discharge Tubes](https://chem.libretexts.org/Ancillary_Materials/Demos_Techniques_and_Experiments/Lecture_Demonstrations/Additional_Demos/Gas_Discharge_Tubes)
21. [Lamptech: Gases in incandescent bulbs](https://lamptech.co.uk/Documents/IN%20Gases.htm)
22. [Wikipedia: Neon lamp](https://en.wikipedia.org/wiki/Neon_lamp)
23. [RSC: Thermal decomposition of urea](https://pubs.rsc.org/en/content/articlehtml/2019/cp/c9cp01529a)
24. [Caltech thesis (Welge, 1936): Ammonia decomposition by electrical sparks](https://thesis.library.caltech.edu/16845/1/Welge_HJ_1936.pdf)

**Technical and safety references**

The original review opened the references marked **Consulted** and checked the others through search summaries. The build-size and memory figures in the references come from Unity 6.0 user tests. The [section 7.10 targets](#710-initial-performance-targets) are estimates for this edition.

- [Unity: 2D renderer sorting](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/sprite/sort-sprites/2d-renderer-sorting) **(Consulted)**
- [Unity: Sorting Group and sprite order](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/sprite/sort-sprites/sort-sprites) **(Consulted)**
- [Unity: Sprite Mask](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/sprite/mask/hide-reveal-parts-sprite-mask) **(Consulted)**. The page requires a Depth/Stencil Buffer in 2D Renderer. The project uses Universal Renderer, so test Sprite Mask there.
- [URP source: Shader Graph Sprite Unlit](https://raw.githubusercontent.com/Unity-Technologies/Graphics/master/Packages/com.unity.render-pipelines.universal/Editor/2D/ShaderGraph/Targets/UniversalSpriteUnlitSubTarget.cs) **(Consulted on the `master` branch)**
- [Unity: Audio on the web](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/develop/audio) **(Consulted)**
- [Unity 6 web build sizes](https://gist.github.com/aras-p/740c2d4f9977ce92b7de72b1394dd365) **(Consulted)**
- [Unity 6 web build memory](https://discussions.unity.com/t/web-build-memory-consumption-on-unity-6/1613334) **(Consulted)**
- [Unity: Sprite import settings](https://docs.unity3d.com/6000.0/Documentation/Manual/texture-type-sprite.html)
- [Unity: Vector Graphics package for SVG](https://docs.unity3d.com/Packages/com.unity.vectorgraphics@3.0/manual/index.html)
- [Inkscape: Interpolate](https://inkscape-manuals.readthedocs.io/en/1.3/extensions.html) and [alternate menu names](https://inkscape.org/forums/questions/interpolate-extension-missing)
- [Figma forum: Animation export](https://forum.figma.com/suggest-a-feature-11/video-gif-export-for-animated-frames-57090)
- [Unity: Sprite Atlas](https://docs.unity.com/en-us/engine/6000.5/manual/unity2d/sprite/atlas/atlas-introduction)
- [Unity: Web texture compression](https://docs.unity3d.com/Manual/webgl-texture-compression.html)
- [Unity: SRP Batcher incompatibility](https://docs.unity3d.com/Manual/SRPBatcher-Incompatible.html)
- [W3C: Three flashes or below threshold](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)
- [Honor: Swollen phone batteries](https://www.honor.com/uk/blog/phone-battery-swelling-up/)

---

## 11. Content safety

**Explosions and accidents are optional.** If included, make the consequences of dangerous actions clear.

| Allowed | Avoid |
|---|---|
| Dangerous action → cartoon explosion → brief “Do not imitate” message | Awarding element cards for dangerous actions |
| Redeliver damaged items without a penalty | Showing quantities, voltages, or real-world instructions |

**An element card rewards the action that earned it.** Awarding cards for damaging a phone battery or grinding a sparkler would reward behavior the game is meant to discourage. Keep those earlier Mg and Li routes out of the main game.

- On first launch, display “Fictional scenes. Do not imitate.”
- Omit scenes where people inhale gas or eat the results of experiments.
- Use fictional brands.

---

## 12. Planned code changes

These notes describe the prototype snapshot that informed the 2D plan. See [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md) for the active 3D design.

| Area | Prototype behavior | Planned change |
|---|---|---|
| [DragController.cs](Legacy/Scripts/DragController.cs#L39) | Dropping an item on another mixes them immediately | Remove interactions between items |
| [DragController.cs](Legacy/Scripts/DragController.cs#L40) | Dropping on an empty spot returns the item to its original position | Keep the item in its last position |
| [DragController.cs](Legacy/Scripts/DragController.cs#L24) | Using a tool once deselects it | Keep the tool active until the player deselects it |
| [HintSystem.cs](Legacy/Scripts/HintSystem.cs#L36) | Every action calls `ResetTimer()`, which also deselects the tool. It checks all routes [every frame](Legacy/Scripts/HintSystem.cs#L45) | Skip `Configure()` in [LevelFlow.cs](Legacy/Scripts/LevelFlow.cs#L38) and hide the hint panel and “?” button created by [UraiSceneFactory.cs](Legacy/Editor/UraiSceneFactory.cs#L313) |
| [RecipeBook.cs](Legacy/Scripts/RecipeBook.cs#L46) | Combining items without a recipe creates a dirty mixture | Remove mixing, including `combineWithoutRecipe` and item-to-item recipes |
| [trash_rules.json](Legacy/Data/trash_rules.json) | Five item types, including rules that remove items without producing a result | Use the combined rules in section 3.2 |
| [ToolBar.cs](Legacy/Scripts/ToolBar.cs#L40) | Buttons select equipment immediately | Place tools on the table from the buttons. Add selection highlights, double-click dismissal, and default to the Hand |
| [BoxSpawner.cs](Legacy/Scripts/BoxSpawner.cs#L42) | Counts sources per element, so missing H, O, and Si can produce three glasses | Redeliver one source item for elements that share it |
| [LevelFlow.cs](Legacy/Scripts/LevelFlow.cs#L27) | Checks elements when an item appears, matching the card trigger | Provide element data for gases and flames |
| [ElementCardPopup.cs](Legacy/Scripts/ElementCardPopup.cs#L10) | Each new card overwrites the previous one and closes after three seconds | Add a queue and a close button |
| [ElementTracker.cs](Legacy/Scripts/ElementTracker.cs#L23), [SaveSystem.cs](Legacy/Scripts/SaveSystem.cs#L10) | Record and save elements per level | Save all elements to one collection |
| [InteractionResolver.cs](Legacy/Scripts/InteractionResolver.cs#L18) | Replaces items immediately | Add transitions |
| [ItemView.cs](Legacy/Scripts/ItemView.cs#L10) | Supports one `Renderer` and [changes the material color](Legacy/Scripts/ItemView.cs#L46) for flashes | Support multiple `SpriteRenderer` components. Update `SpriteRenderer.color` on every layer and restore each layer’s original color |
| [Reachability.cs](Legacy/Scripts/Reachability.cs#L43) | Checks registered routes only. An item can be counted separately for several elements | Register alternate routes and account for shared sources |
| `level1.json` | Uses prototype routes and items such as lemon, sugar, and leaf | Replace with Shipment 1 data |
| UI and scenes | Label the four selections as levels | Show three shipments |

**2D-specific changes**

| Area | Prototype behavior | Planned change |
|---|---|---|
| [UraiSetup.cs](Legacy/Editor/UraiSetup.cs#L20) | Build Project regenerates every scene | Install the background and 2D setup through `World()` in [UraiSceneFactory.cs](Legacy/Editor/UraiSceneFactory.cs#L147) so the menu preserves them |
| [UraiSceneFactory.cs](Legacy/Editor/UraiSceneFactory.cs#L155) | Creates lights, a table, and a 3D cutting mat | Replace the table and mat with the `meja` background. Remove lighting after replacing the 3D placeholders |
| [TableManager.cs](Legacy/Scripts/TableManager.cs#L26) | Spawns items with zero rotation | Keep spawn rotation and rotate the `Gambar`, `Bayangan`, and `Nama` prefab children 38° |
| [TableManager.cs](Legacy/Scripts/TableManager.cs#L75) | The status panel can cover large items in the last two rows. Count-based positions can overlap other items | **Proposed:** Move the starting z from −1.5 to **−4.2**. Find open spaces and place large items in the rear row |
| [DragController.cs](Legacy/Scripts/DragController.cs#L34) | Snaps items to the cursor | Store the initial cursor-to-item offset so sprites with bottom pivots do not jump |
| [LogicTests.cs](Legacy/Tests/LogicTests.cs#L54) | Keeps the camera at 36–40° with size 5–5.2 | Keep **38°** and size **5.1**. An angle change requires new sprites and guides. A size change requires recalculating the background Pixels Per Unit and updating `kanvas_meja` |
| `Packages/manifest.json` | Missing the 2D Sprite package | Install it through Package Manager |
| Sorting Layer | Not configured | Add the layers in [section 7.1](#71-scene-and-sprite-sorting) |
| WebGL settings | Not tuned for 2D | See [section 7.10](#710-initial-performance-targets) |

Apply data changes to prefabs and `LogicTests.cs` as well.

---

## 13. Open decisions

The following table records the decisions and recommendations from the 2D plan.

| # | Decision | Recommendation |
|---:|---|---|
| 1 | Approve the contents of Shipments 2 and 3? | Yes. Each shipment keeps six elements. |
| 2 | Which routes should the ten elements in section 4.4 use? | Use the combined proposal. |
| 3 | Which battery should provide Li? | **Decided:** The disposable camera battery. |
| 4 | Adopt the combined item-type rules in section 3.2? | Yes. They follow the teammate’s rule structure. |
| 5 | Should the Na card appear when the granules come out or after the player cuts them? | After cutting, as specified in the recipe. |
| 6 | How should players clear ash, fragments, and other leftovers? | Add a button to remove terminal ash and fragments, which can accumulate on the table. |
| 7 | Approve the Battery design? | Yes. Use a large rectangular battery with red and black clamps. |
| 8 | What should the final title be? | Choose **Back to Atoms** or **Urai**, then use it consistently. |
| 9 | Build the [3D edition](DESIGN_SYSTEM.md) or the 2D vector edition? | Choose 2D vector if an artist is comfortable with the pen tool, or 3D if the team is much more comfortable with Blender. Decide before producing assets beyond test artwork. The active project subsequently chose 3D. |
| 10 | Do the organizers allow the AI-generated perspective guides? | Ask before using the files. The team can draw guides manually from the [section 8.2 ratios](#82-perspective--decided) if needed. |
