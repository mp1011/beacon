---
status: Not Started
---

# PixelSnap: sheets of separate elements

## Goal
PixelSnap can turn a generator-made sheet of separate elements on a transparent background, such as `src/Content/hud.png` (hearts, lighthouse, tiles, border pieces, digits), into true pixel art without losing features.

## Context
- See `agent_docs/deep_dives/pixel_snap.md`. Neither existing mode fits: the single global grid assumes all art shares one phase, and `--tiles` needs a regular layout with separators.
- The generator drew each element on its own grid. On `hud.png` (1774x887) the global run gives size 15.95, offset 4.2,14.5, score only 0.17, 111x56.
- That output loses features: the teal curve and vertical strip of the left corner piece are gone, and several digits have stray blue pixels. Forcing other sizes or offsets only moves the damage (screws and stars on the three square tiles).
- `--pixel-size 7.45` keeps the features, but it samples at about twice the art resolution (238x119), so it is not true pixel art.
- Measured on hand-cropped elements run one at a time:
  - Scores rise to 0.25-0.61 and the offsets all differ. The corner piece, the plain tile and the dotted tile come out clean.
  - Most sizes fall between 15 and 16.3.
  - Detection alone is unreliable on small or plain elements: the horizontal bar gave 7.57, the vertical bar 8.17, the `0` 7.46, the lighthouse 12.15. So the size must be shared by the sheet, and only the offset fitted per element.

## Requirements
1. A new mode, selected by a flag (suggested: `--sprites`), snaps each separate element on its own grid offset.
2. Elements are found from the transparency: connected regions of pixels at or above `--alpha-threshold`. Specks smaller than one art pixel are ignored.
3. One pixel size is used for the whole sheet: `--pixel-size` if given, otherwise the size whose best per-element offsets score highest in total.
4. `--offset` is rejected together with the new flag.
5. The output is one `<name>.pixels.png` with transparent background. Each element sits near its source position divided by the pixel size, keeps its whole snapped size, and does not overlap another element.
6. The palette is chosen once over all elements.
7. The report lists the pixel size and each element's output rectangle (x, y, width, height), so game code can address them.
8. Output is deterministic, and the existing single-grid and `--tiles` modes produce the same output as before.

## Implementation Plan
- Add a command that finds element bounds, and reuse `MeasureEdgeProfile`, `ScoreGridAxis`, `SampleCells` and `ApplyPalette` on each element.
- Crop with a margin of transparent pixels so the outline edge counts toward the grid score.
- First prototype the shared-size choice on `hud.png`. If one size cannot keep the features of all elements, stop and ask the user before adding per-element sizes.
- Update `agent_docs/deep_dives/pixel_snap.md` and `agent_docs/02_project_structure.md`.

## Testing Plan
Use synthetic images (as `SyntheticArt` does), never `hud.png`.
- Several seeded elements upscaled by one size with different offsets on a transparent canvas: each output rectangle matches its source art pixel for pixel.
- One element too plain to fix the size on its own is still snapped with the sheet's size.
- A speck below one art pixel produces no element.
- `--sprites` with `--offset` exits 2 with usage on stderr.
- The reported rectangles match the positions of the elements in the written image.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test tests/Beacon.PixelSnap.Tests` pass.
- `dotnet run --project tools/Beacon.PixelSnap -- src/Content/hud.png --sprites --debug`: at 4x or more, the left corner piece has its teal curve and strip, the plain tile has four screws, the dotted tile has all its dots, and the digits have no stray colors.
