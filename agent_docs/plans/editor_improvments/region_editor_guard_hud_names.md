---
status: Not Started
subtask_of: plans/editor_improvments/plan.md
---

# GOAL
Stop the Region Editor from silently breaking the game: renaming a HUD region that code looks up by name (`HudRegions`) stops the HUD drawing.

# Notes
Options: the editor warns when a renamed region is one the game uses, or the game fails at load with a message naming the missing region.
