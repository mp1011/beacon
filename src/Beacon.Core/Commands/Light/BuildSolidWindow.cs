namespace Beacon.Core.Commands.Light;

/// <summary>
/// Which tiles of a square window of the Main Layer are solid, row-major, over the given regions whether or not they
/// are placed. A tile outside every region is solid. The regions must not overlap, and their ids must be in their sheet.
/// </summary>
/// <remarks>
/// It copies each region's overlap rather than looking up each tile, which is slow in the interpreted web build.
/// </remarks>
public sealed class BuildSolidWindow(TileMap tileMap)
{
    public bool[] Execute(IReadOnlyList<TileRegion> regions, TileCoordinate origin, int size)
    {
        var solid = new bool[size * size];
        Array.Fill(array: solid, value: true);

        var solidIdsBySheet = new Dictionary<string, bool[]>();
        foreach (var region in regions)
        {
            // The overlap in window cells; long avoids overflow at the edges of the int range.
            var offsetX = (long)region.Origin.X - origin.X;
            var offsetY = (long)region.Origin.Y - origin.Y;
            var left = Math.Max(val1: 0, val2: offsetX);
            var top = Math.Max(val1: 0, val2: offsetY);
            var right = Math.Min(val1: size, val2: offsetX + region.Width);
            var bottom = Math.Min(val1: size, val2: offsetY + region.Height);
            if (left >= right || top >= bottom)
            {
                continue;
            }

            // Looked up on first use, as a listed sheet that no tile uses may not be loaded.
            var solidBySlot = new bool[]?[region.Sheets.Count];
            for (var y = top; y < bottom; y++)
            {
                for (var x = left; x < right; x++)
                {
                    var number = region.Tiles[x - offsetX, y - offsetY];
                    if (number == 0)
                    {
                        solid[y * size + x] = false;
                        continue;
                    }

                    var slot = TileId.Slot(number);
                    var solidIds = solidBySlot[slot] ??= SolidIdsOf(
                        sheetName: region.Sheets[slot],
                        cache: solidIdsBySheet
                    );
                    solid[y * size + x] = solidIds[TileId.Cell(number)];
                }
            }
        }

        return solid;
    }

    private bool[] SolidIdsOf(string sheetName, Dictionary<string, bool[]> cache)
    {
        if (!cache.TryGetValue(key: sheetName, value: out var solidIds))
        {
            solidIds = SolidIds(tileMap.Sheets[sheetName]);
            cache[sheetName] = solidIds;
        }

        return solidIds;
    }

    /// <summary>Whether each id of a sheet is solid, indexed by id; id 0 is empty.</summary>
    private static bool[] SolidIds(TileSheet sheet)
    {
        var solidIds = new bool[sheet.Types.Keys.DefaultIfEmpty().Max() + 1];
        foreach (var (id, type) in sheet.Types)
        {
            solidIds[id] = id != 0 && type == TileType.Solid;
        }

        return solidIds;
    }
}
