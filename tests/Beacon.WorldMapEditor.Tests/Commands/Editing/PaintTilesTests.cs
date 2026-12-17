namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class PaintTilesTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;
    private readonly PaintTiles _paint;

    public PaintTilesTests()
    {
        _state = TestEditing.State(_images);
        _paint = new PaintTiles(TestEditing.SetTile(_images));
    }

    public void Dispose() => _images.Dispose();

    /// <summary>One screen pixel a tile, with screen (0,0) at tile (0,-100), the top of the sky.</summary>
    private static WorldView View() => new() { Top = -100, Fitted = false };

    [Fact]
    public void DrawsGroundUnderThePoint()
    {
        var reached = _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: false);

        Assert.Equal(expected: new TileCoordinate(X: 3, Y: -98), actual: reached);
        Assert.Equal(expected: [reached], actual: _state.Painted.Keys);
        Assert.Equal(expected: WorldTiles.Ground, actual: _state.World!.At(x: 3, y: -98));
    }

    /// <summary>The mouse moves several tiles between events, which must not leave gaps.</summary>
    [Fact]
    public void DrawsEveryTileFromThePreviousOne()
    {
        _paint.Execute(
            _state,
            View(),
            screen: new Point(x: 4, y: 2),
            previous: new TileCoordinate(X: 0, Y: -100),
            erase: false
        );

        var columns = _state.Painted.Keys.Select(tile => tile.X).Order();
        Assert.Equal(expected: [0, 1, 2, 3, 4], actual: columns);
    }

    [Fact]
    public void DrawsTheSelectedTile()
    {
        _state.SelectedTile = 7;

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: false);

        Assert.Equal(expected: 7, actual: _state.World!.At(x: 3, y: -98));
    }

    [Theory]
    [InlineData(-90, WorldTiles.Empty)]
    [InlineData(0, WorldTiles.Water)]
    [InlineData(10, WorldTiles.Water)]
    public void ErasingLeavesWaterFromSeaLevelDownAndNothingAbove(int y, int expected)
    {
        TestEditing.SetTile(_images).Execute(_state, tile: new TileCoordinate(X: 3, y), id: WorldTiles.Ground);

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: y + 100), previous: null, erase: true);

        Assert.Equal(expected, actual: _state.World!.At(x: 3, y));
    }
}
