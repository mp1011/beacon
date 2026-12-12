# Tile Layers (parallax)

Decorative layers behind and in front of the Main Layer. Design: `documentation/design_documents/tiles_and_light/readme.md`. Plan: `plans/december_2026/background_tile_layers/parallax.md`.

## Data
- A level's layers are in a sidecar file, `src/Beacon.Web/Levels/level01.layers.json` (embedded; a new one also needs a `LoadLevel` case and a csproj entry). Level 2 has none.
- Each layer: `order` (negative behind, positive in front, never 0), `parallaxX`/`parallaxY`, `originX`/`originY` (tiles), `worldWidth`/`worldHeight` (tiles) and `tiles`, one string per row of cell names with `..` for empty. The pattern repeats over the world size.
- `ParseTileLayers` fills `TileMap.Layers`, back to front. The level parsers clear it, so parse layers **after** the level.
- Nothing checks that a layer is big enough for its level. It must reach past every edge the camera can show: left of the view in layer pixels is `floor(camera * parallax) - origin * 16`.

## Drawing
- A layer lines up with the Main Layer when the camera is at (0,0). It scrolls by `floor(camera * parallax)`.
- `PlaceLayerTiles` returns the visible `LayerPiece`s: layer tiles cut at Main Layer tile borders, each naming the Main Layer tile whose `MeasureTileBrightness` shades it. `DrawTileLayers` (web) only draws them.
- Order: layers behind, Main Layer, Beacon, actors, layers in front.
- `DrawTiles` leaves empty tiles undrawn when a layer is behind (`TileMap.HasLayersBehind`); otherwise it fills them green.
- Layers are decoration: no collision and no effect on light.
