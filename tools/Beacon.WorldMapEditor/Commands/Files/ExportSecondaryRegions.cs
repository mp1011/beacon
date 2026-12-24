namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Makes a folder's <c>.secondary</c> files match the Secondary Regions: writes <c>&lt;name&gt;.secondary</c> for each, with
/// the tiles and mask kept for it, and removes those of no region. Other files are left alone. A file that cannot be written or
/// removed throws <see cref="IOException"/> naming it.
/// </summary>
public sealed class ExportSecondaryRegions(WriteSecondaryRegion write)
{
    public const string Extension = ".secondary";

    public (int Written, int Removed) Execute(
        IReadOnlyList<WorldRegion> regions,
        IReadOnlyDictionary<string, Dictionary<TileCoordinate, int>> tiles,
        string folder,
        IReadOnlyDictionary<string, HashSet<TileCoordinate>>? masks = null,
        IReadOnlyList<string>? catalog = null)
    {
        catalog ??= [TileSheet.DefaultName];
        ExportRegionTileMaps.Naming(path: folder, action: () => Directory.CreateDirectory(folder));

        var kept = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var region in regions)
        {
            var path = Path.Combine(folder, region.Name + Extension);
            tiles.TryGetValue(key: region.Name, value: out var own);
            HashSet<TileCoordinate>? masked = null;
            masks?.TryGetValue(key: region.Name, value: out masked);
            var (sheets, toFile) = TileSlots.ForFile(
                regionSets: region.Sets,
                catalog,
                numbers: own?.Values ?? Enumerable.Empty<int>()
            );
            var bytes = write.Execute(
                region,
                sheets,
                tiles: own?.ToDictionary(keySelector: tile => tile.Key, elementSelector: tile => toFile(tile.Value))
                    ?? [],
                mask: masked
            );
            ExportRegionTileMaps.Naming(path, action: () => ExportRegionTileMaps.Replace(path, bytes));
            kept.Add(path);
        }

        var stale = Directory.GetFiles(folder)
            .Where(path => Path.GetExtension(path).ToLowerInvariant() == Extension && !kept.Contains(path))
            .ToList();
        foreach (var path in stale)
        {
            ExportRegionTileMaps.Naming(path, action: () => File.Delete(path));
        }

        return (regions.Count, stale.Count);
    }
}
