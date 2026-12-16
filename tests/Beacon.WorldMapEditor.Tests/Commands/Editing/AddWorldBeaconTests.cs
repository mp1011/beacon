namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class AddWorldBeaconTests
{
    [Fact]
    public void AddsABeaconAtTheCentreOfTheViewAndMarksTheStateUnsaved()
    {
        var state = new EditorState();
        var view = new WorldView { Scale = 2, Left = 10, Top = -50, Fitted = false };

        new AddWorldBeacon().Execute(state, view, canvas: new Size(width: 200, height: 100));

        Assert.Equal(expected: [new TileCoordinate(X: 60, Y: -25)], actual: state.Beacons);
        Assert.True(state.Dirty);
    }
}
