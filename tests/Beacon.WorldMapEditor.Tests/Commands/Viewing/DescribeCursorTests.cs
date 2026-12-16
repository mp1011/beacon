namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DescribeCursorTests
{
    private static string Describe(Point? screen) =>
        new DescribeCursor(new MapScreenToTile()).Execute(
            view: new WorldView { Scale = 2.5 },
            world: TestWorlds.Empty(width: 40, height: 20),
            screen
        );

    [Fact]
    public void NamesTheTileAndTheZoom() =>
        Assert.Equal(expected: "Tile 4, 2 | Zoom 2.5 px/tile", actual: Describe(new Point(x: 10, y: 5)));

    [Theory]
    [InlineData(null)]
    [InlineData(1000)]
    public void ShowsOnlyTheZoomOffTheWorld(int? x) =>
        Assert.Equal(
            expected: "Tile - | Zoom 2.5 px/tile",
            actual: Describe(x is { } screenX ? new Point(screenX, y: 0) : null)
        );
}
