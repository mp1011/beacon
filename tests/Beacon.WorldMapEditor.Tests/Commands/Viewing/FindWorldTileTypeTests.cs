namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class FindWorldTileTypeTests
{
    /// <summary>The light test state, with a second set, <c>rock</c>, describing its id 2 as a window.</summary>
    private static EditorState State()
    {
        var state = TestEditing.LightState(width: 1, height: 1);
        state.TileSetNames.Add("rock");
        state.TileSets["rock"] = new TileSheet(
            Name: "rock",
            Image: "rock.pixels.png",
            Columns: 16,
            Types: new Dictionary<int, TileType> { [2] = TileType.Window }
        );
        return state;
    }

    [Fact]
    public void TheEmptyTileHasNoType() => Assert.Null(new FindWorldTileType().Execute(State(), number: 0));

    [Fact]
    public void ATileOfTilesHasItsType() =>
        Assert.Equal(expected: TileType.Solid, actual: new FindWorldTileType().Execute(State(), number: 1));

    [Fact]
    public void ATileOfAnotherSetHasThatSetsType() =>
        Assert.Equal(
            expected: TileType.Window,
            actual: new FindWorldTileType().Execute(State(), number: TileId.Pack(slot: 1, cell: 2))
        );

    [Fact]
    public void ATileOfNoLoadedSetOrNoDescriptionHasNoType()
    {
        Assert.Null(new FindWorldTileType().Execute(State(), number: TileId.Pack(slot: 2, cell: 1)));
        Assert.Null(new FindWorldTileType().Execute(State(), number: 9));
    }
}
