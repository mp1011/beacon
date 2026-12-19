namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Keeps the selected tile to a set the selected region lists: if the region does not list the selected tile's set, selects
/// the first tile of the region's first set instead, so that a tile of an unlisted set is never drawn. Outside Tiles mode, or with no region
/// selected, nothing changes.
/// </summary>
public sealed class KeepSelectedTileListed
{
    public void Execute(EditorState state)
    {
        if (state.Mode != EditorMode.Tiles || state.ActiveRegion is not { } region)
        {
            return;
        }

        var selected = state.SelectedTile >= 0 && TileId.Slot(state.SelectedTile) < state.TileSetNames.Count
            ? state.TileSetNames[TileId.Slot(state.SelectedTile)]
            : null;
        if (selected is not null && region.Sets.Contains(selected))
        {
            return;
        }

        var first = region.Sets[0];
        var slot = state.TileSetNames.IndexOf(first);
        if (slot >= 0 && state.TileSheetOf(first) is { } sheet && sheet.Types.Keys.DefaultIfEmpty().Min() is var cell && cell > 0)
        {
            state.SelectedTile = TileId.Pack(slot, cell);
        }
    }
}
