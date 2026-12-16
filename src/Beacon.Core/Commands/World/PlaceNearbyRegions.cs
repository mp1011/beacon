namespace Beacon.Core.Commands.World;

/// <summary>
/// Places the world's regions that should be loaded for a player on a tile, and returns whether that changed what is
/// placed. A region loads within <see cref="WorldStreaming.LoadDistance"/> tiles of the tile, stays loaded up to
/// <see cref="WorldStreaming.UnloadDistance"/> and is unloaded beyond it, so pacing across one distance never loads and
/// unloads it again. The distance is Chebyshev (the larger of the two axes), from the tile to the closest tile of the
/// region's rectangle, and 0 inside it. Does nothing while the tile map holds a level.
/// </summary>
public sealed class PlaceNearbyRegions(TileMap tileMap, WorldStreaming world, PlaceTileRegions placeTileRegions)
{
    public bool Execute(TileCoordinate tile)
    {
        if (!ReferenceEquals(objA: tileMap.Regions, objB: world.Loaded))
        {
            return false;
        }

        var near = world.Regions.Where(region => IsWanted(region, tile)).ToList();
        if (near.SequenceEqual(tileMap.Regions))
        {
            return false;
        }

        placeTileRegions.Execute(near);
        world.Loaded = tileMap.Regions;
        return true;
    }

    private bool IsWanted(TileRegion region, TileCoordinate tile)
    {
        var reach = tileMap.Regions.Contains(region) ? world.UnloadDistance : world.LoadDistance;
        var across = Outside(position: tile.X, start: region.Origin.X, length: region.Width);
        var down = Outside(position: tile.Y, start: region.Origin.Y, length: region.Height);
        return Math.Max(val1: across, val2: down) <= reach;
    }

    /// <summary>How many tiles a position lies outside a span on one axis, 0 within it.</summary>
    private static long Outside(int position, int start, int length) =>
        Math.Max(val1: 0, val2: Math.Max(val1: (long)start - position, val2: (long)position - start - length + 1));
}
