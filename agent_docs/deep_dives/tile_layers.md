# Tile Layers (parallax)

Decorative layers behind and in front of the Main Layer. Design: `documentation/design_documents/tiles_and_light/readme.md`. Plan: `plans/december_2026/background_tile_layers/parallax.md`.

## Data
- A level's layers are in a sidecar file, `src/Content/Levels/level01.layers.json` (embedded; a new one also needs a `LoadLevel` case and a csproj entry). Level 2 has none.
- Each layer: `order` (negative behind, positive in front, never 0), `parallaxX`/`parallaxY`, `originX`/`originY` (tiles), `worldWidth`/`worldHeight` (tiles) and `tiles`, one string per row of cell names with `..` for empty. The pattern repeats over the world size.
- `ParseTileLayers` fills `TileMap.Layers`, back to front. The level parsers clear it, so parse layers **after** the level.
- Nothing checks that a layer is big enough for its level. It must reach past every edge the camera can show: left of the view in layer pixels is `floor(camera * parallax) - origin * 16`.

## Drawing
- A layer lines up with the Main Layer when the camera is at its anchor (default (0,0)). It scrolls by `anchor + floor((camera - anchor) * parallax)`.
- `PlaceLayerTiles` returns the visible `LayerPiece`s: layer tiles cut at Main Layer tile borders, each naming the Main Layer tile whose `MeasureTileBrightness` shades it. `DrawTileLayers` (web) only draws them.
- Order: layers behind, Main Layer, Beacon, actors, layers in front.
- `DrawTiles` leaves empty tiles undrawn when a layer is behind (`TileMap.HasLayersBehind`); otherwise it fills them green.
- Layers are decoration: no collision and no effect on light.

## Secondary Regions in the world
- `LoadWorld` embeds `World/Regions/*.secondary` and `ParseWorldSecondaryRegions` (Core) replaces `TileMap.Layers` with one layer per file, after `ParseWorld` (which clears them). A missing folder means no layers; a broken file fails the load naming it.
- Region Bounds are the region's rectangle; Tile Bounds are the smallest rectangle holding its painted tiles, a pattern inside it. The layer's `Tiles` are the pattern; the pattern repeats over `WorldWidth/Height` from `Origin`, as for a level's layers.
- Repeat off in an axis: `Origin` is where the pattern was painted and `WorldWidth/Height` its size (drawn once). Repeat on: `Origin` is the region's edge and the size is the region's, so copies fill the Region Bounds in the phase they were painted and the last one is cut at the edge. Nothing is drawn outside the Region Bounds. A region with nothing painted makes no layer.
- `TileLayer.Anchor` is the region's top-left tile: parallax is measured from the camera's distance to it, so the layer lines up with the Main Layer when the camera is at the region's top-left. A level's layers have the default anchor (0,0). There is no clip: where the shifted Region Bounds fall is where tiles draw.
- Order and parallax are the file's.
