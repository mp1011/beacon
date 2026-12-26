---
status: Done
subtask_of: plans/december_2026/tools/map_hot_reload/plan.md
---

# Alt+M shows map edits in the running game

## Goal
While playing the world, the user edits and saves the map in the World Map Editor, presses Alt+M and sees the new map without rebuilding or refreshing the page. The player restarts at the first Beacon (keeping position and progress is subtask 02).

## Context
- The game is browser WebAssembly. `LoadWorld` (`src/Beacon.Web/Commands/Level/LoadWorld.cs`) reads `Content/World` from resources embedded at build time, so calling it again shows the old map.
- The current Serve command (`python -m http.server`, see `agent_docs/00_start_here.md`) only serves the published `wwwroot`.
- `beacons.light` must be rebuilt for the edited map, or `LoadLightCache` rejects it. `tools/Beacon.LightBaker` (`BakeWorldLight`) already does this from a content folder; see `agent_docs/deep_dives/beacon_light.md`.
- Decided with the user: a small .NET dev server in `tools/` replaces the Python Serve command and rebakes the light natively. The key is Alt+M, because Ctrl+R refreshes the browser.
- `ParseWorld` leaves the map unchanged when it throws, but `ParseWorldSecondaryRegions` and `LoadLightCache` run after it, so a failure there would leave a half-loaded world.
- New or edited tile art and config files still need a republish.
- Agents never start long-running servers (Critical Rule 1).

## Requirements
1. A dev server in `tools/` serves the published game, including the `/enemy_test/{name}` pages.
2. On request it brings `beacons.light` up to date and returns the current world files: regions, secondary regions, Beacons and light.
3. Alt+M in the world loads those files. The player restarts at the first Beacon.
4. The bottom of the screen shows help text for Alt+M while in the world. Alt+M does nothing in the numbered levels and enemy test maps.
5. If the world cannot be fetched, baked or loaded, the old world stays playable and the screen shows why. This includes a map that needs a tile set the build does not have.
6. The Serve command in `agent_docs/00_start_here.md` and the layout lists name the new server.

## Implementation Plan
Reuse `BakeWorldLight` rather than copying it. `LoadWorld` should take its file bytes from either the embedded resources (startup) or the server's response (reload). The fetch is asynchronous and the frame loop is not, so apply the result at the start of a later frame, as `WarpToRequestedLevel` does with requests. Have the server disable browser caching, which avoids the stale `_framework` problem in `agent_docs/deep_dives/web_host_toolchain.md`.

## Testing Plan
Tests use their own temporary content folders and pin no values from the shipped content JSON.
- Server: request the world, change a region or Beacon on disk, request again; the response holds the change and light that `LoadLightCache` accepts.
- Server: with a broken region file, the request returns an error naming the file.
- Reload: given new world bytes, the tile map holds the new tiles and Beacons and the player is at the first Beacon.
- Reload: given bytes that fail at each stage (regions, secondary regions, light), the tile map is as before.
- Input: Alt+M requests a reload in the world; M alone, or Alt+M in a level, does not.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes and `dotnet publish src/Beacon.Web -c Release` succeeds.
- User check: start the dev server, play, save a visible edit in the World Map Editor, press Alt+M and see it. Confirm the browser does nothing else with Alt+M.

## Research
- The world's files travel as a stored zip, keyed by their path in `Content/World`, so `LoadWorld` reads embedded and fetched worlds the same way.
- A region file that did not parse failed in `ListWorldTileSets` without its name; it now takes file names and reports them.
- The `/enemy_test/{name}` pages are real `index.html` copies in `wwwroot`, so serving static files covers them.
- See `agent_docs/deep_dives/dev_server.md`.

## Manual Verification
Not run by the agent, which never starts servers. The page script (`main.js`) and the `[JSExport]` methods have no automated test; they compile and publish.
1. `dotnet publish src/Beacon.Web -c Release`, then `dotnet run --project tools/Beacon.DevServer` and open http://localhost:8000.
2. In the world, check the "Alt + M: reload map" line at the bottom.
3. Save a visible edit in the World Map Editor, press Alt+M, and check that it appears and you are at the first Beacon. Confirm the browser does nothing else with Alt+M.
4. Optional: break a slant or remove light settings to see a failure message while the old map stays playable.
