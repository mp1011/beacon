namespace Beacon.LightBaker.Commands;

/// <summary>
/// Loads the saved world from a content folder (<c>src/Content</c>) as the game does and brings
/// <c>World/beacons.light</c> up to date: it traces only the Beacons whose light the file does not hold (see
/// <see cref="BakeLightCache"/>), or every one when it cannot be read, and leaves a file that would not change untouched.
/// Returns the file, what was done to it and its size. Throws as the parsers do for a world that cannot be loaded, leaving
/// the file as it was.
/// </summary>
[ExceedsDependencyLimit("Parses each of the world's files with its own Command, then bakes and writes the cache.")]
public sealed class BakeWorldLight(
    ParseLightSpreadTuning parseLightSpreadTuning,
    ParseEnemyTypes parseEnemyTypes,
    ParseTileSheet parseTileSheet,
    ListWorldTileSets listWorldTileSets,
    ParseWorldRegions parseWorldRegions,
    ParseWorldBeacons parseWorldBeacons,
    ParseWorld parseWorld,
    ReadLightCache readLightCache,
    BakeLightCache bakeLightCache,
    WriteLightCache writeLightCache)
{
    public (string File, int Reused, int Traced, int Dropped, bool Written, long Bytes) Execute(string contentFolder)
    {
        parseLightSpreadTuning.Execute(
            File.ReadAllText(Path.Combine(contentFolder, path2: "Config", path3: "light_spread.json"))
        );
        LoadEnemyTypes(contentFolder);
        var folder = Path.Combine(contentFolder, path2: "World");
        var regions = parseWorldRegions.Execute(File.ReadAllText(Path.Combine(folder, path2: "regions.json")));
        var beacons = parseWorldBeacons.Execute(File.ReadAllText(Path.Combine(folder, path2: "beacons.json")));
        var regionFiles = regions.ToDictionary(
            keySelector: region => region.Name,
            elementSelector: region => File.ReadAllBytes(
                Path.Combine(folder, path2: "Regions", path3: region.Name + ".region")
            )
        );
        var named = regionFiles.Select(file => KeyValuePair.Create(key: file.Key + ".region", value: file.Value));
        LoadTileSets(contentFolder, regionFiles: named, worldFolder: folder);
        parseWorld.Execute(regions, regionFiles, beacons);

        var file = Path.Combine(folder, path2: LoadLightCache.FileName);
        var old = File.Exists(file) ? File.ReadAllBytes(file) : null;
        var (lights, reused, traced, dropped) = bakeLightCache.Execute(beacons, previous: Read(old));
        var bytes = writeLightCache.Execute(lights);

        var written = old is null || !old.AsSpan().SequenceEqual(bytes);
        if (written)
        {
            var temporary = file + ".tmp";
            File.WriteAllBytes(path: temporary, bytes);
            File.Move(sourceFileName: temporary, destFileName: file, overwrite: true);
        }

        return (file, reused, traced, dropped, written, bytes.LongLength);
    }

    /// <summary>Loads the enemy types, which parsing the world checks its enemies against.</summary>
    private void LoadEnemyTypes(string contentFolder)
    {
        const string Name = "enemies.json";
        var json = File.ReadAllText(Path.Combine(contentFolder, path2: "Config", path3: Name));
        try
        {
            parseEnemyTypes.Execute(json);
        }
        catch (Exception exception) when (exception is FormatException or System.Text.Json.JsonException or KeyNotFoundException)
        {
            throw new FormatException(
                message: $"{Name} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }
    }

    /// <summary>Loads each sheet the world's region files use, naming one that is missing or broken.</summary>
    private void LoadTileSets(
        string contentFolder,
        IEnumerable<KeyValuePair<string, byte[]>> regionFiles,
        string worldFolder)
    {
        var secondaryFiles = Directory.Exists(Path.Combine(worldFolder, path2: "Regions"))
            ? Directory.GetFiles(Path.Combine(worldFolder, path2: "Regions"), searchPattern: "*.secondary")
                .Order(StringComparer.Ordinal)
                .Select(path => KeyValuePair.Create(key: Path.GetFileName(path), value: File.ReadAllBytes(path)))
                .ToList()
            : [];
        foreach (var name in listWorldTileSets.Execute(regionFiles, secondaryFiles))
        {
            try
            {
                parseTileSheet.Execute(
                    name,
                    image: name + ".pixels.png",
                    json: File.ReadAllText(Path.Combine(contentFolder, path2: name + ".pixels.json"))
                );
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException or FormatException or System.Text.Json.JsonException)
            {
                throw new FormatException(
                    message: $"The tile set '{name}' cannot be loaded. {exception.Message}",
                    innerException: exception
                );
            }
        }
    }

    private List<CachedBeaconLight> Read(byte[]? bytes)
    {
        try
        {
            return bytes is null ? [] : readLightCache.Execute(bytes);
        }
        catch (FormatException)
        {
            // An older format or a damaged file: there is nothing to reuse.
            return [];
        }
    }
}
