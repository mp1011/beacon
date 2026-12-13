---
status: Ready for Review
---

# GOAL
Stop the remaining tests depending on specific values in content JSON files.

# Context
- The hero sheet tests were fixed in `parallax.md`'s work. The same pattern remains in:
- `tests/Beacon.Web.Tests/Commands/Content/LoadOrcSpriteTests.cs` (the orc's box size and offset from `orc.pixels.json`)
- `tests/Beacon.Core.Tests/Commands/Level/ParseTileSheetTests.cs` (`TheShippedSheetDescribesTileAhAsSolid`: 8 columns; AH solid is also a code contract, `TileSheet.WallTile`)
