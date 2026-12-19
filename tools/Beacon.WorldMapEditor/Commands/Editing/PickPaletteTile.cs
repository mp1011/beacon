namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Selects the palette tile under a point of a tile set's grid, if there is one. The selection is one tile across all sets,
/// held as a number of the catalog's slots (see <see cref="TileSlots"/>).
/// </summary>
public sealed class PickPaletteTile
{
    public bool Execute(EditorState state, Point point, string set = TileSheet.DefaultName)
    {
        var slot = state.TileSetNames.IndexOf(set);
        if (slot < 0 || state.TileSheetOf(set) is not { } sheet || point.X < 0 || point.Y < 0)
        {
            return false;
        }

        var column = point.X / DrawTilePalette.CellSize;
        var id = point.Y / DrawTilePalette.CellSize * sheet.Columns + column + 1;
        if (column >= sheet.Columns || !sheet.Types.ContainsKey(id))
        {
            return false;
        }

        state.SelectedTile = TileId.Pack(slot, cell: id);
        return true;
    }
}
