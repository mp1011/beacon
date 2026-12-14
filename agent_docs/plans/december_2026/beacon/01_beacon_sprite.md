---
status: Ready for Review
subtask_of: plans/december_2026/beacon/plan.md
verification: manual
---

# Beacon sprite sheet and drawing

## Goal
The yellow placeholder square is gone: every level shows its Beacon as the crystal-on-a-pedestal sprite from `src/Content/beacon.png`, glowing (looping animation), drawn in front of the background but behind solid tiles and all actors.

## Context
- Parent: `plans/december_2026/beacon/plan.md` (acceptance criteria 1, 2 and 4).
- `src/Content/beacon.png` is 2172x724: four generator-made frames side by side (frame 1 dull crystal, frames 2–4 progressively brighter). Read `agent_docs/deep_dives/pixel_snap.md` and `agent_docs/deep_dives/sprite_animation.md` first.
- Current placeholder: `src/Beacon.Web/Commands/Rendering/DrawBeacon.cs`, called from `DrawLevel` (layers behind → tiles → beacon). Sheet loading/texture upload follows the orc's pattern (`LoadOrcSprite`, `LoadSpriteTextures`, `DrawOrcSprite`).
- Decision on draw order ("below any sprite and foreground tile, above any background layer"): the background is the layers behind **and** the placeholder fill of empty Main Layer tiles (the desaturated green), otherwise the beacon would be hidden in levels without layers. Solid Main Layer tiles, front layers and all actor sprites go over it. Splitting `DrawTiles` into an empty-tile pass and a solid-tile pass is acceptable.
- The beacon is not an actor: no gravity, no collision with the player's movement. Its exact placement relative to its tile is free (e.g. origin on the tile centre); it need not sit on the floor.
- Every Beacon starts active in this subtask (there is still one per level), so it always plays `glowing`.
- Memory rule: no test may pin values read from content JSON files (`beacon.pixels.json`); test the parsing/placement logic with synthetic sheets.

## Requirements
1. Run PixelSnap on `src/Content/beacon.png` to produce `src/Content/beacon.pixels.png` (check the report and `--debug` grid; rerun with overrides if the grid is off) and hand-write `src/Content/beacon.pixels.json` in the existing sheet format.
2. The sheet has two animations: `idle` = frame 1 only; `glowing` = frames 2, 3, 4, looping.
3. Each frame's `origin` is at the centre of the crystal; each frame's `hitbox` is the bounding box of its opaque pixels.
4. The sheet is embedded in the web build and loaded like the orc's.
5. The Beacon is drawn with this sprite at the Beacon tile, playing `glowing`, replacing the yellow square; draw order as decided in Context.
6. Update `agent_docs/deep_dives/beacon_light.md` and `sprite_animation.md` (beacon sheet, draw order).

## Implementation Plan
- Core: a beacon sprite model (an `ActorSprite` or equivalent owned by the beacon) advanced once per fixed step; a command that places the beacon frame's origin at the Beacon tile (pure, testable).
- Web: load texture, draw the frame 1:1 in the new position in the draw order.
- Keep the design open for several beacons (subtask 02 turns the single `BeaconTile` into a list).

## Testing Plan
- Unit test (Core): the beacon placement command puts a synthetic frame's origin at the given tile's chosen anchor point in world pixels.
- Unit test (Core): advancing the beacon sprite on a synthetic sheet with a 3-frame looping `glowing` animation cycles frames 0→1→2→0 at the frame duration.
- Unit test: the shipped `beacon.pixels.json` parses and has `idle` and `glowing` animations with 1 and 3 frames (structure only, no pixel values).
- Drawing order and the look need a manual check in the browser (raylib calls) — describe it under `## Manual Verification`.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass; `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: in each level the glowing crystal sprite appears where the yellow square was; the player walks in front of it; it sits on top of the green empty-tile fill / background layers.

## Manual Verification
1. Publish and serve (user only): `dotnet publish src/Beacon.Web -c Release`, then serve `src/Beacon.Web/bin/Release/net10.0/publish/wwwroot` and open it.
2. In levels 1, 2 and 3 (level keys) find the Beacon tile: the yellow square is gone and a crystal-on-pedestal sprite shows, its crystal pulsing through three frames (about 5 steps a second).
3. In level 3 (no layers) the sprite sits on the green empty-tile fill, not on black; in level 1 it sits in front of the background layers.
4. Walk the player and the orc past it: both draw in front of the sprite. Solid tiles (blue or textured) overlapping the pedestal's bottom draw in front of it.
5. Right Alt + H is not expected to show a Beacon box (none drawn yet).
