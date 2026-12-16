namespace Beacon.Core.Tests.Commands.Level;

public class ParseLevelMapTests
{
    private readonly TileMap _map = new();

    private void Parse(string text) => TestTileMaps.TextParser(_map).Execute(text);

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void StoresSolidTilesAndTheSpawnWithEitherLineEnding(string newline)
    {
        Parse(string.Join(newline, "...", ".P#", "##.") + newline);

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 2), new TileCoordinate(X: 1, Y: 2), new TileCoordinate(X: 2, Y: 1)],
            actual: _map.SolidsWithin(width: 3, height: 3)
        );
        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 1), actual: _map.Spawn);
    }

    [Fact]
    public void WallsAreTileAhAndEmptySpaceIsTileZero()
    {
        Parse("..\nP#");

        var find = new FindTileCell(_map);
        Assert.Equal(expected: ("tiles", 8), actual: find.Execute(new TileCoordinate(X: 1, Y: 1)));
        Assert.Equal(expected: ("tiles", 0), actual: find.Execute(new TileCoordinate(X: 0, Y: 0)));
    }

    [Fact]
    public void ParsingAgainReplacesThePreviousMap()
    {
        Parse("P##");
        Parse("#P");

        Assert.Equal(expected: [new TileCoordinate(X: 0, Y: 0)], actual: _map.SolidsWithin(width: 2, height: 1));
        Assert.Equal(expected: TileType.Solid, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 2, Y: 0)));
        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 0), actual: _map.Spawn);
    }

    [Fact]
    public void StoresTheNpcSpawnFromItsMarker()
    {
        Parse("P.N\n###");

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 0)], actual: _map.TilesOf(TestEnemyTypes.Orc));
        Assert.Equal(expected: 3, actual: _map.SolidsWithin(width: 3, height: 2).Count);
    }

    [Fact]
    public void EveryNpcMarkerIsAnOrcSpawn()
    {
        Parse("N.N\nP.N\n###");

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 2, Y: 0), new TileCoordinate(X: 2, Y: 1)],
            actual: _map.TilesOf(TestEnemyTypes.Orc)
        );
    }

    [Fact]
    public void StoresTheJawBatSpawnFromItsMarkerAsAnEmptyTile()
    {
        Parse("P.J\n###");

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 0)], actual: _map.TilesOf(TestEnemyTypes.JawBat));
        Assert.Equal(expected: 3, actual: _map.SolidsWithin(width: 3, height: 2).Count);
    }

    [Fact]
    public void WithoutAJawBatMarkerThereIsNoJawBatEvenAfterAMapThatHadOne()
    {
        Parse("P.J");
        Parse(".P.");

        Assert.Empty(_map.TilesOf(TestEnemyTypes.JawBat));
    }

    [Fact]
    public void StoresEveryJawBatMarkerInReadingOrder()
    {
        Parse("J.J\nP.J\n###");

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 2, Y: 0), new TileCoordinate(X: 2, Y: 1)],
            actual: _map.TilesOf(TestEnemyTypes.JawBat)
        );
    }

    [Fact]
    public void WithoutAnNpcMarkerThereIsNoOrcEvenAfterAMapThatHadOne()
    {
        Parse("P.N");
        Parse(".P.");

        Assert.Empty(_map.TilesOf(TestEnemyTypes.Orc));
    }

    [Fact]
    public void StoresTheBeaconTileFromItsMarkerAsAnEmptyTile()
    {
        Parse("P..\n.B#");

        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 1), actual: Assert.Single(_map.Beacons).Tile);
        Assert.Equal(expected: TileType.Empty, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 1, Y: 1)));
    }

    [Fact]
    public void WithoutABeaconMarkerTheLevelHasNoBeaconsEvenAfterAMapThatHadOne()
    {
        Parse("P.B");
        Parse(".P.");

        Assert.Empty(_map.Beacons);
    }

    [Fact]
    public void ACapitalMarkerIsAnActiveBeaconAndALowercaseOneAnInactiveBeacon()
    {
        Parse("PB.b\n.b.B");

        Assert.Equal(
            expected: [(1, 0, true), (3, 0, false), (1, 1, false), (3, 1, true)],
            actual: _map.Beacons.Select(b => (b.Tile.X, b.Tile.Y, b.Active)).ToArray()
        );
        Assert.Equal(expected: TileType.Empty, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 3, Y: 0)));
    }

    [Fact]
    public void ShortRowsEndInEmptyTilesAndOutsideTheLevelIsSolid()
    {
        Parse("P...\n#\n");
        var find = _map.TypeFinder();

        Assert.Equal(expected: TileType.Empty, actual: find.Execute(new TileCoordinate(X: 3, Y: 1)));
        Assert.Equal(expected: TileType.Solid, actual: find.Execute(new TileCoordinate(X: 0, Y: 2)));
        Assert.Equal(expected: TileType.Solid, actual: find.Execute(new TileCoordinate(X: -1, Y: 0)));
        Assert.Equal(expected: TileType.Solid, actual: find.Execute(new TileCoordinate(X: 4, Y: 0)));
    }

    [Fact]
    public void ALevelWiderThanARegionIsSplitIntoRegionsThatReadBackTheSame()
    {
        var row = new string(c: '.', count: 300) + "#";
        Parse("P" + row[1..] + "\n" + row);
        var find = _map.TypeFinder();

        Assert.Equal(expected: 2, actual: _map.Regions.Count);
        Assert.Equal(expected: TileType.Empty, actual: find.Execute(new TileCoordinate(X: 299, Y: 1)));
        Assert.Equal(expected: TileType.Solid, actual: find.Execute(new TileCoordinate(X: 300, Y: 1)));
    }

    [Theory]
    [InlineData("###")]
    [InlineData("P.P")]
    [InlineData("P.x")]
    public void RejectsAMapWithoutExactlyOneSpawnOrWithUnknownMarkers(string text) =>
        Assert.Throws<FormatException>(() => Parse(text));

    [Fact]
    public void ForgetsThePreviousLevelsLayers()
    {
        var map = TestTileMaps.WithALayer();

        TestTileMaps.TextParser(map).Execute("P");

        Assert.Empty(map.Layers);
    }

    private const string BruteTypes = """
        { "types": [
          { "name": "orc", "kind": "orc", "stats": "s", "sheet": "s", "image": "i", "marker": "N", "colour": "000080" },
          { "name": "brute", "kind": "orc", "stats": "s", "sheet": "s", "image": "i", "marker": "X", "colour": "112233" }
        ] }
        """;

    [Fact]
    public void ARegisteredMarkerSpawnsItsTypeAtItsTile()
    {
        TestTileMaps.TextParser(_map, enemyTypes: TestEnemyTypes.Registry(BruteTypes)).Execute("P.XN\n####");

        Assert.Equal(
            expected: [
                TestEnemyTypes.BruteAt(x: 2, y: 0),
                TestEnemyTypes.OrcAt(x: 3, y: 0),
            ],
            actual: _map.EnemySpawns
        );
    }

    [Fact]
    public void AnUnregisteredCharacterStillThrows()
    {
        var error = Assert.Throws<FormatException>(() => Parse("P.X\n###"));

        Assert.Equal(expected: "Unexpected 'X' at row 1, column 3 of the level map.", actual: error.Message);
    }
}
