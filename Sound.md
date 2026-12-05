# Back to Atoms audio

This checklist follows the [UI, effects, and audio specification](DESIGN_SYSTEM.md#92-effects-ui-and-audio). The initial priority is **one background music loop and Shipment 1 sound effects**. Keep the music relaxed and leave room for item, tool, and card sounds.

Unity loads 15 WAV clips from `Assets/Audio/`. ☑ means the action has a clip, which may be shared. ☐ means a dedicated sound is still open. The final section covers listening tests.

| Group | Wired clips |
| --- | --- |
| Music | `music`, one loop shared across scenes |
| Item movement and actions | `whoosh`, `soft`, `clink`, `open`, `pop` |
| Tools and reactions | `knife`, `blender`, `torch`, `battery`, `sizzle`, `bubble` |
| UI and progress | `click`, `chime`, `discovered` |

The project synthesizes audio with [generate_audio.py](Tools/generate_audio.py) and [generate_sfx.py](Tools/generate_sfx.py). See [CREDITS.md](CREDITS.md) for sources.

## Background music

| Use | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Menu, collection, and gameplay | Warm acoustic instrumental with soft guitar, piano, or marimba | ☑ | Use one continuous loop with no vocals, gaps, or volume peaks that mask sound effects. Continue playback across screens. |

The current build plays the generator's `music.wav`. These alternatives were considered earlier.

| Candidate | Use | Notes |
| --- | --- | --- |
| [Easy Lemon by Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1200076) | First gameplay candidate | Guitar and marimba at 82 BPM. Try it alongside the banana route. |
| [Dream Culture by Kevin MacLeod](https://remote.incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1300046) | Calmer menu or collection alternative | Piano and percussion at 70 BPM. |
| [Pleasant Porridge by Kevin MacLeod](https://wwww.incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN2100004) | Livelier workbench alternative | Café feel. Check whether the drums mask small item sounds. |

## Shipment 1 sound effects

### Delivery box and items

| Action | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Box arrives | Soft thud on the workbench | ☑ | Time it to contact. Reuse it for redelivery and keep the sound gentle. |
| Box opens | Cardboard scrape and flap release | ☑ | Sync with the lid. Add tape only when visible in the animation. |
| Soft item placed | Gentle tap | ☐ | `soft.wav` covers several item actions. A dedicated drop sound is still open. |
| Hard item placed | Short glass or hard-object clink | ☐ | Give it a distinct sound. Reuse for the empty glass and beakers. |
| Banana peels with the hand | Soft, slightly wet peel tear | ☑ | This uses the shared `open.wav` clip. Check whether it reads as peeling. |

### Tools

| Action | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Knife cuts | Short slice and tap | ☑ | Sync with the pieces splitting or the model swap. Start with one base clip. |
| Blender runs | Motor spins up, levels out, then slows | ☑ | Match the roughly 1.6-second animation. Ignore repeat presses while the motor runs. |
| Blowtorch ignites | Small ignition click | ☐ | Play once when heating starts. |
| Blowtorch heats | Soft flame hiss loop | ☑ | Loop `torch.wav` while the flame is on. Use `sizzle.wav` for a separate reaction. |
| Battery zaps | Short, soft buzz | ☑ | Sync with the zap. A zap with no reaction can make this sound on its own. |

### Reactions, UI, and progress

| Action | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Ice melts or water moves | Light ice rattle or short ripple | ☐ | Make it distinct from the torch hiss. Prioritize the transition from ice to water. |
| Bubbles or gas appear | Small bubbles and a soft puff | ☑ | Play once per reaction, including when H and O appear together. |
| Powder exits the blender | Dry, short puff | ☐ | Play it when the output appears, separately from the motor. Reuse it for charcoal and glass powder. |
| UI button pressed | Small, neutral click | ☑ | Use one clip across Start Game, shipment selection, settings, and card dismissal. |
| A new element card opens | Two- or three-note rising chime | ☑ | Use one theme for all elements. Play it when each card appears. |
| Shipment complete | Short jingle based on the discovery theme | ☑ | Play at the completion screen, after the final card chime. |

## Additional sounds after the core set

| Action | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Item rejected or action has no result | Muted tap | ☐ | Use for blender rejection or neutral responses. Keep it gentle. |
| An element is rediscovered | One sparkle note, quieter than the chime | ☑ | Accompany the sparkle without suggesting a new card. |
| Blender lid closes and output lands | Plastic click and soft tap | ☐ | Sync with the lid and landing. Reuse the item tap if it fits. |
| Battery clip attaches | Small metallic click | ☑ | Play before the zap when clips visibly connect. |
| Room ambience | Soft room tone | ☐ | Use only if the workbench feels too quiet between actions. Keep it below the music. |

## Additional sounds for Shipments 2 and 3

Use the active routes and reuse Shipment 1 tool, gas, and card sounds.

| Action | Sound | Wired | Requirement |
| --- | --- | :---: | --- |
| Shipment 2 · Peel the egg | Light shell crack | ☐ | Play as the first shell piece comes off. |
| Shipment 2 · Open the matchbox | Small cardboard scrape | ☐ | Accent the opening motion and distinguish it from the heavier delivery box. |
| Shipment 2 · Squeeze the toothpaste | Short squish | ☐ | Sync with the paste coming out of the tube. |
| Shipment 2 · Cut the can or eject fragments | Light metallic rattle | ☐ | Layer with the knife or play it on its own when fragments appear. |
| Shipment 2 · Sparks or flame appear | Soft crackle | ☐ | Start with the visual effect and keep it subtle. |
| Shipment 3 · Open the camera, bulb, or component | Small plastic or metal clip click | ☐ | Sync with separation. Reuse for casings. |
| Shipment 3 · Release gas from the balloon | Short air hiss | ☐ | Play when cut. Use the soft `pop` only for a visible burst. |
| Shipment 3 · Fertilizer granules spill | Dry granular rustle | ☐ | Play when the bag opens or its contents spill. |
| Shipment 3 · Gas or lamp lights up | Short, soft hum | ☐ | Sync with the glow and leave room for the card chime. |

## Sources and playtest

| Topic | Notes |
| --- | --- |
| Team recordings | Start with cardboard, banana peel, glass, water, and workbench taps. The project rules prohibit AI-generated audio. |
| Third-party assets | Check the jam rules and license. Record the title, author, source, license, and edits such as loop trimming. [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) was a UI click candidate. |
| First sound check | Play the banana route with music enabled. Check that peeling, heating, blender output, and the Carbon card sound distinct. Listen for the loop seam and release the mouse button to check the blowtorch hiss stops. |

- Replay with Carbon already collected and listen for the brief rediscovery sparkle.
- Check that the blender motor stops at the end of the cycle and music continues across scene changes.
- Repeat in WebGL to check playback after the first interaction, volume balance, and the loop seam. Clip presence and code call sites have been checked. Manual listening remains open.

