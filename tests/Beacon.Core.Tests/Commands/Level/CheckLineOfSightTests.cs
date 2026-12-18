namespace Beacon.Core.Tests.Commands.Level;

public class CheckLineOfSightTests
{
    private readonly TileMap _map = TestTileMaps.Open();

    [Theory]
    [InlineData(5, 0)]
    [InlineData(-5, 0)]
    [InlineData(0, 5)]
    [InlineData(5, 3)]
    [InlineData(-3, -5)]
    public void IsClearAcrossEmptyTiles(int tilesRight, int tilesDown)
    {
        Assert.True(Look(tilesRight, tilesDown));
    }

    [Theory]
    [InlineData(4, 0, 2, 0)]
    [InlineData(-4, 0, -2, 0)]
    [InlineData(0, 4, 0, 2)]
    [InlineData(0, -4, 0, -2)]
    [InlineData(4, 4, 2, 2)]
    [InlineData(4, 2, 1, 0)]
    [InlineData(4, 2, 3, 2)]
    public void IsBlockedByASolidTileTheLineCrosses(int tilesRight, int tilesDown, int wallX, int wallY)
    {
        _map.SetSolid(wallX, wallY);

        Assert.False(Look(tilesRight, tilesDown));
    }

    [Fact]
    public void AWindowDoesNotBlockTheLine()
    {
        _map.Set(x: 2, y: 0, TileType.Window);

        Assert.True(Look(tilesRight: 4, tilesDown: 0));
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(2, -1)]
    [InlineData(5, 0)]
    public void IgnoresASolidTileOffTheLine(int wallX, int wallY)
    {
        _map.SetSolid(wallX, wallY);

        Assert.True(Look(tilesRight: 4, tilesDown: 0));
    }

    [Fact]
    public void DoesNotPassBetweenTwoSolidTilesTouchingAtACorner()
    {
        _map.SetSolid(x: 1, y: 0);
        _map.SetSolid(x: 0, y: 1);

        Assert.False(Look(tilesRight: 2, tilesDown: 2));
    }

    /// <summary>From the middle of tile (0,0) to the middle of the tile this far from it.</summary>
    private bool Look(int tilesRight, int tilesDown)
    {
        const int half = TileMap.TileSize / 2;
        return new CheckLineOfSight(_map.TypeFinder()).Execute(
            from: new PixelPoint(X: half, Y: half),
            to: new PixelPoint(X: half + tilesRight * TileMap.TileSize, Y: half + tilesDown * TileMap.TileSize)
        );
    }
}
