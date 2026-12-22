---
status: Ready for Review
subtask_of: plans/december_2026/enemy_placement/plan.md
---

# Snap to floor

## Goal
With **Snap to floor** checked in Object Placement mode, an enemy that is added or dropped falls to the nearest floor below it.

## Context
- Parent: `plan.md` (criterion 4; read its Decisions: editor-wide, not saved, every enemy type). Depends on `02_drag_and_delete_enemies.md`.
- `FindWorldTileType` gives a tile's `TileType`. `TileTypes.IsGround` is what a body lands on (Solid, Window, Platform); `CollidesSolidly` is what it cannot be inside.
- In the game everything outside the main regions is solid. `BuildEditorSolidWindow` follows the same rule.
- A JawBat on a floor bumps into it over and over in the game (`plans/agent_suggestions/jawbat_floor_spawn.md`). The user chose to snap it anyway; do not special-case it.

## Requirements
1. The right panel of Object Placement mode has a **Snap to floor** checkbox, off at launch. It is a setting of the editor: never saved, and never marks the document unsaved.
2. While it is checked, an enemy moves on being added, and on the release that ends a drag, to the first tile at or below its own that does not collide solidly and has ground directly beneath. While dragging it follows the cursor.
3. An enemy already on a floor stays. So does one with no such tile below it, one in solid with no opening below, and one outside every region.
4. The space below a region counts as floor unless another region continues there.
5. A click that moved nothing does not snap. Ticking the box and editing tiles move no enemy.

## Implementation Plan
One Command finds the floor tile for a tile, or none. Add and the end of a drag apply it when the setting is on. Update `world_map_editor.md`.

## Testing Plan
- Above ground by several tiles: lands on the tile directly above the ground. The same for a Platform and a Window tile.
- Background tiles are passed through.
- Two floors below: the upper one is chosen. Already on a floor: unchanged.
- Dropped inside solid with a cave below: lands on the cave's floor. With none: unchanged.
- An empty region: lands on its bottom row; with a second region directly below, falls on into it.
- Outside every region: unchanged.
- Add and drop with the setting on give the floor tile, and with it off the original tile. A press and release without movement leaves an airborne enemy where it is.
- Turning the setting on changes no enemy and leaves the document saved.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests` and `scripts/work_dot_bat/run-checks.sh --skip-tests` pass. Manual (user): tick the box, drop an enemy in the air and see it land.
