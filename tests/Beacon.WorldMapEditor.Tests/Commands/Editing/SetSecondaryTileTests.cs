namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetSecondaryTileTests
{
    private static EditorState State()
    {
        var state = new EditorState();
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 10, y: -50, width: 20, height: 20),
                Layer: new SecondaryLayer()
            )
        );
        return state;
    }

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
    public void LeavesTheStateAndFlagAloneOutsideTheRegion(int x, int y)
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
}
