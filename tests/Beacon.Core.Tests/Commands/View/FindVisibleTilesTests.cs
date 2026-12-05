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
        Assert.Equal((new TileCoordinate(0, 0), new TileCoordinate(19, 11)), Find(0, 0));

    [Fact]
    public void AnUnalignedViewIncludesThePartlyVisibleTilesOnBothSides() =>
        Assert.Equal((new TileCoordinate(-1, -1), new TileCoordinate(19, 10)), Find(-8, -8));

    [Fact]
    public void AViewEndingOnATileBoundaryStopsBeforeTheNextTile() =>
        Assert.Equal((new TileCoordinate(-20, -12), new TileCoordinate(-1, -1)), Find(-320, -192 + 12));
}
