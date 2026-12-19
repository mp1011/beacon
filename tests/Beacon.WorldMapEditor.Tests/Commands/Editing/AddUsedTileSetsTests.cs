namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class AddUsedTileSetsTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;

    public AddUsedTileSetsTests()
    {
        _state = TestEditing.State(_images);
        _state.TileSetNames.AddRange(["rock", "temple"]);
        _state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: -10, width: 20, height: 20));
        _state.Dirty = false;
    }

    public void Dispose() => _images.Dispose();

    private void Set(int x, int y, int id) =>
        TestEditing.SetTile(_images).Execute(_state, new TileCoordinate(X: x, Y: y), id);

    [Fact]
    public void AddsTheSetOfATileTheRegionCovers()
    {
        Set(x: 3, y: -5, id: TileId.Pack(slot: 2, cell: 1));
        _state.Dirty = false;

        new AddUsedTileSets().Execute(_state);

        Assert.Equal(expected: ["tiles", "temple"], actual: _state.Regions[0].Sets);
        Assert.True(_state.Dirty);
    }

    [Fact]
    public void AddsTilesWhenWaterCoversARegionThatLacksIt()
    {
        _state.Regions[0] = _state.Regions[0] with { TileSets = ["rock"] };

        new AddUsedTileSets().Execute(_state);

        Assert.Equal(expected: ["rock", "tiles"], actual: _state.Regions[0].Sets);
    }

    [Fact]
    public void LeavesTheListAloneWhenItAlreadyHoldsTheSets()
    {
        _state.Regions[0] = _state.Regions[0] with { TileSets = ["rock", "tiles"] };
        Set(x: 3, y: -5, id: TileId.Pack(slot: 1, cell: 2));
        _state.Dirty = false;

        new AddUsedTileSets().Execute(_state);

        Assert.Equal(expected: ["rock", "tiles"], actual: _state.Regions[0].Sets);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void ChecksTheTilesDrawnInASecondaryRegion()
    {
        _state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 0, y: -40, width: 10, height: 10),
                Layer: new SecondaryLayer()
            )
        );
        _state.SecondaryTiles["sky"] = new()
        {
            [new TileCoordinate(X: 1, Y: -39)] = TileId.Pack(slot: 2, cell: 1),
            // Outside the bounds, so it does not count.
            [new TileCoordinate(X: 50, Y: -39)] = TileId.Pack(slot: 1, cell: 1),
        };

        new AddUsedTileSets().Execute(_state);

        Assert.Equal(expected: ["tiles", "temple"], actual: _state.SecondaryRegions[0].Sets);
    }

    [Fact]
    public void RunsWhenARegionIsAddedOverTiles()
    {
        Set(x: 40, y: -5, id: TileId.Pack(slot: 1, cell: 2));
        _state.Mode = EditorMode.Regions;

        var bounds = new Rectangle(x: 35, y: -10, width: 20, height: 20);

        var error = TestEditing.Add().Execute(_state, name: "b", bounds);

        Assert.Null(error);
        Assert.Equal(expected: ["tiles", "rock"], actual: _state.Regions[1].Sets);
    }
}
