namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the tile sheets the regions use and the whole world with its precomputed light, then starts it at the first
/// Beacon. The world's files are those given, or else the ones embedded in the web build (<c>World/</c>). Tile sheets are
/// always the embedded ones. Given progress to keep, it is restored as the world starts.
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
    private const string EmbeddedFolder = "World/";
    private const string RegionsFolder = "Regions/";
    private const string RegionExtension = ".region";
    private const string SecondaryExtension = ".secondary";

    /// <param name="files">The world's files by their path in <c>Content/World</c>, such as <c>Regions/a.region</c>.</param>
    /// <param name="keep">What the player had in the world this one replaces.</param>
    public void Execute(IReadOnlyDictionary<string, byte[]>? files = null, KeptProgress? keep = null)
    {
        files ??= ReadEmbeddedFiles();
        var regions = Parse(files, name: "regions.json", parse: parseWorldRegions.Execute);
        var beacons = Parse(files, name: "beacons.json", parse: parseWorldBeacons.Execute);

        // A region without a file is left out, for parsing the world to report.
        var regionFiles = new Dictionary<string, byte[]>();
        foreach (var region in regions)
        {
            if (files.TryGetValue(key: RegionsFolder + region.Name + RegionExtension, value: out var bytes))
            {
                regionFiles[region.Name] = bytes;
            }
        }

        var secondaryFiles = files
            .Where(file => file.Key.EndsWith(value: SecondaryExtension, comparisonType: StringComparison.Ordinal))
            .OrderBy(keySelector: file => file.Key, comparer: StringComparer.Ordinal)
            .Select(file => KeyValuePair.Create(key: file.Key[RegionsFolder.Length..], file.Value))
            .ToList();

        // The sheets the regions use, before they are placed.
        loadTileSheet.Execute(
            listWorldTileSets.Execute(
                regionFiles: regionFiles.Select(
                    file => KeyValuePair.Create(key: file.Key + RegionExtension, value: file.Value)
                ),
                secondaryFiles
            )
        );
        parseWorld.Execute(regions, regionFiles, beacons);
        parseSecondaryRegions.Execute(secondaryFiles);
        loadLightCache.Execute(files.GetValueOrDefault(LoadLightCache.FileName));

        startLevel.Execute(keep);
    }

    private Dictionary<string, byte[]> ReadEmbeddedFiles() =>
        listEmbeddedResources.Execute(EmbeddedFolder)
            .ToDictionary(keySelector: name => name[EmbeddedFolder.Length..], elementSelector: ReadBytes);

    /// <summary>Parses a world file, naming it in the error if it is missing or breaks a rule.</summary>
    private static T Parse<T>(IReadOnlyDictionary<string, byte[]> files, string name, Func<string, T> parse)
    {
        if (!files.TryGetValue(key: name, value: out var bytes))
        {
            throw new FormatException($"{EmbeddedFolder}{name} is missing.");
        }

        using var reader = new StreamReader(new MemoryStream(bytes));
        try
        {
            return parse(reader.ReadToEnd());
        }
        catch (Exception exception) when (exception is FormatException or System.Text.Json.JsonException)
        {
            throw new FormatException(
                message: $"{EmbeddedFolder}{name} cannot be loaded. {exception.Message}",
                innerException: exception
            );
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
