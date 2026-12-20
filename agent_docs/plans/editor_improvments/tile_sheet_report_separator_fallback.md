---
status: Not Started
subtask_of: plans/editor_improvments/plan.md
---

# PixelSnap: say when a tile sheet was split into equal cells

## Goal
`--tiles` mode states in its report whether each axis used separator lines or equal division.

## Context
- Still open: `FormatTileReport` (`tools/Beacon.PixelSnap/Commands/Tiles/FormatTileReport.cs`) prints the interior rectangles and a generic "Interiors should stop just inside the separator lines" hint, and says nothing per axis about separators versus equal division.
From `december_2026/pixel_snap_tile_sheets`. Separators wider or brighter than the limits are not seen, and the run
still succeeds with separator color in the output. Today only the interior rectangles show it
(`deep_dives/pixel_snap.md`, tile sheet mode).
