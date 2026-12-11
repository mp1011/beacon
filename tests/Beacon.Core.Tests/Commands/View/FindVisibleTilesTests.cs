namespace Beacon.Core.Tests.Commands.View;

public class FindVisibleTilesTests
{
    private readonly Camera _camera = new();

    private (TileCoordinate First, TileCoordinate Last) Find(int x, int y)
    {
        _camera.Position.X = x;
        _camera.Position.Y = y;
        return new FindVisibleTiles(_camera).Execute();
    }

    [Fact]
    public void ATileAlignedViewCoversExactlyTheTilesUnderIt() =>
        // 320 px is exactly 20 tiles wide; 180 px reaches 4 px into the twelfth row.
        Assert.Equal(
            expected: (new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 19, Y: 11)),
            actual: Find(x: 0, y: 0)
        );

    [Fact]
    public void AnUnalignedViewIncludesThePartlyVisibleTilesOnBothSides() =>
        Assert.Equal(
            expected: (new TileCoordinate(X: -1, Y: -1), new TileCoordinate(X: 19, Y: 10)),
            actual: Find(x: -8, y: -8)
        );

    [Fact]
    public void AViewEndingOnATileBoundaryStopsBeforeTheNextTile() =>
        Assert.Equal(
            expected: (new TileCoordinate(X: -20, Y: -12), new TileCoordinate(X: -1, Y: -1)),
            actual: Find(x: -320, y: -192 + 12)
        );
}
