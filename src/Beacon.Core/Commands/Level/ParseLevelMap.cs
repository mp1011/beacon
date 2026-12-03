using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>
/// Replaces the tile map with an ASCII level: one character per tile, one line per row.
/// <c>#</c> is solid, <c>.</c> is empty and exactly one <c>P</c> marks the player spawn. At most one <c>N</c> marks the
/// NPC spawn; without it the NPC spawns with the player.
/// </summary>
public sealed class ParseLevelMap(TileMap tileMap)
{
    public void Execute(string text)
    {
        tileMap.Tiles.Clear();
        TileCoordinate? spawn = null;
        TileCoordinate? npcSpawn = null;
        var rows = text.ReplaceLineEndings("\n").Split('\n');

        for (var y = 0; y < rows.Length; y++)
        {
            for (var x = 0; x < rows[y].Length; x++)
            {
                switch (rows[y][x])
                {
                    case '#':
                        tileMap.Tiles[new TileCoordinate(x, y)] = TileType.Solid;
                        break;
                    case '.':
                        break;
                    case 'P' when spawn is null:
                        spawn = new TileCoordinate(x, y);
                        break;
                    case 'N' when npcSpawn is null:
                        npcSpawn = new TileCoordinate(x, y);
                        break;
                    default:
                        throw new FormatException($"Unexpected '{rows[y][x]}' at row {y + 1}, column {x + 1} of the level map.");
                }
            }
        }

        tileMap.Spawn = spawn ?? throw new FormatException("The level map has no 'P' spawn marker.");
        tileMap.NpcSpawn = npcSpawn ?? tileMap.Spawn;
    }
}
