namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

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

    private void Rules(params (int Id, AutoTileRule Rule)[] rules) =>
        _state.TileSheet = TestEditing.PaletteSheet() with
        {
            AutoTiles = rules.ToDictionary(keySelector: entry => entry.Id, elementSelector: entry => entry.Rule),
        };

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
    public void ATileWithoutAGroupIsDrawnAsSelected()
    {
        Rules((2, TestEditing.AutoRule(right: [3])), (3, TestEditing.AutoRule()));
        Put(tile: LeftOf, id: 2);

        Assert.Equal(expected: [1], actual: Choices());
    }

    [Fact]
    public void WithoutNeighborsOfTheGroupTheSelectedTileIsDrawn()
    {
        Rules(
            (1, TestEditing.AutoRule()),
            (2, TestEditing.AutoRule(right: [3], group: "other")),
            (3, TestEditing.AutoRule())
        );
        Put(tile: LeftOf, id: 2);

        Assert.Equal(expected: [1], actual: Choices());
    }

    [Fact]
    public void ANeighborWithABlankListSetsNoRestriction()
    {
        Rules((1, TestEditing.AutoRule()), (2, TestEditing.AutoRule(left: [3])), (3, TestEditing.AutoRule()));
        Put(tile: LeftOf, id: 2);

        Assert.Equal(expected: [1], actual: Choices());
    }

    [Fact]
    public void EachNeighborUsesItsListFacingTheTile()
    {
        Rules(
            (1, TestEditing.AutoRule()),
            (2, TestEditing.AutoRule(left: [1], top: [3], right: [4], bottom: [5])),
            (3, TestEditing.AutoRule()),
            (4, TestEditing.AutoRule()),
            (5, TestEditing.AutoRule())
        );

        foreach (var (neighbor, expected) in new[] { (LeftOf, 4), (Above, 5), (RightOf, 1), (Below, 3) })
        {
            Put(tile: neighbor, id: 2);
            Assert.Equal(expected: [expected], actual: Choices());
            Put(tile: neighbor, id: 0);
        }
    }

    [Fact]
    public void ChoosesAmongAllTheListedTilesOfTheGroup()
    {
        Rules(
            (1, TestEditing.AutoRule(right: [2, 3, 4, 5])),
            (2, TestEditing.AutoRule()),
            (3, TestEditing.AutoRule()),
            (4, TestEditing.AutoRule(group: "other"))
        );
        Put(tile: LeftOf, id: 1);

        Assert.Equal(expected: [2, 3], actual: Choices());
    }

    [Fact]
    public void TakesTheTilesAllowedByTheMostNeighbors()
    {
        Rules(
            (1, TestEditing.AutoRule(right: [2, 3], bottom: [3, 4], left: [5])),
            (2, TestEditing.AutoRule()),
            (3, TestEditing.AutoRule()),
            (4, TestEditing.AutoRule()),
            (5, TestEditing.AutoRule())
        );
        Put(tile: LeftOf, id: 1);
        Put(tile: Above, id: 1);
        Put(tile: RightOf, id: 1);

        Assert.Equal(expected: [3], actual: Choices());
    }

    [Fact]
    public void ARerollNeverRepeatsTheTileThereAndOtherwiseItIsKept()
    {
        Rules(
            (1, TestEditing.AutoRule(right: [2, 3, 4])),
            (2, TestEditing.AutoRule()),
            (3, TestEditing.AutoRule()),
            (4, TestEditing.AutoRule())
        );
        Put(tile: LeftOf, id: 1);
        Put(tile: Target, id: 3);

        Assert.Equal(expected: [2, 4], actual: Choices(reroll: true));
        Assert.Equal(expected: [3], actual: Choices(reroll: false));
    }

    [Fact]
    public void ARerollKeepsTheOnlyChoice()
    {
        Rules((1, TestEditing.AutoRule(right: [2])), (2, TestEditing.AutoRule()));
        Put(tile: LeftOf, id: 1);
        Put(tile: Target, id: 2);

        Assert.Equal(expected: [2], actual: Choices(reroll: true));
    }

    [Fact]
    public void ChoosesTilesOfTheSelectedSetAndIgnoresNeighborsOfAnother()
    {
        Rules((1, TestEditing.AutoRule(right: [4])), (4, TestEditing.AutoRule()));
        _state.TileSetNames.Add("rock");
        _state.TileSets["rock"] = TestEditing.PaletteSheet() with
        {
            AutoTiles = new Dictionary<int, AutoTileRule>
            {
                [1] = TestEditing.AutoRule(right: [2], bottom: [2]),
                [2] = TestEditing.AutoRule(),
            },
        };
        _state.SelectedTile = TileId.Pack(slot: 1, cell: 1);
        Put(tile: LeftOf, id: 1);

        Assert.Equal(expected: [_state.SelectedTile], actual: Choices());

        Put(tile: Above, id: TileId.Pack(slot: 1, cell: 1));
        Assert.Equal(expected: [TileId.Pack(slot: 1, cell: 2)], actual: Choices());
    }

    [Fact]
    public void TheEdgeOfTheWorldHasNoNeighbors()
    {
        Rules((1, TestEditing.AutoRule()));

        Assert.Equal(
            expected: 1,
            actual: _choose.Execute(_state, tile: new TileCoordinate(X: 0, Y: 0), reroll: true)
        );
        Assert.Equal(
            expected: 1,
            actual: _choose.Execute(_state, tile: new TileCoordinate(X: 2, Y: 2), reroll: true)
        );
    }
}
