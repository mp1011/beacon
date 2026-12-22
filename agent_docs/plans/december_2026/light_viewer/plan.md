---
status: In Progress
---

# GOAL
In the World Map Editor, add a new mode, "View Light Levels", which shows the darkness level of each tile.

# Acceptance Criteria
1. In the World Map Editor, a new mode "View Light Levels" is available
2. When this mode is selected, the Beacons list in the lower left gets checkboxes near each entry.
3. Only main layer solid and window tiles are drawn in this mode
4. All other tiles are color coded by which darkness level is at that tile
    - The checkboxes determine which Beacon is on for the light calculations
    - Level 0: white
    - Level 1: green
    - Level 2: yellow
    - Level 3: orange
    - Level 4: red
    - Level 5: black
## Context
- Editor: `tools/Beacon.WorldMapEditor` (see `deep_dives/world_map_editor.md`). Light: `deep_dives/beacon_light.md`.
- `EditorMode` drives the Mode menu (`EditorForm.ModeMenu`, labels from `ToString()`), the canvas gestures (`WorldCanvas`), and the drawing Commands (`DrawWorldView`, `DrawSecondaryTiles`, `DrawMainLayerFade`, `DrawWorldBeacons`).
- Core already has the whole light pipeline: `TraceLightWindow` + `SpreadLightWindow` (needs `LightSpreadTuning` from `Config/light_spread.json`), `LightMap` (min over windows) and `FindDarkLevel` (bands of `dark_level_bands.json`, 6 levels, 0 brightest, 5 the unbounded last band).
- Core's `BuildSolidWindow` works on `TileRegion`s + `TileMap.Sheets`, which the editor does not hold; the editor keeps one `WorldTiles` grid with catalog-slot tile numbers.

## Research
- **Source of light**: the editor does not read `beacons.light` (stale as soon as anything is edited). It traces live with Core's `TraceLightWindow` + `SpreadLightWindow`, as the baker does, against the editor's current world. One Beacon takes about a second in Debug, so each Beacon's (solid window, light window) pair is cached and retraced only when its solid window changes.
- **What is solid**, matching the game: a tile outside every main region is solid (the game stores nothing there); inside a main region a tile blocks light only when its type is `Solid` (window, water, platform, background pass light, as in `BuildSolidWindow`). A region tile outside the generated world is empty (the region file stores it so).
- **Dark level**: `FindDarkLevel` over a `LightMap` whose windows are the checked Beacons' windows. No checked Beacon → every tile is level 5.
- **Which Beacons are on**: `EditorState.LitBeacons`, a set of Beacon tiles, a view setting never saved. It starts as the first (start) Beacon, the one the game lights. Moving a Beacon carries its check; deleting one drops it.
- Drawing: a one-pixel-per-tile bitmap of the whole world (`WorldImages.LightLevels`, about 1.7 M tiles for the shipped world) holds the level colors, with solid and window tiles of the Main Layer in their flat overview color. Below `ArtScale` it is drawn scaled; from there up it is drawn scaled and the solid and window tiles' art is drawn over it. Secondary Regions are not drawn (they are not drawn outside Tiles mode already).

## Implementation Plan
- `EditorMode.ViewLightLevels`; `NameEditorMode` gives the menu label ("View Light Levels").
- `EditorState.LitBeacons`; `SetBeaconLit` (check/uncheck by index); `ContinueBeaconDrag` carries the check, `DeleteWorldBeacon` drops it; `OpenWorld` starts it at the first Beacon and parses `light_spread.json`.
- `FindWorldTileType` (tile number → its type via the catalog), `BuildEditorSolidWindow` (state, origin, size → `bool[]`), `LightEditorBeacons` (retrace changed checked Beacons into the `EditorBeaconLight` cache; set `LightMap.Windows`), `RenderLightLevels` (whole-world bitmap; `LevelColors`), `RefreshLightLevels` (the two, into `WorldImages.LightLevels`).
- `DrawWorldView` uses the light bitmap in the new mode and draws only Solid/Window art over it.
- Views: Mode menu label; `BeaconsPanel` swaps its list for a `CheckedListBox` in the mode; `WorldCanvas` only pans in the mode (left and right drag pan); `EditorForm.ShowState` refreshes the light in the mode.

## Testing Plan
- `NameEditorModeTests`: ViewLightLevels → "View Light Levels"; others unchanged.
- `SetBeaconLitTests`: checking/unchecking adds/removes the Beacon's tile in `LitBeacons`, never marks dirty; out-of-range index ignored.
- `ContinueBeaconDragTests` / `DeleteWorldBeaconTests`: a lit Beacon stays lit after moving; deleting drops it.
- `OpenWorldTests`: after opening, `LitBeacons` holds just the first Beacon.
- `FindWorldTileTypeTests`: empty → null; a tile of another set → that set's type.
- `BuildEditorSolidWindowTests`: outside every region solid; Solid-type tile solid; Window/empty tile in region open.
- `LightEditorBeaconsTests`: checked Beacon in an open region lights tiles near it (finite `LightMap` length); unchecked contributes nothing; unchanged world reuses the same window instance; a changed tile retraces.
- `RenderLightLevelsTests` (bitmap pixels): a solid and a window tile keep their flat color; an empty tile next to a lit Beacon is level 0 white; with no Beacon on every open tile is black; a tile in a farther band gets that band's color (test bands from `TestEditing.BandsJson`, not shipped values).
- `DrawWorldViewTests`: in the new mode, zoomed out it shows the light bitmap; zoomed in it draws Solid/Window art and the level color for other tiles (whose art it skips).

## Verification Plan
- `dotnet test tests/Beacon.WorldMapEditor.Tests` passes; `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual (user): run the editor, choose Mode → View Light Levels, toggle Beacon checkboxes, see the colors change.

## Implementation Notes (2026-12-21)
- Implemented as planned; `dotnet test tests/Beacon.WorldMapEditor.Tests`: 424 passed (42 new or extended tests). Deep dive: "View Light Levels" in `deep_dives/world_map_editor.md`.
- Headless smoke on the shipped world through the real DI graph (OpenWorld → RefreshLightLevels): bands step out from the start Beacon as expected, tiles outside regions are level 5, walls block light. About 0.8 s the first time, about 170 ms per refresh when nothing needs tracing. The second and third shipped Beacons stand outside every region, so they light nothing (as in the game).
- Heavy tests: none are configured, so that phase was skipped.
- **Not set to Ready for Review**: `run-checks.sh --skip-tests` fails only on the Duplication Check (`Orc.cs` ↔ `Scittertooth.cs`), and `dotnet test` fails `ShippedScittertoothBiteTests` and `TheRealStructureDocMatchesTheRepository` (the doc does not list the new Scittertooth, movement and content files). All three come from the WIP enemy commit, which this plan does not touch.
- Manual check still needed (user): Mode → View Light Levels; tick or untick Beacons in the lower-left list; drag to pan.
