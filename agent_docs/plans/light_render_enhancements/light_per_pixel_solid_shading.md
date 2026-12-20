---
status: Not Started
subtask_of: plans/light_render_enhancements/plan.md
---

# Smooth the shading of solid tiles across a tile

## Goal
Remove any visible one-tile steps in the shading of solid tiles, if a playtest shows them.

## Context
- The original plan shaded solid pixels by straight-line distance to the Beacon. `plans/december_2026/light_improve` (Done, 2026-12-17) replaced that: a solid tile takes the smallest spread value of its empty neighbours (`SpreadLightWindow`, `MeasureLightDistance`), and `tiles_and_light/readme.md` ("Tile Shading") now says the shading is per tile. Straight-line distance is no longer the model.
- `DrawTiles` and `DrawTileLayers` tint each tile by one `MeasureTileBrightness` value. Empty tiles are flat per tile too. `deep_dives/beacon_light.md` ("Not yet done") lists per-pixel shading of solid tiles as open.
- What would remain is cosmetic: blend the per-tile brightness across a tile (e.g. gradient quads from the corner average of neighbouring tiles' brightness) so edges between tiles of different brightness don't step. Spread light is smooth by construction, so the steps may already be hard to see.

## Recommendation
Judge it by eye in the web build, at the dimmest rooms. If no steps bother you, cancel this plan and update the "Not yet done" line in `deep_dives/beacon_light.md` (listed under "User actions" in `plan.md`). If they do, flesh out requirements then.

## Requirements (only if the steps are visible)
1. The brightness at a tile's centre is unchanged, and it blends toward the neighbours' brightness at the tile's edges.
2. Solid and empty tiles blend alike, so there is no seam where they meet.

## Testing Plan
Pull the corner-brightness formula into a Core command and test it at sample points. Check the drawing by eye.
