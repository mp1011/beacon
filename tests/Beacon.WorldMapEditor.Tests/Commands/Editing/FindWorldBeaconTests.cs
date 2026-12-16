namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class FindWorldBeaconTests
{
    [Fact]
    public void PrefersTheBeaconDrawnOnTopOfAStack()
    {
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));

        var index = new FindWorldBeacon().Execute(state, TestEditing.View(), screen: new Point(x: 50, y: 50));

        Assert.Equal(expected: 1, actual: index);
    }
}
