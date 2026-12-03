---
status: Not Started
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

## Implementation Plan
- The deadzone size and smoothing factor are tunable constants.
- Update the camera in the fixed step after the player moves. The host reads the camera Model when drawing.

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
