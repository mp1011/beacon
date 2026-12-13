---
status: Not Started
subtask_of: plans/editor_improvments/plan.md
---

# PixelSnap: Detect the Grid per Sprite Cell

## Goal
PixelSnap handles generator images whose art pixel grid drifts from one sprite cell to the next, by detecting the grid separately in each cell of a given sheet layout.

## Context
- `tools/Beacon.PixelSnap` detects one global grid (decided in the pixel_images interview). On `hero.png` the best grid scores only about 0.07 against 0.06 for the runners-up, and some features are half an art pixel off the global grid (`agent_docs/deep_dives/pixel_snap.md`).
- Only worth doing if a sheet comes out visibly wrong; `hero.pixels.png` looked clean.

## Requirements
1. `--cell <w>x<h>` detects size and offset per cell (optionally sharing one size), samples each cell, and assembles the cells into one sheet with a fixed number of art pixels per cell.
2. The report lists each cell's grid and score.

## Implementation Plan
Run `DetectPixelGrid` on each cell's sub-image, using the global size as a hint; fix the art pixels per cell at `round(cell / size)`.

## Testing Plan
A synthetic sheet whose cells use different offsets (`SyntheticArt`): each cell's art is recovered exactly.

## Verification Plan
`dotnet test tests/Beacon.PixelSnap.Tests` green; compare `hero.pixels.png` with and without `--cell 256x384`.
