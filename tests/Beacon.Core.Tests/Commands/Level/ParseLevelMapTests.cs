using Beacon.Core.Commands.Level;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Level;

public class ParseLevelMapTests
{
    private readonly TileMap _map = new();

    private void Parse(string text) => new ParseLevelMap(_map).Execute(text);

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void StoresSolidTilesAndTheSpawnWithEitherLineEnding(string newline)
    {
        Parse(string.Join(newline, "...", ".P#", "##.") + newline);

        Assert.Equal(
            [new TileCoordinate(0, 2), new TileCoordinate(1, 2), new TileCoordinate(2, 1)],
            _map.Tiles.Where(t => t.Value == TileType.Solid).Select(t => t.Key).OrderBy(c => c.X));
        Assert.Equal(3, _map.Tiles.Count);
        Assert.Equal(new TileCoordinate(1, 1), _map.Spawn);
    }

    [Fact]
    public void ParsingAgainReplacesThePreviousMap()
    {
        Parse("P##");
        Parse("#P");

        Assert.Equal([new TileCoordinate(0, 0)], _map.Tiles.Keys);
        Assert.Equal(new TileCoordinate(1, 0), _map.Spawn);
    }

    [Fact]
    public void StoresTheNpcSpawnFromItsMarker()
    {
        Parse("P.N\n###");

        Assert.Equal(new TileCoordinate(2, 0), _map.NpcSpawn);
        Assert.Equal(3, _map.Tiles.Count);
    }

    [Fact]
    public void WithoutAnNpcMarkerTheNpcSpawnsWithThePlayerEvenAfterAMapThatHadOne()
    {
        Parse("P.N");
        Parse(".P.");

        Assert.Equal(new TileCoordinate(1, 0), _map.NpcSpawn);
    }

    [Theory]
    [InlineData("P.N.N")]
    [InlineData("###")]
    [InlineData("P.P")]
    [InlineData("P.x")]
    public void RejectsAMapWithoutExactlyOneSpawnOrWithUnknownMarkers(string text) =>
        Assert.Throws<FormatException>(() => Parse(text));
}
