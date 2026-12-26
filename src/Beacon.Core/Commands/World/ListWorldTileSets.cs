namespace Beacon.Core.Commands.World;

/// <summary>
/// The names of the tile sheets a world needs loaded before it is placed: <see cref="TileSheet.DefaultName"/> first, then
/// each sheet that a tile of a main region file or a Secondary Region file uses, once, in the order found. A sheet that a
/// file lists but no tile uses is not needed. The game and the light baker both load these. Throws
/// <see cref="FormatException"/>, naming the file, for one that is broken. Files are given by file name.
/// </summary>
public sealed class ListWorldTileSets(ReadRegionTileMap readRegionTileMap, ReadSecondaryRegion readSecondaryRegion)
{
    public IReadOnlyList<string> Execute(
        IEnumerable<KeyValuePair<string, byte[]>> regionFiles,
        IEnumerable<KeyValuePair<string, byte[]>> secondaryFiles)
    {
        var names = new List<string> { TileSheet.DefaultName };
        foreach (var (file, bytes) in regionFiles)
        {
            var region = Read(file, bytes, read: readRegionTileMap.Execute);
            AddUsed(names, sheets: region.Sheets, tiles: region.Tiles);
        }

        foreach (var (file, bytes) in secondaryFiles)
        {
            var secondary = Read(file, bytes, read: readSecondaryRegion.Execute);
            AddUsed(names, sheets: secondary.Sheets, tiles: secondary.Tiles);
        }

        return names;
    }

    private static T Read<T>(string file, byte[] bytes, Func<byte[], T> read)
    {
        try
        {
            return read(bytes);
        }
        catch (FormatException exception)
        {
            var message = $"{file} cannot be loaded. {exception.Message}";
            throw new FormatException(message, innerException: exception);
        }
    }

    private static void AddUsed(List<string> names, IReadOnlyList<string> sheets, int[,] tiles)
    {
        var used = new HashSet<int>();
        foreach (var number in tiles)
        {
            if (number != 0)
            {
                used.Add(TileId.Slot(number));
            }
        }

        foreach (var slot in used.Order())
        {
            if (!names.Contains(sheets[slot]))
            {
                names.Add(sheets[slot]);
            }
        }
    }
}
