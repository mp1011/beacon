namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public class ListAddableTileSetsTests
{
    [Fact]
    public void OffersTheCatalogSetsTheRegionDoesNotList()
    {
        var state = new EditorState { Mode = EditorMode.Tiles };
        state.TileSetNames.AddRange(["rock", "temple"]);
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0) with { TileSets = ["temple", "tiles"] });
        state.SelectedRegion = 0;

        Assert.Equal(expected: ["rock"], actual: new ListAddableTileSets().Execute(state));
    }

    [Fact]
    public void OffersNothingWhenEverySetIsListedOrNoRegionIsSelected()
    {
        var state = new EditorState { Mode = EditorMode.Tiles };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));

        Assert.Empty(new ListAddableTileSets().Execute(state));

        state.SelectedRegion = 0;
        Assert.Empty(new ListAddableTileSets().Execute(state));
    }
}
