namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class RemoveTileSetTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;

    public RemoveTileSetTests()
    {
        _state = TestEditing.State(_images);
        _state.Mode = EditorMode.Tiles;
        _state.TileSetNames.AddRange(["rock", "temple"]);
        var region = TestEditing.Region(name: "a", x: 0, y: -10, width: 20, height: 20);
        _state.Regions.Add(region with { TileSets = ["tiles", "rock", "temple"] });
        _state.SelectedRegion = 0;
    }

    public void Dispose() => _images.Dispose();

    private static RemoveTileSet Remove() => new(
        countUse: new CountTileSetUse(),
        keepTile: new KeepSelectedTileListed()
    );

    [Fact]
    public void DropsAnUnusedSetAndMarksTheDocumentUnsaved()
    {
        var refusal = Remove().Execute(_state, name: "rock");

        Assert.Null(refusal);
        Assert.Equal(expected: ["tiles", "temple"], actual: _state.ActiveRegion!.Sets);
        Assert.True(_state.Dirty);
    }

    [Fact]
    public void RefusesASetATileOfTheRegionUsesAndSaysHowMany()
    {
        var rock = TileId.Pack(slot: 1, cell: 3);
        TestEditing.SetTile(_images).Execute(_state, new TileCoordinate(X: 2, Y: -5), id: rock);
        TestEditing.SetTile(_images).Execute(_state, new TileCoordinate(X: 3, Y: -5), id: rock);
        // Outside the region's bounds, so not counted.
        TestEditing.SetTile(_images).Execute(_state, new TileCoordinate(X: 30, Y: -5), id: rock);
        _state.Dirty = false;

        var refusal = Remove().Execute(_state, name: "rock");

        Assert.Contains(expectedSubstring: "2 tiles", actualString: refusal);
        Assert.Equal(expected: ["tiles", "rock", "temple"], actual: _state.ActiveRegion!.Sets);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void RefusesTilesWhileGroundRemainsInTheRegion()
    {
        TestEditing.SetTile(_images).Execute(_state, new TileCoordinate(X: 4, Y: -4), id: WorldTiles.Ground);

        var refusal = Remove().Execute(_state, name: "tiles");

        Assert.Contains(expectedSubstring: "use the tile set tiles", actualString: refusal);
    }

    [Fact]
    public void KeepsTheLastSet()
    {
        _state.Regions[0] = _state.Regions[0] with { TileSets = ["rock"] };

        var refusal = Remove().Execute(_state, name: "rock");

        Assert.NotNull(refusal);
        Assert.Equal(expected: ["rock"], actual: _state.ActiveRegion!.Sets);
    }

    [Fact]
    public void CountsOnlyTheTilesDrawnInsideASecondaryRegion()
    {
        _state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 0, y: 0, width: 10, height: 10),
                Layer: new SecondaryLayer(),
                TileSets: ["tiles", "rock"]
            )
        );
        _state.SecondaryTiles["sky"] = new()
        {
            [new TileCoordinate(X: 1, Y: 1)] = TileId.Pack(slot: 1, cell: 2),
            [new TileCoordinate(X: 50, Y: 1)] = TileId.Pack(slot: 1, cell: 2),
        };
        _state.SelectedRegion = -1;
        _state.SelectedSecondary = 0;

        var refusal = Remove().Execute(_state, name: "rock");

        Assert.Contains(expectedSubstring: "1 tile ", actualString: refusal);
    }
}
