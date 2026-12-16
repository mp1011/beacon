namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>Ground from each column's surface down, water above it from sea level (y = 0) down, and empty elsewhere.</summary>
public sealed class GenerateWorldTiles
{
    public WorldTiles Execute(WorldGenerationSettings settings, int[] surface)
    {
        var tiles = new int[surface.Length, settings.BottomY - settings.TopY];
        for (var x = 0; x < surface.Length; x++)
        {
            for (var y = settings.TopY; y < settings.BottomY; y++)
            {
                tiles[x, y - settings.TopY] =
                    y >= surface[x] ? WorldTiles.Ground
                    : y >= 0 ? WorldTiles.Water
                    : WorldTiles.Empty;
            }
        }

        return new WorldTiles(settings.TopY, tiles);
    }
}
