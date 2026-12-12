namespace Beacon.Core.Commands.Level;

/// <summary>
/// Cuts a dense level grid (indexed <c>[x, y]</c>, its upper left at tile (0,0)) into regions of at most
/// <see cref="TileRegion.MaxSize"/> per axis, split as evenly as possible. An axis shorter than
/// <see cref="TileRegion.MinSize"/> is padded with <see cref="TileSheet.WallTile"/>, which reads the same as outside every region.
/// </summary>
/// <remarks>
/// An axis longer than the maximum is cut into the fewest pieces that fit, so each piece is over half the maximum and
/// never under the minimum.
/// </remarks>
public sealed class SplitIntoTileRegions
{
    public IReadOnlyList<TileRegion> Execute(int[,] grid, string sheet = TileSheet.DefaultName)
    {
        var width = grid.GetLength(0);
        var height = grid.GetLength(1);
        var regions = new List<TileRegion>();

        foreach (var (left, regionWidth) in Pieces(width))
        {
            foreach (var (top, regionHeight) in Pieces(height))
            {
                var tiles = new int[regionWidth, regionHeight];
                for (var x = 0; x < regionWidth; x++)
                {
                    for (var y = 0; y < regionHeight; y++)
                    {
                        var inGrid = left + x < width && top + y < height;
                        tiles[x, y] = inGrid ? grid[left + x, top + y] : TileSheet.WallTile;
                    }
                }

                regions.Add(new TileRegion(origin: new TileCoordinate(X: left, Y: top), tiles, sheet));
            }
        }

        return regions;
    }

    /// <summary>The start and length of each piece of an axis, padded up to the minimum.</summary>
    private static IEnumerable<(int Start, int Length)> Pieces(int length)
    {
        if (length <= TileRegion.MinSize)
        {
            yield return (0, TileRegion.MinSize);
            yield break;
        }

        var count = (length + TileRegion.MaxSize - 1) / TileRegion.MaxSize;
        var start = 0;
        for (var i = 0; i < count; i++)
        {
            // The first (length % count) pieces take one extra tile.
            var piece = length / count + (i < length % count ? 1 : 0);
            yield return (start, piece);
            start += piece;
        }
    }
}
