---
status: Ready for Review
---

# GOAL
Change how "auto tile" functions in the Tile Editor and in the World Map Editor

# Acceptance Criteria
1. In the tile editor, there no longer is an "Auto Group" text box
    - this setting is also removed from the tile json
2. In the tile editor, there no longer are the Auto Top, Auto Bottom, Auto Left, and Auto Right text boxes
3. Instead, there is an "Auto Tiles X" and "Auto Tiles Y" numeric input, which may be blank, or a positive integer
    - if one of these has a positive value, the other must too.
4. These settings apply only to the upper left tile of any group
    - in the world map editor, this defines an auto region, starting with this tile and using "Auto Tiles X" and "Auto Tiles Y" to determine which tiles go together
    - this intentionally is less powerful than the original method which allowed multiple choices for a side, but this system is much simpler to work with.
5. The tiles which used the old "auto tile" system are adjusted to define Auto Tiles X and Y to match the current behavior.

# Decisions (from the user, 2026-12-23)
- **Alignment:** a drawn tile continues the pattern from its neighbors, not from a fixed world grid. Tiles already drawn in `start_island` use every offset.
- **Grass:** a 2x1 region at AC. The end caps BC and BD have no auto settings and are drawn as selected.
- **Half-filled fields:** a count typed beside a blank box sets that one to 1, and leaving a box blank clears the other.

Defaults chosen without asking:
- JSON fields are `auto_tiles_x` and `auto_tiles_y`.
- Any tile of a region can be the selected one, not only the upper left.
- Neighbors that disagree: the tile most of them ask for, at random on a tie, and a click swaps tied choices, as before.
- A side one tile long has no pattern, as the old rules had blank lists there.
- A region that leaves the sheet, holds a tile with no type or overlaps an earlier one is skipped; Tile Maker shades it.

# Regions replacing the old rules
- `ground`: AA 2x2, AC 2x1, CA 1x2, CB 1x2
- `temple`: AA 2x2, AC 2x2, AE 2x1

Every old side list names the tile its region gives. The regions also fill four gaps: `ground` BA had no left or right, and AC and AD no left.

# Testing
Unit tests cover parsing, choosing and painting tiles, saving, the region checks and the two boxes. There is no heavy suite. The look of both windows needs a manual check.
