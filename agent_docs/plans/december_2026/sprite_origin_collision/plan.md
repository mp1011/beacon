---
status: Ready for Review
---

# Player Position Is the Sprite Origin

## Goal
The player's position is the sprite origin: one fixed point shared by every frame, at the bottom-middle of the frame (`16,48` in `src/Content/hero.pixels.json`). The collision area is no longer "position is the hitbox's top-left"; it is computed from the position and the frame's hitbox. Frames line up with each other because they all hang from the same point.

## Context
- Follows `plans/december_2026/sprite_animation/plan.md`, which filled `hero.pixels.json` with the fixed origin but left physics unchanged. Today `Player.Position` is the top-left of a constant 12x24 box, and `PlaceSpriteFrame` places each frame by its **hitbox**, not its origin. See `agent_docs/deep_dives/sprite_animation.md`.
- Supersedes the suggestion `plans/agent_suggestions/sprite_hitbox_drives_body_size.md`.
- Code that treats `Position` as the box's top-left (`IBounded`/`ICollidable` consumers): `MoveWithTileCollision`, `PlaceOnTile`/`SpawnActors`, `CenterCameraOnPlayer`, `FollowPlayerWithCamera` (deadzone on the box centre), `DriveDummyTestNPC` (walks toward the player's box centre), `IMovable` extensions, Web `DrawActors`, `DrawHitboxView`, `DrawPlayerSprite`/`PlaceSpriteFrame`. Many tests set `Position.Y = floor - Height`.
- The shimmer guarantees in `agent_docs/deep_dives/camera_and_scaling.md` and the jump/landing rules in `tile_collision_and_movement.md` must keep holding; their tests are the safety net.
- Scale: `hero.pixels.png` is at true size (1:1). Today the scale is derived from hitbox size / body size; once the box comes from the frame, the scale should be a per-sheet constant (1) instead.
- **The art has no common baseline.** Bottom of the feet per frame (exclusive row): idle 46 (all four), walk 44, jump 44/40/35/44, attack 43. With the origin at row 48 the idle feet are 2 px above the origin and walking feet 4 px. If the collision box is the same for every frame, walking will float ~2 px above idle; if it follows each frame's hitbox, the box moves relative to the origin when the frame changes.
- The NPC has no sprite; it needs a box-from-position rule too (a fixed offset is enough).

## Open questions (user decision)
1. Collision box per **frame** (follows each frame's `hitbox`, so it can change size/offset as the animation plays and must resolve overlap with tiles on a frame change) or per **actor** (one hitbox, e.g. idle frame 0, for physics; per-frame hitboxes kept for later hurtboxes/attacks)? Recommended: per actor now. It keeps the collision rules exactly as they are, just offset from the origin.
2. Fix the baseline in the art (move rows so the feet sit on one row) or in data (per-frame hitboxes)? Recommended: art, or a per-frame draw offset, so that the origin really is the ground contact point.
3. Should the origin's row (48) be the ground line, so that the box's bottom = position Y? With today's art the idle box bottom would be 2 px above the origin.

## Requirements
1. `Player.Position` is the origin in world pixels; the sprite is drawn with the frame's origin on it.
2. The collision box is computed from the position and the hitbox relative to the origin, at the sheet's constant scale, in whole pixels.
3. Every consumer listed in Context uses the computed box; none assumes `Position` is a top-left corner.
4. The hitbox view draws the computed box and puts the yellow dot on `Position` (the origin).
5. The existing movement, landing, spawn, camera-follow and shimmer behaviour is unchanged, as shown by the existing tests rewritten in terms of the box.

## Implementation Plan
- Add a box accessor (e.g. `IBounded.Bounds` as an interface extension or a `FindCollisionBox` command) and move every top-left use onto it before changing what `Position` means. That step is a pure refactor with green tests.
- Then switch the player's position to the origin: the box offset comes from the sheet (answer to question 1), and `PlaceSpriteFrame` places by origin with a constant scale.
- The NPC keeps a constant offset (bottom-middle of its 12x24 box).
- Likely large enough for `task-breakdown` (refactor, origin switch, drawing/diagnostics).

## Testing Plan
- Box computation: an origin-relative hitbox at a position gives the expected world box (idle hero at origin (106, 74) -> box from the rounded offsets).
- `PlaceSpriteFrame`: the frame's origin lands exactly on `Position` for every frame; two frames with the same origin draw at the same top-left.
- Existing `MoveWithTileCollision`, `StepSimulation`, `PlaceOnTile`, camera and NPC tests pass after being restated in terms of the box (floor contact = box bottom).
- Spawn: a spawned player's box rests on the spawn tile and its position is the expected origin.

## Verification Plan
- `dotnet test Beacon.slnx` green; `dotnet publish src/Beacon.Web -c Release` links.
- In the browser with Right Alt + H: the yellow dot sits at the bottom-middle of the sprite's frame in every idle frame, the box covers the body, and the hero stands, walks and jumps exactly as before.

# Outcome
Implemented on 2026-12-05 at the user's request, along with the sprite animation plan.
- Open question 1: **per actor**. `FitPlayerBoxToSprite` derives one `BoxOffset` from the first idle frame (hitbox minus origin, scaled), so the box never changes as frames play. Per-frame boxes stay a follow-up if animations need them.
- Open question 2: neither art nor data changed. The origin is fixed at the frame's bottom-middle (`16,48`); only idle plays, and all its frames share the feet row.
- Open question 3: the origin row is **not** the ground line. The hero's box ends 2 px above the origin, so a standing hero's position is 2 px below the floor surface.
- `IBounded` gained `BoxOffset` plus `BoundedExtensions` (`BoxLeft`/`BoxTop` settable, `BoxRight`/`BoxBottom`/`BoxCentreX`/`BoxCentreY`). `MoveWithTileCollision`, `PlaceOnTile`, `CenterCameraOnPlayer`, `FollowPlayerWithCamera`, `DriveDummyTestNPC`, `DrawActors` and `DrawHitboxView` use the box; `PlaceSpriteFrame` places by origin. Tests were restated in terms of the box.
- The NPC's position is the bottom-centre of its box (no sprite).
