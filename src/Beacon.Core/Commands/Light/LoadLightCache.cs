namespace Beacon.Core.Commands.Light;

/// <summary>
/// Fills the <see cref="LightCache"/> from the bytes of <c>beacons.light</c>, after checking that it holds current light
/// for every Beacon of the parsed world, lit or not. Throws <see cref="FormatException"/>, naming the file, for a
/// missing or broken file and, naming the Beacon's tile too, for a Beacon that is missing from it or whose key has
/// changed. The cache is unchanged when it throws.
/// </summary>
[ExceedsDependencyLimit("Reads the cache and checks each Beacon's key against the world.")]
public sealed class LoadLightCache(
    TileMap tileMap,
    WorldStreaming world,
    ReadLightCache readLightCache,
    BuildSolidWindow buildSolidWindow,
    ComputeBeaconLightKey computeKey,
    LightCache lightCache)
{
    public const string FileName = "beacons.light";

    private const string Remedy = "Rebuild it with: dotnet run --project tools/Beacon.LightBaker";

    /// <param name="bytes">The file's bytes, or null when there is no file.</param>
    public void Execute(byte[]? bytes)
    {
        var cached = Read(bytes).ToDictionary(keySelector: beacon => beacon.Tile);
        var windows = new Dictionary<TileCoordinate, LightWindow>();
        foreach (var beacon in tileMap.Beacons)
        {
            var tile = beacon.Tile;
            if (!cached.TryGetValue(key: tile, value: out var light))
            {
                throw new FormatException($"{FileName} has no light for the Beacon at {tile.X},{tile.Y}. {Remedy}");
            }

            if (!light.Key.AsSpan().SequenceEqual(Key(tile)))
            {
                throw new FormatException(
                    $"{FileName} is out of date for the Beacon at {tile.X},{tile.Y}: the map or the light has changed. "
                        + Remedy
                );
            }

            windows[tile] = light.Window;
        }

        lightCache.Windows = windows;
    }

    private List<CachedBeaconLight> Read(byte[]? bytes)
    {
        if (bytes is null)
        {
            var first = tileMap.Beacons[0].Tile;
            throw new FormatException(
                $"{FileName} is missing, so the Beacon at {first.X},{first.Y} has no light. {Remedy}"
            );
        }

        try
        {
            return readLightCache.Execute(bytes);
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{FileName} cannot be loaded. {exception.Message} {Remedy}",
                innerException: exception
            );
        }
    }

    private byte[] Key(TileCoordinate tile)
    {
        var solid = buildSolidWindow.Execute(
            world.Regions,
            origin: LightWindow.OriginAround(tile),
            size: LightWindow.BeaconSize
        );
        return computeKey.Execute(beacon: tile, lightVersion: ComputeBeaconLightKey.LightVersion, solid);
    }
}
