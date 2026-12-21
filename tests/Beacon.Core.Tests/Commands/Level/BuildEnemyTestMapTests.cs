namespace Beacon.Core.Tests.Commands.Level;

public class BuildEnemyTestMapTests
{
    private readonly EnemyTypeRegistry _registry = new()
    {
        Types =
        [
            new EnemyTypeDefinition(
                Name: "orc",
                Kind: "orc",
                StatsFile: "s",
                SheetFile: "s",
                ImageFile: "i",
                Marker: 'N',
                Colour: 1
            ),
            new EnemyTypeDefinition(
                Name: "scittertooth",
                Kind: "scittertooth",
                StatsFile: "s",
                SheetFile: "s",
                ImageFile: "i",
                Marker: 'S',
                Colour: 3
            ),
            new EnemyTypeDefinition(
                Name: "jawbat",
                Kind: "jawbat",
                StatsFile: "s",
                SheetFile: "s",
                ImageFile: "i",
                Marker: 'J',
                Colour: 2
            ),
        ],
    };

    private string? Build(string name) => new BuildEnemyTestMap(_registry).Execute(name);

    [Fact]
    public void HasOneEnemyOfTheTypePerDarkLevelBand()
    {
        var text = Build("JawBat")!;

        Assert.Equal(expected: DarkLevelBands.BandCount, actual: text.Count(character => character == 'J'));
        Assert.DoesNotContain(expected: 'N', collection: text);
    }

    [Fact]
    public void ParsesWithABeaconAPlayerAndEnemiesFartherFromTheBeaconInOrder()
    {
        var map = new TileMap();

        TestTileMaps.TextParser(map, enemyTypes: _registry).Execute(Build("orc")!);

        Assert.Single(map.Beacons);
        Assert.Equal(expected: DarkLevelBands.BandCount, actual: map.EnemySpawns.Count);
        var xs = map.EnemySpawns.Select(spawn => spawn.Tile.X).ToList();
        Assert.Equal(expected: xs.Order().ToList(), actual: xs);
    }

    [Fact]
    public void EachEnemyIsRaisedAboveThePlayersFloorByTheSameAmount()
    {
        var map = new TileMap();

        TestTileMaps.TextParser(map, enemyTypes: _registry).Execute(Build("orc")!);

        var raised = map.EnemySpawns.Select(spawn => map.Spawn.Y - spawn.Tile.Y).Distinct().ToList();
        Assert.Single(raised);
        Assert.True(raised[0] > 0);
    }

    [Fact]
    public void EachEnemyIsInItsOwnBandThanksToStayingNearTheBeaconsHeight()
    {
        var map = new TileMap();

        TestTileMaps.TextParser(map, enemyTypes: _registry).Execute(Build("orc")!);

        // A few tiles of height change the light distance by only a few tiles, far less than a band is wide.
        var beacon = map.Beacons.Single().Tile;
        Assert.All(
            collection: map.EnemySpawns,
            action: spawn => Assert.InRange(actual: Math.Abs(spawn.Tile.Y - beacon.Y), low: 0, high: 3)
        );
    }

    [Theory]
    [InlineData("orc")]
    [InlineData("jawbat")]
    [InlineData("scittertooth")]
    public void EachEnemyStandsOnAPlatformWithADropToBothSidesThatThePlayerCanJumpBackUp(string name)
    {
        var lines = Build(name)!.Split('\n');
        var marker = _registry.Types.Single(type => type.Name == name).Marker;

        var enemies = lines
            .SelectMany((line, y) => line.Select((character, x) => (character, x, y)))
            .Where(cell => cell.character == marker)
            .ToList();

        Assert.Equal(expected: DarkLevelBands.BandCount, actual: enemies.Count);
        foreach (var (_, x, y) in enemies)
        {
            Assert.Equal(expected: '#', actual: lines[y + 1][x]);
            foreach (var direction in new[] { -1, 1 })
            {
                var edge = x;
                while (lines[y + 1][edge + direction] == '#')
                {
                    edge += direction;
                }

                // The platform ends at the next column, where the ground falls away: lower, but within a jump.
                var depth = 0;
                while (lines[y + 1 + depth][edge + direction] != '#')
                {
                    depth++;
                }

                Assert.InRange(actual: depth, low: 1, high: 3);
                Assert.InRange(actual: Math.Abs(edge - x), low: 1, high: 4);
            }
        }
    }

    [Fact]
    public void ReturnsNullForAnUnknownEnemy() => Assert.Null(Build("Dragon"));
}
