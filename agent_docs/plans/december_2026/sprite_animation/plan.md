---
status: Done
---

# GOAL
Fully animate the main character.

# Context
- a sprite sheet is available at `src\Content\hero.png`. It contains 16 frames in a 4x4 grid
- first row: idle
- second row: walk
- third row: jump
- fourth row: attack

# Scope
- implement only the "Idle" animation. 
- no need to code animation selection, simply loop Idle regardless of what the player is doing.
- use a constant frame duration

# Diagnostics
- let the user press Right Alt+H to toggle "hitbox view"
    - this show's the player's hitbox as a semitransparent rectangle and their location as a yellow dot

# Model
- A sprite sheet needs the following data, which is stored in a json file with the same name as the image
- Rectangles are stored in X,Y,Width,Height format
- For each frame, calculate the following properties:
    - region: Which section of the image contains this cell. Values are relative to 0,0 being in the top left
    - hitbox: which section of the region represents the player's hitbox. Values are relative to the region, with 0,0 being in the top left
    - origin: which location on the image matches the player sprite's location in the game


Example Format:
```
{
    "idle": 
    [
        [
            {
                "region": "0,0,0,0",
                "hitbox": "0,0,0,0",
                "origin": "0,0"
            },
            {
                "region": "0,0,0,0",
                "hitbox": "0,0,0,0",
                "origin": "0,0"
            }
        ]
    ]
}
```
# Research
- `hero.png` is 1024x1536: a 4x4 grid of 256x384 cells. The art is upscaled pixel art with roughly 8x8 source pixels per art pixel, so one cell is 32x48 art pixels.
- `Player` is 12x24 world pixels and its `Position` is the **top-left of the hitbox**. At one world pixel per art pixel (1/8 scale) that hitbox is 96x192 source pixels.
- `hero.json` was filled in by measuring the sheet (alpha >= 128 bounding boxes, boot colours in the bottom strip):
  - `region` is the grid cell (`col*256,row*384,256,384`).
  - `hitbox` is 96x192, bottom edge on the frame's lowest opaque pixel (the feet), x = 83 (the idle boots span 86..175, centre ~131). The same x is used for every frame; the grid keeps the body in one column.
  - `origin` is relative to the region like `hitbox`, and is the same point in every frame: the bottom-middle of the frame (see Review Fixes).
  - All four rows are filled (idle, walk, jump, attack); only idle is used. Walk/jump/attack hitboxes are best-effort (attack frame 3 lunges and its sword bleeds into the next cell).
  - The example format nests each animation's frames in an extra array (`"idle": [[...]]`). The outer array is kept as given and treated as variants; only variant 0 is used.
- Scale is derived, not hard-coded: world size = source size x (player hitbox size / frame hitbox size), which is 1/8 for this sheet.
- Content lives in `src/Content`, outside both projects. The web build embeds it (like levels); Core tests link `hero.json` into their output (like `ShippedLevelTests`).
- raylib on the web has no file system for our content, so the texture is loaded from the embedded bytes with `LoadImageFromMemory`, after `InitWindow`.
- `StepSimulation` already has four dependencies; camera follow and animation are both "what the player sees after this step", so they are grouped into `UpdateView`.

# Implementation Plan
Core
- `Models/Spatial/PixelRect`, `PixelPoint`: immutable integer rectangle/point.
- `Models/Animation/SpriteFrame` (region, hitbox, origin), `SpriteSheet` (animations by name), `PlayerSprite` (sheet, current frame, steps on frame, `FrameSteps` constant, plays `idle`).
- `Commands/Animation/ParseSpriteSheet`: JSON text -> `SpriteSheet`.
- `Commands/Animation/AdvancePlayerAnimation`: one fixed step of the looping idle animation, constant frame duration.
- `Commands/Animation/PlaceSpriteFrame`: where a frame's region lands in the world for a body (scaled so the frame hitbox matches the body).
- `Commands/View/UpdateView`: `FollowPlayerWithCamera` then `AdvancePlayerAnimation`; replaces the camera call in `StepSimulation`.

