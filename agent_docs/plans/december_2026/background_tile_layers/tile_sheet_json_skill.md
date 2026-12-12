---
status: Done
subtask_of: plans/december_2026/background_tile_layers/tile_sheet.md
---

# Tile sheet JSON generator skill

## Goal
Running an agent skill on any pixel graphic (e.g. `src/Content/tiles.pixels.png`) produces a sibling `.json` file describing its tiles, so tile sheets can be used by the game. `src/Content/tiles.pixels.json` exists when this is done.

## Context
- Parent: `tile_sheet.md`. Mirror how the sprite-sheet JSON skill works (see `agent_docs/deep_dives/sprite_animation.md` and `.claude/skills/`).
- Cells are named by letter coordinates: `AA` top-left, `AB` second cell of the first row, `BA` first cell of the second row. Up to 26 columns/rows.
- Decision: write an entry for **every** cell in the grid (including blank ones), default `{"tags": [], "type": "solid"}`. Re-running must preserve hand-edited entries.
- Format (valid JSON, quoted keys): `{ "AA": { "tags": ["rock"], "type": "solid" } }`. `"solid"` is the only type for now; tags are for future level design.

## Requirements
1. A skill under `.claude/skills/` generates `<name>.json` next to a given pixel graphic, one entry per cell, in the format above.
2. Tile size is 16 px; the grid is derived from the image size.
3. Re-running keeps existing entries' tags/type and only adds missing cells.
4. `src/Content/tiles.pixels.json` is generated and checked in.

## Implementation Plan
Follow the existing sprite-sheet skill's structure (skill file + instruction doc + any helper script). Prefer a deterministic script over agent-written JSON.

## Testing Plan
- Given a 48x32 test PNG (3x2 cells), the generator outputs exactly keys AA,AB,AC,BA,BB,BC each with `type: "solid"` and empty `tags`.
- Given an existing JSON with `AB` tagged `["lava"]`, re-running leaves that tag intact and adds missing cells.
- A non-multiple-of-16 image is rejected with a clear error.

## Verification Plan
Run the skill on `src/Content/tiles.pixels.png`; open the resulting JSON and confirm a key per cell. `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
