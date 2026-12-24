namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetSecondaryTileTests
{
    private static EditorState State() => TestEditing.SecondaryOnly("sky");

    [Fact]
    public void StoresATileInsideTheRegionAndFlagsUnsaved()
    {
        var state = State();
        var tile = new TileCoordinate(X: 12, Y: -40);

        new SetSecondaryTile().Execute(state, region: "sky", tile, id: 3);

        Assert.Equal(expected: 3, actual: state.SecondaryTiles["sky"][tile]);
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData(9, -40)]
    [InlineData(30, -40)]
    [InlineData(12, -51)]
    [InlineData(12, -30)]
    public void IgnoresATileOutsideTheRegion(int x, int y)
    {
        var state = State();

        new SetSecondaryTile().Execute(state, region: "sky", tile: new TileCoordinate(x, y), id: 3);

        Assert.Empty(state.SecondaryTiles);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void AnIdOfZeroEmptiesTheTile()
    {
        var state = State();
        var tile = new TileCoordinate(X: 12, Y: -40);
        new SetSecondaryTile().Execute(state, region: "sky", tile, id: 3);
        state.Dirty = false;

        new SetSecondaryTile().Execute(state, region: "sky", tile, id: 0);

        Assert.Empty(state.SecondaryTiles["sky"]);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void ErasingAnEmptyTileChangesNothing()
    {
        var state = State();

        new SetSecondaryTile().Execute(state, region: "sky", tile: new TileCoordinate(X: 12, Y: -40), id: 0);

        Assert.False(state.Dirty);
    }

    [Theory]
    [InlineData(TileRegion.MaxSize - 1, 0, true)]
    [InlineData(0, TileRegion.MaxSize - 1, true)]
    [InlineData(TileRegion.MaxSize, 0, false)]
    [InlineData(0, TileRegion.MaxSize, false)]
    [InlineData(-TileRegion.MaxSize, 0, false)]
    public void KeepsThePaintedTilesWithinTheSizeOfAMainRegion(int dx, int dy, bool painted)
    {
        var state = State();
        state.SecondaryRegions[0] = state.SecondaryRegions[0] with
        {
            Bounds = new Rectangle(x: -1000, y: -1000, width: 2000, height: 2000),
        };
        var set = new SetSecondaryTile();
        set.Execute(state, region: "sky", tile: new TileCoordinate(X: 0, Y: 0), id: 3);
        var tile = new TileCoordinate(X: dx, Y: dy);

        set.Execute(state, region: "sky", tile, id: 4);

        Assert.Equal(expected: painted, actual: state.SecondaryTiles["sky"].ContainsKey(tile));
    }
}
