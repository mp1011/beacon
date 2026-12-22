namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class LightEditorBeaconsTests
{
    private static readonly TileCoordinate First = new(X: 5, Y: 2);
    private static readonly TileCoordinate Second = new(X: 40, Y: 2);

    private readonly LightMap _lightMap = new();
    private readonly EditorBeaconLight _traced = new();

    /// <summary>A corridor 60 tiles long and 5 high holding two Beacons, neither checked.</summary>
    private static EditorState State()
    {
        var state = TestEditing.LightState(width: 60, height: 5);
        state.Beacons.Add(First);
        state.Beacons.Add(Second);
        return state;
    }

    private void Light(EditorState state) => TestEditing.LightBeacons(_lightMap, _traced).Execute(state);

    [Fact]
    public void LightsOnlyTheCheckedBeacons()
    {
        var state = State();
        state.LitBeacons.Add(First);

        Light(state);

        var window = Assert.Single(_lightMap.Windows);
        Assert.Equal(expected: LightWindow.OriginAround(First), actual: window.Origin);
        Assert.Equal(expected: 1, actual: _lightMap.PathLengthAt(new TileCoordinate(X: 6, Y: 2)), precision: 3);
    }

    [Fact]
    public void LightsNothingWithNoBeaconChecked()
    {
        var state = State();
        _lightMap.Windows = [LightWindow.Around(First)];

        Light(state);

        Assert.Empty(_lightMap.Windows);
    }

    [Fact]
    public void IgnoresACheckThatIsNoLongerABeacon()
    {
        var state = State();
        state.LitBeacons.Add(new TileCoordinate(X: 20, Y: 2));

        Light(state);

        Assert.Empty(_lightMap.Windows);
    }

    [Fact]
    public void KeepsTheLightOfABeaconWhoseSurroundingsAreUnchanged()
    {
        var state = State();
        state.LitBeacons.Add(First);
        Light(state);
        var before = _lightMap.Windows[0];

        Light(state);

        Assert.Same(expected: before, actual: _lightMap.Windows[0]);
    }

    [Fact]
    public void TracesABeaconAgainWhenATileNearItChanges()
    {
        var state = State();
        state.LitBeacons.Add(First);
        Light(state);
        var before = _lightMap.Windows[0];

        // A wall between the Beacon and the tile right of it.
        for (var y = 0; y < 5; y++)
        {
            state.World!.Tiles[7, y] = 1;
        }

        Light(state);

        Assert.NotSame(expected: before, actual: _lightMap.Windows[0]);
        Assert.Equal(expected: float.PositiveInfinity, actual: _lightMap.PathLengthAt(new TileCoordinate(X: 9, Y: 2)));
    }
}
