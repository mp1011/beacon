# Camera and Screen Scaling

## Camera (Core)
- `Camera.X/Y` is the top-left of the 320x180 view in world pixels. `StepSimulation` runs `FollowPlayerWithCamera` last, after the player has moved.
- The deadzone applies to the centre of the player's hitbox. `Program` runs `CenterCameraOnPlayer` once after spawning.
- The camera is not clamped to the map, so it can show empty space past the edges.

## Pixel snapping
- Tiles are drawn through a `Camera2D` targeting `PixelX/PixelY`. The player is drawn outside it, at `ScreenX/ScreenY`.
- Do not draw a moving object at `round(position) - PixelX`: rounding the two separately flickers by 1 px per step whenever the camera trails it by a fraction near .5.
- `ScreenX` rounds halves down so that a whole world pixel always lands where the tiles put it.
- While following at constant speed the camera trails by `stepDistance * (1 - FollowFactor) / FollowFactor`. Keep that whole for `Player.MoveSpeed` and `ApplyGravity.MaxFallSpeed` (6 px and 24 px now). `AWalkingPlayerDoesNotShimmerOnScreenOnceTheCameraIsFollowing` guards walking.
- While the camera is still speeding up or settling, the player can still move 1 px back and forth on screen.

## Window scaling (Web)
- The world is drawn to a point-filtered render texture (`VirtualScreen`), then scaled by `FitViewToWindow`. Render textures are bottom-up, so the source height is negative.
- `main.js` sends the window size in **device** pixels to `Program.Resize`; CSS stretches the canvas to the window. This keeps the integer scale intact on 125%/150% displays.
- Do not set `FLAG_WINDOW_RESIZABLE`: raylib 6.0 would then resize the canvas itself, in CSS pixels.
- The canvas CSS needs `!important` because Emscripten's GLFW layer writes inline sizes.
