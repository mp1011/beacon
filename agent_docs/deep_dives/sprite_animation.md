# Sprite Animation

## Sprite sheet data
- A sheet is an image plus a JSON file of the same name (`src/Content/hero.pixels.png` + `hero.pixels.json`). `hero.png` is an 8x upscale of the same art and is not used. `src/Content` sits outside both projects: `Beacon.Web` embeds both files by logical name, and `Beacon.Core.Tests` links the JSON into its output.
- JSON shape: `{ "<animation>": [ [ frame, ... ] ] }`. The outer array per animation is a list of variants (meaning not decided yet); only variant 0 is read.
- Each frame, in **source image pixels**: `region` `"X,Y,W,H"` relative to the image; `hitbox` `"X,Y,W,H"` and `origin` `"X,Y"` relative to the region. The origin is drawn at the actor's `Position`, so frames line up when their art sits at the same place relative to it. In `hero.pixels.json` the origin is 2 px below the hitbox bottom (the feet) and under the middle of the hitbox, in every frame, so the art lines up with the one fixed body box. Idle x is 16 (mid-cell), but jump and attack frames lean, so their hitbox x (and origin x) follow the body: measured as the centroid of the opaque pixels in the 24 rows above the feet. y is the feet row + 2: idle `48`, walk `46`, jump `46/42/37/46`, attack `45`; an airborne frame with tucked legs has its lowest pixel (and so its hitbox) higher in the cell. The player's collision box is derived from the first Idle frame: hitbox minus origin (`FitPlayerBoxToSprite`, run by `LoadPlayerSprite`). It is one box for all frames, so a frame change never pushes the body into a wall; per-frame boxes would need overlap resolution. See `tile_collision_and_movement.md` for the box accessors.
- `ParseSpriteSheet` (Core) reads it; a rectangle or point with the wrong count or a non-number throws `FormatException`.

## Scale
- Nothing hard-codes the scale. `PlaceSpriteFrame` scales a frame so its hitbox is the body's `Width`x`Height`, per axis, places the frame so its origin lands on `Position`, and rounds the origin offset and region size to whole world pixels.
- `hero.pixels.png` is at true pixel size (128x192, a 4x4 grid of 32x48 cells), so its hitboxes are the player's 12x24 and it draws 1:1. `ShippedSpriteSheetTests` requires every hero hitbox to be exactly the player's size.
- The texture is point filtered.

## How hero.pixels.json was measured
- Opaque = alpha > 0 (the sheet's alpha is 0 or 255). Each hitbox's bottom is the frame's lowest opaque row (the feet); x = 10 for idle and walk (the idle boots span 10..21; jump and attack frames use the centroid rule above). Rerun the measurement if the sheet changes, and overlay the boxes on the image to check.
- Only idle is verified by eye in game. Walk was checked in game before its origin was corrected; jump and attack were re-measured when they started playing but have not been checked in game.
- The walk art sits 2 px higher in its cells than idle (feet end at row 44, idle at 46), hence its origin. `ShippedSpriteSheetTests` requires every frame's feet to be at the same height from the origin and its origin x under its hitbox; otherwise the hero floats or sinks on an animation change.

## Facing
- The art faces right (hard-coded). `Player.FacingLeft` mirrors it: `SpriteFrame.SourceRegion` gives `DrawPlayerSprite` a negative-width source rectangle (raylib's way to mirror), `PlaceSpriteFrame` measures the origin from the frame's right edge, and `Player.BoxOffset` mirrors `RightFacingBoxOffset` about the position.
- `TurnPlayer` (run by `ApplyPlayerInput`) sets facing from the held direction, so the sprite flips on the key press, before a sliding player has reversed, and turning against a wall works. No direction held keeps the facing.
- A turn leaves the box where it is and moves `Position` to the mirrored side of it. Mirroring about a fixed position would shift an off-centre box, possibly into a wall. The hero's box is centred, so its position does not move.

## Animation
- `ActorSprite` (Core Model) holds a sheet, the playing animation's name, the frame index and steps on that frame. It is not player-specific ("Actor" is the term for characters in general), but the one registered instance is the player's; a second animated actor needs its own instance, which a singleton registration cannot give it.
- The Player's animation names are in `PlayerAnimations`.
- `SelectPlayerAnimation` (after the physics) picks the animation and restarts on frame 0 when it changes: Attack when `InputState.AttackPressed` (the A key, latched like `JumpPressed`; plays once, then normal selection resumes; presses during an attack are ignored; no hitbox or gameplay yet). In the air (`Collision.IsGrounded` false): Jump, from frame 0 when rising (a jump) or straight on frame 3/4 (index 2) when not (walked off an edge). Landing shows frame 4/4 (index 3) once, then Idle; walking on interrupts it. On the ground: Walk when horizontal velocity is non-zero, else Idle (pushing into a wall is Idle, a sliding player still Walk).
- `ActorSprite.Loops`, `HoldFrame` and `Finished` carry that: a non-looping animation stops on its last frame and sets `Finished`; `HoldFrame` makes the animation stop on that frame (the airborne Jump holds on index 2).
- `AdvanceActorAnimation` runs once per fixed step from `UpdateView`, after the camera and the selection; each frame shows for `ActorSprite.FrameSteps` (10 steps, 1/6 s), then wraps. With no sheet loaded it does nothing, so Core tests need no sheet.
- Load order in `Program.Main`: `LoadPlayerSprite` (JSON, no raylib) before the window; `LoadSpriteTextures` (raylib `LoadImageFromMemory`, since the browser build has no file system for content) after `InitWindow`.

## Hitbox view
- Right Alt + H toggles `DiagnosticsState.ShowHitboxes` (`ToggleHitboxViewFromKeys`, fed by `ReadKeyboardInput`). `DrawHitboxView` then draws the player's box translucent magenta and a yellow dot at `Position` (the origin, between the feet, 2 px below the box), after the sprite.
- Either Alt works. Emscripten 3.1.56's GLFW (`library_glfw.js`, `DOMToGLFWKeyCode`) maps the DOM Alt key code (18) to `LeftAlt` for both sides, so raylib never reports `RightAlt` in the browser. Telling them apart would need `event.code === "AltRight"` from `main.js`.
- Some keyboard layouts report Right Alt as AltGr; the browser may then report Ctrl as well, which does not matter here.

## Editing
- `tools/Beacon.AnimationEditor` edits `hero.pixels.json` by eye (region, hitbox, origin); see `animation_editor.md`. Run the tests after saving: it enforces none of the rules above.
