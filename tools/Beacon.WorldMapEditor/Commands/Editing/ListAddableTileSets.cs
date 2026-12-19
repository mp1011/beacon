namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The tile sets of the catalog that the selected region does not list, by name in catalog order; none when no region is
/// selected. Never modifies the state.
/// </summary>
public sealed class ListAddableTileSets
{
    public IReadOnlyList<string> Execute(EditorState state) =>
        state.ActiveRegion is { } region
            ? [.. state.TileSetNames.Where(name => !region.Sets.Contains(name))]
            : [];
}
