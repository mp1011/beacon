# PixelSnap: AI "pixel art" to true pixel art

`tools/Beacon.PixelSnap` is a console tool (plans `december_2026/pixel_images`, `pixel_snap_tile_sheets`). It turns an upscaled, generator-made "pixel art" image into one output pixel per art pixel, written next to the input as `<name>.pixels.png`. It is meant to be run by an agent, who reads the report and may rerun with overrides.

```
dotnet run --project tools/Beacon.PixelSnap -- src/Content/hero.png [--debug] [--pixel-size 8] [--offset 7,7] [--colors auto|0|N] [--tolerance 8] [--alpha-threshold 128]
dotnet run --project tools/Beacon.PixelSnap -- src/Content/hero-slash.png --match src/Content/hero.pixels.png --match-region 0,0,32,48
dotnet run --project tools/Beacon.PixelSnap -- src/Content/tiles.png --tiles 8x8 [--tile-size 16] [--tolerance 5] [--debug]
```
Exit codes: 0 ok, 1 the image could not be read or written or does not hold the `--tiles` layout, or the `--match` sheet could not be read or matched, 2 bad arguments (usage goes to stderr).

## Pipeline (`SnapToArtPixels`)
1. **Grid** (`DetectPixelGrid`): one global square grid. `MeasureEdgeProfile` sums the premultiplied RGBA change across each column/row boundary (premultiplied, so the generator's alpha-1 background noise adds nothing). `ScoreGridAxis` scores a size and offset as *the share of edge energy caught within a triangular window (half-width 2px, at most half the size) around the lines, minus the share of boundaries the windows cover*, i.e. energy above chance.
   - Why this score: "lines minus midpoints" ties the true size with its odd multiples (their midpoints fall between real edges), and "lines minus the strongest in-between position" lets tiny sizes win once edges are blurred over about 3px. Above-chance capture handles both: denser grids cover everything and net about 0, and multiples miss the edges between their lines.
   - Search: sizes 2..min(64, shorter side / 8) every 0.05 with offsets every 0.25, then ±0.05 around the best every 0.01 with offsets every 0.05. Values are rounded to 2 decimals and ties go to the earliest, so the output is deterministic. X and Y scores add up.
2. **Sample** (`SampleArtPixels`): one cell per grid cell whose center is inside the image. Only the middle half of each cell (margin 0.25) is read; the cell is opaque if most samples reach the alpha threshold, and then takes the per-channel median at alpha 255.
3. **Palette** (`QuantizePalette`, `ChoosePalette`): a variance-based median cut (split the box/channel with the largest weighted spread at its Otsu point, so a tight cluster is not halved), then 10 k-means passes. `auto` picks the smallest size (up to 64) whose RMS error per channel is at most `--tolerance`.

## Reading the report
- The score is relative. On `hero.png` the best is size 8, offset 7,7, scoring about 0.07 against 0.06 for the runners-up (7.6, 16, ...). Synthetic, regular upscales score much higher. A low margin means the generator's grid is irregular (some features are drawn half an art pixel off), not that detection failed. Check `--debug`'s `<name>.grid.png` (source over dark grey, magenta lines): the lines should sit on color edges across the whole image.
- `hero.png` → 128x192, 25 colors at RMS 7.83 (default tolerance 8), and it looks clean at 4x.

## Adding animations to an existing character (`--match`, `ConvertMatchedImage`)
Always pass `--match <finished sheet> --match-region x,y,w,h` for these. The default run finds the grid the generator drew on, which says nothing about how large the character is: a new sheet usually comes out at another scale (`hero-crouch-slash-draft.png` is detected at 3.86, more than twice too large).

- **The region is a frame showing the same pose as the image's first sprite**; copy its `region` from the sheet's JSON. A crouch matched to a standing frame comes out too large. That is why the region has no default.
- The pixel size is the height of the image's first sprite over the height of the sprite in the region. Sprites are connected opaque pixels (`FindFirstSprite`, nearest the top-left, specks left out). A row starts at the top of that sprite, so it comes out at exactly the reference's height; the pipeline then runs as with `--pixel-size`. `--offset` replaces the row placement.
- `hero-crouch-slash-draft.png` against `hero2.pixels.png` region `0,48,32,48` (crouch): 8.75, 28 px tall. `hero-slash.png` against `hero.pixels.png` region `0,0,32,48` (idle): 9.41, 34 px tall, the size once picked by hand.
- Matching the size of the head was tried and dropped: the generator changes the proportions, so a right-sized head gave a crouch 32 px tall.

## Tile sheet mode (`--tiles`, `SnapTileSheet`)
For generator-made tile sheets, where one global grid does not work: detection locks onto the dark separator lines between tiles (`tiles.png` gave a quarter-tile "pixel"), and even a forced size drifts against the tiles and bleeds separator color into their edges. Here the art pixel count per tile is known, so nothing is detected.

1. **Separators** (`MeasureSeparatorLines`): a column or row separates if at least 75% of it is within 24 per channel of its median color and that color's luma is under 64.
2. **Interiors** (`FindTileInteriors`): per axis, a separator counts for boundary `k` if its center is within 4% of the tile pitch (at least 3px) of `k * length / count` and it is no wider than 8% of the pitch (at least 6px). So dark tile art elsewhere is ignored. With no separator between tiles, the axis is split into equal cells.
   - The layout is refused when only some boundaries have a separator, or when the image has a complete set for a count that does not divide the requested one. Without the second rule, `3x3` on an 8x8 sheet finds nothing near its boundaries and would be split into equal cells.
   - Separators wider than the limit are not seen, and the sheet is then split into equal cells. The report's interiors (and `--debug`) show it: they touch each other with no gap.
3. **Sample** (`SampleCells`, shared with the single-grid path): each interior is its own `n x n` grid, with art pixels `width / n` by `height / n`.
4. **Palette** (`ApplyPalette`): once, over the assembled sheet, so tiles share colors.

`tiles.png` (1254x1254, 8x8) gives 128x128: 62 colors at `--tolerance 5` (RMS 4.96). Features the generator did not draw on a 16x16 grid (the plus-shaped stars, the polka dots) come out lopsided and need hand touch-up.

## Image I/O
StbImageSharp + StbImageWriteSharp (public domain), used only in `LoadRgbaImage`/`SaveRgbaImage`. SixLabors.ImageSharp was chosen in the interview but dropped: 3.2+ and 4.x need a license key for Release builds, and 3.1.12 has open high-severity advisories (NU1903).

## Tests
`tests/Beacon.PixelSnap.Tests` build synthetic images (`SyntheticArt`: seeded random art, upscaled with fractional sizes and offsets, 3x3 blur and noise; `Sheet` frames tiles with separator lines), so no test needs `hero.png` or `tiles.png`.
