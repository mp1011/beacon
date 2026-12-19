namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class KeepSelectedTileListedTests
{
    private static EditorState State()
    {
        var state = new EditorState { Mode = EditorMode.Tiles, TileSheet = TestEditing.PaletteSheet() };
        state.TileSetNames.AddRange(["rock", "temple"]);
        state.TileSets["rock"] = TestEditing.PaletteSheet() with { Name = "rock" };
        state.TileSets["temple"] = TestEditing.PaletteSheet() with { Name = "temple" };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0) with { TileSets = ["tiles", "rock"] });
        state.Regions.Add(TestEditing.Region(name: "b", x: 30, y: 0) with { TileSets = ["temple"] });
        return state;
    }

    [Fact]
    public void SelectsTheFirstTileOfTheFirstSetWhenTheRegionDoesNotListTheSelectedOnesSet()
    {
        var state = State();
        state.SelectedTile = TileId.Pack(slot: 1, cell: 3);
        state.SelectedRegion = 1;

        new KeepSelectedTileListed().Execute(state);

        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 1), actual: state.SelectedTile);
    }

    [Fact]
    public void KeepsTheSelectionWhenTheRegionListsItsSet()
    {
        var state = State();
        state.SelectedTile = TileId.Pack(slot: 1, cell: 3);
        state.SelectedRegion = 0;

        new KeepSelectedTileListed().Execute(state);

        Assert.Equal(expected: TileId.Pack(slot: 1, cell: 3), actual: state.SelectedTile);
    }

    [Fact]
    public void SwitchingRegionsThroughTheListAppliesTheRule()
    {
        var state = State();
        state.SelectedTile = TileId.Pack(slot: 1, cell: 3);

        new PickRegionEntry(new ListRegionEntries(), keepTile: new KeepSelectedTileListed()).Execute(state, row: 1);

        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 1), actual: state.SelectedTile);
    }

    [Fact]
    public void LeavesTheSelectionAloneWithNoRegionSelected()
    {
        var state = State();
        state.SelectedTile = TileId.Pack(slot: 2, cell: 4);

        new KeepSelectedTileListed().Execute(state);

        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 4), actual: state.SelectedTile);
    }
}
