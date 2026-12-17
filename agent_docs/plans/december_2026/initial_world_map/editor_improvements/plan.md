---
status: Done
---

# GOAL
Enhance the world editor.

1. Use the actual Beacon graphic, drawn in its real size relative to the files
2. Include a dotted rectangle in the middle sized to a gameplay screen, so the user can see what would fit in a single screen.
3. Include a "beacons" panel on the left so the user can view and remove beacons

# Research
- "Relative to the files" is read as relative to the tiles: the idle frame of `beacon.pixels.json` drawn at `view.Scale / TileMap.TileSize` screen pixels per sprite pixel, its origin on the centre of the Beacon's tile, as `PlaceBeaconsOnTiles` does in the game.
- A gameplay screen is the world view below the HUD: `Camera.ViewWidth` x `Camera.ViewHeight` world pixels.
- Beacons still show only in Beacons mode. Picking one in the panel switches to that mode and centres the view on it.

# Context
- `agent_docs/deep_dives/world_map_editor.md`

# Implementation Plan
- `LoadBeaconArt` (run by `OpenWorld`), `LocateBeaconArt`, `DrawScreenOutline`, `SelectWorldBeacon`, `DeleteWorldBeacon`, `BeaconsPanel`.
- `DrawWorldBeacons` draws the sprite (the old dot only when the sprite would be smaller than it) and outlines the selected Beacon.
- `FindWorldBeacon` also grabs anywhere on the sprite.

# Testing Plan
- Command tests in `tests/Beacon.WorldMapEditor.Tests`, on hand-built sprites and sheets. Views are not unit tested; check them by rendering the window to an image.
