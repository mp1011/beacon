namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class MapScreenToTileTests
{
    private static readonly WorldTiles World = TestWorlds.Empty(width: 40, height: 20, topY: -10);

    private static TileCoordinate? Map(int x, int y) =>
        new MapScreenToTile().Execute(
            view: new WorldView { Scale = 8, Left = -1, Top = -10.5 },
            World,
            screen: new Point(x, y)
        );

    [Theory]
    [InlineData(8, 4, 0, -10)]
    [InlineData(15, 11, 0, -10)]
    [InlineData(16, 12, 1, -9)]
    public void FindsTheTileUnderAPoint(int screenX, int screenY, int x, int y) =>
        Assert.Equal(expected: new TileCoordinate(x, y), actual: Map(screenX, screenY));

    [Theory]
    [InlineData(7, 4)]
    [InlineData(8, 3)]
    [InlineData(328, 4)]
    [InlineData(8, 164)]
    public void FindsNothingOutsideTheWorld(int screenX, int screenY) => Assert.Null(Map(screenX, screenY));
}
