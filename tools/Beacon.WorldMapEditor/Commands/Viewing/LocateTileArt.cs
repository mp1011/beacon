namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Finds the art of a tile number of the editor (see <see cref="TileSlots"/>): the picture of its set and the cell of it that
/// draws the tile, using the set's own description so that the palette, the map and the game agree. Null for the empty tile
/// and for a tile whose set is not loaded.
/// </summary>
public sealed class LocateTileArt(WorldImages images)
{
    public (Image Image, Rectangle Source)? Execute(EditorState state, int number)
    {
        var slot = TileId.Slot(number);
        if (number == 0 || slot >= state.TileSetNames.Count)
        {
            return null;
        }

        var name = state.TileSetNames[slot];
        if (state.TileSheetOf(name) is not { } sheet || images.TileSetImage(name) is not { } image)
        {
            return null;
        }

        var source = sheet.SourceRegion(TileId.Cell(number));
        return (image, new Rectangle(source.X, source.Y, source.Width, source.Height));
    }
}
