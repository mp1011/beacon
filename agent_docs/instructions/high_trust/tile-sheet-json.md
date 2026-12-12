# GOAL
Produce `<name>.json` next to a pixel graphic, describing its 16 px tiles.

Run (from the repo root), passing the PNG path:

```sh
python .claude/skills/tile-sheet-json/generate_tile_json.py src/Content/tiles.pixels.png
```

- Cells are keyed by letter coordinates: `AA` top-left, `AB` next cell right, `BA` first cell of row two (max 26x26).
- Every cell gets an entry, default `{"tags": [], "type": "solid"}`. `"solid"` is the only type for now; tags are free-form for level design.
- Re-running keeps existing entries (hand-edited tags/types) and adds only missing cells.
- Image sides must be non-zero multiples of 16, otherwise the script exits with an error.
- Tests: `cd .claude/skills/tile-sheet-json && python -m unittest`.
