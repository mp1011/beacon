namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class FindWorldBeaconTests
{
    [Fact]
    public void PrefersTheBeaconDrawnOnTopOfAStack()
    {
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));

        var index = TestEditing.FindBeacon().Execute(state, TestEditing.View(), screen: new Point(x: 50, y: 50));

        Assert.Equal(expected: 1, actual: index);
    }

    [Theory]
    [InlineData(166, 160, 0)]
    [InlineData(226, 240, 0)]
    [InlineData(150, 200, -1)]
    public void GrabsABeaconAnywhereOnItsSprite(int x, int y, int expected)
    {
        using var images = TestEditing.BeaconImages();
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 12, Y: 10));

        // 16 pixels a tile: the sprite spans (168,152)-(232,248) when its origin is on the tile's centre (200,168).
        var index = TestEditing.FindBeacon(images)
            .Execute(state, TestEditing.View(scale: 16), screen: new Point(x: x + 4, y));

        Assert.Equal(expected, actual: index);
    }
}
