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

    private static int RowAt(int pixel) => (int)Math.Floor((double)pixel / TileMap.TileSize);

    [Fact]
    public void ATileAlignedViewCoversExactlyTheTilesUnderIt() =>
        // 320 px is exactly 20 tiles wide.
        Assert.Equal(
            expected: (new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 19, Y: RowAt(Camera.ViewHeight - 1))),
            actual: Find(x: 0, y: 0)
        );

    [Fact]
    public void AnUnalignedViewIncludesThePartlyVisibleTilesOnBothSides() =>
        Assert.Equal(
            expected: (
                new TileCoordinate(X: -1, Y: -1),
                new TileCoordinate(X: 19, Y: RowAt(Camera.ViewHeight - 9))
            ),
            actual: Find(x: -8, y: -8)
        );

    [Fact]
    public void AViewEndingOnATileBoundaryStopsBeforeTheNextTile() =>
        Assert.Equal(
            expected: (
                new TileCoordinate(X: -20, Y: RowAt(-Camera.ViewHeight)),
                new TileCoordinate(X: -1, Y: -1)
            ),
            actual: Find(x: -320, y: -Camera.ViewHeight)
        );
}
