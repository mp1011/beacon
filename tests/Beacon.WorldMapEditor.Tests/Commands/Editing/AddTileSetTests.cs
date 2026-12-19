namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public class AddTileSetTests
{
    private static EditorState State(bool secondary)
    {
        var state = new EditorState { Mode = EditorMode.Tiles };
        state.TileSetNames.AddRange(["rock", "temple"]);
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        var bounds = new Rectangle(x: 0, y: 0, width: 20, height: 20);
        state.SecondaryRegions.Add(new WorldRegion(Name: "sky", bounds, Layer: new SecondaryLayer()));
        state.SelectedRegion = secondary ? -1 : 0;
        state.SelectedSecondary = secondary ? 0 : -1;
        return state;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AppendsTheSetAndMarksTheDocumentUnsaved(bool secondary)
    {
        var state = State(secondary);

        var added = new AddTileSet().Execute(state, name: "rock");

        Assert.True(added);
        Assert.Equal(expected: ["tiles", "rock"], actual: state.ActiveRegion!.Sets);
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData("tiles")]
    [InlineData("missing")]
    public void ChangesNothingForASetAlreadyListedOrOutsideTheCatalog(string name)
    {
        var state = State(secondary: false);

        var added = new AddTileSet().Execute(state, name);

        Assert.False(added);
        Assert.Equal(expected: ["tiles"], actual: state.ActiveRegion!.Sets);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void ChangesNothingWithoutASelectedRegion()
    {
        var state = State(secondary: false);
        state.SelectedRegion = -1;

        Assert.False(new AddTileSet().Execute(state, name: "rock"));
    }
}
