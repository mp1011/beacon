namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes the regions, the Beacons, the edited Dark Level bounds, the generation settings and each region's tile map (with its enemies) and Secondary Region file, and clears the unsaved-changes flag. Returns
/// how many tile map and Secondary Region files were written and removed. Writes nothing and throws <see cref="FormatException"/>
/// when a slanted tile's line breaks off.
/// </summary>
[ExceedsDependencyLimit("each file the save writes has its own Command")]
public sealed class SaveWorld(
    RefuseBrokenSlants refuseBrokenSlants,
    SaveWorldRegions saveRegions,
    SaveWorldBeacons saveBeacons,
    SaveDarkLevelBands saveBands,
    SaveWorldGenerationSettings saveSettings,
    ExportRegionTileMaps export,
    ExportSecondaryRegions exportSecondary)
{
    public (int Written, int Removed) Execute(EditorState state)
    {
        refuseBrokenSlants.Execute(state);

        // The settings last: saving them clears the flag, which must stay set if any of these cannot be written.
        saveRegions.Execute(state);
        saveBeacons.Execute(state);
        saveBands.Execute(state);
        saveSettings.Execute(state);
        if (state.World is not { } world)
        {
            return (0, 0);
        }

        // Unsaved until the tile maps match too.
        state.Dirty = true;
        var folder = Path.Combine(Path.GetDirectoryName(state.RegionsPath)!, path2: "Regions");
        var (written, removed) = export.Execute(
            state.Regions,
            world,
            folder,
            catalog: state.TileSetNames,
            state.Enemies
        );
        var (secondaryWritten, secondaryRemoved) = exportSecondary.Execute(
            state.SecondaryRegions,
            state.SecondaryTiles,
            folder,
            masks: state.SecondaryMasks,
            catalog: state.TileSetNames
        );
        state.Dirty = false;
        return (written + secondaryWritten, removed + secondaryRemoved);
    }
}
