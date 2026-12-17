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
    ParseTileSheet parseTileSheet,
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
        parseTileSheet.Execute(
            name: TileSheet.DefaultName,
            image: "tiles.pixels.png",
            json: File.ReadAllText(Path.Combine(contentFolder, path2: "tiles.pixels.json"))
        );

        var folder = Path.Combine(contentFolder, path2: "World");
        var regions = parseWorldRegions.Execute(File.ReadAllText(Path.Combine(folder, path2: "regions.json")));
        var beacons = parseWorldBeacons.Execute(File.ReadAllText(Path.Combine(folder, path2: "beacons.json")));
        var regionFiles = regions.ToDictionary(
            keySelector: region => region.Name,
            elementSelector: region => File.ReadAllBytes(
                Path.Combine(folder, path2: "Regions", path3: region.Name + ".region")
            )
        );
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
