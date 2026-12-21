namespace Beacon.Core.Commands.Level;

/// <summary>
/// Builds the ASCII text of an enemy test map: the Light Test Map's hallway (a Beacon and the player at the left end),
/// made tall enough to jump in, with one enemy of the named type in each Dark Level band, nearest the Beacon first. Each
/// stands on a raised platform with a drop on both sides, which the player can jump back up from, so that an enemy can be
/// knocked off a ledge. Returns null when no enemy type has the name. The name is matched without regard to case.
/// </summary>
public sealed class BuildEnemyTestMap(EnemyTypeRegistry enemyTypes)
{
    private const int BeaconX = 2;
    private const int PlayerX = 4;

    /// <summary>The row the player stands in, on the floor. The rows above it are headroom for jumping and flying.</summary>
    private const int FloorRow = 9;

    /// <summary>How many tiles a platform stands above the floor: a drop the player can jump back up from.</summary>
    private const int PlatformHeight = 2;

    /// <summary>How many tiles of platform lie to each side of the enemy.</summary>
    private const int PlatformReach = 2;

    /// <summary>How many tiles from the Beacon each enemy stands: the middle of each band of <c>dark_level_bands.json</c>.</summary>
    private static readonly int[] DistancesFromBeacon = [7, 25, 60, 105, 165, 230];

    private static readonly int Width = BeaconX + DistancesFromBeacon[^1] + 40;

    public string? Execute(string name)
    {
        var type = enemyTypes.Types.FirstOrDefault(
            candidate => candidate.Name.Equals(value: name, comparisonType: StringComparison.OrdinalIgnoreCase)
        );
        if (type is null)
        {
            return null;
        }

        var wall = new string(c: '#', count: Width);
        var rows = new List<char[]>();
        for (var y = 0; y < FloorRow + 1; y++)
        {
            rows.Add(('#' + new string(c: '.', count: Width - 2) + '#').ToCharArray());
        }

        rows[0] = wall.ToCharArray();
        rows[FloorRow - 1][BeaconX] = 'B';
        rows[FloorRow][PlayerX] = 'P';
        foreach (var distance in DistancesFromBeacon)
        {
            var x = BeaconX + distance;
            for (var y = FloorRow - PlatformHeight + 1; y <= FloorRow; y++)
            {
                for (var platformX = x - PlatformReach; platformX <= x + PlatformReach; platformX++)
                {
                    rows[y][platformX] = '#';
                }
            }

            rows[FloorRow - PlatformHeight][x] = type.Marker;
        }

        var lines = rows.Select(row => new string(row)).Append(wall).Append(wall);
        return string.Join(separator: '\n', values: lines);
    }
}
