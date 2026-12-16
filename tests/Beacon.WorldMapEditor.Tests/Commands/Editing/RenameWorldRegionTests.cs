namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class RenameWorldRegionTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    private EditorState State(int selected = 0)
    {
        var state = TestEditing.Regions(
            _images,
            TestEditing.Region(name: "a", x: 0, y: 0),
            TestEditing.Region(name: "b", x: 50, y: 0)
        );
        state.SelectedRegion = selected;
        return state;
    }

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
}
