---
status: Done
---

# GOAL
The "pixel" art created by image generators is not actually made of individual pixels. We want to create a deterministic program that takes one of these images and outputs a new image of proper pixel art.

# Image to Process
- `src\Content\hero.png`

# Detail
- This will be a new project, a .NET Console application. Follow the same coding guidelines as the rest of the project.
- the console application accepts a path to the image, along with any other parameters which would be required to extract the image programatically
- the tool is meant to be called by an agent who may need to figure out the appropriate parameters
- the output image's name is always suffixed with '.pixels.png', for example hero.pixels.png

## Decisions (interview, 2026-12-05)
- **Output size:** one output pixel per art pixel (hero: about 128x192). The game keeps using `hero.png` for now; switching the game and `hero.json` to the 1:1 sheet is a separate suggestion plan.
- **Grid:** one global grid (square art pixel size, separate X/Y offset), auto-detected deterministically. The tool prints what it found plus runner-up sizes; `--pixel-size` and `--offset` override.
- **Colors:** each art pixel takes the median color of its cell's center; alpha becomes binary (threshold); then the image is reduced to a palette (deterministic median cut refined by k-means). `--colors N` or auto (smallest palette within an error tolerance).
- **Image library:** SixLabors.ImageSharp was chosen, then replaced during implementation by StbImageSharp + StbImageWriteSharp (public domain): ImageSharp 3.2+/4.x needs a license key for Release builds and 3.1.12 has open high-severity advisories.
- **Scope:** tool and tests only, plus a run on `hero.png` producing `src/Content/hero.pixels.png` for review.
- **Location:** `tools/Beacon.PixelSnap`, tests in `tests/Beacon.PixelSnap.Tests`, both in `Beacon.slnx`.
- **Debug:** `--debug` also writes `<name>.grid.png`, the source with the detected grid drawn over it.

## Requirements
1. `dotnet run --project tools/Beacon.PixelSnap -- <image>` writes `<image dir>/<name>.pixels.png` and prints a report (detected pixel size, offsets, grid confidence, runner-up sizes, output size, palette size, mean cell spread).
2. Same input and options give byte-identical output (no randomness, no clock).
3. Options: `--pixel-size <float>`, `--offset <x>,<y>`, `--colors <auto|0|N>` (0 = no palette reduction), `--tolerance <float>` (auto palette), `--alpha-threshold <0..255>` (default 128), `--debug`.
4. Bad arguments print usage and exit with code 2; a missing or unreadable image exits with code 1.
5. Follows the project's Models/Commands/DI conventions and global usings.

## Research
- The sprite doc measures `hero.png` at about 8 source pixels per art pixel, a 4x4 grid of 256x384 cells; background alpha is noisy (alpha 1), opaque = alpha >= 128.
- Grid detection: an edge-energy profile per axis (sum of premultiplied RGBA differences between neighbouring columns/rows). For a candidate period `p` and phase, the score is mean energy on the grid lines minus mean energy halfway between them. Multiples of the true period score low (their midpoints are also edges) and divisors score about half, so the true period wins.

## Implementation Plan
- `Models/Images`: `Rgba` (record struct), `RgbaImage` (width, height, pixels).
- `Models/Grid`: `PixelGrid` (pixel size, offsets), `GridCandidate` (size, offsets, score).
- `Models/Options`: `PixelSnapOptions`; `Models/Snapping`: `SnapResult`.
- `Commands/Images`: `LoadRgbaImage`, `SaveRgbaImage` (ImageSharp lives only here), `NameOutputPath`.
- `Commands/Grid`: `MeasureEdgeProfile`, `DetectPixelGrid`, `DrawGridOverlay`.
- `Commands/Sampling`: `SampleArtPixels`, `MeasureCellSpread`.
- `Commands/Palette`: `QuantizePalette`, `ChoosePalette` (auto size).
- `Commands/Cli`: `ParseArguments`, `SnapToArtPixels` (grid → sample → palette), `RunPixelSnap` (load → snap → save → report), `FormatReport`.
- `Composition/PixelSnapRegistration.AddPixelSnap`.

## Testing Plan
Tests use in-memory synthetic images: a small known pixel-art image upscaled by a known factor (integer and fractional) and offset, with noise and blurred edges added.
- `DetectPixelGrid`: finds the known size (within 0.1) and offsets for integer, fractional and offset upscales; a non-square image keeps one square size.
- `SampleArtPixels`: recovers the original art pixel by pixel from the noisy upscale; transparent cells come out (0,0,0,0).
- `QuantizePalette`: never produces more than N distinct colors; leaves an image with fewer colors alone; same input → same output.
- `ChoosePalette`: picks the smallest size within tolerance (an image built from 5 colors plus small noise → 5).
- `ParseArguments`: each option, defaults, and errors for bad values.
- `NameOutputPath`: `a/hero.png` → `a/hero.pixels.png`; `.pixels.png` and `.grid.png` naming.
- `RunPixelSnap`: end-to-end over a temp file: writes the output and the debug image, report mentions the detected size, and a second run is byte-identical.

## Verification Plan
- `dotnet test tests/Beacon.PixelSnap.Tests` passes; `dotnet build Beacon.slnx` is clean.
- `dotnet run --project tools/Beacon.PixelSnap -- src/Content/hero.png --debug` produces `hero.pixels.png` (about 128x192) that looks like clean pixel art when viewed upscaled, and `hero.grid.png` with the grid lying on the art pixels' edges.

## Outcome
- `hero.png` → `src/Content/hero.pixels.png`, 128x192: size 8, offset 7,7, 25 colors (RMS 7.83). Byte-identical across runs.
- Grid score on hero is low (0.07 against 0.06 for the runners-up): the generator's grid is irregular, but the overlay lines sit on the edges across the sheet. Per-cell detection is a suggestion: `agent_suggestions/pixel_snap_per_cell_grid.md`. Switching the game to the snapped sheet: `agent_suggestions/use_snapped_hero_sheet.md`.
- Heavy tests: none configured, so phase 8 was skipped.
- Details: `agent_docs/deep_dives/pixel_snap.md`.
