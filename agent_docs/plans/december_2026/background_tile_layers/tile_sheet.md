---
status: Done
plan_order:
  - plans/december_2026/background_tile_layers/tile_sheet_json_skill.md
  - plans/december_2026/background_tile_layers/tile_sheet_text_levels.md
  - plans/december_2026/background_tile_layers/tile_sheet_bitmap_levels.md
---

# GOAL
Allow tiles to be drawn from a tile sheet.

# Context
- example tile sheet: `src\Content\tiles.pixels.png`

# Acceptance Criteria
1. For any pixel graphic file, a corresponding .json file is created to hold metadata about the tile 
    - this json file should be generated with an agent skill, similar to how we generate the sprite sheet json 
    - the format of the json is given below 
2. The two existing methods of map definition (from text file and from image) now map to tiles in one of these json files
    - for example, in `src\Beacon.Web\Levels\level01.txt` we could map the "#" symbol to tile AH
    - in `src\Beacon.Web\Levels\level01.txt`, red pixels could map to tile AH
3. Internally tiles are represented by an integer, with 0 meaning empty, and 1 being cell AA, 2 being cell AB, and so on.


## JSON Format
Tiles are represented by letter coordinates, so AA is the top left cell, AB is the second cell on the first row, and BA is the first cell on the second row. No need to worry about more than 26 cells in a single tile sheet at this time.

{
    "AA": 
    {
        tags: ["rock", "lava", "etc"] // this will later be used for level design but isn't important right now
        type: "solid" // presently, "solid" is the only option, we'll introduce more tile types in the future
    }
}