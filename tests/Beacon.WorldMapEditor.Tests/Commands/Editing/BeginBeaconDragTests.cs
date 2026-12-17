namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class BeginBeaconDragTests
{
    private static BeginBeaconDrag Begin() => new(TestEditing.FindBeacon());

    private static EditorState State()
    {
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));
        state.Beacons.Add(new TileCoordinate(X: 52, Y: 50));
        return state;
    }

    [Theory]
    [InlineData(45, 50, 0)]
    [InlineData(51, 50, 0)]
    [InlineData(58, 50, 1)]
    public void GrabsTheNearestBeaconByTheCursor(int x, int y, int index)
    {
        var state = State();

        var grabbed = Begin().Execute(state, TestEditing.View(), screen: new Point(x, y));

        Assert.True(grabbed);
        Assert.Equal(expected: index, actual: state.BeaconDrag!.Index);
    }

    [Fact]
    public void GrabsNothingAwayFromEveryBeacon()
    {
        var state = State();

        var grabbed = Begin().Execute(state, TestEditing.View(), screen: new Point(x: 90, y: 50));

        Assert.False(grabbed);
        Assert.Null(state.BeaconDrag);
    }

    [Fact]
    public void GrabsAnywhereOnItsTileWhenZoomedIn()
    {
        var state = State();

        // The corner of tile (50,50), farther than the grab distance from its centre.
        var grabbed = Begin().Execute(
            state,
            TestEditing.View(scale: 64),
            screen: new Point(x: 50 * 64 + 2, y: 50 * 64 + 2)
        );

        Assert.True(grabbed);
        Assert.Equal(expected: 0, actual: state.BeaconDrag!.Index);
    }
}
