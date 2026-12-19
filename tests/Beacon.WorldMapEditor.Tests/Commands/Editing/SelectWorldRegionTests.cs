namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SelectWorldRegionTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    [InlineData(2, -1)]
    public void SelectsAnIndexInTheListElseNothing(int index, int selected)
    {
        var state = TestEditing.Regions(
            _images,
            TestEditing.Region(name: "a", x: 0, y: 0),
            TestEditing.Region(name: "b", x: 50, y: 0)
        );

        new SelectWorldRegion(new KeepSelectedTileListed()).Execute(state, index);

        Assert.Equal(expected: selected, actual: state.SelectedRegion);
        Assert.False(state.Dirty);
    }
}
