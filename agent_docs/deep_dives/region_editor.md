# Region Editor

`tools/Beacon.RegionEditor` is a WinForms tool (Windows only, `net10.0-windows`) for sheets that hold only named regions (`{ "regions": { name: "X,Y,Width,Height" } }`). Run it with `dotnet run --project tools/Beacon.RegionEditor`. It starts on `src/Content/hud.pixels.json`, found by walking up from the build output to `Beacon.slnx`; **Open...** (Ctrl+O) switches to another sheet JSON with the `.png` of the same name beside it.

## Using it
- The whole sheet is shown with every region outlined and a name list at the side. Click a region or a name to select it.
- Drag the selected region's edges to resize it, or any region's inside to move it.
- Drag on empty sheet space to create a region; a dialog asks its name. **F2**, **Rename...** or a double-click in the list renames. Names must be unique and not blank.
- Arrows move the selected region 1 px; Shift+arrows move its right and bottom edges. **Escape** deselects.
- **Save** (Ctrl+S). `(unsaved)` and `*` mark changes; closing or opening with changes asks first.
- There is no delete, undo or zoom. The sheet is fitted to the window at a whole-number scale.
- The game finds HUD regions by name (`HudRegions`): renaming one without changing the code stops the game drawing the HUD. The HUD files are embedded, so rebuild to see an edit.

## Design notes
- Reading goes through the game's `ParseHudSheet`; file order is read separately so a save keeps it. A file with anything besides `regions` is refused, since a save would drop it.
- `FormatRegionJson` reproduces the shipped layout, so an unedited save is byte-identical.
- When a point is in several regions, the selected one wins, then the smallest. Only the selected region's edges can be grabbed from outside, so a drag starting next to another region creates a new one.
- Its view mapping and several file Commands mirror the Animation Editor's (`animation_editor.md`); they are copies, not shared code.
- `Views/` only wires input to Commands and is not unit tested; all behaviour is covered by `tests/Beacon.RegionEditor.Tests`.
