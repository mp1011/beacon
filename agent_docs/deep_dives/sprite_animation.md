# Sprite Animation

## Sprite sheet data
- A sheet is an image plus a JSON file of the same name (`src/Content/hero.png` + `hero.json`). `src/Content` sits outside both projects: `Beacon.Web` embeds both files by logical name, and `Beacon.Core.Tests` links the JSON into its output.
- JSON shape: `{ "<animation>": [ [ frame, ... ] ] }`. The outer array per animation is a list of variants (meaning not decided yet); only variant 0 is read.
- Each frame, in **source image pixels**: `region` `"X,Y,W,H"` relative to the image; `hitbox` `"X,Y,W,H"` and `origin` `"X,Y"` relative to the region. The origin is the point drawn at the actor's `Position`, which for the player is the hitbox's top-left, so `origin` equals the hitbox's X,Y.
- `ParseSpriteSheet` (Core) reads it; a rectangle or point with the wrong count or a non-number throws `FormatException`.

## Scale
- Nothing hard-codes the scale. `PlaceSpriteFrame` scales a frame so its hitbox is the body's `Width`x`Height`, per axis, and rounds the origin offset and region size to whole world pixels.
- `hero.png` is upscaled pixel art at ~8 source pixels per art pixel (1024x1536, a 4x4 grid of 256x384 cells). Its hitboxes are 96x192, so it draws at 1/8: 32x48 world pixels per cell. `ShippedSpriteSheetTests` requires every hero hitbox to be a whole multiple of the player's 12x24, equal on both axes, so the art is never stretched.
- The texture is point filtered; at 1/8 it samples one source pixel per world pixel.

## How hero.json was measured
- Opaque = alpha >= 128 (the background has faint alpha-1 noise). Each hitbox's bottom is the frame's lowest opaque row (the feet); x = 83 for every frame (idle boots span 86..175). Rerun the measurement if the sheet changes; overlay the boxes on the image to check.
- Only idle is verified by eye in game. Walk, jump and attack are filled in but unused; the attack row's sword spills into the next cell.

## Animation
- `PlayerSprite` (Core Model) holds the sheet, the frame index and steps on that frame. It always plays `idle`.
- `AdvancePlayerAnimation` runs once per fixed step from `UpdateView`, after the camera; each frame shows for `PlayerSprite.FrameSteps` (10 steps, 1/6 s), then wraps. With no sheet loaded it does nothing, so Core tests need no sheet.
- Load order in `Program.Main`: `LoadPlayerSprite` (JSON, no raylib) before the window; `LoadSpriteTextures` (raylib `LoadImageFromMemory`, since the browser build has no file system for content) after `InitWindow`.

## Hitbox view
- Right Alt + H toggles `DiagnosticsState.ShowHitboxes` (`ToggleHitboxViewFromKeys`, fed by `ReadKeyboardInput`). `DrawHitboxView` then draws the player's hitbox translucent magenta and a yellow dot at `Position`, after the sprite.
- Some keyboard layouts report Right Alt as AltGr; the browser may then report Ctrl as well, which does not matter here.
