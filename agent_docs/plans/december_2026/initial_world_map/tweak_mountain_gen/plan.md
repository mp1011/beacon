---
status: Ready for Review
---

# GOAL
The mountain generation looks good with default settings, but not when we adjust the world size.

# Detail
There was a separate "sea floor" setting which we don't need. There should not be ANY flat area (meaning we don't really want a "number of mountains") settings. We do want a a lowest and highest Y for the mountains.

# Research
- Flat ground came from the sea floor (wherever no mountain reached), from a fixed mountain count that did not follow the width, and from the `minSurfaceY`/`maxSurfaceY` clamp (plateaus).

# Context
- `tools/Beacon.WorldMapEditor/Commands/Generation/`: `DrawMountains`, `GenerateWorldSurface`, `ValidateWorldGenerationSettings`.
- The editor counts saved region tiles that differ from the generated ones as drawn, so existing `.region` files keep the old terrain until a setting is changed in the editor.

# Implementation Plan
- Settings: `highestY` and `lowestY` replace `minSurfaceY`, `maxSurfaceY`, `seaFloorY`, `mountainCount`, `mountainMinSpacing`, `mountainHeightMin` and `mountainHeightMax`.
- Mountains are laid end to end across the whole width, valley to peak to valley. Peaks are drawn from the top of the range and valleys from the bottom, so every column is on a slope.
- No clamp: mountains are drawn inside the range by the most the roughness can add (twice its amplitude). The amplitude may be at most an eighth of the range.
- `peakSharpness` must be at least 1 (below 1 flattens the peaks) and no longer flattens the valleys.

# Testing Plan
- Unit tests for `DrawMountains`, `GenerateWorldSurface` (no long flat run at any width, stays in range, step limit) and the settings rules, parser and formatter.

# Follow-up: natural shapes
Some mountains still looked like triangles: `maxStep` was shaving steep ones into straight lines.
- Midpoint displacement replaces the value noise; one `roughness` setting replaces `roughnessAmplitude`, `roughnessWavelength` and `roughnessOctaves`.
- Mountains too steep for `maxStep` are widened, up to `mountainWidthMax`. This also replaces the margin that kept roughness inside the range with folding at the limits.
