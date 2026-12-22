namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Makes a folder's <c>.region</c> files match the regions: writes <c>&lt;name&gt;.region</c> for each from the world,
/// with tiles outside it empty, and the enemies on its tiles, and removes those of no region. Other files are left alone. A file that cannot be written
/// or removed throws <see cref="IOException"/> naming it.
/// </summary>
public sealed class ExportRegionTileMaps(WriteRegionTileMap write)
{
    private const string Extension = ".region";

    /// <param name="catalog">The tile sets the tile numbers of the world pick from, by slot; just <c>tiles</c> if null.</param>
    /// <param name="enemies">Every placed enemy; each goes in the file of the region covering its tile, if any.</param>
    public (int Written, int Removed) Execute(
        IReadOnlyList<WorldRegion> regions,
        WorldTiles world,
        string folder,
        IReadOnlyList<string>? catalog = null,
        IReadOnlyList<EnemySpawn>? enemies = null)
    {
        catalog ??= [TileSheet.DefaultName];
        Naming(path: folder, action: () => Directory.CreateDirectory(folder));

        var kept = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var region in regions)
        {
            var path = Path.Combine(folder, region.Name + Extension);
            int TileIn(int x, int y) => x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY
                ? world.At(x, y)
                : WorldTiles.Empty;
            var numbers = new HashSet<int>();
            for (var y = region.Bounds.Top; y < region.Bounds.Bottom; y++)
            {
                for (var x = region.Bounds.Left; x < region.Bounds.Right; x++)
                {
                    numbers.Add(TileIn(x, y));
                }
            }

            var (sheets, toFile) = TileSlots.ForFile(regionSets: region.Sets, catalog, numbers);
            var bytes = write.Execute(
                region.Bounds,
                sheets,
                tileAt: (x, y) => toFile(TileIn(x, y)),
                enemies: enemies?.Where(enemy => region.Bounds.Contains(x: enemy.Tile.X, y: enemy.Tile.Y)).ToList()
            );
            Naming(path, action: () => Replace(path, bytes));
            kept.Add(path);
        }

        var stale = Directory.GetFiles(folder)
            .Where(path => Path.GetExtension(path).ToLowerInvariant() == Extension && !kept.Contains(path))
            .ToList();
        foreach (var path in stale)
        {
            Naming(path, action: () => File.Delete(path));
        }

        return (regions.Count, stale.Count);
    }

    /// <summary>Written aside and moved into place, so a failure never leaves half a file.</summary>
    internal static void Replace(string path, byte[] bytes)
    {
        var folder = Path.GetDirectoryName(path)!;
        var temporary = Path.Combine(path1: folder, path2: Path.GetRandomFileName() + ".tmp");
        try
        {
            File.WriteAllBytes(path: temporary, bytes);
            File.Move(sourceFileName: temporary, destFileName: path, overwrite: true);
        }
        finally
        {
            // Already gone when the move worked.
            File.Delete(temporary);
        }
    }

    /// <summary>Some errors, such as a move onto a locked file, do not say which file.</summary>
    internal static void Naming(string path, Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new IOException(message: $"{path}: {exception.Message}", innerException: exception);
        }
    }
}
