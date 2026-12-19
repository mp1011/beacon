namespace Beacon.Core.Commands.World;

/// <summary>
/// The names of the tile sheets a world needs loaded before it is placed: <see cref="TileSheet.DefaultName"/> first, then
/// each sheet that a tile of a main region file or a Secondary Region file uses, once, in the order found. A sheet that a
/// file lists but no tile uses is not needed. The game and the light baker both load these. Throws
/// <see cref="FormatException"/>, as the readers do, for a file that is broken.
/// </summary>
public sealed class ListWorldTileSets(ReadRegionTileMap readRegionTileMap, ReadSecondaryRegion readSecondaryRegion)
{
    public IReadOnlyList<string> Execute(IEnumerable<byte[]> regionFiles, IEnumerable<byte[]> secondaryFiles)
    {
        var names = new List<string> { TileSheet.DefaultName };
        foreach (var bytes in regionFiles)
        {
            var region = readRegionTileMap.Execute(bytes);
            AddUsed(names, sheets: region.Sheets, tiles: region.Tiles);
        }

        foreach (var bytes in secondaryFiles)
        {
            var secondary = readSecondaryRegion.Execute(bytes);
            AddUsed(names, sheets: secondary.Sheets, tiles: secondary.Tiles);
        }

        return names;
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
