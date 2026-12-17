---
status: Ready for Review
plan_order:
  - plans/december_2026/editor_secondary_regions/01_secondary_region_mode.md
  - plans/december_2026/editor_secondary_regions/02_secondary_region_tiles.md
  - plans/december_2026/editor_secondary_regions/03_layer_visibility.md
  - plans/december_2026/editor_secondary_regions/04_game_loads_secondary_regions.md
  - plans/december_2026/editor_secondary_regions/05_pattern_repeat_and_anchor.md
---

# GOAL
The World Map Editor currently allows for creating non-overlapping regions in the main layer. Add the ability to create other tile layer regions.

# Acceptance Criteria
1. In the World Map Editor, a new mode option "Secondary Regions" is available
2. This allows rectangular regions to be drawn, same as "Regions", except these are allowed to overlap.
3. In both Regions and Secondary Regions mode, the right panel contains metadata about the region
    - for Region mode, the only property is the name
    - for Secondary Regions, the following properties are exposed:
        Order (number picker, defaulting to -1)
        Parallax X: (float number)
        Parallax Y: (float number)
        Repeat X: (check)
        Repeat Y: (check)
4. Secondary regions are saved to binary, capturing the values in AC3
    - the full dimensions of the secondary region are saved, but the tilemap is made ONLY large enough to fit non-empty tiles. Store a value indicating the position of the top left tile so you can reconstruct the original position
5. In Tiles mode, on the right side the user must specify where tiles are to be drawn
    - Dropdown:
        Main Layer (default value, tiles are drawn to whichever region includes that tile)
        Option for each Secondary Region - tiles can only be drawn inside that region. Nothing will happen if you draw outside
6. In Tiles mode, a dropdown controls whether or not you see tiles from other regions
    Show All Regions: All tiles are drawn
    Show Other Regions Faded: tiles in the active layer are drawn normally, tiles in all other layers are drawn semitransparent
    Show Active Region Only: Only show tiles from the active layer
7. When the game starts, secondary tile regions are included as well