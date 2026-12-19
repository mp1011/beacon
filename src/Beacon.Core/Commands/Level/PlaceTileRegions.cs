namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map's regions and rebuilds its cell index. Throws <see cref="ArgumentException"/>, leaving the map
/// unchanged, when a region is outside <see cref="TileRegion.MinSize"/>..<see cref="TileRegion.MaxSize"/> on either
/// axis, runs past the integer range, overlaps another, or uses a tile id its sheet does not describe.
/// </summary>
/// <remarks>
/// Two overlapping regions share at least one cell, so checking each region against the regions already indexed under
/// its cells finds every overlap.
/// </remarks>
public sealed class PlaceTileRegions(TileMap tileMap)
{
    public void Execute(IReadOnlyList<TileRegion> regions)
    {
        var index = new Dictionary<TileCoordinate, List<TileRegion>>();

        foreach (var region in regions)
        {
            if (region.Width is < TileRegion.MinSize or > TileRegion.MaxSize
                || region.Height is < TileRegion.MinSize or > TileRegion.MaxSize)
            {
                throw new ArgumentException(
                    message: $"The region at {region.Origin} is {region.Width}x{region.Height} tiles; each axis must be " +
                    $"{TileRegion.MinSize} to {TileRegion.MaxSize}.",
                    paramName: nameof(regions)
                );
            }

            if ((long)region.Origin.X + region.Width - 1 > int.MaxValue
                || (long)region.Origin.Y + region.Height - 1 > int.MaxValue)
            {
                throw new ArgumentException(
                    message: $"The region at {region.Origin} runs past the integer range.",
                    paramName: nameof(regions)
                );
            }

            // A sheet is needed only when a tile uses it, so a region may list one that is not loaded.
            var sheets = new TileSheet?[region.Sheets.Count];
            foreach (var number in region.Tiles)
            {
                if (number == 0)
                {
                    continue;
                }

                var slot = TileId.Slot(number);
                var id = TileId.Cell(number);
                if (slot >= region.Sheets.Count || (slot > 0 && id == 0))
                {
                    throw new ArgumentException(
                        message: $"The region at {region.Origin} uses tile number {number}, which its {region.Sheets.Count} tile sheets do not hold.",
                        paramName: nameof(regions)
                    );
                }

                var sheetName = region.Sheets[slot];
                if (sheets[slot] is null && !tileMap.Sheets.TryGetValue(key: sheetName, value: out sheets[slot]))
                {
                    throw new ArgumentException(
                        message: $"The region at {region.Origin} uses the unknown tile sheet '{sheetName}'.",
                        paramName: nameof(regions)
                    );
                }

                if (id != 0 && !sheets[slot]!.Types.ContainsKey(id))
                {
                    throw new ArgumentException(
                        message: $"The region at {region.Origin} uses tile id {id}, which sheet '{sheetName}' does not describe.",
                        paramName: nameof(regions)
                    );
                }
            }

            foreach (var cell in CellsOf(region))
            {
                if (!index.TryGetValue(key: cell, value: out var inCell))
                {
                    index[cell] = inCell = [];
                }

                var overlapped = inCell.Find(other => Overlap(a: region, b: other));
                if (overlapped is not null)
                {
                    throw new ArgumentException(
                        message: $"The region at {region.Origin} overlaps the region at {overlapped.Origin}.",
                        paramName: nameof(regions)
                    );
                }

                inCell.Add(region);
            }
        }

        tileMap.Regions = [.. regions];
        tileMap.RegionsByCell.Clear();
        foreach (var (cell, inCell) in index)
        {
            tileMap.RegionsByCell[cell] = inCell;
        }
    }

    private static IEnumerable<TileCoordinate> CellsOf(TileRegion region)
    {
        var right = region.Origin.X + region.Width - 1;
        var bottom = region.Origin.Y + region.Height - 1;

        for (var y = region.Origin.Y >> TileMap.CellShift; y <= bottom >> TileMap.CellShift; y++)
        {
            for (var x = region.Origin.X >> TileMap.CellShift; x <= right >> TileMap.CellShift; x++)
            {
                yield return new TileCoordinate(x, y);
            }
        }
    }

    private static bool Overlap(TileRegion a, TileRegion b) =>
        (long)a.Origin.X < (long)b.Origin.X + b.Width && (long)b.Origin.X < (long)a.Origin.X + a.Width
        && (long)a.Origin.Y < (long)b.Origin.Y + b.Height && (long)b.Origin.Y < (long)a.Origin.Y + a.Height;
}
