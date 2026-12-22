namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// The type of an editor tile number (see <see cref="TileSlots"/>), from its own set's description. Null for the empty
/// tile, and for a tile whose set is not loaded or does not describe it.
/// </summary>
public sealed class FindWorldTileType
{
    public TileType? Execute(EditorState state, int number)
    {
        var slot = TileId.Slot(number);
        if (number == 0 || slot >= state.TileSetNames.Count
            || state.TileSheetOf(state.TileSetNames[slot]) is not { } sheet
            || !sheet.Types.TryGetValue(key: TileId.Cell(number), value: out var type))
        {
            return null;
        }

        return type;
    }
}
