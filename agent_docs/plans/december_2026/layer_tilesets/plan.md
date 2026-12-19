---
status: Done
plan_order:
  - plans/december_2026/layer_tilesets/01_tiles_mode_region_list.md
  - plans/december_2026/layer_tilesets/02_region_tile_set_list.md
  - plans/december_2026/layer_tilesets/03_draw_with_any_tile_set.md
  - plans/december_2026/layer_tilesets/04_game_uses_tile_sets.md
---

# GOAL
Allow a region to specify any number of tile sets.

# Acceptance Criteria
1. In the model for a tile region, allow it to contain an array of tile sets.
2. In the World Map Editor, when Tiles mode is selected, show both Main Layer regions and secondary regions in the list on the left
3. When a region is selected, show each of its tile sets.
4. Give the user the option to remove a tile set from a region
5. Give the user the option to add a new tile set to a region
6. When the world map is saved, the regions save with a reference to their tile sets.

# Decisions (from the user, 2026-12-18)
- **Scope:** the editor and the game. Tiles from any of a region's sets can be drawn, saved, and are loaded, drawn and collided with by the game and the light baker.
- **Removing:** refused while any tile in the region uses the set, saying how many do. `tiles` follows the same rule, so it cannot be removed while generated ground or water remains.
- **Draw target:** in Tiles mode the region selected in the left list is where drawing goes. It replaces the "Draw on" dropdown, and painting is limited to that region's bounds, for the Main Layer too.
- **Palette:** every set of the selected region is shown stacked in one scrolling panel, each with its name and a Remove button, then "Add Tile Set".

# Shared design
Agent proposals, for the subtasks to follow so that their work fits together.

- **What a tile set is:** a `<name>.pixels.json` directly in `src/Content`, whose keys are all two capital letters, with its `<name>.pixels.png`. This tells tile sets from sprite and HUD sheets, which share the suffix. `ground.json` is not one.
- **Tile numbers:** a tile stays one `int`: `slot * 1024 + cell`, where `cell` is today's id in its sheet (1 to 676, as keys are AA to ZZ) and `slot` picks the sheet. 0 is still empty. Slot 0 keeps today's ids, so existing files and test levels keep their meaning. A u16 in the files leaves room for 64 sets per region. One type in Core does the packing; nothing else does the arithmetic.
- **Slots in Core and in files** index the region's own list of sets (`TileRegion.Sheets`).
- **Slots in the editor** index one catalog of every known set, with `tiles` always 0, because the Main Layer is one grid shared by all regions. Save and open translate between the two, so removing a set never renumbers drawn tiles.
- **Invariant:** a region lists every set its tiles use. Where an edit other than painting brings in tiles of an unlisted set (a region drawn, moved or resized over them, the world rebuilt, or erasing to water in a region without `tiles`), that set is added to the region.

# Subtasks, in order
1. `01_tiles_mode_region_list.md`: the left list in Tiles mode chooses the region to draw in (AC 2).
2. `02_region_tile_set_list.md`: show, add, remove and save a region's tile sets (AC 1, 3, 4, 5, 6).
3. `03_draw_with_any_tile_set.md`: draw with tiles of any of the region's sets in the editor.
4. `04_game_uses_tile_sets.md`: the game and the light baker use them.

Finish 04 straight after 03: a world saved with tiles of another set does not load in the game, or build, until 04 is done.
