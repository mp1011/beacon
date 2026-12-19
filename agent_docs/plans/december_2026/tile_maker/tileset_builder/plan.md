---
status: Done
plan_order:
  - plans/december_2026/tile_maker/tileset_builder/01_new_tileset.md
  - plans/december_2026/tile_maker/tileset_builder/02_open_tileset.md
  - plans/december_2026/tile_maker/tileset_builder/03_edit_metadata.md
  - plans/december_2026/tile_maker/tileset_builder/04_insert_tiles.md
  - plans/december_2026/tile_maker/tileset_builder/05_save_tileset.md
---

# GOAL
Extend the Tile Maker to be able to edit a full tileset

# Acceptance Criteria
1. The Tile Maker has a File menu with a "New" and "Open" option
    - "Open" brings up a file picker for "src\Content" limited to "png" files
    - clicking "New" will prompt the user for a name and a size (in tiles) of the new tileset
2. A new panel is included on the right, which shows the existing tileset
    - this has a "Tiles X" and "Tiles Y" indicating how many tiles are in the image. The user may change this.
    - clicking a tile shows its metadata (as defined in the .json file) below, allowing the user to change it
3. Clicking any tile in this panel (whether its empty or not) shows it as selected by drawing a border around it.
4. The Tile Maker control panel no longer has a "Copy" button, instead it has an "Insert into Tile Set"
    - this pastes the tile into the tileset starting at the selected tile. The option is grayed out unless there is room to fit the new tiles
    - if any tiles in the tileset aren't empty, the user is given a warning asking if they want to overwrite tiles
5. The Tile Maker has a "Save" menu option, this will save the image, and the corresponding tile json file. Empty tiles are drawn transparent.
