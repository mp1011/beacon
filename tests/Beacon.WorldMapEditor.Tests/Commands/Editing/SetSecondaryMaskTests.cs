namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetSecondaryMaskTests
{
    private static EditorState State() => TestEditing.SecondaryOnly("house");

    [Fact]
    public void MasksATileInsideTheRegionAndFlagsUnsaved()
    {
        var state = State();
        var tile = new TileCoordinate(X: 12, Y: -40);

        new SetSecondaryMask().Execute(state, region: "house", tile, masked: true);

        Assert.Contains(expected: tile, collection: state.SecondaryMasks["house"]);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void UnmaskingTheLastTileLeavesNoEntry()
    {
        var state = State();
        var tile = new TileCoordinate(X: 12, Y: -40);
        var set = new SetSecondaryMask();
        set.Execute(state, region: "house", tile, masked: true);

        set.Execute(state, region: "house", tile, masked: false);

        Assert.Empty(state.SecondaryMasks);
    }

    [Theory]
    [InlineData(9, -40)]
    [InlineData(30, -40)]
    [InlineData(12, -51)]
    [InlineData(12, -30)]
    public void LeavesTheStateAndFlagAloneOutsideTheRegion(int x, int y)
    {
        var state = State();

        new SetSecondaryMask().Execute(state, region: "house", tile: new TileCoordinate(x, y), masked: true);

        Assert.Empty(state.SecondaryMasks);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void UnmaskingAnUnmaskedTileDoesNotFlagUnsaved()
    {
        var state = State();

        new SetSecondaryMask().Execute(state, region: "house", tile: new TileCoordinate(X: 12, Y: -40), masked: false);

        Assert.False(state.Dirty);
    }
}
