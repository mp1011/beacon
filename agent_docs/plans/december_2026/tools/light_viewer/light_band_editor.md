---
status: Done
subtask_of: plans/december_2026/tools/light_viewer/plan.md
---

# GOAL
Expand the "View Light Levels" mode so that it can adjust band sizes as well.

# Scope
- dark level bands are global and saved to `src\Content\Config\dark_level_bands.json`
- the only thing the user can set here is the "upToDistance" property of each band

# Acceptance Criteria
1. In "View Light Level", the user will see a set of slider controls on the right indicating the "Up to Distance" property of each darkness band
2. When changed, the light preview automatically changes
3. When the map is saved, if the dark level bands were adjusted, the values are saved to `src\Content\Config\dark_level_bands.json`

## Context
- Editor: "View Light Levels" in `deep_dives/world_map_editor.md`. Bands: Core's `DarkLevelBands` / `ParseDarkLevelBands`, whose singleton `FindDarkLevel` (level colors) and `DrawWorldBeacons` (reach circle) read, so changing it changes the preview.

## Research
- `ParseDarkLevelBands` refuses bounds that do not ascend and a `killDistance` at or past the first bound; the last band has no bound. So the editor must never save such values: a slider stops one whole tile short of its neighbours (and above `killDistance`). Five sliders for six bands.
- The band file is also tuned by hand and holds values the editor does not show, so a save changes only `upToDistance` in the file as it is on disk, and only when a slider changed something.
- `EditorForm.ShowState` already renders the light again in this mode, and retraces nothing when only bands change.

## Implementation Plan
- `EditorState.DarkBandsPath` and `DarkBandsEdited`, set by `OpenWorld`.
- `SetDarkBandBound` (level, distance): clamps between the neighbours, marks `Dirty` and `DarkBandsEdited`.
- `SaveDarkLevelBands`, run by `SaveWorld` before the settings: writes the bounds when edited, keeping everything else and the line endings. A file it cannot update is an `IOException`, which the form reports, and the document stays unsaved.
- `DarkBandsPanel`: a slider and value per bounded band, shown on the right in this mode only. The arrow keys move a focused slider, not the map.

## Testing Plan
- `SetDarkBandBoundTests`: sets and marks unsaved; clamps to both neighbours and the kill distance; no room, same value, the unbounded band and a bad level change nothing.
- `SaveDarkLevelBandsTests`: changes only the bounds; keeps line endings; an unedited file is untouched; a broken file throws `IOException` and stays edited.
- `SaveWorldTests`: saves edited bands; stays dirty when they cannot be written. `OpenWorldTests`: path set, edited flag cleared.
- `RefreshLightLevelsTests`: a changed bound changes a tile's color.

## Verification Plan
- Editor tests and `run-checks.sh --skip-tests` pass; the real form is driven from a scratch program against a copy of the content.

## Implementation Notes (2026-12-21)
- Implemented as planned. The sliders run to 750 tiles (further if the file holds more). The generation settings stay visible beside them.
- Driven through the real form and DI graph on a copy of the content: the panel shows only in this mode, a move re-renders in about 90 ms, a slider pushed past its neighbour stops one short, and saving changed only the two edited `upToDistance` lines.
- Heavy tests: none are configured, so that phase was skipped.
