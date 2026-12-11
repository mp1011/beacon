# Tiles and Light

The world of Beacon is tile based, with tiles being 16x16 pixels.

Empty tiles have a `light value` calculated by finding the SHORTEST PATH a light beam would take from a lit beacon to the center of that tile. If multiple Beacons reach a tile, the overall minimum is the value used. This value affects the enemies occupying that tile.

# Tile Layers
- The main game takes place on an "infinite" 2D grid, limited only by the size of an integer. This is called the `Main Layer`
- Additional, finite tile layers can be defined, with the following properties:
    - Width (tiles)
    - Height (tiles)
    - WorldWidth (tiles, see "world width/height")
    - WorldHeight (tiles)
    - Origin (location of top left tile in the Main Layer)
    - Order (whether the tile appears above or behind other tiles. Main Layer is Order 0, negative values show behind, positive valuse show in front)
    - Parallax X Factor
    - Parallax Y Factor

# World Width/Height
- "World" dimensions refer to how large the region is drawn on the map, where as "Width" and "Height" define the tiles themselves. Tiles will repeat in either dimension when a dimension is less than its World value. World values cannot be less than the regular values. 

# Tile Shading
- tile shading is calculated at the Main Layer only, and affects any tile seen at that location on screen.
- non-transparent pixels on the Main Layer are shaded based on straight line distance to the nearest Beacon
- transparent pixels on the Main Layer are shaded based on the `light value` of that tile (which is the length of the shortest path a light beam can take from a lit beacon to that tile). This shading affects any additional tile layers that appear at that location
- shading goes from pure darkness at far distances from a Beacon to the tiles original color.



