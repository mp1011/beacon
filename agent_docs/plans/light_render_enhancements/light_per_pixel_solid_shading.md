---
status: Not Started
subtask_of: plans/light_render_enhancements/plan.md
---

# Per-pixel shading of solid tiles

## Goal
Shade solid Main Layer pixels by their own straight-line distance to the Beacon, as the design document says, instead of one flat colour per tile.

## Context
- `documentation/design_documents/tiles_and_light/readme.md`: "non-transparent pixels on the Main Layer are shaded based on straight line distance to the nearest Beacon".
- Phase 1 (`plans/december_2026/light_mechanic_phase1`) chose flat per-tile shading at the tile centre (`MeasureTileBrightness`).
- Options: a GLSL fragment shader with the Beacon position as a uniform (WebGL path through raylib), or gradient quads from per-corner brightness.

## Requirements
1. A solid tile's pixels darken smoothly with distance; there are no per-tile steps.
2. Empty tiles stay flat per tile (light path value).

## Testing Plan
Pull the per-pixel brightness formula into a Core command and test it at sample pixels. Check the shader wiring by eye.
