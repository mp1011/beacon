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
        Assert.All(
            collection: map.EnemySpawns,
            action: spawn => Assert.Equal(expected: map.Spawn.Y, actual: spawn.Tile.Y)
        );
    }

    [Fact]
    public void ReturnsNullForAnUnknownEnemy() => Assert.Null(Build("Dragon"));
}
