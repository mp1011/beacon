---
status: Done
---

# GOAL
Create the initial implementation of the light mechanic.

# Context
- agent_docs\documentation\design_documents\tiles_and_light
- standalone, throwaway proof of concept: C:\Users\mwpas\source\repos\llm_whatever\2d_light

# Scope
- only one beacon which will default to (0,0)
- tile map currently only supports the Main Layer
- compute light at the start of the level only, no need for real-time light changes in this phase

# Visual Preparation
- draw solid tiles in blue with an outline
- draw empty tiles in a desaturated green color, without an outline

# Acceptance Criteria
Both foreground and background tiles become shaded according to the rules of the design document

# Interview Decisions (2026-12-03)
- **Light paths: reflecting rays.** A faithful port of the POC (`2d_light/index.html`): uniform angular rays from the Beacon's tile centre, a grid DDA walk, specular reflection off solid tile faces, and the same corner rules. Each empty tile keeps the shortest *unfolded* distance to its centre (`hypot(distSoFar + along, perpendicular)`).
- **Ray count scales with radius** to keep the POC's density (2400 rays per 28 tiles of range), so about 10.3k rays. Rays are limited by range, with a high bounce cap only as a guard against degenerate loops.
- **Falloff: linear**, `brightness = clamp(1 − d / R)`, with R = 6 screen widths = 6 × 320 px = **120 tiles**.
- **Beacon marker in level files**: ASCII `B`, bitmap colour (128,128,0). A missing marker defaults to (0,0); more than one is a format error. The marked tile is empty. Both shipped levels get a Beacon placed near the player spawn.
- **Granularity: per tile, flat.** A solid tile uses the straight-line distance from the Beacon's tile centre to its own centre. An empty tile uses its light value at the centre.
- **The Beacon is drawn** as a small unshaded yellow marker at its tile centre, behind the actors.
- "Foreground / background tiles" = solid / empty Main Layer tiles (there are no other layers yet). Actors are not shaded.

# Research
- Tile (0,0) is solid in both shipped levels, hence the level markers. level02 is 1024×1024 tiles, and the map is sparse (`Dictionary`).
- The WASM build is interpreted (no AOT), so tracing runs over a **dense** window of side 2R+5 tiles around the Beacon, copied from the sparse map. That is about 61k cells, and no path within range can leave it. A ray that leaves the window stops, as in the POC.
- `LoadLevel` already has 4 dependencies, so spawn, centring the camera and tracing light are grouped into a Core composing command `StartLevel`. `DrawWorld` also has 4, so tiles and the Beacon marker are grouped into `DrawLevel`.
- Empty tiles are not stored, so drawing walks the tiles the camera can see (`FindVisibleTiles`) instead of `TileMap.Tiles`.

# Implementation Plan
Core
- `TileMap.BeaconTile` (default (0,0)), set by both parsers (`B` / #808000, at most one).
- `Models/Light/LightMap`: `Origin`, `Width`, `Height`, `PathLengths` (float tiles, +∞ = unreached), and `FalloffRadius` = 120.
- `Commands/Light/TraceBeaconLight`: ports the POC into `LightMap`.
- `Commands/Light/MeasureTileBrightness`: 0..1 brightness of a tile per the design rules.
- `Commands/View/FindVisibleTiles`: the inclusive tile range under the camera.
- `Commands/Level/StartLevel`: `SpawnActors` → `CenterCameraOnPlayer` → `TraceBeaconLight`.

Web
- `ShadeColor` (scales RGB by brightness), `DrawTiles` (visible tiles: blue fill + lighter outline for solid, desaturated green for empty, both shaded), `DrawBeacon`, `DrawLevel` (tiles, then Beacon).
- `LoadLevel` uses `StartLevel`. Levels get a `B` marker.

# Testing Plan
- Parsers: `B` / olive sets `BeaconTile`; a missing marker resets it to (0,0) even after a map that had one; two markers throw.
- `TraceBeaconLight`: the Beacon tile is 0; a line-of-sight tile equals its exact Euclidean centre distance; a tile shadowed by a wall in open space is unreached; a tile hidden behind a wall but reachable by one floor bounce equals the mirror-image distance (√125); nothing is lit when the Beacon is inside a solid tile; re-tracing replaces the old map.
- `MeasureTileBrightness`: Beacon tile = 1; an empty tile = 1 − path/120; unreached or beyond R = 0; a solid tile uses straight-line distance even when it is shadowed.
- `FindVisibleTiles`: tile ranges for aligned and negative/unaligned camera positions.
- `StartLevel` / `LoadLevel`: after loading, the shipped levels' Beacon tile is fully lit, near spawn, and empty.
- `ShadeColor`: full, zero and half brightness, with alpha kept.
# Verification Plan
- `scripts/work_dot_bat/run-checks.sh`: build, 156 Core and 17 Web tests, monolith and duplication checks all pass. `dotnet publish src/Beacon.Web -c Release` succeeds.
- Manual (rendering is a thin raylib shell over tested Core logic). Serve the publish output, then:
  1. Level 1 (key 1): a yellow marker above and right of the spawn. Empty tiles are green and fade with path length; solid tiles are blue with outlines and fade with straight-line distance. Undersides and back walls get light only where reflections reach them.
  2. Level 2 (key 2): the same near spawn (8,24). Pockets behind walls with no reflected path are black, while their solid walls stay lit by straight-line distance.
  3. Note any load hitch when warping. See suggestion `agent_suggestions/light_trace_wasm_cost.md`.
