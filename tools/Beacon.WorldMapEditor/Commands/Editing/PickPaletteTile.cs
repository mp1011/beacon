namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Selects the palette tile under a point, if there is one.</summary>
public sealed class PickPaletteTile
{
    public bool Execute(EditorState state, Point point)
    {
        if (state.TileSheet is not { } sheet || point.X < 0 || point.Y < 0)
        {
            return false;
        }

        var column = point.X / DrawTilePalette.CellSize;
        var id = point.Y / DrawTilePalette.CellSize * sheet.Columns + column + 1;
        if (column >= sheet.Columns || !sheet.Types.ContainsKey(id))
        {
            return false;
        }

        state.SelectedTile = id;
        return true;
    }
}
