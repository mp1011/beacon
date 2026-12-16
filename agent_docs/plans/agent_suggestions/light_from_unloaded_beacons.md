---
status: Not Started
---

# Beacon Light Stops When Its Region Unloads

## Goal
Decide how far a lit Beacon's light should carry in the streamed world.

## Context
- Region streaming unloads a region more than U (two screen widths, 40 tiles) from the player, and an unloaded region is solid to `TraceBeaconLight`.
- `LightMap.FalloffRadius` is twelve screen widths (240 tiles). So once the lit Beacon's region unloads, its light vanishes and the Dark Level around the player can jump to full dark.
- This follows the recorded decision in `plans/december_2026/initial_world_map/load_world/plan.md` ("Their light stops at the solid space outside the loaded regions"), so it needs the user's call before changing.

## Options
- Keep it.
- Trace light over every region of the world (`WorldStreaming.Regions`), loaded or not.
- Keep regions within a lit Beacon's reach loaded.
