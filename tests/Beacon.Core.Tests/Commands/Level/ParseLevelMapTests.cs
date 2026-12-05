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
            [new TileCoordinate(0, 2), new TileCoordinate(1, 2), new TileCoordinate(2, 1)],
            _map.SolidsWithin(3, 3));
        Assert.Equal(new TileCoordinate(1, 1), _map.Spawn);
    }

    [Fact]
    public void ParsingAgainReplacesThePreviousMap()
    {
        Parse("P##");
        Parse("#P");

        Assert.Equal([new TileCoordinate(0, 0)], _map.SolidsWithin(2, 1));
        Assert.Equal(TileType.Solid, new FindTileType(_map).Execute(new TileCoordinate(2, 0)));
        Assert.Equal(new TileCoordinate(1, 0), _map.Spawn);
    }

    [Fact]
    public void StoresTheNpcSpawnFromItsMarker()
    {
        Parse("P.N\n###");

        Assert.Equal(new TileCoordinate(2, 0), _map.NpcSpawn);
        Assert.Equal(3, _map.SolidsWithin(3, 2).Count);
    }

    [Fact]
    public void WithoutAnNpcMarkerTheNpcSpawnsWithThePlayerEvenAfterAMapThatHadOne()
    {
        Parse("P.N");
        Parse(".P.");

        Assert.Equal(new TileCoordinate(1, 0), _map.NpcSpawn);
    }

    [Fact]
    public void StoresTheBeaconTileFromItsMarkerAsAnEmptyTile()
    {
        Parse("P..\n.B#");

        Assert.Equal(new TileCoordinate(1, 1), _map.BeaconTile);
        Assert.Equal(TileType.Empty, new FindTileType(_map).Execute(new TileCoordinate(1, 1)));
    }

    [Fact]
    public void WithoutABeaconMarkerTheBeaconDefaultsToTheOriginEvenAfterAMapThatHadOne()
    {
        Parse("P.B");
        Parse(".P.");

        Assert.Equal(new TileCoordinate(0, 0), _map.BeaconTile);
    }

    [Fact]
    public void ShortRowsEndInEmptyTilesAndOutsideTheLevelIsSolid()
    {
        Parse("P...\n#\n");
        var find = new FindTileType(_map);

        Assert.Equal(TileType.Empty, find.Execute(new TileCoordinate(3, 1)));
        Assert.Equal(TileType.Solid, find.Execute(new TileCoordinate(0, 2)));
        Assert.Equal(TileType.Solid, find.Execute(new TileCoordinate(-1, 0)));
        Assert.Equal(TileType.Solid, find.Execute(new TileCoordinate(4, 0)));
    }

    [Fact]
    public void ALevelWiderThanARegionIsSplitIntoRegionsThatReadBackTheSame()
    {
        var row = new string('.', 300) + "#";
        Parse("P" + row[1..] + "\n" + row);
        var find = new FindTileType(_map);

        Assert.Equal(2, _map.Regions.Count);
        Assert.Equal(TileType.Empty, find.Execute(new TileCoordinate(299, 1)));
        Assert.Equal(TileType.Solid, find.Execute(new TileCoordinate(300, 1)));
    }

    [Theory]
    [InlineData("PBB")]
    [InlineData("P.N.N")]
    [InlineData("###")]
    [InlineData("P.P")]
    [InlineData("P.x")]
    public void RejectsAMapWithoutExactlyOneSpawnOrWithUnknownMarkers(string text) =>
        Assert.Throws<FormatException>(() => Parse(text));
}
