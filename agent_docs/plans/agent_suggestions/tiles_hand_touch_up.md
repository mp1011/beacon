---
status: Not Started
---

# Hand touch-up of lopsided tiles in tiles.pixels.png

## Goal
The small features in the snapped tile sheet are symmetrical.

## Context
From `december_2026/pixel_snap_tile_sheets`. The generator did not draw the plus-shaped stars and the polka dots of
`src/Content/tiles.png` on a 16x16 grid, so they come out lopsided. Rerunning PixelSnap overwrites hand edits to
`tiles.pixels.png`, so save the touched-up sheet under another name.
