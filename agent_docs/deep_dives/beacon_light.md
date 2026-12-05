# Beacon Light (phase 1)

Design: `agent_docs/documentation/design_documents/tiles_and_light/`. Plan and interview decisions: `agent_docs/plans/december_2026/light_mechanic_phase1/plan.md`.

## Pipeline
- Each level marks one Beacon tile (`TileMap.BeaconTile`): `B` in text levels, (128,128,0) in bitmap levels. At most one is allowed. A level without one puts it at (0,0). The marked tile is empty.
- `StartLevel` (Core) runs after a level is parsed: `SpawnActors` → `CenterCameraOnPlayer` → `TraceBeaconLight`. `LoadLevel` (Web) calls it. Light is traced **once per level load**; nothing re-traces it during play.
- `MeasureTileBrightness` gives any tile a brightness from 0 to 1: `clamp(1 − d / LightMap.FalloffRadius)`, where R = 120 tiles (six 320 px screen widths).
    - Solid tile: d = straight-line distance from the Beacon's tile centre to the tile's centre. This holds even when the tile is hidden from the Beacon.
    - Empty tile: d = its traced light path length (`LightMap.PathLengthAt`). An unreached tile is +∞, so it is dark.
- `DrawTiles` (Web) walks the tiles under the camera (`FindVisibleTiles`), because the map is stored as regions, and outside them is solid. Solid tiles are blue with a lighter outline and empty tiles desaturated green, each scaled by `ShadeColor`. `DrawLevel` then draws the unshaded yellow Beacon marker, and the actors go on top (actors are not shaded).

## Tracing (`TraceBeaconLight`)
- This is a port of the standalone proof of concept (`llm_whatever/2d_light/index.html`). Keep its behaviour unless a plan says otherwise.
- `RayCount` rays (POC density: 2400 per 28 tiles of range, so about 10.3k) leave the Beacon tile centre at evenly spaced angles, with a 1e-5 rad offset that keeps them off axes and diagonals. Each ray does a DDA walk over the grid, in tile units.
- **Reflection:** a ray hitting a solid face flips that velocity component. At an exact corner (|tMaxX − tMaxY| < 1e-9), an inside corner (both neighbours solid) sends it straight back. One solid neighbour reflects it off that face. A solid diagonal alone stops the ray.
- **Recorded length:** for every cell a ray enters, `hypot(distanceSoFar + along, across)`, measured from the ray's last reflection point. This is the exact length of the mirror path to the cell **centre**, even when the ray only clips the cell. So line-of-sight tiles get their exact Euclidean distance, and single-bounce tiles get their exact mirror-image distance; tests rely on both.
- **Limits:** a ray stops once its path would pass R + 1.5 tiles, when it leaves the window, or after `MaxBounces` (a guard against degenerate loops; range ends real rays first).
- **Dense window:** tracing copies a (2·(R+2)+1)² window around the Beacon through `FindTileType` into a `bool[]`, and writes into `LightMap.PathLengths` (`float[]`, +∞ = unreached). The web build is interpreted, so a region lookup per ray step would be slow. One trace takes about 25 ms under JIT.
- A Beacon inside a solid tile lights nothing.

## Not yet done
- More than one Beacon, real-time re-tracing, other tile layers (empty-tile shading is meant to apply to them), slopes and obstacles (the design's triangle tiles and refracting polygons), and per-pixel shading of solid tiles. The design shades solid *pixels* by distance; phase 1 shades whole tiles at their centre.
