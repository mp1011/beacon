namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class FindBrokenWorldSlantsTests
{
    private readonly EditorState _state = TestEditing.SlantState();

    private IReadOnlyList<TileCoordinate> Find() => TestEditing.FindBroken().Execute(_state);

    [Fact]
    public void FindsASlantThatBreaksOffUntilAnotherGoesOnFromIt()
    {
        _state.World!.Tiles[4, 5] = TestEditing.SlantTile;
        _state.World.Tiles[5, 5] = TestEditing.SolidTile;
        Assert.Equal(expected: [new TileCoordinate(X: 4, Y: 5)], actual: Find());

        _state.World.Tiles[5, 5] = TestEditing.NextSlantTile;
        Assert.Empty(Find());
    }

    [Fact]
    public void TilesOutsideTheRegionsNeitherCountNorJoin()
    {
        var right = _state.Regions[0].Bounds.Right;
        _state.World!.Tiles[right - 1, 5] = TestEditing.SlantTile;
        _state.World.Tiles[right, 5] = TestEditing.NextSlantTile;
        _state.World.Tiles[right + 2, 5] = TestEditing.SlantTile;

        Assert.Equal(expected: [new TileCoordinate(X: right - 1, Y: 5)], actual: Find());
    }

    [Fact]
    public void ASlantMayGoOnInTheNextRegion()
    {
        var bounds = _state.Regions[0].Bounds;
        _state.Regions.Add(TestEditing.Region(name: "next", x: bounds.Right, y: 0, width: 16, height: 16));
        _state.World!.Tiles[bounds.Right - 1, 5] = TestEditing.SlantTile;
        _state.World.Tiles[bounds.Right, 5] = TestEditing.NextSlantTile;

        Assert.Empty(Find());
    }
}
