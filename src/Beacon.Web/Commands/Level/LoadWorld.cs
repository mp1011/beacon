namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the tile sheet and the whole world embedded in the web build (<c>World/</c>) with its precomputed light, then starts it at the first Beacon.
/// </summary>
[ExceedsDependencyLimit("Reads each of the world's files with its own Command, then starts the world.")]
public sealed class LoadWorld(
    LoadTileSheet loadTileSheet,
    ParseWorldRegions parseWorldRegions,
    ParseWorldBeacons parseWorldBeacons,
    ParseWorld parseWorld,
    LoadLightCache loadLightCache,
    StartLevel startLevel,
    OpenEmbeddedResource openEmbeddedResource)
{
    public void Execute()
    {
        loadTileSheet.Execute();

        var regions = Parse(name: "World/regions.json", parse: parseWorldRegions.Execute);
        var beacons = Parse(name: "World/beacons.json", parse: parseWorldBeacons.Execute);
        var regionFiles = regions.ToDictionary(
            keySelector: region => region.Name,
            elementSelector: region => ReadBytes($"World/Regions/{region.Name}.region")
        );
        parseWorld.Execute(regions, regionFiles, beacons);
        loadLightCache.Execute(ReadLightCacheBytes());

        startLevel.Execute();
    }

    /// <summary>Parses an embedded file, naming it in the error if it breaks a rule.</summary>
    private T Parse<T>(string name, Func<string, T> parse)
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute(name));
        try
        {
            return parse(reader.ReadToEnd());
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{name} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }
    }

    /// <summary>The light cache's bytes, or null when the build embedded none, which the load then reports.</summary>
    private byte[]? ReadLightCacheBytes()
    {
        try
        {
            return ReadBytes("World/" + LoadLightCache.FileName);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    private byte[] ReadBytes(string name)
    {
        using var stream = openEmbeddedResource.Execute(name);
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        return bytes.ToArray();
    }
}
