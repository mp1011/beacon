namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class DeleteWorldBeaconTests
{
    private static EditorState TwoBeacons(int selected)
    {
        var state = new EditorState { SelectedBeacon = selected };
        state.Beacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.Beacons.Add(new TileCoordinate(X: 2, Y: 2));
        return state;
    }

    [Fact]
    public void RemovesTheSelectedBeacon()
    {
        var state = TwoBeacons(selected: 0);

        new DeleteWorldBeacon().Execute(state);

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 2)], actual: state.Beacons);
        Assert.Equal(expected: -1, actual: state.SelectedBeacon);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void ARemovedBeaconIsNoLongerLit()
    {
        var state = TwoBeacons(selected: 0);
        state.LitBeacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.LitBeacons.Add(new TileCoordinate(X: 2, Y: 2));

        new DeleteWorldBeacon().Execute(state);

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 2)], actual: state.LitBeacons);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void DoesNothingWithoutASelection(int selected)
    {
        var state = TwoBeacons(selected);

        new DeleteWorldBeacon().Execute(state);

        Assert.Equal(expected: 2, actual: state.Beacons.Count);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void DoesNothingDuringADrag()
    {
        var state = TwoBeacons(selected: 0);
        state.BeaconDrag = new BeaconDrag(
            Index: 0,
            Start: state.Beacons[0],
            Press: state.Beacons[0],
            StartScreen: Point.Empty
        );

        new DeleteWorldBeacon().Execute(state);

        Assert.Equal(expected: 2, actual: state.Beacons.Count);
    }
}
