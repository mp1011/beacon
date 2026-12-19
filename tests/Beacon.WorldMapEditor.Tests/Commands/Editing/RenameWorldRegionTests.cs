namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class RenameWorldRegionTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    private EditorState State(int selected = 0) => TestEditing.TwoRegions(_images, selected);

    private static string? Rename(EditorState state, string name) =>
        new RenameWorldRegion(new CheckWorldRegionName()).Execute(state, name);

    [Fact]
    public void RenamesInPlaceAndMarksDirty()
    {
        var state = State();

        Assert.Null(Rename(state, name: "c"));

        Assert.Equal(expected: ["c", "b"], actual: state.Regions.Select(region => region.Name));
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData("a", true)]
    [InlineData("b", false)]
    public void ChangesNothingForTheSameOrATakenName(string name, bool accepted)
    {
        var state = State();

        Assert.Equal(expected: accepted, actual: Rename(state, name) is null);

        Assert.Equal(expected: "a", actual: state.Regions[0].Name);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void RenamingAndDeletingActOnTheSecondaryList()
    {
        var state = TestEditing.Secondary(_images);
        TestEditing.Add().Execute(state, name: "a", bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20));

        var rename = new RenameWorldRegion(new CheckWorldRegionName());
        Assert.Null(rename.Execute(state, name: "main"));
        Assert.Equal(expected: "main", actual: state.SecondaryRegions[0].Name);
        Assert.Equal(expected: "main", actual: state.Regions[0].Name);

        new DeleteWorldRegion().Execute(state);

        Assert.Empty(state.SecondaryRegions);
        Assert.Single(state.Regions);
    }

    [Fact]
    public void RenamingASecondaryRegionLeavesTheMainRegionOfTheSameNameAlone()
    {
        var state = TestEditing.TilesWithSameName();

        var error = new RenameWorldRegion(new CheckWorldRegionName()).Execute(state, name: "other");

        Assert.Null(error);
        Assert.Equal(expected: "other", actual: state.SecondaryRegions[0].Name);
        Assert.Equal(expected: "same", actual: state.Regions[0].Name);
        Assert.Equal(expected: 7, actual: state.SecondaryTiles["other"].Values.Single());
        Assert.False(state.SecondaryTiles.ContainsKey("same"));
    }
}
