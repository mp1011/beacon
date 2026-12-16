namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map with an ASCII level: one character per tile, one line per row, row 1 at Y 0. Short rows end
/// in empty tiles; outside the level is solid.
/// <c>#</c> is the wall tile AH of the <c>tiles</c> sheet, <c>.</c> is empty and exactly one <c>P</c> marks the player spawn. Any marker character an enemy type declares in the <see cref="EnemyTypeRegistry"/> (by default <c>N</c> for an orc and <c>J</c> for a JawBat) spawns one enemy of that type; with none the level has no enemy. Any number of <c>B</c> mark active Beacons and <c>b</c> inactive ones, each on an empty tile; without
/// any the level has no Beacon and is dark. The map is left with no layers.
/// </summary>
public sealed class ParseLevelMap(
    TileMap tileMap,
    EnemyTypeRegistry enemyTypes,
    SplitIntoTileRegions splitIntoTileRegions,
    PlaceTileRegions placeTileRegions)
{
    public void Execute(string text)
    {
        TileCoordinate? spawn = null;
        var enemySpawns = new List<EnemySpawn>();
        var beacons = new List<LevelBeacon>();
        var rows = text.ReplaceLineEndings("\n").Split('\n');
        if (rows.Length > 1 && rows[^1].Length == 0)
        {
            // A final line break ends the last row; it does not start another.
            rows = rows[..^1];
        }

        var grid = new int[Math.Max(1, rows.Max(row => row.Length)), rows.Length];

        for (var y = 0; y < rows.Length; y++)
        {
            for (var x = 0; x < rows[y].Length; x++)
            {
                switch (rows[y][x])
                {
                    case '#':
                        grid[x, y] = TileSheet.WallTile;
                        break;
                    case '.':
                        break;
                    case 'P' when spawn is null:
                        spawn = new TileCoordinate(x, y);
                        break;
                    case 'B':
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: true));
                        break;
                    case 'b':
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: false));
                        break;
                    case var marker when enemyTypes.FindByMarker(marker) is { } enemyType:
                        enemySpawns.Add(new EnemySpawn(Type: enemyType.Name, Tile: new TileCoordinate(x, y)));
                        break;
                    default:
                        throw new FormatException($"Unexpected '{rows[y][x]}' at row {y + 1}, column {x + 1} of the level map.");
                }
            }
        }

        var spawnTile = spawn ?? throw new FormatException("The level map has no 'P' spawn marker.");
        placeTileRegions.Execute(splitIntoTileRegions.Execute(grid));
        tileMap.Spawn = spawnTile;
        tileMap.EnemySpawns = enemySpawns;
        tileMap.Beacons = beacons;
        tileMap.Layers = [];
    }
}
