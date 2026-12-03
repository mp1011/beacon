# Tile Collision and Player Movement

## Coordinates
- World pixels, Y grows downward. `Player.X/Y` is the top-left of the 12x24 hitbox.
- Tiles are `TileMap.TileSize` (16) px. `TileMap.Tiles` is sparse: a missing key is empty, so lookups anywhere are safe.

## Step order (`StepSimulation`)
1. `SetPlayerHorizontalVelocity`
2. `StartPlayerJump` (uses `IsGrounded` from the previous step)
3. `ApplyGravity`
4. `MoveWithTileCollision` (X, then Y)

## Invariants
- **Each axis moves less than one tile per step.** Collision only tests the destination box, so a faster body tunnels. Raising `MaxFallSpeed`, `MoveSpeed` or `JumpHeight` must keep this true.
- `FindSolidTiles` treats touching edges as not overlapping. This is what lets a body sit flush on a floor and still slide along it.
- `IsGrounded` means "this step's downward move was blocked". A standing body stays grounded because gravity pushes it into the floor every step.
- The jump launch speed is solved for the stepped arc, so the apex matches `Player.JumpHeight`. Changing the step order changes the apex.

## Jump input
The host ORs the Space press into `InputState.JumpPressed`; `StartPlayerJump` clears it. A frame can run zero fixed steps (displays above 60 Hz), so assigning the flag per frame would drop presses. A press in the air is discarded, not buffered.

## Level files
- `src/Beacon.Web/Levels/level01.txt`: `#` solid, `.` empty, exactly one `P`. Row 1 is world Y 0.
- Embedded in the web assembly; the test project links the same file (`ShippedLevelTests`).
- A 52 px jump climbs at most a three-tile step.
