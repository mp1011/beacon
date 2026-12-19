---
status: Done
subtask_of: plans/december_2026/layer_tilesets/plan.md
---

# The game uses every tile set of a region

## Goal
Tiles drawn in the editor from any tile set appear in the game with their own art, collide by their own type and shape the Beacon light.

## Context
- Parent: `plan.md`, "Shared design". Depends on `03_draw_with_any_tile_set.md`.
- `LoadTileSheet` (web) and `BakeWorldLight` each load `tiles` alone. `Beacon.Web.csproj` embeds each sheet by name, and lists only `tiles.pixels.json` in `LightCacheInput`, so editing another set's tile types would not rerun the light baker.
- `LoadSpriteTextures` already uploads the image of every sheet in `TileMap.Sheets`, so sheets must be loaded before it runs, including those only a region loaded later by streaming uses.
- Core resolves tiles by slot since subtask 02.

## Requirements
1. The game draws Main Layer and secondary region tiles from the right set, shaded like the others.
2. Tiles of every set collide by their type in that set's JSON.
3. The light baker uses the same sets as the game. Changing the tile types of any set a main region uses brings `beacons.light` up to date at the next build.
4. A tile set made in Tile Maker and added to a region works in the game after a rebuild, with no edit to code or project files.
5. A set that is used but missing or broken fails the load (and the bake), naming the set.
6. Test levels 1 to 3 are unchanged.

## Implementation Plan
Embed the `*.pixels.json` and `*.pixels.png` files of `src/Content` by pattern, keeping today's resource names, and add the JSON files to `LightCacheInput`. Load the sets the world's region files name, plus `tiles`, rather than every file, since sprite sheets match the pattern too. Share the collecting of names between the web host and the baker in Core. Update `world_map_editor.md` ("Loading in the game"), `tile_regions.md` and `beacon_light.md`, and the outdated "not yet wired" note in `src/Content/TILESET_GUIDE.md`.

## Testing Plan
- Core, with two sheets that give the same cell different types: a region using both reports each tile's own type, stops an actor at the solid one only, and blocks light at the solid one only.
- Core: the collected set names for a world cover main and secondary regions, once each, with `tiles`.
- Core: the pieces of a layer using two sets each name their own sheet and source cell.
- Baker, on a temp content folder: a solid tile of a second set changes the baked light; changing that cell's type to background and baking again traces the affected Beacon again; a missing set fails naming it and leaves the old cache in place.
- Loading the world's sheets in `Beacon.Web.Tests` from embedded resources succeeds for every set the shipped region files name.

## Verification Plan
`dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet publish src/Beacon.Web -c Release`. Manual (the user serves the game): draw `rock` ground and a `temple` background in the editor, rebuild, and see both in the game, walk on the rock, and see it cast the Beacon's light as ground does. Compare the publish size before and after.
