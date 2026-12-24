namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

/// <summary>The sheet's cells are numbered 1 2 3 4 / 5 6 7 8 / 9 10 11 12.</summary>
public sealed class ChooseAutoTileTests
{
    private static readonly TileCoordinate Target = new(X: 1, Y: 1);
    private static readonly TileCoordinate LeftOf = new(X: 0, Y: 1);
    private static readonly TileCoordinate Above = new(X: 1, Y: 0);
    private static readonly TileCoordinate RightOf = new(X: 2, Y: 1);
    private static readonly TileCoordinate Below = new(X: 1, Y: 2);

    private readonly ChooseAutoTile _choose = new(new Random(1));
    private readonly EditorState _state = new()
    {
        Mode = EditorMode.Tiles,
        World = TestWorlds.Empty(width: 3, height: 3) with { TopY = 0 },
        SelectedTile = 1,
    };

    private void Regions(params AutoTileRegion[] regions) => _state.TileSheet = TestEditing.AutoSheet(regions);

    private void Put(TileCoordinate tile, int id) => _state.World!.Tiles[tile.X, tile.Y] = id;

    /// <summary>Every tile chosen over many tries.</summary>
    private int[] Choices(bool reroll = false) =>
    [
        .. Enumerable.Range(start: 0, count: 200)
            .Select(_ => _choose.Execute(_state, tile: Target, reroll))
            .Distinct()
            .Order(),
    ];

    [Fact]
    public void ATileOutsideEveryRegionIsDrawnAsSelected()
    {
        Regions(new AutoTileRegion(Column: 1, Row: 0, TilesX: 2, TilesY: 2));
        Put(tile: LeftOf, id: 2);

        Assert.Equal(expected: [1], actual: Choices());
    }

    [Fact]
    public void WithoutNeighborsOfTheRegionTheSelectedTileIsDrawn()
    {
        Regions(
            new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2),
            new AutoTileRegion(Column: 2, Row: 0, TilesX: 2, TilesY: 2)
        );
        _state.SelectedTile = 6;
        Put(tile: LeftOf, id: 3);
        Put(tile: Above, id: 12);

        Assert.Equal(expected: [6], actual: Choices());
    }

    [Fact]
    public void EachNeighborIsContinuedInItsDirection()
    {
        Regions(new AutoTileRegion(Column: 1, Row: 0, TilesX: 3, TilesY: 3));
        _state.SelectedTile = 2;

        foreach (var (neighbor, expected) in new[] { (LeftOf, 8), (RightOf, 6), (Above, 11), (Below, 3) })
        {
            Put(tile: neighbor, id: 7);
            Assert.Equal(expected: [expected], actual: Choices());
            Put(tile: neighbor, id: 0);
        }
    }

    [Fact]
    public void ThePatternWrapsAroundAtEveryEdgeOfTheRegion()
    {
        Regions(new AutoTileRegion(Column: 1, Row: 0, TilesX: 3, TilesY: 3));
        _state.SelectedTile = 2;

        foreach (var (neighbor, id, expected) in new[] { (LeftOf, 8, 6), (RightOf, 6, 8), (Above, 11, 3), (Below, 3, 11) })
        {
            Put(tile: neighbor, id);
            Assert.Equal(expected: [expected], actual: Choices());
            Put(tile: neighbor, id: 0);
        }
    }

    [Fact]
    public void AnyTileOfTheRegionCanBeTheSelectedOne()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2));
        Put(tile: LeftOf, id: 1);

        foreach (var selected in new[] { 1, 2, 5, 6 })
        {
            _state.SelectedTile = selected;
            Assert.Equal(expected: [2], actual: Choices());
        }
    }

    [Fact]
    public void ARegionOneTileHighIsNotContinuedVertically()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 1));
        Put(tile: Above, id: 2);
        Put(tile: Below, id: 2);
        Assert.Equal(expected: [1], actual: Choices());

        Put(tile: LeftOf, id: 2);
        _state.SelectedTile = 2;
        Assert.Equal(expected: [1], actual: Choices());
    }

    [Fact]
    public void ARegionOneTileWideIsNotContinuedHorizontally()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 1, TilesY: 2));
        Put(tile: LeftOf, id: 5);
        Put(tile: RightOf, id: 5);
        Assert.Equal(expected: [1], actual: Choices());

        Put(tile: Above, id: 1);
        Assert.Equal(expected: [5], actual: Choices());
    }

    [Fact]
    public void TakesTheTileMostNeighborsContinueTo()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2));
        Put(tile: LeftOf, id: 1);
        Put(tile: RightOf, id: 1);
        Put(tile: Above, id: 1);

        Assert.Equal(expected: [2], actual: Choices());
    }

    [Fact]
    public void ATieIsPickedAtRandomAndAPressSwapsIt()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2));
        Put(tile: LeftOf, id: 1);
        Put(tile: Above, id: 1);
        Assert.Equal(expected: [2, 5], actual: Choices());

        Put(tile: Target, id: 2);
        Assert.Equal(expected: [5], actual: Choices(reroll: true));
        Assert.Equal(expected: [2], actual: Choices(reroll: false));
    }

    [Fact]
    public void ARerollKeepsTheOnlyChoice()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2));
        Put(tile: LeftOf, id: 1);
        Put(tile: Target, id: 2);

        Assert.Equal(expected: [2], actual: Choices(reroll: true));
    }

    [Fact]
    public void ChoosesTilesOfTheSelectedSetAndIgnoresNeighborsOfAnother()
    {
        var region = new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2);
        Regions(region);
        _state.TileSetNames.Add("rock");
        _state.TileSets["rock"] = TestEditing.AutoSheet(region);
        _state.SelectedTile = TileId.Pack(slot: 1, cell: 1);
        Put(tile: LeftOf, id: 1);

        Assert.Equal(expected: [_state.SelectedTile], actual: Choices());

        Put(tile: Above, id: TileId.Pack(slot: 1, cell: 1));
        Assert.Equal(expected: [TileId.Pack(slot: 1, cell: 5)], actual: Choices());
    }

    [Fact]
    public void TheEdgeOfTheWorldHasNoNeighbors()
    {
        Regions(new AutoTileRegion(Column: 0, Row: 0, TilesX: 2, TilesY: 2));

        foreach (var corner in new[] { new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 2, Y: 2) })
        {
            Assert.Equal(expected: 1, actual: _choose.Execute(_state, tile: corner, reroll: true));
        }
    }
}
