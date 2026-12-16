---
status: Done
---

# GOAL
Allow the user to place Beacons and see how far their light reaches.

# Acceptance Criteria
1. The World Map Editor has a new "Mode" option: Beacons
2. In this mode, there is an "Add Beacon" button that will add a new one to the center of the current view
3. The user can drag a beacon to reposition it
4. A yellow circle displays around the beacon, reaching the last dark level band as specified in `src\Content\Config\dark_level_bands.json`
    - this will tell the user the maximum radius that light can reach, so beacons can be spaced properly.
5. When the map is saved, beacon locations are saved to their own json file.


# Research
- The light's "maximum radius" is the bound where the last (darkest, unbounded) Dark Level band starts: `bands[^2].upToDistance`. Tile shading fades out at its own `LightMap.FalloffRadius`, which is a separate constant.
- The editor references Core, so `ParseDarkLevelBands` and `DarkLevelBands` are reused.
- The game places Beacons from its level files and does not load the world yet.

# Context
- `tools/Beacon.WorldMapEditor/Views/WorldCanvas.cs`, `EditorForm.cs`
- `tools/Beacon.WorldMapEditor/Commands/Files/OpenWorld.cs`, `SaveWorld.cs`

# Implementation Plan
- `EditorMode.Beacons`; `EditorState.Beacons` (tiles), `BeaconsPath`, `BeaconDrag`.
- `src/Content/World/beacons.json`: `{ "beacons": [ "X,Y" ] }`, loaded by `OpenWorld` (with `dark_level_bands.json`), written by `SaveWorld`.
- Commands: parse, format and save beacons; add at the view's centre; begin and continue a drag; draw markers and reach circles.
- Views: an "Add Beacon" button shown in Beacons mode; left drag moves a beacon; right and middle drag pan.

# Testing Plan
- Unit tests per Command with JSON built by the test (no shipped values); `OpenWorld` and `SaveWorld` round trip.

# Outcome
Implemented as planned; see `agent_docs/deep_dives/world_map_editor.md`. No heavy suite is configured. Follow-up: `agent_docs/plans/agent_suggestions/delete_world_beacons.md`.
