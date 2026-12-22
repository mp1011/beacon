namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ContinueBeaconDragTests
{
    private readonly EditorState _state = new();
    private readonly WorldView _view = TestEditing.View(scale: 0.25);

    /// <summary>Grabs a Beacon on tile (200,200) a little right of it, at screen (52,50).</summary>
    public ContinueBeaconDragTests()
    {
        _state.Beacons.Add(new TileCoordinate(X: 200, Y: 200));
        _state.BeaconDrag = new BeaconDrag(
            Index: 0,
            Start: new TileCoordinate(X: 200, Y: 200),
            Press: new TileCoordinate(X: 208, Y: 200),
            StartScreen: new Point(x: 52, y: 50)
        );
    }

    private void MoveTo(int x, int y) =>
        new ContinueBeaconDrag().Execute(_state, _view, screen: new Point(x, y));

    [Fact]
    public void MovesTheBeaconByAsMuchAsTheCursorMoved()
    {
        MoveTo(x: 72, y: 40);

        Assert.Equal(expected: new TileCoordinate(X: 280, Y: 160), actual: _state.Beacons[0]);
        Assert.True(_state.Dirty);
    }

    [Fact]
    public void LeavesTheBeaconAloneForAClick()
    {
        MoveTo(x: 53, y: 50);

        Assert.Equal(expected: new TileCoordinate(X: 200, Y: 200), actual: _state.Beacons[0]);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void ALitBeaconStaysLitWhereItMoves()
    {
        _state.LitBeacons.Add(new TileCoordinate(X: 200, Y: 200));

        MoveTo(x: 72, y: 40);

        Assert.Equal(expected: [new TileCoordinate(X: 280, Y: 160)], actual: _state.LitBeacons);
    }

    [Fact]
    public void AnUnlitBeaconStaysUnlitWhereItMoves()
    {
        MoveTo(x: 72, y: 40);

        Assert.Empty(_state.LitBeacons);
    }

    [Fact]
    public void CanPutTheBeaconBackOnceMoved()
    {
        MoveTo(x: 72, y: 50);
        MoveTo(x: 52, y: 50);

        Assert.Equal(expected: new TileCoordinate(X: 200, Y: 200), actual: _state.Beacons[0]);
    }
}
