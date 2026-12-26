namespace Beacon.Core.Tests.Commands.Level;

public class TouchesSlantTests
{
    private readonly TileMap _map = TestTileMaps.Open(left: 0, top: 0, width: 16, height: 16);

    // The line crosses the middle of the tile at (2, 2), rising to the right.
    [Theory]
    [InlineData(TileType.SlantFloor, false, true)]
    [InlineData(TileType.SlantCeiling, true, false)]
    [InlineData(TileType.SlantFloorPlatform, false, false)]
    public void OnlyTheFilledPartIsTouched(TileType type, bool upperLeft, bool lowerRight)
    {
        _map.SetSlant(x: 2, y: 2, type, left: 0, right: 1);
        var touches = new TouchesSlant(_map.ShapeFinder());

        Assert.Equal(expected: upperLeft, actual: touches.Execute(new PixelRect(X: 33, Y: 33, Width: 4, Height: 4)));
        Assert.Equal(expected: lowerRight, actual: touches.Execute(new PixelRect(X: 43, Y: 43, Width: 4, Height: 4)));
    }
}
