namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetWorldTileTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;

    public SetWorldTileTests() => _state = TestEditing.State(_images);

    public void Dispose() => _images.Dispose();

    private void Set(TileCoordinate tile, int id) => TestEditing.SetTile(_images).Execute(_state, tile, id);

    [Fact]
    public void ChangesTheWorldAndTheOverviewAndRemembersWhatWasGenerated()
    {
        var tile = new TileCoordinate(X: 5, Y: -100);

        Set(tile, id: WorldTiles.Ground);

        Assert.Equal(expected: WorldTiles.Ground, actual: _state.World!.At(x: 5, y: -100));
        Assert.Equal(
            expected: RenderWorldOverview.GroundColor.ToArgb(),
            actual: _images.Overview!.GetPixel(x: 5, y: 0).ToArgb()
        );
        Assert.Equal(expected: WorldTiles.Empty, actual: _state.Painted[tile]);
        Assert.True(_state.Dirty);
    }

    [Fact]
    public void SettingTheGeneratedTileBackForgetsIt()
    {
        var tile = new TileCoordinate(X: 5, Y: -100);
        Set(tile, id: WorldTiles.Ground);

        Set(tile, id: WorldTiles.Empty);

        Assert.Empty(_state.Painted);
    }

    [Theory]
    [InlineData(-1, -100)]
    [InlineData(0, 50)]
    [InlineData(5, -100)]
    public void OutsideTheWorldOrUnchangedDoesNothing(int x, int y)
    {
        Set(tile: new TileCoordinate(x, y), id: WorldTiles.Empty);

        Assert.Empty(_state.Painted);
        Assert.False(_state.Dirty);
    }
}
