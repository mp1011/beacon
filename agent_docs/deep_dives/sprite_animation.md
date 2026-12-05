# Sprite Animation

## Sprite sheet data
- A sheet is an image plus a JSON file of the same name (`src/Content/hero.pixels.png` + `hero.pixels.json`). `hero.png` is an 8x upscale of the same art and is not used. `src/Content` sits outside both projects: `Beacon.Web` embeds both files by logical name, and `Beacon.Core.Tests` links the JSON into its output.
- JSON shape: `{ "<animation>": [ [ frame, ... ] ] }`. The outer array per animation is a list of variants (meaning not decided yet); only variant 0 is read.
- Each frame, in **source image pixels**: `region` `"X,Y,W,H"` relative to the image; `hitbox` `"X,Y,W,H"` and `origin` `"X,Y"` relative to the region. The origin is drawn at the actor's `Position`, so frames line up when their art sits at the same place relative to it. In `hero.pixels.json` x is always 16 (mid-cell). y follows where the art sits in its row: idle `48` and walk `46`, both 2 px below the feet. Jump and attack still say `48`. The player's collision box is derived from the first Idle frame: hitbox minus origin (`FitPlayerBoxToSprite`, run by `LoadPlayerSprite`). It is one box for all frames, so a frame change never pushes the body into a wall; per-frame boxes would need overlap resolution. See `tile_collision_and_movement.md` for the box accessors.
- `ParseSpriteSheet` (Core) reads it; a rectangle or point with the wrong count or a non-number throws `FormatException`.

## Scale
- Nothing hard-codes the scale. `PlaceSpriteFrame` scales a frame so its hitbox is the body's `Width`x`Height`, per axis, places the frame so its origin lands on `Position`, and rounds the origin offset and region size to whole world pixels.
- `hero.pixels.png` is at true pixel size (128x192, a 4x4 grid of 32x48 cells), so its hitboxes are the player's 12x24 and it draws 1:1. `ShippedSpriteSheetTests` requires every hero hitbox to be exactly the player's size.
- The texture is point filtered.

## How hero.pixels.json was measured
- Opaque = alpha > 0 (the sheet's alpha is 0 or 255). Each hitbox's bottom is the frame's lowest opaque row (the feet); x = 10 for every frame (the idle boots span 10..21). Rerun the measurement if the sheet changes, and overlay the boxes on the image to check.
- Only idle is verified by eye in game. Walk was checked in game before its origin was corrected; jump and attack are filled in but unused.
- The walk art sits 2 px higher in its cells than idle (feet end at row 44, idle at 46), hence its origin. `ShippedSpriteSheetTests` requires idle and walk feet to be at the same height from the origin; otherwise the hero floats or sinks on an animation change.

## Facing
- The art faces right (hard-coded). `Player.FacingLeft` mirrors it: `SpriteFrame.SourceRegion` gives `DrawPlayerSprite` a negative-width source rectangle (raylib's way to mirror), `PlaceSpriteFrame` measures the origin from the frame's right edge, and `Player.BoxOffset` mirrors `RightFacingBoxOffset` about the position.
- `TurnPlayer` (run by `ApplyPlayerInput`) sets facing from the held direction, so the sprite flips on the key press, before a sliding player has reversed, and turning against a wall works. No direction held keeps the facing.
- A turn leaves the box where it is and moves `Position` to the mirrored side of it. Mirroring about a fixed position would shift an off-centre box, possibly into a wall. The hero's box is centred, so its position does not move.

## Animation
- `ActorSprite` (Core Model) holds a sheet, the playing animation's name, the frame index and steps on that frame. It is not player-specific ("Actor" is the term for characters in general), but the one registered instance is the player's; a second animated actor needs its own instance, which a singleton registration cannot give it.
- The Player's animation names are in `PlayerAnimations`.
- `SelectPlayerAnimation` picks Walk when the player's horizontal velocity is non-zero, else Idle, and restarts on frame 0 when that changes. It runs after the physics, so pushing into a wall is Idle (collision zeroes the velocity). A player sliding to a stop still shows Walk. Airborne has no animation of its own: Idle going straight up or down, Walk when drifting.
- `AdvanceActorAnimation` runs once per fixed step from `UpdateView`, after the camera and the selection; each frame shows for `ActorSprite.FrameSteps` (10 steps, 1/6 s), then wraps. With no sheet loaded it does nothing, so Core tests need no sheet.
- Load order in `Program.Main`: `LoadPlayerSprite` (JSON, no raylib) before the window; `LoadSpriteTextures` (raylib `LoadImageFromMemory`, since the browser build has no file system for content) after `InitWindow`.

## Hitbox view
- Right Alt + H toggles `DiagnosticsState.ShowHitboxes` (`ToggleHitboxViewFromKeys`, fed by `ReadKeyboardInput`). `DrawHitboxView` then draws the player's box translucent magenta and a yellow dot at `Position` (the origin, between the feet, 2 px below the box), after the sprite.
- Either Alt works. Emscripten 3.1.56's GLFW (`library_glfw.js`, `DOMToGLFWKeyCode`) maps the DOM Alt key code (18) to `LeftAlt` for both sides, so raylib never reports `RightAlt` in the browser. Telling them apart would need `event.code === "AltRight"` from `main.js`.
- Some keyboard layouts report Right Alt as AltGr; the browser may then report Ctrl as well, which does not matter here.
