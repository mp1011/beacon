---
status: Done
---

# PixelSnap: Clean Up Tile Sheets

## Goal
One PixelSnap command turns a generator-made tile sheet such as `src/Content/tiles.png` into a gapless sheet of exact 16x16 tiles with one shared palette.

## Context
- `src/Content/tiles.png` is 1254x1254 RGB: 8x8 tiles at a pitch of about 156.75px, each framed by dark separator lines 3-5px wide (outer border included). Interiors are 152-154px, so an art pixel is about 9.5px.
- PixelSnap as of 2026-12-10 cannot do this alone (`deep_dives/pixel_snap.md`):
  - Detection locks onto the separators: it picks size 39.14 (a quarter tile) and writes 32x32.
  - `--pixel-size 9.8 --offset 0,0` gives 128x128, but one global grid drifts against the tiles and separator color bleeds into tile edges.
- A throwaway prototype with the unmodified tool gave a clean 128x128 sheet: crop each tile inside its separators, snap each to 16x16 with `--colors 0`, stitch, then quantize the whole sheet once. Tolerance 8 gave 38 colors (RMS 7.72); tolerance 5 gave 62 (RMS 4.97).
- Known limit: very small features (the plus-shaped stars, the polka dots) come out lopsided, because the generator did not draw them on a 16x16 grid. They need hand touch-up.
- Related: `agent_suggestions/pixel_snap_per_cell_grid.md` (per-cell *detection* for sprite sheets). This plan fixes the art pixel count per cell instead, and does not depend on it.
- `background_tile_layers/tile_sheet.md` is the intended consumer of the output.

## Requirements
1. `--tiles <columns>x<rows>` turns on tile sheet mode; `--tile-size <n>` (default 16) is the output art pixels per tile side.
2. Separator lines are found automatically and excluded from sampling. A sheet without separators is split into equal cells.
3. The output is exactly `columns * n` by `rows * n`, with no space between tiles.
4. One palette is chosen over the assembled sheet, honoring `--colors` and `--tolerance`.
5. The report lists each tile's interior rectangle. `--debug` draws the interiors and their art pixel grids.
6. A requested layout that cannot be found in the image (for example, separators that disagree with `--tiles`) exits 1 with a message. `--pixel-size` or `--offset` together with `--tiles` exits 2.
7. Behavior without `--tiles` is unchanged.

## Implementation Plan
- `Commands/Tiles/FindTileInteriors`: per axis, a separator is a run of lines that are mostly one dark, uniform color across the whole image, lying near a multiple of `length / count`. Interiors are the spans between them. With no separators, use equal division. Guard against dark tile art being read as a separator by requiring the near-multiple position and a small maximum width.
- Sample each interior as its own `n x n` grid with art pixel size `width / n` by `height / n`. This needs separate X and Y sizes, which the square `PixelGrid` does not have.
- Assemble the sampled tiles, then reuse `ChoosePalette` / `QuantizePalette` unchanged.
- Update `ParseArguments.Usage` and `deep_dives/pixel_snap.md`.

## Research
- Separators in `tiles.png`: median luminance 20..50, at least 70% of each line within 24 of that median, 3-5px wide, centers within about 2px of `k * 1254 / 8`. Dark art rows (for example y=1005) are brighter or away from those positions.
- Requirement 6 needs more than "some boundaries are missing": 3x3 on an 8x8 sheet finds no separator near any boundary and would fall back to equal division. So a complete separator lattice whose count does not divide the requested one is also a mismatch.
- `--tile-size` without `--tiles` has no meaning, so it exits 2.

## Context
- `Commands/Cli/RunPixelSnap` was at the four-dependency limit; the two modes become `ConvertImage` and `ConvertTileSheet`.
- `SampleArtPixels` assumes square cells; its cell reading moves to `SampleCells`.

## Testing Plan
Synthetic sheets built with `SyntheticArt`, observed through the output image, report and exit code:
- Blurred, noisy sheet with dark separators and unequal fractional interiors: every tile's art is recovered exactly and no separator color appears in the output.
- Same without separators: same result.
- Tiles containing dark rows and columns: interiors are still found correctly.
- Two tiles with near-identical colors: they share one palette entry.
- Layout mismatch exits 1; conflicting options exit 2.

## Verification Plan
`dotnet test tests/Beacon.PixelSnap.Tests` is green. `dotnet run --project tools/Beacon.PixelSnap -- src/Content/tiles.png --tiles 8x8 --tolerance 5` writes a 128x128 `tiles.pixels.png` that looks right at 8x: no dark fringes on tile edges.
