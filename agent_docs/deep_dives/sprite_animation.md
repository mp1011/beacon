# Sprite Animation

## Sprite sheet data
- A sheet is an image plus a JSON file of the same name (`src/Content/hero.pixels.png` + `hero.pixels.json`). `hero.png` is an 8x upscale of the same art and is not used. `src/Content` sits outside both projects: `Beacon.Web` embeds both files by logical name, and `Beacon.Core.Tests` links the JSON into its output.
- JSON shape: `{ "<animation>": [ [ frame, ... ] ] }`. The outer array per animation is a list of variants (meaning not decided yet); only variant 0 is read.
- Each frame, in **source image pixels**: `region` `"X,Y,W,H"` relative to the image; `hitbox` `"X,Y,W,H"` and `origin` `"X,Y"` relative to the region. The origin is a point fixed across every frame, the bottom-middle of the frame (`16,48` in `hero.pixels.json`), so frames line up with each other. It is drawn at the actor's `Position`. The player's collision box is derived from the first idle frame: hitbox minus origin (`FitPlayerBoxToSprite`, run by `LoadPlayerSprite`). It is one box for all frames, so a frame change never pushes the body into a wall; per-frame boxes would need overlap resolution. See `tile_collision_and_movement.md` for the box accessors.
- `ParseSpriteSheet` (Core) reads it; a rectangle or point with the wrong count or a non-number throws `FormatException`.

## Scale
- Nothing hard-codes the scale. `PlaceSpriteFrame` scales a frame so its hitbox is the body's `Width`x`Height`, per axis, places the frame so its origin lands on `Position`, and rounds the origin offset and region size to whole world pixels.
- `hero.pixels.png` is at true pixel size (128x192, a 4x4 grid of 32x48 cells), so its hitboxes are the player's 12x24 and it draws 1:1. `ShippedSpriteSheetTests` requires every hero hitbox to be exactly the player's size.
- The texture is point filtered.

## How hero.pixels.json was measured
- Opaque = alpha > 0 (the sheet's alpha is 0 or 255). Each hitbox's bottom is the frame's lowest opaque row (the feet); x = 10 for every frame (the idle boots span 10..21). Rerun the measurement if the sheet changes, and overlay the boxes on the image to check.
- Only idle is verified by eye in game. Walk, jump and attack are filled in but unused.

## Animation
- `PlayerSprite` (Core Model) holds the sheet, the frame index and steps on that frame. It always plays `idle`.
- `AdvancePlayerAnimation` runs once per fixed step from `UpdateView`, after the camera; each frame shows for `PlayerSprite.FrameSteps` (10 steps, 1/6 s), then wraps. With no sheet loaded it does nothing, so Core tests need no sheet.
- Load order in `Program.Main`: `LoadPlayerSprite` (JSON, no raylib) before the window; `LoadSpriteTextures` (raylib `LoadImageFromMemory`, since the browser build has no file system for content) after `InitWindow`.

## Hitbox view
- Right Alt + H toggles `DiagnosticsState.ShowHitboxes` (`ToggleHitboxViewFromKeys`, fed by `ReadKeyboardInput`). `DrawHitboxView` then draws the player's box translucent magenta and a yellow dot at `Position` (the origin, between the feet, 2 px below the box), after the sprite.
- Either Alt works. Emscripten 3.1.56's GLFW (`library_glfw.js`, `DOMToGLFWKeyCode`) maps the DOM Alt key code (18) to `LeftAlt` for both sides, so raylib never reports `RightAlt` in the browser. Telling them apart would need `event.code === "AltRight"` from `main.js`.
- Some keyboard layouts report Right Alt as AltGr; the browser may then report Ctrl as well, which does not matter here.
