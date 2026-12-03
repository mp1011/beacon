---
status: Ready for Review
---

# GOAL
Replace floating point motion calculation with integer pixels with subpixel bytes. This avoids some floating point inaccuracies while also keeping closer to retro video game mechanics.

# Model
Position is represented in two parts, rather than a float
- int pixel
- byte subpixel, representing values from -127 to +127 (ignoring one possible value for symettry)

"Pixel" indicates where the sprite is actually drawn and what position is actually has for collision and game logic.

Fractional motion can be written to the subpixel property. If the subpixel is about to be changed such that it would roll over, the pixel increments or decrements accordingly


# Research
- Floats drive motion in `Player` (position, velocity), `Camera` (position, follow factor), the movement and view commands, `SpawnPlayer` and `FindSolidTiles`.
- Not motion, so left alone: `FixedStepAccumulator` (wall-clock time) and `FitViewToWindow` (window scaling).
- With whole-pixel positions, gravity no longer overlaps the floor every step, so "my downward move was blocked" cannot be the only grounded test.
- Rounding a subpixel camera and a subpixel player separately shimmers, which is why `Camera.ScreenX` existed.

# Decisions (agent's recommended answers to open points)
- A subpixel is an `sbyte` in -127..127, so **1 pixel = 255 subpixels**. Going past 127 wraps to -127 and adds a pixel (and the reverse). Each position has exactly one representation, and `Pixel` is the nearest whole pixel.
- Velocities are `int` subpixels per fixed step: walk 383 (about 1.5 px), gravity 64, max fall 1530 (6 px).
- A collision zeroes that axis's velocity and subpixel.
- Grounded: after a non-upward move, solid pixels directly under the feet.
- The camera is whole pixels only (no subpixel). Each step it covers a fifth of the remaining distance, rounded up. It then trails a walking player by a constant 4 px, and the player is drawn at `player pixel - camera pixel` without shimmer.

# Context
- `src/Beacon.Core/Interfaces/Spatial/` (position becomes `int`; subpixels live on `IMovable`)
- `src/Beacon.Core/Commands/Movement/`, `Commands/View/`
- `src/Beacon.Web/Commands/Rendering/DrawFrame.cs`
- `agent_docs/deep_dives/tile_collision_and_movement.md`, `camera_and_scaling.md`

# Implementation Plan
1. `AddSubpixels` extension on `IMovable` (see "Interface Extension Methods" in the coding guidelines).
2. Integer `IPositioned`/`IMovable`/`Player`/`Camera`.
3. Update movement, spawn, tile lookup, camera commands and drawing.

# Testing Plan
xUnit in `Beacon.Core.Tests`, observing model state after a command or `StepSimulation`:
rollover in both directions, fractional accumulation, collision reset, grounded on every standing step, jump apex of exactly 52 px, camera convergence without overshoot, constant screen column while walking.
Drawing in `Beacon.Web` needs a manual look in the browser.
