---
status: Done
---

# The collision box is the shown frame's hitbox

## Goal
An actor's collision box is the hitbox of the frame its sprite is showing, mirrored when the actor faces left. What
the Animation Editor marks as a frame's hitbox is exactly what collides, gets hit and is drawn by the hitbox view.
Nothing "fits" a box to a sprite any more.

## Decisions (user, 2026-12-15)
- There is no separate collision box. The per-frame `hitbox` in a sheet *is* the actor's box, for tiles, for other
  bodies and as the main hitbox in combat.
- The box is computed from the sprite's current frame (size and offset from the origin), mirrored if the actor faces
  left. It is not stored on the actor or copied at load.
- `FitPlayerBoxToSprite`, `FitOrcBoxToSprite` and `FitJawBatBoxToSprite` are removed, not merged.
- An actor whose box overlaps solid tiles because its hitbox changed is pushed out of them by the smallest amount.

## Context
- **What the code does today.** The `sprite_origin_collision` plan chose one box per actor, so a frame change could
  never push a body into a wall.
  - Each actor gets a stored `Width`/`Height`/`BoxOffset`, taken once at load from its first Idle frame (Flying for the
    JawBat) by the three `Fit…BoxToSprite` commands.
  - `FitPlayerBoxToSprite` then *scales* the offset to a hard-coded 12×24, so the player's box matches no frame.
  - Every other frame's `hitbox` is authored and shown in the Animation Editor, but ignored by the game.
  - `LevelBeacon` already does what this plan asks: its `IBounded` comes from the shown frame's hitbox.
- **What changes in play** (from the shipped sheets; for orientation only, tests must not pin them):
  - Hero: 12×31 standing, 12×29 walking, 12×24 jumping, crouching and hurt. The player gets 7 px taller standing.
    Crouching now really shrinks the box.
  - Orc: always 20×38, but its offset from the origin moves by up to 5 px between attack frames. A box can now shift
    sideways as well as change size.
  - JawBat: 31–35 wide and 18–24 tall while flying, changing on every wing frame; 12×14 when hurt or dead.
- **The new problem: a frame change can put a box into a tile or another body.** A taller frame can reach into a
  ceiling, a wider or shifted one into a wall.
  - Animations advance in `UpdateView`, at the end of `StepSimulation`. So the box changes *between* `MoveActors`
    calls, and the next step starts with a box that may already overlap.
  - `MoveWithTileCollision` assumes the box starts free. `SeparateBodies` / `MoveBodiesWithoutOverlap` keep the player
    and orcs apart.
  - `ShippedSpriteSheetTests` already requires every frame's origin on its hitbox bottom and under its middle, so the
    feet never move on a frame change. Overlap comes from growing upward or sideways.
- **The player has no sprite of its own.** Its `ActorSprite` is a DI singleton injected into about a dozen classes.
  `Orc`, `JawBat` and `LevelBeacon` own theirs.
- Box mirroring already exists in two places: `Player.BoxOffset` (from `RightFacingBoxOffset`) and `PlaceFrameHitbox`
  (for damage and weakspot boxes, using `MirrorOverride ?? FacingLeft`). The body box must mirror by the same rule as
  the art, or it drifts off the pixels during the player's turn animation.
- Templates copy `Width`, `Height` and `BoxOffset` from their prototype (`OrcTemplate`, `JawBatTemplate`), and
  `CreateEnemyTemplate` takes two fit dependencies.

## Research
- The plan's "no room" rule (ignore only the tiles already overlapped) conflicts with its own requirement that the actor
  can walk along the tunnel: the next ceiling tile would block it. It would also let an actor move deeper into an
  overlapped tile, a step at a time. Recommended approach taken:
  - the tile row the box pokes up into (a ceiling) is ignored sideways, for its whole length;
  - an overlapped tile is passable only when moving away from it: not upward, and not toward its side.
- `SeparateBodies.Push` clamps to any overlapped tile, so it needs the same tolerance for a stuck body.
- `SeparateBodies` already decides sides by box centres when the "before" boxes overlap.
- `AddSingleton(p => p.GetRequiredService<Player>().Sprite)` changes no constructor.

## Requirements
1. For any actor with a sprite showing a frame, `Width`, `Height` and `BoxOffset` are that frame's hitbox, hung from
   the frame's origin at `Position`. Mirrored, the box is reflected about `Position` exactly as `PlaceFrameHitbox`
   reflects a damage box, with the same mirror rule as the art.
2. The player, every enemy kind and `LevelBeacon` get their box from one shared piece of code, not one per kind.
3. An actor whose sprite has no frame to show (no sheet, or an animation the sheet lacks) uses a fixed default box, so
   hand-built test actors keep working.
4. The three `Fit…BoxToSprite` classes, their registrations, tests and calls are removed, along with
   `Player.RightFacingBoxOffset`, `Player.DefaultBoxOffset` and the stored box fields the templates copy.
5. An actor whose box overlaps solid tiles because its frame changed is pushed out by the smallest move that clears
   them, before it moves on that step. It is never left inside a tile, and the player and orcs stay separated as they
   do now.
6. The damage and weakspot checks keep working. The "main hitbox" they test against is now the frame's hitbox.
7. The hitbox view draws the per-frame box, so it matches what the Animation Editor shows.

