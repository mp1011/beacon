---
status: Not Started
subtask_of: plans/editor_improvments/plan.md
---

# GOAL
Stop the Region Editor from silently breaking the game: renaming a HUD region that code looks up by name (`HudRegions`) stops the HUD drawing.

# Current state
- `LayOutHud` looks every region up with `sheet.Regions[HudRegions.X]`, so a missing name throws a bare `KeyNotFoundException` the first time the HUD is laid out, naming the key but not the sheet or the rename. Nothing is checked at load or in `tools/Beacon.RegionEditor`.
- The names are the constants of `HudRegions` (`src/Beacon.Core/Models/Hud/HudRegions.cs`).

# Notes
Options: the editor warns when a renamed region is one the game uses, or the game fails at load with a message naming the missing region.
