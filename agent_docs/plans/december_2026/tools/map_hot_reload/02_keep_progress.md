---
status: Done
subtask_of: plans/december_2026/tools/map_hot_reload/plan.md
---

# A map reload keeps the player's progress

## Goal
After pressing Alt+M the player is where they were, and the Beacons they lit are still lit.

## Context
- Depends on `01_reload_map_edits.md`, which adds the reload and restarts the player at the first Beacon.
- `ParseWorld` makes only the first Beacon active, and `StartLevel` resets and spawns the actors, so the state to keep must be captured before the new world is applied.
- The world streams regions around the player, so the regions, enemies and camera must follow the kept position, not the first Beacon.

## Requirements
1. The player is at the same world position as when Alt+M was pressed, even if the new map has solid tiles there.
2. A Beacon on the same tile in both maps keeps its lit or unlit status. A moved or new Beacon starts as it would on a fresh load.
3. The player keeps their current Light Charges.
4. Enemies and player health may reset.
5. A failed reload changes nothing.

## Implementation Plan
Capture the position, lit Beacon tiles and Light Charges, apply the new world, then restore them before the light map is lit and the nearby regions are placed.

## Testing Plan
Each test reloads a test world and reads the resulting state.
- Player moved away from the first Beacon, including into another region: same position afterwards, that region loaded and the camera on the player.
- Two lit Beacons, one removed or moved in the new map: the kept one is lit and lights its surroundings; the moved one is unlit.
- Light Charges are unchanged.
- A new map with solid tiles at the player's position: the position is still kept.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- User check: light a second Beacon, walk away from it, edit the map, press Alt+M; the player has not moved and the Beacon is still lit.

## Research
- `KeptProgress` (position, lit Beacons, Light Charges) is taken when Alt+M is pressed, not when the world arrives, as play goes on during the fetch. The charges are part of it so that a Beacon lit during the fetch does not cost one when it is put back to unlit.
- `StartLevel` restores them right after spawning the actors, so the regions, set aside enemies, camera and light follow.
- A failed reload throws before `StartLevel`, so the player is not touched.
- See `agent_docs/deep_dives/dev_server.md`.

## Manual Verification
Not run by the agent, which never starts servers. No heavy tests are configured.
1. `dotnet publish src/Beacon.Web -c Release`, then `dotnet run --project tools/Beacon.DevServer` and open http://localhost:8000.
2. Light a second Beacon, walk away from it, save an edit in the World Map Editor and press Alt+M: you have not moved and the Beacon is still lit.
3. Optional: paint solid tiles over where you stand. The position is kept at the reload; what movement does from inside a wall afterwards is untested.
