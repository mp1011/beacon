namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Reads the <c>&lt;name&gt;.region</c> file of each region that has one. A broken file, or one that lists a tile set that
/// is not in <c>catalog</c> or an enemy whose type is not in <c>enemyTypes</c> (when given), throws <see cref="FormatException"/> naming it.
/// </summary>
public sealed class ReadRegionTileMaps(ReadRegionTileMap read)
{
    public List<TileRegion> Execute(
        IReadOnlyList<WorldRegion> regions,
        string folder,
        IReadOnlyCollection<string>? catalog = null,
        IReadOnlyCollection<string>? enemyTypes = null)
    {
        var maps = new List<TileRegion>();
        foreach (var region in regions)
        {
            var path = Path.Combine(folder, region.Name + ".region");
            if (!File.Exists(path))
            {
                continue;
            }

            try
            {
                var map = read.Execute(File.ReadAllBytes(path));
                TileSlots.CheckListed(sheets: map.Sheets, catalog);
                if (enemyTypes is not null && map.Enemies.FirstOrDefault(enemy => !enemyTypes.Contains(enemy.Type)) is { } unknown)
                {
                    throw new FormatException($"It holds an enemy of type '{unknown.Type}', which enemies.json does not have.");
                }

                maps.Add(map);
            }
            catch (FormatException exception)
            {
                throw new FormatException(
                    message: $"{path} cannot be loaded. {exception.Message}",
                    innerException: exception
                );
            }
        }

        return maps;
    }
}
