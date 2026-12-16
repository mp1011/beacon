---
status: Done
---

# World Map: Use a Water Tile for Water

## Goal
World map water is drawn and exported with water art.

## Context
- `plans/december_2026/initial_world_map/plan.md` says water = AC, and it is implemented that way (`WorldTiles.Water` = 3).
- Cell AC of `src/Content/tiles.pixels.png` is grass. The water tiles are in row C: CA (id 17, with a surface line) and CB (id 18).
- The user chose CB (id 18) on 2026-12-16.

## Change
- Set `WorldTiles.Water` in `tools/Beacon.WorldMapEditor/Models/Generation/WorldTiles.cs` to the chosen id and update its summary.
- Update the ids in `agent_docs/deep_dives/world_map_editor.md`.
- Save once in the editor to rewrite any `.region` files.
