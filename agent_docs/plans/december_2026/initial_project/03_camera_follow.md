---
status: Ready for Review
subtask_of: plans/december_2026/initial_project/plan.md
---

# Virtual Resolution and Follow Camera

## Goal
The game renders at a crisp, pixel-perfect 320x180 virtual resolution scaled to the browser window, and the screen scrolls smoothly to keep the player in view as they move across a map wider than the screen.

## Context
- Builds on `02_ground_and_jump.md`.
- No parallax and no handling of world bounds (out of scope). The camera may show empty space past the map's edges.
- The camera's position belongs in Core (a Model updated by a Command) so it can be tested. The host only applies it as a raylib `Camera2D` / render offset.

## Requirements
1. The world is drawn to a 320x180 render texture, which is then drawn to the window at the largest integer scale that fits, centered (letterboxed), with point filtering.
2. The camera follows the player with a deadzone: while the player stays inside a central rectangle of the view, the camera doesn't move. Once the player leaves it, the camera moves to bring the player back toward it.
3. Camera motion is smoothed (e.g. exponential approach per fixed step) and does not jitter when the player stands still.
4. The final camera offset is snapped to whole virtual pixels when drawing, so tiles don't shimmer.

## Research
- `StepSimulation` ends with `MoveWithTileCollision`; the camera update goes after it.
- raylib 6.0's web resize (`FLAG_WINDOW_RESIZABLE`) sizes the canvas to `window.innerWidth/Height` in CSS pixels, so a scaled display (devicePixelRatio 1.25, 1.5) would be resampled by the browser. The flag stays off; `main.js` passes device pixels and C# calls `SetWindowSize`, which updates raylib's screen size and viewport through the GLFW size callback.
- `MathF.Round` rounds halves to even, which makes scrolling step unevenly; pixel snapping uses `floor(v + 0.5)`.

## Implementation Plan
- The deadzone size and smoothing factor are tunable constants.
- Update the camera in the fixed step after the player moves. The host reads the camera Model when drawing.
- `Camera` Model: top-left of the view in world pixels, with the view, deadzone and smoothing constants and the snapped `PixelX/PixelY`.
- `FollowPlayerWithCamera`: the deadzone applies to the hitbox centre. The target is the nearest camera position that puts it back inside; approach it exponentially and snap when within `SnapDistance`.
- `CenterCameraOnPlayer`: run once after spawning, so the game does not open with a pan from the origin.
- `FitViewToWindow`: integer scale (minimum 1) and centred offsets.
- Rounding the player and camera separately made a walking player flicker by 1 px every step. The player is drawn at `Camera.ScreenX/Y` (rounded relative to the camera), and `FollowFactor` is 0.2 so the walking lead is a whole 6 px.
- Web: `VirtualScreen` Model holding the render texture, `CreateVirtualScreen`, `DrawFrame`, a `Resize` export, and canvas CSS.

## Testing Plan
- xUnit: a player inside the deadzone leaves the camera position unchanged after a step.
- xUnit: a player past the right edge of the deadzone moves the camera right. Over enough steps the player ends up inside the deadzone again, and the camera never overshoots past its target.
- xUnit: a stationary player with the camera already at its target produces no camera change (no jitter).
- xUnit (if the scale calculation lives in Core or a testable helper): for window sizes like 1280x720 → 4, 1366x768 → 4, 1920x1080 → 6, 300x200 → 1 (minimum), the integer scale and letterbox offsets are as expected.
- Manual: in the browser, walking across the map scrolls the screen smoothly and pixels stay crisp while the window is resized.

## Verification Plan
- `dotnet test`: all pass.
- `scripts/work_dot_bat/run-checks.sh`: passes.
- The user publishes, serves and walks the full width of the map.

## Verification Notes
- 2026-12-03: `dotnet test Beacon.slnx`: 79 passed, 0 failed.
- `dotnet publish src/Beacon.Web -c Release`: succeeded.
- `scripts/work_dot_bat/run-checks.sh`: passed.
- **Not verified:** nothing was run in a browser. `DrawFrame`, `CreateVirtualScreen`, the `Resize` export and `main.js` have no automated test.
- Known limit: while the camera speeds up or settles, the player can move 1 px back and forth on screen (`agent_docs/deep_dives/camera_and_scaling.md`).

## Manual Verification
1. Publish and serve as in `agent_docs/00_start_here.md` ("How to run things"), then hard-refresh.
2. The game opens centred on the player, letterboxed, with sharp pixels.
3. Walking across the full map scrolls smoothly, without tile shimmer or player jitter.
4. Standing still, the screen does not move.
5. Resizing the window (and 125%/150% display scaling) keeps pixels crisp and the view centred.
