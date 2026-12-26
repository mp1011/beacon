# Tile Collision and Actor Movement

## Coordinates
- World pixels, Y grows downward. An actor's `Position` is its **origin**: the point its sprite hangs from (for the player, the bottom-middle of the sprite frame). Its box, the shown frame's hitbox, hangs from the position by `IBounded.BoxOffset`.
- Collision, spawning, the camera and NPC behaviour work on the box through the `BoundedExtensions` in `IBounded.cs`: `BoxLeft`/`BoxTop` (settable; setting moves the position), `BoxRight`/`BoxBottom` (one past the edge), `BoxCentreX`/`BoxCentreY`. Never treat `Position` as a corner.
- The box is computed from the sprite's current frame and mirrored while the actor faces left (`ActorSprite.BodyBox`; see `sprite_animation.md`). With no frame to show, and for the NPC, the box's bottom-centre is on the position (the JawBat's default is centred on it). `Program.Main` loads the sprite before the first level, so the spawn uses the right box.
- Tiles are `TileMap.TileSize` (16) px. Tiles live in `TileRegion`s; read them with `FindTileType`, which is safe anywhere and returns Solid outside every region (see `tile_regions.md`).

## Tile types
- Sheet types: `solid`, `empty`, `platform`, `background`, `window`, `water`. `background` never collides. `window` collides like `solid` (`TileType.CollidesSolidly`, used by `FindSolidTiles`; `FindGroundBelow` counts it as ground) but does not block light or sight, which test `TileType.Solid` only. `water` is a placeholder that behaves like `background` until water is implemented.

- `slant_floor`, `slant_ceiling` and `slant_floor_platform` have a line across them; see Slanted tiles.

## Slanted tiles
- `left_y` and `right_y` (0 bottom, 1 top) give the line's height at the tile's edges. `ParseTileSheet` rejects a slanted cell without both. They become `TileSheet.Slants`; `FindTileShape` gives a tile's type and `Slant` (pixel heights, changing by at most one per column).
- **The origin's X decides.** On a floor the box's bottom sits on the line at `Position.X` (for ground actors the bottom is the origin's Y too); under a ceiling the box's top stays below it there. The box's corners may dip into the slope.
- **Joined ground** (`FindJoinedTiles`): tiles the floor or ceiling runs into with no step, next to a slant, do not block the corners. A step, even beside a slant, is still a wall. Without slants nearby (`IsNearSlant`) only the plain box rules run.
- `FindBlockingTiles` combines solid tiles and slants for everything that asks "what stops this box": it returns `BlockingTile`s, whose `Top` and `Bottom` are where to stop. Pass the box before the move as `from`: it decides which side of a line the body is on.
- **Sideways** near slants, `MoveAlongSlants` moves a pixel at a time. `StepAlongFloor` lifts a body onto the line, and holds a grounded one to it downhill, so horizontal speed is unchanged and nobody slides.
- The flat side of a `slant_floor` (underside) and a `slant_ceiling` (top) is solid. A `slant_floor_platform` has none, and drops through like a platform.
- Slants never block light or sight, which test `TileType.Solid`. A fireball explodes on the filled part (`TouchesSlant`). `IsLedgeAhead` follows a slope instead of calling it a ledge.
- **Slopes must be continuous** (`IsSlantBroken`). A side at 0 or 1 may have anything beside it, or nothing. Any other height must meet a slant of the same kind at the same height; a solid tile there is an error too. `ParseWorld` refuses a world that breaks this, and the World Map Editor will not save it. Text and bitmap levels are not checked, as they cannot hold slants.
- **A full-height side** of a `slant_floor` (at 1) or `slant_ceiling` (at 0) is a wall when open: to a body whose origin is beyond it, the slant is a plain solid box (`FindBlockingTiles`), so its tip also holds up a box corner like any solid tile. A `slant_floor_platform` is passable there, and a body drops once its origin passes the end.
- `TileType.IsGround` leaves slants out, so the World Map Editor's snap to floor does not see them.

## Platforms
- A tile sheet type of `platform` is a floor from above only. Everything that asks for `TileType.Solid` (side and ceiling collision, push-out, sight, light) passes through it; `FindGroundBelow` counts it as ground.
- `FindPlatformTops` finds the platform tops in a span of pixel rows. `MoveWithTileCollision` lands or rests a body on one only when it is not rising and its box bottom was at or above the top; `SeparateBodies` will not push a body down through one. This holds for every actor.
- `Collision.OnPlatform` means grounded with no solid tile underneath. A jump press while crouching there runs `DropThroughPlatform`, which moves the player 1 px down, past the top, so no timer is needed. Partly on solid ground, nothing happens.

## Actors
- Movement is written against interfaces, not actor classes: `IMovable` (gravity), `ICollidable` (tile collision, `MoveBody`, `PlaceOnTile`), `IWalker` (`Walk`) and `IJumper` (`StartJump`).
- State is grouped in `Models/Spatial/`: `Position` (`IntVector`), `Motion` (`Subpixel`, `Velocity`) and `Collision` (`IsGrounded`, `HitWall`, `HitCeiling`). All are get-only: assign components (`player.Position.X = npc.Position.X`), never the whole object. `SpatialOwnershipTests` enforces this.
- `body.Subpixel` and `body.Velocity` are extension properties for `body.Motion.*`; they need `using Beacon.Core.Interfaces.Spatial;`.
- `Player` and `DummyTestNPC` implement all of these. What differs is who decides: input Commands for the player, `DriveDummyTestNPC` for the NPC.
- A new actor needs its Model, a behavior Command, and a line each in `MoveActors`, `SpawnActors`, `ListActorsBackToFront` and `DrawActors` (the player is drawn by `DrawPlayerSprite`, see `sprite_animation.md`).
- The player and orc cannot overlap boxes (attack hitboxes are unaffected); see Actor collision. The `JawBat` passes through both.

## Actor collision
`MoveBodiesWithoutOverlap` notes both boxes, runs `MoveBody` on each, then `SeparateBodies`. The boxes before the move decide the axis and who is on which side.
- **Sideways:** each body gives back the overlap in proportion to the other's width, so the pair moves together like two masses and the wider one wins. With widths 12 (player) and 20 (orc), the player pushes the orc at 12/32 of its speed.
- **Velocity is not reduced sideways.** The player's velocity accumulates and the orc's is reset each step, so writing the shared speed back would compound for the player only.
- **Vertically:** on a grounded body the upper one stands (grounded, so it can jump; resting there counts too; a player on a live orc is then bounced off, see Stomping). Two airborne bodies take the height-weighted velocity.
- A body is never pushed into a solid tile; the other gives up the rest.
- Bodies that already overlap (e.g. a level with no NPC spawn) are pushed apart on the first step.
- It handles one pair. More actors need a pass over every pair, and a rider is not carried by the body under it.

## Frame changes
Animations advance after the physics, so a new frame can put a box into a tile or another body.

- **Push-out** (`PushOutOfTiles`, in `MoveActors` after the behaviors and before any body moves): a box overlapping solid tiles is moved by the smallest whole number of pixels, along one axis and at most one tile, that leaves it clear. On a tie it goes sideways before up or down, so a grounded actor stays on the ground; sideways, away from where it faces first (new frames mostly grow forward); vertically, down first (feet do not move on a frame change, `ShippedSpriteSheetTests`, so growth is upward).
- **No clear spot** (e.g. a tall frame in a low tunnel): the actor is not moved. `MoveWithTileCollision` and `SeparateBodies` then tolerate the tiles the box already overlapped when the move started (`OverlappedTiles`): it may leave them and fall from them, but not move further into them, so it cannot jump up into the ceiling. Sideways and downward it also passes the rest of a ceiling row it pokes into; without that the next ceiling tile would stop it, and it could not walk out. Every other tile blocks as usual. The next step's push-out clears it as soon as there is room.
- **Other bodies:** left to `SeparateBodies`. Boxes already overlapping before the move are told apart by their centres.

## Stomping
`MoveActors` runs `StompEnemy` after the bodies move. A player left resting on a live orc's head (`BoxBottom == BoxTop`, which `SeparateBodies` produces) is launched up and away, so they cannot stand there. `Player.StompBounceDirection` is non-zero until they land: meanwhile `SetPlayerHorizontalVelocity` ignores input and `CutPlayerJump` does not cut the rise. Coming down on the orc again first (a wall behind them) reverses the direction.

A stomp takes `Player.StompDamage` and starts the hurt flash, never the hurt state; a flashing orc takes nothing.

## Subpixels
- Motion is integer only. Each axis has an `sbyte` subpixel (`Subpixel.X/Y`) in -127..127; 1 pixel = 255 subpixels (`IMovable.SubpixelsPerPixel`).
- Passing either end wraps to the other and carries into the pixel, so the pixel is the nearest one and each position has one representation.
- Velocities are `int` subpixels **per fixed step**, not per second. Change a position by velocity only through the `AddSubpixels` extension in `IMovable.cs`.
- A collision or a landing zeroes that axis's velocity and subpixel.

## Step order (`StepSimulation`)
1. `ApplyPlayerInput`
    1. `SetPlayerCrouch` (Down held and `Collision.IsGrounded`; first, as walking and jumping respect it)
    2. `SetPlayerHorizontalVelocity` (see Player control; a crouching player stops at once)
    3. `TurnPlayer` (faces the held direction, not the velocity, crouched or not; see `sprite_animation.md`)
    4. `ApplyPlayerJump`: `DropThroughPlatform` (see Platforms), then `StartPlayerJump` (uses `Collision.IsGrounded` from the previous step; a press while crouching is dropped), then `CutPlayerJump` (after the launch, so a tap that is already released is cut on its first step)
2. `DriveDummyTestNPC` (same `Collision.IsGrounded` rule; sees the player's position before this step's movement)
3. `MoveActors`: `RunEnemyBehavior` for every enemy, then `PushOutOfTiles` for every actor (see Frame changes), then `MoveBodiesWithoutOverlap` for the player and orcs, then `MoveBody` for each JawBat
    1. `MoveBody` each: `ApplyGravity`, then `MoveWithTileCollision` (X, then Y)
    2. `SeparateBodies`
    3. then `StompEnemy` (see Stomping)
4. `UpdateView`
    1. `FollowPlayerWithCamera`
    2. `SelectPlayerAnimation`
    3. `AdvanceActorAnimation`

## NPC behavior
- Walks toward the player's hitbox centre and stands still when level. Its speed is under 1 px per step, so it cannot overshoot and jitter; a faster walker would need a tolerance.
- Jumps every `JumpIntervalSteps` (180 fixed steps). A jump falling due in the air is skipped.
- It is drawn behind the player, so it is hidden when exactly level with them.

## Invariants
- **Each axis moves less than one tile per step.** Collision only tests the destination box, so a faster body tunnels. Raising `MaxFallSpeed` or any `MoveSpeed` or `JumpHeight` must keep this true.
- `FindSolidTiles` treats touching edges as not overlapping. This is what lets a body sit flush on a floor and still slide along it.
- `Collision.IsGrounded` means a downward move was blocked, or the body did not move up and has solid pixels directly under it. The second case is needed because one step of gravity (64) does not change the pixel.
- `Collision.HitCeiling` and `HitWall` mean the last step's upward or sideways movement was blocked. `MoveWithTileCollision` recomputes all three each step; only the JawBat's behavior reads the two new ones.
- A body touching a wall and heading into it has its X velocity and subpixel zeroed, even though its pixel would not change yet. Without this an accelerating body alternates between 0 and a small speed, flickering Walk/Idle.
- The jump launch speed (`LaunchJump`) is the smallest whose stepped arc reaches the jumper's `JumpHeight`. Changing the step order changes the apex.

## Player control
The NPC has none of this: it walks at full speed at once and jumps only when grounded (`StartJump`). The tuning values are constants on `Player`.

- **Acceleration:** velocity gains `Acceleration` per step up to `MoveSpeed`. With no direction held, or one against the current motion, it loses `Deceleration` per step and stops at zero before setting off. Ground and air are the same.
- **Attacking:** while a swing that started on the ground plays (`Player.AttackedFromGround`), a grounded player brakes as if no direction were held. A jump out of it steers normally, and a swing started in the air never brakes, even after landing.
- **Variable height:** while the jump key is up, `CutPlayerJump` caps the rising speed at `ReleasedJumpSpeed`. A tap rises about 17 px, so it still clears one tile; `JumpHeight` needs the key held.
- **Early press:** remembered for `JumpBufferSteps` steps before landing. If the key is already up by then, the jump is the short one.
- **Late press (coyote time):** accepted for `CoyoteSteps` steps after leaving the ground, rising `JumpHeight` from wherever the player has fallen to. A jump uses the allowance up.
- `SpawnActors` clears both timers, so neither carries into another level.

## Jump input
`ReadMovementKeys` sets `InputState.JumpHeld` each frame but ORs the S press into `JumpPressed`, which `StartPlayerJump` clears. A frame can run zero fixed steps (displays above 60 Hz), so assigning the press per frame would drop presses.

## Level files
- `src/Beacon.Web/Levels/`, embedded in the web assembly; the test project links the same files (`ShippedLevelTests`). Both formats need exactly one player spawn and at most one NPC (orc) spawn and one JawBat spawn (each defaults to the player's), and reject anything unrecognised.
- Text (`level01.txt`, `ParseLevelMap`): one character per tile; `#` wall (tile AH), `.` empty, `P` player spawn, `N` NPC spawn, `J` JawBat spawn, `B` Beacon (at most one; (0,0) if absent, see `beacon_light.md`). Row 1 is world Y 0.
- Both formats become regions through `SplitIntoTileRegions`; outside the file is solid, so a spawn needs an empty tile above it (actors are 24 px).
- Bitmap (`level02.bmp`, `ParseBitmapLevelMap`): one pixel per tile; the top-left pixel is tile (0,0). Colours, matched exactly by RGB (not palette index): (128,0,0) wall (tile AH, id 8), (0,0,0) empty, (0,128,0) player spawn, (0,0,128) NPC spawn, (0,128,128) JawBat spawn, (128,128,0) Beacon. Tile colours map to sheet ids in `ParseBitmapLevelMap.TileIds`; add an entry there when a level needs another tile.
- Only 4 bpp uncompressed Windows bitmaps ("16 Color Bitmap" in Paint) are read. The decoder is hand-written so that Core stays platform-free and testable without a browser.
- A new level needs an `EmbeddedResource` line in `Beacon.Web.csproj` and a case in `LoadLevel`. `LoadLevel` then runs `StartLevel` (spawn, camera, light). Keys 1, 2 and 3 warp (`RequestLevelFromKeys`).
- `level03.txt` is the Light Test Map (key 3): a flat hallway with the Beacon, player and orc at its left end (the enemy test maps of `/enemy_test/{name}` start from it, but are taller and put each enemy on a raised platform), long enough to run into pure darkness, for watching how enemies change with light distance.
- A level can be loaded mid-game, so spawning must reset any actor state that carries over (`PlaceOnTile`, `SpawnActors`).
- The player's 68 px jump climbs at most a four-tile step; the NPC's 52 px jump, three.