## Implementation Plan
- **The shared box.** Compute the box from an `ActorSprite` and a mirror flag, for example an extension on
  `ActorSprite`, or `IAnimated` plus facing. The models' `Width`/`Height`/`BoxOffset` become computed properties that
  call it. `LevelBeacon` switches to it too.
- **The player owns its sprite.** `Player` implements `IAnimated`, like the enemies. Whether the `ActorSprite` DI
  registration resolves to `player.Sprite` or is removed (injecting `Player` instead) is the implementer's choice;
  prefer whichever touches fewer constructors.
- **Resolving overlap after a frame change (decided).** At the start of `MoveActors`, before any body moves, push each
  body out of the solid tiles it overlaps, using the smallest move (in whole pixels, along one axis) that leaves it
  clear. A frame growing into a ceiling or wall then nudges the actor rather than trapping it. The user left the rest
  of the collision rules to the agent; they are fixed here and must be documented in `tile_collision_and_movement.md`:
  - **Search.** For each of the four directions, find the smallest distance, up to one tile (`TileMap.TileSize`), at
    which the box overlaps no solid tile. Take the shortest.
  - **Ties.** Prefer sideways over vertical, so a grounded actor stays on the ground. Sideways, prefer the direction
    away from where the actor faces, since new frames mostly grow forward (a sword, a bite). Vertically, prefer down:
    feet never move on a frame change (`ShippedSpriteSheetTests`), so growth is upward.
  - **No clear spot within a tile** (e.g. the player lands in a 24 px tunnel in its 24 px jump frame and turns 31 px
    idle). The actor is not moved. For that step, `MoveWithTileCollision` ignores the solid tiles its box already
    overlapped when the step started, and still blocks on every other tile. The actor can walk or fall out, rather than
    being stuck or teleported. The next step's push-out clears it as soon as there is room.
  - **Other bodies.** A frame change that makes the player overlap an orc is left to `SeparateBodies`, as now. Its
    "before" boxes may already overlap. If that leaves it unable to tell which side each body is on, it falls back to
    comparing box centres; check this and add the fallback if it is missing. Bodies are separated after the tile
    push-out, and `SeparateBodies` already never pushes a body into a tile.
- **Clean up.** Delete the fit classes and stored box fields, and simplify `CreateEnemyTemplate`, the templates and
  `LoadPlayerSprite`.
- **Docs.** Update `agent_docs/deep_dives/sprite_animation.md` (including the stale line saying a frame stretches
  unless its hitbox is 12×24), `tile_collision_and_movement.md`, `enemy_behavior.md` (the "new kind" steps lose the box
  fitter) and `animation_editor.md` (the hitbox it edits is the collision box). Regenerate
  `agent_docs/02_project_structure.md`.

## Testing Plan
Sprites are built in the tests, never read from content JSON.
- **Box from frame:**
  - Given a frame with hitbox `(10, 22, 12, 24)` and origin `(16, 48)`, an actor at `(100, 50)` reports box left 94,
    top 24, size 12×24.
  - Advancing to a frame with a different hitbox changes the reported box to it.
- **Mirroring:**
  - The same off-centre hitbox with the actor facing left gives a box reflected about `Position`.
  - The player's `MirrorOverride` wins over `FacingLeft`, as it does for the art.
- **Fallback:** an actor with no sheet, or showing an animation its sheet lacks, reports the default box.
- **Every kind:** an orc, a JawBat, the player and a Beacon, each with a two-frame sheet, report each frame's box in
  turn (one test per model).
- **Frame change into a tile:**
  - An actor standing under a low ceiling switches to a frame 2 px taller. After the next `MoveActors` it no longer
    overlaps the ceiling, and moved 2 px down, the smallest clearing move (not sideways or further).
  - Its box sits 3 px into a wall on the left and 5 px into the ceiling. It is moved 3 px right.
  - An actor that overlaps nothing is not moved by the push-out.
  - **Ties:**
    - With a 2 px overlap into a wall on the left and 2 px into the ceiling, the actor moves sideways.
    - With equal room both ways sideways, it moves away from where it faces.
  - **No room:** an actor in a tunnel 4 px shorter than its new frame, with no clear spot within a tile, is not moved.
    During that step:
    - It can walk along the tunnel and fall out of its end.
    - A wall it did not already overlap still stops it.
  - **Bodies:** the player and an orc whose boxes overlap only because the player's frame grew end the step apart, and
    neither is inside a tile.
- **Combat:** an orc's damage box that overlaps the player's per-frame hitbox, but would have missed the old fixed
  box, hurts the player. The same holds the other way for the player's sword on an orc.
- **Hitbox view:** `ListHitboxViewBoxes` lists the shown frame's box.

## Verification Plan
- `dotnet test Beacon.slnx`: all pass, including the architecture tests.
- `scripts/work_dot_bat/run-checks.sh --skip-tests`: passes.
- `grep -rn "BoxToSprite\|RightFacingBoxOffset\|DefaultBoxOffset" src tests agent_docs/deep_dives` finds nothing.
- Manual, by the user, with the hitbox view on (Right Alt + H):
  - The magenta boxes follow each frame as the Animation Editor shows it.
  - Crouching shrinks the player's box.
  - Walking into walls and jumping into ceilings never sticks or jitters, including the JawBat flapping under a
    ceiling.
