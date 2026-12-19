namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the tile sheets the regions use and the whole world embedded in the web build (<c>World/</c>) with its precomputed light, then starts it at the first Beacon.
/// </summary>
[ExceedsDependencyLimit("Reads each of the world's files with its own Command, then starts the world.")]
public sealed class LoadWorld(
    LoadTileSheet loadTileSheet,
    ParseWorldRegions parseWorldRegions,
    ParseWorldBeacons parseWorldBeacons,
    ParseWorld parseWorld,
    ParseWorldSecondaryRegions parseSecondaryRegions,
    ListWorldTileSets listWorldTileSets,
    LoadLightCache loadLightCache,
    StartLevel startLevel,
    OpenEmbeddedResource openEmbeddedResource,
    ListEmbeddedResources listEmbeddedResources)
{
    private const string RegionsFolder = "World/Regions/";
    private const string SecondaryExtension = ".secondary";

    public void Execute()
    {
        var regions = Parse(name: "World/regions.json", parse: parseWorldRegions.Execute);
        var beacons = Parse(name: "World/beacons.json", parse: parseWorldBeacons.Execute);
        var regionFiles = regions.ToDictionary(
            keySelector: region => region.Name,
            elementSelector: region => ReadBytes($"World/Regions/{region.Name}.region")
        );
        var secondaryFiles = ReadSecondaryFiles();

        // The sheets the regions use, before they are placed.
        loadTileSheet.Execute(
            listWorldTileSets.Execute(regionFiles.Values, secondaryFiles.Select(file => file.Value))
        );
        parseWorld.Execute(regions, regionFiles, beacons);
        parseSecondaryRegions.Execute(secondaryFiles);
        loadLightCache.Execute(ReadLightCacheBytes());

        startLevel.Execute();
    }

    /// <summary>The embedded Secondary Region files by file name; none when the world has none.</summary>
    private List<KeyValuePair<string, byte[]>> ReadSecondaryFiles() =>
    [
        .. listEmbeddedResources.Execute(RegionsFolder)
            .Where(name => name.EndsWith(value: SecondaryExtension, comparisonType: StringComparison.Ordinal))
            .Select(name => KeyValuePair.Create(key: name[RegionsFolder.Length..], value: ReadBytes(name))),
    ];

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
