namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map with an ASCII level: one character per tile, one line per row, row 1 at Y 0. Short rows end
/// in empty tiles; outside the level is solid.
/// <c>#</c> is the wall tile AH of the <c>tiles</c> sheet, <c>.</c> is empty and exactly one <c>P</c> marks the player spawn. At most one <c>N</c> marks the
/// NPC spawn; without it the NPC spawns with the player. At most one <c>J</c> marks the JawBat spawn, likewise defaulting
/// to the player's. Any number of <c>B</c> mark active Beacons and <c>b</c> inactive ones, each on an empty tile; without
/// any the level has no Beacon and is dark. The map is left with no layers.
/// </summary>
public sealed class ParseLevelMap(
    TileMap tileMap,
    SplitIntoTileRegions splitIntoTileRegions,
    PlaceTileRegions placeTileRegions)
{
    public void Execute(string text)
    {
        TileCoordinate? spawn = null;
        TileCoordinate? npcSpawn = null;
        TileCoordinate? jawBatSpawn = null;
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
                    case 'N' when npcSpawn is null:
                        npcSpawn = new TileCoordinate(x, y);
                        break;
                    case 'J' when jawBatSpawn is null:
                        jawBatSpawn = new TileCoordinate(x, y);
                        break;
                    case 'B':
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: true));
                        break;
                    case 'b':
                        beacons.Add(new LevelBeacon(new TileCoordinate(x, y), active: false));
                        break;
                    default:
                        throw new FormatException($"Unexpected '{rows[y][x]}' at row {y + 1}, column {x + 1} of the level map.");
                }
            }
        }

        var spawnTile = spawn ?? throw new FormatException("The level map has no 'P' spawn marker.");
        placeTileRegions.Execute(splitIntoTileRegions.Execute(grid));
        tileMap.Spawn = spawnTile;
        tileMap.NpcSpawn = npcSpawn ?? tileMap.Spawn;
        tileMap.JawBatSpawn = jawBatSpawn ?? tileMap.Spawn;
        tileMap.Beacons = beacons;
        tileMap.Layers = [];
    }
}
