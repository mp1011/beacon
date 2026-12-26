namespace Beacon.Core.Commands.Level;

/// <summary>The placed slanted tiles whose line breaks off at a side (<see cref="IsSlantBroken"/>).</summary>
public sealed class FindBrokenSlants(TileMap tileMap, FindTileShape findTileShape, IsSlantBroken isSlantBroken)
{
    public IReadOnlyList<TileCoordinate> Execute()
    {
        var broken = new List<TileCoordinate>();
        foreach (var region in tileMap.Regions.Where(HasSlants))
        {
            for (var y = region.Origin.Y; y < region.Origin.Y + region.Height; y++)
            {
                for (var x = region.Origin.X; x < region.Origin.X + region.Width; x++)
                {
                    var tile = new TileCoordinate(x, y);
                    var tileShape = findTileShape.Execute(tile);
                    if (!tileShape.Type.IsSlanted)
                    {
                        continue;
                    }

                    var left = findTileShape.Execute(tile with { X = x - 1 });
                    var right = findTileShape.Execute(tile with { X = x + 1 });
                    if (isSlantBroken.Execute(tileShape, left, right))
                    {
                        broken.Add(tile);
                    }
                }
            }
        }

        return broken;
    }

    /// <summary>Whether any sheet the region lists has a slanted tile; without one there is nothing to look for.</summary>
    private bool HasSlants(TileRegion region) =>
        region.Sheets.Any(name => tileMap.Sheets.GetValueOrDefault(name) is { Slants.Count: > 0 });
}
