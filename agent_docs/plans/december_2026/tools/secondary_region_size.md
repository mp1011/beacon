---
status: Ready for Review
---

# GOAL
Allow a secondary region to have an arbitrary size, but limit the region contain tiles to the original limit.

Reason - secondary regions may be used for large, highly repeating backgrounds which may have a very small tile footprint, but need to span a very large area

## Research
- Interpretation: "limit the region contain tiles" = the smallest rectangle holding a Secondary Region's painted tiles is at most `TileRegion.MaxSize` (256) on each side.
- Region Bounds are 1 to 65535 on each side (the file header stores them as u16). Main regions keep 16 to 256.
- The writer, reader, game layer and mask all looped over or allocated the full bounds, so they must work from the painted tiles.

## Context
- `WriteSecondaryRegion` / `ReadSecondaryRegion` / `ParseWorldSecondaryRegions` / `PlaceLayerTiles` (Core).
- `CheckWorldRegionPlacement`, `ContinueRegionDrag`, `SetSecondaryTile`, `OpenWorld`, `ExportSecondaryRegions` (editor).

## Implementation Plan
1. Size rules: placement check and drag clamp differ for Secondary Regions.
2. `SetSecondaryTile` refuses a tile that would stretch the painted rectangle past 256.
3. `SecondaryRegionTiles` holds only the stored rectangle of tiles and a set of masked tiles.
4. File version 4 lists masked tiles instead of one bit per tile of the bounds; versions 1 to 3 still read.
5. `TileLayer.Mask` becomes a `LayerMask` (extent plus hidden tiles).

## Testing Plan
Unit tests for each limit, and a 65535 x 65535 region through write, read, parse, place and editor save/reopen.
