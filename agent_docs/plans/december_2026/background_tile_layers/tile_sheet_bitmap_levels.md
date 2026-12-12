---
status: Done
subtask_of: plans/december_2026/background_tile_layers/tile_sheet.md
---

# Bitmap levels use tile sheet tiles

## Goal
In `level02.bmp`, red pixels render and collide as tile AH from the tile sheet.

## Context
- Parent: `tile_sheet.md`. Depends on `tile_sheet_text_levels.md` (int tiles, sheet on regions).
- Decision: fixed palette convention in C#. Only (128,0,0) red -> AH for now; other tile colours are left unassigned until levels need them. Black stays empty; spawn/NPC/Beacon colours unchanged. Matching remains exact RGB (see `tile_collision_and_movement.md`, Level files).

## Requirements
1. `ParseBitmapLevelMap` maps (128,0,0) to tile id 8 (AH) instead of Solid.
2. Unrecognised colours are still rejected.
3. Docs updated (level files section; palette list).

## Implementation Plan
Replace the solid colour constant with a colour -> tile id table; keep the rest of the parser.

## Testing Plan
- A 4bpp bitmap with a red pixel yields tile id 8 at that cell and Solid via `FindTileType`; black yields 0.
- A bitmap with an unassigned colour throws as before.
- `ShippedLevelTests` still pass for `level02.bmp`.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `scripts/work_dot_bat/run-checks.sh --skip-tests`. User presses 2 and sees level 2 drawn with the AH tile.