Web
- Embed `hero.json`/`hero.png`; `OpenEmbeddedResource` shared by `LoadLevel` and `LoadPlayerSprite`.
- `LoadPlayerSprite`: embedded `hero.json` -> `PlayerSprite.Sheet` (no raylib). `LoadSpriteTextures`: `hero.png` -> `SpriteTextures.Hero` (after `InitWindow`).
- `DrawPlayerSprite` replaces the player's placeholder rectangle. `DrawHitboxView` draws the semi-transparent hitbox and a yellow dot at `Position` when `DiagnosticsState.ShowHitboxes`.
- `ToggleHitboxViewFromKeys`: Right Alt + H toggles `ShowHitboxes`; run from `ReadKeyboardInput`.

# Testing Plan
- `ParseSpriteSheetTests`: a JSON string with two animations yields the parsed region/hitbox/origin values per frame; a malformed rectangle throws `FormatException`.
- `ShippedSpriteSheetTests`: the linked `hero.json` has four idle frames, each region on the 256x384 grid, each hitbox inside its region and scaling to the player's 12x24 at the same factor on both axes, origin = hitbox top-left.
- `AdvancePlayerAnimationTests`: frame index after N steps (holds for `FrameSteps - 1`, advances on `FrameSteps`, wraps to 0 after the last frame); no sheet -> nothing happens.
- `PlaceSpriteFrameTests`: a hero idle frame at player position (100, 50) lands at (90, 28, 32, 48); a 2x frame scales by 1/2.
- `StepSimulationTests`: with a sheet loaded, `FrameSteps` simulation steps advance the player's frame (proves `UpdateView` is wired).
- Web `ToggleHitboxViewFromKeysTests`: Right Alt + H toggles on and off; H alone, Left Alt + H, and Right Alt alone do nothing.
- Web `LoadPlayerSpriteTests`: after `Execute`, the player sprite has the four idle frames from the embedded JSON.
- Web `BeaconWebRegistrationTests`: resolves the new classes `Program.Main` asks for.
- raylib drawing calls (`DrawPlayerSprite`, `DrawHitboxView`, `LoadSpriteTextures`) are thin shells over `PlaceSpriteFrame` and the player's rectangle; they are checked by hand in the browser.

# Verification Plan
- `dotnet test Beacon.slnx` green; `dotnet publish src/Beacon.Web -c Release` links.
- User serves the build: the hero idles in place of the white rectangle, feet on the ground, and Right Alt + H shows the hitbox and the yellow dot.

# Review Fixes
- Right Alt + H did nothing in the browser: Emscripten's GLFW reports both Alt keys as `LeftAlt`. `ToggleHitboxViewFromKeys` now accepts either Alt (`RightAltReportedAsLeftAltAlsoToggles`).
- The origin is a fixed point shared by every frame: the bottom-middle of the frame (`128,384`, user decision). Making it the player's position, with the collision box derived from the frame's hitbox, is split out to `plans/december_2026/sprite_origin_collision/plan.md`. Until then `PlaceSpriteFrame` places frames by their hitbox and nothing reads the origin.
- The sheet is now `src/Content/hero.pixels.png` (user request): the same art at true pixel size, 128x192, 32x48 cells, drawn 1:1. `hero.json` was re-measured: regions `col*32,row*48,32,48`, hitboxes 12x24 at x = 10 with the bottom on each frame's feet (idle `10,22,12,24`), origins `16,48`. The Research notes above describe the original 8x `hero.png`, which is no longer embedded.
- `hero.json` was renamed `hero.pixels.json` to match its image, as the Model section requires (user request).
- The origin is now used (user request): `Player.Position` is the origin and the collision box hangs from it. Done here instead of in the separate plan; see `plans/december_2026/sprite_origin_collision/plan.md` for the decisions.
