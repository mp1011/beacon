# Camera and Screen Scaling

## Camera (Core)
- `Camera.X/Y` is the top-left of the 320x180 view in whole world pixels; it has no subpixel. `StepSimulation` runs `FollowPlayerWithCamera` (in `UpdateView`) after the player has moved.
- Each step it covers 1/`FollowDivisor` of the distance to its target, rounded up, so it always arrives and never overshoots.
- The deadzone applies to the centre of the player's box (`BoxCentreX/Y`), not its position. `Program` runs `CenterCameraOnPlayer` once after spawning.
- The camera is not clamped to the map, so it can show empty space past the edges.

## Shimmer
- Tiles and the player are drawn through one `Camera2D` at `Camera.X/Y`, so the player's screen position is `player pixel - camera pixel` (the box offset is constant, so position and box move together).
- A subpixel speed moves the player `k` or `k+1` pixels per step. The rounded-up follow then settles on a trail of `(FollowDivisor - 1) * k` px (4 px walking, 24 px at full fall speed) that holds for both step sizes, so the player holds still on screen.
- Giving the camera subpixels, or changing the rounding, can break this. `AWalkingPlayerDoesNotShimmerOnScreenOnceTheCameraIsFollowing` and `APlayerFallingAtFullSpeedHoldsStillOnScreen` guard it.

## Window scaling (Web)
- The world is drawn to a point-filtered render texture (`VirtualScreen`), then scaled by `FitViewToWindow`. Render textures are bottom-up, so the source height is negative.
- The view is scaled by the largest whole multiple that fits the window and centred, letterboxing the rest, so every world pixel covers the same number of window pixels (no dropped or doubled pixels). Only a window smaller than 320x180 falls back to a fractional shrink.
- `main.js` sends the window size in **device** pixels to `Program.Resize`; CSS stretches the canvas to the window. This stops the browser resampling the image a second time on 125%/150% displays.
- `Program.Resize` asks for a different size before the real one. At a device pixel ratio of 1, Emscripten's GLFW already records the CSS-stretched canvas size before raylib registers its resize callback, so asking for that size alone leaves raylib at 320x180 (drawn 1x, bottom-left). No automated test covers this.
- Do not set `FLAG_WINDOW_RESIZABLE`: raylib 6.0 would then resize the canvas itself, in CSS pixels.
- The canvas CSS needs `!important` because Emscripten's GLFW layer writes inline sizes.
