namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes the regions, the generation settings and each region's tile map, and clears the unsaved-changes flag. Returns
/// how many tile map files were written and removed.
/// </summary>
public sealed class SaveWorld(
    SaveWorldRegions saveRegions,
    SaveWorldGenerationSettings saveSettings,
    ExportRegionTileMaps export)
{
    public (int Written, int Removed) Execute(EditorState state)
    {
        // The settings after the regions: saving them clears the flag, which must stay set if either cannot be written.
        saveRegions.Execute(state);
        saveSettings.Execute(state);
        if (state.World is not { } world)
        {
            return (0, 0);
        }

        // Unsaved until the tile maps match too.
        state.Dirty = true;
        var folder = Path.Combine(Path.GetDirectoryName(state.RegionsPath)!, path2: "Regions");
        var result = export.Execute(state.Regions, world, folder);
        state.Dirty = false;
        return result;
    }
}
