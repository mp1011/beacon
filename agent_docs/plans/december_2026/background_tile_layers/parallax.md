---
status: Done
---

# GOAL
Add the ability to define background parallax layers.

# Context
- agent_docs\documentation\design_documents\tiles_and_light\readme.md

# Acceptance Criteria
The test map contains the following additional parallax layers:

# Far Background Layer
Repeating pattern:
    GD GF
    GF GD
Scroll Speed: 25% 
Layer Order: -2 

# Background Layer
Mostly empty, with random tiles of the following: GA GC GD
Scroll Speed: 50% 
Layer Order: -1

# Main Layer - already implemented

# Front Layer
Mostly empty with columns of tile DG, the columns span enough vertical space that the player won't see the top or bottom
Scroll Speed: 120%
Layer Order: 1


# Research
- `tiles_and_light/readme.md` already describes finite layers: width/height, world width/height (the pattern repeats), origin, order (Main Layer is 0), parallax X/Y factors. Shading is decided by the Main Layer tile under each screen position.
- Cell names map to ids row-major from 1: GA = 49, GC = 51, GD = 52, GF = 54, DG = 31.
- `DrawTiles` fills empty Main Layer tiles with opaque green, which would hide every layer behind it.
- `TileRegion` is limited to 16..256 tiles and must not overlap, so layers need their own model.

## Decisions (unattended, open to change)
- The test map is level 1. Layers are defined in a sidecar `<level>.layers.json`; level 2 has none and keeps its green empty tiles.
- A layer is aligned with the Main Layer when the camera is at (0,0); it shifts by `camera - floor(camera * factor)`.
- "Scroll Speed" applies to both axes.
- The "random" tiles of the Background Layer are written out in the data file, so every run looks the same.
- Every layer is shaded by `MeasureTileBrightness` of the Main Layer tile under it, so layer tiles are cut at Main Layer tile borders. Behind a transparent pixel of a *solid* tile this is the straight-line value (a solid tile has no traced light value).
- Front layers draw over the actors and the Beacon.

# Context
- `src/Beacon.Web/Commands/Rendering/`, `src/Beacon.Web/Commands/Level/LoadLevel.cs`

# Implementation Plan
1. `TileLayer` and `LayerPiece` models; `TileMap.Layers`.
2. `ParseTileLayers`: JSON to layers, sorted by order. The level parsers clear the layers.
3. `PlaceLayerTiles`: the pieces of one layer that the camera sees.
4. Web: `DrawTileLayers` (behind from `DrawLevel`, in front from `DrawWorld`), `level01.layers.json`, `LoadLevel`, no green fill when a layer is behind.

# Testing Plan
- Core: parsing and its errors; placement (parallax, repetition, world bounds, clipping, source rectangles); parsers clear layers.
- Web: level 1 loads the three layers with the plan's tiles, speeds and orders; level 2 has none.
- Visual: render the Core pieces offline to an image (the dev server is the user's to start).

# Verification
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass.
- Two frames of level 1 rendered offline from the Core commands and layer file showed the three layers in order, shaded by the Beacon light. The browser build has not been run; no heavy tests are configured.
- Following the user's instruction, no test depends on values in the layer file or the hero sheets, so the tiles and speeds in the Acceptance Criteria are held by `level01.layers.json` alone. Tests that pinned hero sheet values were changed.
