# Dev server and map reload (Alt+M)

`tools/Beacon.DevServer` serves the published game at http://localhost:8000, with caching off (which also avoids the stale `_framework` problem in `web_host_toolchain.md`). Publish first; run it from anywhere in the repository. It is the user's to start.

## Alt+M
1. `RequestWorldReloadFromKeys` sets `WorldReloadState.Requested`, only while the world is loaded (`WorldStreaming.IsPlacedOn`).
2. `main.js` takes the request after the frame (`Program.TakeWorldRequest`), fetches `/world` and hands the bytes back.
3. `/world` runs `BakeWorldLight` over `src/Content` (which writes `beacons.light` there, as a build does) and returns a stored zip of the world's files (`PackWorld`).
4. `ApplyWorldReload` loads it at the start of a later frame. `LoadWorld` takes the files from the zip instead of the build; `LoadWorldOrKeepOld` puts the old map back if any stage throws, and the reason is drawn above the help line.

## What survives a reload
`RequestWorldReloadFromKeys` takes a `KeptProgress` when Alt+M is pressed, as play goes on until the world arrives, and `StartLevel` restores it right after spawning the actors, so the loaded regions, camera and light follow it:
- the player's position, even if the new map is solid there;
- lit or unlit status for each Beacon on the same tile in both maps (a moved or new one starts as on a fresh load);
- Light Charges, which starting a level never changes.

Enemies and health start afresh. Key 0 and a restart after death do not keep progress: the player starts at the first Beacon.

The reloaded files are kept in `WorldReloadState.Files`, so key 0 returns to the reloaded map until the page is refreshed.

## What still needs a republish
Only the world's files are sent. Tile sheets, their art and `Content/Config` are the ones in the build. The server bakes the light with those on disk, so after editing them without republishing, a reload can fail with "beacons.light is out of date".
