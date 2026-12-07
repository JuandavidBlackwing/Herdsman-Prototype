# Art style: cozy farm pixel art

Warm, hand-crafted pixel art with the cozy feel of farming games like Stardew Valley: soft sunlight,
saturated but gentle colours, chunky readable shapes and small living details. Take the mood only. Don't
copy or trace another game's sprites, characters, UI or palette; every asset here is original.

The 30-second timer is framed as **one day on the farm**: the light moves from morning to sunset as time
runs out, and the end window reads like the end of a day.

## Grid and rendering

| Setting | Value | Why |
|---|---|---|
| Tile size | 16 × 16 px | Classic farm-game scale, easy to read on phones |
| Pixels Per Unit | 16 | 1 tile = 1 world unit |
| Reference resolution | 480 × 270 | Scales ×4 to 1920 × 1080 with whole pixels |
| Camera | URP **Pixel Perfect Camera**, reference 480 × 270, PPU 16 | No shimmering or uneven pixels |
| Sprite import | Point filter, no compression, no mip maps | Keeps pixels crisp |
| Sorting | Sort by Y (transparency sort axis `0, 1, 0`), sprite pivot at the feet | Characters pass in front of and behind each other correctly |

Never scale sprites by non-integer amounts or rotate them; animate with frames instead.

## Perspective and light

- **Top-down three-quarter view**: you see the tops of things and their fronts, like a farm seen from
  a low hill.
- **Light from the top left.** Lit edges on the top left, shade on the bottom right.
- **Shadows**: a flat oval under every character and object, one solid colour (`#3B4A2C` on grass), no
  soft gradients.
- **Shading**: 2–3 tones per material. Shift hue instead of only darkening: shadows go cooler and
  slightly purple, highlights warmer and slightly yellow.

## Palette: Meadow 32

A limited, original palette. Use only these colours (plus transparency) so the whole game feels unified.
Load it in Aseprite from [meadow32.gpl](meadow32.gpl).

| Group | Colours | Use |
|---|---|---|
| Outline and darks | `#2B1D1A` `#3B4A2C` | Outlines (never pure black), ground shadows |
| Grass | `#2F5A2E` `#3F7A34` `#5E9E3C` `#8CC152` `#C4E26B` | Field, bushes, leaves, from shade to sunlit tips |
| Earth | `#5A3A28` `#7E5233` `#A8743F` `#D2A46A` | Paths, dirt, pen floor |
| Wood | `#6B4226` `#94603A` `#C08552` | Fences, posts, signs, UI frames |
| Hay and gold | `#B8862B` `#E3B341` `#F5D976` | Hay bales, sun, score and coin highlights |
| Warm accents | `#C4553A` `#E07A4F` `#A13D3D` | Hero's scarf, barn red, flowers, warnings |
| Cattle | `#F2EADF` `#C9B8A6` `#8C5A3C` `#4E342B` `#E8A3A0` | Coats, spots, noses |
| Sky and water | `#3E6E8E` `#6FA6C9` `#B4E0F0` | Water trough, sky tint, UI accents |
| Cream and UI | `#FBF3DC` `#E6D3AE` | Parchment, text panels, highlights (shade with the cattle `#C9B8A6`) |
| Dusk | `#5B4A7A` `#E89A6B` | End-of-day light and shadows |

## Characters

**The herdsman** (hero): 16 × 32 px, chibi proportions (big head, about 2 heads tall). Straw hat, cream
shirt, brown overalls, red scarf so he stands out against the grass at a glance.

**Cattle**: cows about 24 × 18 px, rounder and softer than the hero, with 3 coat variants (cream with
brown spots, brown, dark with a white face) so the herd doesn't look copy-pasted.

**Readability first**: at 1× zoom the hero must be findable in under a second, and an idle cow must look
different from a following one (a following cow walks; an idle one grazes).

## Animation

| Sprite | Animation | Frames | Speed |
|---|---|---|---|
| Hero | Idle, 4 directions | 2 | 4 fps |
| Hero | Walk, 4 directions | 4 | 8 fps |
| Cow | Idle grazing (head down, tail flick) | 4 | 4 fps |
| Cow | Walk, left/right (flip for the other side) | 4 | 8 fps |
| Cow | Joins the group: small hop and a `!` bubble | 3 | 12 fps |

## Environment

- **Field**: grass tiles with 3–4 variants plus sparse details (tufts, small flowers, pebbles) so it
  never looks tiled.
- **Pen**: wooden fence of posts and rails with an open gate facing the field, a hay bale and a water
  trough inside. It must read as "bring them here" from anywhere on the screen.
- **Border**: trees, bushes and a fence line frame the field and mark where the hero can't go.
- **Day light**: the URP 2D global light goes from soft morning yellow, through neutral midday, to
  golden then dusky orange (`#E89A6B`) in the last seconds.

## Feedback and juice

- A dust puff under the hero's feet while walking.
- A tap marker where the player clicked: a small pulsing ring that fades.
- `!` bubble and hop when a cow joins; a short "full" cue (cows shake their heads) when the group is full.
- Delivery: cows hop into the pen and vanish with a sparkle, and `+1` numbers float up per animal.
- The last 5 seconds: the clock pulses and the light turns to dusk.

## UI

- Wooden frames (`#6B4226`, `#94603A`) around parchment panels (`#FBF3DC`), drawn on the same pixel
  grid and scaled by whole numbers with the game.
- A pixel font with an open licence (for example from the OFL catalogue), one size for body, ×2 for
  titles. No anti-aliased system fonts.
- HUD: score with a small hay or coin icon, the group as `3 / 5` cow icons, and the day clock (a sun
  moving along an arc or a clock face).
- End window: "Day's over", the score, and a "New day" button that restarts the level.

## Asset pipeline

- Author in **Aseprite** and keep the `.aseprite` files in the project; the installed Aseprite importer
  turns layers and tags into sprites and animation clips.
- One file per character or object; animation names come from Aseprite tags (`idle_down`, `walk_left`...).
- Folders: `Assets/Art/Characters`, `Assets/Art/Environment`, `Assets/Art/UI`, `Assets/Art/Fonts`.
- Placeholder art is fine while systems are built: coloured rectangles in palette colours with the right
  sizes and pivots, so real art drops in without code changes.
