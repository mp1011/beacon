# Additional tilesets

Each sheet uses 16 × 16 pixel cells. Matching `.pixels.json` files describe the
tile types using row and column letters. These are standalone sheets; they are
not yet wired into the game or editor's existing tile-sheet selection.

- `rock`: rows A–B are rock variants. Rows C–D repeat the existing water
  tiles from `tiles.pixels.png`; water is currently a non-colliding placeholder.
- `rock_and_grass`: row A and cells CB–CH are rock; row B is grass-topped
  rock; CA is a background sky tile.
- `mountain_sky_and_clouds`: rows A–B reuse the existing sky and clouds.
  Rows C–D, E–F, and G–H are transparent far, middle, and near mountain
  panoramas respectively. Place each pair in order across eight tiles, repeat
  horizontally, and layer them over the sky.
- `temple`: rows A–B are foreground masonry, C is background masonry,
  D is cornice, E is columns, F is reliefs, and G contains cracked foreground
  and background masonry.
