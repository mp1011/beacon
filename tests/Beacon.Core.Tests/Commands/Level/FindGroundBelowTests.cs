namespace Beacon.Core.Tests.Commands.Level;

public class FindGroundBelowTests
{
    private readonly TileMap _map = TestTileMaps.Open(left: 0, top: 0, width: 10, height: 10);

    private int GroundBelow(int x, int y) => new FindGroundBelow(_map.ShapeFinder()).Execute(new PixelPoint(x, y));

    [Fact]
    public void APlatformCountsAsGround()
    {
        _map.SetPlatform(x: 1, y: 3);

        Assert.Equal(expected: 3 * TileMap.TileSize, actual: GroundBelow(x: 20, y: 0));
    }

    [Theory]
    [InlineData(TileType.SlantFloor)]
    [InlineData(TileType.SlantFloorPlatform)]
    public void ASlantedFloorIsGroundAtItsLine(TileType type)
    {
        _map.SetSlant(x: 1, y: 3, type, left: 0, right: 1);

        var line = new Slant(LeftY: 0, RightY: 1).FloorAt(4);
        Assert.Equal(expected: 3 * TileMap.TileSize + line, actual: GroundBelow(x: 20, y: 0));
    }

    [Fact]
    public void AWindowCountsAsGroundButBackgroundAndWaterDoNot()
    {
        _map.Set(x: 1, y: 2, TileType.Background);
        _map.Set(x: 1, y: 3, TileType.Water);
        _map.Set(x: 1, y: 4, TileType.Window);

        Assert.Equal(expected: 4 * TileMap.TileSize, actual: GroundBelow(x: 20, y: 0));
    }

    [Fact]
    public void IsTheTopOfTheFirstSolidTileUnderThePoint()
    {
        _map.SetSolid(x: 2, y: 5);
        _map.SetSolid(x: 2, y: 8);
        _map.SetSolid(x: 3, y: 3); // another column

        Assert.Equal(expected: 5 * TileMap.TileSize, actual: GroundBelow(x: 3 * TileMap.TileSize - 1, y: 20));
    }

    [Fact]
    public void IsTheBottomOfTheMapOverAPit() =>
        Assert.Equal(expected: 10 * TileMap.TileSize, actual: GroundBelow(x: 40, y: 20));

    [Fact]
    public void IgnoresSolidTilesAboveThePoint()
    {
        _map.SetSolid(x: 0, y: 1);

        Assert.Equal(expected: 10 * TileMap.TileSize, actual: GroundBelow(x: 4, y: 40));
    }
}
