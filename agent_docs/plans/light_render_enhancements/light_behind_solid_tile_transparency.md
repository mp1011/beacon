---
status: Not Started
subtask_of: plans/light_render_enhancements/plan.md
---

# GOAL
Decide how layers behind a solid tile's transparent pixels are shaded.

# Status: overtaken, nothing left to do
Settled by `plans/december_2026/light_improve` (Done, 2026-12-17). Recommend cancelling; listed under "User actions" in `plan.md`.

- A solid tile now has a light value of its own: the smallest spread value of its empty neighbours (`SpreadLightWindow`), read through `MeasureLightDistance` / `MeasureTileBrightness`. The old "solid tiles have no traced path, so use straight-line brightness" gap no longer exists.
- `DrawTileLayers` shades each layer piece with `MeasureTileBrightness.Execute(lightTile)` of the Main Layer tile it covers, so a layer behind a solid tile takes that tile's spread light, as the design says (`tiles_and_light/readme.md`, "Tile Shading", transparent pixels).
- Only reopen it if a playtest shows a layer behind a transparent wall pixel looking wrong against the room it faces.
