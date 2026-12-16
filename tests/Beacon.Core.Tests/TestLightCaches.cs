namespace Beacon.Core.Tests;

/// <summary>Builds cached light whose values a test chooses.</summary>
internal static class TestLightCaches
{
    /// <summary>A Beacon's cached light over a small window, unreached but for the given tiles' path lengths.</summary>
    public static CachedBeaconLight Beacon(TileCoordinate tile, params (TileCoordinate Tile, float Length)[] lit)
    {
        var window = new LightWindow(origin: new TileCoordinate(X: tile.X - 4, Y: tile.Y - 4), size: 9);
        foreach (var (at, length) in lit)
        {
            window.PathLengths[(at.Y - window.Origin.Y) * window.Size + at.X - window.Origin.X] = length;
        }

        var key = Enumerable.Repeat(element: (byte)tile.X, count: 32).ToArray();
        return new CachedBeaconLight(Tile: tile, Key: key, window);
    }
}
