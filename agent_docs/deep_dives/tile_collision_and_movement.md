# Tile Collision and Player Movement

## Coordinates
- World pixels, Y grows downward. `Player.X/Y` is the top-left of the 12x24 hitbox, in whole pixels. Drawing, collision and game logic use only these.
- Tiles are `TileMap.TileSize` (16) px. `TileMap.Tiles` is sparse: a missing key is empty, so lookups anywhere are safe.

## Subpixels
- Motion is integer only. Each axis has an `sbyte` subpixel in -127..127; 1 pixel = 255 subpixels (`IMovable.SubpixelsPerPixel`).
- Passing either end wraps to the other and carries into the pixel, so the pixel is the nearest one and each position has one representation.
- Velocities are `int` subpixels **per fixed step**, not per second. Change a position by velocity only through the `AddSubpixels` extension in `IMovable.cs`.
- A collision or a landing zeroes that axis's velocity and subpixel.

## Step order (`StepSimulation`)
1. `ApplyPlayerInput`
    1. `SetPlayerHorizontalVelocity`
    2. `StartPlayerJump` (uses `IsGrounded` from the previous step)
2. `MovePlayer`
    1. `ApplyGravity`
    2. `MoveWithTileCollision` (X, then Y)
3. `FollowPlayerWithCamera`

## Invariants
- **Each axis moves less than one tile per step.** Collision only tests the destination box, so a faster body tunnels. Raising `MaxFallSpeed`, `MoveSpeed` or `JumpHeight` must keep this true.
- `FindSolidTiles` treats touching edges as not overlapping. This is what lets a body sit flush on a floor and still slide along it.
- `IsGrounded` means a downward move was blocked, or the body did not move up and has solid pixels directly under it. The second case is needed because one step of gravity (64) does not change the pixel.
- The jump launch speed is the smallest whose stepped arc reaches `Player.JumpHeight`. Changing the step order changes the apex.

## Jump input
The host ORs the Space press into `InputState.JumpPressed`; `StartPlayerJump` clears it. A frame can run zero fixed steps (displays above 60 Hz), so assigning the flag per frame would drop presses. A press in the air is discarded, not buffered.

## Level files
- `src/Beacon.Web/Levels/level01.txt`: `#` solid, `.` empty, exactly one `P`. Row 1 is world Y 0.
- Embedded in the web assembly; the test project links the same file (`ShippedLevelTests`).
- A 52 px jump climbs at most a three-tile step.
