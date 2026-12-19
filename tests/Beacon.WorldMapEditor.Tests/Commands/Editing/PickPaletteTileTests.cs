namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public class PickPaletteTileTests
{
    private const int Cell = DrawTilePalette.CellSize;

    private readonly EditorState _state = new() { TileSheet = TestEditing.PaletteSheet(), SelectedTile = 1 };

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(Cell * 2 - 1, 0, 2)]
    [InlineData(0, Cell, 4)]
    [InlineData(Cell + 1, Cell + 1, 5)]
    public void SelectsTheTileUnderThePoint(int x, int y, int expected)
    {
        Assert.True(new PickPaletteTile().Execute(_state, point: new Point(x, y)));

        Assert.Equal(expected, actual: _state.SelectedTile);
    }

    [Fact]
    public void TheSelectedTileLabelNamesItsType()
    {
        _state.TileSheet = _state.TileSheet! with
        {
            Types = new Dictionary<int, TileType> { [1] = TileType.Solid, [2] = TileType.Window },
        };

        new PickPaletteTile().Execute(_state, point: new Point(x: Cell, y: 0));

        Assert.Equal(expected: "Type: Window", actual: _state.SelectedTileLabel);
    }

    [Fact]
    public void TheSelectedTileLabelSaysNoneOffTheSheet()
    {
        _state.SelectedTile = 99;

        Assert.Equal(expected: "Type: none", actual: _state.SelectedTileLabel);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(Cell * 3, 0)]       // right of the last column
    [InlineData(Cell * 2, Cell)]    // a cell the sheet does not describe
    [InlineData(0, Cell * 2)]       // below the last row
    public void IgnoresAPointOffEveryTile(int x, int y)
    {
        Assert.False(new PickPaletteTile().Execute(_state, point: new Point(x, y)));

        Assert.Equal(expected: 1, actual: _state.SelectedTile);
    }

    [Fact]
    public void SelectsATileOfAnotherSetByItsSlotInTheCatalog()
    {
        _state.TileSetNames.Add("rock");
        _state.TileSets["rock"] = TestEditing.PaletteSheet() with { Name = "rock" };

        Assert.True(new PickPaletteTile().Execute(_state, point: new Point(x: Cell, y: 0), set: "rock"));

        Assert.Equal(expected: TileId.Pack(slot: 1, cell: 2), actual: _state.SelectedTile);
    }

    [Fact]
    public void SelectsNothingInASetOutsideTheCatalogOrInABlankCell()
    {
        Assert.False(new PickPaletteTile().Execute(_state, point: new Point(x: 0, y: 0), set: "ghost"));
        Assert.False(new PickPaletteTile().Execute(_state, point: new Point(x: Cell * 2, y: Cell)));

        Assert.Equal(expected: 1, actual: _state.SelectedTile);
    }
}
