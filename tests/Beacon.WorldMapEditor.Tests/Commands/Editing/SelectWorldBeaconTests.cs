namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SelectWorldBeaconTests
{
    private static EditorState TwoBeacons()
    {
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.Beacons.Add(new TileCoordinate(X: 100, Y: -20));
        return state;
    }

    [Fact]
    public void SelectsTheBeaconAndCentresTheViewOnIt()
    {
        var state = TwoBeacons();
        var view = new WorldView { Scale = 10 };

        new SelectWorldBeacon().Execute(state, view, canvas: new Size(width: 200, height: 100), index: 1);

        Assert.Equal(expected: 1, actual: state.SelectedBeacon);
        Assert.Equal(expected: 100, actual: view.ScreenX(100.5));
        Assert.Equal(expected: 50, actual: view.ScreenY(-19.5));
        Assert.False(view.Fitted);
        Assert.False(state.Dirty);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void SelectsNoneAndLeavesTheViewForNoBeacon(int index)
    {
        var state = TwoBeacons();
        state.SelectedBeacon = 0;
        var view = new WorldView();

        new SelectWorldBeacon().Execute(state, view, canvas: new Size(width: 200, height: 100), index);

        Assert.Equal(expected: -1, actual: state.SelectedBeacon);
        Assert.True(view.Fitted);
    }
}
