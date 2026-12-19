namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class DeleteWorldRegionTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    private EditorState State(int selected = 0) => TestEditing.TwoRegions(_images, selected);

    [Fact]
    public void RemovesTheSelectedRegionAndMarksDirty()
    {
        var state = State();

        new DeleteWorldRegion().Execute(state);

        Assert.Equal(expected: "b", actual: Assert.Single(state.Regions).Name);
        Assert.Equal(expected: -1, actual: state.SelectedRegion);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void DoesNothingWithoutASelection()
    {
        var state = State(selected: -1);

        new DeleteWorldRegion().Execute(state);

        Assert.Equal(expected: 2, actual: state.Regions.Count);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void DoesNothingDuringADrag()
    {
        var state = State();
        TestEditing.BeginDrag().Execute(state, TestEditing.View(), screen: new Point(x: 10, y: 10));

        new DeleteWorldRegion().Execute(state);

        Assert.Equal(expected: 2, actual: state.Regions.Count);
    }

    [Fact]
    public void DeletingASecondaryRegionRemovesItWithItsTilesAndMask()
    {
        var state = TestEditing.TilesWithSameName();

        new DeleteWorldRegion().Execute(state);

        Assert.Empty(state.SecondaryRegions);
        Assert.Empty(state.SecondaryTiles);
        Assert.Empty(state.SecondaryMasks);
        Assert.Single(state.Regions);
    }
}
